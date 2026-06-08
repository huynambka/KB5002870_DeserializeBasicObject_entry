using Microsoft.Office.Server.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Upgrade;

internal abstract class UserProfileApplicationAction : SPAction
{
	protected Microsoft.Office.Server.Administration.UserProfileApplication UserProfileApplication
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
