using System;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using System.ServiceModel;

namespace Microsoft.Office.CompliancePolicy.PolicySync;

internal sealed class ServiceProxyIdentity : IEquatable<ServiceProxyIdentity>
{
	private readonly bool useICredentials;

	public EndpointAddress EndpointAddress { get; private set; }

	public X509Certificate2 Certificate { get; private set; }

	public ICredentials Credentials { get; private set; }

	public string PartnerName { get; private set; }

	public ServiceProxyIdentity(EndpointAddress endpointAddress, X509Certificate2 certificate, string partnerName)
	{
		ArgumentValidator.ThrowIfNull("endpointAddress", endpointAddress);
		ArgumentValidator.ThrowIfNull("certificate", certificate);
		ArgumentValidator.ThrowIfNullOrEmpty("partnerName", partnerName);
		EndpointAddress = endpointAddress;
		Certificate = certificate;
		PartnerName = partnerName;
		useICredentials = false;
	}

	public ServiceProxyIdentity(EndpointAddress endpointAddress, ICredentials credentials, string partnerName)
	{
		ArgumentValidator.ThrowIfNull("endpointAddress", endpointAddress);
		ArgumentValidator.ThrowIfNull("credentials", credentials);
		ArgumentValidator.ThrowIfNullOrEmpty("partnerName", partnerName);
		EndpointAddress = endpointAddress;
		Credentials = credentials;
		PartnerName = partnerName;
		useICredentials = true;
	}

	public override bool Equals(object other)
	{
		if (object.ReferenceEquals(other, null))
		{
			return false;
		}
		if (object.ReferenceEquals(this, other))
		{
			return true;
		}
		if (GetType() != other.GetType())
		{
			return false;
		}
		return Equals(other as ServiceProxyIdentity);
	}

	public bool Equals(ServiceProxyIdentity other)
	{
		if (object.ReferenceEquals(other, null))
		{
			return false;
		}
		if (object.ReferenceEquals(this, other))
		{
			return true;
		}
		if (GetType() != other.GetType())
		{
			return false;
		}
		if (EndpointAddress == null || other.EndpointAddress == null)
		{
			return false;
		}
		if (useICredentials != other.useICredentials)
		{
			return false;
		}
		if (useICredentials)
		{
			if (EndpointAddress.Equals(other.EndpointAddress) && Credentials.Equals(other.Credentials))
			{
				return PartnerName.Equals(other.PartnerName);
			}
			return false;
		}
		if (EndpointAddress.Equals(other.EndpointAddress) && Certificate.Equals(other.Certificate))
		{
			return PartnerName.Equals(other.PartnerName);
		}
		return false;
	}

	public override int GetHashCode()
	{
		if (useICredentials)
		{
			return EndpointAddress.GetHashCode() ^ Credentials.GetHashCode() ^ PartnerName.GetHashCode();
		}
		return EndpointAddress.GetHashCode() ^ Certificate.GetHashCode() ^ PartnerName.GetHashCode();
	}
}
