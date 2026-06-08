using System.Collections;
using Microsoft.Web.CommandUI;

namespace Microsoft.SharePoint;

internal class SequenceComparer : IComparer
{
	private static SequenceComparer _instance;

	public static SequenceComparer Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new SequenceComparer();
			}
			return _instance;
		}
	}

	public int Compare(object xn1, object xn2)
	{
		int effectiveSequence = GetEffectiveSequence((DataNode)xn1);
		int effectiveSequence2 = GetEffectiveSequence((DataNode)xn2);
		if (effectiveSequence < effectiveSequence2)
		{
			return -1;
		}
		if (effectiveSequence > effectiveSequence2)
		{
			return 1;
		}
		return 0;
	}

	private static int GetEffectiveSequence(DataNode xnChild)
	{
		int result = int.MaxValue;
		string s = null;
		if (xnChild.Attributes != null && xnChild.Attributes["Sequence"] != null)
		{
			s = xnChild.Attributes["Sequence"].Value;
		}
		if (!int.TryParse(s, out result))
		{
			result = int.MaxValue;
		}
		return result;
	}
}
