using System;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.CMIS.Data;
using Microsoft.SharePoint.CMIS.Data.Exception;

namespace Microsoft.SharePoint.CMIS.Core;

public sealed class CoreQueryService4GetContentChanges : CoreServiceBase
{
	public static cmisObjectListType GetContentChanges(SPWeb web, SPList list, ref string changeLogToken, bool? includeProperties, string filter, bool? includePolicyIds, bool? includeACL, int? maxItems, cmisExtensionType extension)
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Expected O, but got Unknown
		CoreServiceHelper.CheckRequiredParameter<SPList>("repositoryId", list);
		CoreServiceHelper.CheckIncludePolicyIds(includePolicyIds);
		int integer = CoreServiceBase.GetInteger(maxItems, CMISParameterInteger.MaxItems);
		SPChangeToken valid = null;
		SPChangeToken fake = null;
		if (!string.IsNullOrEmpty(changeLogToken))
		{
			try
			{
				CoreServiceHelper.ConvertCMISChangeTokenToSP(list, changeLogToken, out valid, out fake);
			}
			catch (FormatException ex)
			{
				ULS.SendTraceTag(373275u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreQueryService4GetContentChanges::GetContentChanges - Invalid changeLogToken='{0}'; caught excepton:'{1}'.", changeLogToken, ex.ToString());
				throw new InvalidArgumentException("changeLogToken", ex.Message);
			}
		}
		SPChangeQuery val = new SPChangeQuery(false, true);
		val.Item = true;
		val.FetchLimit = 1000L;
		val.ChangeTokenStart = fake;
		SPChangeCollection changes = list.GetChanges(val);
		return CoreServiceHelper.WrapChangesIntoCmisObjectListType(changes, filter, valid, integer, ref changeLogToken);
	}
}
