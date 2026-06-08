namespace Microsoft.Office.Visio.Server.Model;

internal sealed class UserItemList : MetaMap<UserItem>
{
	public static readonly int MetaTypeId = MetaType.Register(typeof(UserItemList), -1, new TypeMetadata(CreateObject)).TypeId;

	public static readonly MetaProperty UserItemProperty = MetaProperty.RegisterNameIndexer(0, "Item", UserItem.MetaTypeId, MetaTypeId);

	private UserItemList(Entry entry)
		: base(entry)
	{
	}

	public override MetaProperty GetIndexer()
	{
		return UserItemProperty;
	}

	private static MetaObject CreateObject(Entry entry)
	{
		return new UserItemList(entry);
	}
}
