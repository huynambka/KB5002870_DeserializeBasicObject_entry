using System;

namespace Microsoft.Office.Server.CommandLine;

internal class GuidValidator : ParameterValidator
{
	public override string Validate(Field[] fields)
	{
		string text = base.Validate(fields);
		if (text == null)
		{
			try
			{
				new Guid(fields[0].Value);
			}
			catch (FormatException ex)
			{
				text = ex.Message;
			}
		}
		return text;
	}
}
