using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.Office.Server.Search.Administration.Topology;

internal class CrawlTopologyHandler : ISearchTopologyHandler
{
	private readonly ISearchTopologyManager manager;

	private readonly string constellationName;

	public Type ComponentType => typeof(CrawlComponent);

	public string ConstellationName => constellationName;

	public CrawlTopologyHandler(ISearchTopologyManager manager, SearchTopology topology)
	{
		this.manager = manager;
		constellationName = topology.ConstellationName;
	}

	public void Validate(SearchTopology previousTopology, SearchTopology newTopology)
	{
		if (newTopology.ConstellationType == ConstellationTypes.Full)
		{
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.CrawlWCSReady))
			{
				ULS.SendTraceTag(25179295u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Allowing 0 CrawlComponents because flight CrawlWCSReady is enabled");
			}
			else if (!newTopology.Components.Any((Component x) => x.GetType() == ComponentType))
			{
				throw new InvalidTopologyException("Topology must contain at least one component of type : " + ComponentType);
			}
			IEnumerable<CrawlComponent> source = newTopology.Components.OfType<CrawlComponent>();
			if (source.Select((CrawlComponent x) => x.ServerId).Distinct().Count() != source.Count())
			{
				throw new InvalidTopologyException("More than one Crawl Component in the same server is not allowed");
			}
		}
		else if (newTopology.Components.Any((Component x) => x.GetType() == ComponentType))
		{
			throw new InvalidTopologyException("Index topology cannot contain crawl components, constellation " + newTopology.ConstellationName);
		}
	}

	public bool AddComponent(Component component)
	{
		SearchServiceInstance instance = SearchServiceInstance.GetInstance(component.ServerId);
		Microsoft.Office.Server.Search.Administration.CrawlComponent crawlComponent = manager.SearchApplication.CrawlComponents.FirstOrDefault((Microsoft.Office.Server.Search.Administration.CrawlComponent x) => (SPPersistedObject)(object)x.Server == (SPPersistedObject)(object)instance);
		if (crawlComponent == null)
		{
			ULS.SendTraceTag(919582u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Creating crawl component: {0}", component);
			crawlComponent = manager.SearchApplication.CrawlComponents.Create(instance, instance.DefaultIndexLocation);
		}
		ULS.SendTraceTag(919583u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Updating crawl component name: {0} to {1}", component, crawlComponent.DisplayName);
		component.Name = crawlComponent.DisplayName;
		manager.Storage.StoreComponent(component);
		if (crawlComponent.State == CrawlComponentState.Ready)
		{
			return false;
		}
		if (crawlComponent.State == CrawlComponentState.Uninitialized)
		{
			ULS.SendTraceTag(919584u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Setting crawl component to Ready: {0}", crawlComponent.DisplayName);
			crawlComponent.SetDesiredState(CrawlComponentState.Ready);
		}
		else
		{
			ULS.SendTraceTag(1913926u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Transition to Ready state is nto supported for crawl component {0}, state: {1}", crawlComponent.DisplayName, crawlComponent.State);
		}
		return true;
	}

	public bool RemoveComponent(Component component)
	{
		Microsoft.Office.Server.Search.Administration.CrawlComponent crawlComponent = manager.SearchApplication.CrawlComponents.FirstOrDefault((Microsoft.Office.Server.Search.Administration.CrawlComponent x) => x.DisplayName == component.Name);
		if (crawlComponent != null)
		{
			crawlComponent.SetDesiredState(CrawlComponentState.Uninitialized);
			return true;
		}
		return false;
	}

	public IEnumerable<Component> GetComponents()
	{
		return null;
	}

	public void ReadyComponents(IEnumerable<Component> components)
	{
		foreach (Component component in components)
		{
			SearchServiceInstance.GetInstance(component.ServerId);
			CrawlComponentCollection crawlComponents = manager.SearchApplication.CrawlComponents;
			Func<Microsoft.Office.Server.Search.Administration.CrawlComponent, bool> predicate = (Microsoft.Office.Server.Search.Administration.CrawlComponent x) => x.DisplayName == component.Name;
			Microsoft.Office.Server.Search.Administration.CrawlComponent crawlComponent = crawlComponents.FirstOrDefault(predicate);
			DateTime utcNow = DateTime.UtcNow;
			DateTime value = utcNow;
			if (crawlComponent == null || crawlComponent.DesiredState != CrawlComponentState.Uninitialized)
			{
				continue;
			}
			while (crawlComponent.State != crawlComponent.DesiredState && crawlComponent.State != CrawlComponentState.Disabled)
			{
				Thread.Sleep(10000);
				if (DateTime.UtcNow.Subtract(value) > TimeSpan.FromMinutes(15.0))
				{
					value = DateTime.UtcNow;
					ULS.SendTraceTag(2146384u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Waiting {0} for crawl component {1} to reach desired state {2}, current state {3}", DateTime.UtcNow.Subtract(utcNow), component, crawlComponent.DesiredState, crawlComponent.State);
				}
			}
			if (crawlComponent.DesiredState == CrawlComponentState.Uninitialized && (crawlComponent.State == CrawlComponentState.Uninitialized || crawlComponent.State == CrawlComponentState.Disabled))
			{
				crawlComponent.Delete();
			}
		}
	}

	public void RedistributeData(SearchTopology previousTopology, SearchTopology newTopology)
	{
		SearchServiceApplication searchApplication = manager.SearchApplication;
		if (((SPPersistedObject)((SPPersistedObject)searchApplication).Farm).Properties["FarmLabel"] is string text)
		{
			string text2;
			try
			{
				text2 = searchApplication.GetProperty("FarmLabel") as string;
			}
			catch (Exception)
			{
				text2 = null;
			}
			if (!text.Equals(text2, StringComparison.Ordinal))
			{
				ULS.SendTraceTag(7419729u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "CrawlTopologyHandler updates {0} property of '{1}' from '{2}' to '{3}'", "FarmLabel", ((SPPersistedObject)searchApplication).Name, text2 ?? "[null]", text);
				searchApplication.SetProperty("FarmLabel", text);
			}
		}
	}

	public void ActivateTopology(SearchTopology topology)
	{
	}
}
