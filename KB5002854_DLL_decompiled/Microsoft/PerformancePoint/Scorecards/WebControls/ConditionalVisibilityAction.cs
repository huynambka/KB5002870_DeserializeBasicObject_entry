using System;
using System.Collections;
using System.Collections.Generic;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.PerformancePoint.Scorecards.WebControls;

public class ConditionalVisibilityAction
{
	private WebPartCollection _webParts;

	private List<ClientVisibilityConnection> _visibilityConnections = new List<ClientVisibilityConnection>();

	private List<string> _visibilityProviderIds = new List<string>();

	private Dictionary<string, ConsumerVisibility> _visibilityConsumers = new Dictionary<string, ConsumerVisibility>();

	public ClientConditionalVisibilityRecord ConditionalVisibilityRecord
	{
		get
		{
			List<ClientVisibilityConnectionRecord> list = new List<ClientVisibilityConnectionRecord>();
			foreach (ClientVisibilityConnection visibilityConnection in _visibilityConnections)
			{
				list.Add(new ClientVisibilityConnectionRecord(visibilityConnection));
			}
			return new ClientConditionalVisibilityRecord(list);
		}
	}

	[CLSCompliant(false)]
	public ConditionalVisibilityAction(WebPartCollection webParts, SPWebPartConnectionCollection clientConnections)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected O, but got Unknown
		_webParts = webParts;
		foreach (SPWebPartConnection item in (CollectionBase)(object)clientConnections)
		{
			SPWebPartConnection val = item;
			if (val.Transformer is IBIVisibilityTransformer { IsVisibilityDefined: not false } iBIVisibilityTransformer)
			{
				_visibilityConnections.Add(new ClientVisibilityConnection(val, iBIVisibilityTransformer.ProviderParameterName));
			}
		}
		Initialize();
	}

	protected void Initialize()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		foreach (ClientVisibilityConnection visibilityConnection in _visibilityConnections)
		{
			if (!dictionary.ContainsKey(visibilityConnection.ProviderId))
			{
				dictionary.Add(visibilityConnection.ProviderId, null);
			}
			if (!_visibilityConsumers.ContainsKey(visibilityConnection.ConsumerId))
			{
				_visibilityConsumers.Add(visibilityConnection.ConsumerId, new ConsumerVisibility(visibilityConnection.ConsumerId));
			}
		}
		_visibilityProviderIds = new List<string>(dictionary.Keys);
	}

	public void Execute()
	{
		if (_visibilityConnections.Count != 0)
		{
			DiscoverVisibility();
			SetConsumerVisibility();
		}
	}

	protected void DiscoverConsumerVisibility(string providerId, List<string> unprocessedProviderIds)
	{
		if (!unprocessedProviderIds.Remove(providerId))
		{
			return;
		}
		if (_visibilityConsumers.TryGetValue(providerId, out var value))
		{
			value.IsProvider = true;
		}
		List<ClientVisibilityConnection> list = FindConsumerConnections(providerId);
		foreach (ClientVisibilityConnection item in list)
		{
			DiscoverConsumerVisibility(item.ProviderId, unprocessedProviderIds);
		}
		List<ClientVisibilityConnection> list2 = FindProviderConnections(providerId);
		bool flag = true;
		foreach (ClientVisibilityConnection item2 in list2)
		{
			if (_visibilityConsumers.TryGetValue(item2.ConsumerId, out var value2) && item2.IsConsumerVisible)
			{
				value2.AddVisibilityProvider(item2.ProviderId);
				flag = false;
			}
		}
		if (flag)
		{
			SetDefaultVisibility(list2);
		}
	}

	protected void DiscoverVisibility()
	{
		List<string> unprocessedProviderIds = new List<string>(_visibilityProviderIds);
		foreach (string visibilityProviderId in _visibilityProviderIds)
		{
			DiscoverConsumerVisibility(visibilityProviderId, unprocessedProviderIds);
		}
		unprocessedProviderIds = new List<string>(_visibilityProviderIds);
		foreach (KeyValuePair<string, ConsumerVisibility> visibilityConsumer in _visibilityConsumers)
		{
			ConsumerVisibility value = visibilityConsumer.Value;
			if (value.IsProvider)
			{
				ApplyCascadingVisibility(value, unprocessedProviderIds);
			}
		}
	}

	private void ApplyCascadingVisibility(ConsumerVisibility consumerProviderVisibility, List<string> unprocessedProviderIds)
	{
		if (!unprocessedProviderIds.Remove(consumerProviderVisibility.WebPartId))
		{
			return;
		}
		List<string> list = new List<string>(consumerProviderVisibility.VisibleProviderIds);
		foreach (string item in list)
		{
			if (_visibilityConsumers.TryGetValue(item, out var value))
			{
				ApplyCascadingVisibility(value, unprocessedProviderIds);
			}
		}
		if (consumerProviderVisibility.IsVisible)
		{
			return;
		}
		List<ClientVisibilityConnection> list2 = FindProviderConnections(consumerProviderVisibility.WebPartId);
		foreach (ClientVisibilityConnection item2 in list2)
		{
			if (_visibilityConsumers.TryGetValue(item2.ConsumerId, out var value2))
			{
				value2.VisibleProviderIds.Remove(consumerProviderVisibility.WebPartId);
			}
		}
	}

	protected List<ClientVisibilityConnection> FindConsumerConnections(string webPartId)
	{
		List<ClientVisibilityConnection> list = new List<ClientVisibilityConnection>();
		foreach (ClientVisibilityConnection visibilityConnection in _visibilityConnections)
		{
			if (visibilityConnection.ConsumerId == webPartId)
			{
				list.Add(visibilityConnection);
			}
		}
		return list;
	}

	protected List<ClientVisibilityConnection> FindProviderConnections(string webPartId)
	{
		List<ClientVisibilityConnection> list = new List<ClientVisibilityConnection>();
		foreach (ClientVisibilityConnection visibilityConnection in _visibilityConnections)
		{
			if (visibilityConnection.ProviderId == webPartId)
			{
				list.Add(visibilityConnection);
			}
		}
		return list;
	}

	protected void SetConsumerVisibility()
	{
		foreach (KeyValuePair<string, ConsumerVisibility> visibilityConsumer in _visibilityConsumers)
		{
			ConsumerVisibility value = visibilityConsumer.Value;
			WebPart webPart = _webParts[value.WebPartId];
			if (value.IsVisible)
			{
				webPart.Hidden = false;
			}
			else
			{
				webPart.Hidden = true;
			}
		}
	}

	protected void SetDefaultVisibility(List<ClientVisibilityConnection> connections)
	{
		foreach (ClientVisibilityConnection connection in connections)
		{
			if (_visibilityConsumers.TryGetValue(connection.ConsumerId, out var value) && connection.IsDefaultVisibility)
			{
				value.AddVisibilityProvider(connection.ProviderId);
			}
		}
	}
}
