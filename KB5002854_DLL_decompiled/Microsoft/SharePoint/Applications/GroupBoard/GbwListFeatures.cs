namespace Microsoft.SharePoint.Applications.GroupBoard;

internal static class GbwListFeatures
{
	public static string LookupId(SPListTemplateType templateType)
	{
		string result = null;
		switch (templateType)
		{
		case SPListTemplateType.Circulation:
			result = "{a568770a-50ba-4052-ab48-37d8029b3f47}";
			break;
		case SPListTemplateType.CallTrack:
			result = "{239650e3-ee0b-44a0-a22a-48292402b8d8}";
			break;
		case SPListTemplateType.Whereabouts:
			result = "{9c2ef9dc-f733-432e-be1c-2e79957ea27b}";
			break;
		case SPListTemplateType.Facility:
			result = "{58160a6b-4396-4d6e-867c-65381fb5fbc9}";
			break;
		case SPListTemplateType.Timecard:
			result = "{d5191a77-fa2d-4801-9baf-9f4205c9e9d2}";
			break;
		case SPListTemplateType.Holidays:
			result = "{9ad4c2d4-443b-4a94-8534-49a23f20ba3c}";
			break;
		case SPListTemplateType.IMEDic:
			result = "{1c6a572c-1b58-49ab-b5db-75caf50692e6}";
			break;
		}
		return result;
	}
}
