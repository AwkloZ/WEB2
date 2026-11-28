CREATE TABLE [dbo].[client ] (
    [Id]       INT          IDENTITY (1, 1) NOT NULL,
    [name]     VARCHAR (50) NULL,
    [age]    int  NULL,
    [job]      VARCHAR (50) NULL,
    [married]  BIT          NULL,
    [gender]   VARCHAR (50) NULL, 
    PRIMARY KEY CLUSTERED ([Id] ASC)
);

