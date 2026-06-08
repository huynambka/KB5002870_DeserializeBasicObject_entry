using System;
using Microsoft.SharePoint.Publishing.Administration;

namespace Microsoft.SharePoint.Publishing.Internal.Administration;

internal class KeepTemporaryFilesParameterValidator : CommandLineParameterValidator
{
	internal override bool Validate(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return true;
		}
		try
		{
			Enum.Parse(typeof(TemporaryFilesOption), value, ignoreCase: true);
		}
		catch (ArgumentException)
		{
			return false;
		}
		return true;
	}
}
