using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Administration;

[Guid("B888B77F-BF12-4039-9BF9-2B2738357F5F")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal class ProfileSynchronizationService : SPWindowsService
{
	public override string DisplayName
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public override bool Hidden
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public override string TypeName
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public ProfileSynchronizationService()
	{
	}

	public ProfileSynchronizationService(string name, SPFarm farm)
	{
	}

	public override void UpdateCredentials(string formerUsername)
	{
	}

	protected override void OnPasswordChange(EventType eventType)
	{
	}

	internal static void OnCredentialsChange(string formerUsername)
	{
	}
}
