using System.Security.Permissions;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPFileRightsManagementSettings
{
	public bool AllowPrint { get; set; }

	public bool AllowScript { get; set; }

	public bool AllowWriteCopy { get; set; }

	public int DocumentAccessExpireDays { get; set; }

	public int LicenseCacheExpireDays { get; set; }

	public string GroupName { get; set; }

	internal IrmProtectionParams ConvertToUnmanaged()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		return new IrmProtectionParams
		{
			AllowPrint = (short)(AllowPrint ? 1 : 0),
			AllowVba = (short)(AllowScript ? 1 : 0),
			AllowWriteCopy = (short)(AllowWriteCopy ? 1 : 0),
			SecondaryUserOrGroup = GroupName,
			OfflineDays = DocumentAccessExpireDays,
			LicenseCacheExpireDays = LicenseCacheExpireDays
		};
	}
}
