using System;
using System.Collections.Generic;
using System.Management.Automation;
using Microsoft.Office.Visio.Server.Administration;
using Microsoft.Office.Visio.Server.Internal.Resources;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Visio.Server.Cmdlet;

[Cmdlet("Get", "SPVisioSafeDataProvider")]
internal sealed class GetSPVisioSafeDataProvider : SPGetCmdletBase<TrustedDataProviderWrapper>
{
	private string dataProviderId;

	private int dataProviderType;

	[Parameter(Mandatory = true, ValueFromPipeline = true, ValueFromPipelineByPropertyName = true)]
	[ValidateNotNullOrEmpty]
	public SPVisioServiceApplicationPipeBind VisioServiceApplication { get; set; }

	[Parameter(Mandatory = false)]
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

	[Parameter(Mandatory = false)]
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

	private static Exception VisioServiceApplicationNotFound => new ArgumentException(StringResourceManager.GetString("GetVisioServiceApplicationFailed"));

	protected override void InternalValidate()
	{
		if ((SPPersistedObject)(object)((SPCmdletPipeBind<VisioGraphicsServiceApplication>)VisioServiceApplication).Read() == (SPPersistedObject)null)
		{
			((SPCmdlet)this).ThrowTerminatingError(VisioServiceApplicationNotFound, (ErrorCategory)5, (object)VisioServiceApplication);
		}
	}

	protected override IEnumerable<TrustedDataProviderWrapper> RetrieveDataObjects()
	{
		VisioGraphicsServiceApplication visioGraphicsServiceApplication = ((SPCmdletPipeBind<VisioGraphicsServiceApplication>)VisioServiceApplication).Read();
		List<TrustedDataProviderWrapper> list = new List<TrustedDataProviderWrapper>();
		ConfigurationManager configurationManager = VisioServerContext.Get(((SPPersistedObject)visioGraphicsServiceApplication).Name).ConfigurationManager;
		if (string.IsNullOrEmpty(dataProviderId))
		{
			foreach (KeyValuePair<Guid, TrustedDataProvider> trustedDataProvider in configurationManager.TrustedDataProviders)
			{
				list.Add(new TrustedDataProviderWrapper(trustedDataProvider.Value));
			}
		}
		else
		{
			foreach (KeyValuePair<Guid, TrustedDataProvider> trustedDataProvider2 in configurationManager.TrustedDataProviders)
			{
				if (string.Compare(trustedDataProvider2.Value.DataProviderId, dataProviderId, StringComparison.OrdinalIgnoreCase) == 0 && dataProviderType == trustedDataProvider2.Value.DataProviderType)
				{
					list.Add(new TrustedDataProviderWrapper(trustedDataProvider2.Value));
				}
			}
		}
		return list;
	}
}
