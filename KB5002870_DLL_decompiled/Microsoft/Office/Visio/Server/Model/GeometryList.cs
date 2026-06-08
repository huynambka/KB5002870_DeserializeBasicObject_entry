namespace Microsoft.Office.Visio.Server.Model;

internal sealed class GeometryList : MetaList<Geometry>
{
	internal GeometryList(Entry entry)
		: base(entry)
	{
	}

	public override MetaProperty GetIndexer()
	{
		return Shape.GeometryProperty;
	}
}
