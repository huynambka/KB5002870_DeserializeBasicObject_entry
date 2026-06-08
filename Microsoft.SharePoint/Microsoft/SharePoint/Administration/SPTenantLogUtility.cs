using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Security.Permissions;
using System.Security.Principal;
using System.Text;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000BF5 RID: 3061
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public static class SPTenantLogUtility
	{
		// Token: 0x17002727 RID: 10023
		// (get) Token: 0x060083E0 RID: 33760 RVA: 0x003AECB8 File Offset: 0x003ACEB8
		private static SPTenantLogUsageDefinition Provider
		{
			get
			{
				if (SPTenantLogUtility.s_Provider == null)
				{
					SPFarm local = SPFarm.Local;
					if (local != null)
					{
						SPTenantLogUtility.s_Provider = local.GetChild<SPTenantLogUsageDefinition>(SPConstants.DefaultLocalObjectName);
					}
				}
				return SPTenantLogUtility.s_Provider;
			}
		}

		// Token: 0x17002728 RID: 10024
		// (get) Token: 0x060083E1 RID: 33761 RVA: 0x003AECF8 File Offset: 0x003ACEF8
		private static SqlSession SqlSession
		{
			get
			{
				if (SPTenantLogUtility.s_SqlSession == null)
				{
					if (SPTenantLogUtility.Provider != null && SPTenantLogUtility.Provider.UsageApplication != null && SPTenantLogUtility.Provider.UsageApplication.UsageDatabase != null)
					{
						SPTenantLogUtility.s_SqlSession = SPTenantLogUtility.Provider.UsageApplication.UsageDatabase.SqlSession;
					}
					else
					{
						ULS.SendTraceTag(1323088U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Getting SqlSession failed because either TenantLog Provider, UsageApplication or UsageDatabase was null.");
					}
				}
				return SPTenantLogUtility.s_SqlSession;
			}
		}

		// Token: 0x17002729 RID: 10025
		// (get) Token: 0x060083E2 RID: 33762 RVA: 0x003AED78 File Offset: 0x003ACF78
		// (set) Token: 0x060083E3 RID: 33763 RVA: 0x003AED94 File Offset: 0x003ACF94
		internal static DateTime LatestLogCollectionTimeInUtc
		{
			get
			{
				SPTenantLogUsageDefinition local = SPTenantLogUsageDefinition.Local;
				return local.LatestLogCollectionTimeInUtc;
			}
			set
			{
				SPTenantLogUsageDefinition local = SPTenantLogUsageDefinition.Local;
				local.LatestLogCollectionTimeInUtc = value;
				try
				{
					local.Update();
				}
				catch (SPUpdatedConcurrencyException)
				{
				}
			}
		}

		// Token: 0x060083E4 RID: 33764 RVA: 0x003AEDCC File Offset: 0x003ACFCC
		public static void WriteLogEntry(int categoryId, int source, string message)
		{
			Guid guid = Guid.Empty;
			if (SPContext.Current != null)
			{
				if (SPContext.Current.SiteSubscription != null)
				{
					guid = SPContext.Current.SiteSubscription.Id.Id;
				}
			}
			else if (SPServiceContext.Current != null && SPServiceContext.Current.SiteSubscriptionId != null)
			{
				guid = SPServiceContext.Current.SiteSubscriptionId.Id;
			}
			ULS.SendTraceTag(2478664U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.VerboseEx, "Retrieved Site Subscription ID : {0}", new object[] { guid });
			SPTenantLogUtility.WriteLogEntry(categoryId, source, guid, message);
		}

		// Token: 0x060083E5 RID: 33765 RVA: 0x003AEE6C File Offset: 0x003AD06C
		internal static void WriteLogEntry(int categoryId, int source, Guid siteSubscriptionId, string message)
		{
			ULS.SendTraceTag(2478663U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.VerboseEx, "Entering SPTenantLogUtility.WriteLogEntry with parameters: categoryId : {0}, source : {1}, siteSubscriptionId : {2} and messsage : {3}", new object[]
			{
				categoryId,
				source,
				siteSubscriptionId.ToString(),
				message
			});
			SPUsageManager local = SPUsageManager.Local;
			if (local == null)
			{
				ULS.SendTraceTag(833044U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "TenantLog entry not logged because the Usage Manager was null.");
				return;
			}
			if (!local.LoggingEnabled)
			{
				ULS.SendTraceTag(833045U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "TenantLog entry not logged because the Usage Logging not enabled.");
				return;
			}
			if (SPTenantLogUtility.Provider == null)
			{
				ULS.SendTraceTag(833046U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "TenantLog entry not logged because the TenantLog Provider was null.");
				return;
			}
			if (!SPTenantLogUtility.Provider.Enabled)
			{
				ULS.SendTraceTag(833047U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "TenantLog entry not logged because the TenantLog Provider was not enabled.");
				return;
			}
			if (siteSubscriptionId == Guid.Empty)
			{
				ULS.SendTraceTag(1636246U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "TenantLog entry not logged because there is no SiteSubscriptionId in the context.");
				return;
			}
			SPTenantLogUsageEntry sptenantLogUsageEntry = new SPTenantLogUsageEntry();
			sptenantLogUsageEntry.SiteSubscriptionId = siteSubscriptionId;
			sptenantLogUsageEntry.CategoryId = categoryId;
			sptenantLogUsageEntry.Source = source;
			if (message != null)
			{
				if (message.Length > 1024)
				{
					message = message.Substring(0, 1024);
				}
			}
			else
			{
				message = string.Empty;
			}
			sptenantLogUsageEntry.Message = SPTenantLogUtility.RemoveASCIIControlCharacters(message);
			sptenantLogUsageEntry.CorrelationId = ULS.CorrelationGetVisibleID();
			string currentThreadUserLogin = SPUtility.GetCurrentThreadUserLogin();
			if (currentThreadUserLogin != null && SPTenantLogUtility.ImpersonatingRemoteUser())
			{
				if (!SPClaimEncodingManager.IsEncodedClaim(currentThreadUserLogin))
				{
					sptenantLogUsageEntry.User = currentThreadUserLogin.ToUpperInvariant();
				}
				else
				{
					string accountName = SPUtility.GetAccountName(currentThreadUserLogin);
					SPClaim spclaim = SPClaimEncodingManager.DecodeClaimFromFormsSuffix(accountName);
					sptenantLogUsageEntry.User = spclaim.Value.ToUpperInvariant();
				}
			}
			else
			{
				sptenantLogUsageEntry.User = string.Empty;
			}
			ULS.SendTraceTag(2478665U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.VerboseEx, "UsageEntry message: {0}, user: {1}, SiteSubscriptionId: {2}, CorrelationId:{3} ", new object[] { sptenantLogUsageEntry.Message, sptenantLogUsageEntry.User, sptenantLogUsageEntry.SiteSubscriptionId, sptenantLogUsageEntry.CorrelationId });
			local.LogUsage(sptenantLogUsageEntry);
			ULS.SendTraceTag(2478666U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.VerboseEx, "Leaving SPTenantLogUtility.WriteLogEntry.");
		}

		// Token: 0x060083E6 RID: 33766 RVA: 0x003AF09C File Offset: 0x003AD29C
		internal static void CreateIndex(string indexName, IList<SPColumnDefinition> columns)
		{
			if (SPTenantLogUtility.SqlSession == null)
			{
				ULS.SendTraceTag(1323090U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Create Index for TenantLog failed because SqlSession was null.");
				return;
			}
			using (SqlCommand sqlCommand = new SqlCommand())
			{
				sqlCommand.CommandType = CommandType.StoredProcedure;
				sqlCommand.CommandText = "dbo.prc_EnsureIndexHelper";
				sqlCommand.Parameters.Add(new SqlParameter("@TypeName", SqlDbType.NVarChar, 100)).Value = SPTenantLogUtility.Provider.TableName;
				sqlCommand.Parameters.Add(new SqlParameter("@IndexName", SqlDbType.NVarChar)).Value = indexName;
				StringBuilder stringBuilder = new StringBuilder();
				foreach (SPColumnDefinition spcolumnDefinition in columns)
				{
					stringBuilder.Append(spcolumnDefinition.Name);
					if (spcolumnDefinition.IndexInASC)
					{
						stringBuilder.Append(" ASC,");
					}
					else
					{
						stringBuilder.Append(" DESC,");
					}
				}
				sqlCommand.Parameters.Add(new SqlParameter("@Columns", SqlDbType.NVarChar, 3800)).Value = stringBuilder.ToString();
				ULS.SendTraceTag(1323091U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Create Index for {0} with name ({1}) columns ({2}).", new object[]
				{
					SPTenantLogUtility.Provider.TableName,
					indexName,
					stringBuilder.ToString()
				});
				try
				{
					SPTenantLogUtility.SqlSession.ExecuteNonQuery(sqlCommand);
				}
				catch (SqlException ex)
				{
					ULS.SendTraceTag(1323092U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Create Index for {0} failed with : {1}.", new object[]
					{
						SPTenantLogUtility.Provider.TableName,
						ex
					});
					throw;
				}
			}
		}

		// Token: 0x060083E7 RID: 33767 RVA: 0x003AF284 File Offset: 0x003AD484
		internal static void CreateTVFs()
		{
			if (SPTenantLogUtility.SqlSession == null)
			{
				ULS.SendTraceTag(1323093U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Creating query TVFs for {0} failed because SqlSession was null.", new object[] { SPTenantLogUtility.Provider.TableName });
				return;
			}
			using (SqlCommand sqlCommand = new SqlCommand())
			{
				sqlCommand.CommandType = CommandType.StoredProcedure;
				sqlCommand.CommandText = "dbo.prc_TenantLog_CreateTVFs";
				ULS.SendTraceTag(1323094U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Create query TVFs for {0}.", new object[] { SPTenantLogUtility.Provider.TableName });
				try
				{
					SPTenantLogUtility.SqlSession.ExecuteNonQuery(sqlCommand);
				}
				catch (SqlException ex)
				{
					ULS.SendTraceTag(1323095U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Creating query TVFs for {0} failed with : {1}.", new object[]
					{
						SPTenantLogUtility.Provider.TableName,
						ex
					});
					throw;
				}
			}
		}

		// Token: 0x060083E8 RID: 33768 RVA: 0x003AF374 File Offset: 0x003AD574
		internal static IEnumerable<SPTenantLogUsageEntry> GetLogEntries(Guid siteSubscriptionId, DateTime beginDateTimeUtc, DateTime endDateTimeUtc, uint nRows)
		{
			if (siteSubscriptionId == Guid.Empty)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(1664707U, ULSCat.msoulscat_WSS_Usage, "siteSubscriptionId", typeof(ArgumentException));
			}
			string text = string.Format(CultureInfo.CurrentCulture, "SPTenantLogUtility.GetLogEntries : SiteSubscriptionId: {0}, beginDateTimeUtc: {1}, endDateTimeUtc: {2}, nRows: {3}", new object[] { siteSubscriptionId, beginDateTimeUtc, endDateTimeUtc, nRows });
			IEnumerable<SPTenantLogUsageEntry> logEntriesHelper;
			using (new SPMonitoredScope(text))
			{
				SqlParameter[] array = new SqlParameter[0];
				string text2 = "dbo.TVF_TenantLog_SiteSubscriptionId(";
				logEntriesHelper = SPTenantLogUtility.GetLogEntriesHelper(siteSubscriptionId, beginDateTimeUtc, endDateTimeUtc, nRows, text2, array);
			}
			return logEntriesHelper;
		}

		// Token: 0x060083E9 RID: 33769 RVA: 0x003AF430 File Offset: 0x003AD630
		internal static IEnumerable<SPTenantLogUsageEntry> GetLogEntries(Guid siteSubscriptionId, DateTime beginDateTimeUtc, DateTime endDateTimeUtc, uint nRows, int source)
		{
			if (siteSubscriptionId == Guid.Empty)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(1664708U, ULSCat.msoulscat_WSS_Usage, "siteSubscriptionId", typeof(ArgumentException));
			}
			string text = string.Format(CultureInfo.CurrentCulture, "SPTenantLogUtility.GetLogEntries : SiteSubscriptionId: {0}, beginDateTimeUtc: {1}, endDateTimeUtc: {2}, nRows: {3}, source: {4}", new object[] { siteSubscriptionId, beginDateTimeUtc, endDateTimeUtc, nRows, source });
			IEnumerable<SPTenantLogUsageEntry> logEntriesHelper;
			using (new SPMonitoredScope(text))
			{
				SqlParameter[] array = new SqlParameter[]
				{
					new SqlParameter("@Source", SqlDbType.Int)
					{
						Value = source
					}
				};
				string text2 = "dbo.TVF_TenantLog_Source(@Source,";
				logEntriesHelper = SPTenantLogUtility.GetLogEntriesHelper(siteSubscriptionId, beginDateTimeUtc, endDateTimeUtc, nRows, text2, array);
			}
			return logEntriesHelper;
		}

		// Token: 0x060083EA RID: 33770 RVA: 0x003AF51C File Offset: 0x003AD71C
		internal static IEnumerable<SPTenantLogUsageEntry> GetLogEntries(Guid siteSubscriptionId, DateTime beginDateTimeUtc, DateTime endDateTimeUtc, uint nRows, Guid correlationId)
		{
			if (siteSubscriptionId == Guid.Empty)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(1664709U, ULSCat.msoulscat_WSS_Usage, "siteSubscriptionId", typeof(ArgumentException));
			}
			string text = string.Format(CultureInfo.CurrentCulture, "SPTenantLogUtility.GetLogEntries : SiteSubscriptionId: {0}, beginDateTimeUtc: {1}, endDateTimeUtc: {2}, nRows: {3}, correlationId: {4}", new object[] { siteSubscriptionId, beginDateTimeUtc, endDateTimeUtc, nRows, correlationId });
			IEnumerable<SPTenantLogUsageEntry> logEntriesHelper;
			using (new SPMonitoredScope(text))
			{
				SqlParameter[] array = new SqlParameter[]
				{
					new SqlParameter("@CorrelationId", SqlDbType.UniqueIdentifier)
					{
						Value = correlationId
					}
				};
				string text2 = "dbo.TVF_TenantLog_CorrelationId(@CorrelationId,";
				logEntriesHelper = SPTenantLogUtility.GetLogEntriesHelper(siteSubscriptionId, beginDateTimeUtc, endDateTimeUtc, nRows, text2, array);
			}
			return logEntriesHelper;
		}

		// Token: 0x060083EB RID: 33771 RVA: 0x003AF608 File Offset: 0x003AD808
		internal static IEnumerable<SPTenantLogUsageEntry> GetLogEntries(Guid siteSubscriptionId, DateTime beginDateTimeUtc, DateTime endDateTimeUtc, uint nRows, string userLogin)
		{
			if (siteSubscriptionId == Guid.Empty)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(1664710U, ULSCat.msoulscat_WSS_Usage, "siteSubscriptionId", typeof(ArgumentException));
			}
			string text = string.Format(CultureInfo.CurrentCulture, "SPTenantLogUtility.GetLogEntries : SiteSubscriptionId: {0}, beginDateTimeUtc: {1}, endDateTimeUtc: {2}, nRows: {3}, userLogin: {4}", new object[] { siteSubscriptionId, beginDateTimeUtc, endDateTimeUtc, nRows, userLogin });
			IEnumerable<SPTenantLogUsageEntry> logEntriesHelper;
			using (new SPMonitoredScope(text))
			{
				SqlParameter[] array = new SqlParameter[]
				{
					new SqlParameter("@UserLogin", SqlDbType.NVarChar, 300)
					{
						Value = userLogin
					}
				};
				string text2 = "dbo.TVF_TenantLog_UserLogin(@UserLogin,";
				logEntriesHelper = SPTenantLogUtility.GetLogEntriesHelper(siteSubscriptionId, beginDateTimeUtc, endDateTimeUtc, nRows, text2, array);
			}
			return logEntriesHelper;
		}

		// Token: 0x060083EC RID: 33772 RVA: 0x003AF868 File Offset: 0x003ADA68
		private static IEnumerable<SPTenantLogUsageEntry> GetLogEntriesHelper(Guid siteSubscriptionId, DateTime beginDateTimeUtc, DateTime endDateTimeUtc, uint nRows, string selectedTVF, SqlParameter[] selectedParameters)
		{
			SPTenantLogUtility.<>c__DisplayClass4 CS$<>8__locals1 = new SPTenantLogUtility.<>c__DisplayClass4();
			SQM.DpIncrementOne(SQMDP.DATAID_BCSLOGSRPSQUERYCOUNT);
			SPUsageApplicationProxy @default = SPUsageApplicationProxy.Default;
			if (!(@default != null))
			{
				ULS.SendTraceTag(1585623U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Getting SqlSession for Tenant Log Provider failed because SPUsageApplicationProxy object was null.");
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "SPUsageApplicationProxyNotFoundExceptionMessage", new object[0]));
			}
			CS$<>8__locals1.sqlSession = @default.UsageApplication.UsageDatabase.SqlSession;
			if (beginDateTimeUtc > endDateTimeUtc || nRows == 0U)
			{
				return new List<SPTenantLogUsageEntry>();
			}
			if (nRows > 5000U)
			{
				nRows = 5000U;
			}
			CS$<>8__locals1.tenantLogEntries = new List<SPTenantLogUsageEntry>((int)nRows);
			using (SqlCommand cmd = new SqlCommand())
			{
				cmd.CommandType = CommandType.Text;
				selectedTVF += " @SiteSubscriptionId, @BeginDateTimeUtc, @EndDateTimeUtc, @NRows)";
				cmd.CommandText = "SELECT [LogTime], [SiteSubscriptionId], [UserLogin],\r\n                                           [CorrelationId], [CategoryId], [Message], [Source]\r\n                                    FROM " + selectedTVF;
				cmd.Parameters.AddRange(selectedParameters);
				cmd.Parameters.Add(new SqlParameter("@SiteSubscriptionId", SqlDbType.UniqueIdentifier)).Value = siteSubscriptionId;
				cmd.Parameters.Add(new SqlParameter("@BeginDateTimeUtc", SqlDbType.DateTime)).Value = beginDateTimeUtc;
				cmd.Parameters.Add(new SqlParameter("@EndDateTimeUtc", SqlDbType.DateTime)).Value = endDateTimeUtc;
				cmd.Parameters.Add(new SqlParameter("@NRows", SqlDbType.Int)).Value = (int)nRows;
				try
				{
					SecurityContext.RunAsProcess(delegate
					{
						using (SqlDataReader sqlDataReader = CS$<>8__locals1.sqlSession.ExecuteReader(cmd))
						{
							if (sqlDataReader != null && sqlDataReader.HasRows)
							{
								int ordinal = sqlDataReader.GetOrdinal("LogTime");
								int ordinal2 = sqlDataReader.GetOrdinal("SiteSubscriptionId");
								int ordinal3 = sqlDataReader.GetOrdinal("CorrelationId");
								int ordinal4 = sqlDataReader.GetOrdinal("UserLogin");
								int ordinal5 = sqlDataReader.GetOrdinal("Message");
								int ordinal6 = sqlDataReader.GetOrdinal("CategoryId");
								int ordinal7 = sqlDataReader.GetOrdinal("Source");
								while (sqlDataReader.Read())
								{
									SPTenantLogUsageEntry sptenantLogUsageEntry = new SPTenantLogUsageEntry();
									sptenantLogUsageEntry.TimestampUtc = sqlDataReader.GetDateTime(ordinal);
									sptenantLogUsageEntry.SiteSubscriptionId = sqlDataReader.GetGuid(ordinal2);
									sptenantLogUsageEntry.CorrelationId = sqlDataReader.GetGuid(ordinal3);
									sptenantLogUsageEntry.User = (sqlDataReader.IsDBNull(ordinal4) ? string.Empty : sqlDataReader.GetString(ordinal4));
									sptenantLogUsageEntry.Message = (sqlDataReader.IsDBNull(ordinal5) ? string.Empty : sqlDataReader.GetString(ordinal5));
									sptenantLogUsageEntry.CategoryId = sqlDataReader.GetInt32(ordinal6);
									sptenantLogUsageEntry.Source = sqlDataReader.GetInt32(ordinal7);
									CS$<>8__locals1.tenantLogEntries.Add(sptenantLogUsageEntry);
								}
							}
						}
					});
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1585624U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Reading TenantLog entries for SitesubscriptionId {0} failed with : {1}.", new object[] { siteSubscriptionId, ex });
					throw;
				}
			}
			SQM.AddToAvgDp(SQMDP.DATAID_BCSLOGSRPSROWCOUNT, (uint)CS$<>8__locals1.tenantLogEntries.Count);
			return CS$<>8__locals1.tenantLogEntries;
		}

		// Token: 0x060083ED RID: 33773 RVA: 0x003AFAB8 File Offset: 0x003ADCB8
		private static string RemoveASCIIControlCharacters(string message)
		{
			StringBuilder stringBuilder = new StringBuilder(message.Length);
			foreach (char c in message)
			{
				if (c > '\u001f')
				{
					stringBuilder.Append(c);
				}
				else
				{
					stringBuilder.Append(' ');
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060083EE RID: 33774 RVA: 0x003AFB08 File Offset: 0x003ADD08
		private static bool ImpersonatingRemoteUser()
		{
			WindowsIdentity current = WindowsIdentity.GetCurrent(true);
			return current != null && !SPSecurity.ImpersonatingSelf;
		}

		// Token: 0x04004A11 RID: 18961
		internal const int MaxMessageLength = 1024;

		// Token: 0x04004A12 RID: 18962
		internal const int MaxNumRows = 5000;

		// Token: 0x04004A13 RID: 18963
		internal const int Source = 1;

		// Token: 0x04004A14 RID: 18964
		private static SPTenantLogUsageDefinition s_Provider;

		// Token: 0x04004A15 RID: 18965
		private static SqlSession s_SqlSession;

		// Token: 0x02000BF6 RID: 3062
		internal enum Category
		{
			// Token: 0x04004A17 RID: 18967
			BCS_ShimError = 1001,
			// Token: 0x04004A18 RID: 18968
			BCS_DevEvents,
			// Token: 0x04004A19 RID: 18969
			DevSite_DeveloperFeatureActivated = 3001,
			// Token: 0x04004A1A RID: 18970
			DevSite_DeveloperFeatureDeactivated,
			// Token: 0x04004A1B RID: 18971
			DevSite_EnableAppSideloadingFeatureActivated,
			// Token: 0x04004A1C RID: 18972
			DevSite_EnableAppSideloadingFeatureDectivated
		}
	}
}
