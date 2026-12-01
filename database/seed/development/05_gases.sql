USE [emissions_data];
GO

INSERT INTO [gases] ([name], [description])
VALUES
    ('CO2', 'Carbon dioxide'),
    ('CH4', 'Methane'),
    ('N2O', 'Nitrous oxide');
GO