using Icd11.Csharp.Api.Icd11.Configuration;
using Icd11.Csharp.Api.Icd11.Models.Icd11;
using Microsoft.Extensions.Options;
using WHOIcd11RestApi;

namespace Icd11.Csharp.Api.Icd11.Clients;

public class Icd11ApiClient
{
    private readonly Icd11Options _options;
    private readonly WHOIcd11RestClient _whoIcd11Client;

    public Icd11ApiClient(IOptions<Icd11Options> options, WHOIcd11RestClient whoIcd11Client)
    {
        _options = options.Value;
        _whoIcd11Client = whoIcd11Client;
    }

    /// <summary>
    /// To get the root element, skip passing in <paramref name="id"/> to get the MMS root node from ICD-11
    /// </summary>
    /// <param name="id">Linearization Entity Id to get Hierarchy from (sub-tree and children nodes with grand-children also fetched)</param>
    /// <returns></returns>
    public async Task<HierarchicalSearchResultItem?> GetHierarchy(string? id = "mms", int depth = 0)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            id = "mms"; //default to root note if not specified 
        }

        depth++;

        var node = new HierarchicalSearchResultItem();

        if (id == "mms")
        {
            //top-level nodes are handled differently, as the root node is not a linearization entity, but rather a top-level linearization node in ICD-11 MMS.

            TopLevelLinearization topnode = await _whoIcd11Client.GetLinearizationAsync(
                releaseId: _options.ReleaseId,
                linearizationname: _options.LinearizationName,
                aPI_Version: "v2",
                accept_Language: "en",
                cancellationToken: CancellationToken.None);

            node.Id = topnode.Id;
            node.Code = "ICD-11 MMS";
            node.Title = "ICD-11 MMS";
            node.Kind = "Root node";
            node.BrowserUrl = topnode.BrowserUrl;
            node.HasChildren = topnode.Child.Any();

            foreach (var child in topnode.Child)
            {
                string chapterEntityId = GetEntityId(child) ?? throw new InvalidOperationException("Could not extract entity ID from child Id.");
                LinearizationEntity chapterEntity = await GetLinearizationEntity(chapterEntityId, "descendant");

                var subnode = new HierarchicalSearchResultItem
                {
                    Id = chapterEntity.Id,
                    Code = chapterEntity.Code,
                    Title = $"Chapter {GetIcd11ChapterNum(chapterEntity.Code)}: {chapterEntity.Title?.Value}",
                    CodeRange = chapterEntity.CodeRange,
                    Kind = "Chapter",
                    HasChildren = chapterEntity?.Child?.Any() == true
                };            
                node.Children.Add(subnode);
            }
        }

        if (id == "mms")
        {
            return node;
        }

        string entityId = GetEntityId(id) ?? throw new InvalidOperationException("Could not extract entity ID from child Id.");

        LinearizationEntity entity = await GetLinearizationEntity(entityId);

        if (entity != null && depth <= 2)
        {
            node.Id = entity.Id;
            node.Code = entity.Code;
            node.Title = !string.IsNullOrEmpty(entity.Code) ? $"Chapter {GetIcd11ChapterNum(entity.Code)}: {entity.Title?.Value}" : entity.Title?.Value;
            node.CodeRange += entity.CodeRange;
            node.Kind = entity.ClassKind;
            node.BrowserUrl = entity.BrowserUrl;

            depth++;

            node.HasChildren = entity.Child.Any();

            if (depth <= 2)
            {

                foreach (var child in entity.Child)
                {
                    string subnodeEntityId = GetEntityId(child) ?? throw new InvalidOperationException("Could not extract entity ID from child Id.");
                    LinearizationEntity subnodeEntity = await GetLinearizationEntity(subnodeEntityId);

                    if (subnodeEntity != null)
                    {
                        var hierarchicalSubItem = new HierarchicalSearchResultItem
                        {
                            Id = subnodeEntity.Id,
                            Code = subnodeEntity.Code,
                            CodeRange = subnodeEntity.CodeRange,
                            Title = !string.IsNullOrEmpty(subnodeEntity.Code) ? $"{GetIcd11ChapterNum(subnodeEntity.Code)}: {subnodeEntity.Title?.Value}" : subnodeEntity.Title?.Value,
                            Kind = subnodeEntity.ClassKind,
                            BrowserUrl = subnodeEntity.BrowserUrl,
                            HasChildren = subnodeEntity.Child?.Any() == true
                        };

                        if (depth < 2)
                        {
                            var subnodeHierarchy = await GetHierarchy(subnodeEntity.Id, depth);

                            if (subnodeHierarchy != null)
                            {
                                hierarchicalSubItem.Children.AddRange(subnodeHierarchy.Children);
                            }
                        }
                        node.Children.Add(hierarchicalSubItem);
                    }

                }

            }

        }

        return node;
    }

    public async Task<SearchResultItem[]?> Lookup(string query, string? title = null)
    {
        try
        {
            var codeInfo = await _whoIcd11Client.GetCodeInfoAsync(
                linearizationname: _options.LinearizationName,
                flexiblemode: true,
                releaseId: _options.ReleaseId,
                code: query.ToUpper(),
                accept_Language: "en",
                aPI_Version: "v2",
                convertToTerminalCodes: false,
                cancellationToken: CancellationToken.None);

            if (string.IsNullOrWhiteSpace(codeInfo.StemId))
            {
                throw new InvalidOperationException("WHO code lookup did not return a stem ID.");
            }

            var entityId = GetEntityId(codeInfo.StemId);
            if (entityId == null)
            {
                throw new InvalidOperationException("Could not extract entity ID from StemId.");
            }
            LinearizationEntity entity;

            try
            {
                entity = await GetLinearizationEntity(entityId);
            }
            catch (ApiException apiException) when (apiException.StatusCode == 404)
            {
                entityId = await FindEntityIdByTitle(codeInfo.Code, title);
                if (entityId == null)
                {
                    throw new InvalidOperationException(
                        "WHO ICD-11 entity lookup returned 404 and no title was available for fallback search.");
                }
                entity = await GetLinearizationEntity(entityId);
            }

            return
            [
                new SearchResultItem
                {
                    Id = codeInfo.Code,
                    Title = entity.Title.Value,
                    Chapter = Icd11ApiClient.GetIcd11ChapterCode(codeInfo.Code),
                    ChapterTitle = GetIcd11ChapterName(codeInfo.Code),
                    FullySpecifiedName = entity.FullySpecifiedName?.Value,
                    HasMaternalChapterLink = entity.RelatedEntitiesInMaternalChapter?.Any() == true,
                    HasPerinatalChapterLink = entity.RelatedEntitiesInPerinatalChapter?.Any() == true,
                    IndexTerms = entity.IndexTerm?.Select(indexTerm => indexTerm.Label.Value).ToList() ?? [],
                    Exclusions = entity.Exclusion?.Select(exclusion => exclusion.Label.Value).ToList() ?? [],
                    Inclusions = entity.Inclusion?.Select(inclusions => inclusions.Label.Value).ToList() ?? [],
                    Url = entity.BrowserUrl,
                    CodingNote = entity.CodingNote?.Value,
                    ClassKind = entity.ClassKind,
                    Description = entity.Definition?.Value,
                    LongDescription = entity.LongDefinition?.Value,
                    HasOptionalPostCoordination = entity.PostcoordinationScale?.Any(scale => scale.RequiredPostcoordination?.ToLower() != "true") == true,
                    HasMandatoryPostCoordination = entity.PostcoordinationScale?.Any(scale => scale.RequiredPostcoordination?.ToLower() == "true") == true,
                    Score = 1.00
                }
            ];
        }
        catch (ApiException apiEx)
        {
            // Handle API exceptions (e.g., 404 Not Found, 500 Internal Server Error)
            throw new InvalidOperationException($"WHO ICD-11 API error: {apiEx.Message}", apiEx);
        }
        catch (Exception ex)
        {
            // Handle other exceptions
            throw new InvalidOperationException($"An error occurred while looking up the ICD-11 code: {ex.Message}", ex);
        }
    }

    private Task<LinearizationEntity> GetLinearizationEntity(string entityId, string? include = null)
    {
        return _whoIcd11Client.GetLinearizationEntityAsync(
            linearizationname: _options.LinearizationName,
            releaseId: _options.ReleaseId,
            id: entityId,
            include: include,
            aPI_Version: "v2",
            accept_Language: "en",
            cancellationToken: CancellationToken.None);
    }

    private async Task<string?> FindEntityIdByTitle(string code, string? title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new InvalidOperationException(
                "WHO ICD-11 entity lookup returned 404 and no title was available for fallback search.");
        }

        var searchResult = await SearchByQuery(title);
        var matchingEntity = searchResult.DestinationEntities?
            .FirstOrDefault(entity => string.Equals(entity.TheCode, code, StringComparison.OrdinalIgnoreCase))
            ?? searchResult.DestinationEntities?
                .FirstOrDefault(entity => string.Equals(entity.Title, title, StringComparison.OrdinalIgnoreCase));

        if (matchingEntity is null || string.IsNullOrWhiteSpace(matchingEntity.Id))
        {
            throw new InvalidOperationException(
                $"WHO ICD-11 search did not return an entity for code '{code}'.");
        }

        return GetEntityId(matchingEntity.Id);
    }

    private static string? GetEntityId(string? entityUri)
    {
        if (string.IsNullOrWhiteSpace(entityUri))
        {
            return null;
        }
        var segments = entityUri
            .TrimEnd('/')
            .Split('/', StringSplitOptions.RemoveEmptyEntries);

        var entityId = segments
            .Reverse()
            .FirstOrDefault(segment => segment.All(char.IsDigit)); //NOTE: return first numeric segment in the entity Uri from the end , this is the entityId to use. This handles the unspecified ICD-11 codes too, those ending with a character at the end.

        return entityId;
    }

    public async Task<SearchResultItem[]?> Search(string query)
    {
        var icd11Result = await SearchByQuery(query.ToUpper());

        return CreateSearchResultResponse(icd11Result);
    }

    private Task<ISearchResult> SearchByQuery(string query)
    {
        return _whoIcd11Client.SearchLinearizationGETAsync(
                    linearizationname: _options.LinearizationName,
                    releaseId: _options.ReleaseId,
                    q: query,
                    subtreesFilter: null,
                    subtreeFilterUsesFoundationDescendants: null,
                    includeKeywordResult: null,
                    chapterFilter: null,
                    useFlexisearch: false,
                    flatResults: false,
                    highlightingEnabled: true,
                    medicalCodingMode: true,
                    propertiesToBeSearched: null,
                    aPI_Version: "v2",
                    accept_Language: "en",
                    CancellationToken.None);
    }

    private SearchResultItem[]? CreateSearchResultResponse(ISearchResult icd11Result)
    {
        if (icd11Result == null || icd11Result.DestinationEntities?.Any() != true)
        {
            return Array.Empty<SearchResultItem>();
        }

        return icd11Result.DestinationEntities.Select(c => new SearchResultItem
        {
            Id = c.TheCode,
            Title = c.Title,
            Chapter = c.Chapter,
            ChapterTitle = GetIcd11ChapterName(c.TheCode),   
            HasMaternalChapterLink = c.HasMaternalChapterLink,
            HasPerinatalChapterLink = c.HasPerinatalChapterLink,
            HasMandatoryPostCoordination = c.PostcoordinationAvailability == PostcoordinationAvailabilityEnum._2,
            HasOptionalPostCoordination = c.PostcoordinationAvailability == PostcoordinationAvailabilityEnum._1,
            CodingNote = c.HasCodingNote ? "Coding note available" : null,           
            Url = c.Id,
            Score = c.Score
        })
        .ToArray();
    }

    /// <summary>
    /// Looks up the ICD-11 chapter title based on the chapter code. If the chapter code is not found, returns "Unknown Chapter".
    /// </summary>
    /// <param name="icd11Code"></param>
    /// <returns>ICD-11 chapter title</returns>
    /// <remarks>An overview can be seen in the ICD-11 for Mortality and Morbidity Statistics 2026-01 browser here:
    ///         https://icd.who.int/browse/2026-01/mms/en</remarks>
    private static string GetIcd11ChapterName(string icd11Code)
    {
        var chapterCode = GetIcd11ChapterCode(icd11Code);
        if (_icd11Chapters.TryGetValue(chapterCode, out var chapterName))
        {
            return chapterName;
        }

        return "Unknown Chapter";
    }

    /// <summary>
    /// The Icd-11 chapter is the numeric prefix or 'V' or 'X'
    /// 'V' Supplementary section for functioning assesments
    /// 'X' Extension codes
    /// </summary>
    /// <param name="icd11Code"></param>
    /// <returns>Icd-11 chapter if retrieved from icd11Code</returns>
    private static string GetIcd11ChapterCode(string icd11Code)
    {
        if (string.IsNullOrWhiteSpace(icd11Code))
        {
            return string.Empty;
        }

        var firstCharacter = char.ToUpperInvariant(icd11Code[0]);
        if (firstCharacter is 'V' or 'X')
        {
            return firstCharacter.ToString();
        }

        // Determine the chapter based on the first character of the ICD-11 code
        // Note that chapter 'I' and 'O' are skipped to avoid confusion with '0' and '1', so ICD-11 does not have these two chapters!
        // The chapter is determined by the first character of the ICD-11 code, which can be a letter or a digit. The mapping is as follows:
        // First character 0-10 : Chapter 01-10
        // First character 'A'-'H' : Chapter 10-17
        // First character 'J'-'N' : Chapter 18-22 (chapter 'I' skipped!)
        // First character 'P'-'S' : Chapter 23-26 (chapter 'O' skipped!)

        var letterChapter = firstCharacter switch
        {
            >= 'A' and <= 'H' => firstCharacter - 'A' + 10,
            >= 'J' and <= 'N' => firstCharacter - 'A' + 9,
            >= 'P' and <= 'S' => firstCharacter - 'A' + 8,
            _ => 0
        };

        if (letterChapter > 0)
        {
            return letterChapter.ToString("00");
        }

        string numericPrefix = new string(icd11Code.TakeWhile(char.IsDigit).ToArray());
        return numericPrefix.PadLeft(2, '0');
    }

    private string? GetIcd11ChapterNum(string num)
    {
        if (int.TryParse(num, out int chapterNum) && chapterNum >= 1 && chapterNum <= 26)
        {
            return chapterNum switch
            {
                >= 10 and <= 17 => ((char)('A' + (chapterNum - 10))).ToString(),
                >= 18 and <= 22 => ((char)('A' + (chapterNum - 9))).ToString(),
                >= 23 and <= 26 => ((char)('A' + (chapterNum - 8))).ToString(),
                _ => chapterNum.ToString("00")
            };
        }
        if (num == "V" || num == "X")
        {
            return num.ToUpper();
        }
        return null;
    }

    private static Dictionary<string, string> _icd11Chapters = new Dictionary<string, string>{
        { "01", "Certain infectious or parasitic diseases" },
        { "02", "Neoplasms" },
        { "03", "Diseases of the blood or blood-forming organs" },
        { "04", "Diseases of the immune system" },
        { "05", "Endocrine, nutritional or metabolic diseases" },
        { "06", "Mental, behavioural or neurodevelopmental disorders" },
        { "07", "Sleep-wake disorders" },
        { "08", "Diseases of the nervous system" },
        { "09", "Diseases of the visual system" },
        { "10", "Diseases of the ear or mastoid process" },
        { "11", "Diseases of the circulatory system" },
        { "12", "Diseases of the respiratory system" },
        { "13", "Diseases of the digestive system" },
        { "14", "Diseases of the skin" },
        { "15", "Diseases of the musculoskeletal system or connective tissue" },
        { "16", "Diseases of the genitourinary system" },
        { "17", "Conditions related to sexual health" },
        { "18", "Pregnancy, childbirth or the puerperium" },
        { "19", "Certain conditions originating in the perinatal period" },
        { "20", "Developmental anomalies" },
        { "21", "Symptoms, signs or clinical findings, not elsewhere classified" },
        { "22", "Injury, poisoning or certain other consequences of external causes" },
        { "23", "External causes of morbidity or mortality" },
        { "24", "Factors influencing health status or contact with health services" },
        { "25", "Codes for special purposes" },
        { "26", "Supplementary Chapter Traditional Medicine Conditions" },
        { "V", "Supplementary section for functioning assessment" },
        { "X", "Extension Codes" }
    };

}
