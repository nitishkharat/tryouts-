// using MySql.Data.MySqlClient;
// using TFLInsurance.Interfaces;
// using TFLInsurance.Models;

// namespace TFLInsurance.Repositories
// {
    
// public class PremiumRepository : IpremiumRepository
//     {
//         private readonly IConfiguration _connectionConfiguration;
        
//         public PremiumRepository(IConfiguration configuration)
//         {
//             _connectionConfiguration = configuration;
//         }

//         // DATA BASE CONNECTION HERE 

//         private MySqlConnection GetConnection()
//         {
//             return new MySqlConnection(
//                 _connectionConfiguration.GetConnectionString("DefaultConnection"));
            
//         }

//         //GET ALL POLCIES HERE 

//         public async Task<List<Premium>> GetAllPremiums()
//         {
            
//             List<Premium> premiums = new List<Premium>();
//              using var connection = GetConnection();
//              await connection.OpenAsync();

//              string query ="SELECT * FROM premiums";

//              using var command = new MySqlCommand(query, connection);
//              using var reader = await command.ExecuteReaderAsync();

//              while(await reader.ReadAsync())
//             {
//                 premiums.Add(Readpremiums(reader));

//             }

//             return premiums;
//         }

//         public async Task<Premium?> GetPremiumById(long id)
//         {
//             using var connection = GetConnection();
//             await connection.OpenAsync();

//             const string query = "SELECT * FROM premiums WHERE Id = @Id";
//             using var command = new MySqlCommand(query, connection);
//             command.Parameters.AddWithValue("@Id", id);
//             using var reader = await command.ExecuteReaderAsync();

//             return await reader.ReadAsync() ? Readpremiums(reader) : null;
//         }
// // Add Premium
// public async Task<long> AddPremium(Premium premium)
// {
//     using var connection = GetConnection();
//     await connection.OpenAsync();

//     string query = @"
//         INSERT INTO premiums
//         (policy_id, installment_number, due_date, amount, status)
//         VALUES
//         (@policy_id, @installment_number, @due_date, @amount, @status)";

//     using var command = new MySqlCommand(query, connection);

//     command.Parameters.AddWithValue("@policy_id", premium.policy_id);
//     command.Parameters.AddWithValue("@installment_number", premium.installment_number);
//     command.Parameters.AddWithValue("@due_date", premium.due_date);
//     command.Parameters.AddWithValue("@amount", premium.amount);
//     command.Parameters.AddWithValue("@status", premium.Status);

//     await command.ExecuteNonQueryAsync();

//     return command.LastInsertedId;
// }

//         public async Task<bool> UpdatePremium(Premium premium)
//         {
//             using var connection = GetConnection();
//             await connection.OpenAsync();

//             const string query = "UPDATE premiums SET PolicyId = @PolicyId, " +
//                                  "PremiumAmount = @PremiumAmount, DueDate = @DueDate, Status = @Status " +
//                                  "WHERE Id = @Id";
//             using var command = new MySqlCommand(query, connection);
//             command.Parameters.AddWithValue("@Id", premium.premium_id);
//             command.Parameters.AddWithValue("@PolicyId", premium.premium_id);
//             command.Parameters.AddWithValue("@PremiumAmount", premium.amount);
//             command.Parameters.AddWithValue("@DueDate", premium.due_date);
//             command.Parameters.AddWithValue("@Status", premium.Status);
//             return await command.ExecuteNonQueryAsync() > 0;
//         }

//         public async Task<bool> DeletePremium(long id)
//         {
//             using var connection = GetConnection();
//             await connection.OpenAsync();

//             const string query = "DELETE FROM premiums WHERE Id = @Id";
//             using var command = new MySqlCommand(query, connection);
//             command.Parameters.AddWithValue("@Id", id);
//             return await command.ExecuteNonQueryAsync() > 0;
//         }

//         private Premium Readpremiums(System.Data.Common.DbDataReader reader)
//         {
//             return new Premium
//             {
//                 premium_id = reader.GetInt64(reader.GetOrdinal("premium_id")),
//                 policy_id = reader.GetInt64(reader.GetOrdinal("policy_id")),
//                 installment_number = reader.GetInt32(reader.GetOrdinal("installment_number")),
//                 due_date = reader.GetDateTime(reader.GetOrdinal("due_date")),
//                 amount = reader.GetDecimal(reader.GetOrdinal("amount")),
//                 paid_amount = reader.GetDecimal(reader.GetOrdinal("paid_amount")),
//                 paid_date = reader.GetDateTime(reader.GetOrdinal("paid_date")),
//                 late_fee = reader.GetDecimal(reader.GetOrdinal("late_fee")),
//                 Status = reader.GetString(reader.GetOrdinal("Status"))
//             };
//         }


//     }
// }
using MySql.Data.MySqlClient;
 using TFLInsurance.Interfaces;

using TFLInsurance.Models;

namespace TFLInsurance.Repositories
{
    public class PremiumRepository : IpremiumRepository
    {
        private readonly IConfiguration _connectionConfiguration;

        public PremiumRepository(IConfiguration configuration)
        {
            _connectionConfiguration = configuration;
        }

        // DATABASE CONNECTION
        private MySqlConnection GetConnection()
        {
            return new MySqlConnection(
                _connectionConfiguration.GetConnectionString("DefaultConnection"));
        }

        // GET ALL PREMIUMS
        public async Task<List<Premium>> GetAllPremiums()
        {
            List<Premium> premiums = new List<Premium>();

            using var connection = GetConnection();
            await connection.OpenAsync();

            string query = "SELECT * FROM premiums";

            using var command = new MySqlCommand(query, connection);
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                premiums.Add(ReadPremium(reader));
            }

            return premiums;
        }

        // GET PREMIUM BY ID
        public async Task<Premium?> GetPremiumById(long id)
        {
            using var connection = GetConnection();
            await connection.OpenAsync();

            const string query = "SELECT * FROM premiums WHERE premium_id = @premium_id";

            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@premium_id", id);

            using var reader = await command.ExecuteReaderAsync();

            return await reader.ReadAsync() ? ReadPremium(reader) : null;
        }


        // GET NEXT INSTALLMENT NUMBER
public async Task<int> GetNextInstallmentNumber(long policyId)
{
    using var connection = GetConnection();
    await connection.OpenAsync();

    string query = @"
        SELECT COALESCE(MAX(installment_number), 0) + 1
        FROM premiums
        WHERE policy_id = @policy_id";

    using var command = new MySqlCommand(query, connection);

    command.Parameters.AddWithValue("@policy_id", policyId);

    return Convert.ToInt32(await command.ExecuteScalarAsync());
}





        // ADD PREMIUM
        public async Task<long> AddPremium(Premium premium)
        {
            using var connection = GetConnection();
            await connection.OpenAsync();

            string checkQuery = @"
    SELECT COUNT(*)
    FROM tflinsurance_db.policies
    WHERE policy_id = @policy_id";

using var checkCommand = new MySqlCommand(checkQuery, connection);

checkCommand.Parameters.AddWithValue("@policy_id", premium.policy_id);

long policyCount = Convert.ToInt64(await checkCommand.ExecuteScalarAsync());

Console.WriteLine("Policy ID received: " + premium.policy_id);
Console.WriteLine("Policy count: " + policyCount);

if (policyCount == 0)
{
    throw new Exception("Policy ID does not exist in the connected database.");
}

            string query = @"
                INSERT INTO premiums
                (policy_id, installment_number, due_date, amount, status)
                VALUES
                (@policy_id, @installment_number, @due_date, @amount, @status)";

            using var command = new MySqlCommand(query, connection);

            command.Parameters.AddWithValue("@policy_id", premium.policy_id);
            command.Parameters.AddWithValue("@installment_number", premium.installment_number);
            command.Parameters.AddWithValue("@due_date", premium.due_date);
            command.Parameters.AddWithValue("@amount", premium.amount);
            command.Parameters.AddWithValue("@status", premium.Status);

            await command.ExecuteNonQueryAsync();

            return command.LastInsertedId;
        }

        // UPDATE PREMIUM
        public async Task<bool> UpdatePremium(Premium premium)
        {
            using var connection = GetConnection();
            await connection.OpenAsync();

            const string query = @"
                UPDATE premiums
                SET policy_id = @policy_id,
                    due_date = @due_date,
                    amount = @amount,
                    status = @status
                WHERE premium_id = @premium_id";

            using var command = new MySqlCommand(query, connection);

            command.Parameters.AddWithValue("@premium_id", premium.premium_id);
            command.Parameters.AddWithValue("@policy_id", premium.policy_id);
            command.Parameters.AddWithValue("@due_date", premium.due_date);
            command.Parameters.AddWithValue("@amount", premium.amount);
            command.Parameters.AddWithValue("@status", premium.Status);

            return await command.ExecuteNonQueryAsync() > 0;
        }

        // DELETE PREMIUM
        public async Task<bool> DeletePremium(long id)
        {
            using var connection = GetConnection();
            await connection.OpenAsync();

            const string query = "DELETE FROM premiums WHERE premium_id = @premium_id";

            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@premium_id", id);

            return await command.ExecuteNonQueryAsync() > 0;
        }

        // READ PREMIUM DATA
        private Premium ReadPremium(System.Data.Common.DbDataReader reader)
        {
            return new Premium
            {
                premium_id = reader.GetInt64(reader.GetOrdinal("premium_id")),
                policy_id = reader.GetInt64(reader.GetOrdinal("policy_id")),
                installment_number = reader.GetInt32(reader.GetOrdinal("installment_number")),
                due_date = reader.GetDateTime(reader.GetOrdinal("due_date")),
                amount = reader.GetDecimal(reader.GetOrdinal("amount")),

                paid_amount = reader.IsDBNull(reader.GetOrdinal("paid_amount"))
                    ? 0
                    : reader.GetDecimal(reader.GetOrdinal("paid_amount")),

                paid_date = reader.IsDBNull(reader.GetOrdinal("paid_date"))
                    ? null
                    : reader.GetDateTime(reader.GetOrdinal("paid_date")),

                late_fee = reader.IsDBNull(reader.GetOrdinal("late_fee"))
                    ? 0
                    : reader.GetDecimal(reader.GetOrdinal("late_fee")),

                Status = reader.GetString(reader.GetOrdinal("status"))
            };
        }
    }
}