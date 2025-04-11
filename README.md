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

----------

LINK TO DATABASE DIAGRAM: https://lucid.app/lucidchart/67ce8a9d-ac47-49b3-96b8-02f88e2131f7/edit?viewport_loc=-197%2C-40%2C3188%2C1580%2C0_0&invitationId=inv_6df8b9af-18d9-4f35-9d43-006a5787736c
----------------
Database diagram file is called: "Hadazon-DB-diagram.pdf" and it is located at the root of the project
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
string: name
float: price
string: description
int: stock
string: photoPath
ENBrand: brand  (FK)
ENCategory: category  (FK)
ENSize: size  (FK)
ENSupplier: supplier  (FK)

ENBrand:
Int: id
string: name
int: quality

ENCategory:
int: id
string: name
string: description

ENContact:
ENCountry: country
string: email
int: telephone

ENSocialMedia:
string: name
string: url
string: username
string: password

ENCountry:
string: name

ENSize:
char: size
string: description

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


SUPPLIER

Management of products: allows the supplier to add, modify and delete products.

Metrics: allows to show different metrics like most sold products, number of sales, top 10 customers, most valuated products. Obviosuly from your supplier account.


ADMIN

Management of suppliers: can add and delete suppliers (Only way to create a supplier).

Management of users: can access to all users and their orders, wishlists, personal data. Can also delete users account.

Creation of discount codes: can create, modify and delete discount codes.

----------

/*  Private EN list  */

ENUser:
String: email
string:name
string:password
DateTime:creationDate
ENCart: userCart  (FK)
List<ENWishlist>: wishlists  (FK)

ENSupplier:
Int: id
String: email
String: fullName
String: password

ENAdmin:
String: name
String: password

ENAddress:
int: id
string: city
string: street
int: number
int: door
int: postal_code
string: country  (FK)

ENOrder:
int:numOrder
DateTime:orderDate
float: total_price
ENUser:user  (FK)
List<ENProduct>: product_list  (FK)  -->  Each product will be an OrderLine
ENDiscount: discount_code (FK)
ENDeliveryMethod: deliveryMethod_id  (FK)

ENCart:
int:code
float:totalPrice
ENUser:user  (FK)
List<ENProduct>: product_list  (FK)

ENRating:
int:id
int: rate
string: comment
ENUser: user  (FK)
ENProduct: product  (FK)

ENWishList:
String: name
int: numProducts
List<ENProduct>: product_list  (FK)
ENUser: user  (FK)

ENDiscount:
int: code
int: percentage

ENDeliveryMethod:
int: id
string: name
string: description

---------------------
/*  Possible Improvements  */

Add subscription premium and catalog with special offers.

Flash offerts.

Notification about delivery.

Event calendar.

Double authenticator.

Direct communication between supplier and user for problems.

Help assistant: Virtual assistant that helps users with any issue they may have to improve their experience. 
