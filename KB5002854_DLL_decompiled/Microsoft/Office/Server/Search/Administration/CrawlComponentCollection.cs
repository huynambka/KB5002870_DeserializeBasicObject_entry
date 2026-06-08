using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class CrawlComponentCollection : UpdatableCollection<Guid, CrawlComponent>
{
	private SearchServiceApplication application;

	internal CrawlComponentCollection(SearchServiceApplication application)
	{
		this.application = application;
	}

	public CrawlComponent Create(SearchServiceInstance serviceInstance, string indexLocation)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		if ((SPPersistedObject)(object)serviceInstance == (SPPersistedObject)null || (SPPersistedObject)(object)((SPServiceInstance)serviceInstance).Server == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("serviceInstance");
		}
		if ((int)((SPPersistedObject)serviceInstance).Status != 0)
		{
			throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.SearchServiceInstanceNoOnline));
		}
		SearchApi.CrawlComponentInfo crawlComponentInfo = application.SettingsSearchApi.CreateCrawlComponent(((SPPersistedObject)((SPServiceInstance)serviceInstance).Server).Name, ((SPPersistedObject)((SPServiceInstance)serviceInstance).Server).Id, indexLocation);
		ForceRefresh();
		return base[crawlComponentInfo.id];
	}

	protected override void Refresh()
	{
		Dictionary<Guid, CrawlComponent> dictionary = new Dictionary<Guid, CrawlComponent>();
		foreach (SearchApi.CrawlComponentInfo crawlComponent in application.SettingsSearchApi.GetCrawlComponents())
		{
			if (values != null && values.TryGetValue(crawlComponent.id, out var value))
			{
				value.Refresh(crawlComponent);
			}
			else
			{
				value = new CrawlComponent(application, crawlComponent);
			}
			dictionary.Add(crawlComponent.id, value);
		}
		values = dictionary;
	}
}
