using System.Collections.Generic;
using System.Data;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Diagnostics;

internal class SPSiteSizeDiagnosticProvider : SPContentDatabaseDiagnosticProvider
{
	internal static string s_Name = "job-diagnostics-site-size-provider";

	public override string TableName => "SiteSize";

	public override IList<SPColumnDefinition> Columns
	{
		get
		{
			List<SPColumnDefinition> list = new List<SPColumnDefinition>();
			list.Add(new SPColumnDefinition("DiskUsed", SqlDbType.BigInt));
			list.Add(new SPColumnDefinition("FullUrl", SqlDbType.NVarChar, 260));
			list.Add(new SPColumnDefinition("Id", SqlDbType.UniqueIdentifier));
			list.Add(new SPColumnDefinition("SubscriptionId", SqlDbType.VarBinary, 16));
			list.Add(new SPColumnDefinition("WebTemplate", SqlDbType.Int));
			return list;
		}
	}

	public override string Description => SPResource.GetString("SPSiteSizeDiagnosticProviderDescription");

	public override string DisplayName => SPResource.GetString("SPSiteSizeDiagnosticProviderTitle");

	protected override string Query => "SELECT S.DiskUsed, S.FullUrl, S.Id, S.SubscriptionId, W.WebTemplate FROM sites S\r\n                            INNER JOIN Webs W\r\n                                ON S.Id = W.SiteId\r\n                                AND W.Id = S.RootWebId";

	public SPSiteSizeDiagnosticProvider()
	{
	}

	public SPSiteSizeDiagnosticProvider(SPService service)
		: base(SPResource.GetString("SPSiteSizeDiagnosticProviderDescription"), s_Name, new SPDailySchedule
		{
			BeginHour = 22,
			EndHour = 23
		}.ToString(), service)
	{
		base.Title = SPResource.GetString("SPSiteSizeDiagnosticProviderTitle");
	}
}
