using System.Runtime.InteropServices;
using Microsoft.Office.Server.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Upgrade;

[ActionBaseType(typeof(StateDatabaseAction))]
[BackwardsCompatibleSchemaVersion("15.0.0.0")]
[Guid("2DC7EAFF-BB55-432a-9F09-75E0EF03F7D2")]
[TargetSchemaVersion("16.0.1.1")]
[TargetUpgradableObject(typeof(StateDatabase))]
internal sealed class StateDatabaseSequence : SPDatabaseSequence
{
	internal const string SupportUnknownSchemaChange = "15.0.1.0";

	internal const string SupportV2VUpgradeFromSP2016 = "16.0.1.1";

	public override bool PlaceHolderSequence => true;

	protected override string DatabaseConnectionString => ((SPDatabase)UpgradingStateDatabase).DatabaseConnectionString;

	internal StateDatabase UpgradingStateDatabase => (StateDatabase)((SPSequence)this).UpgradableObject;
}
