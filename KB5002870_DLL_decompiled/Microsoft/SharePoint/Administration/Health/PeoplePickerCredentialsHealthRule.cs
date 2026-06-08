using System;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Health;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class PeoplePickerCredentialsHealthRule : SPHealthAnalysisRule
{
	private const string remedyCommand = "Set-SPApplicationCredentialKey";

	public override string Summary => SPResource.GetString("HealthRule_Summary_PeoplePickerCredentialsHealthRule", new object[0]);

	public override string Explanation
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine(SPResource.GetString("HealthRule_Explanation_PeoplePickerCredentialsHealthRule_1", new object[0]));
			stringBuilder.AppendLine();
			stringBuilder.AppendLine(SPResource.GetString("HealthRule_Explanation_PeoplePickerCredentialsHealthRule_2", new object[0]));
			return stringBuilder.ToString();
		}
	}

	public override string Remedy => SPResource.GetString("HealthRule_Remedy_PeoplePickerCredentialsHealthRule", new object[1] { "Set-SPApplicationCredentialKey" });

	public override SPHealthCheckErrorLevel ErrorLevel => (SPHealthCheckErrorLevel)1;

	public override SPHealthCategory Category => (SPHealthCategory)0;

	public override long KnowledgeBaseArticleId => 865922L;

	public override SPHealthAnalysisRuleAutomaticExecutionParameters AutomaticExecutionParameters
	{
		get
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected O, but got Unknown
			SPHealthAnalysisRuleAutomaticExecutionParameters val = new SPHealthAnalysisRuleAutomaticExecutionParameters();
			val.Schedule = (SPHealthCheckSchedule)1;
			val.Scope = (SPHealthCheckScope)1;
			val.ServiceType = typeof(SPWebService);
			return val;
		}
	}

	public override SPHealthCheckStatus Check()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		SPHealthCheckStatus result = (SPHealthCheckStatus)0;
		if (!SPFarm.Joined)
		{
			ULS.SendTraceTag(35135651u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)15, "This server isn't joined to a farm. Can't run People Picker credentials check so throwing exception.");
			throw new InvalidOperationException();
		}
		foreach (SPWebApplication item in (SPPersistedObjectCollection<SPWebApplication>)(object)SPWebService.ContentService.WebApplications)
		{
			foreach (SPPeoplePickerSearchActiveDirectoryDomain searchActiveDirectoryDomain in item.PeoplePickerSettings.SearchActiveDirectoryDomains)
			{
				if (searchActiveDirectoryDomain == null)
				{
					continue;
				}
				if (!string.IsNullOrEmpty(searchActiveDirectoryDomain.LoginName))
				{
					try
					{
						if (searchActiveDirectoryDomain.Password != null)
						{
							ULS.SendTraceTag(35135680u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)100, "Successfully retrieved the \"{0}\" People Picker credentials for the \"{1}\" web application.", new object[2]
							{
								searchActiveDirectoryDomain.DomainName,
								((SPPersistedObject)item).DisplayName
							});
						}
					}
					catch
					{
						ULS.SendTraceTag(35135681u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)10, "Failed to retrieve the \"{0}\" People Picker credentials for the \"{1}\" web application. The application credential key wasn't found on the local server or it doesn't match the application credential key originally used to store the People Picker credentials.", new object[2]
						{
							searchActiveDirectoryDomain.DomainName,
							((SPPersistedObject)item).DisplayName
						});
						result = (SPHealthCheckStatus)1;
					}
				}
				else
				{
					ULS.SendTraceTag(35135682u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)100, "The \"{0}\" People Picker settings for the \"{1}\" web application don't contain credentials.", new object[2]
					{
						searchActiveDirectoryDomain.DomainName,
						((SPPersistedObject)item).DisplayName
					});
				}
			}
		}
		return result;
	}
}
