namespace Microsoft.Office.Visio.Server.Model;

internal sealed class HelpCopyright : MetaObject
{
	public static readonly int MetaTypeId = MetaType.Register(typeof(HelpCopyright), -1, new TypeMetadata(CreateObject)).TypeId;

	public static readonly MetaProperty HelpTopicProperty = MetaProperty.Register(0, "HelpTopic", typeof(string), MetaTypeId);

	public static readonly MetaProperty CopyrightProperty = MetaProperty.Register(1, "Copyright", typeof(string), MetaTypeId);

	public string HelpTopic
	{
		get
		{
			return (string)GetValue(HelpTopicProperty);
		}
		set
		{
			SetValue(HelpTopicProperty, value);
		}
	}

	public string Copyright
	{
		get
		{
			return (string)GetValue(CopyrightProperty);
		}
		set
		{
			SetValue(CopyrightProperty, value);
		}
	}

	internal HelpCopyright(Entry entry)
		: base(entry)
	{
	}

	private static MetaObject CreateObject(Entry entry)
	{
		return new HelpCopyright(entry);
	}
}
