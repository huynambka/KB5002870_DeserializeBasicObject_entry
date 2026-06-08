namespace Microsoft.Office.Visio.Server.Model;

internal sealed class Miscelaneous : MetaObject
{
	public static readonly int MetaTypeId = MetaType.Register(typeof(Miscelaneous), -1, new TypeMetadata(CreateObject)).TypeId;

	public static readonly MetaProperty NoObjHandlesProperty = MetaProperty.Register(0, "NoObjHandles", typeof(bool), MetaTypeId);

	public static readonly MetaProperty NonPrintingProperty = MetaProperty.Register(1, "NonPrinting", typeof(bool), MetaTypeId);

	public static readonly MetaProperty NoControlHandlesProperty = MetaProperty.Register(2, "NoCtlHandles", typeof(bool), MetaTypeId);

	public static readonly MetaProperty NoAlignBoxProperty = MetaProperty.Register(3, "NoAlignBox", typeof(bool), MetaTypeId);

	public static readonly MetaProperty UpdateAlignBoxProperty = MetaProperty.Register(4, "UpdateAlignBox", typeof(bool), MetaTypeId);

	public static readonly MetaProperty ShouldHideTextProperty = MetaProperty.Register(5, "HideText", typeof(bool), MetaTypeId);

	public static readonly MetaProperty DynamicFeedbackProperty = MetaProperty.Register(8, "DynFeedback", typeof(byte), MetaTypeId);

	public static readonly MetaProperty GlueTypeProperty = MetaProperty.Register(9, "GlueType", typeof(byte), MetaTypeId);

	public static readonly MetaProperty WalkPreferenceProperty = MetaProperty.Register(10, "WalkPreference", typeof(byte), MetaTypeId);

	public static readonly MetaProperty BeginTriggerProperty = MetaProperty.Register(11, "BegTrigger", typeof(byte), MetaTypeId);

	public static readonly MetaProperty EndTriggerProperty = MetaProperty.Register(12, "EndTrigger", typeof(byte), MetaTypeId);

	public static readonly MetaProperty ObjectTypeProperty = MetaProperty.Register(13, "ObjType", typeof(byte), MetaTypeId);

	public static readonly MetaProperty CommentProperty = MetaProperty.Register(16, "Comment", typeof(string), MetaTypeId);

	public static readonly MetaProperty IsDropSourceProperty = MetaProperty.Register(17, "IsDropSource", typeof(bool), MetaTypeId);

	public static readonly MetaProperty NoLiveDynamicsProperty = MetaProperty.Register(18, "NoLiveDynamics", typeof(bool), MetaTypeId);

	public static readonly MetaProperty LocalizeMergeProperty = MetaProperty.Register(19, "LocalizeMerge", typeof(bool), MetaTypeId);

	public static readonly MetaProperty NoProofingProperty = MetaProperty.Register(20, "NoProofing", typeof(bool), MetaTypeId);

	public static readonly MetaProperty CalendarProperty = MetaProperty.Register(25, "Calendar", typeof(byte), MetaTypeId);

	public static readonly MetaProperty LanguageIDProperty = MetaProperty.Register(26, "LangID", typeof(int), MetaTypeId, new PropertyMetadata(Lcid.EnUS));

	public static readonly MetaProperty ShapeKeywordsProperty = MetaProperty.Register(27, "ShapeKeywords", typeof(string), MetaTypeId);

	public static readonly MetaProperty DropOnPageScaleProperty = MetaProperty.Register(28, "DropOnPageScale", typeof(double), MetaTypeId);

	public static readonly MetaProperty ThemeTriggerProperty = MetaProperty.Register(29, "Theme", typeof(bool), MetaTypeId);

	public static readonly MetaProperty ThemeModernTriggerProperty = MetaProperty.Register(30, "ThemeModern", typeof(bool), MetaTypeId);

	public bool NoObjHandles
	{
		get
		{
			return GetBooleanValue(NoObjHandlesProperty);
		}
		set
		{
			SetValue(NoObjHandlesProperty, value);
		}
	}

	public bool NonPrinting
	{
		get
		{
			return GetBooleanValue(NonPrintingProperty);
		}
		set
		{
			SetValue(NonPrintingProperty, value);
		}
	}

	public bool NoControlHandles
	{
		get
		{
			return GetBooleanValue(NoControlHandlesProperty);
		}
		set
		{
			SetValue(NoControlHandlesProperty, value);
		}
	}

	public bool NoAlignBox
	{
		get
		{
			return GetBooleanValue(NoAlignBoxProperty);
		}
		set
		{
			SetValue(NoAlignBoxProperty, value);
		}
	}

	public bool UpdateAlignBox
	{
		get
		{
			return GetBooleanValue(UpdateAlignBoxProperty);
		}
		set
		{
			SetValue(UpdateAlignBoxProperty, value);
		}
	}

	public bool ShouldHideText
	{
		get
		{
			return GetBooleanValue(ShouldHideTextProperty);
		}
		set
		{
			SetValue(ShouldHideTextProperty, value);
		}
	}

	public byte DynamicFeedback
	{
		get
		{
			return GetByteValue(DynamicFeedbackProperty);
		}
		set
		{
			SetValue(DynamicFeedbackProperty, value);
		}
	}

	public byte GlueType
	{
		get
		{
			return GetByteValue(GlueTypeProperty);
		}
		set
		{
			SetValue(GlueTypeProperty, value);
		}
	}

	public byte WalkPreference
	{
		get
		{
			return GetByteValue(WalkPreferenceProperty);
		}
		set
		{
			SetValue(WalkPreferenceProperty, value);
		}
	}

	public byte BeginTrigger
	{
		get
		{
			return GetByteValue(BeginTriggerProperty);
		}
		set
		{
			SetValue(BeginTriggerProperty, value);
		}
	}

	public byte EndTrigger
	{
		get
		{
			return GetByteValue(EndTriggerProperty);
		}
		set
		{
			SetValue(EndTriggerProperty, value);
		}
	}

	public byte ObjectType
	{
		get
		{
			return GetByteValue(ObjectTypeProperty);
		}
		set
		{
			SetValue(ObjectTypeProperty, value);
		}
	}

	public string Comment
	{
		get
		{
			return (string)GetValue(CommentProperty);
		}
		set
		{
			SetValue(CommentProperty, value);
		}
	}

	public bool IsDropSource
	{
		get
		{
			return GetBooleanValue(IsDropSourceProperty);
		}
		set
		{
			SetValue(IsDropSourceProperty, value);
		}
	}

	public bool NoLiveDynamics
	{
		get
		{
			return GetBooleanValue(NoLiveDynamicsProperty);
		}
		set
		{
			SetValue(NoLiveDynamicsProperty, value);
		}
	}

	public bool LocalizeMerge
	{
		get
		{
			return GetBooleanValue(LocalizeMergeProperty);
		}
		set
		{
			SetValue(LocalizeMergeProperty, value);
		}
	}

	public bool NoProofing
	{
		get
		{
			return GetBooleanValue(NoProofingProperty);
		}
		set
		{
			SetValue(NoProofingProperty, value);
		}
	}

	public byte Calendar
	{
		get
		{
			return GetByteValue(CalendarProperty);
		}
		set
		{
			SetValue(CalendarProperty, value);
		}
	}

	public int LanguageID
	{
		get
		{
			return GetInt32Value(LanguageIDProperty);
		}
		set
		{
			SetValue(LanguageIDProperty, value);
		}
	}

	public string ShapeKeywords
	{
		get
		{
			return (string)GetValue(ShapeKeywordsProperty);
		}
		set
		{
			SetValue(ShapeKeywordsProperty, value);
		}
	}

	public double DropOnPageScale
	{
		get
		{
			return GetDoubleValue(DropOnPageScaleProperty);
		}
		set
		{
			SetValue(DropOnPageScaleProperty, value);
		}
	}

	internal Miscelaneous(Entry entry)
		: base(entry)
	{
	}

	private static MetaObject CreateObject(Entry entry)
	{
		return new Miscelaneous(entry);
	}
}
