using System.Runtime.InteropServices;
using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.InfoPath.Server.Upgrade;

[ActionBaseType(typeof(ServiceUpgradeAction))]
[Guid("a1af037d-b0ef-4eed-82f9-e1755ad021ac")]
[TargetSchemaVersion("14.0.2.0")]
[TargetUpgradableObject(typeof(FormsService))]
internal sealed class ServiceUpgradeSequence : SPPersistedObjectSequence
{
	internal FormsService FormsServiceObject => ((SPSequence)this).UpgradableObject as FormsService;
}
