using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Management.Automation;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;
using Microsoft.SharePoint.Taxonomy.Internal;

namespace Microsoft.SharePoint.Taxonomy.Cmdlet;

[Cmdlet("Get", "SPSiteSubscriptionMetadataConfig")]
internal class SPCmdletGetSiteSubscriptionMetadataConfig : SPGetCmdletBase<SiteSubscriptionMetadataSettings>
{
	private SPSiteSubscriptionPipeBind identity;

	private SPMetadataServiceProxyCmdletPipeBind serviceProxy;

	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0)]
	public SPSiteSubscriptionPipeBind Identity
	{
		get
		{
			return identity;
		}
		set
		{
			identity = value;
		}
	}

	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0)]
	public SPMetadataServiceProxyCmdletPipeBind ServiceProxy
	{
		get
		{
			return serviceProxy;
		}
		set
		{
			serviceProxy = value;
		}
	}

	protected override void InternalValidate()
	{
		if (Identity != null && ServiceProxy != null)
		{
			SPSiteSubscription siteSubscription = Identity.Read();
			MetadataWebServiceApplicationProxy metadataWebServiceApplicationProxy = ((SPCmdletPipeBind<MetadataWebServiceApplicationProxy>)ServiceProxy).Read();
			if ((SPPersistedObject)(object)metadataWebServiceApplicationProxy == (SPPersistedObject)null)
			{
				((SPCmdlet)this).WriteError((Exception)new InvalidOperationException(Resources.GetString("ErrorNonexistingServiceProxy")), (ErrorCategory)5, (object)this);
				((SPCmdlet)this).SkipProcessCurrentRecord();
			}
			base.DataObject = new SiteSubscriptionMetadataSettings(siteSubscription, metadataWebServiceApplicationProxy);
			if (base.DataObject == null)
			{
				((SPCmdlet)this).SkipProcessCurrentRecord();
			}
		}
	}

	protected override IEnumerable<SiteSubscriptionMetadataSettings> RetrieveDataObjects()
	{
		IEnumerable<SiteSubscriptionMetadataSettings> result = null;
		if (base.DataObject != null)
		{
			Collection<SiteSubscriptionMetadataSettings> collection = new Collection<SiteSubscriptionMetadataSettings>();
			collection.Add(base.DataObject);
			result = collection;
		}
		return result;
	}
}
