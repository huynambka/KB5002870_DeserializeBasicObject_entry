namespace Microsoft.Office.Visio.Server.Model;

internal sealed class ReviewerList : MetaMap<Reviewer>
{
	public static readonly int MetaTypeId = MetaType.Register(typeof(ReviewerList), -1, new TypeMetadata(CreateObject)).TypeId;

	public static readonly MetaProperty ReviewerProperty = MetaProperty.RegisterNameIndexer(0, "Item", Reviewer.MetaTypeId, MetaTypeId);

	private ReviewerList(Entry entry)
		: base(entry)
	{
	}

	public override MetaProperty GetIndexer()
	{
		return ReviewerProperty;
	}

	private static MetaObject CreateObject(Entry entry)
	{
		return new ReviewerList(entry);
	}
}
