using System;
using System.Data;
using Microsoft.FileServices.StsomWrappers;

namespace Microsoft.FileServices;

internal interface ISearchHelper
{
	Tuple<DataTable, string> ExecuteKeywordQuerySearch(string queryText, string queryTemplate, bool hasElevationPermissions, ISPWebWrapper webWrapper, params string[] fields);
}
