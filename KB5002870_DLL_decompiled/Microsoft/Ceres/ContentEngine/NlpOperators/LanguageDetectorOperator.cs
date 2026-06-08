using System;
using System.Collections.Generic;
using Microsoft.Ceres.ContentEngine.Operators.BuiltIn.Util;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;

namespace Microsoft.Ceres.ContentEngine.NlpOperators;

[Operator("LanguageDetector", MinInputCount = 1, MaxInputCount = 1, MinOutputCount = 1, MaxOutputCount = 1, InputOutputRelation = InputOutputRelation.Identity, Description = "Identifies languages of the text in the input field and writes them to languageFields and documentLanguageField. The input field has to be a textual field.", Example = "LangId(;Make(names=[\"data\"],records=[(\"This is an English Text\")]))) -> language=\"en\"")]
[Serializable]
public class LanguageDetectorOperator : TypedOperatorBase<LanguageDetectorOperator>
{
	internal const string NumberOfCharactersTooLow = "Number of characters to consider must not be less than {0}";

	internal const string NumberOfCharactersTooHigh = "Number of characters to consider must not be greater than {0}";

	internal const int MinimumNumberOfCharacters = 25;

	internal const int MaximumNumberOfCharacters = 5000;

	[Property(Name = "inputField", DisplayName = "Input field", Description = "The field whose language is to be detected.", Example = "inputField=\"content\"", Role = "InputField")]
	[Validate(/*Could not decode attribute arguments.*/)]
	public string InputField { get; set; }

	[Property(Name = "fallbackLanguageField", DisplayName = "Fallback Language Field", Description = "The field whose value is to assign as the document language if none could be identified. The format has to be an Language Code in ISO-639 (Use the ToLanguageCode Function to convert Cultures or LCIDs). If not specified documentLanguageOutputField is set to \"unknown\" for not identified content .", Example = "fallbackLanguage=\"fallback_language\"", Role = "InputField")]
	[Validate(/*Could not decode attribute arguments.*/)]
	public string FallbackLanguageField { get; set; }

	[Property(Name = "languageHintField", DisplayName = "Language hint field", Description = "The input field that contains the language hint. The format has to be ISO-639-1.", Example = "languageHintField=\"languagehint\"", Role = "InputField")]
	[Validate(/*Could not decode attribute arguments.*/)]
	public string LanguageHintField { get; set; }

	[Property(Name = "documentLanguageOutputField", DisplayName = "Document language output field", DefaultValue = "\"doclanguage\"", Description = "The output field that will contain the single document language. The format is ISO-639-1.", Example = "documentLanguageOutputField=\"doclanguage\"")]
	[Validate(Mandatory = true, FieldType = "String")]
	public string DocumentLanguageOutputField { get; set; }

	[Property(Name = "languagesOutputField", DisplayName = "Document language output field", Description = "The output field that will contain all detected languages. The format is a list of ISO-639-1 codes.", Example = "documentLanguageOutputField=\"languages\"")]
	[Validate(NoValidationIfNull = true)]
	public string LanguagesOutputField { get; set; }

	[Property(Name = "maximumCharactersToRead", DisplayName = "Maximum number of characters to consider", DefaultValue = "5000", Description = "Specifies how many characters of the input should be considered at most to determine the document language. The same threshold is used for each paragraph.", Example = "maximumCharactersToRead=8192")]
	public int? MaximumCharactersToRead { get; set; }

	[Property(Name = "debugFilterField", DisplayName = "Debug Filter Field", Description = "The values of this field are used to trigger debug output.", Example = "debugFilterField=mailboxId")]
	public string DebugFilterField { get; set; }

	[Property(Name = "debugRegistryPath", DisplayName = "Registry Path", Description = "This is to store the registry path. The DebugFilterField value is compared with the value in the registry. If they match we proceed with debugging.")]
	public string DebugRegistryPath { get; set; }

	[Property(Name = "messageId", DisplayName = "Message Id", Description = "The values of this field will contain the message Id", Example = "messageId=somevalue")]
	public string MessageId { get; set; }

	public int MaximumCharacters => MaximumCharactersToRead ?? 5000;

	protected override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Expected O, but got Unknown
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Expected O, but got Unknown
		CieValidationUtils.PopulateDefaultValues((NamedPlugIn)this, true);
		if (MaximumCharactersToRead < 25)
		{
			status.AddError($"Number of characters to consider must not be less than {25}");
		}
		if (MaximumCharactersToRead > 5000)
		{
			status.AddError($"Number of characters to consider must not be greater than {5000}");
		}
		List<FieldOccurrence> list = new List<FieldOccurrence>();
		if (!string.IsNullOrWhiteSpace(DocumentLanguageOutputField))
		{
			list.Add(new FieldOccurrence(DocumentLanguageOutputField, (ITypeDescriptor)(object)BuiltInTypes.StringType, -1));
		}
		if (!string.IsNullOrWhiteSpace(LanguagesOutputField))
		{
			list.Add(new FieldOccurrence(LanguagesOutputField, (ITypeDescriptor)(object)BuiltInTypes.ListType((ITypeDescriptor)(object)BuiltInTypes.StringType), -1, true));
		}
		CieValidationUtils.ValidateAndType((OperatorBase)this, status, inputEdges, list.ToArray());
	}
}
