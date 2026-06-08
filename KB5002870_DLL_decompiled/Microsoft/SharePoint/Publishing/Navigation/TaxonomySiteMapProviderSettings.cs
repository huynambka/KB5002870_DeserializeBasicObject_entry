using System;
using System.Security.Permissions;
using System.Xml.Linq;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.Navigation;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class TaxonomySiteMapProviderSettings : SiteMapProviderSettingsBase
{
	private const string TagTermStoreId = "TermStoreId";

	private const string TagTermSetId = "TermSetId";

	private Guid termStoreId;

	private Guid termSetId;

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public Guid TermStoreId
	{
		get
		{
			return termStoreId;
		}
		set
		{
			RequireNotFrozen();
			termStoreId = value;
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public Guid TermSetId
	{
		get
		{
			return termSetId;
		}
		set
		{
			RequireNotFrozen();
			termSetId = value;
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public TaxonomySiteMapProviderSettings(string name)
		: base(name)
	{
	}

	internal override void WriteToXml(XElement element)
	{
		base.WriteToXml(element);
		XElementPropertyBagAccessor xElementPropertyBagAccessor = XElementPropertyBagAccessor.Create(element);
		xElementPropertyBagAccessor.SetGuid("TermStoreId", TermStoreId, Guid.Empty);
		xElementPropertyBagAccessor.SetGuid("TermSetId", TermSetId, Guid.Empty);
	}

	internal override void ReadFromXml(XElement element)
	{
		base.ReadFromXml(element);
		XElementPropertyBagAccessor xElementPropertyBagAccessor = XElementPropertyBagAccessor.Create(element);
		TermStoreId = xElementPropertyBagAccessor.GetGuid("TermStoreId") ?? Guid.Empty;
		TermSetId = xElementPropertyBagAccessor.GetGuid("TermSetId") ?? Guid.Empty;
	}

	internal void CopyTo(TaxonomySiteMapProviderSettings destination)
	{
		destination.RequireNotFrozen();
		CopyTo((SiteMapProviderSettingsBase)destination);
		destination.TermStoreId = TermStoreId;
		destination.TermSetId = TermSetId;
	}
}
