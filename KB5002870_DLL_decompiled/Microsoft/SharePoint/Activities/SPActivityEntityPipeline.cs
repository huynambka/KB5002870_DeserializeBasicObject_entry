namespace Microsoft.SharePoint.Activities;

internal class SPActivityEntityPipeline : ActionFacet
{
	public string ActivityDateTimeFromDevice { get; set; }

	internal SPActivityEntityPipeline(ISPActivity activity, ActivityResource resource)
	{
		SPActivityEntity.SetAction(this, activity, resource);
		if (activity.ObservedTime.HasValue)
		{
			ActivityDateTimeFromDevice = activity.ObservedTime.Value.ToString("o");
		}
	}
}
