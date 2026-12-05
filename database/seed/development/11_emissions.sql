USE [emissions_data];
GO

USE [emissions_data];
GO

DECLARE @north_plant UNIQUEIDENTIFIER = (
    SELECT TOP 1 [id]
    FROM [locations]
    WHERE [name] = 'North Plant'
);

DECLARE @boiler UNIQUEIDENTIFIER = (
    SELECT TOP 1 [id]
    FROM [source_emissions]
    WHERE [name] = 'Boiler - GSP 45'
      AND [location_id] = @north_plant
);

DECLARE @process_heater UNIQUEIDENTIFIER = (
    SELECT TOP 1 [id]
    FROM [source_emissions]
    WHERE [name] = 'Process heater - Subprocess 1'
      AND [location_id] = @north_plant
);

DECLARE @metric_tons SMALLINT = 
    (SELECT TOP 1 [id] FROM [units] WHERE [name] = 'metric tons');

INSERT INTO [emissions] (
    [emission_value], 
    [unit_id], 
    [calc_date], 
    [year], 
    [month], 
    [source_emission_id], 
    [gas_id]
)
SELECT
    CAST(
        mal.[activity_level] *
        CASE g.[name]
            WHEN 'CO2' THEN 0.5
            WHEN 'CH4' THEN 0.005
            WHEN 'N2O' THEN 0.00005
            ELSE 0
        END
        AS NUMERIC(16, 4)
    ),
    @metric_tons,
    CAST(GETDATE() AS SMALLDATETIME),
    mal.[year],
    mal.[month],
    gas.[source_emission_id],
    gas.[gas_id]
FROM [monthly_activity_levels] AS mal
INNER JOIN [gas_activity_sources] AS gas
    ON mal.[gas_activity_source_id] = gas.[id]
INNER JOIN [gases] AS g
    ON gas.[gas_id] = g.[id]
WHERE gas.[source_emission_id] IN (@boiler, @process_heater)
  AND g.[name] IN ('CO2', 'CH4', 'N2O');
GO