using System;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.Office.Server.Search.lib.OM.SearchSubscriptionSettings;

[ClientCallableType(Name = "TenantClassification", ServerTypeId = "{A98FC359-F2E1-4B0B-A1DB-A2ED09CD1983}", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
[DataContract]
public class TenantClassification
{
	[DataMember]
	public int SKU { get; set; }

	[DataMember]
	public int Bucket { get; set; }

	public TenantClassification(int SKU, int Bucket)
	{
		if (SKU < 0)
		{
			throw new ArgumentException("SKU can not be < 0. Please provide a valid SKU");
		}
		if (Bucket < 0)
		{
			throw new ArgumentException("Bucket can not be < 0. Please provide a valid Bucket");
		}
		this.SKU = SKU;
		this.Bucket = Bucket;
	}

	public override bool Equals(object obj)
	{
		if (obj == null || GetType() != obj.GetType())
		{
			return false;
		}
		if (!(obj is TenantClassification tenantClassification))
		{
			return false;
		}
		if (SKU.Equals(tenantClassification.SKU))
		{
			return Bucket.Equals(tenantClassification.Bucket);
		}
		return false;
	}

	public override int GetHashCode()
	{
		int num = 23;
		num = num * 19 + SKU.GetHashCode();
		return num * 19 + Bucket.GetHashCode();
	}
}
