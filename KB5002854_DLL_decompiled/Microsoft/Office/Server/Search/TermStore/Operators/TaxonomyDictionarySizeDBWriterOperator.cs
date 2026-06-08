using System;
using System.Collections.Generic;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;
using Microsoft.Ceres.Evaluation.Operators.Utilities;

namespace Microsoft.Office.Server.Search.TermStore.Operators;

[Operator("TaxonomyDictionarySizeDBWriter", MinInputCount = 1, MaxInputCount = 1, MinOutputCount = 1, MaxOutputCount = 1, InputOutputRelation = InputOutputRelation.Identity, Description = "This operator updates taxonomy dictionary size in the search settings db based on a number of records passed through for a given logical dictionary")]
[Serializable]
internal sealed class TaxonomyDictionarySizeDBWriterOperator : TypedOperatorBase<TaxonomyDictionarySizeDBWriterOperator>, ITransformationBasedOperator
{
	public const string LogicalDictionaryField = "LogicalDictionary";

	internal const string SProcName = "proc_MSS_UpdateTaxonomyDictionarySizes";

	internal const string SizesParameterName = "@Sizes";

	internal const string IdColumnName = "Id";

	internal const string CompiledTermsCountColumnName = "CompiledTermsCount";

	[Property(Name = "connectionString", DisplayName = "Connection string")]
	public string ConnectionString { get; set; }

	public TransformationSpecification Specification { get; private set; }

	internal TaxonomyDictionarySizeDBWriterOperator()
	{
	}

	protected override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
		if (ValidationUtils.ValidateInputExists(status, inputEdges))
		{
			ValidationUtils.ValidateTypedInputFieldExistence(status, "LogicalDictionary", (ITypeDescriptor)(object)BuiltInTypes.Int32Type, inputEdges);
			ValidationUtils.ValidatePropertySet(status, ConnectionString, "connectionString");
			if (status.Status != ValidationStatus.Error)
			{
				Specification = new TransformationSpecification();
				Specification.AddAll(0, inputEdges[0].RecordSetType);
				status.SetSingleOutput(Specification.MakeOutputType());
			}
		}
	}
}
