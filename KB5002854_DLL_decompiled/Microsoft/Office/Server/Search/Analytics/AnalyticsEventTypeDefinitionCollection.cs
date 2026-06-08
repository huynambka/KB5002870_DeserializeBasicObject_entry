using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.Ceres.Flighting;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Analytics;

[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2011/09")]
[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class AnalyticsEventTypeDefinitionCollection : IEnumerable<AnalyticsEventTypeDefinition>, IEnumerable
{
	[DataMember(Name = "TenantId")]
	private Guid _tenantId;

	[DataMember(Name = "Values")]
	private Dictionary<int, AnalyticsEventTypeDefinition> _eventTypeDefinitionList;

	internal Guid TenantId => _tenantId;

	public int Count => _eventTypeDefinitionList.Count;

	public AnalyticsEventTypeDefinition this[int eventType]
	{
		get
		{
			AnalyticsEventTypeDefinition value = null;
			_eventTypeDefinitionList.TryGetValue(eventType, out value);
			return value;
		}
	}

	public AnalyticsEventTypeDefinition this[Guid appEventTypeId]
	{
		get
		{
			using (IEnumerator<AnalyticsEventTypeDefinition> enumerator = GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					AnalyticsEventTypeDefinition current = enumerator.Current;
					if (current.AppEventTypeId == appEventTypeId)
					{
						return current;
					}
				}
			}
			return null;
		}
	}

	internal AnalyticsEventTypeDefinitionCollection()
	{
		_tenantId = Guid.Empty;
		Initialize();
	}

	internal AnalyticsEventTypeDefinitionCollection(Guid tenantId)
	{
		_tenantId = tenantId;
		Initialize();
	}

	private void Initialize()
	{
		_eventTypeDefinitionList = new Dictionary<int, AnalyticsEventTypeDefinition>();
	}

	internal int AddEventTypeDefinition(AnalyticsEventTypeDefinition eventDefinition)
	{
		if (!_eventTypeDefinitionList.ContainsKey(eventDefinition.EventTypeId))
		{
			_eventTypeDefinitionList.Add(eventDefinition.EventTypeId, eventDefinition);
			eventDefinition.IsNew = false;
		}
		else
		{
			if (!VariantConfiguration.IsFeatureEnabled((ExpFeatureId)20915769))
			{
				throw new ArgumentException("AnalyticsEventTypeDefinition already exists.", "eventDefinition");
			}
			ULS.SendTraceTag(17052680u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "AddEventTypeDefinition: Type " + eventDefinition.EventTypeId + " is already present in the collection; skipping");
		}
		return eventDefinition.EventTypeId;
	}

	internal void DeleteEventTypeDefinition(int eventDefinitionId)
	{
		if (_eventTypeDefinitionList.ContainsKey(eventDefinitionId))
		{
			_eventTypeDefinitionList.Remove(eventDefinitionId);
		}
	}

	public AnalyticsEventTypeDefinition GetEventTypeDefinition(int eventTypeDefinitionId)
	{
		return this[eventTypeDefinitionId];
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	IEnumerator IEnumerable.GetEnumerator()
	{
		return ((IEnumerable<AnalyticsEventTypeDefinition>)this).GetEnumerator();
	}

	public IEnumerator<AnalyticsEventTypeDefinition> GetEnumerator()
	{
		return _eventTypeDefinitionList.Values.GetEnumerator();
	}

	internal static void EnsureOOBEventTypeDefinitionsCurrent(SearchServiceApplication serviceApplication)
	{
		if (!IsOOBEventTypeDefinitionsCurrent(serviceApplication))
		{
			InstallOOBEventTypeDefinitions(serviceApplication);
		}
	}

	private static bool IsOOBEventTypeDefinitionsCurrent(SearchServiceApplication serviceApplication)
	{
		if ((SPPersistedObject)(object)serviceApplication == (SPPersistedObject)null)
		{
			return true;
		}
		AnalyticsTenantConfig local = AnalyticsTenantConfigCollection.GetLocal(serviceApplication, Guid.Empty);
		AnalyticsEventTypeDefinitionCollection eventTypeDefinitions = local.EventTypeDefinitions;
		if (eventTypeDefinitions.Count == 0)
		{
			ULS.SendTraceTag(17052681u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "IsOOBEventTypeDefinitionsCurrent: The event type definitions collection is empty");
			return false;
		}
		if (VariantConfiguration.IsFeatureEnabled((ExpFeatureId)20915769) && !eventTypeDefinitions.Any((AnalyticsEventTypeDefinition d) => d.EventTypeId == 544))
		{
			ULS.SendTraceTag(17052682u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "IsOOBEventTypeDefinitionsCurrent: The event type definitions collection is not empty, but is missing some of the new definition and need to be updated");
			return false;
		}
		return true;
	}

	internal static void ProvisionOOBEventTypeDefinitions(AnalyticsEventTypeDefinitionCollection eventTypeDefinitionCollection)
	{
		AnalyticsEventTypeDefinition analyticsEventTypeDefinition = new AnalyticsEventTypeDefinition(1);
		analyticsEventTypeDefinition.AggregationType = EventCountType.Count | EventCountType.UniqueUsers;
		analyticsEventTypeDefinition.Rollups = EventRollups.SiteSubscriptionId | EventRollups.SiteId | EventRollups.ScopeId;
		analyticsEventTypeDefinition.RecommendationWeight = 1;
		analyticsEventTypeDefinition.Options = EventOptions.AllowAnonymousWrite;
		eventTypeDefinitionCollection.AddEventTypeDefinition(analyticsEventTypeDefinition);
		AnalyticsEventTypeDefinition analyticsEventTypeDefinition2 = new AnalyticsEventTypeDefinition(2);
		analyticsEventTypeDefinition2.AggregationType = EventCountType.Count;
		analyticsEventTypeDefinition2.Rollups = EventRollups.SiteSubscriptionId | EventRollups.SiteId | EventRollups.ScopeId;
		analyticsEventTypeDefinition2.RecommendationWeight = 0;
		analyticsEventTypeDefinition2.Options = EventOptions.None;
		eventTypeDefinitionCollection.AddEventTypeDefinition(analyticsEventTypeDefinition2);
		AnalyticsEventTypeDefinition analyticsEventTypeDefinition3 = new AnalyticsEventTypeDefinition(3);
		analyticsEventTypeDefinition3.AggregationType = EventCountType.Count;
		analyticsEventTypeDefinition3.Rollups = EventRollups.SiteSubscriptionId | EventRollups.SiteId | EventRollups.ScopeId;
		analyticsEventTypeDefinition3.RecommendationWeight = 0;
		analyticsEventTypeDefinition3.Options = EventOptions.None;
		eventTypeDefinitionCollection.AddEventTypeDefinition(analyticsEventTypeDefinition3);
		AnalyticsEventTypeDefinition analyticsEventTypeDefinition4 = new AnalyticsEventTypeDefinition(4);
		analyticsEventTypeDefinition4.AggregationType = EventCountType.Count;
		analyticsEventTypeDefinition4.Rollups = EventRollups.SiteSubscriptionId | EventRollups.SiteId | EventRollups.ScopeId;
		analyticsEventTypeDefinition4.RecommendationWeight = 0;
		analyticsEventTypeDefinition4.Options = EventOptions.None;
		eventTypeDefinitionCollection.AddEventTypeDefinition(analyticsEventTypeDefinition4);
		AddAppEventTypeDefinitions(eventTypeDefinitionCollection);
		AddVideoPortalEventTypeDefinitions(eventTypeDefinitionCollection);
	}

	private static void InstallOOBEventTypeDefinitions(SearchServiceApplication serviceApplication)
	{
		try
		{
			if (!((SPPersistedObject)(object)serviceApplication == (SPPersistedObject)null))
			{
				AnalyticsTenantConfig local = AnalyticsTenantConfigCollection.GetLocal(serviceApplication, Guid.Empty);
				AnalyticsEventTypeDefinitionCollection eventTypeDefinitions = local.EventTypeDefinitions;
				ProvisionOOBEventTypeDefinitions(eventTypeDefinitions);
				local.Update((IAnalyticsServiceApplication)(object)serviceApplication);
				ULS.SendTraceTag(647239u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "InstallOOBEventTypeDefinitions: The event type definitions were provisioned successfully.");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(647240u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Unexpected, "InstallOOBEventTypeDefinitions: The event type definitions couldn't be provisioned. Error: {0}", ex.ToString());
			throw;
		}
	}

	internal static AnalyticsEventTypeDefinition GetAppETD(int eventId, int tailTrimming, EventCountType aggregationType)
	{
		AnalyticsEventTypeDefinition analyticsEventTypeDefinition = new AnalyticsEventTypeDefinition(eventId);
		analyticsEventTypeDefinition.AggregationType = aggregationType;
		analyticsEventTypeDefinition.Rollups = EventRollups.SiteSubscriptionId | EventRollups.SiteId | EventRollups.ScopeId;
		analyticsEventTypeDefinition.TailTrimming = tailTrimming;
		analyticsEventTypeDefinition.RecommendationWeight = 0;
		analyticsEventTypeDefinition.Options = EventOptions.AllowAnonymousWrite;
		return analyticsEventTypeDefinition;
	}

	internal static void AddAppEventTypeDefinitions(AnalyticsEventTypeDefinitionCollection definitionCollection)
	{
		definitionCollection.AddEventTypeDefinition(GetAppETD(512, 0, EventCountType.Count));
		definitionCollection.AddEventTypeDefinition(GetAppETD(513, 0, EventCountType.Count));
		definitionCollection.AddEventTypeDefinition(GetAppETD(514, 0, EventCountType.Count | EventCountType.UniqueUsers));
		definitionCollection.AddEventTypeDefinition(GetAppETD(515, 0, EventCountType.Count));
		definitionCollection.AddEventTypeDefinition(GetAppETD(516, 0, EventCountType.Count));
		definitionCollection.AddEventTypeDefinition(GetAppETD(517, 0, EventCountType.Count));
		definitionCollection.AddEventTypeDefinition(GetAppETD(518, 2, EventCountType.Count));
	}

	internal static void AddVideoPortalEventTypeDefinitions(AnalyticsEventTypeDefinitionCollection definitionCollection)
	{
		AnalyticsEventTypeDefinition analyticsEventTypeDefinition = new AnalyticsEventTypeDefinition(544);
		analyticsEventTypeDefinition.AggregationType = EventCountType.Count;
		analyticsEventTypeDefinition.Rollups = EventRollups.SiteId | EventRollups.ScopeId;
		analyticsEventTypeDefinition.TailTrimming = 0;
		analyticsEventTypeDefinition.RecommendationWeight = 0;
		analyticsEventTypeDefinition.Options = EventOptions.None;
		definitionCollection.AddEventTypeDefinition(analyticsEventTypeDefinition);
	}
}
