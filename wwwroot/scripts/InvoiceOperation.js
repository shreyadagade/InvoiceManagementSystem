
var product = [];
var pname = "";
var final = 0;

const FetchProducts=async()=> {

    var pid = document.getElementById("lstproducts").value;

    const response = await fetch("/Product/GetProduct/" + pid);
    const p = await response.json();
    document.getElementById("txtrate").value = p.rate;
    document.getElementById("txtgst").value = p.gst;
    document.getElementById("txtstock").value = p.stockQuantity;
    pname = p.productName;
    
}

const Total = async () => {
    var qty = Number(document.getElementById("txtquantity").value);
    var gst = Number(document.getElementById("txtgst").value);
    var rate = Number(document.getElementById("txtrate").value);

    var total = (rate + (rate * gst / 100)) * qty;

    document.getElementById("txttotal").value = total.toFixed(2);
}

const AddProduct = async() => {

    var pid = document.getElementById("lstproducts").value;
    var prate = document.getElementById("txtrate").value;
    var pgst = document.getElementById("txtgst").value;
    var psqty = document.getElementById("txtquantity").value;
    var total = document.getElementById("txttotal").value;

    var pr = { "ProductId": pid, "ProductName": pname, "Rate": prate, "Gst": pgst, "Quantity": psqty, "Total": total };
    product.push(pr);

    ClearData();
    DisplayTable();
}

const DisplayTable =()=> {

    var data = "";
    final = 0;
    product.forEach(function (d, k)
    {
        final = Number(final) + Number(d.Total);
        data += "<tr><td>" + (k + 1) + "</td><td>" + d.ProductName + "</td><td>" + d.Rate + "</td><td>" + d.Gst + "</td><td>" + d.Quantity + "</td><td>" + d.Total + "</td></tr>"
    });
    document.getElementById("tbldata").innerHTML = data;
    document.getElementById("finaltotal").innerHTML = final.toFixed(2);
}

const SubmitInvoice = async () => {
    var cid = document.getElementById("lstcustomers").value;
    var date = document.getElementById("txtdate").value;

    var st = {
        "CustomerId": cid,
        "TotalAmount": final,
        "InvoiceDate": date,
        "TblinvoiceProducts": product
    };

    const response = await fetch("/Invoice/GenerateInvoice", {
        method: "post",
        body: JSON.stringify(st),
        headers: {
            "content-type": "application/json"
        }
    });

    const msg = await response.text();
    alert(msg);
    window.location.reload();
}

ClearData = () => {

    var pname = document.getElementById("lstproducts").value = "";
    var prate = document.getElementById("txtrate").value = "";
    var pgst = document.getElementById("txtgst").value = "";
    var psqty = document.getElementById("txtstock").value = "";
    var t = document.getElementById("txttotal").value = "";
    var qty = document.getElementById("txtquantity").value = "";
}  
