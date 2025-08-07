const apiBase = "https://proj.ruppin.ac.il/cgroup78/prod/api";

$(document).ready(function () {
  const userStr = localStorage.getItem("loggedUser");
  if (!userStr) {
    window.location.href = "login.html";
    return;
  }

  const user = JSON.parse(userStr);

  // Logout
  $("#logoutBtn").on("click", function () {
    localStorage.removeItem("loggedUser");
    localStorage.removeItem("cart");
    window.location.href = "login.html";
  });

  // Load all products
  $.ajax({
    url: `${apiBase}/product`,
    method: "GET",
    success: function (products) {
      products.forEach((p) => {
        $("#productsContainer").append(`
          <div class="col-md-3 card bg-dark text-white p-3">
            <img src="${p.imageUrl}" class="card-img-top mb-2" alt="${
          p.name
        }" style="height:200px; object-fit:cover;">
            <h5>${p.name}</h5>
            <p>${p.description}</p>
            <strong>$${p.price.toFixed(2)}</strong>
            <button class="btn btn-outline-warning mt-2 addToCartBtn"
              data-id="${p.productId}"
              data-name="${p.name}"
              data-price="${p.price}"
              data-image="${p.imageUrl}">Add to Cart</button>
          </div>
        `);
      });
    },
    error: function () {
      $("#productsContainer").html(
        "<p class='text-danger'>Unable to load products.</p>"
      );
    },
  });

  // Add to cart handler
  $(document).on("click", ".addToCartBtn", function () {
    const productId = $(this).data("id");
    const name = $(this).data("name");

    console.log("Sending to server:", {
      userId: user.userId,
      productId: productId,
      quantity: 1,
    });

    $.ajax({
      url: `${apiBase}/cart/add`,
      method: "POST",
      contentType: "application/json",
      data: JSON.stringify({
        userId: user.userId,
        productId: productId,
        quantity: 1,
      }),
      success: function () {
        alert(`${name} added to cart.`);
      },
      error: function () {
        alert("Failed to sync cart with server.");
      },
    });
  });

  // Navigate to cart page
  $("#checkoutBtn").on("click", function () {
    window.location.href = "cart.html";
  });
});
