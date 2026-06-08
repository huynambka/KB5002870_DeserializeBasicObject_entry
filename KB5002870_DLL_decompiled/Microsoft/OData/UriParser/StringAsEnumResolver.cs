using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

public sealed class StringAsEnumResolver : ODataUriResolver
{
	public override void PromoteBinaryOperandTypes(BinaryOperatorKind binaryOperatorKind, ref SingleValueNode leftNode, ref SingleValueNode rightNode, out IEdmTypeReference typeReference)
	{
		typeReference = null;
		if (leftNode.TypeReference != null && rightNode.TypeReference != null)
		{
			if (EdmTypeSemantics.IsEnum(leftNode.TypeReference) && EdmTypeSemantics.IsString(rightNode.TypeReference) && rightNode is ConstantNode)
			{
				string text = ((ConstantNode)rightNode).Value as string;
				IEdmTypeReference typeReference2 = leftNode.TypeReference;
				IEdmType definition = typeReference2.Definition;
				if (TryParseEnum((IEdmEnumType)(object)((definition is IEdmEnumType) ? definition : null), text, out var enumValue))
				{
					rightNode = new ConstantNode(enumValue, text, typeReference2);
					return;
				}
			}
			else if (EdmTypeSemantics.IsEnum(rightNode.TypeReference) && EdmTypeSemantics.IsString(leftNode.TypeReference) && leftNode is ConstantNode)
			{
				string text2 = ((ConstantNode)leftNode).Value as string;
				IEdmTypeReference typeReference3 = rightNode.TypeReference;
				IEdmType definition2 = typeReference3.Definition;
				if (TryParseEnum((IEdmEnumType)(object)((definition2 is IEdmEnumType) ? definition2 : null), text2, out var enumValue2))
				{
					leftNode = new ConstantNode(enumValue2, text2, typeReference3);
					return;
				}
			}
		}
		base.PromoteBinaryOperandTypes(binaryOperatorKind, ref leftNode, ref rightNode, out typeReference);
	}

	[SuppressMessage("DataWeb.Usage", "AC0003:MethodCallNotAllowed", Justification = "Parameter type is needed here to check whether can be convert from source")]
	public override IDictionary<IEdmOperationParameter, SingleValueNode> ResolveOperationParameters(IEdmOperation operation, IDictionary<string, SingleValueNode> input)
	{
		Dictionary<IEdmOperationParameter, SingleValueNode> dictionary = new Dictionary<IEdmOperationParameter, SingleValueNode>(EqualityComparer<IEdmOperationParameter>.Default);
		foreach (KeyValuePair<string, SingleValueNode> item in input)
		{
			IEdmOperationParameter val = null;
			val = ((!EnableCaseInsensitive) ? operation.FindParameter(item.Key) : ODataUriResolver.ResolveOpearationParameterNameCaseInsensitive(operation, item.Key));
			if (val == null)
			{
				throw new ODataException(Strings.ODataParameterWriterCore_ParameterNameNotFoundInOperation(item.Key, ((IEdmNamedElement)operation).Name));
			}
			SingleValueNode singleValueNode = item.Value;
			if (EdmTypeSemantics.IsEnum(val.Type) && singleValueNode is ConstantNode && singleValueNode.TypeReference != null && EdmTypeSemantics.IsString(singleValueNode.TypeReference))
			{
				string text = ((ConstantNode)item.Value).Value as string;
				IEdmTypeReference type = val.Type;
				IEdmType definition = type.Definition;
				if (TryParseEnum((IEdmEnumType)(object)((definition is IEdmEnumType) ? definition : null), text, out var enumValue))
				{
					singleValueNode = new ConstantNode(enumValue, text, type);
				}
			}
			dictionary.Add(val, singleValueNode);
		}
		return dictionary;
	}

	public override IEnumerable<KeyValuePair<string, object>> ResolveKeys(IEdmEntityType type, IList<string> positionalValues, Func<IEdmTypeReference, string, object> convertFunc)
	{
		return base.ResolveKeys(type, positionalValues, delegate(IEdmTypeReference typeRef, string valueText)
		{
			if (EdmTypeSemantics.IsEnum(typeRef) && valueText.StartsWith("'", StringComparison.Ordinal) && valueText.EndsWith("'", StringComparison.Ordinal))
			{
				valueText = ExtensionMethods.FullName(typeRef) + valueText;
			}
			return convertFunc(typeRef, valueText);
		});
	}

	public override IEnumerable<KeyValuePair<string, object>> ResolveKeys(IEdmEntityType type, IDictionary<string, string> namedValues, Func<IEdmTypeReference, string, object> convertFunc)
	{
		return base.ResolveKeys(type, namedValues, delegate(IEdmTypeReference typeRef, string valueText)
		{
			if (EdmTypeSemantics.IsEnum(typeRef) && valueText.StartsWith("'", StringComparison.Ordinal) && valueText.EndsWith("'", StringComparison.Ordinal))
			{
				valueText = ExtensionMethods.FullName(typeRef) + valueText;
			}
			return convertFunc(typeRef, valueText);
		});
	}

	private static bool TryParseEnum(IEdmEnumType enumType, string value, out ODataEnumValue enumValue)
	{
		long num = default(long);
		bool flag = EnumHelper.TryParseEnum(enumType, value, true, ref num);
		enumValue = null;
		if (flag)
		{
			enumValue = new ODataEnumValue(num.ToString(CultureInfo.InvariantCulture), ExtensionMethods.FullTypeName((IEdmType)(object)enumType));
		}
		return flag;
	}
}
