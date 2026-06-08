namespace Microsoft.Office.Visio.Server.Model;

internal sealed class LockSettings : MetaObject
{
	public static readonly int MetaTypeId = MetaType.Register(typeof(LockSettings), -1, new TypeMetadata(CreateObject)).TypeId;

	public static readonly MetaProperty LockWidthProperty = MetaProperty.Register(0, "LockWidth", typeof(bool), MetaTypeId);

	public static readonly MetaProperty LockHeightProperty = MetaProperty.Register(1, "LockHeight", typeof(bool), MetaTypeId);

	public static readonly MetaProperty LockMoveXProperty = MetaProperty.Register(2, "LockMoveX", typeof(bool), MetaTypeId);

	public static readonly MetaProperty LockMoveYProperty = MetaProperty.Register(3, "LockMoveY", typeof(bool), MetaTypeId);

	public static readonly MetaProperty LockAspectProperty = MetaProperty.Register(4, "LockAspect", typeof(bool), MetaTypeId);

	public static readonly MetaProperty LockDeleteProperty = MetaProperty.Register(5, "LockDelete", typeof(bool), MetaTypeId);

	public static readonly MetaProperty LockBeginProperty = MetaProperty.Register(6, "LockBegin", typeof(bool), MetaTypeId);

	public static readonly MetaProperty LockEndProperty = MetaProperty.Register(7, "LockEnd", typeof(bool), MetaTypeId);

	public static readonly MetaProperty LockRotateProperty = MetaProperty.Register(8, "LockRotate", typeof(bool), MetaTypeId);

	public static readonly MetaProperty LockCropProperty = MetaProperty.Register(9, "LockCrop", typeof(bool), MetaTypeId);

	public static readonly MetaProperty LockVertexEditProperty = MetaProperty.Register(10, "LockVtxEdit", typeof(bool), MetaTypeId);

	public static readonly MetaProperty LockTextEditProperty = MetaProperty.Register(11, "LockTextEdit", typeof(bool), MetaTypeId);

	public static readonly MetaProperty LockFormatProperty = MetaProperty.Register(12, "LockFormat", typeof(bool), MetaTypeId);

	public static readonly MetaProperty LockGroupProperty = MetaProperty.Register(13, "LockGroup", typeof(bool), MetaTypeId);

	public static readonly MetaProperty LockCalcWidthHeightProperty = MetaProperty.Register(14, "LockCalcWH", typeof(bool), MetaTypeId);

	public static readonly MetaProperty LockSelectProperty = MetaProperty.Register(15, "LockSelect", typeof(bool), MetaTypeId);

	public static readonly MetaProperty LockShapeDataProperty = MetaProperty.Register(16, "LockCustProp", typeof(bool), MetaTypeId);

	public static readonly MetaProperty LockFromGroupFormatProperty = MetaProperty.Register(17, "LockFromGroupFormat", typeof(bool), MetaTypeId);

	public static readonly MetaProperty LockThemeColorsProperty = MetaProperty.Register(18, "LockThemeColors", typeof(bool), MetaTypeId);

	public static readonly MetaProperty LockThemeEffectsProperty = MetaProperty.Register(19, "LockThemeEffects", typeof(bool), MetaTypeId);

	public static readonly MetaProperty LockThemeConnectorsProperty = MetaProperty.Register(20, "LockThemeConnectors", typeof(bool), MetaTypeId);

	public static readonly MetaProperty LockThemeFontsProperty = MetaProperty.Register(21, "LockThemeFonts", typeof(bool), MetaTypeId);

	public static readonly MetaProperty LockThemeIndexProperty = MetaProperty.Register(22, "LockThemeIndex", typeof(bool), MetaTypeId);

	public static readonly MetaProperty LockReplaceProperty = MetaProperty.Register(23, "LockReplace", typeof(bool), MetaTypeId);

	public static readonly MetaProperty LockVariationProperty = MetaProperty.Register(24, "LockVariation", typeof(bool), MetaTypeId);

	public bool LockWidth
	{
		get
		{
			return GetBooleanValue(LockWidthProperty);
		}
		set
		{
			SetValue(LockWidthProperty, value);
		}
	}

	public bool LockHeight
	{
		get
		{
			return GetBooleanValue(LockHeightProperty);
		}
		set
		{
			SetValue(LockHeightProperty, value);
		}
	}

	public bool LockMoveX
	{
		get
		{
			return GetBooleanValue(LockMoveXProperty);
		}
		set
		{
			SetValue(LockMoveXProperty, value);
		}
	}

	public bool LockMoveY
	{
		get
		{
			return GetBooleanValue(LockMoveYProperty);
		}
		set
		{
			SetValue(LockMoveYProperty, value);
		}
	}

	public bool LockAspect
	{
		get
		{
			return GetBooleanValue(LockAspectProperty);
		}
		set
		{
			SetValue(LockAspectProperty, value);
		}
	}

	public bool LockDelete
	{
		get
		{
			return GetBooleanValue(LockDeleteProperty);
		}
		set
		{
			SetValue(LockDeleteProperty, value);
		}
	}

	public bool LockBegin
	{
		get
		{
			return GetBooleanValue(LockBeginProperty);
		}
		set
		{
			SetValue(LockBeginProperty, value);
		}
	}

	public bool LockEnd
	{
		get
		{
			return GetBooleanValue(LockEndProperty);
		}
		set
		{
			SetValue(LockEndProperty, value);
		}
	}

	public bool LockRotate
	{
		get
		{
			return GetBooleanValue(LockRotateProperty);
		}
		set
		{
			SetValue(LockRotateProperty, value);
		}
	}

	public bool LockCrop
	{
		get
		{
			return GetBooleanValue(LockCropProperty);
		}
		set
		{
			SetValue(LockCropProperty, value);
		}
	}

	public bool LockVertexEdit
	{
		get
		{
			return GetBooleanValue(LockVertexEditProperty);
		}
		set
		{
			SetValue(LockVertexEditProperty, value);
		}
	}

	public bool LockTextEdit
	{
		get
		{
			return GetBooleanValue(LockTextEditProperty);
		}
		set
		{
			SetValue(LockTextEditProperty, value);
		}
	}

	public bool LockFormat
	{
		get
		{
			return GetBooleanValue(LockFormatProperty);
		}
		set
		{
			SetValue(LockFormatProperty, value);
		}
	}

	public bool LockGroup
	{
		get
		{
			return GetBooleanValue(LockGroupProperty);
		}
		set
		{
			SetValue(LockGroupProperty, value);
		}
	}

	public bool LockCalcWidthHeight
	{
		get
		{
			return GetBooleanValue(LockCalcWidthHeightProperty);
		}
		set
		{
			SetValue(LockCalcWidthHeightProperty, value);
		}
	}

	public bool LockSelect
	{
		get
		{
			return GetBooleanValue(LockSelectProperty);
		}
		set
		{
			SetValue(LockSelectProperty, value);
		}
	}

	public bool LockShapeData
	{
		get
		{
			return GetBooleanValue(LockShapeDataProperty);
		}
		set
		{
			SetValue(LockShapeDataProperty, value);
		}
	}

	public bool LockFromGroupFormat
	{
		get
		{
			return GetBooleanValue(LockFromGroupFormatProperty);
		}
		set
		{
			SetValue(LockFromGroupFormatProperty, value);
		}
	}

	public bool LockThemeColors
	{
		get
		{
			return GetBooleanValue(LockThemeColorsProperty);
		}
		set
		{
			SetValue(LockThemeColorsProperty, value);
		}
	}

	public bool LockThemeEffects
	{
		get
		{
			return GetBooleanValue(LockThemeEffectsProperty);
		}
		set
		{
			SetValue(LockThemeEffectsProperty, value);
		}
	}

	public bool LockThemeConnectors
	{
		get
		{
			return GetBooleanValue(LockThemeConnectorsProperty);
		}
		set
		{
			SetValue(LockThemeConnectorsProperty, value);
		}
	}

	public bool LockThemeFonts
	{
		get
		{
			return GetBooleanValue(LockThemeFontsProperty);
		}
		set
		{
			SetValue(LockThemeFontsProperty, value);
		}
	}

	public bool LockThemeIndex
	{
		get
		{
			return GetBooleanValue(LockThemeIndexProperty);
		}
		set
		{
			SetValue(LockThemeIndexProperty, value);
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

	public bool LockVariation
	{
		get
		{
			return GetBooleanValue(LockVariationProperty);
		}
		set
		{
			SetValue(LockVariationProperty, value);
		}
	}

	internal LockSettings(Entry entry)
		: base(entry)
	{
	}

	private static MetaObject CreateObject(Entry entry)
	{
		return new LockSettings(entry);
	}
}
