namespace Microsoft.Office.Visio.Server.Model;

internal sealed class DocumentCore : VObjectCore
{
	public new static readonly int MetaTypeId = MetaType.Register(typeof(DocumentCore), VObjectCore.MetaTypeId, new TypeMetadata(CreateObject)).TypeId;

	public new static readonly MetaProperty DocPropsProperty = MetaProperty.Register(VObjectCore.DocPropsProperty, MetaTypeId);

	private DocumentCore(Entry entry)
		: base(entry)
	{
	}

	private static MetaObject CreateObject(Entry entry)
	{
		return new DocumentCore(entry);
	}
}
