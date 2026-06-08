using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Search.Query.Rules;

namespace Microsoft.Office.Server.Search.Query.Pipeline.RuleEvaluation;

internal sealed class BoundVariable
{
	public BoundVariableDefinition Definition { get; set; }

	public string StringValue { get; set; }

	public List<Guid> TermIdValues { get; set; }
}
