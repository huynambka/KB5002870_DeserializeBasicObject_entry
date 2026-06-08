namespace Microsoft.SharePoint.Activities;

internal interface IActivityAccessor
{
	ActivityCreationAttributes AddActivityReturnAttributes(ActivityForStore activityForStore);
}
