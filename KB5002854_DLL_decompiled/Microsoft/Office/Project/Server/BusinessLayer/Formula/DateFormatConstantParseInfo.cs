namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class DateFormatConstantParseInfo : ConstantParseInfo
{
	public DateFormatConstantParseInfo(string constantValue)
		: base(constantValue, ConstantParseType.DateFormatType)
	{
	}

	public override object Evaluate()
	{
		return base.ConstantValue;
	}
}
