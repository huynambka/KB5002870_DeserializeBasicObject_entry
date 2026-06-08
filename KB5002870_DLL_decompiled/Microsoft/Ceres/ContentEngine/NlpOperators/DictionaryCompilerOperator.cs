using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Microsoft.Ceres.ContentEngine.NlpOperators.Dictionary.Compilation;
using Microsoft.Ceres.ContentEngine.NlpOperators.Dictionary.Deployment;
using Microsoft.Ceres.ContentEngine.Operators;
using Microsoft.Ceres.ContentEngine.Operators.BuiltIn;
using Microsoft.Ceres.ContentEngine.Operators.BuiltIn.Util;
using Microsoft.Ceres.ContentEngine.RecordType;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.BuiltIn.Basic;
using Microsoft.Ceres.Evaluation.Operators.Compound;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;
using Microsoft.Ceres.Evaluation.Operators.Utilities;
using Microsoft.Ceres.NlpBase.Dictionaries.MultiTenancyAndCompression;
using Microsoft.Ceres.NlpBase.DictionaryInterface;

namespace Microsoft.Ceres.ContentEngine.NlpOperators;

[Operator("CompileDictionary", MinInputCount = 1, MaxInputCount = 20, MinOutputCount = 0, MaxOutputCount = 1, Description = "Creates dictionaries based on the input.", Example = "", InputOutputRelation = InputOutputRelation.Build)]
[Serializable]
public class DictionaryCompilerOperator : DictionaryCompilerOperatorBase<DictionaryCompilerOperator>, ICompoundOperator
{
	internal const string NeitherOutputfieldNorFilenameGiven = "Neither OutputField nor Filename given.";

	internal const string SigningkeyfilePropertyCannotBeNullOrEmpty = "SigningKeyFile property cannot be null or empty.";

	internal const string FileExtensionsAutAndFtautAreNotAllowed = "File extensions .aut and .ftaut are not allowed.";

	internal const string SigningkeyfileDoesnTExist = "SigningKeyFile doesn't exist: {0}.";

	internal const string KeyFieldsMustNotBeNullable = "Field {0} is nullable. Primary Key and Secondary Keys must not be nullable.";

	internal const string OutputFieldEmpty = "OutputField must not be empty.";

	internal const string InvalidTransformationSpecified = "The specified transformation {0} is not valid.";

	private readonly ITypeDescriptor[] allowedTypes = (ITypeDescriptor[])(object)new ITypeDescriptor[9]
	{
		(ITypeDescriptor)BuiltInTypes.BooleanType,
		(ITypeDescriptor)BuiltInTypes.DecimalType,
		(ITypeDescriptor)BuiltInTypes.DateTimeType,
		(ITypeDescriptor)BuiltInTypes.DoubleType,
		(ITypeDescriptor)BuiltInTypes.GuidType,
		(ITypeDescriptor)BuiltInTypes.Int32Type,
		(ITypeDescriptor)BuiltInTypes.Int64Type,
		(ITypeDescriptor)BuiltInTypes.SafeStringType,
		(ITypeDescriptor)BuiltInTypes.StringType
	};

	private IEnumerable<string> secondaryKeyFields;

	private string dictionaryName;

	[Property(Name = "secondaryKeyFields", DisplayName = "Secondary Key fields", Role = "InputFields", Description = "The fields that should be used as secondary keys.")]
	public IEnumerable<string> SecondaryKeyFields
	{
		get
		{
			return secondaryKeyFields;
		}
		set
		{
			secondaryKeyFields = value;
		}
	}

	[Property(Name = "transformation", DisplayName = "Transformation to apply prior to dictionary compilation", DefaultValue = "\"None\"")]
	public Transformation Transformation { get; set; }

	[Property(Name = "transformationType", DisplayName = "Transformation to apply prior to dictionary compilation")]
	public string TransformationType { get; set; }

	[Property(Name = "outputField", DisplayName = "OutputField", Description = "Name of output field to create and write dictionary to", DefaultValue = "\"Dictionary\"")]
	[Validate(NoValidationIfNull = true)]
	public string OutputField { get; set; }

	public string OutputFieldProperties { get; private set; }

	public string OutputFieldManipulationPipeline { get; private set; }

	[Property(Name = "correlationId", DisplayName = "Correlation ID")]
	public string CorrelationId { get; set; }

	[Property(Name = "performanceCounterMatches", DisplayName = "Performance Counter Matches")]
	public string PerformanceCounterMatches { get; set; }

	[Property(Name = "performanceCounterEntries", DisplayName = "Performance Counter Entries")]
	public string PerformanceCounterEntries { get; set; }

	public string DictionaryName
	{
		get
		{
			if (dictionaryName == null)
			{
				dictionaryName = "unknown";
				foreach (OperatorBase downstreamOperator in ((OperatorBase)(object)this).GetDownstreamOperators((OperatorBase x) => x is DictionaryRepositoryWriterOperator))
				{
					if (downstreamOperator is DictionaryRepositoryWriterOperator dictionaryRepositoryWriterOperator)
					{
						dictionaryName = dictionaryRepositoryWriterOperator.AssemblyName;
						break;
					}
				}
			}
			return dictionaryName;
		}
	}

	public ReplacementSpecification Replacement
	{
		get
		{
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Expected O, but got Unknown
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Expected O, but got Unknown
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0172: Expected O, but got Unknown
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_0180: Expected O, but got Unknown
			//IL_0180: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Expected O, but got Unknown
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0255: Unknown result type (might be due to invalid IL or missing references)
			//IL_025c: Expected O, but got Unknown
			OperatorFlow operatorFlow = new OperatorFlow();
			ReplacementSpecification replacementSpecification = new ReplacementSpecification(operatorFlow);
			SortOperator val = new SortOperator();
			((OperatorBase)(object)val).Label = ((OperatorBase)(object)this).Label + ".SortOperator";
			((OperatorBase)(object)val).LabelNamespace = ((OperatorBase)(object)this).LabelNamespace;
			val.MaxMemoryInBytes = base.MaxMemoryInBytes / 5;
			SortOperator val2 = val;
			val2.AddSortField(base.KeyField, true);
			operatorFlow.AddOperator((OperatorBase)(object)val2);
			OperatorBase operatorBase = (OperatorBase)(object)val2;
			List<OperatorBase> list = new List<OperatorBase>();
			if (secondaryKeyFields != null)
			{
				DictionaryCompilerConverterOperatorInternal dictionaryCompilerConverterOperatorInternal = new DictionaryCompilerConverterOperatorInternal();
				dictionaryCompilerConverterOperatorInternal.KeyField = base.KeyField;
				dictionaryCompilerConverterOperatorInternal.SecondaryKeyFields = SecondaryKeyFields;
				dictionaryCompilerConverterOperatorInternal.Converter = PipelineStages.SecondaryKeysAsPrefix;
				((OperatorBase)(object)dictionaryCompilerConverterOperatorInternal).Label = ((OperatorBase)(object)this).Label + ".SecondaryKeyConverter";
				((OperatorBase)(object)dictionaryCompilerConverterOperatorInternal).LabelNamespace = ((OperatorBase)(object)this).LabelNamespace;
				dictionaryCompilerConverterOperatorInternal.CorrelationId = CorrelationId;
				DictionaryCompilerConverterOperatorInternal dictionaryCompilerConverterOperatorInternal2 = dictionaryCompilerConverterOperatorInternal;
				operatorFlow.AddOperator((OperatorBase)(object)dictionaryCompilerConverterOperatorInternal2);
				operatorFlow.AddEdge((OperatorBase)(object)dictionaryCompilerConverterOperatorInternal2, operatorBase);
				operatorBase = (OperatorBase)(object)dictionaryCompilerConverterOperatorInternal2;
				list.Add((OperatorBase)(object)dictionaryCompilerConverterOperatorInternal2);
			}
			if (!string.IsNullOrWhiteSpace(TransformationType) && Enum.TryParse<Transformation>(TransformationType, out Transformation result))
			{
				Transformation = result;
			}
			if ((int)Transformation != 0)
			{
				IList<FieldDefinition> list2 = new List<FieldDefinition>();
				CieFieldOccurrence val3 = new CieFieldOccurrence(base.KeyField, (ITypeDescriptor)(object)BuiltInTypes.StringType, 0, false, new FieldExpression(string.Format(CultureInfo.InvariantCulture, "Normalize({0},\"{1}\")", new object[2] { base.KeyField, Transformation })));
				list2.Add((FieldDefinition)new FieldDef((FieldOccurrence)(object)val3));
				MapperOperator val4 = new MapperOperator();
				((OperatorBase)(object)val4).Label = ((OperatorBase)(object)this).Label + ".TransformationMapper";
				((OperatorBase)(object)val4).LabelNamespace = ((OperatorBase)(object)this).LabelNamespace;
				((AbstractSchemaAwareOperator<MapperOperator>)(object)val4).Schema = list2;
				((AbstractAdaptableSchemaOperator<MapperOperator>)(object)val4).AdaptableType = true;
				MapperOperator val5 = val4;
				operatorFlow.AddOperator((OperatorBase)(object)val5);
				operatorFlow.AddEdge((OperatorBase)(object)val5, operatorBase);
				replacementSpecification.AddEdge(((OperatorBase)(object)this).SinglePredecessor, (OperatorBase)(object)val5);
			}
			else
			{
				replacementSpecification.AddEdge(((OperatorBase)(object)this).SinglePredecessor, operatorBase);
			}
			DictionaryCompilerOperator dictionaryCompilerOperator = (DictionaryCompilerOperator)(object)((OperatorBase)(object)this).Duplicate();
			dictionaryCompilerOperator.IsReplaced = true;
			operatorFlow.AddOperator((OperatorBase)(object)dictionaryCompilerOperator);
			operatorFlow.AddEdge((OperatorBase)(object)val2, (OperatorBase)(object)dictionaryCompilerOperator);
			foreach (OperatorBase item in list)
			{
				operatorFlow.AddEdge(item, (OperatorBase)(object)dictionaryCompilerOperator);
			}
			if (((OperatorBase)(object)this).OutputCount == 0)
			{
				NullWriterOperator val6 = new NullWriterOperator();
				((OperatorBase)(object)val6).Label = ((OperatorBase)(object)this).Label + ".NullWriter";
				((OperatorBase)(object)val6).LabelNamespace = ((OperatorBase)(object)this).LabelNamespace;
				NullWriterOperator val7 = val6;
				operatorFlow.AddOperator((OperatorBase)(object)val7);
				operatorFlow.AddEdge((OperatorBase)(object)dictionaryCompilerOperator, (OperatorBase)(object)val7);
			}
			else
			{
				replacementSpecification.AddEdge((OperatorBase)(object)dictionaryCompilerOperator, ((OperatorBase)(object)this).SingleSuccessor);
			}
			return replacementSpecification;
		}
	}

	public bool IsReplaced { get; private set; }

	protected override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
		if (!IsReplaced)
		{
			if (string.Equals(string.Empty, OutputField))
			{
				status.AddError("OutputField must not be empty.");
				return;
			}
			if (!string.IsNullOrWhiteSpace(TransformationType) && !Enum.TryParse<Transformation>(TransformationType, out Transformation _))
			{
				status.AddError(string.Format(CultureInfo.InvariantCulture, "The specified transformation {0} is not valid.", new object[1] { TransformationType }));
			}
			CieValidationUtils.PopulateDefaultValues((NamedPlugIn)(object)this, true);
			base.ValidateAndType(status, inputEdges);
			if (inputEdges.Count <= 0)
			{
				return;
			}
			if (string.IsNullOrEmpty(OutputField) && string.IsNullOrEmpty(base.FileName))
			{
				status.AddError("Neither OutputField nor Filename given.");
			}
			ValidateFileOutputProperties(status);
			ValidateKeyFields(status, inputEdges);
		}
		SetPrivateProperties();
		CreateOutputSchema(status);
	}

	private void ValidateKeyFields(OperatorStatus status, IList<Edge> inputEdges)
	{
		IRecordTypeDescriptor recordType = ((OperatorBase)(object)this).Inputs[0].RecordSetType.RecordType;
		if (ValidationUtils.ValidateTypedInputFieldExistence(status, base.KeyField, allowedTypes, new List<Edge> { inputEdges[0] }) && recordType[base.KeyField].CanBeNull)
		{
			status.AddError(string.Format(CultureInfo.InvariantCulture, "Field {0} is nullable. Primary Key and Secondary Keys must not be nullable.", new object[1] { base.KeyField }));
		}
		if (!IsReplaced && secondaryKeyFields != null)
		{
			foreach (string secondaryKeyField in SecondaryKeyFields)
			{
				if (ValidationUtils.ValidateTypedInputFieldExistence(status, secondaryKeyField, allowedTypes, new List<Edge> { inputEdges[0] }) && recordType[secondaryKeyField].CanBeNull)
				{
					status.AddError(string.Format(CultureInfo.InvariantCulture, "Field {0} is nullable. Primary Key and Secondary Keys must not be nullable.", new object[1] { secondaryKeyField }));
				}
			}
		}
		if (CorrelationId == null)
		{
			CorrelationId = string.Empty;
		}
	}

	private void ValidateFileOutputProperties(OperatorStatus status)
	{
		if (!string.IsNullOrEmpty(base.FileName))
		{
			if (base.FileName.EndsWith(".aut") || base.FileName.EndsWith(".ftaut"))
			{
				status.AddError("File extensions .aut and .ftaut are not allowed.");
			}
			if (string.IsNullOrEmpty(base.SigningKeyFile))
			{
				status.AddError("SigningKeyFile property cannot be null or empty.");
			}
			else if (!File.Exists(base.SigningKeyFile))
			{
				string message = string.Format(CultureInfo.InvariantCulture, "SigningKeyFile doesn't exist: {0}.", new object[1] { base.SigningKeyFile });
				status.AddError(message);
			}
		}
	}

	private void CreateOutputSchema(OperatorStatus status)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected O, but got Unknown
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected O, but got Unknown
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected O, but got Unknown
		List<FieldOccurrence> list = new List<FieldOccurrence>();
		list.Add(new FieldOccurrence(OutputFieldProperties, (ITypeDescriptor)(object)BuiltInTypes.BucketType, 0, false));
		list.Add(new FieldOccurrence(OutputField, (ITypeDescriptor)(object)BuiltInTypes.BlobType, 0, false));
		list.Add(new FieldOccurrence(OutputFieldManipulationPipeline, (ITypeDescriptor)(object)BuiltInTypes.BlobType, 0, false));
		List<FieldOccurrence> list2 = list;
		if (secondaryKeyFields != null)
		{
			list2.Add(new FieldOccurrence("SecondaryKeysAsPrefixResource", (ITypeDescriptor)(object)BuiltInTypes.BlobType, 0, true));
		}
		IRecordSetTypeDescriptor allOutputs = RecordSetTypeDescriptors.Create(RecordTypeDescriptors.Create((IEnumerable<FieldOccurrence>)list2), 1);
		status.SetAllOutputs(allOutputs);
	}

	private void SetPrivateProperties()
	{
		OutputFieldProperties = OutputField + "Properties";
		OutputFieldManipulationPipeline = OutputField + "ManipulationPipeline";
	}

	public override EvaluationMode GetInputMode(int inputPosition)
	{
		return EvaluationMode.Pull;
	}

	public override EvaluationMode GetOutputMode(int outputPosition)
	{
		return EvaluationMode.Pull;
	}

	protected override void OnDuplicate(NamedPlugIn copy)
	{
		DictionaryCompilerOperator dictionaryCompilerOperator = (DictionaryCompilerOperator)(object)copy;
		dictionaryCompilerOperator.IsReplaced = IsReplaced;
		((NamedPlugIn)(object)this).OnDuplicate(copy);
	}
}
