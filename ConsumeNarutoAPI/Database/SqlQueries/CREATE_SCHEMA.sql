CREATE TABLE Villages(
	Id INTEGER NOT NULL,
	[Name] VARCHAR(50) NOT NULL
);

CREATE TABLE VillagesCharacters(
	Id INTEGER NOT NULL,
	[CharacterId] VARCHAR(50) NOT NULL
);


CREATE TABLE Teams(
	Id INTEGER NOT NULL,
	[Name] VARCHAR(50) NOT NULL
);

CREATE TABLE TeamsCharacters(
	Id INTEGER NOT NULL,
	[CharacterId] VARCHAR(50) NOT NULL 
);

CREATE TABLE Clans(
	Id INTEGER NOT NULL,
	[Name] VARCHAR(50) NOT NULL
);

CREATE TABLE ClansCharacters(
	Id INTEGER NOT NULL,
	[CharacterId] VARCHAR(50) NOT NULL 
);

ALTER TABLE Teams
ADD CONSTRAINT pk_Teams PRIMARY KEY(Id,[Name]);

ALTER TABLE Villages
ADD CONSTRAINT pk_Villages PRIMARY KEY(Id,[Name]);

ALTER TABLE TeamsCharacters
ADD CONSTRAINT pk_TeamsCharacters PRIMARY KEY(Id,CharacterId);

ALTER TABLE VillagesCharacters
ADD CONSTRAINT pk_VillagesCharacters PRIMARY KEY(Id,CharacterId);

ALTER TABLE Clans
ADD CONSTRAINT pk_Clans PRIMARY KEY(Id,[Name]);

ALTER TABLE ClansCharacters
ADD CONSTRAINT pk_ClansCharacters PRIMARY KEY(Id,CharacterId);

SELECT * FROM Villages;
SELECT * FROM Teams;
SELECT * FROM VillagesCharacters;
SELECT * FROM TeamsCharacters;
SELECT * FROM Clans;
SELECT * FROM ClansCharacters;