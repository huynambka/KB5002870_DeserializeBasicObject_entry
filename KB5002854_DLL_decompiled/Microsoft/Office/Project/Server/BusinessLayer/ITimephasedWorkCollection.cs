using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal interface ITimephasedWorkCollection : IEnumerable<ITimephasedWork>, IEnumerable
{
	Guid Id { get; }

	string Name { get; }
}
