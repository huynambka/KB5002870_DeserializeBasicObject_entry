using System;
using Microsoft.Office.Server.Search;

namespace Microsoft.Search.Administration.CommandLine;

internal class BooleanValidator : ParameterValidator
{
	internal override string Validate(Field[] fields)
	{
		string text = base.Validate(fields);
		if (text == null)
		{
			string result = StringResourceManager.GetString(LocStringId.InvalidBooleanErrorText);
			if (fields[0].Value == null)
			{
				return result;
			}
			string value = fields[0].Value;
			try
			{
				bool.Parse(value);
			}
			catch (FormatException)
			{
				return result;
			}
		}
		return text;
	}
}
