using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Upgrade;

internal abstract class UserProfileFarmAction : SPAction
{
	protected SPFarm Farm
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public override void Rollback()
	{
	}

	public override void Commit()
	{
	}
}
