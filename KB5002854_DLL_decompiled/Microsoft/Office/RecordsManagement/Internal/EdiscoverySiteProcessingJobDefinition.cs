using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.RecordsManagement.Internal;

[Guid("b86982c2-bb14-43b6-9102-14342ff5d889")]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public abstract class EdiscoverySiteProcessingJobDefinition : SPContentDatabaseJobDefinition
{
	public EdiscoverySiteProcessingJobDefinition()
	{
	}

	public EdiscoverySiteProcessingJobDefinition(string jobName, SPWebApplication webApp)
		: base(jobName, webApp)
	{
	}

	public override void Execute(SPContentDatabase contentDatabase, SPJobState jobState)
	{
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Expected O, but got Unknown
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Expected O, but got Unknown
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Expected O, but got Unknown
		ULS.SendTraceTag(19206346u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Timer job started:" + ((SPPersistedObject)this).DisplayName);
		if (!SPContentDatabaseJobDefinition.CanProcessContentDatabase(contentDatabase))
		{
			ULS.SendTraceTag(19206347u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "SPContentDatabase [Id={0}, Name={1}, Status={2}, IsReadonly={3}] cannot be processed. Skip.", ((SPPersistedObject)contentDatabase).Id, ((SPPersistedObject)contentDatabase).Name, ((SPPersistedObject)contentDatabase).Status, ((SPDatabase)contentDatabase).IsReadOnly);
			return;
		}
		SPMonitoredScope val = new SPMonitoredScope("Fixing up UCC Hold.");
		try
		{
			FixUpUCCHolds(contentDatabase);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		SPMonitoredScope val2 = new SPMonitoredScope("Upload Policy Data to Cosmos.");
		try
		{
			UploadPolicyDataToCosmos(contentDatabase);
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
		SPMonitoredScope val3 = new SPMonitoredScope("Hold Snapshot job.");
		try
		{
			IEnumerable<SPSiteInfo> sites = ListEdiscoveryCenterSitesInDatabase(contentDatabase);
			ProcessSites(sites, contentDatabase, jobState);
		}
		finally
		{
			((IDisposable)val3)?.Dispose();
		}
	}

	protected virtual void FixUpUCCHolds(SPContentDatabase contentDatabase)
	{
	}

	protected virtual void UploadPolicyDataToCosmos(SPContentDatabase contentDatabase)
	{
	}

	protected virtual void ProcessSites(IEnumerable<SPSiteInfo> sites, SPContentDatabase contentDatabase, SPJobState jobState)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Expected O, but got Unknown
		string text = string.Format(CultureInfo.InvariantCulture, "{0} [ID={1}, Name={2}, Status={3}]", ((object)contentDatabase).GetType().Name, ((SPPersistedObject)contentDatabase).Id, ((SPPersistedObject)contentDatabase).Name, ((SPPersistedObject)contentDatabase).Status);
		foreach (SPSiteInfo site in sites)
		{
			Guid siteId = site.SiteId;
			_ = site.SiteSubscriptionId;
			string text2 = string.Format(CultureInfo.InvariantCulture, "eDiscovery center SPSite [{0}] from {1}", new object[2] { siteId, text });
			try
			{
				SPSite val = new SPSite(siteId, SPUserToken.SystemAccount);
				try
				{
					if (ShouldProcessSite(val))
					{
						ProcessSite(val, jobState);
					}
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			catch (FileNotFoundException ex)
			{
				ULS.SendTraceTag(19206348u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Failed to process {0} with file not found exception. Exception: {1}", text2, ex);
			}
			catch (UnauthorizedAccessException ex2)
			{
				ULS.SendTraceTag(19206349u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Failed to process {0} with unauthorized access exception. Exception: {1}", text2, ex2);
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(19206350u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Failed to process {0}. Exception: {1}", text2, ex3);
			}
		}
	}

	protected virtual bool ShouldProcessSite(SPSite site)
	{
		return true;
	}

	protected virtual void ProcessSite(SPSite site, SPJobState jobState)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		foreach (SPWeb item in (SPBaseCollection)site.AllWebs)
		{
			SPWeb val = item;
			SPWeb val2 = val;
			try
			{
				if (ShouldProcessWeb(val))
				{
					ProcessWeb(val, jobState);
				}
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
	}

	protected virtual bool ShouldProcessWeb(SPWeb web)
	{
		return true;
	}

	protected virtual void ProcessWeb(SPWeb web, SPJobState jobState)
	{
	}

	protected IEnumerable<SPSiteInfo> ListEdiscoveryCenterSitesInDatabase(SPContentDatabase contentDatabase)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected O, but got Unknown
		try
		{
			ULS.SendTraceTag(19206352u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "ListEdiscoveryCenterSitesInDatabase: Querying database: {0} [ID={1}, Name={2}] to list sites...", ((object)contentDatabase).GetType().Name, ((SPPersistedObject)contentDatabase).Id, ((SPPersistedObject)contentDatabase).Name);
			SPSiteQuery val = new SPSiteQuery(contentDatabase);
			val.TemplateId = 3300;
			return (IEnumerable<SPSiteInfo>)val.Execute();
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(19206353u, ULSCat.msoulscat_DLC_Policy, ex, "ListEdiscoveryCenterSitesInDatabase: Failed to query {0} [ID={1}, Name={2}] to list eDiscovery center sites.", ((object)contentDatabase).GetType().Name, ((SPPersistedObject)contentDatabase).Id, ((SPPersistedObject)contentDatabase).Name);
		}
		return Enumerable.Empty<SPSiteInfo>();
	}
}
