using System.Collections;

namespace Microsoft.SharePoint.ApplicationPages;

internal sealed class ContentTypeGroupNameComparer : IComparer
{
	int IComparer.Compare(object x, object y)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected O, but got Unknown
		SPContentType val = (SPContentType)x;
		SPContentType val2 = (SPContentType)y;
		int num = string.Compare(val.Group, val2.Group);
		if (num != 0)
		{
			return num;
		}
		return string.Compare(val.Name, val2.Name);
	}
}
