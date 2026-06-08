using System;
using System.IO;
using Microsoft.SharePoint.Utilities;
using OneDrive.Activity.Objects;

namespace Microsoft.SharePoint.MicroService;

internal static class NotificationServiceUtils
{
	internal static readonly Guid SendVroomUrlToNotificationServiceKillswitch = new Guid("3D9AB889-4953-4FB6-B687-41C10B37EFB8");

	internal static OfficeItemType GetDocumentOfficeType(string fileType)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		OfficeItemType result = (OfficeItemType)0;
		switch (fileType)
		{
		case "docx":
		case "doc":
			result = (OfficeItemType)1;
			break;
		case "pptx":
		case "ppt":
			result = (OfficeItemType)3;
			break;
		case "xlsx":
		case "xls":
			result = (OfficeItemType)2;
			break;
		case "one":
		case "onepkg":
		case "onetoc2":
			result = (OfficeItemType)4;
			break;
		}
		return result;
	}

	internal static OfficeItemType GetDocumentOfficeTypeFromUrl(string url)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		string fileType = SPFileExtensionUtil.NormalizeFileType(Path.GetExtension(url));
		return GetDocumentOfficeType(fileType);
	}
}
