using System.Collections.Generic;
using System.Globalization;
using System.Management.Automation;
using System.Security.Permissions;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Administration.ContentProcessing;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("Get", "SPEnterpriseSearchContentEnrichmentConfiguration")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
internal sealed class GetContentEnrichmentConfiguration : SPGetCmdletBase<ContentEnrichmentConfiguration>
{
	private SearchServiceApplication searchApp;

	[Parameter(Mandatory = true, ValueFromPipeline = true)]
	public SearchServiceApplicationPipeBind SearchApplication { get; set; }

	protected override void InternalValidate()
	{
		searchApp = ((SPCmdletPipeBind<SearchServiceApplication>)SearchApplication).Read();
		if ((SPPersistedObject)(object)searchApp == (SPPersistedObject)null)
		{
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
	}

	protected override IEnumerable<ContentEnrichmentConfiguration> RetrieveDataObjects()
	{
		if (!SearchAdminUtils.IsMOSSEnterpriseSKU() && !SearchAdminUtils.IsSharePointServerFISEnterpriseSKU())
		{
			throw new LicensingException(StringResourceManager.GetString((LocStringId)6825));
		}
		if (!string.IsNullOrEmpty(searchApp.ContentProcessingEnrichmentServiceEndpoint))
		{
			string endPoint = searchApp.ContentProcessingEnrichmentServiceEndpoint;
			int timeout = searchApp.ContentProcessingEnrichmentServiceTimeout;
			FailureMode failureMode = searchApp.ContentProcessingEnrichmentServiceFailureMode;
			List<string> inputProperties = searchApp.ContentProcessingEnrichmentServiceInputFields;
			List<string> outputProperties = searchApp.ContentProcessingEnrichmentServiceOutputFields;
			string trigger = searchApp.ContentProcessingEnrichmentServiceTrigger;
			bool debugMode = searchApp.ContentProcessingEnrichmentServiceDebugMode;
			bool sendRawData = searchApp.ContentProcessingEnrichmentServiceSendRawData;
			int maxRawDataSize = searchApp.ContentProcessingEnrichmentServiceMaxRawDataSize;
			yield return new ContentEnrichmentConfiguration(endPoint, timeout, failureMode, inputProperties, outputProperties, trigger, debugMode, sendRawData, maxRawDataSize);
		}
		else
		{
			((Cmdlet)this).WriteWarning(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)1369), new object[1] { "ContentEnrichmentConfiguration" }));
		}
	}
}
