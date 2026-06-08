namespace Microsoft.Office.Visio.Server.Model;

internal sealed class LayerMembership : MetaObject
{
	public static readonly int MetaTypeId = MetaType.Register(typeof(LayerMembership), -1, new TypeMetadata(CreateObject)).TypeId;

	public static readonly MetaProperty LayerMemberProperty = MetaProperty.Register(0, "LayerMember", typeof(string), MetaTypeId);

	public string LayerMember
	{
		get
		{
			return (string)GetValue(LayerMemberProperty);
		}
		set
		{
			SetValue(LayerMemberProperty, value);
		}
	}

	internal LayerMembership(Entry entry)
		: base(entry)
	{
	}

	private static MetaObject CreateObject(Entry entry)
	{
		return new LayerMembership(entry);
	}
}
