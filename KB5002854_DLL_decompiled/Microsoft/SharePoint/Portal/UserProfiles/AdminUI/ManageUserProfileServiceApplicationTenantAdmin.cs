using System;
using Cil;
using Cil.Events.Internal;
using Cil.Events.SharepointOnline;
using Microsoft.SharePoint.Portal.GlobalEnums;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.UserProfiles.AdminUI;

public class ManageUserProfileServiceApplicationTenantAdmin : ManageUserProfileServiceApplicationBase
{
	protected FeatureLinkSections Sections;

	private void Page_Init(object sender, EventArgs e)
	{
		base.ApplicationId = Guid.Empty.ToString();
	}

	private void Page_Load(object sender, EventArgs e)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected O, but got Unknown
		IncomingRequestQosEvent val = new IncomingRequestQosEvent(NullableEnum.op_Implicit((Enum)SPOperationId.SPOTenantAdmin_V1_UserProfilesOnLoad), NullableEnum.op_Implicit((Enum)null), NullableEnum.op_Implicit((Enum)SPComponentId.SPOTenantAdmin), NullableEnum.op_Implicit((Enum)SPFeatureId.SPOTenantAdmin_V1), NullableEnum.op_Implicit((Enum)null), NullableEnum.op_Implicit((Enum)null), false, (string)null, default(Guid), default(Guid));
		((QosEventBase)val).SetResult((QosErrorType)0, (string)null, 0, (string)null);
		SPLogger.LogEvent((object)val, (SPLogLevel)4, "Page_Load", "d:\\dbs\\el\\zlt\\dev\\sps\\Portal\\UI\\ProfileAdmin\\ManageUserProfileServiceApplication.aspx.cs", 372);
		TestProxyConnection();
	}
}
