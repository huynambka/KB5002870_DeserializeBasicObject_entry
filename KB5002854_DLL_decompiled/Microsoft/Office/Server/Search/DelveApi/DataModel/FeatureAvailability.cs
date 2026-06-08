using System.Collections.Generic;
using Microsoft.Office.Server.Search.DelveApi.DataModel.InternalTypes;

namespace Microsoft.Office.Server.Search.DelveApi.DataModel;

internal class FeatureAvailability : IVersionable<FeatureAvailability>
{
	public IDictionary<AvailabilityCheckedFeature, ServiceAvailability> Features { get; set; }

	public FeatureAvailability ToVersion(int version)
	{
		return this;
	}
}
