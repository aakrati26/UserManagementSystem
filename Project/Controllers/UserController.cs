using API_PractiseProject.Database;
using API_PractiseProject.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API_PractiseProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly DatabaseOperations DBOperations;

        public UserController()
        {
            //varibale/object intialization... DBOperation .
            DBOperations = new DatabaseOperations();

        }

        [HttpPost]
        public bool PostUser(Users userdata)
        {
            try
            {
                DBOperations.CreateUser(userdata);

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        [HttpGet]
        public List<UserDetail> GetUser()
        {
            try
            {
                var userDetailList = DBOperations.GetAllUserDetails();

                return userDetailList;
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        [HttpGet("{userId}")]
        public UserDetail GetUser(int userId)
        {
            try
            {
                var userDetail = DBOperations.GetUserDetailsById(userId);


                return userDetail;

            }
            catch (Exception ex)
            {
                return null;
            }
        }

        [HttpDelete("{userId}")]
        public bool DeleteUser(int userId)
        {
            try
            {
                var isDeleted = DBOperations.DeleteUserById(userId);

                return isDeleted;

            }
            catch (Exception ex)
            {
                return false;
            }
        }


        [HttpPut("{userId}")]
        public bool PutUser(Users userdata, int userId)
        {
            try
            {
                DBOperations.UpdateUser(userdata, userId);

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

    }
}

