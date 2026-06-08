using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Internal;

namespace Microsoft.Office.Project.Server.Library;

public static class ReportingConstants
{
	internal const string PWABIReportTag = "PWABIReportTag";

	internal const string PWABIReportTagId = "EB647D03-2E94-4558-9712-CCDEFDE1AF0C";

	internal const string PWABITemplateTag = "PWABITemplateTag";

	internal const string PWABITemplateTagId = "D7EFDC68-DA2C-44FA-A9D6-2F727E12CF24";

	internal const string PWABIDCTag = "PWABIDCTag";

	internal const string PWABIDCTagId = "9A0BBD12-D9D8-4568-A963-AECB59DDCF7B";

	internal const string OfficeDataConnectionFileContentTypeId = "0x010100629D00608F814dd6AC8A86903AEE72AA";

	internal const string DocumentContentTypeId = "0x0101";

	internal const string DataConnectionLibraryId = "00BFEA71-DBD7-4F72-B8CB-DA7AC0440130";

	internal const string REPORTCENTERCONTENTMETADATA = "ReportCenterContentMetadata.xml";

	internal const string PWABIReportsDLUrl = "PWAReports";

	internal const string PWABITemplatesDLUrl = "PWATemplates";

	internal const string PWABIDataConnectionsDLUrl = "PWADataConnections";

	internal const decimal FixedCostValueZeroThreshold = 0.005m;

	internal const string BIAzureAppId = "00000009-0000-0000-c000-000000000000";

	internal const string PowerBIFairfaxAppId = "fc4979e5-0aa5-429f-b13a-5d1365be5566";

	internal static readonly Guid PWABIDocLibsFeatureId = new Guid("4FC2FADD-212E-4C91-99C0-90ADDC6809C2");

	internal static readonly Guid PWABIODataReportsFeatureId = new Guid("ADCB2645-EAAC-4EBD-A5FF-9F4743CC8743");

	private static Guid PowerBIFairFaxAppId_KillSwitch = new Guid("{2BA9FA49-EFD1-49A8-9295-6B7C8355AD90}");

	private static HashSet<string> appIdList = new HashSet<string> { "00000009-0000-0000-c000-000000000000", "fc4979e5-0aa5-429f-b13a-5d1365be5566" };

	public static IEnumerable<string> ProjectODataWellKnownAppList
	{
		get
		{
			List<string> list = new List<string>();
			if (SPKillSwitch.IsActivated(PowerBIFairFaxAppId_KillSwitch, "5/2/2017", "Use well known app principal for PowerBI Fairfax"))
			{
				list.Add("fc4979e5-0aa5-429f-b13a-5d1365be5566");
			}
			return appIdList.Except(list).ToArray();
		}
	}
}
