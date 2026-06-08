using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Xml;
using Microsoft.OData.Edm.Csdl.CsdlSemantics;
using Microsoft.OData.Edm.Csdl.Parsing.Ast;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm.Csdl.Serialization;

internal class EdmModelCsdlSchemaWriter
{
	protected XmlWriter xmlWriter;

	protected Version version;

	private readonly string edmxNamespace;

	private readonly VersioningDictionary<string, string> namespaceAliasMappings;

	private readonly IEdmModel model;

	internal EdmModelCsdlSchemaWriter(IEdmModel model, VersioningDictionary<string, string> namespaceAliasMappings, XmlWriter xmlWriter, Version edmVersion)
	{
		this.xmlWriter = xmlWriter;
		version = edmVersion;
		edmxNamespace = CsdlConstants.SupportedEdmxVersions[edmVersion];
		this.model = model;
		this.namespaceAliasMappings = namespaceAliasMappings;
	}

	internal static string PathAsXml(IEnumerable<string> path)
	{
		return EdmUtil.JoinInternal("/", path);
	}

	internal void WriteReferenceElementHeader(IEdmReference reference)
	{
		xmlWriter.WriteStartElement("edmx", "Reference", edmxNamespace);
		WriteRequiredAttribute("Uri", reference.Uri, EdmValueWriter.UriAsXml);
	}

	internal void WriteIncludeElement(IEdmInclude include)
	{
		xmlWriter.WriteStartElement("edmx", "Include", edmxNamespace);
		WriteRequiredAttribute("Namespace", include.Namespace, EdmValueWriter.StringAsXml);
		WriteRequiredAttribute("Alias", include.Alias, EdmValueWriter.StringAsXml);
		xmlWriter.WriteEndElement();
	}

	internal void WriteIncludeAnnotationsElement(IEdmIncludeAnnotations includeAnnotations)
	{
		xmlWriter.WriteStartElement("edmx", "IncludeAnnotations", edmxNamespace);
		WriteRequiredAttribute("TermNamespace", includeAnnotations.TermNamespace, EdmValueWriter.StringAsXml);
		WriteOptionalAttribute("Qualifier", includeAnnotations.Qualifier, EdmValueWriter.StringAsXml);
		WriteOptionalAttribute("TargetNamespace", includeAnnotations.TargetNamespace, EdmValueWriter.StringAsXml);
		xmlWriter.WriteEndElement();
	}

	internal void WriteTermElementHeader(IEdmTerm term, bool inlineType)
	{
		xmlWriter.WriteStartElement("Term");
		WriteRequiredAttribute("Name", term.Name, EdmValueWriter.StringAsXml);
		if (inlineType && term.Type != null)
		{
			WriteRequiredAttribute("Type", term.Type, TypeReferenceAsXml);
		}
		WriteOptionalAttribute("DefaultValue", term.DefaultValue, EdmValueWriter.StringAsXml);
		WriteOptionalAttribute("AppliesTo", term.AppliesTo, EdmValueWriter.StringAsXml);
	}

	internal void WriteComplexTypeElementHeader(IEdmComplexType complexType)
	{
		xmlWriter.WriteStartElement("ComplexType");
		WriteRequiredAttribute("Name", complexType.Name, EdmValueWriter.StringAsXml);
		WriteOptionalAttribute("BaseType", complexType.BaseComplexType(), TypeDefinitionAsXml);
		WriteOptionalAttribute("Abstract", complexType.IsAbstract, defaultValue: false, EdmValueWriter.BooleanAsXml);
		WriteOptionalAttribute("OpenType", complexType.IsOpen, defaultValue: false, EdmValueWriter.BooleanAsXml);
	}

	internal void WriteEnumTypeElementHeader(IEdmEnumType enumType)
	{
		xmlWriter.WriteStartElement("EnumType");
		WriteRequiredAttribute("Name", enumType.Name, EdmValueWriter.StringAsXml);
		if (enumType.UnderlyingType.PrimitiveKind != EdmPrimitiveTypeKind.Int32)
		{
			WriteRequiredAttribute("UnderlyingType", enumType.UnderlyingType, TypeDefinitionAsXml);
		}
		WriteOptionalAttribute("IsFlags", enumType.IsFlags, defaultValue: false, EdmValueWriter.BooleanAsXml);
	}

	internal void WriteEntityContainerElementHeader(IEdmEntityContainer container)
	{
		xmlWriter.WriteStartElement("EntityContainer");
		WriteRequiredAttribute("Name", container.Name, EdmValueWriter.StringAsXml);
		CsdlSemanticsEntityContainer csdlSemanticsEntityContainer = container as CsdlSemanticsEntityContainer;
		CsdlEntityContainer csdlEntityContainer = null;
		if (csdlSemanticsEntityContainer != null && csdlSemanticsEntityContainer.Element is CsdlEntityContainer csdlEntityContainer2)
		{
			WriteOptionalAttribute("Extends", csdlEntityContainer2.Extends, EdmValueWriter.StringAsXml);
		}
	}

	internal void WriteEntitySetElementHeader(IEdmEntitySet entitySet)
	{
		xmlWriter.WriteStartElement("EntitySet");
		WriteRequiredAttribute("Name", entitySet.Name, EdmValueWriter.StringAsXml);
		WriteRequiredAttribute("EntityType", entitySet.EntityType().FullName(), EdmValueWriter.StringAsXml);
	}

	internal void WriteSingletonElementHeader(IEdmSingleton singleton)
	{
		xmlWriter.WriteStartElement("Singleton");
		WriteRequiredAttribute("Name", singleton.Name, EdmValueWriter.StringAsXml);
		WriteRequiredAttribute("Type", singleton.EntityType().FullName(), EdmValueWriter.StringAsXml);
	}

	internal void WriteNavigationPropertyBinding(IEdmNavigationSource navigationSource, IEdmNavigationPropertyBinding binding)
	{
		WriteNavigationPropertyBinding(binding);
	}

	internal void WriteEntityTypeElementHeader(IEdmEntityType entityType)
	{
		xmlWriter.WriteStartElement("EntityType");
		WriteRequiredAttribute("Name", entityType.Name, EdmValueWriter.StringAsXml);
		WriteOptionalAttribute("BaseType", entityType.BaseEntityType(), TypeDefinitionAsXml);
		WriteOptionalAttribute("Abstract", entityType.IsAbstract, defaultValue: false, EdmValueWriter.BooleanAsXml);
		WriteOptionalAttribute("OpenType", entityType.IsOpen, defaultValue: false, EdmValueWriter.BooleanAsXml);
		bool value = entityType.HasStream && (entityType.BaseEntityType() == null || (entityType.BaseEntityType() != null && !entityType.BaseEntityType().HasStream));
		WriteOptionalAttribute("HasStream", value, defaultValue: false, EdmValueWriter.BooleanAsXml);
	}

	internal void WriteDelaredKeyPropertiesElementHeader()
	{
		xmlWriter.WriteStartElement("Key");
	}

	internal void WritePropertyRefElement(IEdmStructuralProperty property)
	{
		xmlWriter.WriteStartElement("PropertyRef");
		WriteRequiredAttribute("Name", property.Name, EdmValueWriter.StringAsXml);
		WriteEndElement();
	}

	internal void WriteNavigationPropertyElementHeader(IEdmNavigationProperty member)
	{
		xmlWriter.WriteStartElement("NavigationProperty");
		WriteRequiredAttribute("Name", member.Name, EdmValueWriter.StringAsXml);
		WriteRequiredAttribute("Type", member.Type, TypeReferenceAsXml);
		if (!member.Type.IsCollection() && !member.Type.IsNullable)
		{
			WriteRequiredAttribute("Nullable", member.Type.IsNullable, EdmValueWriter.BooleanAsXml);
		}
		if (member.Partner != null)
		{
			WriteRequiredAttribute("Partner", member.GetPartnerPath().Path, EdmValueWriter.StringAsXml);
		}
		WriteOptionalAttribute("ContainsTarget", member.ContainsTarget, defaultValue: false, EdmValueWriter.BooleanAsXml);
	}

	internal void WriteOperationActionElement(string elementName, EdmOnDeleteAction operationAction)
	{
		xmlWriter.WriteStartElement(elementName);
		WriteRequiredAttribute("Action", operationAction.ToString(), EdmValueWriter.StringAsXml);
		WriteEndElement();
	}

	internal void WriteSchemaElementHeader(EdmSchema schema, string alias, IEnumerable<KeyValuePair<string, string>> mappings)
	{
		string csdlNamespace = GetCsdlNamespace(version);
		xmlWriter.WriteStartElement("Schema", csdlNamespace);
		WriteOptionalAttribute("Namespace", schema.Namespace, string.Empty, EdmValueWriter.StringAsXml);
		WriteOptionalAttribute("Alias", alias, EdmValueWriter.StringAsXml);
		if (mappings == null)
		{
			return;
		}
		foreach (KeyValuePair<string, string> mapping in mappings)
		{
			xmlWriter.WriteAttributeString("xmlns", mapping.Key, null, mapping.Value);
		}
	}

	internal void WriteAnnotationsElementHeader(string annotationsTarget)
	{
		xmlWriter.WriteStartElement("Annotations");
		WriteRequiredAttribute("Target", annotationsTarget, EdmValueWriter.StringAsXml);
	}

	internal void WriteStructuralPropertyElementHeader(IEdmStructuralProperty property, bool inlineType)
	{
		xmlWriter.WriteStartElement("Property");
		WriteRequiredAttribute("Name", property.Name, EdmValueWriter.StringAsXml);
		if (inlineType)
		{
			WriteRequiredAttribute("Type", property.Type, TypeReferenceAsXml);
		}
		WriteOptionalAttribute("DefaultValue", property.DefaultValueString, EdmValueWriter.StringAsXml);
	}

	internal void WriteEnumMemberElementHeader(IEdmEnumMember member)
	{
		xmlWriter.WriteStartElement("Member");
		WriteRequiredAttribute("Name", member.Name, EdmValueWriter.StringAsXml);
		bool? flag = member.IsValueExplicit(model);
		if (!flag.HasValue || flag.Value)
		{
			xmlWriter.WriteAttributeString("Value", EdmValueWriter.LongAsXml(member.Value.Value));
		}
	}

	internal void WriteNullableAttribute(IEdmTypeReference reference)
	{
		WriteOptionalAttribute("Nullable", reference.IsNullable, defaultValue: true, EdmValueWriter.BooleanAsXml);
	}

	internal void WriteTypeDefinitionAttributes(IEdmTypeDefinitionReference reference)
	{
		IEdmTypeReference type = reference.AsActualTypeReference();
		if (type.IsBinary())
		{
			WriteBinaryTypeAttributes(type.AsBinary());
		}
		else if (type.IsString())
		{
			WriteStringTypeAttributes(type.AsString());
		}
		else if (type.IsTemporal())
		{
			WriteTemporalTypeAttributes(type.AsTemporal());
		}
		else if (type.IsDecimal())
		{
			WriteDecimalTypeAttributes(type.AsDecimal());
		}
		else if (type.IsSpatial())
		{
			WriteSpatialTypeAttributes(type.AsSpatial());
		}
	}

	internal void WriteBinaryTypeAttributes(IEdmBinaryTypeReference reference)
	{
		if (reference.IsUnbounded)
		{
			WriteRequiredAttribute("MaxLength", "max", EdmValueWriter.StringAsXml);
		}
		else
		{
			WriteOptionalAttribute("MaxLength", reference.MaxLength, EdmValueWriter.IntAsXml);
		}
	}

	internal void WriteDecimalTypeAttributes(IEdmDecimalTypeReference reference)
	{
		WriteOptionalAttribute("Precision", reference.Precision, EdmValueWriter.IntAsXml);
		WriteOptionalAttribute("Scale", reference.Scale, 0, ScaleAsXml);
	}

	internal void WriteSpatialTypeAttributes(IEdmSpatialTypeReference reference)
	{
		if (reference.IsGeography())
		{
			WriteOptionalAttribute("SRID", reference.SpatialReferenceIdentifier, 4326, SridAsXml);
		}
		else if (reference.IsGeometry())
		{
			WriteOptionalAttribute("SRID", reference.SpatialReferenceIdentifier, 0, SridAsXml);
		}
	}

	internal void WriteStringTypeAttributes(IEdmStringTypeReference reference)
	{
		if (reference.IsUnbounded)
		{
			WriteRequiredAttribute("MaxLength", "max", EdmValueWriter.StringAsXml);
		}
		else
		{
			WriteOptionalAttribute("MaxLength", reference.MaxLength, EdmValueWriter.IntAsXml);
		}
		if (reference.IsUnicode.HasValue)
		{
			WriteOptionalAttribute("Unicode", reference.IsUnicode, true, EdmValueWriter.BooleanAsXml);
		}
	}

	internal void WriteTemporalTypeAttributes(IEdmTemporalTypeReference reference)
	{
		if (reference.Precision.HasValue)
		{
			WriteOptionalAttribute("Precision", reference.Precision, 0, EdmValueWriter.IntAsXml);
		}
	}

	internal void WriteReferentialConstraintElementHeader(IEdmNavigationProperty constraint)
	{
		xmlWriter.WriteStartElement("ReferentialConstraint");
	}

	internal void WriteReferentialConstraintPair(EdmReferentialConstraintPropertyPair pair)
	{
		xmlWriter.WriteStartElement("ReferentialConstraint");
		WriteRequiredAttribute("Property", pair.DependentProperty.Name, EdmValueWriter.StringAsXml);
		WriteRequiredAttribute("ReferencedProperty", pair.PrincipalProperty.Name, EdmValueWriter.StringAsXml);
		WriteEndElement();
	}

	internal void WriteAnnotationStringAttribute(IEdmDirectValueAnnotation annotation)
	{
		IEdmPrimitiveValue edmPrimitiveValue = (IEdmPrimitiveValue)annotation.Value;
		if (edmPrimitiveValue != null)
		{
			xmlWriter.WriteAttributeString(annotation.Name, annotation.NamespaceUri, EdmValueWriter.PrimitiveValueAsXml(edmPrimitiveValue));
		}
	}

	internal void WriteAnnotationStringElement(IEdmDirectValueAnnotation annotation)
	{
		IEdmPrimitiveValue edmPrimitiveValue = (IEdmPrimitiveValue)annotation.Value;
		if (edmPrimitiveValue != null)
		{
			xmlWriter.WriteRaw(((IEdmStringValue)edmPrimitiveValue).Value);
		}
	}

	internal void WriteActionElementHeader(IEdmAction action)
	{
		xmlWriter.WriteStartElement("Action");
		WriteOperationElementAttributes(action);
	}

	internal void WriteFunctionElementHeader(IEdmFunction function)
	{
		xmlWriter.WriteStartElement("Function");
		WriteOperationElementAttributes(function);
		if (function.IsComposable)
		{
			WriteOptionalAttribute("IsComposable", function.IsComposable, EdmValueWriter.BooleanAsXml);
		}
	}

	internal void WriteReturnTypeElementHeader()
	{
		xmlWriter.WriteStartElement("ReturnType");
	}

	internal void WriteTypeAttribute(IEdmTypeReference typeReference)
	{
		WriteRequiredAttribute("Type", typeReference, TypeReferenceAsXml);
	}

	internal void WriteActionImportElementHeader(IEdmActionImport actionImport)
	{
		xmlWriter.WriteStartElement("ActionImport");
		WriteOperationImportAttributes(actionImport, "Action");
	}

	internal void WriteFunctionImportElementHeader(IEdmFunctionImport functionImport)
	{
		xmlWriter.WriteStartElement("FunctionImport");
		WriteOperationImportAttributes(functionImport, "Function");
		WriteOptionalAttribute("IncludeInServiceDocument", functionImport.IncludeInServiceDocument, defaultValue: false, EdmValueWriter.BooleanAsXml);
	}

	internal void WriteOperationParameterElementHeader(IEdmOperationParameter parameter, bool inlineType)
	{
		xmlWriter.WriteStartElement("Parameter");
		WriteRequiredAttribute("Name", parameter.Name, EdmValueWriter.StringAsXml);
		if (inlineType)
		{
			WriteRequiredAttribute("Type", parameter.Type, TypeReferenceAsXml);
		}
	}

	internal void WriteCollectionTypeElementHeader(IEdmCollectionType collectionType, bool inlineType)
	{
		xmlWriter.WriteStartElement("CollectionType");
		if (inlineType)
		{
			WriteRequiredAttribute("ElementType", collectionType.ElementType, TypeReferenceAsXml);
		}
	}

	internal void WriteInlineExpression(IEdmExpression expression)
	{
		switch (expression.ExpressionKind)
		{
		case EdmExpressionKind.BinaryConstant:
			WriteRequiredAttribute("Binary", ((IEdmBinaryConstantExpression)expression).Value, EdmValueWriter.BinaryAsXml);
			break;
		case EdmExpressionKind.BooleanConstant:
			WriteRequiredAttribute("Bool", ((IEdmBooleanConstantExpression)expression).Value, EdmValueWriter.BooleanAsXml);
			break;
		case EdmExpressionKind.DateTimeOffsetConstant:
			WriteRequiredAttribute("DateTimeOffset", ((IEdmDateTimeOffsetConstantExpression)expression).Value, EdmValueWriter.DateTimeOffsetAsXml);
			break;
		case EdmExpressionKind.DecimalConstant:
			WriteRequiredAttribute("Decimal", ((IEdmDecimalConstantExpression)expression).Value, EdmValueWriter.DecimalAsXml);
			break;
		case EdmExpressionKind.FloatingConstant:
			WriteRequiredAttribute("Float", ((IEdmFloatingConstantExpression)expression).Value, EdmValueWriter.FloatAsXml);
			break;
		case EdmExpressionKind.GuidConstant:
			WriteRequiredAttribute("Guid", ((IEdmGuidConstantExpression)expression).Value, EdmValueWriter.GuidAsXml);
			break;
		case EdmExpressionKind.IntegerConstant:
			WriteRequiredAttribute("Int", ((IEdmIntegerConstantExpression)expression).Value, EdmValueWriter.LongAsXml);
			break;
		case EdmExpressionKind.Path:
			WriteRequiredAttribute("Path", ((IEdmPathExpression)expression).PathSegments, PathAsXml);
			break;
		case EdmExpressionKind.PropertyPath:
			WriteRequiredAttribute("PropertyPath", ((IEdmPathExpression)expression).PathSegments, PathAsXml);
			break;
		case EdmExpressionKind.NavigationPropertyPath:
			WriteRequiredAttribute("NavigationPropertyPath", ((IEdmPathExpression)expression).PathSegments, PathAsXml);
			break;
		case EdmExpressionKind.StringConstant:
			WriteRequiredAttribute("String", ((IEdmStringConstantExpression)expression).Value, EdmValueWriter.StringAsXml);
			break;
		case EdmExpressionKind.DurationConstant:
			WriteRequiredAttribute("Duration", ((IEdmDurationConstantExpression)expression).Value, EdmValueWriter.DurationAsXml);
			break;
		case EdmExpressionKind.DateConstant:
			WriteRequiredAttribute("Date", ((IEdmDateConstantExpression)expression).Value, EdmValueWriter.DateAsXml);
			break;
		case EdmExpressionKind.TimeOfDayConstant:
			WriteRequiredAttribute("TimeOfDay", ((IEdmTimeOfDayConstantExpression)expression).Value, EdmValueWriter.TimeOfDayAsXml);
			break;
		case EdmExpressionKind.Null:
		case EdmExpressionKind.Record:
		case EdmExpressionKind.Collection:
		case EdmExpressionKind.If:
		case EdmExpressionKind.Cast:
		case EdmExpressionKind.IsType:
		case EdmExpressionKind.FunctionApplication:
		case EdmExpressionKind.LabeledExpressionReference:
		case EdmExpressionKind.Labeled:
			break;
		}
	}

	internal void WriteVocabularyAnnotationElementHeader(IEdmVocabularyAnnotation annotation, bool isInline)
	{
		xmlWriter.WriteStartElement("Annotation");
		WriteRequiredAttribute("Term", annotation.Term, TermAsXml);
		WriteOptionalAttribute("Qualifier", annotation.Qualifier, EdmValueWriter.StringAsXml);
		if (isInline)
		{
			WriteInlineExpression(annotation.Value);
		}
	}

	internal void WritePropertyValueElementHeader(IEdmPropertyValueBinding value, bool isInline)
	{
		xmlWriter.WriteStartElement("PropertyValue");
		WriteRequiredAttribute("Property", value.BoundProperty.Name, EdmValueWriter.StringAsXml);
		if (isInline)
		{
			WriteInlineExpression(value.Value);
		}
	}

	internal void WriteRecordExpressionElementHeader(IEdmRecordExpression expression)
	{
		xmlWriter.WriteStartElement("Record");
		WriteOptionalAttribute("Type", expression.DeclaredType, TypeReferenceAsXml);
	}

	internal void WritePropertyConstructorElementHeader(IEdmPropertyConstructor constructor, bool isInline)
	{
		xmlWriter.WriteStartElement("PropertyValue");
		WriteRequiredAttribute("Property", constructor.Name, EdmValueWriter.StringAsXml);
		if (isInline)
		{
			WriteInlineExpression(constructor.Value);
		}
	}

	internal void WriteStringConstantExpressionElement(IEdmStringConstantExpression expression)
	{
		xmlWriter.WriteStartElement("String");
		xmlWriter.WriteString(EdmValueWriter.StringAsXml(expression.Value));
		WriteEndElement();
	}

	internal void WriteBinaryConstantExpressionElement(IEdmBinaryConstantExpression expression)
	{
		xmlWriter.WriteStartElement("Binary");
		xmlWriter.WriteString(EdmValueWriter.BinaryAsXml(expression.Value));
		WriteEndElement();
	}

	internal void WriteBooleanConstantExpressionElement(IEdmBooleanConstantExpression expression)
	{
		xmlWriter.WriteStartElement("Bool");
		xmlWriter.WriteString(EdmValueWriter.BooleanAsXml(expression.Value));
		WriteEndElement();
	}

	internal void WriteNullConstantExpressionElement(IEdmNullExpression expression)
	{
		xmlWriter.WriteStartElement("Null");
		WriteEndElement();
	}

	internal void WriteDateConstantExpressionElement(IEdmDateConstantExpression expression)
	{
		xmlWriter.WriteStartElement("Date");
		xmlWriter.WriteString(EdmValueWriter.DateAsXml(expression.Value));
		WriteEndElement();
	}

	internal void WriteDateTimeOffsetConstantExpressionElement(IEdmDateTimeOffsetConstantExpression expression)
	{
		xmlWriter.WriteStartElement("DateTimeOffset");
		xmlWriter.WriteString(EdmValueWriter.DateTimeOffsetAsXml(expression.Value));
		WriteEndElement();
	}

	internal void WriteDurationConstantExpressionElement(IEdmDurationConstantExpression expression)
	{
		xmlWriter.WriteStartElement("Duration");
		xmlWriter.WriteString(EdmValueWriter.DurationAsXml(expression.Value));
		WriteEndElement();
	}

	internal void WriteDecimalConstantExpressionElement(IEdmDecimalConstantExpression expression)
	{
		xmlWriter.WriteStartElement("Decimal");
		xmlWriter.WriteString(EdmValueWriter.DecimalAsXml(expression.Value));
		WriteEndElement();
	}

	internal void WriteFloatingConstantExpressionElement(IEdmFloatingConstantExpression expression)
	{
		xmlWriter.WriteStartElement("Float");
		xmlWriter.WriteString(EdmValueWriter.FloatAsXml(expression.Value));
		WriteEndElement();
	}

	internal void WriteFunctionApplicationElementHeader(IEdmApplyExpression expression)
	{
		xmlWriter.WriteStartElement("Apply");
		WriteRequiredAttribute("Function", expression.AppliedFunction, FunctionAsXml);
	}

	internal void WriteGuidConstantExpressionElement(IEdmGuidConstantExpression expression)
	{
		xmlWriter.WriteStartElement("Guid");
		xmlWriter.WriteString(EdmValueWriter.GuidAsXml(expression.Value));
		WriteEndElement();
	}

	internal void WriteIntegerConstantExpressionElement(IEdmIntegerConstantExpression expression)
	{
		xmlWriter.WriteStartElement("Int");
		xmlWriter.WriteString(EdmValueWriter.LongAsXml(expression.Value));
		WriteEndElement();
	}

	internal void WritePathExpressionElement(IEdmPathExpression expression)
	{
		xmlWriter.WriteStartElement("Path");
		xmlWriter.WriteString(PathAsXml(expression.PathSegments));
		WriteEndElement();
	}

	internal void WritePropertyPathExpressionElement(IEdmPathExpression expression)
	{
		xmlWriter.WriteStartElement("PropertyPath");
		xmlWriter.WriteString(PathAsXml(expression.PathSegments));
		WriteEndElement();
	}

	internal void WriteNavigationPropertyPathExpressionElement(IEdmPathExpression expression)
	{
		xmlWriter.WriteStartElement("NavigationPropertyPath");
		xmlWriter.WriteString(PathAsXml(expression.PathSegments));
		WriteEndElement();
	}

	internal void WriteIfExpressionElementHeader(IEdmIfExpression expression)
	{
		xmlWriter.WriteStartElement("If");
	}

	internal void WriteCollectionExpressionElementHeader(IEdmCollectionExpression expression)
	{
		xmlWriter.WriteStartElement("Collection");
	}

	internal void WriteLabeledElementHeader(IEdmLabeledExpression labeledElement)
	{
		xmlWriter.WriteStartElement("LabeledElement");
		WriteRequiredAttribute("Name", labeledElement.Name, EdmValueWriter.StringAsXml);
	}

	internal void WriteTimeOfDayConstantExpressionElement(IEdmTimeOfDayConstantExpression expression)
	{
		xmlWriter.WriteStartElement("TimeOfDay");
		xmlWriter.WriteString(EdmValueWriter.TimeOfDayAsXml(expression.Value));
		WriteEndElement();
	}

	internal void WriteIsTypeExpressionElementHeader(IEdmIsTypeExpression expression, bool inlineType)
	{
		xmlWriter.WriteStartElement("IsType");
		if (inlineType)
		{
			WriteRequiredAttribute("Type", expression.Type, TypeReferenceAsXml);
		}
	}

	internal void WriteCastExpressionElementHeader(IEdmCastExpression expression, bool inlineType)
	{
		xmlWriter.WriteStartElement("Cast");
		if (inlineType)
		{
			WriteRequiredAttribute("Type", expression.Type, TypeReferenceAsXml);
		}
	}

	internal void WriteEnumMemberExpressionElement(IEdmEnumMemberExpression expression)
	{
		xmlWriter.WriteStartElement("EnumMember");
		xmlWriter.WriteString(EnumMemberAsXml(expression.EnumMembers));
		WriteEndElement();
	}

	internal void WriteTypeDefinitionElementHeader(IEdmTypeDefinition typeDefinition)
	{
		xmlWriter.WriteStartElement("TypeDefinition");
		WriteRequiredAttribute("Name", typeDefinition.Name, EdmValueWriter.StringAsXml);
		WriteRequiredAttribute("UnderlyingType", typeDefinition.UnderlyingType, TypeDefinitionAsXml);
	}

	internal void WriteEndElement()
	{
		xmlWriter.WriteEndElement();
	}

	internal void WriteOptionalAttribute<T>(string attribute, T value, T defaultValue, Func<T, string> toXml)
	{
		if (!value.Equals(defaultValue))
		{
			xmlWriter.WriteAttributeString(attribute, toXml(value));
		}
	}

	internal void WriteOptionalAttribute<T>(string attribute, T value, Func<T, string> toXml)
	{
		if (value != null)
		{
			xmlWriter.WriteAttributeString(attribute, toXml(value));
		}
	}

	internal void WriteRequiredAttribute<T>(string attribute, T value, Func<T, string> toXml)
	{
		xmlWriter.WriteAttributeString(attribute, toXml(value));
	}

	private void WriteOperationElementAttributes(IEdmOperation operation)
	{
		WriteRequiredAttribute("Name", operation.Name, EdmValueWriter.StringAsXml);
		if (operation.IsBound)
		{
			WriteOptionalAttribute("IsBound", operation.IsBound, EdmValueWriter.BooleanAsXml);
		}
		if (operation.EntitySetPath != null)
		{
			WriteOptionalAttribute("EntitySetPath", operation.EntitySetPath.PathSegments, PathAsXml);
		}
	}

	private void WriteNavigationPropertyBinding(IEdmNavigationPropertyBinding binding)
	{
		xmlWriter.WriteStartElement("NavigationPropertyBinding");
		WriteRequiredAttribute("Path", binding.Path.Path, EdmValueWriter.StringAsXml);
		WriteRequiredAttribute("Target", binding.Target.Name, EdmValueWriter.StringAsXml);
		xmlWriter.WriteEndElement();
	}

	private static string EnumMemberAsXml(IEnumerable<IEdmEnumMember> members)
	{
		string text = members.First().DeclaringType.FullName();
		List<string> list = new List<string>();
		foreach (IEdmEnumMember member in members)
		{
			list.Add(text + "/" + member.Name);
		}
		return string.Join(" ", list.ToArray());
	}

	private static string SridAsXml(int? i)
	{
		if (!i.HasValue)
		{
			return "Variable";
		}
		return Convert.ToString(i.Value, CultureInfo.InvariantCulture);
	}

	private static string ScaleAsXml(int? i)
	{
		if (!i.HasValue)
		{
			return "Variable";
		}
		return Convert.ToString(i.Value, CultureInfo.InvariantCulture);
	}

	private static string GetCsdlNamespace(Version edmVersion)
	{
		if (CsdlConstants.SupportedVersions.TryGetValue(edmVersion, out var value))
		{
			return value[0];
		}
		throw new InvalidOperationException(Strings.Serializer_UnknownEdmVersion);
	}

	private void WriteOperationImportAttributes(IEdmOperationImport operationImport, string operationAttributeName)
	{
		WriteRequiredAttribute("Name", operationImport.Name, EdmValueWriter.StringAsXml);
		WriteRequiredAttribute(operationAttributeName, operationImport.Operation.FullName(), EdmValueWriter.StringAsXml);
		if (operationImport.EntitySet != null)
		{
			if (!(operationImport.EntitySet is IEdmPathExpression edmPathExpression))
			{
				throw new InvalidOperationException(Strings.EdmModel_Validator_Semantic_OperationImportEntitySetExpressionIsInvalid(operationImport.Name));
			}
			WriteOptionalAttribute("EntitySet", edmPathExpression.PathSegments, PathAsXml);
		}
	}

	private string SerializationName(IEdmSchemaElement element)
	{
		if (namespaceAliasMappings != null && namespaceAliasMappings.TryGetValue(element.Namespace, out var value))
		{
			return value + "." + element.Name;
		}
		return element.FullName();
	}

	private string TypeReferenceAsXml(IEdmTypeReference type)
	{
		if (type.IsCollection())
		{
			IEdmCollectionTypeReference type2 = type.AsCollection();
			return "Collection(" + SerializationName((IEdmSchemaElement)type2.ElementType().Definition) + ")";
		}
		if (type.IsEntityReference())
		{
			return "Ref(" + SerializationName(type.AsEntityReference().EntityReferenceDefinition().EntityType) + ")";
		}
		return SerializationName((IEdmSchemaElement)type.Definition);
	}

	private string TypeDefinitionAsXml(IEdmSchemaType type)
	{
		return SerializationName(type);
	}

	private string FunctionAsXml(IEdmOperation operation)
	{
		return SerializationName(operation);
	}

	private string TermAsXml(IEdmTerm term)
	{
		if (term == null)
		{
			return string.Empty;
		}
		return SerializationName(term);
	}
}
