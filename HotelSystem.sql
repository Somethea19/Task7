/*-------Create Database--------*/ 
CREATE DATABASE HotelSystem;
Use HotelSystem;

go

/*-------Create Table--------*/ 


CREATE TABLE Customer (
    CustomerID INT PRIMARY KEY IDENTITY(1,1),
    Name VARCHAR(100),
    Phone VARCHAR(100) 
);

CREATE TABLE Room (
    RoomID INT PRIMARY KEY IDENTITY(1,1),
    RoomNumber VARCHAR(10),
    Price DECIMAL(10,2),
    Description varchar(255)
);

CREATE TABLE Booking (
    BookingID INT PRIMARY KEY IDENTITY(1,1),
    CustomerID INT,
    RoomID INT,
    CheckIn DATE,
    CheckOut DATE,

    FOREIGN KEY (CustomerID) REFERENCES Customer(CustomerID),
    FOREIGN KEY (RoomID) REFERENCES Room(RoomID)
);

create table [User](
	UserId int primary key identity(1,1),
	FullName varchar(50) not null,
	UserName varchar(50) not null unique,
	Password varchar(50) not null
);

/*-------Insert Data--------*/

INSERT INTO Customer (Name, Phone) VALUES
	('Hong Heng', '012345678'),
	('Dara Sok', '098765432'),
	('Sokha Chan', '011223344'),
	('Vanna Kim', '097112233'),
	('Lina Touch', '015556677');


INSERT INTO Room (RoomNumber, Price, Description) VALUES
		('R101', 50.00, 'Single room'),
		('R102', 70.00, 'Double room'),
		('R201', 120.00, 'Deluxe room'),
		('R202', 150.00, 'Suite room'),
		('R301', 200.00, 'VIP room');


INSERT INTO Booking (CustomerID, RoomID, CheckIn, CheckOut) VALUES
		(1, 1, '2026-06-01', '2026-06-03'),
		(2, 2, '2026-06-02', '2026-06-05'),
		(3, 3, '2026-06-03', '2026-06-06'),
		(4, 4, '2026-06-04', '2026-06-07'),
		(5, 5, '2026-06-05', '2026-06-08');


insert into [User](FullName,UserName,Password) 
            values('Chea Kaka','kaka','123456'),
			      ('Meas Dada','dada','456789');

/*-----Create View-----*/
Create View VBooking AS
SELECT b.BookingID, 
               c.CustomerID, c.Name, c.Phone,
               r.RoomID, r.RoomNumber, r.Price, r.Description,
               b.CheckIn, b.CheckOut
        FROM Booking b
        INNER JOIN Customer c ON b.CustomerID = c.CustomerID
        INNER JOIN Room r ON b.RoomID = r.RoomID;

                                                  
