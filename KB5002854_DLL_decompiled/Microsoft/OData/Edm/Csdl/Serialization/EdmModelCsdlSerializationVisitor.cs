using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm.Csdl.Serialization;

internal sealed class EdmModelCsdlSerializationVisitor : EdmModelVisitor
{
	private readonly Version edmVersion;

	private readonly EdmModelCsdlSchemaWriter schemaWriter;

	private readonly List<IEdmNavigationProperty> navigationProperties = new List<IEdmNavigationProperty>();

	private readonly VersioningDictionary<string, string> namespaceAliasMappings;

	internal EdmModelCsdlSerializationVisitor(IEdmModel model, XmlWriter xmlWriter, Version edmVersion)
		: base(model)
	{
		this.edmVersion = edmVersion;
		namespaceAliasMappings = model.GetNamespaceAliases();
		schemaWriter = new EdmModelCsdlSchemaWriter(model, namespaceAliasMappings, xmlWriter, this.edmVersion);
	}

	public override void VisitEntityContainerElements(IEnumerable<IEdmEntityContainerElement> elements)
	{
		HashSet<string> hashSet = new HashSet<string>();
		HashSet<string> hashSet2 = new HashSet<string>();
		foreach (IEdmEntityContainerElement element in elements)
		{
			switch (element.ContainerElementKind)
			{
			case EdmContainerElementKind.EntitySet:
				ProcessEntitySet((IEdmEntitySet)element);
				break;
			case EdmContainerElementKind.Singleton:
				ProcessSingleton((IEdmSingleton)element);
				break;
			case EdmContainerElementKind.ActionImport:
			{
				IEdmActionImport edmActionImport = (IEdmActionImport)element;
				string item2 = edmActionImport.Name + "_" + edmActionImport.Action.FullName() + GetEntitySetString(edmActionImport);
				if (!hashSet2.Contains(item2))
				{
					hashSet2.Add(item2);
					ProcessActionImport(edmActionImport);
				}
				break;
			}
			case EdmContainerElementKind.FunctionImport:
			{
				IEdmFunctionImport edmFunctionImport = (IEdmFunctionImport)element;
				string item = edmFunctionImport.Name + "_" + edmFunctionImport.Function.FullName() + GetEntitySetString(edmFunctionImport);
				if (!hashSet.Contains(item))
				{
					hashSet.Add(item);
					ProcessFunctionImport(edmFunctionImport);
				}
				break;
			}
			case EdmContainerElementKind.None:
				ProcessEntityContainerElement(element);
				break;
			default:
				throw new InvalidOperationException(Strings.UnknownEnumVal_ContainerElementKind(element.ContainerElementKind.ToString()));
			}
		}
	}

	internal void VisitEdmSchema(EdmSchema element, IEnumerable<KeyValuePair<string, string>> mappings)
	{
		string value = null;
		if (namespaceAliasMappings != null)
		{
			namespaceAliasMappings.TryGetValue(element.Namespace, out value);
		}
		schemaWriter.WriteSchemaElementHeader(element, value, mappings);
		VisitSchemaElements(element.SchemaElements);
		EdmModelVisitor.VisitCollection(element.EntityContainers, ProcessEntityContainer);
		foreach (KeyValuePair<string, List<IEdmVocabularyAnnotation>> outOfLineAnnotation in element.OutOfLineAnnotations)
		{
			schemaWriter.WriteAnnotationsElementHeader(outOfLineAnnotation.Key);
			VisitVocabularyAnnotations(outOfLineAnnotation.Value);
			schemaWriter.WriteEndElement();
		}
		schemaWriter.WriteEndElement();
	}

	protected override void ProcessEntityContainer(IEdmEntityContainer element)
	{
		BeginElement(element, schemaWriter.WriteEntityContainerElementHeader);
		base.ProcessEntityContainer(element);
		EndElement(element);
	}

	protected override void ProcessEntitySet(IEdmEntitySet element)
	{
		BeginElement(element, schemaWriter.WriteEntitySetElementHeader);
		base.ProcessEntitySet(element);
		foreach (IEdmNavigationPropertyBinding navigationPropertyBinding in element.NavigationPropertyBindings)
		{
			schemaWriter.WriteNavigationPropertyBinding(element, navigationPropertyBinding);
		}
		EndElement(element);
	}

	protected override void ProcessSingleton(IEdmSingleton element)
	{
		BeginElement(element, schemaWriter.WriteSingletonElementHeader);
		base.ProcessSingleton(element);
		foreach (IEdmNavigationPropertyBinding navigationPropertyBinding in element.NavigationPropertyBindings)
		{
			schemaWriter.WriteNavigationPropertyBinding(element, navigationPropertyBinding);
		}
		EndElement(element);
	}

	protected override void ProcessEntityType(IEdmEntityType element)
	{
		BeginElement(element, schemaWriter.WriteEntityTypeElementHeader);
		if (element.DeclaredKey != null && element.DeclaredKey.Any())
		{
			VisitEntityTypeDeclaredKey(element.DeclaredKey);
		}
		VisitProperties(element.DeclaredStructuralProperties().Cast<IEdmProperty>());
		VisitProperties(element.DeclaredNavigationProperties().Cast<IEdmProperty>());
		EndElement(element);
	}

	protected override void ProcessStructuralProperty(IEdmStructuralProperty element)
	{
		bool inlineType = IsInlineType(element.Type);
		BeginElement(element, delegate(IEdmStructuralProperty t)
		{
			schemaWriter.WriteStructuralPropertyElementHeader(t, inlineType);
		}, delegate(IEdmStructuralProperty e)
		{
			ProcessFacets(e.Type, inlineType);
		});
		if (!inlineType)
		{
			VisitTypeReference(element.Type);
		}
		EndElement(element);
	}

	protected override void ProcessTypeDefinitionReference(IEdmTypeDefinitionReference element)
	{
		schemaWriter.WriteTypeDefinitionAttributes(element);
	}

	protected override void ProcessBinaryTypeReference(IEdmBinaryTypeReference element)
	{
		schemaWriter.WriteBinaryTypeAttributes(element);
	}

	protected override void ProcessDecimalTypeReference(IEdmDecimalTypeReference element)
	{
		schemaWriter.WriteDecimalTypeAttributes(element);
	}

	protected override void ProcessSpatialTypeReference(IEdmSpatialTypeReference element)
	{
		schemaWriter.WriteSpatialTypeAttributes(element);
	}

	protected override void ProcessStringTypeReference(IEdmStringTypeReference element)
	{
		schemaWriter.WriteStringTypeAttributes(element);
	}

	protected override void ProcessTemporalTypeReference(IEdmTemporalTypeReference element)
	{
		schemaWriter.WriteTemporalTypeAttributes(element);
	}

	protected override void ProcessNavigationProperty(IEdmNavigationProperty element)
	{
		BeginElement(element, schemaWriter.WriteNavigationPropertyElementHeader);
		if (element.OnDelete != EdmOnDeleteAction.None)
		{
			schemaWriter.WriteOperationActionElement("OnDelete", element.OnDelete);
		}
		ProcessReferentialConstraint(element.ReferentialConstraint);
		EndElement(element);
		navigationProperties.Add(element);
	}

	protected override void ProcessComplexType(IEdmComplexType element)
	{
		BeginElement(element, schemaWriter.WriteComplexTypeElementHeader);
		base.ProcessComplexType(element);
		EndElement(element);
	}

	protected override void ProcessEnumType(IEdmEnumType element)
	{
		BeginElement(element, schemaWriter.WriteEnumTypeElementHeader);
		base.ProcessEnumType(element);
		EndElement(element);
	}

	protected override void ProcessEnumMember(IEdmEnumMember element)
	{
		BeginElement(element, schemaWriter.WriteEnumMemberElementHeader);
		EndElement(element);
	}

	protected override void ProcessTypeDefinition(IEdmTypeDefinition element)
	{
		BeginElement(element, schemaWriter.WriteTypeDefinitionElementHeader);
		base.ProcessTypeDefinition(element);
		EndElement(element);
	}

	protected override void ProcessTerm(IEdmTerm term)
	{
		bool inlineType = term.Type != null && IsInlineType(term.Type);
		BeginElement(term, delegate(IEdmTerm t)
		{
			schemaWriter.WriteTermElementHeader(t, inlineType);
		}, delegate(IEdmTerm e)
		{
			ProcessFacets(e.Type, inlineType);
		});
		if (!inlineType && term.Type != null)
		{
			VisitTypeReference(term.Type);
		}
		EndElement(term);
	}

	protected override void ProcessAction(IEdmAction action)
	{
		ProcessOperation(action, schemaWriter.WriteActionElementHeader);
	}

	protected override void ProcessFunction(IEdmFunction function)
	{
		ProcessOperation(function, schemaWriter.WriteFunctionElementHeader);
	}

	protected override void ProcessOperationParameter(IEdmOperationParameter element)
	{
		bool inlineType = IsInlineType(element.Type);
		BeginElement(element, delegate(IEdmOperationParameter t)
		{
			schemaWriter.WriteOperationParameterElementHeader(t, inlineType);
		}, delegate(IEdmOperationParameter e)
		{
			ProcessFacets(e.Type, inlineType);
		});
		if (!inlineType)
		{
			VisitTypeReference(element.Type);
		}
		EndElement(element);
	}

	protected override void ProcessCollectionType(IEdmCollectionType element)
	{
		bool inlineType = IsInlineType(element.ElementType);
		BeginElement(element, delegate(IEdmCollectionType t)
		{
			schemaWriter.WriteCollectionTypeElementHeader(t, inlineType);
		}, delegate(IEdmCollectionType e)
		{
			ProcessFacets(e.ElementType, inlineType);
		});
		if (!inlineType)
		{
			VisitTypeReference(element.ElementType);
		}
		EndElement(element);
	}

	protected override void ProcessActionImport(IEdmActionImport actionImport)
	{
		BeginElement(actionImport, schemaWriter.WriteActionImportElementHeader);
		EndElement(actionImport);
	}

	protected override void ProcessFunctionImport(IEdmFunctionImport functionImport)
	{
		BeginElement(functionImport, schemaWriter.WriteFunctionImportElementHeader);
		EndElement(functionImport);
	}

	protected override void ProcessAnnotation(IEdmVocabularyAnnotation annotation)
	{
		bool isInline = IsInlineExpression(annotation.Value);
		BeginElement(annotation, delegate(IEdmVocabularyAnnotation t)
		{
			schemaWriter.WriteVocabularyAnnotationElementHeader(t, isInline);
		});
		if (!isInline)
		{
			base.ProcessAnnotation(annotation);
		}
		EndElement(annotation);
	}

	protected override void ProcessStringConstantExpression(IEdmStringConstantExpression expression)
	{
		schemaWriter.WriteStringConstantExpressionElement(expression);
	}

	protected override void ProcessBinaryConstantExpression(IEdmBinaryConstantExpression expression)
	{
		schemaWriter.WriteBinaryConstantExpressionElement(expression);
	}

	protected override void ProcessRecordExpression(IEdmRecordExpression expression)
	{
		BeginElement(expression, schemaWriter.WriteRecordExpressionElementHeader);
		VisitPropertyConstructors(expression.Properties);
		EndElement(expression);
	}

	protected override void ProcessLabeledExpression(IEdmLabeledExpression element)
	{
		if (element.Name == null)
		{
			base.ProcessLabeledExpression(element);
			return;
		}
		BeginElement(element, schemaWriter.WriteLabeledElementHeader);
		base.ProcessLabeledExpression(element);
		EndElement(element);
	}

	protected override void ProcessPropertyConstructor(IEdmPropertyConstructor constructor)
	{
		bool isInline = IsInlineExpression(constructor.Value);
		BeginElement(constructor, delegate(IEdmPropertyConstructor t)
		{
			schemaWriter.WritePropertyConstructorElementHeader(t, isInline);
		});
		if (!isInline)
		{
			base.ProcessPropertyConstructor(constructor);
		}
		EndElement(constructor);
	}

	protected override void ProcessPathExpression(IEdmPathExpression expression)
	{
		schemaWriter.WritePathExpressionElement(expression);
	}

	protected override void ProcessPropertyPathExpression(IEdmPathExpression expression)
	{
		schemaWriter.WritePropertyPathExpressionElement(expression);
	}

	protected override void ProcessNavigationPropertyPathExpression(IEdmPathExpression expression)
	{
		schemaWriter.WriteNavigationPropertyPathExpressionElement(expression);
	}

	protected override void ProcessCollectionExpression(IEdmCollectionExpression expression)
	{
		BeginElement(expression, schemaWriter.WriteCollectionExpressionElementHeader);
		VisitExpressions(expression.Elements);
		EndElement(expression);
	}

	protected override void ProcessIsTypeExpression(IEdmIsTypeExpression expression)
	{
		bool inlineType = IsInlineType(expression.Type);
		BeginElement(expression, delegate(IEdmIsTypeExpression t)
		{
			schemaWriter.WriteIsTypeExpressionElementHeader(t, inlineType);
		}, delegate(IEdmIsTypeExpression e)
		{
			ProcessFacets(e.Type, inlineType);
		});
		if (!inlineType)
		{
			VisitTypeReference(expression.Type);
		}
		VisitExpression(expression.Operand);
		EndElement(expression);
	}

	protected override void ProcessIntegerConstantExpression(IEdmIntegerConstantExpression expression)
	{
		schemaWriter.WriteIntegerConstantExpressionElement(expression);
	}

	protected override void ProcessIfExpression(IEdmIfExpression expression)
	{
		BeginElement(expression, schemaWriter.WriteIfExpressionElementHeader);
		base.ProcessIfExpression(expression);
		EndElement(expression);
	}

	protected override void ProcessFunctionApplicationExpression(IEdmApplyExpression expression)
	{
		BeginElement(expression, delegate(IEdmApplyExpression e)
		{
			schemaWriter.WriteFunctionApplicationElementHeader(e);
		});
		VisitExpressions(expression.Arguments);
		EndElement(expression);
	}

	protected override void ProcessFloatingConstantExpression(IEdmFloatingConstantExpression expression)
	{
		schemaWriter.WriteFloatingConstantExpressionElement(expression);
	}

	protected override void ProcessGuidConstantExpression(IEdmGuidConstantExpression expression)
	{
		schemaWriter.WriteGuidConstantExpressionElement(expression);
	}

	protected override void ProcessEnumMemberExpression(IEdmEnumMemberExpression expression)
	{
		schemaWriter.WriteEnumMemberExpressionElement(expression);
	}

	protected override void ProcessDecimalConstantExpression(IEdmDecimalConstantExpression expression)
	{
		schemaWriter.WriteDecimalConstantExpressionElement(expression);
	}

	protected override void ProcessDateConstantExpression(IEdmDateConstantExpression expression)
	{
		schemaWriter.WriteDateConstantExpressionElement(expression);
	}

	protected override void ProcessDateTimeOffsetConstantExpression(IEdmDateTimeOffsetConstantExpression expression)
	{
		schemaWriter.WriteDateTimeOffsetConstantExpressionElement(expression);
	}

	protected override void ProcessDurationConstantExpression(IEdmDurationConstantExpression expression)
	{
		schemaWriter.WriteDurationConstantExpressionElement(expression);
	}

	protected override void ProcessTimeOfDayConstantExpression(IEdmTimeOfDayConstantExpression expression)
	{
		schemaWriter.WriteTimeOfDayConstantExpressionElement(expression);
	}

	protected override void ProcessBooleanConstantExpression(IEdmBooleanConstantExpression expression)
	{
		schemaWriter.WriteBooleanConstantExpressionElement(expression);
	}

	protected override void ProcessNullConstantExpression(IEdmNullExpression expression)
	{
		schemaWriter.WriteNullConstantExpressionElement(expression);
	}

	protected override void ProcessCastExpression(IEdmCastExpression expression)
	{
		bool inlineType = IsInlineType(expression.Type);
		BeginElement(expression, delegate(IEdmCastExpression t)
		{
			schemaWriter.WriteCastExpressionElementHeader(t, inlineType);
		}, delegate(IEdmCastExpression e)
		{
			ProcessFacets(e.Type, inlineType);
		});
		if (!inlineType)
		{
			VisitTypeReference(expression.Type);
		}
		VisitExpression(expression.Operand);
		EndElement(expression);
	}

	private static bool IsInlineType(IEdmTypeReference reference)
	{
		if (reference.Definition is IEdmSchemaElement || reference.IsEntityReference())
		{
			return true;
		}
		if (reference.IsCollection())
		{
			return reference.AsCollection().CollectionDefinition().ElementType.Definition is IEdmSchemaElement;
		}
		return false;
	}

	private static bool IsInlineExpression(IEdmExpression expression)
	{
		switch (expression.ExpressionKind)
		{
		case EdmExpressionKind.BinaryConstant:
		case EdmExpressionKind.BooleanConstant:
		case EdmExpressionKind.DateTimeOffsetConstant:
		case EdmExpressionKind.DecimalConstant:
		case EdmExpressionKind.FloatingConstant:
		case EdmExpressionKind.GuidConstant:
		case EdmExpressionKind.IntegerConstant:
		case EdmExpressionKind.StringConstant:
		case EdmExpressionKind.DurationConstant:
		case EdmExpressionKind.Path:
		case EdmExpressionKind.PropertyPath:
		case EdmExpressionKind.NavigationPropertyPath:
		case EdmExpressionKind.DateConstant:
		case EdmExpressionKind.TimeOfDayConstant:
			return true;
		default:
			return false;
		}
	}

	private static string GetEntitySetString(IEdmOperationImport operationImport)
	{
		if (operationImport.EntitySet != null && operationImport.EntitySet is IEdmPathExpression edmPathExpression)
		{
			return EdmModelCsdlSchemaWriter.PathAsXml(edmPathExpression.PathSegments);
		}
		return null;
	}

	private void ProcessOperation<TOperation>(TOperation operation, Action<TOperation> writeElementAction) where TOperation : IEdmOperation
	{
		BeginElement(operation, writeElementAction);
		VisitOperationParameters(operation.Parameters);
		ProcessOperationReturnType(operation.ReturnType);
		EndElement(operation);
	}

	private void ProcessOperationReturnType(IEdmTypeReference operationReturnType)
	{
		if (operationReturnType == null)
		{
			return;
		}
		bool inlineType = IsInlineType(operationReturnType);
		BeginElement(operationReturnType, delegate
		{
			schemaWriter.WriteReturnTypeElementHeader();
		}, delegate(IEdmTypeReference type)
		{
			if (inlineType)
			{
				schemaWriter.WriteTypeAttribute(type);
				ProcessFacets(type, inlineType: true);
			}
			else
			{
				VisitTypeReference(type);
			}
		});
		EndElement(operationReturnType);
	}

	private void ProcessReferentialConstraint(IEdmReferentialConstraint element)
	{
		if (element == null)
		{
			return;
		}
		foreach (EdmReferentialConstraintPropertyPair propertyPair in element.PropertyPairs)
		{
			schemaWriter.WriteReferentialConstraintPair(propertyPair);
		}
	}

	private void ProcessFacets(IEdmTypeReference element, bool inlineType)
	{
		if (element != null && !element.IsEntityReference() && inlineType)
		{
			if (element.TypeKind() == EdmTypeKind.Collection)
			{
				IEdmCollectionTypeReference type = element.AsCollection();
				schemaWriter.WriteNullableAttribute(type.CollectionDefinition().ElementType);
				VisitTypeReference(type.CollectionDefinition().ElementType);
			}
			else
			{
				schemaWriter.WriteNullableAttribute(element);
				VisitTypeReference(element);
			}
		}
	}

	private void VisitEntityTypeDeclaredKey(IEnumerable<IEdmStructuralProperty> keyProperties)
	{
		schemaWriter.WriteDelaredKeyPropertiesElementHeader();
		VisitPropertyRefs(keyProperties);
		schemaWriter.WriteEndElement();
	}

	private void VisitPropertyRefs(IEnumerable<IEdmStructuralProperty> properties)
	{
		foreach (IEdmStructuralProperty property in properties)
		{
			schemaWriter.WritePropertyRefElement(property);
		}
	}

	private void VisitAttributeAnnotations(IEnumerable<IEdmDirectValueAnnotation> annotations)
	{
		foreach (IEdmDirectValueAnnotation annotation in annotations)
		{
			if (annotation.NamespaceUri != "http://schemas.microsoft.com/ado/2011/04/edm/internal" && annotation.Value is IEdmValue edmValue && !edmValue.IsSerializedAsElement(Model) && edmValue.Type.TypeKind() == EdmTypeKind.Primitive)
			{
				ProcessAttributeAnnotation(annotation);
			}
		}
	}

	private void VisitPrimitiveElementAnnotations(IEnumerable<IEdmDirectValueAnnotation> annotations)
	{
		foreach (IEdmDirectValueAnnotation annotation in annotations)
		{
			if (annotation.NamespaceUri != "http://schemas.microsoft.com/ado/2011/04/edm/internal" && annotation.Value is IEdmValue edmValue && edmValue.IsSerializedAsElement(Model) && edmValue.Type.TypeKind() == EdmTypeKind.Primitive)
			{
				ProcessElementAnnotation(annotation);
			}
		}
	}

	private void ProcessAttributeAnnotation(IEdmDirectValueAnnotation annotation)
	{
		schemaWriter.WriteAnnotationStringAttribute(annotation);
	}

	private void ProcessElementAnnotation(IEdmDirectValueAnnotation annotation)
	{
		schemaWriter.WriteAnnotationStringElement(annotation);
	}

	private void VisitElementVocabularyAnnotations(IEnumerable<IEdmVocabularyAnnotation> annotations)
	{
		foreach (IEdmVocabularyAnnotation annotation in annotations)
		{
			ProcessAnnotation(annotation);
		}
	}

	private void BeginElement<TElement>(TElement element, Action<TElement> elementHeaderWriter, params Action<TElement>[] additionalAttributeWriters) where TElement : IEdmElement
	{
		elementHeaderWriter(element);
		if (additionalAttributeWriters != null)
		{
			foreach (Action<TElement> action in additionalAttributeWriters)
			{
				action(element);
			}
		}
		VisitAttributeAnnotations(Model.DirectValueAnnotations(element));
	}

	private void EndElement(IEdmElement element)
	{
		VisitPrimitiveElementAnnotations(Model.DirectValueAnnotations(element));
		if (element is IEdmVocabularyAnnotatable element2)
		{
			VisitElementVocabularyAnnotations(from a in Model.FindDeclaredVocabularyAnnotations(element2)
				where a.IsInline(Model)
				select a);
		}
		schemaWriter.WriteEndElement();
	}
}
