using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("4eef28b4-97d9-4f29-b18e-d75eacd0f1d4")]
[Obsolete("Site inventory collection is no longer necessary for the new analytics platform.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPSiteInventoryUsageProvider : SPUsageProvider
{
	private const string ProviderName = "SiteInventory";

	private List<SPColumnDefinition> m_Columns;

	public override string TableName => "SiteInventory";

	public override IList<SPColumnDefinition> Columns
	{
		get
		{
			if (m_Columns == null)
			{
				List<SPColumnDefinition> list = new List<SPColumnDefinition>();
				list.Add(new SPColumnDefinition("WebApplicationId", SqlDbType.UniqueIdentifier));
				list.Add(new SPColumnDefinition("ServerUrl", SqlDbType.NVarChar, 256));
				list.Add(new SPColumnDefinition("SiteId", SqlDbType.UniqueIdentifier));
				list.Add(new SPColumnDefinition("SiteUrl", SqlDbType.NVarChar, 256));
				list.Add(new SPColumnDefinition("SiteTemplate", SqlDbType.NVarChar, 256));
				list.Add(new SPColumnDefinition("SiteSize", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("WebId", SqlDbType.UniqueIdentifier));
				list.Add(new SPColumnDefinition("WebUrl", SqlDbType.NVarChar, 256));
				list.Add(new SPColumnDefinition("ParentWebId", SqlDbType.UniqueIdentifier));
				list.Add(new SPColumnDefinition("Metrics", SqlDbType.Xml));
				list.Add(new SPColumnDefinition("MaxStorage", SqlDbType.BigInt));
				m_Columns = list;
			}
			return m_Columns;
		}
	}

	public override Type UsageEntryType => typeof(SPSiteInventoryUsageEntry);

	public override bool Hidden => true;

	public override string Description => SPResource.GetString("SPSiteInventoryUsageDefinitionDescription");

	public static SPSiteInventoryUsageProvider Local => SPUsageDefinition.GetLocal<SPSiteInventoryUsageProvider>();

	public SPSiteInventoryUsageProvider()
	{
	}

	public SPSiteInventoryUsageProvider(SPFarm farm)
		: base(farm)
	{
	}

	public override void Update()
	{
		ULS.SendTraceTag(946303345u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Begin Site Inventory Usage Provider update.");
		SPWebService contentService = SPWebService.ContentService;
		if (contentService != null)
		{
			foreach (SPWebApplication webApplication in contentService.WebApplications)
			{
				ULS.SendTraceTag(946303346u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Checking if site inventory job in web application '{0}' needs to be updated.", webApplication.Name);
				SPSiteInventoryCollectionJobDefinition value = webApplication.JobDefinitions.GetValue<SPSiteInventoryCollectionJobDefinition>("job-site-inventory-usage-collection");
				if (value != null && value.IsDisabled == Enabled)
				{
					ULS.SendTraceTag(946303347u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Updating site inventory job in web application '{0}' (old IsDisabled:{1}).", webApplication.Name, value.IsDisabled);
					value.IsDisabled = !Enabled;
					value.Update();
					ULS.SendTraceTag(946303348u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Updated site inventory job in web application '{0}' (new IsDisabled:{1}).", webApplication.Name, value.IsDisabled);
				}
			}
		}
		ULS.SendTraceTag(946303349u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Updating Site Inventory Usage Provider...");
		base.Update();
		ULS.SendTraceTag(946303350u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Ended Site Inventory Usage Provider update.");
	}

	public override SPUsageEntry ParseLogFileEntry(object[] value)
	{
		return new SPSiteInventoryUsageEntry(value);
	}
}
