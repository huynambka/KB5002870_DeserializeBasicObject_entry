namespace Microsoft.Office.Visio.Server.Model;

internal sealed class PageLayout : MetaObject
{
	public static readonly int MetaTypeId = MetaType.Register(typeof(PageLayout), -1, new TypeMetadata(CreateObject)).TypeId;

	public static readonly MetaProperty ResizePageProperty = MetaProperty.Register(0, "ResizePage", typeof(bool), MetaTypeId);

	public static readonly MetaProperty EnableGridProperty = MetaProperty.Register(1, "EnableGrid", typeof(bool), MetaTypeId);

	public static readonly MetaProperty DynamicsOffProperty = MetaProperty.Register(2, "DynamicsOff", typeof(bool), MetaTypeId);

	public static readonly MetaProperty CotrolAsInputProperty = MetaProperty.Register(3, "CtrlAsInput", typeof(bool), MetaTypeId);

	public static readonly MetaProperty AvoidPageBreaksProperty = MetaProperty.Register(4, "AvoidPageBreaks", typeof(bool), MetaTypeId);

	public static readonly MetaProperty PlaceStyleProperty = MetaProperty.Register(8, "PlaceStyle", typeof(byte), MetaTypeId);

	public static readonly MetaProperty RouteStyleProperty = MetaProperty.Register(9, "RouteStyle", typeof(byte), MetaTypeId);

	public static readonly MetaProperty PlaceDepthProperty = MetaProperty.Register(10, "PlaceDepth", typeof(byte), MetaTypeId);

	public static readonly MetaProperty PlowCodeProperty = MetaProperty.Register(11, "PlowCode", typeof(byte), MetaTypeId);

	public static readonly MetaProperty LineJumpCodeProperty = MetaProperty.Register(12, "LineJumpCode", typeof(byte), MetaTypeId);

	public static readonly MetaProperty LineJumpStyleProperty = MetaProperty.Register(13, "LineJumpStyle", typeof(byte), MetaTypeId);

	public static readonly MetaProperty PageLineJumpDirectionXProperty = MetaProperty.Register(14, "PageLineJumpDirX", typeof(byte), MetaTypeId);

	public static readonly MetaProperty PageLineJumpDirectionYProperty = MetaProperty.Register(15, "PageLineJumpDirY", typeof(byte), MetaTypeId);

	public static readonly MetaProperty LineToNodeXProperty = MetaProperty.Register(16, "LineToNodeX", typeof(double), MetaTypeId);

	public static readonly MetaProperty LineToNodeYProperty = MetaProperty.Register(17, "LineToNodeY", typeof(double), MetaTypeId);

	public static readonly MetaProperty BlockSizeXProperty = MetaProperty.Register(18, "BlockSizeX", typeof(double), MetaTypeId);

	public static readonly MetaProperty BlockSizeYProperty = MetaProperty.Register(19, "BlockSizeY", typeof(double), MetaTypeId);

	public static readonly MetaProperty AvenueSizeXProperty = MetaProperty.Register(20, "AvenueSizeX", typeof(double), MetaTypeId);

	public static readonly MetaProperty AvenueSizeYProperty = MetaProperty.Register(21, "AvenueSizeY", typeof(double), MetaTypeId);

	public static readonly MetaProperty LineToLineXProperty = MetaProperty.Register(22, "LineToLineX", typeof(double), MetaTypeId);

	public static readonly MetaProperty LineToLineYProperty = MetaProperty.Register(23, "LineToLineY", typeof(double), MetaTypeId);

	public static readonly MetaProperty LineJumpFactorXProperty = MetaProperty.Register(24, "LineJumpFactorX", typeof(double), MetaTypeId);

	public static readonly MetaProperty LineJumpFactorYProperty = MetaProperty.Register(25, "LineJumpFactorY", typeof(double), MetaTypeId);

	public static readonly MetaProperty LineAdjustFromProperty = MetaProperty.Register(26, "LineAdjustFrom", typeof(byte), MetaTypeId);

	public static readonly MetaProperty LineAdjustToProperty = MetaProperty.Register(27, "LineAdjustTo", typeof(byte), MetaTypeId);

	public static readonly MetaProperty PlaceFlipProperty = MetaProperty.Register(28, "PlaceFlip", typeof(byte), MetaTypeId);

	public static readonly MetaProperty LineRouteExtProperty = MetaProperty.Register(29, "LineRouteExt", typeof(byte), MetaTypeId);

	public static readonly MetaProperty PageShapeSplitProperty = MetaProperty.Register(30, "PageShapeSplit", typeof(byte), MetaTypeId);

	public bool ResizePage
	{
		get
		{
			return GetBooleanValue(ResizePageProperty);
		}
		set
		{
			SetValue(ResizePageProperty, value);
		}
	}

	public bool EnableGrid
	{
		get
		{
			return GetBooleanValue(EnableGridProperty);
		}
		set
		{
			SetValue(EnableGridProperty, value);
		}
	}

	public bool DynamicsOff
	{
		get
		{
			return GetBooleanValue(DynamicsOffProperty);
		}
		set
		{
			SetValue(DynamicsOffProperty, value);
		}
	}

	public bool CotrolAsInput
	{
		get
		{
			return GetBooleanValue(CotrolAsInputProperty);
		}
		set
		{
			SetValue(CotrolAsInputProperty, value);
		}
	}

	public bool AvoidPageBreaks
	{
		get
		{
			return GetBooleanValue(AvoidPageBreaksProperty);
		}
		set
		{
			SetValue(AvoidPageBreaksProperty, value);
		}
	}

	public byte PlaceStyle
	{
		get
		{
			return GetByteValue(PlaceStyleProperty);
		}
		set
		{
			SetValue(PlaceStyleProperty, value);
		}
	}

	public byte RouteStyle
	{
		get
		{
			return GetByteValue(RouteStyleProperty);
		}
		set
		{
			SetValue(RouteStyleProperty, value);
		}
	}

	public byte PlaceDepth
	{
		get
		{
			return GetByteValue(PlaceDepthProperty);
		}
		set
		{
			SetValue(PlaceDepthProperty, value);
		}
	}

	public byte PlowCode
	{
		get
		{
			return GetByteValue(PlowCodeProperty);
		}
		set
		{
			SetValue(PlowCodeProperty, value);
		}
	}

	public byte LineJumpCode
	{
		get
		{
			return GetByteValue(LineJumpCodeProperty);
		}
		set
		{
			SetValue(LineJumpCodeProperty, value);
		}
	}

	public byte LineJumpStyle
	{
		get
		{
			return GetByteValue(LineJumpStyleProperty);
		}
		set
		{
			SetValue(LineJumpStyleProperty, value);
		}
	}

	public byte PageLineJumpDirectionX
	{
		get
		{
			return GetByteValue(PageLineJumpDirectionXProperty);
		}
		set
		{
			SetValue(PageLineJumpDirectionXProperty, value);
		}
	}

	public byte PageLineJumpDirectionY
	{
		get
		{
			return GetByteValue(PageLineJumpDirectionYProperty);
		}
		set
		{
			SetValue(PageLineJumpDirectionYProperty, value);
		}
	}

	public double LineToNodeX
	{
		get
		{
			return GetDoubleValue(LineToNodeXProperty);
		}
		set
		{
			SetValue(LineToNodeXProperty, value);
		}
	}

	public double LineToNodeY
	{
		get
		{
			return GetDoubleValue(LineToNodeYProperty);
		}
		set
		{
			SetValue(LineToNodeYProperty, value);
		}
	}

	public double BlockSizeX
	{
		get
		{
			return GetDoubleValue(BlockSizeXProperty);
		}
		set
		{
			SetValue(BlockSizeXProperty, value);
		}
	}

	public double BlockSizeY
	{
		get
		{
			return GetDoubleValue(BlockSizeYProperty);
		}
		set
		{
			SetValue(BlockSizeYProperty, value);
		}
	}

	public double AvenueSizeX
	{
		get
		{
			return GetDoubleValue(AvenueSizeXProperty);
		}
		set
		{
			SetValue(AvenueSizeXProperty, value);
		}
	}

	public double AvenueSizeY
	{
		get
		{
			return GetDoubleValue(AvenueSizeYProperty);
		}
		set
		{
			SetValue(AvenueSizeYProperty, value);
		}
	}

	public double LineToLineX
	{
		get
		{
			return GetDoubleValue(LineToLineXProperty);
		}
		set
		{
			SetValue(LineToLineXProperty, value);
		}
	}

	public double LineToLineY
	{
		get
		{
			return GetDoubleValue(LineToLineYProperty);
		}
		set
		{
			SetValue(LineToLineYProperty, value);
		}
	}

	public double LineJumpFactorX
	{
		get
		{
			return GetDoubleValue(LineJumpFactorXProperty);
		}
		set
		{
			SetValue(LineJumpFactorXProperty, value);
		}
	}

	public double LineJumpFactorY
	{
		get
		{
			return GetDoubleValue(LineJumpFactorYProperty);
		}
		set
		{
			SetValue(LineJumpFactorYProperty, value);
		}
	}

	public byte LineAdjustFrom
	{
		get
		{
			return GetByteValue(LineAdjustFromProperty);
		}
		set
		{
			SetValue(LineAdjustFromProperty, value);
		}
	}

	public byte LineAdjustTo
	{
		get
		{
			return GetByteValue(LineAdjustToProperty);
		}
		set
		{
			SetValue(LineAdjustToProperty, value);
		}
	}

	public byte PlaceFlip
	{
		get
		{
			return GetByteValue(PlaceFlipProperty);
		}
		set
		{
			SetValue(PlaceFlipProperty, value);
		}
	}

	public byte LineRouteExt
	{
		get
		{
			return GetByteValue(LineRouteExtProperty);
		}
		set
		{
			SetValue(LineRouteExtProperty, value);
		}
	}

	public byte PageShapeSplit
	{
		get
		{
			return GetByteValue(PageShapeSplitProperty);
		}
		set
		{
			SetValue(PageShapeSplitProperty, value);
		}
	}

	internal PageLayout(Entry entry)
		: base(entry)
	{
	}

	private static MetaObject CreateObject(Entry entry)
	{
		return new PageLayout(entry);
	}
}
