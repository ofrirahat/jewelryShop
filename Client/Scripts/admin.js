const apiBase = "https://proj.ruppin.ac.il/cgroup78/prod/api";
const uploadUrl = "https://proj.ruppin.ac.il/cgroup78/prod/uploadedFiles";

$(document).ready(function () {
  const userStr = localStorage.getItem("loggedUser");
  if (!userStr) {
    window.location.href = "login.html";
    return;
  }

  const user = JSON.parse(userStr);
  if (!user.isAdmin) {
    window.location.href = "index.html";
    return;
  }

  // טען מוצרים
  loadProducts();

  function loadProducts() {
    $("#productsContainer").empty();

    $.ajax({
      url: `${apiBase}/product`,
      method: "GET",
      success: function (products) {
        products.forEach((p) => {
          $("#productsContainer").append(`
            <div class="col-md-3 card bg-dark text-white p-3">
              <img src="${
                p.imageUrl
              }" class="card-img-top mb-2" style="height:200px; object-fit:cover;" />
              <h5>${p.name}</h5>
              <p>${p.description}</p>
              <strong>$${p.price.toFixed(2)}</strong>
              <div class="mt-2">
                <button class="btn btn-sm btn-warning me-2 editBtn" data-id="${
                  p.productId
                }">Edit</button>
                <button class="btn btn-sm btn-danger deleteBtn" data-id="${
                  p.productId
                }">Delete</button>
              </div>
            </div>
          `);
        });
      },
      error: function () {
        $("#productsContainer").html(
          "<p class='text-danger'>Failed to load products.</p>"
        );
      },
    });
  }

  // פתיחת מודל להוספה
  $("#addProductBtn").on("click", function () {
    $("#productModalTitle").text("Add Product");
    $("#productForm")[0].reset();
    $("#productId").val("");
  });

  // עריכת מוצר
  $(document).on("click", ".editBtn", function () {
    const id = $(this).data("id");

    $.ajax({
      url: `${apiBase}/product/${id}`,
      method: "GET",
      success: function (product) {
        $("#productModalTitle").text("Edit Product");
        $("#productId").val(product.productId);
        $("#productName").val(product.name);
        $("#productDescription").val(product.description);
        $("#productPrice").val(product.price);
        $("#productImageUrl").val(product.imageUrl);
        new bootstrap.Modal($("#productModal")).show();
      },
    });
  });

  // מחיקת מוצר
  $(document).on("click", ".deleteBtn", function () {
    const id = $(this).data("id");
    if (confirm("Are you sure you want to delete this product?")) {
      $.ajax({
        url: `${apiBase}/product/${id}`,
        method: "DELETE",
        success: function () {
          loadProducts();
        },
      });
    }
  });

  // שמירה (הוספה/עדכון)
  $("#productForm").on("submit", function (e) {
    e.preventDefault();

    const id = $("#productId").val();
    const name = $("#productName").val();
    const description = $("#productDescription").val();
    const price = parseFloat($("#productPrice").val());
    const file = $("#imageUpload")[0].files[0];
    const manualUrl = $("#productImageUrl").val();

    const submitProduct = (imageUrlToUse) => {
      const product = {
        name,
        description,
        price,
        imageUrl: imageUrlToUse,
      };
      if (id) product.productId = parseInt(id);

      const method = id ? "PUT" : "POST";
      const url = id ? `${apiBase}/product/${id}` : `${apiBase}/product`;

      $.ajax({
        url,
        method,
        contentType: "application/json",
        data: JSON.stringify(product),
        success: function () {
          bootstrap.Modal.getInstance(
            document.getElementById("productModal")
          ).hide();
          loadProducts();
        },
        error: function () {
          alert("Error saving product.");
        },
      });
    };

    if (file) {
      const formData = new FormData();
      formData.append("files", file);

      $.ajax({
        url: `${apiBase}/upload`,
        method: "POST",
        processData: false,
        contentType: false,
        data: formData,
        success: function (res) {
          const filename = res[0];
          const imageUrl = `${uploadUrl}/${filename}`;
          submitProduct(imageUrl);
        },
        error: function () {
          alert("Image upload failed.");
        },
      });
    } else {
      if (!manualUrl) {
        alert("Please provide an image URL or upload a file.");
        return;
      }
      submitProduct(manualUrl);
    }
  });

  // Logout
  $("#logoutBtn").on("click", function () {
    localStorage.removeItem("loggedUser");
    localStorage.removeItem("cart");
    window.location.href = "login.html";
  });
});
