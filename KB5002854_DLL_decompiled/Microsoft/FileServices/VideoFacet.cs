using Microsoft.FileServices.StsomWrappers;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "videoFacet", RequiredRight = ResourceRight.None, ServerTypeId = "07fc5574-965d-4907-b382-6a4970935cc1", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal class VideoFacet
{
	[ClientCallableProperty(Name = "height", RequiredRight = ResourceRight.None, SetProperty = false)]
	public uint? Height { get; set; }

	[ClientCallableProperty(Name = "width", RequiredRight = ResourceRight.None, SetProperty = false)]
	public uint? Width { get; set; }

	internal static VideoFacet GetFromListItem(ISPListItemWrapper listItemWrapper)
	{
		if (listItemWrapper == null)
		{
			return null;
		}
		VideoFacet result = null;
		MediaServiceMetadata mediaServiceFastMetadata = listItemWrapper.MediaServiceFastMetadata;
		if (mediaServiceFastMetadata != null && mediaServiceFastMetadata.Video != null && mediaServiceFastMetadata.Video.FrameHeight.HasValue && mediaServiceFastMetadata.Video.FrameWidth.HasValue)
		{
			VideoFacet videoFacet = new VideoFacet();
			videoFacet.Height = mediaServiceFastMetadata.Video.FrameHeight;
			videoFacet.Width = mediaServiceFastMetadata.Video.FrameWidth;
			result = videoFacet;
		}
		return result;
	}
}
