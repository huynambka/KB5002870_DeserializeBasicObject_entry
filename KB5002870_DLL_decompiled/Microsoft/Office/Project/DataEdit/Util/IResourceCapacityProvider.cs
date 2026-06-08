using System;

namespace Microsoft.Office.Project.DataEdit.Util;

internal interface IResourceCapacityProvider
{
	double GetCapacity(DateTime intervalStart, DateTime intervalEnd);
}
