using System;
using System.Security.Permissions;
using Microsoft.Office.Server.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class WSSProfilePerDbSyncJobFeatureReceiver : UserProfileContentDbJobFeatureReceiver
{
	internal override string JobName
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal override Type JobType
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal override Microsoft.Office.Server.Administration.UserProfileContentDbJobDefinition CreateJobInstance(string name, SPWebApplication webApp)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
