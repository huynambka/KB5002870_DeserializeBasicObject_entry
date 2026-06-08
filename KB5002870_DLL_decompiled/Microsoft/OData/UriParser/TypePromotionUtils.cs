using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using Microsoft.OData.Edm;
using Microsoft.OData.Metadata;

namespace Microsoft.OData.UriParser;

internal static class TypePromotionUtils
{
	private enum NumericTypeKind
	{
		NotNumeric,
		NotIntegral,
		SignedIntegral,
		UnsignedIntegral
	}

	private static readonly FunctionSignature[] logicalSignatures = new FunctionSignature[2]
	{
		new FunctionSignature((IEdmTypeReference[])(object)new IEdmPrimitiveTypeReference[2]
		{
			EdmCoreModel.Instance.GetBoolean(false),
			EdmCoreModel.Instance.GetBoolean(false)
		}, null),
		new FunctionSignature((IEdmTypeReference[])(object)new IEdmPrimitiveTypeReference[2]
		{
			EdmCoreModel.Instance.GetBoolean(true),
			EdmCoreModel.Instance.GetBoolean(true)
		}, null)
	};

	private static readonly FunctionSignature[] notSignatures = new FunctionSignature[2]
	{
		new FunctionSignature((IEdmTypeReference[])(object)new IEdmPrimitiveTypeReference[1] { EdmCoreModel.Instance.GetBoolean(false) }, null),
		new FunctionSignature((IEdmTypeReference[])(object)new IEdmPrimitiveTypeReference[1] { EdmCoreModel.Instance.GetBoolean(true) }, null)
	};

	private static readonly FunctionSignature[] arithmeticSignatures = new FunctionSignature[10]
	{
		new FunctionSignature((IEdmTypeReference[])(object)new IEdmPrimitiveTypeReference[2]
		{
			EdmCoreModel.Instance.GetInt32(false),
			EdmCoreModel.Instance.GetInt32(false)
		}, null),
		new FunctionSignature((IEdmTypeReference[])(object)new IEdmPrimitiveTypeReference[2]
		{
			EdmCoreModel.Instance.GetInt32(true),
			EdmCoreModel.Instance.GetInt32(true)
		}, null),
		new FunctionSignature((IEdmTypeReference[])(object)new IEdmPrimitiveTypeReference[2]
		{
			EdmCoreModel.Instance.GetInt64(false),
			EdmCoreModel.Instance.GetInt64(false)
		}, null),
		new FunctionSignature((IEdmTypeReference[])(object)new IEdmPrimitiveTypeReference[2]
		{
			EdmCoreModel.Instance.GetInt64(true),
			EdmCoreModel.Instance.GetInt64(true)
		}, null),
		new FunctionSignature((IEdmTypeReference[])(object)new IEdmPrimitiveTypeReference[2]
		{
			EdmCoreModel.Instance.GetSingle(false),
			EdmCoreModel.Instance.GetSingle(false)
		}, null),
		new FunctionSignature((IEdmTypeReference[])(object)new IEdmPrimitiveTypeReference[2]
		{
			EdmCoreModel.Instance.GetSingle(true),
			EdmCoreModel.Instance.GetSingle(true)
		}, null),
		new FunctionSignature((IEdmTypeReference[])(object)new IEdmPrimitiveTypeReference[2]
		{
			EdmCoreModel.Instance.GetDouble(false),
			EdmCoreModel.Instance.GetDouble(false)
		}, null),
		new FunctionSignature((IEdmTypeReference[])(object)new IEdmPrimitiveTypeReference[2]
		{
			EdmCoreModel.Instance.GetDouble(true),
			EdmCoreModel.Instance.GetDouble(true)
		}, null),
		new FunctionSignature((IEdmTypeReference[])(object)new IEdmDecimalTypeReference[2]
		{
			EdmCoreModel.Instance.GetDecimal(false),
			EdmCoreModel.Instance.GetDecimal(false)
		}, new FunctionSignature.CreateArgumentTypeWithFacets[2]
		{
			(int? p, int? s) => (IEdmTypeReference)(object)EdmCoreModel.Instance.GetDecimal(p, s, false),
			(int? p, int? s) => (IEdmTypeReference)(object)EdmCoreModel.Instance.GetDecimal(p, s, false)
		}),
		new FunctionSignature((IEdmTypeReference[])(object)new IEdmDecimalTypeReference[2]
		{
			EdmCoreModel.Instance.GetDecimal(true),
			EdmCoreModel.Instance.GetDecimal(true)
		}, new FunctionSignature.CreateArgumentTypeWithFacets[2]
		{
			(int? p, int? s) => (IEdmTypeReference)(object)EdmCoreModel.Instance.GetDecimal(p, s, true),
			(int? p, int? s) => (IEdmTypeReference)(object)EdmCoreModel.Instance.GetDecimal(p, s, true)
		})
	};

	private static readonly FunctionSignature[] AdditionSignatures = arithmeticSignatures.Concat(GetAdditionTermporalSignatures()).ToArray();

	private static readonly FunctionSignature[] SubtractionSignatures = arithmeticSignatures.Concat(GetSubtractionTermporalSignatures()).ToArray();

	private static readonly FunctionSignature[] relationalSignatures = new FunctionSignature[24]
	{
		new FunctionSignature((IEdmTypeReference[])(object)new IEdmPrimitiveTypeReference[2]
		{
			EdmCoreModel.Instance.GetInt32(false),
			EdmCoreModel.Instance.GetInt32(false)
		}, null),
		new FunctionSignature((IEdmTypeReference[])(object)new IEdmPrimitiveTypeReference[2]
		{
			EdmCoreModel.Instance.GetInt32(true),
			EdmCoreModel.Instance.GetInt32(true)
		}, null),
		new FunctionSignature((IEdmTypeReference[])(object)new IEdmPrimitiveTypeReference[2]
		{
			EdmCoreModel.Instance.GetInt64(false),
			EdmCoreModel.Instance.GetInt64(false)
		}, null),
		new FunctionSignature((IEdmTypeReference[])(object)new IEdmPrimitiveTypeReference[2]
		{
			EdmCoreModel.Instance.GetInt64(true),
			EdmCoreModel.Instance.GetInt64(true)
		}, null),
		new FunctionSignature((IEdmTypeReference[])(object)new IEdmPrimitiveTypeReference[2]
		{
			EdmCoreModel.Instance.GetSingle(false),
			EdmCoreModel.Instance.GetSingle(false)
		}, null),
		new FunctionSignature((IEdmTypeReference[])(object)new IEdmPrimitiveTypeReference[2]
		{
			EdmCoreModel.Instance.GetSingle(true),
			EdmCoreModel.Instance.GetSingle(true)
		}, null),
		new FunctionSignature((IEdmTypeReference[])(object)new IEdmPrimitiveTypeReference[2]
		{
			EdmCoreModel.Instance.GetDouble(false),
			EdmCoreModel.Instance.GetDouble(false)
		}, null),
		new FunctionSignature((IEdmTypeReference[])(object)new IEdmPrimitiveTypeReference[2]
		{
			EdmCoreModel.Instance.GetDouble(true),
			EdmCoreModel.Instance.GetDouble(true)
		}, null),
		new FunctionSignature((IEdmTypeReference[])(object)new IEdmDecimalTypeReference[2]
		{
			EdmCoreModel.Instance.GetDecimal(false),
			EdmCoreModel.Instance.GetDecimal(false)
		}, new FunctionSignature.CreateArgumentTypeWithFacets[2]
		{
			(int? p, int? s) => (IEdmTypeReference)(object)EdmCoreModel.Instance.GetDecimal(p, s, false),
			(int? p, int? s) => (IEdmTypeReference)(object)EdmCoreModel.Instance.GetDecimal(p, s, false)
		}),
		new FunctionSignature((IEdmTypeReference[])(object)new IEdmDecimalTypeReference[2]
		{
			EdmCoreModel.Instance.GetDecimal(true),
			EdmCoreModel.Instance.GetDecimal(true)
		}, new FunctionSignature.CreateArgumentTypeWithFacets[2]
		{
			(int? p, int? s) => (IEdmTypeReference)(object)EdmCoreModel.Instance.GetDecimal(p, s, true),
			(int? p, int? s) => (IEdmTypeReference)(object)EdmCoreModel.Instance.GetDecimal(p, s, true)
		}),
		new FunctionSignature((IEdmTypeReference[])(object)new IEdmStringTypeReference[2]
		{
			EdmCoreModel.Instance.GetString(true),
			EdmCoreModel.Instance.GetString(true)
		}, null),
		new FunctionSignature((IEdmTypeReference[])(object)new IEdmBinaryTypeReference[2]
		{
			EdmCoreModel.Instance.GetBinary(true),
			EdmCoreModel.Instance.GetBinary(true)
		}, null),
		new FunctionSignature((IEdmTypeReference[])(object)new IEdmPrimitiveTypeReference[2]
		{
			EdmCoreModel.Instance.GetBoolean(false),
			EdmCoreModel.Instance.GetBoolean(false)
		}, null),
		new FunctionSignature((IEdmTypeReference[])(object)new IEdmPrimitiveTypeReference[2]
		{
			EdmCoreModel.Instance.GetBoolean(true),
			EdmCoreModel.Instance.GetBoolean(true)
		}, null),
		new FunctionSignature((IEdmTypeReference[])(object)new IEdmPrimitiveTypeReference[2]
		{
			EdmCoreModel.Instance.GetGuid(false),
			EdmCoreModel.Instance.GetGuid(false)
		}, null),
		new FunctionSignature((IEdmTypeReference[])(object)new IEdmPrimitiveTypeReference[2]
		{
			EdmCoreModel.Instance.GetGuid(true),
			EdmCoreModel.Instance.GetGuid(true)
		}, null),
		new FunctionSignature((IEdmTypeReference[])(object)new IEdmPrimitiveTypeReference[2]
		{
			EdmCoreModel.Instance.GetDate(false),
			EdmCoreModel.Instance.GetDate(false)
		}, null),
		new FunctionSignature((IEdmTypeReference[])(object)new IEdmPrimitiveTypeReference[2]
		{
			EdmCoreModel.Instance.GetDate(true),
			EdmCoreModel.Instance.GetDate(true)
		}, null),
		new FunctionSignature((IEdmTypeReference[])(object)new IEdmTemporalTypeReference[2]
		{
			EdmCoreModel.Instance.GetTemporal((EdmPrimitiveTypeKind)4, false),
			EdmCoreModel.Instance.GetTemporal((EdmPrimitiveTypeKind)4, false)
		}, new FunctionSignature.CreateArgumentTypeWithFacets[2]
		{
			(int? p, int? s) => (IEdmTypeReference)(object)EdmCoreModel.Instance.GetTemporal((EdmPrimitiveTypeKind)4, p, false),
			(int? p, int? s) => (IEdmTypeReference)(object)EdmCoreModel.Instance.GetTemporal((EdmPrimitiveTypeKind)4, p, false)
		}),
		new FunctionSignature((IEdmTypeReference[])(object)new IEdmTemporalTypeReference[2]
		{
			EdmCoreModel.Instance.GetTemporal((EdmPrimitiveTypeKind)4, true),
			EdmCoreModel.Instance.GetTemporal((EdmPrimitiveTypeKind)4, true)
		}, new FunctionSignature.CreateArgumentTypeWithFacets[2]
		{
			(int? p, int? s) => (IEdmTypeReference)(object)EdmCoreModel.Instance.GetTemporal((EdmPrimitiveTypeKind)4, p, true),
			(int? p, int? s) => (IEdmTypeReference)(object)EdmCoreModel.Instance.GetTemporal((EdmPrimitiveTypeKind)4, p, true)
		}),
		new FunctionSignature((IEdmTypeReference[])(object)new IEdmTemporalTypeReference[2]
		{
			EdmCoreModel.Instance.GetTemporal((EdmPrimitiveTypeKind)15, false),
			EdmCoreModel.Instance.GetTemporal((EdmPrimitiveTypeKind)15, false)
		}, new FunctionSignature.CreateArgumentTypeWithFacets[2]
		{
			(int? p, int? s) => (IEdmTypeReference)(object)EdmCoreModel.Instance.GetTemporal((EdmPrimitiveTypeKind)15, p, false),
			(int? p, int? s) => (IEdmTypeReference)(object)EdmCoreModel.Instance.GetTemporal((EdmPrimitiveTypeKind)15, p, false)
		}),
		new FunctionSignature((IEdmTypeReference[])(object)new IEdmTemporalTypeReference[2]
		{
			EdmCoreModel.Instance.GetTemporal((EdmPrimitiveTypeKind)15, true),
			EdmCoreModel.Instance.GetTemporal((EdmPrimitiveTypeKind)15, true)
		}, new FunctionSignature.CreateArgumentTypeWithFacets[2]
		{
			(int? p, int? s) => (IEdmTypeReference)(object)EdmCoreModel.Instance.GetTemporal((EdmPrimitiveTypeKind)15, p, true),
			(int? p, int? s) => (IEdmTypeReference)(object)EdmCoreModel.Instance.GetTemporal((EdmPrimitiveTypeKind)15, p, true)
		}),
		new FunctionSignature((IEdmTypeReference[])(object)new IEdmTemporalTypeReference[2]
		{
			EdmCoreModel.Instance.GetTemporal((EdmPrimitiveTypeKind)33, false),
			EdmCoreModel.Instance.GetTemporal((EdmPrimitiveTypeKind)33, false)
		}, new FunctionSignature.CreateArgumentTypeWithFacets[2]
		{
			(int? p, int? s) => (IEdmTypeReference)(object)EdmCoreModel.Instance.GetTemporal((EdmPrimitiveTypeKind)33, p, false),
			(int? p, int? s) => (IEdmTypeReference)(object)EdmCoreModel.Instance.GetTemporal((EdmPrimitiveTypeKind)33, p, false)
		}),
		new FunctionSignature((IEdmTypeReference[])(object)new IEdmTemporalTypeReference[2]
		{
			EdmCoreModel.Instance.GetTemporal((EdmPrimitiveTypeKind)33, true),
			EdmCoreModel.Instance.GetTemporal((EdmPrimitiveTypeKind)33, true)
		}, new FunctionSignature.CreateArgumentTypeWithFacets[2]
		{
			(int? p, int? s) => (IEdmTypeReference)(object)EdmCoreModel.Instance.GetTemporal((EdmPrimitiveTypeKind)33, p, true),
			(int? p, int? s) => (IEdmTypeReference)(object)EdmCoreModel.Instance.GetTemporal((EdmPrimitiveTypeKind)33, p, true)
		})
	};

	private static readonly FunctionSignature[] negationSignatures = new FunctionSignature[12]
	{
		new FunctionSignature((IEdmTypeReference[])(object)new IEdmPrimitiveTypeReference[1] { EdmCoreModel.Instance.GetInt32(false) }, null),
		new FunctionSignature((IEdmTypeReference[])(object)new IEdmPrimitiveTypeReference[1] { EdmCoreModel.Instance.GetInt32(true) }, null),
		new FunctionSignature((IEdmTypeReference[])(object)new IEdmPrimitiveTypeReference[1] { EdmCoreModel.Instance.GetInt64(false) }, null),
		new FunctionSignature((IEdmTypeReference[])(object)new IEdmPrimitiveTypeReference[1] { EdmCoreModel.Instance.GetInt64(true) }, null),
		new FunctionSignature((IEdmTypeReference[])(object)new IEdmPrimitiveTypeReference[1] { EdmCoreModel.Instance.GetSingle(false) }, null),
		new FunctionSignature((IEdmTypeReference[])(object)new IEdmPrimitiveTypeReference[1] { EdmCoreModel.Instance.GetSingle(true) }, null),
		new FunctionSignature((IEdmTypeReference[])(object)new IEdmPrimitiveTypeReference[1] { EdmCoreModel.Instance.GetDouble(false) }, null),
		new FunctionSignature((IEdmTypeReference[])(object)new IEdmPrimitiveTypeReference[1] { EdmCoreModel.Instance.GetDouble(true) }, null),
		new FunctionSignature((IEdmTypeReference[])(object)new IEdmDecimalTypeReference[1] { EdmCoreModel.Instance.GetDecimal(false) }, new FunctionSignature.CreateArgumentTypeWithFacets[1]
		{
			(int? p, int? s) => (IEdmTypeReference)(object)EdmCoreModel.Instance.GetDecimal(p, s, false)
		}),
		new FunctionSignature((IEdmTypeReference[])(object)new IEdmDecimalTypeReference[1] { EdmCoreModel.Instance.GetDecimal(true) }, new FunctionSignature.CreateArgumentTypeWithFacets[1]
		{
			(int? p, int? s) => (IEdmTypeReference)(object)EdmCoreModel.Instance.GetDecimal(p, s, true)
		}),
		new FunctionSignature((IEdmTypeReference[])(object)new IEdmTemporalTypeReference[1] { EdmCoreModel.Instance.GetDuration(false) }, new FunctionSignature.CreateArgumentTypeWithFacets[1]
		{
			(int? p, int? s) => (IEdmTypeReference)(object)EdmCoreModel.Instance.GetTemporal((EdmPrimitiveTypeKind)15, p, false)
		}),
		new FunctionSignature((IEdmTypeReference[])(object)new IEdmTemporalTypeReference[1] { EdmCoreModel.Instance.GetDuration(true) }, new FunctionSignature.CreateArgumentTypeWithFacets[1]
		{
			(int? p, int? s) => (IEdmTypeReference)(object)EdmCoreModel.Instance.GetTemporal((EdmPrimitiveTypeKind)15, p, true)
		})
	};

	internal static void GetTypeFacets(IEdmTypeReference type, out int? precision, out int? scale)
	{
		precision = null;
		scale = null;
		IEdmDecimalTypeReference val = (IEdmDecimalTypeReference)(object)((type is IEdmDecimalTypeReference) ? type : null);
		if (val != null)
		{
			precision = val.Precision;
			scale = val.Scale;
			return;
		}
		IEdmTemporalTypeReference val2 = (IEdmTemporalTypeReference)(object)((type is IEdmTemporalTypeReference) ? type : null);
		if (val2 != null)
		{
			precision = val2.Precision;
		}
	}

	internal static bool PromoteOperandTypes(BinaryOperatorKind operatorKind, SingleValueNode leftNode, SingleValueNode rightNode, out IEdmTypeReference left, out IEdmTypeReference right, TypeFacetsPromotionRules facetsPromotionRules)
	{
		left = leftNode.TypeReference;
		right = rightNode.TypeReference;
		if (left == null && right == null)
		{
			return true;
		}
		if (operatorKind == BinaryOperatorKind.NotEqual || operatorKind == BinaryOperatorKind.Equal)
		{
			if (TryHandleEqualityOperatorForEntityOrComplexTypes(ref left, ref right))
			{
				return true;
			}
			if (left == null && right != null && (EdmTypeSemantics.IsEnum(right) || right is IEdmSpatialTypeReference))
			{
				left = right;
				return true;
			}
			if (right == null && left != null && (EdmTypeSemantics.IsEnum(left) || left is IEdmSpatialTypeReference))
			{
				right = left;
				return true;
			}
		}
		if (left != null && right != null && EdmTypeSemantics.IsEnum(left) && EdmTypeSemantics.IsEnum(right))
		{
			return string.Equals(ExtensionMethods.FullName(left), ExtensionMethods.FullName(right), StringComparison.Ordinal);
		}
		if (left != null && EdmTypeSemantics.IsTypeDefinition(left))
		{
			left = (IEdmTypeReference)(object)EdmTypeSemantics.AsPrimitive(left);
		}
		if (right != null && EdmTypeSemantics.IsTypeDefinition(right))
		{
			right = (IEdmTypeReference)(object)EdmTypeSemantics.AsPrimitive(right);
		}
		if ((left != null && !left.IsODataPrimitiveTypeKind()) || (right != null && !right.IsODataPrimitiveTypeKind()))
		{
			return false;
		}
		FunctionSignature bestMatch;
		bool flag = FindBestSignature(GetFunctionSignatures(operatorKind), new SingleValueNode[2] { leftNode, rightNode }, (IEdmTypeReference[])(object)new IEdmTypeReference[2] { left, right }, out bestMatch) == 1;
		if (flag)
		{
			GetTypeFacets(left, out var precision, out var scale);
			GetTypeFacets(right, out var precision2, out var scale2);
			int? promotedPrecision = facetsPromotionRules.GetPromotedPrecision(precision, precision2);
			int? promotedScale = facetsPromotionRules.GetPromotedScale(scale, scale2);
			left = bestMatch.GetArgumentTypeWithFacets(0, promotedPrecision, promotedScale);
			right = bestMatch.GetArgumentTypeWithFacets(1, promotedPrecision, promotedScale);
		}
		return flag;
	}

	internal static bool PromoteOperandType(UnaryOperatorKind operatorKind, ref IEdmTypeReference typeReference)
	{
		if (typeReference == null)
		{
			return true;
		}
		FunctionSignature[] functionSignatures = GetFunctionSignatures(operatorKind);
		SingleValueNode[] argumentNodes = new SingleValueNode[1];
		FunctionSignature bestMatch;
		bool flag = FindBestSignature(functionSignatures, argumentNodes, (IEdmTypeReference[])(object)new IEdmTypeReference[1] { typeReference }, out bestMatch) == 1;
		if (flag)
		{
			GetTypeFacets(typeReference, out var precision, out var scale);
			typeReference = bestMatch.GetArgumentTypeWithFacets(0, precision, scale);
		}
		return flag;
	}

	internal static FunctionSignatureWithReturnType FindBestFunctionSignature(FunctionSignatureWithReturnType[] functions, SingleValueNode[] argumentNodes)
	{
		IEdmTypeReference[] array = argumentNodes.Select((SingleValueNode s) => s.TypeReference).ToArray();
		List<FunctionSignatureWithReturnType> list = new List<FunctionSignatureWithReturnType>(functions.Length);
		foreach (FunctionSignatureWithReturnType functionSignatureWithReturnType in functions)
		{
			if (functionSignatureWithReturnType.ArgumentTypes.Length != array.Length)
			{
				continue;
			}
			bool flag = true;
			for (int num2 = 0; num2 < functionSignatureWithReturnType.ArgumentTypes.Length; num2++)
			{
				if (!CanPromoteNodeTo(argumentNodes[num2], array[num2], functionSignatureWithReturnType.ArgumentTypes[num2]))
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				list.Add(functionSignatureWithReturnType);
			}
		}
		if (list.Count == 0)
		{
			return null;
		}
		if (list.Count == 1)
		{
			return list[0];
		}
		int num3 = -1;
		for (int num4 = 0; num4 < list.Count; num4++)
		{
			bool flag2 = true;
			for (int num5 = 0; num5 < list.Count; num5++)
			{
				if (num4 != num5 && MatchesArgumentTypesBetterThan(array, list[num5].ArgumentTypes, list[num4].ArgumentTypes))
				{
					flag2 = false;
					break;
				}
			}
			if (flag2)
			{
				if (num3 != -1)
				{
					return null;
				}
				num3 = num4;
			}
		}
		if (num3 == -1)
		{
			return null;
		}
		return list[num3];
	}

	internal static FunctionSignature FindExactFunctionSignature(FunctionSignature[] functions, IEdmTypeReference[] argumentTypes)
	{
		foreach (FunctionSignature functionSignature in functions)
		{
			bool flag = true;
			if (functionSignature.ArgumentTypes.Length != argumentTypes.Length)
			{
				continue;
			}
			for (int j = 0; j < argumentTypes.Length; j++)
			{
				IEdmTypeReference val = functionSignature.ArgumentTypes[j];
				IEdmTypeReference val2 = argumentTypes[j];
				if (!val2.IsODataPrimitiveTypeKind())
				{
					flag = false;
					break;
				}
				if (!EdmElementComparer.IsEquivalentTo(val2, val))
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				return functionSignature;
			}
		}
		return null;
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "One method to describe all rules around converts.")]
	internal static bool CanConvertTo(SingleValueNode sourceNodeOrNull, IEdmTypeReference sourceReference, IEdmTypeReference targetReference)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		//IL_0036: Expected O, but got Unknown
		if (EdmElementComparer.IsEquivalentTo(sourceReference, targetReference))
		{
			return true;
		}
		if (targetReference.IsODataComplexTypeKind() || targetReference.IsODataEntityTypeKind())
		{
			return EdmLibraryExtensions.IsAssignableFrom((IEdmStructuredType)targetReference.Definition, (IEdmStructuredType)sourceReference.Definition);
		}
		if (EdmTypeSemantics.IsEnum(sourceReference) && EdmTypeSemantics.IsEnum(targetReference))
		{
			if (EdmElementComparer.IsEquivalentTo(sourceReference.Definition, targetReference.Definition))
			{
				if (!targetReference.IsNullable())
				{
					return !sourceReference.IsNullable();
				}
				return true;
			}
			return false;
		}
		IEdmPrimitiveTypeReference val = sourceReference.AsPrimitiveOrNull();
		IEdmPrimitiveTypeReference val2 = targetReference.AsPrimitiveOrNull();
		if (val == null || val2 == null)
		{
			return false;
		}
		return MetadataUtilsCommon.CanConvertPrimitiveTypeTo(sourceNodeOrNull, ExtensionMethods.PrimitiveDefinition(val), ExtensionMethods.PrimitiveDefinition(val2));
	}

	private static IEnumerable<FunctionSignature> GetAdditionTermporalSignatures()
	{
		yield return new FunctionSignature((IEdmTypeReference[])(object)new IEdmTemporalTypeReference[2]
		{
			EdmCoreModel.Instance.GetDateTimeOffset(false),
			EdmCoreModel.Instance.GetDuration(false)
		}, new FunctionSignature.CreateArgumentTypeWithFacets[2]
		{
			(int? p, int? s) => (IEdmTypeReference)(object)EdmCoreModel.Instance.GetTemporal((EdmPrimitiveTypeKind)4, p, false),
			(int? p, int? s) => (IEdmTypeReference)(object)EdmCoreModel.Instance.GetTemporal((EdmPrimitiveTypeKind)15, p, false)
		});
		yield return new FunctionSignature((IEdmTypeReference[])(object)new IEdmTemporalTypeReference[2]
		{
			EdmCoreModel.Instance.GetDateTimeOffset(true),
			EdmCoreModel.Instance.GetDuration(true)
		}, new FunctionSignature.CreateArgumentTypeWithFacets[2]
		{
			(int? p, int? s) => (IEdmTypeReference)(object)EdmCoreModel.Instance.GetTemporal((EdmPrimitiveTypeKind)4, p, true),
			(int? p, int? s) => (IEdmTypeReference)(object)EdmCoreModel.Instance.GetTemporal((EdmPrimitiveTypeKind)15, p, true)
		});
		yield return new FunctionSignature((IEdmTypeReference[])(object)new IEdmTemporalTypeReference[2]
		{
			EdmCoreModel.Instance.GetDuration(false),
			EdmCoreModel.Instance.GetDateTimeOffset(false)
		}, new FunctionSignature.CreateArgumentTypeWithFacets[2]
		{
			(int? p, int? s) => (IEdmTypeReference)(object)EdmCoreModel.Instance.GetTemporal((EdmPrimitiveTypeKind)15, p, false),
			(int? p, int? s) => (IEdmTypeReference)(object)EdmCoreModel.Instance.GetTemporal((EdmPrimitiveTypeKind)4, p, false)
		});
		yield return new FunctionSignature((IEdmTypeReference[])(object)new IEdmTemporalTypeReference[2]
		{
			EdmCoreModel.Instance.GetDuration(true),
			EdmCoreModel.Instance.GetDateTimeOffset(true)
		}, new FunctionSignature.CreateArgumentTypeWithFacets[2]
		{
			(int? p, int? s) => (IEdmTypeReference)(object)EdmCoreModel.Instance.GetTemporal((EdmPrimitiveTypeKind)15, p, true),
			(int? p, int? s) => (IEdmTypeReference)(object)EdmCoreModel.Instance.GetTemporal((EdmPrimitiveTypeKind)4, p, true)
		});
		yield return new FunctionSignature((IEdmTypeReference[])(object)new IEdmTemporalTypeReference[2]
		{
			EdmCoreModel.Instance.GetDuration(false),
			EdmCoreModel.Instance.GetDuration(false)
		}, new FunctionSignature.CreateArgumentTypeWithFacets[2]
		{
			(int? p, int? s) => (IEdmTypeReference)(object)EdmCoreModel.Instance.GetTemporal((EdmPrimitiveTypeKind)15, p, false),
			(int? p, int? s) => (IEdmTypeReference)(object)EdmCoreModel.Instance.GetTemporal((EdmPrimitiveTypeKind)15, p, false)
		});
		yield return new FunctionSignature((IEdmTypeReference[])(object)new IEdmTemporalTypeReference[2]
		{
			EdmCoreModel.Instance.GetDuration(true),
			EdmCoreModel.Instance.GetDuration(true)
		}, new FunctionSignature.CreateArgumentTypeWithFacets[2]
		{
			(int? p, int? s) => (IEdmTypeReference)(object)EdmCoreModel.Instance.GetTemporal((EdmPrimitiveTypeKind)15, p, true),
			(int? p, int? s) => (IEdmTypeReference)(object)EdmCoreModel.Instance.GetTemporal((EdmPrimitiveTypeKind)15, p, true)
		});
		yield return new FunctionSignature((IEdmTypeReference[])(object)new IEdmPrimitiveTypeReference[2]
		{
			EdmCoreModel.Instance.GetDate(false),
			(IEdmPrimitiveTypeReference)EdmCoreModel.Instance.GetDuration(false)
		}, new FunctionSignature.CreateArgumentTypeWithFacets[2]
		{
			null,
			(int? p, int? s) => (IEdmTypeReference)(object)EdmCoreModel.Instance.GetTemporal((EdmPrimitiveTypeKind)15, p, false)
		});
		yield return new FunctionSignature((IEdmTypeReference[])(object)new IEdmPrimitiveTypeReference[2]
		{
			EdmCoreModel.Instance.GetDate(true),
			(IEdmPrimitiveTypeReference)EdmCoreModel.Instance.GetDuration(true)
		}, new FunctionSignature.CreateArgumentTypeWithFacets[2]
		{
			null,
			(int? p, int? s) => (IEdmTypeReference)(object)EdmCoreModel.Instance.GetTemporal((EdmPrimitiveTypeKind)15, p, true)
		});
		yield return new FunctionSignature((IEdmTypeReference[])(object)new IEdmPrimitiveTypeReference[2]
		{
			(IEdmPrimitiveTypeReference)EdmCoreModel.Instance.GetDuration(false),
			EdmCoreModel.Instance.GetDate(false)
		}, new FunctionSignature.CreateArgumentTypeWithFacets[2]
		{
			(int? p, int? s) => (IEdmTypeReference)(object)EdmCoreModel.Instance.GetTemporal((EdmPrimitiveTypeKind)15, p, false),
			null
		});
		yield return new FunctionSignature((IEdmTypeReference[])(object)new IEdmPrimitiveTypeReference[2]
		{
			(IEdmPrimitiveTypeReference)EdmCoreModel.Instance.GetDuration(true),
			EdmCoreModel.Instance.GetDate(true)
		}, new FunctionSignature.CreateArgumentTypeWithFacets[2]
		{
			(int? p, int? s) => (IEdmTypeReference)(object)EdmCoreModel.Instance.GetTemporal((EdmPrimitiveTypeKind)15, p, true),
			null
		});
	}

	private static IEnumerable<FunctionSignature> GetSubtractionTermporalSignatures()
	{
		yield return new FunctionSignature((IEdmTypeReference[])(object)new IEdmTemporalTypeReference[2]
		{
			EdmCoreModel.Instance.GetDateTimeOffset(false),
			EdmCoreModel.Instance.GetDuration(false)
		}, new FunctionSignature.CreateArgumentTypeWithFacets[2]
		{
			(int? p, int? s) => (IEdmTypeReference)(object)EdmCoreModel.Instance.GetTemporal((EdmPrimitiveTypeKind)4, p, false),
			(int? p, int? s) => (IEdmTypeReference)(object)EdmCoreModel.Instance.GetTemporal((EdmPrimitiveTypeKind)15, p, false)
		});
		yield return new FunctionSignature((IEdmTypeReference[])(object)new IEdmTemporalTypeReference[2]
		{
			EdmCoreModel.Instance.GetDateTimeOffset(true),
			EdmCoreModel.Instance.GetDuration(true)
		}, new FunctionSignature.CreateArgumentTypeWithFacets[2]
		{
			(int? p, int? s) => (IEdmTypeReference)(object)EdmCoreModel.Instance.GetTemporal((EdmPrimitiveTypeKind)4, p, true),
			(int? p, int? s) => (IEdmTypeReference)(object)EdmCoreModel.Instance.GetTemporal((EdmPrimitiveTypeKind)15, p, true)
		});
		yield return new FunctionSignature((IEdmTypeReference[])(object)new IEdmTemporalTypeReference[2]
		{
			EdmCoreModel.Instance.GetDuration(false),
			EdmCoreModel.Instance.GetDuration(false)
		}, new FunctionSignature.CreateArgumentTypeWithFacets[2]
		{
			(int? p, int? s) => (IEdmTypeReference)(object)EdmCoreModel.Instance.GetTemporal((EdmPrimitiveTypeKind)15, p, false),
			(int? p, int? s) => (IEdmTypeReference)(object)EdmCoreModel.Instance.GetTemporal((EdmPrimitiveTypeKind)15, p, false)
		});
		yield return new FunctionSignature((IEdmTypeReference[])(object)new IEdmTemporalTypeReference[2]
		{
			EdmCoreModel.Instance.GetDuration(true),
			EdmCoreModel.Instance.GetDuration(true)
		}, new FunctionSignature.CreateArgumentTypeWithFacets[2]
		{
			(int? p, int? s) => (IEdmTypeReference)(object)EdmCoreModel.Instance.GetTemporal((EdmPrimitiveTypeKind)15, p, true),
			(int? p, int? s) => (IEdmTypeReference)(object)EdmCoreModel.Instance.GetTemporal((EdmPrimitiveTypeKind)15, p, true)
		});
		yield return new FunctionSignature((IEdmTypeReference[])(object)new IEdmTemporalTypeReference[2]
		{
			EdmCoreModel.Instance.GetDateTimeOffset(false),
			EdmCoreModel.Instance.GetDateTimeOffset(false)
		}, new FunctionSignature.CreateArgumentTypeWithFacets[2]
		{
			(int? p, int? s) => (IEdmTypeReference)(object)EdmCoreModel.Instance.GetTemporal((EdmPrimitiveTypeKind)4, p, false),
			(int? p, int? s) => (IEdmTypeReference)(object)EdmCoreModel.Instance.GetTemporal((EdmPrimitiveTypeKind)4, p, false)
		});
		yield return new FunctionSignature((IEdmTypeReference[])(object)new IEdmTemporalTypeReference[2]
		{
			EdmCoreModel.Instance.GetDateTimeOffset(true),
			EdmCoreModel.Instance.GetDateTimeOffset(true)
		}, new FunctionSignature.CreateArgumentTypeWithFacets[2]
		{
			(int? p, int? s) => (IEdmTypeReference)(object)EdmCoreModel.Instance.GetTemporal((EdmPrimitiveTypeKind)4, p, true),
			(int? p, int? s) => (IEdmTypeReference)(object)EdmCoreModel.Instance.GetTemporal((EdmPrimitiveTypeKind)4, p, true)
		});
		yield return new FunctionSignature((IEdmTypeReference[])(object)new IEdmPrimitiveTypeReference[2]
		{
			EdmCoreModel.Instance.GetDate(false),
			(IEdmPrimitiveTypeReference)EdmCoreModel.Instance.GetDuration(false)
		}, new FunctionSignature.CreateArgumentTypeWithFacets[2]
		{
			null,
			(int? p, int? s) => (IEdmTypeReference)(object)EdmCoreModel.Instance.GetTemporal((EdmPrimitiveTypeKind)15, p, false)
		});
		yield return new FunctionSignature((IEdmTypeReference[])(object)new IEdmPrimitiveTypeReference[2]
		{
			EdmCoreModel.Instance.GetDate(true),
			(IEdmPrimitiveTypeReference)EdmCoreModel.Instance.GetDuration(true)
		}, new FunctionSignature.CreateArgumentTypeWithFacets[2]
		{
			null,
			(int? p, int? s) => (IEdmTypeReference)(object)EdmCoreModel.Instance.GetTemporal((EdmPrimitiveTypeKind)15, p, true)
		});
		yield return new FunctionSignature((IEdmTypeReference[])(object)new IEdmPrimitiveTypeReference[2]
		{
			EdmCoreModel.Instance.GetDate(false),
			EdmCoreModel.Instance.GetDate(false)
		}, null);
		yield return new FunctionSignature((IEdmTypeReference[])(object)new IEdmPrimitiveTypeReference[2]
		{
			EdmCoreModel.Instance.GetDate(true),
			EdmCoreModel.Instance.GetDate(true)
		}, null);
	}

	private static FunctionSignature[] GetFunctionSignatures(BinaryOperatorKind operatorKind)
	{
		switch (operatorKind)
		{
		case BinaryOperatorKind.Or:
		case BinaryOperatorKind.And:
			return logicalSignatures;
		case BinaryOperatorKind.Equal:
		case BinaryOperatorKind.NotEqual:
		case BinaryOperatorKind.GreaterThan:
		case BinaryOperatorKind.GreaterThanOrEqual:
		case BinaryOperatorKind.LessThan:
		case BinaryOperatorKind.LessThanOrEqual:
			return relationalSignatures;
		case BinaryOperatorKind.Add:
			return AdditionSignatures;
		case BinaryOperatorKind.Subtract:
			return SubtractionSignatures;
		case BinaryOperatorKind.Multiply:
		case BinaryOperatorKind.Divide:
		case BinaryOperatorKind.Modulo:
			return arithmeticSignatures;
		default:
			throw new ODataException(Strings.General_InternalError(InternalErrorCodes.TypePromotionUtils_GetFunctionSignatures_Binary_UnreachableCodepath));
		}
	}

	private static FunctionSignature[] GetFunctionSignatures(UnaryOperatorKind operatorKind)
	{
		return operatorKind switch
		{
			UnaryOperatorKind.Negate => negationSignatures, 
			UnaryOperatorKind.Not => notSignatures, 
			_ => throw new ODataException(Strings.General_InternalError(InternalErrorCodes.TypePromotionUtils_GetFunctionSignatures_Unary_UnreachableCodepath)), 
		};
	}

	private static int FindBestSignature(FunctionSignature[] signatures, SingleValueNode[] argumentNodes, IEdmTypeReference[] argumentTypes, out FunctionSignature bestMatch)
	{
		bestMatch = null;
		List<FunctionSignature> list = signatures.Where((FunctionSignature signature) => IsApplicable(signature, argumentNodes, argumentTypes)).ToList();
		if (list.Count > 1)
		{
			list = FindBestApplicableSignatures(list, argumentTypes);
		}
		int count = list.Count;
		switch (count)
		{
		case 1:
		{
			bestMatch = list[0];
			for (int num = 0; num < argumentTypes.Length; num++)
			{
				argumentTypes[num] = bestMatch.ArgumentTypes[num];
			}
			return count;
		}
		case 2:
			if (argumentTypes.Length == 2 && EdmElementComparer.IsEquivalentTo(list[0].ArgumentTypes[0].Definition, list[1].ArgumentTypes[0].Definition) && EdmElementComparer.IsEquivalentTo(list[0].ArgumentTypes[1].Definition, list[1].ArgumentTypes[1].Definition))
			{
				bestMatch = (list[0].ArgumentTypes[0].IsNullable ? list[0] : list[1]);
				argumentTypes[0] = bestMatch.ArgumentTypes[0];
				argumentTypes[1] = bestMatch.ArgumentTypes[1];
				return 1;
			}
			break;
		}
		return count;
	}

	private static bool IsApplicable(FunctionSignature signature, SingleValueNode[] argumentNodes, IEdmTypeReference[] argumentTypes)
	{
		if (signature.ArgumentTypes.Length != argumentTypes.Length)
		{
			return false;
		}
		for (int i = 0; i < argumentTypes.Length; i++)
		{
			if (!CanPromoteNodeTo(argumentNodes[i], argumentTypes[i], signature.ArgumentTypes[i]))
			{
				return false;
			}
		}
		return true;
	}

	private static bool CanPromoteNodeTo(SingleValueNode sourceNodeOrNull, IEdmTypeReference sourceType, IEdmTypeReference targetType)
	{
		if (sourceType == null)
		{
			return targetType.IsNullable;
		}
		if (EdmElementComparer.IsEquivalentTo(sourceType, targetType))
		{
			return true;
		}
		if (CanConvertTo(sourceNodeOrNull, sourceType, targetType))
		{
			return true;
		}
		if (sourceType.IsNullable && targetType.IsODataValueType())
		{
			IEdmTypeReference sourceReference = sourceType.Definition.ToTypeReference(nullable: false);
			if (CanConvertTo(sourceNodeOrNull, sourceReference, targetType))
			{
				return true;
			}
		}
		return false;
	}

	private static List<FunctionSignature> FindBestApplicableSignatures(List<FunctionSignature> signatures, IEdmTypeReference[] argumentTypes)
	{
		List<FunctionSignature> list = new List<FunctionSignature>();
		foreach (FunctionSignature signature in signatures)
		{
			bool flag = true;
			foreach (FunctionSignature signature2 in signatures)
			{
				if (signature2 != signature && MatchesArgumentTypesBetterThan(argumentTypes, signature2.ArgumentTypes, signature.ArgumentTypes))
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				list.Add(signature);
			}
		}
		return list;
	}

	private static bool MatchesArgumentTypesBetterThan(IEdmTypeReference[] argumentTypes, IEdmTypeReference[] firstCandidate, IEdmTypeReference[] secondCandidate)
	{
		bool result = false;
		for (int i = 0; i < argumentTypes.Length; i++)
		{
			if (argumentTypes[i] != null)
			{
				int num = CompareConversions(argumentTypes[i], firstCandidate[i], secondCandidate[i]);
				if (num < 0)
				{
					return false;
				}
				if (num > 0)
				{
					result = true;
				}
			}
		}
		return result;
	}

	private static int CompareConversions(IEdmTypeReference source, IEdmTypeReference targetA, IEdmTypeReference targetB)
	{
		if (EdmElementComparer.IsEquivalentTo(targetA, targetB))
		{
			return 0;
		}
		if (EdmElementComparer.IsEquivalentTo(source, targetA))
		{
			return 1;
		}
		if (EdmElementComparer.IsEquivalentTo(source, targetB))
		{
			return -1;
		}
		bool flag = CanConvertTo(null, targetA, targetB);
		bool flag2 = CanConvertTo(null, targetB, targetA);
		if (flag && !flag2)
		{
			return 1;
		}
		if (flag2 && !flag)
		{
			return -1;
		}
		bool isNullable = source.IsNullable;
		bool isNullable2 = targetA.IsNullable;
		bool isNullable3 = targetB.IsNullable;
		if (isNullable == isNullable2 && isNullable != isNullable3)
		{
			return 1;
		}
		if (isNullable != isNullable2 && isNullable == isNullable3)
		{
			return -1;
		}
		if (IsSignedIntegralType(targetA) && IsUnsignedIntegralType(targetB))
		{
			return 1;
		}
		if (IsSignedIntegralType(targetB) && IsUnsignedIntegralType(targetA))
		{
			return -1;
		}
		if (IsDecimalType(targetA) && IsDoubleOrSingle(targetB))
		{
			return -1;
		}
		if (IsDecimalType(targetB) && IsDoubleOrSingle(targetA))
		{
			return 1;
		}
		if (IsDateTimeOffset(targetA) && IsDate(targetB))
		{
			return 1;
		}
		if (IsDateTimeOffset(targetB) && IsDate(targetA))
		{
			return -1;
		}
		return 0;
	}

	private static bool TryHandleEqualityOperatorForEntityOrComplexTypes(ref IEdmTypeReference left, ref IEdmTypeReference right)
	{
		if (left != null && EdmTypeSemantics.IsStructured(left))
		{
			if (right == null)
			{
				right = left;
				return true;
			}
			if (!EdmTypeSemantics.IsStructured(right))
			{
				return false;
			}
			if (EdmElementComparer.IsEquivalentTo(left.Definition, right.Definition))
			{
				if (left.IsNullable && !right.IsNullable)
				{
					right = left;
				}
				else
				{
					left = right;
				}
				return true;
			}
			if (CanConvertTo(null, left, right))
			{
				left = right;
				return true;
			}
			if (CanConvertTo(null, right, left))
			{
				right = left;
				return true;
			}
			return false;
		}
		if (right != null && EdmTypeSemantics.IsStructured(right))
		{
			if (left == null)
			{
				left = right;
				return true;
			}
			return false;
		}
		return false;
	}

	private static bool IsSignedIntegralType(IEdmTypeReference typeReference)
	{
		return GetNumericTypeKind(typeReference) == NumericTypeKind.SignedIntegral;
	}

	private static bool IsUnsignedIntegralType(IEdmTypeReference typeReference)
	{
		return GetNumericTypeKind(typeReference) == NumericTypeKind.UnsignedIntegral;
	}

	private static bool IsDate(IEdmTypeReference typeReference)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Invalid comparison between Unknown and I4
		IEdmPrimitiveTypeReference val = typeReference.AsPrimitiveOrNull();
		if (val != null)
		{
			return (int)ExtensionMethods.PrimitiveKind(val) == 32;
		}
		return false;
	}

	private static bool IsDateTimeOffset(IEdmTypeReference typeReference)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and I4
		IEdmPrimitiveTypeReference val = typeReference.AsPrimitiveOrNull();
		if (val != null)
		{
			return (int)ExtensionMethods.PrimitiveKind(val) == 4;
		}
		return false;
	}

	private static bool IsDecimalType(IEdmTypeReference typeReference)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and I4
		IEdmPrimitiveTypeReference val = typeReference.AsPrimitiveOrNull();
		if (val != null)
		{
			return (int)ExtensionMethods.PrimitiveKind(val) == 5;
		}
		return false;
	}

	private static bool IsDoubleOrSingle(IEdmTypeReference typeReference)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Invalid comparison between Unknown and I4
		IEdmPrimitiveTypeReference val = typeReference.AsPrimitiveOrNull();
		if (val != null)
		{
			EdmPrimitiveTypeKind val2 = ExtensionMethods.PrimitiveKind(val);
			if ((int)val2 != 6)
			{
				return (int)val2 == 12;
			}
			return true;
		}
		return false;
	}

	private static NumericTypeKind GetNumericTypeKind(IEdmTypeReference typeReference)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected I4, but got Unknown
		IEdmPrimitiveTypeReference val = typeReference.AsPrimitiveOrNull();
		if (val == null)
		{
			return NumericTypeKind.NotNumeric;
		}
		EdmPrimitiveTypeKind primitiveKind = ExtensionMethods.PrimitiveDefinition(val).PrimitiveKind;
		switch (primitiveKind - 3)
		{
		case 2:
		case 3:
		case 9:
			return NumericTypeKind.NotIntegral;
		case 5:
		case 6:
		case 7:
		case 8:
			return NumericTypeKind.SignedIntegral;
		case 0:
			return NumericTypeKind.UnsignedIntegral;
		default:
			return NumericTypeKind.NotNumeric;
		}
	}
}
