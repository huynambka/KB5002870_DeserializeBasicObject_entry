using System.Globalization;
using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.InfoPath.Server.Upgrade;

internal abstract class IPFSUpgradeAction : SPAction
{
	protected FormsService Service => (((SPAction)this).SPSequence as ServiceUpgradeSequence).FormsServiceObject;

	public override bool ShouldRun => (int)((SPAction)this).Manager.Mode == 0;

	public sealed override void Upgrade()
	{
		try
		{
			((SPAction)this).Log.Info(string.Format(CultureInfo.InvariantCulture, "Started IPFS ServiceUpgradeAction.Upgrade: {0}", new object[1] { ((SPAction)this).Description }));
			((SPAction)this).Log.Info(string.Format(CultureInfo.InvariantCulture, "FormsService: \"{0}\" ({1})", new object[2]
			{
				((SPPersistedObject)Service).Name,
				((SPPersistedObject)Service).Id.ToString()
			}));
			FormsServiceUpgrade(Service);
		}
		finally
		{
			((SPAction)this).Log.Info("Finished IPFS ServiceUpgradeAction.Upgrade");
		}
	}

	public abstract void FormsServiceUpgrade(FormsService service);

	public override void Commit()
	{
		((SPAction)this).Log.Info("FormsService upgrade is commiting.");
	}

	public override void Rollback()
	{
		((SPAction)this).Log.Info("FormsService upgrade is rolling back.");
	}
}
