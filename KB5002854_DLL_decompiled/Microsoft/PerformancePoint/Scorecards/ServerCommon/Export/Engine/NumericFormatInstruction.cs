using System.Globalization;

namespace Microsoft.PerformancePoint.Scorecards.ServerCommon.Export.Engine;

internal class NumericFormatInstruction : CellPreprocessInstruction
{
	private string numericFormat;

	public string NumericFormat
	{
		get
		{
			return numericFormat;
		}
		set
		{
			numericFormat = value;
		}
	}

	public override string Key => rowIndex.ToString(CultureInfo.InvariantCulture) + "|" + columnIndex.ToString(CultureInfo.InvariantCulture);

	public SharedNumericFormat CreateSharedInstance()
	{
		return new SharedNumericFormat(numericFormat);
	}
}
