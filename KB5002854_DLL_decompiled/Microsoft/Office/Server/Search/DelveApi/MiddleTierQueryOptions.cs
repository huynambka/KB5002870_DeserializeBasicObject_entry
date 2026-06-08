using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Server.Search.DelveApi.DataModel.InternalTypes;
using Microsoft.Office.Server.Search.DelveApi.Utils;

namespace Microsoft.Office.Server.Search.DelveApi;

internal sealed class MiddleTierQueryOptions
{
	internal class MiddleTierNavigationOptions
	{
		public int Top { get; private set; }

		public int Skip { get; private set; }

		public MiddleTierNavigationOptions(int top, int skip)
		{
			Top = top;
			Skip = skip;
		}
	}

	private Dictionary<NavigationProperty, MiddleTierNavigationOptions> navigationProperties;

	public int Top { get; set; }

	public int Skip { get; set; }

	public string[] SelectProperties { get; private set; }

	public string QueryFilter { get; set; }

	public IList<ContentItemType> ExcludedItemTypes { get; set; }

	public IList<ContentItemType> IncludedItemTypes { get; set; }

	public MiddleTierQueryOptions(int defaultTop)
	{
		Top = defaultTop;
		Skip = 0;
	}

	public void AddNavigationProperty(NavigationProperty property, int top = 1, int skip = 0)
	{
		if (navigationProperties == null)
		{
			navigationProperties = new Dictionary<NavigationProperty, MiddleTierNavigationOptions>();
		}
		navigationProperties.Add(property, new MiddleTierNavigationOptions(top, skip));
	}

	public bool HasNavigationProperty()
	{
		if (navigationProperties != null)
		{
			return navigationProperties.Any();
		}
		return false;
	}

	public bool HasNavigationProperty(NavigationProperty property)
	{
		if (navigationProperties != null)
		{
			return navigationProperties.ContainsKey(property);
		}
		return false;
	}

	public MiddleTierNavigationOptions GetNavigationProperty(NavigationProperty property)
	{
		MiddleTierNavigationOptions value = null;
		if (navigationProperties != null)
		{
			navigationProperties.TryGetValue(property, out value);
		}
		return value;
	}

	public bool TryGetNavigationProperty(NavigationProperty property, out MiddleTierNavigationOptions navigationOptions)
	{
		if (navigationProperties != null)
		{
			return navigationProperties.TryGetValue(property, out navigationOptions);
		}
		navigationOptions = null;
		return false;
	}

	public void SetSelectProperties(string selectPropertiesQueryString)
	{
		if (!string.IsNullOrEmpty(selectPropertiesQueryString))
		{
			SelectProperties = MiddleTierUtils.ConvertQueryStringParameterToArray(selectPropertiesQueryString);
		}
	}
}
