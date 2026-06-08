using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.Server.Upgrade;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Administration;

[Guid("5BCA63C6-76A3-491a-9360-AA2FC17079D5")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal sealed class UserProfileService : SPIisWebService, IServiceAdministration
{
	internal const string SerializedAclFromUpgrade = "SerializedAclFromUpgrade";

	internal Microsoft.Office.Server.Administration.UserProfileApplicationCollection Applications
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public override string Description
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal static bool IsEnabled => false;

	internal static Microsoft.Office.Server.Administration.UserProfileService Service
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

	public UserProfileService()
	{
	}

	public UserProfileService(string name, SPFarm farm)
	{
	}

	public override void Update()
	{
	}

	public Type[] GetApplicationTypes()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public SPPersistedTypeDescription GetApplicationTypeDescription(Type serviceApplicationType)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public SPServiceApplication CreateApplication(string name, Type serviceApplicationType, SPServiceProvisioningContext provisioningContext)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public SPServiceApplicationProxy CreateProxy(string name, SPServiceApplication serviceApplication, SPServiceProvisioningContext provisioningContext)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public override SPAdministrationLink GetCreateApplicationLink(Type serviceApplicationType)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public SPServiceApplication ExtractSharedApplication(SharedResourceProvider12 sharedResourceProvider12, Type serviceApplicationType)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
