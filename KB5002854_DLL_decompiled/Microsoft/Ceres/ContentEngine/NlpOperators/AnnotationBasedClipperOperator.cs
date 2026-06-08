using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Ceres.ContentEngine.Operators;
using Microsoft.Ceres.ContentEngine.Operators.BuiltIn.Util;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;
using Microsoft.Ceres.Evaluation.Operators.Utilities;
using Microsoft.Ceres.NlpBase.RichTypes;

namespace Microsoft.Ceres.ContentEngine.NlpOperators;

[Operator("AnnotationBasedClipper", MinInputCount = 1, MaxInputCount = 1, MinOutputCount = 1, MaxOutputCount = 1)]
[Serializable]
public class AnnotationBasedClipperOperator : AbstractCcrOperator<AnnotationBasedClipperOperator>
{
	[Property(Name = "inputField", DefaultValue = "\"body\"", Description = "Specifies the name of the field from where the annotations with the specified name will be looked for.", DisplayName = "Input field", Role = "InputField")]
	public string InputField { get; set; }

	[Property(Name = "outputField", DefaultValue = "\"body\"", Description = "Specifies the name of the field where the result will be saved. If the output field is equal to the input field, the input data will be overwritten.", DisplayName = "Output field")]
	public string OutputField { get; set; }

	[Property(Name = "removeInputField", DefaultValue = "false", Description = "A boolean value that indicates whether the input field will be excluded from the outputrecord. When input and output are the same, the property value is always considered to be 'false'.", DisplayName = "Remove input field")]
	public bool RemoveInputField { get; set; }

	[Property(Name = "annotationName", DefaultValue = "\"relevant\"", Description = "The operator will look for annotations with this name in the input field, and concatenate their content in the output field.", DisplayName = "Annotation name")]
	public string AnnotationName { get; set; }

	[Property(Name = "preserveInput", DefaultValue = "true", Description = "Copy input to output if there is no annotation with the specified name (true), or create an empty output field in this case (false).", DisplayName = "Preserve input")]
	public bool PreserveInput { get; set; }

	public AnnotationBasedClipperOperator()
	{
		CieValidationUtils.PopulateDefaultValues((NamedPlugIn)(object)this, true);
		PreserveInput = true;
	}

	protected override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
		if (ValidationUtils.ValidateInputExists(status, inputEdges) && ValidationUtils.ValidateInputTyped(status, inputEdges[0]) && ValidationUtils.ValidatePropertySet(status, InputField, "inputField") && ValidationUtils.ValidateInputFieldExists(status, InputField, inputEdges))
		{
			IRecordTypeDescriptor recordType = inputEdges[0].RecordSetType.RecordType;
			ITypeDescriptor type = recordType[InputField].Type;
			if ((object)type != (AbstractTypeDescriptor)(object)TextualType.Singleton)
			{
				status.AddError(string.Format(CultureInfo.InvariantCulture, "The field {0} must be of type {1}, not of type {2}.", new object[3]
				{
					InputField,
					((AbstractTypeDescriptor)TextualType.Singleton).TypeName,
					type.TypeName
				}));
			}
			ValidationUtils.ValidatePropertySet(status, AnnotationName, "annotationName");
			IRecordTypeDescriptor recordType2 = ((OperatorBase)(object)this).SingleInput.RecordSetType.RecordType;
			if (ValidationUtils.ValidatePropertySet(status, OutputField, "outputField"))
			{
				if (InputField.Equals(OutputField))
				{
					if (RemoveInputField)
					{
						status.AddWarning(string.Format(CultureInfo.InvariantCulture, "{0} will not be removed but overwritten since 'inputField' and 'outputField' have the same name.", new object[1] { InputField }));
						RemoveInputField = false;
					}
				}
				else if (recordType2.Contains(OutputField))
				{
					if ((object)recordType2[OutputField].Type == (AbstractTypeDescriptor)(object)TextualType.Singleton)
					{
						status.AddWarning(string.Format(CultureInfo.InvariantCulture, "{0} is an existing field in the input that will be overwritten.", new object[1] { OutputField }));
					}
					else
					{
						status.AddError(string.Format(CultureInfo.InvariantCulture, "{0} already exists in the input and its type is not {1}.", new object[2]
						{
							OutputField,
							((AbstractTypeDescriptor)TextualType.Singleton).TypeName
						}));
					}
				}
			}
		}
		if (status.Status == ValidationStatus.Error || ((OperatorBase)(object)this).SingleInput == null)
		{
			status.SetSingleOutput(null);
		}
		else
		{
			status.SetSingleOutput(CreateOutputRecordDescriptor(((OperatorBase)(object)this).SingleInput.RecordSetType));
		}
	}

	private IRecordSetTypeDescriptor CreateOutputRecordDescriptor(IRecordSetTypeDescriptor inputDescriptor)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected O, but got Unknown
		IRecordSetTypeDescriptor val = ((!RemoveInputField) ? inputDescriptor : RecordSetTypeDescriptors.Remove(inputDescriptor, new string[1] { InputField }));
		if (!inputDescriptor.RecordType.Contains(OutputField))
		{
			val = RecordSetTypeDescriptors.Append(val, (FieldOccurrence[])(object)new FieldOccurrence[1]
			{
				new FieldOccurrence(OutputField, (ITypeDescriptor)(object)TextualType.Singleton, -1)
			});
		}
		return val;
	}
}
