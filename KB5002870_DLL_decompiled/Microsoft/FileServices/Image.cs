using System.IO;
using Microsoft.FileServices.StsomWrappers;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "image", RequiredRight = ResourceRight.None, ServerTypeId = "7D3FFE2A-DFE2-4F65-A10A-33811960708B", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal class Image
{
	[ClientCallableProperty(Name = "height", RequiredRight = ResourceRight.None, SetProperty = false)]
	public uint? Height { get; set; }

	[ClientCallableProperty(Name = "width", RequiredRight = ResourceRight.None, SetProperty = false)]
	public uint? Width { get; set; }

	internal static Image GetFromListItem(SPListItem item)
	{
		if (item == null)
		{
			return null;
		}
		Image image = GetFromListItem((ISPListItemWrapper)new SPListItemWrapper(item));
		if (image == null && (HasKnownExtension(item) || HasAnyValidImageProperty(item)))
		{
			image = new Image();
		}
		return image;
	}

	internal static Image GetFromListItem(ISPListItemWrapper listItemWrapper)
	{
		if (listItemWrapper == null)
		{
			return null;
		}
		Image result = null;
		MediaServiceMetadata mediaServiceFastMetadata = listItemWrapper.MediaServiceFastMetadata;
		if (mediaServiceFastMetadata != null && mediaServiceFastMetadata.Photo != null && mediaServiceFastMetadata.Photo.HorizontalSize.HasValue && mediaServiceFastMetadata.Photo.VerticalSize.HasValue)
		{
			Image image = new Image();
			image.Height = mediaServiceFastMetadata.Photo.VerticalSize;
			image.Width = mediaServiceFastMetadata.Photo.HorizontalSize;
			result = image;
		}
		return result;
	}

	public static bool HasAnyValidImageProperty(SPListItem item)
	{
		if (item != null)
		{
			return item.Properties.ContainsKey("vti_exif_DatePictureTaken");
		}
		return false;
	}

	internal static bool HasKnownExtension(SPListItem item)
	{
		if (item != null)
		{
			return HasKnownExtension(item.Name);
		}
		return false;
	}

	internal static bool HasKnownExtension(string name)
	{
		if (name != null)
		{
			return FileServiceConstants.ImageExtensions.Contains(Path.GetExtension(name));
		}
		return false;
	}
}
