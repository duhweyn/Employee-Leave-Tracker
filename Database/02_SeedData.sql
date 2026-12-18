USE LeaveTrackerDb;
GO

-- Default accounts (same as the original app).
-- Dwayne / 1234   security answer: blue
-- Nicole / abcd   security answer: blue
-- Passwords and answers are salted PBKDF2 hashes in the same format the app uses.
INSERT INTO Accounts (Username, PasswordHash, SecurityQuestion, SecurityAnswerHash, Balance) VALUES
('Dwayne', 'aM7dLIBCd89qyvKXmjUk2A==.k1BqSus2XYKmZTjHHNm0z1dkCszGlhu6nLkLATTKk9E=', 'What is your favorite color?', 'a4wFo70kF8+fJh1+PNoKLw==.TgtZ0zHeFARaetcmWt2ACY1s7I6LGtIiwxGxH8Yw1wk=', 15),
('Nicole', 'C7XRJSevtLnr1jkRUvaGtw==.fxrS+VL4Rc8y2AYsYV7wpVPDu4h6nEfQdhm6JMyqnLw=', 'What is your favorite color?', 'CD3X0dHPKM30sduYdyi7JA==.5v4HORdqAyW+cZsOoirp4NLP4SL9YYme5qXFG8EI1Vc=', 15);
GO

-- Sample employees and leaves for Dwayne's account
DECLARE @dwayne INT = (SELECT AccountId FROM Accounts WHERE Username = 'Dwayne');

INSERT INTO Employees (AccountId, Name, Email, JoinDate) VALUES
(@dwayne, 'Maria Santos', 'maria@example.com', '2024-03-01'),
(@dwayne, 'John Reyes',   'john@example.com',  '2023-08-15');

DECLARE @maria INT = (SELECT EmployeeId FROM Employees WHERE AccountId = @dwayne AND Name = 'Maria Santos');
DECLARE @john  INT = (SELECT EmployeeId FROM Employees WHERE AccountId = @dwayne AND Name = 'John Reyes');

INSERT INTO LeaveRequests (EmployeeId, StartDate, Days, LeaveType, Reason) VALUES
(@maria, '2026-12-28', 3, 'Vacation', 'Year-end trip'),
(@john,  '2026-12-22', 1, 'Sick',     'Check-up');
GO
