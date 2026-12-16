/* Museum Tour Management: complete database script (CST2550)
   Run this whole file once and on a server that does NOT already have
   a database called Museum_Tour_Management.
   Order: 1. Database and tables
		  2. Stored Procedures
		  3. Sample data											*/

-- ------------------------------------------------------------------------------------------ (separator line added for clear viewing)
/* PART 1: DATABASE AND TABLES */

-- Creating the database
CREATE DATABASE Museum_Tour_Management;
GO

-- Switching to the database in order to create tables and manipulate data
USE Museum_Tour_Management;
GO

-- Guide: the staff member who leads a tour
-- IDENTITY numbers each new row automatically (Microsoft, no date e)
CREATE TABLE Guide(
	GuideId INT IDENTITY(1,1) PRIMARY KEY, -- unique ID for each guide
	GuideName VARCHAR(100) NOT NULL,       -- guide's full name
	GuideLanguages VARCHAR(100),           -- languages spoken
	Phone VARCHAR(30)				       -- guide's contact number
);

-- Exhibit: one painting, artifact or sculpture in the museum
CREATE TABLE Exhibit(
	ExhibitId INT IDENTITY(1,1) PRIMARY KEY, -- unique ID for each exhibit
	ExhibitName VARCHAR(100) NOT NULL,       -- exhibit's name
	Type VARCHAR(30),					     -- Painting, Artifact, Sculpture or Other
	ArtistOrMaker VARCHAR(100),			     -- who made it
	Period VARCHAR(50),					     -- when it was made
	Origin VARCHAR(50),					     -- where it comes from
	Theme VARCHAR(50),					     -- for example: "Anatomy"
	Room VARCHAR(20),					     -- where it is in the museum
	Description VARCHAR(600),                -- short text shown to visitors
	OnDisplay BIT						     -- boolean (1 = can be seen now, 0 = in storage)
);

-- Tour: one guided tour at a set date and time
CREATE TABLE Tour(
	TourId INT IDENTITY(1,1) PRIMARY KEY,		-- unique ID for each tour, created automatically (for example:1, 2, 3...)
	Title VARCHAR(100) NOT NULL,
	Theme VARCHAR(50),			-- what the tour is about
	StartTime DATETIME NOT NULL,-- tour date and time
	DurationMinutes INT,		-- how long the tour lasts
	Language VARCHAR(30),		-- language the tour is given in
	StepFree BIT,				-- 1 = wheelchair and buggy friendly route
	Capacity INT,				-- maximum number of people
	BookedCount INT,			-- places already booked
	Price DECIMAL(6,2),				-- adult ticket price
	Status VARCHAR(10),			-- 'Scheduled' or 'Cancelled'
	GuideId INT NOT NULL FOREIGN KEY REFERENCES Guide(GuideId) -- guide who leads it
);

-- Booking: one visitor's booking for a tour
CREATE TABLE Booking(
	BookingId INT IDENTITY(1,1) PRIMARY KEY,		-- unique ID for each booking, created automatically (for example:1, 2, 3...)
	TourId INT NOT NULL FOREIGN KEY REFERENCES Tour(TourId), -- tour being booked
	VisitorName VARCHAR(100) NOT NULL,		
	VisitorEmail VARCHAR(100),		-- for the booking confirmation
	Adults INT,						-- number of adult tickets
	Children INT,					-- number of child tickets
	Students INT,					-- number of student tickets
	Seniors INT,					-- number of senior tickets
	TotalPrice DECIMAL(9,2),	    -- total cost of the booking
	BookedAt DATETIME,				-- when the booking was made
	Status VARCHAR(20)				-- 'Confirmed' or 'Cancelled'
);

-- TourStop: link table between Tour and Exhibit (resolves the many-to-many)
CREATE TABLE TourStop(
	TourId INT FOREIGN KEY REFERENCES Tour(TourId),			-- which tour
	ExhibitId INT FOREIGN KEY REFERENCES Exhibit(ExhibitId),-- which exhibit
	StopOrder INT,											-- position on the route: 1, 2, 3...
	PRIMARY KEY(TourId, ExhibitId)							-- composite key: the pair must be unique
);

-- ------------------------------------------------------------------------------------------ (separator line added for clear viewing)
/* PART 2: STORED PROCEDURES */

GO

-- Stored procedures for Museum_Tour_Management
-- The app only calls these stored procedures and never writes its own SQL (Microsoft, no date b)

-- Stored procedures for Tour table
-- Stored Procedure GetTours returns every tour (used by TourData.GetTours)
CREATE OR ALTER PROCEDURE GetTours
AS
BEGIN
	SELECT TourId, Title, Theme, StartTime, DurationMinutes, Language, 
		   StepFree, Capacity, BookedCount, Price, Status, GuideId 
	FROM Tour;
END;
GO

-- Stored Procedure GuideExists checks whether GuideId is in the Guide table
-- TourManager uses it before saving a tour so a tour cannot get a guide who does not exist
CREATE OR ALTER PROCEDURE GuideExists
	@GuideId INT
AS
BEGIN
	SELECT CASE WHEN EXISTS(
	SELECT 1 FROM Guide WHERE Guide.GuideId = @GuideId)
	THEN 1 ELSE 0 END AS GuideExists;
END;
GO

-- Stored Procedure SaveTour adds a new tour, then returns the new TourId that SQL Server created
CREATE OR ALTER PROCEDURE SaveTour
	@Title VARCHAR(100),
	@Theme VARCHAR(50),
	@StartTime DATETIME,
	@DurationMinutes INT,
	@Language VARCHAR(30),
	@StepFree BIT,
	@Capacity INT,
	@BookedCount INT,
	@Price DECIMAL(6,2),
	@Status VARCHAR(10),
	@GuideId INT
AS
BEGIN
	INSERT INTO Tour (Title, Theme, StartTime, DurationMinutes, Language, StepFree, Capacity, BookedCount, Price, Status, GuideId)
	VALUES (@Title, @Theme, @StartTime, @DurationMinutes, @Language, @StepFree, @Capacity, @BookedCount, @Price, @Status, @GuideId);

	SELECT CAST(SCOPE_IDENTITY() AS INT) AS NewTourId;
END;
GO

-- Stored Procedure UpdateTour changes an existing tour's details, chosen by its TourId
CREATE OR ALTER PROCEDURE UpdateTour
	@TourId INT,
	@Title VARCHAR(100),
	@Theme VARCHAR(50),
	@StartTime DATETIME,
	@DurationMinutes INT,
	@Language VARCHAR(30),
	@StepFree BIT,
	@Capacity INT,
	@Price DECIMAL(6,2),
	@GuideId INT
AS
BEGIN
	UPDATE Tour
	SET Title = @Title,
		Theme = @Theme,
		StartTime = @StartTime,
		DurationMinutes = @DurationMinutes,
		Language = @Language,
		StepFree = @StepFree,
		Capacity = @Capacity,
		Price = @Price,
		GuideId = @GuideId
	WHERE TourId = @TourId;
END;
GO

-- Stored Procedure DeleteTour removes a tour, chosen by its TourId
CREATE OR ALTER PROCEDURE DeleteTour
	@TourId INT
AS
BEGIN
	DELETE FROM Tour WHERE TourId = @TourId;
END;
GO

-- Stored Procedure CancelTour marks a tour as cancelled (changes only Status)
CREATE OR ALTER PROCEDURE CancelTour
	@TourId INT
AS
BEGIN
	UPDATE Tour SET Status = 'Cancelled' WHERE TourId = @TourId;
END;
GO

-- Stored procedures for Booking table
-- Stored Procedure GetBooking returns a booking by its BookingId
-- TourManager uses it to check whether the booking exists and how many places it had before cancelling
CREATE OR ALTER PROCEDURE GetBooking
	@BookingId INT
AS
BEGIN
	SELECT BookingId, TourId, VisitorName, VisitorEmail, Adults, 
	Children, Students, Seniors, TotalPrice, BookedAt, Status
	FROM Booking
	WHERE BookingId = @BookingId;
END;
GO

-- Stored Procedure SaveBooking saves a booking and adds its places to the tour's BookedCount (in one transaction)
CREATE OR ALTER PROCEDURE SaveBooking
	@TourId INT,
	@VisitorName VARCHAR(100),
	@VisitorEmail VARCHAR(100),
	@Adults INT,
	@Children INT,
	@Students INT,
	@Seniors INT,
	@TotalPrice DECIMAL(9,2),
	@BookedAt DATETIME,
	@Status VARCHAR(20)
AS
BEGIN
	-- Booking and BookedCount are saved together or not at all (Microsoft, no date f)
	SET XACT_ABORT ON; -- if anything fails, undo everything
	BEGIN TRANSACTION;

		-- Save the booking
		INSERT INTO Booking(TourId, VisitorName, VisitorEmail, Adults, Children, Students, Seniors, TotalPrice, BookedAt, Status)
		VALUES(@TourId, @VisitorName, @VisitorEmail, @Adults, @Children, @Students, @Seniors, @TotalPrice, @BookedAt, @Status);

		-- Remember the new ID straight away
		DECLARE @NewBookingId INT = CAST(SCOPE_IDENTITY() AS INT);

		-- Add the places to the tour
		UPDATE Tour
		SET BookedCount = BookedCount + (@Adults + @Children + @Students + @Seniors)
		WHERE TourId = @TourId;

	COMMIT TRANSACTION;

	SELECT @NewBookingId AS NewBookingId;
	
END;
GO

-- Stored Procedure CancelBooking marks a booking as Cancelled and gives its places back to the tour
CREATE OR ALTER PROCEDURE CancelBooking
	@BookingId INT
AS
BEGIN
	-- Booking and BookedCount are saved together or not at all (Microsoft, no date f)
	SET XACT_ABORT ON;
	BEGIN TRANSACTION;

		-- Look up the booking's tour and places (only if it is still confirmed)
		DECLARE @TourId INT, @Places INT;

		SELECT @TourId = TourId,
			   @Places = Adults + Children + Students + Seniors
		FROM Booking
		WHERE BookingId = @BookingId AND Status = 'Confirmed';

		-- Mark the booking as cancelled
		UPDATE Booking
		SET Status = 'Cancelled'
		WHERE BookingId = @BookingId AND Status = 'Confirmed';

		-- Give the places back to the tour
		UPDATE Tour
		SET BookedCount = BookedCount - @Places
		WHERE TourId = @TourId;

	COMMIT TRANSACTION;
END;
GO

-- Stored procedures for Guide table
-- Stored Procedure GetGuides returns every guide (used to fill the guide list in the Admin form)
CREATE OR ALTER PROCEDURE GetGuides
AS
BEGIN
	SELECT GuideId, GuideName, GuideLanguages, Phone 
	FROM Guide;
END;
GO

-- Stored Procedure SaveGuide adds a new guide, then returns the new GuideId that SQL Server created
CREATE OR ALTER PROCEDURE SaveGuide
	@GuideName VARCHAR(100),
	@GuideLanguages VARCHAR(100),
	@Phone VARCHAR(30)
AS
BEGIN
	INSERT INTO Guide (GuideName, GuideLanguages, Phone)
	VALUES (@GuideName, @GuideLanguages, @Phone);

	SELECT CAST(SCOPE_IDENTITY() AS INT) AS NewGuideId;
END;
GO

-- Stored Procedure UpdateGuide changes an existing guide's details, chosen by its GuideId
CREATE OR ALTER PROCEDURE UpdateGuide
	@GuideId INT,
	@GuideName VARCHAR(100),
	@GuideLanguages VARCHAR(100),
	@Phone VARCHAR(30)
AS
BEGIN
	UPDATE Guide
	SET GuideName = @GuideName,
		GuideLanguages = @GuideLanguages,
		Phone = @Phone
	WHERE GuideId = @GuideId;
END;
GO

-- Stored Procedure DeleteGuide removes a guide, chosen by its GuideId
CREATE OR ALTER PROCEDURE DeleteGuide
	@GuideId INT
AS
BEGIN
	DELETE FROM Guide WHERE GuideId = @GuideId;
END;
GO


-- Stored procedures for Exhibit table
-- Stored Procedure GetExhibits returns every exhibit (used to fill the exhibit list in the Admin form)
CREATE OR ALTER PROCEDURE GetExhibits
AS
BEGIN
	SELECT ExhibitId, ExhibitName, Type, ArtistOrMaker, Period, 
	Origin, Theme, Room, Description, OnDisplay
	FROM Exhibit;
END;
GO

-- Stored Procedure SaveExhibit adds a new exhibit, then returns the new ExhibitId that SQL Server created
CREATE OR ALTER PROCEDURE SaveExhibit
	@ExhibitName VARCHAR(100),
	@Type VARCHAR(30),
	@ArtistOrMaker VARCHAR(100),
	@Period VARCHAR(50),
	@Origin VARCHAR(50),
	@Theme VARCHAR(50),
	@Room VARCHAR(20),
	@Description VARCHAR(600),
	@OnDisplay BIT
AS
BEGIN
	INSERT INTO Exhibit (ExhibitName, Type, ArtistOrMaker, Period, Origin, Theme, Room, Description, OnDisplay)
	VALUES (@ExhibitName, @Type, @ArtistOrMaker, @Period, @Origin, @Theme, @Room, @Description, @OnDisplay);

	SELECT CAST(SCOPE_IDENTITY() AS INT) AS NewExhibitId;
END;
GO

-- Stored Procedure UpdateExhibit changes an existing exhibit's details, chosen by its ExhibitId
CREATE OR ALTER PROCEDURE UpdateExhibit
	@ExhibitId INT,
	@ExhibitName VARCHAR(100),
	@Type VARCHAR(30),
	@ArtistOrMaker VARCHAR(100),
	@Period VARCHAR(50),
	@Origin VARCHAR(50),
	@Theme VARCHAR(50),
	@Room VARCHAR(20),
	@Description VARCHAR(600),
	@OnDisplay BIT
AS
BEGIN
	UPDATE Exhibit
	SET ExhibitName = @ExhibitName,
		Type = @Type,
		ArtistOrMaker = @ArtistOrMaker,
		Period = @Period,
		Origin = @Origin,
		Theme = @Theme,
		Room = @Room,
		Description = @Description,
		OnDisplay = @OnDisplay
	WHERE ExhibitId = @ExhibitId;
END;
GO

-- Stored Procedure DeleteExhibit removes an exhibit, chosen by its ExhibitId
CREATE OR ALTER PROCEDURE DeleteExhibit
	@ExhibitId INT
AS
BEGIN
	DELETE FROM Exhibit WHERE ExhibitId = @ExhibitId;
END;
GO

-- Stored procedures for TourStop table
-- Stored Procedure GetTourStops returns the stops of one tour, in route order (stop 1, stop 2, stop 3...)
CREATE OR ALTER PROCEDURE GetTourStops
	@TourId INT
AS
BEGIN
	SELECT TourId, ExhibitId, StopOrder
	FROM TourStop
	WHERE TourId = @TourId
	ORDER BY StopOrder;
END;
GO

-- Stored Procedure SaveTourStop adds an exhibit as a stop on a tour (no IDENTITY is used since both TourId and ExhibitId are the key of the table)
CREATE OR ALTER PROCEDURE SaveTourStop
	@TourId INT,
	@ExhibitId INT,
	@StopOrder INT
AS
BEGIN
	INSERT INTO TourStop (TourId, ExhibitId, StopOrder)
	VALUES (@TourId, @ExhibitId, @StopOrder);
END;
GO

-- Stored Procedure DeleteTourStop removes one stop chosen by its TourId and ExhibitId
CREATE OR ALTER PROCEDURE DeleteTourStop
	@TourId INT,
	@ExhibitId INT
AS
BEGIN
	DELETE FROM TourStop 
	WHERE TourId = @TourId AND
		  ExhibitId = @ExhibitId;
END;
GO

-- ------------------------------------------------------------------------------------------ (separator line added for clear viewing)
/* PART 3: SAMPLE DATA */
-- Sample data for Museum_Tour_Management (S1-14)
-- Theme: Leonardo da Vinci
-- Sources: Rohini (paintings), Laura (science, anatomy and
-- engineering) and Vihaan (guides, tours, inventions and
-- test-case rows), all in docs/research/.

-- This part runs on the empty tables created in Part 1.
-- If a run fails partway, IDENTITY numbers are not given back, so delete
-- the database and run this whole file again.

GO

-- All the inserts run as ONE transaction: either every row is added,
-- or none is. If the script is run a second time, the Guide insert
-- fails on a duplicate key, XACT_ABORT stops the script and undoes
-- everything, so Tour IDs never shift and BookedCount stays correct.
-- One transaction: if any insert fails, nothing is saved (Microsoft, no date f)
SET XACT_ABORT ON;
BEGIN TRANSACTION;

-- Rows are inserted parent first, because of the foreign keys:
-- Guide and Exhibit first, then Tour (needs Guide),
-- then Booking (needs Tour) and TourStop (needs Tour and Exhibit).


-- Guide: 4 guides. GuideId is IDENTITY, but the sample IDs are kept fixed
-- (1 to 4) because tours and tests point at them. IDENTITY_INSERT ON lets
-- us type the IDs; it is switched OFF again straight after.
-- Guide 4 speaks no English (test case: should not lead an English tour).
SET IDENTITY_INSERT Guide ON;
INSERT INTO Guide (GuideId, GuideName, GuideLanguages, Phone) VALUES
(1, 'Giulia Ferrari', 'English, Italian', '07700 900101'),
(2, 'Lucas Martin', 'English, French', '07700 900102'),
(3, 'Amara Okoye', 'English', '07700 900103'),
(4, 'Marco Bianchi', 'Italian, French', '07700 900104');
SET IDENTITY_INSERT Guide OFF;

-- Exhibit: 42 exhibits. The museum shows reproductions,
-- facsimiles and models; each description says where the original is.
--   1-14  (paintings, inventions, sculpture)
--   15-22 (anatomy, science, engineering)
--   23-42 (paintings)
-- Test cases: exhibit 6 is NOT on display (OnDisplay = 0) and is in no tour;
-- 11 is the only Artifact and 14 the only Sculpture.
-- An apostrophe inside text is written twice, e.g. 'Ginevra de'' Benci'.
-- ExhibitId is IDENTITY: the IDs 1 to 42 are kept fixed the same way.
-- Only one table can have IDENTITY_INSERT ON at a time, so Guide is OFF first.
SET IDENTITY_INSERT Exhibit ON;
INSERT INTO Exhibit (ExhibitId, ExhibitName, Type, ArtistOrMaker, Period, Origin, Theme, Room, Description, OnDisplay) VALUES
(1, 'Mona Lisa (reproduction)', 'Painting', 'Leonardo da Vinci', 'c.1503', 'Italy', 'Portraiture', 'Painting Hall',
 'Portrait begun around 1503, thought to show Lisa Gherardini, the wife of a Florentine merchant. Leonardo kept working on it for years and never handed it over. Today about 20,000 people a day queue to see it. Original: Louvre, Paris.', 1),
(2, 'The Last Supper (projection)', 'Painting', 'Leonardo da Vinci', 'c.1495 to 1498', 'Italy', 'Religious Art', 'Chapel Gallery',
 'Christ''s last meal with his apostles, painted on the wall of a convent dining room. Leonardo tried painting on dry plaster, and the paint began flaking within his lifetime. Visitors now see it in short timed slots. Original: Santa Maria delle Grazie, Milan.', 1),
(3, 'Lady with an Ermine (reproduction)', 'Painting', 'Leonardo da Vinci', 'c.1489 to 1491', 'Italy', 'Portraiture', 'Painting Hall',
 'Portrait of Cecilia Gallerani, painted in Milan around 1489 to 1491. The ermine she holds was a symbol linked to her patron, Ludovico Sforza, Duke of Milan. Original: Czartoryski Museum, Krakow.', 1),
(4, 'Virgin of the Rocks, London version (reproduction)', 'Painting', 'Leonardo da Vinci', '1491 to 1508', 'Italy', 'Religious Art', 'Chapel Gallery',
 'The Virgin Mary, the infant Christ and John the Baptist in a rocky landscape. Leonardo painted two versions; this is the later one, finished in 1508. Original: National Gallery, London. The first version is in the Louvre.', 1),
(5, 'Ginevra de'' Benci (reproduction)', 'Painting', 'Leonardo da Vinci', 'c.1474 to 1478', 'Italy', 'Portraiture', 'Painting Hall',
 'Portrait of a young Florentine woman, painted around 1474 to 1478 when Leonardo was in his twenties. It is the only painting by Leonardo in the Americas. Original: National Gallery of Art, Washington.', 1),
(6, 'Vitruvian Man (facsimile)', 'Other', 'Leonardo da Vinci', 'c.1490', 'Italy', 'Science', 'Anatomy Room',
 'A man inside a circle and a square, showing the ideal human proportions described by the Roman architect Vitruvius. The original is drawn on paper that light damages, so it is shown only for a few weeks every six years. Original: Gallerie dell''Accademia, Venice.', 0),
(7, 'The Skull Sectioned (facsimile)', 'Other', 'Leonardo da Vinci', '1489', 'Italy', 'Anatomy', 'Anatomy Room',
 'Drawings from 1489 showing the human skull cut open in sections, part of Leonardo''s study of how the brain connects to the senses. Original: Royal Collection, Windsor.', 1),
(8, 'Flying machine (working model)', 'Other', 'Museum workshop', 'Design c.1488', 'Italy', 'Invention', 'Workshop',
 'Working model built from Leonardo''s designs for a flying machine with flapping wings, powered by a person. It could never have flown, but it shows how closely he studied the flight of birds.', 1),
(9, 'Armoured car (working model)', 'Other', 'Museum workshop', 'Design c.1487', 'Italy', 'Invention', 'Workshop',
 'Model of the armoured fighting vehicle Leonardo designed for the Duke of Milan, moved by men turning cranks inside and armed with cannons around its edge.', 1),
(10, 'Golden Horn bridge (model)', 'Other', 'Museum workshop', 'Design 1502', 'Italy', 'Invention', 'Workshop',
 'Model of the single span bridge Leonardo offered in 1502 to the Ottoman sultan Bayezid II, to cross the Golden Horn in Istanbul. It was never built in his lifetime.', 1),
(11, 'Viola organista (reconstruction)', 'Artifact', 'Slawomir Zubrzycki', 'Renaissance design, built 2013', 'Poland', 'Invention', 'Workshop',
 'A keyboard instrument Leonardo designed in which wheels covered in horsehair rub the strings, like a bow. It was first built in 2013 by the Polish maker Slawomir Zubrzycki, from drawings in the Codex Atlanticus.', 1),
(12, 'Codex Leicester pages (facsimile)', 'Other', 'Leonardo da Vinci', 'c.1506 to 1510', 'Italy', 'Science', 'Nature Gallery',
 'Pages from Leonardo''s notebook on water, rock and light, written in mirror writing around 1506 to 1510. Bill Gates bought it in 1994 for $30.8 million, a record for a manuscript.', 1),
(13, 'Map of Imola (facsimile)', 'Other', 'Leonardo da Vinci', '1502', 'Italy', 'Science', 'Nature Gallery',
 'The town of Imola drawn in 1502 for Cesare Borgia, as if seen from directly above. It is one of the earliest accurate town plans of its kind. Original: Royal Collection, Windsor.', 1),
(14, 'Leonardo''s Horse (scale model)', 'Sculpture', 'After Nina Akamu', 'Design 1482, cast 1999', 'Italy', 'Sculpture', 'Sculpture Court',
 'Leonardo spent years on a giant bronze horse for the Duke of Milan, but in 1494 the bronze was used for cannons and French soldiers later destroyed the clay model. A full size version, 7.3 metres tall, was unveiled in Milan in 1999.', 1),
(15, 'The Fetus in the Womb (facsimile)', 'Other', 'Leonardo da Vinci', 'c.1511', 'Italy', 'Anatomy', 'Anatomy Room',
 'Leonardo draws the fetus curled inside the uterus, trying to understand pregnancy and reproduction through observation. Original: Royal Collection, Windsor.', 1),
(16, 'The Vertebral Column (facsimile)', 'Other', 'Leonardo da Vinci', 'c.1510 to 1511', 'Italy', 'Anatomy', 'Anatomy Room',
 'Studies the structure and curve of the spine, showing his careful, part by part approach to the skeleton. Original: Royal Collection, Windsor.', 1),
(17, 'Cardiovascular System and Organs of a Woman (facsimile)', 'Other', 'Leonardo da Vinci', 'c.1509 to 1510', 'Italy', 'Anatomy', 'Anatomy Room',
 'Combines the heart, blood vessels and internal organs inside a torso outline, linking structure to function. Original: Royal Collection, Windsor.', 1),
(18, 'Bones, Muscles and Tendons of the Hand (facsimile)', 'Other', 'Leonardo da Vinci', 'c.1510 to 1511', 'Italy', 'Anatomy', 'Anatomy Room',
 'Builds the hand up layer by layer, from the bones to the deep muscles and tendons, to show how the fingers move. Original: Royal Collection, Windsor.', 1),
(19, 'Studies of Water (facsimile)', 'Other', 'Leonardo da Vinci', 'c.1510 to 1512', 'Italy', 'Science', 'Nature Gallery',
 'Records the eddies and air bubbles of water falling from a sluice into a pool, treating moving water as a system with rules. Original: Royal Collection, Windsor.', 1),
(20, 'Aerial Screw (working model)', 'Other', 'Museum workshop', 'Design c.1487 to 1490', 'Italy', 'Invention', 'Workshop',
 'A spiral rotor meant to bite into the air and lift itself, an early idea of vertical flight. Original drawing: Manuscript B, Institut de France, Paris.', 1),
(21, 'Self-Supporting Bridge (model)', 'Other', 'Museum workshop', 'Design date disputed', 'Italy', 'Invention', 'Workshop',
 'Beams arranged so they hold each other in place, with no permanent fastenings. Original drawing: Codex Atlanticus, Biblioteca Ambrosiana, Milan.', 1),
(22, 'Self-Propelling Cart (working model)', 'Other', 'Museum workshop', 'Design c.1478', 'Italy', 'Invention', 'Workshop',
 'A spring driven cart often cited as an early step toward programmable, automated vehicles. Original drawing: Codex Atlanticus, Biblioteca Ambrosiana, Milan.', 1),
(23, 'Baptism of Christ (reproduction)', 'Painting', 'Andrea del Verrocchio and Leonardo da Vinci', '1472 to 1475', 'Florence, Italy', 'Religious Art', 'Chapel Gallery',
 'It depicts John the Baptist baptising Jesus Christ in the River Jordan. Leonardo is believed to have painted parts of the work, including an angel and elements of the landscape.', 1),
(24, 'The Annunciation (reproduction)', 'Painting', 'Leonardo da Vinci', '1472 to 1475', 'Florence, Italy', 'Religious Art', 'Chapel Gallery',
 'It depicts the Angel Gabriel announcing to the Virgin Mary that she will give birth to Jesus Christ.', 1),
(25, 'Saint Jerome in the Wilderness (reproduction)', 'Painting', 'Leonardo da Vinci', '1481 to 1482', 'Probably Florence, Italy', 'Religious Art', 'Chapel Gallery',
 'The unfinished painting depicts Saint Jerome praying and performing penance in the wilderness, with a lion beside him.', 1),
(26, 'Adoration of the Magi (reproduction)', 'Painting', 'Leonardo da Vinci', '1481 to 1482', 'Florence, Italy', 'Religious Art', 'Chapel Gallery',
 'The unfinished painting depicts the three Wise Men offering gifts to the infant Jesus, who sits with the Virgin Mary.', 1),
(27, 'Virgin of the Rocks, Paris version (reproduction)', 'Painting', 'Leonardo da Vinci, Ambrogio and Evangelista de Predis', '1483 to 1486', 'Milan, Italy', 'Religious Art', 'Chapel Gallery',
 'It depicts the Virgin Mary, baby Jesus, the infant John the Baptist and an angel gathered inside a rocky grotto.', 1),
(28, 'The Battle of Anghiari (reproduction)', 'Painting', 'Leonardo da Vinci', '1503 to 1505', 'Florence, Italy', 'History', 'Painting Hall',
 'It was intended to depict the Battle of Anghiari in 1440, showing soldiers fighting fiercely for a standard during the conflict between Florence and Milan.', 1),
(29, 'The Virgin and Child with Saint Anne (reproduction)', 'Painting', 'Leonardo da Vinci', '1503 to 1519', 'Florence, Italy', 'Religious Art', 'Chapel Gallery',
 'It depicts the Virgin Mary sitting on her mother Saint Anne''s lap, while reaching towards the infant Jesus, who plays with a lamb.', 1),
(30, 'The Virgin and Child with Saint Anne and Saint John the Baptist (reproduction)', 'Other', 'Leonardo da Vinci', '1499 to 1500', 'Florence, Italy', 'Religious Art', 'Chapel Gallery',
 'This preparatory drawing depicts the Virgin Mary, the infant Jesus, Saint Anne and the young Saint John the Baptist together.', 1),
(31, 'The Madonna of the Carnation (reproduction)', 'Painting', 'Leonardo da Vinci', '1473', 'Florence, Italy', 'Religious Art', 'Chapel Gallery',
 'It depicts the Virgin Mary holding the infant Jesus while presenting a small carnation flower, symbolising religious love and sacrifice.', 1),
(32, 'The Benois Madonna (reproduction)', 'Painting', 'Leonardo da Vinci', '1478 to 1480', 'Florence, Italy', 'Religious Art', 'Chapel Gallery',
 'It depicts the Virgin Mary smiling as she holds the infant Jesus, who reaches towards a small flower in her hand.', 1),
(33, 'Portrait of a Musician (reproduction)', 'Painting', 'Leonardo da Vinci (attributed)', '1483 to 1487', 'Milan, Italy', 'Portraiture', 'Painting Hall',
 'It portrays a young man holding a sheet of musical notation, suggesting a connection to music and courtly life.', 1),
(34, 'La Belle Ferronniere (reproduction)', 'Painting', 'Leonardo da Vinci (attributed)', '1490 to 1497', 'Milan, Italy', 'Portraiture', 'Painting Hall',
 'It portrays a woman wearing a delicate headband and jewellery, with her face turned slightly towards the viewer. Her identity remains uncertain.', 1),
(35, 'Portrait of Isabella d''Este (reproduction)', 'Other', 'Leonardo da Vinci', '1499 to 1500', 'Probably Mantua, Italy', 'Portraiture', 'Painting Hall',
 'It portrays Isabella d''Este, a noblewoman and influential patron of the arts, shown in profile wearing elaborate Renaissance clothing.', 1),
(36, 'Saint John the Baptist (reproduction)', 'Painting', 'Leonardo da Vinci', '1513 to 1516', 'Probably Rome, Italy', 'Religious Art', 'Chapel Gallery',
 'Saint John the Baptist is shown pointing upwards with a mysterious smile, symbolising faith and the announcement of Christ.', 1),
(37, 'La Scapigliata (reproduction)', 'Painting', 'Leonardo da Vinci (attributed)', '1500 to 1508', 'Probably Florence, Italy', 'Portraiture', 'Painting Hall',
 'An unfinished painting of a young woman with softly modelled features and loosely flowing hair, showing Leonardo''s delicate shading and attention to human expression.', 1),
(38, 'Salvator Mundi (reproduction)', 'Painting', 'Leonardo da Vinci (attributed, possible workshop involvement)', '1499 to 1510', 'Probably Milan, Italy', 'Religious Art', 'Chapel Gallery',
 'Jesus Christ faces the viewer with one hand raised in blessing while holding a transparent crystal orb, symbolising his role as Saviour of the World.', 1),
(39, 'Madonna Litta (reproduction)', 'Painting', 'Attributed to Leonardo da Vinci, possibly finished by his workshop', '1490 to 1491', 'Milan, Italy', 'Religious Art', 'Chapel Gallery',
 'The Virgin Mary breastfeeds the infant Jesus while gazing tenderly at him, expressing maternal love and the sacred bond between mother and child.', 1),
(40, 'Sala delle Asse (reproduction)', 'Painting', 'Leonardo da Vinci, with possible workshop assistance', '1498', 'Milan, Italy', 'History', 'Painting Hall',
 'A decorative mural in Sforza Castle featuring an elaborate canopy of interwoven tree branches, leaves and painted knots that create the illusion of a natural woodland shelter.', 1),
(41, 'Madonna of the Yarnwinder, Buccleuch (reproduction)', 'Painting', 'Leonardo da Vinci, with possible workshop assistance', '1501', 'Florence, Italy', 'Religious Art', 'Chapel Gallery',
 'The Virgin Mary watches the infant Jesus reach towards a yarnwinder, which resembles a cross and symbolises his future suffering and crucifixion.', 1),
(42, 'Madonna of the Yarnwinder, Lansdowne (reproduction)', 'Painting', 'Leonardo da Vinci (attributed), with possible workshop assistance', '1501 to 1507', 'Probably Florence or Milan, Italy', 'Religious Art', 'Chapel Gallery',
 'The Virgin Mary and infant Jesus are shown beside a yarnwinder, which resembles a cross and foreshadows Jesus''s future crucifixion.', 1);
SET IDENTITY_INSERT Exhibit OFF;


-- Tour: 7 tours. TourId is IDENTITY, so it is LEFT OUT here:
-- SQL Server numbers them 1 to 7 in the order below.
-- Dates use the 'YYYY-MM-DDThh:mm:ss' format, which SQL Server reads
-- the same way on every computer.
-- Test cases: tour 1 is full (20 of 20), tour 4 is empty,
-- tour 5 is Cancelled, tour 7 has exactly 1 place left, tours 1-3 share a day.
INSERT INTO Tour (Title, Theme, StartTime, DurationMinutes, Language, StepFree, Capacity, BookedCount, Price, Status, GuideId) VALUES
('The Painter''s Eye', 'Painting', '2027-06-28T10:00:00', 60, 'English', 1, 20, 20, 15.00, 'Scheduled', 1),   -- tour 1
('Inside the Inventor''s Workshop', 'Invention', '2027-06-28T11:30:00', 75, 'English', 1, 15, 6, 12.00, 'Scheduled', 3),   -- tour 2
('L''occhio del pittore', 'Painting', '2027-06-28T14:00:00', 60, 'Italian', 1, 20, 4, 15.00, 'Scheduled', 4),   -- tour 3
('Le corps humain', 'Anatomy', '2027-06-29T10:00:00', 45, 'French', 0, 12, 0, 10.00, 'Scheduled', 2),   -- tour 4
('Notebooks of Nature', 'Science', '2027-06-29T15:00:00', 45, 'English', 0, 15, 3, 10.00, 'Cancelled', 3),   -- tour 5
('Leonardo Highlights', 'Mixed', '2027-06-30T10:30:00', 90, 'English', 0, 20, 12, 20.00, 'Scheduled', 1),   -- tour 6
('Faith and Light', 'Religious Art', '2027-06-30T14:00:00', 60, 'English', 1, 6, 5, 15.00, 'Scheduled', 2);   -- tour 7


-- Booking: BookingId is IDENTITY, so it is LEFT OUT here.
-- Ticket prices (same rates as TourManager): adult = tour price,
-- child 50% off, student 20% off, senior 30% off. TotalPrice = sum of all the tickets.
-- For each tour, the places in its Confirmed bookings add up to
-- that tour's BookedCount. The Cancelled booking does not count.
-- Booking 8 is on the cancelled tour 5: the visitor must be told.
INSERT INTO Booking (TourId, VisitorName, VisitorEmail, Adults, Children, Students, Seniors, TotalPrice, BookedAt, Status) VALUES
(1, 'Emma Clarke', 'emma.clarke@example.com', 2, 2, 0, 0, 45.00, '2026-11-02T09:15:00', 'Confirmed'),   -- booking 1
(1, 'Daniel Wright', 'daniel.wright@example.com', 1, 0, 1, 0, 27.00, '2026-11-04T14:40:00', 'Confirmed'),   -- booking 2
(1, 'Ravi Patel', 'ravi.patel@example.com', 2, 10, 0, 0, 105.00, '2026-11-06T11:05:00', 'Confirmed'),   -- booking 3
(1, 'Margaret Hill', 'margaret.hill@example.com', 0, 0, 0, 2, 21.00, '2026-11-08T16:20:00', 'Confirmed'),   -- booking 4
(2, 'Sophie Laurent', 'sophie.laurent@example.com', 2, 2, 0, 0, 36.00, '2026-11-04T10:30:00', 'Confirmed'),   -- booking 5
(2, 'Tom Becker', 'tom.becker@example.com', 0, 0, 2, 0, 19.20, '2026-11-10T13:00:00', 'Confirmed'),   -- booking 6
(3, 'Luca Romano', 'luca.romano@example.com', 2, 1, 0, 1, 48.00, '2026-11-06T18:45:00', 'Confirmed'),   -- booking 7
(5, 'Hannah Moore', 'hannah.moore@example.com', 1, 0, 1, 1, 25.00, '2026-11-02T12:10:00', 'Confirmed'),   -- booking 8
(6, 'Chen Wei', 'chen.wei@example.com', 2, 2, 0, 0, 60.00, '2026-11-08T09:50:00', 'Confirmed'),   -- booking 9
(6, 'Priya Nair', 'priya.nair@example.com', 1, 0, 3, 0, 68.00, '2026-11-10T15:35:00', 'Confirmed'),   -- booking 10
(6, 'George Evans', 'george.evans@example.com', 0, 0, 0, 4, 56.00, '2026-11-12T10:00:00', 'Confirmed'),   -- booking 11
(6, 'Olivia Brown', 'olivia.brown@example.com', 2, 0, 0, 0, 40.00, '2026-11-04T17:25:00', 'Cancelled'),   -- booking 12
(7, 'Isabelle Dupont', 'isabelle.dupont@example.com', 2, 0, 0, 1, 40.50, '2026-11-12T11:40:00', 'Confirmed'),   -- booking 13
(7, 'Kwame Asante', 'kwame.asante@example.com', 1, 1, 0, 0, 22.50, '2026-11-13T14:15:00', 'Confirmed');   -- booking 14


-- TourStop: which exhibits each tour visits, and in what order.
INSERT INTO TourStop (TourId, ExhibitId, StopOrder) VALUES
(1, 1, 1),   -- Mona Lisa (reproduction)
(1, 2, 2),   -- The Last Supper (projection)
(1, 3, 3),   -- Lady with an Ermine (reproduction)
(1, 4, 4),   -- Virgin of the Rocks, London version (reproduction)
(1, 5, 5),   -- Ginevra de' Benci (reproduction)

(2, 20, 1),   -- Aerial Screw (working model)
(2, 8, 2),   -- Flying machine (working model)
(2, 22, 3),   -- Self-Propelling Cart (working model)
(2, 9, 4),   -- Armoured car (working model)
(2, 21, 5),   -- Self-Supporting Bridge (model)
(2, 10, 6),   -- Golden Horn bridge (model)
(2, 11, 7),   -- Viola organista (reconstruction)

(3, 1, 1),   -- Mona Lisa (reproduction)
(3, 2, 2),   -- The Last Supper (projection)
(3, 3, 3),   -- Lady with an Ermine (reproduction)

(4, 15, 1),   -- The Fetus in the Womb (facsimile)
(4, 16, 2),   -- The Vertebral Column (facsimile)
(4, 17, 3),   -- Cardiovascular System and Organs of a Woman (facsimile)
(4, 7, 4),   -- The Skull Sectioned (facsimile)
(4, 18, 5),   -- Bones, Muscles and Tendons of the Hand (facsimile)

(5, 12, 1),   -- Codex Leicester pages (facsimile)
(5, 13, 2),   -- Map of Imola (facsimile)
(5, 19, 3),   -- Studies of Water (facsimile)

(6, 1, 1),   -- Mona Lisa (reproduction)
(6, 8, 2),   -- Flying machine (working model)
(6, 14, 3),   -- Leonardo's Horse (scale model)
(6, 7, 4),   -- The Skull Sectioned (facsimile)
(6, 12, 5),   -- Codex Leicester pages (facsimile)

(7, 24, 1),   -- The Annunciation (reproduction)
(7, 23, 2),   -- Baptism of Christ (reproduction)
(7, 27, 3),   -- Virgin of the Rocks, Paris version (reproduction)
(7, 29, 4),   -- The Virgin and Child with Saint Anne (reproduction)
(7, 36, 5);   -- Saint John the Baptist (reproduction)

COMMIT TRANSACTION;
GO