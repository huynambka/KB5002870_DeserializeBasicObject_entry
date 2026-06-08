using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using System.ServiceModel;
using System.ServiceModel.Description;

namespace Microsoft.SharePoint.Client.Services;

internal abstract class EndpointCreator
{
	private ServiceHost m_serviceHost;

	private Uri[] m_baseAddresses;

	private Type m_implementedContract;

	protected ServiceHost ServiceHost => m_serviceHost;

	public EndpointCreator(ServiceHost serviceHost, Type implementedContract, Uri[] baseAddresses)
	{
		if (serviceHost == null)
		{
			throw new ArgumentNullException("serviceHost");
		}
		if (baseAddresses == null)
		{
			throw new ArgumentNullException("baseAddresses");
		}
		m_serviceHost = serviceHost;
		m_baseAddresses = baseAddresses;
		m_implementedContract = implementedContract;
	}

	public virtual void AddEndpoints()
	{
		ClientServiceHost clientServiceHost = ClientServiceHost.CreateServiceHost();
		Uri[] baseAddresses = m_baseAddresses;
		foreach (Uri uri in baseAddresses)
		{
			if (!object.ReferenceEquals(uri.Scheme, Uri.UriSchemeHttp) && !object.ReferenceEquals(uri.Scheme, Uri.UriSchemeHttps))
			{
				clientServiceHost.SendTraceTag(3700249u, TraceLevel.Warning, "Ignore non http/https base address {0}", uri);
				continue;
			}
			AuthenticationSchemes defaultOne;
			AuthenticationSchemes allAuthenticationSchemes = ClientRequestServiceBehaviorAttribute.GetAllAuthenticationSchemes(out defaultOne);
			clientServiceHost.SendTraceTag(3700250u, TraceLevel.Warning, "Add default endpoint {0} for authenticationScheme {1}", uri, defaultOne);
			AddEndpointForOneAuthenticationScheme(uri, m_implementedContract, defaultOne, defaultEndpoint: true);
			string text = "/" + uri.GetComponents(UriComponents.Path, UriFormat.Unescaped);
			KeyValuePair<AuthenticationSchemes, string>[] array = new KeyValuePair<AuthenticationSchemes, string>[5]
			{
				new KeyValuePair<AuthenticationSchemes, string>(AuthenticationSchemes.Anonymous, "/anonymous"),
				new KeyValuePair<AuthenticationSchemes, string>(AuthenticationSchemes.Basic, "/basic"),
				new KeyValuePair<AuthenticationSchemes, string>(AuthenticationSchemes.Digest, "/digest"),
				new KeyValuePair<AuthenticationSchemes, string>(AuthenticationSchemes.Negotiate, "/negotiate"),
				new KeyValuePair<AuthenticationSchemes, string>(AuthenticationSchemes.Ntlm, "/ntlm")
			};
			KeyValuePair<AuthenticationSchemes, string>[] array2 = array;
			for (int j = 0; j < array2.Length; j++)
			{
				KeyValuePair<AuthenticationSchemes, string> keyValuePair = array2[j];
				if ((allAuthenticationSchemes & keyValuePair.Key) != AuthenticationSchemes.None)
				{
					Uri uri2 = new Uri(uri, text + keyValuePair.Value);
					clientServiceHost.SendTraceTag(3700251u, TraceLevel.Warning, "Add endpoint {0} for authenticationScheme {1}", uri2, keyValuePair.Key);
					AddEndpointForOneAuthenticationScheme(uri2, m_implementedContract, keyValuePair.Key, defaultEndpoint: false);
				}
			}
		}
	}

	protected abstract ServiceEndpoint AddEndpointForOneAuthenticationScheme(Uri baseAddress, Type implementedContract, AuthenticationSchemes oneAuthScheme, bool defaultEndpoint);
}
