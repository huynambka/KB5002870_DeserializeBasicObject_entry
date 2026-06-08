namespace Microsoft.Office.CompliancePolicy.Classification;

public class MatchEntryRange
{
	public uint Start { get; set; }

	public uint Length { get; set; }

	public MatchEntryRange()
		: this(0u, 0u)
	{
	}

	public MatchEntryRange(uint start, uint length)
	{
		Start = start;
		Length = length;
	}
}
