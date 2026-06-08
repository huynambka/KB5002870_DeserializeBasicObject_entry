using System;
using System.Collections.Generic;
using System.IO;
using System.Security.AccessControl;
using System.Security.Permissions;
using System.Security.Principal;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Health;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class VerifyUserGroupPermissions : SPHealthAnalysisRule
{
	private List<string> m_folderName = new List<string>();

	public override string Summary => SPResource.GetString("HealthRule_Summary_VerifyUserGroupPermissions", new object[0]);

	public override string Explanation => SPResource.GetString("HealthRule_Explanation_VerifyUserGroupPermissions", new object[1] { string.Join(", ", m_folderName) });

	public override string Remedy => SPResource.GetString("HealthRule_Remedy_VerifyUserGroupPermissions", new object[0]);

	public override SPHealthCategory Category => (SPHealthCategory)1;

	public override SPHealthCheckErrorLevel ErrorLevel => (SPHealthCheckErrorLevel)2;

	public override SPHealthAnalysisRuleAutomaticExecutionParameters AutomaticExecutionParameters
	{
		get
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected O, but got Unknown
			SPHealthAnalysisRuleAutomaticExecutionParameters val = new SPHealthAnalysisRuleAutomaticExecutionParameters();
			val.Schedule = (SPHealthCheckSchedule)1;
			val.Scope = (SPHealthCheckScope)1;
			val.ServiceType = typeof(SPTimerService);
			return val;
		}
	}

	public override bool Enabled => true;

	public override SPHealthCheckStatus Check()
	{
		string text = Environment.GetEnvironmentVariable("CommonProgramFiles") ?? Environment.GetFolderPath(Environment.SpecialFolder.CommonProgramFiles);
		string[] array = new string[2] { "14", "16" };
		bool flag = true;
		foreach (string text2 in array)
		{
			string name = $"%COMMONPROGRAMFILES%\\Microsoft Shared\\Web Server Extensions\\{text2}\\TEMPLATE\\LAYOUTS";
			string text3 = Environment.ExpandEnvironmentVariables(name);
			if (!Directory.Exists(text3))
			{
				text3 = Path.Combine(text, "Microsoft Shared", "Web Server Extensions", text2, "TEMPLATE", "LAYOUTS");
			}
			if (Directory.Exists(text3))
			{
				DirectorySecurity accessControl = Directory.GetAccessControl(text3);
				AuthorizationRuleCollection accessRules = accessControl.GetAccessRules(includeExplicit: true, includeInherited: true, typeof(NTAccount));
				foreach (FileSystemAccessRule item in accessRules)
				{
					if (item.IdentityReference.Value.IndexOf("WSS_WPG", StringComparison.OrdinalIgnoreCase) >= 0 && (item.FileSystemRights.HasFlag(FileSystemRights.FullControl) || item.FileSystemRights.HasFlag(FileSystemRights.Modify) || item.FileSystemRights.HasFlag(FileSystemRights.Write)))
					{
						m_folderName.Add(text3);
						flag = false;
					}
				}
			}
			else
			{
				ULS.SendTraceTag(0u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)50, "The LAYOUTS folder does not exist at {0}", new object[1] { text3 });
			}
		}
		if (flag)
		{
			return (SPHealthCheckStatus)0;
		}
		return (SPHealthCheckStatus)1;
	}
}
