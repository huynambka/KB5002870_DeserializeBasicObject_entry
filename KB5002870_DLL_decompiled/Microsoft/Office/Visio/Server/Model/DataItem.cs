namespace Microsoft.Office.Visio.Server.Model;

internal sealed class DataItem : MetaObject
{
	public static readonly int MetaTypeId = MetaType.Register(typeof(DataItem), -1, new TypeMetadata(CreateObject)).TypeId;

	public static readonly MetaProperty ValueProperty = MetaProperty.Register(0, "Value", typeof(object), MetaTypeId);

	public static readonly MetaProperty PromptProperty = MetaProperty.Register(1, "Prompt", typeof(string), MetaTypeId);

	public static readonly MetaProperty LabelProperty = MetaProperty.Register(2, "Label", typeof(string), MetaTypeId);

	public static readonly MetaProperty FormatProperty = MetaProperty.Register(3, "Format", typeof(string), MetaTypeId);

	public static readonly MetaProperty SortKeyProperty = MetaProperty.Register(4, "SortKey", typeof(string), MetaTypeId);

	public static readonly MetaProperty DataTypeProperty = MetaProperty.Register(5, "Type", typeof(byte), MetaTypeId);

	public static readonly MetaProperty InvisibleProperty = MetaProperty.Register(6, "Invisible", typeof(bool), MetaTypeId);

	public static readonly MetaProperty AskProperty = MetaProperty.Register(7, "Verify", typeof(bool), MetaTypeId);

	public static readonly MetaProperty DataLinkedProperty = MetaProperty.Register(8, "DataLinked", typeof(bool), MetaTypeId);

	public static readonly MetaProperty LangIDProperty = MetaProperty.Register(14, "LangID", typeof(int), MetaTypeId, new PropertyMetadata(Lcid.EnUS));

	public static readonly MetaProperty CalendarProperty = MetaProperty.Register(15, "Calendar", typeof(byte), MetaTypeId);

	public string Name => ((ValueNode)base.ValueEntry.Value).NodeName;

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

	public object Prompt
	{
		get
		{
			return GetValue(PromptProperty);
		}
		set
		{
			SetValue(PromptProperty, value);
		}
	}

	public string Label
	{
		get
		{
			return (string)GetValue(LabelProperty);
		}
		set
		{
			SetValue(LabelProperty, value);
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

	public byte DataType
	{
		get
		{
			return GetByteValue(DataTypeProperty);
		}
		set
		{
			SetValue(DataTypeProperty, value);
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

	public bool Ask
	{
		get
		{
			return GetBooleanValue(AskProperty);
		}
		set
		{
			SetValue(AskProperty, value);
		}
	}

	public bool DataLinked
	{
		get
		{
			return GetBooleanValue(DataLinkedProperty);
		}
		set
		{
			SetValue(DataLinkedProperty, value);
		}
	}

	public int LangID
	{
		get
		{
			return GetInt32Value(LangIDProperty);
		}
		set
		{
			SetValue(LangIDProperty, value);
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

	private DataItem(Entry entry)
		: base(entry)
	{
	}

	private static MetaObject CreateObject(Entry entry)
	{
		return new DataItem(entry);
	}
}
