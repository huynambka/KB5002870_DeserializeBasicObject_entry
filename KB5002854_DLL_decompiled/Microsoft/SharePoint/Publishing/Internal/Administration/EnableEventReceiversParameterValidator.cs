using System;

namespace Microsoft.SharePoint.Publishing.Internal.Administration;

internal class EnableEventReceiversParameterValidator : CommandLineParameterValidator
{
	internal override bool Validate(string value)
	{
		bool result = true;
		if (string.IsNullOrEmpty(value))
		{
			return result;
		}
		try
		{
			if (string.Compare(value, "no", StringComparison.OrdinalIgnoreCase) != 0 && string.Compare(value, "yes", StringComparison.OrdinalIgnoreCase) != 0)
			{
				result = false;
			}
		}
		catch (ArgumentException)
		{
			result = false;
		}
		return result;
	}
}
