using System;
using System.Collections;

namespace Microsoft.PerformancePoint.Scorecards;

internal class ValueCommentComparer : IComparer
{
	public int Compare(object obj1, object obj2)
	{
		if (obj1 == null && obj2 == null)
		{
			return 0;
		}
		if (obj1 is Comment && obj2 is Comment)
		{
			int num = DateTime.Compare(((Comment)obj1).CreatedDate, ((Comment)obj2).CreatedDate);
			if (num == 0)
			{
				int num2 = string.Compare(((Comment)obj1).CreatedBy, ((Comment)obj2).CreatedBy, StringComparison.Ordinal);
				if (num2 == 0)
				{
					return string.Compare(((Comment)obj1).Message, ((Comment)obj2).Message, StringComparison.Ordinal);
				}
				return num2;
			}
			return num;
		}
		throw new ArgumentException(Helper.GetString("ParameterType_MustBeComment", Helper.GetCurrentUICulture()));
	}
}
