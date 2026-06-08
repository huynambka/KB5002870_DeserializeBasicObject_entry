using System.Collections.Generic;

namespace Microsoft.Ceres.NlpBase.Dictionaries.Util;

internal sealed class UniqueUtf16SequenceGenerator
{
	internal const int HighDigit = 32768;

	internal readonly List<char> sequence = new List<char> { '\0' };

	public string GetNextSequence()
	{
		sequence[sequence.Count - 1] += '\u0001';
		if (sequence[sequence.Count - 1] >= '耀')
		{
			UpHighDigits(sequence.Count - 2);
			sequence[sequence.Count - 1] = '\u0001';
		}
		return new string(sequence.ToArray());
	}

	private void UpHighDigits(int position)
	{
		if (position < 0)
		{
			sequence.Insert(0, '耀');
			return;
		}
		if (sequence[position] == '\uffff')
		{
			sequence[position] = '耀';
			UpHighDigits(position - 1);
			return;
		}
		sequence[position] += '\u0001';
		if (sequence[position] == '\ud800')
		{
			sequence[position] = '\ue000';
		}
	}
}
