# TravelAgencyApp

TravelAgencyApp is a web-based travel agency system built with ASP.NET Core MVC.  
The system allows users to browse hotel-based travel packages, add them to a shopping cart, and book trips online.  
Admins can fully manage trips, prices, discounts, availability, and waiting lists.

---

## Technologies Used
- ASP.NET Core MVC
- Entity Framework Core
- SQL Server
- ASP.NET Identity
- Bootstrap
- HTML / CSS / JavaScript

---

## User Features
- Browse travel packages by destination, country, category, and price
- View detailed trip pages with hotel images and descriptions
- Add trips to a shopping cart
- Book trips and proceed to payment
- Join a waiting list when trips are fully booked
- View personal bookings dashboard
- Leave ratings and reviews for booked trips

---

## Admin Features
- Add, edit, and remove travel packages
- Manage trip prices and temporary discounts
- Control trip visibility and categories
- Manage available rooms and waiting lists
- View and manage user bookings

---

## Shopping Cart & Payment
- Users can add trips to a shopping cart
- Trips can be booked directly or paid for from the cart
- Credit card details are never stored in the database
- Payment process is simulated for academic purposes

---

## Database & Security
- All data is stored in a SQL Server database
- Authentication and authorization are handled using ASP.NET Identity
- Role-based access control for Admin and Users

---

## How to Run the Project
1. Clone the repository
2. Open the solution in Visual Studio
3. Update the connection string in `appsettings.json`
4. Run Entity Framework migrations
5. Run the project

---

## Notes
- Each travel package represents a hotel-based stay
- All data and images are realistic as required by the project specifications
