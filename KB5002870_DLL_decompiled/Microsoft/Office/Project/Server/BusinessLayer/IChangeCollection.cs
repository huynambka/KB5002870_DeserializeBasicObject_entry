using System.Collections;
using System.Collections.Generic;
using Microsoft.SharePoint;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal interface IChangeCollection : IEnumerable<IChange>, IEnumerable
{
	int Count { get; }

	SPChangeToken LastChangeToken { get; }

	IChangeCollection NextChanges { get; }
}
