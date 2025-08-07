$(document).ready(function () {
  const userStr = localStorage.getItem("loggedUser");

  // Logout button logic
  $("#logoutBtn").on("click", function () {
    localStorage.removeItem("loggedUser");
    window.location.href = "login.html";
  });

  if (!userStr) {
    window.location.href = "login.html"; // ← תיקון כאן
    return;
  }

  const user = JSON.parse(userStr);
  $("#greeting").text(`Welcome, ${user.fullName}!`);

  // הצגת כפתור Admin אם המשתמש הוא מנהל
  if (user.isAdmin) {
    $("#adminArea").append(`
      <a href="admin.html" class="btn btn-outline-warning">Go to Admin Dashboard</a>
    `);
  }

  // שליפת 3 המוצרים הכי נמכרים
  $.ajax({
    url: "https://proj.ruppin.ac.il/cgroup78/prod/api/product/top3",
    method: "GET",
    success: function (products) {
      const ranks = ["🥇 1st Place", "🥈 2nd Place", "🥉 3rd Place"];

      products.forEach((p, index) => {
        $("#topProducts").append(`
      <div class="col-md-3 card bg-dark text-white p-3">
        <h5 class="text-warning">${ranks[index]}</h5>
        <img src="${p.imageUrl}" class="card-img-top mb-2" alt="${
          p.name
        }" style="height:200px; object-fit:cover;">
        <h5>${p.name}</h5>
        <p>${p.description}</p>
        <strong>$${p.price.toFixed(2)}</strong>
      </div>
    `);
      });

      console.log("Top products loaded successfully", products);
    },

    error: function () {
      $("#topProducts").html(
        "<p class='text-danger'>Unable to load products.</p>"
      );
    },
  });
});
