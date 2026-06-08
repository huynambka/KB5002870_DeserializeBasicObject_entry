using System;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Ceres.CoreServices.Clustering;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Office.Server.Data;

namespace Microsoft.Office.Server.Search.Administration.Topology;

internal static class LeasePersistenceLayser
{
	internal static readonly Guid LeaseOutageKillSwitch = new Guid("61E2D17A-D3D8-46C7-9985-02F2781FDAA0");

	internal static Lease GetCurrentLease(SqlSession sqlSession, string clusterName, string constellationName)
	{
		SqlCommand sqlCommand = new SqlCommand("proc_MSS_GetLease");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		using (SqlCommand sqlCommand2 = sqlCommand)
		{
			ULS.SendTraceTag(9244998u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)100, "[ConstellationName] Invoked {0} with constellationName={1}", new object[2] { "proc_MSS_GetLease", constellationName });
			sqlCommand2.Parameters.Add(new SqlParameter("@ParamConstellationName", constellationName));
			sqlCommand2.Parameters.Add(new SqlParameter("@ParamClusterName", clusterName));
			try
			{
				using SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sqlCommand2);
				if (sqlDataReader != null && sqlDataReader.Read())
				{
					return CreateLease(sqlDataReader, isReadOnly: false);
				}
			}
			catch (SqlException ex)
			{
				ULS.SendTraceTag(9244999u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, "Unable to read lease from database - {0}, {1}, ", new object[2] { clusterName, ex });
			}
		}
		return null;
	}

	internal static Lease GetCurrentLeaseFailoverSession(IDbSession dbSession, string clusterName, string constellationName)
	{
		SqlCommand sqlCommand = new SqlCommand("proc_MSS_GetLease");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		using (SqlCommand sqlCommand2 = sqlCommand)
		{
			ULS.SendTraceTag(20206089u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)100, "[ConstellationName] Invoked {0} with constellationName={1}", new object[2] { "proc_MSS_GetLease", constellationName });
			sqlCommand2.Parameters.Add(new SqlParameter("@ParamConstellationName", constellationName));
			sqlCommand2.Parameters.Add(new SqlParameter("@ParamClusterName", clusterName));
			try
			{
				using IDataReader dataReader = dbSession.ExecuteReader(sqlCommand2);
				if (dataReader != null && dataReader.Read())
				{
					return CreateLease(dataReader, isReadOnly: false);
				}
			}
			catch (SqlException ex)
			{
				ULS.SendTraceTag(20206090u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, "Unable to read lease from database - {0}, {1}, ", new object[2] { clusterName, ex });
			}
		}
		return null;
	}

	internal static Lease UpdateLease(SqlSession sqlSession, Lease newLease, bool force, string clusterName, string constellationName)
	{
		string text = "proc_MSS_UpdateLeaseByConstellationName";
		SqlCommand sqlCommand = new SqlCommand(text);
		sqlCommand.CommandType = CommandType.StoredProcedure;
		using (SqlCommand sqlCommand2 = sqlCommand)
		{
			ULS.SendTraceTag(9245000u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)100, "[ConstellationName] Invoked {0} with constellationName={1}", new object[2] { text, constellationName });
			sqlCommand2.Parameters.Add(new SqlParameter("@ParamConstellationName", constellationName));
			sqlCommand2.Parameters.Add(new SqlParameter("@ParamClusterName", clusterName));
			sqlCommand2.Parameters.Add(new SqlParameter("@ParamMemberName", newLease.MemberName));
			sqlCommand2.Parameters.Add(new SqlParameter("@ParamNewSequenceNow", newLease.StartSequence));
			sqlCommand2.Parameters.Add(new SqlParameter("@ParamNewTimeStampNow", newLease.StartTimeStamp));
			sqlCommand2.Parameters.Add(new SqlParameter("@ParamNewSequenceExpired", newLease.Sequence));
			sqlCommand2.Parameters.Add(new SqlParameter("@ParamNewTimeStampExpired", newLease.TimeStamp));
			sqlCommand2.Parameters.Add(new SqlParameter("@ParamExistingTimeStampExpired", newLease.ExistingTimeStampExpired));
			sqlCommand2.Parameters.Add(new SqlParameter("@ParamForce", force ? 1 : 0));
			sqlCommand2.Parameters.Add(new SqlParameter("@ParamIsReadOnly", newLease.ReadOnly ? 1 : 0)
			{
				Direction = ParameterDirection.InputOutput
			});
			try
			{
				using SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sqlCommand2);
				if (sqlDataReader != null)
				{
					object value = sqlCommand2.Parameters["@ParamIsReadOnly"].Value;
					bool isReadOnly = int.Parse(value.ToString()) == 1;
					if (sqlDataReader.Read())
					{
						return CreateLease(sqlDataReader, isReadOnly);
					}
				}
			}
			catch (SqlException ex)
			{
				ULS.SendTraceTag(9245001u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, "Unable to update lease from database - {0}, {1}, Will retry", new object[2] { clusterName, ex });
			}
		}
		return null;
	}

	internal static Lease UpdateLeaseFailoverSession(IDbSession dbSession, Lease newLease, bool force, string clusterName, string constellationName)
	{
		string text = "proc_MSS_UpdateLeaseByConstellationName";
		SqlCommand sqlCommand = new SqlCommand(text);
		sqlCommand.CommandType = CommandType.StoredProcedure;
		using (SqlCommand sqlCommand2 = sqlCommand)
		{
			ULS.SendTraceTag(20206091u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)100, "[ConstellationName] Invoked {0} with constellationName={1}", new object[2] { text, constellationName });
			sqlCommand2.Parameters.Add(new SqlParameter("@ParamConstellationName", constellationName));
			sqlCommand2.Parameters.Add(new SqlParameter("@ParamClusterName", clusterName));
			sqlCommand2.Parameters.Add(new SqlParameter("@ParamMemberName", newLease.MemberName));
			sqlCommand2.Parameters.Add(new SqlParameter("@ParamNewSequenceNow", newLease.StartSequence));
			sqlCommand2.Parameters.Add(new SqlParameter("@ParamNewTimeStampNow", newLease.StartTimeStamp));
			sqlCommand2.Parameters.Add(new SqlParameter("@ParamNewSequenceExpired", newLease.Sequence));
			sqlCommand2.Parameters.Add(new SqlParameter("@ParamNewTimeStampExpired", newLease.TimeStamp));
			sqlCommand2.Parameters.Add(new SqlParameter("@ParamExistingTimeStampExpired", newLease.ExistingTimeStampExpired));
			sqlCommand2.Parameters.Add(new SqlParameter("@ParamForce", force ? 1 : 0));
			sqlCommand2.Parameters.Add(new SqlParameter("@ParamIsReadOnly", newLease.ReadOnly ? 1 : 0)
			{
				Direction = ParameterDirection.InputOutput
			});
			try
			{
				using IDataReader dataReader = dbSession.ExecuteReader(sqlCommand2);
				if (dataReader != null)
				{
					object value = sqlCommand2.Parameters["@ParamIsReadOnly"].Value;
					bool isReadOnly = int.Parse(value.ToString()) == 1;
					if (dataReader.Read())
					{
						return CreateLease(dataReader, isReadOnly);
					}
				}
			}
			catch (SqlException ex)
			{
				ULS.SendTraceTag(20206092u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, "Unable to update lease from database - {0}, {1}, Will retry", new object[2] { clusterName, ex });
			}
		}
		return null;
	}

	internal static void CleanupLease(SqlSession sqlSession, string constellationName)
	{
		ULS.SendTraceTag(17610905u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, "Cleaning up lease table entry for constellation {0}", new object[1] { constellationName });
		try
		{
			SqlCommand sqlCommand = new SqlCommand("DELETE FROM dbo.MSSSearchLease WHERE ConstellationName = @ParamConstellationName");
			sqlCommand.CommandType = CommandType.Text;
			using SqlCommand sqlCommand2 = sqlCommand;
			sqlCommand2.Parameters.Add(new SqlParameter("@ParamConstellationName", constellationName));
			sqlSession.ExecuteNonQuery(sqlCommand2);
		}
		catch (SqlException ex)
		{
			ULS.SendTraceTag(17610906u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, "Unable to remove lease entry from database, constellation {0}, {1}", new object[2] { constellationName, ex });
		}
	}

	internal static void CleanupLeaseFailoverSession(IDbSession dbSession, string constellationName)
	{
		ULS.SendTraceTag(20206093u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, "Cleaning up lease table entry for constellation {0}", new object[1] { constellationName });
		try
		{
			SqlCommand sqlCommand = new SqlCommand("DELETE FROM dbo.MSSSearchLease WHERE ConstellationName = @ParamConstellationName");
			sqlCommand.CommandType = CommandType.Text;
			using SqlCommand sqlCommand2 = sqlCommand;
			sqlCommand2.Parameters.Add(new SqlParameter("@ParamConstellationName", constellationName));
			dbSession.ExecuteNonQuery(sqlCommand2);
		}
		catch (SqlException ex)
		{
			ULS.SendTraceTag(20206094u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, "Unable to remove lease entry from database, constellation {0}, {1}", new object[2] { constellationName, ex });
		}
	}

	private static Lease CreateLease(IDataRecord record, bool isReadOnly)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected O, but got Unknown
		return new Lease(record["MemberName"].ToString().Trim(), 0, 0L, int.Parse(record["Sequence"].ToString()), long.Parse(record["TimeStamp"].ToString()), isReadOnly, -1L);
	}
}
