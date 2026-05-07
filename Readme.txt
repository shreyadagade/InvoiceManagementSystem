Create database InvoiceSystem;

use InvoiceSystem;

Create table tblcustomers
(
	customer_id int identity primary key,
	Customer_name varchar(50),
	email_address varchar(20),
	mobile_number varchar(20),
	city varchar(20)
);

Create table tblproducts
(
	product_id int identity primary key,
	product_name varchar(20),
	rate float,
	gst float,
	stock_quantity int
);

Create table tblinvoice_details
(
	invoice_id int identity primary key,
	customer_id int Constraint fk_ciid foreign key references tblcustomers(customer_id),
	invoice_date date,
	total_amount float 
);

Create table tblinvoice_products
(
	invoice_product_id int identity primary key,
	invoice_id int constraint fk_id foreign key references tblinvoice_details(invoice_id),
	product_id int constraint fk_pid foreign key references tblproducts(product_id) ,
	quantity int 
);

Create table tblinvoice_payments
(
	payment_id int identity primary key,
	invoice_id int constraint fk_iid foreign key references tblinvoice_details(invoice_id),
	payment_date date,
	payment_mode varchar(10),
	payment_amount float,
	payment_description varchar(30)
		
);

Scaffold-DbContext "Server=DESKTOP-1VL7656;Database=InvoiceSystem; Trusted_Connection=True;TrustServerCertificate=True" Microsoft.EntityFrameworkCore.SqlServer -OutputDir Models -Table tblcustomers,tblproducts,tblinvoice_details,tblinvoice_products,tblinvoice_payments -force
