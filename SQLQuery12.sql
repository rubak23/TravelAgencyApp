SELECT DB_NAME() AS CurrentDatabase;

SELECT Id, Title, AvailableRooms
FROM TripPackages
WHERE Id = 3;

SELECT TOP 10 Id, TripPackageId, UserId, CreatedAt, Status
FROM Bookings
ORDER BY CreatedAt DESC;
