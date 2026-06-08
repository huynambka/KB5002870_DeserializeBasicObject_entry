namespace Microsoft.Office.Visio.Server.Model;

internal sealed class FillFormat : MetaObject
{
	public static readonly int MetaTypeId = MetaType.Register(typeof(FillFormat), -1, new TypeMetadata(CreateObject)).TypeId;

	public static readonly MetaProperty ForegroundColorProperty = MetaProperty.Register(0, "FillForegnd", typeof(Color), MetaTypeId);

	public static readonly MetaProperty BackgroundColorProperty = MetaProperty.Register(1, "FillBkgnd", typeof(Color), MetaTypeId);

	public static readonly MetaProperty FillPatternProperty = MetaProperty.Register(2, "FillPattern", typeof(byte), MetaTypeId);

	public static readonly MetaProperty ShadowColorProperty = MetaProperty.Register(3, "ShdwForegnd", typeof(Color), MetaTypeId);

	public static readonly MetaProperty ShadowPatternProperty = MetaProperty.Register(5, "ShdwPattern", typeof(byte), MetaTypeId);

	public static readonly MetaProperty ForegroundTransparencyProperty = MetaProperty.Register(6, "FillForegndTrans", typeof(double), MetaTypeId);

	public static readonly MetaProperty BackgroundTransparencyProperty = MetaProperty.Register(7, "FillBkgndTrans", typeof(double), MetaTypeId);

	public static readonly MetaProperty ShadowColorTransparencyProperty = MetaProperty.Register(8, "ShdwForegndTrans", typeof(double), MetaTypeId);

	public static readonly MetaProperty ShadowTypeProperty = MetaProperty.Register(10, "ShapeShdwType", typeof(byte), MetaTypeId);

	public static readonly MetaProperty ShadowOffsetXProperty = MetaProperty.Register(11, "ShapeShdwOffsetX", typeof(double), MetaTypeId);

	public static readonly MetaProperty ShadowOffsetYProperty = MetaProperty.Register(12, "ShapeShdwOffsetY", typeof(double), MetaTypeId);

	public static readonly MetaProperty ShadowObliqueAngleProperty = MetaProperty.Register(13, "ShapeShdwObliqueAngle", typeof(double), MetaTypeId, new PropertyMetadata(new Numeric(0.0, UnitCode.AngDFT)));

	public static readonly MetaProperty ShadowScaleProperty = MetaProperty.Register(14, "ShapeShdwScaleFactor", typeof(double), MetaTypeId);

	public static readonly MetaProperty ShadowBlurProperty = MetaProperty.Register(15, "ShapeShdwBlur", typeof(double), MetaTypeId);

	public static readonly MetaProperty ShadowShowProperty = MetaProperty.Register(16, "ShapeShdwShow", typeof(byte), MetaTypeId);

	public Color ForegroundColor
	{
		get
		{
			return GetColorValue(ForegroundColorProperty);
		}
		set
		{
			SetValue(ForegroundColorProperty, value);
		}
	}

	public Color BackgroundColor
	{
		get
		{
			return GetColorValue(BackgroundColorProperty);
		}
		set
		{
			SetValue(BackgroundColorProperty, value);
		}
	}

	public byte FillPattern
	{
		get
		{
			return GetByteValue(FillPatternProperty);
		}
		set
		{
			SetValue(FillPatternProperty, value);
		}
	}

	public Color ShadowColor
	{
		get
		{
			return GetColorValue(ShadowColorProperty);
		}
		set
		{
			SetValue(ShadowColorProperty, value);
		}
	}

	public byte ShadowPattern
	{
		get
		{
			return GetByteValue(ShadowPatternProperty);
		}
		set
		{
			SetValue(ShadowPatternProperty, value);
		}
	}

	public double ForegroundTransparency
	{
		get
		{
			return GetDoubleValue(ForegroundTransparencyProperty);
		}
		set
		{
			SetValue(ForegroundTransparencyProperty, value);
		}
	}

	public double BackgroundTransparency
	{
		get
		{
			return GetDoubleValue(BackgroundTransparencyProperty);
		}
		set
		{
			SetValue(BackgroundTransparencyProperty, value);
		}
	}

	public double ShadowColorTransparency
	{
		get
		{
			return GetDoubleValue(ShadowColorTransparencyProperty);
		}
		set
		{
			SetValue(ShadowColorTransparencyProperty, value);
		}
	}

	public byte ShadowType
	{
		get
		{
			return GetByteValue(ShadowTypeProperty);
		}
		set
		{
			SetValue(ShadowTypeProperty, value);
		}
	}

	public double ShadowOffsetX
	{
		get
		{
			return GetDoubleValue(ShadowOffsetXProperty);
		}
		set
		{
			SetValue(ShadowOffsetXProperty, value);
		}
	}

	public double ShadowOffsetY
	{
		get
		{
			return GetDoubleValue(ShadowOffsetYProperty);
		}
		set
		{
			SetValue(ShadowOffsetYProperty, value);
		}
	}

	public double ShadowObliqueAngle
	{
		get
		{
			return GetDoubleValue(ShadowObliqueAngleProperty);
		}
		set
		{
			SetValue(ShadowObliqueAngleProperty, value);
		}
	}

	public double ShadowScale
	{
		get
		{
			return GetDoubleValue(ShadowScaleProperty);
		}
		set
		{
			SetValue(ShadowScaleProperty, value);
		}
	}

	public double ShadowBlur
	{
		get
		{
			return GetDoubleValue(ShadowBlurProperty);
		}
		set
		{
			SetValue(ShadowBlurProperty, value);
		}
	}

	public byte ShadowShow
	{
		get
		{
			return GetByteValue(ShadowShowProperty);
		}
		set
		{
			SetValue(ShadowShowProperty, value);
		}
	}

	internal FillFormat(Entry entry)
		: base(entry)
	{
	}

	private static MetaObject CreateObject(Entry entry)
	{
		return new FillFormat(entry);
	}
}
