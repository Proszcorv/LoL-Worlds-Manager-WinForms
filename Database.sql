CREATE TABLE Teams (
    TeamSK INT PRIMARY KEY IDENTITY(1,1),
    TeamCode NVARCHAR(10) NOT NULL UNIQUE,
    Region NVARCHAR(10) NOT NULL
);

CREATE TABLE Players (
    PlayerSK INT PRIMARY KEY IDENTITY(1,1),
    IGN NVARCHAR(50) NOT NULL,
    Role NVARCHAR(20) NOT NULL,
    TeamFK INT NOT NULL,
    
    CONSTRAINT FK_Players_Teams FOREIGN KEY (TeamFK) REFERENCES Teams(TeamSK)
);

CREATE TABLE Matches (
    MatchSK INT PRIMARY KEY IDENTITY(1,1),
    Team1FK INT NOT NULL,
    Team2FK INT NOT NULL,
    Score NVARCHAR(10) NOT NULL,
    Stage NVARCHAR(50),
    MatchDate DATE,
    
    CONSTRAINT FK_Matches_Team1 FOREIGN KEY (Team1FK) REFERENCES Teams(TeamSK),
    CONSTRAINT FK_Matches_Team2 FOREIGN KEY (Team2FK) REFERENCES Teams(TeamSK),
    CONSTRAINT CK_NoSelfMatch CHECK (Team1FK <> Team2FK)
);
GO

INSERT INTO Teams (TeamCode, Region) VALUES 
('T1', 'LCK'),
('KT', 'LCK'),
('GEN', 'LCK'),
('HLE', 'LCK'),
('TES', 'LPL'),
('AL', 'LPL'),
('G2', 'LEC'),
('CFO', 'PCS'); 


INSERT INTO Players (IGN, Role, TeamFK) VALUES 
('Doran', 'Top', 1), ('Oner', 'Jungle', 1), ('Faker', 'Mid', 1), ('Gumayusi', 'Bot', 1), ('Keria', 'Support', 1);

INSERT INTO Players (IGN, Role, TeamFK) VALUES 
('PerfecT', 'Top', 2), ('Cuzz', 'Jungle', 2), ('Bdd', 'Mid', 2), ('deokdam', 'Bot', 2), ('Peter', 'Support', 2);

INSERT INTO Players (IGN, Role, TeamFK) VALUES 
('Kiin', 'Top', 3), ('Canyon', 'Jungle', 3), ('Chovy', 'Mid', 3), ('Ruler', 'Bot', 3), ('Duro', 'Support', 3);

INSERT INTO Players (IGN, Role, TeamFK) VALUES 
('Zeus', 'Top', 4), ('Peanut', 'Jungle', 4), ('Zeka', 'Mid', 4), ('Viper', 'Bot', 4), ('Delight', 'Support', 4);

INSERT INTO Players (IGN, Role, TeamFK) VALUES 
('369', 'Top', 5), ('Kanavi', 'Jungle', 5), ('Creme', 'Mid', 5), ('JackeyLove', 'Bot', 5), ('Hang', 'Support', 5);

INSERT INTO Players (IGN, Role, TeamFK) VALUES 
('Flandre', 'Top', 6), ('Tarzan', 'Jungle', 6), ('Shanks', 'Mid', 6), ('Hope', 'Bot', 6), ('Kael', 'Support', 6);

INSERT INTO Players (IGN, Role, TeamFK) VALUES 
('BrokenBlade', 'Top', 7), ('SkewMond', 'Jungle', 7), ('Caps', 'Mid', 7), ('Hans Sama', 'Bot', 7), ('Labrov', 'Support', 7);

INSERT INTO Players (IGN, Role, TeamFK) VALUES 
('Rest', 'Top', 8), ('JunJia', 'Jungle', 8), ('HongQ', 'Mid', 8), ('Doggo', 'Bot', 8), ('Kaiwing', 'Support', 8);

INSERT INTO Matches (Team1FK, Team2FK, Score, Stage, MatchDate) VALUES (2, 1, '2 - 3', 'FINALS', '2025-11-09');

INSERT INTO Matches (Team1FK, Team2FK, Score, Stage, MatchDate) VALUES (1, 5, '3 - 0', 'SEMIFINALS', '2025-11-02');

INSERT INTO Matches (Team1FK, Team2FK, Score, Stage, MatchDate) VALUES (3, 2, '1 - 3', 'SEMIFINALS', '2025-11-01');

INSERT INTO Matches (Team1FK, Team2FK, Score, Stage, MatchDate) VALUES (6, 1, '2 - 3', 'QUARTERFINALS', '2025-10-31');

INSERT INTO Matches (Team1FK, Team2FK, Score, Stage, MatchDate) VALUES (5, 7, '3 - 1', 'QUARTERFINALS', '2025-10-30');

INSERT INTO Matches (Team1FK, Team2FK, Score, Stage, MatchDate) VALUES (2, 8, '3 - 0', 'QUARTERFINALS', '2025-10-29');

INSERT INTO Matches (Team1FK, Team2FK, Score, Stage, MatchDate) VALUES (3, 4, '3 - 1', 'QUARTERFINALS', '2025-10-28');
GO