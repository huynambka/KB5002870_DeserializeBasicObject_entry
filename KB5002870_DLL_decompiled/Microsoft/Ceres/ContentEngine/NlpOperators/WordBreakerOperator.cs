using System;
using System.Collections.Generic;
using Microsoft.Ceres.ContentEngine.Operators.BuiltIn.Util;
using Microsoft.Ceres.ContentEngine.Operators.Iterators;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;

namespace Microsoft.Ceres.ContentEngine.NlpOperators;

[Operator("WordBreaker", MinOutputCount = 1, MinInputCount = 1, MaxOutputCount = 1, MaxInputCount = 1)]
[Serializable]
public class WordBreakerOperator : AbstractExtractingOperator<WordBreakerOperator>, IIterableOperator
{
	internal const string PropertiesFieldRequiredAsBucketForPartialProcessing = "The propertiesField property must be set to the name of an existing bucket field if the enablePartialProcessing is set.";

	internal const string AnnotateTokenSegmentsIsIgnoredForQueryTrees = "The property annotateTokenSegments is implicitly False for query tree inputs. The found setting of annotateTokenSegments=True is ignored.";

	internal const string QueryTokenWeightValueError = "The value of the queryTokenWeight property must be larger than 0.";

	internal const string ErrorCodeFieldError = "The error code field is not present in the input schema or is of the wrong type.";

	[Property(Name = "languageField", DisplayName = "_Language field", DefaultValue = "\"language\"", Description = "The field containing the text's language.", Example = "languageField=\"lang\"", Role = "InputField")]
	[Validate(/*Could not decode attribute arguments.*/)]
	public string LanguageField { get; set; }

	protected override string ProducedName => "token";

	[Property(Name = "tokenAnnotationName", Description = "The annotation name for generated tokens.", DisplayName = "Token Annotation Name", DefaultValue = "\"token\"")]
	[Validate(Mandatory = true)]
	public string TokenAnnotationName { get; set; }

	[Property(Name = "altTokenAnnotationName", Description = "The annotation name for generated alternative tokens.", DisplayName = "AltToken Annotation Name", DefaultValue = "\"alttoken\"")]
	[Validate(Mandatory = true)]
	public string AltTokenAnnotationName { get; set; }

	[Property(Name = "annotateTokenSegments", Description = "Whether token segments should be annotated or used in query tree expansion.", DisplayName = "Annotate Token Segments", DefaultValue = "true")]
	public bool AnnotateTokenSegments { get; set; }

	[Property(Name = "annotateNGramsForTokenSegments", Description = "Whether n-gramming should be applied on token segments.", DisplayName = "Annotate N-Grams For Token Segments", DefaultValue = "false")]
	public bool AnnotateNGramsForTokenSegments { get; set; }

	[Property(Name = "prefixAllQueryTerms", Description = "Whether all query terms are processed into prefix terms", DisplayName = "Prefix All Query Terms", DefaultValue = "false")]
	public bool PrefixAllQueryTerms { get; set; }

	[Property(Name = "enablePartialProcessing", Description = "Whether partial processing is acceptable (will be logged and flagged in the propertiesField that has to exist then).", DisplayName = "Enable Partial Processing", DefaultValue = "false")]
	public bool EnablePartialProcessing { get; set; }

	[Property(Name = "propertiesField", Description = "Field name of the managed properties bucket field (mandatory if enablePartialProcessing is true).", DisplayName = "Managed Properties Bucket Field Name", DefaultValue = "\"ManagedPropertiesBucket\"")]
	public string PropertiesField { get; set; }

	[Property(Name = "errorCodeField")]
	public string ErrorCodeField { get; set; }

	[Property(Name = "errorCodeValue")]
	public int ErrorCodeValue { get; set; }

	[Property(Name = "errorTagsField")]
	public string ErrorTagsField { get; set; }

	[Property(Name = "errorPropertiesField")]
	public string ErrorPropertiesField { get; set; }

	[Property(Name = "isEDiscoveryFieldName")]
	public string IsEDiscoveryFieldName { get; set; }

	[Property(Name = "indexSystem", Description = "The field contains IndexSystem", DisplayName = "IndexSystem", DefaultValue = "IndexSystem")]
	public string IndexSystem { get; set; }

	[Property(Name = "tenantIdFieldName", Description = "The field contains TenantId", DisplayName = "TenantId", DefaultValue = "TenantId")]
	public string TenantIdFieldName { get; set; }

	[Property(Name = "siteCollectionIdFieldName", Description = "Name of the input field containing the siteCollectionId", DisplayName = "SiteId", DefaultValue = "SiteId")]
	public string SiteCollectionIdFieldName { get; set; }

	[Property(Name = "timeoutSeconds", Description = "Number of seconds available for processing one field. The consequence of the timeout is controlled via the enablePartialProcessing property.", DisplayName = "Timeout in Seconds", DefaultValue = "30")]
	[Validate(/*Could not decode attribute arguments.*/)]
	public new int TimeoutSeconds { get; set; }

	[Property(Name = "queryTokenWeight", Description = "Weight of tokens produced by the wordbreaker; only used in query processing. The value should be larger than 0; 1 is the default weight.", DisplayName = "Weight of Tokens Used in Queries")]
	public double QueryTokenWeight { get; set; }

	[Property(Name = "maxAnnotations", Description = "Maximal number of annotation produced when processing one field (set to null to deactivate this limit). The consequence of the exceeding the threshold is controlled via the enablePartialProcessing property.", DisplayName = "Maximal Annotations", DefaultValue = "null")]
	[Validate(/*Could not decode attribute arguments.*/)]
	public int? MaxAnnotations { get; set; }

	[Property(Name = "maxInput", Description = "Maximal number of characters of the input processed for each field (set to null to deactivate this limit). The consequence of the exceeding the threshold is controlled via the enablePartialProcessing property.", DisplayName = "Maximal Input Characters", DefaultValue = "null")]
	[Validate(/*Could not decode attribute arguments.*/)]
	public int? MaxInput { get; set; }

	[Property(Name = "idField", Description = "Field name of the field containing the id of the document contained in the record (auto-selected is \"Path\" if present).", DisplayName = "Document Id Field Name", DefaultValue = "null")]
	[Validate(/*Could not decode attribute arguments.*/)]
	public string IdField { get; set; }

	[Property(Name = "fieldListProvider")]
	public string FieldListProvider { get; set; }

	[Property(Name = "fieldList")]
	public IList<string> FieldList { get; set; }

	[Property(Name = "fieldListProviderPredicate")]
	public string Predicate { get; set; }

	[Property(Name = "fieldListProviderArguments")]
	public IDictionary<string, string> ProviderArguments { get; set; }

	public string IterationFieldName => base.InputField;

	public string IterationFieldType => "Textual";

	[Property(Name = "managedPropertiesInfoFieldName", Description = "The name of the input field containing information about managed properties that have been mapped for the current document", DisplayName = "Name of the field containing managed properties info")]
	public string ManagedPropertiesInfoFieldName { get; set; }

	[Property(Name = "booleanFieldName", Description = "The name of a boolean field that contains a boolean value of the field being iterated", DisplayName = "Name of a boolean field in word breaker indicates whether current iteration should use language neurtral word breaker", DefaultValue = "IsLanguageNeutralField")]
	public string BooleanFieldName { get; set; }

	public bool IsIterating { get; set; }

	public IList<string> AdditionalFields
	{
		get
		{
			List<string> list = new List<string>();
			list.Add(LanguageField);
			if (EnablePartialProcessing && PropertiesField != null)
			{
				list.Add(PropertiesField);
			}
			if (EnablePartialProcessing && !string.IsNullOrEmpty(ErrorCodeField))
			{
				list.Add(ErrorCodeField);
			}
			if (ManagedPropertiesInfoFieldName != null)
			{
				list.Add(ManagedPropertiesInfoFieldName);
			}
			if (IdField != null)
			{
				list.Add(IdField);
			}
			return list;
		}
	}

	public WordBreakerOperator()
	{
		CieValidationUtils.PopulateDefaultValues((NamedPlugIn)this, true);
		AnnotateTokenSegments = true;
		AnnotateNGramsForTokenSegments = false;
		EnablePartialProcessing = false;
		TimeoutSeconds = 30;
		QueryTokenWeight = 1.0;
		MaxAnnotations = null;
		MaxInput = null;
		IdField = null;
		Predicate = "NOT NoWordBreaker";
	}

	protected override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
		if (status == null)
		{
			throw new ArgumentNullException("status");
		}
		IRecordTypeDescriptor val = ((base.MainEdgePosition < inputEdges.Count) ? inputEdges[base.MainEdgePosition].RecordSetType.RecordType : null);
		if (val != null && val.Contains("Path"))
		{
			IdField = "Path";
		}
		ValidateAndTypeWithoutDefaults(status, inputEdges);
		CieValidationUtils.Validate((OperatorBase)this, status, inputEdges);
		if (QueryTokenWeight < 0.0)
		{
			status.AddError("The value of the queryTokenWeight property must be larger than 0.");
		}
		if (EnablePartialProcessing)
		{
			if (PropertiesField == null)
			{
				status.AddError("The propertiesField property must be set to the name of an existing bucket field if the enablePartialProcessing is set.");
			}
			else if (val != null)
			{
				int num = val.Position(PropertiesField);
				if (num < 0 || !(val[num].Type is BucketType))
				{
					status.AddError("The propertiesField property must be set to the name of an existing bucket field if the enablePartialProcessing is set.");
				}
				if (!string.IsNullOrEmpty(ErrorCodeField))
				{
					num = val.Position(ErrorCodeField);
					if (num < 0 || !(val[num].Type is Int32Type))
					{
						status.AddError("The error code field is not present in the input schema or is of the wrong type.");
					}
				}
			}
		}
		if (AnnotateTokenSegments && !base.InputIsTextual)
		{
			status.AddWarning("The property annotateTokenSegments is implicitly False for query tree inputs. The found setting of annotateTokenSegments=True is ignored.");
		}
		SetOutputType(status, inputEdges);
	}

	protected override void OnDuplicate(NamedPlugIn copy)
	{
		WordBreakerOperator wordBreakerOperator = (WordBreakerOperator)copy;
		wordBreakerOperator.FieldListProvider = FieldListProvider;
	}
}
