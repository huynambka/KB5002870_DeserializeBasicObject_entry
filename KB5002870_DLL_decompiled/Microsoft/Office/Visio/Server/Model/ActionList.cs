namespace Microsoft.Office.Visio.Server.Model;

internal sealed class ActionList : MetaMap<ActionItem>
{
	public static readonly int MetaTypeId = MetaType.Register(typeof(ActionList), -1, new TypeMetadata(CreateObject)).TypeId;

	public static readonly MetaProperty ActionItemProperty = MetaProperty.RegisterNameIndexer(0, "Item", ActionItem.MetaTypeId, MetaTypeId);

	private ActionList(Entry entry)
		: base(entry)
	{
	}

	public override MetaProperty GetIndexer()
	{
		return ActionItemProperty;
	}

	private static MetaObject CreateObject(Entry entry)
	{
		return new ActionList(entry);
	}
}
