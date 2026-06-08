namespace Microsoft.Office.Visio.Server.Model;

internal sealed class UserItem : MetaObject
{
	public static readonly int MetaTypeId = MetaType.Register(typeof(UserItem), -1, new TypeMetadata(CreateObject)).TypeId;

	public static readonly MetaProperty ValueProperty = MetaProperty.Register(0, "Value", typeof(object), MetaTypeId);

	public static readonly MetaProperty PromptProperty = MetaProperty.Register(1, "Prompt", typeof(string), MetaTypeId);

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

	public string Prompt
	{
		get
		{
			return (string)GetValue(PromptProperty);
		}
		set
		{
			SetValue(PromptProperty, value);
		}
	}

	private UserItem(Entry entry)
		: base(entry)
	{
	}

	private static MetaObject CreateObject(Entry entry)
	{
		return new UserItem(entry);
	}
}
