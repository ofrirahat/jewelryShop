const apiBase = "https://proj.ruppin.ac.il/cgroup78/prod/api";

$(document).ready(function () {
  const userStr = localStorage.getItem("loggedUser");
  if (!userStr) {
    window.location.href = "login.html";
    return;
  }

  const user = JSON.parse(userStr);
  let cart = [];

  function renderCart() {
    $("#cartItems").empty();

    if (cart.length === 0) {
      $("#cartItems").html(
        "<p class='text-center text-warning'>Your cart is empty.</p>"
      );
      $("#confirmOrderBtn").hide();
      return;
    }

    cart.forEach((item, index) => {
      $("#cartItems").append(`
        <div class="col-md-4 card bg-dark text-white p-3">
          <img src="${
            item.imageUrl || "/images/default.jpg"
          }" class="img-fluid mb-2" alt="${
        item.name
      }" style="height:200px; object-fit:cover;">
          <h5>${item.name}</h5>
          <p>Price: $${item.price.toFixed(2)}</p>
          <label for="qty-${index}">Quantity:</label>
          <input type="number" min="1" class="form-control mb-2 quantityInput" data-productid="${
            item.productId
          }" value="${item.quantity}">
          <p>Total: $${(item.price * item.quantity).toFixed(2)}</p>
          <button class="btn btn-danger removeBtn" data-productid="${
            item.productId
          }">Remove</button>
        </div>
      `);
    });

    $("#confirmOrderBtn").show();
  }

  function loadCart() {
    $.ajax({
      url: `${apiBase}/cart/${user.userId}`,
      method: "GET",
      success: function (data) {
        cart = data;
        renderCart();
      },
      error: function () {
        $("#cartItems").html("<p class='text-danger'>Failed to load cart.</p>");
        $("#confirmOrderBtn").hide();
      },
    });
  }

  loadCart();

  // שינוי כמות
  $(document).on("input", ".quantityInput", function () {
    const productId = $(this).data("productid");
    const quantity = parseInt($(this).val());

    if (quantity >= 1) {
      $.ajax({
        url: `${apiBase}/cart/update`,
        method: "PUT",
        contentType: "application/json",
        data: JSON.stringify({
          userId: user.userId,
          productId,
          quantity,
        }),
        success: function () {
          loadCart();
        },
      });
    }
  });

  // הסרה
  $(document).on("click", ".removeBtn", function () {
    const productId = $(this).data("productid");

    $.ajax({
      url: `${apiBase}/cart/${user.userId}/${productId}`,
      method: "DELETE",
      success: function () {
        loadCart();
      },
    });
  });

  // אישור הזמנה
  $("#confirmOrderBtn").on("click", function () {
    if (cart.length === 0) return;

    $.ajax({
      url: `${apiBase}/order/confirm`,
      method: "POST",
      contentType: "application/json",
      data: JSON.stringify(user.userId), // ✅ שולח מספר בלבד
      success: function (res) {
        alert("Order confirmed!");
        loadCart();
        window.location.href = "index.html"; // Redirect to home after order
      },
      error: function (xhr) {
        console.error("Server error:", xhr.responseText);
        alert("Error confirming order.");
      },
    });
  });

  // Logout
  $("#logoutBtn").on("click", function () {
    localStorage.removeItem("loggedUser");
    window.location.href = "login.html";
  });
});
