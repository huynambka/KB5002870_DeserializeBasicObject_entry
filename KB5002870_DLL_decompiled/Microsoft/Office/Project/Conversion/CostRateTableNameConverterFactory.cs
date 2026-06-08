namespace Microsoft.Office.Project.Conversion;

public class CostRateTableNameConverterFactory : ConverterFactory<CostRateTableNameConverter, int>
{
	public override ConversionType ConvType => ConversionType.CostRateTable;

	public override CostRateTableNameConverter CreateConverter(TextConverter textConv, ResourceCache rc)
	{
		return new CostRateTableNameConverter(textConv, rc);
	}
}
