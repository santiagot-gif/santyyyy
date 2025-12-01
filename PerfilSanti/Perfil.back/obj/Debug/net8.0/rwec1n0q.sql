IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [CarlosSantiagos] (
    [Id] int NOT NULL IDENTITY,
    [Nombre] nvarchar(max) NOT NULL,
    [Email] nvarchar(max) NOT NULL,
    [Telefono] nvarchar(max) NOT NULL,
    [Direccion] nvarchar(max) NOT NULL,
    [Foto] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_CarlosSantiagos] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [Comentarios] (
    [Id] int NOT NULL IDENTITY,
    [Descripcion] nvarchar(max) NOT NULL,
    [Fecha] datetime2 NOT NULL,
    [CarlosSantiagoId] int NOT NULL,
    CONSTRAINT [PK_Comentarios] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Comentarios_CarlosSantiagos_CarlosSantiagoId] FOREIGN KEY ([CarlosSantiagoId]) REFERENCES [CarlosSantiagos] ([Id]) ON DELETE CASCADE
);
GO

CREATE INDEX [IX_Comentarios_CarlosSantiagoId] ON [Comentarios] ([CarlosSantiagoId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251116181443_new', N'8.0.0');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

EXEC sp_rename N'[Comentarios].[Descripcion]', N'Texto', N'COLUMN';
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251126120651_new33', N'8.0.0');
GO

COMMIT;
GO

