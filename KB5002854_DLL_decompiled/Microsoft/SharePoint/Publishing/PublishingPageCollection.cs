using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class PublishingPageCollection : QueryBasedCollection<PublishingPage>
{
	private const string TransformerIdParam = "transformerId";

	private PublishingWeb pubWeb;

	private SPFolder folder;

	public PublishingWeb PubWeb => pubWeb;

	internal override PublishingPage CreateItemInstance(object itemToWrap)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		return new PublishingPage((SPListItem)itemToWrap, base.IsQueryInUtc);
	}

	internal PublishingPageCollection(SPList list, SPQuery query)
		: base(list, query)
	{
		pubWeb = PublishingWeb.GetPublishingWeb(list.ParentWeb);
		if (query.Folder != null)
		{
			folder = query.Folder;
		}
		else
		{
			folder = pubWeb.PagesList.RootFolder;
		}
	}

	[Obsolete("This member is obsolete - use the specialized Office services instead", false)]
	public PublishingPage Add(string newPageName, SPFile fileToConvert, Guid transformerId, PageConversionPriority priority)
	{
		MarkAsModified();
		return pubWeb.AddPublishingPage(newPageName, fileToConvert, transformerId, priority, folder);
	}

	[Obsolete("This member is obsolete - use the specialized Office services instead", false)]
	public PublishingPage Add(string newPageName, SPFile fileToConvert, Guid transformerId, string configXml, PageConversionPriority priority)
	{
		MarkAsModified();
		return pubWeb.AddPublishingPage(newPageName, fileToConvert, transformerId, configXml, priority, folder);
	}

	internal SPContentTypeId AddPageLayoutOnListIfNeeded(PageLayout layout)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return pubWeb.AddPageLayoutOnListIfNeeded(layout);
	}

	public PublishingPage Add(string name, PageLayout layout)
	{
		MarkAsModified();
		return pubWeb.AddPublishingPage(name, layout, folder);
	}
}
