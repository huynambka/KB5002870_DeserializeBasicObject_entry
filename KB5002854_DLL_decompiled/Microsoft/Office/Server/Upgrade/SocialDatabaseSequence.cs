using System.Runtime.InteropServices;

namespace Microsoft.Office.Server.Upgrade;

[Guid("75F23255-50C2-41cd-93BF-D3B3A81E1FB6")]
internal class SocialDatabaseSequence : Microsoft.Office.Server.Upgrade.BaseDatabaseSequence
{
	protected override string DatabaseConnectionString
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public override void PreUpgrade()
	{
	}

	internal void RevokeRolesPermissionsForSocialDatabase()
	{
	}

	public override void Upgrade()
	{
	}

	public override void PostUpgrade()
	{
	}
}
