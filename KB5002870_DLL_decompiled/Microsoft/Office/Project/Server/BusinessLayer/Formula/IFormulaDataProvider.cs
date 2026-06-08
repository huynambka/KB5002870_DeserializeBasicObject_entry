using System;
using System.Collections.Generic;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal interface IFormulaDataProvider : IFieldEvaluator, IParserFormulaDataProvider
{
	IEnumerable<int> EntityIds();

	IEnumerable<int> FormulaFields(int entityId);

	IEnumerable<int> FormulaFields(int entityId, bool includeNonFormulaGIFields);

	FieldType FormulaFieldType(int entityId, int fieldId);

	Expression GetFormula(int entityId, int fieldId);

	void SetData(int entityId, Guid nodeId, int fieldId, object value);

	IEnumerable<Guid> FormulaNodes(int entityId);

	bool UsesFormula(int entityId, Guid nodeId, int fieldId);

	bool UsesSummaryNodes(int entityId);

	bool IsSummaryNode(int entityId, Guid nodeId);

	Guid GetTopLevelSummaryNode(int entityId);

	Guid[] GetChildNodes(int entityId, Guid nodeId);

	RollupType GetRollupType(int entityId, int fieldId);

	int GetNumDescendants(Guid taskUid);
}
