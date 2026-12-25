
# Icd11.Csharp

This repository contains a Blazor WASM client in the _Icd11.CSharp.Api_ and
a Minimal API in the Icd11.Csharp.Api. The client and API uses the WHO Icd-11
API.

An API reference can be found at the Swagger page here:<br>
[ICD-API International Classification of Diseases (ICD) Swagger page](https://id.who.int/swagger/index.html)

ICD-11 is the 11th revision of the International Classification of Diseases (ICD),
a global standard for reporting diseases and health conditions. 
It is maintained by the World Health Organization (WHO).

## Run locally

The API uses the ASP.NET Core HTTPS development certificate on port `9130`.
The Blazor WASM client uses HTTPS on port `9194` and calls the API at:

```text
https://localhost:9130
```

In Visual Studio, start the `New Profile` solution launch profile. Alternatively,
start the projects in separate PowerShell terminals:

```powershell
dotnet run --project .\Icd11.Csharp.Api\Icd11.Csharp.Api.csproj --launch-profile https
dotnet run --project .\Icd11.Csharp.BlazorWasm.Client\Icd11.Csharp.BlazorWasm.Client.csproj --launch-profile https
```

Open the client at `https://localhost:9194`. The API Swagger UI is available at
`https://localhost:9130/swagger/index.html`.

## Configure ICD-11 API credentials

The API reads the ICD-11 `ClientId` and `ClientSecret` from ASP.NET Core user
secrets. Do not add these values to `appsettings.json` or commit them to the
repository.

The API obtains OAuth tokens from the current WHO endpoint:

```text
https://icdaccessmanagement.who.int/connect/token
```

First register an ICD-11 API account at the WHO registration page:

<https://icd.who.int/icdapi>

Then, from the repository root, set the credentials for the API project:

```powershell
dotnet user-secrets set "Icd11:ClientId" "your-client-id" --project .\Icd11.Csharp.Api\Icd11.Csharp.Api.csproj
dotnet user-secrets set "Icd11:ClientSecret" "your-client-secret" --project .\Icd11.Csharp.Api\Icd11.Csharp.Api.csproj
dotnet user-secrets set "Icd11:TokenEndpoint" "https://icdaccessmanagement.who.int/connect/token" --project .\Icd11.Csharp.Api\Icd11.Csharp.Api.csproj
dotnet user-secrets set "Icd11:Icd11ApiEndpoint" "https://id.who.int/icd/release/11/2023-02/mms" --project .\Icd11.Csharp.Api\Icd11.Csharp.Api.csproj
```

To run the integration tests for the API, repeat the process for the `Icd11.Csharp.Api.Tests` project,
but CHDIR into the Test project and adjust the csproj argument in the --project argument shown in the commands above.

This can also be done from VS 2026 choosing the API project and then the option _Manage User Secrets_
This opens up a `secrets.json` file

Please note that this file resides on your computer hard drive here:
`%APPDATA%\Microsoft\UserSecrets\<UserSecretsId>\secrets.json`

As such, it has to be repeated in case you switch to other PC and re-entered into your `secrets.json` file for the , if you are not 
using a _roaming profile_ .

The API fails during startup with a clear error if either value is missing.

When using Visual Studio 2026, run the app as a normal (non-administrator)
user. The trusted development certificate works correctly with the regular
user profile; launching Visual Studio as administrator can cause Chrome to see
a different, untrusted API certificate.

## Fix local HTTPS certificate errors

Run the certificate setup script from the repository root:

```powershell
.\scripts\Setup-DevCertificate.ps1
```

If Chrome still reports `NET::ERR_CERT_AUTHORITY_INVALID`, stop the running
projects, close all Chrome windows, and recreate the development certificate:

```powershell
.\scripts\Setup-DevCertificate.ps1 -Reset
```

Start the projects again and use `localhost` exactly; do not replace it with
`127.0.0.1`. The `-Reset` option removes ASP.NET Core development certificates
from the current user's certificate store and creates a fresh trusted one.



