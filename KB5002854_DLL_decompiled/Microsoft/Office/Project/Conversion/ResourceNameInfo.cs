using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Conversion;

internal class ResourceNameInfo
{
	internal string Name { get; private set; }

	internal double Units { get; private set; }

	internal Resource.CoreType Type { get; private set; }

	internal string MatLabel { get; private set; }

	internal int RateScale { get; private set; }

	internal double Cost { get; private set; }

	internal bool IsBudget { get; private set; }

	internal ResourceNameInfo(string name, double units, Resource.CoreType type, string matLabel, int rateScale, double cost, bool isBudget)
	{
		Name = name;
		Units = units;
		Type = type;
		MatLabel = matLabel;
		RateScale = rateScale;
		Cost = cost;
		IsBudget = isBudget;
	}
}
