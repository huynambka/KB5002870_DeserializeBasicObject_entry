using System;
using System.Collections.Generic;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;
using Microsoft.Ceres.Evaluation.Operators.Utilities;

namespace Microsoft.Office.Server.Search.TermStore.Operators;

[Operator("TermStoreLookup", MinInputCount = 1, MaxInputCount = 1, MinOutputCount = 1, MaxOutputCount = 1, InputOutputRelation = InputOutputRelation.Build, Description = "This operator receives input records each targeted a specific subset of terms in the keyword default Termstore.It returns a list of records with one record for each label of each term in subset.")]
[Serializable]
internal sealed class TermStoreLookupOperator : TypedOperatorBase<TermStoreLookupOperator>
{
	internal enum DicionaryType
	{
		CompanyInclusionDictionary,
		CompanyExclusionDictionary,
		SpellingInclusionDictionary,
		SpellingExclusionDictionary,
		Other
	}

	public const string SSAField = "SSA";

	public const string TenantField = "Tenant";

	public const string TermSetField = "TermSet";

	public const string ParentTermField = "ParentTerm";

	public const string LogicalDictionaryField = "LogicalDictionary";

	public const string OutputLabelField = "Label";

	public const string OutputIsDefaultField = "isDefault";

	public const string OutputLCIDField = "LCID";

	public const string OutputTermField = "Term";

	public const string OutputIsAvailableForTaggingField = "isAvailableForTagging";

	public const string OutputCustomPropertiesField = "CustomProperties";

	internal DicionaryType TermSetDictionaryType;

	[Property(Name = "BufferSize", Description = "Maximum number of input records that operator can accumulate before data is read from the Termstore", DefaultValue = "100")]
	public int BufferSize { get; set; }

	[Property(Name = "sizeLimit", Description = "Maximum number of term labels per tenant per dictionary. A value of zero disables the size limit check.", DefaultValue = "0")]
	public int SizeLimit { get; set; }

	[Property(Name = "dictionaryName", DisplayName = "Dictionary Name")]
	public string DictionaryName { get; set; }

	[Property(Name = "correlationId", DisplayName = "Correlation ID")]
	public string CorrelationId { get; set; }

	internal TermStoreLookupOperator()
	{
		BufferSize = 100;
	}

	protected override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
		ValidationUtils.ValidateTypedInputFieldExistence(status, "SSA", (ITypeDescriptor)(object)BuiltInTypes.GuidType, inputEdges);
		ValidationUtils.ValidateTypedInputFieldExistence(status, "Tenant", (ITypeDescriptor)(object)BuiltInTypes.GuidType, inputEdges);
		ValidationUtils.ValidateTypedInputFieldExistence(status, "TermSet", (ITypeDescriptor)(object)BuiltInTypes.GuidType, inputEdges);
		ValidationUtils.ValidateTypedInputFieldExistence(status, "ParentTerm", (ITypeDescriptor)(object)BuiltInTypes.GuidType, inputEdges);
		ValidationUtils.ValidateTypedInputFieldExistence(status, "LogicalDictionary", (ITypeDescriptor)(object)BuiltInTypes.Int32Type, inputEdges);
		if (status.Status != ValidationStatus.Error)
		{
			if (DictionaryName == null)
			{
				DictionaryName = string.Empty;
			}
			if (CorrelationId == null)
			{
				CorrelationId = string.Empty;
			}
			if (SizeLimit < 0)
			{
				SizeLimit = 0;
			}
			switch (DictionaryName)
			{
			case "Microsoft.UserDictionaries.EntityExtraction.Companies.Inclusions":
				TermSetDictionaryType = DicionaryType.CompanyInclusionDictionary;
				break;
			case "Microsoft.UserDictionaries.EntityExtraction.Companies.Exclusions":
				TermSetDictionaryType = DicionaryType.CompanyExclusionDictionary;
				break;
			case "Microsoft.UserDictionaries.Spellcheck.Inclusions":
				TermSetDictionaryType = DicionaryType.SpellingInclusionDictionary;
				break;
			case "Microsoft.UserDictionaries.Spellcheck.DontSuggest":
				TermSetDictionaryType = DicionaryType.SpellingExclusionDictionary;
				break;
			default:
				TermSetDictionaryType = DicionaryType.Other;
				break;
			}
			RecordTypeDescriptorBuilder val = RecordTypeDescriptors.Builder();
			val.AddField("Label", (ITypeDescriptor)(object)BuiltInTypes.StringType, false);
			val.AddField("Tenant", (ITypeDescriptor)(object)BuiltInTypes.GuidType, false);
			val.AddField("Term", (ITypeDescriptor)(object)BuiltInTypes.GuidType, false);
			val.AddField("LCID", (ITypeDescriptor)(object)BuiltInTypes.Int32Type, false);
			val.AddField("isDefault", (ITypeDescriptor)(object)BuiltInTypes.BooleanType, false);
			val.AddField("isAvailableForTagging", (ITypeDescriptor)(object)BuiltInTypes.BooleanType, false);
			val.AddField("CustomProperties", (ITypeDescriptor)(object)BuiltInTypes.BucketType, false);
			val.AddField("LogicalDictionary", (ITypeDescriptor)(object)BuiltInTypes.Int32Type, true);
			status.SetSingleOutput(RecordSetTypeDescriptors.Create(val.Build()));
		}
	}
}
