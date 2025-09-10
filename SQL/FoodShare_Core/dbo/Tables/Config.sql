CREATE TABLE [dbo].[Config] (
    [Id]          INT            IDENTITY (1, 1) NOT NULL,
    [Key1]        VARCHAR (50)   NOT NULL,
    [Key2]        VARCHAR (50)   NOT NULL,
    [Index1]      INT            CONSTRAINT [DF_Config_Index1] DEFAULT ((0)) NOT NULL,
    [Index2]      INT            CONSTRAINT [DF_Config_Index2] DEFAULT ((0)) NOT NULL,
    [Value]       VARCHAR (255)  NULL,
    [Description] NVARCHAR (MAX) NULL,
    CONSTRAINT [PK_Config] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [IX_Config] UNIQUE NONCLUSTERED ([Key1] ASC, [Key2] ASC, [Index1] ASC, [Index2] ASC)
);

