using System.Management.Automation;
using System.Security.Permissions;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Administration.ContentProcessing;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("New", "SPEnterpriseSearchContentEnrichmentConfiguration")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
internal sealed class NewContentEnrichmentConfiguration : SPNewCmdletBase<ContentEnrichmentConfiguration>
{
	protected override ContentEnrichmentConfiguration CreateDataObject()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		if (!SearchAdminUtils.IsMOSSEnterpriseSKU() && !SearchAdminUtils.IsSharePointServerFISEnterpriseSKU())
		{
			throw new LicensingException(StringResourceManager.GetString((LocStringId)6825));
		}
		return new ContentEnrichmentConfiguration();
	}
}
