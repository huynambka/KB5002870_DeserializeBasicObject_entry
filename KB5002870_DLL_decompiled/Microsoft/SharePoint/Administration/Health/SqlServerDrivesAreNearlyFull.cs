using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Health;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SqlServerDrivesAreNearlyFull : SPHealthAnalysisRule
{
	private List<SPDatabase> m_Databases = new List<SPDatabase>();

	public override string Summary => SPResource.GetString("HealthRule_Summary_SqlServerDrivesAreNearlyFull", new object[0]);

	public override string Explanation
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (SPDatabase database in m_Databases)
			{
				stringBuilder.AppendFormat("{0} on {1}, ", ((SPPersistedObject)database).Name, database.ServiceInstance.NormalizedDataSource);
			}
			if (m_Databases.Count > 0)
			{
				stringBuilder.Remove(stringBuilder.Length - 2, 2);
			}
			return SPResource.GetString("HealthRule_Explanation_SqlServerDrivesAreNearlyFull", new object[1] { stringBuilder.ToString() });
		}
	}

	public override string Remedy => SPResource.GetString("HealthRule_Remedy_SqlServerDrivesAreNearlyFull", new object[0]);

	public override SPHealthCheckErrorLevel ErrorLevel => (SPHealthCheckErrorLevel)1;

	public override SPHealthCategory Category => (SPHealthCategory)3;

	public override SPHealthAnalysisRuleAutomaticExecutionParameters AutomaticExecutionParameters
	{
		get
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected O, but got Unknown
			SPHealthAnalysisRuleAutomaticExecutionParameters val = new SPHealthAnalysisRuleAutomaticExecutionParameters();
			val.Schedule = (SPHealthCheckSchedule)0;
			val.Scope = (SPHealthCheckScope)0;
			val.ServiceType = typeof(SPTimerService);
			return val;
		}
	}

	public override long KnowledgeBaseArticleId => 163560L;

	public override SPHealthCheckStatus Check()
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Expected O, but got Unknown
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected O, but got Unknown
		if (!SPFarm.Joined)
		{
			throw new InvalidOperationException();
		}
		foreach (SPServer item in (SPPersistedObjectCollection<SPServer>)(object)SPFarm.Local.Servers)
		{
			if (item.IsSqlAzure)
			{
				continue;
			}
			ULS.SendTraceTag(959866724u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)50, "Scanning all databases on {0} for free drive space.", new object[1] { ((SPPersistedObject)item).Name });
			SPDatabaseServiceInstanceCollection val = new SPDatabaseServiceInstanceCollection(item);
			foreach (SPDatabaseServiceInstance item2 in (SPPersistedObjectCollection<SPDatabaseServiceInstance>)(object)val)
			{
				SPDatabaseCollection val2 = new SPDatabaseCollection(item2);
				Dictionary<char, int> dictionary = null;
				foreach (SPDatabase item3 in (SPPersistedObjectCollection<SPDatabase>)(object)val2)
				{
					try
					{
						if (dictionary == null)
						{
							dictionary = GetDriveSpace(item3);
						}
						if (dictionary.Count != 0)
						{
							CheckDb(item3, dictionary);
						}
					}
					catch (SqlException ex)
					{
						ULS.SendTraceTag(1719040052u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)100, "Error occured while checking the drive space used by the db {0}: {1}", new object[2]
						{
							((object)item3).ToString(),
							ex.ToString()
						});
					}
				}
			}
		}
		if (m_Databases.Count <= 0)
		{
			return (SPHealthCheckStatus)0;
		}
		return (SPHealthCheckStatus)1;
	}

	private void CheckDb(SPDatabase db, Dictionary<char, int> driveSpace)
	{
		using SqlCommand sqlCommand = new SqlCommand("[sys].[sp_helpfile]");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		using SqlDataReader sqlDataReader = db.SqlSession.ExecuteReader(sqlCommand, CommandBehavior.CloseConnection);
		while (sqlDataReader.Read())
		{
			char key = sqlDataReader.GetString(2)[0];
			double num = StringToDouble(sqlDataReader.GetString(4)) / 1024.0;
			double num2 = StringToPercent(sqlDataReader.GetString(6), num);
			if (driveSpace.TryGetValue(key, out var value) && (double)value < num * (num2 * 2.0))
			{
				m_Databases.Add(db);
			}
		}
	}

	private static double StringToPercent(string value, double size)
	{
		double result = 20.0;
		int num = value.IndexOf('%');
		if (num > 0)
		{
			string s = value.Remove(num).Trim();
			if (!double.TryParse(s, out result))
			{
				result = 20.0;
			}
		}
		else
		{
			num = value.IndexOf(" KB", StringComparison.OrdinalIgnoreCase);
			if (num > 0 && size > 0.0)
			{
				string s2 = value.Remove(num).Trim();
				result = (double.TryParse(s2, out result) ? (result / 1024.0 / size * 100.0) : 20.0);
			}
		}
		return result / 100.0;
	}

	private static double StringToDouble(string value)
	{
		double result = 0.0;
		int num = value.IndexOf(' ');
		if (num > 0)
		{
			string s = value.Remove(num).Trim();
			if (!double.TryParse(s, out result))
			{
				result = 0.0;
			}
		}
		return result;
	}

	private static Dictionary<char, int> GetDriveSpace(SPDatabase anyDb)
	{
		Dictionary<char, int> dictionary = new Dictionary<char, int>();
		using SqlCommand sqlCommand = new SqlCommand("[sys].[xp_fixeddrives]");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		using SqlDataReader sqlDataReader = anyDb.ServiceInstance.GetMasterSessionForProvisioning().ExecuteReader(sqlCommand);
		while (sqlDataReader.Read())
		{
			dictionary[sqlDataReader.GetString(0)[0]] = sqlDataReader.GetInt32(1);
		}
		return dictionary;
	}
}
