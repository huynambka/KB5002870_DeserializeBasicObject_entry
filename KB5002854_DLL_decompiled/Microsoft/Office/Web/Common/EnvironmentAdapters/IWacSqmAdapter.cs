using System.Collections.Generic;
using Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

public interface IWacSqmAdapter : ISqmAdapter
{
	WacHostId WacHostId { get; }

	IDictionary<Sqm.Datapoint, uint> GetCommonDatapoints();
}
