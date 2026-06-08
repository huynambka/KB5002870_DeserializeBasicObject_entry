using System.Collections.Generic;

namespace Microsoft.PerformancePoint.Scorecards.ServerCommon.Export.Engine;

internal class SharedCellXfs : SpreadsheetMLSharedResource
{
	private AlignmentInstruction alignment;

	private SharedBorder border;

	private SharedFill fill;

	private SharedFont font;

	private SharedNumericFormat numericFormat;

	public AlignmentInstruction Alignment => alignment;

	public SharedBorder Border => border;

	public SharedFill Fill => fill;

	public SharedFont Font => font;

	public SharedNumericFormat NumericFormat => numericFormat;

	public override bool IsEmpty
	{
		get
		{
			if (alignment == null && border == null && fill == null && font == null)
			{
				return null == numericFormat;
			}
			return false;
		}
	}

	public SharedCellXfs(List<CellPreprocessInstruction> formatting)
	{
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		alignment = null;
		border = null;
		fill = null;
		font = null;
		numericFormat = null;
		if (formatting != null)
		{
			foreach (CellPreprocessInstruction item in formatting)
			{
				if (item == null)
				{
					continue;
				}
				if (item is FillInstruction)
				{
					SharedFill sharedFill = ((FillInstruction)item).CreateSharedInstance();
					if (!sharedFill.IsEmpty)
					{
						fill = sharedFill;
					}
				}
				else if (item is FontInstruction)
				{
					SharedFont sharedFont = ((FontInstruction)item).CreateSharedInstance();
					if (!sharedFont.IsEmpty)
					{
						font = sharedFont;
					}
				}
				else if (item is AlignmentInstruction)
				{
					AlignmentInstruction alignmentInstruction = (AlignmentInstruction)item;
					if ((int)alignmentInstruction.Horizontal == 0 && (int)alignmentInstruction.Vertical == 0)
					{
						continue;
					}
					if (alignment == null)
					{
						alignment = alignmentInstruction;
						continue;
					}
					if ((int)alignmentInstruction.Horizontal != 0)
					{
						alignment.Horizontal = alignmentInstruction.Horizontal;
					}
					if ((int)alignmentInstruction.Vertical != 0)
					{
						alignment.Vertical = alignmentInstruction.Vertical;
					}
				}
				else if (item is NumericFormatInstruction)
				{
					SharedNumericFormat sharedNumericFormat = ((NumericFormatInstruction)item).CreateSharedInstance();
					if (!sharedNumericFormat.IsEmpty)
					{
						numericFormat = sharedNumericFormat;
					}
				}
			}
			border = new SharedBorder(formatting);
			if (border.IsEmpty)
			{
				border = null;
			}
		}
		key = string.Empty;
		if (alignment != null)
		{
			key += ((object)alignment.Horizontal).ToString();
			key += "|";
			key += ((object)alignment.Vertical).ToString();
		}
		key += "||";
		if (border != null)
		{
			key += border.Key;
		}
		key += "||";
		if (fill != null)
		{
			key += fill.Key;
		}
		key += "||";
		if (font != null)
		{
			key += font.Key;
		}
		key += "||";
		if (numericFormat != null)
		{
			key += numericFormat.Key;
		}
	}
}
