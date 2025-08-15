using Microsoft.AspNetCore.Mvc;
using System.Reflection;
using workshop.wwwapi.Data;
using workshop.wwwapi.Models;
using workshop.wwwapi.Repository;

namespace workshop.wwwapi.Endpoints
{
    public static class BandEndpoints
    {

        public static void ConfigureBand(this WebApplication app)
        {
            var bands = app.MapGroup("bands");

            bands.MapGet("/", GetBands);
            //bands.MapPost("/", AddBand);
            bands.MapDelete("/{id}", Delete);
            //bands.MapPut("/{id}", Update);

        }
        [ProducesResponseType(StatusCodes.Status200OK)]
        public static async Task<IResult> GetBands(IRepository repository)
        {
            var results = repository.Get();
            return TypedResults.Ok(results);
        }
        [ProducesResponseType(StatusCodes.Status200OK)]
        

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public static async Task<IResult> Delete(IRepository repository, int id)
        {
            var results = repository.Delete(id);
            return results is not null ? TypedResults.Ok(results) : TypedResults.NotFound();

        }


       
       


    }
}












/*
 app.MapPost("bands", (Band band) =>
            {
                BandDataStore.AddBand(band);
                return band;
            });
*/