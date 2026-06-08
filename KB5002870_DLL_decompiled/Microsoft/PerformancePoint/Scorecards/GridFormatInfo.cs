using System;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class GridFormatInfo : ICloneable, IDiffable, IValidate
{
	public enum VerticalAlignments
	{
		Undefined,
		Top,
		Middle,
		Bottom
	}

	public enum HorizontalAlignments
	{
		Undefined,
		Left,
		Center,
		Right
	}

	private GridFontInfo fontInfo;

	private GridColor foreColor;

	private GridColor backColor;

	private Trinary textWrap = Trinary.Undefined;

	private VerticalAlignments verticalAlignment;

	private HorizontalAlignments horizontalAlignment;

	[XmlElement]
	public GridFontInfo FontInfo
	{
		get
		{
			return fontInfo;
		}
		set
		{
			fontInfo = value;
		}
	}

	[XmlElement]
	public GridColor ForeColor
	{
		get
		{
			return foreColor;
		}
		set
		{
			foreColor = value;
		}
	}

	[XmlElement]
	public GridColor BackColor
	{
		get
		{
			return backColor;
		}
		set
		{
			backColor = value;
		}
	}

	[XmlAttribute]
	public Trinary TextWrap
	{
		get
		{
			return textWrap;
		}
		set
		{
			textWrap = value;
		}
	}

	[XmlAttribute]
	public VerticalAlignments VerticalAlignment
	{
		get
		{
			return verticalAlignment;
		}
		set
		{
			verticalAlignment = value;
		}
	}

	[XmlAttribute]
	public HorizontalAlignments HorizontalAlignment
	{
		get
		{
			return horizontalAlignment;
		}
		set
		{
			horizontalAlignment = value;
		}
	}

	public static GridFormatInfo Resolve(params GridFormatInfo[] args)
	{
		GridFormatInfo gridFormatInfo = null;
		if (args != null)
		{
			for (int i = 0; i < args.Length; i++)
			{
				if (args[i] == null)
				{
					continue;
				}
				if (gridFormatInfo == null)
				{
					gridFormatInfo = CreateEmptyFormatInfo();
				}
				if (args[i].BackColor != null && gridFormatInfo.BackColor == null)
				{
					gridFormatInfo.BackColor = args[i].BackColor;
				}
				if (args[i].ForeColor != null && gridFormatInfo.ForeColor == null)
				{
					gridFormatInfo.ForeColor = args[i].ForeColor;
				}
				if (args[i].FontInfo != null && args[i].FontInfo.Bold != Trinary.Undefined && (gridFormatInfo.FontInfo == null || gridFormatInfo.FontInfo.Bold == Trinary.Undefined))
				{
					if (gridFormatInfo.FontInfo == null)
					{
						gridFormatInfo.FontInfo = new GridFontInfo();
					}
					gridFormatInfo.FontInfo.Bold = args[i].FontInfo.Bold;
				}
				if (args[i].FontInfo != null && args[i].FontInfo.Italic != Trinary.Undefined && (gridFormatInfo.FontInfo == null || gridFormatInfo.FontInfo.Italic == Trinary.Undefined))
				{
					if (gridFormatInfo.FontInfo == null)
					{
						gridFormatInfo.FontInfo = new GridFontInfo();
					}
					gridFormatInfo.FontInfo.Italic = args[i].FontInfo.Italic;
				}
				if (args[i].FontInfo != null && args[i].FontInfo.Strikeout != Trinary.Undefined && (gridFormatInfo.FontInfo == null || gridFormatInfo.FontInfo.Strikeout == Trinary.Undefined))
				{
					if (gridFormatInfo.FontInfo == null)
					{
						gridFormatInfo.FontInfo = new GridFontInfo();
					}
					gridFormatInfo.FontInfo.Strikeout = args[i].FontInfo.Strikeout;
				}
				if (args[i].FontInfo != null && args[i].FontInfo.Underline != Trinary.Undefined && (gridFormatInfo.FontInfo == null || gridFormatInfo.FontInfo.Underline == Trinary.Undefined))
				{
					if (gridFormatInfo.FontInfo == null)
					{
						gridFormatInfo.FontInfo = new GridFontInfo();
					}
					gridFormatInfo.FontInfo.Underline = args[i].FontInfo.Underline;
				}
				if (args[i].FontInfo != null && !string.IsNullOrEmpty(args[i].FontInfo.FamilyName) && (gridFormatInfo.FontInfo == null || string.IsNullOrEmpty(gridFormatInfo.FontInfo.FamilyName)))
				{
					if (gridFormatInfo.FontInfo == null)
					{
						gridFormatInfo.FontInfo = new GridFontInfo();
					}
					gridFormatInfo.FontInfo.FamilyName = args[i].FontInfo.FamilyName;
				}
				if (args[i].FontInfo != null && args[i].FontInfo.SizeInPoints != 0f && (gridFormatInfo.FontInfo == null || gridFormatInfo.FontInfo.SizeInPoints == 0f))
				{
					if (gridFormatInfo.FontInfo == null)
					{
						gridFormatInfo.FontInfo = new GridFontInfo();
					}
					gridFormatInfo.FontInfo.SizeInPoints = args[i].FontInfo.SizeInPoints;
				}
				if (args[i].HorizontalAlignment != HorizontalAlignments.Undefined && gridFormatInfo.HorizontalAlignment == HorizontalAlignments.Undefined)
				{
					gridFormatInfo.HorizontalAlignment = args[i].HorizontalAlignment;
				}
				if (args[i].VerticalAlignment != VerticalAlignments.Undefined && gridFormatInfo.VerticalAlignment == VerticalAlignments.Undefined)
				{
					gridFormatInfo.VerticalAlignment = args[i].VerticalAlignment;
				}
				if (args[i].TextWrap != Trinary.Undefined && gridFormatInfo.TextWrap == Trinary.Undefined)
				{
					gridFormatInfo.TextWrap = args[i].TextWrap;
				}
			}
		}
		return gridFormatInfo;
	}

	private static GridFormatInfo CreateEmptyFormatInfo()
	{
		GridFormatInfo gridFormatInfo = new GridFormatInfo();
		gridFormatInfo.BackColor = null;
		gridFormatInfo.FontInfo = null;
		gridFormatInfo.ForeColor = null;
		return gridFormatInfo;
	}

	public GridFormatInfo()
	{
	}

	public GridFormatInfo(GridFormatInfo template)
	{
		if (template != null)
		{
			if (template.fontInfo != null)
			{
				fontInfo = new GridFontInfo(template.fontInfo);
			}
			if (template.foreColor != null)
			{
				foreColor = new GridColor(template.foreColor);
			}
			if (template.backColor != null)
			{
				backColor = new GridColor(template.backColor);
			}
			textWrap = template.textWrap;
			verticalAlignment = template.verticalAlignment;
			horizontalAlignment = template.horizontalAlignment;
		}
	}

	public object Clone()
	{
		return new GridFormatInfo(this);
	}

	public virtual DiffCollection Diff(object oldValue)
	{
		if (!(oldValue is GridFormatInfo gridFormatInfo))
		{
			throw new ArgumentException(Helper.GetString("ExpectingObject_TypeGridFormatInfo", Helper.GetCurrentUICulture()), "oldValue");
		}
		DiffCollection diffCollection = new DiffCollection();
		Helper.CheckDiff(diffCollection, Helper.GetString("GridFormatInfo_FontInfo", Helper.GetCurrentUICulture()), FontInfo, gridFormatInfo.FontInfo);
		Helper.CheckDiff(diffCollection, Helper.GetString("GridFormatInfo_ForeColor", Helper.GetCurrentUICulture()), ForeColor, gridFormatInfo.ForeColor);
		Helper.CheckDiff(diffCollection, Helper.GetString("GridFormatInfo_BackColor", Helper.GetCurrentUICulture()), BackColor, gridFormatInfo.BackColor);
		Helper.CheckDiff(diffCollection, Helper.GetString("GridFormatInfo_TextWrap", Helper.GetCurrentUICulture()), Helper.GetString(TextWrap.ToString(), Helper.GetCurrentUICulture()), Helper.GetString(gridFormatInfo.TextWrap.ToString(), Helper.GetCurrentUICulture()));
		Helper.CheckDiff(diffCollection, Helper.GetString("GridFormatInfo_VerticalAlignment", Helper.GetCurrentUICulture()), Helper.GetString(VerticalAlignment.ToString(), Helper.GetCurrentUICulture()), Helper.GetString(gridFormatInfo.VerticalAlignment.ToString(), Helper.GetCurrentUICulture()));
		Helper.CheckDiff(diffCollection, Helper.GetString("GridFormatInfo_HorizontalAlignment", Helper.GetCurrentUICulture()), Helper.GetString(HorizontalAlignment.ToString(), Helper.GetCurrentUICulture()), Helper.GetString(gridFormatInfo.HorizontalAlignment.ToString(), Helper.GetCurrentUICulture()));
		return diffCollection;
	}

	public void Validate()
	{
		if (fontInfo != null)
		{
			fontInfo.Validate();
		}
	}
}
