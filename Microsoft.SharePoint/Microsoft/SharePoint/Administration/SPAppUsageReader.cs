using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200074A RID: 1866
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public static class SPAppUsageReader
	{
		// Token: 0x060048A8 RID: 18600 RVA: 0x0023A020 File Offset: 0x00238220
		internal static int CountAppInstanceEvents(Guid appInstanceId, AppUsageEventId eventId, DateTime beginDateTimeUtc, DateTime endDateTimeUtc)
		{
			int num;
			using (SqlCommand sqlCommand = new SqlCommand())
			{
				sqlCommand.CommandType = CommandType.StoredProcedure;
				sqlCommand.CommandText = "dbo.prc_CountAppInstanceData";
				sqlCommand.Parameters.Add("@AppInstanceId", SqlDbType.UniqueIdentifier).Value = appInstanceId;
				sqlCommand.Parameters.Add("@BeginTime", SqlDbType.DateTime).Value = beginDateTimeUtc;
				sqlCommand.Parameters.Add("@EndTime", SqlDbType.DateTime).Value = endDateTimeUtc;
				if (eventId != AppUsageEventId.All)
				{
					sqlCommand.Parameters.Add("@EventId", SqlDbType.Int).Value = (int)eventId;
				}
				num = SPAppUsageReader.CountAppEntries(sqlCommand);
			}
			return num;
		}

		// Token: 0x060048A9 RID: 18601 RVA: 0x0023A0E0 File Offset: 0x002382E0
		internal static IEnumerable<SPAppUsageEntry> GetInstanceEvents(Guid appInstanceId, AppUsageEventId eventId, DateTime beginDateTimeUtc, DateTime endDateTimeUtc, uint max, uint adminType = 0U)
		{
			IEnumerable<SPAppUsageEntry> enumerable;
			using (SqlCommand sqlCommand = new SqlCommand())
			{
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
				uint[] array = new uint[]
				{
					adminType,
					(uint)Convert.ToUInt16(true)
				};
				SQM.AddToStream(SQMDP.DATAID_APPMON_GETERRORSCOUNT, ref array);
				enumerable = SPAppUsageReader.ReadAppEntries(sqlCommand);
			}
			return enumerable;
		}

		// Token: 0x060048AA RID: 18602 RVA: 0x0023A1E4 File Offset: 0x002383E4
		internal static IEnumerable<SPAppUsageEntry> GetAppEvents(Guid appProductId, Guid tenantId, AppUsageEventId eventId, DateTime beginDateTimeUtc, DateTime endDateTimeUtc, uint max, uint adminType = 0U)
		{
			IEnumerable<SPAppUsageEntry> enumerable;
			using (SqlCommand sqlCommand = new SqlCommand())
			{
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
				uint[] array = new uint[]
				{
					adminType,
					(uint)Convert.ToUInt16(true)
				};
				SQM.AddToStream(SQMDP.DATAID_APPMON_GETERRORSCOUNT, ref array);
				enumerable = SPAppUsageReader.ReadAppEntries(sqlCommand);
			}
			return enumerable;
		}

		// Token: 0x060048AB RID: 18603 RVA: 0x0023A308 File Offset: 0x00238508
		private static int CountAppEntries(SqlCommand cmd)
		{
			int num = 0;
			SPUsageApplicationProxy @default = SPUsageApplicationProxy.Default;
			if (@default != null && @default.UsageApplication != null && @default.UsageApplication.UsageDatabase != null)
			{
				SqlSession sqlSession = @default.UsageApplication.UsageDatabase.SqlSession;
				try
				{
					num = (int)sqlSession.ExecuteScalar(cmd);
				}
				catch (SqlException ex)
				{
					ULS.SendTraceTag(1861274U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Reading app usage data failed: {0}.{1}:{2}", new object[] { "SPAppUsageReader", "CountAppEntries", ex });
					throw;
				}
				return num;
			}
			ULS.SendTraceTag(1861273U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Not able to find SPUsageApplicationProxy object: {0}.{1}", new object[] { "SPAppUsageReader", "CountAppEntries" });
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentCulture, "SPUsageApplicationProxyNotFoundExceptionMessage", new object[0]));
		}

		// Token: 0x060048AC RID: 18604 RVA: 0x0023A404 File Offset: 0x00238604
		private static IEnumerable<SPAppUsageEntry> ReadAppEntries(SqlCommand cmd)
		{
			List<SPAppUsageEntry> list = new List<SPAppUsageEntry>();
			SPUsageApplicationProxy @default = SPUsageApplicationProxy.Default;
			if (@default != null && @default.UsageApplication != null && @default.UsageApplication.UsageDatabase != null)
			{
				SqlSession sqlSession = @default.UsageApplication.UsageDatabase.SqlSession;
				try
				{
					using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(cmd))
					{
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
								list.Add(new SPAppUsageEntry
								{
									AppId = sqlDataReader.GetGuid(ordinal),
									AppInstanceId = sqlDataReader.GetGuid(ordinal2),
									EventId = sqlDataReader.GetInt32(ordinal3),
									Value = sqlDataReader.GetString(ordinal4),
									SiteId = sqlDataReader.GetGuid(ordinal5),
									WebId = sqlDataReader.GetGuid(ordinal6),
									TimestampUtc = DateTime.SpecifyKind(sqlDataReader.GetDateTime(ordinal7), DateTimeKind.Utc),
									CorrelationId = sqlDataReader.GetGuid(ordinal8),
									InstallLocation = sqlDataReader.GetString(ordinal9)
								});
							}
						}
					}
				}
				catch (SqlException ex)
				{
					ULS.SendTraceTag(1353694U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Reading app usage data failed: {0}.{1}:{2}", new object[] { "SPAppUsageReader", "ReadAppEntries", ex });
					throw;
				}
				return list;
			}
			ULS.SendTraceTag(1353693U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Not able to find SPUsageApplicationProxy object: {0}.{1}", new object[] { "SPAppUsageReader", "ReadAppEntries" });
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentCulture, "SPUsageApplicationProxyNotFoundExceptionMessage", new object[0]));
		}

		// Token: 0x04002D80 RID: 11648
		private const string classId = "SPAppUsageReader";
	}
}
