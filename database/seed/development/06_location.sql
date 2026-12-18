USE [emissions_data];
GO

DECLARE @chemical_company SMALLINT =
    (SELECT TOP 1 [id] FROM [companies] WHERE [name] = 'Lumina');

DECLARE @oil_gas_company SMALLINT =
    (SELECT TOP 1[id] FROM [companies] WHERE [name] = 'Bocado');

INSERT INTO [locations] ([id], [name], [company_id])
VALUES
    (NEWID(), 'North Plant', @chemical_company),
    (NEWID(), 'South Plant', @chemical_company),
    (NEWID(), 'Location 1 Facility', @oil_gas_company),
    (NEWID(), 'Location 2 Facility', @oil_gas_company);
GO