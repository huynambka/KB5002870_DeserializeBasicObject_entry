using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.Health;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class EndOfSupportNotificationRule : SPHealthAnalysisRule
{
	public override string Summary => SPResource.GetString("HealthRule_Summary_EndOfSupportNotification", new object[0]);

	public override string Explanation
	{
		get
		{
			SPAdministrationWebApplication local = SPAdministrationWebApplication.Local;
			string arg = null;
			SPSite val = ((SPWebApplication)local).Sites["/"];
			try
			{
				arg = SPUtility.FormatDate(val.RootWeb, SPConstants.EndOfSupportDate, (SPDateFormat)6);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			return string.Format(SPResource.GetString("EndOfSupportNotification_Message_Reached", new object[0]), arg);
		}
	}

	public override string Remedy => string.Format(SPResource.GetString("EndOfSupportNotification_Learn_PowerShell", new object[0]), SPConstants.EndOfSupportNotificationLink);

	public override SPHealthCheckErrorLevel ErrorLevel => (SPHealthCheckErrorLevel)1;

	public override SPHealthCategory Category => (SPHealthCategory)3;

	public override long KnowledgeBaseArticleId => 2198656L;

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

	public override SPHealthCheckStatus Check()
	{
		if (DateTime.Compare(DateTime.UtcNow.AddDays(-1.0), SPConstants.EndOfSupportDate) >= 0)
		{
			SPAdministrationWebApplication local = SPAdministrationWebApplication.Local;
			string text = null;
			SPSite val = ((SPWebApplication)local).Sites["/"];
			try
			{
				text = SPUtility.FormatDate(val.RootWeb, SPConstants.EndOfSupportDate, (SPDateFormat)6);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			ULSEvent.eventWSS_EndOfSupportNotification.Send(SPResource.GetString("ShortProductNameForSharePointServer", new object[0]), text, SPConstants.EndOfSupportNotificationLink);
		}
		return (SPHealthCheckStatus)0;
	}
}
