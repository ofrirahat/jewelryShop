const apiBase = "https://proj.ruppin.ac.il/cgroup78/prod/api/user"; // adjust if needed

$(document).ready(function () {
  console.log("Login.js loaded successfully");

  // ------------------ LOGIN ------------------
  $("#loginForm").on("submit", function (e) {
    e.preventDefault();

    const email = $("#loginEmail").val();
    const password = $("#loginPassword").val();

    $.ajax({
      url: `${apiBase}/login`,
      method: "POST",
      contentType: "application/json",
      data: JSON.stringify({ email, password }),
      success: function (data) {
        localStorage.setItem("loggedUser", JSON.stringify(data));
        window.location.href = "index.html";
      },
      error: function () {
        $("#loginMessage").html(
          `<p class="error">Invalid email or password</p>`
        );
      },
    });
  });

  // ------------------ REGISTER ------------------
  $("#registerForm").on("submit", function (e) {
    e.preventDefault();

    const fullName = $("#registerName").val();
    const email = $("#registerEmail").val();
    const password = $("#registerPassword").val();

    // Validate email and password
    const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
    if (!emailRegex.test(email)) {
      $("#registerMessage").html(
        `<p class="error">Please enter a valid email address.</p>`
      );
      return;
    }

    if (password.length < 6) {
      $("#registerMessage").html(
        `<p class="error">Password must be at least 6 characters long.</p>`
      );
      return;
    }

    // Proceed with registration
    $.ajax({
      url: `${apiBase}/register`,
      method: "POST",
      contentType: "application/json",
      data: JSON.stringify({ fullName, email, password, isAdmin: false }),
      success: function (data) {
        // אחרי הרשמה מוצלחת – שמור את המשתמש ועבור ל־index
        localStorage.setItem("loggedUser", JSON.stringify(data));
        window.location.href = "index.html";
      },
      error: function (xhr) {
        $("#registerMessage").html(`<p class="error">Registration failed</p>`);
      },
    });
  });
});
