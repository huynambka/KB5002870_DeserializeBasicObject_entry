using System.Globalization;

namespace Microsoft.AnalysisServices.BackEnd;

internal class Currency
{
	private double amount;

	public Currency(double amount)
	{
		this.amount = amount;
	}

	public override string ToString()
	{
		return amount.ToString(CultureInfo.CurrentCulture);
	}
}
