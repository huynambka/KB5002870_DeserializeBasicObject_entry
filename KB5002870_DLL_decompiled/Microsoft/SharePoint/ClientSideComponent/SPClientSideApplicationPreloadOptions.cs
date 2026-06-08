using System.Runtime.Serialization;

namespace Microsoft.SharePoint.ClientSideComponent;

[DataContract]
public sealed class SPClientSideApplicationPreloadOptions
{
	[DataMember(Name = "shouldPreloadWeb")]
	public bool ShouldPreloadWeb { get; set; }

	[DataMember(Name = "shouldPreloadUser")]
	public bool ShouldPreloadUser { get; set; }

	[DataMember(Name = "shouldPreloadList")]
	public bool ShouldPreloadList { get; set; }

	[DataMember(Name = "shouldPreloadItem")]
	public bool ShouldPreloadItem { get; set; }

	[DataMember(Name = "shouldPreloadQuickLaunch")]
	public bool ShouldPreloadQuickLaunch { get; set; }

	[DataMember(Name = "preloadListItemQueryOption")]
	public string PreloadListItemQueryOption { get; set; }

	[DataMember(Name = "preloadListItemProperties")]
	public string[] PreloadListItemProperties { get; set; }

	[DataMember(Name = "shouldPreloadPerfData")]
	public bool ShouldPreloadPerfData { get; set; }

	internal SPClientSideApplicationPreloadOptions DeepCopy()
	{
		SPClientSideApplicationPreloadOptions sPClientSideApplicationPreloadOptions = new SPClientSideApplicationPreloadOptions();
		sPClientSideApplicationPreloadOptions.ShouldPreloadWeb = ShouldPreloadWeb;
		sPClientSideApplicationPreloadOptions.ShouldPreloadUser = ShouldPreloadUser;
		sPClientSideApplicationPreloadOptions.ShouldPreloadList = ShouldPreloadList;
		sPClientSideApplicationPreloadOptions.ShouldPreloadItem = ShouldPreloadItem;
		sPClientSideApplicationPreloadOptions.ShouldPreloadQuickLaunch = ShouldPreloadQuickLaunch;
		sPClientSideApplicationPreloadOptions.PreloadListItemQueryOption = PreloadListItemQueryOption;
		sPClientSideApplicationPreloadOptions.ShouldPreloadPerfData = ShouldPreloadPerfData;
		if (PreloadListItemProperties != null)
		{
			sPClientSideApplicationPreloadOptions.PreloadListItemProperties = new string[PreloadListItemProperties.Length];
			PreloadListItemProperties.CopyTo(sPClientSideApplicationPreloadOptions.PreloadListItemProperties, 0);
		}
		return sPClientSideApplicationPreloadOptions;
	}
}
