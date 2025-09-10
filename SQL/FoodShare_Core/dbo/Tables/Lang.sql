CREATE TABLE [dbo].[Lang] (
    [Id]   INT            NOT NULL,
    [Path] VARCHAR (100)  NOT NULL,
    [Name] VARCHAR (100)  NOT NULL,
    [LCID] INT            NOT NULL,
    [Text] NVARCHAR (100) NULL,
    CONSTRAINT [PK_Lang] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [IX_Lang] UNIQUE NONCLUSTERED ([Path] ASC, [Name] ASC, [LCID] ASC)
);

