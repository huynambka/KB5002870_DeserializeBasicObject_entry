using System;
using System.Collections.Generic;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm;

internal abstract class EdmModelVisitor
{
	protected readonly IEdmModel Model;

	protected EdmModelVisitor(IEdmModel model)
	{
		Model = model;
	}

	public void VisitEdmModel()
	{
		ProcessModel(Model);
	}

	public void VisitSchemaElements(IEnumerable<IEdmSchemaElement> elements)
	{
		VisitCollection(elements, VisitSchemaElement);
	}

	public void VisitSchemaElement(IEdmSchemaElement element)
	{
		switch (element.SchemaElementKind)
		{
		case EdmSchemaElementKind.Action:
			ProcessAction((IEdmAction)element);
			break;
		case EdmSchemaElementKind.Function:
			ProcessFunction((IEdmFunction)element);
			break;
		case EdmSchemaElementKind.TypeDefinition:
			VisitSchemaType((IEdmType)element);
			break;
		case EdmSchemaElementKind.Term:
			ProcessTerm((IEdmTerm)element);
			break;
		case EdmSchemaElementKind.EntityContainer:
			ProcessEntityContainer((IEdmEntityContainer)element);
			break;
		case EdmSchemaElementKind.None:
			ProcessSchemaElement(element);
			break;
		default:
			throw new InvalidOperationException(Strings.UnknownEnumVal_SchemaElementKind(element.SchemaElementKind));
		}
	}

	public void VisitAnnotations(IEnumerable<IEdmDirectValueAnnotation> annotations)
	{
		VisitCollection(annotations, VisitAnnotation);
	}

	public void VisitVocabularyAnnotations(IEnumerable<IEdmVocabularyAnnotation> annotations)
	{
		VisitCollection(annotations, VisitVocabularyAnnotation);
	}

	public void VisitAnnotation(IEdmDirectValueAnnotation annotation)
	{
		ProcessImmediateValueAnnotation(annotation);
	}

	public void VisitVocabularyAnnotation(IEdmVocabularyAnnotation annotation)
	{
		if (annotation.Term != null)
		{
			ProcessAnnotation(annotation);
		}
		else
		{
			ProcessVocabularyAnnotation(annotation);
		}
	}

	public void VisitPropertyValueBindings(IEnumerable<IEdmPropertyValueBinding> bindings)
	{
		VisitCollection(bindings, ProcessPropertyValueBinding);
	}

	public void VisitExpressions(IEnumerable<IEdmExpression> expressions)
	{
		VisitCollection(expressions, VisitExpression);
	}

	public void VisitExpression(IEdmExpression expression)
	{
		switch (expression.ExpressionKind)
		{
		case EdmExpressionKind.Cast:
			ProcessCastExpression((IEdmCastExpression)expression);
			break;
		case EdmExpressionKind.BinaryConstant:
			ProcessBinaryConstantExpression((IEdmBinaryConstantExpression)expression);
			break;
		case EdmExpressionKind.BooleanConstant:
			ProcessBooleanConstantExpression((IEdmBooleanConstantExpression)expression);
			break;
		case EdmExpressionKind.Collection:
			ProcessCollectionExpression((IEdmCollectionExpression)expression);
			break;
		case EdmExpressionKind.DateConstant:
			ProcessDateConstantExpression((IEdmDateConstantExpression)expression);
			break;
		case EdmExpressionKind.DateTimeOffsetConstant:
			ProcessDateTimeOffsetConstantExpression((IEdmDateTimeOffsetConstantExpression)expression);
			break;
		case EdmExpressionKind.DecimalConstant:
			ProcessDecimalConstantExpression((IEdmDecimalConstantExpression)expression);
			break;
		case EdmExpressionKind.EnumMember:
			ProcessEnumMemberExpression((IEdmEnumMemberExpression)expression);
			break;
		case EdmExpressionKind.FloatingConstant:
			ProcessFloatingConstantExpression((IEdmFloatingConstantExpression)expression);
			break;
		case EdmExpressionKind.FunctionApplication:
			ProcessFunctionApplicationExpression((IEdmApplyExpression)expression);
			break;
		case EdmExpressionKind.GuidConstant:
			ProcessGuidConstantExpression((IEdmGuidConstantExpression)expression);
			break;
		case EdmExpressionKind.If:
			ProcessIfExpression((IEdmIfExpression)expression);
			break;
		case EdmExpressionKind.IntegerConstant:
			ProcessIntegerConstantExpression((IEdmIntegerConstantExpression)expression);
			break;
		case EdmExpressionKind.IsType:
			ProcessIsTypeExpression((IEdmIsTypeExpression)expression);
			break;
		case EdmExpressionKind.LabeledExpressionReference:
			ProcessLabeledExpressionReferenceExpression((IEdmLabeledExpressionReferenceExpression)expression);
			break;
		case EdmExpressionKind.Labeled:
			ProcessLabeledExpression((IEdmLabeledExpression)expression);
			break;
		case EdmExpressionKind.Null:
			ProcessNullConstantExpression((IEdmNullExpression)expression);
			break;
		case EdmExpressionKind.Path:
			ProcessPathExpression((IEdmPathExpression)expression);
			break;
		case EdmExpressionKind.PropertyPath:
			ProcessPropertyPathExpression((IEdmPathExpression)expression);
			break;
		case EdmExpressionKind.NavigationPropertyPath:
			ProcessNavigationPropertyPathExpression((IEdmPathExpression)expression);
			break;
		case EdmExpressionKind.Record:
			ProcessRecordExpression((IEdmRecordExpression)expression);
			break;
		case EdmExpressionKind.StringConstant:
			ProcessStringConstantExpression((IEdmStringConstantExpression)expression);
			break;
		case EdmExpressionKind.TimeOfDayConstant:
			ProcessTimeOfDayConstantExpression((IEdmTimeOfDayConstantExpression)expression);
			break;
		case EdmExpressionKind.DurationConstant:
			ProcessDurationConstantExpression((IEdmDurationConstantExpression)expression);
			break;
		case EdmExpressionKind.None:
			ProcessExpression(expression);
			break;
		default:
			throw new InvalidOperationException(Strings.UnknownEnumVal_ExpressionKind(expression.ExpressionKind));
		}
	}

	public void VisitPropertyConstructors(IEnumerable<IEdmPropertyConstructor> constructor)
	{
		VisitCollection(constructor, ProcessPropertyConstructor);
	}

	public virtual void VisitEntityContainerElements(IEnumerable<IEdmEntityContainerElement> elements)
	{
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
				ProcessActionImport((IEdmActionImport)element);
				break;
			case EdmContainerElementKind.FunctionImport:
				ProcessFunctionImport((IEdmFunctionImport)element);
				break;
			case EdmContainerElementKind.None:
				ProcessEntityContainerElement(element);
				break;
			default:
				throw new InvalidOperationException(Strings.UnknownEnumVal_ContainerElementKind(element.ContainerElementKind.ToString()));
			}
		}
	}

	public void VisitTypeReference(IEdmTypeReference reference)
	{
		switch (reference.TypeKind())
		{
		case EdmTypeKind.Collection:
			ProcessCollectionTypeReference(reference.AsCollection());
			break;
		case EdmTypeKind.Complex:
			ProcessComplexTypeReference(reference.AsComplex());
			break;
		case EdmTypeKind.Entity:
			ProcessEntityTypeReference(reference.AsEntity());
			break;
		case EdmTypeKind.EntityReference:
			ProcessEntityReferenceTypeReference(reference.AsEntityReference());
			break;
		case EdmTypeKind.Enum:
			ProcessEnumTypeReference(reference.AsEnum());
			break;
		case EdmTypeKind.Primitive:
			VisitPrimitiveTypeReference(reference.AsPrimitive());
			break;
		case EdmTypeKind.TypeDefinition:
			ProcessTypeDefinitionReference(reference.AsTypeDefinition());
			break;
		case EdmTypeKind.None:
			ProcessTypeReference(reference);
			break;
		default:
			throw new InvalidOperationException(Strings.UnknownEnumVal_TypeKind(reference.TypeKind().ToString()));
		}
	}

	public void VisitPrimitiveTypeReference(IEdmPrimitiveTypeReference reference)
	{
		switch (reference.PrimitiveKind())
		{
		case EdmPrimitiveTypeKind.Binary:
			ProcessBinaryTypeReference(reference.AsBinary());
			break;
		case EdmPrimitiveTypeKind.Decimal:
			ProcessDecimalTypeReference(reference.AsDecimal());
			break;
		case EdmPrimitiveTypeKind.String:
			ProcessStringTypeReference(reference.AsString());
			break;
		case EdmPrimitiveTypeKind.DateTimeOffset:
		case EdmPrimitiveTypeKind.Duration:
		case EdmPrimitiveTypeKind.TimeOfDay:
			ProcessTemporalTypeReference(reference.AsTemporal());
			break;
		case EdmPrimitiveTypeKind.Geography:
		case EdmPrimitiveTypeKind.GeographyPoint:
		case EdmPrimitiveTypeKind.GeographyLineString:
		case EdmPrimitiveTypeKind.GeographyPolygon:
		case EdmPrimitiveTypeKind.GeographyCollection:
		case EdmPrimitiveTypeKind.GeographyMultiPolygon:
		case EdmPrimitiveTypeKind.GeographyMultiLineString:
		case EdmPrimitiveTypeKind.GeographyMultiPoint:
		case EdmPrimitiveTypeKind.Geometry:
		case EdmPrimitiveTypeKind.GeometryPoint:
		case EdmPrimitiveTypeKind.GeometryLineString:
		case EdmPrimitiveTypeKind.GeometryPolygon:
		case EdmPrimitiveTypeKind.GeometryCollection:
		case EdmPrimitiveTypeKind.GeometryMultiPolygon:
		case EdmPrimitiveTypeKind.GeometryMultiLineString:
		case EdmPrimitiveTypeKind.GeometryMultiPoint:
			ProcessSpatialTypeReference(reference.AsSpatial());
			break;
		case EdmPrimitiveTypeKind.None:
		case EdmPrimitiveTypeKind.Boolean:
		case EdmPrimitiveTypeKind.Byte:
		case EdmPrimitiveTypeKind.Double:
		case EdmPrimitiveTypeKind.Guid:
		case EdmPrimitiveTypeKind.Int16:
		case EdmPrimitiveTypeKind.Int32:
		case EdmPrimitiveTypeKind.Int64:
		case EdmPrimitiveTypeKind.SByte:
		case EdmPrimitiveTypeKind.Single:
		case EdmPrimitiveTypeKind.Stream:
		case EdmPrimitiveTypeKind.Date:
			ProcessPrimitiveTypeReference(reference);
			break;
		default:
			throw new InvalidOperationException(Strings.UnknownEnumVal_PrimitiveKind(reference.PrimitiveKind().ToString()));
		}
	}

	public void VisitSchemaType(IEdmType definition)
	{
		switch (definition.TypeKind)
		{
		case EdmTypeKind.Complex:
			ProcessComplexType((IEdmComplexType)definition);
			break;
		case EdmTypeKind.Entity:
			ProcessEntityType((IEdmEntityType)definition);
			break;
		case EdmTypeKind.Enum:
			ProcessEnumType((IEdmEnumType)definition);
			break;
		case EdmTypeKind.TypeDefinition:
			ProcessTypeDefinition((IEdmTypeDefinition)definition);
			break;
		case EdmTypeKind.None:
			VisitSchemaType(definition);
			break;
		default:
			throw new InvalidOperationException(Strings.UnknownEnumVal_TypeKind(definition.TypeKind));
		}
	}

	public void VisitProperties(IEnumerable<IEdmProperty> properties)
	{
		VisitCollection(properties, VisitProperty);
	}

	public void VisitProperty(IEdmProperty property)
	{
		switch (property.PropertyKind)
		{
		case EdmPropertyKind.Navigation:
			ProcessNavigationProperty((IEdmNavigationProperty)property);
			break;
		case EdmPropertyKind.Structural:
			ProcessStructuralProperty((IEdmStructuralProperty)property);
			break;
		case EdmPropertyKind.None:
			ProcessProperty(property);
			break;
		default:
			throw new InvalidOperationException(Strings.UnknownEnumVal_PropertyKind(property.PropertyKind.ToString()));
		}
	}

	public void VisitEnumMembers(IEnumerable<IEdmEnumMember> enumMembers)
	{
		VisitCollection(enumMembers, VisitEnumMember);
	}

	public void VisitEnumMember(IEdmEnumMember enumMember)
	{
		ProcessEnumMember(enumMember);
	}

	public void VisitOperationParameters(IEnumerable<IEdmOperationParameter> parameters)
	{
		VisitCollection(parameters, ProcessOperationParameter);
	}

	protected static void VisitCollection<T>(IEnumerable<T> collection, Action<T> visitMethod)
	{
		foreach (T item in collection)
		{
			visitMethod(item);
		}
	}

	protected virtual void ProcessModel(IEdmModel model)
	{
		ProcessElement(model);
		VisitSchemaElements(model.SchemaElements);
		VisitVocabularyAnnotations(model.VocabularyAnnotations);
	}

	protected virtual void ProcessElement(IEdmElement element)
	{
		VisitAnnotations(Model.DirectValueAnnotations(element));
	}

	protected virtual void ProcessNamedElement(IEdmNamedElement element)
	{
		ProcessElement(element);
	}

	protected virtual void ProcessSchemaElement(IEdmSchemaElement element)
	{
		ProcessVocabularyAnnotatable(element);
		ProcessNamedElement(element);
	}

	protected virtual void ProcessVocabularyAnnotatable(IEdmVocabularyAnnotatable annotatable)
	{
	}

	protected virtual void ProcessComplexTypeReference(IEdmComplexTypeReference reference)
	{
		ProcessStructuredTypeReference(reference);
	}

	protected virtual void ProcessEntityTypeReference(IEdmEntityTypeReference reference)
	{
		ProcessStructuredTypeReference(reference);
	}

	protected virtual void ProcessEntityReferenceTypeReference(IEdmEntityReferenceTypeReference reference)
	{
		ProcessTypeReference(reference);
		ProcessEntityReferenceType(reference.EntityReferenceDefinition());
	}

	protected virtual void ProcessCollectionTypeReference(IEdmCollectionTypeReference reference)
	{
		ProcessTypeReference(reference);
		ProcessCollectionType(reference.CollectionDefinition());
	}

	protected virtual void ProcessEnumTypeReference(IEdmEnumTypeReference reference)
	{
		ProcessTypeReference(reference);
	}

	protected virtual void ProcessTypeDefinitionReference(IEdmTypeDefinitionReference reference)
	{
		ProcessTypeReference(reference);
	}

	protected virtual void ProcessBinaryTypeReference(IEdmBinaryTypeReference reference)
	{
		ProcessPrimitiveTypeReference(reference);
	}

	protected virtual void ProcessDecimalTypeReference(IEdmDecimalTypeReference reference)
	{
		ProcessPrimitiveTypeReference(reference);
	}

	protected virtual void ProcessSpatialTypeReference(IEdmSpatialTypeReference reference)
	{
		ProcessPrimitiveTypeReference(reference);
	}

	protected virtual void ProcessStringTypeReference(IEdmStringTypeReference reference)
	{
		ProcessPrimitiveTypeReference(reference);
	}

	protected virtual void ProcessTemporalTypeReference(IEdmTemporalTypeReference reference)
	{
		ProcessPrimitiveTypeReference(reference);
	}

	protected virtual void ProcessPrimitiveTypeReference(IEdmPrimitiveTypeReference reference)
	{
		ProcessTypeReference(reference);
	}

	protected virtual void ProcessStructuredTypeReference(IEdmStructuredTypeReference reference)
	{
		ProcessTypeReference(reference);
	}

	protected virtual void ProcessTypeReference(IEdmTypeReference element)
	{
		ProcessElement(element);
	}

	protected virtual void ProcessTerm(IEdmTerm term)
	{
		ProcessSchemaElement(term);
		VisitTypeReference(term.Type);
	}

	protected virtual void ProcessComplexType(IEdmComplexType definition)
	{
		ProcessSchemaElement(definition);
		ProcessStructuredType(definition);
		ProcessSchemaType(definition);
	}

	protected virtual void ProcessEntityType(IEdmEntityType definition)
	{
		ProcessSchemaElement(definition);
		ProcessStructuredType(definition);
		ProcessSchemaType(definition);
	}

	protected virtual void ProcessCollectionType(IEdmCollectionType definition)
	{
		ProcessElement(definition);
		ProcessType(definition);
		VisitTypeReference(definition.ElementType);
	}

	protected virtual void ProcessEnumType(IEdmEnumType definition)
	{
		ProcessSchemaElement(definition);
		ProcessType(definition);
		ProcessSchemaType(definition);
		VisitEnumMembers(definition.Members);
	}

	protected virtual void ProcessTypeDefinition(IEdmTypeDefinition definition)
	{
		ProcessSchemaElement(definition);
		ProcessType(definition);
		ProcessSchemaType(definition);
	}

	protected virtual void ProcessEntityReferenceType(IEdmEntityReferenceType definition)
	{
		ProcessElement(definition);
		ProcessType(definition);
	}

	protected virtual void ProcessStructuredType(IEdmStructuredType definition)
	{
		ProcessType(definition);
		VisitProperties(definition.DeclaredProperties);
	}

	protected virtual void ProcessSchemaType(IEdmSchemaType type)
	{
	}

	protected virtual void ProcessType(IEdmType definition)
	{
	}

	protected virtual void ProcessNavigationProperty(IEdmNavigationProperty property)
	{
		ProcessProperty(property);
	}

	protected virtual void ProcessStructuralProperty(IEdmStructuralProperty property)
	{
		ProcessProperty(property);
	}

	protected virtual void ProcessProperty(IEdmProperty property)
	{
		ProcessVocabularyAnnotatable(property);
		ProcessNamedElement(property);
		VisitTypeReference(property.Type);
	}

	protected virtual void ProcessEnumMember(IEdmEnumMember enumMember)
	{
		ProcessNamedElement(enumMember);
	}

	protected virtual void ProcessVocabularyAnnotation(IEdmVocabularyAnnotation annotation)
	{
		ProcessElement(annotation);
	}

	protected virtual void ProcessImmediateValueAnnotation(IEdmDirectValueAnnotation annotation)
	{
		ProcessNamedElement(annotation);
	}

	protected virtual void ProcessAnnotation(IEdmVocabularyAnnotation annotation)
	{
		ProcessVocabularyAnnotation(annotation);
		VisitExpression(annotation.Value);
	}

	protected virtual void ProcessPropertyValueBinding(IEdmPropertyValueBinding binding)
	{
		VisitExpression(binding.Value);
	}

	protected virtual void ProcessExpression(IEdmExpression expression)
	{
	}

	protected virtual void ProcessStringConstantExpression(IEdmStringConstantExpression expression)
	{
		ProcessExpression(expression);
	}

	protected virtual void ProcessBinaryConstantExpression(IEdmBinaryConstantExpression expression)
	{
		ProcessExpression(expression);
	}

	protected virtual void ProcessRecordExpression(IEdmRecordExpression expression)
	{
		ProcessExpression(expression);
		if (expression.DeclaredType != null)
		{
			VisitTypeReference(expression.DeclaredType);
		}
		VisitPropertyConstructors(expression.Properties);
	}

	protected virtual void ProcessPathExpression(IEdmPathExpression expression)
	{
		ProcessExpression(expression);
	}

	protected virtual void ProcessPropertyPathExpression(IEdmPathExpression expression)
	{
		ProcessExpression(expression);
	}

	protected virtual void ProcessNavigationPropertyPathExpression(IEdmPathExpression expression)
	{
		ProcessExpression(expression);
	}

	protected virtual void ProcessCollectionExpression(IEdmCollectionExpression expression)
	{
		ProcessExpression(expression);
		VisitExpressions(expression.Elements);
	}

	protected virtual void ProcessLabeledExpressionReferenceExpression(IEdmLabeledExpressionReferenceExpression expression)
	{
		ProcessExpression(expression);
	}

	protected virtual void ProcessIsTypeExpression(IEdmIsTypeExpression expression)
	{
		ProcessExpression(expression);
		VisitTypeReference(expression.Type);
		VisitExpression(expression.Operand);
	}

	protected virtual void ProcessIntegerConstantExpression(IEdmIntegerConstantExpression expression)
	{
		ProcessExpression(expression);
	}

	protected virtual void ProcessIfExpression(IEdmIfExpression expression)
	{
		ProcessExpression(expression);
		VisitExpression(expression.TestExpression);
		VisitExpression(expression.TrueExpression);
		VisitExpression(expression.FalseExpression);
	}

	protected virtual void ProcessFunctionApplicationExpression(IEdmApplyExpression expression)
	{
		ProcessExpression(expression);
		VisitExpressions(expression.Arguments);
	}

	protected virtual void ProcessFloatingConstantExpression(IEdmFloatingConstantExpression expression)
	{
		ProcessExpression(expression);
	}

	protected virtual void ProcessGuidConstantExpression(IEdmGuidConstantExpression expression)
	{
		ProcessExpression(expression);
	}

	protected virtual void ProcessEnumMemberExpression(IEdmEnumMemberExpression expression)
	{
		ProcessExpression(expression);
	}

	protected virtual void ProcessDecimalConstantExpression(IEdmDecimalConstantExpression expression)
	{
		ProcessExpression(expression);
	}

	protected virtual void ProcessDateConstantExpression(IEdmDateConstantExpression expression)
	{
		ProcessExpression(expression);
	}

	protected virtual void ProcessTimeOfDayConstantExpression(IEdmTimeOfDayConstantExpression expression)
	{
		ProcessExpression(expression);
	}

	protected virtual void ProcessDateTimeOffsetConstantExpression(IEdmDateTimeOffsetConstantExpression expression)
	{
		ProcessExpression(expression);
	}

	protected virtual void ProcessDurationConstantExpression(IEdmDurationConstantExpression expression)
	{
		ProcessExpression(expression);
	}

	protected virtual void ProcessBooleanConstantExpression(IEdmBooleanConstantExpression expression)
	{
		ProcessExpression(expression);
	}

	protected virtual void ProcessCastExpression(IEdmCastExpression expression)
	{
		ProcessExpression(expression);
		VisitTypeReference(expression.Type);
		VisitExpression(expression.Operand);
	}

	protected virtual void ProcessLabeledExpression(IEdmLabeledExpression element)
	{
		VisitExpression(element.Expression);
	}

	protected virtual void ProcessPropertyConstructor(IEdmPropertyConstructor constructor)
	{
		VisitExpression(constructor.Value);
	}

	protected virtual void ProcessNullConstantExpression(IEdmNullExpression expression)
	{
		ProcessExpression(expression);
	}

	protected virtual void ProcessEntityContainer(IEdmEntityContainer container)
	{
		ProcessVocabularyAnnotatable(container);
		ProcessNamedElement(container);
		VisitEntityContainerElements(container.Elements);
	}

	protected virtual void ProcessEntityContainerElement(IEdmEntityContainerElement element)
	{
		ProcessNamedElement(element);
	}

	protected virtual void ProcessEntitySet(IEdmEntitySet set)
	{
		ProcessEntityContainerElement(set);
	}

	protected virtual void ProcessSingleton(IEdmSingleton singleton)
	{
		ProcessEntityContainerElement(singleton);
	}

	protected virtual void ProcessAction(IEdmAction action)
	{
		ProcessSchemaElement(action);
		ProcessOperation(action);
	}

	protected virtual void ProcessFunction(IEdmFunction function)
	{
		ProcessSchemaElement(function);
		ProcessOperation(function);
	}

	protected virtual void ProcessActionImport(IEdmActionImport actionImport)
	{
		ProcessEntityContainerElement(actionImport);
	}

	protected virtual void ProcessFunctionImport(IEdmFunctionImport functionImport)
	{
		ProcessEntityContainerElement(functionImport);
	}

	protected virtual void ProcessOperation(IEdmOperation operation)
	{
		if (operation.ReturnType != null)
		{
			VisitTypeReference(operation.ReturnType);
		}
		VisitOperationParameters(operation.Parameters);
	}

	protected virtual void ProcessOperationParameter(IEdmOperationParameter parameter)
	{
		ProcessVocabularyAnnotatable(parameter);
		ProcessNamedElement(parameter);
		VisitTypeReference(parameter.Type);
	}
}
