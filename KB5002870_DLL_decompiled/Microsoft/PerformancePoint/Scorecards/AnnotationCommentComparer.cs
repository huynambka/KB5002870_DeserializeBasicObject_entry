using System;
using System.Collections;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class AnnotationCommentComparer : IComparer
{
	public int Compare(object obj1, object obj2)
	{
		if (obj1 == null && obj2 == null)
		{
			return 0;
		}
		if (obj1 is Comment && obj2 is Comment)
		{
			return -DateTime.Compare(((Comment)obj1).CreatedDate, ((Comment)obj2).CreatedDate);
		}
		throw new ArgumentException(Helper.GetString("ParameterType_MustBeComment", Helper.GetCurrentUICulture()));
	}
}
