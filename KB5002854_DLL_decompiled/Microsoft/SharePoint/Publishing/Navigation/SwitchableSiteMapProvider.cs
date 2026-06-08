using System;
using System.Collections.Specialized;
using System.Security.Permissions;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.Navigation;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SwitchableSiteMapProvider : SiteMapProvider, IEditableSiteMapProvider
{
	private string defaultTargetProviderName;

	public string DefaultTargetProviderName => defaultTargetProviderName;

	bool IEditableSiteMapProvider.IsEditable
	{
		get
		{
			SiteMapProvider currentWrappedProvider = GetCurrentWrappedProvider();
			IEditableSiteMapProvider val = (IEditableSiteMapProvider)(object)((currentWrappedProvider is IEditableSiteMapProvider) ? currentWrappedProvider : null);
			if (val == null)
			{
				return false;
			}
			return val.IsEditable;
		}
	}

	string IEditableSiteMapProvider.EditLinksAlternateAction
	{
		get
		{
			SiteMapProvider currentWrappedProvider = GetCurrentWrappedProvider();
			IEditableSiteMapProvider val = (IEditableSiteMapProvider)(object)((currentWrappedProvider is IEditableSiteMapProvider) ? currentWrappedProvider : null);
			if (val == null)
			{
				return null;
			}
			return val.EditLinksAlternateAction;
		}
	}

	int IEditableSiteMapProvider.MaximumSupportedNodeDepth
	{
		get
		{
			SiteMapProvider currentWrappedProvider = GetCurrentWrappedProvider();
			IEditableSiteMapProvider val = (IEditableSiteMapProvider)(object)((currentWrappedProvider is IEditableSiteMapProvider) ? currentWrappedProvider : null);
			if (val == null)
			{
				return 0;
			}
			return val.MaximumSupportedNodeDepth;
		}
	}

	public override SiteMapNode CurrentNode
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return GetCurrentWrappedProvider()?.CurrentNode;
		}
	}

	public override SiteMapProvider ParentProvider
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return GetCurrentWrappedProvider()?.ParentProvider;
		}
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		set
		{
			SiteMapProvider currentWrappedProvider = GetCurrentWrappedProvider();
			currentWrappedProvider.ParentProvider = value;
		}
	}

	public override SiteMapNode RootNode
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return GetCurrentWrappedProvider()?.RootNode;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void Initialize(string name, NameValueCollection attributes)
	{
		base.Initialize(name, attributes);
		defaultTargetProviderName = attributes["DefaultTargetProviderName"] ?? string.Empty;
	}

	public SiteMapProvider GetCurrentWrappedProvider()
	{
		SPContext current = SPContext.Current;
		if (current == null)
		{
			return CreateErrorProvider(Resources.GetString("GeneralNullSPContextCurrent"));
		}
		SPWeb web = current.Web;
		if (web == null)
		{
			return CreateErrorProvider(Resources.GetString("GeneralNullSPContextCurrentWeb"));
		}
		SwitchableSiteMapProviderSettings effectiveProviderSettings = TaxonomyNavigation.GetEffectiveProviderSettings<SwitchableSiteMapProviderSettings>(web, Name, includeInheritedSettings: true);
		string targetProviderName;
		if (effectiveProviderSettings == null)
		{
			Exception webNavigationSettingsLoadError = TaxonomyNavigation.GetWebNavigationSettingsLoadError(new CachedAreaLookupBase(web));
			if (webNavigationSettingsLoadError != null)
			{
				return CreateErrorProvider(webNavigationSettingsLoadError.Message);
			}
			targetProviderName = DefaultTargetProviderName;
			if (string.IsNullOrEmpty(targetProviderName))
			{
				return CreateErrorProvider(Resources.GetString("TaxonomyNavSwitchableSiteMapProviderNoDefault"));
			}
		}
		else
		{
			targetProviderName = effectiveProviderSettings.TargetProviderName;
			if (string.IsNullOrEmpty(targetProviderName))
			{
				return CreateErrorProvider(Resources.GetFormattedString("TaxonomyNavMissingSwitchableTargetProviderName", Name));
			}
		}
		SiteMapProvider siteMapProviderByName = NavigationHelpers.GetSiteMapProviderByName(targetProviderName);
		if (siteMapProviderByName == null)
		{
			return CreateErrorProvider(Resources.GetFormattedString("TaxonomyNavSwitchableSiteMapProviderUndefinedTarget", targetProviderName));
		}
		ULS.SendTraceTag(824914u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.VerboseEx, "SwitchableSiteMapProvider \"{0}\" mapped to target provider \"{1}\"", Name ?? "(null)", targetProviderName ?? "(null)");
		return siteMapProviderByName;
	}

	public static SiteMapProvider GetUnderlyingProvider(SiteMapProvider siteMapProvider)
	{
		if (siteMapProvider is SwitchableSiteMapProvider switchableSiteMapProvider)
		{
			return switchableSiteMapProvider.GetCurrentWrappedProvider();
		}
		return siteMapProvider;
	}

	private static SiteMapProvider CreateErrorProvider(string errorMessage)
	{
		ULS.SendTraceWithCallStackTag(98441u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "SwitchableSiteMapProvider encountered an error: " + errorMessage);
		ErrorSiteMapProvider errorSiteMapProvider = new ErrorSiteMapProvider();
		errorSiteMapProvider.ShowErrorNodePermanently(errorMessage);
		return errorSiteMapProvider;
	}

	EditableAspMenuState IEditableSiteMapProvider.GetMenuState(string startingNodeKey, int maximumDepth, StringCollection customProperties)
	{
		SiteMapProvider currentWrappedProvider = GetCurrentWrappedProvider();
		IEditableSiteMapProvider val = (IEditableSiteMapProvider)(object)((currentWrappedProvider is IEditableSiteMapProvider) ? currentWrappedProvider : null);
		if (val == null)
		{
			throw new InvalidOperationException(Resources.GetString("TaxonomyNavDragSwitchableFailure"));
		}
		return val.GetMenuState(startingNodeKey, maximumDepth, customProperties);
	}

	void IEditableSiteMapProvider.SaveUpdatedMenuState(EditableAspMenuState newState)
	{
		ULS.SendTraceTag(3539594u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Saving updated navigation menu via SwitchableSiteMapProvider.");
		SiteMapProvider currentWrappedProvider = GetCurrentWrappedProvider();
		IEditableSiteMapProvider val = (IEditableSiteMapProvider)(object)((currentWrappedProvider is IEditableSiteMapProvider) ? currentWrappedProvider : null);
		if (val == null)
		{
			throw new InvalidOperationException(Resources.GetString("TaxonomyNavDragSwitchableFailure"));
		}
		val.SaveUpdatedMenuState(newState);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override SiteMapNode FindSiteMapNode(string rawUrl)
	{
		return GetCurrentWrappedProvider()?.FindSiteMapNode(rawUrl);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override SiteMapNode FindSiteMapNode(HttpContext context)
	{
		return GetCurrentWrappedProvider()?.FindSiteMapNode(context);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override SiteMapNode FindSiteMapNodeFromKey(string key)
	{
		return GetCurrentWrappedProvider()?.FindSiteMapNodeFromKey(key);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override SiteMapNodeCollection GetChildNodes(SiteMapNode node)
	{
		if (node.Provider != GetCurrentWrappedProvider())
		{
			throw new ArgumentException(Resources.GetString("TaxonomyNavTreeNodeFromWrongProvider"), "node");
		}
		return node.Provider.GetChildNodes(node);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override SiteMapNode GetCurrentNodeAndHintAncestorNodes(int higherLevel)
	{
		return GetCurrentWrappedProvider()?.GetCurrentNodeAndHintAncestorNodes(higherLevel);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override SiteMapNode GetCurrentNodeAndHintNeighborhoodNodes(int higherLevel, int downLevel)
	{
		return GetCurrentWrappedProvider()?.GetCurrentNodeAndHintNeighborhoodNodes(higherLevel, downLevel);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override SiteMapNode GetParentNode(SiteMapNode node)
	{
		if (node.Provider != GetCurrentWrappedProvider())
		{
			throw new ArgumentException(Resources.GetString("TaxonomyNavTreeNodeFromWrongProvider"), "node");
		}
		return node.Provider.GetParentNode(node);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override SiteMapNode GetParentNodeRelativeToCurrentNodeAndHintDownFromParent(int walkupLevels, int relativeDepthFromWalkup)
	{
		return GetCurrentWrappedProvider()?.GetParentNodeRelativeToCurrentNodeAndHintDownFromParent(walkupLevels, relativeDepthFromWalkup);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override SiteMapNode GetParentNodeRelativeToNodeAndHintDownFromParent(SiteMapNode node, int walkupLevels, int relativeDepthFromWalkup)
	{
		return GetCurrentWrappedProvider()?.GetParentNodeRelativeToNodeAndHintDownFromParent(node, walkupLevels, relativeDepthFromWalkup);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override SiteMapNode GetRootNodeCore()
	{
		return GetCurrentWrappedProvider()?.RootNode;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void HintAncestorNodes(SiteMapNode node, int higherLevel)
	{
		GetCurrentWrappedProvider()?.HintAncestorNodes(node, higherLevel);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void HintNeighborhoodNodes(SiteMapNode node, int higherLevel, int downLevel)
	{
		GetCurrentWrappedProvider()?.HintNeighborhoodNodes(node, higherLevel, downLevel);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override bool IsAccessibleToUser(HttpContext context, SiteMapNode node)
	{
		return GetCurrentWrappedProvider()?.IsAccessibleToUser(context, node) ?? false;
	}
}
