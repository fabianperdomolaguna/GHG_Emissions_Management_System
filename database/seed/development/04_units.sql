USE [emissions_data];
GO

INSERT INTO [units] ([name], [symbol], [category])
VALUES
    -- Volume
    ('liter', 'L', 'Volume'),
    ('gallon', 'gal', 'Volume'),
    ('barrel', 'bbl', 'Volume'),
    ('cubic feet', 'scf', 'Volume'),
    ('thousand cubic feet', 'kscf', 'Volume'),
    ('cubic meter', 'm3', 'Volume'),

    -- Electricity & Energy
    ('kilowatt-hour', 'kWh', 'Electricity'),
    ('megawatt-hour', 'MWh', 'Electricity'),
    ('gigawatt-hour', 'GWh', 'Electricity'),
    ('British Thermal Unit', 'BTU', 'Energy'),
    ('Million British Thermal Units', 'MMBtu', 'Energy'),

    -- Mass
    ('kilogram', 'kg', 'Mass'),
    ('metric tons', 'tonnes', 'Mass'),
    ('pound', 'lb', 'Mass');
GO