using System.Runtime.InteropServices;
using Microsoft.Office.Server.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Upgrade;

[ActionBaseType(typeof(SessionStateServiceAction))]
[Guid("3A2F1081-02CC-4fcc-8989-6D00716BC3B2")]
[TargetSchemaVersion("14.0.1.0")]
[TargetUpgradableObject(typeof(SessionStateService))]
internal sealed class SessionStateServiceSequence : SPPersistedObjectSequence
{
}
