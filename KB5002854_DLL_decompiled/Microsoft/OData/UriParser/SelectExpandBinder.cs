using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using Microsoft.OData.Edm;
using Microsoft.OData.Metadata;

namespace Microsoft.OData.UriParser;

internal sealed class SelectExpandBinder
{
	private readonly ODataUriParserConfiguration configuration;

	private readonly IEdmNavigationSource navigationSource;

	private readonly IEdmStructuredType edmType;

	private List<ODataPathSegment> parsedSegments = new List<ODataPathSegment>();

	public IEdmModel Model => configuration.Model;

	public IEdmStructuredType EdmType => edmType;

	public IEdmNavigationSource NavigationSource => navigationSource;

	private ODataUriParserSettings Settings => configuration.Settings;

	private ODataUriParserConfiguration Configuration => configuration;

	public SelectExpandBinder(ODataUriParserConfiguration configuration, ODataPathInfo odataPathInfo)
	{
		ExceptionUtils.CheckArgumentNotNull(configuration, "configuration");
		ExceptionUtils.CheckArgumentNotNull<IEdmStructuredType>(odataPathInfo.TargetStructuredType, "edmType");
		this.configuration = configuration;
		edmType = odataPathInfo.TargetStructuredType;
		navigationSource = odataPathInfo.TargetNavigationSource;
		parsedSegments = odataPathInfo.Segments.ToList();
	}

	public SelectExpandClause Bind(ExpandToken tokenIn)
	{
		ExceptionUtils.CheckArgumentNotNull(tokenIn, "tokenIn");
		List<SelectItem> list = new List<SelectItem>();
		if (tokenIn.ExpandTerms.Single().ExpandOption != null)
		{
			list.AddRange(from expandedNavigationSelectItem in tokenIn.ExpandTerms.Single().ExpandOption.ExpandTerms.Select(GenerateExpandItem)
				where expandedNavigationSelectItem != null
				select expandedNavigationSelectItem);
		}
		bool flag = tokenIn.ExpandTerms.Single().SelectOption == null;
		SelectExpandClause selectExpandClause = new SelectExpandClause(list, flag);
		if (!flag)
		{
			SelectBinder selectBinder = new SelectBinder(Model, EdmType, Configuration.Settings.SelectExpandLimit, selectExpandClause, configuration.Resolver);
			selectBinder.Bind(tokenIn.ExpandTerms.Single().SelectOption);
		}
		return selectExpandClause;
	}

	private SelectExpandClause BindSubLevel(ExpandToken tokenIn)
	{
		List<SelectItem> selectedItems = (from expandedNavigationSelectItem in tokenIn.ExpandTerms.Select(GenerateExpandItem)
			where expandedNavigationSelectItem != null
			select expandedNavigationSelectItem).ToList();
		return new SelectExpandClause(selectedItems, allSelected: true);
	}

	private SelectExpandClause GenerateSubExpand(ExpandTermToken tokenIn)
	{
		SelectExpandBinder selectExpandBinder = new SelectExpandBinder(Configuration, new ODataPathInfo(new ODataPath(parsedSegments)));
		return selectExpandBinder.BindSubLevel(tokenIn.ExpandOption);
	}

	private SelectExpandClause DecorateExpandWithSelect(SelectExpandClause subExpand, IEdmNavigationProperty currentNavProp, SelectToken select)
	{
		SelectBinder selectBinder = new SelectBinder(Model, (IEdmStructuredType)(object)ExtensionMethods.ToEntityType(currentNavProp), Settings.SelectExpandLimit, subExpand, configuration.Resolver);
		return selectBinder.Bind(select);
	}

	private SelectExpandClause BuildDefaultSubExpand()
	{
		return new SelectExpandClause(new Collection<SelectItem>(), allSelected: true);
	}

	private SelectItem GenerateExpandItem(ExpandTermToken tokenIn)
	{
		ExceptionUtils.CheckArgumentNotNull(tokenIn, "tokenIn");
		PathSegmentToken pathToNavProp = tokenIn.PathToNavProp;
		IEdmStructuredType currentLevelType = EdmType;
		List<ODataPathSegment> list = new List<ODataPathSegment>();
		PathSegmentToken firstNonTypeToken = pathToNavProp;
		if (pathToNavProp.IsNamespaceOrContainerQualified())
		{
			list.AddRange(SelectExpandPathBinder.FollowTypeSegments(pathToNavProp, Model, Settings.SelectExpandLimit, configuration.Resolver, ref currentLevelType, out firstNonTypeToken));
		}
		IEdmProperty val = configuration.Resolver.ResolveProperty(currentLevelType, firstNonTypeToken.Identifier);
		if (val == null)
		{
			throw new ODataException(Strings.MetadataBinder_PropertyNotDeclared(ExtensionMethods.FullTypeName((IEdmType)(object)currentLevelType), pathToNavProp.Identifier));
		}
		IEdmNavigationProperty val2 = (IEdmNavigationProperty)(object)((val is IEdmNavigationProperty) ? val : null);
		IEdmStructuralProperty val3 = (IEdmStructuralProperty)(object)((val is IEdmStructuralProperty) ? val : null);
		if (val2 == null && val3 == null)
		{
			throw new ODataException(Strings.ExpandItemBinder_PropertyIsNotANavigationPropertyOrComplexProperty(pathToNavProp.Identifier, ExtensionMethods.FullTypeName((IEdmType)(object)currentLevelType)));
		}
		if (val3 != null)
		{
			val2 = ParseComplexTypesBeforeNavigation(val3, ref firstNonTypeToken, list);
		}
		if (firstNonTypeToken.NextToken != null && firstNonTypeToken.NextToken.NextToken != null)
		{
			throw new ODataException(Strings.ExpandItemBinder_TraversingMultipleNavPropsInTheSamePath);
		}
		bool flag = false;
		if (firstNonTypeToken.NextToken != null)
		{
			if (!(firstNonTypeToken.NextToken.Identifier == "$ref"))
			{
				throw new ODataException(Strings.ExpandItemBinder_TraversingMultipleNavPropsInTheSamePath);
			}
			flag = true;
		}
		parsedSegments.AddRange(list);
		IEdmNavigationSource targetNavigationSource = null;
		if (NavigationSource != null)
		{
			targetNavigationSource = NavigationSource.FindNavigationTarget(val2, BindingPathHelper.MatchBindingPath, parsedSegments, out var _);
		}
		NavigationPropertySegment item = new NavigationPropertySegment(val2, targetNavigationSource);
		list.Add(item);
		parsedSegments.Add(item);
		ODataExpandPath pathToNavigationProperty = new ODataExpandPath(list);
		FilterClause filterOption = null;
		if (tokenIn.FilterOption != null)
		{
			MetadataBinder metadataBinder = BuildNewMetadataBinder(targetNavigationSource);
			FilterBinder filterBinder = new FilterBinder(metadataBinder.Bind, metadataBinder.BindingState);
			filterOption = filterBinder.BindFilter(tokenIn.FilterOption);
		}
		OrderByClause orderByOption = null;
		if (tokenIn.OrderByOptions != null)
		{
			MetadataBinder metadataBinder2 = BuildNewMetadataBinder(targetNavigationSource);
			OrderByBinder orderByBinder = new OrderByBinder(metadataBinder2.Bind);
			orderByOption = orderByBinder.BindOrderBy(metadataBinder2.BindingState, tokenIn.OrderByOptions);
		}
		SearchClause searchOption = null;
		if (tokenIn.SearchOption != null)
		{
			MetadataBinder metadataBinder3 = BuildNewMetadataBinder(targetNavigationSource);
			SearchBinder searchBinder = new SearchBinder(metadataBinder3.Bind);
			searchOption = searchBinder.BindSearch(tokenIn.SearchOption);
		}
		if (flag)
		{
			return new ExpandedReferenceSelectItem(pathToNavigationProperty, targetNavigationSource, filterOption, orderByOption, tokenIn.TopOption, tokenIn.SkipOption, tokenIn.CountQueryOption, searchOption);
		}
		SelectExpandClause subExpand = ((tokenIn.ExpandOption == null) ? BuildDefaultSubExpand() : GenerateSubExpand(tokenIn));
		subExpand = DecorateExpandWithSelect(subExpand, val2, tokenIn.SelectOption);
		LevelsClause levelsOption = ParseLevels(tokenIn.LevelsOption, (IEdmType)(object)currentLevelType, val2);
		return new ExpandedNavigationSelectItem(pathToNavigationProperty, targetNavigationSource, subExpand, filterOption, orderByOption, tokenIn.TopOption, tokenIn.SkipOption, tokenIn.CountQueryOption, searchOption, levelsOption);
	}

	private IEdmNavigationProperty ParseComplexTypesBeforeNavigation(IEdmStructuralProperty edmProperty, ref PathSegmentToken currentToken, List<ODataPathSegment> pathSoFar)
	{
		pathSoFar.Add(new PropertySegment(edmProperty));
		if (currentToken.NextToken == null)
		{
			throw new ODataException(Strings.ExpandItemBinder_PropertyIsNotANavigationPropertyOrComplexProperty(currentToken.Identifier, ExtensionMethods.FullTypeName((IEdmType)(object)((IEdmProperty)edmProperty).DeclaringType)));
		}
		currentToken = currentToken.NextToken;
		IEdmType definition = ((IEdmProperty)edmProperty).Type.Definition;
		IEdmCollectionType val = (IEdmCollectionType)(object)((definition is IEdmCollectionType) ? definition : null);
		if (val != null)
		{
			definition = val.ElementType.Definition;
		}
		IEdmStructuredType currentLevelType = (IEdmStructuredType)(object)((definition is IEdmStructuredType) ? definition : null);
		if (currentLevelType == null)
		{
			throw new ODataException(Strings.ExpandItemBinder_InvaidSegmentInExpand(currentToken.Identifier));
		}
		if (currentToken.IsNamespaceOrContainerQualified())
		{
			pathSoFar.AddRange(SelectExpandPathBinder.FollowTypeSegments(currentToken, Model, Settings.SelectExpandLimit, configuration.Resolver, ref currentLevelType, out currentToken));
		}
		IEdmProperty val2 = configuration.Resolver.ResolveProperty(currentLevelType, currentToken.Identifier);
		if (edmProperty == null)
		{
			throw new ODataException(Strings.MetadataBinder_PropertyNotDeclared(ExtensionMethods.FullTypeName((IEdmType)(object)currentLevelType), currentToken.Identifier));
		}
		IEdmStructuralProperty val3 = (IEdmStructuralProperty)(object)((val2 is IEdmStructuralProperty) ? val2 : null);
		if (val3 != null)
		{
			val2 = (IEdmProperty)(object)ParseComplexTypesBeforeNavigation(val3, ref currentToken, pathSoFar);
		}
		IEdmNavigationProperty val4 = (IEdmNavigationProperty)(object)((val2 is IEdmNavigationProperty) ? val2 : null);
		if (val4 != null)
		{
			return val4;
		}
		throw new ODataException(Strings.ExpandItemBinder_PropertyIsNotANavigationPropertyOrComplexProperty(currentToken.Identifier, ExtensionMethods.FullTypeName((IEdmType)(object)currentLevelType)));
	}

	private LevelsClause ParseLevels(long? levelsOption, IEdmType sourceType, IEdmNavigationProperty property)
	{
		if (!levelsOption.HasValue)
		{
			return null;
		}
		IEdmType val = (IEdmType)(object)ExtensionMethods.ToEntityType(property);
		if (sourceType != null && val != null && !UriEdmHelpers.IsRelatedTo(sourceType, val))
		{
			throw new ODataException(Strings.ExpandItemBinder_LevelsNotAllowedOnIncompatibleRelatedType(((IEdmNamedElement)property).Name, ExtensionMethods.FullTypeName(val), ExtensionMethods.FullTypeName(sourceType)));
		}
		return new LevelsClause(levelsOption.Value < 0, levelsOption.Value);
	}

	[SuppressMessage("DataWeb.Usage", "AC0003:MethodCallNotAllowed", Justification = "Rule only applies to ODataLib Serialization code.")]
	private MetadataBinder BuildNewMetadataBinder(IEdmNavigationSource targetNavigationSource)
	{
		BindingState bindingState = new BindingState(configuration);
		bindingState.ImplicitRangeVariable = NodeFactory.CreateImplicitRangeVariable(((IEdmType)(object)ExtensionMethods.EntityType(targetNavigationSource)).ToTypeReference(), targetNavigationSource);
		BindingState bindingState2 = bindingState;
		bindingState2.RangeVariables.Push(bindingState2.ImplicitRangeVariable);
		return new MetadataBinder(bindingState2);
	}
}
