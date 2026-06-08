using System;
using System.Security.Permissions;
using System.ServiceModel.Activation;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.SoapServer;

namespace Microsoft.SharePoint.BusinessData.Infrastructure;

[AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Allowed)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[StreamServiceConfiguration]
[WCFDynamicAuthSchemeBehavior]
public class ResolverPickerService : IResolverPickerService
{
	private static void AdjustCurrentContextUri()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		Uri contextUri = SPAlternateUrl.ContextUri;
		SPSite val = new SPSite(contextUri.ToString());
		try
		{
			SPAlternateUrl.SetContextUri(new Uri(val.Url));
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public uint GetEntityInstances(string siteId, string systemInstanceName, string entityNamespace, string entityName, string finderName, string displayFieldName, string searchString, bool usedForPicking, uint maxResults, uint refreshInterval, out string[] columnNames, out string[] localizedColumnNames, out bool[] showInPicker, out string[] values, out bool hasEntityMetadata, out string message, out bool success)
	{
		//IL_0051: Expected O, but got Unknown
		uint result = 0u;
		columnNames = null;
		localizedColumnNames = null;
		showInPicker = null;
		values = null;
		hasEntityMetadata = false;
		message = null;
		success = false;
		try
		{
			AdjustCurrentContextUri();
			result = ResolverPickerBDCAccessor.GetEntityInstances((PickerTargetMode)3, BdcClientUtil.MetadataCatalog, siteId, systemInstanceName, entityNamespace, entityName, finderName, displayFieldName, searchString, usedForPicking, maxResults, refreshInterval, out columnNames, out localizedColumnNames, out showInPicker, out values, out hasEntityMetadata, out message, out success);
		}
		catch (RuntimeException ex)
		{
			RuntimeException ex2 = ex;
			ULS.SendTraceTag(1681157688u, (ULSCatBase)(object)ULSCat.msoulscat_SPS_BusinessData, (ULSTraceLevel)50, "Exception occured in ResolverPicker GetEntityInstances: {0}", new object[1] { ((object)ex2).ToString() });
			message = BdcClientUtil.ConstructErrorMessage((Exception)(object)ex2, systemInstanceName, entityName, false);
		}
		return result;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public string[] DecodeEntityInstanceId(string siteId, string bstrEntityInstanceId, bool fFormatAsXml, out string message, out bool success)
	{
		string.IsNullOrEmpty(bstrEntityInstanceId);
		AdjustCurrentContextUri();
		return ResolverPickerBDCAccessor.DecodeEntityInstanceId((PickerTargetMode)3, BdcClientUtil.MetadataCatalog, siteId, bstrEntityInstanceId, fFormatAsXml, out message, out success);
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public bool ReadEntityInstance(string siteId, string entityInstanceReference, string displayFieldName, bool fFormatAsXml, out string[] ids, out string displayName, out string message, out bool success)
	{
		string.IsNullOrEmpty(siteId);
		string.IsNullOrEmpty(entityInstanceReference);
		AdjustCurrentContextUri();
		return ResolverPickerBDCAccessor.ReadEntityInstance((PickerTargetMode)3, BdcClientUtil.MetadataCatalog, siteId, entityInstanceReference, displayFieldName, fFormatAsXml, out ids, out displayName, out message, out success);
	}
}
