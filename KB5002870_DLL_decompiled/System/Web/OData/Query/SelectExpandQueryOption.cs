using System.Collections.Generic;
using System.Linq;
using System.Web.Http;
using System.Web.OData.Formatter;
using System.Web.OData.Properties;
using System.Web.OData.Query.Expressions;
using System.Web.OData.Query.Validators;
using Microsoft.OData.Edm;
using Microsoft.OData.UriParser;

namespace System.Web.OData.Query;

public class SelectExpandQueryOption
{
	private SelectExpandClause _selectExpandClause;

	private ODataQueryOptionParser _queryOptionParser;

	private int _levelsMaxLiteralExpansionDepth = -1;

	public ODataQueryContext Context { get; private set; }

	public string RawSelect { get; private set; }

	public string RawExpand { get; private set; }

	public SelectExpandQueryValidator Validator { get; set; }

	public SelectExpandClause SelectExpandClause
	{
		get
		{
			if (_selectExpandClause == null)
			{
				_selectExpandClause = _queryOptionParser.ParseSelectAndExpand();
			}
			return _selectExpandClause;
		}
	}

	public int LevelsMaxLiteralExpansionDepth
	{
		get
		{
			return _levelsMaxLiteralExpansionDepth;
		}
		set
		{
			if (value < 0)
			{
				throw Error.ArgumentMustBeGreaterThanOrEqualTo("LevelsMaxLiteralExpansionDepth", value, 0);
			}
			_levelsMaxLiteralExpansionDepth = value;
		}
	}

	public SelectExpandQueryOption(string select, string expand, ODataQueryContext context, ODataQueryOptionParser queryOptionParser)
	{
		if (context == null)
		{
			throw Error.ArgumentNull("context");
		}
		if (string.IsNullOrEmpty(select) && string.IsNullOrEmpty(expand))
		{
			throw Error.Argument(SRResources.SelectExpandEmptyOrNull);
		}
		if (queryOptionParser == null)
		{
			throw Error.ArgumentNull("queryOptionParser");
		}
		IEdmType elementType = context.ElementType;
		IEdmEntityType val = (IEdmEntityType)(object)((elementType is IEdmEntityType) ? elementType : null);
		if (val == null)
		{
			throw Error.Argument("context", SRResources.SelectNonEntity, ToTraceStringExtensionMethods.ToTraceString(context.ElementType));
		}
		Context = context;
		RawSelect = select;
		RawExpand = expand;
		Validator = SelectExpandQueryValidator.GetSelectExpandQueryValidator(context);
		_queryOptionParser = queryOptionParser;
	}

	internal SelectExpandQueryOption(string select, string expand, ODataQueryContext context, SelectExpandClause selectExpandClause)
		: this(select, expand, context)
	{
		_selectExpandClause = selectExpandClause;
	}

	internal SelectExpandQueryOption(string select, string expand, ODataQueryContext context)
	{
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Expected O, but got Unknown
		if (context == null)
		{
			throw Error.ArgumentNull("context");
		}
		if (string.IsNullOrEmpty(select) && string.IsNullOrEmpty(expand))
		{
			throw Error.Argument(SRResources.SelectExpandEmptyOrNull);
		}
		IEdmType elementType = context.ElementType;
		IEdmEntityType val = (IEdmEntityType)(object)((elementType is IEdmEntityType) ? elementType : null);
		if (val == null)
		{
			throw Error.Argument("context", SRResources.SelectNonEntity, ToTraceStringExtensionMethods.ToTraceString(context.ElementType));
		}
		Context = context;
		RawSelect = select;
		RawExpand = expand;
		Validator = SelectExpandQueryValidator.GetSelectExpandQueryValidator(context);
		_queryOptionParser = new ODataQueryOptionParser(context.Model, context.ElementType, context.NavigationSource, (IDictionary<string, string>)new Dictionary<string, string>
		{
			{ "$select", select },
			{ "$expand", expand }
		});
	}

	public IQueryable ApplyTo(IQueryable queryable, ODataQuerySettings settings)
	{
		if (queryable == null)
		{
			throw Error.ArgumentNull("queryable");
		}
		if (settings == null)
		{
			throw Error.ArgumentNull("settings");
		}
		if (Context.ElementClrType == null)
		{
			throw Error.NotSupported(SRResources.ApplyToOnUntypedQueryOption, "ApplyTo");
		}
		ODataQuerySettings settings2 = Context.UpdateQuerySettings(settings, queryable);
		return SelectExpandBinder.Bind(queryable, settings2, this);
	}

	public object ApplyTo(object entity, ODataQuerySettings settings)
	{
		if (entity == null)
		{
			throw Error.ArgumentNull("entity");
		}
		if (settings == null)
		{
			throw Error.ArgumentNull("settings");
		}
		if (Context.ElementClrType == null)
		{
			throw Error.NotSupported(SRResources.ApplyToOnUntypedQueryOption, "ApplyTo");
		}
		ODataQuerySettings settings2 = Context.UpdateQuerySettings(settings, null);
		return SelectExpandBinder.Bind(entity, settings2, this);
	}

	public void Validate(ODataValidationSettings validationSettings)
	{
		if (validationSettings == null)
		{
			throw Error.ArgumentNull("validationSettings");
		}
		if (Validator != null)
		{
			Validator.Validate(this, validationSettings);
		}
	}

	internal SelectExpandClause ProcessLevels()
	{
		ModelBoundQuerySettings modelBoundQuerySettings = EdmLibHelpers.GetModelBoundQuerySettings(Context.TargetProperty, Context.TargetStructuredType, Context.Model, Context.DefaultQuerySettings);
		bool levelsEncountered;
		bool isMaxLevel;
		return ProcessLevels(SelectExpandClause, (LevelsMaxLiteralExpansionDepth < 0) ? 2 : LevelsMaxLiteralExpansionDepth, modelBoundQuerySettings, out levelsEncountered, out isMaxLevel);
	}

	private SelectExpandClause ProcessLevels(SelectExpandClause selectExpandClause, int levelsMaxLiteralExpansionDepth, ModelBoundQuerySettings querySettings, out bool levelsEncountered, out bool isMaxLevel)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		levelsEncountered = false;
		isMaxLevel = false;
		if (selectExpandClause == null)
		{
			return null;
		}
		IEnumerable<SelectItem> enumerable = ProcessLevels(selectExpandClause.SelectedItems, levelsMaxLiteralExpansionDepth, querySettings, out levelsEncountered, out isMaxLevel);
		if (enumerable == null)
		{
			return null;
		}
		if (levelsEncountered)
		{
			return new SelectExpandClause(enumerable, selectExpandClause.AllSelected);
		}
		return selectExpandClause;
	}

	private IEnumerable<SelectItem> ProcessLevels(IEnumerable<SelectItem> selectItems, int levelsMaxLiteralExpansionDepth, ModelBoundQuerySettings querySettings, out bool levelsEncountered, out bool isMaxLevel)
	{
		levelsEncountered = false;
		isMaxLevel = false;
		IList<SelectItem> list = new List<SelectItem>();
		foreach (SelectItem selectItem in selectItems)
		{
			ExpandedNavigationSelectItem val = (ExpandedNavigationSelectItem)(object)((selectItem is ExpandedNavigationSelectItem) ? selectItem : null);
			if (val == null)
			{
				list.Add(selectItem);
				continue;
			}
			bool levelsEncounteredInExpand;
			bool isMaxLevelInExpand;
			ExpandedNavigationSelectItem val2 = ProcessLevels(val, levelsMaxLiteralExpansionDepth, querySettings, out levelsEncounteredInExpand, out isMaxLevelInExpand);
			if (val.LevelsOption != null && val.LevelsOption.Level > 0 && val2 == null)
			{
				return null;
			}
			if (val.LevelsOption != null)
			{
				isMaxLevel = isMaxLevel || isMaxLevelInExpand;
			}
			levelsEncountered = levelsEncountered || levelsEncounteredInExpand;
			if (val2 != null)
			{
				list.Add((SelectItem)(object)val2);
			}
		}
		return list;
	}

	private void GetAutoSelectExpandItems(IEdmEntityType baseEntityType, IEdmModel model, IEdmNavigationSource navigationSource, bool isAllSelected, ModelBoundQuerySettings modelBoundQuerySettings, int depth, out List<SelectItem> autoSelectItems, out List<SelectItem> autoExpandItems)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected O, but got Unknown
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected O, but got Unknown
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected O, but got Unknown
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Expected O, but got Unknown
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Expected O, but got Unknown
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Expected O, but got Unknown
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Expected O, but got Unknown
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Expected O, but got Unknown
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Expected O, but got Unknown
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Expected O, but got Unknown
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Expected O, but got Unknown
		autoSelectItems = new List<SelectItem>();
		IEnumerable<IEdmStructuralProperty> autoSelectProperties = EdmLibHelpers.GetAutoSelectProperties(null, (IEdmStructuredType)(object)baseEntityType, model, modelBoundQuerySettings);
		foreach (IEdmStructuralProperty item3 in autoSelectProperties)
		{
			List<ODataPathSegment> list = new List<ODataPathSegment>();
			list.Add((ODataPathSegment)new PropertySegment(item3));
			List<ODataPathSegment> list2 = list;
			PathSelectItem item = new PathSelectItem(new ODataSelectPath((IEnumerable<ODataPathSegment>)list2));
			autoSelectItems.Add((SelectItem)(object)item);
		}
		autoExpandItems = new List<SelectItem>();
		depth--;
		if (depth < 0)
		{
			return;
		}
		IEnumerable<IEdmNavigationProperty> autoExpandNavigationProperties = EdmLibHelpers.GetAutoExpandNavigationProperties(null, (IEdmStructuredType)(object)baseEntityType, model, !isAllSelected, modelBoundQuerySettings);
		foreach (IEdmNavigationProperty item4 in autoExpandNavigationProperties)
		{
			IEdmNavigationSource val = navigationSource.FindNavigationTarget(item4);
			if (val != null)
			{
				List<ODataPathSegment> list3 = new List<ODataPathSegment>();
				list3.Add((ODataPathSegment)new NavigationPropertySegment(item4, val));
				List<ODataPathSegment> list4 = list3;
				ODataExpandPath val2 = new ODataExpandPath((IEnumerable<ODataPathSegment>)list4);
				SelectExpandClause val3 = new SelectExpandClause((IEnumerable<SelectItem>)new List<SelectItem>(), true);
				ExpandedNavigationSelectItem val4 = new ExpandedNavigationSelectItem(val2, val, val3);
				modelBoundQuerySettings = EdmLibHelpers.GetModelBoundQuerySettings((IEdmProperty)(object)item4, (IEdmStructuredType)(object)ExtensionMethods.ToEntityType(item4), model);
				int maxExpandDepth = GetMaxExpandDepth(modelBoundQuerySettings, ((IEdmNamedElement)item4).Name);
				if (maxExpandDepth != 0 && maxExpandDepth < depth)
				{
					depth = maxExpandDepth;
				}
				GetAutoSelectExpandItems(ExtensionMethods.EntityType(val), model, ((ExpandedReferenceSelectItem)val4).NavigationSource, isAllSelected: true, modelBoundQuerySettings, depth, out var autoSelectItems2, out var autoExpandItems2);
				val3 = new SelectExpandClause(autoSelectItems2.Concat(autoExpandItems2), autoSelectItems2.Count == 0);
				val4 = new ExpandedNavigationSelectItem(val2, val, val3);
				autoExpandItems.Add((SelectItem)(object)val4);
				if (!isAllSelected || autoSelectProperties.Count() != 0)
				{
					PathSelectItem item2 = new PathSelectItem(new ODataSelectPath((IEnumerable<ODataPathSegment>)list4));
					autoExpandItems.Add((SelectItem)(object)item2);
				}
			}
		}
	}

	private ExpandedNavigationSelectItem ProcessLevels(ExpandedNavigationSelectItem expandItem, int levelsMaxLiteralExpansionDepth, ModelBoundQuerySettings querySettings, out bool levelsEncounteredInExpand, out bool isMaxLevelInExpand)
	{
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Expected O, but got Unknown
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Expected O, but got Unknown
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Expected O, but got Unknown
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Expected O, but got Unknown
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Expected O, but got Unknown
		//IL_0261: Unknown result type (might be due to invalid IL or missing references)
		//IL_0267: Expected O, but got Unknown
		isMaxLevelInExpand = false;
		int num;
		if (expandItem.LevelsOption == null)
		{
			levelsEncounteredInExpand = false;
			num = 1;
		}
		else
		{
			levelsEncounteredInExpand = true;
			if (expandItem.LevelsOption.IsMaxLevel)
			{
				isMaxLevelInExpand = true;
				num = levelsMaxLiteralExpansionDepth;
			}
			else
			{
				num = (int)expandItem.LevelsOption.Level;
			}
		}
		if (num <= 0 || num > levelsMaxLiteralExpansionDepth)
		{
			return null;
		}
		ExpandedNavigationSelectItem val = null;
		SelectExpandClause val2 = null;
		SelectExpandClause val3 = null;
		bool levelsEncountered = false;
		bool isMaxLevel = false;
		IEdmEntityType baseEntityType = ExtensionMethods.EntityType(((ExpandedReferenceSelectItem)expandItem).NavigationSource);
		ODataPathSegment lastSegment = ((ODataPath)((ExpandedReferenceSelectItem)expandItem).PathToNavigationProperty).LastSegment;
		IEdmNavigationProperty navigationProperty = ((NavigationPropertySegment)((lastSegment is NavigationPropertySegment) ? lastSegment : null)).NavigationProperty;
		ModelBoundQuerySettings modelBoundQuerySettings = EdmLibHelpers.GetModelBoundQuerySettings((IEdmProperty)(object)navigationProperty, (IEdmStructuredType)(object)ExtensionMethods.ToEntityType(navigationProperty), Context.Model);
		while (val3 == null && num > 0)
		{
			val3 = ProcessLevels(expandItem.SelectAndExpand, levelsMaxLiteralExpansionDepth - num, modelBoundQuerySettings, out levelsEncountered, out isMaxLevel);
			num--;
		}
		if (val3 == null)
		{
			return null;
		}
		num++;
		int num2 = GetMaxExpandDepth(querySettings, ((IEdmNamedElement)navigationProperty).Name);
		if (num2 == 0 || levelsMaxLiteralExpansionDepth > num2)
		{
			num2 = levelsMaxLiteralExpansionDepth;
		}
		GetAutoSelectExpandItems(baseEntityType, Context.Model, ((ExpandedReferenceSelectItem)expandItem).NavigationSource, val3.AllSelected, modelBoundQuerySettings, num2 - 1, out var autoSelectItems, out var autoExpandItems);
		if (expandItem.SelectAndExpand.SelectedItems.Any((SelectItem it) => it is PathSelectItem))
		{
			autoSelectItems.Clear();
		}
		if (num > 1)
		{
			RemoveSameExpandItem(navigationProperty, autoExpandItems);
		}
		List<SelectItem> list = new List<SelectItem>(autoExpandItems);
		bool flag = autoSelectItems.Count() + autoExpandItems.Count() != 0;
		bool flag2 = autoSelectItems.Count == 0 && val3.AllSelected;
		while (num > 0)
		{
			list = RemoveExpandItemExceedMaxDepth(num2 - num, autoExpandItems);
			if (val == null)
			{
				val2 = (SelectExpandClause)((!flag) ? ((object)val3) : ((object)new SelectExpandClause(((IEnumerable<SelectItem>)(object)new SelectItem[0]).Concat(val3.SelectedItems).Concat(autoSelectItems).Concat(list), flag2)));
			}
			else if (val3.AllSelected)
			{
				val2 = new SelectExpandClause(((IEnumerable<SelectItem>)(object)new SelectItem[1] { (SelectItem)val }).Concat(val3.SelectedItems).Concat(autoSelectItems).Concat(list), flag2);
			}
			else
			{
				PathSelectItem val4 = new PathSelectItem(new ODataSelectPath((IEnumerable<ODataPathSegment>)((ExpandedReferenceSelectItem)expandItem).PathToNavigationProperty));
				SelectItem[] second = (SelectItem[])(object)new SelectItem[2]
				{
					(SelectItem)val,
					(SelectItem)val4
				};
				val2 = new SelectExpandClause(((IEnumerable<SelectItem>)(object)new SelectItem[0]).Concat(val3.SelectedItems).Concat(second).Concat(autoSelectItems)
					.Concat(list), flag2);
			}
			val = new ExpandedNavigationSelectItem(((ExpandedReferenceSelectItem)expandItem).PathToNavigationProperty, ((ExpandedReferenceSelectItem)expandItem).NavigationSource, val2);
			num--;
			if (isMaxLevel)
			{
				val3 = ProcessLevels(expandItem.SelectAndExpand, levelsMaxLiteralExpansionDepth - num, modelBoundQuerySettings, out levelsEncountered, out isMaxLevel);
			}
		}
		levelsEncounteredInExpand = levelsEncounteredInExpand || levelsEncountered || flag;
		isMaxLevelInExpand = isMaxLevelInExpand || isMaxLevel;
		return val;
	}

	private static List<SelectItem> RemoveExpandItemExceedMaxDepth(int depth, IEnumerable<SelectItem> autoExpandItems)
	{
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Expected O, but got Unknown
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Expected O, but got Unknown
		List<SelectItem> list = new List<SelectItem>();
		if (depth <= 0)
		{
			foreach (SelectItem autoExpandItem in autoExpandItems)
			{
				if (!(autoExpandItem is ExpandedNavigationSelectItem))
				{
					list.Add(autoExpandItem);
				}
			}
		}
		else
		{
			foreach (SelectItem autoExpandItem2 in autoExpandItems)
			{
				ExpandedNavigationSelectItem val = (ExpandedNavigationSelectItem)(object)((autoExpandItem2 is ExpandedNavigationSelectItem) ? autoExpandItem2 : null);
				if (val != null)
				{
					SelectExpandClause val2 = new SelectExpandClause((IEnumerable<SelectItem>)RemoveExpandItemExceedMaxDepth(depth - 1, val.SelectAndExpand.SelectedItems), val.SelectAndExpand.AllSelected);
					val = new ExpandedNavigationSelectItem(((ExpandedReferenceSelectItem)val).PathToNavigationProperty, ((ExpandedReferenceSelectItem)val).NavigationSource, val2);
					list.Add((SelectItem)(object)val);
				}
				else
				{
					list.Add(autoExpandItem2);
				}
			}
		}
		return list;
	}

	private static void RemoveSameExpandItem(IEdmNavigationProperty navigationProperty, List<SelectItem> autoExpandItems)
	{
		for (int i = 0; i < autoExpandItems.Count; i++)
		{
			SelectItem obj = autoExpandItems[i];
			ExpandedNavigationSelectItem val = (ExpandedNavigationSelectItem)(object)((obj is ExpandedNavigationSelectItem) ? obj : null);
			ODataPathSegment lastSegment = ((ODataPath)((ExpandedReferenceSelectItem)val).PathToNavigationProperty).LastSegment;
			IEdmNavigationProperty navigationProperty2 = ((NavigationPropertySegment)((lastSegment is NavigationPropertySegment) ? lastSegment : null)).NavigationProperty;
			if (((IEdmNamedElement)navigationProperty).Name.Equals(((IEdmNamedElement)navigationProperty2).Name))
			{
				autoExpandItems.RemoveAt(i);
				break;
			}
		}
	}

	private static int GetMaxExpandDepth(ModelBoundQuerySettings querySettings, string propertyName)
	{
		int result = 0;
		if (querySettings != null)
		{
			if (querySettings.ExpandConfigurations.TryGetValue(propertyName, out var value))
			{
				result = value.MaxDepth;
			}
			else if (querySettings.DefaultExpandType.HasValue && querySettings.DefaultExpandType != SelectExpandType.Disabled)
			{
				result = querySettings.DefaultMaxDepth;
			}
		}
		return result;
	}
}
