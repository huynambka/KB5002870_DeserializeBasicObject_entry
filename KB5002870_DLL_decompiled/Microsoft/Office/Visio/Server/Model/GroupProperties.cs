namespace Microsoft.Office.Visio.Server.Model;

internal sealed class GroupProperties : MetaObject
{
	public static readonly int MetaTypeId = MetaType.Register(typeof(GroupProperties), -1, new TypeMetadata(CreateObject)).TypeId;

	public static readonly MetaProperty SelectModeProperty = MetaProperty.Register(0, "SelectMode", typeof(byte), MetaTypeId);

	public static readonly MetaProperty DisplayModeProperty = MetaProperty.Register(1, "DisplayMode", typeof(byte), MetaTypeId);

	public static readonly MetaProperty IsDropTargetProperty = MetaProperty.Register(2, "IsDropTarget", typeof(bool), MetaTypeId);

	public static readonly MetaProperty IsSnapTargetProperty = MetaProperty.Register(3, "IsSnapTarget", typeof(bool), MetaTypeId);

	public static readonly MetaProperty IsTextEditTargetProperty = MetaProperty.Register(4, "IsTextEditTarget", typeof(bool), MetaTypeId);

	public static readonly MetaProperty DontMoveChildrenProperty = MetaProperty.Register(5, "DontMoveChildren", typeof(bool), MetaTypeId);

	public byte SelectMode
	{
		get
		{
			return GetByteValue(SelectModeProperty);
		}
		set
		{
			SetValue(SelectModeProperty, value);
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

	public bool IsDropTarget
	{
		get
		{
			return GetBooleanValue(IsDropTargetProperty);
		}
		set
		{
			SetValue(IsDropTargetProperty, value);
		}
	}

	public bool IsSnapTarget
	{
		get
		{
			return GetBooleanValue(IsSnapTargetProperty);
		}
		set
		{
			SetValue(IsSnapTargetProperty, value);
		}
	}

	public bool IsTextEditTarget
	{
		get
		{
			return GetBooleanValue(IsTextEditTargetProperty);
		}
		set
		{
			SetValue(IsTextEditTargetProperty, value);
		}
	}

	public bool DontMoveChildren
	{
		get
		{
			return GetBooleanValue(DontMoveChildrenProperty);
		}
		set
		{
			SetValue(DontMoveChildrenProperty, value);
		}
	}

	internal GroupProperties(Entry entry)
		: base(entry)
	{
	}

	private static MetaObject CreateObject(Entry entry)
	{
		return new GroupProperties(entry);
	}
}
