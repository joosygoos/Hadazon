/*  Group components  */

Daniel Gómez Nueda	54204661D  (coordinator)

Triana Jimenez Molina  50510944T

Ignacio Belmar Estañ   48793655Y

Marta Penalva Box    48784486z

Jenny Yang A12281542

Sergio Llopis Mas 54799425Q

Álvaro Molina Martín  55175773S


-------------
/*  Description  */

Hadazon is a web application that allows users to browse, purchase, and sell a wide variety of products.
The platform aims to provide a seamless shopping experience with features such as product categories, shopping carts, secure payments, order tracking, and user reviews.

----------------
/*  Public part  */

Catalog of Products: Page that shows the available products for sale.

Filter products: Menu with filtering options to search for more specific products, categories, price ranges, etc.

Most bought products: Page that shows the best selling products.

Comment section: Page where you can see the comments on a certain product from the people that bought it.

Social Media: Links to Hadazon social media.

Compare products: Option to compare products and show their differences.

Register / Log in: Create an account or log into your account.


---------------------
/*  Public EN list  */
ENProduct: 
int: id
String:name
float: price
int: category_id
String: description
int: brand_id

ENBrand:
Int: id
String: name


ENSupplier:
Int: id
String: name
String: country

ENCategory:
Int: id
String: name

ENContact:
Int: id
string: name
Int: telephone
String: email

ENSocialMedia:
String: name
String: username
String: password

----------------------

/*  Private part  */

USER

Add products to wishlist: Option to keep a record of the user would like to buy later on.

Add products to cart:	Allows the user to add a product to a list of products that they are going to buy.

Proceed to checkout:	Page where the user can review the cart, specify a payment method and complete the purchase .

Make a comment: Allows users to share their opinion about a product.

Edit user information:	Option to change the details of the account.

View all orders: Section that shows a record of all the orders the user has made.

Return products: Page to process the return of products the user has previously bought.

---------

SUPPLIER

Management of products: allows the supplier to add, modify and delete products.

Metrics: allows to show different metrics like most sold products, number of sales, top 10 customers, most valuated products. Obviosuly from your supplier account.



---------

ADMIN

Management of suppliers: can add and delete suppliers (Only way to create a supplier).

Management of users: can access to all users and their orders, wishlists, personal data. Can also delete users account.

Creation of discount codes: can create, modify and delete discount codes.




/*  Private EN list  */

ENUser: int:id, string:name, string:password , DateTime:creationDate, ENAddress:deliveryAddress.

ENOrder int:numOrder , ENUser:client,  DateTime:orderDate

ENCart int:code, ENUser:client, List<ENProduct> products, int:totalPrice

ENReceipt int:code , int:price, List<ENProduct> products

ENAddress int:codp, string:street, int:numberStreet, string:provincia

ENOrderLine: int:id, int: totalPrice, ENOrder: order, int: amount, ENProduct: product. 

ENComment: int:id, ENUser: user, ENProduct: product.

ENWishList: int: code, ENUser: user.

ENDiscount: int: code, int: percentage

ENDeliveryMethod: int: code, ENOrder: order, ENUser: user.


---------------------
/*  Possible Improvements  */

Add subscription premium and catalog with special offers.

Flash offerts.

Notification about delivery.

Event calendar.

Double authenticator.

Direct communication between supplier and user for problems.

Help assistant: Virtual assistant that helps users with any issue they may have to improve their experience. 
