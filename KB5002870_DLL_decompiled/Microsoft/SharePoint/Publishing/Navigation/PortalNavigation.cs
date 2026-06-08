using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.Navigation;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class PortalNavigation
{
	internal const string PropNameNavigationAutomaticSortingMethod = "__NavigationAutomaticSortingMethod";

	private const int DefaultPropValueNavigationAutomaticSortingMethod = 0;

	internal const string PropNameNavigationOrderingMethod = "__NavigationOrderingMethod";

	private const int DefaultPropValueNavigationOrderingMethod = 2;

	internal const string PropNameNavigationSortAscending = "__NavigationSortAscending";

	private const bool DefaultPropValueNavigationSortAscending = true;

	internal const string PropNameInheritCurrentNavigation = "__InheritCurrentNavigation";

	private const bool DefaultPropValueInheritCurrentNavigation = false;

	internal const string PropNameNavigationShowSiblings = "__NavigationShowSiblings";

	private const bool DefaultPropValueNavigationShowSiblings = false;

	internal const string PropNameGlobalNavigationExcludes = "__GlobalNavigationExcludes";

	internal const string PropNameCurrentNavigationExcludes = "__CurrentNavigationExcludes";

	private const string DefaultPropValueNavigationExcludes = "";

	internal const string PropNameGlobalNavigationIncludeTypes = "__GlobalNavigationIncludeTypes";

	private const NodeTypes DefaultPropValueGlobalNavigationIncludeTypes = NodeTypes.Page;

	internal const string PropNameCurrentNavigationIncludeTypes = "__CurrentNavigationIncludeTypes";

	private const NodeTypes DefaultPropValueCurrentNavigationIncludeTypes = NodeTypes.Page;

	internal const string PropNameIncludeSubSitesInNavigation = "__IncludeSubSitesInNavigation";

	private const bool DefaultPropValueIncludeSubSitesInNavigation = false;

	internal const string PropNameIncludePagesInNavigation = "__IncludePagesInNavigation";

	private const bool DefaultPropValueIncludePagesInNavigation = true;

	internal const string PropNameGlobalDynamicChildLimit = "__GlobalDynamicChildLimit";

	internal const string PropNameCurrentDynamicChildLimit = "__CurrentDynamicChildLimit";

	internal const int DefaultPropValueDynamicChildLimit = 20;

	private PublishingWeb publishingWeb;

	private Dictionary<Guid, bool> globalNavigationExcludes;

	private Dictionary<Guid, bool> currentNavigationExcludes;

	public SPNavigationNodeCollection GlobalNavigationNodes
	{
		get
		{
			SPNavigationNode nodeById = publishingWeb.Web.Navigation.GetNodeById(1002);
			if (nodeById != null)
			{
				return nodeById.Children;
			}
			return null;
		}
	}

	public SPNavigationNodeCollection CurrentNavigationNodes
	{
		get
		{
			SPNavigationNode nodeById = publishingWeb.Web.Navigation.GetNodeById(1025);
			if (nodeById != null)
			{
				return nodeById.Children;
			}
			return null;
		}
	}

	public bool InheritGlobal
	{
		get
		{
			if (!publishingWeb.IsRoot)
			{
				return publishingWeb.Web.Navigation.UseShared;
			}
			return false;
		}
		set
		{
			if (!publishingWeb.IsRoot)
			{
				publishingWeb.Web.Navigation.UseShared = value;
			}
		}
	}

	public bool InheritCurrent
	{
		get
		{
			if (!publishingWeb.IsRoot)
			{
				return publishingWeb.GetBooleanProperty("__InheritCurrentNavigation", defaultValue: false);
			}
			return false;
		}
		set
		{
			if (!publishingWeb.IsRoot)
			{
				publishingWeb.SetBooleanProperty("__InheritCurrentNavigation", value);
			}
		}
	}

	public bool ShowSiblings
	{
		get
		{
			if (!publishingWeb.IsRoot)
			{
				return publishingWeb.GetBooleanProperty("__NavigationShowSiblings", defaultValue: false);
			}
			return false;
		}
		set
		{
			if (!publishingWeb.IsRoot)
			{
				publishingWeb.SetBooleanProperty("__NavigationShowSiblings", value);
			}
		}
	}

	public int GlobalDynamicChildLimit
	{
		get
		{
			return publishingWeb.GetIntProperty("__GlobalDynamicChildLimit", 20);
		}
		set
		{
			publishingWeb.SetIntProperty("__GlobalDynamicChildLimit", value);
		}
	}

	public int CurrentDynamicChildLimit
	{
		get
		{
			return publishingWeb.GetIntProperty("__CurrentDynamicChildLimit", 20);
		}
		set
		{
			publishingWeb.SetIntProperty("__CurrentDynamicChildLimit", value);
		}
	}

	public OrderingMethod OrderingMethod
	{
		get
		{
			return (OrderingMethod)publishingWeb.GetIntProperty("__NavigationOrderingMethod", 2);
		}
		set
		{
			publishingWeb.SetIntProperty("__NavigationOrderingMethod", (int)value);
		}
	}

	public AutomaticSortingMethod AutomaticSortingMethod
	{
		get
		{
			return (AutomaticSortingMethod)publishingWeb.GetIntProperty("__NavigationAutomaticSortingMethod", 0);
		}
		set
		{
			publishingWeb.SetIntProperty("__NavigationAutomaticSortingMethod", (int)value);
		}
	}

	public bool SortAscending
	{
		get
		{
			return publishingWeb.GetBooleanProperty("__NavigationSortAscending", defaultValue: true);
		}
		set
		{
			publishingWeb.SetBooleanProperty("__NavigationSortAscending", value);
		}
	}

	private bool? DeprecatedIncludePages
	{
		get
		{
			bool? result = null;
			if (publishingWeb.Web.AllProperties.ContainsKey("__IncludePagesInNavigation"))
			{
				result = publishingWeb.GetBooleanProperty("__IncludePagesInNavigation", defaultValue: true);
			}
			return result;
		}
	}

	private bool? DeprecatedIncludeSubSites
	{
		get
		{
			bool? result = null;
			if (publishingWeb.Web.AllProperties.ContainsKey("__IncludeSubSitesInNavigation"))
			{
				result = publishingWeb.GetBooleanProperty("__IncludeSubSitesInNavigation", defaultValue: false);
			}
			return result;
		}
	}

	private NodeTypes GlobalIncludeTypes
	{
		get
		{
			return (NodeTypes)publishingWeb.GetIntProperty("__GlobalNavigationIncludeTypes", 2);
		}
		set
		{
			publishingWeb.SetIntProperty("__GlobalNavigationIncludeTypes", (int)value);
		}
	}

	public bool GlobalIncludePages
	{
		get
		{
			if (!PublishingWeb.ReturnIsPublishingWebProperty(publishingWeb.Web))
			{
				return false;
			}
			bool? deprecatedIncludePages = DeprecatedIncludePages;
			if (deprecatedIncludePages.HasValue)
			{
				return deprecatedIncludePages.Value;
			}
			NodeTypes globalIncludeTypes = GlobalIncludeTypes;
			return (globalIncludeTypes & NodeTypes.Page) == NodeTypes.Page;
		}
		set
		{
			if (DeprecatedIncludePages.HasValue)
			{
				publishingWeb.Web.AllProperties.Remove("__IncludePagesInNavigation");
			}
			NodeTypes globalIncludeTypes = GlobalIncludeTypes;
			globalIncludeTypes = ((!value) ? (globalIncludeTypes & ~NodeTypes.Page) : (globalIncludeTypes | NodeTypes.Page));
			GlobalIncludeTypes = globalIncludeTypes;
		}
	}

	public bool GlobalIncludeSubSites
	{
		get
		{
			bool? deprecatedIncludeSubSites = DeprecatedIncludeSubSites;
			if (deprecatedIncludeSubSites.HasValue)
			{
				return deprecatedIncludeSubSites.Value;
			}
			NodeTypes globalIncludeTypes = GlobalIncludeTypes;
			return (globalIncludeTypes & NodeTypes.Area) == NodeTypes.Area;
		}
		set
		{
			if (DeprecatedIncludeSubSites.HasValue)
			{
				publishingWeb.Web.AllProperties.Remove("__IncludeSubSitesInNavigation");
			}
			NodeTypes globalIncludeTypes = GlobalIncludeTypes;
			globalIncludeTypes = ((!value) ? (globalIncludeTypes & ~NodeTypes.Area) : (globalIncludeTypes | NodeTypes.Area));
			GlobalIncludeTypes = globalIncludeTypes;
		}
	}

	private NodeTypes CurrentIncludeTypes
	{
		get
		{
			return (NodeTypes)publishingWeb.GetIntProperty("__CurrentNavigationIncludeTypes", 2);
		}
		set
		{
			publishingWeb.SetIntProperty("__CurrentNavigationIncludeTypes", (int)value);
		}
	}

	public bool CurrentIncludePages
	{
		get
		{
			if (!PublishingWeb.ReturnIsPublishingWebProperty(publishingWeb.Web))
			{
				return false;
			}
			bool? deprecatedIncludePages = DeprecatedIncludePages;
			if (deprecatedIncludePages.HasValue)
			{
				return deprecatedIncludePages.Value;
			}
			NodeTypes currentIncludeTypes = CurrentIncludeTypes;
			return (currentIncludeTypes & NodeTypes.Page) == NodeTypes.Page;
		}
		set
		{
			if (DeprecatedIncludePages.HasValue)
			{
				publishingWeb.Web.AllProperties.Remove("__IncludePagesInNavigation");
			}
			NodeTypes currentIncludeTypes = CurrentIncludeTypes;
			currentIncludeTypes = ((!value) ? (currentIncludeTypes & ~NodeTypes.Page) : (currentIncludeTypes | NodeTypes.Page));
			CurrentIncludeTypes = currentIncludeTypes;
		}
	}

	public bool CurrentIncludeSubSites
	{
		get
		{
			bool? deprecatedIncludeSubSites = DeprecatedIncludeSubSites;
			if (deprecatedIncludeSubSites.HasValue)
			{
				return deprecatedIncludeSubSites.Value;
			}
			NodeTypes currentIncludeTypes = CurrentIncludeTypes;
			return (currentIncludeTypes & NodeTypes.Area) == NodeTypes.Area;
		}
		set
		{
			if (DeprecatedIncludeSubSites.HasValue)
			{
				publishingWeb.Web.AllProperties.Remove("__IncludeSubSitesInNavigation");
			}
			NodeTypes currentIncludeTypes = CurrentIncludeTypes;
			currentIncludeTypes = ((!value) ? (currentIncludeTypes & ~NodeTypes.Area) : (currentIncludeTypes | NodeTypes.Area));
			CurrentIncludeTypes = currentIncludeTypes;
		}
	}

	internal Dictionary<Guid, bool> GlobalNavigationExcludes
	{
		get
		{
			if (globalNavigationExcludes == null)
			{
				InitializeNavigationExcludes(useGlobal: true);
			}
			return globalNavigationExcludes;
		}
	}

	internal Dictionary<Guid, bool> CurrentNavigationExcludes
	{
		get
		{
			if (currentNavigationExcludes == null)
			{
				InitializeNavigationExcludes(useGlobal: false);
			}
			return currentNavigationExcludes;
		}
	}

	internal PortalNavigation(PublishingWeb publishingWeb)
	{
		this.publishingWeb = publishingWeb;
	}

	private void InitializeNavigationExcludes(bool useGlobal)
	{
		string propName = (useGlobal ? "__GlobalNavigationExcludes" : "__CurrentNavigationExcludes");
		string stringProperty = publishingWeb.GetStringProperty(propName, "");
		string[] array = new string[0];
		if (!string.IsNullOrEmpty(stringProperty))
		{
			array = stringProperty.Split(';');
		}
		Dictionary<Guid, bool> dictionary = null;
		if (useGlobal)
		{
			globalNavigationExcludes = new Dictionary<Guid, bool>(array.Length);
			dictionary = globalNavigationExcludes;
		}
		else
		{
			currentNavigationExcludes = new Dictionary<Guid, bool>(array.Length);
			dictionary = currentNavigationExcludes;
		}
		string[] array2 = array;
		foreach (string text in array2)
		{
			if (!string.IsNullOrEmpty(text) && !text.Equals(true.ToString(CultureInfo.InvariantCulture), StringComparison.OrdinalIgnoreCase))
			{
				dictionary.Add(new Guid(text), value: true);
			}
		}
	}

	internal static string ConcatenateGuidStrings(Dictionary<Guid, bool> excludes)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (KeyValuePair<Guid, bool> exclude in excludes)
		{
			if (exclude.Value)
			{
				stringBuilder.Append(exclude.Key.ToString() + ";");
			}
		}
		return stringBuilder.ToString();
	}

	private void ModifyNavigationExclude(bool exclude, bool useGlobal, Guid item)
	{
		Dictionary<Guid, bool> dictionary = null;
		if (useGlobal)
		{
			if (globalNavigationExcludes == null)
			{
				InitializeNavigationExcludes(useGlobal: true);
			}
			dictionary = globalNavigationExcludes;
		}
		else
		{
			if (currentNavigationExcludes == null)
			{
				InitializeNavigationExcludes(useGlobal: false);
			}
			dictionary = currentNavigationExcludes;
		}
		dictionary[item] = exclude;
		string propName = (useGlobal ? "__GlobalNavigationExcludes" : "__CurrentNavigationExcludes");
		publishingWeb.SetStringProperty(propName, ConcatenateGuidStrings(dictionary));
	}

	public void ExcludeFromNavigation(bool useGlobal, Guid item)
	{
		ModifyNavigationExclude(exclude: true, useGlobal, item);
	}

	public void IncludeInNavigation(bool useGlobal, Guid item)
	{
		ModifyNavigationExclude(exclude: false, useGlobal, item);
	}
}
