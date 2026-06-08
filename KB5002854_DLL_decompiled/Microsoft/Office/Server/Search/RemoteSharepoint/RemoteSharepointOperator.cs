using System;
using System.Collections.Generic;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;
using Microsoft.Ceres.Evaluation.Operators.Utilities;
using Microsoft.Office.Server.Search.Query.Ims.DataModel.Types;

namespace Microsoft.Office.Server.Search.RemoteSharepoint;

[Operator("RemoteSharepointReader", MinInputCount = 1, MaxInputCount = 1, MinOutputCount = 1, MaxOutputCount = 1)]
[Serializable]
public class RemoteSharepointOperator : TypedOperatorBase<RemoteSharepointOperator>, ITransformationBasedOperator
{
	[Property(Name = "resultTableCollectionFieldName", DefaultValue = "result")]
	public string ResultTableCollectionFieldName { get; set; }

	public TransformationSpecification Specification { get; private set; }

	protected override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
		if (ValidationUtils.ValidateInputExists(status, inputEdges))
		{
			Specification = new TransformationSpecification();
			Specification.AddAll(0, inputEdges[0].RecordSetType);
			Specification.AddOwn(ResultTableCollectionFieldName, (ITypeDescriptor)(object)SharePointTypes.ResultTableCollectionType, canBeNull: false);
			status.SetSingleOutput(Specification.MakeOutputType());
		}
	}
}
