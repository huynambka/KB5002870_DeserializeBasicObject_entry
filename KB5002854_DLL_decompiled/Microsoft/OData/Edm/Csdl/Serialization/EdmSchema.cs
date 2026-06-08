using System.Collections.Generic;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm.Csdl.Serialization;

internal class EdmSchema
{
	private readonly string schemaNamespace;

	private readonly List<IEdmSchemaElement> schemaElements;

	private readonly List<IEdmEntityContainer> entityContainers;

	private readonly Dictionary<string, List<IEdmVocabularyAnnotation>> annotations;

	private readonly List<string> usedNamespaces;

	public string Namespace => schemaNamespace;

	public List<IEdmSchemaElement> SchemaElements => schemaElements;

	public List<IEdmEntityContainer> EntityContainers => entityContainers;

	public IEnumerable<KeyValuePair<string, List<IEdmVocabularyAnnotation>>> OutOfLineAnnotations => annotations;

	public EdmSchema(string namespaceString)
	{
		schemaNamespace = namespaceString;
		schemaElements = new List<IEdmSchemaElement>();
		entityContainers = new List<IEdmEntityContainer>();
		annotations = new Dictionary<string, List<IEdmVocabularyAnnotation>>();
		usedNamespaces = new List<string>();
	}

	public void AddSchemaElement(IEdmSchemaElement element)
	{
		schemaElements.Add(element);
	}

	public void AddEntityContainer(IEdmEntityContainer container)
	{
		entityContainers.Add(container);
	}

	public void AddNamespaceUsing(string usedNamespace)
	{
		if (usedNamespace != "Edm" && !usedNamespaces.Contains(usedNamespace))
		{
			usedNamespaces.Add(usedNamespace);
		}
	}

	public void AddVocabularyAnnotation(IEdmVocabularyAnnotation annotation)
	{
		if (!annotations.TryGetValue(annotation.TargetString(), out var value))
		{
			value = new List<IEdmVocabularyAnnotation>();
			annotations[annotation.TargetString()] = value;
		}
		value.Add(annotation);
	}
}
