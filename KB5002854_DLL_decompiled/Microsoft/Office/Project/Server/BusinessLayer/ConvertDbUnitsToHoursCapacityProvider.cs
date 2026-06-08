using Microsoft.Office.Project.DataEdit.Util;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class ConvertDbUnitsToHoursCapacityProvider : CapacityProviderWithScaling
{
	private static double CapacityToHoursScalar = 1.6666666666666668E-07;

	internal ConvertDbUnitsToHoursCapacityProvider(IResourceCapacityProvider dbUnitsCapacityProvider)
		: base(dbUnitsCapacityProvider, CapacityToHoursScalar)
	{
	}
}
