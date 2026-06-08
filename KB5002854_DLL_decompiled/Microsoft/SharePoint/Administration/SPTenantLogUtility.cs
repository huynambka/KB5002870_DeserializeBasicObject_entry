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

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class SPTenantLogUtility
{
	internal enum Category
	{
		BCS_ShimError = 1001,
		BCS_DevEvents = 1002,
		DevSite_DeveloperFeatureActivated = 3001,
		DevSite_DeveloperFeatureDeactivated = 3002,
		DevSite_EnableAppSideloadingFeatureActivated = 3003,
		DevSite_EnableAppSideloadingFeatureDectivated = 3004
	}

	internal const int MaxMessageLength = 1024;

	internal const int MaxNumRows = 5000;

	internal const int Source = 1;

	private static SPTenantLogUsageDefinition s_Provider;

	private static SqlSession s_SqlSession;

	private static SPTenantLogUsageDefinition Provider
	{
		get
		{
			if (s_Provider == null)
			{
				SPFarm local = SPFarm.Local;
				if (local != null)
				{
					s_Provider = local.GetChild<SPTenantLogUsageDefinition>(SPConstants.DefaultLocalObjectName);
				}
			}
			return s_Provider;
		}
	}

	private static SqlSession SqlSession
	{
		get
		{
			if (s_SqlSession == null)
			{
				if (Provider != null && Provider.UsageApplication != null && Provider.UsageApplication.UsageDatabase != null)
				{
					s_SqlSession = Provider.UsageApplication.UsageDatabase.SqlSession;
				}
				else
				{
					ULS.SendTraceTag(1323088u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Getting SqlSession failed because either TenantLog Provider, UsageApplication or UsageDatabase was null.");
				}
			}
			return s_SqlSession;
		}
	}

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
		ULS.SendTraceTag(2478664u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.VerboseEx, "Retrieved Site Subscription ID : {0}", guid);
		WriteLogEntry(categoryId, source, guid, message);
	}

	internal static void WriteLogEntry(int categoryId, int source, Guid siteSubscriptionId, string message)
	{
		ULS.SendTraceTag(2478663u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.VerboseEx, "Entering SPTenantLogUtility.WriteLogEntry with parameters: categoryId : {0}, source : {1}, siteSubscriptionId : {2} and messsage : {3}", categoryId, source, siteSubscriptionId.ToString(), message);
		SPUsageManager local = SPUsageManager.Local;
		if (local == null)
		{
			ULS.SendTraceTag(833044u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "TenantLog entry not logged because the Usage Manager was null.");
			return;
		}
		if (!local.LoggingEnabled)
		{
			ULS.SendTraceTag(833045u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "TenantLog entry not logged because the Usage Logging not enabled.");
			return;
		}
		if (Provider == null)
		{
			ULS.SendTraceTag(833046u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "TenantLog entry not logged because the TenantLog Provider was null.");
			return;
		}
		if (!Provider.Enabled)
		{
			ULS.SendTraceTag(833047u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "TenantLog entry not logged because the TenantLog Provider was not enabled.");
			return;
		}
		if (siteSubscriptionId == Guid.Empty)
		{
			ULS.SendTraceTag(1636246u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "TenantLog entry not logged because there is no SiteSubscriptionId in the context.");
			return;
		}
		SPTenantLogUsageEntry sPTenantLogUsageEntry = new SPTenantLogUsageEntry();
		sPTenantLogUsageEntry.SiteSubscriptionId = siteSubscriptionId;
		sPTenantLogUsageEntry.CategoryId = categoryId;
		sPTenantLogUsageEntry.Source = source;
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
		sPTenantLogUsageEntry.Message = RemoveASCIIControlCharacters(message);
		sPTenantLogUsageEntry.CorrelationId = ULS.CorrelationGetVisibleID();
		string currentThreadUserLogin = SPUtility.GetCurrentThreadUserLogin();
		if (currentThreadUserLogin != null && ImpersonatingRemoteUser())
		{
			if (!SPClaimEncodingManager.IsEncodedClaim(currentThreadUserLogin))
			{
				sPTenantLogUsageEntry.User = currentThreadUserLogin.ToUpperInvariant();
			}
			else
			{
				string accountName = SPUtility.GetAccountName(currentThreadUserLogin);
				SPClaim sPClaim = SPClaimEncodingManager.DecodeClaimFromFormsSuffix(accountName);
				sPTenantLogUsageEntry.User = sPClaim.Value.ToUpperInvariant();
			}
		}
		else
		{
			sPTenantLogUsageEntry.User = string.Empty;
		}
		ULS.SendTraceTag(2478665u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.VerboseEx, "UsageEntry message: {0}, user: {1}, SiteSubscriptionId: {2}, CorrelationId:{3} ", sPTenantLogUsageEntry.Message, sPTenantLogUsageEntry.User, sPTenantLogUsageEntry.SiteSubscriptionId, sPTenantLogUsageEntry.CorrelationId);
		local.LogUsage(sPTenantLogUsageEntry);
		ULS.SendTraceTag(2478666u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.VerboseEx, "Leaving SPTenantLogUtility.WriteLogEntry.");
	}

	internal static void CreateIndex(string indexName, IList<SPColumnDefinition> columns)
	{
		if (SqlSession == null)
		{
			ULS.SendTraceTag(1323090u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Create Index for TenantLog failed because SqlSession was null.");
			return;
		}
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.CommandText = "dbo.prc_EnsureIndexHelper";
		sqlCommand.Parameters.Add(new SqlParameter("@TypeName", SqlDbType.NVarChar, 100)).Value = Provider.TableName;
		sqlCommand.Parameters.Add(new SqlParameter("@IndexName", SqlDbType.NVarChar)).Value = indexName;
		StringBuilder stringBuilder = new StringBuilder();
		foreach (SPColumnDefinition column in columns)
		{
			stringBuilder.Append(column.Name);
			if (column.IndexInASC)
			{
				stringBuilder.Append(" ASC,");
			}
			else
			{
				stringBuilder.Append(" DESC,");
			}
		}
		sqlCommand.Parameters.Add(new SqlParameter("@Columns", SqlDbType.NVarChar, 3800)).Value = stringBuilder.ToString();
		ULS.SendTraceTag(1323091u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Create Index for {0} with name ({1}) columns ({2}).", Provider.TableName, indexName, stringBuilder.ToString());
		try
		{
			SqlSession.ExecuteNonQuery(sqlCommand);
		}
		catch (SqlException ex)
		{
			ULS.SendTraceTag(1323092u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Create Index for {0} failed with : {1}.", Provider.TableName, ex);
			throw;
		}
	}

	internal static void CreateTVFs()
	{
		if (SqlSession == null)
		{
			ULS.SendTraceTag(1323093u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Creating query TVFs for {0} failed because SqlSession was null.", Provider.TableName);
			return;
		}
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.CommandText = "dbo.prc_TenantLog_CreateTVFs";
		ULS.SendTraceTag(1323094u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Create query TVFs for {0}.", Provider.TableName);
		try
		{
			SqlSession.ExecuteNonQuery(sqlCommand);
		}
		catch (SqlException ex)
		{
			ULS.SendTraceTag(1323095u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Creating query TVFs for {0} failed with : {1}.", Provider.TableName, ex);
			throw;
		}
	}

	internal static IEnumerable<SPTenantLogUsageEntry> GetLogEntries(Guid siteSubscriptionId, DateTime beginDateTimeUtc, DateTime endDateTimeUtc, uint nRows)
	{
		if (siteSubscriptionId == Guid.Empty)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(1664707u, ULSCat.msoulscat_WSS_Usage, "siteSubscriptionId", typeof(ArgumentException));
		}
		string name = string.Format(CultureInfo.CurrentCulture, "SPTenantLogUtility.GetLogEntries : SiteSubscriptionId: {0}, beginDateTimeUtc: {1}, endDateTimeUtc: {2}, nRows: {3}", siteSubscriptionId, beginDateTimeUtc, endDateTimeUtc, nRows);
		using (new SPMonitoredScope(name))
		{
			SqlParameter[] selectedParameters = new SqlParameter[0];
			string selectedTVF = "dbo.TVF_TenantLog_SiteSubscriptionId(";
			return GetLogEntriesHelper(siteSubscriptionId, beginDateTimeUtc, endDateTimeUtc, nRows, selectedTVF, selectedParameters);
		}
	}

	internal static IEnumerable<SPTenantLogUsageEntry> GetLogEntries(Guid siteSubscriptionId, DateTime beginDateTimeUtc, DateTime endDateTimeUtc, uint nRows, int source)
	{
		if (siteSubscriptionId == Guid.Empty)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(1664708u, ULSCat.msoulscat_WSS_Usage, "siteSubscriptionId", typeof(ArgumentException));
		}
		string name = string.Format(CultureInfo.CurrentCulture, "SPTenantLogUtility.GetLogEntries : SiteSubscriptionId: {0}, beginDateTimeUtc: {1}, endDateTimeUtc: {2}, nRows: {3}, source: {4}", siteSubscriptionId, beginDateTimeUtc, endDateTimeUtc, nRows, source);
		using (new SPMonitoredScope(name))
		{
			SqlParameter[] selectedParameters = new SqlParameter[1]
			{
				new SqlParameter("@Source", SqlDbType.Int)
				{
					Value = source
				}
			};
			string selectedTVF = "dbo.TVF_TenantLog_Source(@Source,";
			return GetLogEntriesHelper(siteSubscriptionId, beginDateTimeUtc, endDateTimeUtc, nRows, selectedTVF, selectedParameters);
		}
	}

	internal static IEnumerable<SPTenantLogUsageEntry> GetLogEntries(Guid siteSubscriptionId, DateTime beginDateTimeUtc, DateTime endDateTimeUtc, uint nRows, Guid correlationId)
	{
		if (siteSubscriptionId == Guid.Empty)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(1664709u, ULSCat.msoulscat_WSS_Usage, "siteSubscriptionId", typeof(ArgumentException));
		}
		string name = string.Format(CultureInfo.CurrentCulture, "SPTenantLogUtility.GetLogEntries : SiteSubscriptionId: {0}, beginDateTimeUtc: {1}, endDateTimeUtc: {2}, nRows: {3}, correlationId: {4}", siteSubscriptionId, beginDateTimeUtc, endDateTimeUtc, nRows, correlationId);
		using (new SPMonitoredScope(name))
		{
			SqlParameter[] selectedParameters = new SqlParameter[1]
			{
				new SqlParameter("@CorrelationId", SqlDbType.UniqueIdentifier)
				{
					Value = correlationId
				}
			};
			string selectedTVF = "dbo.TVF_TenantLog_CorrelationId(@CorrelationId,";
			return GetLogEntriesHelper(siteSubscriptionId, beginDateTimeUtc, endDateTimeUtc, nRows, selectedTVF, selectedParameters);
		}
	}

	internal static IEnumerable<SPTenantLogUsageEntry> GetLogEntries(Guid siteSubscriptionId, DateTime beginDateTimeUtc, DateTime endDateTimeUtc, uint nRows, string userLogin)
	{
		if (siteSubscriptionId == Guid.Empty)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(1664710u, ULSCat.msoulscat_WSS_Usage, "siteSubscriptionId", typeof(ArgumentException));
		}
		string name = string.Format(CultureInfo.CurrentCulture, "SPTenantLogUtility.GetLogEntries : SiteSubscriptionId: {0}, beginDateTimeUtc: {1}, endDateTimeUtc: {2}, nRows: {3}, userLogin: {4}", siteSubscriptionId, beginDateTimeUtc, endDateTimeUtc, nRows, userLogin);
		using (new SPMonitoredScope(name))
		{
			SqlParameter[] selectedParameters = new SqlParameter[1]
			{
				new SqlParameter("@UserLogin", SqlDbType.NVarChar, 300)
				{
					Value = userLogin
				}
			};
			string selectedTVF = "dbo.TVF_TenantLog_UserLogin(@UserLogin,";
			return GetLogEntriesHelper(siteSubscriptionId, beginDateTimeUtc, endDateTimeUtc, nRows, selectedTVF, selectedParameters);
		}
	}

	private static IEnumerable<SPTenantLogUsageEntry> GetLogEntriesHelper(Guid siteSubscriptionId, DateTime beginDateTimeUtc, DateTime endDateTimeUtc, uint nRows, string selectedTVF, SqlParameter[] selectedParameters)
	{
		SQM.DpIncrementOne(SQMDP.DATAID_BCSLOGSRPSQUERYCOUNT);
		SPUsageApplicationProxy sPUsageApplicationProxy = SPUsageApplicationProxy.Default;
		if (sPUsageApplicationProxy != null)
		{
			SqlSession sqlSession = sPUsageApplicationProxy.UsageApplication.UsageDatabase.SqlSession;
			if (beginDateTimeUtc > endDateTimeUtc || nRows == 0)
			{
				return new List<SPTenantLogUsageEntry>();
			}
			if (nRows > 5000)
			{
				nRows = 5000u;
			}
			List<SPTenantLogUsageEntry> tenantLogEntries = new List<SPTenantLogUsageEntry>((int)nRows);
			SqlCommand cmd = new SqlCommand();
			try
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
						using SqlDataReader sqlDataReader = sqlSession.ExecuteReader(cmd);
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
								SPTenantLogUsageEntry item = new SPTenantLogUsageEntry
								{
									TimestampUtc = sqlDataReader.GetDateTime(ordinal),
									SiteSubscriptionId = sqlDataReader.GetGuid(ordinal2),
									CorrelationId = sqlDataReader.GetGuid(ordinal3),
									User = (sqlDataReader.IsDBNull(ordinal4) ? string.Empty : sqlDataReader.GetString(ordinal4)),
									Message = (sqlDataReader.IsDBNull(ordinal5) ? string.Empty : sqlDataReader.GetString(ordinal5)),
									CategoryId = sqlDataReader.GetInt32(ordinal6),
									Source = sqlDataReader.GetInt32(ordinal7)
								};
								tenantLogEntries.Add(item);
							}
						}
					});
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1585624u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Reading TenantLog entries for SitesubscriptionId {0} failed with : {1}.", siteSubscriptionId, ex);
					throw;
				}
			}
			finally
			{
				if (cmd != null)
				{
					((IDisposable)cmd).Dispose();
				}
			}
			SQM.AddToAvgDp(SQMDP.DATAID_BCSLOGSRPSROWCOUNT, (uint)tenantLogEntries.Count);
			return tenantLogEntries;
		}
		ULS.SendTraceTag(1585623u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Getting SqlSession for Tenant Log Provider failed because SPUsageApplicationProxy object was null.");
		throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "SPUsageApplicationProxyNotFoundExceptionMessage"));
	}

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

	private static bool ImpersonatingRemoteUser()
	{
		WindowsIdentity current = WindowsIdentity.GetCurrent(ifImpersonating: true);
		return current != null && !SPSecurity.ImpersonatingSelf;
	}
}
