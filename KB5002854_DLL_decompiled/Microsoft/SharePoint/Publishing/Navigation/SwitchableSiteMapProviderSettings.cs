using System;
using System.Security.Permissions;
using System.Xml.Linq;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.Navigation;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SwitchableSiteMapProviderSettings : SiteMapProviderSettingsBase
{
	private const string TagTargetProviderName = "TargetProviderName";

	private string targetProviderName;

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public string TargetProviderName
	{
		get
		{
			return targetProviderName;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			RequireNotFrozen();
			targetProviderName = value;
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public SwitchableSiteMapProviderSettings(string name)
		: base(name)
	{
	}

	internal override void WriteToXml(XElement element)
	{
		base.WriteToXml(element);
		XElementPropertyBagAccessor xElementPropertyBagAccessor = XElementPropertyBagAccessor.Create(element);
		xElementPropertyBagAccessor.SetString("TargetProviderName", TargetProviderName, string.Empty);
	}

	internal override void ReadFromXml(XElement element)
	{
		base.ReadFromXml(element);
		XElementPropertyBagAccessor xElementPropertyBagAccessor = XElementPropertyBagAccessor.Create(element);
		TargetProviderName = xElementPropertyBagAccessor.GetString("TargetProviderName") ?? string.Empty;
	}

	internal void CopyTo(SwitchableSiteMapProviderSettings destination)
	{
		destination.RequireNotFrozen();
		CopyTo((SiteMapProviderSettingsBase)destination);
		destination.TargetProviderName = TargetProviderName ?? string.Empty;
	}
}
