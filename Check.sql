SELECT c.InventoryNo AS "Экземпляр",
       b.Title AS "Книга",
       s.Code AS "Полка",
       CASE WHEN l.Id IS NULL
            THEN 'Свободен' ELSE 'Выдан'
       END AS "Состояние"
FROM Copy c
JOIN Book b ON c.BookId = b.Id
JOIN Shelf s ON c.ShelfId = s.Id
LEFT JOIN Loan l ON l.CopyId = c.Id
                AND l.ReturnedOn IS NULL
ORDER BY c.InventoryNo;
