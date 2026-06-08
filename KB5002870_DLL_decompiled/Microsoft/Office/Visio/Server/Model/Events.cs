namespace Microsoft.Office.Visio.Server.Model;

internal sealed class Events : MetaObject
{
	public static readonly int MetaTypeId = MetaType.Register(typeof(Events), -1, new TypeMetadata(CreateObject)).TypeId;

	public static readonly MetaProperty DataChangeEventProperty = MetaProperty.Register(0, "TheData", typeof(bool), MetaTypeId);

	public static readonly MetaProperty TheTextEventProperty = MetaProperty.Register(1, "TheText", typeof(bool), MetaTypeId);

	public static readonly MetaProperty DoubleClickEventProperty = MetaProperty.Register(2, "EventDblClick", typeof(bool), MetaTypeId);

	public static readonly MetaProperty XFModEventProperty = MetaProperty.Register(3, "EventXFMod", typeof(bool), MetaTypeId);

	public static readonly MetaProperty DropEventProperty = MetaProperty.Register(4, "EventDrop", typeof(bool), MetaTypeId);

	public static readonly MetaProperty MultiDropEventProperty = MetaProperty.Register(22, "EventMultiDrop", typeof(bool), MetaTypeId);

	public bool TheText
	{
		get
		{
			return GetBooleanValue(TheTextEventProperty);
		}
		set
		{
			SetValue(TheTextEventProperty, value);
		}
	}

	private Events(Entry entry)
		: base(entry)
	{
	}

	private static MetaObject CreateObject(Entry entry)
	{
		return new Events(entry);
	}
}
