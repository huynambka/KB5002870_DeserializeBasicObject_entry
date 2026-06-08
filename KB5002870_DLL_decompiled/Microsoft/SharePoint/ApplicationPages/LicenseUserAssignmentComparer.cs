using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.SharePoint.ApplicationPages;

internal class LicenseUserAssignmentComparer : IComparer<UserUIDataSource>
{
	private bool reverse;

	public LicenseUserAssignmentComparer(bool reverse)
	{
		this.reverse = reverse;
	}

	public int Compare(UserUIDataSource user1, UserUIDataSource user2)
	{
		int num = 0;
		if (user1 != null)
		{
			num = ((user2 == null) ? 1 : string.Compare(user1.UserFullName, user2.UserFullName, CultureInfo.CurrentCulture, CompareOptions.IgnoreCase));
		}
		else if (user2 != null)
		{
			num = -1;
		}
		if (!reverse)
		{
			return num;
		}
		return num * -1;
	}
}
