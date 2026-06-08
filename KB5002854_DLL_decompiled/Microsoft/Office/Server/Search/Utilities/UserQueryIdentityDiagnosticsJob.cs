using System;
using System.Security.Principal;
using System.Threading;
using Microsoft.IdentityModel.Claims;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.IdentityModel;

namespace Microsoft.Office.Server.Search.Utilities;

public class UserQueryIdentityDiagnosticsJob : SPJobDefinition
{
	[Persisted]
	protected string logId;

	[Persisted]
	protected string userName;

	[Persisted]
	protected string tenantSiteUrl;

	public UserQueryIdentityDiagnosticsJob()
	{
	}

	private UserQueryIdentityDiagnosticsJob(string name, SPSite tenantSite, string logId, string userName)
		: base(name, tenantSite.WebApplication, SPServer.Local, (SPJobLockType)2)
	{
		this.logId = logId;
		this.userName = userName;
		tenantSiteUrl = tenantSite.Url;
	}

	public static void Start(string tenantSiteUrl, string logId, string userName)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		SPSite tenantSite = new SPSite(tenantSiteUrl);
		Start(tenantSite, logId, userName);
	}

	public static void Start(SPSite tenantSite, string logId, string userName)
	{
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Expected O, but got Unknown
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Invalid comparison between Unknown and I4
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		SPWebApplication webApplication = tenantSite.WebApplication;
		string authority = new Uri(tenantSite.Url).Authority;
		UserQueryIdentityDiagnosticsJob value = ((SPPersistedObjectCollection<SPJobDefinition>)(object)webApplication.JobDefinitions).GetValue<UserQueryIdentityDiagnosticsJob>(authority);
		if ((SPPersistedObject)(object)value != (SPPersistedObject)null)
		{
			try
			{
				((SPPersistedObject)value).Delete();
			}
			catch (ArgumentException ex)
			{
				ULS.SendExceptionTag(17360899u, ULSCat.msoulscat_SEARCH_Admin, ex, "Ignoring failure to delete prior user query identity diagnostics job for tenant '{0}' and user '{1}'", authority, userName);
			}
		}
		ULS.SendTraceTag(17360900u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Create user query identity diagnostics timer job for tenant portal URL {0} and user {1}", tenantSite.Url, userName);
		UserQueryIdentityDiagnosticsJob userQueryIdentityDiagnosticsJob = new UserQueryIdentityDiagnosticsJob(tenantSite.Url, tenantSite, logId, userName);
		((SPJobDefinition)userQueryIdentityDiagnosticsJob).Schedule = (SPSchedule)new SPOneTimeSchedule(DateTime.Now);
		value = userQueryIdentityDiagnosticsJob;
		((SPPersistedObject)value).Update(true);
		((SPJobDefinition)(object)value).WaitForSharepointJob();
		bool flag = false;
		string arg = "";
		foreach (SPJobHistory historyEntry in ((SPJobDefinition)value).HistoryEntries)
		{
			if ((int)historyEntry.Status == 3)
			{
				flag = true;
				arg = historyEntry.ErrorMessage;
				ULS.SendTraceTag(17360901u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Job '{0}' failed while running on server {1}. Error: {2}", ((SPPersistedObject)value).Name, historyEntry.ServerName, historyEntry.ErrorMessage);
			}
		}
		if (flag)
		{
			throw new SPException($"User query identity diagnostics job for tenant {authority} and user {userName} failed: {arg}");
		}
	}

	public override void Execute(Guid targetInstanceId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		SPSite val = new SPSite(tenantSiteUrl);
		SPUser val2 = val.RootWeb.EnsureUser(userName);
		ULS.SendTraceTag(17879061u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "{0} User token: <name>{1}</name>", logId, BitConverter.ToString(val2.UserToken.BinaryToken));
		SPIdentityContext val3 = SPIdentityContext.Create(val2.UserToken);
		ULS.SendTraceTag(17879062u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "{0} Impersonation context: <name>{1}</name>", logId, val3);
		using (val3.Impersonate())
		{
			IPrincipal currentPrincipal = Thread.CurrentPrincipal;
			IClaimsPrincipal val4 = (IClaimsPrincipal)((currentPrincipal is IClaimsPrincipal) ? currentPrincipal : null);
			if (val4 == null)
			{
				return;
			}
			foreach (IClaimsIdentity identity in val4.Identities)
			{
				foreach (Claim claim in identity.Claims)
				{
					ULS.SendTraceTag(17360902u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "{0} <name>ClaimType: {1}, Value: {2}, ValueType: {3}, Subject: {4}, Issuer: {5}, OriginalIssuer: {6}</name>", logId, claim.ClaimType, claim.Value, claim.ValueType, claim.Subject, claim.Issuer, claim.OriginalIssuer);
				}
			}
		}
	}
}
