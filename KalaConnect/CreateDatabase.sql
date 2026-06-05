-- =========================
-- USERS TABLE
-- =========================
CREATE TABLE Users (
    UserID INT PRIMARY KEY IDENTITY(1,1),
    FullName NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100) UNIQUE NOT NULL,
    Password NVARCHAR(100) NOT NULL,
    Role NVARCHAR(20) NOT NULL, -- Admin / Artist / Organizer / User
    CreatedDate DATETIME DEFAULT GETDATE()
);

-- =========================
-- ARTISTS TABLE
-- =========================
CREATE TABLE Artists (
    ArtistID INT PRIMARY KEY IDENTITY(1,1),
    UserID INT FOREIGN KEY REFERENCES Users(UserID),
    ArtCategory NVARCHAR(100),
    ExperienceYears INT,
    Bio NVARCHAR(MAX),
    ProfileImagePath NVARCHAR(255)
);

-- =========================
-- ORGANIZERS TABLE
-- =========================
CREATE TABLE Organizers (
    OrganizerID INT PRIMARY KEY IDENTITY(1,1),
    UserID INT FOREIGN KEY REFERENCES Users(UserID),
    OrganizationName NVARCHAR(150),
    ContactNumber NVARCHAR(20),
    Description NVARCHAR(MAX)
);

-- =========================
-- EVENTS TABLE
-- =========================
CREATE TABLE Events (
    EventID INT PRIMARY KEY IDENTITY(1,1),
    OrganizerID INT FOREIGN KEY REFERENCES Organizers(OrganizerID),
    EventTitle NVARCHAR(150),
    EventDescription NVARCHAR(MAX),
    EventDate DATE,
    Location NVARCHAR(150),
    CreatedDate DATETIME DEFAULT GETDATE()
);

-- =========================
-- SCHOLARSHIPS TABLE (Information Portal Only)
-- =========================
CREATE TABLE Scholarships (
    ScholarshipID INT PRIMARY KEY IDENTITY(1,1),
    Title NVARCHAR(200),
    Description NVARCHAR(MAX),
    Eligibility NVARCHAR(MAX),
    LastDate DATE,
    OfficialWebsite NVARCHAR(255),
    AddedDate DATETIME DEFAULT GETDATE()
);

-- =========================
-- FUNDRAISER CAMPAIGNS
-- =========================
CREATE TABLE FundraiserCampaign (
    CampaignID INT PRIMARY KEY IDENTITY(1,1),
    CreatedByUserID INT FOREIGN KEY REFERENCES Users(UserID),
    Title NVARCHAR(200),
    Description NVARCHAR(MAX),
    TargetAmount DECIMAL(18,2),
    CurrentAmount DECIMAL(18,2) DEFAULT 0,
    EndDate DATE,
    Status NVARCHAR(20) DEFAULT 'Active'
);

-- =========================
-- DONATIONS TABLE
-- =========================
CREATE TABLE Donations (
    DonationID INT PRIMARY KEY IDENTITY(1,1),
    CampaignID INT FOREIGN KEY REFERENCES FundraiserCampaign(CampaignID),
    DonorUserID INT FOREIGN KEY REFERENCES Users(UserID),
    Amount DECIMAL(18,2),
    DonationDate DATETIME DEFAULT GETDATE()
);

-- =========================
-- DUMMY DATA SEEDING
-- =========================

-- 1. Insert Users
INSERT INTO Users (FullName, Email, Password, Role) VALUES 
('System Admin', 'admin@kalaconnect.com', 'admin123', 'Admin'),
('Kala Artist', 'artist@kalaconnect.com', 'artist123', 'Artist'),
('Cultural Org', 'organizer@kalaconnect.com', 'org123', 'Organizer'),
('Regular User', 'user@kalaconnect.com', 'user123', 'User');

-- 2. Insert Artists (Linked to UserID 2)
INSERT INTO Artists (UserID, ArtCategory, ExperienceYears, Bio, ProfileImagePath) VALUES 
(2, 'Fine Arts', 5, 'Passionate Indian contemporary painter.', '');

-- 3. Insert Organizers (Linked to UserID 3)
INSERT INTO Organizers (UserID, OrganizationName, ContactNumber, Description) VALUES 
(3, 'Heritage Events', '9876543210', 'Organizing top tier classical events in town.');

-- 4. Insert Events (Linked to OrganizerID 1)
INSERT INTO Events (OrganizerID, EventTitle, EventDescription, EventDate, Location) VALUES 
(1, 'Symphony 2026', 'A night of classical instrumental music.', '2026-10-15', 'Mumbai Town Hall'),
(1, 'Art Echo Exhibition', 'Contemporary art styles from emerging creators.', '2026-11-20', 'Delhi Cultural Center');

-- 5. Insert Scholarships
INSERT INTO Scholarships (Title, Description, Eligibility, LastDate, OfficialWebsite) VALUES 
('National Fine Arts Grant', 'Supports emerging fine artists with a 50,000 INR grant.', 'Indian Citizen, Age 18-25', '2026-12-31', 'www.indiaarts.gov/grant'),
('Dance Excellence Scholarship', 'Annual scholarship for outstanding classical dancers.', 'Minimum 5 years experience', '2026-08-15', 'www.dancetrust.org'),
('SSP Karnataka Post-Matric', 'Fee waiver for BFA/MFA students in Karnataka.', 'Karnataka Domicile, Family Income < 2.5L', '2026-05-31', 'https://ssp.postmatric.karnataka.gov.in'),
('Lalit Kala Akademi Scholarship', 'Monthly stipend and workspace for visual artists.', 'Aged 21-35, 5 years formal training', '2026-02-28', 'https://lalitkala.gov.in'),
('Inlaks Fine Arts Award', 'Support for emerging artists to develop creative talent.', 'Indian citizen, born after 1995', '2025-08-15', 'https://www.inlaksfoundation.org'),
('CCRT Cultural Talent Search', 'Specialized training for children in rare art forms.', 'Aged 10-14, family income < 8k/month', '2025-06-30', 'https://ccrtindia.gov.in'),
('Prabhuddha Overseas Grant', 'Funding for SC/ST students studying arts abroad.', 'SC/ST category, Karnataka Domicile', '2026-03-31', 'https://sw.kar.nic.in');

-- 6. Insert Fundraisers (Linked to UserID 2)
INSERT INTO FundraiserCampaign (CreatedByUserID, Title, Description, TargetAmount, CurrentAmount, EndDate, Status) VALUES 
(2, 'Help Built Local Art Studio', 'We are collecting funds to build an open studio for rural artisans.', 100000.00, 25000.00, '2026-12-01', 'Active'),
(3, 'Sponsor Traditional Dancers', 'Supporting 10 traditional dancers to perform at the national festival.', 50000.00, 10000.00, '2026-09-30', 'Active');

