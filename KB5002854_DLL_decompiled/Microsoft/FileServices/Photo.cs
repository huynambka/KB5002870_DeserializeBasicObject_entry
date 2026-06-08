using System;
using Microsoft.FileServices.StsomWrappers;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "photo", RequiredRight = ResourceRight.None, ServerTypeId = "AF7D798C-6AD8-49A5-AE6C-FFDF5B9813AC", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal class Photo
{
	private ISPListItemWrapper m_item;

	[ClientCallableProperty(Name = "takenDateTime", RequiredRight = ResourceRight.None, SetProperty = false)]
	public DateTime TakenDateTime => FileSystemItem.ConvertTo(m_item.Properties["vti_exif_DatePictureTaken"], DateTime.MinValue);

	private Photo(ISPListItemWrapper item)
	{
		m_item = item;
	}

	internal static Photo GetPhoto(SPListItem item)
	{
		if (item == null)
		{
			return null;
		}
		return GetPhoto((ISPListItemWrapper)new SPListItemWrapper(item));
	}

	internal static Photo GetPhoto(ISPListItemWrapper item)
	{
		if (item == null)
		{
			return null;
		}
		if (!HasAnyValidImageProperty(item))
		{
			return null;
		}
		return new Photo(item);
	}

	private static bool HasAnyValidImageProperty(ISPListItemWrapper item)
	{
		return item.Properties.ContainsKey("vti_exif_DatePictureTaken");
	}
}
