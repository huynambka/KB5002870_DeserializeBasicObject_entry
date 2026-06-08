using System;

namespace Microsoft.SharePoint.Publishing.Internal.Administration;

internal class CommandLineParameterRangeValidator : CommandLineParameterValidator
{
	private string[] validValues;

	internal CommandLineParameterRangeValidator(string[] validValues)
	{
		this.validValues = validValues;
	}

	internal override bool Validate(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return true;
		}
		string text = value.Trim();
		string[] array = validValues;
		foreach (string value2 in array)
		{
			if (text.Equals(value2, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
		}
		return false;
	}
}
