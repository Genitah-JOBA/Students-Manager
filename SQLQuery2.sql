SELECT
    N.Note,
    N.Num,
    M.Nom_Mat,
    X.Type
FROM
    NOTES AS N
JOIN
    MATIERE AS M ON N.Code_Mat = M.Code_Mat
JOIN
    EXAMEN AS X ON N.Id = X.Id
WHERE
    N.Num = 13;