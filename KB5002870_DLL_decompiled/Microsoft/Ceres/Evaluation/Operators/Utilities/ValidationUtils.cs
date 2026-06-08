using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;

namespace Microsoft.Ceres.Evaluation.Operators.Utilities;

public static class ValidationUtils
{
	public static bool ValidateInputExists(PlugInStatus status, IList<Edge> inputEdges)
	{
		if (inputEdges != null && inputEdges.Count != 0)
		{
			return true;
		}
		status.AddError("The input cannot be empty");
		return false;
	}

	public static bool ValidateInputTyped(OperatorStatus status, Edge inputEdge)
	{
		if (inputEdge == null)
		{
			status.AddError("The input cannot be empty");
			return false;
		}
		if (!inputEdge.IsTyped())
		{
			status.AddError("The input is not typed.", null, inputEdge.Source);
			return false;
		}
		return true;
	}

	public static bool ValidatePropertySet(PlugInStatus status, object propertyValue, string propertyName)
	{
		if (propertyValue == null)
		{
			status.AddError($"The {propertyName} property must be set.");
			return false;
		}
		if (propertyValue is string value && string.IsNullOrEmpty(value))
		{
			status.AddError($"The {propertyName} property must be set.");
			return false;
		}
		return true;
	}

	public static bool ValidatePropertyInRange(PlugInStatus status, IComparable value, IComparable minValue, IComparable maxValue, string propertyName)
	{
		if (ValidatePropertySet(status, value, propertyName))
		{
			if (minValue == null)
			{
				status.AddError($"Cannot validate that property {propertyName} is in legal range. The minimum value is null.");
				return false;
			}
			if (maxValue == null)
			{
				status.AddError($"Cannot validate that property {propertyName} is in legal range. The maximum value is null.");
				return false;
			}
		}
		if (value.CompareTo(maxValue) > 0)
		{
			status.AddError($"The value {value} is not permitted for property {propertyName}. It exceeds the maximum permitted value ({maxValue})");
			return false;
		}
		if (value.CompareTo(minValue) < 0)
		{
			status.AddError($"The value {value} is not permitted for property {propertyName}. It is less than the permitted minimum value ({minValue})");
			return false;
		}
		return true;
	}

	public static bool ValidateInputFieldExists(OperatorStatus status, string fieldName, IList<Edge> inputEdges)
	{
		return ValidateAndGetField(status, fieldName, inputEdges) != null;
	}

	public static void ValidateFieldDoesNotExist(OperatorStatus status, string fieldName, IList<Edge> inputEdges)
	{
		if (inputEdges == null)
		{
			return;
		}
		foreach (Edge inputEdge in inputEdges)
		{
			if (inputEdge.IsTyped() && inputEdge.RecordSetType.RecordType.Position(fieldName) >= 0)
			{
				status.AddError($"Cannot add a field named {fieldName} because it already exists.", null, inputEdge.Source);
				break;
			}
		}
	}

	private static FieldOccurrence ValidateAndGetField(OperatorStatus status, string fieldName, IList<Edge> inputEdges)
	{
		if (string.IsNullOrEmpty(fieldName))
		{
			status.AddError($"Cannot locate field with no name in the input. Specify a non-empty name.");
			return null;
		}
		if (inputEdges == null || inputEdges.Count == 0)
		{
			status.AddError($"Cannot locate field {fieldName}. The operator has no inputs.");
			return null;
		}
		IRecordSetTypeDescriptor recordSetType = inputEdges[0].RecordSetType;
		if (recordSetType == null)
		{
			status.AddError($"Cannot locate field {fieldName}. The input type is not set.");
			return null;
		}
		if (recordSetType.RecordType.Count == 0)
		{
			status.AddError($"Cannot locate field {fieldName}. The input type contains no fields.");
			return null;
		}
		int num = recordSetType.RecordType.Position(fieldName);
		if (num < 0)
		{
			status.AddError($"Cannot locate field {fieldName} in input.");
			return null;
		}
		return recordSetType.RecordType[num];
	}

	public static bool ValidateTypedInputFieldExistence(OperatorStatus status, string fieldName, ITypeDescriptor requiredType, IList<Edge> inputEdges)
	{
		FieldOccurrence val = ValidateAndGetField(status, fieldName, inputEdges);
		if (val == null)
		{
			return false;
		}
		if (!((object)val.Type).Equals((object)requiredType))
		{
			status.AddError(string.Format(CultureInfo.InvariantCulture, "The field {0} must be of type {1}, not of type {2}.", new object[3]
			{
				fieldName,
				requiredType.TypeName,
				val.Type.TypeName
			}));
			return false;
		}
		return true;
	}

	public static bool ValidateTypedInputFieldExistence(OperatorStatus status, string fieldName, ITypeDescriptor[] requiredTypes, IList<Edge> inputEdges)
	{
		FieldOccurrence val = ValidateAndGetField(status, fieldName, inputEdges);
		if (val == null)
		{
			return false;
		}
		if (Array.Exists(requiredTypes, ((object)val.Type).Equals))
		{
			return true;
		}
		status.AddError(string.Format(CultureInfo.InvariantCulture, "The type of field {0} must be one of [{1}], not of type {2}.", new object[3]
		{
			fieldName,
			string.Join(",", requiredTypes.Select((ITypeDescriptor a) => a.TypeName).ToArray()),
			val.Type.TypeName
		}));
		return false;
	}

	public static ITypeDescriptor ValidateTypeName(PlugInStatus status, string typeName)
	{
		return ValidateTypeName(status, null, typeName);
	}

	public static ITypeDescriptor ValidateTypeName(PlugInStatus status, Uri @namespace, string typeName)
	{
		//IL_0010: Expected O, but got Unknown
		try
		{
			return TypeRegistry.Singleton.GetType(@namespace, typeName);
		}
		catch (TypeNotFoundException ex)
		{
			TypeNotFoundException ex2 = ex;
			status.AddError($"Failed to get type {typeName} : {((Exception)(object)ex2).Message}");
		}
		return null;
	}

	public static IRecordTypeDescriptor ValidateAndMergeTypes(OperatorStatus status, int prefix, IList<Edge> inputEdges)
	{
		if (!ValidateInputExists(status, inputEdges))
		{
			return null;
		}
		using (IEnumerator<Edge> enumerator = inputEdges.Where((Edge i) => i.RecordSetType.RecordType.Count < prefix).GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				Edge current = enumerator.Current;
				status.AddError("Fewer fields than the prefix " + prefix + " in the input.", null, current.Source);
				return null;
			}
		}
		BitArray bitArray = new BitArray(prefix);
		bitArray.SetAll(value: true);
		IRecordTypeDescriptor recordType = inputEdges[0].RecordSetType.RecordType;
		for (int num = 1; num < inputEdges.Count; num++)
		{
			for (int num2 = 0; num2 < prefix; num2++)
			{
				IRecordTypeDescriptor recordType2 = inputEdges[num].RecordSetType.RecordType;
				if (!recordType[num2].Name.Equals(recordType2[num2].Name) || !((object)recordType[num2].Type).Equals((object)recordType2[num2].Type))
				{
					status.AddError(string.Concat("Not all input were equal at the prefix: ", recordType, " != ", recordType2));
					return null;
				}
				bitArray.Set(num2, bitArray.Get(num2) && recordType2[num2].CanBeNull);
			}
		}
		RecordTypeDescriptorBuilder val = RecordTypeDescriptors.Builder();
		for (int num3 = 0; num3 < prefix; num3++)
		{
			val.AddField(recordType[num3].Name, recordType[num3].Type, bitArray.Get(num3));
		}
		return val.Build();
	}

	public static void AddProblemsFrom(this PlugInStatus to, NamedPlugIn from)
	{
		foreach (PlugInStatusMessage item in from m in @from.GetStatusMessages()
			where m.Severity == Severity.Error
			select m)
		{
			to.AddError(string.Concat("Reported by ", from, ":", item.Message), item.InvolvedProperty);
		}
		foreach (PlugInStatusMessage item2 in from m in @from.GetStatusMessages()
			where m.Severity == Severity.Warning
			select m)
		{
			to.AddWarning(string.Concat("Reported by ", from, ":", item2.Message), item2.InvolvedProperty);
		}
	}
}
