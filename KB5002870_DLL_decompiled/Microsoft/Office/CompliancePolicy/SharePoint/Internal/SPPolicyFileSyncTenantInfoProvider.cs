using System;
using System.Collections.Specialized;
using System.IO;
using Microsoft.Office.CompliancePolicy.PolicySync;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.CompliancePolicy.SharePoint.Internal;

internal sealed class SPPolicyFileSyncTenantInfoProvider : ITenantInfoProvider, IDisposable
{
	private string tenantInfoKeyName;

	public string PolicyCenterSiteUrl { get; private set; }

	public SPPolicyFileSyncTenantInfoProvider(string policyCenterSiteUrl)
	{
		if (string.IsNullOrEmpty(policyCenterSiteUrl))
		{
			throw new ArgumentNullException("policyCenterSiteUrl");
		}
		PolicyCenterSiteUrl = policyCenterSiteUrl;
		tenantInfoKeyName = "UnifiedPolicyFileSyncTenantInfo";
	}

	public void Save(TenantInfo tenantInfo)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		//IL_00ed: Expected O, but got Unknown
		//IL_0134: Expected O, but got Unknown
		try
		{
			SPSite val = new SPSite(PolicyCenterSiteUrl, SPUserToken.SystemAccount);
			try
			{
				SPWeb rootWeb = val.RootWeb;
				if (tenantInfo != null)
				{
					tenantInfo.LastWorkloadCorrelationId = ULS.CorrelationGetVisibleID().ToString() + ";" + Environment.MachineName;
				}
				string text = SPComplianceUtility.ObjectToString(tenantInfo);
				ULS.SendTraceTag(19244804u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Write Tenant Info of size {0} bytes.", text.Length);
				((StringDictionary)(object)rootWeb.Properties)[tenantInfoKeyName] = text;
				rootWeb.Properties.Update();
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (FileNotFoundException ex)
		{
			ULS.SendTraceTag(19244805u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "UnifiedFileSyncError: TenantInfo save SiteNotFound Exception {1}: {2}", ex.Message, ex.StackTrace);
			throw new SyncAgentTransientException(ex.Message, ex, isPerObjectException: true);
		}
		catch (SPUpdatedConcurrencyException ex2)
		{
			SPUpdatedConcurrencyException ex3 = ex2;
			ULS.SendTraceTag(19244806u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "UnifiedFileSyncError: TenantInfo save Concurrency Exception {1}: {2}", ((Exception)(object)ex3).Message, ((Exception)(object)ex3).StackTrace);
			throw new SyncAgentTransientException(((Exception)(object)ex3).Message, (Exception)(object)ex3);
		}
		catch (SPException ex4)
		{
			SPException ex5 = ex4;
			ULS.SendTraceTag(19244807u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "UnifiedFileSyncError: TenantInfo save Exception {1}: {2}", ((Exception)(object)ex5).Message, ((Exception)(object)ex5).StackTrace);
			throw new SyncAgentTransientException(((Exception)(object)ex5).Message, (Exception)(object)ex5);
		}
	}

	public TenantInfo Load()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		//IL_00a2: Expected O, but got Unknown
		try
		{
			TenantInfo result = null;
			SPSite val = new SPSite(PolicyCenterSiteUrl, SPUserToken.SystemAccount);
			try
			{
				SPWeb rootWeb = val.RootWeb;
				if (((StringDictionary)(object)rootWeb.Properties).ContainsKey(tenantInfoKeyName))
				{
					result = (TenantInfo)SPComplianceUtility.StringToObject(((StringDictionary)(object)rootWeb.Properties)[tenantInfoKeyName]);
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			return result;
		}
		catch (FileNotFoundException ex)
		{
			ULS.SendTraceTag(19244808u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "UnifiedFileSyncError: TenantInfo save SiteNotFound Exception {1}: {2}", ex.Message, ex.StackTrace);
			throw new SyncAgentTransientException(ex.Message, ex, isPerObjectException: true);
		}
		catch (SPException ex2)
		{
			SPException ex3 = ex2;
			ULS.SendTraceTag(19244809u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "UnifiedFileSyncError: TenantInfo load Exception {1}: {2}", ((Exception)(object)ex3).Message, ((Exception)(object)ex3).StackTrace);
			throw new SyncAgentTransientException(((Exception)(object)ex3).Message, (Exception)(object)ex3);
		}
	}

	public void Dispose()
	{
	}
}
