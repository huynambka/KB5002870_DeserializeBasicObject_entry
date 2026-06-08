namespace Microsoft.Office.Visio.Server.Model;

internal sealed class ActionItem : MetaObject
{
	public static readonly int MetaTypeId = MetaType.Register(typeof(ActionItem), -1, new TypeMetadata(CreateObject)).TypeId;

	public static readonly MetaProperty MenuProperty = MetaProperty.Register(0, "Menu", typeof(string), MetaTypeId);

	public static readonly MetaProperty ActionProperty = MetaProperty.Register(3, "Action", typeof(double), MetaTypeId);

	public static readonly MetaProperty CheckedProperty = MetaProperty.Register(4, "Checked", typeof(bool), MetaTypeId);

	public static readonly MetaProperty DisabledProperty = MetaProperty.Register(5, "Disabled", typeof(bool), MetaTypeId);

	public static readonly MetaProperty ReadOnlyProperty = MetaProperty.Register(6, "ReadOnly", typeof(bool), MetaTypeId);

	public static readonly MetaProperty InvisibleProperty = MetaProperty.Register(7, "Invisible", typeof(bool), MetaTypeId);

	public static readonly MetaProperty IsGroupBeginningProperty = MetaProperty.Register(8, "BeginGroup", typeof(bool), MetaTypeId);

	public static readonly MetaProperty IsFlyoutChildProperty = MetaProperty.Register(9, "FlyoutChild", typeof(bool), MetaTypeId);

	public static readonly MetaProperty TagNameProperty = MetaProperty.Register(14, "TagName", typeof(string), MetaTypeId);

	public static readonly MetaProperty ButtonFaceProperty = MetaProperty.Register(15, "ButtonFace", typeof(string), MetaTypeId);

	public static readonly MetaProperty SortKeyProperty = MetaProperty.Register(16, "SortKey", typeof(object), MetaTypeId);

	public string Menu
	{
		get
		{
			return (string)GetValue(MenuProperty);
		}
		set
		{
			SetValue(MenuProperty, value);
		}
	}

	public double Action
	{
		get
		{
			return GetDoubleValue(ActionProperty);
		}
		set
		{
			SetValue(ActionProperty, value);
		}
	}

	public bool Checked
	{
		get
		{
			return GetBooleanValue(CheckedProperty);
		}
		set
		{
			SetValue(CheckedProperty, value);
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

	public bool ReadOnly
	{
		get
		{
			return GetBooleanValue(ReadOnlyProperty);
		}
		set
		{
			SetValue(ReadOnlyProperty, value);
		}
	}

	public bool Invisible
	{
		get
		{
			return GetBooleanValue(InvisibleProperty);
		}
		set
		{
			SetValue(InvisibleProperty, value);
		}
	}

	public bool IsGroupBeginning
	{
		get
		{
			return GetBooleanValue(IsGroupBeginningProperty);
		}
		set
		{
			SetValue(IsGroupBeginningProperty, value);
		}
	}

	public bool IsFlyoutChild
	{
		get
		{
			return GetBooleanValue(IsFlyoutChildProperty);
		}
		set
		{
			SetValue(IsFlyoutChildProperty, value);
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

	public object SortKey
	{
		get
		{
			return GetValue(SortKeyProperty);
		}
		set
		{
			SetValue(SortKeyProperty, value);
		}
	}

	private ActionItem(Entry entry)
		: base(entry)
	{
	}

	private static ActionItem CreateObject(Entry entry)
	{
		return new ActionItem(entry);
	}
}
