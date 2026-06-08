using System;

namespace Microsoft.Office.Project.DataEdit.Util;

internal class FTEConverter : IFTEConverter
{
	protected IResourceCapacityProvider CapacityProvider { get; private set; }

	internal FTEConverter(IResourceCapacityProvider capacityProvider)
	{
		CapacityProvider = capacityProvider;
	}

	public double FromWork(double work, DateTime start, DateTime end)
	{
		double capacity = CapacityProvider.GetCapacity(start, end);
		return WorkToFTE(work, capacity);
	}

	public double ToWork(double fte, DateTime start, DateTime end)
	{
		double capacity = CapacityProvider.GetCapacity(start, end);
		return FTEToWork(fte, capacity);
	}

	private static double WorkToFTE(double work, double capacity)
	{
		if (capacity == 0.0)
		{
			return 0.0;
		}
		return work / capacity;
	}

	private static double FTEToWork(double FTEValue, double capacity)
	{
		return FTEValue * capacity;
	}
}
