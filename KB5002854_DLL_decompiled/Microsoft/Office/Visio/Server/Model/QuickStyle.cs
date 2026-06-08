namespace Microsoft.Office.Visio.Server.Model;

internal sealed class QuickStyle : MetaObject
{
	public static readonly int MetaTypeId = MetaType.Register(typeof(QuickStyle), -1, new TypeMetadata(CreateObject)).TypeId;

	public static readonly MetaProperty LineColorProperty = MetaProperty.Register(0, "QuickStyleLineColor", typeof(byte), MetaTypeId);

	public static readonly MetaProperty FillColorProperty = MetaProperty.Register(1, "QuickStyleFillColor", typeof(byte), MetaTypeId);

	public static readonly MetaProperty ShadowColorProperty = MetaProperty.Register(2, "QuickStyleShadowColor", typeof(byte), MetaTypeId);

	public static readonly MetaProperty FontColorProperty = MetaProperty.Register(3, "QuickStyleFontColor", typeof(byte), MetaTypeId);

	public static readonly MetaProperty LineMatrixProperty = MetaProperty.Register(4, "QuickStyleLineMatrix", typeof(byte), MetaTypeId);

	public static readonly MetaProperty FillMatrixProperty = MetaProperty.Register(5, "QuickStyleFillMatrix", typeof(byte), MetaTypeId);

	public static readonly MetaProperty EffectsMatrixProperty = MetaProperty.Register(6, "QuickStyleEffectsMatrix", typeof(byte), MetaTypeId);

	public static readonly MetaProperty FontMatrixProperty = MetaProperty.Register(7, "QuickStyleFontMatrix", typeof(byte), MetaTypeId);

	public static readonly MetaProperty TypeCodeProperty = MetaProperty.Register(8, "QuickStyleType", typeof(byte), MetaTypeId);

	public static readonly MetaProperty VariationProperty = MetaProperty.Register(9, "QuickStyleVariation", typeof(byte), MetaTypeId);

	public byte LineColor
	{
		get
		{
			return GetByteValue(LineColorProperty);
		}
		set
		{
			SetValue(LineColorProperty, value);
		}
	}

	public byte FillColor
	{
		get
		{
			return GetByteValue(FillColorProperty);
		}
		set
		{
			SetValue(FillColorProperty, value);
		}
	}

	public byte ShadowColor
	{
		get
		{
			return GetByteValue(ShadowColorProperty);
		}
		set
		{
			SetValue(ShadowColorProperty, value);
		}
	}

	public byte FontColor
	{
		get
		{
			return GetByteValue(FontColorProperty);
		}
		set
		{
			SetValue(FontColorProperty, value);
		}
	}

	public byte LineMatrix
	{
		get
		{
			return GetByteValue(LineMatrixProperty);
		}
		set
		{
			SetValue(LineMatrixProperty, value);
		}
	}

	public byte FillMatrix
	{
		get
		{
			return GetByteValue(FillMatrixProperty);
		}
		set
		{
			SetValue(FillMatrixProperty, value);
		}
	}

	public byte EffectsMatrix
	{
		get
		{
			return GetByteValue(EffectsMatrixProperty);
		}
		set
		{
			SetValue(EffectsMatrixProperty, value);
		}
	}

	public byte FontMatrix
	{
		get
		{
			return GetByteValue(FontMatrixProperty);
		}
		set
		{
			SetValue(FontMatrixProperty, value);
		}
	}

	public byte TypeCode
	{
		get
		{
			return GetByteValue(TypeCodeProperty);
		}
		set
		{
			SetValue(TypeCodeProperty, value);
		}
	}

	public byte Variation
	{
		get
		{
			return GetByteValue(VariationProperty);
		}
		set
		{
			SetValue(VariationProperty, value);
		}
	}

	private QuickStyle(Entry entry)
		: base(entry)
	{
	}

	private static MetaObject CreateObject(Entry entry)
	{
		return new QuickStyle(entry);
	}
}
