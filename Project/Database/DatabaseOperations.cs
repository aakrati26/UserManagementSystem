using API_PractiseProject.Models;
using Microsoft.Data.SqlClient;


namespace API_PractiseProject.Database
{
    public class DatabaseOperations
    {
        // string connectionString =
        //"Server=AAA;Database=API_PractiseProject;Trusted_Connection=True;Encrypt=True;MultipleActiveResultSets=true";
        string connectionString = "Server=AAA;Database=API_PractiseProject;Trusted_Connection=True;Encrypt=True;TrustServerCertificate=True;MultipleActiveResultSets=true";

        public void CreateUser(Users user)
        {
            using (SqlConnection databaseConnection = new SqlConnection(connectionString))
            {
                string query = @"INSERT INTO Users 
                                   (FullName, Email, Username, Password, DateOfBirth, ContactNumber, Address, NationalityId, CountryId, 
                                    CityId, Gender, Profession, PhotoFilePath, AboutYourself) 
                                VALUES 
                                    (@FullName, @Email, @Username, @Password, @DateOfBirth, @ContactNumber, @Address, @NationalityId, @CountryId,
                                    @CityId, @Gender, @Profession, @PhotoFilePath, @AboutYourself);
                                    
                                   SELECT SCOPE_IDENTITY();";

                using (SqlCommand cmd = new SqlCommand(query, databaseConnection))
                {
                    cmd.Parameters.AddWithValue("@FullName", user.FullName);
                    cmd.Parameters.AddWithValue("@Email", user.Email);
                    cmd.Parameters.AddWithValue("@Username", user.Username);
                    cmd.Parameters.AddWithValue("@Password", user.Password);
                    cmd.Parameters.AddWithValue("@DateOfBirth", user.DateOfBirth);
                    cmd.Parameters.AddWithValue("@ContactNumber", user.ContactNumber);
                    cmd.Parameters.AddWithValue("@Address", user.Address ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@NationalityId", user.NationalityId);
                    cmd.Parameters.AddWithValue("@CountryId", user.CountryId);
                    cmd.Parameters.AddWithValue("@CityId", user.CityId);
                    cmd.Parameters.AddWithValue("@Gender", user.Gender);
                    cmd.Parameters.AddWithValue("@Profession", user.Profession ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@PhotoFilePath", user.PhotoFilePath);
                    cmd.Parameters.AddWithValue("@AboutYourself", user.AboutYourself ?? (object)DBNull.Value);

                    databaseConnection.Open();

                    var excuteQuery = cmd.ExecuteScalar();

                    int userId = Convert.ToInt32(excuteQuery);

                    if (user.LanguagesKnown != null && user.LanguagesKnown.Count > 0)
                    {
                        foreach (int languageId in user.LanguagesKnown)
                        {
                            string languageInsertQuery = "INSERT INTO LanguageKnown(UserID, LanguageID) VALUES (@UserID, @LanguageID)";

                            using (SqlCommand langCmd = new SqlCommand(languageInsertQuery, databaseConnection))
                            {
                                langCmd.Parameters.AddWithValue("@UserID", userId);

                                langCmd.Parameters.AddWithValue("@LanguageID", languageId);

                                langCmd.ExecuteNonQuery();
                            }
                        }
                    }

                }

            }
        }
        public List<UserDetail> GetAllUserDetails()
        {
            List<UserDetail> userDetailList = new List<UserDetail>();

            //Create db connection 
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                //Prepare query to get the user details..
                string query = @"SELECT 
                                 u.UserID as UserId, u.FullName, u.Email, u.Username, u.[Password], u.DateOfBirth,
                                 u.ContactNumber, u.[Address],
                                 u.Gender, u.Profession, u.PhotoFilePath, u.AboutYourself,
     
                                 nat.NationalityId,
                                 nat.NationalityName,
    
                                 cont.CountryId,
                                 cont.CountryName,
     
                                cty.CityId,
                                cty.CityName                                    

                        FROM Users as u

                         INNER JOIN Nationalities as nat ON u.NationalityId = nat.NationalityId

                         INNER JOIN Countries as cont ON u.CountryId = cont.CountryId

                         INNER JOIN Cities as cty ON u.CityId = cty.CityId";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    //Open database connection
                    conn.Open();

                    //Execute query to red data from database
                    SqlDataReader reader = cmd.ExecuteReader();

                    //Open sql  reader and read the data row by row
                    while (reader.Read())
                    {
                        //Assign all user details to user object..
                        var userObj = new UserDetail();


                        userObj.Id = (int)reader["UserId"];
                        userObj.FullName = reader["FullName"].ToString();
                        userObj.Email = reader["Email"].ToString();
                        userObj.Username = reader["Username"].ToString();
                        userObj.Password = reader["Password"].ToString();
                        userObj.DateOfBirth = Convert.ToDateTime(reader["DateOfBirth"]);
                        userObj.ContactNumber = reader["ContactNumber"].ToString();
                        userObj.Address = reader["Address"]?.ToString();
                        userObj.Profession = reader["Profession"]?.ToString();
                        userObj.PhotoFilePath = reader["PhotoFilePath"].ToString();
                        userObj.AboutYourself = reader["AboutYourself"]?.ToString();

                        userObj.Nationality = new Nationality
                        {
                            NationalityID = (int)reader["NationalityId"],
                            NationalityName = reader["NationalityName"].ToString()
                        };

                        userObj.Country = new Country
                        {
                            CountryID = (int)reader["CountryId"],
                            CountryName = reader["CountryName"].ToString()
                        };

                        userObj.City = new City
                        {
                            CityID = (int)reader["CityId"],
                            CityName = reader["CityName"].ToString()
                        };

                        userObj.Gender = Enum.TryParse(reader["Gender"].ToString(), true, out Gender genderVal)
                                     ? genderVal : Gender.Other;

                        userObj.LanguagesKnown = new List<Languages>(); // Populated later


                        //Add user to the list
                        userDetailList.Add(userObj);


                    }

                    //Close sql  reader
                    reader.Close();


                    // Get languages for all users..

                    foreach (var user in userDetailList)
                    {
                        //SQL query to get languages
                        string langQuery = @"SELECT  ul.UserId, ul.LanguageID, lng.LanguageName

                                            FROM 
                                                LanguageKnown as ul

                                        INNER JOIN 
                                                Languages as lng ON ul.LanguageID = lng.LanguageID

                                        WHERE ul.UserId = @UserID";


                        using (SqlCommand langCmd = new SqlCommand(langQuery, conn))
                        {
                            //Get user language based on user Id
                            langCmd.Parameters.AddWithValue("@UserID", user.Id);

                            using (SqlDataReader langReader = langCmd.ExecuteReader())
                            {
                                while (langReader.Read())
                                {
                                    //Add user languages to the Users list
                                    user.LanguagesKnown.Add(new Languages
                                    {
                                        LanguageID = (int)langReader["LanguageID"],
                                        LanguageName = langReader["LanguageName"].ToString()
                                    });
                                }
                            }
                        }
                    }
                }

                return userDetailList;
            }
        }


        public UserDetail GetUserDetailsById(int userId)
        {
            UserDetail userDetails = new UserDetail();

            //Create db connection 
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                //Prepare query to get the user details..
                string query = @"
                                SELECT 
                                    u.UserID,u.FullName, u.Email, u.Username, u.[Password], u.DateOfBirth,u.ContactNumber, 
                                    u.[Address],u.Gender, u.Profession, u.PhotoFilePath,u.AboutYourself,

                                    nat.NationalityId,
                                    nat.[NationalityName],

                                    cont.CountryId,
                                    cont.[CountryName],

                                    cty.CityId,
                                    cty.[CityName]

                                FROM Users AS u

                                LEFT JOIN Nationalities AS nat ON u.NationalityID = nat.NationalityID
                                LEFT JOIN Countries AS cont ON u.CountryID = cont.CountryID
                                LEFT JOIN Cities AS cty ON u.CityID = cty.CityID AND cty.CountryID = u.CountryID

                                WHERE u.UserID = @UserID";
                //     INNER JOIN Nationalities as nat ON u.NationalityID = nat.NationalityID

                //     INNER JOIN Countries as cont ON u.CountryID = cont.CountryID

                //     INNER JOIN Cities as cty ON u.CityID = cty.CityID

                //    WHERE u.UserID = @UserID"; //apply where condition to filter user by user id

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    //Append user id
                    cmd.Parameters.AddWithValue("@UserID", userId);

                    //Open database connection
                    conn.Open();

                    //Execute query to red data from database
                    SqlDataReader reader = cmd.ExecuteReader();


                    //Return null if there is no rows found
                    if (!reader.HasRows)
                    {
                        return null;
                    }


                    //Open sql  reader and read the data row by row
                    while (reader.Read())
                    {
                        //Assign all user details to user object..
                        var userObj = new UserDetail();


                        userObj.Id = (int)reader["UserID"];
                        userObj.FullName = reader["FullName"].ToString();
                        userObj.Email = reader["Email"].ToString();
                        userObj.Username = reader["Username"].ToString();
                        userObj.Password = reader["Password"].ToString();
                        userObj.DateOfBirth = Convert.ToDateTime(reader["DateOfBirth"]);
                        userObj.ContactNumber = reader["ContactNumber"].ToString();
                        userObj.Address = reader["Address"]?.ToString();
                        userObj.Profession = reader["Profession"]?.ToString();
                        userObj.PhotoFilePath = reader["PhotoFilePath"].ToString();
                        userObj.AboutYourself = reader["AboutYourself"]?.ToString();

                        userObj.Nationality = new Nationality
                        {
                            NationalityID = (int)reader["NationalityID"],
                            NationalityName = reader["NationalityName"].ToString()
                        };

                        userObj.Country = new Country
                        {
                            CountryID = (int)reader["CountryID"],
                            CountryName = reader["CountryName"].ToString()
                        };

                        userObj.City = new City
                        {
                            CityID = (int)reader["CityID"],
                            CityName = reader["CityName"].ToString()
                        };

                        userObj.Gender = Enum.TryParse(reader["Gender"].ToString(), true, out Gender genderVal)
                                     ? genderVal : Gender.Other;

                        userObj.LanguagesKnown = new List<Languages>(); // Populated later


                        //Add user to the list
                        userDetails = userObj;


                    }

                    //Close sql  reader
                    reader.Close();


                    // Get languages for all users..
                    //SQL query to get languages
                    string langQuery = @"SELECT  ul.UserID, ul.LanguageID, lng.[LanguageName]

                                        FROM 
                                            LanguageKnown as ul

                                    INNER JOIN 
                                            Languages as lng ON ul.LanguageID = lng.LanguageID

                                    WHERE ul.UserId = @UserID";


                    using (SqlCommand langCmd = new SqlCommand(langQuery, conn))
                    {
                        //Get user language based on user Id
                        langCmd.Parameters.AddWithValue("@UserID", userDetails.Id);

                        using (SqlDataReader langReader = langCmd.ExecuteReader())
                        {
                            while (langReader.Read())
                            {
                                //Add user languages to the Users list
                                userDetails.LanguagesKnown.Add(new Languages
                                {
                                    LanguageID = (int)langReader["LanguageID"],
                                    LanguageName = langReader["LanguageName"].ToString()
                                });
                            }
                        }
                    }

                }

                return userDetails;
            }
        }



        ///
        public bool DeleteUserById(int userId)
        {
            //Connection with DB
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // Use a transaction in case of multiple deletions (e.g., child tables)
                // TCL - quries 
                using (SqlTransaction transaction = conn.BeginTransaction())
                {
                    try
                    {
                        // Delete from UserLanguages first to handle FK constraints
                        string deleteLanguagesQuery = "DELETE FROM LanguageKnown WHERE UserID = @UserID";
                        using (SqlCommand cmdLanguages = new SqlCommand(deleteLanguagesQuery, conn, transaction))
                        {
                            cmdLanguages.Parameters.AddWithValue("@UserID", userId);
                            cmdLanguages.ExecuteNonQuery();
                        }

                        // Delete the user
                        string deleteUserQuery = "DELETE FROM Users WHERE UserID = @UserID";
                        using (SqlCommand cmdUser = new SqlCommand(deleteUserQuery, conn, transaction))
                        {
                            cmdUser.Parameters.AddWithValue("@UserID", userId);
                            int rowsAffected = cmdUser.ExecuteNonQuery();

                            // Commit only if a row was deleted
                            if (rowsAffected > 0)
                            {
                                //Commit the database changes - after all quries runs sucessfully 
                                transaction.Commit();
                                return true;
                            }
                            else
                            {
                                //Undo the database operation if half execution done (example - data deleted from user language table but not from user table )
                                transaction.Rollback();

                                return false; // No user found with the given ID
                            }
                        }
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw; // Optionally, log and rethrow
                    }
                }
            }
        }


        //Update

        public void UpdateUser(Users user, int userId)
        {
            using (SqlConnection databaseConnection = new SqlConnection(connectionString))
            {
                databaseConnection.Open();

                using (SqlTransaction transaction = databaseConnection.BeginTransaction())
                {
                    try
                    {
                        // 1. Update the Users table
                        string updateUserQuery = @"
                    UPDATE Users SET 
                        FullName = @FullName,
                        Email = @Email,
                        Username = @Username,
                        Password = @Password,
                        DateOfBirth = @DateOfBirth,
                        ContactNumber = @ContactNumber,
                        Address = @Address,
                        NationalityId = @NationalityId,
                        CountryId = @CountryId,
                        CityId = @CityId,
                        Gender = @Gender,
                        Profession = @Profession,
                        PhotoFilePath = @PhotoFilePath,
                        AboutYourself = @AboutYourself
                    WHERE UserID = @UserID";

                        using (SqlCommand cmd = new SqlCommand(updateUserQuery, databaseConnection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@UserID", userId);
                            cmd.Parameters.AddWithValue("@FullName", user.FullName);
                            cmd.Parameters.AddWithValue("@Email", user.Email);
                            cmd.Parameters.AddWithValue("@Username", user.Username);
                            cmd.Parameters.AddWithValue("@Password", user.Password);
                            cmd.Parameters.AddWithValue("@DateOfBirth", user.DateOfBirth);
                            cmd.Parameters.AddWithValue("@ContactNumber", user.ContactNumber);
                            cmd.Parameters.AddWithValue("@Address", user.Address ?? (object)DBNull.Value);
                            cmd.Parameters.AddWithValue("@NationalityID", user.NationalityId);
                            cmd.Parameters.AddWithValue("@CountryID", user.CountryId);
                            cmd.Parameters.AddWithValue("@CityID", user.CityId);
                            cmd.Parameters.AddWithValue("@Gender", user.Gender);
                            cmd.Parameters.AddWithValue("@Profession", user.Profession ?? (object)DBNull.Value);
                            cmd.Parameters.AddWithValue("@PhotoFilePath", user.PhotoFilePath);
                            cmd.Parameters.AddWithValue("@AboutYourself", user.AboutYourself ?? (object)DBNull.Value);

                            cmd.ExecuteNonQuery();
                        }

                        // 2. Update UserLanguages (Delete existing, then insert new)
                        string deleteLanguagesQuery = "DELETE FROM LanguageKnown WHERE UserID = @UserID";
                        using (SqlCommand deleteCmd = new SqlCommand(deleteLanguagesQuery, databaseConnection, transaction))
                        {
                            deleteCmd.Parameters.AddWithValue("@UserID", userId);
                            deleteCmd.ExecuteNonQuery();
                        }

                        if (user.LanguagesKnown != null && user.LanguagesKnown.Count > 0)
                        {
                            foreach (int languageId in user.LanguagesKnown)
                            {
                                string insertLanguageQuery = "INSERT INTO LanguageKnown (UserID, LanguageID) VALUES (@UserID, @LanguageID)";
                                using (SqlCommand insertCmd = new SqlCommand(insertLanguageQuery, databaseConnection, transaction))
                                {
                                    insertCmd.Parameters.AddWithValue("@UserID", userId);
                                    insertCmd.Parameters.AddWithValue("@LanguageID", languageId);
                                    insertCmd.ExecuteNonQuery();
                                }
                            }
                        }

                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw; // optionally log the error
                    }
                }
            }
        }

        public List<Nationality> GetAllNationalities()
        {
            var nationalities = new List<Nationality>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT NationalityID, NationalityName FROM Nationalities", conn);
                conn.Open();

                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    nationalities.Add(new Nationality
                    {
                        NationalityID = Convert.ToInt32(reader["NationalityID"]),
                        NationalityName = reader["NationalityName"].ToString()
                    });
                }
            }

            return nationalities;
        }

        // Get All Countries
        public List<Country> GetAllCountries()
        {
            List<Country> countries = new List<Country>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT CountryId, CountryName FROM Countries", conn);
                conn.Open();

                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    countries.Add(new Country
                    {
                        CountryID = Convert.ToInt32(reader["CountryID"]),
                        CountryName = reader["CountryName"].ToString()
                    });
                }
            }

            return countries;
        }


        //get all city
        public List<City> GetCitiesByCountryId(int countryId)
        {
            List<City> cities = new List<City>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT CityID, CityName, CountryID FROM Cities WHERE CountryID = @CountryID", conn
                );
                cmd.Parameters.AddWithValue("@CountryID", countryId);
                conn.Open();

                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    cities.Add(new City
                    {
                        CityID = Convert.ToInt32(reader["CityID"]),
                        CityName = reader["CityName"].ToString(),
                        CountryID = Convert.ToInt32(reader["CountryID"])
                    });
                }
            }

            return cities;
        }
    }
}

