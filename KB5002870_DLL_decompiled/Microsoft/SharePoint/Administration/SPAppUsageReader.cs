using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class SPAppUsageReader
{
	private const string classId = "SPAppUsageReader";

	internal static int CountAppInstanceEvents(Guid appInstanceId, AppUsageEventId eventId, DateTime beginDateTimeUtc, DateTime endDateTimeUtc)
	{
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.CommandText = "dbo.prc_CountAppInstanceData";
		sqlCommand.Parameters.Add("@AppInstanceId", SqlDbType.UniqueIdentifier).Value = appInstanceId;
		sqlCommand.Parameters.Add("@BeginTime", SqlDbType.DateTime).Value = beginDateTimeUtc;
		sqlCommand.Parameters.Add("@EndTime", SqlDbType.DateTime).Value = endDateTimeUtc;
		if (eventId != AppUsageEventId.All)
		{
			sqlCommand.Parameters.Add("@EventId", SqlDbType.Int).Value = (int)eventId;
		}
		return CountAppEntries(sqlCommand);
	}

	internal static IEnumerable<SPAppUsageEntry> GetInstanceEvents(Guid appInstanceId, AppUsageEventId eventId, DateTime beginDateTimeUtc, DateTime endDateTimeUtc, uint max, uint adminType = 0u)
	{
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.CommandText = "dbo.prc_ReadAppInstanceData";
		sqlCommand.Parameters.Add("@AppInstanceId", SqlDbType.UniqueIdentifier).Value = appInstanceId;
		sqlCommand.Parameters.Add("@BeginTime", SqlDbType.DateTime).Value = beginDateTimeUtc;
		sqlCommand.Parameters.Add("@EndTime", SqlDbType.DateTime).Value = endDateTimeUtc;
		sqlCommand.Parameters.Add(new SqlParameter("@Rows", SqlDbType.Int)).Value = max;
		if (eventId != AppUsageEventId.All)
		{
			sqlCommand.Parameters.Add("@EventId", SqlDbType.Int).Value = (int)eventId;
		}
		uint[] values = new uint[2]
		{
			adminType,
			Convert.ToUInt16(value: true)
		};
		SQM.AddToStream(SQMDP.DATAID_APPMON_GETERRORSCOUNT, ref values);
		return ReadAppEntries(sqlCommand);
	}

	internal static IEnumerable<SPAppUsageEntry> GetAppEvents(Guid appProductId, Guid tenantId, AppUsageEventId eventId, DateTime beginDateTimeUtc, DateTime endDateTimeUtc, uint max, uint adminType = 0u)
	{
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.CommandText = "dbo.prc_ReadAppData";
		sqlCommand.Parameters.Add("@AppId", SqlDbType.UniqueIdentifier).Value = appProductId;
		sqlCommand.Parameters.Add("@SiteSubscriptionId", SqlDbType.UniqueIdentifier).Value = tenantId;
		sqlCommand.Parameters.Add("@BeginTime", SqlDbType.DateTime).Value = beginDateTimeUtc;
		sqlCommand.Parameters.Add("@EndTime", SqlDbType.DateTime).Value = endDateTimeUtc;
		sqlCommand.Parameters.Add(new SqlParameter("@Rows", SqlDbType.Int)).Value = max;
		if (eventId != AppUsageEventId.All)
		{
			sqlCommand.Parameters.Add("@EventId", SqlDbType.Int).Value = (int)eventId;
		}
		uint[] values = new uint[2]
		{
			adminType,
			Convert.ToUInt16(value: true)
		};
		SQM.AddToStream(SQMDP.DATAID_APPMON_GETERRORSCOUNT, ref values);
		return ReadAppEntries(sqlCommand);
	}

	private static int CountAppEntries(SqlCommand cmd)
	{
		int num = 0;
		SPUsageApplicationProxy sPUsageApplicationProxy = SPUsageApplicationProxy.Default;
		if (sPUsageApplicationProxy != null && sPUsageApplicationProxy.UsageApplication != null && sPUsageApplicationProxy.UsageApplication.UsageDatabase != null)
		{
			SqlSession sqlSession = sPUsageApplicationProxy.UsageApplication.UsageDatabase.SqlSession;
			try
			{
				return (int)sqlSession.ExecuteScalar(cmd);
			}
			catch (SqlException ex)
			{
				ULS.SendTraceTag(1861274u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Reading app usage data failed: {0}.{1}:{2}", "SPAppUsageReader", "CountAppEntries", ex);
				throw;
			}
		}
		ULS.SendTraceTag(1861273u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Not able to find SPUsageApplicationProxy object: {0}.{1}", "SPAppUsageReader", "CountAppEntries");
		throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentCulture, "SPUsageApplicationProxyNotFoundExceptionMessage"));
	}

	private static IEnumerable<SPAppUsageEntry> ReadAppEntries(SqlCommand cmd)
	{
		List<SPAppUsageEntry> list = new List<SPAppUsageEntry>();
		SPUsageApplicationProxy sPUsageApplicationProxy = SPUsageApplicationProxy.Default;
		if (sPUsageApplicationProxy != null && sPUsageApplicationProxy.UsageApplication != null && sPUsageApplicationProxy.UsageApplication.UsageDatabase != null)
		{
			SqlSession sqlSession = sPUsageApplicationProxy.UsageApplication.UsageDatabase.SqlSession;
			try
			{
				using SqlDataReader sqlDataReader = sqlSession.ExecuteReader(cmd);
				if (sqlDataReader != null && sqlDataReader.HasRows)
				{
					int ordinal = sqlDataReader.GetOrdinal("AppId");
					int ordinal2 = sqlDataReader.GetOrdinal("AppInstanceId");
					int ordinal3 = sqlDataReader.GetOrdinal("EventId");
					int ordinal4 = sqlDataReader.GetOrdinal("Value");
					int ordinal5 = sqlDataReader.GetOrdinal("SiteId");
					int ordinal6 = sqlDataReader.GetOrdinal("WebId");
					int ordinal7 = sqlDataReader.GetOrdinal("LogTime");
					int ordinal8 = sqlDataReader.GetOrdinal("CorrelationId");
					int ordinal9 = sqlDataReader.GetOrdinal("InstallLocation");
					while (sqlDataReader.Read())
					{
						SPAppUsageEntry sPAppUsageEntry = new SPAppUsageEntry();
						sPAppUsageEntry.AppId = sqlDataReader.GetGuid(ordinal);
						sPAppUsageEntry.AppInstanceId = sqlDataReader.GetGuid(ordinal2);
						sPAppUsageEntry.EventId = sqlDataReader.GetInt32(ordinal3);
						sPAppUsageEntry.Value = sqlDataReader.GetString(ordinal4);
						sPAppUsageEntry.SiteId = sqlDataReader.GetGuid(ordinal5);
						sPAppUsageEntry.WebId = sqlDataReader.GetGuid(ordinal6);
						sPAppUsageEntry.TimestampUtc = DateTime.SpecifyKind(sqlDataReader.GetDateTime(ordinal7), DateTimeKind.Utc);
						sPAppUsageEntry.CorrelationId = sqlDataReader.GetGuid(ordinal8);
						sPAppUsageEntry.InstallLocation = sqlDataReader.GetString(ordinal9);
						list.Add(sPAppUsageEntry);
					}
				}
			}
			catch (SqlException ex)
			{
				ULS.SendTraceTag(1353694u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Reading app usage data failed: {0}.{1}:{2}", "SPAppUsageReader", "ReadAppEntries", ex);
				throw;
			}
			return list;
		}
		ULS.SendTraceTag(1353693u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Not able to find SPUsageApplicationProxy object: {0}.{1}", "SPAppUsageReader", "ReadAppEntries");
		throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentCulture, "SPUsageApplicationProxyNotFoundExceptionMessage"));
	}
}
