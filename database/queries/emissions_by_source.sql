-- Monthly CO2 emissions by source for 2026
SELECT 
    se.[name] AS source_emission,
    e.[year],
    e.[month],
    e.[emission_value] AS emission, 
    g.[name] AS gas, 
    u.[name] AS unit
FROM [emissions] AS e
INNER JOIN [source_emissions] AS se  
    ON se.[id] = e.[source_emission_id]
INNER JOIN [units] AS u
    ON u.[id] = e.[unit_id]
INNER JOIN [gases] AS g
    ON g.[id] = e.[gas_id]
WHERE g.[name] = 'CO2'
  AND e.[year] = 2026
ORDER BY se.[name], e.[month];

-- Total CO2 emissions by source for 2026
SELECT 
    se.[name] AS source_emission,
    e.[year],
    g.[name] AS gas, 
    SUM(e.[emission_value]) AS total_emission,
    u.[name] AS unit
FROM [emissions] AS e
INNER JOIN [source_emissions] AS se  
    ON se.[id] = e.[source_emission_id]
INNER JOIN [units] AS u
    ON u.[id] = e.[unit_id]
INNER JOIN [gases] AS g
    ON g.[id] = e.[gas_id]
WHERE g.[name] = 'CO2'
  AND e.[year] = 2026
GROUP BY 
    se.[name],
    e.[year],
    g.[name],
    u.[name]
ORDER BY se.[name];