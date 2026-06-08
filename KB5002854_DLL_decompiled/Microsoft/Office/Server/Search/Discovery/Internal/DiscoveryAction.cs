using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.Discovery.Internal;

[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2010/11")]
public class DiscoveryAction : IDiscoveryAction, IDiscoveryActionCoreProperties, IDiscoveryActionFederationProperties
{
	private Guid actionId;

	private Guid partitionId;

	private Guid discoveryConsoleId;

	private Guid federationId;

	private string containerId;

	private DiscoveryActionType actionType;

	private string query;

	private string preservationListQuery;

	private Guid caseId;

	private Guid holdId;

	private Guid webId;

	private Guid externalFederationId;

	private Guid correlationId;

	private DateTime timeCreated;

	private Dictionary<string, string> propertyBag;

	[DataMember]
	public Guid ActionId
	{
		get
		{
			return actionId;
		}
		set
		{
			actionId = value;
		}
	}

	[DataMember]
	public Guid DiscoveryConsoleId
	{
		get
		{
			return discoveryConsoleId;
		}
		set
		{
			discoveryConsoleId = value;
		}
	}

	[DataMember]
	public Guid FederationId
	{
		get
		{
			return federationId;
		}
		set
		{
			federationId = value;
		}
	}

	[DataMember]
	public string ContainerId
	{
		get
		{
			return containerId;
		}
		set
		{
			containerId = value;
		}
	}

	[DataMember]
	public DiscoveryActionType ActionType
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return actionType;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			actionType = value;
		}
	}

	[DataMember]
	public string Query
	{
		get
		{
			return query;
		}
		set
		{
			query = value;
		}
	}

	[DataMember]
	public string PreservationListQuery
	{
		get
		{
			return preservationListQuery;
		}
		set
		{
			preservationListQuery = value;
		}
	}

	[DataMember]
	public Guid CaseId
	{
		get
		{
			return caseId;
		}
		set
		{
			caseId = value;
		}
	}

	[DataMember]
	public Guid HoldId
	{
		get
		{
			return holdId;
		}
		set
		{
			holdId = value;
		}
	}

	[DataMember]
	public Guid WebId
	{
		get
		{
			return webId;
		}
		set
		{
			webId = value;
		}
	}

	[DataMember]
	public Guid ExternalFederationId
	{
		get
		{
			return externalFederationId;
		}
		set
		{
			externalFederationId = value;
		}
	}

	[DataMember]
	public Guid CorrelationId
	{
		get
		{
			return correlationId;
		}
		set
		{
			correlationId = value;
		}
	}

	[DataMember]
	public DateTime TimeCreated
	{
		get
		{
			return timeCreated;
		}
		set
		{
			timeCreated = value;
		}
	}

	[DataMember]
	public Dictionary<string, string> PropertyBag
	{
		get
		{
			return propertyBag;
		}
		set
		{
			propertyBag = value;
		}
	}

	[DataMember]
	public Guid PartitionId
	{
		get
		{
			return partitionId;
		}
		set
		{
			partitionId = value;
		}
	}

	public DiscoveryAction()
	{
		SetDefaults();
	}

	private void SetDefaults()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		discoveryConsoleId = Guid.Empty;
		federationId = Guid.Empty;
		containerId = string.Empty;
		actionType = (DiscoveryActionType)0;
		query = string.Empty;
		preservationListQuery = string.Empty;
		caseId = Guid.Empty;
		holdId = Guid.Empty;
		webId = Guid.Empty;
		externalFederationId = Guid.Empty;
		correlationId = Guid.Empty;
		timeCreated = DateTime.MinValue;
		propertyBag = new Dictionary<string, string>();
	}
}
