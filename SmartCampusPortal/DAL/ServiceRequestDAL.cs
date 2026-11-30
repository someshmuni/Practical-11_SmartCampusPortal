using Microsoft.Data.SqlClient;
using SmartCampusPortal.Models;

namespace SmartCampusPortal.DAL;

public class ServiceRequestDAL
{
    private readonly string _connectionString;

    public ServiceRequestDAL(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("CampusConnection")
            ?? throw new InvalidOperationException("CampusConnection is missing.");
    }

    private const string SelectColumns =
        "RequestId, StudentName, Department, ServiceType, Description, Priority, Status, RequestDate";

    public List<ServiceRequest> GetAll(ServiceRequestFilter? filter = null)
    {
        var results = new List<ServiceRequest>();
        var sql = "SELECT " + SelectColumns + " FROM dbo.ServiceRequests WHERE 1=1";
        using var con = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand();
        cmd.Connection = con;

        if (filter != null)
        {
            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                sql += " AND (StudentName LIKE @Search OR Department LIKE @Search OR Description LIKE @Search)";
                cmd.Parameters.Add("@Search", System.Data.SqlDbType.NVarChar, 120).Value =
                    "%" + filter.Search.Trim() + "%";
            }
            if (!string.IsNullOrWhiteSpace(filter.ServiceType))
            {
                sql += " AND ServiceType = @ServiceType";
                cmd.Parameters.Add("@ServiceType", System.Data.SqlDbType.NVarChar, 50).Value = filter.ServiceType;
            }
            if (!string.IsNullOrWhiteSpace(filter.Priority))
            {
                sql += " AND Priority = @Priority";
                cmd.Parameters.Add("@Priority", System.Data.SqlDbType.NVarChar, 20).Value = filter.Priority;
            }
            if (!string.IsNullOrWhiteSpace(filter.Status))
            {
                sql += " AND Status = @Status";
                cmd.Parameters.Add("@Status", System.Data.SqlDbType.NVarChar, 20).Value = filter.Status;
            }
        }

        sql += " ORDER BY RequestDate DESC, RequestId DESC";
        cmd.CommandText = sql;
        con.Open();
        using var reader = cmd.ExecuteReader();
        while (reader.Read()) results.Add(Map(reader));
        return results;
    }

    public ServiceRequest? GetById(int id)
    {
        using var con = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(
            "SELECT " + SelectColumns + " FROM dbo.ServiceRequests WHERE RequestId = @Id", con);
        cmd.Parameters.Add("@Id", System.Data.SqlDbType.Int).Value = id;
        con.Open();
        using var reader = cmd.ExecuteReader();
        return reader.Read() ? Map(reader) : null;
    }

    public DashboardSummary GetSummary()
    {
        const string sql = @"
SELECT COUNT(*) AS Total,
       ISNULL(SUM(CASE WHEN Status = 'Pending' THEN 1 ELSE 0 END), 0) AS Pending,
       ISNULL(SUM(CASE WHEN Status = 'In Progress' THEN 1 ELSE 0 END), 0) AS InProgress,
       ISNULL(SUM(CASE WHEN Status = 'Completed' THEN 1 ELSE 0 END), 0) AS Completed,
       ISNULL(SUM(CASE WHEN Priority = 'High' AND Status <> 'Completed' THEN 1 ELSE 0 END), 0) AS HighPriorityOpen
FROM dbo.ServiceRequests;";
        using var con = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(sql, con);
        con.Open();
        using var r = cmd.ExecuteReader();
        var s = new DashboardSummary();
        if (r.Read())
        {
            s.Total = Convert.ToInt32(r["Total"]);
            s.Pending = Convert.ToInt32(r["Pending"]);
            s.InProgress = Convert.ToInt32(r["InProgress"]);
            s.Completed = Convert.ToInt32(r["Completed"]);
            s.HighPriorityOpen = Convert.ToInt32(r["HighPriorityOpen"]);
        }
        return s;
    }

    public int Insert(ServiceRequest request)
    {
        const string sql = @"
INSERT INTO dbo.ServiceRequests
(StudentName, Department, ServiceType, Description, Priority, Status)
VALUES (@StudentName, @Department, @ServiceType, @Description, @Priority, 'Pending');
SELECT CAST(SCOPE_IDENTITY() AS INT);";
        using var con = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(sql, con);
        AddEditableParameters(cmd, request);
        con.Open();
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    public bool Update(ServiceRequest request)
    {
        const string sql = @"
UPDATE dbo.ServiceRequests
SET StudentName=@StudentName, Department=@Department, ServiceType=@ServiceType,
    Description=@Description, Priority=@Priority
WHERE RequestId=@RequestId;";
        using var con = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(sql, con);
        AddEditableParameters(cmd, request);
        cmd.Parameters.Add("@RequestId", System.Data.SqlDbType.Int).Value = request.RequestId;
        con.Open();
        return cmd.ExecuteNonQuery() > 0;
    }

    public bool UpdateStatus(int id, string status)
    {
        using var con = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(
            "UPDATE dbo.ServiceRequests SET Status=@Status WHERE RequestId=@Id", con);
        cmd.Parameters.Add("@Status", System.Data.SqlDbType.NVarChar, 20).Value = status;
        cmd.Parameters.Add("@Id", System.Data.SqlDbType.Int).Value = id;
        con.Open();
        return cmd.ExecuteNonQuery() > 0;
    }

    public bool Delete(int id)
    {
        using var con = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(
            "DELETE FROM dbo.ServiceRequests WHERE RequestId=@Id", con);
        cmd.Parameters.Add("@Id", System.Data.SqlDbType.Int).Value = id;
        con.Open();
        return cmd.ExecuteNonQuery() > 0;
    }

    private static void AddEditableParameters(SqlCommand cmd, ServiceRequest r)
    {
        cmd.Parameters.Add("@StudentName", System.Data.SqlDbType.NVarChar, 100).Value = r.StudentName;
        cmd.Parameters.Add("@Department", System.Data.SqlDbType.NVarChar, 100).Value = r.Department;
        cmd.Parameters.Add("@ServiceType", System.Data.SqlDbType.NVarChar, 50).Value = r.ServiceType;
        cmd.Parameters.Add("@Description", System.Data.SqlDbType.NVarChar, 500).Value = r.Description;
        cmd.Parameters.Add("@Priority", System.Data.SqlDbType.NVarChar, 20).Value =
            string.IsNullOrWhiteSpace(r.Priority) ? "Medium" : r.Priority;
    }

    private static ServiceRequest Map(SqlDataReader r) => new()
    {
        RequestId = Convert.ToInt32(r["RequestId"]),
        StudentName = r["StudentName"].ToString() ?? "",
        Department = r["Department"].ToString() ?? "",
        ServiceType = r["ServiceType"].ToString() ?? "",
        Description = r["Description"].ToString() ?? "",
        Priority = r["Priority"].ToString() ?? "Medium",
        Status = r["Status"].ToString() ?? "Pending",
        RequestDate = Convert.ToDateTime(r["RequestDate"])
    };
}
