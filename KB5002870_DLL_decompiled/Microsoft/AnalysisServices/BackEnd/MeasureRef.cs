using System;
using Microsoft.AnalysisServices.Common;

namespace Microsoft.AnalysisServices.BackEnd;

public sealed class MeasureRef : IDataModelingObjectReference<DataModelingMeasure>, IDataModelingObjectReference, IEquatable<MeasureRef>
{
	internal string TableName;

	internal string MeasureName { get; private set; }

	public string LastKnownName => MeasureName;

	public ObjectPath ObjectPath => new ObjectPath(new string[4] { "Tables", TableName, "Measures", MeasureName });

	public MeasureRef(DataModelingMeasure measure)
	{
		MeasureName = measure.Name;
		TableName = measure.Table;
	}

	internal MeasureRef(string tableName, string measureName)
	{
		TableName = tableName;
		MeasureName = measureName;
	}

	public DataModelingMeasure Resolve(DataModelingSandbox sandbox)
	{
		if (sandbox == null)
		{
			throw new ArgumentNullException("sandbox");
		}
		return sandbox.Measures[MeasureName];
	}

	public bool TryResolve(DataModelingSandbox sandbox, out DataModelingMeasure result)
	{
		if (sandbox == null)
		{
			throw new ArgumentNullException("sandbox");
		}
		return sandbox.Measures.TryGetObject(MeasureName, out result);
	}

	public bool IsValid(DataModelingSandbox sandbox)
	{
		if (sandbox == null)
		{
			throw new ArgumentNullException("sandbox");
		}
		return sandbox.Measures.Contains(MeasureName);
	}

	public override bool Equals(object obj)
	{
		MeasureRef measureRef = obj as MeasureRef;
		if (measureRef == null)
		{
			return false;
		}
		return Equals(measureRef);
	}

	public override int GetHashCode()
	{
		return MeasureName.GetHashCode();
	}

	public override string ToString()
	{
		return MeasureName;
	}

	public bool Equals(MeasureRef other)
	{
		if (other == null)
		{
			return false;
		}
		return string.CompareOrdinal(MeasureName, other.MeasureName) == 0;
	}

	public static bool operator ==(MeasureRef a, MeasureRef b)
	{
		if (object.ReferenceEquals(a, b))
		{
			return true;
		}
		if ((object)a == null || (object)b == null)
		{
			return false;
		}
		return a.Equals(b);
	}

	public static bool operator !=(MeasureRef a, MeasureRef b)
	{
		return !(a == b);
	}

	internal void SetTableName(string name)
	{
		TableName = name;
	}
}
