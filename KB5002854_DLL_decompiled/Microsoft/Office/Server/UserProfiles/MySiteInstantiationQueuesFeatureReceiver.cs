using System;
using System.Security.Permissions;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class MySiteInstantiationQueuesFeatureReceiver : SPFeatureReceiver
{
	public static Guid FeatureGuid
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

	public static void RegisterInstantiationQueuesTimerJobDefinitions(SPWebApplication webApp)
	{
	}

	internal static void RegisterSecondInteractiveJobDefinitionAndConfigSetting(SPWebApplication webApp)
	{
	}
}
