using System.Collections;
using Microsoft.BusinessData.MetadataModel;

namespace Microsoft.SharePoint.Portal.WebControls;

internal class FieldComparer : IComparer
{
	public int Compare(object x, object y)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		string localizedName = BdcUtility.GetLocalizedName((IField)x);
		string localizedName2 = BdcUtility.GetLocalizedName((IField)y);
		return localizedName.CompareTo(localizedName2);
	}
}
