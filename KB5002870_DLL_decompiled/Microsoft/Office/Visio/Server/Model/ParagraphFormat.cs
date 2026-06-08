namespace Microsoft.Office.Visio.Server.Model;

internal sealed class ParagraphFormat : MetaObject
{
	public static readonly int MetaTypeId = MetaType.Register(typeof(ParagraphFormat), -1, new TypeMetadata(CreateObject)).TypeId;

	public static readonly MetaProperty IndentFirstProperty = MetaProperty.Register(0, "IndFirst", typeof(double), MetaTypeId);

	public static readonly MetaProperty IndentLeftProperty = MetaProperty.Register(1, "IndLeft", typeof(double), MetaTypeId);

	public static readonly MetaProperty IndentRightProperty = MetaProperty.Register(2, "IndRight", typeof(double), MetaTypeId);

	public static readonly MetaProperty LineSpacingProperty = MetaProperty.Register(3, "SpLine", typeof(double), MetaTypeId);

	public static readonly MetaProperty BeforeSpacingProperty = MetaProperty.Register(4, "SpBefore", typeof(double), MetaTypeId);

	public static readonly MetaProperty AfterSpacingProperty = MetaProperty.Register(5, "SpAfter", typeof(double), MetaTypeId);

	public static readonly MetaProperty HorizontalAlignProperty = MetaProperty.Register(6, "HorzAlign", typeof(byte), MetaTypeId);

	public static readonly MetaProperty BulletProperty = MetaProperty.Register(7, "Bullet", typeof(byte), MetaTypeId);

	public static readonly MetaProperty BulletStringProperty = MetaProperty.Register(8, "BulletStr", typeof(string), MetaTypeId);

	public static readonly MetaProperty BulletFontProperty = MetaProperty.Register(9, "BulletFont", typeof(string), MetaTypeId);

	public static readonly MetaProperty LocalizeBulletFontProperty = MetaProperty.Register(10, "LocalizeBulletFont", typeof(byte), MetaTypeId);

	public static readonly MetaProperty BulletFontSizeProperty = MetaProperty.Register(11, "BulletFontSize", typeof(double), MetaTypeId);

	public static readonly MetaProperty TextPositionAfterBulletProperty = MetaProperty.Register(12, "TextPosAfterBullet", typeof(double), MetaTypeId);

	public static readonly MetaProperty FlagsProperty = MetaProperty.Register(13, "Flags", typeof(byte), MetaTypeId);

	public double IndentFirst
	{
		get
		{
			return GetDoubleValue(IndentFirstProperty);
		}
		set
		{
			SetValue(IndentFirstProperty, value);
		}
	}

	public double IndentLeft
	{
		get
		{
			return GetDoubleValue(IndentLeftProperty);
		}
		set
		{
			SetValue(IndentLeftProperty, value);
		}
	}

	public double IndentRight
	{
		get
		{
			return GetDoubleValue(IndentRightProperty);
		}
		set
		{
			SetValue(IndentRightProperty, value);
		}
	}

	public double LineSpacing
	{
		get
		{
			return GetDoubleValue(LineSpacingProperty);
		}
		set
		{
			SetValue(LineSpacingProperty, value);
		}
	}

	public double AfterSpacing
	{
		get
		{
			return GetDoubleValue(AfterSpacingProperty);
		}
		set
		{
			SetValue(AfterSpacingProperty, value);
		}
	}

	public double BeforeSpacing
	{
		get
		{
			return GetDoubleValue(BeforeSpacingProperty);
		}
		set
		{
			SetValue(BeforeSpacingProperty, value);
		}
	}

	public byte HorizontalAlign
	{
		get
		{
			return GetByteValue(HorizontalAlignProperty);
		}
		set
		{
			SetValue(HorizontalAlignProperty, value);
		}
	}

	public byte Bullet
	{
		get
		{
			return GetByteValue(BulletProperty);
		}
		set
		{
			SetValue(BulletProperty, value);
		}
	}

	public string BulletString
	{
		get
		{
			return (string)GetValue(BulletStringProperty);
		}
		set
		{
			SetValue(BulletStringProperty, value);
		}
	}

	public string BulletFont
	{
		get
		{
			return (string)GetValue(BulletFontProperty);
		}
		set
		{
			SetValue(BulletFontProperty, value);
		}
	}

	public byte LocalizeBulletFont
	{
		get
		{
			return GetByteValue(LocalizeBulletFontProperty);
		}
		set
		{
			SetValue(LocalizeBulletFontProperty, value);
		}
	}

	public double BulletFontSize
	{
		get
		{
			return GetDoubleValue(BulletFontSizeProperty);
		}
		set
		{
			SetValue(BulletFontSizeProperty, value);
		}
	}

	public double TextPositionAfterBullet
	{
		get
		{
			return GetDoubleValue(TextPositionAfterBulletProperty);
		}
		set
		{
			SetValue(TextPositionAfterBulletProperty, value);
		}
	}

	public byte Flags
	{
		get
		{
			return GetByteValue(FlagsProperty);
		}
		set
		{
			SetValue(FlagsProperty, value);
		}
	}

	internal ParagraphFormat(Entry entry)
		: base(entry)
	{
	}

	private static MetaObject CreateObject(Entry entry)
	{
		return new ParagraphFormat(entry);
	}
}
