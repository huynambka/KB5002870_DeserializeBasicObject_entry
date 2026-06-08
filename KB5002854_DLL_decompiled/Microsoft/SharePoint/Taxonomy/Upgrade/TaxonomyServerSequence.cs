using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.Taxonomy.Upgrade;

[ActionBaseType(typeof(TaxonomyServerAction))]
[Guid("3FF0E131-7A93-4B00-869E-449126463589")]
[TargetSchemaVersion("15.0.0.0")]
[TargetUpgradableObject(typeof(SPServer))]
internal sealed class TaxonomyServerSequence : SPPersistedObjectSequence
{
	public override bool PlaceHolderSequence => 0 == ((SPActionSequence)this).Actions.Count;
}
