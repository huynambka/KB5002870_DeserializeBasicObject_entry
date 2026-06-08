using Microsoft.SharePoint.Administration;

internal static class SharepointPersistedObjectUtilities
{
	internal static void DeleteExistingObject(this SPPersistedObject sharepointObject)
	{
		sharepointObject.Delete();
		sharepointObject.Unprovision();
		sharepointObject.Uncache();
	}
}
