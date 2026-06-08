namespace Microsoft.SharePoint.Activities;

internal class RevisionSetActivityProcessor : SPActivityProcessorBase
{
	internal override object GetOutputProperty(SPActivityObject activityObj, string key)
	{
		return null;
	}

	internal override void SetActivityClientProps(SPActivityObject activityObj, SPActivityClient activityClient)
	{
	}

	internal override bool SkipNotification(SPActivityObject activityObj)
	{
		return false;
	}

	internal override void Validate(SPActivityObject activityObj)
	{
	}
}
