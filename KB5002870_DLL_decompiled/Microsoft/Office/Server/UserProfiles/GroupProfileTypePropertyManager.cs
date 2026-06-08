using System;
using Microsoft.Office.Server.Administration;

namespace Microsoft.Office.Server.UserProfiles;

internal class GroupProfileTypePropertyManager : ProfileTypePropertyManager
{
	internal GroupProfileTypePropertyManager(Microsoft.Office.Server.Administration.UserProfileApplicationProxy userProfileApplicationProxy, Guid partitionId, CorePropertyManager manager)
	{
	}

	protected override void LoadProperties()
	{
	}
}
