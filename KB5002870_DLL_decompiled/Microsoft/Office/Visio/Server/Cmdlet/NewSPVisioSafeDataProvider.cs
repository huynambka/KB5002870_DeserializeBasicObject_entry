using System;
using System.Collections.Generic;
using System.Globalization;
using System.Management.Automation;
using Microsoft.Office.Visio.Server.Administration;
using Microsoft.Office.Visio.Server.Internal.Resources;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Visio.Server.Cmdlet;

[Cmdlet("New", "SPVisioSafeDataProvider")]
internal sealed class NewSPVisioSafeDataProvider : SPNewCmdletBase<TrustedDataProviderWrapper>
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
	[ValidateNotNullOrEmpty]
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

	[Parameter(Mandatory = false)]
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

	private static Exception VisioServiceApplicationNotFound => new ArgumentException(StringResourceManager.GetString("GetVisioServiceApplicationFailed"));

	private Exception SafeProviderAlreadyExists => new ArgumentException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString("SafeDataProviderAlreadyExists"), new object[2] { dataProviderId, dataProviderType }));

	protected override void InternalValidate()
	{
		if ((SPPersistedObject)(object)((SPCmdletPipeBind<VisioGraphicsServiceApplication>)VisioServiceApplication).Read() == (SPPersistedObject)null)
		{
			((SPCmdlet)this).ThrowTerminatingError(VisioServiceApplicationNotFound, (ErrorCategory)5, (object)VisioServiceApplication);
		}
	}

	protected override TrustedDataProviderWrapper CreateDataObject()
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
		if (trustedDataProvider != null)
		{
			((SPCmdlet)this).ThrowTerminatingError(SafeProviderAlreadyExists, (ErrorCategory)5, (object)DataProviderId);
		}
		else
		{
			trustedDataProvider = new TrustedDataProvider();
			trustedDataProvider.DataProviderId = DataProviderId;
			trustedDataProvider.DataProviderType = DataProviderType;
			trustedDataProvider.DataProviderTypeDescription = Description;
			configurationManager.TrustedDataProviders.Add(trustedDataProvider.Id, trustedDataProvider);
			configurationManager.SaveConfiguration();
		}
		return new TrustedDataProviderWrapper(trustedDataProvider);
	}
}
