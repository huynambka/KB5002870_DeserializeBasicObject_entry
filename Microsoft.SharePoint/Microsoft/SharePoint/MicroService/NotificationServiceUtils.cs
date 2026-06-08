using System;
using System.IO;
using Microsoft.SharePoint.Utilities;
using OneDrive.Activity.Objects;

namespace Microsoft.SharePoint.MicroService
{
	// Token: 0x02001D19 RID: 7449
	internal static class NotificationServiceUtils
	{
		// Token: 0x060126C7 RID: 75463 RVA: 0x00712FE4 File Offset: 0x007111E4
		internal static OfficeItemType GetDocumentOfficeType(string fileType)
		{
			OfficeItemType officeItemType = OfficeItemType.None;
			switch (fileType)
			{
			case "docx":
			case "doc":
				officeItemType = OfficeItemType.Word;
				break;
			case "pptx":
			case "ppt":
				officeItemType = OfficeItemType.Powerpoint;
				break;
			case "xlsx":
			case "xls":
				officeItemType = OfficeItemType.Excel;
				break;
			case "one":
			case "onepkg":
			case "onetoc2":
				officeItemType = OfficeItemType.Onenote;
				break;
			}
			return officeItemType;
		}

		// Token: 0x060126C8 RID: 75464 RVA: 0x007130CC File Offset: 0x007112CC
		internal static OfficeItemType GetDocumentOfficeTypeFromUrl(string url)
		{
			string text = SPFileExtensionUtil.NormalizeFileType(Path.GetExtension(url));
			return NotificationServiceUtils.GetDocumentOfficeType(text);
		}

		// Token: 0x0400C27D RID: 49789
		internal static readonly Guid SendVroomUrlToNotificationServiceKillswitch = new Guid("3D9AB889-4953-4FB6-B687-41C10B37EFB8");
	}
}
