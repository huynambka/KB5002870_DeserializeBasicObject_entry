namespace Microsoft.Office.Visio.Server.Model;

internal struct Connect
{
	private Shape fromShape;

	private Shape toShape;

	public Shape FromShape => fromShape;

	public Shape ToShape => toShape;

	public long FromShapeID => fromShape.ID;

	public long ToShapeID => toShape.ID;

	public Connect(Shape fromShape, Shape toShape)
	{
		this.fromShape = fromShape;
		this.toShape = toShape;
	}
}
