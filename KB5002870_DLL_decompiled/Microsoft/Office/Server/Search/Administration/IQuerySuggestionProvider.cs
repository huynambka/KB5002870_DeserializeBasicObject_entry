using Microsoft.Ceres.ContentEngine.ComponentClient;
using Microsoft.Ceres.ContentEngine.Services.ContentIntegrationEngine;

namespace Microsoft.Office.Server.Search.Administration;

internal interface IQuerySuggestionProvider
{
	bool Enabled { get; set; }

	string GetFlowName();

	string GetDictionaryName();

	FlowExecutionInfo GetLastExecutionInfo();

	void Execute(CtsConnection connection);

	void Configure(SearchServiceApplication ssa);
}
