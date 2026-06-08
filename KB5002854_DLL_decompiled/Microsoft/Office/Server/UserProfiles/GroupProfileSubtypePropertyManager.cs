using System;
using Microsoft.Office.Server.Administration;

namespace Microsoft.Office.Server.UserProfiles;

internal class GroupProfileSubtypePropertyManager : ProfileSubtypePropertyManager
{
	internal GroupProfileSubtypePropertyManager(Microsoft.Office.Server.Administration.UserProfileApplicationProxy userProfileApplicationProxy, Guid partitionID, ProfileTypePropertyManager profileTypePropertyManager, int subTypeId)
	{
	}

	protected override void LoadProperties()
	{
	}
}
