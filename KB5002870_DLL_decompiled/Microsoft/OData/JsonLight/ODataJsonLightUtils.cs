using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using Microsoft.OData.Edm;
using Microsoft.OData.Metadata;

namespace Microsoft.OData.JsonLight;

internal static class ODataJsonLightUtils
{
	private static readonly char[] CharactersToTrimFromParameters = new char[2] { '(', ')' };

	internal static bool IsMetadataReferenceProperty(string propertyName)
	{
		return propertyName.IndexOf('#') >= 0;
	}

	internal static string GetFullyQualifiedOperationName(Uri metadataDocumentUri, string metadataReferencePropertyName, out string parameterNames)
	{
		string text = GetUriFragmentFromMetadataReferencePropertyName(metadataDocumentUri, metadataReferencePropertyName);
		parameterNames = null;
		int num = text.IndexOf('(');
		if (num > -1)
		{
			string text2 = text.Substring(num + 1);
			text = text.Substring(0, num);
			parameterNames = text2.Trim(CharactersToTrimFromParameters);
		}
		return text;
	}

	internal static string GetUriFragmentFromMetadataReferencePropertyName(Uri metadataDocumentUri, string propertyName)
	{
		return GetAbsoluteUriFromMetadataReferencePropertyName(metadataDocumentUri, propertyName).GetComponents(UriComponents.Fragment, UriFormat.Unescaped);
	}

	internal static Uri GetAbsoluteUriFromMetadataReferencePropertyName(Uri metadataDocumentUri, string propertyName)
	{
		if (propertyName[0] == '#')
		{
			propertyName = UriUtils.EnsureEscapedFragment(propertyName);
			return new Uri(metadataDocumentUri, propertyName);
		}
		return new Uri(propertyName, UriKind.Absolute);
	}

	[SuppressMessage("DataWeb.Usage", "AC0003:MethodCallNotAllowed", Justification = "This method is used for matching the name of the operation to something written by the server. So using the name is safe without resolving the type from the client.")]
	internal static string GetMetadataReferenceName(IEdmModel model, IEdmOperation operation)
	{
		string result = ExtensionMethods.FullName((IEdmSchemaElement)(object)operation);
		if (model.FindDeclaredOperations(ExtensionMethods.FullName((IEdmSchemaElement)(object)operation)).Take(2).Count() > 1 && operation is IEdmFunction)
		{
			result = operation.FullNameWithNonBindingParameters();
		}
		return result;
	}

	internal static ODataOperation CreateODataOperation(Uri metadataDocumentUri, string metadataReferencePropertyName, IEdmOperation edmOperation, out bool isAction)
	{
		isAction = ExtensionMethods.IsAction(edmOperation);
		ODataOperation oDataOperation = (isAction ? ((ODataOperation)new ODataAction()) : ((ODataOperation)new ODataFunction()));
		int num = 0;
		if (isAction && (num = metadataReferencePropertyName.IndexOf('(')) > 0)
		{
			metadataReferencePropertyName = metadataReferencePropertyName.Substring(0, num);
		}
		oDataOperation.Metadata = GetAbsoluteUriFromMetadataReferencePropertyName(metadataDocumentUri, metadataReferencePropertyName);
		return oDataOperation;
	}
}
