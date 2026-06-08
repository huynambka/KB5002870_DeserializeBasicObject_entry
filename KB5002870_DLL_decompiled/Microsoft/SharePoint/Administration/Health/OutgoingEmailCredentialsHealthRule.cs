using System;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Health;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class OutgoingEmailCredentialsHealthRule : SPHealthAnalysisRule
{
	private const string remedyCommand = "Set-SPApplicationCredentialKey";

	public override string Summary => SPResource.GetString("HealthRule_Summary_OutgoingEmailCredentialsHealthRule", new object[0]);

	public override string Explanation
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine(SPResource.GetString("HealthRule_Explanation_OutgoingEmailCredentialsHealthRule_1", new object[0]));
			stringBuilder.AppendLine();
			stringBuilder.AppendLine(SPResource.GetString("HealthRule_Explanation_OutgoingEmailCredentialsHealthRule_2", new object[0]));
			return stringBuilder.ToString();
		}
	}

	public override string Remedy => SPResource.GetString("HealthRule_Remedy_OutgoingEmailCredentialsHealthRule", new object[1] { "Set-SPApplicationCredentialKey" });

	public override SPHealthCheckErrorLevel ErrorLevel => (SPHealthCheckErrorLevel)1;

	public override SPHealthCategory Category => (SPHealthCategory)0;

	public override long KnowledgeBaseArticleId => 859533L;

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
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		SPHealthCheckStatus result = (SPHealthCheckStatus)0;
		if (!SPFarm.Joined)
		{
			ULS.SendTraceTag(35399810u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)15, "This server isn't joined to a farm. Can't run outgoing email credential check so throwing an exception.");
			throw new InvalidOperationException();
		}
		if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.OutboundMailSmtpAuthentication))
		{
			ULS.SendTraceTag(35399811u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)50, "SMTP authentication isn't supported in your environment. Skipping outgoing email credential check.");
			return (SPHealthCheckStatus)0;
		}
		SPAdministrationWebApplication local = SPAdministrationWebApplication.Local;
		if ((SPPersistedObject)(object)local != (SPPersistedObject)null)
		{
			if ((SPPersistedObject)(object)((SPWebApplication)local).OutboundMailServiceInstance != (SPPersistedObject)null)
			{
				if (((SPWebApplication)local).OutboundMailUserName != null)
				{
					try
					{
						if (((SPWebApplication)local).OutboundMailPassword != null)
						{
							ULS.SendTraceTag(35399812u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)100, "Farm-wide outgoing email credentials successfully retrieved.");
						}
					}
					catch
					{
						ULS.SendTraceTag(35399813u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)20, "Can't retrieve the farm-wide outgoing email SMTP password. The application credential key wasn't found on the local server or it doesn't match the application credential key originally used to store the SMTP password. This error will repeat for each web application that inherits the farm-wide outgoing email settings.");
						result = (SPHealthCheckStatus)1;
					}
				}
				else
				{
					ULS.SendTraceTag(35399814u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)100, "Farm-wide outgoing email is configured to use anonymous authentication.");
				}
			}
			else
			{
				ULS.SendTraceTag(35399815u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)100, "Farm-wide outgoing email hasn't been configured.");
			}
		}
		else
		{
			ULS.SendTraceTag(35399816u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)15, "Couldn't find the Central Administration web application.");
		}
		foreach (SPWebApplication item in (SPPersistedObjectCollection<SPWebApplication>)(object)SPWebService.ContentService.WebApplications)
		{
			if (!((SPPersistedObject)(object)item != (SPPersistedObject)null))
			{
				continue;
			}
			if ((SPPersistedObject)(object)item.OutboundMailServiceInstance != (SPPersistedObject)null)
			{
				if (item.OutboundMailUserName != null)
				{
					try
					{
						if (item.OutboundMailPassword != null)
						{
							ULS.SendTraceTag(35399817u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)100, "Outgoing email credentials successfully retrieved for the \"{0}\" web application.", new object[1] { ((SPPersistedObject)item).DisplayName });
						}
					}
					catch
					{
						ULS.SendTraceTag(35399818u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)20, "Can't retrieve the outgoing email SMTP password for the \"{0}\" web application. The application credential key wasn't found on the local server or it doesn't match the application credential key originally used to store the SMTP password.", new object[1] { ((SPPersistedObject)item).DisplayName });
						result = (SPHealthCheckStatus)1;
					}
				}
				else
				{
					ULS.SendTraceTag(35399819u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)100, "The \"{0}\" web application is configured to use anonymous authentication for outgoing email.", new object[1] { ((SPPersistedObject)item).DisplayName });
				}
			}
			else
			{
				ULS.SendTraceTag(35399820u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)100, "Outgoing email hasn't been configured for the \"{0}\" web application.", new object[1] { ((SPPersistedObject)item).DisplayName });
			}
		}
		return result;
	}
}
