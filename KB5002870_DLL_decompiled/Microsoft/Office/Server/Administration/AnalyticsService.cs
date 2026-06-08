using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Administration;

[Guid("339176D3-2B66-4e01-AE67-32276B755B6A")]
[Obsolete("AnalyticsService is no longer supported.")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal sealed class AnalyticsService : SPService
{
	private const string ModificationOnwer = "SessionState";

	public override string TypeName => StringResourceManager.GetString("AnalyticsServiceTypeName");

	public override bool Hidden => true;

	public AnalyticsService()
	{
	}

	public AnalyticsService(string serviceName, SPFarm farm)
		: base(serviceName, farm)
	{
	}
}
