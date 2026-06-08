using System;
using System.Text;
using Microsoft.Office.InfoPath.Server.Controls;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal sealed class FormattingAnnotator : AspxDepthFirstWalkingVisitor
{
	private Solution _solution;

	internal FormattingAnnotator(Solution solution)
	{
		_solution = solution;
	}

	internal override void VisitInfoPathControl(AspxInfoPathControl control)
	{
		if (control.Control != null && control.Control.SnippetElement != null && control.Attributes.TryGetValue("datafmt", out var value))
		{
			if (value.StartsWith("\"", StringComparison.OrdinalIgnoreCase) && value.EndsWith("\"", StringComparison.OrdinalIgnoreCase))
			{
				string[] array = value.Split(',');
				if (array.Length >= 2)
				{
					if (array[0].EndsWith("\"", StringComparison.OrdinalIgnoreCase) && array[1].StartsWith("\"", StringComparison.OrdinalIgnoreCase))
					{
						switch (array[0].ToUpperInvariant())
						{
						case "\"TIME\"":
						case "\"DATE\"":
						case "\"DATETIME\"":
						{
							if (control.Attributes.TryGetValue("datafmt2", out var value2))
							{
								StringBuilder stringBuilder = new StringBuilder();
								stringBuilder.Append(value, 0, value.Length - 1);
								stringBuilder.Append(value2);
								stringBuilder.Append("\"");
								value = stringBuilder.ToString();
							}
							DateFormattingInfo dateFormattingInfo = new DateFormattingInfo(value, control.Control);
							if (dateFormattingInfo.IsUsingCurrentCulture())
							{
								_solution.PostViewConversionSqm.UsesStarDateFormat = true;
							}
							control.Control.SnippetElement.FormattingInfo = dateFormattingInfo;
							break;
						}
						case "\"CURRENCY\"":
						case "\"NUMBER\"":
						case "\"PERCENTAGE\"":
						{
							NumberFormattingInfo formattingInfo = new NumberFormattingInfo(value, control.Control);
							control.Control.SnippetElement.FormattingInfo = formattingInfo;
							break;
						}
						}
					}
					else
					{
						_solution.ConverterLog.Add(ConverterLogId.FormattingInfoExpectedComma, ConverterLogLocation.Create(control.Control), "\"", value);
					}
				}
				else
				{
					_solution.ConverterLog.Add(ConverterLogId.FormattingInfoExpectedComma, ConverterLogLocation.Create(control.Control), ",", value);
				}
			}
			else
			{
				_solution.ConverterLog.Add(ConverterLogId.FormattingInfoExpectedComma, ConverterLogLocation.Create(control.Control), "\"", value);
			}
		}
		base.VisitInfoPathControl(control);
	}
}
