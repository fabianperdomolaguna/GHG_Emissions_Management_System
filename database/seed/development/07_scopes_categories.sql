USE [emissions_data];
GO

INSERT INTO [scopes_categories] ([emissions_category_id], [scope_id])
SELECT DISTINCT
    ec.[id] AS [emissions_category_id],
    s.[id]  AS [scope_id]
FROM (
    VALUES
        ('Stationary combustion', 'Scope 1'),
        ('Flare', 'Scope 1'),
        ('Fugitive emissions', 'Scope 1'),
        ('venting', 'Scope 1'),
        ('Electricity purchase', 'Scope 2'),
        ('Business travel', 'Scope 3'),
        ('Upstream transportation', 'Scope 3'),
        ('Downstream transportation', 'Scope 3'),
        ('Purchased goods', 'Scope 3'),
        ('Capital goods', 'Scope 3'),
        ('Waste', 'Scope 3'),
        ('Crude oil sales', 'Scope 3'),
        ('Natural gas sales', 'Scope 3'),
        ('Ethanol sales', 'Scope 3'),

        ('Stationary combustion', 'Category 1'),
        ('Flare', 'Category 1'),
        ('Fugitive emissions', 'Category 1'),
        ('venting', 'Category 1'),
        ('Electricity purchase', 'Category 2'),
        ('Business travel', 'Category 3'),
        ('Upstream transportation', 'Category 3'),
        ('Downstream transportation', 'Category 3'),
        ('Purchased goods', 'Category 4'),
        ('Capital goods', 'Category 4'),
        ('Waste', 'Category 4'),
        ('Crude oil sales', 'Category 5'),
        ('Natural gas sales', 'Category 5'),
        ('Ethanol sales', 'Category 5')
) AS map_data ([category_name], [scope_name])
INNER JOIN [emissions_categories] AS ec
    ON ec.[name] = map_data.[category_name]
INNER JOIN [scopes] AS s
    ON s.[name] = map_data.[scope_name];
GO