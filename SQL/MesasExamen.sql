CREATE TABLE IF NOT EXISTS MesasExamen (
    Id_mesa INT AUTO_INCREMENT PRIMARY KEY,
    Id_materia INT NOT NULL,
    Id_docente_titular INT NOT NULL,
    Id_docente_acomp1 INT NULL,
    Id_docente_acomp2 INT NULL,
    Llamado INT NOT NULL,
    Fecha_examen VARCHAR(10) NOT NULL,
    FOREIGN KEY (Id_materia) REFERENCES Materias(Id_materia) ON DELETE CASCADE,
    FOREIGN KEY (Id_docente_titular) REFERENCES Docentes(Id_docente) ON DELETE CASCADE,
    FOREIGN KEY (Id_docente_acomp1) REFERENCES Docentes(Id_docente) ON DELETE SET NULL,
    FOREIGN KEY (Id_docente_acomp2) REFERENCES Docentes(Id_docente) ON DELETE SET NULL
);
