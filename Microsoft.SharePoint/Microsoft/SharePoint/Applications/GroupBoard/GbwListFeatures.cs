using System;

namespace Microsoft.SharePoint.Applications.GroupBoard
{
	// Token: 0x020034BC RID: 13500
	internal static class GbwListFeatures
	{
		// Token: 0x0601F83F RID: 129087 RVA: 0x00AF479C File Offset: 0x00AF299C
		public static string LookupId(SPListTemplateType templateType)
		{
			string text = null;
			switch (templateType)
			{
			case SPListTemplateType.Facility:
				text = "{58160a6b-4396-4d6e-867c-65381fb5fbc9}";
				break;
			case SPListTemplateType.Whereabouts:
				text = "{9c2ef9dc-f733-432e-be1c-2e79957ea27b}";
				break;
			case SPListTemplateType.CallTrack:
				text = "{239650e3-ee0b-44a0-a22a-48292402b8d8}";
				break;
			case SPListTemplateType.Circulation:
				text = "{a568770a-50ba-4052-ab48-37d8029b3f47}";
				break;
			default:
				switch (templateType)
				{
				case SPListTemplateType.Timecard:
					text = "{d5191a77-fa2d-4801-9baf-9f4205c9e9d2}";
					break;
				case SPListTemplateType.Holidays:
					text = "{9ad4c2d4-443b-4a94-8534-49a23f20ba3c}";
					break;
				default:
					if (templateType == SPListTemplateType.IMEDic)
					{
						text = "{1c6a572c-1b58-49ab-b5db-75caf50692e6}";
					}
					break;
				}
				break;
			}
			return text;
		}
	}
}
