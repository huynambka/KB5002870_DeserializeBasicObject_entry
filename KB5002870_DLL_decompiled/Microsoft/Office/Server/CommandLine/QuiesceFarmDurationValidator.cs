using System;
using System.Globalization;
using Microsoft.Office.Server.Internal.Resources;

namespace Microsoft.Office.Server.CommandLine;

internal class QuiesceFarmDurationValidator : ParameterValidator
{
	public override string Validate(Field[] fields)
	{
		string text = base.Validate(fields);
		if (text == null)
		{
			try
			{
				if (fields.Length < 1)
				{
					text = StringResourceManager.GetString("InvalidQuiesceFarmDurationError");
				}
				else
				{
					uint.Parse(fields[0].Value, CultureInfo.InvariantCulture);
				}
			}
			catch (ArgumentNullException)
			{
				text = StringResourceManager.GetString("InvalidQuiesceFarmDurationError");
			}
			catch (FormatException)
			{
				text = StringResourceManager.GetString("InvalidQuiesceFarmDurationError");
			}
			catch (OverflowException)
			{
				text = StringResourceManager.GetString("InvalidQuiesceFarmDurationError");
			}
			catch (ArgumentOutOfRangeException ex4)
			{
				text = ex4.Message;
			}
		}
		return text;
	}
}
