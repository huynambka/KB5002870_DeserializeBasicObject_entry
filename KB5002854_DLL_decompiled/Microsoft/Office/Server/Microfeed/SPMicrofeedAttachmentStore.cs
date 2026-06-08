using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Security.Permissions;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Microfeed;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SPMicrofeedAttachmentStore
{
	internal static bool FileAttachmentsEnabled
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal static bool HiResImagesEnabled
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public SPMicrofeedAttachmentStore()
	{
	}

	public SPMicrofeedAttachmentStore(UserProfile profile)
	{
	}

	public SPMicrofeedAttachmentStore(UserProfile profile, SPServiceContext context)
	{
	}

	public string[] PutImage(Stream imageData)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public Stream GetImage(string imageUrl, string key = null, string iv = null)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public string[] PutFile(string originalFileName, Stream fileData)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public SPMicrofeedLink PreProcessAttachment(SPMicrofeedLink link)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public void DeletePreProcessedAttachment(Uri attachmentUri)
	{
	}

	internal static string PutImage(UserProfile userProfile, Stream imageData, string fileNamePrefix, out string previewUrl, bool encryptOriginalImage = false)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static Stream GetAttachment(SPServiceContext serviceContext, UserProfile userProfile, string attachmentUrl, string key, string iv)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string PutFile(UserProfile userProfile, string originalFileName, Stream fileData, string fileNamePrefix, out string iconUrl)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string GetIconName(SPWeb web, string fileName, string progId, IconSize size)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string GetAbsolutePreviewUrl(string mySiteHostUrl, string previewUrl)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static bool IsAttachmentUri(Uri uri)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static bool IsThumbnailUri(Uri uri)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static SPMicrofeedLink PreProcessAttachment(SPServiceContext serviceContext, UserProfile userProfile, SPMicrofeedLink link)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static SPListItem SaveAttachment(SPWeb web, byte[] attachmentBytes, string baseFileName, string extension, bool isImage)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static Microsoft.Office.Server.Microfeed.SPMicrofeedThumbnailInfo CreateThumbnail(byte[] imageBytes, int minSize, int maxSize, ImageFormat format)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static Microsoft.Office.Server.Microfeed.SPMicrofeedThumbnailInfo CreateThumbnail(Image originalImage, int minSize, int maxSize, ImageFormat format)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string GetExtensionForImageFormat(ImageFormat format)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
