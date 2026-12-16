-- StorePro reporting queries (T-SQL)
-- The same reports are implemented with LINQ in Services/ReportService.cs.

-- 1. Sales by product
SELECT  p.Name AS ProductName,
        SUM(i.Quantity) AS UnitsSold,
        SUM(i.Quantity * i.UnitPrice) AS Revenue
FROM    OrderItems i
JOIN    Products p ON p.Id = i.ProductId
GROUP BY p.Name
ORDER BY Revenue DESC;

-- 2. Monthly sales
SELECT  YEAR(o.OrderDate) AS [Year],
        MONTH(o.OrderDate) AS [Month],
        COUNT(*) AS OrderCount,
        SUM(o.TotalAmount) AS Revenue
FROM    Orders o
GROUP BY YEAR(o.OrderDate), MONTH(o.OrderDate)
ORDER BY [Year], [Month];

-- 3. Top customers
SELECT TOP (5)
        c.CustomerName,
        COUNT(*) AS OrderCount,
        SUM(o.TotalAmount) AS TotalSpent
FROM    Orders o
JOIN    Customers c ON c.Id = o.CustomerId
GROUP BY c.CustomerName
ORDER BY TotalSpent DESC;

-- 4. Low stock (active products, 10 units or fewer)
SELECT  Sku, Name AS ProductName, Stock
FROM    Products
WHERE   IsActive = 1 AND Stock <= 10
ORDER BY Stock;

-- 5. Stored procedure: sales by product for a date range
CREATE OR ALTER PROCEDURE dbo.usp_SalesByProduct
    @FromDate date,
    @ToDate   date
AS
BEGIN
    SET NOCOUNT ON;

    SELECT  p.Name AS ProductName,
            SUM(i.Quantity) AS UnitsSold,
            SUM(i.Quantity * i.UnitPrice) AS Revenue
    FROM    OrderItems i
    JOIN    Products p ON p.Id = i.ProductId
    JOIN    Orders   o ON o.Id = i.OrderId
    WHERE   o.OrderDate >= @FromDate
      AND   o.OrderDate < DATEADD(day, 1, @ToDate)
    GROUP BY p.Name
    ORDER BY Revenue DESC;
END;
GO

-- Example call:
-- EXEC dbo.usp_SalesByProduct '2026-01-01', '2026-12-31';
