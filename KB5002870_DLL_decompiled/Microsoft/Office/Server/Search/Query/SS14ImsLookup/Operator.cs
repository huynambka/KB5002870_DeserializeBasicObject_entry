using System;
using System.Collections.Generic;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.Utilities;
using Microsoft.Office.Server.Search.Query.Ims.DataModel.Types;

namespace Microsoft.Office.Server.Search.Query.SS14ImsLookup;

[Operator("SS14ImsLookup")]
[Serializable]
public class Operator : TypedOperatorBase<Operator>, ITransformationBasedOperator
{
	internal const string SchemaInputQueryPropertiesField = "QueryProperties";

	internal const string SchemaOutputResultField = "Result";

	internal const string SchemaOptionalInputTextualQueryField = "TextualQueryText";

	public TransformationSpecification Specification { get; private set; }

	protected override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
		ValidationUtils.ValidateInputExists(status, inputEdges);
		Specification = new TransformationSpecification();
		Specification.AddOwn("Result", (ITypeDescriptor)(object)SharePointTypes.ResultTableCollectionType, canBeNull: false);
		status.SetSingleOutput(Specification.MakeOutputType());
	}
}
