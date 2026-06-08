using System.Collections;

namespace Microsoft.SharePoint.ApplicationPages;

internal sealed class FieldNameComparer : IComparer
{
	int IComparer.Compare(object x, object y)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected O, but got Unknown
		SPField val = (SPField)x;
		SPField val2 = (SPField)y;
		return string.Compare(val.Title, val2.Title);
	}
}
