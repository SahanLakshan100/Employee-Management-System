CREATE TABLE Designations (
    Id              INT            IDENTITY (1, 1) NOT NULL,
    Code           NVARCHAR (MAX) NULL,
    DesignationName NVARCHAR (MAX) NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC)
);