$(document).ready(function () {
    const shipmentId = AppHelper.getQueryParam("id") || AppHelper.getIdFromPath();

    if (shipmentId) {

        LoadShipmentById(shipmentId); // تستدعي الـ API وتملأ الفورم
    }
});



function LoadShipmentById(id) {
    ShipmentService.GetById(
        id,
        function (response) {
            const shipment = response?.Data;
            if (!response?.Success || !shipment) {
                const message = response?.Message || "Shipment was not found.";
                console.error("Unable to load shipment:", response);
                alert(message);
                return;
            }

            ShipmentService.FillShipmentForm(shipment);

        },
        function (error) {
            console.error("API Error", error);
            alert(error?.responseJSON?.Message || "فشل في تحميل بيانات الشحنة");
        }
    );
}
