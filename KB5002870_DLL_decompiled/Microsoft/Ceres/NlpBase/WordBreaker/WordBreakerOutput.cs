using System.Globalization;

namespace Microsoft.Ceres.NlpBase.WordBreaker;

public struct WordBreakerOutput
{
	public WordBreakerOutputType WordBreakerOutputType { get; set; }

	public int Start { get; set; }

	public int End { get; set; }

	public string OutputForm { get; set; }

	public int TypeMask { get; set; }

	public static bool operator !=(WordBreakerOutput left, WordBreakerOutput right)
	{
		return !(left == right);
	}

	public static bool operator ==(WordBreakerOutput left, WordBreakerOutput right)
	{
		if (left.WordBreakerOutputType == right.WordBreakerOutputType && left.Start == right.Start && left.End == right.End && left.TypeMask == right.TypeMask)
		{
			return left.OutputForm == right.OutputForm;
		}
		return false;
	}

	public override bool Equals(object other)
	{
		if (other is WordBreakerOutput)
		{
			return this == (WordBreakerOutput)other;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return (WordBreakerOutputType.GetHashCode() + Start.GetHashCode() + End.GetHashCode() + TypeMask.GetHashCode()) ^ ((OutputForm != null) ? OutputForm.GetHashCode() : 0);
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "[{0},{1},{2},{3},{4}]", Start, End, WordBreakerOutputType, OutputForm, WordBreakerUtils.TranslateTypeCode(TypeMask));
	}
}
