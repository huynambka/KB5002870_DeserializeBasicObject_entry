using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;
using Microsoft.Office.CompliancePolicy.PolicySync;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.CompliancePolicy.SharePoint.Internal;

[Guid("88B23A10-AEA7-45E0-9777-C82FC067D43E")]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
internal sealed class TenantInfoProvider : ITenantInfoProvider, IDisposable
{
	private string policyCenterSiteUrl;

	private string tenantInfoKeyName;

	private static Dictionary<Workload, string> workloadMapping = new Dictionary<Workload, string>
	{
		{
			Workload.SharePoint,
			"UnifiedPolicySyncTenantInfo"
		},
		{
			Workload.SharePointOnPremises,
			"UnifiedPolicySyncTenantInfo"
		},
		{
			Workload.OneDriveForBusiness,
			"UnifiedPolicySyncTenantInfoOfOD4B"
		},
		{
			Workload.ModernGroup,
			"UnifiedPolicySyncTenantInfoOfGroups"
		}
	};

	public TenantInfoProvider(string policyCenterSiteUrl, Workload workload)
	{
		if (string.IsNullOrEmpty(policyCenterSiteUrl))
		{
			throw new ArgumentNullException("policyCenterSiteUrl");
		}
		if (!workloadMapping.ContainsKey(workload))
		{
			throw new ArgumentException("Workload " + workload.ToString() + " is not supported!");
		}
		this.policyCenterSiteUrl = policyCenterSiteUrl;
		tenantInfoKeyName = workloadMapping[workload];
	}

	public void Save(TenantInfo tenantInfo)
	{
		//IL_0152: Expected O, but got Unknown
		//IL_0199: Expected O, but got Unknown
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		if (tenantInfo == null)
		{
			throw new ArgumentNullException("tenantInfo");
		}
		try
		{
			SPSite val = new SPSite(policyCenterSiteUrl, SPUserToken.SystemAccount);
			try
			{
				SPWeb rootWeb = val.RootWeb;
				if (tenantInfo != null)
				{
					tenantInfo.LastWorkloadCorrelationId = ULS.CorrelationGetVisibleID().ToString() + ";" + Environment.MachineName;
				}
				string text = SPComplianceUtility.ObjectToString(tenantInfo);
				ULS.SendTraceTag(19244817u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Write Tenant Info of size {0} bytes for tenant {1}.", text.Length, tenantInfo.TenantId);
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
			ULS.SendTraceTag(4822547u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "UnifiedPolicySyncError: TenantInfo save SiteNotFound Exception {1}: {2}", ex.Message, ex.StackTrace);
			throw new SyncAgentTransientException(ex.Message, ex, isPerObjectException: true);
		}
		catch (DirectoryNotFoundException ex2)
		{
			ULS.SendTraceTag(19244818u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "UnifiedPolicySyncError: TenantInfo save SiteNotFound Exception {1}: {2}", ex2.Message, ex2.StackTrace);
			throw new SyncAgentTransientException(ex2.Message, ex2, isPerObjectException: true);
		}
		catch (SPUpdatedConcurrencyException ex3)
		{
			SPUpdatedConcurrencyException ex4 = ex3;
			ULS.SendTraceTag(19244819u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "UnifiedPolicySyncError: TenantInfo save Concurrency Exception {1}: {2}", ((Exception)(object)ex4).Message, ((Exception)(object)ex4).StackTrace);
			throw new SyncAgentTransientException(((Exception)(object)ex4).Message, (Exception)(object)ex4);
		}
		catch (SPException ex5)
		{
			SPException ex6 = ex5;
			ULS.SendTraceTag(4788959u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "UnifiedPolicySyncError: TenantInfo save Exception {1}: {2}", ((Exception)(object)ex6).Message, ((Exception)(object)ex6).StackTrace);
			throw new SyncAgentTransientException(((Exception)(object)ex6).Message, (Exception)(object)ex6);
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
			SPSite val = new SPSite(policyCenterSiteUrl, SPUserToken.SystemAccount);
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
			ULS.SendTraceTag(4822548u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "UnifiedPolicySyncError: TenantInfo save SiteNotFound Exception {1}: {2}", ex.Message, ex.StackTrace);
			throw new SyncAgentTransientException(ex.Message, ex, isPerObjectException: true);
		}
		catch (SPException ex2)
		{
			SPException ex3 = ex2;
			ULS.SendTraceTag(4788960u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "UnifiedPolicySyncError: TenantInfo load Exception {1}: {2}", ((Exception)(object)ex3).Message, ((Exception)(object)ex3).StackTrace);
			throw new SyncAgentTransientException(((Exception)(object)ex3).Message, (Exception)(object)ex3);
		}
	}

	public void Dispose()
	{
	}
}
