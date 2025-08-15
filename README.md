# C# API Intro

## Setup

The ```.gitignore ``` is important in our webapi.  We don't want to upload certain files.  When we build our pro
## Commands

```
dotnet new sln --name workshop
dotnet new webapi --name workshop.wwwapi
dotnet sln add **/*.csproj
```
Visual studio:
```start devenv workshop.sln```
VS Code: ```code .```

## Installing Scalar/Swashbuckle

### From package manager console:

```
install-package Swashbuckle.AspNetCore
install-package Scalar.AspNetCore
```

### Update the Program.cs if statement to look like this:
```cs

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "Demo API");
    });
    app.MapScalarApiReference();
}

```

### Update the Properties/launchSettings.json to look like this:

Update both the launchBrowser and launchUrl keys
```
{
  "$schema": "https://json.schemastore.org/launchsettings.json",
  "profiles": {
    "http": {
      "commandName": "Project",
      "dotnetRunMessages": true,
      "launchBrowser": true,
      "applicationUrl": "http://localhost:5149",
      "launchUrl": "swagger",
      "environmentVariables": {
        "ASPNETCORE_ENVIRONMENT": "Development"
      }
    },
    "https": {
      "commandName": "Project",
      "dotnetRunMessages": true,
      "launchBrowser": true,
      "applicationUrl": "https://localhost:7239;http://localhost:5149",
      "launchUrl": "swagger",
      "environmentVariables": {
        "ASPNETCORE_ENVIRONMENT": "Development"
      }
    }
  }
}
```


## Models Folder

The models folder contains simple classes to represent Entities in our api application.

## Data Folder

The Data folder we place a static collection to represent our systems data.  Later we'll swap this out 

## Endpoints Folder

To keep the ```Program.cs``` tidy we've placed the Endpoints into a folder and created a static class with a static configure method.  We call this from the Program.cs to setup those endpoints.



using workshop.wwwapi.Models;

namespace workshop.wwwapi.Data
{
    public static class BandDataStore
    {
        private static List<Band> _bands = new List<Band>();


        public static void Initialize()
        {
            _bands.Add(new Band() { Id = 1, Name = "Empty Reflection", Genre = "Progressive Rock", MemberCount = 4 });
            _bands.Add(new Band() { Id = 2, Name = "Aha", Genre = "Pop", MemberCount = 3 });
            _bands.Add(new Band() { Id = 3, Name = "GnR", Genre = " Rock", MemberCount = 4 });
            _bands.Add(new Band() { Id = 4, Name = "Tinlicker", Genre = "Trance", MemberCount = 2 });
        }
        public static List<Band> GetBands()
        {
            return _bands;
        }
        public static void AddBand(Band band)
        {
            _bands.Add(band);
        }
        public static bool DeleteBandById(int id)
        {
            return _bands.RemoveAll(x => x.Id == id) > 0 ? true : false;
        }
        public static Band GetBandById(int id)
        {
            var entity = _bands.FirstOrDefault(b => b.Id == id);
            return entity;
        }
    }
}
