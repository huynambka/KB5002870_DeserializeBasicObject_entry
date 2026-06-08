using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

internal sealed class EnumBinder
{
	internal static bool TryBindDottedIdentifierAsEnum(DottedIdentifierToken dottedIdentifierToken, SingleValueNode parent, BindingState state, out QueryNode boundEnum)
	{
		return TryBindIdentifier(dottedIdentifierToken.Identifier, null, state.Model, out boundEnum);
	}

	[SuppressMessage("DataWeb.Usage", "AC0003:MethodCallNotAllowed", Justification = "Uri Parser does not need to go through the ODL behavior knob.")]
	internal static bool TryBindIdentifier(string identifier, IEdmEnumTypeReference typeReference, IEdmModel modelWhenNoTypeReference, out QueryNode boundEnum)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		boundEnum = null;
		string text = identifier;
		int num = text.IndexOf('\'');
		if (num < 0)
		{
			return false;
		}
		string text2 = text.Substring(0, num);
		if (typeReference != null && !string.Equals(text2, ExtensionMethods.FullName((IEdmTypeReference)(object)typeReference)))
		{
			return false;
		}
		IEdmEnumType val = (IEdmEnumType)((typeReference == null) ? ((object)UriEdmHelpers.FindEnumTypeFromModel(modelWhenNoTypeReference, text2)) : ((object)(IEdmEnumType)((IEdmTypeReference)typeReference).Definition));
		if (val == null)
		{
			return false;
		}
		UriParserHelper.TryRemovePrefix(text2, ref text);
		UriParserHelper.TryRemoveQuotes(ref text);
		string value = text;
		if (!TryParseEnum(val, value, out var enumValue))
		{
			return false;
		}
		IEdmEnumTypeReference typeReference2 = (IEdmEnumTypeReference)(((object)typeReference) ?? ((object)new EdmEnumTypeReference(val, false)));
		boundEnum = new ConstantNode(enumValue, identifier, (IEdmTypeReference)(object)typeReference2);
		return true;
	}

	internal static bool TryParseEnum(IEdmEnumType enumType, string value, out ODataEnumValue enumValue)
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
