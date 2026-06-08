using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ClientSideComponent;

namespace Microsoft.SharePoint.Marketplace.OfficeProxy;

internal class SPAppInstanceMetadata : SPStorefrontData
{
	public int InstanceStatus
	{
		get
		{
			return SPStorefrontData.ToIntIfNotNullWithDefault(GetPropertyValue("InstanceStatus"), -1);
		}
		set
		{
			SetPropertyValue("InstanceStatus", value);
		}
	}

	public Guid Id
	{
		get
		{
			return SPStorefrontData.ToGuid(GetPropertyValue("ID"));
		}
		set
		{
			SetGuidPropertyValue("ID", value);
		}
	}

	public bool IsDownloadInvalidated
	{
		get
		{
			return SPStorefrontData.ToBool(GetPropertyValue("IsDownloadInvalidated"));
		}
		set
		{
			SetBoolPropertyValue("IsDownloadInvalidated", value);
		}
	}

	public string AppPrincipalId
	{
		get
		{
			return SPStorefrontData.ToStringIfNotNull(GetPropertyValue("AppPrincipalId"));
		}
		set
		{
			SetPropertyValue("AppPrincipalId", value);
		}
	}

	public SPAppInstanceMetadata(Dictionary<string, object> appProperties)
		: base(appProperties)
	{
	}

	public SPAppInstanceMetadata()
	{
	}

	public static SPAppInstanceMetadata Create(SPAppInstance instance)
	{
		if (SPClientSideFrameworkFlights.IsClientSideThirdPartyPackageDeploymentEnabled())
		{
			SPAppInstanceMetadata sPAppInstanceMetadata = new SPAppInstanceMetadata(new Dictionary<string, object>());
			sPAppInstanceMetadata.InstanceStatus = (int)instance.Status;
			sPAppInstanceMetadata.Id = instance.Id;
			sPAppInstanceMetadata.IsDownloadInvalidated = instance.App.IsDownloadInvalidated;
			sPAppInstanceMetadata.AppPrincipalId = instance.AppPrincipalId;
			return sPAppInstanceMetadata;
		}
		SPAppInstanceMetadata sPAppInstanceMetadata2 = new SPAppInstanceMetadata(new Dictionary<string, object>());
		sPAppInstanceMetadata2.InstanceStatus = (int)instance.Status;
		sPAppInstanceMetadata2.Id = instance.Id;
		sPAppInstanceMetadata2.IsDownloadInvalidated = instance.App.IsDownloadInvalidated;
		return sPAppInstanceMetadata2;
	}
}
