namespace Microsoft.Office.Visio.Server.Model;

internal sealed class CharacterFormat : MetaObject
{
	public static readonly int MetaTypeId = MetaType.Register(typeof(CharacterFormat), -1, new TypeMetadata(CreateObject)).TypeId;

	public static readonly MetaProperty FontProperty = MetaProperty.Register(0, "Font", typeof(string), MetaTypeId, new PropertyMetadata(new TString("Calibri")));

	public static readonly MetaProperty ColorProperty = MetaProperty.Register(1, "Color", typeof(Color), MetaTypeId);

	public static readonly MetaProperty StyleProperty = MetaProperty.Register(2, "Style", typeof(byte), MetaTypeId);

	public static readonly MetaProperty CaseProperty = MetaProperty.Register(3, "Case", typeof(byte), MetaTypeId);

	public static readonly MetaProperty PositionProperty = MetaProperty.Register(4, "Pos", typeof(byte), MetaTypeId);

	public static readonly MetaProperty ScaleProperty = MetaProperty.Register(5, "FontScale", typeof(double), MetaTypeId, new PropertyMetadata(new Numeric(0.0, UnitCode.Percent)));

	public static readonly MetaProperty SizeProperty = MetaProperty.Register(7, "Size", typeof(double), MetaTypeId);

	public static readonly MetaProperty DoubleUnderlineProperty = MetaProperty.Register(8, "DblUnderline", typeof(byte), MetaTypeId);

	public static readonly MetaProperty OverlineProperty = MetaProperty.Register(9, "Overline", typeof(byte), MetaTypeId);

	public static readonly MetaProperty StrikeThroughProperty = MetaProperty.Register(10, "Strikethru", typeof(byte), MetaTypeId);

	public static readonly MetaProperty HighlightProperty = MetaProperty.Register(11, "Highlight", typeof(bool), MetaTypeId);

	public static readonly MetaProperty DoubleStrikeThroughProperty = MetaProperty.Register(13, "DoubleStrikethrough", typeof(byte), MetaTypeId);

	public static readonly MetaProperty RtlTextProperty = MetaProperty.Register(14, "RTLText", typeof(byte), MetaTypeId);

	public static readonly MetaProperty VerticalProperty = MetaProperty.Register(15, "UseVertical", typeof(byte), MetaTypeId);

	public static readonly MetaProperty SpacingProperty = MetaProperty.Register(16, "Letterspace", typeof(double), MetaTypeId);

	public static readonly MetaProperty TransparencyProperty = MetaProperty.Register(17, "ColorTrans", typeof(double), MetaTypeId);

	public static readonly MetaProperty AsianFontProperty = MetaProperty.Register(51, "AsianFont", typeof(string), MetaTypeId);

	public static readonly MetaProperty ComplexScriptFontProperty = MetaProperty.Register(52, "ComplexScriptFont", typeof(string), MetaTypeId);

	public static readonly MetaProperty LocalizeFontProperty = MetaProperty.Register(53, "LocalizeFont", typeof(byte), MetaTypeId);

	public static readonly MetaProperty ComplexScriptSizeProperty = MetaProperty.Register(54, "ComplexScriptSize", typeof(double), MetaTypeId, new PropertyMetadata(new Numeric(0.0, UnitCode.Percent)));

	public static readonly MetaProperty LangIDProperty = MetaProperty.Register(57, "LangID", typeof(int), MetaTypeId, new PropertyMetadata(Lcid.EnUS));

	public string Font
	{
		get
		{
			return (string)GetValue(FontProperty);
		}
		set
		{
			SetValue(FontProperty, value);
		}
	}

	public byte Style
	{
		get
		{
			return GetByteValue(StyleProperty);
		}
		set
		{
			SetValue(StyleProperty, value);
		}
	}

	public byte Case
	{
		get
		{
			return GetByteValue(CaseProperty);
		}
		set
		{
			SetValue(CaseProperty, value);
		}
	}

	public byte Position
	{
		get
		{
			return GetByteValue(PositionProperty);
		}
		set
		{
			SetValue(PositionProperty, value);
		}
	}

	public double Size
	{
		get
		{
			return GetDoubleValue(SizeProperty);
		}
		set
		{
			SetValue(SizeProperty, value);
		}
	}

	public double Scale
	{
		get
		{
			return GetDoubleValue(ScaleProperty);
		}
		set
		{
			SetValue(ScaleProperty, value);
		}
	}

	public double Spacing
	{
		get
		{
			return GetDoubleValue(SpacingProperty);
		}
		set
		{
			SetValue(SpacingProperty, value);
		}
	}

	public Color Color
	{
		get
		{
			return GetColorValue(ColorProperty);
		}
		set
		{
			SetValue(ColorProperty, value);
		}
	}

	public byte DoubleUnderline
	{
		get
		{
			return GetByteValue(DoubleUnderlineProperty);
		}
		set
		{
			SetValue(DoubleUnderlineProperty, value);
		}
	}

	public byte Overline
	{
		get
		{
			return GetByteValue(OverlineProperty);
		}
		set
		{
			SetValue(OverlineProperty, value);
		}
	}

	public byte StrikeThrough
	{
		get
		{
			return GetByteValue(StrikeThroughProperty);
		}
		set
		{
			SetValue(StrikeThroughProperty, value);
		}
	}

	public bool Highlight
	{
		get
		{
			return GetBooleanValue(HighlightProperty);
		}
		set
		{
			SetValue(HighlightProperty, value);
		}
	}

	public byte DoubleStrikeThrough
	{
		get
		{
			return GetByteValue(DoubleStrikeThroughProperty);
		}
		set
		{
			SetValue(DoubleStrikeThroughProperty, value);
		}
	}

	public byte RtlText
	{
		get
		{
			return GetByteValue(RtlTextProperty);
		}
		set
		{
			SetValue(RtlTextProperty, value);
		}
	}

	public byte Vertical
	{
		get
		{
			return GetByteValue(VerticalProperty);
		}
		set
		{
			SetValue(VerticalProperty, value);
		}
	}

	public double Transparency
	{
		get
		{
			return GetDoubleValue(TransparencyProperty);
		}
		set
		{
			SetValue(TransparencyProperty, value);
		}
	}

	public string AsianFont
	{
		get
		{
			return (string)GetValue(AsianFontProperty);
		}
		set
		{
			SetValue(AsianFontProperty, value);
		}
	}

	public string ComplexScriptFont
	{
		get
		{
			return (string)GetValue(ComplexScriptFontProperty);
		}
		set
		{
			SetValue(ComplexScriptFontProperty, value);
		}
	}

	public byte LocalizeFont
	{
		get
		{
			return GetByteValue(LocalizeFontProperty);
		}
		set
		{
			SetValue(LocalizeFontProperty, value);
		}
	}

	public double ComplexScriptSize
	{
		get
		{
			return GetDoubleValue(ComplexScriptSizeProperty);
		}
		set
		{
			SetValue(ComplexScriptSizeProperty, value);
		}
	}

	public int LangID
	{
		get
		{
			return GetInt32Value(LangIDProperty);
		}
		set
		{
			SetValue(LangIDProperty, value);
		}
	}

	internal CharacterFormat(Entry entry)
		: base(entry)
	{
	}

	private static MetaObject CreateObject(Entry entry)
	{
		return new CharacterFormat(entry);
	}
}
