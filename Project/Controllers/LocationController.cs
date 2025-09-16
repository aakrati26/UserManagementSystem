using API_PractiseProject.Database;
using API_PractiseProject.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API_PractiseProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LocationController : ControllerBase
    {
        private readonly DatabaseOperations DBOperations;

        public LocationController()

        {
            //varibale/object intialization... DBOperation .
            DBOperations = new DatabaseOperations();
        }

        [HttpGet("Nationalities")]
        public List<Nationality> GetNationalities()
        {
            try
            {
                return DBOperations.GetAllNationalities();
            }
            catch (Exception ex)
            {
                return null;
            }
           
        }

        [HttpGet("Countries")]
        public List<Country> GetCountries()
        {
            try
            {
                return DBOperations.GetAllCountries();
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        [HttpGet("cities/{countryId}")]
        public List<City> GetCitiesByCountryId(int countryId)
        {
            try
            {
                return DBOperations.GetCitiesByCountryId(countryId);
            }
            catch (Exception ex)
            {
                return null;
            }
        }

    }
}
