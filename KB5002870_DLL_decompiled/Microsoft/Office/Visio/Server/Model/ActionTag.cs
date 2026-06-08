namespace Microsoft.Office.Visio.Server.Model;

internal sealed class ActionTag : MetaObject
{
	public static readonly int MetaTypeId = MetaType.Register(typeof(ActionTag), -1, new TypeMetadata(CreateObject)).TypeId;

	public static readonly MetaProperty XProperty = MetaProperty.Register(0, "X", typeof(double), MetaTypeId);

	public static readonly MetaProperty YProperty = MetaProperty.Register(1, "Y", typeof(double), MetaTypeId);

	public static readonly MetaProperty TagNameProperty = MetaProperty.Register(2, "TagName", typeof(string), MetaTypeId);

	public static readonly MetaProperty XJustifyProperty = MetaProperty.Register(3, "XJustify", typeof(byte), MetaTypeId);

	public static readonly MetaProperty YJustifyProperty = MetaProperty.Register(4, "YJustify", typeof(byte), MetaTypeId);

	public static readonly MetaProperty DisplayModeProperty = MetaProperty.Register(5, "DisplayMode", typeof(byte), MetaTypeId);

	public static readonly MetaProperty ButtonFaceProperty = MetaProperty.Register(6, "ButtonFace", typeof(string), MetaTypeId);

	public static readonly MetaProperty DisabledProperty = MetaProperty.Register(7, "Disabled", typeof(bool), MetaTypeId);

	public static readonly MetaProperty ToolTipProperty = MetaProperty.Register(15, "Description", typeof(string), MetaTypeId);

	public double X
	{
		get
		{
			return GetDoubleValue(XProperty);
		}
		set
		{
			SetValue(XProperty, value);
		}
	}

	public double Y
	{
		get
		{
			return GetDoubleValue(YProperty);
		}
		set
		{
			SetValue(YProperty, value);
		}
	}

	public string TagName
	{
		get
		{
			return (string)GetValue(TagNameProperty);
		}
		set
		{
			SetValue(TagNameProperty, value);
		}
	}

	public byte XJustify
	{
		get
		{
			return GetByteValue(XJustifyProperty);
		}
		set
		{
			SetValue(XJustifyProperty, value);
		}
	}

	public byte YJustify
	{
		get
		{
			return GetByteValue(YJustifyProperty);
		}
		set
		{
			SetValue(YJustifyProperty, value);
		}
	}

	public byte DisplayMode
	{
		get
		{
			return GetByteValue(DisplayModeProperty);
		}
		set
		{
			SetValue(DisplayModeProperty, value);
		}
	}

	public string ButtonFace
	{
		get
		{
			return (string)GetValue(ButtonFaceProperty);
		}
		set
		{
			SetValue(ButtonFaceProperty, value);
		}
	}

	public bool Disabled
	{
		get
		{
			return GetBooleanValue(DisabledProperty);
		}
		set
		{
			SetValue(DisabledProperty, value);
		}
	}

	public string ToolTip
	{
		get
		{
			return (string)GetValue(ToolTipProperty);
		}
		set
		{
			SetValue(ToolTipProperty, value);
		}
	}

	private ActionTag(Entry entry)
		: base(entry)
	{
	}

	private static MetaObject CreateObject(Entry entry)
	{
		return new ActionTag(entry);
	}
}
