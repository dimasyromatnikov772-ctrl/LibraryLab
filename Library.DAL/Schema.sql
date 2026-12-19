PRAGMA foreign_keys = ON;

-- Карточка книги описывает одно издание с одним основным автором.
CREATE TABLE Author (
    Id INTEGER PRIMARY KEY,
    FullName TEXT NOT NULL
);
CREATE TABLE Genre (
    Id INTEGER PRIMARY KEY,
    Name TEXT NOT NULL UNIQUE
);
CREATE TABLE Publisher (
    Id INTEGER PRIMARY KEY,
    Name TEXT NOT NULL UNIQUE
);
CREATE TABLE Book (
    Id INTEGER PRIMARY KEY,
    Title TEXT NOT NULL,
    AuthorId INTEGER NOT NULL REFERENCES Author(Id),
    GenreId INTEGER NOT NULL REFERENCES Genre(Id),
    PublisherId INTEGER NOT NULL REFERENCES Publisher(Id)
);

-- Место хранения и физические экземпляры.
CREATE TABLE Hall (
    Id INTEGER PRIMARY KEY,
    Name TEXT NOT NULL UNIQUE
);
CREATE TABLE Shelf (
    Id INTEGER PRIMARY KEY,
    Code TEXT NOT NULL,
    HallId INTEGER NOT NULL REFERENCES Hall(Id),
    UNIQUE (HallId, Code)
);
CREATE TABLE Copy (
    Id INTEGER PRIMARY KEY,
    InventoryNo TEXT NOT NULL UNIQUE,
    BookId INTEGER NOT NULL REFERENCES Book(Id),
    ShelfId INTEGER NOT NULL REFERENCES Shelf(Id)
);

-- Билет принадлежит одному читателю.
CREATE TABLE Reader (
    Id INTEGER PRIMARY KEY,
    FullName TEXT NOT NULL,
    CardNo TEXT NOT NULL UNIQUE
);
CREATE TABLE Employee (
    Id INTEGER PRIMARY KEY,
    FullName TEXT NOT NULL
);
CREATE TABLE Loan (
    Id INTEGER PRIMARY KEY,
    CopyId INTEGER NOT NULL REFERENCES Copy(Id),
    ReaderId INTEGER NOT NULL REFERENCES Reader(Id),
    EmployeeId INTEGER NOT NULL REFERENCES Employee(Id),
    IssuedOn TEXT NOT NULL DEFAULT (date('now')),
    ReturnedOn TEXT,
    CHECK (ReturnedOn IS NULL OR ReturnedOn >= IssuedOn)
);

-- Пока дата возврата не указана, повторно выдать экземпляр нельзя.
CREATE UNIQUE INDEX OneOpenLoan ON Loan(CopyId) WHERE ReturnedOn IS NULL;

CREATE TABLE Reservation (
    Id INTEGER PRIMARY KEY,
    BookId INTEGER NOT NULL REFERENCES Book(Id),
    ReaderId INTEGER NOT NULL REFERENCES Reader(Id),
    ReservedOn TEXT NOT NULL DEFAULT (date('now'))
);
CREATE TABLE Fine (
    Id INTEGER PRIMARY KEY,
    LoanId INTEGER NOT NULL UNIQUE REFERENCES Loan(Id),
    AmountKopecks INTEGER NOT NULL CHECK (AmountKopecks > 0)
);

-- Учебные данные. Экземпляр 101 уже выдан, 102 остаётся на полке.
INSERT INTO Author VALUES (1, 'А. С. Пушкин');
INSERT INTO Genre VALUES (1, 'Роман');
INSERT INTO Publisher VALUES (1, 'Учебное издательство');
INSERT INTO Book VALUES (1, 'Капитанская дочка', 1, 1, 1);
INSERT INTO Hall VALUES (1, 'Абонемент');
INSERT INTO Shelf VALUES (1, 'А-3', 1);
INSERT INTO Copy VALUES (101, 'Б-101', 1, 1), (102, 'Б-102', 1, 1);
INSERT INTO Reader VALUES (1, 'И. Петров', 'Ч-01'), (2, 'А. Иванова', 'Ч-02');
INSERT INTO Employee VALUES (1, 'Н. Орлова');
INSERT INTO Loan (CopyId, ReaderId, EmployeeId) VALUES (101, 1, 1);
