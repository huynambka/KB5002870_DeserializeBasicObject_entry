using System;
using System.Management.Automation;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;
using Microsoft.SharePoint.Taxonomy.Internal;

namespace Microsoft.SharePoint.Taxonomy.Cmdlet;

[Cmdlet("Clear", "SPMetadataWebServicePartitionData", DefaultParameterSetName = "Default")]
internal class SPCmdletClearMetadataWebServicePartitionData : SPCmdlet
{
	private Guid rawPartitionId;

	private SPSiteSubscriptionPipeBind identity;

	private Guid? contentDatabaseId;

	private MetadataWebServiceApplicationProxy metadataServiceProxy;

	private SPMetadataServiceProxyCmdletPipeBind serviceProxyBind;

	private SPServiceContextPipeBind privateServiceContext;

	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0, ParameterSetName = "Default")]
	[ValidateNotNull]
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

	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 1)]
	[ValidateNotNull]
	public SPMetadataServiceProxyCmdletPipeBind ServiceProxy
	{
		get
		{
			return serviceProxyBind;
		}
		set
		{
			serviceProxyBind = value;
		}
	}

	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0, ParameterSetName = "ServiceContext")]
	[ValidateNotNull]
	public SPServiceContextPipeBind ServiceContext
	{
		get
		{
			return privateServiceContext;
		}
		set
		{
			privateServiceContext = value;
		}
	}

	[Parameter(Mandatory = false)]
	public SwitchParameter FromServiceDatabase { get; set; }

	[Parameter(Mandatory = false)]
	[ValidateNotNull]
	public SPContentDatabasePipeBind FromContentDatabase { get; set; }

	protected override void InternalValidate()
	{
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		metadataServiceProxy = ((SPCmdletPipeBind<MetadataWebServiceApplicationProxy>)serviceProxyBind).Read();
		if ((SPPersistedObject)(object)metadataServiceProxy == (SPPersistedObject)null)
		{
			((SPCmdlet)this).WriteError((Exception)new InvalidOperationException(Resources.GetString("ErrorNonexistingServiceApplication")), (ErrorCategory)5, (object)this);
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
		switch (((PSCmdlet)this).ParameterSetName)
		{
		case "Default":
		{
			SPSiteSubscription siteSubscription = Identity.Read();
			rawPartitionId = metadataServiceProxy.GetRawPartitionId(siteSubscription);
			break;
		}
		case "ServiceContext":
		{
			SPServiceContext val = ServiceContext.Read();
			rawPartitionId = val.SiteSubscriptionId.Id;
			break;
		}
		}
		if (FromContentDatabase != null)
		{
			SwitchParameter fromServiceDatabase = FromServiceDatabase;
			if (((SwitchParameter)(ref fromServiceDatabase)).IsPresent)
			{
				((SPCmdlet)this).WriteError((Exception)new InvalidOperationException(Resources.GetString("ErrorCmdletSpecifiedBothDatabaseParams")), (ErrorCategory)5, (object)this);
				((SPCmdlet)this).SkipProcessCurrentRecord();
			}
			SPContentDatabase val2 = FromContentDatabase.Read();
			if ((SPPersistedObject)(object)val2 == (SPPersistedObject)null)
			{
				((SPCmdlet)this).WriteError((Exception)new InvalidOperationException(Resources.GetString("ErrorCmdletCannotFindContentDatabase")), (ErrorCategory)5, (object)this);
				((SPCmdlet)this).SkipProcessCurrentRecord();
			}
			else
			{
				contentDatabaseId = ((SPPersistedObject)val2).Id;
			}
		}
		else
		{
			SwitchParameter fromServiceDatabase2 = FromServiceDatabase;
			if (((SwitchParameter)(ref fromServiceDatabase2)).IsPresent)
			{
				contentDatabaseId = Guid.Empty;
			}
		}
	}

	protected override void InternalProcessRecord()
	{
		if (contentDatabaseId.HasValue)
		{
			metadataServiceProxy.ClearPartitionDataForDatabase(contentDatabaseId.Value, rawPartitionId);
		}
		else
		{
			metadataServiceProxy.ClearPartitionData(rawPartitionId);
		}
	}
}
