using System;
using System.Collections.Generic;
using System.Data;
using System.Management.Automation;
using System.Security.Permissions;
using System.ServiceModel;
using System.ServiceModel.Channels;
using Microsoft.Ceres.Common.Utils.Net;
using Microsoft.Ceres.Common.Utils.Registry;
using Microsoft.Ceres.Common.WcfUtils;
using Microsoft.Ceres.ContentEngine.Services.ContentIntegrationEngine;
using Microsoft.Ceres.CoreServices.Tools.Management.Client;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Administration.ContentProcessing;
using Microsoft.Office.Server.Search.Cmdlet.PipeBind;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("Set", "SPEnterpriseSearchContentEnrichmentConfiguration", SupportsShouldProcess = true)]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
internal sealed class SetContentEnrichmentConfiguration : SPSetCmdletBase<ContentEnrichmentConfiguration>
{
	private const string AgentName = "ContentTransformation/ContentIntegrationEngine";

	private const string FlowName = "Microsoft.CrawlerFlow";

	private SearchServiceApplication searchApp;

	[Parameter(Mandatory = true, ValueFromPipeline = true)]
	public SearchServiceApplicationPipeBind SearchApplication { get; set; }

	[Parameter(Mandatory = true, ValueFromPipeline = true)]
	public ContentEnrichmentConfigurationPipeBind ContentEnrichmentConfiguration { get; set; }

	protected override void UpdateDataObject()
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		if (!SearchAdminUtils.IsMOSSEnterpriseSKU() && !SearchAdminUtils.IsSharePointServerFISEnterpriseSKU())
		{
			throw new LicensingException(StringResourceManager.GetString((LocStringId)6825));
		}
		ValidateConfiguration(base.DataObject);
		if (((Cmdlet)this).ShouldProcess("ContentEnrichmentConfiguration", "Store Configuration"))
		{
			searchApp.ContentProcessingEnrichmentServiceEndpoint = base.DataObject.Endpoint;
			searchApp.ContentProcessingEnrichmentServiceFailureMode = base.DataObject.FailureMode;
			searchApp.ContentProcessingEnrichmentServiceInputFields = base.DataObject.InputProperties;
			searchApp.ContentProcessingEnrichmentServiceOutputFields = base.DataObject.OutputProperties;
			searchApp.ContentProcessingEnrichmentServiceTimeout = base.DataObject.Timeout;
			searchApp.ContentProcessingEnrichmentServiceTrigger = base.DataObject.Trigger;
			searchApp.ContentProcessingEnrichmentServiceDebugMode = base.DataObject.DebugMode;
			searchApp.ContentProcessingEnrichmentServiceSendRawData = base.DataObject.SendRawData;
			searchApp.ContentProcessingEnrichmentServiceMaxRawDataSize = base.DataObject.MaxRawDataSize;
			searchApp.ContentProcessingEnrichmentServiceHiddenFields = new List<string>();
			searchApp.ContentProcessingEnrichmentServiceReadOnlyFields = new List<string>();
			((SPPersistedObject)searchApp).Update();
		}
	}

	protected override void InternalValidate()
	{
		searchApp = ((SPCmdletPipeBind<SearchServiceApplication>)SearchApplication).Read();
		base.DataObject = ((SPCmdletPipeBind<ContentEnrichmentConfiguration>)ContentEnrichmentConfiguration).Read();
		if (base.DataObject == null)
		{
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
	}

	private void ValidateConfiguration(ContentEnrichmentConfiguration config)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Expected O, but got Unknown
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Expected O, but got Unknown
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Invalid comparison between Unknown and I4
		Content val = new Content(searchApp);
		if (!searchApp.IsSearchApplicationPaused())
		{
			foreach (ContentSource contentSource in val.ContentSources)
			{
				ContentSource val2 = contentSource;
				if ((int)val2.ContinuousCrawlStatus != 0)
				{
					((Cmdlet)this).WriteWarning("All continuous crawls have to be disabled before a configuration update can be performed.");
					((SPCmdlet)this).ThrowTerminatingError((Exception)new ConstraintException("Can not store configuration while continuous crawl is enabled."), (ErrorCategory)14, (object)null);
				}
				if ((int)val2.CrawlStatus != 0 && (int)val2.CrawlStatus != 2)
				{
					((Cmdlet)this).WriteWarning("All crawls have to be stopped or paused before a configuration update can be performed.");
					((SPCmdlet)this).ThrowTerminatingError((Exception)new ConstraintException("Can not store configuration while crawl is ongoing."), (ErrorCategory)14, (object)null);
				}
			}
		}
		try
		{
			Uri uri = searchApp.SystemManagerLocations[0];
			string serviceIdentity = ((object)((SPWindowsService)searchApp.SearchService).ProcessIdentity).ToString();
			string productName = RegistryUtils.ProductName;
			RegistryUtils.ProductName = "Office Server\\16.0\\Search";
			ClientConnectionSettings val3 = new ClientConnectionSettings();
			val3.Uri = uri;
			val3.ServiceIdentity = serviceIdentity;
			val3.SecureConnection = true;
			val3.ServiceIdentityType = (IdentityType)1;
			ClientConnectionSettings val4 = val3;
			Binding binding = ClientFactory.CreateBinding(val4, false);
			SystemClient val5 = new SystemClient(binding, (EndpointIdentity)null, (WcfServiceConfigurator)null);
			try
			{
				((AbstractSystemClient)val5).SystemManagerLocations = new Uri[1] { uri };
				if (((AbstractSystemClient)val5).Connect())
				{
					IContentIntegrationEngineManagementAgent managementAgentClient = ((AbstractSystemClient)val5).GetManagementAgentClient<IContentIntegrationEngineManagementAgent>(((AbstractSystemClient)val5).NodeName, "ContentTransformation/ContentIntegrationEngine");
					IEnumerable<FlowEvaluations> history = managementAgentClient.GetHistory();
					foreach (FlowEvaluations item in history)
					{
						if (item.Name == "Microsoft.CrawlerFlow" && item.HasActiveFlow)
						{
							managementAgentClient.AbortFlow(item.Identifier);
						}
					}
				}
			}
			finally
			{
				((IDisposable)val5)?.Dispose();
			}
			RegistryUtils.ProductName = productName;
		}
		catch (Exception)
		{
			((Cmdlet)this).WriteWarning("Unable to stop active flow instances, if any. Currently active flows might not pick up the configuration.");
		}
		if (config.DebugMode)
		{
			if (config.InputProperties != null && config.InputProperties.Count != 0)
			{
				((Cmdlet)this).WriteWarning("DebugMode is set to True, but there are properties specified in the InputProperties property. These will be ignored.");
			}
			if (config.OutputProperties != null && config.OutputProperties.Count != 0)
			{
				((Cmdlet)this).WriteWarning("DebugMode is set to True, but there are properties specified in the OutputProperties property. These will be ignored.");
			}
		}
		if (string.IsNullOrEmpty(config.Endpoint))
		{
			((SPCmdlet)this).ThrowTerminatingError((Exception)new ArgumentException("Endpoint"), (ErrorCategory)5, (object)config.Endpoint);
		}
		if (config.Timeout < 100 || config.Timeout > 30000)
		{
			((SPCmdlet)this).ThrowTerminatingError((Exception)new ArgumentException("Timeout"), (ErrorCategory)5, (object)config.Timeout);
		}
		if (!config.DebugMode && !config.ValidateInputProperties(searchApp))
		{
			((SPCmdlet)this).ThrowTerminatingError((Exception)new ArgumentException("InputProperties"), (ErrorCategory)5, (object)config.InputProperties);
		}
		if (!config.DebugMode && !config.ValidateOutputProperties(searchApp))
		{
			((SPCmdlet)this).ThrowTerminatingError((Exception)new ArgumentException("OutputProperties"), (ErrorCategory)5, (object)config.OutputProperties);
		}
		if (!config.DebugMode && !string.IsNullOrEmpty(config.Trigger) && !config.ValidateTrigger(searchApp))
		{
			((SPCmdlet)this).ThrowTerminatingError((Exception)new ArgumentException("Trigger"), (ErrorCategory)5, (object)config.Trigger);
		}
		if (!config.ValidateMaxRawDataSize())
		{
			((SPCmdlet)this).ThrowTerminatingError((Exception)new ArgumentException("MaxRawDataSize"), (ErrorCategory)5, (object)config.MaxRawDataSize);
		}
	}
}
