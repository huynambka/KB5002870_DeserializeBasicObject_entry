using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.OData.Edm.Csdl.CsdlSemantics;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm;

public static class EdmUtil
{
	private sealed class ValidatedNotNullAttribute : Attribute
	{
	}

	private const string StartCharacterExp = "[\\p{Ll}\\p{Lu}\\p{Lt}\\p{Lo}\\p{Lm}\\p{Nl}]";

	private const string OtherCharacterExp = "[\\p{Ll}\\p{Lu}\\p{Lt}\\p{Lo}\\p{Lm}\\p{Nl}\\p{Mn}\\p{Mc}\\p{Nd}\\p{Pc}\\p{Cf}]";

	private const string NameExp = "[\\p{Ll}\\p{Lu}\\p{Lt}\\p{Lo}\\p{Lm}\\p{Nl}][\\p{Ll}\\p{Lu}\\p{Lt}\\p{Lo}\\p{Lm}\\p{Nl}\\p{Mn}\\p{Mc}\\p{Nd}\\p{Pc}\\p{Cf}]{0,}";

	private static Regex UndottedNameValidator = PlatformHelper.CreateCompiled("^[\\p{Ll}\\p{Lu}\\p{Lt}\\p{Lo}\\p{Lm}\\p{Nl}][\\p{Ll}\\p{Lu}\\p{Lt}\\p{Lo}\\p{Lm}\\p{Nl}\\p{Mn}\\p{Mc}\\p{Nd}\\p{Pc}\\p{Cf}]{0,}$", RegexOptions.Singleline);

	public static string GetMimeType(this IEdmModel model, IEdmProperty annotatableProperty)
	{
		return model.GetStringAnnotationValue(annotatableProperty, "MimeType", () => Strings.EdmUtil_NullValueForMimeTypeAnnotation);
	}

	public static void SetMimeType(this IEdmModel model, IEdmProperty annotatableProperty, string mimeType)
	{
		CheckArgumentNull(model, "model");
		CheckArgumentNull(annotatableProperty, "annotatableProperty");
		model.SetAnnotation(annotatableProperty, "MimeType", mimeType);
	}

	public static string GetMimeType(this IEdmModel model, IEdmOperation annotatableOperation)
	{
		return model.GetStringAnnotationValue(annotatableOperation, "MimeType", () => Strings.EdmUtil_NullValueForMimeTypeAnnotation);
	}

	public static void SetMimeType(this IEdmModel model, IEdmOperation annotatableOperation, string mimeType)
	{
		CheckArgumentNull(model, "model");
		CheckArgumentNull(annotatableOperation, "annotatableOperation");
		model.SetAnnotation(annotatableOperation, "MimeType", mimeType);
	}

	internal static bool TryParseContainerQualifiedElementName(string containerQualifiedElementName, out string containerName, out string containerElementName)
	{
		containerName = null;
		containerElementName = null;
		int num = containerQualifiedElementName.LastIndexOf('.');
		if (num < 0)
		{
			return false;
		}
		containerName = containerQualifiedElementName.Substring(0, num);
		containerElementName = containerQualifiedElementName.Substring(num + 1);
		if (string.IsNullOrEmpty(containerName) || string.IsNullOrEmpty(containerElementName))
		{
			return false;
		}
		return true;
	}

	internal static bool IsNullOrWhiteSpaceInternal(string value)
	{
		return value?.ToCharArray().All(char.IsWhiteSpace) ?? true;
	}

	internal static string JoinInternal<T>(string separator, IEnumerable<T> values)
	{
		if (values == null)
		{
			throw new ArgumentNullException("values");
		}
		if (separator == null)
		{
			separator = string.Empty;
		}
		using IEnumerator<T> enumerator = values.GetEnumerator();
		if (!enumerator.MoveNext())
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		if (enumerator.Current != null)
		{
			string text = enumerator.Current.ToString();
			if (text != null)
			{
				stringBuilder.Append(text);
			}
		}
		while (enumerator.MoveNext())
		{
			stringBuilder.Append(separator);
			if (enumerator.Current != null)
			{
				string text2 = enumerator.Current.ToString();
				if (text2 != null)
				{
					stringBuilder.Append(text2);
				}
			}
		}
		return stringBuilder.ToString();
	}

	internal static bool IsQualifiedName(string name)
	{
		string[] array = name.Split('.');
		if (array.Count() < 2)
		{
			return false;
		}
		string[] array2 = array;
		foreach (string value in array2)
		{
			if (IsNullOrWhiteSpaceInternal(value))
			{
				return false;
			}
		}
		return true;
	}

	internal static bool IsValidUndottedName(string name)
	{
		if (!string.IsNullOrEmpty(name))
		{
			return UndottedNameValidator.IsMatch(name);
		}
		return false;
	}

	internal static bool IsValidDottedName(string name)
	{
		return name.Split('.').All(IsValidUndottedName);
	}

	internal static string ParameterizedName(IEdmOperation operation)
	{
		int num = 0;
		int num2 = operation.Parameters.Count();
		StringBuilder stringBuilder = new StringBuilder();
		if (operation is UnresolvedOperation unresolvedOperation)
		{
			stringBuilder.Append(unresolvedOperation.Namespace);
			stringBuilder.Append("/");
			stringBuilder.Append(unresolvedOperation.Name);
			return stringBuilder.ToString();
		}
		if (operation != null)
		{
			stringBuilder.Append(operation.Namespace);
			stringBuilder.Append(".");
		}
		stringBuilder.Append(operation.Name);
		stringBuilder.Append("(");
		foreach (IEdmOperationParameter parameter in operation.Parameters)
		{
			string text = "";
			text = (parameter.Type.IsCollection() ? ("Collection(" + parameter.Type.AsCollection().ElementType().FullName() + ")") : ((!parameter.Type.IsEntityReference()) ? parameter.Type.FullName() : ("Ref(" + parameter.Type.AsEntityReference().EntityType().FullName() + ")")));
			stringBuilder.Append(text);
			num++;
			if (num < num2)
			{
				stringBuilder.Append(", ");
			}
		}
		stringBuilder.Append(")");
		return stringBuilder.ToString();
	}

	internal static bool TryGetNamespaceNameFromQualifiedName(string qualifiedName, out string namespaceName, out string name)
	{
		int num = qualifiedName.LastIndexOf('/');
		if (num < 0)
		{
			int num2 = qualifiedName.LastIndexOf('.');
			if (num2 < 0)
			{
				namespaceName = string.Empty;
				name = qualifiedName;
				return false;
			}
			namespaceName = qualifiedName.Substring(0, num2);
			name = qualifiedName.Substring(num2 + 1);
			return true;
		}
		namespaceName = qualifiedName.Substring(0, num);
		name = qualifiedName.Substring(num + 1);
		return true;
	}

	internal static string FullyQualifiedName(IEdmVocabularyAnnotatable element)
	{
		if (element is IEdmSchemaElement edmSchemaElement)
		{
			if (edmSchemaElement is IEdmOperation operation)
			{
				return ParameterizedName(operation);
			}
			return edmSchemaElement.FullName();
		}
		if (element is IEdmEntityContainerElement edmEntityContainerElement)
		{
			return edmEntityContainerElement.Container.FullName() + "/" + edmEntityContainerElement.Name;
		}
		if (element is IEdmProperty edmProperty)
		{
			if (edmProperty.DeclaringType is IEdmSchemaType element2)
			{
				string text = FullyQualifiedName(element2);
				if (text != null)
				{
					return text + "/" + edmProperty.Name;
				}
			}
		}
		else if (element is IEdmOperationParameter edmOperationParameter)
		{
			string text2 = FullyQualifiedName(edmOperationParameter.DeclaringOperation);
			if (text2 != null)
			{
				return text2 + "/" + edmOperationParameter.Name;
			}
		}
		return null;
	}

	internal static T CheckArgumentNull<T>([ValidatedNotNull] T value, string parameterName) where T : class
	{
		if (value == null)
		{
			throw new ArgumentNullException(parameterName);
		}
		return value;
	}

	internal static bool EqualsOrdinal(this string string1, string string2)
	{
		return string.Equals(string1, string2, StringComparison.Ordinal);
	}

	internal static bool EqualsOrdinalIgnoreCase(this string string1, string string2)
	{
		return string.Equals(string1, string2, StringComparison.OrdinalIgnoreCase);
	}

	internal static void SetAnnotation(this IEdmModel model, IEdmElement annotatable, string localName, string value)
	{
		IEdmStringValue value2 = null;
		if (value != null)
		{
			IEdmStringTypeReference type = EdmCoreModel.Instance.GetString(isNullable: true);
			value2 = new EdmStringConstant(type, value);
		}
		model.SetAnnotationValue(annotatable, "http://docs.oasis-open.org/odata/ns/metadata", localName, value2);
	}

	internal static bool TryGetAnnotation(this IEdmModel model, IEdmElement annotatable, string localName, out string value)
	{
		object annotationValue = model.GetAnnotationValue(annotatable, "http://docs.oasis-open.org/odata/ns/metadata", localName);
		if (annotationValue == null)
		{
			value = null;
			return false;
		}
		if (!(annotationValue is IEdmStringValue edmStringValue))
		{
			throw new InvalidOperationException(Strings.EdmUtil_InvalidAnnotationValue(localName, annotationValue.GetType().FullName));
		}
		value = edmStringValue.Value;
		return true;
	}

	internal static TValue DictionaryGetOrUpdate<TKey, TValue>(IDictionary<TKey, TValue> dictionary, TKey key, Func<TKey, TValue> computeValue)
	{
		CheckArgumentNull(dictionary, "dictionary");
		CheckArgumentNull(computeValue, "computeValue");
		TValue value;
		lock (dictionary)
		{
			if (dictionary.TryGetValue(key, out value))
			{
				return value;
			}
		}
		TValue val = computeValue(key);
		lock (dictionary)
		{
			if (!dictionary.TryGetValue(key, out value))
			{
				value = val;
				dictionary.Add(key, val);
			}
		}
		return value;
	}

	private static string GetStringAnnotationValue<TEdmElement>(this IEdmModel model, TEdmElement annotatable, string localName, Func<string> getFoundAnnotationValueErrorString) where TEdmElement : class, IEdmElement
	{
		CheckArgumentNull(model, "model");
		CheckArgumentNull(annotatable, "annotatable");
		if (model.TryGetAnnotation(annotatable, localName, out var value))
		{
			if (value == null)
			{
				throw new InvalidOperationException(getFoundAnnotationValueErrorString());
			}
			return value;
		}
		return null;
	}
}
