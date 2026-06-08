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
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet(/*Could not decode attribute arguments.*/)]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
internal sealed class RemoveContentEnrichmentConfiguration : SPRemoveCmdletBase<ContentEnrichmentConfiguration>
{
	private const string AgentName = "ContentTransformation/ContentIntegrationEngine";

	private const string FlowName = "Microsoft.CrawlerFlow";

	private SearchServiceApplication searchApp;

	[Parameter(Mandatory = true, ValueFromPipeline = true)]
	public SearchServiceApplicationPipeBind SearchApplication { get; set; }

	protected override void InternalValidate()
	{
		searchApp = ((SPCmdletPipeBind<SearchServiceApplication>)SearchApplication).Read();
	}

	protected override void DeleteDataObject()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected O, but got Unknown
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Expected O, but got Unknown
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Expected O, but got Unknown
		if (!SearchAdminUtils.IsMOSSEnterpriseSKU() && !SearchAdminUtils.IsSharePointServerFISEnterpriseSKU())
		{
			throw new LicensingException(StringResourceManager.GetString((LocStringId)6825));
		}
		Content val = new Content(searchApp);
		foreach (ContentSource contentSource in val.ContentSources)
		{
			ContentSource val2 = contentSource;
			if ((int)val2.ContinuousCrawlStatus != 0)
			{
				((Cmdlet)this).WriteWarning("All crawls have to be stopped before a configuration update can be performed.");
				((SPCmdlet)this).ThrowTerminatingError((Exception)new ConstraintException("Cannot remove configuration while crawl is ongoing."), (ErrorCategory)14, (object)null);
			}
			if ((int)val2.CrawlStatus != 0)
			{
				((Cmdlet)this).WriteWarning("All crawls have to be stopped before a configuration update can be performed.");
				((SPCmdlet)this).ThrowTerminatingError((Exception)new ConstraintException("Cannot remove configuration while crawl is ongoing."), (ErrorCategory)14, (object)null);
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
		searchApp.ContentProcessingEnrichmentServiceEndpoint = null;
		searchApp.ContentProcessingEnrichmentServiceInputFields = null;
		searchApp.ContentProcessingEnrichmentServiceOutputFields = null;
		searchApp.ContentProcessingEnrichmentServiceTrigger = null;
		((SPPersistedObject)searchApp).Update();
	}
}
