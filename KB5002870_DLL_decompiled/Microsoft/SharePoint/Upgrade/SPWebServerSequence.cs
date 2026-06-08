using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[ActionBaseType(typeof(SPWebServerAction))]
[Guid("C7C0F242-93D6-44f3-AFF7-F00D8286FA3B")]
[TargetSchemaVersion("15.0.5.0")]
[TargetUpgradableObject(typeof(SPWebServiceInstance))]
internal sealed class SPWebServerSequence : SPPersistedObjectWssSequence
{
	internal SPWebServiceInstance WssServiceInstance => (SPWebServiceInstance)base.UpgradableObject;

	public override bool IsApplicable
	{
		get
		{
			if (WssServiceInstance.Instance.Length == 0)
			{
				return true;
			}
			return false;
		}
	}
}
