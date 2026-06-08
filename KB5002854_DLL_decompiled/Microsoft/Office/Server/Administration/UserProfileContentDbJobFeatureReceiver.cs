using System;
using System.Security.Permissions;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public abstract class UserProfileContentDbJobFeatureReceiver : SPFeatureReceiver
{
	internal abstract string JobName { get; }

	internal abstract Type JobType { get; }

	internal abstract Microsoft.Office.Server.Administration.UserProfileContentDbJobDefinition CreateJobInstance(string name, SPWebApplication webApp);

	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
	}
}
