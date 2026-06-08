using System;
using System.Globalization;
using Cil;
using Cil.Events.Internal;
using Cil.Events.SharepointOnline;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Internal.UI.Tenant;

public class ManageSearch : LayoutsPageBase
{
	protected SPLinkButton ManageAuthPagesLink;

	public bool IsSPFSKU => SearchAdminUtils.IsSPFSKU();

	protected override void OnLoad(EventArgs e)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected O, but got Unknown
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Invalid comparison between I4 and Unknown
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		IncomingRequestQosEvent val = new IncomingRequestQosEvent(NullableEnum.op_Implicit((Enum)SPOperationId.SPOTenantAdmin_V1_SearchOnLoad), NullableEnum.op_Implicit((Enum)null), NullableEnum.op_Implicit((Enum)SPComponentId.SPOTenantAdmin), NullableEnum.op_Implicit((Enum)SPFeatureId.SPOTenantAdmin_V1), NullableEnum.op_Implicit((Enum)null), NullableEnum.op_Implicit((Enum)null), false, (string)null, default(Guid), default(Guid));
		((QosEventBase)val).SetResult((QosErrorType)0, (string)null, 0, (string)null);
		SPLogger.LogEvent(val, SPLogLevel.Information, "OnLoad", "d:\\dbs\\el\\zlt\\dev\\search\\managed\\lib\\Pages\\Admin\\Tenant\\ManageSearch.aspx.cs", 47);
		((LayoutsPageBase)this).OnLoad(e);
		SPContext current = SPContext.Current;
		if (current == null)
		{
			throw new InvalidOperationException();
		}
		if (current.SiteSubscription == null || (SPSiteSubscriptionIdentifier)null == SPContext.Current.Site.SiteSubscription.Id)
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "TenantAdminNoSiteSubscription", new object[0]));
		}
		if (1 != (int)current.Site.AdministrationSiteType)
		{
			throw new SPException(SPResource.GetString("NonTenantAdministrationSite", new object[0]));
		}
	}
}
