namespace Microsoft.Office.Visio.Server.Model;

internal sealed class Layer : MetaObject
{
	public static readonly int MetaTypeId = MetaType.Register(typeof(Layer), -1, new TypeMetadata(CreateObject)).TypeId;

	public static readonly MetaProperty DisplayNameProperty = MetaProperty.Register(0, "Name", typeof(string), MetaTypeId);

	public static readonly MetaProperty ColorProperty = MetaProperty.Register(2, "Color", typeof(Color), MetaTypeId);

	public static readonly MetaProperty StatusProperty = MetaProperty.Register(3, "Status", typeof(byte), MetaTypeId);

	public static readonly MetaProperty VisibleProperty = MetaProperty.Register(4, "Visible", typeof(bool), MetaTypeId);

	public static readonly MetaProperty PrintProperty = MetaProperty.Register(5, "Print", typeof(bool), MetaTypeId);

	public static readonly MetaProperty ActiveProperty = MetaProperty.Register(6, "Active", typeof(bool), MetaTypeId);

	public static readonly MetaProperty LockProperty = MetaProperty.Register(7, "Lock", typeof(bool), MetaTypeId);

	public static readonly MetaProperty SnapProperty = MetaProperty.Register(8, "Snap", typeof(bool), MetaTypeId);

	public static readonly MetaProperty GlueProperty = MetaProperty.Register(9, "Glue", typeof(bool), MetaTypeId);

	public static readonly MetaProperty NameProperty = MetaProperty.Register(10, "NameUniv", typeof(string), MetaTypeId);

	public static readonly MetaProperty TransparencyProperty = MetaProperty.Register(11, "ColorTrans", typeof(double), MetaTypeId);

	public string DisplayName
	{
		get
		{
			return (string)GetValue(DisplayNameProperty);
		}
		set
		{
			SetValue(DisplayNameProperty, value);
		}
	}

	public Color Color
	{
		get
		{
			return GetColorValue(ColorProperty);
		}
		set
		{
			SetValue(ColorProperty, value);
		}
	}

	public byte Status
	{
		get
		{
			return GetByteValue(StatusProperty);
		}
		set
		{
			SetValue(StatusProperty, value);
		}
	}

	public bool Visible
	{
		get
		{
			return GetBooleanValue(VisibleProperty);
		}
		set
		{
			SetValue(VisibleProperty, value);
		}
	}

	public bool Print
	{
		get
		{
			return GetBooleanValue(PrintProperty);
		}
		set
		{
			SetValue(PrintProperty, value);
		}
	}

	public bool Active
	{
		get
		{
			return GetBooleanValue(ActiveProperty);
		}
		set
		{
			SetValue(ActiveProperty, value);
		}
	}

	public bool Lock
	{
		get
		{
			return GetBooleanValue(LockProperty);
		}
		set
		{
			SetValue(LockProperty, value);
		}
	}

	public bool Snap
	{
		get
		{
			return GetBooleanValue(SnapProperty);
		}
		set
		{
			SetValue(SnapProperty, value);
		}
	}

	public bool Glue
	{
		get
		{
			return GetBooleanValue(GlueProperty);
		}
		set
		{
			SetValue(GlueProperty, value);
		}
	}

	public string Name
	{
		get
		{
			return (string)GetValue(NameProperty);
		}
		set
		{
			SetValue(NameProperty, value);
		}
	}

	public double Transparency
	{
		get
		{
			return GetDoubleValue(TransparencyProperty);
		}
		set
		{
			SetValue(TransparencyProperty, value);
		}
	}

	internal Layer(Entry entry)
		: base(entry)
	{
	}

	private static MetaObject CreateObject(Entry entry)
	{
		return new Layer(entry);
	}
}
