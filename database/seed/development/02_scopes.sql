USE [emissions_data];
GO

INSERT INTO [scopes] ([name], [description])
VALUES
    ('Scope 1', 'Direct emissions'),
    ('Scope 2', 'Indirect emissions from purchased electricity'),
    ('Scope 3', 'Other indirect emissions'),
    ('Category 1', 'Direct GHG emissions'),
    ('Category 2', 'Indirect GHG emissions from imported energy'),
    ('Category 3', 'Indirect GHG emissions from transportation'),
    ('Category 4', 'Indirect GHG emissions from products used by the organization'),
    ('Category 5', 'Indirect GHG emissions associated with the use of products from the organization');
GO