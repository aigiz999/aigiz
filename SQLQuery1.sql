DECLARE @i INT = 1;
WHILE @i <= 200
BEGIN
    INSERT INTO Клиенты VALUES (@i, 'Клиент ' + CAST(@i AS NVARCHAR), '89000000000');
    INSERT INTO Меню VALUES (@i, 'Блюдо ' + CAST(@i AS NVARCHAR), 100 + @i);
    INSERT INTO Сотрудники VALUES (@i, 'Сотрудник ' + CAST(@i AS NVARCHAR), 'Персонал');
    SET @i = @i + 1;
END

SET @i = 1;
WHILE @i <= 1000
BEGIN
    INSERT INTO Заказы VALUES (@i, 
        FLOOR(RAND()*200)+1, 
        FLOOR(RAND()*200)+1, 
        FLOOR(RAND()*200)+1, 
        GETDATE());
    SET @i = @i + 1;
END