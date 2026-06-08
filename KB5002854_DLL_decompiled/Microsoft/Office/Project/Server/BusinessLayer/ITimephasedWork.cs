using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal interface ITimephasedWork : IEnumerable<ITimephasedIntervalData>, IEnumerable
{
	Guid Id { get; }

	string Name { get; }
}
