using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm;

public class EdmModel : EdmModelBase
{
	private readonly List<IEdmSchemaElement> elements = new List<IEdmSchemaElement>();

	private readonly Dictionary<IEdmVocabularyAnnotatable, List<IEdmVocabularyAnnotation>> vocabularyAnnotationsDictionary = new Dictionary<IEdmVocabularyAnnotatable, List<IEdmVocabularyAnnotation>>();

	private readonly Dictionary<IEdmStructuredType, List<IEdmStructuredType>> derivedTypeMappings = new Dictionary<IEdmStructuredType, List<IEdmStructuredType>>();

	private readonly HashSet<string> declaredNamespaces = new HashSet<string>();

	public override IEnumerable<IEdmSchemaElement> SchemaElements => elements;

	public override IEnumerable<string> DeclaredNamespaces => declaredNamespaces;

	public override IEnumerable<IEdmVocabularyAnnotation> VocabularyAnnotations => vocabularyAnnotationsDictionary.SelectMany((KeyValuePair<IEdmVocabularyAnnotatable, List<IEdmVocabularyAnnotation>> kvp) => kvp.Value);

	public EdmModel()
		: base(Enumerable.Empty<IEdmModel>(), new EdmDirectValueAnnotationsManager())
	{
	}

	public new void AddReferencedModel(IEdmModel model)
	{
		base.AddReferencedModel(model);
	}

	public void AddElement(IEdmSchemaElement element)
	{
		if (!declaredNamespaces.Contains(element.Namespace))
		{
			declaredNamespaces.Add(element.Namespace);
		}
		EdmUtil.CheckArgumentNull(element, "element");
		elements.Add(element);
		if (element is IEdmStructuredType { BaseType: not null } edmStructuredType)
		{
			if (!derivedTypeMappings.TryGetValue(edmStructuredType.BaseType, out var value))
			{
				value = new List<IEdmStructuredType>();
				derivedTypeMappings[edmStructuredType.BaseType] = value;
			}
			value.Add(edmStructuredType);
		}
		RegisterElement(element);
	}

	public void AddElements(IEnumerable<IEdmSchemaElement> newElements)
	{
		EdmUtil.CheckArgumentNull(newElements, "newElements");
		foreach (IEdmSchemaElement newElement in newElements)
		{
			AddElement(newElement);
		}
	}

	public void AddVocabularyAnnotation(IEdmVocabularyAnnotation annotation)
	{
		EdmUtil.CheckArgumentNull(annotation, "annotation");
		if (annotation.Target == null)
		{
			throw new InvalidOperationException(Strings.Constructable_VocabularyAnnotationMustHaveTarget);
		}
		if (!vocabularyAnnotationsDictionary.TryGetValue(annotation.Target, out var value))
		{
			value = new List<IEdmVocabularyAnnotation>();
			vocabularyAnnotationsDictionary.Add(annotation.Target, value);
		}
		value.Add(annotation);
	}

	public override IEnumerable<IEdmVocabularyAnnotation> FindDeclaredVocabularyAnnotations(IEdmVocabularyAnnotatable element)
	{
		if (!vocabularyAnnotationsDictionary.TryGetValue(element, out var value))
		{
			return Enumerable.Empty<IEdmVocabularyAnnotation>();
		}
		return value;
	}

	public override IEnumerable<IEdmStructuredType> FindDirectlyDerivedTypes(IEdmStructuredType baseType)
	{
		if (derivedTypeMappings.TryGetValue(baseType, out var value))
		{
			return value;
		}
		return Enumerable.Empty<IEdmStructuredType>();
	}

	public void SetVocabularyAnnotation(IEdmVocabularyAnnotation annotation)
	{
		EdmUtil.CheckArgumentNull(annotation, "annotation");
		if (annotation.Target == null)
		{
			throw new InvalidOperationException(Strings.Constructable_VocabularyAnnotationMustHaveTarget);
		}
		if (!vocabularyAnnotationsDictionary.TryGetValue(annotation.Target, out var value))
		{
			value = new List<IEdmVocabularyAnnotation>();
			vocabularyAnnotationsDictionary.Add(annotation.Target, value);
		}
		value.RemoveAll((IEdmVocabularyAnnotation p) => p.Term.FullName() == annotation.Term.FullName());
		value.Add(annotation);
	}
}
