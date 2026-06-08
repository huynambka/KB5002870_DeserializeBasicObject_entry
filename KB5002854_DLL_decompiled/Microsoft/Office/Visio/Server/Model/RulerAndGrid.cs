namespace Microsoft.Office.Visio.Server.Model;

internal sealed class RulerAndGrid : MetaObject
{
	public static readonly int MetaTypeId = MetaType.Register(typeof(RulerAndGrid), -1, new TypeMetadata(CreateObject)).TypeId;

	public static readonly MetaProperty XRulerDensityProperty = MetaProperty.Register(0, "XRulerDensity", typeof(byte), MetaTypeId);

	public static readonly MetaProperty YRulerDensityProperty = MetaProperty.Register(1, "YRulerDensity", typeof(byte), MetaTypeId);

	public static readonly MetaProperty XRulerOriginProperty = MetaProperty.Register(4, "XRulerOrigin", typeof(double), MetaTypeId);

	public static readonly MetaProperty YRulerOriginProperty = MetaProperty.Register(5, "YRulerOrigin", typeof(double), MetaTypeId);

	public static readonly MetaProperty XGridDensityProperty = MetaProperty.Register(6, "XGridDensity", typeof(byte), MetaTypeId);

	public static readonly MetaProperty YGridDensityProperty = MetaProperty.Register(7, "YGridDensity", typeof(byte), MetaTypeId);

	public static readonly MetaProperty XGridSpacingProperty = MetaProperty.Register(8, "XGridSpacing", typeof(double), MetaTypeId);

	public static readonly MetaProperty YGridSpacingProperty = MetaProperty.Register(9, "YGridSpacing", typeof(double), MetaTypeId);

	public static readonly MetaProperty XGridOriginProperty = MetaProperty.Register(10, "XGridOrigin", typeof(double), MetaTypeId);

	public static readonly MetaProperty YGridOriginProperty = MetaProperty.Register(11, "YGridOrigin", typeof(double), MetaTypeId);

	public byte XRulerDensity
	{
		get
		{
			return GetByteValue(XRulerDensityProperty);
		}
		set
		{
			SetValue(XRulerDensityProperty, value);
		}
	}

	public byte YRulerDensity
	{
		get
		{
			return GetByteValue(YRulerDensityProperty);
		}
		set
		{
			SetValue(YRulerDensityProperty, value);
		}
	}

	public double XRulerOrigin
	{
		get
		{
			return GetDoubleValue(XRulerOriginProperty);
		}
		set
		{
			SetValue(XRulerOriginProperty, value);
		}
	}

	public double YRulerOrigin
	{
		get
		{
			return GetDoubleValue(YRulerOriginProperty);
		}
		set
		{
			SetValue(YRulerOriginProperty, value);
		}
	}

	public byte XGridDensity
	{
		get
		{
			return GetByteValue(XGridDensityProperty);
		}
		set
		{
			SetValue(XGridDensityProperty, value);
		}
	}

	public byte YGridDensity
	{
		get
		{
			return GetByteValue(YGridDensityProperty);
		}
		set
		{
			SetValue(YGridDensityProperty, value);
		}
	}

	public double XGridSpacing
	{
		get
		{
			return GetDoubleValue(XGridSpacingProperty);
		}
		set
		{
			SetValue(XGridSpacingProperty, value);
		}
	}

	public double YGridSpacing
	{
		get
		{
			return GetDoubleValue(YGridSpacingProperty);
		}
		set
		{
			SetValue(YGridSpacingProperty, value);
		}
	}

	public double XGridOrigin
	{
		get
		{
			return GetDoubleValue(XGridOriginProperty);
		}
		set
		{
			SetValue(XGridOriginProperty, value);
		}
	}

	public double YGridOrigin
	{
		get
		{
			return GetDoubleValue(YGridOriginProperty);
		}
		set
		{
			SetValue(YGridOriginProperty, value);
		}
	}

	internal RulerAndGrid(Entry entry)
		: base(entry)
	{
	}

	private static MetaObject CreateObject(Entry entry)
	{
		return new RulerAndGrid(entry);
	}
}
