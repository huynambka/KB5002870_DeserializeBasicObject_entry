namespace Microsoft.Office.Visio.Server.Model;

internal sealed class Hyperlink : MetaObject
{
	public static readonly int MetaTypeId = MetaType.Register(typeof(Hyperlink), -1, new TypeMetadata(CreateObject)).TypeId;

	public static readonly MetaProperty DescriptionProperty = MetaProperty.Register(0, "Description", typeof(string), MetaTypeId);

	public static readonly MetaProperty AddressProperty = MetaProperty.Register(1, "Address", typeof(string), MetaTypeId);

	public static readonly MetaProperty SubAddressProperty = MetaProperty.Register(2, "SubAddress", typeof(string), MetaTypeId);

	public static readonly MetaProperty ExtraInfoProperty = MetaProperty.Register(3, "ExtraInfo", typeof(string), MetaTypeId);

	public static readonly MetaProperty TargetFrameProperty = MetaProperty.Register(4, "Frame", typeof(string), MetaTypeId);

	public static readonly MetaProperty NewWindowProperty = MetaProperty.Register(5, "NewWindow", typeof(bool), MetaTypeId);

	public static readonly MetaProperty IsDefaultProperty = MetaProperty.Register(7, "Default", typeof(bool), MetaTypeId);

	public static readonly MetaProperty InvisibleProperty = MetaProperty.Register(8, "Invisible", typeof(bool), MetaTypeId);

	public static readonly MetaProperty SortKeyProperty = MetaProperty.Register(15, "SortKey", typeof(string), MetaTypeId);

	public string Name => ((ValueNode)base.ValueEntry.Value).NodeName;

	public string Description
	{
		get
		{
			return (string)GetValue(DescriptionProperty);
		}
		set
		{
			SetValue(DescriptionProperty, value);
		}
	}

	public string Address
	{
		get
		{
			return (string)GetValue(AddressProperty);
		}
		set
		{
			SetValue(AddressProperty, value);
		}
	}

	public string SubAddress
	{
		get
		{
			return (string)GetValue(SubAddressProperty);
		}
		set
		{
			SetValue(SubAddressProperty, value);
		}
	}

	public string ExtraInfo
	{
		get
		{
			return (string)GetValue(ExtraInfoProperty);
		}
		set
		{
			SetValue(ExtraInfoProperty, value);
		}
	}

	public string TargetFrame
	{
		get
		{
			return (string)GetValue(TargetFrameProperty);
		}
		set
		{
			SetValue(TargetFrameProperty, value);
		}
	}

	public bool NewWindow
	{
		get
		{
			return GetBooleanValue(NewWindowProperty);
		}
		set
		{
			SetValue(NewWindowProperty, value);
		}
	}

	public bool IsDefault
	{
		get
		{
			return GetBooleanValue(IsDefaultProperty);
		}
		set
		{
			SetValue(IsDefaultProperty, value);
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

	public string SortKey
	{
		get
		{
			return (string)GetValue(SortKeyProperty);
		}
		set
		{
			SetValue(SortKeyProperty, value);
		}
	}

	private Hyperlink(Entry entry)
		: base(entry)
	{
	}

	private static MetaObject CreateObject(Entry entry)
	{
		return new Hyperlink(entry);
	}
}
