$(function () {
    const $search = $("#productSearch");

    $search.on("input", function () {
        const query = $(this).val().toString().toLowerCase().trim();

        $(".product-row").each(function () {
            const productName = $(this).data("product-name").toString();
            $(this).toggle(productName.includes(query));
        });
    });

    $("#Price").on("input", function () {
        this.value = this.value.replace(/\D/g, "");
    });
});
