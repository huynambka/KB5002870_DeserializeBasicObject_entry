using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Administration;

[Guid("EDA16523-B9FD-46d5-8E51-12CDC7F41B16")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal class ProfileSynchronizationServiceInstance : SPWindowsServiceInstance
{
	internal static readonly string SettingsPage;

	public override string Description
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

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

	public bool IsProvisioned
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public override SPActionLink ProvisionLink
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	protected override bool ProvisionUpdateStatus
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

	public override SPActionLink UnprovisionLink
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public Guid UserProfileApplicationGuid
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public ProfileSynchronizationServiceInstance()
	{
	}

	public ProfileSynchronizationServiceInstance(string name, SPServer server, Microsoft.Office.Server.Administration.ProfileSynchronizationService service)
	{
	}

	public override void Provision()
	{
	}

	public override void Unprovision()
	{
	}

	internal static void EnableFIMService()
	{
	}

	internal static void DisableFIMService()
	{
	}

	internal void WaitUntilStarted()
	{
	}
}
