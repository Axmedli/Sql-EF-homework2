CREATE DATABASE [Users]
GO

USE [Users]
GO

CREATE TABLE [Users] (
	[Id] int IDENTITY(1,1) NOT NULL,
	[UserName] nvarchar(50) NOT NULL,
	[Password] nvarchar(50) NOT NULL,
	[FirstName] nvarchar(50) NOT NULL,
	[LastName] nvarchar(50) NOT NULL,
	[Age] int NOT NULL,
	[Gender] bit NOT NULL,
	CONSTRAINT PK_Users PRIMARY KEY ([Id]),
	CONSTRAINT UQ_UserName UNIQUE ([UserName])
);