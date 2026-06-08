using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Web.Http;
using System.Web.OData.Properties;
using System.Web.OData.Query;
using Microsoft.OData.Edm;
using Microsoft.OData.Edm.Validation;

namespace System.Web.OData.Builder;

internal static class EdmModelHelperMethods
{
	public static IEdmModel BuildEdmModel(ODataModelBuilder builder)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		if (builder == null)
		{
			throw Error.ArgumentNull("builder");
		}
		EdmModel val = new EdmModel();
		EdmEntityContainer val2 = new EdmEntityContainer(builder.Namespace, builder.ContainerName);
		IEnumerable<IEdmTypeConfiguration> configurations = ((IEnumerable<IEdmTypeConfiguration>)builder.StructuralTypes).Concat((IEnumerable<IEdmTypeConfiguration>)builder.EnumTypes);
		EdmTypeMap typesAndProperties = EdmTypeBuilder.GetTypesAndProperties(configurations);
		Dictionary<Type, IEdmType> edmTypeMap = val.AddTypes(typesAndProperties);
		NavigationSourceAndAnnotations[] array = val2.AddEntitySetAndAnnotations(builder, edmTypeMap);
		NavigationSourceAndAnnotations[] second = val2.AddSingletonAndAnnotations(builder, edmTypeMap);
		IEnumerable<NavigationSourceAndAnnotations> navigationSourceAndAnnotations = array.Concat(second);
		IDictionary<string, EdmNavigationSource> navigationSourceMap = val.GetNavigationSourceMap(typesAndProperties, navigationSourceAndAnnotations);
		val.AddCoreVocabularyAnnotations(array, typesAndProperties);
		val.AddCapabilitiesVocabularyAnnotations(array, typesAndProperties);
		val.AddOperations(builder.Operations, val2, edmTypeMap, navigationSourceMap);
		val.AddElement((IEdmSchemaElement)(object)val2);
		ExtensionMethods.SetAnnotationValue<BindableOperationFinder>((IEdmModel)(object)val, (IEdmElement)(object)val, new BindableOperationFinder((IEdmModel)(object)val));
		return (IEdmModel)(object)val;
	}

	private static void AddTypes(this EdmModel model, Dictionary<Type, IEdmType> types)
	{
		foreach (IEdmType value in types.Values)
		{
			model.AddType(value);
		}
	}

	private static NavigationSourceAndAnnotations[] AddEntitySetAndAnnotations(this EdmEntityContainer container, ODataModelBuilder builder, Dictionary<Type, IEdmType> edmTypeMap)
	{
		IEnumerable<EntitySetConfiguration> entitySets = builder.EntitySets;
		IEnumerable<Tuple<EdmEntitySet, EntitySetConfiguration>> source = AddEntitySets(entitySets, container, edmTypeMap);
		return source.Select((Tuple<EdmEntitySet, EntitySetConfiguration> e) => new NavigationSourceAndAnnotations
		{
			NavigationSource = (EdmNavigationSource)(object)e.Item1,
			Configuration = e.Item2,
			LinkBuilder = new NavigationSourceLinkBuilderAnnotation(e.Item2),
			Url = new NavigationSourceUrlAnnotation
			{
				Url = e.Item2.GetUrl()
			}
		}).ToArray();
	}

	private static NavigationSourceAndAnnotations[] AddSingletonAndAnnotations(this EdmEntityContainer container, ODataModelBuilder builder, Dictionary<Type, IEdmType> edmTypeMap)
	{
		IEnumerable<SingletonConfiguration> singletons = builder.Singletons;
		IEnumerable<Tuple<EdmSingleton, SingletonConfiguration>> source = AddSingletons(singletons, container, edmTypeMap);
		return source.Select((Tuple<EdmSingleton, SingletonConfiguration> e) => new NavigationSourceAndAnnotations
		{
			NavigationSource = (EdmNavigationSource)(object)e.Item1,
			Configuration = e.Item2,
			LinkBuilder = new NavigationSourceLinkBuilderAnnotation(e.Item2),
			Url = new NavigationSourceUrlAnnotation
			{
				Url = e.Item2.GetUrl()
			}
		}).ToArray();
	}

	private static IDictionary<string, EdmNavigationSource> GetNavigationSourceMap(this EdmModel model, EdmTypeMap edmMap, IEnumerable<NavigationSourceAndAnnotations> navigationSourceAndAnnotations)
	{
		Dictionary<string, EdmNavigationSource> dictionary = navigationSourceAndAnnotations.ToDictionary((NavigationSourceAndAnnotations e) => ((EdmNamedElement)e.NavigationSource).Name, (NavigationSourceAndAnnotations e) => e.NavigationSource);
		foreach (NavigationSourceAndAnnotations navigationSourceAndAnnotation in navigationSourceAndAnnotations)
		{
			EdmNavigationSource navigationSource = navigationSourceAndAnnotation.NavigationSource;
			ExtensionMethods.SetAnnotationValue<NavigationSourceUrlAnnotation>((IEdmModel)(object)model, (IEdmElement)(object)navigationSource, navigationSourceAndAnnotation.Url);
			((IEdmModel)(object)model).SetNavigationSourceLinkBuilder((IEdmNavigationSource)(object)navigationSource, navigationSourceAndAnnotation.LinkBuilder);
			AddNavigationBindings(edmMap, navigationSourceAndAnnotation.Configuration, navigationSource, navigationSourceAndAnnotation.LinkBuilder, dictionary);
		}
		return dictionary;
	}

	private static void AddNavigationBindings(EdmTypeMap edmMap, NavigationSourceConfiguration navigationSourceConfiguration, EdmNavigationSource navigationSource, NavigationSourceLinkBuilderAnnotation linkBuilder, Dictionary<string, EdmNavigationSource> edmNavigationSourceMap)
	{
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Expected O, but got Unknown
		foreach (NavigationPropertyBindingConfiguration binding in navigationSourceConfiguration.Bindings)
		{
			NavigationPropertyConfiguration navigationProperty = binding.NavigationProperty;
			bool containsTarget = navigationProperty.ContainsTarget;
			IEdmType val = edmMap.EdmTypes[navigationProperty.DeclaringType.ClrType];
			IEdmStructuredType val2 = (IEdmStructuredType)(object)((val is IEdmStructuredType) ? val : null);
			IEdmNavigationProperty val3 = ExtensionMethods.NavigationProperties(val2).Single((IEdmNavigationProperty np) => ((IEdmNamedElement)np).Name == navigationProperty.Name);
			string text = ConvertBindingPath(edmMap, binding);
			if (!containsTarget)
			{
				navigationSource.AddNavigationTarget(val3, (IEdmNavigationSource)(object)edmNavigationSourceMap[binding.TargetNavigationSource.Name], (IEdmPathExpression)new EdmPathExpression(text));
			}
			NavigationLinkBuilder navigationPropertyLink = navigationSourceConfiguration.GetNavigationPropertyLink(navigationProperty);
			if (navigationPropertyLink != null)
			{
				linkBuilder.AddNavigationPropertyLinkBuilder(val3, navigationPropertyLink);
			}
		}
	}

	private static string ConvertBindingPath(EdmTypeMap edmMap, NavigationPropertyBindingConfiguration binding)
	{
		IList<string> list = new List<string>();
		foreach (MemberInfo item in binding.Path)
		{
			Type type = item as Type;
			PropertyInfo propertyInfo = item as PropertyInfo;
			if (type != null)
			{
				IEdmType val = edmMap.EdmTypes[type];
				list.Add(ExtensionMethods.FullTypeName(val));
			}
			else if (propertyInfo != null)
			{
				list.Add(((IEdmNamedElement)edmMap.EdmProperties[propertyInfo]).Name);
			}
		}
		return string.Join("/", list);
	}

	private static void AddOperationParameters(EdmOperation operation, OperationConfiguration operationConfiguration, Dictionary<Type, IEdmType> edmTypeMap)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		foreach (ParameterConfiguration parameter in operationConfiguration.Parameters)
		{
			bool optionalParameter = parameter.OptionalParameter;
			IEdmTypeReference edmTypeReference = GetEdmTypeReference(edmTypeMap, parameter.TypeConfiguration, optionalParameter);
			IEdmOperationParameter val = (IEdmOperationParameter)new EdmOperationParameter((IEdmOperation)(object)operation, parameter.Name, edmTypeReference);
			operation.AddParameter(val);
		}
	}

	private static void AddOperationLinkBuilder(IEdmModel model, IEdmOperation operation, OperationConfiguration operationConfiguration)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Invalid comparison between Unknown and I4
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Invalid comparison between Unknown and I4
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Invalid comparison between Unknown and I4
		ActionConfiguration actionConfiguration = operationConfiguration as ActionConfiguration;
		IEdmAction val = (IEdmAction)(object)((operation is IEdmAction) ? operation : null);
		FunctionConfiguration functionConfiguration = operationConfiguration as FunctionConfiguration;
		IEdmFunction val2 = (IEdmFunction)(object)((operation is IEdmFunction) ? operation : null);
		if ((int)operationConfiguration.BindingParameter.TypeConfiguration.Kind == 2)
		{
			if (actionConfiguration != null && actionConfiguration.GetActionLink() != null && val != null)
			{
				model.SetOperationLinkBuilder((IEdmOperation)(object)val, new OperationLinkBuilder(actionConfiguration.GetActionLink(), actionConfiguration.FollowsConventions));
			}
			else if (functionConfiguration != null && functionConfiguration.GetFunctionLink() != null && val2 != null)
			{
				model.SetOperationLinkBuilder((IEdmOperation)(object)val2, new OperationLinkBuilder(functionConfiguration.GetFunctionLink(), functionConfiguration.FollowsConventions));
			}
		}
		else
		{
			if ((int)operationConfiguration.BindingParameter.TypeConfiguration.Kind != 4)
			{
				return;
			}
			CollectionTypeConfiguration collectionTypeConfiguration = (CollectionTypeConfiguration)operationConfiguration.BindingParameter.TypeConfiguration;
			if ((int)collectionTypeConfiguration.ElementType.Kind == 2)
			{
				if (actionConfiguration != null && actionConfiguration.GetFeedActionLink() != null && val != null)
				{
					model.SetOperationLinkBuilder((IEdmOperation)(object)val, new OperationLinkBuilder(actionConfiguration.GetFeedActionLink(), actionConfiguration.FollowsConventions));
				}
				else if (functionConfiguration != null && functionConfiguration.GetFeedFunctionLink() != null && val2 != null)
				{
					model.SetOperationLinkBuilder((IEdmOperation)(object)val2, new OperationLinkBuilder(functionConfiguration.GetFeedFunctionLink(), functionConfiguration.FollowsConventions));
				}
			}
		}
	}

	private static void ValidateOperationEntitySetPath(IEdmModel model, IEdmOperationImport operationImport, OperationConfiguration operationConfiguration)
	{
		IEdmOperationParameter val = default(IEdmOperationParameter);
		Dictionary<IEdmNavigationProperty, IEdmPathExpression> dictionary = default(Dictionary<IEdmNavigationProperty, IEdmPathExpression>);
		IEnumerable<EdmError> enumerable = default(IEnumerable<EdmError>);
		if (operationConfiguration.EntitySetPath != null && !ExtensionMethods.TryGetRelativeEntitySetPath(operationImport, model, ref val, ref dictionary, ref enumerable))
		{
			throw Error.InvalidOperation(SRResources.OperationHasInvalidEntitySetPath, string.Join("/", operationConfiguration.EntitySetPath), operationConfiguration.FullyQualifiedName);
		}
	}

	private static void AddOperations(this EdmModel model, IEnumerable<OperationConfiguration> configurations, EdmEntityContainer container, Dictionary<Type, IEdmType> edmTypeMap, IDictionary<string, EdmNavigationSource> edmNavigationSourceMap)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Expected O, but got Unknown
		ValidateActionOverload(configurations.OfType<ActionConfiguration>());
		foreach (OperationConfiguration configuration in configurations)
		{
			IEdmTypeReference edmTypeReference = GetEdmTypeReference(edmTypeMap, configuration.ReturnType, configuration.ReturnType != null && configuration.OptionalReturn);
			IEdmExpression edmEntitySetExpression = GetEdmEntitySetExpression(edmNavigationSourceMap, configuration);
			IEdmPathExpression pathExpression = (IEdmPathExpression)((configuration.EntitySetPath == null) ? ((EdmPathExpression)null) : new EdmPathExpression(configuration.EntitySetPath));
			EdmOperationImport val;
			switch (configuration.Kind)
			{
			default:
				return;
			case OperationKind.Action:
				val = CreateActionImport(configuration, container, edmTypeReference, edmEntitySetExpression, pathExpression);
				break;
			case OperationKind.Function:
				val = CreateFunctionImport((FunctionConfiguration)configuration, container, edmTypeReference, edmEntitySetExpression, pathExpression);
				break;
			case OperationKind.ServiceOperation:
				return;
			}
			EdmOperation val2 = (EdmOperation)val.Operation;
			if (configuration.IsBindable && configuration.Title != null && configuration.Title != configuration.Name)
			{
				((IEdmModel)(object)model).SetOperationTitleAnnotation((IEdmOperation)(object)val2, new OperationTitleAnnotation(configuration.Title));
			}
			if (configuration.IsBindable && configuration.NavigationSource != null && edmNavigationSourceMap.ContainsKey(configuration.NavigationSource.Name))
			{
				ExtensionMethods.SetAnnotationValue<ReturnedEntitySetAnnotation>((IEdmModel)(object)model, (IEdmElement)(object)val2, new ReturnedEntitySetAnnotation(configuration.NavigationSource.Name));
			}
			AddOperationParameters(val2, configuration, edmTypeMap);
			if (configuration.IsBindable)
			{
				AddOperationLinkBuilder((IEdmModel)(object)model, (IEdmOperation)(object)val2, configuration);
				ValidateOperationEntitySetPath((IEdmModel)(object)model, (IEdmOperationImport)(object)val, configuration);
			}
			else
			{
				container.AddElement((IEdmEntityContainerElement)(object)val);
			}
			model.AddElement((IEdmSchemaElement)(object)val2);
		}
	}

	private static EdmOperationImport CreateActionImport(OperationConfiguration operationConfiguration, EdmEntityContainer container, IEdmTypeReference returnReference, IEdmExpression expression, IEdmPathExpression pathExpression)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		EdmAction val = new EdmAction(operationConfiguration.Namespace, operationConfiguration.Name, returnReference, operationConfiguration.IsBindable, pathExpression);
		return (EdmOperationImport)new EdmActionImport((IEdmEntityContainer)(object)container, operationConfiguration.Name, (IEdmAction)(object)val, expression);
	}

	private static EdmOperationImport CreateFunctionImport(FunctionConfiguration function, EdmEntityContainer container, IEdmTypeReference returnReference, IEdmExpression expression, IEdmPathExpression pathExpression)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		EdmFunction val = new EdmFunction(function.Namespace, function.Name, returnReference, function.IsBindable, pathExpression, function.IsComposable);
		return (EdmOperationImport)new EdmFunctionImport((IEdmEntityContainer)(object)container, function.Name, (IEdmFunction)(object)val, expression, function.IncludeInServiceDocument);
	}

	private static void ValidateActionOverload(IEnumerable<ActionConfiguration> configurations)
	{
		ActionConfiguration[] array = configurations.Where((ActionConfiguration a) => !a.IsBindable).ToArray();
		if (array.Length > 0)
		{
			HashSet<string> hashSet = new HashSet<string>();
			ActionConfiguration[] array2 = array;
			foreach (ActionConfiguration actionConfiguration in array2)
			{
				if (!hashSet.Contains(actionConfiguration.Name))
				{
					hashSet.Add(actionConfiguration.Name);
					continue;
				}
				throw Error.InvalidOperation(SRResources.MoreThanOneUnboundActionFound, actionConfiguration.Name);
			}
		}
		ActionConfiguration[] array3 = configurations.Where((ActionConfiguration a) => a.IsBindable).ToArray();
		if (array3.Length <= 0)
		{
			return;
		}
		Dictionary<string, IList<IEdmTypeConfiguration>> dictionary = new Dictionary<string, IList<IEdmTypeConfiguration>>();
		ActionConfiguration[] array4 = array3;
		foreach (ActionConfiguration actionConfiguration2 in array4)
		{
			IEdmTypeConfiguration typeConfiguration = actionConfiguration2.BindingParameter.TypeConfiguration;
			if (dictionary.ContainsKey(actionConfiguration2.Name))
			{
				IList<IEdmTypeConfiguration> list = dictionary[actionConfiguration2.Name];
				foreach (IEdmTypeConfiguration item in list)
				{
					if (item == typeConfiguration)
					{
						throw Error.InvalidOperation(SRResources.MoreThanOneOverloadActionBoundToSameTypeFound, actionConfiguration2.Name, item.FullName);
					}
				}
				list.Add(typeConfiguration);
			}
			else
			{
				IList<IEdmTypeConfiguration> list2 = new List<IEdmTypeConfiguration>();
				list2.Add(typeConfiguration);
				dictionary.Add(actionConfiguration2.Name, list2);
			}
		}
	}

	private static Dictionary<Type, IEdmType> AddTypes(this EdmModel model, EdmTypeMap edmTypeMap)
	{
		Dictionary<Type, IEdmType> edmTypes = edmTypeMap.EdmTypes;
		model.AddTypes(edmTypes);
		model.AddClrTypeAnnotations(edmTypes);
		Dictionary<PropertyInfo, IEdmProperty> edmProperties = edmTypeMap.EdmProperties;
		model.AddClrPropertyInfoAnnotations(edmProperties);
		model.AddPropertyRestrictionsAnnotations(edmTypeMap.EdmPropertiesRestrictions);
		model.AddPropertiesQuerySettings(edmTypeMap.EdmPropertiesQuerySettings);
		model.AddStructuredTypeQuerySettings(edmTypeMap.EdmStructuredTypeQuerySettings);
		model.AddDynamicPropertyDictionaryAnnotations(edmTypeMap.OpenTypes);
		return edmTypes;
	}

	private static void AddType(this EdmModel model, IEdmType type)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Invalid comparison between Unknown and I4
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Invalid comparison between Unknown and I4
		if ((int)type.TypeKind == 3)
		{
			model.AddElement((IEdmSchemaElement)(object)((type is IEdmComplexType) ? type : null));
		}
		else if ((int)type.TypeKind == 2)
		{
			model.AddElement((IEdmSchemaElement)(object)((type is IEdmEntityType) ? type : null));
		}
		else if ((int)type.TypeKind == 6)
		{
			model.AddElement((IEdmSchemaElement)(object)((type is IEdmEnumType) ? type : null));
		}
	}

	private static EdmEntitySet AddEntitySet(this EdmEntityContainer container, EntitySetConfiguration entitySet, IDictionary<Type, IEdmType> edmTypeMap)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		return container.AddEntitySet(entitySet.Name, (IEdmEntityType)edmTypeMap[entitySet.EntityType.ClrType]);
	}

	private static IEnumerable<Tuple<EdmEntitySet, EntitySetConfiguration>> AddEntitySets(IEnumerable<EntitySetConfiguration> entitySets, EdmEntityContainer container, Dictionary<Type, IEdmType> edmTypeMap)
	{
		return entitySets.Select((EntitySetConfiguration es) => Tuple.Create<EdmEntitySet, EntitySetConfiguration>(container.AddEntitySet(es, edmTypeMap), es));
	}

	private static EdmSingleton AddSingleton(this EdmEntityContainer container, SingletonConfiguration singletonType, IDictionary<Type, IEdmType> edmTypeMap)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		return container.AddSingleton(singletonType.Name, (IEdmEntityType)edmTypeMap[singletonType.EntityType.ClrType]);
	}

	private static IEnumerable<Tuple<EdmSingleton, SingletonConfiguration>> AddSingletons(IEnumerable<SingletonConfiguration> singletons, EdmEntityContainer container, Dictionary<Type, IEdmType> edmTypeMap)
	{
		return singletons.Select((SingletonConfiguration sg) => Tuple.Create<EdmSingleton, SingletonConfiguration>(container.AddSingleton(sg, edmTypeMap), sg));
	}

	private static void AddClrTypeAnnotations(this EdmModel model, Dictionary<Type, IEdmType> edmTypes)
	{
		foreach (KeyValuePair<Type, IEdmType> edmType in edmTypes)
		{
			IEdmType value = edmType.Value;
			Type key = edmType.Key;
			ExtensionMethods.SetAnnotationValue<ClrTypeAnnotation>((IEdmModel)(object)model, (IEdmElement)(object)value, new ClrTypeAnnotation(key));
		}
	}

	private static void AddClrPropertyInfoAnnotations(this EdmModel model, Dictionary<PropertyInfo, IEdmProperty> edmProperties)
	{
		foreach (KeyValuePair<PropertyInfo, IEdmProperty> edmProperty in edmProperties)
		{
			IEdmProperty value = edmProperty.Value;
			PropertyInfo key = edmProperty.Key;
			if (((IEdmNamedElement)value).Name != key.Name)
			{
				ExtensionMethods.SetAnnotationValue<ClrPropertyInfoAnnotation>((IEdmModel)(object)model, (IEdmElement)(object)value, new ClrPropertyInfoAnnotation(key));
			}
		}
	}

	private static void AddDynamicPropertyDictionaryAnnotations(this EdmModel model, Dictionary<IEdmStructuredType, PropertyInfo> openTypes)
	{
		foreach (KeyValuePair<IEdmStructuredType, PropertyInfo> openType in openTypes)
		{
			IEdmStructuredType key = openType.Key;
			PropertyInfo value = openType.Value;
			ExtensionMethods.SetAnnotationValue<DynamicPropertyDictionaryAnnotation>((IEdmModel)(object)model, (IEdmElement)(object)key, new DynamicPropertyDictionaryAnnotation(value));
		}
	}

	private static void AddPropertiesQuerySettings(this EdmModel model, Dictionary<IEdmProperty, ModelBoundQuerySettings> edmPropertiesQuerySettings)
	{
		foreach (KeyValuePair<IEdmProperty, ModelBoundQuerySettings> edmPropertiesQuerySetting in edmPropertiesQuerySettings)
		{
			IEdmProperty key = edmPropertiesQuerySetting.Key;
			ModelBoundQuerySettings value = edmPropertiesQuerySetting.Value;
			ExtensionMethods.SetAnnotationValue<ModelBoundQuerySettings>((IEdmModel)(object)model, (IEdmElement)(object)key, value);
		}
	}

	private static void AddStructuredTypeQuerySettings(this EdmModel model, Dictionary<IEdmStructuredType, ModelBoundQuerySettings> edmStructuredTypeQuerySettings)
	{
		foreach (KeyValuePair<IEdmStructuredType, ModelBoundQuerySettings> edmStructuredTypeQuerySetting in edmStructuredTypeQuerySettings)
		{
			IEdmStructuredType key = edmStructuredTypeQuerySetting.Key;
			ModelBoundQuerySettings value = edmStructuredTypeQuerySetting.Value;
			ExtensionMethods.SetAnnotationValue<ModelBoundQuerySettings>((IEdmModel)(object)model, (IEdmElement)(object)key, value);
		}
	}

	private static void AddPropertyRestrictionsAnnotations(this EdmModel model, Dictionary<IEdmProperty, QueryableRestrictions> edmPropertiesRestrictions)
	{
		foreach (KeyValuePair<IEdmProperty, QueryableRestrictions> edmPropertiesRestriction in edmPropertiesRestrictions)
		{
			IEdmProperty key = edmPropertiesRestriction.Key;
			QueryableRestrictions value = edmPropertiesRestriction.Value;
			ExtensionMethods.SetAnnotationValue<QueryableRestrictionsAnnotation>((IEdmModel)(object)model, (IEdmElement)(object)key, new QueryableRestrictionsAnnotation(value));
		}
	}

	private static void AddCoreVocabularyAnnotations(this EdmModel model, NavigationSourceAndAnnotations[] entitySets, EdmTypeMap edmTypeMap)
	{
		if (entitySets == null)
		{
			return;
		}
		foreach (NavigationSourceAndAnnotations navigationSourceAndAnnotations in entitySets)
		{
			EdmNavigationSource navigationSource = navigationSourceAndAnnotations.NavigationSource;
			IEdmEntitySet val = (IEdmEntitySet)(object)((navigationSource is IEdmEntitySet) ? navigationSource : null);
			if (val != null && navigationSourceAndAnnotations.Configuration is EntitySetConfiguration entitySetConfiguration)
			{
				model.AddOptimisticConcurrencyAnnotation(val, entitySetConfiguration, edmTypeMap);
			}
		}
	}

	private static void AddOptimisticConcurrencyAnnotation(this EdmModel model, IEdmEntitySet target, EntitySetConfiguration entitySetConfiguration, EdmTypeMap edmTypeMap)
	{
		EntityTypeConfiguration entityType = entitySetConfiguration.EntityType;
		IEnumerable<StructuralPropertyConfiguration> enumerable = from property in entityType.Properties.OfType<StructuralPropertyConfiguration>()
			where property.ConcurrencyToken
			select property;
		IList<IEdmStructuralProperty> list = new List<IEdmStructuralProperty>();
		foreach (StructuralPropertyConfiguration item in enumerable)
		{
			if (edmTypeMap.EdmProperties.TryGetValue(item.PropertyInfo, out var value))
			{
				IEdmStructuralProperty val = (IEdmStructuralProperty)(object)((value is IEdmStructuralProperty) ? value : null);
				if (val != null)
				{
					list.Add(val);
				}
			}
		}
		if (list.Any())
		{
			ExtensionMethods.SetOptimisticConcurrencyAnnotation(model, target, (IEnumerable<IEdmStructuralProperty>)list);
		}
	}

	private static void AddCapabilitiesVocabularyAnnotations(this EdmModel model, NavigationSourceAndAnnotations[] entitySets, EdmTypeMap edmTypeMap)
	{
		if (entitySets == null)
		{
			return;
		}
		foreach (NavigationSourceAndAnnotations navigationSourceAndAnnotations in entitySets)
		{
			EdmNavigationSource navigationSource = navigationSourceAndAnnotations.NavigationSource;
			IEdmEntitySet val = (IEdmEntitySet)(object)((navigationSource is IEdmEntitySet) ? navigationSource : null);
			if (val != null && navigationSourceAndAnnotations.Configuration is EntitySetConfiguration entitySetConfiguration)
			{
				model.AddCountRestrictionsAnnotation(val, entitySetConfiguration, edmTypeMap);
				model.AddNavigationRestrictionsAnnotation(val, entitySetConfiguration, edmTypeMap);
				model.AddFilterRestrictionsAnnotation(val, entitySetConfiguration, edmTypeMap);
				model.AddSortRestrictionsAnnotation(val, entitySetConfiguration, edmTypeMap);
				model.AddExpandRestrictionsAnnotation(val, entitySetConfiguration, edmTypeMap);
			}
		}
	}

	private static void AddCountRestrictionsAnnotation(this EdmModel model, IEdmEntitySet target, EntitySetConfiguration entitySetConfiguration, EdmTypeMap edmTypeMap)
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Invalid comparison between Unknown and I4
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Invalid comparison between Unknown and I4
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Expected O, but got Unknown
		EntityTypeConfiguration entityType = entitySetConfiguration.EntityType;
		IEnumerable<PropertyConfiguration> enumerable = entityType.Properties.Where((PropertyConfiguration property) => property.NotCountable);
		IList<IEdmProperty> list = new List<IEdmProperty>();
		IList<IEdmNavigationProperty> list2 = new List<IEdmNavigationProperty>();
		foreach (PropertyConfiguration item in enumerable)
		{
			if (edmTypeMap.EdmProperties.TryGetValue(item.PropertyInfo, out var value) && value != null && (int)ExtensionMethods.TypeKind(value.Type) == 4)
			{
				if ((int)value.PropertyKind == 2)
				{
					list2.Add((IEdmNavigationProperty)value);
				}
				else
				{
					list.Add(value);
				}
			}
		}
		if (list.Any() || list2.Any())
		{
			model.SetCountRestrictionsAnnotation(target, isCountable: true, list, list2);
		}
	}

	private static void AddNavigationRestrictionsAnnotation(this EdmModel model, IEdmEntitySet target, EntitySetConfiguration entitySetConfiguration, EdmTypeMap edmTypeMap)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Invalid comparison between Unknown and I4
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected O, but got Unknown
		EntityTypeConfiguration entityType = entitySetConfiguration.EntityType;
		IEnumerable<PropertyConfiguration> enumerable = entityType.Properties.Where((PropertyConfiguration property) => property.NotNavigable);
		IList<Tuple<IEdmNavigationProperty, CapabilitiesNavigationType>> list = new List<Tuple<IEdmNavigationProperty, CapabilitiesNavigationType>>();
		foreach (PropertyConfiguration item in enumerable)
		{
			if (edmTypeMap.EdmProperties.TryGetValue(item.PropertyInfo, out var value) && value != null && (int)value.PropertyKind == 2)
			{
				list.Add(new Tuple<IEdmNavigationProperty, CapabilitiesNavigationType>((IEdmNavigationProperty)value, CapabilitiesNavigationType.Recursive));
			}
		}
		if (list.Any())
		{
			model.SetNavigationRestrictionsAnnotation(target, CapabilitiesNavigationType.Recursive, list);
		}
	}

	private static void AddFilterRestrictionsAnnotation(this EdmModel model, IEdmEntitySet target, EntitySetConfiguration entitySetConfiguration, EdmTypeMap edmTypeMap)
	{
		EntityTypeConfiguration entityType = entitySetConfiguration.EntityType;
		IEnumerable<PropertyConfiguration> enumerable = entityType.Properties.Where((PropertyConfiguration property) => property.NonFilterable);
		IList<IEdmProperty> list = new List<IEdmProperty>();
		foreach (PropertyConfiguration item in enumerable)
		{
			if (edmTypeMap.EdmProperties.TryGetValue(item.PropertyInfo, out var value) && value != null)
			{
				list.Add(value);
			}
		}
		if (list.Any())
		{
			model.SetFilterRestrictionsAnnotation(target, isFilterable: true, isRequiresFilter: true, null, list);
		}
	}

	private static void AddSortRestrictionsAnnotation(this EdmModel model, IEdmEntitySet target, EntitySetConfiguration entitySetConfiguration, EdmTypeMap edmTypeMap)
	{
		EntityTypeConfiguration entityType = entitySetConfiguration.EntityType;
		IEnumerable<PropertyConfiguration> enumerable = entityType.Properties.Where((PropertyConfiguration property) => property.Unsortable);
		IList<IEdmProperty> list = new List<IEdmProperty>();
		foreach (PropertyConfiguration item in enumerable)
		{
			if (edmTypeMap.EdmProperties.TryGetValue(item.PropertyInfo, out var value) && value != null)
			{
				list.Add(value);
			}
		}
		if (list.Any())
		{
			model.SetSortRestrictionsAnnotation(target, isSortable: true, null, null, list);
		}
	}

	private static void AddExpandRestrictionsAnnotation(this EdmModel model, IEdmEntitySet target, EntitySetConfiguration entitySetConfiguration, EdmTypeMap edmTypeMap)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Invalid comparison between Unknown and I4
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Expected O, but got Unknown
		EntityTypeConfiguration entityType = entitySetConfiguration.EntityType;
		IEnumerable<PropertyConfiguration> enumerable = entityType.Properties.Where((PropertyConfiguration property) => property.NotExpandable);
		IList<IEdmNavigationProperty> list = new List<IEdmNavigationProperty>();
		foreach (PropertyConfiguration item in enumerable)
		{
			if (edmTypeMap.EdmProperties.TryGetValue(item.PropertyInfo, out var value) && value != null && (int)value.PropertyKind == 2)
			{
				list.Add((IEdmNavigationProperty)value);
			}
		}
		if (list.Any())
		{
			model.SetExpandRestrictionsAnnotation(target, isExpandable: true, list);
		}
	}

	private static IEdmExpression GetEdmEntitySetExpression(IDictionary<string, EdmNavigationSource> navigationSources, OperationConfiguration operationConfiguration)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Expected O, but got Unknown
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		if (operationConfiguration.NavigationSource != null)
		{
			if (!navigationSources.TryGetValue(operationConfiguration.NavigationSource.Name, out var value))
			{
				throw Error.InvalidOperation(SRResources.EntitySetNotFoundForName, operationConfiguration.NavigationSource.Name);
			}
			EdmEntitySet val = (EdmEntitySet)(object)((value is EdmEntitySet) ? value : null);
			if (val != null)
			{
				return (IEdmExpression)new EdmPathExpression(((EdmNamedElement)val).Name);
			}
		}
		else if (operationConfiguration.EntitySetPath != null)
		{
			return (IEdmExpression)new EdmPathExpression(operationConfiguration.EntitySetPath);
		}
		return null;
	}

	private static IEdmTypeReference GetEdmTypeReference(Dictionary<Type, IEdmType> availableTypes, IEdmTypeConfiguration configuration, bool nullable)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Invalid comparison between Unknown and I4
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Invalid comparison between Unknown and I4
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Invalid comparison between Unknown and I4
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Expected O, but got Unknown
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Invalid comparison between Unknown and I4
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Expected O, but got Unknown
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected O, but got Unknown
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Invalid comparison between Unknown and I4
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Expected O, but got Unknown
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected O, but got Unknown
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Expected O, but got Unknown
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Expected O, but got Unknown
		if (configuration == null)
		{
			return null;
		}
		EdmTypeKind kind = configuration.Kind;
		if ((int)kind == 4)
		{
			CollectionTypeConfiguration collectionTypeConfiguration = (CollectionTypeConfiguration)configuration;
			EdmCollectionType val = new EdmCollectionType(GetEdmTypeReference(availableTypes, collectionTypeConfiguration.ElementType, nullable));
			return (IEdmTypeReference)new EdmCollectionTypeReference((IEdmCollectionType)(object)val);
		}
		Type type = TypeHelper.GetUnderlyingTypeOrSelf(configuration.ClrType);
		if (!type.IsEnum)
		{
			type = configuration.ClrType;
		}
		if (availableTypes.TryGetValue(type, out var value))
		{
			if ((int)kind == 3)
			{
				return (IEdmTypeReference)new EdmComplexTypeReference((IEdmComplexType)value, nullable);
			}
			if ((int)kind == 2)
			{
				return (IEdmTypeReference)new EdmEntityTypeReference((IEdmEntityType)value, nullable);
			}
			if ((int)kind == 6)
			{
				return (IEdmTypeReference)new EdmEnumTypeReference((IEdmEnumType)value, nullable);
			}
			throw Error.InvalidOperation(SRResources.UnsupportedEdmTypeKind, ((object)kind).ToString());
		}
		if ((int)configuration.Kind == 1)
		{
			PrimitiveTypeConfiguration primitiveTypeConfiguration = configuration as PrimitiveTypeConfiguration;
			return (IEdmTypeReference)new EdmPrimitiveTypeReference(primitiveTypeConfiguration.EdmPrimitiveType, nullable);
		}
		throw Error.InvalidOperation(SRResources.NoMatchingIEdmTypeFound, configuration.FullName);
	}

	internal static string GetNavigationSourceUrl(this IEdmModel model, IEdmNavigationSource navigationSource)
	{
		if (model == null)
		{
			throw Error.ArgumentNull("model");
		}
		if (navigationSource == null)
		{
			throw Error.ArgumentNull("navigationSource");
		}
		NavigationSourceUrlAnnotation annotationValue = ExtensionMethods.GetAnnotationValue<NavigationSourceUrlAnnotation>(model, (IEdmElement)(object)navigationSource);
		if (annotationValue == null)
		{
			return ((IEdmNamedElement)navigationSource).Name;
		}
		return annotationValue.Url;
	}

	internal static IEnumerable<IEdmAction> GetAvailableActions(this IEdmModel model, IEdmEntityType entityType)
	{
		return model.GetAvailableOperations(entityType).OfType<IEdmAction>();
	}

	internal static IEnumerable<IEdmFunction> GetAvailableFunctions(this IEdmModel model, IEdmEntityType entityType)
	{
		return model.GetAvailableOperations(entityType).OfType<IEdmFunction>();
	}

	internal static IEnumerable<IEdmOperation> GetAvailableOperationsBoundToCollection(this IEdmModel model, IEdmEntityType entityType)
	{
		return model.GetAvailableOperations(entityType, boundToCollection: true);
	}

	internal static IEnumerable<IEdmOperation> GetAvailableOperations(this IEdmModel model, IEdmEntityType entityType, bool boundToCollection = false)
	{
		if (model == null)
		{
			throw Error.ArgumentNull("model");
		}
		if (entityType == null)
		{
			throw Error.ArgumentNull("entityType");
		}
		BindableOperationFinder bindableOperationFinder = ExtensionMethods.GetAnnotationValue<BindableOperationFinder>(model, (IEdmElement)(object)model);
		if (bindableOperationFinder == null)
		{
			bindableOperationFinder = new BindableOperationFinder(model);
			ExtensionMethods.SetAnnotationValue<BindableOperationFinder>(model, (IEdmElement)(object)model, bindableOperationFinder);
		}
		if (boundToCollection)
		{
			return bindableOperationFinder.FindOperationsBoundToCollection(entityType);
		}
		return bindableOperationFinder.FindOperations(entityType);
	}
}
