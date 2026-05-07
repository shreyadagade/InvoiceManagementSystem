
const AddNewProduct = () => {
    $("#productmodal").modal("show");    
}

const FetchProducts = async () => {

    const response = await fetch("/Product/GetProducts");
    var products = await response.json();

    var data = "";

    products.forEach(function (d,k) {
        data += "<tr><td>" + (k + 1) + "</td><td>" + d.productName + "</td><td>" + d.rate + "</td><td>" + d.gst + "</td><td>" + d.stockQuantity + "</td><td><input type='button' value='View' class='btn btn-info btn-sm' onclick='ViewProduct(" + d.productId + ")'/> &nbsp; <input type='button' value='Delete' class='btn btn-danger btn-sm' onclick='DeleteProduct(" + d.productId + ")'/></td></tr>";
    });

document.getElementById("tbldata").innerHTML = data;
}

FetchProducts();

const SubmitData = async () => {
    var pname = document.getElementById("txtproduct_name").value;
    var rate = document.getElementById("txtrate").value;
    var gst = document.getElementById("txtgst").value;
    var stock = document.getElementById("txtstock").value;

    var st = { "ProductName": pname, "Rate": rate, "Gst": gst, "StockQuantity": stock };
    const response = await fetch("/Product/AddProducts", {
        method: "post",
        body: JSON.stringify(st),
        headers: {
            "content-type": "application/json"
        }
    });
    const msg = await response.text();
    alert(msg);
    ClearData();
    $("#productmodal").modal("hide");
    FetchProducts();
}

const ViewProduct = async(id) => {

    const response = await fetch("/Product/GetProduct/" + id);
    const p = await response.json();

    document.getElementById("txtproduct_id").value = p.productId;
    document.getElementById("txtproduct_name").value = p.productName;
    document.getElementById("txtrate").value = p.rate;
    document.getElementById("txtgst").value = p.gst;
    document.getElementById("txtstock").value = p.stockQuantity;
    document.getElementById("btnsubmit").setAttribute("hidden", "hidden");
    document.getElementById("btnupdate").removeAttribute("hidden");
    $("#productmodal").modal("show");

}

const UpdateData = async () => {
    var pid = document.getElementById("txtproduct_id").value;
    var pname = document.getElementById("txtproduct_name").value;
    var rate = document.getElementById("txtrate").value;
    var gst = document.getElementById("txtgst").value;
    var stock = document.getElementById("txtstock").value;

    var st = { "ProductId": pid, "ProductName": pname, "Rate": rate, "Gst": gst, "StockQuantity": stock };

    const response = await fetch("/Product/UpdateProduct", {
        method: "post",
        body: JSON.stringify(st),
        headers: {
            "content-type": "application/json"
        }
    });
    const msg = await response.text();
    alert(msg);
    ClearData();
    $("#productmodal").modal("hide");
    FetchProducts();
}

const DeleteProduct = async (id) => {
    if (confirm("really want to delete?"))
    {
        const response = await fetch("/Product/DeleteProduct/" + id, {
            method: "post",
            headers: {
                "content-type": "application/json"
            }
        });
        const msg = await response.text();
        alert(msg);
        FetchProducts();
    }
}

const ClearData = () => {
    document.getElementById("txtproduct_id").value = "";
    document.getElementById("txtproduct_name").value = "";
    document.getElementById("txtrate").value = "";
    document.getElementById("txtgst").value = "";
    document.getElementById("txtstock").value = "";
    document.getElementById("btnsubmit").removeAttribute("hidden");
    document.getElementById("btnupdate").setAttribute("hidden", "hidden");
    $("#productmodal").modal("hide");
}
ClearData();


