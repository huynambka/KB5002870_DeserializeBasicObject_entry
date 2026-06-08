using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.Taxonomy.Upgrade;

[ActionBaseType(typeof(TaxonomyFarmAction))]
[Guid("3413B010-C76E-4598-8E4F-CB892FD7648F")]
[Phase(0)]
[TargetSchemaVersion("15.0.0.0")]
[TargetUpgradableObject(typeof(SPFarm))]
internal class TaxonomyFarmSequence : SPPersistedObjectSequence
{
	public override bool PlaceHolderSequence => 0 == ((SPActionSequence)this).Actions.Count;
}
