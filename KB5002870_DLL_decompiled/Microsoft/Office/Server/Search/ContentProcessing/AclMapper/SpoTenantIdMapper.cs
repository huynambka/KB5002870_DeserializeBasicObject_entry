using System;
using Microsoft.Ceres.CoreServices.Services.Node;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.ContentProcessing.Util;

namespace Microsoft.Office.Server.Search.ContentProcessing.AclMapper;

internal class SpoTenantIdMapper : ITenantIdMapper
{
	private INodeLocal nodeLocal;

	public SpoTenantIdMapper(INodeLocal nodeLocal)
	{
		this.nodeLocal = nodeLocal;
	}

	public string GetActiveDirectoryOrgUnit(Guid tenantId)
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		string text = string.Empty;
		try
		{
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)200))
			{
				ULS.SendTraceTag(6853397u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)200, "TenantIDToADOUConverter: Asking for tenant {0}.", new object[1] { tenantId });
			}
			SearchServiceApplication searchServiceApplication = SsaUtil.GetSearchServiceApplication(nodeLocal);
			PushTenantInformation pushTenantInfo = searchServiceApplication.GetPushTenantInfo(tenantId);
			if (pushTenantInfo == null)
			{
				throw new EvaluationException($"ACL mapper: no tenant information available for tenant {tenantId}");
			}
			text = pushTenantInfo.AdOU;
			if (string.IsNullOrEmpty(text))
			{
				throw new EvaluationException($"ACL mapper: AD directory context for tenant {tenantId} is not set");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6853398u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)10, "Unable to extract TenantID<->ADOU conversion. Exception: {0}", new object[1] { ex });
		}
		return text;
	}
}
