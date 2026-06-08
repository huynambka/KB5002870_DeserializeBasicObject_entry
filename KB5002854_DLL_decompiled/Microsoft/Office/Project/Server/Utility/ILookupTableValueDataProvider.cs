using System;

namespace Microsoft.Office.Project.Server.Utility;

internal interface ILookupTableValueDataProvider
{
	Guid LookupTableUid { get; }

	bool IsLeafNode { get; }
}
