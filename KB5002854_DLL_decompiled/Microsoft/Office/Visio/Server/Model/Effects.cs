namespace Microsoft.Office.Visio.Server.Model;

internal sealed class Effects : MetaObject
{
	public static readonly int MetaTypeId = MetaType.Register(typeof(Effects), -1, new TypeMetadata(CreateObject)).TypeId;

	public static readonly MetaProperty ReflectionTransparencyProperty = MetaProperty.Register(0, "ReflectionTrans", typeof(double), MetaTypeId);

	public static readonly MetaProperty ReflectionSizeProperty = MetaProperty.Register(1, "ReflectionSize", typeof(double), MetaTypeId);

	public static readonly MetaProperty ReflectionDistanceProperty = MetaProperty.Register(2, "ReflectionDist", typeof(double), MetaTypeId);

	public static readonly MetaProperty ReflectionBlurProperty = MetaProperty.Register(3, "ReflectionBlur", typeof(double), MetaTypeId);

	public static readonly MetaProperty GlowColorProperty = MetaProperty.Register(4, "GlowColor", typeof(Color), MetaTypeId);

	public static readonly MetaProperty GlowColorTransparencyProperty = MetaProperty.Register(5, "GlowColorTrans", typeof(double), MetaTypeId);

	public static readonly MetaProperty GlowSizeProperty = MetaProperty.Register(6, "GlowSize", typeof(double), MetaTypeId);

	public static readonly MetaProperty SoftEdgesSizeProperty = MetaProperty.Register(7, "SoftEdgesSize", typeof(double), MetaTypeId);

	public static readonly MetaProperty SketchSeedProperty = MetaProperty.Register(8, "SketchSeed", typeof(int), MetaTypeId);

	public static readonly MetaProperty SketchEnabledProperty = MetaProperty.Register(9, "SketchEnabled", typeof(bool), MetaTypeId);

	public static readonly MetaProperty SketchAmountProperty = MetaProperty.Register(10, "SketchAmount", typeof(int), MetaTypeId);

	public static readonly MetaProperty SketchLineWeightProperty = MetaProperty.Register(11, "SketchLineWeight", typeof(double), MetaTypeId);

	public static readonly MetaProperty SketchLineChangeProperty = MetaProperty.Register(12, "SketchLineChange", typeof(double), MetaTypeId);

	public static readonly MetaProperty SketchFillChangeProperty = MetaProperty.Register(13, "SketchFillChange", typeof(double), MetaTypeId);

	public double ReflectionTransparency
	{
		get
		{
			return GetDoubleValue(ReflectionTransparencyProperty);
		}
		set
		{
			SetValue(ReflectionTransparencyProperty, value);
		}
	}

	public double ReflectionDistance
	{
		get
		{
			return GetDoubleValue(ReflectionDistanceProperty);
		}
		set
		{
			SetValue(ReflectionDistanceProperty, value);
		}
	}

	public double ReflectionSize
	{
		get
		{
			return GetDoubleValue(ReflectionSizeProperty);
		}
		set
		{
			SetValue(ReflectionSizeProperty, value);
		}
	}

	public double ReflectionBlur
	{
		get
		{
			return GetDoubleValue(ReflectionBlurProperty);
		}
		set
		{
			SetValue(ReflectionBlurProperty, value);
		}
	}

	public Color GlowColor
	{
		get
		{
			return GetColorValue(GlowColorProperty);
		}
		set
		{
			SetValue(GlowColorProperty, value);
		}
	}

	public double GlowColorTransparency
	{
		get
		{
			return GetDoubleValue(GlowColorTransparencyProperty);
		}
		set
		{
			SetValue(GlowColorTransparencyProperty, value);
		}
	}

	public double GlowSize
	{
		get
		{
			return GetDoubleValue(GlowSizeProperty);
		}
		set
		{
			SetValue(GlowSizeProperty, value);
		}
	}

	public double SoftEdgesSize
	{
		get
		{
			return GetDoubleValue(SoftEdgesSizeProperty);
		}
		set
		{
			SetValue(SoftEdgesSizeProperty, value);
		}
	}

	public int SketchSeed
	{
		get
		{
			return GetInt32Value(SketchSeedProperty);
		}
		set
		{
			SetValue(SketchSeedProperty, value);
		}
	}

	public bool SketchEnabled
	{
		get
		{
			return GetBooleanValue(SketchEnabledProperty);
		}
		set
		{
			SetValue(SketchEnabledProperty, value);
		}
	}

	public int SketchAmount
	{
		get
		{
			return GetInt32Value(SketchAmountProperty);
		}
		set
		{
			SetValue(SketchAmountProperty, value);
		}
	}

	public double SketchLineWeight
	{
		get
		{
			return GetDoubleValue(SketchLineWeightProperty);
		}
		set
		{
			SetValue(SketchLineWeightProperty, value);
		}
	}

	public double SketchLineChange
	{
		get
		{
			return GetDoubleValue(SketchLineChangeProperty);
		}
		set
		{
			SetValue(SketchLineChangeProperty, value);
		}
	}

	public double SketchFillChange
	{
		get
		{
			return GetDoubleValue(SketchFillChangeProperty);
		}
		set
		{
			SetValue(SketchFillChangeProperty, value);
		}
	}

	internal Effects(Entry entry)
		: base(entry)
	{
	}

	private static MetaObject CreateObject(Entry entry)
	{
		return new Effects(entry);
	}
}
