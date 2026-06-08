using System;
using System.Collections.Generic;

namespace Microsoft.PerformancePoint.Scorecards.ServerCommon.Export.Engine;

internal class SharedBorder : SpreadsheetMLSharedResource
{
	private bool isEmpty = true;

	private string[] colors;

	private string[] styles;

	public override bool IsEmpty => isEmpty;

	public string[] Colors => colors;

	public string[] Styles => styles;

	public SharedBorder(List<CellPreprocessInstruction> instructions)
	{
		isEmpty = true;
		colors = new string[4];
		styles = new string[4];
		if (instructions != null)
		{
			foreach (CellPreprocessInstruction instruction in instructions)
			{
				if (instruction != null && instruction is BorderJuncture)
				{
					BorderJuncture borderJuncture = (BorderJuncture)instruction;
					if (borderJuncture.Juncture < 0 || borderJuncture.Juncture > 3)
					{
						throw new ArgumentException();
					}
					if (!string.IsNullOrEmpty(borderJuncture.BorderLineStyle))
					{
						isEmpty = false;
						colors[borderJuncture.Juncture] = borderJuncture.BorderColor;
						styles[borderJuncture.Juncture] = borderJuncture.BorderLineStyle;
					}
				}
			}
		}
		key = string.Empty;
		for (int i = 0; i < 4; i++)
		{
			key = key + styles[i] + "|";
			key = key + colors[i] + "|";
		}
	}
}
