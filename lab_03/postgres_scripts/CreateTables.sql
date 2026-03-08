CREATE TABLE "Users" (
	Id bigint GENERATED ALWAYS AS IDENTITY (START WITH 1 INCREMENT BY 1) CHECK (Id > 0),
	Role VARCHAR(32) NOT NULL,
	Email varchar(32) NOT NULL UNIQUE,
	"Password" varchar(64) NOT NULL,
	FirstName VARCHAR(32),
	LastName VARCHAR(32),
	RegDate TIMESTAMP NOT NULL,
	PRIMARY KEY (Id)
);

CREATE TABLE "Planes" (
	"Id" bigint GENERATED ALWAYS AS IDENTITY (START WITH 1 INCREMENT BY 1) CHECK ("Id" > 0),
	"Manufacturer" VARCHAR(32) NOT NULL,
	"Model" VARCHAR(16) NOT NULL,
	"EconomyClassNum" integer NOT NULL CHECK ("EconomyClassNum" >= 0),
	"BusinessClassNum" integer NOT NULL CHECK ("BusinessClassNum" >= 0),
	"FirstClassNum" integer NOT NULL CHECK ("FirstClassNum" >= 0),
	PRIMARY KEY ("Id")
);

CREATE TABLE "Flights" (
	"Id" bigint GENERATED ALWAYS AS IDENTITY (START WITH 1 INCREMENT BY 1) CHECK ("Id" > 0),
	"PlaneId" bigint NOT NULL CHECK ("PlaneId" > 0),
	"DeparturePoint" VARCHAR(32) NOT NULL,
	"ArrivalPoint" VARCHAR(32) NOT NULL,
	"DepartureDateTime" TIMESTAMP(3) NOT NULL,
	"ArrivalDateTime" TIMESTAMP(3) NOT NULL,
	PRIMARY KEY ("Id"),
	CHECK ("ArrivalDateTime" > "DepartureDateTime"),
	CONSTRAINT FK_PLANES_ID
	FOREIGN KEY ("PlaneId") REFERENCES "Planes" ("Id")
	ON DELETE CASCADE
);

CREATE TABLE "Orders" (
	Id bigint GENERATED ALWAYS AS IDENTITY (START WITH 1 INCREMENT BY 1) CHECK (Id > 0),
	UserId bigint NOT NULL CHECK (UserId > 0),
	Status VARCHAR(16) NOT NULL,
	PRIMARY KEY (Id),
	CONSTRAINT FK_USERS_ID
	FOREIGN KEY (UserId) REFERENCES "Users" (Id)
	ON DELETE CASCADE
);

CREATE TABLE "Tickets" (
	"Id" bigint GENERATED ALWAYS AS IDENTITY (START WITH 1 INCREMENT BY 1) CHECK ("Id" > 0),
	"FlightId" bigint NOT NULL CHECK ("FlightId" > 0),
	"OrderId" bigint CHECK ("OrderId" >= 0),
	"Row" int NOT NULL CHECK ("Row" > 0),
	"Place" char NOT NULL,
	"Class" VARCHAR(16) NOT NULL,
	"Refund" SMALLINT NOT NULL,
	"Price" money,
	PRIMARY KEY ("Id"),
	CONSTRAINT FK_FLIGHTS_ID
	FOREIGN KEY ("FlightId") REFERENCES "Flights" ("Id")
	ON DELETE CASCADE
);

CREATE TABLE "Services" (
	Id bigint GENERATED ALWAYS AS IDENTITY (START WITH 1 INCREMENT BY 1) CHECK (Id > 0),
	"Name" VARCHAR(64) NOT NULL,
	Price money NOT NULL,
	EconomyClass SMALLINT NOT NULL,
	BusinessClass SMALLINT NOT NULL,
	FirstClass SMALLINT NOT NULL,
	PRIMARY KEY (Id)
);

CREATE TABLE "ServiceTicket" (
	TicketsId bigint CHECK (TicketsId > 0),
	ServicesId bigint CHECK (ServicesId > 0),
	PRIMARY KEY (TicketsId, ServicesId),
	CONSTRAINT FK_TICKETS_2_ID
	FOREIGN KEY (TicketsId) REFERENCES "Tickets" ("Id")
	ON DELETE CASCADE,
	CONSTRAINT FK_SERVICES_ID
	FOREIGN KEY (ServicesId) REFERENCES "Services" (Id)
	ON DELETE CASCADE
);
