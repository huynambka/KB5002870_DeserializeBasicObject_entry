using System;

namespace Microsoft.Search.Administration.CommandLine;

internal class TrimmerIdValidator : TryParseMethodValidator
{
	internal TrimmerIdValidator()
		: base(typeof(uint))
	{
	}

	internal override string Validate(Field[] fields)
	{
		string text = base.Validate(fields);
		if (text == null)
		{
			try
			{
				Convert.ToInt32(uint.Parse(fields[0].Value));
			}
			catch (Exception ex)
			{
				text = ex.Message;
			}
		}
		return text;
	}
}
