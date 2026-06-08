using System;

namespace Microsoft.Office.Project.Server.Optimizer;

public class WeightStruct : IComparable
{
	public ValueType uniqueID;

	public double weight;

	public int FIO;

	public virtual int CompareTo(object obj)
	{
		if (obj.GetType() == typeof(WeightStruct))
		{
			WeightStruct weightStruct = obj as WeightStruct;
			return ((Guid)uniqueID).CompareTo(weightStruct.uniqueID);
		}
		throw new ArgumentException("object is not a WeightStruct");
	}
}
