namespace Microsoft.AnalysisServices.BackEnd;

public sealed class CurrencyFormatting
{
	public int LCID { get; private set; }

	public string DisplayName { get; private set; }

	public string CurrencySymbol { get; private set; }

	public int PositivePattern { get; private set; }

	public int NegativePattern { get; private set; }

	public CurrencyFormatting(int LCID, string DisplayName, string CurrencySymbol, int PositivePattern, int NegativePattern)
	{
		this.LCID = LCID;
		this.DisplayName = DisplayName;
		this.CurrencySymbol = CurrencySymbol;
		this.PositivePattern = PositivePattern;
		this.NegativePattern = NegativePattern;
	}
}
