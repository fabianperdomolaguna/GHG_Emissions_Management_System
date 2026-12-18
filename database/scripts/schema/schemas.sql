-- Schema
-- 11 core tables. Foreign keys are named explicitly.

-- Database creation
USE [master];
GO

IF DB_ID(N'emissions_data') IS NULL
BEGIN
    CREATE DATABASE [emissions_data];
END
GO

-- Change to emissions_data database
USE [emissions_data];
GO

-- Core tables without foreign keys
CREATE TABLE [companies] (
    [id] SMALLINT IDENTITY(1,1) NOT NULL,
    [name] VARCHAR(255) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
    [country] VARCHAR(150) NULL,
    [description] VARCHAR(MAX) NULL,
    CONSTRAINT [PK_companies] PRIMARY KEY ([id]),
    CONSTRAINT [UQ_companies_name] UNIQUE ([name])
);
GO

CREATE TABLE [scopes] (
    [id] TINYINT IDENTITY(1,1) NOT NULL,
    [name] VARCHAR(255) NOT NULL,
    [description] VARCHAR(MAX) NULL,
    CONSTRAINT [PK_scopes] PRIMARY KEY ([id]),
    CONSTRAINT [UQ_scopes_name] UNIQUE ([name])
);
GO

CREATE TABLE [emissions_categories] (
    [id] SMALLINT IDENTITY(1,1) NOT NULL,
    [name] VARCHAR(255) NOT NULL,
    [description] VARCHAR(MAX) NULL,
    CONSTRAINT [PK_emissions_categories] PRIMARY KEY ([id]),
    CONSTRAINT [UQ_emissions_categories_name] UNIQUE ([name])
);
GO

CREATE TABLE [units] (
    [id] SMALLINT IDENTITY(1,1) NOT NULL,
    [name] VARCHAR(255) NOT NULL,
    [symbol] VARCHAR(10) NOT NULL,
    [category] VARCHAR(255) NOT NULL,
    CONSTRAINT [PK_units] PRIMARY KEY ([id]),
    CONSTRAINT [UQ_units_name] UNIQUE ([name]),
    CONSTRAINT [UQ_units_symbol] UNIQUE ([symbol])
);
GO

CREATE TABLE [gases] (
    [id] SMALLINT IDENTITY(1,1) NOT NULL,
    [name] VARCHAR(255) NOT NULL,
    [description] VARCHAR(MAX) NULL,
    CONSTRAINT [PK_gases] PRIMARY KEY ([id]),
    CONSTRAINT [UQ_gases_name] UNIQUE ([name])
);
GO

-- Core tables first level dependency
CREATE TABLE [locations] (
    [id] UNIQUEIDENTIFIER NOT NULL,
    [name] VARCHAR(255) NOT NULL,
    [company_id] SMALLINT NOT NULL,
    CONSTRAINT [PK_locations] PRIMARY KEY ([id]),
    CONSTRAINT [UQ_locations_name] UNIQUE ([name]),
    CONSTRAINT [FK_locations_companies] 
        FOREIGN KEY ([company_id])
        REFERENCES [companies] ([id])
);
GO

-- Core tables two or more dependencies
CREATE TABLE [scopes_categories] (
    [emissions_category_id] SMALLINT NOT NULL,
    [scope_id] TINYINT NOT NULL,
    CONSTRAINT [PK_scopes_categories]
        PRIMARY KEY ([emissions_category_id], [scope_id]),
    CONSTRAINT [FK_scope_categories_emissions_categories] 
        FOREIGN KEY ([emissions_category_id])
        REFERENCES [emissions_categories] ([id]),
    CONSTRAINT [FK_scope_categories_scopes] 
        FOREIGN KEY ([scope_id])
        REFERENCES [scopes] ([id])
);
GO

CREATE TABLE [source_emissions] (
    [id] UNIQUEIDENTIFIER NOT NULL,
    [name] VARCHAR(255) NOT NULL,
    [description] VARCHAR(MAX) NULL,
    [emissions_category_id] SMALLINT NOT NULL,
    [location_id] UNIQUEIDENTIFIER NOT NULL,
    CONSTRAINT [PK_source_emissions] PRIMARY KEY ([id]),
    CONSTRAINT [FK_source_emissions_emissions_categories] 
        FOREIGN KEY ([emissions_category_id])
        REFERENCES [emissions_categories] ([id]),
    CONSTRAINT [FK_source_emissions_locations] 
        FOREIGN KEY ([location_id])
        REFERENCES [locations] ([id]),
    CONSTRAINT [UQ_source_emissions_name_source_emissions_location_id] 
        UNIQUE ([name], [location_id])
);
GO

CREATE TABLE [gas_activity_sources] (
    [id] BIGINT IDENTITY(1,1) NOT NULL,
    [gas_id] SMALLINT NOT NULL,
    [source_emission_id] UNIQUEIDENTIFIER NOT NULL,
    CONSTRAINT [PK_gas_activity_source] PRIMARY KEY ([id]),
    CONSTRAINT [FK_gas_activity_source_gases] 
        FOREIGN KEY ([gas_id])
        REFERENCES [gases] ([id]),
    CONSTRAINT [FK_gas_activity_source_source_emissions] 
        FOREIGN KEY ([source_emission_id])
        REFERENCES [source_emissions] ([id]),
    CONSTRAINT [UQ_gas_activity_source_gas_id_source_emission_id] 
        UNIQUE ([gas_id], [source_emission_id])
);
GO

CREATE TABLE [monthly_activity_levels] (
    [gas_activity_source_id] BIGINT NOT NULL,
    [unit_id] SMALLINT NOT NULL,
    [year] SMALLINT NOT NULL,
    [month] TINYINT NOT NULL,
    [activity_level] NUMERIC(16, 4) NOT NULL,
    [description] VARCHAR(255) NULL,
    CONSTRAINT [PK_monthly_activity_levels]
        PRIMARY KEY ([gas_activity_source_id], [unit_id], [year], [month]),
    CONSTRAINT [FK_monthly_activity_levels_gas_activity_source] 
        FOREIGN KEY ([gas_activity_source_id])
        REFERENCES [gas_activity_sources] ([id]),
    CONSTRAINT [FK_monthly_activity_levels_units] 
        FOREIGN KEY ([unit_id])
        REFERENCES [units] ([id])
);
GO

CREATE TABLE [emissions] (
    [id] BIGINT IDENTITY(1,1) NOT NULL,
    [emission_value] NUMERIC(16, 4) NOT NULL,
    [unit_id] SMALLINT NOT NULL,
    [calc_date] SMALLDATETIME NOT NULL,
    [year] SMALLINT NOT NULL,
    [month] TINYINT NOT NULL,
    [source_emission_id] UNIQUEIDENTIFIER NOT NULL,
    [gas_id] SMALLINT NOT NULL,
    CONSTRAINT [PK_emissions] PRIMARY KEY ([id]),
    CONSTRAINT [FK_emissions_units] 
        FOREIGN KEY ([unit_id])
        REFERENCES [units] ([id]),
    CONSTRAINT [FK_emissions_source_emissions] 
        FOREIGN KEY ([source_emission_id])
        REFERENCES [source_emissions] ([id]),
    CONSTRAINT [FK_emissions_gases] 
        FOREIGN KEY ([gas_id])
        REFERENCES [gases] ([id])
);
GO

-- Verification
SELECT
    SCHEMA_NAME(schema_id) AS schema_name,
    name AS table_name
FROM sys.tables
ORDER BY schema_name, table_name;
GO