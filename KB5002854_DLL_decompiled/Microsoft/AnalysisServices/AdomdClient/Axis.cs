using System;

namespace Microsoft.AnalysisServices.AdomdClient;

public sealed class Axis : ISubordinateObject
{
	private CellSet cellset;

	private int axisOrdinal = -1;

	private Set set;

	private PositionCollection positions;

	private int hashCode;

	private bool hashCodeCalculated;

	public string Name => Set.AxisDataset.DataSetName;

	public Set Set => set;

	public PositionCollection Positions => positions;

	object ISubordinateObject.Parent => cellset;

	int ISubordinateObject.Ordinal => axisOrdinal;

	Type ISubordinateObject.Type => typeof(Axis);

	internal Axis(AdomdConnection connection, IDSFDataSet dataset, string cubeName, CellSet cellSet, int axisOrdinal)
	{
		cellset = cellSet;
		this.axisOrdinal = axisOrdinal;
		set = new Set(connection, dataset, cubeName, this);
		positions = new PositionCollection(connection, set, cubeName);
	}

	public override string ToString()
	{
		return Name;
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

	public static bool operator ==(Axis o1, Axis o2)
	{
		return object.Equals(o1, o2);
	}

	public static bool operator !=(Axis o1, Axis o2)
	{
		return !(o1 == o2);
	}
}
