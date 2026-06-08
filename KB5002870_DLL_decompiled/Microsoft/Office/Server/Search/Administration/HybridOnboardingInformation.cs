using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.Administration;

[DataContract]
public sealed class HybridOnboardingInformation
{
	private const string CertificateThumbprintKey = "CertificateThumbprint";

	private const string StorageLimitKey = "StorageLimitMB";

	private const string UrnKey = "Urn";

	private const string HybridFeaturesKey = "HybridFeatures";

	[DataMember]
	public Guid SpSiteSubscription;

	[DataMember]
	public string Realm;

	[DataMember]
	public string PortalUrl;

	[DataMember]
	public string AdOu;

	[DataMember]
	private Dictionary<string, object> properties;

	public long StorageLimit
	{
		get
		{
			if (!properties.TryGetValue("StorageLimitMB", out var value) || !(value is long))
			{
				return 0L;
			}
			return (long)value;
		}
		set
		{
			properties["StorageLimitMB"] = value;
		}
	}

	public string CertificateThumbprint
	{
		get
		{
			properties.TryGetValue("CertificateThumbprint", out var value);
			return value as string;
		}
		set
		{
			properties["CertificateThumbprint"] = value;
		}
	}

	public string Urn
	{
		get
		{
			properties.TryGetValue("Urn", out var value);
			return value as string;
		}
		set
		{
			properties["Urn"] = value;
		}
	}

	public HybridFeaturesFlags HybridFeatures
	{
		get
		{
			if (!properties.TryGetValue("HybridFeatures", out var value) || !(value is int))
			{
				return (HybridFeaturesFlags)0;
			}
			return (HybridFeaturesFlags)value;
		}
		set
		{
			properties["HybridFeatures"] = (int)value;
		}
	}

	public HybridOnboardingInformation()
	{
		properties = new Dictionary<string, object>();
	}

	public PushTenantInformation ToPushTenantInformation()
	{
		PushTenantInformation pushTenantInformation = new PushTenantInformation();
		pushTenantInformation.AdOU = AdOu;
		pushTenantInformation.PortalUrl = PortalUrl;
		pushTenantInformation.IndexPartitionId = SpSiteSubscription;
		pushTenantInformation.PushTenantId = Guid.Parse(Realm);
		pushTenantInformation.CurrentCertificateThumbprint = CertificateThumbprint;
		pushTenantInformation.Urn = Urn;
		return pushTenantInformation;
	}

	internal PushTenantInformation2 ToPushTenantInformation2()
	{
		PushTenantInformation2 pushTenantInformation = new PushTenantInformation2();
		pushTenantInformation.AdOU = AdOu;
		pushTenantInformation.PortalUrl = PortalUrl;
		pushTenantInformation.IndexPartitionId = SpSiteSubscription;
		pushTenantInformation.PushTenantId = Guid.Parse(Realm);
		pushTenantInformation.CurrentCertificateThumbprint = CertificateThumbprint;
		pushTenantInformation.Urn = Urn;
		pushTenantInformation.HybridFeatures = HybridFeatures;
		return pushTenantInformation;
	}
}
