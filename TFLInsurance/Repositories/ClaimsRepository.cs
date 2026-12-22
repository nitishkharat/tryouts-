
using MySql.Data.MySqlClient;
using TFLInsurance.Models;

namespace TFLInsurance.Repositories
{
    public class ClaimsRepository : IClaimsRepository
    {
        private readonly IConfiguration _configuration;

        public ClaimsRepository(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        private MySqlConnection GetConnection()
        {
            return new MySqlConnection(
                _configuration.GetConnectionString("DefaultConnection"));
        }

        // Get all claims
        public async Task<List<Claim>> GetAllClaims()
        {
            List<Claim> claims = new List<Claim>();

            using var connection = GetConnection();
            await connection.OpenAsync();

            string query = "SELECT * FROM claims";

            using var command = new MySqlCommand(query, connection);
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                claims.Add(ReadClaim(reader));
            }

            return claims;
        }

        // Get claim by ID
        public async Task<Claim?> GetClaimById(long claim_id)
        {
            using var connection = GetConnection();
            await connection.OpenAsync();

            string query = "SELECT * FROM claims WHERE claim_id = @claim_id";

            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@claim_id", claim_id);

            using var reader = await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return ReadClaim(reader);
            }

            return null;
        }

        // Add claim
        public async Task<long> AddClaim(Claim claim)
        {
            using var connection = GetConnection();
            await connection.OpenAsync();

            string query = @"
                INSERT INTO claims
                (
                    claim_number,
                    policy_id,
                    claimant_id,
                    claim_type,
                    claim_amount,
                    status,
                    raised_at
                )
                VALUES
                (
                    @claim_number,
                    @policy_id,
                    @claimant_id,
                    @claim_type,
                    @claim_amount,
                    @status,
                    NOW()
                )";

            using var command = new MySqlCommand(query, connection);

            command.Parameters.AddWithValue("@claim_number", claim.ClaimNumber);
            command.Parameters.AddWithValue("@policy_id", claim.PolicyId);
            command.Parameters.AddWithValue("@claimant_id", claim.ClaimantId);
            command.Parameters.AddWithValue("@claim_type", claim.ClaimType);
            command.Parameters.AddWithValue("@claim_amount", claim.ClaimAmount);
            command.Parameters.AddWithValue("@status", claim.Status);

            await command.ExecuteNonQueryAsync();

            return command.LastInsertedId;
        }

        // Update claim
        public async Task<bool> UpdateClaim(Claim claim)
        {
            using var connection = GetConnection();
            await connection.OpenAsync();

            string query = @"
                UPDATE claims
                SET
                    claim_number = @claim_number,
                    policy_id = @policy_id,
                    claimant_id = @claimant_id,
                    claim_type = @claim_type,
                    claim_amount = @claim_amount,
                    status = @status,

                    approved_at = CASE
                        WHEN @status = 'Approved'
                        THEN COALESCE(approved_at, NOW())
                        ELSE approved_at
                    END,

                    rejected_at = CASE
                        WHEN @status = 'Rejected'
                        THEN COALESCE(rejected_at, NOW())
                        ELSE rejected_at
                    END,

                    settled_at = CASE
                        WHEN @status = 'Settled'
                        THEN COALESCE(settled_at, NOW())
                        ELSE settled_at
                    END

                WHERE claim_id = @claim_id";

            using var command = new MySqlCommand(query, connection);

            command.Parameters.AddWithValue("@claim_id", claim.ClaimId);
            command.Parameters.AddWithValue("@claim_number", claim.ClaimNumber);
            command.Parameters.AddWithValue("@policy_id", claim.PolicyId);
            command.Parameters.AddWithValue("@claimant_id", claim.ClaimantId);
            command.Parameters.AddWithValue("@claim_type", claim.ClaimType);
            command.Parameters.AddWithValue("@claim_amount", claim.ClaimAmount);
            command.Parameters.AddWithValue("@status", claim.Status);

            int rowsAffected = await command.ExecuteNonQueryAsync();

            return rowsAffected > 0;
        }

        // Delete claim
        public async Task<bool> DeleteClaim(long claim_id)
        {
            using var connection = GetConnection();
            await connection.OpenAsync();

            string query = "DELETE FROM claims WHERE claim_id = @claim_id";

            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@claim_id", claim_id);

            int rowsAffected = await command.ExecuteNonQueryAsync();

            return rowsAffected > 0;
        }

        // Read claim data
        private Claim ReadClaim(System.Data.Common.DbDataReader reader)
        {
            return new Claim
            {
                ClaimId = Convert.ToInt64(reader["claim_id"]),
                ClaimNumber = reader["claim_number"].ToString() ?? string.Empty,
                PolicyId = Convert.ToInt64(reader["policy_id"]),
                ClaimantId = Convert.ToInt64(reader["claimant_id"]),
                ClaimType = reader["claim_type"].ToString() ?? string.Empty,
                ClaimAmount = Convert.ToDecimal(reader["claim_amount"]),
                Status = reader["status"].ToString() ?? string.Empty,

                RaisedAt = reader["raised_at"] == DBNull.Value
                    ? DateTime.MinValue
                    : Convert.ToDateTime(reader["raised_at"]),

                ApprovedAt = reader["approved_at"] == DBNull.Value
                    ? DateTime.MinValue
                    : Convert.ToDateTime(reader["approved_at"]),

                RejectedAt = reader["rejected_at"] == DBNull.Value
                    ? DateTime.MinValue
                    : Convert.ToDateTime(reader["rejected_at"]),

                SettledAt = reader["settled_at"] == DBNull.Value
                    ? DateTime.MinValue
                    : Convert.ToDateTime(reader["settled_at"])
            };
        }
    }
}
