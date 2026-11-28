/* =========================================================
   LIBTRACK DATABASE
   Database Design
   ========================================================= */


/* =========================================================
   1. STUDENTS
   Stores student account and basic information
   ========================================================= */

IF OBJECT_ID('dbo.Students', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Students
    (
        StudentID INT IDENTITY(1,1) NOT NULL,
        StudentName NVARCHAR(100) NOT NULL,
        Email NVARCHAR(100) NOT NULL,
        Password NVARCHAR(100) NOT NULL,
        Department NVARCHAR(100) NULL,
        Degree NVARCHAR(100) NULL,
        Semester INT NULL,
        ContactNo NVARCHAR(20) NULL,

        CONSTRAINT PK_Students
            PRIMARY KEY (StudentID),

        CONSTRAINT UQ_Students_Email
            UNIQUE (Email)
    );
END;


/* =========================================================
   2. ADMINS
   Stores administrator account information
   ========================================================= */

IF OBJECT_ID('dbo.Admins', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Admins
    (
        AdminID INT IDENTITY(1,1) NOT NULL,
        AdminName NVARCHAR(100) NOT NULL,
        Email NVARCHAR(100) NOT NULL,
        Password NVARCHAR(100) NOT NULL,

        CONSTRAINT PK_Admins
            PRIMARY KEY (AdminID),

        CONSTRAINT UQ_Admins_Email
            UNIQUE (Email)
    );
END;


/* =========================================================
   3. BOOKS
   Stores all library books
   ========================================================= */

IF OBJECT_ID('dbo.Books', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Books
    (
        BookID INT IDENTITY(1,1) NOT NULL,
        Title NVARCHAR(200) NOT NULL,
        Author NVARCHAR(150) NOT NULL,
        Category NVARCHAR(100) NULL,
        ISBN NVARCHAR(30) NULL,
        Publisher NVARCHAR(150) NULL,
        Description NVARCHAR(1000) NULL,
        Availability NVARCHAR(30) NOT NULL
            CONSTRAINT DF_Books_Availability
            DEFAULT ('Available'),

        CONSTRAINT PK_Books
            PRIMARY KEY (BookID)
    );
END;


/* =========================================================
   4. BOOK ISSUES
   Stores book issue and return records
   ========================================================= */

IF OBJECT_ID('dbo.BookIssues', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.BookIssues
    (
        IssueID INT IDENTITY(1,1) NOT NULL,
        StudentID INT NOT NULL,
        BookID INT NOT NULL,
        IssueDate DATE NOT NULL,
        DueDate DATE NOT NULL,
        ReturnDate DATE NULL,
        Status NVARCHAR(30) NOT NULL
            CONSTRAINT DF_BookIssues_Status
            DEFAULT ('Issued'),

        CONSTRAINT PK_BookIssues
            PRIMARY KEY (IssueID),

        CONSTRAINT FK_BookIssues_Students
            FOREIGN KEY (StudentID)
            REFERENCES dbo.Students(StudentID),

        CONSTRAINT FK_BookIssues_Books
            FOREIGN KEY (BookID)
            REFERENCES dbo.Books(BookID)
    );
END;


/* =========================================================
   5. SEATS
   Stores library seat information
   ========================================================= */

IF OBJECT_ID('dbo.Seats', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Seats
    (
        SeatID INT IDENTITY(1,1) NOT NULL,
        SeatNumber NVARCHAR(20) NOT NULL,
        Floor NVARCHAR(50) NULL,
        Status NVARCHAR(30) NOT NULL
            CONSTRAINT DF_Seats_Status
            DEFAULT ('Available'),

        CONSTRAINT PK_Seats
            PRIMARY KEY (SeatID),

        CONSTRAINT UQ_Seats_SeatNumber
            UNIQUE (SeatNumber)
    );
END;


/* =========================================================
   6. SEAT BOOKINGS
   Stores student seat reservations
   ========================================================= */

IF OBJECT_ID('dbo.SeatBookings', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.SeatBookings
    (
        BookingID INT IDENTITY(1,1) NOT NULL,
        StudentID INT NOT NULL,
        SeatID INT NOT NULL,
        BookingDate DATE NOT NULL,
        StartTime TIME NOT NULL,
        EndTime TIME NOT NULL,
        Status NVARCHAR(30) NOT NULL
            CONSTRAINT DF_SeatBookings_Status
            DEFAULT ('Booked'),

        CONSTRAINT PK_SeatBookings
            PRIMARY KEY (BookingID),

        CONSTRAINT FK_SeatBookings_Students
            FOREIGN KEY (StudentID)
            REFERENCES dbo.Students(StudentID),

        CONSTRAINT FK_SeatBookings_Seats
            FOREIGN KEY (SeatID)
            REFERENCES dbo.Seats(SeatID)
    );
END;


/* =========================================================
   7. NOTIFICATIONS
   Stores notifications for students
   ========================================================= */

IF OBJECT_ID('dbo.Notifications', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Notifications
    (
        NotificationID INT IDENTITY(1,1) NOT NULL,
        StudentID INT NULL,
        Title NVARCHAR(200) NOT NULL,
        Message NVARCHAR(1000) NOT NULL,
        NotificationDate DATETIME NOT NULL
            CONSTRAINT DF_Notifications_Date
            DEFAULT (GETDATE()),
        IsRead BIT NOT NULL
            CONSTRAINT DF_Notifications_IsRead
            DEFAULT (0),

        CONSTRAINT PK_Notifications
            PRIMARY KEY (NotificationID),

        CONSTRAINT FK_Notifications_Students
            FOREIGN KEY (StudentID)
            REFERENCES dbo.Students(StudentID)
    );
END;