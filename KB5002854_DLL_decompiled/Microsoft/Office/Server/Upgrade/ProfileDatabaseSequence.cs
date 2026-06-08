using System.Runtime.InteropServices;

namespace Microsoft.Office.Server.Upgrade;

[Guid("7BF55A1B-46F9-4F64-AA47-D5634B3D7EB0")]
internal class ProfileDatabaseSequence : Microsoft.Office.Server.Upgrade.BaseDatabaseSequence
{
	internal const string TargetSchemaVersionString = "16.0.29.1";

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

	public override void Upgrade()
	{
	}

	internal void RevokeRolesPermissionsForProfileDatabase()
	{
	}

	public override void PostUpgrade()
	{
	}
}
