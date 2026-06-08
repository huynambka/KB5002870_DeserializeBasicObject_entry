namespace Microsoft.Office.Visio.Server.Model;

internal sealed class LayerList : MetaList<Layer>
{
	public static readonly int MetaTypeId = MetaType.Register(typeof(LayerList), -1, new TypeMetadata(CreateObject)).TypeId;

	public static readonly MetaProperty LayerProperty = MetaProperty.RegisterIndexer(0, "Layer", Layer.MetaTypeId, MetaTypeId);

	internal LayerList(Entry entry)
		: base(entry)
	{
	}

	public override MetaProperty GetIndexer()
	{
		return LayerProperty;
	}

	private static MetaObject CreateObject(Entry entry)
	{
		return new LayerList(entry);
	}
}
