using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.Discovery.Internal;

[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2010/11")]
public class DiscoverySource : IDiscoverySource, IDiscoveryActionFederationProperties
{
	private string displayName;

	private string containerId;

	private Guid federationId;

	private Guid externalFederationId;

	private Dictionary<string, object> propertyBag;

	[DataMember]
	public string DisplayName
	{
		get
		{
			return displayName;
		}
		set
		{
			displayName = value;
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
	public Dictionary<string, object> PropertyBag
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

	public DiscoverySource()
	{
		propertyBag = new Dictionary<string, object>();
	}
}
