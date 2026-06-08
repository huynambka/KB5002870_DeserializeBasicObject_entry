using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;
using Newtonsoft.Json;

namespace Microsoft.Office.Server.Search.ContentPush;

[ClientCallableType(Name = "PushTenantServiceInfo", ServerTypeId = "{E5BBC713-0FC0-4F7C-9322-AD09695FAABD}", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
[DataContract]
public sealed class PushTenantServiceInfo
{
	[ClientCallableProperty(SetProperty = false, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	[DataMember]
	public string AuthenticationRealm { get; internal set; }

	[ClientCallableProperty(SetProperty = false, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	[DataMember]
	public string TenantId { get; internal set; }

	[ClientCallableProperty(SetProperty = false, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	[DataMember]
	public string EndpointAddress { get; private set; }

	[ClientCallableProperty(SetProperty = false, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	[DataMember]
	public IEnumerable<byte[]> ValidContentEncryptionCertificates { get; private set; }

	[ClientCallableProperty(SetProperty = false, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	[DataMember]
	public IDictionary<string, object> ServiceProperties { get; private set; }

	[ClientCallableProperty(SetProperty = false, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	[DataMember]
	public DateTime ValidUntil { get; internal set; }

	[JsonConstructor]
	internal PushTenantServiceInfo(string authenticationRealm, string tenantId, string endpointAddress, IEnumerable<byte[]> validContentEncryptionCertificates, IDictionary<string, object> serviceProperties, DateTime validUntil)
	{
		AuthenticationRealm = authenticationRealm;
		TenantId = tenantId;
		EndpointAddress = endpointAddress;
		ValidContentEncryptionCertificates = validContentEncryptionCertificates;
		ServiceProperties = serviceProperties;
		ValidUntil = validUntil;
	}

	internal void AddServiceProperties(IDictionary<string, object> addedServiceProperties)
	{
		if (addedServiceProperties == null)
		{
			return;
		}
		if (ServiceProperties == null)
		{
			ServiceProperties = new Dictionary<string, object>();
		}
		foreach (KeyValuePair<string, object> addedServiceProperty in addedServiceProperties)
		{
			ServiceProperties[addedServiceProperty.Key] = addedServiceProperty.Value;
		}
	}
}
