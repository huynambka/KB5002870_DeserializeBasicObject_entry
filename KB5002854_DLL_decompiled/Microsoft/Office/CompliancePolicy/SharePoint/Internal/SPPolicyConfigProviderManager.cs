using System;
using System.IO;
using System.Security.Permissions;
using Microsoft.Office.CompliancePolicy.ComplianceTask;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;
using Microsoft.Office.CompliancePolicy.SharePoint.Dar;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.CompliancePolicy.SharePoint.Internal;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
internal sealed class SPPolicyConfigProviderManager : PolicyConfigProviderManager<SPPolicyConfigProviderManager>
{
	public override PolicyConfigProvider CreateForSyncEngine(Guid organizationId, string auxiliaryStore, bool enablePolicyApplication = true, ExecutionLog logProvider = null)
	{
		//IL_0097: Expected O, but got Unknown
		if (string.IsNullOrEmpty(auxiliaryStore))
		{
			throw new ArgumentNullException("auxiliaryStore");
		}
		try
		{
			SPPolicyStore sPPolicyStore = new SPPolicyStore(auxiliaryStore, logProvider, PolicyStoreContext.SyncEngine);
			if (enablePolicyApplication)
			{
				sPPolicyStore.PolicyConfigChanged += new Microsoft.Office.CompliancePolicy.ComplianceTask.PolicyConfigChangeEventHandler(new SPDarServiceProvider(sPPolicyStore.PolicyStoreWeb.Site.ContentDatabase, null)).EventHandler;
			}
			return sPPolicyStore;
		}
		catch (FileNotFoundException ex)
		{
			ULS.SendTraceTag(4822540u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "UnifiedPolicySyncError: PolicyConfigProviderManager CreateForSyncEngine SiteNotFound Exception {0}: {1}", ex.Message, ex.StackTrace);
			throw new SyncAgentTransientException(ex.Message, ex, isPerObjectException: true);
		}
		catch (SPException ex2)
		{
			SPException ex3 = ex2;
			ULS.SendTraceTag(4822541u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "UnifiedPolicySyncError: PolicyConfigProviderManager CreateForSyncEngine Exception {0}: {1}", ((Exception)(object)ex3).Message, ((Exception)(object)ex3).StackTrace);
			throw new SyncAgentTransientException(((Exception)(object)ex3).Message, (Exception)(object)ex3);
		}
	}
}
