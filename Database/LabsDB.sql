/* =====================================================================
   LabsDB - one database for all labs of the Web Application Development 2
   lab manual (Lab 3 to Lab 11).

   Run this whole file ONE time in Visual Studio:
   SQL Server Object Explorer > .\SQLEXPRESS > right-click > New Query
   > paste this file > Execute (Ctrl+Shift+E).

   It is safe to run again: it only creates what is missing.
   ===================================================================== */

IF DB_ID('LabsDB') IS NULL
    CREATE DATABASE LabsDB;
GO

USE LabsDB;
GO

/* ---------------- Lab 3 : phone + client ---------------- */
IF OBJECT_ID('dbo.phone') IS NULL
CREATE TABLE [dbo].[phone] (
    [Id]         INT          IDENTITY (1, 1) NOT NULL,
    [username]   VARCHAR (50) NULL,
    [usernumber] INT          NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC)
);

IF OBJECT_ID('dbo.client') IS NULL
CREATE TABLE [dbo].[client] (
    [Id]      INT          IDENTITY (1, 1) NOT NULL,
    [name]    VARCHAR (50) NULL,
    [age]     INT          NULL,
    [job]     VARCHAR (50) NULL,
    [married] BIT          NULL,
    [gender]  VARCHAR (50) NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC)
);

/* ---------------- Lab 4, 5, 6, 7, 9, 10, 11 : book ---------------- */
IF OBJECT_ID('dbo.book') IS NULL
CREATE TABLE [dbo].[book] (
    [Id]           INT             IDENTITY (1, 1) NOT NULL,
    [title]        VARCHAR (50)    NULL,
    [info]         VARCHAR (100)   NULL,
    [price]        DECIMAL (10, 2) NULL,
    [discount]     VARCHAR (10)    NULL,
    [pubdate]      DATE            NULL,
    [category]     INT             NULL,
    [bookquantity] INT             NULL,
    [imgfile]      VARCHAR (MAX)   NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC)
);

/* ---------------- Lab 5 : categories, usersaccounts, myorders ---------------- */
IF OBJECT_ID('dbo.categories') IS NULL
CREATE TABLE [dbo].[categories] (
    [Id]       INT          IDENTITY (1, 1) NOT NULL,
    [category] VARCHAR (50) NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC)
);

/* also used by Lab 6 login */
IF OBJECT_ID('dbo.usersaccounts') IS NULL
CREATE TABLE [dbo].[usersaccounts] (
    [Id]   INT          IDENTITY (1, 1) NOT NULL,
    [name] VARCHAR (50) NULL,
    [pass] VARCHAR (50) NULL,
    [role] VARCHAR (50) NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC)
);

IF OBJECT_ID('dbo.myorders') IS NULL
CREATE TABLE [dbo].[myorders] (
    [Id]       INT  IDENTITY (1, 1) NOT NULL,
    [custid]   INT  NULL,
    [bookid]   INT  NULL,
    [buydate]  DATE DEFAULT (getdate()) NULL,
    [quantity] INT  NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC)
);

/* ---------------- Lab 6 : orders, bookorder, orderline ---------------- */
IF OBJECT_ID('dbo.orders') IS NULL
CREATE TABLE [dbo].[orders] (
    [Id]       INT          IDENTITY (1, 1) NOT NULL,
    [custname] VARCHAR (50) NOT NULL,
    [bookname] VARCHAR (50) NOT NULL,
    [buydate]  DATE         DEFAULT (getdate()) NULL,
    [quantity] INT          NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC)
);

/* also used by Lab 9 (Book Shop) and Lab 10 */
IF OBJECT_ID('dbo.bookorder') IS NULL
CREATE TABLE [dbo].[bookorder] (
    [Id]        INT          IDENTITY (1, 1) NOT NULL,
    [custname]  VARCHAR (50) NOT NULL,
    [orderdate] DATE         DEFAULT (getdate()) NOT NULL,
    [total]     INT          NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC)
);

/* also used by Lab 9 (Pizza Shop) and Lab 10 */
IF OBJECT_ID('dbo.orderline') IS NULL
CREATE TABLE [dbo].[orderline] (
    [id]        INT             IDENTITY (1, 1) NOT NULL,
    [itemname]  VARCHAR (50)    NOT NULL,
    [itemquant] INT             NOT NULL,
    [itemprice] DECIMAL (10, 2) NULL,
    [orderid]   INT             NOT NULL,
    PRIMARY KEY CLUSTERED ([id] ASC)
);

/* ---------------- Lab 7 : Items (Web API) ---------------- */
IF OBJECT_ID('dbo.items') IS NULL
CREATE TABLE [dbo].[items] (
    [Id]          INT          IDENTITY (1, 1) NOT NULL,
    [title]       VARCHAR (50) NULL,
    [description] VARCHAR (50) NULL,
    [price]       INT          NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC)
);

/* ---------------- Lab 9 : Pizza Shop ---------------- */
IF OBJECT_ID('dbo.porder') IS NULL
CREATE TABLE [dbo].[porder] (
    [Id]        INT          IDENTITY (1, 1) NOT NULL,
    [custname]  VARCHAR (50) NOT NULL,
    [orderdate] DATE         DEFAULT (getdate()) NOT NULL,
    [total]     INT          NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC)
);

/* ---------------- Lab 10 : automatic login ---------------- */
IF OBJECT_ID('dbo.usertable') IS NULL
CREATE TABLE [dbo].[usertable] (
    [Id]       INT          IDENTITY (1, 1) NOT NULL,
    [username] VARCHAR (50) NULL,
    [userpass] VARCHAR (50) NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC)
);
GO

/* =====================================================================
   Sample data (only added when the table is empty)
   ===================================================================== */

IF NOT EXISTS (SELECT 1 FROM categories)
INSERT INTO categories (category) VALUES
    ('CS'), ('IS'), ('Math'), ('IT'), ('General'), ('Data');

IF NOT EXISTS (SELECT 1 FROM book)
INSERT INTO book (title, info, price, discount, pubdate, category, bookquantity, imgfile) VALUES
    ('book1', 'science book',     20, 'no',  '2025-09-30', 1, 30, 'book1.jpg'),
    ('book2', 'programming book', 33, 'no',  '2025-09-11', 2, 40, 'book2.jpg'),
    ('book3', 'math book',        25, 'yes', '2025-08-01', 3, 50, 'book3.jpg'),
    ('book4', 'it book',          40, 'no',  '2025-07-15', 4, 20, 'book4.jpg'),
    ('book5', 'general book',     15, 'yes', '2025-06-20', 5, 60, 'book5.jpg'),
    ('book6', 'data book',        50, 'no',  '2025-05-10', 6, 10, 'book6.jpg');

IF NOT EXISTS (SELECT 1 FROM usersaccounts)
INSERT INTO usersaccounts (name, pass, role) VALUES
    ('ali',   '123', 'customer'),
    ('sara',  '123', 'customer'),
    ('admin', '123', 'admin');

IF NOT EXISTS (SELECT 1 FROM myorders)
INSERT INTO myorders (custid, bookid, quantity) VALUES
    (1, 1, 2),
    (1, 2, 1),
    (2, 3, 4);

IF NOT EXISTS (SELECT 1 FROM items)
INSERT INTO items (title, description, price) VALUES
    ('cola',  'drinks', 80),
    ('chips', 'snacks', 20);

IF NOT EXISTS (SELECT 1 FROM usertable)
INSERT INTO usertable (username, userpass) VALUES
    ('ali',  '123'),
    ('sara', '123');
GO

SELECT 'LabsDB is ready' AS result;
