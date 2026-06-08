using System.Collections;
using System.Collections.Generic;
using Microsoft.BusinessData.MetadataModel;

namespace Microsoft.SharePoint.Portal.WebControls;

internal class ActionComparer : IComparer, IComparer<IAction>
{
	public int Compare(object x, object y)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		//IL_0012: Expected O, but got Unknown
		return Compare((IAction)x, (IAction)y);
	}

	public int Compare(IAction x, IAction y)
	{
		string localizedName = BdcUtility.GetLocalizedName((IMetadataObject)(object)x);
		string localizedName2 = BdcUtility.GetLocalizedName((IMetadataObject)(object)y);
		return localizedName.CompareTo(localizedName2);
	}
}
