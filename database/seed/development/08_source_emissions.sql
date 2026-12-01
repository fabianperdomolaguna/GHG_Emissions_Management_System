USE [emissions_data];
GO

INSERT INTO [source_emissions] ([id], [name], [description], [emissions_category_id], [location_id])
SELECT
    NEWID(),
    src.[source_name],
    src.[source_description],
    ec.[id],
    loc.[id]
FROM (
    VALUES
        ('Boiler - GSP 45', 'Diesel-based boiler for steam production', 'Stationary combustion', 'North Plant'),
        ('Process heater - Subprocess 1', 'Natural gas combustion for fluid heating', 'Stationary combustion', 'North Plant')
) AS src ([source_name], [source_description], [category_name], [location_name])
INNER JOIN [emissions_categories] AS ec
    ON ec.[name] = src.[category_name]
INNER JOIN [locations] AS loc
    ON loc.[name] = src.[location_name];
GO