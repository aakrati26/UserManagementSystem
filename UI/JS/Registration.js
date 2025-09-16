 const baseURL = "http://localhost:5197";

const form = document.getElementById("registration_form");

form.addEventListener("submit", function (e) {
  e.preventDefault(); // form submit 

  let isValid = true;

  // Text Fields Validation
  if (document.getElementById("fullname").value.trim() === "") {
    document.getElementById("error-fullname").style.display = "block";
    isValid = false;
  } else {
    document.getElementById("error-fullname").style.display = "none";
  }

  if (document.getElementById("email").value.trim() === "") {
    document.getElementById("error-email").style.display = "block";
    isValid = false;
  } else {
    document.getElementById("error-email").style.display = "none";
  }

  if (document.getElementById("username").value.trim() === "") {
    document.getElementById("error-username").style.display = "block";
    isValid = false;
  } else {
    document.getElementById("error-username").style.display = "none";
  }

  if (document.getElementById("password").value.trim() === "") {
    document.getElementById("error-password").style.display = "block";
    isValid = false;
  } else {
    document.getElementById("error-password").style.display = "none";
  }

  if (document.getElementById("DOB").value.trim() === "") {
    document.getElementById("error-DOB").style.display = "block";
    isValid = false;
  } else {
    document.getElementById("error-DOB").style.display = "none";
  }

  if (document.getElementById("contact").value.trim() === "") {
    document.getElementById("error-contact_number").style.display = "block";
    isValid = false;
  } else {
    document.getElementById("error-contact_number").style.display = "none";
  }


  // Dropdown Validation
  if (document.getElementById("nationality").value === "") {
    document.getElementById("error-nationality").style.display = "block";
    isValid = false;
  } else {
    document.getElementById("error-nationality").style.display = "none";
  }

  if (document.getElementById("country").value === "") {
    document.getElementById("error-country").style.display = "block";
    isValid = false;
  } else {
    document.getElementById("error-country").style.display = "none";
  }

  if (document.getElementById("city").value === "") {
    document.getElementById("error-city").style.display = "block";
    isValid = false;
  } else {
    document.getElementById("error-city").style.display = "none";
  }

  // Gender (Radio) Validation
  let genderSelected = document.querySelector('input[name="gender"]:checked');
  if (!genderSelected) {
    document.getElementById("error-gender").style.display = "block";
    isValid = false;
  } else {
    document.getElementById("error-gender").style.display = "none";
  }

  // Language (Checkbox) Validation
  let langSelected = document.querySelectorAll('input[name="language"]:checked');
  if (langSelected.length === 0) {
    document.getElementById("error-LK").style.display = "block";
    isValid = false;
  } else {
    document.getElementById("error-LK").style.display = "none";
  }

  // File Validation
  if (document.getElementById("file").value === "") {
    document.getElementById("error-file").style.display = "block";
    isValid = false;
  } else {
    document.getElementById("error-file").style.display = "none";
  }

  // Submit message if valid
  if (isValid) {
    
    //Save user details using API
    // Extract gender (radio buttons)
    const genderValue = document.querySelector('input[name="gender"]:checked');
    const gender = genderValue ? (genderValue.value === "Male" ? 1 : genderValue.value === "Female" ? 2 : 3) : null;

    // Extract languages known (checkboxes)
    const languageCheckboxes = document.querySelectorAll('input[name="language"]:checked');

    const languagesKnown = Array.from(languageCheckboxes).map(lang => {
        switch (lang.value) {
            case "English": return 1;
            case "Hindi": return 2;
            case "Marathi": return 3;
            default: return null;
        }
    }).filter(id => id !== null);

     // Dropdown IDs
    const nationalityId = parseInt(document.getElementById("nationality").value);
    const countryId = parseInt(document.getElementById("country").value);
    const cityId = parseInt(document.getElementById("city").value);

    // Get file path (Note: browser only provides fake path, usually not useful for server)
    const photoInput = document.getElementById("file");
    const photoFilePath = photoInput.value; // Browser security blocks full path

    const payload = {
        fullName: document.getElementById("fullname").value,
        email: document.getElementById("email").value,
        username: document.getElementById("username").value,
        password: document.getElementById("password").value,
        dateOfBirth: new Date(document.getElementById("DOB").value).toISOString(),
        contactNumber: document.getElementById("contact").value,
        address: document.getElementById("address").value,
        nationalityId: document.getElementById("nationality").value , 
        countryId:  document.getElementById("country").value,     
        cityId: document.getElementById("city").value,        
        gender: gender,
        profession: document.getElementById("profession").value,
        photoFilePath: photoFilePath,  // Note: might need to upload file separately
        aboutYourself: document.getElementById("about").value,
        languagesKnown: languagesKnown
    };

//Post API
    
    fetch(baseURL + "/api/User/", {
        method: "POST",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify(payload)
    })
    .then(response => {
        if (!response.ok) {
            return response.json().then(err => { throw err; });
        }
        return response.json();
    })
    .then(data => {

       showPopupMessage("Success", "User registered successfully!", true);

        document.getElementById("registration_form").reset();
    })
    .catch(error => {
        showPopupMessage("Error", "Failed to register user." + error, false);
    });
}
else
  {
     showPopupMessage("Error", "Please enter values for required fields", false);
  }

});


//Dropdown API call

 
// document.addEventListener("DOMContentLoaded", function () {
//     loadNationalities();
//     loadCountries();

//     // When Country changes → load cities
//     document.getElementById("country").addEventListener("change", function () {
//         const selectedCountryId = this.value;

//         if (!selectedCountryId || selectedCountryId === "") {
//             console.warn("Invalid or empty country ID selected.");
//             document.getElementById("city").innerHTML = "<option value=''>--Select--</option>";
//             return;
//         }

//         loadCities(selectedCountryId);
//     });
// });

 
// // ---------------- Dropdown API Calls ----------------
 
// function loadNationalities() {
//     fetch(baseURL + "/api/Location/Nationalities")
//         .then(response => response.json())
//         .then(data => {
//             let dropdown = document.getElementById("nationality");
//             dropdown.innerHTML = "<option value=''>--Select--</option>";
//             data.forEach(item => {
//                 let option = document.createElement("option");
//                 option.value = item.nationalityId;
//                 option.textContent = item.nationalityName;
//                 dropdown.appendChild(option);
//             });
//         })
//         .catch(error => console.error("Error loading nationalities:", error));
// }
 
// function loadCountries() {
//     fetch(baseURL + "/api/Location/Countries")
//         .then(response => response.json())
//         .then(data => {
//             let dropdown = document.getElementById("country");
//             dropdown.innerHTML = "<option value=''>--Select--</option>";
//             data.forEach(item => {
//                 let option = document.createElement("option");
//                 option.value = item.countryId;
//                 option.textContent = item.countryName;
//                 dropdown.appendChild(option);
//             });
//         })
//         .catch(error => console.error("Error loading countries:", error));
// }
 
// // function loadStates(countryId) {
// //     fetch(baseURL + "/api/user/StateList/" + countryId)
// //         .then(response => response.json())
// //         .then(data => {
// //             let dropdown = document.getElementById("state");
// //             dropdown.innerHTML = "<option value=''>--Select--</option>";
// //             data.forEach(item => {
// //                 let option = document.createElement("option");
// //                 option.value = item.stateId;
// //                 option.textContent = item.stateName;
// //                 dropdown.appendChild(option);
// //             });
// //         })
// //         .catch(error => console.error("Error loading states:", error));
// // }
 

// function loadCities(countryId) {
//     fetch(baseURL + "/api/Location/cities/" + countryId)
//         .then(response => {
//             if (!response.ok) throw new Error("API error: " + response.status);
//             return response.json();
//         })
//         .then(data => {
//             if (!Array.isArray(data)) {
//                 throw new Error("Expected array of cities but got: " + JSON.stringify(data));
//             }

//             let dropdown = document.getElementById("city");
//             dropdown.innerHTML = "<option value=''>--Select--</option>";
//             data.forEach(item => {
//                 let option = document.createElement("option");
//                 option.value = item.cityID;   // ✅ Use correct property from API
//                 option.textContent = item.cityName;
//                 dropdown.appendChild(option);
//             });
//         })
//         .catch(error => {
//             console.error("Error loading cities:", error);
//         });
// }


// ---------------- Dropdown API Calls ----------------

document.addEventListener("DOMContentLoaded", function () {
    loadNationalities();
    loadCountries();

    // When Country changes → load cities
    document.getElementById("country").addEventListener("change", function () {
        const selectedCountryId = this.value;

        if (!selectedCountryId || selectedCountryId === "") {
            console.warn("Invalid or empty country ID selected.");
            document.getElementById("city").innerHTML = "<option value=''>--Select--</option>";
            return;
        }

        loadCities(selectedCountryId);
    });
});

// ---------------- Dropdown API Calls ----------------

function loadNationalities() {
    fetch(baseURL + "/api/Location/Nationalities")
        .then(response => response.json())
        .then(data => {
            let dropdown = document.getElementById("nationality");
            dropdown.innerHTML = "<option value=''>--Select--</option>";
            data.forEach(item => {
                let option = document.createElement("option");
                option.value = item.nationalityId;
                option.textContent = item.nationalityName;
                dropdown.appendChild(option);
            });
        })
        .catch(error => console.error("Error loading nationalities:", error));
}

function loadCountries() {
    fetch(baseURL + "/api/Location/Countries")
        .then(response => response.json())
        .then(data => {
            let dropdown = document.getElementById("country");
            dropdown.innerHTML = "<option value=''>--Select--</option>";
            data.forEach(item => {
                // Use countryID as per your API response
                let option = document.createElement("option");
                option.value = item.countryID;  
                option.textContent = item.countryName;
                dropdown.appendChild(option);
            });
        })
        .catch(error => console.error("Error loading countries:", error));
}

function loadCities(countryId) {
    fetch(baseURL + "/api/Location/cities/" + countryId)
        .then(response => {
            if (!response.ok) throw new Error("API error: " + response.status);
            return response.json();
        })
        .then(data => {
            if (!Array.isArray(data)) {
                throw new Error("Expected array of cities but got: " + JSON.stringify(data));
            }

            let dropdown = document.getElementById("city");
            dropdown.innerHTML = "<option value=''>--Select--</option>";
            data.forEach(item => {
                // Use cityID as per your API response
                let option = document.createElement("option");
                option.value = item.cityID;
                option.textContent = item.cityName;
                dropdown.appendChild(option);
            });
        })
        .catch(error => {
            console.error("Error loading cities:", error);
        });
}


 