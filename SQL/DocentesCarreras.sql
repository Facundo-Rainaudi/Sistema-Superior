CREATE TABLE IF NOT EXISTS DocentesCarreras (
    Id_docente_carrera INT AUTO_INCREMENT PRIMARY KEY,
    Id_docente INT NOT NULL,
    Id_carrera INT NOT NULL,
    FOREIGN KEY (Id_docente) REFERENCES Docentes(Id_docente) ON DELETE CASCADE,
    FOREIGN KEY (Id_carrera) REFERENCES Carreras(Id_carrera) ON DELETE CASCADE,
    UNIQUE KEY unique_docente_carrera (Id_docente, Id_carrera)
);
