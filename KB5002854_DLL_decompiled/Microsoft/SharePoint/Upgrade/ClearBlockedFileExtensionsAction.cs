using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.13.0")]
internal class ClearBlockedFileExtensionsAction : SPWebApplicationAction
{
	public override string Description => "Clears the blocked file extensions list.";

	public override void Upgrade()
	{
		if (!SPGlobal.IsSPO)
		{
			return;
		}
		SPWebApplication wssWebApplication = base.WssWebApplication;
		string[] array = new string[6] { "ashx", "asmx", "json", "soap", "svc", "xamlx" };
		ICollection<string> blockedFileExtensions = wssWebApplication.BlockedFileExtensions;
		ICollection<string> blockedAspNetExtensions = wssWebApplication.BlockedAspNetExtensions;
		string[] array2 = array;
		foreach (string item in array2)
		{
			if (!blockedAspNetExtensions.Contains(item))
			{
				blockedAspNetExtensions.Add(item);
			}
			if (blockedFileExtensions.Contains(item))
			{
				blockedFileExtensions.Remove(item);
			}
		}
	}
}
