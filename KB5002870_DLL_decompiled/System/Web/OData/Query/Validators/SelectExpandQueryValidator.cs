using System.Collections.Generic;
using System.Linq;
using System.Web.Http;
using System.Web.OData.Formatter;
using System.Web.OData.Properties;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OData;
using Microsoft.OData.Edm;
using Microsoft.OData.UriParser;

namespace System.Web.OData.Query.Validators;

public class SelectExpandQueryValidator
{
	private readonly DefaultQuerySettings _defaultQuerySettings;

	private readonly FilterQueryValidator _filterQueryValidator;

	private OrderByModelLimitationsValidator _orderByQueryValidator;

	private SelectExpandQueryOption _selectExpandQueryOption;

	public SelectExpandQueryValidator(DefaultQuerySettings defaultQuerySettings)
	{
		_defaultQuerySettings = defaultQuerySettings;
		_filterQueryValidator = new FilterQueryValidator(_defaultQuerySettings);
	}

	public virtual void Validate(SelectExpandQueryOption selectExpandQueryOption, ODataValidationSettings validationSettings)
	{
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		if (selectExpandQueryOption == null)
		{
			throw Error.ArgumentNull("selectExpandQueryOption");
		}
		if (validationSettings == null)
		{
			throw Error.ArgumentNull("validationSettings");
		}
		_orderByQueryValidator = new OrderByModelLimitationsValidator(selectExpandQueryOption.Context, _defaultQuerySettings.EnableOrderBy);
		_selectExpandQueryOption = selectExpandQueryOption;
		ValidateRestrictions(null, 0, selectExpandQueryOption.SelectExpandClause, null, validationSettings);
		if (validationSettings.MaxExpansionDepth > 0)
		{
			if (selectExpandQueryOption.LevelsMaxLiteralExpansionDepth < 0)
			{
				selectExpandQueryOption.LevelsMaxLiteralExpansionDepth = validationSettings.MaxExpansionDepth;
			}
			else if (selectExpandQueryOption.LevelsMaxLiteralExpansionDepth > validationSettings.MaxExpansionDepth)
			{
				throw new ODataException(Error.Format(SRResources.InvalidExpansionDepthValue, "LevelsMaxLiteralExpansionDepth", "MaxExpansionDepth"));
			}
			ValidateDepth(selectExpandQueryOption.SelectExpandClause, validationSettings.MaxExpansionDepth);
		}
	}

	internal static SelectExpandQueryValidator GetSelectExpandQueryValidator(ODataQueryContext context)
	{
		if (context == null)
		{
			return new SelectExpandQueryValidator(new DefaultQuerySettings());
		}
		if (context.RequestContainer != null)
		{
			return ServiceProviderServiceExtensions.GetRequiredService<SelectExpandQueryValidator>(context.RequestContainer);
		}
		return new SelectExpandQueryValidator(context.DefaultQuerySettings);
	}

	private static void ValidateDepth(SelectExpandClause selectExpand, int maxDepth)
	{
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		Stack<Tuple<int, SelectExpandClause>> stack = new Stack<Tuple<int, SelectExpandClause>>();
		stack.Push(Tuple.Create<int, SelectExpandClause>(0, selectExpand));
		while (stack.Count > 0)
		{
			Tuple<int, SelectExpandClause> tuple = stack.Pop();
			int currentDepth = tuple.Item1;
			SelectExpandClause item = tuple.Item2;
			ExpandedNavigationSelectItem[] array = item.SelectedItems.OfType<ExpandedNavigationSelectItem>().ToArray();
			if (array.Length > 0 && ((currentDepth == maxDepth && array.Any((ExpandedNavigationSelectItem expandItem) => expandItem.LevelsOption == null || expandItem.LevelsOption.IsMaxLevel || expandItem.LevelsOption.Level != 0)) || array.Any((ExpandedNavigationSelectItem expandItem) => expandItem.LevelsOption != null && !expandItem.LevelsOption.IsMaxLevel && (expandItem.LevelsOption.Level > int.MaxValue || expandItem.LevelsOption.Level + currentDepth > maxDepth))))
			{
				throw new ODataException(Error.Format(SRResources.MaxExpandDepthExceeded, maxDepth, "MaxExpansionDepth"));
			}
			ExpandedNavigationSelectItem[] array2 = array;
			foreach (ExpandedNavigationSelectItem val in array2)
			{
				int num2 = currentDepth + 1;
				if (val.LevelsOption != null && !val.LevelsOption.IsMaxLevel)
				{
					num2 = num2 + (int)val.LevelsOption.Level - 1;
				}
				stack.Push(Tuple.Create<int, SelectExpandClause>(num2, val.SelectAndExpand));
			}
		}
	}

	private void ValidateTopInExpand(IEdmProperty property, IEdmStructuredType structuredType, IEdmModel edmModel, long? topOption)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (topOption.HasValue && EdmLibHelpers.IsTopLimitExceeded(property, structuredType, edmModel, (int)topOption.Value, _defaultQuerySettings, out var maxTop))
		{
			throw new ODataException(Error.Format(SRResources.SkipTopLimitExceeded, maxTop, AllowedQueryOptions.Top, topOption.Value));
		}
	}

	private void ValidateCountInExpand(IEdmProperty property, IEdmStructuredType structuredType, IEdmModel edmModel, bool? countOption)
	{
		bool? flag = countOption;
		if (flag == true && flag.HasValue && EdmLibHelpers.IsNotCountable(property, structuredType, edmModel, _defaultQuerySettings.EnableCount))
		{
			throw new InvalidOperationException(Error.Format(SRResources.NotCountablePropertyUsedForCount, ((IEdmNamedElement)property).Name));
		}
	}

	private void ValidateOrderByInExpand(IEdmProperty property, IEdmStructuredType structuredType, OrderByClause orderByClause)
	{
		if (orderByClause != null)
		{
			_orderByQueryValidator.TryValidate(property, structuredType, orderByClause, explicitPropertiesDefined: false);
		}
	}

	private void ValidateFilterInExpand(IEdmProperty property, IEdmStructuredType structuredType, IEdmModel edmModel, FilterClause filterClause, ODataValidationSettings validationSettings)
	{
		if (filterClause != null)
		{
			_filterQueryValidator.Validate(property, structuredType, filterClause, validationSettings, edmModel);
		}
	}

	private void ValidateSelectItem(SelectItem selectItem, IEdmProperty pathProperty, IEdmStructuredType pathStructuredType, IEdmModel edmModel)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		PathSelectItem val = (PathSelectItem)(object)((selectItem is PathSelectItem) ? selectItem : null);
		if (val != null)
		{
			ODataPathSegment lastSegment = ((ODataPath)val.SelectedPath).LastSegment;
			NavigationPropertySegment val2 = (NavigationPropertySegment)(object)((lastSegment is NavigationPropertySegment) ? lastSegment : null);
			if (val2 != null)
			{
				IEdmNavigationProperty navigationProperty = val2.NavigationProperty;
				if (EdmLibHelpers.IsNotNavigable((IEdmProperty)(object)navigationProperty, edmModel))
				{
					throw new ODataException(Error.Format(SRResources.NotNavigablePropertyUsedInNavigation, ((IEdmNamedElement)navigationProperty).Name));
				}
			}
			else
			{
				PropertySegment val3 = (PropertySegment)(object)((lastSegment is PropertySegment) ? lastSegment : null);
				if (val3 != null && EdmLibHelpers.IsNotSelectable((IEdmProperty)(object)val3.Property, pathProperty, pathStructuredType, edmModel, _defaultQuerySettings.EnableSelect))
				{
					throw new ODataException(Error.Format(SRResources.NotSelectablePropertyUsedInSelect, ((IEdmNamedElement)val3.Property).Name));
				}
			}
			return;
		}
		WildcardSelectItem val4 = (WildcardSelectItem)(object)((selectItem is WildcardSelectItem) ? selectItem : null);
		if (val4 == null)
		{
			return;
		}
		foreach (IEdmStructuralProperty item in ExtensionMethods.StructuralProperties(pathStructuredType))
		{
			if (EdmLibHelpers.IsNotSelectable((IEdmProperty)(object)item, pathProperty, pathStructuredType, edmModel, _defaultQuerySettings.EnableSelect))
			{
				throw new ODataException(Error.Format(SRResources.NotSelectablePropertyUsedInSelect, ((IEdmNamedElement)item).Name));
			}
		}
	}

	private void ValidateLevelsOption(LevelsClause levelsClause, int depth, int currentDepth, IEdmModel edmModel, IEdmNavigationProperty property)
	{
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		if (EdmLibHelpers.IsExpandable(((IEdmNamedElement)property).Name, (IEdmProperty)(object)property, (IEdmStructuredType)(object)ExtensionMethods.ToEntityType(property), edmModel, out var expandConfiguration))
		{
			int maxDepth = expandConfiguration.MaxDepth;
			if (maxDepth > 0 && maxDepth < depth)
			{
				depth = maxDepth;
			}
			if ((depth == 0 && levelsClause.IsMaxLevel) || depth < levelsClause.Level)
			{
				throw new ODataException(Error.Format(SRResources.MaxExpandDepthExceeded, currentDepth + depth, "MaxExpansionDepth"));
			}
		}
		else if (!_defaultQuerySettings.EnableExpand || (expandConfiguration != null && expandConfiguration.ExpandType == SelectExpandType.Disabled))
		{
			throw new ODataException(Error.Format(SRResources.NotExpandablePropertyUsedInExpand, ((IEdmNamedElement)property).Name));
		}
	}

	private void ValidateOtherQueryOptionInExpand(IEdmNavigationProperty property, IEdmModel edmModel, ExpandedNavigationSelectItem expandItem, ODataValidationSettings validationSettings)
	{
		ValidateTopInExpand((IEdmProperty)(object)property, (IEdmStructuredType)(object)ExtensionMethods.ToEntityType(property), edmModel, ((ExpandedReferenceSelectItem)expandItem).TopOption);
		ValidateCountInExpand((IEdmProperty)(object)property, (IEdmStructuredType)(object)ExtensionMethods.ToEntityType(property), edmModel, ((ExpandedReferenceSelectItem)expandItem).CountOption);
		ValidateOrderByInExpand((IEdmProperty)(object)property, (IEdmStructuredType)(object)ExtensionMethods.ToEntityType(property), ((ExpandedReferenceSelectItem)expandItem).OrderByOption);
		ValidateFilterInExpand((IEdmProperty)(object)property, (IEdmStructuredType)(object)ExtensionMethods.ToEntityType(property), edmModel, ((ExpandedReferenceSelectItem)expandItem).FilterOption, validationSettings);
	}

	private void ValidateRestrictions(int? remainDepth, int currentDepth, SelectExpandClause selectExpandClause, IEdmNavigationProperty navigationProperty, ODataValidationSettings validationSettings)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Expected O, but got Unknown
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		IEdmModel model = _selectExpandQueryOption.Context.Model;
		int? num = remainDepth;
		if (remainDepth < 0)
		{
			throw new ODataException(Error.Format(SRResources.MaxExpandDepthExceeded, currentDepth - 1, "MaxExpansionDepth"));
		}
		IEdmProperty val;
		IEdmStructuredType val2;
		if (navigationProperty == null)
		{
			val = _selectExpandQueryOption.Context.TargetProperty;
			val2 = _selectExpandQueryOption.Context.TargetStructuredType;
		}
		else
		{
			val = (IEdmProperty)(object)navigationProperty;
			val2 = (IEdmStructuredType)(object)ExtensionMethods.ToEntityType(navigationProperty);
		}
		foreach (SelectItem selectedItem in selectExpandClause.SelectedItems)
		{
			ExpandedNavigationSelectItem val3 = (ExpandedNavigationSelectItem)(object)((selectedItem is ExpandedNavigationSelectItem) ? selectedItem : null);
			if (val3 != null)
			{
				NavigationPropertySegment val4 = (NavigationPropertySegment)((ODataPath)((ExpandedReferenceSelectItem)val3).PathToNavigationProperty).LastSegment;
				IEdmNavigationProperty navigationProperty2 = val4.NavigationProperty;
				if (EdmLibHelpers.IsNotExpandable((IEdmProperty)(object)navigationProperty2, model))
				{
					throw new ODataException(Error.Format(SRResources.NotExpandablePropertyUsedInExpand, ((IEdmNamedElement)navigationProperty2).Name));
				}
				if (model != null)
				{
					ValidateOtherQueryOptionInExpand(navigationProperty2, model, val3, validationSettings);
					ExpandConfiguration expandConfiguration;
					bool flag = EdmLibHelpers.IsExpandable(((IEdmNamedElement)navigationProperty2).Name, val, val2, model, out expandConfiguration);
					if (flag)
					{
						int maxDepth = expandConfiguration.MaxDepth;
						if (maxDepth > 0 && (!remainDepth.HasValue || maxDepth < remainDepth))
						{
							remainDepth = maxDepth;
						}
					}
					else if (!flag && (!_defaultQuerySettings.EnableExpand || (expandConfiguration != null && expandConfiguration.ExpandType == SelectExpandType.Disabled)))
					{
						throw new ODataException(Error.Format(SRResources.NotExpandablePropertyUsedInExpand, ((IEdmNamedElement)navigationProperty2).Name));
					}
				}
				if (remainDepth.HasValue)
				{
					remainDepth--;
					if (val3.LevelsOption != null)
					{
						ValidateLevelsOption(val3.LevelsOption, remainDepth.Value, currentDepth + 1, model, navigationProperty2);
					}
				}
				ValidateRestrictions(remainDepth, currentDepth + 1, val3.SelectAndExpand, navigationProperty2, validationSettings);
				remainDepth = num;
			}
			ValidateSelectItem(selectedItem, val, val2, model);
		}
	}
}
