using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.OData.Edm.Validation;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm.Csdl;

public static class SerializationExtensionMethods
{
	public static Version GetEdmxVersion(this IEdmModel model)
	{
		EdmUtil.CheckArgumentNull(model, "model");
		return model.GetAnnotationValue<Version>(model, "http://schemas.microsoft.com/ado/2011/04/edm/internal", "EdmxVersion");
	}

	public static void SetEdmxVersion(this IEdmModel model, Version version)
	{
		EdmUtil.CheckArgumentNull(model, "model");
		model.SetAnnotationValue(model, "http://schemas.microsoft.com/ado/2011/04/edm/internal", "EdmxVersion", version);
	}

	public static void SetNamespacePrefixMappings(this IEdmModel model, IEnumerable<KeyValuePair<string, string>> mappings)
	{
		EdmUtil.CheckArgumentNull(model, "model");
		model.SetAnnotationValue(model, "http://schemas.microsoft.com/ado/2011/04/edm/internal", "NamespacePrefix", mappings);
	}

	public static IEnumerable<KeyValuePair<string, string>> GetNamespacePrefixMappings(this IEdmModel model)
	{
		EdmUtil.CheckArgumentNull(model, "model");
		return model.GetAnnotationValue<IEnumerable<KeyValuePair<string, string>>>(model, "http://schemas.microsoft.com/ado/2011/04/edm/internal", "NamespacePrefix");
	}

	public static void SetSerializationLocation(this IEdmVocabularyAnnotation annotation, IEdmModel model, EdmVocabularyAnnotationSerializationLocation? location)
	{
		EdmUtil.CheckArgumentNull(annotation, "annotation");
		EdmUtil.CheckArgumentNull(model, "model");
		model.SetAnnotationValue(annotation, "http://schemas.microsoft.com/ado/2011/04/edm/internal", "AnnotationSerializationLocation", location);
	}

	public static EdmVocabularyAnnotationSerializationLocation? GetSerializationLocation(this IEdmVocabularyAnnotation annotation, IEdmModel model)
	{
		EdmUtil.CheckArgumentNull(annotation, "annotation");
		EdmUtil.CheckArgumentNull(model, "model");
		return model.GetAnnotationValue(annotation, "http://schemas.microsoft.com/ado/2011/04/edm/internal", "AnnotationSerializationLocation") as EdmVocabularyAnnotationSerializationLocation?;
	}

	public static void SetSchemaNamespace(this IEdmVocabularyAnnotation annotation, IEdmModel model, string schemaNamespace)
	{
		EdmUtil.CheckArgumentNull(annotation, "annotation");
		EdmUtil.CheckArgumentNull(model, "model");
		model.SetAnnotationValue(annotation, "http://schemas.microsoft.com/ado/2011/04/edm/internal", "SchemaNamespace", schemaNamespace);
	}

	public static string GetSchemaNamespace(this IEdmVocabularyAnnotation annotation, IEdmModel model)
	{
		EdmUtil.CheckArgumentNull(annotation, "annotation");
		EdmUtil.CheckArgumentNull(model, "model");
		return model.GetAnnotationValue<string>(annotation, "http://schemas.microsoft.com/ado/2011/04/edm/internal", "SchemaNamespace");
	}

	public static void SetIsValueExplicit(this IEdmEnumMember member, IEdmModel model, bool? isExplicit)
	{
		EdmUtil.CheckArgumentNull(member, "member");
		EdmUtil.CheckArgumentNull(model, "model");
		model.SetAnnotationValue(member, "http://schemas.microsoft.com/ado/2011/04/edm/internal", "IsEnumMemberValueExplicit", isExplicit);
	}

	public static bool? IsValueExplicit(this IEdmEnumMember member, IEdmModel model)
	{
		EdmUtil.CheckArgumentNull(member, "member");
		EdmUtil.CheckArgumentNull(model, "model");
		return model.GetAnnotationValue(member, "http://schemas.microsoft.com/ado/2011/04/edm/internal", "IsEnumMemberValueExplicit") as bool?;
	}

	public static void SetIsSerializedAsElement(this IEdmValue value, IEdmModel model, bool isSerializedAsElement)
	{
		EdmUtil.CheckArgumentNull(value, "value");
		EdmUtil.CheckArgumentNull(model, "model");
		if (isSerializedAsElement && !ValidationHelper.ValidateValueCanBeWrittenAsXmlElementAnnotation(value, null, null, out var error))
		{
			throw new InvalidOperationException(error.ToString());
		}
		model.SetAnnotationValue(value, "http://schemas.microsoft.com/ado/2011/04/edm/internal", "IsSerializedAsElement", isSerializedAsElement);
	}

	public static bool IsSerializedAsElement(this IEdmValue value, IEdmModel model)
	{
		EdmUtil.CheckArgumentNull(value, "value");
		EdmUtil.CheckArgumentNull(model, "model");
		return (model.GetAnnotationValue(value, "http://schemas.microsoft.com/ado/2011/04/edm/internal", "IsSerializedAsElement") as bool?) ?? false;
	}

	public static void SetNamespaceAlias(this IEdmModel model, string namespaceName, string alias)
	{
		VersioningDictionary<string, string> versioningDictionary = model.GetAnnotationValue<VersioningDictionary<string, string>>(model, "http://schemas.microsoft.com/ado/2011/04/edm/internal", "NamespaceAlias");
		if (versioningDictionary == null)
		{
			versioningDictionary = VersioningDictionary<string, string>.Create(string.CompareOrdinal);
		}
		if (EdmUtil.IsNullOrWhiteSpaceInternal(alias))
		{
			if (versioningDictionary.TryGetValue(namespaceName, out var _))
			{
				versioningDictionary = versioningDictionary.Remove(namespaceName);
			}
		}
		else
		{
			versioningDictionary = versioningDictionary.Set(namespaceName, alias);
		}
		model.SetAnnotationValue(model, "http://schemas.microsoft.com/ado/2011/04/edm/internal", "NamespaceAlias", versioningDictionary);
		VersioningList<string> versioningList = model.GetAnnotationValue<VersioningList<string>>(model, "http://schemas.microsoft.com/ado/2011/04/edm/internal", "UsedNamespaces");
		if (versioningList == null)
		{
			versioningList = VersioningList<string>.Create();
		}
		if (!string.IsNullOrEmpty(namespaceName) && !versioningList.Contains(namespaceName))
		{
			versioningList = versioningList.Add(namespaceName);
		}
		model.SetAnnotationValue(model, "http://schemas.microsoft.com/ado/2011/04/edm/internal", "UsedNamespaces", versioningList);
	}

	public static string GetNamespaceAlias(this IEdmModel model, string namespaceName)
	{
		VersioningDictionary<string, string> annotationValue = model.GetAnnotationValue<VersioningDictionary<string, string>>(model, "http://schemas.microsoft.com/ado/2011/04/edm/internal", "NamespaceAlias");
		return annotationValue.Get(namespaceName);
	}

	internal static VersioningDictionary<string, string> GetNamespaceAliases(this IEdmModel model)
	{
		EdmUtil.CheckArgumentNull(model, "model");
		return model.GetAnnotationValue<VersioningDictionary<string, string>>(model, "http://schemas.microsoft.com/ado/2011/04/edm/internal", "NamespaceAlias");
	}

	internal static VersioningList<string> GetUsedNamespacesHavingAlias(this IEdmModel model)
	{
		EdmUtil.CheckArgumentNull(model, "model");
		return model.GetAnnotationValue<VersioningList<string>>(model, "http://schemas.microsoft.com/ado/2011/04/edm/internal", "UsedNamespaces");
	}

	internal static bool IsInline(this IEdmVocabularyAnnotation annotation, IEdmModel model)
	{
		EdmVocabularyAnnotationSerializationLocation? serializationLocation = annotation.GetSerializationLocation(model);
		if (serializationLocation.GetValueOrDefault() != EdmVocabularyAnnotationSerializationLocation.Inline || !serializationLocation.HasValue)
		{
			return annotation.TargetString() == null;
		}
		return true;
	}

	internal static string TargetString(this IEdmVocabularyAnnotation annotation)
	{
		return EdmUtil.FullyQualifiedName(annotation.Target);
	}
}
