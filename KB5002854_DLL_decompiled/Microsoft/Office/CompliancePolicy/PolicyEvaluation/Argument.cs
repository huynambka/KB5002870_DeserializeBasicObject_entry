using System;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public abstract class Argument
{
	private static List<Type> supportedNumericalTypes;

	private static List<Type> supportedComparableTypes;

	private static List<Type> supportedEquatableTypes;

	private Type type;

	public Type Type => type;

	public bool IsNumericalType => supportedNumericalTypes.Contains(type);

	public bool IsComparableType => supportedComparableTypes.Contains(type);

	public bool IsEquatableType => IsTypeEquatable(type);

	public bool IsEquatableCollectionType => IsTypeEquatableCollection(type);

	public bool IsEnumType => type.BaseType == typeof(Enum);

	static Argument()
	{
		supportedNumericalTypes = new List<Type>(3)
		{
			typeof(int),
			typeof(long),
			typeof(ulong)
		};
		supportedComparableTypes = new List<Type>(1 + supportedNumericalTypes.Count) { typeof(DateTime) };
		supportedComparableTypes.AddRange(supportedNumericalTypes);
		supportedEquatableTypes = new List<Type>(4 + supportedComparableTypes.Count)
		{
			typeof(string),
			typeof(Guid),
			typeof(bool),
			typeof(Enum)
		};
		supportedEquatableTypes.AddRange(supportedComparableTypes);
	}

	public Argument(Type type)
	{
		this.type = type;
	}

	public bool IsCollectionOfType(Type elementType)
	{
		return IsTypeCollectionOfType(type, elementType);
	}

	public abstract object GetValue(PolicyEvaluationContext context);

	public bool IsComparableTo(Argument argument)
	{
		if (IsComparableType)
		{
			return type == argument.type;
		}
		return false;
	}

	public bool IsEquatableTo(Argument argument)
	{
		bool result = false;
		if (IsEquatableType)
		{
			result = ((!argument.IsEquatableType) ? argument.IsCollectionOfType(Type) : (Type == argument.Type));
		}
		else if (argument.IsEquatableType)
		{
			result = IsCollectionOfType(argument.Type);
		}
		else
		{
			foreach (Type supportedEquatableType in supportedEquatableTypes)
			{
				if (IsCollectionOfType(supportedEquatableType) && argument.IsCollectionOfType(supportedEquatableType))
				{
					result = true;
					break;
				}
			}
		}
		return result;
	}

	internal static bool IsTypeEquatable(Type type)
	{
		if (!supportedEquatableTypes.Contains(type))
		{
			return type.BaseType == typeof(Enum);
		}
		return true;
	}

	internal static bool IsTypeEquatableCollection(Type type)
	{
		foreach (Type supportedEquatableType in supportedEquatableTypes)
		{
			if (IsTypeCollectionOfType(type, supportedEquatableType))
			{
				return true;
			}
		}
		return false;
	}

	internal static bool IsTypeCollectionOfType(Type type, Type elementType)
	{
		Type type2 = ((type.IsInterface && type.GetGenericTypeDefinition() == typeof(IEnumerable<>)) ? type : type.GetInterface(typeof(IEnumerable<>).Name));
		if (type2 != null)
		{
			Type[] genericArguments = type2.GetGenericArguments();
			if (genericArguments.Count() == 1)
			{
				if (!(genericArguments.First() == elementType))
				{
					return genericArguments.First().BaseType == elementType;
				}
				return true;
			}
			return false;
		}
		return false;
	}
}
