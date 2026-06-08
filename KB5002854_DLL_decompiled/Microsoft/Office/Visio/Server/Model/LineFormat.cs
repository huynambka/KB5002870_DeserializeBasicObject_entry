namespace Microsoft.Office.Visio.Server.Model;

internal sealed class LineFormat : MetaObject
{
	public static readonly int MetaTypeId = MetaType.Register(typeof(LineFormat), -1, new TypeMetadata(CreateObject)).TypeId;

	public static readonly MetaProperty WeightProperty = MetaProperty.Register(0, "LineWeight", typeof(double), MetaTypeId);

	public static readonly MetaProperty ColorProperty = MetaProperty.Register(1, "LineColor", typeof(Color), MetaTypeId);

	public static readonly MetaProperty PatternProperty = MetaProperty.Register(2, "LinePattern", typeof(byte), MetaTypeId);

	public static readonly MetaProperty RoundingProperty = MetaProperty.Register(3, "Rounding", typeof(double), MetaTypeId);

	public static readonly MetaProperty EndArrowSizeProperty = MetaProperty.Register(4, "EndArrowSize", typeof(byte), MetaTypeId);

	public static readonly MetaProperty BeginArrowProperty = MetaProperty.Register(5, "BeginArrow", typeof(byte), MetaTypeId);

	public static readonly MetaProperty EndArrowProperty = MetaProperty.Register(6, "EndArrow", typeof(byte), MetaTypeId);

	public static readonly MetaProperty LineCapProperty = MetaProperty.Register(7, "LineCap", typeof(byte), MetaTypeId);

	public static readonly MetaProperty BeginArrowSizeProperty = MetaProperty.Register(8, "BeginArrowSize", typeof(byte), MetaTypeId);

	public static readonly MetaProperty ColorTransparencyProperty = MetaProperty.Register(9, "LineColorTrans", typeof(double), MetaTypeId, new PropertyMetadata(new Numeric(0.0, UnitCode.Percent)));

	public static readonly MetaProperty CompoundTypeProperty = MetaProperty.Register(10, "CompoundType", typeof(byte), MetaTypeId);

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

	public double Weight
	{
		get
		{
			return GetDoubleValue(WeightProperty);
		}
		set
		{
			SetValue(WeightProperty, value);
		}
	}

	public byte Pattern
	{
		get
		{
			return GetByteValue(PatternProperty);
		}
		set
		{
			SetValue(PatternProperty, value);
		}
	}

	public byte LineCap
	{
		get
		{
			return GetByteValue(LineCapProperty);
		}
		set
		{
			SetValue(LineCapProperty, value);
		}
	}

	public byte BeginArrow
	{
		get
		{
			return GetByteValue(BeginArrowProperty);
		}
		set
		{
			SetValue(BeginArrowProperty, value);
		}
	}

	public byte BeginArrowSize
	{
		get
		{
			return GetByteValue(BeginArrowSizeProperty);
		}
		set
		{
			SetValue(BeginArrowSizeProperty, value);
		}
	}

	public byte EndArrow
	{
		get
		{
			return GetByteValue(EndArrowProperty);
		}
		set
		{
			SetValue(EndArrowProperty, value);
		}
	}

	public byte EndArrowSize
	{
		get
		{
			return GetByteValue(EndArrowSizeProperty);
		}
		set
		{
			SetValue(EndArrowSizeProperty, value);
		}
	}

	public double ColorTransparency
	{
		get
		{
			return GetDoubleValue(ColorTransparencyProperty);
		}
		set
		{
			SetValue(ColorTransparencyProperty, value);
		}
	}

	public double Rounding
	{
		get
		{
			return GetDoubleValue(RoundingProperty);
		}
		set
		{
			SetValue(RoundingProperty, value);
		}
	}

	public byte CompoundType
	{
		get
		{
			return GetByteValue(CompoundTypeProperty);
		}
		set
		{
			SetValue(CompoundTypeProperty, value);
		}
	}

	internal LineFormat(Entry entry)
		: base(entry)
	{
	}

	private static MetaObject CreateObject(Entry entry)
	{
		return new LineFormat(entry);
	}
}
