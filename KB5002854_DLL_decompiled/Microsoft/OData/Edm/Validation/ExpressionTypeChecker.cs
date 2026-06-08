using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm.Validation;

public static class ExpressionTypeChecker
{
	private static readonly bool[,] promotionMap = InitializePromotionMap();

	public static bool TryCast(this IEdmExpression expression, IEdmTypeReference type, out IEnumerable<EdmError> discoveredErrors)
	{
		return expression.TryCast(type, null, matchExactly: false, out discoveredErrors);
	}

	public static bool TryCast(this IEdmExpression expression, IEdmTypeReference type, IEdmType context, bool matchExactly, out IEnumerable<EdmError> discoveredErrors)
	{
		EdmUtil.CheckArgumentNull(expression, "expression");
		type = type.AsActualTypeReference();
		if (type == null || type.TypeKind() == EdmTypeKind.None)
		{
			discoveredErrors = Enumerable.Empty<EdmError>();
			return true;
		}
		switch (expression.ExpressionKind)
		{
		case EdmExpressionKind.BinaryConstant:
		case EdmExpressionKind.BooleanConstant:
		case EdmExpressionKind.DateTimeOffsetConstant:
		case EdmExpressionKind.DecimalConstant:
		case EdmExpressionKind.FloatingConstant:
		case EdmExpressionKind.GuidConstant:
		case EdmExpressionKind.IntegerConstant:
		case EdmExpressionKind.StringConstant:
		case EdmExpressionKind.DurationConstant:
		case EdmExpressionKind.DateConstant:
		case EdmExpressionKind.TimeOfDayConstant:
		{
			IEdmPrimitiveValue edmPrimitiveValue = (IEdmPrimitiveValue)expression;
			if (edmPrimitiveValue.Type != null)
			{
				return edmPrimitiveValue.Type.TestTypeReferenceMatch(type, expression.Location(), matchExactly, out discoveredErrors);
			}
			return edmPrimitiveValue.TryCastPrimitiveAsType(type, out discoveredErrors);
		}
		case EdmExpressionKind.Null:
			return ((IEdmNullExpression)expression).TryCastNullAsType(type, out discoveredErrors);
		case EdmExpressionKind.Path:
		case EdmExpressionKind.PropertyPath:
		case EdmExpressionKind.NavigationPropertyPath:
			return ((IEdmPathExpression)expression).TryCastPathAsType(type, context, matchExactly, out discoveredErrors);
		case EdmExpressionKind.FunctionApplication:
		{
			IEdmApplyExpression edmApplyExpression = (IEdmApplyExpression)expression;
			if (edmApplyExpression.AppliedFunction != null)
			{
				IEdmOperation appliedFunction = edmApplyExpression.AppliedFunction;
				if (appliedFunction != null)
				{
					return appliedFunction.ReturnType.TestTypeReferenceMatch(type, expression.Location(), matchExactly, out discoveredErrors);
				}
			}
			discoveredErrors = Enumerable.Empty<EdmError>();
			return true;
		}
		case EdmExpressionKind.If:
			return ((IEdmIfExpression)expression).TryCastIfAsType(type, context, matchExactly, out discoveredErrors);
		case EdmExpressionKind.IsType:
			return EdmCoreModel.Instance.GetBoolean(isNullable: false).TestTypeReferenceMatch(type, expression.Location(), matchExactly, out discoveredErrors);
		case EdmExpressionKind.Record:
		{
			IEdmRecordExpression edmRecordExpression = (IEdmRecordExpression)expression;
			if (edmRecordExpression.DeclaredType != null)
			{
				return edmRecordExpression.DeclaredType.TestTypeReferenceMatch(type, expression.Location(), matchExactly, out discoveredErrors);
			}
			return edmRecordExpression.TryCastRecordAsType(type, context, matchExactly, out discoveredErrors);
		}
		case EdmExpressionKind.Collection:
		{
			IEdmCollectionExpression edmCollectionExpression = (IEdmCollectionExpression)expression;
			if (edmCollectionExpression.DeclaredType != null)
			{
				return edmCollectionExpression.DeclaredType.TestTypeReferenceMatch(type, expression.Location(), matchExactly, out discoveredErrors);
			}
			return edmCollectionExpression.TryCastCollectionAsType(type, context, matchExactly, out discoveredErrors);
		}
		case EdmExpressionKind.Labeled:
			return ((IEdmLabeledExpression)expression).Expression.TryCast(type, context, matchExactly, out discoveredErrors);
		case EdmExpressionKind.Cast:
			return ((IEdmCastExpression)expression).Type.TestTypeReferenceMatch(type, expression.Location(), matchExactly, out discoveredErrors);
		case EdmExpressionKind.LabeledExpressionReference:
			return ((IEdmLabeledExpressionReferenceExpression)expression).ReferencedLabeledExpression.TryCast(type, out discoveredErrors);
		default:
			discoveredErrors = new EdmError[1]
			{
				new EdmError(expression.Location(), EdmErrorCode.ExpressionNotValidForTheAssertedType, Strings.EdmModel_Validator_Semantic_ExpressionNotValidForTheAssertedType)
			};
			return false;
		}
	}

	internal static bool TryCastPrimitiveAsType(this IEdmPrimitiveValue expression, IEdmTypeReference type, out IEnumerable<EdmError> discoveredErrors)
	{
		if (!type.IsPrimitive())
		{
			discoveredErrors = new EdmError[1]
			{
				new EdmError(expression.Location(), EdmErrorCode.PrimitiveConstantExpressionNotValidForNonPrimitiveType, Strings.EdmModel_Validator_Semantic_PrimitiveConstantExpressionNotValidForNonPrimitiveType)
			};
			return false;
		}
		switch (expression.ValueKind)
		{
		case EdmValueKind.Binary:
			return TryCastBinaryConstantAsType((IEdmBinaryConstantExpression)expression, type, out discoveredErrors);
		case EdmValueKind.Boolean:
			return TryCastBooleanConstantAsType((IEdmBooleanConstantExpression)expression, type, out discoveredErrors);
		case EdmValueKind.DateTimeOffset:
			return TryCastDateTimeOffsetConstantAsType((IEdmDateTimeOffsetConstantExpression)expression, type, out discoveredErrors);
		case EdmValueKind.Decimal:
			return TryCastDecimalConstantAsType((IEdmDecimalConstantExpression)expression, type, out discoveredErrors);
		case EdmValueKind.Floating:
			return TryCastFloatingConstantAsType((IEdmFloatingConstantExpression)expression, type, out discoveredErrors);
		case EdmValueKind.Guid:
			return TryCastGuidConstantAsType((IEdmGuidConstantExpression)expression, type, out discoveredErrors);
		case EdmValueKind.Integer:
			return TryCastIntegerConstantAsType((IEdmIntegerConstantExpression)expression, type, out discoveredErrors);
		case EdmValueKind.String:
			return TryCastStringConstantAsType((IEdmStringConstantExpression)expression, type, out discoveredErrors);
		case EdmValueKind.Duration:
			return TryCastDurationConstantAsType((IEdmDurationConstantExpression)expression, type, out discoveredErrors);
		case EdmValueKind.Date:
			return TryCastDateConstantAsType((IEdmDateConstantExpression)expression, type, out discoveredErrors);
		case EdmValueKind.TimeOfDay:
			return TryCastTimeOfDayConstantAsType((IEdmTimeOfDayConstantExpression)expression, type, out discoveredErrors);
		default:
			discoveredErrors = new EdmError[1]
			{
				new EdmError(expression.Location(), EdmErrorCode.ExpressionPrimitiveKindNotValidForAssertedType, Strings.EdmModel_Validator_Semantic_ExpressionPrimitiveKindNotValidForAssertedType)
			};
			return false;
		}
	}

	internal static bool TryCastNullAsType(this IEdmNullExpression expression, IEdmTypeReference type, out IEnumerable<EdmError> discoveredErrors)
	{
		if (!type.IsNullable)
		{
			discoveredErrors = new EdmError[1]
			{
				new EdmError(expression.Location(), EdmErrorCode.NullCannotBeAssertedToBeANonNullableType, Strings.EdmModel_Validator_Semantic_NullCannotBeAssertedToBeANonNullableType)
			};
			return false;
		}
		discoveredErrors = Enumerable.Empty<EdmError>();
		return true;
	}

	internal static bool TryCastPathAsType(this IEdmPathExpression expression, IEdmTypeReference type, IEdmType context, bool matchExactly, out IEnumerable<EdmError> discoveredErrors)
	{
		if (context is IEdmStructuredType)
		{
			IEdmType edmType = context;
			foreach (string pathSegment in expression.PathSegments)
			{
				if (!(edmType is IEdmStructuredType edmStructuredType2))
				{
					discoveredErrors = new EdmError[1]
					{
						new EdmError(expression.Location(), EdmErrorCode.PathIsNotValidForTheGivenContext, Strings.EdmModel_Validator_Semantic_PathIsNotValidForTheGivenContext(pathSegment))
					};
					return false;
				}
				edmType = edmStructuredType2.FindProperty(pathSegment)?.Type.Definition;
				if (edmType == null)
				{
					discoveredErrors = Enumerable.Empty<EdmError>();
					return true;
				}
			}
			return edmType.TestTypeMatch(type.Definition, expression.Location(), matchExactly, out discoveredErrors);
		}
		discoveredErrors = Enumerable.Empty<EdmError>();
		return true;
	}

	internal static bool TryCastIfAsType(this IEdmIfExpression expression, IEdmTypeReference type, IEdmType context, bool matchExactly, out IEnumerable<EdmError> discoveredErrors)
	{
		bool flag = expression.TrueExpression.TryCast(type, context, matchExactly, out var discoveredErrors2);
		flag = expression.FalseExpression.TryCast(type, context, matchExactly, out var discoveredErrors3) && flag;
		if (!flag)
		{
			List<EdmError> list = new List<EdmError>(discoveredErrors2);
			list.AddRange(discoveredErrors3);
			discoveredErrors = list;
		}
		else
		{
			discoveredErrors = Enumerable.Empty<EdmError>();
		}
		return flag;
	}

	internal static bool TryCastRecordAsType(this IEdmRecordExpression expression, IEdmTypeReference type, IEdmType context, bool matchExactly, out IEnumerable<EdmError> discoveredErrors)
	{
		EdmUtil.CheckArgumentNull(expression, "expression");
		EdmUtil.CheckArgumentNull(type, "type");
		if (!type.IsStructured())
		{
			discoveredErrors = new EdmError[1]
			{
				new EdmError(expression.Location(), EdmErrorCode.RecordExpressionNotValidForNonStructuredType, Strings.EdmModel_Validator_Semantic_RecordExpressionNotValidForNonStructuredType)
			};
			return false;
		}
		HashSetInternal<string> hashSetInternal = new HashSetInternal<string>();
		List<EdmError> list = new List<EdmError>();
		IEdmStructuredTypeReference type2 = type.AsStructured();
		foreach (IEdmProperty typeProperty in type2.StructuredDefinition().Properties())
		{
			IEnumerable<IEdmPropertyConstructor> properties = expression.Properties;
			Func<IEdmPropertyConstructor, bool> predicate = (IEdmPropertyConstructor p) => p.Name == typeProperty.Name;
			IEdmPropertyConstructor edmPropertyConstructor = properties.FirstOrDefault(predicate);
			if (edmPropertyConstructor == null)
			{
				list.Add(new EdmError(expression.Location(), EdmErrorCode.RecordExpressionMissingRequiredProperty, Strings.EdmModel_Validator_Semantic_RecordExpressionMissingProperty(typeProperty.Name)));
				continue;
			}
			if (!edmPropertyConstructor.Value.TryCast(typeProperty.Type, context, matchExactly, out var discoveredErrors2))
			{
				foreach (EdmError item in discoveredErrors2)
				{
					list.Add(item);
				}
			}
			hashSetInternal.Add(typeProperty.Name);
		}
		if (!type2.IsOpen())
		{
			foreach (IEdmPropertyConstructor property in expression.Properties)
			{
				if (!hashSetInternal.Contains(property.Name))
				{
					list.Add(new EdmError(expression.Location(), EdmErrorCode.RecordExpressionHasExtraProperties, Strings.EdmModel_Validator_Semantic_RecordExpressionHasExtraProperties(property.Name)));
				}
			}
		}
		if (list.FirstOrDefault() != null)
		{
			discoveredErrors = list;
			return false;
		}
		discoveredErrors = Enumerable.Empty<EdmError>();
		return true;
	}

	internal static bool TryCastCollectionAsType(this IEdmCollectionExpression expression, IEdmTypeReference type, IEdmType context, bool matchExactly, out IEnumerable<EdmError> discoveredErrors)
	{
		if (!type.IsCollection())
		{
			discoveredErrors = new EdmError[1]
			{
				new EdmError(expression.Location(), EdmErrorCode.CollectionExpressionNotValidForNonCollectionType, Strings.EdmModel_Validator_Semantic_CollectionExpressionNotValidForNonCollectionType)
			};
			return false;
		}
		IEdmTypeReference type2 = type.AsCollection().ElementType();
		bool flag = true;
		List<EdmError> list = new List<EdmError>();
		foreach (IEdmExpression element in expression.Elements)
		{
			flag = element.TryCast(type2, context, matchExactly, out var discoveredErrors2) && flag;
			list.AddRange(discoveredErrors2);
		}
		discoveredErrors = list;
		return flag;
	}

	private static bool TryCastGuidConstantAsType(IEdmGuidConstantExpression expression, IEdmTypeReference type, out IEnumerable<EdmError> discoveredErrors)
	{
		if (!type.IsGuid())
		{
			discoveredErrors = new EdmError[1]
			{
				new EdmError(expression.Location(), EdmErrorCode.ExpressionPrimitiveKindNotValidForAssertedType, Strings.EdmModel_Validator_Semantic_ExpressionPrimitiveKindNotValidForAssertedType)
			};
			return false;
		}
		discoveredErrors = Enumerable.Empty<EdmError>();
		return true;
	}

	private static bool TryCastFloatingConstantAsType(IEdmFloatingConstantExpression expression, IEdmTypeReference type, out IEnumerable<EdmError> discoveredErrors)
	{
		if (!type.IsFloating())
		{
			discoveredErrors = new EdmError[1]
			{
				new EdmError(expression.Location(), EdmErrorCode.ExpressionPrimitiveKindNotValidForAssertedType, Strings.EdmModel_Validator_Semantic_ExpressionPrimitiveKindNotValidForAssertedType)
			};
			return false;
		}
		discoveredErrors = Enumerable.Empty<EdmError>();
		return true;
	}

	private static bool TryCastDecimalConstantAsType(IEdmDecimalConstantExpression expression, IEdmTypeReference type, out IEnumerable<EdmError> discoveredErrors)
	{
		if (!type.IsDecimal())
		{
			discoveredErrors = new EdmError[1]
			{
				new EdmError(expression.Location(), EdmErrorCode.ExpressionPrimitiveKindNotValidForAssertedType, Strings.EdmModel_Validator_Semantic_ExpressionPrimitiveKindNotValidForAssertedType)
			};
			return false;
		}
		discoveredErrors = Enumerable.Empty<EdmError>();
		return true;
	}

	private static bool TryCastDateTimeOffsetConstantAsType(IEdmDateTimeOffsetConstantExpression expression, IEdmTypeReference type, out IEnumerable<EdmError> discoveredErrors)
	{
		if (!type.IsDateTimeOffset())
		{
			discoveredErrors = new EdmError[1]
			{
				new EdmError(expression.Location(), EdmErrorCode.ExpressionPrimitiveKindNotValidForAssertedType, Strings.EdmModel_Validator_Semantic_ExpressionPrimitiveKindNotValidForAssertedType)
			};
			return false;
		}
		discoveredErrors = Enumerable.Empty<EdmError>();
		return true;
	}

	private static bool TryCastDurationConstantAsType(IEdmDurationConstantExpression expression, IEdmTypeReference type, out IEnumerable<EdmError> discoveredErrors)
	{
		if (!type.IsDuration())
		{
			discoveredErrors = new EdmError[1]
			{
				new EdmError(expression.Location(), EdmErrorCode.ExpressionPrimitiveKindNotValidForAssertedType, Strings.EdmModel_Validator_Semantic_ExpressionPrimitiveKindNotValidForAssertedType)
			};
			return false;
		}
		discoveredErrors = Enumerable.Empty<EdmError>();
		return true;
	}

	private static bool TryCastDateConstantAsType(IEdmDateConstantExpression expression, IEdmTypeReference type, out IEnumerable<EdmError> discoveredErrors)
	{
		if (!type.IsDate())
		{
			discoveredErrors = new EdmError[1]
			{
				new EdmError(expression.Location(), EdmErrorCode.ExpressionPrimitiveKindNotValidForAssertedType, Strings.EdmModel_Validator_Semantic_ExpressionPrimitiveKindNotValidForAssertedType)
			};
			return false;
		}
		discoveredErrors = Enumerable.Empty<EdmError>();
		return true;
	}

	private static bool TryCastTimeOfDayConstantAsType(IEdmTimeOfDayConstantExpression expression, IEdmTypeReference type, out IEnumerable<EdmError> discoveredErrors)
	{
		if (!type.IsTimeOfDay())
		{
			discoveredErrors = new EdmError[1]
			{
				new EdmError(expression.Location(), EdmErrorCode.ExpressionPrimitiveKindNotValidForAssertedType, Strings.EdmModel_Validator_Semantic_ExpressionPrimitiveKindNotValidForAssertedType)
			};
			return false;
		}
		discoveredErrors = Enumerable.Empty<EdmError>();
		return true;
	}

	private static bool TryCastBooleanConstantAsType(IEdmBooleanConstantExpression expression, IEdmTypeReference type, out IEnumerable<EdmError> discoveredErrors)
	{
		if (!type.IsBoolean())
		{
			discoveredErrors = new EdmError[1]
			{
				new EdmError(expression.Location(), EdmErrorCode.ExpressionPrimitiveKindNotValidForAssertedType, Strings.EdmModel_Validator_Semantic_ExpressionPrimitiveKindNotValidForAssertedType)
			};
			return false;
		}
		discoveredErrors = Enumerable.Empty<EdmError>();
		return true;
	}

	private static bool TryCastStringConstantAsType(IEdmStringConstantExpression expression, IEdmTypeReference type, out IEnumerable<EdmError> discoveredErrors)
	{
		if (!type.IsString())
		{
			discoveredErrors = new EdmError[1]
			{
				new EdmError(expression.Location(), EdmErrorCode.ExpressionPrimitiveKindNotValidForAssertedType, Strings.EdmModel_Validator_Semantic_ExpressionPrimitiveKindNotValidForAssertedType)
			};
			return false;
		}
		IEdmStringTypeReference edmStringTypeReference = type.AsString();
		if (edmStringTypeReference.MaxLength.HasValue && expression.Value.Length > edmStringTypeReference.MaxLength.Value)
		{
			discoveredErrors = new EdmError[1]
			{
				new EdmError(expression.Location(), EdmErrorCode.StringConstantLengthOutOfRange, Strings.EdmModel_Validator_Semantic_StringConstantLengthOutOfRange(expression.Value.Length, edmStringTypeReference.MaxLength.Value))
			};
			return false;
		}
		discoveredErrors = Enumerable.Empty<EdmError>();
		return true;
	}

	private static bool TryCastIntegerConstantAsType(IEdmIntegerConstantExpression expression, IEdmTypeReference type, out IEnumerable<EdmError> discoveredErrors)
	{
		if (!type.IsIntegral())
		{
			discoveredErrors = new EdmError[1]
			{
				new EdmError(expression.Location(), EdmErrorCode.ExpressionPrimitiveKindNotValidForAssertedType, Strings.EdmModel_Validator_Semantic_ExpressionPrimitiveKindNotValidForAssertedType)
			};
			return false;
		}
		switch (type.PrimitiveKind())
		{
		case EdmPrimitiveTypeKind.Int64:
			return TryCastIntegerConstantInRange(expression, long.MinValue, long.MaxValue, out discoveredErrors);
		case EdmPrimitiveTypeKind.Int32:
			return TryCastIntegerConstantInRange(expression, -2147483648L, 2147483647L, out discoveredErrors);
		case EdmPrimitiveTypeKind.Int16:
			return TryCastIntegerConstantInRange(expression, -32768L, 32767L, out discoveredErrors);
		case EdmPrimitiveTypeKind.Byte:
			return TryCastIntegerConstantInRange(expression, 0L, 255L, out discoveredErrors);
		case EdmPrimitiveTypeKind.SByte:
			return TryCastIntegerConstantInRange(expression, -128L, 127L, out discoveredErrors);
		default:
			discoveredErrors = new EdmError[1]
			{
				new EdmError(expression.Location(), EdmErrorCode.ExpressionPrimitiveKindNotValidForAssertedType, Strings.EdmModel_Validator_Semantic_ExpressionPrimitiveKindNotValidForAssertedType)
			};
			return false;
		}
	}

	private static bool TryCastIntegerConstantInRange(IEdmIntegerConstantExpression expression, long min, long max, out IEnumerable<EdmError> discoveredErrors)
	{
		if (expression.Value < min || expression.Value > max)
		{
			discoveredErrors = new EdmError[1]
			{
				new EdmError(expression.Location(), EdmErrorCode.IntegerConstantValueOutOfRange, Strings.EdmModel_Validator_Semantic_IntegerConstantValueOutOfRange)
			};
			return false;
		}
		discoveredErrors = Enumerable.Empty<EdmError>();
		return true;
	}

	private static bool TryCastBinaryConstantAsType(IEdmBinaryConstantExpression expression, IEdmTypeReference type, out IEnumerable<EdmError> discoveredErrors)
	{
		if (!type.IsBinary())
		{
			discoveredErrors = new EdmError[1]
			{
				new EdmError(expression.Location(), EdmErrorCode.ExpressionPrimitiveKindNotValidForAssertedType, Strings.EdmModel_Validator_Semantic_ExpressionPrimitiveKindNotValidForAssertedType)
			};
			return false;
		}
		IEdmBinaryTypeReference edmBinaryTypeReference = type.AsBinary();
		if (edmBinaryTypeReference.MaxLength.HasValue && expression.Value.Length > edmBinaryTypeReference.MaxLength.Value)
		{
			discoveredErrors = new EdmError[1]
			{
				new EdmError(expression.Location(), EdmErrorCode.BinaryConstantLengthOutOfRange, Strings.EdmModel_Validator_Semantic_BinaryConstantLengthOutOfRange(expression.Value.Length, edmBinaryTypeReference.MaxLength.Value))
			};
			return false;
		}
		discoveredErrors = Enumerable.Empty<EdmError>();
		return true;
	}

	private static bool TestTypeReferenceMatch(this IEdmTypeReference expressionType, IEdmTypeReference assertedType, EdmLocation location, bool matchExactly, out IEnumerable<EdmError> discoveredErrors)
	{
		if (!expressionType.TestNullabilityMatch(assertedType, location, out discoveredErrors))
		{
			return false;
		}
		if (expressionType.IsBad())
		{
			discoveredErrors = Enumerable.Empty<EdmError>();
			return true;
		}
		return expressionType.Definition.TestTypeMatch(assertedType.Definition, location, matchExactly, out discoveredErrors);
	}

	private static bool TestTypeMatch(this IEdmType expressionType, IEdmType assertedType, EdmLocation location, bool matchExactly, out IEnumerable<EdmError> discoveredErrors)
	{
		if (matchExactly)
		{
			if (!expressionType.IsEquivalentTo(assertedType))
			{
				discoveredErrors = new EdmError[1]
				{
					new EdmError(location, EdmErrorCode.ExpressionNotValidForTheAssertedType, Strings.EdmModel_Validator_Semantic_ExpressionNotValidForTheAssertedType)
				};
				return false;
			}
		}
		else
		{
			if (expressionType.TypeKind == EdmTypeKind.None || expressionType.IsBad())
			{
				discoveredErrors = Enumerable.Empty<EdmError>();
				return true;
			}
			if (expressionType.TypeKind == EdmTypeKind.Primitive && assertedType.TypeKind == EdmTypeKind.Primitive)
			{
				IEdmPrimitiveType edmPrimitiveType = expressionType as IEdmPrimitiveType;
				IEdmPrimitiveType edmPrimitiveType2 = assertedType as IEdmPrimitiveType;
				if (!edmPrimitiveType.PrimitiveKind.PromotesTo(edmPrimitiveType2.PrimitiveKind))
				{
					discoveredErrors = new EdmError[1]
					{
						new EdmError(location, EdmErrorCode.ExpressionPrimitiveKindNotValidForAssertedType, Strings.EdmModel_Validator_Semantic_ExpressionPrimitiveKindCannotPromoteToAssertedType(expressionType.ToTraceString(), assertedType.ToTraceString()))
					};
					return false;
				}
			}
			else if (!expressionType.IsOrInheritsFrom(assertedType))
			{
				discoveredErrors = new EdmError[1]
				{
					new EdmError(location, EdmErrorCode.ExpressionNotValidForTheAssertedType, Strings.EdmModel_Validator_Semantic_ExpressionNotValidForTheAssertedType)
				};
				return false;
			}
		}
		discoveredErrors = Enumerable.Empty<EdmError>();
		return true;
	}

	private static bool TestNullabilityMatch(this IEdmTypeReference expressionType, IEdmTypeReference assertedType, EdmLocation location, out IEnumerable<EdmError> discoveredErrors)
	{
		if (!assertedType.IsNullable && expressionType.IsNullable)
		{
			discoveredErrors = new EdmError[1]
			{
				new EdmError(location, EdmErrorCode.CannotAssertNullableTypeAsNonNullableType, Strings.EdmModel_Validator_Semantic_CannotAssertNullableTypeAsNonNullableType(expressionType.FullName()))
			};
			return false;
		}
		discoveredErrors = Enumerable.Empty<EdmError>();
		return true;
	}

	private static bool PromotesTo(this EdmPrimitiveTypeKind startingKind, EdmPrimitiveTypeKind target)
	{
		if (startingKind != target)
		{
			return promotionMap[(int)startingKind, (int)target];
		}
		return true;
	}

	private static bool[,] InitializePromotionMap()
	{
		int num = (from f in PlatformHelper.GetFields(typeof(EdmPrimitiveTypeKind))
			where f.IsLiteral
			select f).Count();
		bool[,] array = new bool[num, num];
		array[3, 8] = true;
		array[3, 9] = true;
		array[3, 10] = true;
		array[11, 8] = true;
		array[11, 9] = true;
		array[11, 10] = true;
		array[8, 9] = true;
		array[8, 10] = true;
		array[9, 10] = true;
		array[12, 6] = true;
		array[20, 16] = true;
		array[18, 16] = true;
		array[22, 16] = true;
		array[23, 16] = true;
		array[21, 16] = true;
		array[17, 16] = true;
		array[19, 16] = true;
		array[28, 24] = true;
		array[26, 24] = true;
		array[30, 24] = true;
		array[31, 24] = true;
		array[29, 24] = true;
		array[25, 24] = true;
		array[27, 24] = true;
		return array;
	}
}
