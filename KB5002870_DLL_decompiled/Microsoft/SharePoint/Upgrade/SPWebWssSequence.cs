using System;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Upgrade;

[ActionBaseType(typeof(SPWebWssAction))]
[Guid("84525563-11A4-4962-BB36-EF464ADAF96C")]
[Phase(0)]
[TargetSchemaVersion("16.0.1.0")]
[TargetUpgradableObject(typeof(SPWeb))]
internal sealed class SPWebWssSequence : SPWebSequence
{
	public override Version SwitchoverVersionFromSiteSequence15 => new Version("15.0.24.0");

	public override Version SwitchoverVersionFromSiteSequence14 => new Version("4.0.25.0");

	public override bool NeedsUpgrade => base.NeedsUpgrade;

	public override void PreUpgrade()
	{
		base.PreUpgrade();
	}

	public override void Upgrade()
	{
		base.Upgrade();
	}

	public override void PostUpgrade()
	{
		base.PostUpgrade();
	}
}
