namespace Microsoft.Office.Visio.Server.Model;

internal sealed class ActionTagList : MetaMap<ActionTag>
{
	public static readonly int MetaTypeId = MetaType.Register(typeof(ActionTagList), -1, new TypeMetadata(CreateObject)).TypeId;

	public static readonly MetaProperty ActionTagProperty = MetaProperty.RegisterNameIndexer(0, "Item", ActionTag.MetaTypeId, MetaTypeId);

	private ActionTagList(Entry entry)
		: base(entry)
	{
	}

	public override MetaProperty GetIndexer()
	{
		return ActionTagProperty;
	}

	private static MetaObject CreateObject(Entry entry)
	{
		return new ActionTagList(entry);
	}
}
