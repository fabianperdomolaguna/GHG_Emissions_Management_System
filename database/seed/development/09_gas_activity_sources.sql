USE [emissions_data];
GO

INSERT INTO [gas_activity_sources] ([gas_id], [source_emission_id])
SELECT
    g.[id]  AS [gas_id],
    se.[id] AS [source_emission_id]
FROM [gases] AS g
CROSS JOIN [source_emissions] AS se
WHERE g.[name] IN ('CO2', 'CH4', 'N2O')
  AND se.[name] IN ('Boiler - GSP 45', 'Process heater - Subprocess 1');
GO