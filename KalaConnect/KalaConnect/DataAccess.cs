using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace KalaConnect
{
    public class User
    {
        public int UserID { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string Role { get; set; }
        public DateTime CreatedDate { get; set; }
    }

    public class Artist
    {
        public int ArtistID { get; set; }
        public int UserID { get; set; }
        public string ArtCategory { get; set; }
        public int ExperienceYears { get; set; }
        public string Bio { get; set; }
        public string ProfileImagePath { get; set; }
    }

    public class ArtistDisplay
    {
        public int ArtistID { get; set; }
        public string ArtistName { get; set; } 
        public string ArtCategory { get; set; }
        public int ExperienceYears { get; set; }
        public string Bio { get; set; }
    }

    public class Organizer
    {
        public int OrganizerID { get; set; }
        public int UserID { get; set; }
        public string OrganizationName { get; set; }
        public string ContactNumber { get; set; }
        public string Description { get; set; }
    }

    public class Event
    {
        public int EventID { get; set; }
        public int OrganizerID { get; set; }
        public string EventTitle { get; set; }
        public string EventDescription { get; set; }
        public DateTime EventDate { get; set; }
        public string Location { get; set; }
        public DateTime CreatedDate { get; set; }
    }

    public class EventDisplay
    {
        public int EventID { get; set; }
        public string OrganizerName { get; set; }
        public string EventTitle { get; set; }
        public string EventDescription { get; set; }
        public DateTime EventDate { get; set; }
        public string Location { get; set; }
    }

    public class Scholarship
    {
        public int ScholarshipID { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Eligibility { get; set; }
        public DateTime LastDate { get; set; }
        public string OfficialWebsite { get; set; }
        public DateTime AddedDate { get; set; }
    }

    public class DashboardStats
    {
        public int TotalArtists { get; set; }
        public int TotalEvents { get; set; }
        public decimal TotalFunds { get; set; }
        public int ActiveCampaigns { get; set; }
    }

    public class Campaign
    {
        public int CampaignID { get; set; }
        public int CreatedByUserID { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public decimal TargetAmount { get; set; }
        public decimal CurrentAmount { get; set; }
        public DateTime EndDate { get; set; }
        public string Status { get; set; }
    }

    public class Donation
    {
        public int DonationID { get; set; }
        public int CampaignID { get; set; }
        public int DonorUserID { get; set; }
        public decimal Amount { get; set; }
        public DateTime DonationDate { get; set; }
    }

    public static class DataAccess
    {
        public static string ConnectionString = "Data Source=.\\SQLEXPRESS01;Initial Catalog=KalaConnectDB;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;";

        public static bool CreateUser(User user)
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                string query = @"INSERT INTO Users (FullName, Email, Password, Role)
                                 VALUES (@FullName, @Email, @Password, @Role)";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@FullName", user.FullName);
                    cmd.Parameters.AddWithValue("@Email", user.Email);
                    cmd.Parameters.AddWithValue("@Password", user.Password); // Consider hashing in production
                    cmd.Parameters.AddWithValue("@Role", user.Role);

                    try
                    {
                        conn.Open();
                        int result = cmd.ExecuteNonQuery();
                        return result > 0;
                    }
                    catch (Exception ex)
                    {
                        System.Windows.Forms.MessageBox.Show("Database Connection Error: " + ex.Message, "SQL Error", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Error);
                        return false; 
                    }
                }
            }
        }

        public static User AuthenticateUser(string email, string password, string role)
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                string query = "SELECT * FROM Users WHERE Email = @Email AND Password = @Password AND Role = @Role";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Email", email);
                    cmd.Parameters.AddWithValue("@Password", password);
                    cmd.Parameters.AddWithValue("@Role", role);

                    try
                    {
                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new User
                                {
                                    UserID = (int)reader["UserID"],
                                    FullName = reader["FullName"].ToString(),
                                    Email = reader["Email"].ToString(),
                                    Password = reader["Password"].ToString(),
                                    Role = reader["Role"].ToString(),
                                    CreatedDate = reader["CreatedDate"] == DBNull.Value ? DateTime.Now : Convert.ToDateTime(reader["CreatedDate"])
                                };
                            }
                        }
                    }
                    catch
                    {
                        return null;
                    }
                }
            }
            return null;
        }

        public static bool CreateArtist(Artist artist)
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                string query = @"INSERT INTO Artists (UserID, ArtCategory, ExperienceYears, Bio, ProfileImagePath)
                                 VALUES (@UserID, @ArtCategory, @ExperienceYears, @Bio, @ProfileImagePath)";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@UserID", artist.UserID);
                    cmd.Parameters.AddWithValue("@ArtCategory", artist.ArtCategory ?? string.Empty);
                    cmd.Parameters.AddWithValue("@ExperienceYears", artist.ExperienceYears);
                    cmd.Parameters.AddWithValue("@Bio", artist.Bio ?? string.Empty);
                    cmd.Parameters.AddWithValue("@ProfileImagePath", artist.ProfileImagePath ?? string.Empty);

                    try
                    {
                        conn.Open();
                        int result = cmd.ExecuteNonQuery();
                        return result > 0;
                    }
                    catch
                    {
                        return false;
                    }
                }
            }
        }

        public static Artist GetArtistByID(int artistID)
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                string query = "SELECT * FROM Artists WHERE ArtistID = @ArtistID";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ArtistID", artistID);
                    try
                    {
                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new Artist
                                {
                                    ArtistID = (int)reader["ArtistID"],
                                    UserID = (int)reader["UserID"],
                                    ArtCategory = reader["ArtCategory"].ToString(),
                                    ExperienceYears = reader["ExperienceYears"] == DBNull.Value ? 0 : Convert.ToInt32(reader["ExperienceYears"]),
                                    Bio = reader["Bio"].ToString(),
                                    ProfileImagePath = reader["ProfileImagePath"].ToString()
                                };
                            }
                        }
                    }
                    catch { }
                }
            }
            return null;
        }

        public static List<ArtistDisplay> SearchArtists(string searchTerm)
        {
            List<ArtistDisplay> artists = new List<ArtistDisplay>();
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                string query = @"SELECT a.ArtistID, u.FullName AS ArtistName, a.ArtCategory, a.ExperienceYears, a.Bio 
                                 FROM Artists a
                                 JOIN Users u ON a.UserID = u.UserID
                                 WHERE u.FullName LIKE @SearchTerm OR a.ArtCategory LIKE @SearchTerm OR a.Bio LIKE @SearchTerm";
                
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@SearchTerm", "%" + searchTerm + "%");
                    
                    try
                    {
                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                artists.Add(new ArtistDisplay
                                {
                                    ArtistID = (int)reader["ArtistID"],
                                    ArtistName = reader["ArtistName"].ToString(),
                                    ArtCategory = reader["ArtCategory"].ToString(),
                                    ExperienceYears = reader["ExperienceYears"] == DBNull.Value ? 0 : Convert.ToInt32(reader["ExperienceYears"]),
                                    Bio = reader["Bio"].ToString()
                                });
                            }
                        }
                    }
                    catch
                    {
                        // Log error in production
                    }
                }
            }
            return artists;
        }

        public static int GetOrganizerIDByUserID(int userID)
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                string query = "SELECT OrganizerID FROM Organizers WHERE UserID = @UserID";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@UserID", userID);
                    try
                    {
                        conn.Open();
                        object result = cmd.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                        {
                            return Convert.ToInt32(result);
                        }
                    }
                    catch { }
                }
            }
            return 0;
        }

        public static bool CreateOrganizer(Organizer organizer)
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                string query = @"INSERT INTO Organizers (UserID, OrganizationName, ContactNumber, Description)
                                 VALUES (@UserID, @OrganizationName, @ContactNumber, @Description)";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@UserID", organizer.UserID);
                    cmd.Parameters.AddWithValue("@OrganizationName", organizer.OrganizationName);
                    cmd.Parameters.AddWithValue("@ContactNumber", organizer.ContactNumber ?? string.Empty);
                    cmd.Parameters.AddWithValue("@Description", organizer.Description ?? string.Empty);

                    try
                    {
                        conn.Open();
                        int result = cmd.ExecuteNonQuery();
                        return result > 0;
                    }
                    catch
                    {
                        return false;
                    }
                }
            }
        }

        public static bool CreateEvent(Event newEvent)
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                string query = @"INSERT INTO Events (OrganizerID, EventTitle, EventDescription, EventDate, Location)
                                 VALUES (@OrganizerID, @EventTitle, @EventDescription, @EventDate, @Location)";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@OrganizerID", newEvent.OrganizerID);
                    cmd.Parameters.AddWithValue("@EventTitle", newEvent.EventTitle);
                    cmd.Parameters.AddWithValue("@EventDescription", newEvent.EventDescription ?? string.Empty);
                    cmd.Parameters.AddWithValue("@EventDate", newEvent.EventDate);
                    cmd.Parameters.AddWithValue("@Location", newEvent.Location ?? string.Empty);

                    try
                    {
                        conn.Open();
                        int result = cmd.ExecuteNonQuery();
                        return result > 0;
                    }
                    catch
                    {
                        return false;
                    }
                }
            }
        }

        public static List<EventDisplay> SearchEvents(string searchTerm)
        {
            List<EventDisplay> events = new List<EventDisplay>();
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                string query = @"SELECT e.EventID, o.OrganizationName AS OrganizerName, e.EventTitle, e.EventDescription, e.EventDate, e.Location 
                                 FROM Events e
                                 JOIN Organizers o ON e.OrganizerID = o.OrganizerID
                                 WHERE e.EventTitle LIKE @SearchTerm OR e.Location LIKE @SearchTerm";
                
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@SearchTerm", "%" + searchTerm + "%");
                    
                    try
                    {
                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                events.Add(new EventDisplay
                                {
                                    EventID = (int)reader["EventID"],
                                    OrganizerName = reader["OrganizerName"].ToString(),
                                    EventTitle = reader["EventTitle"].ToString(),
                                    EventDescription = reader["EventDescription"].ToString(),
                                    EventDate = (DateTime)reader["EventDate"],
                                    Location = reader["Location"].ToString()
                                });
                            }
                        }
                    }
                    catch
                    {
                        // Log error in production
                    }
                }
            }
            return events;
        }

        public static bool CreateScholarship(Scholarship s)
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                string query = @"INSERT INTO Scholarships (Title, Description, Eligibility, LastDate, OfficialWebsite)
                                 VALUES (@Title, @Description, @Eligibility, @LastDate, @OfficialWebsite)";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Title", s.Title);
                    cmd.Parameters.AddWithValue("@Description", s.Description ?? string.Empty);
                    cmd.Parameters.AddWithValue("@Eligibility", s.Eligibility ?? string.Empty);
                    cmd.Parameters.AddWithValue("@LastDate", s.LastDate);
                    cmd.Parameters.AddWithValue("@OfficialWebsite", s.OfficialWebsite ?? string.Empty);

                    try
                    {
                        conn.Open();
                        int result = cmd.ExecuteNonQuery();
                        return result > 0;
                    }
                    catch
                    {
                        return false;
                    }
                }
            }
        }

        public static List<Scholarship> SearchScholarships(string searchTerm)
        {
            List<Scholarship> list = new List<Scholarship>();
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                string query = @"SELECT * FROM Scholarships 
                                 WHERE Title LIKE @SearchTerm";
                
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@SearchTerm", "%" + searchTerm + "%");
                    
                    try
                    {
                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                list.Add(new Scholarship
                                {
                                    ScholarshipID = (int)reader["ScholarshipID"],
                                    Title = reader["Title"].ToString(),
                                    Description = reader["Description"].ToString(),
                                    Eligibility = reader["Eligibility"].ToString(),
                                    LastDate = reader["LastDate"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(reader["LastDate"]),
                                    OfficialWebsite = reader["OfficialWebsite"].ToString(),
                                    AddedDate = reader["AddedDate"] == DBNull.Value ? DateTime.Now : Convert.ToDateTime(reader["AddedDate"])
                                });
                            }
                        }
                    }
                    catch
                    {
                        // Log errors
                    }
                }
            }
            return list;
        }

        public static DashboardStats GetDashboardStats()
        {
            DashboardStats stats = new DashboardStats();
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                // Query 1: Total Artists
                string queryArtists = "SELECT COUNT(*) FROM Artists";
                // Query 2: Total Events
                string queryEvents = "SELECT COUNT(*) FROM Events";
                // Query 3: Total Funds Raised
                string queryFunds = "SELECT ISNULL(SUM(CurrentAmount), 0) FROM FundraiserCampaign";
                // Query 4: Active Campaigns
                string queryActive = "SELECT COUNT(*) FROM FundraiserCampaign WHERE Status = 'Active'";

                try
                {
                    conn.Open();

                    using (SqlCommand cmd = new SqlCommand(queryArtists, conn))
                        stats.TotalArtists = (int)cmd.ExecuteScalar();

                    using (SqlCommand cmd = new SqlCommand(queryEvents, conn))
                        stats.TotalEvents = (int)cmd.ExecuteScalar();

                    using (SqlCommand cmd = new SqlCommand(queryFunds, conn))
                        stats.TotalFunds = Convert.ToDecimal(cmd.ExecuteScalar());

                    using (SqlCommand cmd = new SqlCommand(queryActive, conn))
                        stats.ActiveCampaigns = (int)cmd.ExecuteScalar();
                }
                catch
                {
                    // Log errors
                }
            }
            return stats;
        }

        public static void CreateCampaign(Campaign campaign)
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                string query = @"INSERT INTO FundraiserCampaign (CreatedByUserID, Title, Description, TargetAmount, CurrentAmount, EndDate, Status)
                                 VALUES (@CreatedByUserID, @Title, @Description, @TargetAmount, @CurrentAmount, @EndDate, @Status)";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@CreatedByUserID", campaign.CreatedByUserID);
                    cmd.Parameters.AddWithValue("@Title", campaign.Title);
                    cmd.Parameters.AddWithValue("@Description", campaign.Description);
                    cmd.Parameters.AddWithValue("@TargetAmount", campaign.TargetAmount);
                    cmd.Parameters.AddWithValue("@CurrentAmount", 0m);
                    cmd.Parameters.AddWithValue("@EndDate", campaign.EndDate);
                    cmd.Parameters.AddWithValue("@Status", "Active");

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void AutoUpdateCampaignStatuses()
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                string query = @"UPDATE FundraiserCampaign 
                                 SET Status = 'Closed' 
                                 WHERE Status = 'Active' AND (CurrentAmount >= TargetAmount OR EndDate < CAST(GETDATE() AS DATE))";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static List<Campaign> GetAllCampaigns()
        {
            AutoUpdateCampaignStatuses(); // Update statuses before fetching data

            List<Campaign> campaigns = new List<Campaign>();
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                string query = "SELECT * FROM FundraiserCampaign";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            campaigns.Add(new Campaign
                            {
                                CampaignID = (int)reader["CampaignID"],
                                CreatedByUserID = (int)reader["CreatedByUserID"],
                                Title = reader["Title"].ToString(),
                                Description = reader["Description"].ToString(),
                                TargetAmount = (decimal)reader["TargetAmount"],
                                CurrentAmount = (decimal)reader["CurrentAmount"],
                                EndDate = (DateTime)reader["EndDate"],
                                Status = reader["Status"].ToString()
                            });
                        }
                    }
                }
            }
            return campaigns;
        }

        public static void AddDonation(Donation donation)
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();
                try
                {
                    string insertQuery = @"INSERT INTO Donations (CampaignID, DonorUserID, Amount, DonationDate)
                                           VALUES (@CampaignID, @DonorUserID, @Amount, @DonationDate)";
                    using (SqlCommand cmd = new SqlCommand(insertQuery, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@CampaignID", donation.CampaignID);
                        cmd.Parameters.AddWithValue("@DonorUserID", donation.DonorUserID);
                        cmd.Parameters.AddWithValue("@Amount", donation.Amount);
                        cmd.Parameters.AddWithValue("@DonationDate", donation.DonationDate);
                        cmd.ExecuteNonQuery();
                    }

                    string updateQuery = @"UPDATE FundraiserCampaign 
                                           SET CurrentAmount = CurrentAmount + @Amount 
                                           WHERE CampaignID = @CampaignID";
                    using (SqlCommand cmd = new SqlCommand(updateQuery, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@Amount", donation.Amount);
                        cmd.Parameters.AddWithValue("@CampaignID", donation.CampaignID);
                        cmd.ExecuteNonQuery();
                    }

                    transaction.Commit();
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
            AutoUpdateCampaignStatuses(); // Check if target amount was reached to close campaign
        }
    }
}
