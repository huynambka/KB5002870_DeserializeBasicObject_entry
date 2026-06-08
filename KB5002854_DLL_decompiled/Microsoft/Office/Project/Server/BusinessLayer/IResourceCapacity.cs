using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal interface IResourceCapacity : IEnumerable<ITimephasedIntervalData>, IEnumerable
{
	Guid ResourceUid { get; }

	string ResourceName { get; }
}
