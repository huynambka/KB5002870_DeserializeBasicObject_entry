namespace Microsoft.Office.Visio.Server.Model;

internal sealed class ShapeLayout : MetaObject
{
	public static readonly int MetaTypeId = MetaType.Register(typeof(ShapeLayout), -1, new TypeMetadata(CreateObject)).TypeId;

	public static readonly MetaProperty PermeableXProperty = MetaProperty.Register(0, "ShapePermeableX", typeof(bool), MetaTypeId);

	public static readonly MetaProperty PermeableYProperty = MetaProperty.Register(1, "ShapePermeableY", typeof(bool), MetaTypeId);

	public static readonly MetaProperty ShapePermeablePlaceProperty = MetaProperty.Register(2, "ShapePermeablePlace", typeof(bool), MetaTypeId);

	public static readonly MetaProperty RelationshipsProperty = MetaProperty.Register(3, "Relationships", typeof(string), MetaTypeId);

	public static readonly MetaProperty ShapeFixedCodeProperty = MetaProperty.Register(8, "ShapeFixedCode", typeof(byte), MetaTypeId);

	public static readonly MetaProperty ShapePlowCodeProperty = MetaProperty.Register(9, "ShapePlowCode", typeof(byte), MetaTypeId);

	public static readonly MetaProperty ShapeRouteStyleProperty = MetaProperty.Register(10, "ShapeRouteStyle", typeof(byte), MetaTypeId);

	public static readonly MetaProperty ShapePlaceStyleProperty = MetaProperty.Register(11, "ShapePlaceStyle", typeof(byte), MetaTypeId);

	public static readonly MetaProperty ConnectorFixedCodeProperty = MetaProperty.Register(12, "ConFixedCode", typeof(byte), MetaTypeId);

	public static readonly MetaProperty ConnectorLineJumpCodeProperty = MetaProperty.Register(13, "ConLineJumpCode", typeof(byte), MetaTypeId);

	public static readonly MetaProperty ConnectorLineJumpStyleProperty = MetaProperty.Register(14, "ConLineJumpStyle", typeof(byte), MetaTypeId);

	public static readonly MetaProperty ConnectorLineJumpDirXProperty = MetaProperty.Register(16, "ConLineJumpDirX", typeof(byte), MetaTypeId);

	public static readonly MetaProperty ConnectorLineJumpDirYProperty = MetaProperty.Register(17, "ConLineJumpDirY", typeof(byte), MetaTypeId);

	public static readonly MetaProperty ShapePlaceFlipProperty = MetaProperty.Register(18, "ShapePlaceFlip", typeof(byte), MetaTypeId);

	public static readonly MetaProperty ConnectorLineRouteExtProperty = MetaProperty.Register(19, "ConLineRouteExt", typeof(byte), MetaTypeId);

	public static readonly MetaProperty ShapeSplitProperty = MetaProperty.Register(20, "ShapeSplit", typeof(byte), MetaTypeId);

	public static readonly MetaProperty ShapeSplittableProperty = MetaProperty.Register(21, "ShapeSplittable", typeof(byte), MetaTypeId);

	public static readonly MetaProperty DisplayLevelProperty = MetaProperty.Register(22, "DisplayLevel", typeof(int), MetaTypeId);

	public static readonly MetaProperty RelationshipChangedTriggerProperty = MetaProperty.Register(23, "RelChanged", typeof(bool), MetaTypeId);

	public static readonly MetaProperty CategoryChangedTriggerProperty = MetaProperty.Register(24, "CategoryChanged", typeof(bool), MetaTypeId);

	public bool PermeableX
	{
		get
		{
			return GetBooleanValue(PermeableXProperty);
		}
		set
		{
			SetValue(PermeableXProperty, value);
		}
	}

	public bool PermeableY
	{
		get
		{
			return GetBooleanValue(PermeableYProperty);
		}
		set
		{
			SetValue(PermeableYProperty, value);
		}
	}

	public bool ShapePermeablePlace
	{
		get
		{
			return GetBooleanValue(ShapePermeablePlaceProperty);
		}
		set
		{
			SetValue(ShapePermeablePlaceProperty, value);
		}
	}

	public string Relationships
	{
		get
		{
			return (string)GetValue(RelationshipsProperty);
		}
		set
		{
			SetValue(RelationshipsProperty, value);
		}
	}

	public byte ShapeFixedCode
	{
		get
		{
			return GetByteValue(ShapeFixedCodeProperty);
		}
		set
		{
			SetValue(ShapeFixedCodeProperty, value);
		}
	}

	public byte ShapePlowCode
	{
		get
		{
			return GetByteValue(ShapePlowCodeProperty);
		}
		set
		{
			SetValue(ShapePlowCodeProperty, value);
		}
	}

	public byte ShapeRouteStyle
	{
		get
		{
			return GetByteValue(ShapeRouteStyleProperty);
		}
		set
		{
			SetValue(ShapeRouteStyleProperty, value);
		}
	}

	public byte ShapePlaceStyle
	{
		get
		{
			return GetByteValue(ShapePlaceStyleProperty);
		}
		set
		{
			SetValue(ShapePlaceStyleProperty, value);
		}
	}

	public byte ConnectorFixedCode
	{
		get
		{
			return GetByteValue(ConnectorFixedCodeProperty);
		}
		set
		{
			SetValue(ConnectorFixedCodeProperty, value);
		}
	}

	public byte ConnectorLineJumpCode
	{
		get
		{
			return GetByteValue(ConnectorLineJumpCodeProperty);
		}
		set
		{
			SetValue(ConnectorLineJumpCodeProperty, value);
		}
	}

	public byte ConnectorLineJumpStyle
	{
		get
		{
			return GetByteValue(ConnectorLineJumpStyleProperty);
		}
		set
		{
			SetValue(ConnectorLineJumpStyleProperty, value);
		}
	}

	public byte ConnectorLineJumpDirX
	{
		get
		{
			return GetByteValue(ConnectorLineJumpDirXProperty);
		}
		set
		{
			SetValue(ConnectorLineJumpDirXProperty, value);
		}
	}

	public byte ConnectorLineJumpDirY
	{
		get
		{
			return GetByteValue(ConnectorLineJumpDirYProperty);
		}
		set
		{
			SetValue(ConnectorLineJumpDirYProperty, value);
		}
	}

	public byte ShapePlaceFlip
	{
		get
		{
			return GetByteValue(ShapePlaceFlipProperty);
		}
		set
		{
			SetValue(ShapePlaceFlipProperty, value);
		}
	}

	public byte ConnectorLineRouteExt
	{
		get
		{
			return GetByteValue(ConnectorLineRouteExtProperty);
		}
		set
		{
			SetValue(ConnectorLineRouteExtProperty, value);
		}
	}

	public byte ShapeSplit
	{
		get
		{
			return GetByteValue(ShapeSplitProperty);
		}
		set
		{
			SetValue(ShapeSplitProperty, value);
		}
	}

	public byte ShapeSplittable
	{
		get
		{
			return GetByteValue(ShapeSplittableProperty);
		}
		set
		{
			SetValue(ShapeSplittableProperty, value);
		}
	}

	public int DisplayLevel
	{
		get
		{
			return GetInt32Value(DisplayLevelProperty);
		}
		set
		{
			SetValue(DisplayLevelProperty, value);
		}
	}

	internal ShapeLayout(Entry entry)
		: base(entry)
	{
	}

	private static MetaObject CreateObject(Entry entry)
	{
		return new ShapeLayout(entry);
	}
}
