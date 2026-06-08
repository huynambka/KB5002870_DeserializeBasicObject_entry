namespace Microsoft.Office.Visio.Server.Model;

internal sealed class TextField : MetaObject
{
	public static readonly int MetaTypeId = MetaType.Register(typeof(TextField), -1, new TypeMetadata(CreateObject)).TypeId;

	public static readonly MetaProperty ValueProperty = MetaProperty.Register(0, "Value", typeof(object), MetaTypeId);

	public static readonly MetaProperty EditModeProperty = MetaProperty.Register(1, "EditMode", typeof(byte), MetaTypeId);

	public static readonly MetaProperty FormatProperty = MetaProperty.Register(2, "Format", typeof(string), MetaTypeId);

	public static readonly MetaProperty FieldTypeProperty = MetaProperty.Register(3, "Type", typeof(short), MetaTypeId);

	public static readonly MetaProperty CalendarProperty = MetaProperty.Register(7, "Calendar", typeof(int), MetaTypeId);

	public static readonly MetaProperty ObjectKindProperty = MetaProperty.Register(10, "ObjectKind", typeof(int), MetaTypeId);

	public object Value
	{
		get
		{
			return GetValue(ValueProperty);
		}
		set
		{
			SetValue(ValueProperty, value);
		}
	}

	public byte EditMode
	{
		get
		{
			return GetByteValue(EditModeProperty);
		}
		set
		{
			SetValue(EditModeProperty, value);
		}
	}

	public string Format
	{
		get
		{
			return (string)GetValue(FormatProperty);
		}
		set
		{
			SetValue(FormatProperty, value);
		}
	}

	public short FieldType
	{
		get
		{
			return GetInt16Value(FieldTypeProperty);
		}
		set
		{
			SetValue(FieldTypeProperty, value);
		}
	}

	public int Calendar
	{
		get
		{
			return GetInt32Value(CalendarProperty);
		}
		set
		{
			SetValue(CalendarProperty, value);
		}
	}

	public int ObjectKind
	{
		get
		{
			return GetInt32Value(ObjectKindProperty);
		}
		set
		{
			SetValue(ObjectKindProperty, value);
		}
	}

	internal TextField(Entry entry)
		: base(entry)
	{
	}

	private static MetaObject CreateObject(Entry entry)
	{
		return new TextField(entry);
	}
}
