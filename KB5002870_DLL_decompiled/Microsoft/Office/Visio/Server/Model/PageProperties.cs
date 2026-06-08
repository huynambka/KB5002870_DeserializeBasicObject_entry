namespace Microsoft.Office.Visio.Server.Model;

internal sealed class PageProperties : MetaObject
{
	public static readonly int MetaTypeId = MetaType.Register(typeof(PageProperties), -1, new TypeMetadata(CreateObject)).TypeId;

	public static readonly MetaProperty WidthProperty = MetaProperty.Register(0, "PageWidth", typeof(double), MetaTypeId, new PropertyMetadata(new Numeric(8.5, UnitCode.Inches)));

	public static readonly MetaProperty HeightProperty = MetaProperty.Register(1, "PageHeight", typeof(double), MetaTypeId, new PropertyMetadata(new Numeric(11.0, UnitCode.Inches)));

	public static readonly MetaProperty ShadowOffsetXProperty = MetaProperty.Register(2, "ShdwOffsetX", typeof(double), MetaTypeId);

	public static readonly MetaProperty ShadowOffsetYProperty = MetaProperty.Register(3, "ShdwOffsetY", typeof(double), MetaTypeId);

	public static readonly MetaProperty PageScaleProperty = MetaProperty.Register(4, "PageScale", typeof(double), MetaTypeId);

	public static readonly MetaProperty DrawingScaleProperty = MetaProperty.Register(5, "DrawingScale", typeof(double), MetaTypeId);

	public static readonly MetaProperty DrawingSizeTypeProperty = MetaProperty.Register(6, "DrawingSizeType", typeof(byte), MetaTypeId);

	public static readonly MetaProperty DrawingScaleTypeProperty = MetaProperty.Register(7, "DrawingScaleType", typeof(byte), MetaTypeId);

	public static readonly MetaProperty RecalcNowProperty = MetaProperty.Register(11, "RecalcNow", typeof(byte), MetaTypeId);

	public static readonly MetaProperty InhibitSnapProperty = MetaProperty.Register(26, "InhibitSnap", typeof(bool), MetaTypeId);

	public static readonly MetaProperty PageLockDuplicateProperty = MetaProperty.Register(28, "PageLockDuplicate", typeof(bool), MetaTypeId);

	public static readonly MetaProperty UIInvisibilityProperty = MetaProperty.Register(34, "UIVisibility", typeof(bool), MetaTypeId);

	public static readonly MetaProperty ShadowTypeProperty = MetaProperty.Register(35, "ShdwType", typeof(byte), MetaTypeId);

	public static readonly MetaProperty ShadowObliqueAngleProperty = MetaProperty.Register(36, "ShdwObliqueAngle", typeof(double), MetaTypeId, new PropertyMetadata(new Numeric(0.0, UnitCode.AngDFT)));

	public static readonly MetaProperty ShadowScaleProperty = MetaProperty.Register(37, "ShdwScaleFactor", typeof(double), MetaTypeId);

	public static readonly MetaProperty DrawingResizeTypeProperty = MetaProperty.Register(38, "DrawingResizeType", typeof(byte), MetaTypeId);

	public static readonly MetaProperty ZOrderChangedTriggerProperty = MetaProperty.Register(39, "ZOrderChanged", typeof(bool), MetaTypeId);

	public static readonly MetaProperty LockReplaceProperty = MetaProperty.Register(40, "PageLockReplace", typeof(bool), MetaTypeId);

	public double Width
	{
		get
		{
			return GetDoubleValue(WidthProperty);
		}
		set
		{
			SetValue(WidthProperty, value);
		}
	}

	public double Height
	{
		get
		{
			return GetDoubleValue(HeightProperty);
		}
		set
		{
			SetValue(HeightProperty, value);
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

	public double PageScale
	{
		get
		{
			return GetDoubleValue(PageScaleProperty);
		}
		set
		{
			SetValue(PageScaleProperty, value);
		}
	}

	public double DrawingScale
	{
		get
		{
			return GetDoubleValue(DrawingScaleProperty);
		}
		set
		{
			SetValue(DrawingScaleProperty, value);
		}
	}

	public byte DrawingSizeType
	{
		get
		{
			return GetByteValue(DrawingSizeTypeProperty);
		}
		set
		{
			SetValue(DrawingSizeTypeProperty, value);
		}
	}

	public byte DrawingScaleType
	{
		get
		{
			return GetByteValue(DrawingScaleTypeProperty);
		}
		set
		{
			SetValue(DrawingScaleTypeProperty, value);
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

	public byte DrawingResizeType
	{
		get
		{
			return GetByteValue(DrawingResizeTypeProperty);
		}
		set
		{
			SetValue(DrawingResizeTypeProperty, value);
		}
	}

	public bool LockReplace
	{
		get
		{
			return GetBooleanValue(LockReplaceProperty);
		}
		set
		{
			SetValue(LockReplaceProperty, value);
		}
	}

	public bool InhibitSnap
	{
		get
		{
			return GetBooleanValue(InhibitSnapProperty);
		}
		set
		{
			SetValue(InhibitSnapProperty, value);
		}
	}

	public bool PageLockDuplicate
	{
		get
		{
			return GetBooleanValue(PageLockDuplicateProperty);
		}
		set
		{
			SetValue(PageLockDuplicateProperty, value);
		}
	}

	public bool UIInvisibility
	{
		get
		{
			return GetBooleanValue(UIInvisibilityProperty);
		}
		set
		{
			SetValue(UIInvisibilityProperty, value);
		}
	}

	internal PageProperties(Entry entry)
		: base(entry)
	{
	}

	private static MetaObject CreateObject(Entry entry)
	{
		return new PageProperties(entry);
	}
}
