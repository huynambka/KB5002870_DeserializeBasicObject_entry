using System.Runtime.InteropServices;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Upgrade;

[ActionBaseType(typeof(SessionStateSharedResourceProvider12Action))]
[Guid("34A12521-4A23-4fe3-BFD6-F09A70E4D86E")]
[TargetSchemaVersion("14.0.1.0")]
[TargetUpgradableObject(typeof(SharedResourceProvider12))]
internal sealed class SessionStateSharedResourceProvider12Sequence : SPPersistedObjectSequence
{
}
