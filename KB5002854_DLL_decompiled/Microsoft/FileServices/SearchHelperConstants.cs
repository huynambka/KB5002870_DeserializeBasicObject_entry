using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Search.Query;

namespace Microsoft.FileServices;

internal class SearchHelperConstants
{
	internal static readonly Dictionary<string, Tuple<string, SortDirection>> SearchPropertyMap = new Dictionary<string, Tuple<string, SortDirection>>(StringComparer.OrdinalIgnoreCase)
	{
		{
			"lastModifiedDateTime asc",
			Tuple.Create<string, SortDirection>("LastModifiedTime", (SortDirection)0)
		},
		{
			"lastModifiedDateTime desc",
			Tuple.Create<string, SortDirection>("LastModifiedTime", (SortDirection)1)
		},
		{
			"createdDateTime asc",
			Tuple.Create<string, SortDirection>("Created", (SortDirection)0)
		},
		{
			"createdDateTime desc",
			Tuple.Create<string, SortDirection>("Created", (SortDirection)1)
		},
		{
			"size asc",
			Tuple.Create<string, SortDirection>("Size", (SortDirection)0)
		},
		{
			"size desc",
			Tuple.Create<string, SortDirection>("Size", (SortDirection)1)
		},
		{
			"name asc",
			Tuple.Create<string, SortDirection>("FileName", (SortDirection)0)
		},
		{
			"name desc",
			Tuple.Create<string, SortDirection>("FileName", (SortDirection)1)
		}
	};

	internal static readonly Dictionary<string, Tuple<string, SortDirection>> SWMPropertyMap = new Dictionary<string, Tuple<string, SortDirection>>(StringComparer.OrdinalIgnoreCase)
	{
		{
			"lastModifiedDateTime asc",
			Tuple.Create<string, SortDirection>("LastModifiedTime", (SortDirection)0)
		},
		{
			"lastModifiedDateTime desc",
			Tuple.Create<string, SortDirection>("LastModifiedTime", (SortDirection)1)
		},
		{
			"lastModifiedBy asc",
			Tuple.Create<string, SortDirection>("ModifiedBy", (SortDirection)0)
		},
		{
			"lastModifiedBy desc",
			Tuple.Create<string, SortDirection>("ModifiedBy", (SortDirection)1)
		}
	};
}
