using System.Globalization;
using Microsoft.Office.Server.Internal.Resources;

namespace Microsoft.Office.Server.CommandLine;

internal class IntegerValidator : ParameterValidator
{
	public override string Validate(Field[] fields)
	{
		string strFailureMessage = base.Validate(fields);
		if (strFailureMessage == null)
		{
			ValidatedValue(fields[0].Value, ref strFailureMessage);
		}
		return strFailureMessage;
	}

	internal override object ValidatedValue(string strIn, ref string strFailureMessage)
	{
		try
		{
			int? num = int.Parse(strIn, CultureInfo.InvariantCulture);
			if (num < 0)
			{
				strFailureMessage = StringResourceManager.GetString("IntegerValidator_MustBePositive");
			}
			return num;
		}
		catch
		{
			strFailureMessage = StringResourceManager.GetString("IntegerValidator_NotValid");
			return null;
		}
	}
}
