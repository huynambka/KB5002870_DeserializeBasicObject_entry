using System.Collections.Generic;
using System.Linq;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm.Csdl.Serialization;

internal class EdmModelSchemaSeparationSerializationVisitor : EdmModelVisitor
{
	private bool visitCompleted;

	private Dictionary<string, EdmSchema> modelSchemas = new Dictionary<string, EdmSchema>();

	private EdmSchema activeSchema;

	public EdmModelSchemaSeparationSerializationVisitor(IEdmModel visitedModel)
		: base(visitedModel)
	{
	}

	public IEnumerable<EdmSchema> GetSchemas()
	{
		if (!visitCompleted)
		{
			Visit();
		}
		return modelSchemas.Values;
	}

	protected void Visit()
	{
		VisitEdmModel();
		visitCompleted = true;
	}

	protected override void ProcessModel(IEdmModel model)
	{
		ProcessElement(model);
		VisitSchemaElements(model.SchemaElements);
		VisitVocabularyAnnotations(model.VocabularyAnnotations.Where((IEdmVocabularyAnnotation a) => !a.IsInline(Model)));
	}

	protected override void ProcessVocabularyAnnotatable(IEdmVocabularyAnnotatable element)
	{
		VisitAnnotations(Model.DirectValueAnnotations(element));
		VisitVocabularyAnnotations(from a in Model.FindDeclaredVocabularyAnnotations(element)
			where a.IsInline(Model)
			select a);
	}

	protected override void ProcessSchemaElement(IEdmSchemaElement element)
	{
		string text = element.Namespace;
		if (EdmUtil.IsNullOrWhiteSpaceInternal(text))
		{
			text = string.Empty;
		}
		if (!modelSchemas.TryGetValue(text, out var value))
		{
			value = new EdmSchema(text);
			modelSchemas.Add(text, value);
		}
		value.AddSchemaElement(element);
		activeSchema = value;
		base.ProcessSchemaElement(element);
	}

	protected override void ProcessVocabularyAnnotation(IEdmVocabularyAnnotation annotation)
	{
		if (!annotation.IsInline(Model))
		{
			string text = annotation.GetSchemaNamespace(Model) ?? modelSchemas.Select((KeyValuePair<string, EdmSchema> s) => s.Key).FirstOrDefault() ?? string.Empty;
			if (!modelSchemas.TryGetValue(text, out var value))
			{
				value = new EdmSchema(text);
				modelSchemas.Add(value.Namespace, value);
			}
			value.AddVocabularyAnnotation(annotation);
			activeSchema = value;
		}
		if (annotation.Term != null)
		{
			CheckSchemaElementReference(annotation.Term);
		}
		base.ProcessVocabularyAnnotation(annotation);
	}

	protected override void ProcessEntityContainer(IEdmEntityContainer element)
	{
		string text = element.Namespace;
		if (!modelSchemas.TryGetValue(text, out var value))
		{
			value = new EdmSchema(text);
			modelSchemas.Add(value.Namespace, value);
		}
		value.AddEntityContainer(element);
		activeSchema = value;
		base.ProcessEntityContainer(element);
	}

	protected override void ProcessComplexTypeReference(IEdmComplexTypeReference element)
	{
		CheckSchemaElementReference(element.ComplexDefinition());
	}

	protected override void ProcessEntityTypeReference(IEdmEntityTypeReference element)
	{
		CheckSchemaElementReference(element.EntityDefinition());
	}

	protected override void ProcessEntityReferenceTypeReference(IEdmEntityReferenceTypeReference element)
	{
		CheckSchemaElementReference(element.EntityType());
	}

	protected override void ProcessEnumTypeReference(IEdmEnumTypeReference element)
	{
		CheckSchemaElementReference(element.EnumDefinition());
	}

	protected override void ProcessTypeDefinitionReference(IEdmTypeDefinitionReference element)
	{
		CheckSchemaElementReference(element.TypeDefinition());
	}

	protected override void ProcessEntityType(IEdmEntityType element)
	{
		base.ProcessEntityType(element);
		if (element.BaseEntityType() != null)
		{
			CheckSchemaElementReference(element.BaseEntityType());
		}
	}

	protected override void ProcessComplexType(IEdmComplexType element)
	{
		base.ProcessComplexType(element);
		if (element.BaseComplexType() != null)
		{
			CheckSchemaElementReference(element.BaseComplexType());
		}
	}

	protected override void ProcessEnumType(IEdmEnumType element)
	{
		base.ProcessEnumType(element);
		CheckSchemaElementReference(element.UnderlyingType);
	}

	protected override void ProcessTypeDefinition(IEdmTypeDefinition element)
	{
		base.ProcessTypeDefinition(element);
		CheckSchemaElementReference(element.UnderlyingType);
	}

	private void CheckSchemaElementReference(IEdmSchemaElement element)
	{
		CheckSchemaElementReference(element.Namespace);
	}

	private void CheckSchemaElementReference(string namespaceName)
	{
		if (activeSchema != null)
		{
			activeSchema.AddNamespaceUsing(namespaceName);
		}
	}
}
