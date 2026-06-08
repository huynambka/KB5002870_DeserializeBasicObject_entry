using System.Collections.Generic;
using System.Linq;
using Microsoft.OData.Edm;
using Microsoft.OData.Edm.Validation;
using Microsoft.OData.Metadata;

namespace Microsoft.OData.UriParser;

internal static class PathParserModelUtils
{
	internal static IEdmEntitySetBase GetTargetEntitySet(this IEdmOperationImport operationImport, IEdmEntitySetBase sourceEntitySet, IEdmModel model)
	{
		IEdmEntitySetBase result = default(IEdmEntitySetBase);
		if (ExtensionMethods.TryGetStaticEntitySet(operationImport, model, ref result))
		{
			return result;
		}
		if (sourceEntitySet == null)
		{
			return null;
		}
		if (operationImport.Operation.IsBound && operationImport.Operation.Parameters.Any())
		{
			IEdmOperationParameter val = default(IEdmOperationParameter);
			Dictionary<IEdmNavigationProperty, IEdmPathExpression> dictionary = default(Dictionary<IEdmNavigationProperty, IEdmPathExpression>);
			IEnumerable<EdmError> source = default(IEnumerable<EdmError>);
			if (ExtensionMethods.TryGetRelativeEntitySetPath(operationImport, model, ref val, ref dictionary, ref source))
			{
				IEdmEntitySetBase val2 = sourceEntitySet;
				{
					foreach (KeyValuePair<IEdmNavigationProperty, IEdmPathExpression> item in dictionary)
					{
						IEdmNavigationSource obj = ((IEdmNavigationSource)val2).FindNavigationTarget(item.Key, item.Value);
						val2 = (IEdmEntitySetBase)(object)((obj is IEdmEntitySetBase) ? obj : null);
						if (val2 is IEdmUnknownEntitySet)
						{
							return val2;
						}
					}
					return val2;
				}
			}
			if (source.Any((EdmError e) => (int)e.ErrorCode == 271))
			{
				throw ExceptionUtil.CreateSyntaxError();
			}
		}
		return null;
	}

	internal static IEdmEntitySetBase GetTargetEntitySet(this IEdmOperation operation, IEdmNavigationSource source, IEdmModel model)
	{
		if (source == null)
		{
			return null;
		}
		if (operation.IsBound && operation.Parameters.Any())
		{
			IEdmOperationParameter val = default(IEdmOperationParameter);
			Dictionary<IEdmNavigationProperty, IEdmPathExpression> dictionary = default(Dictionary<IEdmNavigationProperty, IEdmPathExpression>);
			IEdmEntityType val2 = default(IEdmEntityType);
			IEnumerable<EdmError> source2 = default(IEnumerable<EdmError>);
			if (ExtensionMethods.TryGetRelativeEntitySetPath(operation, model, ref val, ref dictionary, ref val2, ref source2))
			{
				IEdmNavigationSource val3 = source;
				foreach (KeyValuePair<IEdmNavigationProperty, IEdmPathExpression> item in dictionary)
				{
					val3 = val3.FindNavigationTarget(item.Key, item.Value);
				}
				return (IEdmEntitySetBase)(object)((val3 is IEdmEntitySetBase) ? val3 : null);
			}
			if (source2.Any((EdmError e) => (int)e.ErrorCode == 271))
			{
				throw ExceptionUtil.CreateSyntaxError();
			}
		}
		return null;
	}

	internal static RequestTargetKind GetTargetKindFromType(this IEdmType type)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected I4, but got Unknown
		EdmTypeKind typeKind = type.TypeKind;
		switch (typeKind - 2)
		{
		case 0:
		case 1:
			return RequestTargetKind.Resource;
		case 2:
			if (type.IsStructuredCollectionType())
			{
				return RequestTargetKind.Resource;
			}
			return RequestTargetKind.Collection;
		case 4:
			return RequestTargetKind.Enum;
		case 5:
			return RequestTargetKind.Primitive;
		default:
			return RequestTargetKind.Primitive;
		}
	}
}
