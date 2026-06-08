using System.Collections;

namespace Microsoft.Web.CommandUI;

internal class SequenceComparer : IComparer
{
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
