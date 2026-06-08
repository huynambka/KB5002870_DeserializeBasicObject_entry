namespace Microsoft.Office.Visio.Server.Model;

internal sealed class Bevel : MetaObject
{
	public static readonly int MetaTypeId = MetaType.Register(typeof(Bevel), -1, new TypeMetadata(CreateObject)).TypeId;

	public static readonly MetaProperty TopTypeProperty = MetaProperty.Register(0, "BevelTopType", typeof(byte), MetaTypeId);

	public static readonly MetaProperty TopWidthProperty = MetaProperty.Register(1, "BevelTopWidth", typeof(double), MetaTypeId);

	public static readonly MetaProperty TopHeightProperty = MetaProperty.Register(2, "BevelTopHeight", typeof(double), MetaTypeId);

	public static readonly MetaProperty BottomTypeProperty = MetaProperty.Register(3, "BevelBottomType", typeof(byte), MetaTypeId);

	public static readonly MetaProperty BottomWidthProperty = MetaProperty.Register(4, "BevelBottomWidth", typeof(double), MetaTypeId);

	public static readonly MetaProperty BottomHeightProperty = MetaProperty.Register(5, "BevelBottomHeight", typeof(double), MetaTypeId);

	public static readonly MetaProperty DepthColorProperty = MetaProperty.Register(6, "BevelDepthColor", typeof(Color), MetaTypeId);

	public static readonly MetaProperty DepthSizeProperty = MetaProperty.Register(7, "BevelDepthSize", typeof(double), MetaTypeId);

	public static readonly MetaProperty ContourColorProperty = MetaProperty.Register(8, "BevelContourColor", typeof(Color), MetaTypeId);

	public static readonly MetaProperty ContourSizeProperty = MetaProperty.Register(9, "BevelContourSize", typeof(double), MetaTypeId);

	public static readonly MetaProperty MaterialTypeProperty = MetaProperty.Register(10, "BevelMaterialType", typeof(byte), MetaTypeId);

	public static readonly MetaProperty LightingTypeProperty = MetaProperty.Register(11, "BevelLightingType", typeof(byte), MetaTypeId);

	public static readonly MetaProperty LightingAngleProperty = MetaProperty.Register(12, "BevelLightingAngle", typeof(double), MetaTypeId, new PropertyMetadata(new Numeric(0.0, UnitCode.AngDFT)));

	public byte TopType
	{
		get
		{
			return GetByteValue(TopTypeProperty);
		}
		set
		{
			SetValue(TopTypeProperty, value);
		}
	}

	public double TopWidth
	{
		get
		{
			return GetDoubleValue(TopWidthProperty);
		}
		set
		{
			SetValue(TopWidthProperty, value);
		}
	}

	public double TopHeight
	{
		get
		{
			return GetDoubleValue(TopHeightProperty);
		}
		set
		{
			SetValue(TopHeightProperty, value);
		}
	}

	public byte BottomType
	{
		get
		{
			return GetByteValue(BottomTypeProperty);
		}
		set
		{
			SetValue(BottomTypeProperty, value);
		}
	}

	public double BottomWidth
	{
		get
		{
			return GetDoubleValue(BottomWidthProperty);
		}
		set
		{
			SetValue(BottomWidthProperty, value);
		}
	}

	public double BottomHeight
	{
		get
		{
			return GetDoubleValue(BottomHeightProperty);
		}
		set
		{
			SetValue(BottomHeightProperty, value);
		}
	}

	public Color DepthColor
	{
		get
		{
			return GetColorValue(DepthColorProperty);
		}
		set
		{
			SetValue(DepthColorProperty, value);
		}
	}

	public double DepthSize
	{
		get
		{
			return GetDoubleValue(DepthSizeProperty);
		}
		set
		{
			SetValue(DepthSizeProperty, value);
		}
	}

	public Color ContourColor
	{
		get
		{
			return GetColorValue(ContourColorProperty);
		}
		set
		{
			SetValue(ContourColorProperty, value);
		}
	}

	public double ContourSize
	{
		get
		{
			return GetDoubleValue(ContourSizeProperty);
		}
		set
		{
			SetValue(ContourSizeProperty, value);
		}
	}

	public byte MaterialType
	{
		get
		{
			return GetByteValue(MaterialTypeProperty);
		}
		set
		{
			SetValue(MaterialTypeProperty, value);
		}
	}

	public byte LightingType
	{
		get
		{
			return GetByteValue(LightingTypeProperty);
		}
		set
		{
			SetValue(LightingTypeProperty, value);
		}
	}

	public double LightingAngle
	{
		get
		{
			return GetDoubleValue(LightingAngleProperty);
		}
		set
		{
			SetValue(LightingAngleProperty, value);
		}
	}

	internal Bevel(Entry entry)
		: base(entry)
	{
	}

	private static MetaObject CreateObject(Entry entry)
	{
		return new Bevel(entry);
	}
}
