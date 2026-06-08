using System.Security.Permissions;
using System.Xml.Linq;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.Navigation;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal abstract class SiteMapProviderSettingsBase : FreezableObject
{
	private const string TagName = "Name";

	private const string TagUseParentSiteMap = "UseParentSiteMap";

	private const string TagDisabled = "Disabled";

	private string name;

	private bool useParentSiteMap;

	private bool disabled;

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public string Name => name;

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public bool UseParentSiteMap
	{
		get
		{
			return useParentSiteMap;
		}
		set
		{
			RequireNotFrozen();
			useParentSiteMap = value;
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public bool Disabled
	{
		get
		{
			return disabled;
		}
		set
		{
			RequireNotFrozen();
			disabled = value;
		}
	}

	protected SiteMapProviderSettingsBase(string name)
	{
		this.name = name;
	}

	internal virtual void WriteToXml(XElement element)
	{
		XElementPropertyBagAccessor xElementPropertyBagAccessor = XElementPropertyBagAccessor.Create(element);
		xElementPropertyBagAccessor.SetRequiredString("Name", Name);
		xElementPropertyBagAccessor.SetBoolean("UseParentSiteMap", UseParentSiteMap, false);
		xElementPropertyBagAccessor.SetBoolean("Disabled", Disabled, false);
	}

	internal virtual void ReadFromXml(XElement element)
	{
		XElementPropertyBagAccessor xElementPropertyBagAccessor = XElementPropertyBagAccessor.Create(element);
		name = xElementPropertyBagAccessor.GetRequiredString("Name");
		UseParentSiteMap = xElementPropertyBagAccessor.GetBoolean("UseParentSiteMap") ?? false;
		Disabled = xElementPropertyBagAccessor.GetBoolean("Disabled") ?? false;
	}

	internal void CopyTo(SiteMapProviderSettingsBase destination)
	{
		destination.RequireNotFrozen();
		destination.name = Name;
		destination.UseParentSiteMap = UseParentSiteMap;
		destination.Disabled = Disabled;
	}
}
