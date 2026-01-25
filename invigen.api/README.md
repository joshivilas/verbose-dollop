

# Goal
This is for learning the ASP.NET core webAPI. This is created using dotnet 10.0

## Project Descriptiion: 
To have a service which will help user to generate invoices for their customer order and track it.


# Entities
- User (owners)
- Invoice

# Attributes
- User
    - Id<PK>        :   Guid
    - FirstName     :   String[50]
    - LastName      :   String[50]
    - ShopName      :   String[70]
    - Email         :   String[100]
    - PasswordHash  :   String[256]
    - Address       :   String[250] - street,  place, 

- Invoice
    - Id<PK>            :   Guid
    - UserId<FK-User>
    - ClientName        :   String[101] -   <FirstName LastName>
    - ClientAddress     :   String[150] -   <Street, City, State>
    - TotalAmount       :   Decimal

- InvoiceItems
    - Id<FK-Invoice>    : Guid
    - ItemName          : String[100]
    - Quantity          : int
    - PricePerUnit      : Decimal
    - TotalPrice(Quantity * PricePerUnit) : Decimal


Relation
    User can create many invoices
    Invoice is linked to one user
        user:invoice :: 1:N



API Desing

    - Users - login and signup
        - POST /login
            - Reqeust:
                {
                    email,
                    password
                }
            - Response : <TBD>

        - POST /signup
            - Request:
                {
                    firstname,
                    lastname,
                    shopname,
                    email,
                    password,
                    address
                }

    - Invoices- create invoice, view invoice created by user
        - POST /invoices - Create invoice
                {
                    Header : {
                        "Autherization" : "Bearer token"
                    }
                    Body : {
                        clientname,
                        clientaddress,
                        List<Items(ItemName, Quantity, PricePerItem)> ,
                        totalAmount
                    }
                }

        - GET /invoice - Retrive all invoices
            {
                Header :{
                    "AuthZ" : token
                }
            }
        
        - GET /invoices/{id} - Retrive specific invoice
            {
                Header :{
                    "AuthZ" : token
                }
            }