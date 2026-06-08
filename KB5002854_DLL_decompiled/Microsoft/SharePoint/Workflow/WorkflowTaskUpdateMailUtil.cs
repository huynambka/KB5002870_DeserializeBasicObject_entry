using System;
using System.Globalization;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Workflow;

internal class WorkflowTaskUpdateMailUtil : ThreadCultureScope
{
	private enum EventType
	{
		Adding,
		Updating,
		Completing,
		Deleting
	}

	private static readonly Guid SharePoint2010WorkflowLoggingKillswitch = new Guid("606E7305-FCBE-4515-8F56-E151398E6D7C");

	private EventType m_et;

	private SPWeb m_web;

	private CultureInfo m_ci;

	private SPList m_list;

	private SPFieldCollection m_fc;

	private SPListItem m_item;

	private string m_strActionName;

	private string m_strActorName;

	private string m_strMailToOffsite;

	private bool m_fGotUserAssigned;

	private SPUser m_userAssigned;

	private object this[Guid fieldId]
	{
		get
		{
			SPField fieldById = m_fc.GetFieldById(fieldId, bThrowException: false);
			if (fieldById == null)
			{
				return null;
			}
			if (m_item != null)
			{
				return m_item[fieldId];
			}
			return null;
		}
	}

	internal string StrToday => m_web.RegionalSettings.TimeZone.UTCToLocalTime(DateTime.UtcNow).ToString("d", CurrentCultureInfo);

	private CultureInfo CurrentCultureInfo
	{
		get
		{
			if (m_ci == null)
			{
				m_ci = m_web.Locale;
			}
			return m_ci;
		}
	}

	public WorkflowTaskUpdateMailUtil(SPListItem task)
		: base(task.ParentList.ParentWeb)
	{
		m_item = task;
		m_list = task.ParentList;
		m_fc = m_list.Fields;
		m_web = m_list.ParentWeb;
	}

	private void SendTaskDeletionMail(SPUser user)
	{
		MailMessage mailMessage = new MailMessage(fAppendHtmlTag: true, fHtmlEncode: false);
		mailMessage.Web = m_web;
		mailMessage.From = m_web.Site.WebApplication.OutboundMailSenderAddress;
		mailMessage.To = user.Email;
		mailMessage.Subject = string.Format(CultureInfo.InvariantCulture, SPResource.GetString("WorkflowTaskEmailSubjectDeleted"), new object[2]
		{
			m_list.Title,
			(string)this[SPBuiltInFieldId.Title]
		});
		mailMessage.Body = GenerateEmailBody();
		mailMessage.FSend();
	}

	internal static bool FIsWorkflowTask(SPListItem item)
	{
		if (!item.ParentList.AllowContentTypes)
		{
			return false;
		}
		object obj = null;
		try
		{
			obj = item[SPBuiltInFieldId.ContentTypeId];
		}
		catch (ArgumentException ex)
		{
			if (!SPKillSwitch.IsActivated(SharePoint2010WorkflowLoggingKillswitch, "5/23/2017", "SharePoint2010WorkflowLoggingKillswitch"))
			{
				ULS.SendExceptionTag(23454084u, ULSCat.msoulscat_WSS_Workflow, ex);
			}
		}
		if (obj == null)
		{
			return false;
		}
		return ((!(obj is string id)) ? ((SPContentTypeId)obj) : new SPContentTypeId(id)).IsChildOf(SPBuiltInContentTypeId.WorkflowTask);
	}

	private static bool FHasCustomEmailBody(SPListItem item)
	{
		return Convert.ToBoolean(item[SPBuiltInFieldId.HasCustomEmailBody], CultureInfo.InvariantCulture);
	}

	internal static string GenerateEmailBodyForNewTask(SPListItem item, SPUser author)
	{
		if (item == null)
		{
			throw new ArgumentNullException();
		}
		using WorkflowTaskUpdateMailUtil workflowTaskUpdateMailUtil = new WorkflowTaskUpdateMailUtil(item);
		workflowTaskUpdateMailUtil.m_et = EventType.Adding;
		workflowTaskUpdateMailUtil.m_strActionName = "WorkflowTaskEmailTitleAssign";
		workflowTaskUpdateMailUtil.m_strActorName = author.Name;
		return workflowTaskUpdateMailUtil.GenerateEmailBody();
	}

	internal static string GenerateEmailBodyForTaskUpdate(SPListItem item, bool isComplete, string assigneeBefore, string assigneeAfter, string actor)
	{
		if (item == null)
		{
			throw new ArgumentNullException();
		}
		if (!FIsWorkflowTask(item))
		{
			return null;
		}
		if (FHasCustomEmailBody(item))
		{
			return null;
		}
		if (!(bool)item[SPBuiltInFieldId.SendEmailNotification] || !item.ParentList.EnableAssignToEmail)
		{
			return null;
		}
		using WorkflowTaskUpdateMailUtil workflowTaskUpdateMailUtil = new WorkflowTaskUpdateMailUtil(item);
		workflowTaskUpdateMailUtil.m_et = EventType.Updating;
		workflowTaskUpdateMailUtil.m_strActorName = ((actor != null) ? actor : item.Web.CurrentUser.Name);
		workflowTaskUpdateMailUtil.m_strActionName = "WorkflowTaskEmailTitleUpdate";
		if (isComplete)
		{
			SPUser sPUser = workflowTaskUpdateMailUtil.SPUserFromSPUserString((string)item[SPBuiltInFieldId.Editor]);
			if (sPUser != null)
			{
				workflowTaskUpdateMailUtil.m_strActorName = sPUser.Name;
			}
			workflowTaskUpdateMailUtil.m_et = EventType.Completing;
			workflowTaskUpdateMailUtil.m_strActionName = "WorkflowTaskEmailTitleComplete";
		}
		return workflowTaskUpdateMailUtil.GenerateEmailBody();
	}

	internal static string GenerateEmailBodyForTaskUpdate(SPListItem item, bool isComplete, string assigneeBefore, string assigneeAfter)
	{
		return GenerateEmailBodyForTaskUpdate(item, isComplete, assigneeBefore, assigneeAfter, null);
	}

	internal static string GenerateEmailBodyForTaskUpdate(SPListItem item, SPItemEventProperties properties)
	{
		object obj = properties.AfterProperties["Completed"];
		bool isComplete = obj != null && (string)obj == "1";
		string assigneeBefore = (string)properties.BeforeProperties["AssignedTo"];
		string assigneeAfter = (string)properties.AfterProperties["AssignedTo"];
		return GenerateEmailBodyForTaskUpdate(item, isComplete, assigneeBefore, assigneeAfter, properties.UserDisplayName);
	}

	internal static void SendEmailForTaskDelete(SPListItem item)
	{
		if (item == null)
		{
			throw new ArgumentNullException();
		}
		if (!FIsWorkflowTask(item) || FHasCustomEmailBody(item) || !(bool)item[SPBuiltInFieldId.SendEmailNotification] || !item.ParentList.EnableAssignToEmail)
		{
			return;
		}
		string value = item[SPBuiltInFieldId.AssignedTo]?.ToString();
		if (string.IsNullOrEmpty(value))
		{
			return;
		}
		using WorkflowTaskUpdateMailUtil workflowTaskUpdateMailUtil = new WorkflowTaskUpdateMailUtil(item);
		workflowTaskUpdateMailUtil.m_et = EventType.Deleting;
		workflowTaskUpdateMailUtil.m_strActionName = "WorkflowTaskEmailTitleDelete";
		workflowTaskUpdateMailUtil.m_strActorName = item.Web.CurrentUser.Name;
		SPUser sPUser = workflowTaskUpdateMailUtil.SPUserAssigned();
		if (sPUser != null && !(workflowTaskUpdateMailUtil.m_strActorName == sPUser.Name) && SPUtility.DoesUserHavePermissions(sPUser, SPBasePermissions.ViewListItems, workflowTaskUpdateMailUtil.m_web))
		{
			workflowTaskUpdateMailUtil.SendTaskDeletionMail(sPUser);
		}
	}

	private string GenerateEmailBody()
	{
		bool flag = !string.IsNullOrEmpty((string)this[SPBuiltInFieldId.OffsiteParticipant]);
		string text = ((!flag) ? SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, SPResource.GetString(m_strActionName), new object[2] { m_strActorName, StrToday })) : string.Format(CultureInfo.InvariantCulture, GetStringEncoded("WorkflowTaskEmailTitleAssignForOffsite"), new object[2]
		{
			StrMailToOffsite(),
			StrToday
		}));
		if (m_et == EventType.Updating)
		{
			string text2 = m_web.Url + "/" + SPUtility.GetLayoutsFolder(m_web) + "/Versions.aspx?List=" + SPHttpUtility.UrlKeyValueEncode(m_list.ID.ToString()) + "&ID=" + Convert.ToString(this[SPBuiltInFieldId.ID], CultureInfo.InvariantCulture);
			string str = string.Format(CultureInfo.InvariantCulture, SPResource.GetString("WorkflowTaskEmailVersionLinkUpLevel"), new object[1] { text2 });
			text = text + "<br>" + SPWorkflowUtility.StrFormattedForEmail(str);
		}
		else if (m_et != EventType.Deleting)
		{
			text = text + "<br>" + StrFormattedDueDateForEmail();
		}
		string strRow = StrRow2(flag);
		string strRow2 = StrRow3(flag);
		return SPWorkflowUtility.StrFormattedEmailBody(m_list.Direction, text, strRow, strRow2, null);
	}

	private string StrRow2(bool fOffsite)
	{
		string text;
		if (fOffsite)
		{
			text = (string)this[SPBuiltInFieldId.OffsiteParticipantReason];
			if (m_web.Site.WebApplication.ExternalWorkflowParticipantsEnabled)
			{
				text = text + ' ' + string.Format(CultureInfo.InvariantCulture, GetStringEncoded("WorkflowTaskEmailOffsiteSent"), new object[1] { StrMailToOffsite() });
			}
		}
		else if (m_et == EventType.Deleting)
		{
			text = string.Format(CultureInfo.InvariantCulture, GetStringEncoded("WorkflowTaskEmailDeletedRow2"), new object[1] { StrItemLink() });
		}
		else
		{
			text = (string)this[SPBuiltInFieldId.Body];
			if (text != null)
			{
				text = text.Replace("\r\n", "<br>");
			}
		}
		return text;
	}

	private string StrRow3(bool fOffsite)
	{
		if (m_et == EventType.Completing)
		{
			string text = m_web.Url + "/" + SPUtility.GetLayoutsFolder(m_web) + "/WrkStat.aspx?WorkflowInstanceID=" + SPHttpUtility.UrlKeyValueEncode(this[SPBuiltInFieldId.WorkflowInstanceID].ToString());
			return string.Format(CultureInfo.InvariantCulture, SPResource.GetString("WorkflowTaskEmailStatusLinkUpLevel"), new object[1] { text });
		}
		if (m_et == EventType.Deleting)
		{
			SPUser sPUser = SPUserFromSPUserString((string)this[SPBuiltInFieldId.Author]);
			string text2 = ((!string.IsNullOrEmpty(sPUser.Email)) ? ("<a href=\"mailto:" + sPUser.Email + "\">" + sPUser.Name + "</a>") : sPUser.Name);
			return string.Format(CultureInfo.InvariantCulture, GetStringEncoded("WorkflowTaskEmailDeletedRow3"), new object[1] { text2 });
		}
		if (fOffsite)
		{
			if (m_web.Site.WebApplication.ExternalWorkflowParticipantsEnabled)
			{
				return string.Format(CultureInfo.InvariantCulture, SPResource.GetString("WorkflowTaskEmailInstructionsStructure1to2"), new object[2]
				{
					StrInstructionWait(),
					StrInstructionEditTask(fDownLevel: false, fRequestAccess: true)
				});
			}
			return string.Format(CultureInfo.InvariantCulture, SPResource.GetString("WorkflowTaskEmailInstructionsStructure1to3"), new object[3]
			{
				StrInstructionSend(),
				StrInstructionAsk(),
				StrInstructionEditTask(fDownLevel: false, fRequestAccess: true)
			});
		}
		if (this[SPBuiltInFieldId.WorkflowListId] == null)
		{
			return StrTaskInstructionsSite(fDownLevel: false);
		}
		return StrTaskInstructionsCommon(fDownLevel: false);
	}

	internal string StrFormattedDueDateForEmail()
	{
		object obj = this[SPBuiltInFieldId.TaskDueDate];
		if (obj == null)
		{
			return null;
		}
		DateTime dateTime;
		if (obj is string)
		{
			string text = (string)obj;
			if (text.Length <= 0)
			{
				return null;
			}
			dateTime = DateTime.Parse(text, CultureInfo.InvariantCulture).ToUniversalTime();
		}
		else
		{
			dateTime = (DateTime)obj;
		}
		return SPWorkflowUtility.StrFormattedForEmail(SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, SPResource.GetString("WorkflowTaskEmailDueBy"), new object[1] { dateTime.ToString("d", CurrentCultureInfo) })));
	}

	internal string StrTaskInstructionsCommon(bool fDownLevel)
	{
		return string.Format(CultureInfo.InvariantCulture, SPResource.GetString("WorkflowTaskEmailInstructionsStructure1to3"), new object[3]
		{
			StrInstructionReview(),
			StrInstructionPerform(),
			StrInstructionEditTask(fDownLevel, fRequestAccess: true)
		});
	}

	internal string StrTaskInstructionsSite(bool fDownLevel)
	{
		return string.Format(CultureInfo.InvariantCulture, SPResource.GetString("WorkflowTaskEmailInstructionsStructure1to2"), new object[2]
		{
			StrInstructionPerform(),
			StrInstructionEditTask(fDownLevel, fRequestAccess: true)
		});
	}

	internal string StrTaskInstructionsSimple()
	{
		return string.Format(CultureInfo.InvariantCulture, SPResource.GetString("WorkflowTaskEmailInstructionsStructure1to4"), StrInstructionRequestAccess(), StrInstructionReviewTask(), StrInstructionPerform(), StrInstructionEditTask(fDownLevel: false, fRequestAccess: false));
	}

	private string StrInstructionReview()
	{
		return string.Format(CultureInfo.InvariantCulture, GetStringEncoded("WorkflowTaskEmailInstructionReview"), new object[1] { StrItemLink() });
	}

	private static string StrInstructionPerform()
	{
		return GetStringEncoded("WorkflowTaskEmailInstructionPerform");
	}

	private string StrInstructionEditTask(bool fDownLevel, bool fRequestAccess)
	{
		string text = SPWorkflowUtility.StrUrlDispFormTask(m_web, m_list, Convert.ToString(this[SPBuiltInFieldId.ID], CultureInfo.InvariantCulture));
		string text2 = string.Format(CultureInfo.InvariantCulture, SPResource.GetString("WorkflowTaskEmailInstructionEditTaskDownLevel"), new object[1] { text });
		if (fDownLevel)
		{
			return text2;
		}
		string text3 = SPResource.GetString("WorkflowTaskEmailInstructionEditTaskUpLevel");
		if (fRequestAccess)
		{
			text3 = text3 + " " + string.Format(CultureInfo.InvariantCulture, SPResource.GetString("WorkflowTaskEmailInstructionEditTaskUpLevelS2"), new object[1] { text });
		}
		return SPWorkflowUtility.StrConditional(text3, text2);
	}

	private string StrInstructionRequestAccess()
	{
		string text = m_web.Url + "/" + SPUtility.GetLayoutsFolder(m_web) + "/reqacc.aspx?type=web";
		return string.Format(CultureInfo.InvariantCulture, SPResource.GetString("WorkflowTaskEmailInstructionRequestAccess"), new object[1] { text });
	}

	private string StrInstructionReviewTask()
	{
		string text = SPWorkflowUtility.StrUrlDispFormTask(m_web, m_list, Convert.ToString(this[SPBuiltInFieldId.ID], CultureInfo.InvariantCulture));
		return string.Format(CultureInfo.InvariantCulture, SPResource.GetString("WorkflowTaskEmailInstructionReviewTask"), new object[1] { text });
	}

	private string StrInstructionWait()
	{
		return string.Format(CultureInfo.InvariantCulture, GetStringEncoded("WorkflowTaskEmailInstructionWait"), new object[1] { StrMailToOffsite() });
	}

	private string StrInstructionSend()
	{
		return string.Format(CultureInfo.InvariantCulture, GetStringEncoded("WorkflowTaskEmailInstructionSend"), new object[2]
		{
			StrMailToOffsite(),
			StrItemLink()
		});
	}

	private string StrInstructionAsk()
	{
		return string.Format(CultureInfo.InvariantCulture, GetStringEncoded("WorkflowTaskEmailInstructionAsk"), new object[1] { StrMailToOffsite() });
	}

	internal string StrItemLink()
	{
		string text = null;
		if (this[SPBuiltInFieldId.WorkflowListId] != null && this[SPBuiltInFieldId.WorkflowItemId] != null)
		{
			Guid uniqueID = new Guid((string)this[SPBuiltInFieldId.WorkflowListId]);
			SPList sPList = m_web.Lists[uniqueID];
			int id = Convert.ToInt32(this[SPBuiltInFieldId.WorkflowItemId], CultureInfo.InvariantCulture);
			SPListItem itemById = sPList.GetItemById(id);
			if (itemById.ServerRedirected)
			{
				SPUser sPUser = SPUserAssigned();
				if (sPList.DefaultItemOpen == DefaultItemOpen.Browser || (sPUser != null && !SPUtility.DoesUserHavePermissions(sPUser, SPBasePermissions.OpenItems, itemById)))
				{
					string strProgId = (string)itemById["ProgId"];
					text = SPUtility.MapToServerFileRedirect(strFileName: (!SPWinOEWSSService.UsePath) ? SPHttpUtility.UrlPathEncode(m_web.Site.MakeFullUrl(m_web.GetServerRelativeUrlFromUrl(itemById.Url)), allowHashParameter: false) : SPHttpUtility.UrlPathEncode(m_web.Site.MakeFullUrl(m_web.GetServerRelativeUrlFromUrl(itemById.Path, includeQueryString: true, canonicalizeUrl: false).DecodedUrl), allowHashParameter: false), web: m_web, strProgId: strProgId, uniqueId: itemById.UniqueId, bForHtmlRender: false, redirect: -1);
				}
			}
		}
		SplitLink(out var strUrl, out var strTitle, (string)this[SPBuiltInFieldId.WorkflowLink]);
		if (text != null)
		{
			strUrl = text;
		}
		if (SPWinOEWSSService.UsePath)
		{
			strUrl = SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.UrlPathEncode(strUrl, allowHashParameter: false));
		}
		return "<a href=\"" + strUrl + "\">" + SPHttpUtility.HtmlEncode(strTitle) + "</a>";
	}

	private static void SplitLink(out string strUrl, out string strTitle, string strLink)
	{
		strUrl = "";
		strTitle = "";
		if (string.IsNullOrEmpty(strLink))
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder(strLink.Length);
		int num = 0;
		int num2 = 0;
		int num3;
		while (true)
		{
			num3 = strLink.IndexOf(',', num);
			if (num3 < 0 || num3 >= strLink.Length - 1)
			{
				return;
			}
			if (strLink[num3 + 1] == ' ')
			{
				break;
			}
			stringBuilder.Append(strLink.Substring(num2, num3 + 1 - num2));
			num = num3 + 2;
			num2 = num;
		}
		stringBuilder.Append(strLink.Substring(num2, num3 - num2));
		strUrl = stringBuilder.ToString();
		if (strLink.LastIndexOf('?') < 0)
		{
			int num4 = strUrl.LastIndexOf('/');
			strTitle = strUrl.Substring(num4 + 1).Replace("%2C", ",");
		}
		else
		{
			strTitle = strLink.Substring(num3 + 2);
		}
	}

	private string StrMailToOffsite()
	{
		if (m_strMailToOffsite == null)
		{
			string text = (string)this[SPBuiltInFieldId.OffsiteParticipant];
			string text2 = text;
			try
			{
				SPUser byEmail = m_web.SiteUsers.GetByEmail(text);
				text2 = byEmail.Name;
			}
			catch (Exception ex)
			{
				if (!SPKillSwitch.IsActivated(SharePoint2010WorkflowLoggingKillswitch, "5/23/2017", "SharePoint2010WorkflowLoggingKillswitch"))
				{
					ULS.SendExceptionTag(23454085u, ULSCat.msoulscat_WSS_Workflow, ex);
				}
			}
			m_strMailToOffsite = "<a href=\"mailto:" + text + "\">" + text2 + "</a>";
		}
		return m_strMailToOffsite;
	}

	private SPUser SPUserAssigned()
	{
		if (!m_fGotUserAssigned)
		{
			m_userAssigned = SPUserFromSPUserString(this[SPBuiltInFieldId.AssignedTo]?.ToString());
			m_fGotUserAssigned = true;
		}
		return m_userAssigned;
	}

	private SPUser SPUserFromSPUserString(string str)
	{
		if (string.IsNullOrEmpty(str))
		{
			return null;
		}
		if (str.StartsWith("-1;#"))
		{
			SPUser sPUser = null;
			str = str.Substring(4);
			string[] array = str.Split(',');
			string[] array2 = array;
			foreach (string text in array2)
			{
				sPUser = m_web.SiteUsers.GetByLoginNoThrow(text);
				if (sPUser != null)
				{
					break;
				}
				try
				{
					sPUser = m_web.SiteUsers.GetByEmail(text);
				}
				catch (Exception ex)
				{
					if (!SPKillSwitch.IsActivated(SharePoint2010WorkflowLoggingKillswitch, "5/23/2017", "SharePoint2010WorkflowLoggingKillswitch"))
					{
						ULS.SendExceptionTag(23454086u, ULSCat.msoulscat_WSS_Workflow, ex);
					}
				}
				if (sPUser != null)
				{
					break;
				}
				SPPrincipalInfo sPPrincipalInfo = SPUtility.ResolvePrincipal(m_web, text, SPPrincipalType.User, SPPrincipalSource.Windows, null, inputIsEmailOnly: true);
				if (sPPrincipalInfo != null)
				{
					sPUser = m_web.SiteUsers.GetByLoginNoThrow(sPPrincipalInfo.LoginName);
					if (sPUser != null)
					{
						break;
					}
				}
			}
			return sPUser;
		}
		SPFieldUserValue sPFieldUserValue = new SPFieldUserValue(m_web, str);
		return sPFieldUserValue.User;
	}

	private static string GetStringEncoded(string strName)
	{
		return SPHttpUtility.HtmlEncode(SPResource.GetString(strName));
	}
}
