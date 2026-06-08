using System.Security.Permissions;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Security;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class ProfileStoreClaimProviderFeatureReceiver : SPClaimProviderFeatureReceiver
{
	public override string ClaimProviderAssembly
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public override string ClaimProviderDescription
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public override string ClaimProviderDisplayName
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public override string ClaimProviderType
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
	}
}
