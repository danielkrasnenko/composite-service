# Composite Service

## Getting started

- Create `appsettings.Development.json` file and paste it into `CompositeService.Web` project. Then add the following content into it.
```
{
  "JwtAuth": {
    "AccessTokenExpirationInSeconds": 36000,
    "PublicKeyHexStr": "<GENERATED PUBLIC KEY AND CONVERTED to HEX STRING>"
  },
  "Logging": {
    "LogLevel": {
      "Microsoft.Hosting.Lifetime": "Information"
    }
  },
  "Serilog": {
    "Using": [
      "Serilog.Sinks.Console"
    ],
    "MinimumLevel": {
      "Default": "Information"
    },
    "WriteTo": [
      {
        "Name": "Console"
      }
    ]
  }
}
```