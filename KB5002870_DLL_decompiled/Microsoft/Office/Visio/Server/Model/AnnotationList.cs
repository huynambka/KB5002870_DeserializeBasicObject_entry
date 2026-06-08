namespace Microsoft.Office.Visio.Server.Model;

internal sealed class AnnotationList : MetaMap<Annotation>
{
	public static readonly int MetaTypeId = MetaType.Register(typeof(AnnotationList), -1, new TypeMetadata(CreateObject)).TypeId;

	public static readonly MetaProperty AnnotationProperty = MetaProperty.RegisterNameIndexer(0, "Item", Annotation.MetaTypeId, MetaTypeId);

	private AnnotationList(Entry entry)
		: base(entry)
	{
	}

	public override MetaProperty GetIndexer()
	{
		return AnnotationProperty;
	}

	private static MetaObject CreateObject(Entry entry)
	{
		return new AnnotationList(entry);
	}
}
