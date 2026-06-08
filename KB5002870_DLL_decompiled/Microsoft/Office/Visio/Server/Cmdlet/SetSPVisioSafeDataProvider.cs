using System;
using System.Collections.Generic;
using System.Management.Automation;
using Microsoft.Office.Visio.Server.Administration;
using Microsoft.Office.Visio.Server.Internal.Resources;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Visio.Server.Cmdlet;

[Cmdlet("Set", "SPVisioSafeDataProvider")]
internal sealed class SetSPVisioSafeDataProvider : SPSetCmdletBase<TrustedDataProviderWrapper>
{
	private string dataProviderId;

	private int dataProviderType;

	private string description;

	[Parameter(Mandatory = true, ValueFromPipeline = true, ValueFromPipelineByPropertyName = true)]
	[ValidateNotNullOrEmpty]
	public SPVisioServiceApplicationPipeBind VisioServiceApplication { get; set; }

	[Parameter(Mandatory = true)]
	[ValidateNotNullOrEmpty]
	public string DataProviderId
	{
		get
		{
			return dataProviderId;
		}
		set
		{
			dataProviderId = value;
		}
	}

	[Parameter(Mandatory = true)]
	public int DataProviderType
	{
		get
		{
			return dataProviderType;
		}
		set
		{
			dataProviderType = value;
		}
	}

	[Parameter(Mandatory = true)]
	[ValidateNotNullOrEmpty]
	public string Description
	{
		get
		{
			return description;
		}
		set
		{
			description = value;
		}
	}

	private static Exception SafeProviderNotFound => new ArgumentException(StringResourceManager.GetString("SafeDataProviderNotFound"));

	private static Exception VisioServiceApplicationNotFound => new ArgumentException(StringResourceManager.GetString("GetVisioServiceApplicationFailed"));

	protected override void InternalValidate()
	{
		if ((SPPersistedObject)(object)((SPCmdletPipeBind<VisioGraphicsServiceApplication>)VisioServiceApplication).Read() == (SPPersistedObject)null)
		{
			((SPCmdlet)this).ThrowTerminatingError(VisioServiceApplicationNotFound, (ErrorCategory)5, (object)VisioServiceApplication);
		}
	}

	protected override void UpdateDataObject()
	{
		VisioGraphicsServiceApplication visioGraphicsServiceApplication = ((SPCmdletPipeBind<VisioGraphicsServiceApplication>)VisioServiceApplication).Read();
		TrustedDataProvider trustedDataProvider = null;
		ConfigurationManager configurationManager = VisioServerContext.Get(((SPPersistedObject)visioGraphicsServiceApplication).Name).ConfigurationManager;
		foreach (KeyValuePair<Guid, TrustedDataProvider> trustedDataProvider2 in configurationManager.TrustedDataProviders)
		{
			if (string.Compare(trustedDataProvider2.Value.DataProviderId, dataProviderId, StringComparison.OrdinalIgnoreCase) == 0 && dataProviderType == trustedDataProvider2.Value.DataProviderType)
			{
				trustedDataProvider = trustedDataProvider2.Value;
				break;
			}
		}
		if (trustedDataProvider == null)
		{
			((SPCmdlet)this).ThrowTerminatingError(SafeProviderNotFound, (ErrorCategory)5, (object)DataProviderId);
			return;
		}
		trustedDataProvider.DataProviderTypeDescription = description;
		configurationManager.SaveConfiguration();
	}
}
