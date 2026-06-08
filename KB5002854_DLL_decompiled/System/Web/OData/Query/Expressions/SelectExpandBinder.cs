using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Web.Http;
using System.Web.OData.Formatter;
using System.Web.OData.Formatter.Serialization;
using System.Web.OData.Properties;
using Microsoft.OData;
using Microsoft.OData.Edm;
using Microsoft.OData.UriParser;

namespace System.Web.OData.Query.Expressions;

internal class SelectExpandBinder
{
	private class SelectAllAndExpand<TEntity> : SelectExpandWrapper<TEntity>
	{
	}

	private class SelectAll<TEntity> : SelectExpandWrapper<TEntity>
	{
	}

	private class SelectSomeAndInheritance<TEntity> : SelectExpandWrapper<TEntity>
	{
	}

	private class SelectSome<TEntity> : SelectAllAndExpand<TEntity>
	{
	}

	private SelectExpandQueryOption _selectExpandQuery;

	private ODataQueryContext _context;

	private IEdmModel _model;

	private ODataQuerySettings _settings;

	private string _modelID;

	public SelectExpandBinder(ODataQuerySettings settings, SelectExpandQueryOption selectExpandQuery)
	{
		_selectExpandQuery = selectExpandQuery;
		_context = selectExpandQuery.Context;
		_model = _context.Model;
		_modelID = ModelContainer.GetModelID(_model);
		_settings = settings;
	}

	public static IQueryable Bind(IQueryable queryable, ODataQuerySettings settings, SelectExpandQueryOption selectExpandQuery)
	{
		SelectExpandBinder selectExpandBinder = new SelectExpandBinder(settings, selectExpandQuery);
		return selectExpandBinder.Bind(queryable);
	}

	public static object Bind(object entity, ODataQuerySettings settings, SelectExpandQueryOption selectExpandQuery)
	{
		SelectExpandBinder selectExpandBinder = new SelectExpandBinder(settings, selectExpandQuery);
		return selectExpandBinder.Bind(entity);
	}

	private object Bind(object entity)
	{
		LambdaExpression projectionLambda = GetProjectionLambda();
		return projectionLambda.Compile().DynamicInvoke(entity);
	}

	private IQueryable Bind(IQueryable queryable)
	{
		Type elementClrType = _selectExpandQuery.Context.ElementClrType;
		LambdaExpression projectionLambda = GetProjectionLambda();
		MethodInfo methodInfo = ExpressionHelperMethods.QueryableSelectGeneric.MakeGenericMethod(elementClrType, projectionLambda.Body.Type);
		return methodInfo.Invoke(null, new object[2] { queryable, projectionLambda }) as IQueryable;
	}

	private LambdaExpression GetProjectionLambda()
	{
		Type elementClrType = _selectExpandQuery.Context.ElementClrType;
		IEdmNavigationSource navigationSource = _selectExpandQuery.Context.NavigationSource;
		ParameterExpression parameterExpression = Expression.Parameter(elementClrType);
		SelectExpandClause selectExpandClause = _selectExpandQuery.SelectExpandClause;
		IEdmType elementType = _context.ElementType;
		Expression body = ProjectElement(parameterExpression, selectExpandClause, (IEdmEntityType)(object)((elementType is IEdmEntityType) ? elementType : null), (IEdmEntitySet)(object)((navigationSource is IEdmEntitySet) ? navigationSource : null));
		return Expression.Lambda(body, parameterExpression);
	}

	internal Expression ProjectAsWrapper(Expression source, SelectExpandClause selectExpandClause, IEdmEntityType entityType, IEdmEntitySet entitySet, ExpandedNavigationSelectItem expandedItem = null, int? modelBoundPageSize = null)
	{
		if (source.Type.IsCollection(out var elementType))
		{
			return ProjectCollection(source, elementType, selectExpandClause, entityType, entitySet, expandedItem, modelBoundPageSize);
		}
		return ProjectElement(source, selectExpandClause, entityType, entitySet);
	}

	internal Expression CreatePropertyNameExpression(IEdmEntityType elementType, IEdmProperty property, Expression source)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		IEdmStructuredType declaringType = property.DeclaringType;
		IEdmEntityType val = (IEdmEntityType)(object)((declaringType is IEdmEntityType) ? declaringType : null);
		if (elementType != val)
		{
			Type clrType = EdmLibHelpers.GetClrType((IEdmType)(object)elementType, _model);
			Type clrType2 = EdmLibHelpers.GetClrType((IEdmType)(object)val, _model);
			if (clrType2 == null)
			{
				throw new ODataException(Error.Format(SRResources.MappingDoesNotContainResourceType, ExtensionMethods.FullName((IEdmSchemaElement)(object)val)));
			}
			if (!clrType2.IsAssignableFrom(clrType))
			{
				return Expression.Condition(Expression.TypeIs(source, clrType2), Expression.Constant(((IEdmNamedElement)property).Name), Expression.Constant(null, typeof(string)));
			}
		}
		return Expression.Constant(((IEdmNamedElement)property).Name);
	}

	internal Expression CreatePropertyValueExpression(IEdmEntityType elementType, IEdmProperty property, Expression source)
	{
		return CreatePropertyValueExpressionWithFilter(elementType, property, source, null);
	}

	internal Expression CreatePropertyValueExpressionWithFilter(IEdmEntityType elementType, IEdmProperty property, Expression source, FilterClause filterClause)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		IEdmStructuredType declaringType = property.DeclaringType;
		IEdmEntityType val = (IEdmEntityType)(object)((declaringType is IEdmEntityType) ? declaringType : null);
		if (elementType != val)
		{
			Type clrType = EdmLibHelpers.GetClrType((IEdmType)(object)val, _model);
			if (clrType == null)
			{
				throw new ODataException(Error.Format(SRResources.MappingDoesNotContainResourceType, ExtensionMethods.FullName((IEdmSchemaElement)(object)val)));
			}
			source = Expression.TypeAs(source, clrType);
		}
		string clrPropertyName = EdmLibHelpers.GetClrPropertyName(property, _model);
		Expression expression = Expression.Property(source, clrPropertyName);
		Type type = expression.Type.ToNullable();
		Expression expression2 = ExpressionHelpers.ToNullable(expression);
		if (filterClause != null && EdmTypeSemantics.IsCollection(property.Type))
		{
			IEdmTypeReference val2 = ExtensionMethods.ElementType(EdmTypeSemantics.AsCollection(property.Type));
			Type clrType2 = EdmLibHelpers.GetClrType(val2, _model);
			if (clrType2 == null)
			{
				throw new ODataException(Error.Format(SRResources.MappingDoesNotContainResourceType, ExtensionMethods.FullName(val2)));
			}
			Expression arg = (typeof(IEnumerable).IsAssignableFrom(source.Type.GetProperty(clrPropertyName).PropertyType) ? Expression.Call(ExpressionHelperMethods.QueryableAsQueryable.MakeGenericMethod(clrType2), expression2) : expression2);
			Expression arg2 = FilterBinder.Bind(filterClause, clrType2, _context.RequestContainer);
			MethodCallExpression methodCallExpression = Expression.Call(ExpressionHelperMethods.QueryableWhereGeneric.MakeGenericMethod(clrType2), arg, arg2);
			type = methodCallExpression.Type;
			expression2 = ((_settings.HandleNullPropagation != HandleNullPropagationOption.True) ? ((Expression)methodCallExpression) : ((Expression)Expression.Condition(Expression.Equal(expression2, Expression.Constant(null)), Expression.Constant(null, type), methodCallExpression)));
		}
		if (_settings.HandleNullPropagation == HandleNullPropagationOption.True)
		{
			return Expression.Condition(Expression.Equal(source, Expression.Constant(null)), Expression.Constant(null, type), expression2);
		}
		return expression2;
	}

	private Expression ProjectElement(Expression source, SelectExpandClause selectExpandClause, IEdmEntityType entityType, IEdmEntitySet entitySet)
	{
		Type type = source.Type;
		Type type2 = typeof(SelectExpandWrapper<>).MakeGenericType(type);
		List<MemberAssignment> list = new List<MemberAssignment>();
		bool isInstancePropertySet = false;
		bool isTypeNamePropertySet = false;
		bool isContainerPropertySet = false;
		PropertyInfo property = type2.GetProperty("ModelID");
		list.Add(Expression.Bind(property, Expression.Constant(_modelID)));
		if (IsSelectAll(selectExpandClause))
		{
			property = type2.GetProperty("Instance");
			list.Add(Expression.Bind(property, source));
			isInstancePropertySet = true;
		}
		else
		{
			Expression expression = CreateTypeNameExpression(source, entityType, _model);
			if (expression != null)
			{
				property = type2.GetProperty("TypeName");
				list.Add(Expression.Bind(property, expression));
				isTypeNamePropertySet = true;
			}
		}
		if (selectExpandClause != null)
		{
			Dictionary<IEdmNavigationProperty, ExpandedNavigationSelectItem> propertiesToExpandInQuery = GetPropertiesToExpandInQuery(selectExpandClause);
			ISet<IEdmStructuralProperty> autoSelectedProperties;
			ISet<IEdmStructuralProperty> propertiesToIncludeInQuery = GetPropertiesToIncludeInQuery(selectExpandClause, entityType, entitySet, _model, out autoSelectedProperties);
			bool selectsOpenTypeSegments = GetSelectsOpenTypeSegments(selectExpandClause, entityType);
			if (propertiesToExpandInQuery.Count > 0 || propertiesToIncludeInQuery.Count > 0 || autoSelectedProperties.Count > 0)
			{
				property = type2.GetProperty("Container");
				Expression expression2 = BuildPropertyContainer(entityType, source, propertiesToExpandInQuery, propertiesToIncludeInQuery, autoSelectedProperties, selectsOpenTypeSegments);
				list.Add(Expression.Bind(property, expression2));
				isContainerPropertySet = true;
			}
		}
		Type wrapperGenericType = GetWrapperGenericType(isInstancePropertySet, isTypeNamePropertySet, isContainerPropertySet);
		type2 = wrapperGenericType.MakeGenericType(type);
		return Expression.MemberInit(Expression.New(type2), list);
	}

	private static bool GetSelectsOpenTypeSegments(SelectExpandClause selectExpandClause, IEdmEntityType entityType)
	{
		if (!((IEdmStructuredType)entityType).IsOpen)
		{
			return false;
		}
		if (selectExpandClause.AllSelected)
		{
			return true;
		}
		return selectExpandClause.SelectedItems.OfType<PathSelectItem>().Any((PathSelectItem x) => ((ODataPath)x.SelectedPath).LastSegment is DynamicPathSegment);
	}

	private Expression CreateTotalCountExpression(Expression source, ExpandedNavigationSelectItem expandItem)
	{
		Expression result = Expression.Constant(null, typeof(long?));
		if (!((ExpandedReferenceSelectItem)expandItem).CountOption.HasValue || !((ExpandedReferenceSelectItem)expandItem).CountOption.Value)
		{
			return result;
		}
		if (!source.Type.IsCollection(out var elementType))
		{
			return result;
		}
		MethodInfo method = ((!typeof(IQueryable).IsAssignableFrom(source.Type)) ? ExpressionHelperMethods.EnumerableCountGeneric.MakeGenericMethod(elementType) : ExpressionHelperMethods.QueryableCountGeneric.MakeGenericMethod(elementType));
		result = Expression.Call(null, method, source);
		if (_settings.HandleNullPropagation == HandleNullPropagationOption.True)
		{
			return Expression.Condition(Expression.Equal(source, Expression.Constant(null)), Expression.Constant(null, typeof(long?)), ExpressionHelpers.ToNullable(result));
		}
		return result;
	}

	private Expression BuildPropertyContainer(IEdmEntityType elementType, Expression source, Dictionary<IEdmNavigationProperty, ExpandedNavigationSelectItem> propertiesToExpand, ISet<IEdmStructuralProperty> propertiesToInclude, ISet<IEdmStructuralProperty> autoSelectedProperties, bool isSelectingOpenTypeSegments)
	{
		IList<NamedPropertyExpression> list = new List<NamedPropertyExpression>();
		foreach (KeyValuePair<IEdmNavigationProperty, ExpandedNavigationSelectItem> item in propertiesToExpand)
		{
			IEdmNavigationProperty key = item.Key;
			ExpandedNavigationSelectItem value = item.Value;
			SelectExpandClause selectAndExpand = value.SelectAndExpand;
			ModelBoundQuerySettings modelBoundQuerySettings = EdmLibHelpers.GetModelBoundQuerySettings((IEdmProperty)(object)key, (IEdmStructuredType)(object)ExtensionMethods.ToEntityType(key), _context.Model);
			Expression name = CreatePropertyNameExpression(elementType, (IEdmProperty)(object)key, source);
			Expression expression = CreatePropertyValueExpressionWithFilter(elementType, (IEdmProperty)(object)key, source, ((ExpandedReferenceSelectItem)value).FilterOption);
			Expression nullCheckExpression = GetNullCheckExpression(key, expression, selectAndExpand);
			Expression totalCount = CreateTotalCountExpression(expression, value);
			if (selectAndExpand != null)
			{
				int? modelBoundPageSize = modelBoundQuerySettings?.PageSize;
				Expression source2 = expression;
				IEdmEntityType entityType = ExtensionMethods.ToEntityType(key);
				IEdmNavigationSource navigationSource = ((ExpandedReferenceSelectItem)value).NavigationSource;
				expression = ProjectAsWrapper(source2, selectAndExpand, entityType, (IEdmEntitySet)(object)((navigationSource is IEdmEntitySet) ? navigationSource : null), value, modelBoundPageSize);
			}
			NamedPropertyExpression namedPropertyExpression = new NamedPropertyExpression(name, expression);
			if (selectAndExpand != null)
			{
				if (!EdmTypeSemantics.IsCollection(((IEdmProperty)key).Type))
				{
					namedPropertyExpression.NullCheck = nullCheckExpression;
				}
				else if (_settings.PageSize.HasValue)
				{
					namedPropertyExpression.PageSize = _settings.PageSize.Value;
				}
				else if (modelBoundQuerySettings != null && modelBoundQuerySettings.PageSize.HasValue)
				{
					namedPropertyExpression.PageSize = modelBoundQuerySettings.PageSize.Value;
				}
				namedPropertyExpression.TotalCount = totalCount;
				namedPropertyExpression.CountOption = ((ExpandedReferenceSelectItem)value).CountOption;
			}
			list.Add(namedPropertyExpression);
		}
		foreach (IEdmStructuralProperty item2 in propertiesToInclude)
		{
			Expression name2 = CreatePropertyNameExpression(elementType, (IEdmProperty)(object)item2, source);
			Expression value2 = CreatePropertyValueExpression(elementType, (IEdmProperty)(object)item2, source);
			list.Add(new NamedPropertyExpression(name2, value2));
		}
		foreach (IEdmStructuralProperty autoSelectedProperty in autoSelectedProperties)
		{
			Expression name3 = CreatePropertyNameExpression(elementType, (IEdmProperty)(object)autoSelectedProperty, source);
			Expression value3 = CreatePropertyValueExpression(elementType, (IEdmProperty)(object)autoSelectedProperty, source);
			list.Add(new NamedPropertyExpression(name3, value3)
			{
				AutoSelected = true
			});
		}
		if (isSelectingOpenTypeSegments)
		{
			PropertyInfo dynamicPropertyDictionary = EdmLibHelpers.GetDynamicPropertyDictionary((IEdmStructuredType)(object)elementType, _model);
			Expression name4 = Expression.Constant(dynamicPropertyDictionary.Name);
			Expression expression2 = Expression.Property(source, dynamicPropertyDictionary.Name);
			Expression expression3 = ExpressionHelpers.ToNullable(expression2);
			expression2 = ((_settings.HandleNullPropagation != HandleNullPropagationOption.True) ? expression3 : Expression.Condition(Expression.Equal(source, Expression.Constant(null)), Expression.Constant(null, expression2.Type.ToNullable()), expression3));
			list.Add(new NamedPropertyExpression(name4, expression2));
		}
		return PropertyContainer.CreatePropertyContainer(list);
	}

	private Expression AddOrderByQueryForSource(Expression source, OrderByClause orderbyClause, Type elementType)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		if (orderbyClause != null)
		{
			LambdaExpression orderByLambda = FilterBinder.Bind(orderbyClause, elementType, _context.RequestContainer);
			source = ExpressionHelpers.OrderBy(source, orderByLambda, elementType, orderbyClause.Direction);
		}
		return source;
	}

	private Expression GetNullCheckExpression(IEdmNavigationProperty propertyToExpand, Expression propertyValue, SelectExpandClause projection)
	{
		if (projection == null || EdmTypeSemantics.IsCollection(((IEdmProperty)propertyToExpand).Type))
		{
			return null;
		}
		if (projection.AllSelected || !ExtensionMethods.Key(ExtensionMethods.ToEntityType(propertyToExpand)).Any())
		{
			return Expression.Equal(propertyValue, Expression.Constant(null));
		}
		Expression expression = null;
		foreach (IEdmStructuralProperty item in ExtensionMethods.Key(ExtensionMethods.ToEntityType(propertyToExpand)))
		{
			BinaryExpression binaryExpression = Expression.Equal(CreatePropertyValueExpressionWithFilter(ExtensionMethods.ToEntityType(propertyToExpand), (IEdmProperty)(object)item, propertyValue, null), Expression.Constant(null));
			expression = ((expression == null) ? binaryExpression : Expression.And(expression, binaryExpression));
		}
		return expression;
	}

	private Expression ProjectCollection(Expression source, Type elementType, SelectExpandClause selectExpandClause, IEdmEntityType entityType, IEdmEntitySet entitySet, ExpandedNavigationSelectItem expandedItem, int? modelBoundPageSize)
	{
		ParameterExpression parameterExpression = Expression.Parameter(elementType);
		Expression expression = ProjectElement(parameterExpression, selectExpandClause, entityType, entitySet);
		LambdaExpression arg = Expression.Lambda(expression, parameterExpression);
		if (expandedItem != null)
		{
			source = AddOrderByQueryForSource(source, ((ExpandedReferenceSelectItem)expandedItem).OrderByOption, elementType);
		}
		if (_settings.PageSize.HasValue || modelBoundPageSize.HasValue || (expandedItem != null && (((ExpandedReferenceSelectItem)expandedItem).TopOption.HasValue || ((ExpandedReferenceSelectItem)expandedItem).SkipOption.HasValue)))
		{
			IEnumerable<IEdmStructuralProperty> enumerable = (ExtensionMethods.Key(entityType).Any() ? ExtensionMethods.Key(entityType) : (from property in ExtensionMethods.StructuralProperties((IEdmStructuredType)(object)entityType)
				where EdmTypeSemantics.IsPrimitive(((IEdmProperty)property).Type) && !EdmTypeSemantics.IsStream(((IEdmProperty)property).Type)
				orderby ((IEdmNamedElement)property).Name
				select property));
			if (expandedItem == null || ((ExpandedReferenceSelectItem)expandedItem).OrderByOption == null)
			{
				bool flag = false;
				foreach (IEdmStructuralProperty item in enumerable)
				{
					source = ExpressionHelpers.OrderByPropertyExpression(source, ((IEdmNamedElement)item).Name, elementType, flag);
					if (!flag)
					{
						flag = true;
					}
				}
			}
			if (expandedItem != null && ((ExpandedReferenceSelectItem)expandedItem).SkipOption.HasValue)
			{
				source = ExpressionHelpers.Skip(source, (int)((ExpandedReferenceSelectItem)expandedItem).SkipOption.Value, elementType, _settings.EnableConstantParameterization);
			}
			if (expandedItem != null && ((ExpandedReferenceSelectItem)expandedItem).TopOption.HasValue)
			{
				source = ExpressionHelpers.Take(source, (int)((ExpandedReferenceSelectItem)expandedItem).TopOption.Value, elementType, _settings.EnableConstantParameterization);
			}
			if (_settings.PageSize.HasValue)
			{
				source = ExpressionHelpers.Take(source, _settings.PageSize.Value + 1, elementType, _settings.EnableConstantParameterization);
			}
			else if (_settings.ModelBoundPageSize.HasValue)
			{
				source = ExpressionHelpers.Take(source, modelBoundPageSize.Value + 1, elementType, _settings.EnableConstantParameterization);
			}
		}
		Expression expression2 = Expression.Call(GetSelectMethod(elementType, expression.Type), source, arg);
		if (_settings.HandleNullPropagation == HandleNullPropagationOption.True)
		{
			return Expression.Condition(Expression.Equal(source, Expression.Constant(null)), Expression.Constant(null, expression2.Type), expression2);
		}
		return expression2;
	}

	internal static Expression CreateTypeNameExpression(Expression source, IEdmEntityType elementType, IEdmModel model)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<IEdmEntityType> allDerivedTypes = GetAllDerivedTypes(elementType, model);
		if (allDerivedTypes.Count == 0)
		{
			return null;
		}
		Expression expression = Expression.Constant(ExtensionMethods.FullName((IEdmSchemaElement)(object)elementType));
		for (int i = 0; i < allDerivedTypes.Count; i++)
		{
			Type clrType = EdmLibHelpers.GetClrType((IEdmType)(object)allDerivedTypes[i], model);
			if (clrType == null)
			{
				throw new ODataException(Error.Format(SRResources.MappingDoesNotContainResourceType, ExtensionMethods.FullName((IEdmSchemaElement)(object)allDerivedTypes[0])));
			}
			expression = Expression.Condition(Expression.TypeIs(source, clrType), Expression.Constant(ExtensionMethods.FullName((IEdmSchemaElement)(object)allDerivedTypes[i])), expression);
		}
		return expression;
	}

	private static IReadOnlyList<IEdmEntityType> GetAllDerivedTypes(IEdmEntityType baseType, IEdmModel model)
	{
		IEnumerable<IEdmEntityType> enumerable = model.SchemaElements.OfType<IEdmEntityType>();
		List<Tuple<int, IEdmEntityType>> list = new List<Tuple<int, IEdmEntityType>>();
		foreach (IEdmEntityType item in enumerable)
		{
			int num = IsDerivedTypeOf(item, baseType);
			if (num > 0)
			{
				list.Add(Tuple.Create<int, IEdmEntityType>(num, item));
			}
		}
		return (from tuple in list
			orderby tuple.Item1
			select tuple.Item2).ToList();
	}

	private static int IsDerivedTypeOf(IEdmEntityType type, IEdmEntityType baseType)
	{
		int num = 0;
		while (type != null)
		{
			if (baseType == type)
			{
				return num;
			}
			type = ExtensionMethods.BaseEntityType(type);
			num++;
		}
		return -1;
	}

	private static MethodInfo GetSelectMethod(Type elementType, Type resultType)
	{
		return ExpressionHelperMethods.EnumerableSelectGeneric.MakeGenericMethod(elementType, resultType);
	}

	private static Dictionary<IEdmNavigationProperty, ExpandedNavigationSelectItem> GetPropertiesToExpandInQuery(SelectExpandClause selectExpandClause)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<IEdmNavigationProperty, ExpandedNavigationSelectItem> dictionary = new Dictionary<IEdmNavigationProperty, ExpandedNavigationSelectItem>();
		foreach (SelectItem selectedItem in selectExpandClause.SelectedItems)
		{
			ExpandedNavigationSelectItem val = (ExpandedNavigationSelectItem)(object)((selectedItem is ExpandedNavigationSelectItem) ? selectedItem : null);
			if (val != null)
			{
				SelectExpandNode.ValidatePathIsSupported((ODataPath)(object)((ExpandedReferenceSelectItem)val).PathToNavigationProperty);
				ODataPathSegment lastSegment = ((ODataPath)((ExpandedReferenceSelectItem)val).PathToNavigationProperty).LastSegment;
				NavigationPropertySegment val2 = (NavigationPropertySegment)(object)((lastSegment is NavigationPropertySegment) ? lastSegment : null);
				if (val2 == null)
				{
					throw new ODataException(SRResources.UnsupportedSelectExpandPath);
				}
				dictionary[val2.NavigationProperty] = val;
			}
		}
		return dictionary;
	}

	private static ISet<IEdmStructuralProperty> GetPropertiesToIncludeInQuery(SelectExpandClause selectExpandClause, IEdmEntityType entityType, IEdmEntitySet entitySet, IEdmModel model, out ISet<IEdmStructuralProperty> autoSelectedProperties)
	{
		autoSelectedProperties = new HashSet<IEdmStructuralProperty>();
		HashSet<IEdmStructuralProperty> hashSet = new HashSet<IEdmStructuralProperty>();
		IEnumerable<SelectItem> selectedItems = selectExpandClause.SelectedItems;
		if (!IsSelectAll(selectExpandClause))
		{
			foreach (PathSelectItem item in selectedItems.OfType<PathSelectItem>())
			{
				SelectExpandNode.ValidatePathIsSupported((ODataPath)(object)item.SelectedPath);
				ODataPathSegment lastSegment = ((ODataPath)item.SelectedPath).LastSegment;
				PropertySegment val = (PropertySegment)(object)((lastSegment is PropertySegment) ? lastSegment : null);
				if (val != null)
				{
					hashSet.Add(val.Property);
				}
			}
			foreach (IEdmStructuralProperty item2 in ExtensionMethods.Key(entityType))
			{
				if (!hashSet.Contains(item2))
				{
					autoSelectedProperties.Add(item2);
				}
			}
			if (entitySet != null && model != null)
			{
				IEnumerable<IEdmStructuralProperty> concurrencyProperties = model.GetConcurrencyProperties(entitySet);
				foreach (IEdmStructuralProperty item3 in concurrencyProperties)
				{
					if (!hashSet.Contains(item3))
					{
						autoSelectedProperties.Add(item3);
					}
				}
			}
		}
		return hashSet;
	}

	private static bool IsSelectAll(SelectExpandClause selectExpandClause)
	{
		if (selectExpandClause == null)
		{
			return true;
		}
		if (selectExpandClause.AllSelected || selectExpandClause.SelectedItems.OfType<WildcardSelectItem>().Any())
		{
			return true;
		}
		return false;
	}

	private static Type GetWrapperGenericType(bool isInstancePropertySet, bool isTypeNamePropertySet, bool isContainerPropertySet)
	{
		if (isInstancePropertySet)
		{
			if (!isContainerPropertySet)
			{
				return typeof(SelectAll<>);
			}
			return typeof(SelectAllAndExpand<>);
		}
		if (!isTypeNamePropertySet)
		{
			return typeof(SelectSome<>);
		}
		return typeof(SelectSomeAndInheritance<>);
	}
}
