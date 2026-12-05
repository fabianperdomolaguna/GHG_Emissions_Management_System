USE [emissions_data];
GO

WITH source_series AS (
    SELECT *
    FROM (
        VALUES
            ('Boiler - GSP 45', 'North Plant', 'gallon', 2026, 1, 100),
            ('Boiler - GSP 45', 'North Plant', 'gallon', 2026, 2, 110),
            ('Boiler - GSP 45', 'North Plant', 'gallon', 2026, 3, 120),
            ('Boiler - GSP 45', 'North Plant', 'gallon', 2026, 4, 130),
            ('Boiler - GSP 45', 'North Plant', 'gallon', 2026, 5, 140),
            ('Boiler - GSP 45', 'North Plant', 'gallon', 2026, 6, 150),
            ('Process heater - Subprocess 1', 'North Plant', 'thousand cubic feet', 2026, 1, 10),
            ('Process heater - Subprocess 1', 'North Plant', 'thousand cubic feet', 2026, 2, 15),
            ('Process heater - Subprocess 1', 'North Plant', 'thousand cubic feet', 2026, 3, 20),
            ('Process heater - Subprocess 1', 'North Plant', 'thousand cubic feet', 2026, 4, 25),
            ('Process heater - Subprocess 1', 'North Plant', 'thousand cubic feet', 2026, 5, 30),
            ('Process heater - Subprocess 1', 'North Plant', 'thousand cubic feet', 2026, 6, 35)
    ) AS ss ([source_name], [location_name], [unit_name], [year], [month], [activity_level])
)
INSERT INTO [monthly_activity_levels] ([gas_activity_source_id], [unit_id], [year], [month], [activity_level])
SELECT
    gas.[id],
    u.[id],
    ss.[year],
    ss.[month],
    ss.[activity_level]
FROM source_series AS ss
INNER JOIN [locations] AS loc
    ON loc.[name] = ss.[location_name]
INNER JOIN [source_emissions] AS se
    ON se.[name] = ss.[source_name]
   AND se.[location_id] = loc.[id]
INNER JOIN [gas_activity_sources] AS gas
    ON gas.[source_emission_id] = se.[id]
INNER JOIN [gases] AS g
    ON gas.[gas_id] = g.[id]
INNER JOIN [units] AS u
    ON u.[name] = ss.[unit_name]
WHERE g.[name] IN ('CO2', 'CH4', 'N2O');
GO