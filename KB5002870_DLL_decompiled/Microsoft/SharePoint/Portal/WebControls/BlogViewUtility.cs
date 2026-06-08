namespace Microsoft.SharePoint.Portal.WebControls;

internal class BlogViewUtility
{
	internal static SPList GetList(SPWeb web, SPListTemplateType type)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		foreach (SPList item in (SPBaseCollection)web.Lists)
		{
			SPList val = item;
			if (val.BaseTemplate == type)
			{
				return val;
			}
		}
		return null;
	}
}
