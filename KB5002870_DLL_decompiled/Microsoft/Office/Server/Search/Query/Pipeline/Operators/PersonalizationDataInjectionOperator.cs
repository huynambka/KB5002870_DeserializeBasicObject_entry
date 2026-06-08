using System;
using System.Collections.Generic;
using Microsoft.Ceres.ContentEngine.Operators.BuiltIn.Util;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;
using Microsoft.Ceres.Evaluation.Operators.Utilities;
using Microsoft.Office.Server.Search.Query.Ims.DataModel.Types;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Operators;

[Operator("PersonalizationDataInjection")]
[Serializable]
public class PersonalizationDataInjectionOperator : QueryPipelineOperatorBase<PersonalizationDataInjectionOperator>
{
	[Property(Name = "currentProfileIdFieldName", DisplayName = "Current User's Profile Id field", DefaultValue = "\"PersonalizationData\"", Description = "The field containing the current user's profile id.", Role = "InputField")]
	[Validate(/*Could not decode attribute arguments.*/)]
	public string CurrentProfileIdFieldName { get; set; }

	[Property(Name = "searchApplicationIdFieldName", DisplayName = "Search Service Application field", DefaultValue = "\"SearchApplicationId\"", Description = "The field containing the Search Service Application.", Role = "InputField")]
	public string SearchApplicationIdFieldName { get; set; }

	[Property(Name = "resultCollectionFieldName", DisplayName = "result collection field", DefaultValue = "\"result\"", Description = "The field containing the result collection.", Role = "InputField")]
	public string ResultTableCollectionFieldName { get; set; }

	[Property(Name = "sourceIdFieldName", DisplayName = "Source Id field", DefaultValue = "\"SourceId\"", Description = "The field containing the sourceId.", Role = "InputField")]
	[Validate(/*Could not decode attribute arguments.*/)]
	public string SourceIdField { get; set; }

	protected override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
		if (ValidationUtils.ValidateInputExists(status, inputEdges))
		{
			ValidationUtils.ValidateTypedInputFieldExistence(status, SearchApplicationIdFieldName, (ITypeDescriptor)(object)BuiltInTypes.GuidType, inputEdges);
			ValidationUtils.ValidateTypedInputFieldExistence(status, ResultTableCollectionFieldName, (ITypeDescriptor)(object)SharePointTypes.ResultTableCollectionType, inputEdges);
			base.Specification = new TransformationSpecification();
			base.Specification.AddAll(0, inputEdges[0].RecordSetType);
			status.SetSingleOutput(base.Specification.MakeOutputType());
		}
	}
}
