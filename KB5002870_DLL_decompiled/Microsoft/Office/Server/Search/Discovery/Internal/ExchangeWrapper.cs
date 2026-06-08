using System;
using System.Collections.Generic;
using System.Net.Mail;
using System.Reflection;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint;
using Microsoft.SharePoint.IdentityModel;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Discovery.Internal;

internal class ExchangeWrapper : IExchangeAdapter, IDiscoveryFederationAdapter, IAutodiscoveryAdapter, IExchangeTeamMailBoxAdapter, IExchangeSearchAdapter, IExchangeMailAdapter
{
	private const string ExchangeAdapterAssemblyName = "Microsoft.Office.Server.Search.ExchangeAdapter";

	private const string ExchangeAdapterTypeName = "Microsoft.Office.Server.Search.Discovery.Internal.ExchangeAdapter";

	private static Assembly exchangeAdapterAssembly = null;

	private static object lockobj = new object();

	private IExchangeAdapter exchangeAdapter;

	private FederationConfig federationConfig;

	internal static Assembly ExchangeAdapterAssembly
	{
		get
		{
			if (exchangeAdapterAssembly == null)
			{
				lock (lockobj)
				{
					if (exchangeAdapterAssembly == null)
					{
						AssemblyName assemblyName = new AssemblyName("Microsoft.Office.Server.Search.ExchangeAdapter");
						AssemblyName name = Assembly.GetExecutingAssembly().GetName();
						assemblyName.Version = name.Version;
						assemblyName.ProcessorArchitecture = name.ProcessorArchitecture;
						assemblyName.CultureInfo = name.CultureInfo;
						assemblyName.SetPublicKeyToken(name.GetPublicKeyToken());
						exchangeAdapterAssembly = Assembly.Load(assemblyName);
					}
				}
			}
			return exchangeAdapterAssembly;
		}
	}

	private IExchangeAdapter ExchangeAdapter => GetExchangeAdapter(throwIfNull: true);

	public bool Deduplication { get; set; }

	public string Language { get; set; }

	public bool NearMisspellings { get; set; }

	public string PageItemReference { get; set; }

	public int PageSize { get; set; }

	public string SortBy { get; set; }

	public int RowLimit { get; set; }

	public int StartRow { get; set; }

	public int Timeout { get; set; }

	private IExchangeAdapter GetExchangeAdapter(bool throwIfNull)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		if (exchangeAdapter == null)
		{
			exchangeAdapter = (IExchangeAdapter)ExchangeAdapterAssembly.CreateInstance("Microsoft.Office.Server.Search.Discovery.Internal.ExchangeAdapter", ignoreCase: false, BindingFlags.Default, null, null, null, null);
		}
		if (exchangeAdapter == null && throwIfNull)
		{
			throw new SPException("EWS not installed");
		}
		return exchangeAdapter;
	}

	public ExchangeWrapper()
	{
	}

	public ExchangeWrapper(FederationConfig config)
	{
		federationConfig = config;
	}

	public ResultTableCollection ExecuteDiscoveryQuery(string queryText, List<string> properties, List<string> refinements, string sourcesXml, Dictionary<string, string> federationSettings, string queryLanguage)
	{
		ExchangeAdapter.Deduplication = Deduplication;
		ExchangeAdapter.Language = Language;
		ExchangeAdapter.RowLimit = RowLimit;
		ExchangeAdapter.StartRow = StartRow;
		ExchangeAdapter.Timeout = Timeout;
		SetExchangeSettings(federationSettings);
		return ExchangeAdapter.ExecuteDiscoveryQuery(queryText, properties, refinements, sourcesXml, federationSettings, queryLanguage);
	}

	public DiscoverySource[] ValidateSources(Guid partitionId, string filter, Dictionary<string, string> federationSettings)
	{
		SetExchangeSettings(federationSettings);
		return ExchangeAdapter.ValidateSources(partitionId, filter, federationSettings);
	}

	public DiscoverySource[] GetHoldStatus(Guid partitionId, Guid holdId, Dictionary<string, string> federationSettings)
	{
		SetExchangeSettings(federationSettings);
		return ExchangeAdapter.GetHoldStatus(partitionId, holdId, federationSettings);
	}

	public DiscoveryActionStatus[] InvokeDiscoveryActions(Guid partitionId, IList<DiscoveryAction> actions, bool userInitiated)
	{
		SetExchangeSettings(actions);
		return ExchangeAdapter.InvokeDiscoveryActions(partitionId, actions, userInitiated);
	}

	public DiscoveryActionStatus[] GetAllStatus(Guid partitionId, IList<DiscoveryAction> actions)
	{
		SetExchangeSettings(actions);
		return ExchangeAdapter.GetAllStatus(partitionId, actions);
	}

	public void ClearDiscoveryActions(Guid partitionId, IList<Guid> actionIds)
	{
	}

	public void ClearOldDiscoveryActions()
	{
	}

	public string GetEWSEndPoint(string domain)
	{
		return ExchangeAdapter.GetEWSEndPoint(domain);
	}

	public Dictionary<string, long> GetNonIndexableItemStatistics(string[] mailboxes, Dictionary<string, string> federationSettings)
	{
		SetExchangeSettings(federationSettings);
		return ExchangeAdapter.GetNonIndexableItemStatistics(mailboxes, federationSettings);
	}

	private void SetExchangeSettings(Dictionary<string, string> federationSettings)
	{
		if (federationConfig != null && !string.IsNullOrEmpty(federationConfig.WebserviceUrl))
		{
			federationSettings["EwsUrl"] = federationConfig.WebserviceUrl;
		}
	}

	private void SetExchangeSettings(IList<DiscoveryAction> actions)
	{
		if (federationConfig != null && !string.IsNullOrEmpty(federationConfig.WebserviceUrl) && actions != null && actions.Count > 0)
		{
			actions[0].PropertyBag["EwsUrl"] = SPHttpUtility.UrlPathEncode(federationConfig.WebserviceUrl, true);
		}
	}

	public AutodiscoverResponse Autodiscover(IEnumerable<AutodiscoverSetting> request, string emailAddress, ExchangeSettings exchangeSettings)
	{
		IExchangeAdapter exchangeAdapter = GetExchangeAdapter(throwIfNull: false);
		if (exchangeAdapter == null)
		{
			AutodiscoverResponse autodiscoverResponse = new AutodiscoverResponse();
			autodiscoverResponse.Error = AutodiscoverError.ExchangeClientNotAvailable;
			return autodiscoverResponse;
		}
		return exchangeAdapter.Autodiscover(request, emailAddress, exchangeSettings);
	}

	public bool OpenTeamMailBox(KeyValuePair<string, string> teamMailBoxId, ExchangeSettings exchangeSettings)
	{
		return OpenTeamMailBox(teamMailBoxId.Value, teamMailBoxId.Key, exchangeSettings);
	}

	public bool OpenTeamMailBox(string teamMailBoxId, string webUrl, ExchangeSettings exchangeSettings)
	{
		return ExchangeAdapter.OpenTeamMailBox(teamMailBoxId, webUrl, exchangeSettings);
	}

	public bool CloseTeamMailBox(KeyValuePair<string, string> teamMailBoxId, ExchangeSettings exchangeSettings)
	{
		return CloseTeamMailBox(teamMailBoxId.Value, teamMailBoxId.Key, exchangeSettings);
	}

	public bool CloseTeamMailBox(string teamMailBoxId, string webUrl, ExchangeSettings exchangeSettings)
	{
		return ExchangeAdapter.CloseTeamMailBox(teamMailBoxId, webUrl, exchangeSettings);
	}

	public void DeleteTeamMailBox(Dictionary<string, string> teamMailBoxIds, out Dictionary<string, string> retryIds, ExchangeSettings exchangeSettings)
	{
		retryIds = new Dictionary<string, string>();
		if (teamMailBoxIds == null)
		{
			return;
		}
		foreach (KeyValuePair<string, string> teamMailBoxId in teamMailBoxIds)
		{
			if (!DeleteTeamMailBox(teamMailBoxId.Value, teamMailBoxId.Key, exchangeSettings))
			{
				retryIds.Add(teamMailBoxId.Key, teamMailBoxId.Value);
			}
		}
	}

	public bool DeleteTeamMailBox(string teamMailBoxId, string webUrl, ExchangeSettings exchangeSettings)
	{
		return ExchangeAdapter.DeleteTeamMailBox(teamMailBoxId, webUrl, exchangeSettings);
	}

	public ResultTableCollection ExecuteInboxQuery(string queryText, Dictionary<string, string> federationSettings, string[] selectProperties)
	{
		ExchangeAdapter.Deduplication = Deduplication;
		ExchangeAdapter.Language = Language;
		ExchangeAdapter.RowLimit = RowLimit;
		ExchangeAdapter.StartRow = StartRow;
		ExchangeAdapter.Timeout = Timeout;
		SetExchangeSettings(federationSettings);
		return ExchangeAdapter.ExecuteInboxQuery(queryText, federationSettings, selectProperties);
	}

	public SendMailMessageResponse SendMailMessage(Guid partitionId, ExchangeSettings exchangeSettings, MailMessage message, bool userInitiated, SPIdentityContext identityContext, bool doNotSaveCopy, bool useMailboxAsFrom)
	{
		ExchangeAdapter.Timeout = Timeout;
		return ExchangeAdapter.SendMailMessage(partitionId, exchangeSettings, message, userInitiated, identityContext, doNotSaveCopy, useMailboxAsFrom);
	}
}
