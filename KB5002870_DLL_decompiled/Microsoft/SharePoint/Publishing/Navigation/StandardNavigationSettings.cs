using System;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.Navigation;

[ClientCallableType(ServerTypeId = "5EBDD423-1350-43F9-AD8C-CBE0887C7C42", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class StandardNavigationSettings
{
	private readonly WebNavigationSettings webNavigationSettings;

	private readonly StandardNavigationScheme scheme;

	internal WebNavigationSettings WebNavigationSettings => webNavigationSettings;

	internal StandardNavigationScheme Scheme => scheme;

	internal string PortalTargetProviderName
	{
		get
		{
			if (Scheme != StandardNavigationScheme.GlobalNavigation)
			{
				return "CurrentNavigation";
			}
			return "GlobalNavigation";
		}
	}

	internal string SwitchableTargetProviderName
	{
		get
		{
			if (Scheme != StandardNavigationScheme.GlobalNavigation)
			{
				return "CurrentNavigationSwitchableProvider";
			}
			return "GlobalNavigationSwitchableProvider";
		}
	}

	internal string TaxonomyTargetProviderName
	{
		get
		{
			if (Scheme != StandardNavigationScheme.GlobalNavigation)
			{
				return "CurrentNavigationTaxonomyProvider";
			}
			return "GlobalNavigationTaxonomyProvider";
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public StandardNavigationSource Source
	{
		get
		{
			SwitchableSiteMapProviderSettings switchableSettings = GetSwitchableSettings(createIfMissing: false);
			TaxonomySiteMapProviderSettings taxonomySettings = GetTaxonomySettings(createIfMissing: false);
			if (switchableSettings != null && taxonomySettings != null)
			{
				if (switchableSettings.TargetProviderName == PortalTargetProviderName && !switchableSettings.UseParentSiteMap && !taxonomySettings.UseParentSiteMap && taxonomySettings.Disabled && !InheritPortalSettingsFromParent)
				{
					return StandardNavigationSource.PortalProvider;
				}
				if (switchableSettings.TargetProviderName == TaxonomyTargetProviderName && !switchableSettings.UseParentSiteMap && !taxonomySettings.UseParentSiteMap && !taxonomySettings.Disabled && !InheritPortalSettingsFromParent)
				{
					return StandardNavigationSource.TaxonomyProvider;
				}
				if (switchableSettings.TargetProviderName.Length == 0 && switchableSettings.UseParentSiteMap && taxonomySettings.UseParentSiteMap && !taxonomySettings.Disabled && InheritPortalSettingsFromParent)
				{
					return StandardNavigationSource.InheritFromParentWeb;
				}
			}
			return StandardNavigationSource.Unknown;
		}
		set
		{
			if (Source != value)
			{
				SwitchableSiteMapProviderSettings switchableSettings = GetSwitchableSettings(createIfMissing: true);
				TaxonomySiteMapProviderSettings taxonomySettings = GetTaxonomySettings(createIfMissing: true);
				switch (value)
				{
				case StandardNavigationSource.PortalProvider:
					switchableSettings.TargetProviderName = PortalTargetProviderName;
					switchableSettings.UseParentSiteMap = false;
					taxonomySettings.UseParentSiteMap = false;
					taxonomySettings.Disabled = true;
					InheritPortalSettingsFromParent = false;
					break;
				case StandardNavigationSource.TaxonomyProvider:
					switchableSettings.TargetProviderName = TaxonomyTargetProviderName;
					switchableSettings.UseParentSiteMap = false;
					taxonomySettings.UseParentSiteMap = false;
					taxonomySettings.Disabled = false;
					InheritPortalSettingsFromParent = false;
					break;
				case StandardNavigationSource.InheritFromParentWeb:
					switchableSettings.TargetProviderName = string.Empty;
					switchableSettings.UseParentSiteMap = true;
					taxonomySettings.UseParentSiteMap = true;
					taxonomySettings.Disabled = false;
					InheritPortalSettingsFromParent = true;
					break;
				default:
					throw new ArgumentException(Resources.GetFormattedString("GeneralInvalidEnumValue", value.ToString(), typeof(StandardNavigationSource).Name), "value");
				}
			}
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public Guid TermStoreId
	{
		get
		{
			return GetTaxonomySettings(createIfMissing: false)?.TermStoreId ?? Guid.Empty;
		}
		set
		{
			if (!(TermStoreId == value))
			{
				TaxonomySiteMapProviderSettings taxonomySettings = GetTaxonomySettings(createIfMissing: true);
				taxonomySettings.TermStoreId = value;
			}
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public Guid TermSetId
	{
		get
		{
			return GetTaxonomySettings(createIfMissing: false)?.TermSetId ?? Guid.Empty;
		}
		set
		{
			if (!(TermSetId == value))
			{
				TaxonomySiteMapProviderSettings taxonomySettings = GetTaxonomySettings(createIfMissing: true);
				taxonomySettings.TermSetId = value;
			}
		}
	}

	internal bool InheritPortalSettingsFromParent { get; set; }

	internal StandardNavigationSettings(WebNavigationSettings webNavigationSettings, StandardNavigationScheme scheme)
	{
		if (scheme != StandardNavigationScheme.GlobalNavigation && scheme != StandardNavigationScheme.CurrentNavigation)
		{
			ULS.SendTraceTag(824908u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Invalid StandardNavigationScheme enum when constructing StandardNavigationSettings");
			throw new InvalidOperationException(Resources.GetString("GeneralInvalidObjectState"));
		}
		this.webNavigationSettings = webNavigationSettings;
		this.scheme = scheme;
	}

	internal TaxonomySiteMapProviderSettings GetTaxonomySettings(bool createIfMissing)
	{
		if (createIfMissing)
		{
			return webNavigationSettings.GetOrCreateSiteMapProviderSettings<TaxonomySiteMapProviderSettings>(TaxonomyTargetProviderName);
		}
		return webNavigationSettings.GetSiteMapProviderSettings<TaxonomySiteMapProviderSettings>(TaxonomyTargetProviderName, nullIfWrongType: true);
	}

	internal SwitchableSiteMapProviderSettings GetSwitchableSettings(bool createIfMissing)
	{
		if (createIfMissing)
		{
			return webNavigationSettings.GetOrCreateSiteMapProviderSettings<SwitchableSiteMapProviderSettings>(SwitchableTargetProviderName);
		}
		return webNavigationSettings.GetSiteMapProviderSettings<SwitchableSiteMapProviderSettings>(SwitchableTargetProviderName, nullIfWrongType: true);
	}

	internal StandardNavigationSource GetInheritFromParentWebSource(SPWeb web)
	{
		if (web.IsRootWeb)
		{
			return StandardNavigationSource.Unknown;
		}
		SwitchableSiteMapProviderSettings effectiveProviderSettings = TaxonomyNavigation.GetEffectiveProviderSettings<SwitchableSiteMapProviderSettings>(web.ParentWeb, SwitchableTargetProviderName, includeInheritedSettings: true);
		if (effectiveProviderSettings.TargetProviderName == PortalTargetProviderName)
		{
			return StandardNavigationSource.PortalProvider;
		}
		if (effectiveProviderSettings.TargetProviderName == TaxonomyTargetProviderName)
		{
			return StandardNavigationSource.TaxonomyProvider;
		}
		return StandardNavigationSource.Unknown;
	}
}
