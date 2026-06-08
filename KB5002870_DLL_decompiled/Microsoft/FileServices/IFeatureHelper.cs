using System;
using Microsoft.SharePoint.Flighting;

namespace Microsoft.FileServices;

internal interface IFeatureHelper
{
	bool IsEnabled(ExpFeatureId id);

	bool IsKilled(Guid id, string lastModifiedDate, string label);
}
