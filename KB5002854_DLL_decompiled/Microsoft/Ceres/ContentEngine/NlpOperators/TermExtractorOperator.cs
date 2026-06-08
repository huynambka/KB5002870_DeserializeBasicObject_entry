using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Ceres.ContentEngine.Operators.BuiltIn.Util;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;
using Microsoft.Ceres.NlpBase.RichTypes;

namespace Microsoft.Ceres.ContentEngine.NlpOperators;

[Operator("TermExtractor", MinInputCount = 1, MaxInputCount = 1, MinOutputCount = 1, MaxOutputCount = 1, InputOutputRelation = InputOutputRelation.Identity, Description = "Extract terms for spelling correction content alignment")]
[Serializable]
public class TermExtractorOperator : TypedOperatorBase<TermExtractorOperator>
{
	private const string ComponentName = "TermExtractorOperator";

	internal const string InputFieldNotEmpty = "The input field must not be empty.";

	internal const string NoSuitableInputFields = "The input field must not be empty.";

	internal const string OutputFieldNotEmpty = "The output field must not be empty.";

	[Property(Name = "inputFields", DisplayName = "Input fields", Description = "A list of fields from which to extract terms.", Example = "inputFields=[title,body]", Role = "InputField")]
	public IList<string> InputFields { get; set; }

	[Property(Name = "termField", DisplayName = "Term field", DefaultValue = "\"docterms\"", Description = "The output field that will contain the extracted terms.", Example = "languageField=\"terms\"")]
	public string TermField { get; set; }

	[Property(Name = "filterRegex", DisplayName = "Filter Regex", DefaultValue = "\"\"", Description = "A regular expression for filtering the output terms.", Example = "filterRegex=\"[^0-9]+\"")]
	public string FilterRegex { get; set; }

	[Property(Name = "maxTokenLength", DisplayName = "Maximum length of extracted tokens", DefaultValue = "0", Description = "The maximum length of the extracted tokens; if set to 0, the length is unlimited.", Example = "MaxTokenLength=\"30\"")]
	[Validate(Mandatory = false)]
	public int MaxTokenLength { get; set; }

	[Property(Name = "minTokenLength", DisplayName = "Minimum length of extracted tokens", DefaultValue = "0", Description = "The minimum length of the extracted tokens; if set to 0, the length is unlimited.", Example = "MinTokenLength=\"3\"")]
	[Validate(Mandatory = false)]
	public int MinTokenLength { get; set; }

	[Property(Name = "maxTokenCount", DisplayName = "Maximum number of tokens to extract", DefaultValue = "0", Description = "The maximum number of tokens to extract; if set to 0, the number is unlimited.", Example = "MaxTokenCount=\"2000\"")]
	[Validate(Mandatory = false)]
	public int MaxTokenCount { get; set; }

	public TermExtractorOperator()
	{
		base.TimeoutSeconds = 30;
	}

	protected override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Expected O, but got Unknown
		CieValidationUtils.PopulateDefaultValues((NamedPlugIn)this, true);
		if (InputFields == null || InputFields.Count == 0)
		{
			status.AddError("The input field must not be empty.");
		}
		else if (inputEdges == null || inputEdges.Count == 0)
		{
			status.AddError("The operator has no inputs.");
		}
		else
		{
			int num = 0;
			IRecordSetTypeDescriptor recordSetType = inputEdges[0].RecordSetType;
			foreach (string inputField in InputFields)
			{
				int num2 = recordSetType.RecordType.Position(inputField);
				if (num2 < 0)
				{
					ULS.SendTraceTag(2220043u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)50, "TermExtractorOperator: Could not locate field '{0}' in input", new object[1] { inputField });
					continue;
				}
				FieldOccurrence val = recordSetType.RecordType[num2];
				if (!((object)val.Type).Equals((object)TextualType.Singleton))
				{
					status.AddError(string.Format(CultureInfo.InvariantCulture, "The field {0} must be of type {1}, not of type {2}.", new object[3]
					{
						inputField,
						((AbstractTypeDescriptor)TextualType.Singleton).TypeName,
						val.Type.TypeName
					}));
				}
				num++;
			}
			if (num == 0)
			{
				string message = string.Format(CultureInfo.InvariantCulture, "Found none of the specified fields [{0}] in the input", new object[1] { string.Join(";", InputFields) });
				status.AddError(message);
			}
		}
		List<FieldOccurrence> list = new List<FieldOccurrence>(1);
		if (TermField.Length == 0)
		{
			status.AddError("The output field must not be empty.");
		}
		else
		{
			list.Add(new FieldOccurrence(TermField, (ITypeDescriptor)(object)TextualType.Singleton, -1));
		}
		CieValidationUtils.ValidateAndType((OperatorBase)this, status, inputEdges, list.ToArray());
	}
}
