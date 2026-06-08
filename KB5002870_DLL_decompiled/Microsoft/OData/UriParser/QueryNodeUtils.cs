using System;
using System.Collections.Generic;
using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

internal static class QueryNodeUtils
{
	private static Dictionary<Tuple<BinaryOperatorKind, EdmPrimitiveTypeKind, EdmPrimitiveTypeKind>, EdmPrimitiveTypeKind> additionalMap = new Dictionary<Tuple<BinaryOperatorKind, EdmPrimitiveTypeKind, EdmPrimitiveTypeKind>, EdmPrimitiveTypeKind>(EqualityComparer<Tuple<BinaryOperatorKind, EdmPrimitiveTypeKind, EdmPrimitiveTypeKind>>.Default)
	{
		{
			new Tuple<BinaryOperatorKind, EdmPrimitiveTypeKind, EdmPrimitiveTypeKind>(BinaryOperatorKind.Add, (EdmPrimitiveTypeKind)4, (EdmPrimitiveTypeKind)15),
			(EdmPrimitiveTypeKind)4
		},
		{
			new Tuple<BinaryOperatorKind, EdmPrimitiveTypeKind, EdmPrimitiveTypeKind>(BinaryOperatorKind.Add, (EdmPrimitiveTypeKind)15, (EdmPrimitiveTypeKind)4),
			(EdmPrimitiveTypeKind)4
		},
		{
			new Tuple<BinaryOperatorKind, EdmPrimitiveTypeKind, EdmPrimitiveTypeKind>(BinaryOperatorKind.Add, (EdmPrimitiveTypeKind)32, (EdmPrimitiveTypeKind)15),
			(EdmPrimitiveTypeKind)32
		},
		{
			new Tuple<BinaryOperatorKind, EdmPrimitiveTypeKind, EdmPrimitiveTypeKind>(BinaryOperatorKind.Add, (EdmPrimitiveTypeKind)15, (EdmPrimitiveTypeKind)32),
			(EdmPrimitiveTypeKind)32
		},
		{
			new Tuple<BinaryOperatorKind, EdmPrimitiveTypeKind, EdmPrimitiveTypeKind>(BinaryOperatorKind.Add, (EdmPrimitiveTypeKind)15, (EdmPrimitiveTypeKind)15),
			(EdmPrimitiveTypeKind)15
		},
		{
			new Tuple<BinaryOperatorKind, EdmPrimitiveTypeKind, EdmPrimitiveTypeKind>(BinaryOperatorKind.Subtract, (EdmPrimitiveTypeKind)4, (EdmPrimitiveTypeKind)15),
			(EdmPrimitiveTypeKind)4
		},
		{
			new Tuple<BinaryOperatorKind, EdmPrimitiveTypeKind, EdmPrimitiveTypeKind>(BinaryOperatorKind.Subtract, (EdmPrimitiveTypeKind)4, (EdmPrimitiveTypeKind)4),
			(EdmPrimitiveTypeKind)15
		},
		{
			new Tuple<BinaryOperatorKind, EdmPrimitiveTypeKind, EdmPrimitiveTypeKind>(BinaryOperatorKind.Subtract, (EdmPrimitiveTypeKind)32, (EdmPrimitiveTypeKind)15),
			(EdmPrimitiveTypeKind)32
		},
		{
			new Tuple<BinaryOperatorKind, EdmPrimitiveTypeKind, EdmPrimitiveTypeKind>(BinaryOperatorKind.Subtract, (EdmPrimitiveTypeKind)32, (EdmPrimitiveTypeKind)32),
			(EdmPrimitiveTypeKind)15
		},
		{
			new Tuple<BinaryOperatorKind, EdmPrimitiveTypeKind, EdmPrimitiveTypeKind>(BinaryOperatorKind.Subtract, (EdmPrimitiveTypeKind)15, (EdmPrimitiveTypeKind)15),
			(EdmPrimitiveTypeKind)15
		}
	};

	internal static IEdmPrimitiveTypeReference GetBinaryOperatorResultType(IEdmPrimitiveTypeReference left, IEdmPrimitiveTypeReference right, BinaryOperatorKind operatorKind)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		if (additionalMap.TryGetValue(new Tuple<BinaryOperatorKind, EdmPrimitiveTypeKind, EdmPrimitiveTypeKind>(operatorKind, ExtensionMethods.PrimitiveKind(left), ExtensionMethods.PrimitiveKind(right)), out var value))
		{
			return EdmCoreModel.Instance.GetPrimitive(value, ((IEdmTypeReference)left).IsNullable);
		}
		switch (operatorKind)
		{
		case BinaryOperatorKind.Or:
		case BinaryOperatorKind.And:
		case BinaryOperatorKind.Equal:
		case BinaryOperatorKind.NotEqual:
		case BinaryOperatorKind.GreaterThan:
		case BinaryOperatorKind.GreaterThanOrEqual:
		case BinaryOperatorKind.LessThan:
		case BinaryOperatorKind.LessThanOrEqual:
		case BinaryOperatorKind.Has:
			return EdmCoreModel.Instance.GetBoolean(((IEdmTypeReference)left).IsNullable);
		case BinaryOperatorKind.Add:
		case BinaryOperatorKind.Subtract:
		case BinaryOperatorKind.Multiply:
		case BinaryOperatorKind.Divide:
		case BinaryOperatorKind.Modulo:
			return left;
		default:
			throw new ODataException(Strings.General_InternalError(InternalErrorCodes.QueryNodeUtils_BinaryOperatorResultType_UnreachableCodepath));
		}
	}
}
