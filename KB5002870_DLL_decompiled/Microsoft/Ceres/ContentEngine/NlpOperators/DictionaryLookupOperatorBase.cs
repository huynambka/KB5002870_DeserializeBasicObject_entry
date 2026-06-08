using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using Microsoft.Ceres.ContentEngine.NlpOperators.OperatorProperties;
using Microsoft.Ceres.ContentEngine.Services.ResourceService;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Compound;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;
using Microsoft.Ceres.Evaluation.Operators.Utilities;
using Microsoft.Ceres.NlpBase.Dictionaries;
using Microsoft.Ceres.NlpBase.DictionaryInterface;
using Microsoft.Ceres.NlpBase.DictionaryInterface.LookupOptions;
using Microsoft.Ceres.NlpBase.RichTypes;

namespace Microsoft.Ceres.ContentEngine.NlpOperators;

[Serializable]
public class DictionaryLookupOperatorBase<TOperator> : AbstractExtractingOperator<TOperator>, ICompoundOperator where TOperator : OperatorBase
{
	private const string ComponentName = "DictionaryLookupOperator";

	internal const string DictionarySourceNotSet = "The dictionarySource property must be set if there is more than one input.";

	internal const string OperatorFoundTwice = "The Operator named {0} is reachable via several edges through the flow. This is not supported.";

	internal const string DictionarySourceNotFound = "Dictionary source {0} not found.";

	internal const string DictionaryEdgeMustContainKey = "Dictionary edge {0} must contain a column \"Key\".";

	internal const string DictionaryEdgeMustContainReplacement = "Dictionary edge {0} must contain a column \"Replacement\" when operator is in Rewrite mode.";

	internal const string NoInputEdgeConnected = "Look-up edge {0} found, but no input edge is connected.";

	internal const string BothDictionaryAndEdgeFound = "Both a dictionary path and an additional edge were found: only one is allowed.";

	internal const string FieldFoundTwice = "The field {0} occurs in both the main input and the lookup input of the lookup. This is not allowed.";

	internal const string NeitherEdgePackageNorDictionaryFound = "Neither dictionary path nor dictionary entries given.";

	internal const string DictionaryPathNotFound = "The given dictionary path {0} could not be found.";

	internal const string DictionaryPackageNotFound = "The given dictionary package {0} could not be found.";

	internal const string WrongInputType = "Input field has to be of type String or Textual.";

	internal const string TextualInputNeeded = "Matching on annotations is allowed only for input of type Textual.";

	internal const string MatchModeCompleteNeeded = "Match mode must be set to \"Complete\" when range mode is set to \"MultipleAnnotations\" or \"MultipleWords\".";

	internal const string AttributeNameMustBeEmpty = "Attribute name has to be empty when no annotation name is specified.";

	internal const string RewriteModeEnforcesMatchPolicy = "Match policy must be \"LeftmostLongestMatches\" when operator is in \"Rewrite\" mode";

	internal const string ErrorContentsInDictionaryFile = "The content of the given dictionary file {0} is not valid.";

	internal const string ErrorDictionaryFileType = "The file type of the given dictionary file {0} is not supported. ";

	internal const string ErrorDictionaryFileNotFound = "The given dictionary path {0} could not be found.";

	internal const string ErrorWrongInputFieldType = "Input field {0} must be of type Textual or TreeNode when output mode is set to \"Annotate\", but is of type String.";

	internal const string ErrorInputFieldNeeded = "Cannot locate field {0} in input.";

	internal const string NoDictionarySourceOrPathFound = "Either DictionaryPackage or DictionarySource needs to be defined.";

	internal const string BothDictionarySourceAndPathFound = "Both DictionaryPackage and DictionarySource were found. only one is allowed.";

	internal const string DefaultProcessingScopeNotSet = "Default value for Processing Scope is not set in the Expert Mode. It should be set to empty.";

	internal const string DefaultCaseSensitiveNotSet = "Default value for Case sensitive is not set. It should be set to false.";

	internal const string DefaultAnchoringNotSet = "Default value for Anchoring is not set. It should be set to Full.";

	internal const string DefaultTransformationNotSet = "Transformation should be set to None.";

	internal const string DefaultInputAnnotationNameAndAttributeNotSet = "Defalut value for InputAnnotationName and InputAnnatationAttribute not set. Both should be set to empty.";

	internal const string DefaultMultipleMatchingNotSet = "Multiple Matching should have default value True in Expert Mode.";

	internal const string BothDictionaryAndResouceFound = "Both dictionary Path and a Resouce Package were found: only one is allowed.";

	internal const string SecondaryKeysDoesNotMatch = "SecondayKeys defined in the DictionaryResource does not match the keys defined in the input edge.";

	internal const string DloDoNotSupportAutomaton = "Wrong file extension for file- {0}. DLO doesn't support aut and ftaut input formats anymore";

	private Transformation? InitialTransformation { get; set; }

	private bool InitialMultipleMatching { get; set; }

	public bool IsAutomatonPath { get; private set; }

	protected override string ProducedName => "void";

	public string ResolvedDictionaryPath { get; private set; }

	[Property(Name = "dictionarySource", DisplayName = "Read dictionary from edge", Description = "The name of the edge that provides dictionary entries. This field should be left empty if the dictionary is read from a file.", Example = "DelimitedFileReader", Role = "InputOperatorLabel")]
	public string DictionarySource { get; set; }

	[Property(Name = "dictionaryPackage", DisplayName = "Dictionary Package. Read dictionary from the repository service.", Description = "A name of the dictionary package. The package must be available on repository service.", DefaultValue = "")]
	public string DictionaryPackage { get; set; }

	[Property(Name = "dictionaryPath", DisplayName = "Read dictionary from file.", DefaultValue = "", Description = "A path to a dictionary. This field should be left empty if the dictionary is read from an edge.", Example = "C:\\Temp\\us_city.dll", Role = "FileName")]
	public string DictionaryPath { get; set; }

	[Property(Name = "transformation", DisplayName = "Transformation to apply prior to lookup and dictionary compilation", Description = "The transformation to be applied prior lookup and dictionary compilation. Only applicable if dictionary DictionarySource is set.", DefaultValue = "\"None\"")]
	public Transformation? Transformation { get; set; }

	[Property(Name = "matchPolicy", DisplayName = "Matching policy", DefaultValue = "\"LeftmostLongestMatches\"", Description = "Matching policy defines which matches to return. If the dictionary contains “Rio” and “Rio de Janeiro”, Leftmost longest matches mode returns only “Rio de Janeiro”, All matches mode returns “Rio” and “Rio de Janeiro”.")]
	public MatchPolicy? MatchPolicy { get; set; }

	[Property(Name = "queryModificationMode", DefaultValue = "\"Keep\"", Description = "", DisplayName = "QueryModification _mode", Example = "QueryModificationMode=\"Expand\"")]
	public override QueryModificationMode QueryModificationMode { get; set; }

	[Property(Name = "attributeName", Description = "The name of the attribute from which query expansions are taken.", DisplayName = "Attribute Name", Example = "AttributeName=\"Value\"")]
	public override string AttributeName { get; set; }

	[Property(Name = "outputAnnotationName", DisplayName = "Output annotation name", DefaultValue = "entity", Description = "The name of the entity type in a dictionary, e.g. \"person\", \"location\".", Example = "location")]
	public string OutputAnnotationName { get; set; }

	[Property(Name = "matchingInput", DisplayName = "Matching Input", DefaultValue = "\"SurfaceString\"")]
	public MatchingInput? MatchingInput { get; set; }

	[Property(Name = "caseSensitive", DisplayName = "Case Sensitive", DefaultValue = "true")]
	public bool CaseSensitive { get; set; }

	[Property(Name = "anchoring", DisplayName = "Anchoring", DefaultValue = "\"Full\"")]
	public Anchoring? Anchoring { get; set; }

	[Property(Name = "inputAnnotationName", DisplayName = "Input AnnotationName", DefaultValue = "")]
	public string InputAnnotationName { get; set; }

	[Property(Name = "inputAnnotationAttribute", DisplayName = "Input AnnotationAttribute", DefaultValue = "")]
	public string InputAnnotationAttribute { get; set; }

	[Property(Name = "processingScope", DisplayName = "ProcessingScope", DefaultValue = "")]
	public string ProcessingScope { get; set; }

	[Property(Name = "stringLevelAnchoring", DisplayName = "String Level Anchoring", DefaultValue = "")]
	public StringLevelAnchoring StringLevelAnchoring { get; set; }

	[Property(Name = "characterLevelAnchoring", DisplayName = "Character Level Anchoring", DefaultValue = "")]
	public CharacterLevelAnchoring CharacterLevelAnchoring { get; set; }

	[Property(Name = "multipleMatching", DisplayName = "Multiple Matching", DefaultValue = "")]
	public bool MultipleMatching { get; set; }

	[Property(Name = "maximumInputLength", DisplayName = "Maximum Input Length")]
	public long MaximumInputLength { get; set; }

	[Property(Name = "maximumOutputAnnotationCount", DisplayName = "Maximum Number of Output Annotations")]
	public long MaximumOutputAnnotationCount { get; set; }

	public virtual FuzzyMatchAlgorithm? FuzzyMatchAlgorithm { get; set; }

	public virtual double? SimilarityThreshold { get; set; }

	public virtual int? LimitForFuzzyAnnotations { get; set; }

	public virtual int? EditDistanceBoundary { get; set; }

	public static IResourceServiceClient ResourceClient { get; set; }

	public ReplacementSpecification Replacement
	{
		get
		{
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			if (!string.IsNullOrEmpty(DictionarySource))
			{
				OperatorFlow operatorFlow = new OperatorFlow();
				ReplacementSpecification replacementSpecification = new ReplacementSpecification(operatorFlow);
				DictionaryCompilerOperator dictionaryCompilerOperator = new DictionaryCompilerOperator();
				dictionaryCompilerOperator.KeyField = "Key";
				dictionaryCompilerOperator.OutputField = "Dictionary";
				dictionaryCompilerOperator.Transformation = (Transformation)(((int?)Transformation) ?? 0);
				DictionaryCompilerOperator dictionaryCompilerOperator2 = dictionaryCompilerOperator;
				operatorFlow.AddOperator((OperatorBase)(object)dictionaryCompilerOperator2);
				int inputPositionForUpstream = this.GetInputPositionForUpstream(DictionarySource);
				GetPredecessor(inputPositionForUpstream);
				replacementSpecification.AddEdge(GetPredecessor(inputPositionForUpstream), (OperatorBase)(object)dictionaryCompilerOperator2);
				DictionaryLookupOperatorBase<TOperator> dictionaryLookupOperatorBase = (DictionaryLookupOperatorBase<TOperator>)Duplicate();
				dictionaryLookupOperatorBase.IsReplaced = true;
				operatorFlow.AddOperator(dictionaryLookupOperatorBase);
				operatorFlow.AddEdge((OperatorBase)(object)dictionaryCompilerOperator2, dictionaryLookupOperatorBase);
				replacementSpecification.AddEdge(GetPredecessor(base.MainEdgePosition), dictionaryLookupOperatorBase);
				replacementSpecification.AddEdge(dictionaryLookupOperatorBase, base.SingleSuccessor);
				return replacementSpecification;
			}
			return null;
		}
	}

	public bool IsReplaced { get; private set; }

	public DictionaryLookupOperatorBase()
	{
		DictionaryPath = string.Empty;
		OutputMode = MatchOutputMode.Annotate;
		Transformation = (Transformation)0;
		MatchPolicy = (MatchPolicy)0;
		QueryModificationMode = QueryModificationMode.Keep;
		AttributeName = string.Empty;
		OutputAnnotationName = "entity";
		MatchingInput = Microsoft.Ceres.ContentEngine.NlpOperators.OperatorProperties.MatchingInput.SurfaceString;
		CaseSensitive = true;
		Anchoring = Microsoft.Ceres.ContentEngine.NlpOperators.OperatorProperties.Anchoring.Full;
		ProcessingScope = string.Empty;
		MultipleMatching = true;
		MaximumInputLength = long.MaxValue;
		MaximumOutputAnnotationCount = long.MaxValue;
		StringLevelAnchoring = (StringLevelAnchoring)3;
		SetBackUpProperties();
	}

	public override EvaluationMode GetInputMode(int inputPosition)
	{
		if (inputPosition != base.MainEdgePosition)
		{
			return EvaluationMode.Pull;
		}
		return base.Outputs[0].Mode;
	}

	protected override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
		base.MainEdgePosition = -1;
		int num = -1;
		if (string.IsNullOrEmpty(DictionarySource))
		{
			if (inputEdges.Count > 1)
			{
				status.AddError("The dictionarySource property must be set if there is more than one input.");
			}
		}
		else
		{
			num = this.GetInputPositionForUpstream(DictionarySource);
			if (num == -2)
			{
				status.AddError(string.Format(CultureInfo.InvariantCulture, "The Operator named {0} is reachable via several edges through the flow. This is not supported.", new object[1] { DictionarySource }));
			}
			else if (num < 0)
			{
				status.AddError(string.Format(CultureInfo.InvariantCulture, "Dictionary source {0} not found.", new object[1] { DictionarySource }));
			}
			else if (inputEdges.Count >= 2)
			{
				if (inputEdges[num].ToString().Contains(DictionarySource))
				{
					int num2 = inputEdges[num].RecordSetType.RecordType.Position("Key");
					if (num2 < 0)
					{
						status.AddError(string.Format(CultureInfo.InvariantCulture, "Dictionary edge {0} must contain a column \"Key\".", new object[1] { inputEdges[num].Source.Label }));
					}
				}
				base.MainEdgePosition = 1 - num;
			}
			else
			{
				status.AddError(string.Format(CultureInfo.InvariantCulture, "Look-up edge {0} found, but no input edge is connected.", new object[1] { DictionarySource }));
			}
		}
		if (inputEdges.Count != 0 && num < 0)
		{
			base.MainEdgePosition = 0;
		}
		if (base.MainEdgePosition >= 0)
		{
			ValidateAndTypeWithoutDefaults(status, inputEdges);
			SetOutputType(status, inputEdges);
			Edge edge = inputEdges[base.MainEdgePosition];
			ValidationOnFieldTypes(status, edge);
			if (num >= 0)
			{
				Edge edge2 = inputEdges[num];
				foreach (FieldOccurrence item in (IEnumerable<FieldOccurrence>)edge2.RecordSetType.RecordType)
				{
					int num3 = edge.RecordSetType.RecordType.Position(item.Name);
					if (num3 >= 0)
					{
						status.AddError(string.Format(CultureInfo.InvariantCulture, "The field {0} occurs in both the main input and the lookup input of the lookup. This is not allowed.", new object[1] { item.Name }));
					}
				}
			}
		}
		if (num >= 0)
		{
			if (!string.IsNullOrEmpty(DictionaryPath))
			{
				status.AddError("Both a dictionary path and an additional edge were found: only one is allowed.");
			}
			else if (!string.IsNullOrEmpty(DictionaryPackage))
			{
				status.AddError("Both dictionary Path and a Resouce Package were found: only one is allowed.");
			}
		}
		else if (!string.IsNullOrEmpty(DictionaryPath) && !string.IsNullOrEmpty(DictionaryPackage))
		{
			status.AddError("Both dictionary Path and a Resouce Package were found: only one is allowed.");
		}
		else if (string.IsNullOrEmpty(DictionaryPath) && string.IsNullOrEmpty(DictionaryPackage))
		{
			status.AddError("Neither dictionary path nor dictionary entries given.");
		}
		else
		{
			if (!string.IsNullOrEmpty(DictionaryPath))
			{
				ValidateDictionaryPath(status);
			}
			if (status.StatusMessages.Count == 0)
			{
				CheckDictionaryResourceProperties(status);
			}
		}
		CheckPropertyDependencies(status);
		CheckMatchingInputProperty(status);
	}

	private void SetBackUpProperties()
	{
		InitialTransformation = Transformation;
		InitialMultipleMatching = MultipleMatching;
	}

	private void CheckDictionaryResourceProperties(OperatorStatus status)
	{
		IStringDictionary stringDictionary = null;
		if (!string.IsNullOrEmpty(DictionaryPath))
		{
			stringDictionary = DictionaryLoader.Instance.Get(ResolvedDictionaryPath);
		}
		else if (!string.IsNullOrEmpty(DictionaryPackage))
		{
			AssemblyName resourceName = new AssemblyName(DictionaryPackage);
			if (DictionaryLoader.Instance.Exists(resourceName))
			{
				stringDictionary = DictionaryLoader.Instance.Get(resourceName);
			}
			else
			{
				status.AddError(string.Format(CultureInfo.InvariantCulture, "The given dictionary package {0} could not be found.", new object[1] { DictionaryPackage }));
			}
		}
		if (stringDictionary == null)
		{
			return;
		}
		IEnumerable<string> secondaryKeys = stringDictionary.Properties.SecondaryKeys;
		if (secondaryKeys == null || secondaryKeys == Enumerable.Empty<string>())
		{
			return;
		}
		foreach (string item in secondaryKeys)
		{
			if (!base.Inputs[base.MainEdgePosition].RecordSetType.RecordType.Contains(item))
			{
				status.AddError("SecondayKeys defined in the DictionaryResource does not match the keys defined in the input edge.");
			}
		}
	}

	private void ValidateDictionaryPath(OperatorStatus status)
	{
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200))
		{
			ULS.SendTraceTag(2220042u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200, "DictionaryLookupOperator: Checking path: {0}", new object[1] { DictionaryPath });
		}
		if (File.Exists(DictionaryPath))
		{
			string dictionaryPath = DictionaryPath;
			if (dictionaryPath.EndsWith(".dll", StringComparison.OrdinalIgnoreCase))
			{
				ResolvedDictionaryPath = dictionaryPath;
				return;
			}
			status.AddError(string.Format(CultureInfo.InvariantCulture, "The file type of the given dictionary file {0} is not supported. ", new object[1] { dictionaryPath }));
		}
		else
		{
			status.AddError(string.Format(CultureInfo.InvariantCulture, "The given dictionary path {0} could not be found.", new object[1] { DictionaryPath }));
		}
	}

	private void ValidationOnFieldTypes(OperatorStatus status, Edge mainEdge)
	{
		IRecordSetTypeDescriptor recordSetType = mainEdge.RecordSetType;
		int num = recordSetType.RecordType.Position(base.InputField);
		if (num < 0)
		{
			return;
		}
		FieldOccurrence val = recordSetType.RecordType[num];
		if (val.Type is StringType || val.Type is TextualType || val.Type is TreeNodeType)
		{
			if (val.Type is StringType)
			{
				if (!MatchOnText())
				{
					status.AddError("Matching on annotations is allowed only for input of type Textual.");
				}
			}
			else if (MatchingInput != Microsoft.Ceres.ContentEngine.NlpOperators.OperatorProperties.MatchingInput.AnnotationsAdvanced && val.Type is TextualType && !string.IsNullOrEmpty(ProcessingScope))
			{
				status.AddError("Default value for Processing Scope is not set in the Expert Mode. It should be set to empty.");
			}
		}
		else
		{
			status.AddError((OutputMode == MatchOutputMode.Annotate) ? string.Format(CultureInfo.InvariantCulture, "Input field {0} must be of type Textual or TreeNode when output mode is set to \"Annotate\", but is of type String.", new object[1] { base.InputField }) : "Input field has to be of type String or Textual.");
		}
	}

	private void CheckPropertyDependencies(OperatorStatus status)
	{
		if (string.IsNullOrEmpty(InputAnnotationName) && !string.IsNullOrEmpty(InputAnnotationAttribute))
		{
			status.AddError("Attribute name has to be empty when no annotation name is specified.");
		}
	}

	private bool MatchOnText()
	{
		if (InputAnnotationName == string.Empty)
		{
			return InputAnnotationAttribute == string.Empty;
		}
		return false;
	}

	private void CheckMatchingInputProperty(OperatorStatus status)
	{
		if (MatchingInput != Microsoft.Ceres.ContentEngine.NlpOperators.OperatorProperties.MatchingInput.AnnotationsAdvanced)
		{
			Transformation = (Transformation)(!CaseSensitive);
		}
		MatchingInput? matchingInput = MatchingInput;
		MatchingInput valueOrDefault = matchingInput.GetValueOrDefault();
		if (!matchingInput.HasValue)
		{
			return;
		}
		switch (valueOrDefault)
		{
		case Microsoft.Ceres.ContentEngine.NlpOperators.OperatorProperties.MatchingInput.SurfaceString:
			if (ValidateExpertProperties(status))
			{
				InputAnnotationName = string.Empty;
				InputAnnotationAttribute = string.Empty;
				StringLevelAnchoring = (StringLevelAnchoring)2;
				MapCharacterLevelAnchoring();
			}
			break;
		case Microsoft.Ceres.ContentEngine.NlpOperators.OperatorProperties.MatchingInput.Tokens:
			if (ValidateExpertProperties(status))
			{
				InputAnnotationName = "token";
				InputAnnotationAttribute = string.Empty;
				MapStringLevelAnchoring();
				CharacterLevelAnchoring = (CharacterLevelAnchoring)2;
				MultipleMatching = true;
			}
			break;
		case Microsoft.Ceres.ContentEngine.NlpOperators.OperatorProperties.MatchingInput.SingleTokens:
			if (ValidateExpertProperties(status))
			{
				InputAnnotationName = "token";
				InputAnnotationAttribute = string.Empty;
				MapStringLevelAnchoring();
				CharacterLevelAnchoring = (CharacterLevelAnchoring)2;
				MultipleMatching = false;
			}
			break;
		case Microsoft.Ceres.ContentEngine.NlpOperators.OperatorProperties.MatchingInput.Annotations:
			if (ValidateExpertProperties(status))
			{
				MapStringLevelAnchoring();
				CharacterLevelAnchoring = (CharacterLevelAnchoring)2;
				MultipleMatching = true;
			}
			break;
		case Microsoft.Ceres.ContentEngine.NlpOperators.OperatorProperties.MatchingInput.AnnotationsAdvanced:
			ValidateSimpleProperties(status);
			break;
		}
	}

	private void ValidateSimpleProperties(OperatorStatus status)
	{
		if (!CaseSensitive)
		{
			status.AddError("Default value for Case sensitive is not set. It should be set to false.");
		}
		Anchoring? anchoring = Anchoring;
		if (anchoring.GetValueOrDefault() != Microsoft.Ceres.ContentEngine.NlpOperators.OperatorProperties.Anchoring.Full || !anchoring.HasValue)
		{
			status.AddError("Default value for Anchoring is not set. It should be set to Full.");
		}
	}

	private bool ValidateExpertProperties(OperatorStatus status)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		bool result = true;
		Transformation? initialTransformation = InitialTransformation;
		if ((int)initialTransformation.GetValueOrDefault() != 0 || !initialTransformation.HasValue)
		{
			status.AddError("Transformation should be set to None.");
			result = false;
		}
		FuzzyMatchAlgorithm? fuzzyMatchAlgorithm = FuzzyMatchAlgorithm;
		if (fuzzyMatchAlgorithm.GetValueOrDefault() == Microsoft.Ceres.ContentEngine.NlpOperators.OperatorProperties.FuzzyMatchAlgorithm.None && fuzzyMatchAlgorithm.HasValue && !InitialMultipleMatching)
		{
			status.AddError("Multiple Matching should have default value True in Expert Mode.");
			result = false;
		}
		return result;
	}

	private void MapCharacterLevelAnchoring()
	{
		Anchoring? anchoring = Anchoring;
		Anchoring valueOrDefault = anchoring.GetValueOrDefault();
		if (anchoring.HasValue)
		{
			switch (valueOrDefault)
			{
			case Microsoft.Ceres.ContentEngine.NlpOperators.OperatorProperties.Anchoring.Anywhere:
				CharacterLevelAnchoring = (CharacterLevelAnchoring)3;
				break;
			case Microsoft.Ceres.ContentEngine.NlpOperators.OperatorProperties.Anchoring.Full:
				CharacterLevelAnchoring = (CharacterLevelAnchoring)2;
				break;
			case Microsoft.Ceres.ContentEngine.NlpOperators.OperatorProperties.Anchoring.Begin:
				CharacterLevelAnchoring = (CharacterLevelAnchoring)0;
				break;
			case Microsoft.Ceres.ContentEngine.NlpOperators.OperatorProperties.Anchoring.End:
				CharacterLevelAnchoring = (CharacterLevelAnchoring)1;
				break;
			}
		}
	}

	private void MapStringLevelAnchoring()
	{
		Anchoring? anchoring = Anchoring;
		Anchoring valueOrDefault = anchoring.GetValueOrDefault();
		if (anchoring.HasValue)
		{
			switch (valueOrDefault)
			{
			case Microsoft.Ceres.ContentEngine.NlpOperators.OperatorProperties.Anchoring.Anywhere:
				StringLevelAnchoring = (StringLevelAnchoring)3;
				break;
			case Microsoft.Ceres.ContentEngine.NlpOperators.OperatorProperties.Anchoring.Full:
				StringLevelAnchoring = (StringLevelAnchoring)2;
				break;
			case Microsoft.Ceres.ContentEngine.NlpOperators.OperatorProperties.Anchoring.Begin:
				StringLevelAnchoring = (StringLevelAnchoring)0;
				break;
			case Microsoft.Ceres.ContentEngine.NlpOperators.OperatorProperties.Anchoring.End:
				StringLevelAnchoring = (StringLevelAnchoring)1;
				break;
			}
		}
	}

	protected override void SetInputTypeSpecificProperties(ITypeDescriptor type)
	{
		MatchingInput? matchingInput = MatchingInput;
		if (matchingInput == Microsoft.Ceres.ContentEngine.NlpOperators.OperatorProperties.MatchingInput.AnnotationsAdvanced && matchingInput.HasValue && !string.IsNullOrEmpty(ProcessingScope))
		{
			base.InternalProcessingScope = ProcessingScope;
			return;
		}
		base.SetInputTypeSpecificProperties(type);
		if (MultipleMatching && type is TreeNodeType)
		{
			base.InternalProcessingScope = "querysegment";
		}
	}

	protected override void OnDuplicate(NamedPlugIn copy)
	{
		DictionaryLookupOperatorBase<TOperator> dictionaryLookupOperatorBase = (DictionaryLookupOperatorBase<TOperator>)copy;
		dictionaryLookupOperatorBase.IsReplaced = IsReplaced;
		dictionaryLookupOperatorBase.FuzzyMatchAlgorithm = FuzzyMatchAlgorithm;
		dictionaryLookupOperatorBase.EditDistanceBoundary = EditDistanceBoundary;
		dictionaryLookupOperatorBase.SimilarityThreshold = SimilarityThreshold;
		base.OnDuplicate(copy);
	}
}
