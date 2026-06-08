using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using Microsoft.OData.Edm.Csdl.Parsing.Ast;
using Microsoft.OData.Edm.Validation;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm.Csdl.CsdlSemantics;

[DebuggerDisplay("CsdlSemanticsModel({string.Join(\",\", DeclaredNamespaces)})")]
internal class CsdlSemanticsModel : EdmModelBase, IEdmCheckable
{
	private readonly CsdlSemanticsModel mainEdmModel;

	private readonly CsdlModel astModel;

	private readonly List<CsdlSemanticsSchema> schemata = new List<CsdlSemanticsSchema>();

	private readonly Dictionary<string, List<CsdlSemanticsAnnotations>> outOfLineAnnotations = new Dictionary<string, List<CsdlSemanticsAnnotations>>();

	private readonly Dictionary<CsdlAnnotation, CsdlSemanticsVocabularyAnnotation> wrappedAnnotations = new Dictionary<CsdlAnnotation, CsdlSemanticsVocabularyAnnotation>();

	private readonly Dictionary<string, List<IEdmStructuredType>> derivedTypeMappings = new Dictionary<string, List<IEdmStructuredType>>();

	public override IEnumerable<IEdmSchemaElement> SchemaElements
	{
		get
		{
			foreach (CsdlSemanticsSchema schema in schemata)
			{
				foreach (IEdmSchemaType type in schema.Types)
				{
					yield return type;
				}
				foreach (IEdmOperation operation in schema.Operations)
				{
					yield return operation;
				}
				foreach (IEdmTerm term in schema.Terms)
				{
					yield return term;
				}
				foreach (IEdmEntityContainer entityContainer in schema.EntityContainers)
				{
					yield return entityContainer;
				}
			}
		}
	}

	public override IEnumerable<string> DeclaredNamespaces => schemata.Select((CsdlSemanticsSchema s) => s.Namespace);

	public override IEnumerable<IEdmVocabularyAnnotation> VocabularyAnnotations
	{
		get
		{
			List<IEdmVocabularyAnnotation> list = new List<IEdmVocabularyAnnotation>();
			foreach (CsdlSemanticsSchema schematum in schemata)
			{
				foreach (CsdlAnnotations outOfLineAnnotation in ((CsdlSchema)schematum.Element).OutOfLineAnnotations)
				{
					CsdlSemanticsAnnotations annotationsContext = new CsdlSemanticsAnnotations(schematum, outOfLineAnnotation);
					foreach (CsdlAnnotation annotation in outOfLineAnnotation.Annotations)
					{
						IEdmVocabularyAnnotation edmVocabularyAnnotation = WrapVocabularyAnnotation(annotation, schematum, null, annotationsContext, outOfLineAnnotation.Qualifier);
						edmVocabularyAnnotation.SetSerializationLocation(this, EdmVocabularyAnnotationSerializationLocation.OutOfLine);
						edmVocabularyAnnotation.SetSchemaNamespace(this, schematum.Namespace);
						list.Add(edmVocabularyAnnotation);
					}
				}
			}
			foreach (IEdmSchemaElement schemaElement in SchemaElements)
			{
				list.AddRange(((CsdlSemanticsElement)schemaElement).InlineVocabularyAnnotations);
				if (schemaElement is CsdlSemanticsStructuredTypeDefinition csdlSemanticsStructuredTypeDefinition)
				{
					foreach (IEdmProperty declaredProperty in csdlSemanticsStructuredTypeDefinition.DeclaredProperties)
					{
						list.AddRange(((CsdlSemanticsElement)declaredProperty).InlineVocabularyAnnotations);
					}
				}
				if (schemaElement is CsdlSemanticsOperation csdlSemanticsOperation)
				{
					foreach (IEdmOperationParameter parameter in csdlSemanticsOperation.Parameters)
					{
						list.AddRange(((CsdlSemanticsElement)parameter).InlineVocabularyAnnotations);
					}
				}
				if (schemaElement is CsdlSemanticsEntityContainer csdlSemanticsEntityContainer)
				{
					foreach (IEdmEntityContainerElement element in csdlSemanticsEntityContainer.Elements)
					{
						list.AddRange(((CsdlSemanticsElement)element).InlineVocabularyAnnotations);
					}
				}
				if (!(schemaElement is CsdlSemanticsEnumTypeDefinition csdlSemanticsEnumTypeDefinition))
				{
					continue;
				}
				foreach (IEdmEnumMember member in csdlSemanticsEnumTypeDefinition.Members)
				{
					list.AddRange(((CsdlSemanticsElement)member).InlineVocabularyAnnotations);
				}
			}
			return list;
		}
	}

	public IEnumerable<EdmError> Errors
	{
		get
		{
			List<EdmError> list = new List<EdmError>();
			HashSetInternal<string> hashSetInternal = new HashSetInternal<string>();
			VersioningList<string> usedNamespacesHavingAlias = this.GetUsedNamespacesHavingAlias();
			VersioningDictionary<string, string> namespaceAliases = this.GetNamespaceAliases();
			if (usedNamespacesHavingAlias != null && namespaceAliases != null)
			{
				foreach (string item in usedNamespacesHavingAlias)
				{
					if (namespaceAliases.TryGetValue(item, out var value) && !hashSetInternal.Add(value))
					{
						list.Add(new EdmError(this.Location(), EdmErrorCode.DuplicateAlias, Strings.CsdlSemantics_DuplicateAlias(item, value)));
					}
				}
			}
			foreach (CsdlSemanticsSchema schematum in schemata)
			{
				list.AddRange(schematum.Errors());
			}
			return list;
		}
	}

	internal CsdlSemanticsModel MainModel => mainEdmModel;

	public CsdlSemanticsModel(CsdlModel astModel, IEdmDirectValueAnnotationsManager annotationsManager, IEnumerable<IEdmModel> referencedModels)
		: base(referencedModels, annotationsManager)
	{
		this.astModel = astModel;
		this.SetEdmReferences(astModel.CurrentModelReferences);
		foreach (CsdlSchema schematum in this.astModel.Schemata)
		{
			AddSchema(schematum);
		}
	}

	public CsdlSemanticsModel(CsdlModel mainCsdlModel, IEdmDirectValueAnnotationsManager annotationsManager, IEnumerable<CsdlModel> referencedCsdlModels)
		: base(Enumerable.Empty<IEdmModel>(), annotationsManager)
	{
		astModel = mainCsdlModel;
		this.SetEdmReferences(astModel.CurrentModelReferences);
		foreach (CsdlModel referencedCsdlModel in referencedCsdlModels)
		{
			AddReferencedModel(new CsdlSemanticsModel(referencedCsdlModel, base.DirectValueAnnotationsManager, this));
		}
		foreach (IEdmInclude item in mainCsdlModel.CurrentModelReferences.SelectMany((IEdmReference s) => s.Includes))
		{
			this.SetNamespaceAlias(item.Namespace, item.Alias);
		}
		foreach (CsdlSchema schematum in astModel.Schemata)
		{
			AddSchema(schematum);
		}
	}

	private CsdlSemanticsModel(CsdlModel referencedCsdlModel, IEdmDirectValueAnnotationsManager annotationsManager, CsdlSemanticsModel mainCsdlSemanticsModel)
		: base(Enumerable.Empty<IEdmModel>(), annotationsManager)
	{
		mainEdmModel = mainCsdlSemanticsModel;
		astModel = referencedCsdlModel;
		this.SetEdmReferences(referencedCsdlModel.CurrentModelReferences);
		foreach (IEdmInclude item in referencedCsdlModel.ParentModelReferences.SelectMany((IEdmReference s) => s.Includes))
		{
			string includeNs = item.Namespace;
			referencedCsdlModel.Schemata.Any((CsdlSchema s) => s.Namespace == includeNs);
		}
		foreach (IEdmInclude item2 in referencedCsdlModel.CurrentModelReferences.SelectMany((IEdmReference s) => s.Includes))
		{
			this.SetNamespaceAlias(item2.Namespace, item2.Alias);
		}
		foreach (CsdlSchema schematum in referencedCsdlModel.Schemata)
		{
			string schemaNamespace = schematum.Namespace;
			IEdmInclude edmInclude = referencedCsdlModel.ParentModelReferences.SelectMany((IEdmReference s) => s.Includes).FirstOrDefault((IEdmInclude s) => s.Namespace == schemaNamespace);
			if (edmInclude != null)
			{
				AddSchema(schematum, addAnnotations: false);
			}
		}
	}

	public override IEnumerable<IEdmVocabularyAnnotation> FindDeclaredVocabularyAnnotations(IEdmVocabularyAnnotatable element)
	{
		IEnumerable<IEdmVocabularyAnnotation> enumerable = ((element is CsdlSemanticsElement csdlSemanticsElement && csdlSemanticsElement.Model == this) ? csdlSemanticsElement.InlineVocabularyAnnotations : Enumerable.Empty<IEdmVocabularyAnnotation>());
		string text = EdmUtil.FullyQualifiedName(element);
		if (text != null && outOfLineAnnotations.TryGetValue(text, out var value))
		{
			List<IEdmVocabularyAnnotation> list = new List<IEdmVocabularyAnnotation>();
			foreach (CsdlSemanticsAnnotations item in value)
			{
				foreach (CsdlAnnotation annotation in item.Annotations.Annotations)
				{
					list.Add(WrapVocabularyAnnotation(annotation, item.Context, null, item, item.Annotations.Qualifier));
				}
			}
			return enumerable.Concat(list);
		}
		return enumerable;
	}

	public override IEnumerable<IEdmStructuredType> FindDirectlyDerivedTypes(IEdmStructuredType baseType)
	{
		List<IEdmStructuredType> list = new List<IEdmStructuredType>();
		if (derivedTypeMappings.TryGetValue(((IEdmSchemaType)baseType).Name, out var value))
		{
			list.AddRange(value.Where((IEdmStructuredType t) => t.BaseType == baseType));
		}
		foreach (IEdmModel referencedModel in base.ReferencedModels)
		{
			list.AddRange(referencedModel.FindDirectlyDerivedTypes(baseType));
		}
		return list;
	}

	public string ReplaceAlias(string name)
	{
		VersioningDictionary<string, string> mappings = this.GetNamespaceAliases();
		VersioningList<string> usedNamespacesHavingAlias = this.GetUsedNamespacesHavingAlias();
		if (usedNamespacesHavingAlias != null && mappings != null && name.Contains("."))
		{
			string typeAlias = name.Split('.').First();
			string value;
			string text = usedNamespacesHavingAlias.FirstOrDefault((string n) => mappings.TryGetValue(n, out value) && value == typeAlias);
			if (text == null)
			{
				return null;
			}
			return string.Format(CultureInfo.InvariantCulture, "{0}.{1}", new object[2]
			{
				text,
				name.Substring(typeAlias.Length + 1)
			});
		}
		return null;
	}

	internal void AddToReferencedModels(IEnumerable<IEdmModel> models)
	{
		foreach (IEdmModel model in models)
		{
			AddReferencedModel(model);
		}
	}

	internal static IEdmExpression WrapExpression(CsdlExpressionBase expression, IEdmEntityType bindingContext, CsdlSemanticsSchema schema)
	{
		if (expression != null)
		{
			switch (expression.ExpressionKind)
			{
			case EdmExpressionKind.Cast:
				return new CsdlSemanticsCastExpression((CsdlCastExpression)expression, bindingContext, schema);
			case EdmExpressionKind.BinaryConstant:
				return new CsdlSemanticsBinaryConstantExpression((CsdlConstantExpression)expression, schema);
			case EdmExpressionKind.BooleanConstant:
				return new CsdlSemanticsBooleanConstantExpression((CsdlConstantExpression)expression, schema);
			case EdmExpressionKind.Collection:
				return new CsdlSemanticsCollectionExpression((CsdlCollectionExpression)expression, bindingContext, schema);
			case EdmExpressionKind.DateTimeOffsetConstant:
				return new CsdlSemanticsDateTimeOffsetConstantExpression((CsdlConstantExpression)expression, schema);
			case EdmExpressionKind.DecimalConstant:
				return new CsdlSemanticsDecimalConstantExpression((CsdlConstantExpression)expression, schema);
			case EdmExpressionKind.EnumMember:
				return new CsdlSemanticsEnumMemberExpression((CsdlEnumMemberExpression)expression, bindingContext, schema);
			case EdmExpressionKind.FloatingConstant:
				return new CsdlSemanticsFloatingConstantExpression((CsdlConstantExpression)expression, schema);
			case EdmExpressionKind.Null:
				return new CsdlSemanticsNullExpression((CsdlConstantExpression)expression, schema);
			case EdmExpressionKind.FunctionApplication:
				return new CsdlSemanticsApplyExpression((CsdlApplyExpression)expression, bindingContext, schema);
			case EdmExpressionKind.GuidConstant:
				return new CsdlSemanticsGuidConstantExpression((CsdlConstantExpression)expression, schema);
			case EdmExpressionKind.If:
				return new CsdlSemanticsIfExpression((CsdlIfExpression)expression, bindingContext, schema);
			case EdmExpressionKind.IntegerConstant:
				return new CsdlSemanticsIntConstantExpression((CsdlConstantExpression)expression, schema);
			case EdmExpressionKind.IsType:
				return new CsdlSemanticsIsTypeExpression((CsdlIsTypeExpression)expression, bindingContext, schema);
			case EdmExpressionKind.LabeledExpressionReference:
				return new CsdlSemanticsLabeledExpressionReferenceExpression((CsdlLabeledExpressionReferenceExpression)expression, bindingContext, schema);
			case EdmExpressionKind.Labeled:
				return schema.WrapLabeledElement((CsdlLabeledExpression)expression, bindingContext);
			case EdmExpressionKind.Path:
				return new CsdlSemanticsPathExpression((CsdlPathExpression)expression, bindingContext, schema);
			case EdmExpressionKind.PropertyPath:
				return new CsdlSemanticsPropertyPathExpression((CsdlPropertyPathExpression)expression, bindingContext, schema);
			case EdmExpressionKind.NavigationPropertyPath:
				return new CsdlSemanticsNavigationPropertyPathExpression((CsdlNavigationPropertyPathExpression)expression, bindingContext, schema);
			case EdmExpressionKind.Record:
				return new CsdlSemanticsRecordExpression((CsdlRecordExpression)expression, bindingContext, schema);
			case EdmExpressionKind.StringConstant:
				return new CsdlSemanticsStringConstantExpression((CsdlConstantExpression)expression, schema);
			case EdmExpressionKind.DurationConstant:
				return new CsdlSemanticsDurationConstantExpression((CsdlConstantExpression)expression, schema);
			case EdmExpressionKind.DateConstant:
				return new CsdlSemanticsDateConstantExpression((CsdlConstantExpression)expression, schema);
			case EdmExpressionKind.TimeOfDayConstant:
				return new CsdlSemanticsTimeOfDayConstantExpression((CsdlConstantExpression)expression, schema);
			}
		}
		return null;
	}

	internal static IEdmTypeReference WrapTypeReference(CsdlSemanticsSchema schema, CsdlTypeReference type)
	{
		if (type is CsdlNamedTypeReference csdlNamedTypeReference)
		{
			if (csdlNamedTypeReference is CsdlPrimitiveTypeReference csdlPrimitiveTypeReference)
			{
				switch (csdlPrimitiveTypeReference.Kind)
				{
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
					return new CsdlSemanticsPrimitiveTypeReference(schema, csdlPrimitiveTypeReference);
				case EdmPrimitiveTypeKind.Binary:
					return new CsdlSemanticsBinaryTypeReference(schema, (CsdlBinaryTypeReference)csdlPrimitiveTypeReference);
				case EdmPrimitiveTypeKind.DateTimeOffset:
				case EdmPrimitiveTypeKind.Duration:
				case EdmPrimitiveTypeKind.TimeOfDay:
					return new CsdlSemanticsTemporalTypeReference(schema, (CsdlTemporalTypeReference)csdlPrimitiveTypeReference);
				case EdmPrimitiveTypeKind.Decimal:
					return new CsdlSemanticsDecimalTypeReference(schema, (CsdlDecimalTypeReference)csdlPrimitiveTypeReference);
				case EdmPrimitiveTypeKind.String:
					return new CsdlSemanticsStringTypeReference(schema, (CsdlStringTypeReference)csdlPrimitiveTypeReference);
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
					return new CsdlSemanticsSpatialTypeReference(schema, (CsdlSpatialTypeReference)csdlPrimitiveTypeReference);
				}
			}
			else
			{
				if (csdlNamedTypeReference is CsdlUntypedTypeReference reference)
				{
					return new CsdlSemanticsUntypedTypeReference(schema, reference);
				}
				if (schema.FindType(csdlNamedTypeReference.FullName) is IEdmTypeDefinition)
				{
					return new CsdlSemanticsTypeDefinitionReference(schema, csdlNamedTypeReference);
				}
			}
			return new CsdlSemanticsNamedTypeReference(schema, csdlNamedTypeReference);
		}
		if (type is CsdlExpressionTypeReference csdlExpressionTypeReference)
		{
			if (csdlExpressionTypeReference.TypeExpression is CsdlCollectionType collection)
			{
				return new CsdlSemanticsCollectionTypeExpression(csdlExpressionTypeReference, new CsdlSemanticsCollectionTypeDefinition(schema, collection));
			}
			if (csdlExpressionTypeReference.TypeExpression is CsdlEntityReferenceType entityTypeReference)
			{
				return new CsdlSemanticsEntityReferenceTypeExpression(csdlExpressionTypeReference, new CsdlSemanticsEntityReferenceTypeDefinition(schema, entityTypeReference));
			}
		}
		return null;
	}

	internal IEnumerable<IEdmVocabularyAnnotation> WrapInlineVocabularyAnnotations(CsdlSemanticsElement element, CsdlSemanticsSchema schema)
	{
		if (element is IEdmVocabularyAnnotatable targetContext)
		{
			IEnumerable<CsdlAnnotation> vocabularyAnnotations = element.Element.VocabularyAnnotations;
			if (vocabularyAnnotations.FirstOrDefault() != null)
			{
				List<IEdmVocabularyAnnotation> list = new List<IEdmVocabularyAnnotation>();
				{
					foreach (CsdlAnnotation item in vocabularyAnnotations)
					{
						IEdmVocabularyAnnotation edmVocabularyAnnotation = WrapVocabularyAnnotation(item, schema, targetContext, null, item.Qualifier);
						edmVocabularyAnnotation.SetSerializationLocation(this, EdmVocabularyAnnotationSerializationLocation.Inline);
						list.Add(edmVocabularyAnnotation);
					}
					return list;
				}
			}
		}
		return Enumerable.Empty<IEdmVocabularyAnnotation>();
	}

	private IEdmVocabularyAnnotation WrapVocabularyAnnotation(CsdlAnnotation annotation, CsdlSemanticsSchema schema, IEdmVocabularyAnnotatable targetContext, CsdlSemanticsAnnotations annotationsContext, string qualifier)
	{
		return EdmUtil.DictionaryGetOrUpdate(wrappedAnnotations, annotation, (CsdlAnnotation ann) => new CsdlSemanticsVocabularyAnnotation(schema, targetContext, annotationsContext, ann, qualifier));
	}

	private void AddSchema(CsdlSchema schema)
	{
		AddSchema(schema, addAnnotations: true);
	}

	private void AddSchema(CsdlSchema schema, bool addAnnotations)
	{
		CsdlSemanticsSchema csdlSemanticsSchema = new CsdlSemanticsSchema(this, schema);
		schemata.Add(csdlSemanticsSchema);
		foreach (IEdmSchemaType type in csdlSemanticsSchema.Types)
		{
			if (type is CsdlSemanticsStructuredTypeDefinition csdlSemanticsStructuredTypeDefinition)
			{
				string baseTypeName = ((CsdlNamedStructuredType)csdlSemanticsStructuredTypeDefinition.Element).BaseTypeName;
				if (baseTypeName != null)
				{
					EdmUtil.TryGetNamespaceNameFromQualifiedName(baseTypeName, out var _, out var name);
					if (name != null)
					{
						if (!derivedTypeMappings.TryGetValue(name, out var value))
						{
							value = new List<IEdmStructuredType>();
							derivedTypeMappings[name] = value;
						}
						value.Add(csdlSemanticsStructuredTypeDefinition);
					}
				}
			}
			RegisterElement(type);
		}
		foreach (IEdmOperation operation in csdlSemanticsSchema.Operations)
		{
			RegisterElement(operation);
		}
		foreach (IEdmTerm term in csdlSemanticsSchema.Terms)
		{
			RegisterElement(term);
		}
		foreach (IEdmEntityContainer entityContainer in csdlSemanticsSchema.EntityContainers)
		{
			RegisterElement(entityContainer);
		}
		if (!string.IsNullOrEmpty(schema.Alias))
		{
			this.SetNamespaceAlias(schema.Namespace, schema.Alias);
		}
		if (addAnnotations)
		{
			foreach (CsdlAnnotations outOfLineAnnotation in schema.OutOfLineAnnotations)
			{
				string text = outOfLineAnnotation.Target;
				string text2 = ReplaceAlias(text);
				if (text2 != null)
				{
					text = text2;
				}
				if (!outOfLineAnnotations.TryGetValue(text, out var value2))
				{
					value2 = new List<CsdlSemanticsAnnotations>();
					outOfLineAnnotations[text] = value2;
				}
				value2.Add(new CsdlSemanticsAnnotations(csdlSemanticsSchema, outOfLineAnnotation));
			}
		}
		Version edmVersion = this.GetEdmVersion();
		if (edmVersion == null || edmVersion < schema.Version)
		{
			this.SetEdmVersion(schema.Version);
		}
	}
}
