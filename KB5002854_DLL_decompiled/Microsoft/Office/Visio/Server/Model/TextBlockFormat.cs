namespace Microsoft.Office.Visio.Server.Model;

internal sealed class TextBlockFormat : MetaObject
{
	public static readonly int MetaTypeId = MetaType.Register(typeof(TextBlockFormat), -1, new TypeMetadata(CreateObject)).TypeId;

	public static readonly MetaProperty LeftMarginProperty = MetaProperty.Register(0, "LeftMargin", typeof(double), MetaTypeId);

	public static readonly MetaProperty RightMarginProperty = MetaProperty.Register(1, "RightMargin", typeof(double), MetaTypeId);

	public static readonly MetaProperty TopMarginProperty = MetaProperty.Register(2, "TopMargin", typeof(double), MetaTypeId);

	public static readonly MetaProperty BottomMarginProperty = MetaProperty.Register(3, "BottomMargin", typeof(double), MetaTypeId);

	public static readonly MetaProperty VerticalAlignProperty = MetaProperty.Register(4, "VerticalAlign", typeof(byte), MetaTypeId);

	public static readonly MetaProperty TextBackgroundProperty = MetaProperty.Register(5, "TextBkgnd", typeof(Color), MetaTypeId);

	public static readonly MetaProperty DefaultTabStopProperty = MetaProperty.Register(6, "DefaultTabStop", typeof(double), MetaTypeId);

	public static readonly MetaProperty TextDirectionProperty = MetaProperty.Register(10, "TextDirection", typeof(byte), MetaTypeId);

	public static readonly MetaProperty TextBackgroundTransparencyProperty = MetaProperty.Register(11, "TextBkgndTrans", typeof(double), MetaTypeId);

	public double LeftMargin
	{
		get
		{
			return GetDoubleValue(LeftMarginProperty);
		}
		set
		{
			SetValue(LeftMarginProperty, value);
		}
	}

	public double RightMargin
	{
		get
		{
			return GetDoubleValue(RightMarginProperty);
		}
		set
		{
			SetValue(RightMarginProperty, value);
		}
	}

	public double TopMargin
	{
		get
		{
			return GetDoubleValue(TopMarginProperty);
		}
		set
		{
			SetValue(TopMarginProperty, value);
		}
	}

	public double BottomMargin
	{
		get
		{
			return GetDoubleValue(BottomMarginProperty);
		}
		set
		{
			SetValue(BottomMarginProperty, value);
		}
	}

	public byte VerticalAlign
	{
		get
		{
			return GetByteValue(VerticalAlignProperty);
		}
		set
		{
			SetValue(VerticalAlignProperty, value);
		}
	}

	public Color TextBackground
	{
		get
		{
			return GetColorValue(TextBackgroundProperty);
		}
		set
		{
			SetValue(TextBackgroundProperty, value);
		}
	}

	public double DefaultTabStop
	{
		get
		{
			return GetDoubleValue(DefaultTabStopProperty);
		}
		set
		{
			SetValue(DefaultTabStopProperty, value);
		}
	}

	public byte TextDirection
	{
		get
		{
			return GetByteValue(TextDirectionProperty);
		}
		set
		{
			SetValue(TextDirectionProperty, value);
		}
	}

	public double TextBackgroundTransparency
	{
		get
		{
			return GetDoubleValue(TextBackgroundTransparencyProperty);
		}
		set
		{
			SetValue(TextBackgroundTransparencyProperty, value);
		}
	}

	internal TextBlockFormat(Entry entry)
		: base(entry)
	{
	}

	private static MetaObject CreateObject(Entry entry)
	{
		return new TextBlockFormat(entry);
	}
}
