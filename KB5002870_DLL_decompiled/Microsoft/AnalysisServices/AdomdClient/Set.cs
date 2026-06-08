using System;

namespace Microsoft.AnalysisServices.AdomdClient;

public sealed class Set : ISubordinateObject
{
	private HierarchyCollection hierarchies;

	private TupleCollection tuples;

	private IDSFDataSet axisDataset;

	private string cubeName;

	private Axis axis;

	private int hashCode;

	private bool hashCodeCalculated;

	internal IDSFDataSet AxisDataset => axisDataset;

	public HierarchyCollection Hierarchies => hierarchies;

	public TupleCollection Tuples => tuples;

	object ISubordinateObject.Parent => axis;

	int ISubordinateObject.Ordinal => 0;

	Type ISubordinateObject.Type => typeof(Set);

	internal Axis ParentAxis => axis;

	internal Set(AdomdConnection connection, IDSFDataSet dataset, string cubeName, Axis axis)
	{
		axisDataset = dataset;
		this.cubeName = cubeName;
		hierarchies = new HierarchyCollection(connection, this, cubeName);
		tuples = new TupleCollection(connection, this, cubeName);
		this.axis = axis;
	}

	public override int GetHashCode()
	{
		if (!hashCodeCalculated)
		{
			hashCode = AdomdUtils.GetHashCode(this);
			hashCodeCalculated = true;
		}
		return hashCode;
	}

	public override bool Equals(object obj)
	{
		return AdomdUtils.Equals(this, obj as ISubordinateObject);
	}

	public static bool operator ==(Set o1, Set o2)
	{
		return object.Equals(o1, o2);
	}

	public static bool operator !=(Set o1, Set o2)
	{
		return !(o1 == o2);
	}
}
