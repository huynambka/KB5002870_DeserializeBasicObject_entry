using Microsoft.Ceres.SearchCore.Admin.Model;
using Microsoft.Ceres.SearchCore.Utils.Topology;

namespace Microsoft.Office.Server.Search.Administration.Topology;

internal interface IIndexSystemModelFactory
{
	IndexSystemModel CreateModel(SearchIndexSystemInfo indexSystemInfo, bool maintainSnapshots, bool pause);

	IndexSystemSchema CreateSchema();
}
