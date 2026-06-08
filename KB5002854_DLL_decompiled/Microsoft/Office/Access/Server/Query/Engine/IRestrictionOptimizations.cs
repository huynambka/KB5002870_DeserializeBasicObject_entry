using System.Collections.Generic;
using Microsoft.Office.Access.Server.Calculation;

namespace Microsoft.Office.Access.Server.Query.Engine;

internal interface IRestrictionOptimizations
{
	bool NeedsDynamicOptimizations { get; }

	BaseOperator PushRestrictionsToSource(ICollection<AbstractSyntaxTreeNode> astNodes);

	void PerformStaticOptimizations(PlanCompilationContext compilationContext);

	void PerformDynamicOptimizations(ExecutionContext executionContext);
}
