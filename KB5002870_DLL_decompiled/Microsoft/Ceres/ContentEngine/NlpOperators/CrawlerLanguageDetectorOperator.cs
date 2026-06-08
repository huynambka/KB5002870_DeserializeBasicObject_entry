using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Ceres.ContentEngine.Operators.BuiltIn.Util;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;

namespace Microsoft.Ceres.ContentEngine.NlpOperators;

[Operator("CrawlerLanguageDetector", MinInputCount = 1, MaxInputCount = 1, MinOutputCount = 1, MaxOutputCount = 1, InputOutputRelation = InputOutputRelation.Identity, Description = "Identifies languages of the text in the input field and writes them to Ranking, Processing and Refiner language fields.The input field has to be a textual field.")]
[Serializable]
public sealed class CrawlerLanguageDetectorOperator : TypedOperatorBase<CrawlerLanguageDetectorOperator>
{
	internal const string NumberOfCharactersTooLow = "Number of characters to consider must not be less than {0}";

	internal const string NumberOfCharactersTooHigh = "Number of characters to consider must not be greater than {0}";

	internal const string CannotLocateField = "Cannot locate field '{0}' in input";

	internal const int DefaultMinimumNumberOfCharacters = 25;

	internal const int DefaultMaximumNumberOfCharacters = 5000;

	private int MainEdgePosition;

	[Property(Name = "inputFields", DisplayName = "Input fields", Description = "The fields whose text is analyzed in the order of their priority.", Role = "InputFields")]
	[Validate(/*Could not decode attribute arguments.*/)]
	public IList<string> InputFields { get; set; }

	public string FallbackLanguageField { get; set; }

	[Property(Name = "languageHintField", DisplayName = "Language hint field", DefaultValue = "\"languageHint\"", Description = "The input field that contains the language hint. The format has to be ISO-639-1.", Example = "languageHintField=\"languagehint\"", Role = "InputField")]
	public string LanguageHintField { get; set; }

	[Property(Name = "secondaryLanguageHintField", DisplayName = "Secondary language Hint input field", Description = "The input field that contains the secondary language hint. The format is ISO-639-1.", Example = "secondaryLanguageHintField=\"secondaryLanguageHint\"")]
	public string SecondaryLanguageHintField { get; set; }

	[Property(Name = "fileExtensionField", DisplayName = "File extension input field", Description = "The input field that contains the file extension.", Example = "fileExtensionField=\"fileExtensionField\"")]
	public string FileExtensionField { get; set; }

	[Property(Name = "titleField", DisplayName = "Title input field", Description = "The input field that contains title.", Example = "titleField=\"titleField\"")]
	public string TitleField { get; set; }

	[Property(Name = "maximumCharactersToRead", DisplayName = "Maximum number of characters to consider", DefaultValue = "5000", Description = "Specifies how many characters of the input should be considered at most to determine the document language.", Example = "maximumCharactersToRead=8192")]
	public int? MaximumCharactersToRead { get; set; }

	[Property(Name = "languagesOutputField", DisplayName = "Document languages output field", DefaultValue = "\"languages\"", Description = "The output field that will contain all detected languages. The format is a list of ISO-639-1 codes.", Example = "LanguagesOutputField=\"languages\"")]
	public string LanguagesOutputField { get; set; }

	[Property(Name = "processingOutputField", DefaultValue = "\"language\"", DisplayName = "Processing language output field", Description = "The output field that will contain all processing languages. The format is a list of ISO-639-1 codes.", Example = "processingOutputField=\"language\"")]
	public string ProcessingOutputField { get; set; }

	[Property(Name = "rankingOutputField", DisplayName = "Ranking language output field", DefaultValue = "\"detectedLanguageRanking\"", Description = "The int that will contain the Ranking of the document.", Example = "rankingOutputField=\"rankingLanguage\"")]
	public string RankingOutputField { get; set; }

	[Property(Name = "debugFilterField", DisplayName = "Debug Filter Field", Description = "The values of this field are used to trigger debug output.", Example = "debugFilterField=mailboxId")]
	public string DebugFilterField { get; set; }

	[Property(Name = "debugRegistryPath", DisplayName = "Registry Path", Description = "This is to store the registry path. The DebugFilterField value is compared with the value in the registry. If they match we proceed with debugging.")]
	public string DebugRegistryPath { get; set; }

	[Property(Name = "messageId", DisplayName = "Message Id", Description = "The values of this field will contain the message Id", Example = "messageId=somevalue")]
	public string MessageId { get; set; }

	public int MaximumCharacters => MaximumCharactersToRead ?? 5000;

	public CrawlerLanguageDetectorOperator()
	{
		InputFields = new string[1] { "body" };
		LanguageHintField = "languageHint";
		MaximumCharactersToRead = 5000;
		LanguagesOutputField = "languages";
		ProcessingOutputField = "language";
		RankingOutputField = "detectedLanguageRanking";
	}

	protected override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Expected O, but got Unknown
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Expected O, but got Unknown
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Expected O, but got Unknown
		if (status == null)
		{
			return;
		}
		if (MaximumCharactersToRead < 25)
		{
			status.AddError(string.Format(CultureInfo.InvariantCulture, "Number of characters to consider must not be less than {0}", new object[1] { 25 }));
		}
		if (MaximumCharactersToRead > 5000)
		{
			status.AddError(string.Format(CultureInfo.InvariantCulture, "Number of characters to consider must not be greater than {0}", new object[1] { 5000 }));
		}
		if (InputFields != null)
		{
			foreach (string inputField in InputFields)
			{
				try
				{
					if (inputEdges != null && inputEdges[MainEdgePosition].RecordSetType.RecordType[inputField] == null)
					{
						status.AddError(string.Format(CultureInfo.InvariantCulture, "Cannot locate field '{0}' in input", new object[1] { inputField }));
					}
				}
				catch (Exception ex)
				{
					status.AddError(string.Format(CultureInfo.InvariantCulture, "Error occured in validation: {0}", new object[1] { ex.Message }));
				}
			}
		}
		List<FieldOccurrence> list = new List<FieldOccurrence>();
		if (!string.IsNullOrWhiteSpace(ProcessingOutputField))
		{
			list.Add(new FieldOccurrence(ProcessingOutputField, (ITypeDescriptor)(object)BuiltInTypes.StringType, -1));
		}
		if (!string.IsNullOrWhiteSpace(RankingOutputField))
		{
			list.Add(new FieldOccurrence(RankingOutputField, (ITypeDescriptor)(object)BuiltInTypes.Int32Type, -1));
		}
		if (!string.IsNullOrWhiteSpace(LanguagesOutputField))
		{
			list.Add(new FieldOccurrence(LanguagesOutputField, (ITypeDescriptor)(object)BuiltInTypes.ListType((ITypeDescriptor)(object)BuiltInTypes.StringType), -1, true));
		}
		CieValidationUtils.ValidateAndType((OperatorBase)this, status, inputEdges, list.ToArray());
	}
}
