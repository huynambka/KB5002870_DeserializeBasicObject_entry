using System;
using System.Globalization;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x020024E2 RID: 9442
	internal class WorkflowTaskUpdateMailUtil : ThreadCultureScope
	{
		// Token: 0x060171E1 RID: 94689 RVA: 0x008D3658 File Offset: 0x008D1858
		public WorkflowTaskUpdateMailUtil(SPListItem task)
			: base(task.ParentList.ParentWeb)
		{
			this.m_item = task;
			this.m_list = task.ParentList;
			this.m_fc = this.m_list.Fields;
			this.m_web = this.m_list.ParentWeb;
		}

		// Token: 0x060171E2 RID: 94690 RVA: 0x008D36AC File Offset: 0x008D18AC
		private void SendTaskDeletionMail(SPUser user)
		{
			new MailMessage(true, false)
			{
				Web = this.m_web,
				From = this.m_web.Site.WebApplication.OutboundMailSenderAddress,
				To = user.Email,
				Subject = string.Format(CultureInfo.InvariantCulture, SPResource.GetString("WorkflowTaskEmailSubjectDeleted", new object[0]), new object[]
				{
					this.m_list.Title,
					(string)this[SPBuiltInFieldId.Title]
				}),
				Body = this.GenerateEmailBody()
			}.FSend();
		}

		// Token: 0x060171E3 RID: 94691 RVA: 0x008D3750 File Offset: 0x008D1950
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
				if (!SPKillSwitch.IsActivated(WorkflowTaskUpdateMailUtil.SharePoint2010WorkflowLoggingKillswitch, "5/23/2017", "SharePoint2010WorkflowLoggingKillswitch"))
				{
					ULS.SendExceptionTag(23454084U, ULSCat.msoulscat_WSS_Workflow, ex);
				}
			}
			if (obj == null)
			{
				return false;
			}
			string text = obj as string;
			SPContentTypeId spcontentTypeId;
			if (text != null)
			{
				spcontentTypeId = new SPContentTypeId(text);
			}
			else
			{
				spcontentTypeId = (SPContentTypeId)obj;
			}
			return spcontentTypeId.IsChildOf(SPBuiltInContentTypeId.WorkflowTask);
		}

		// Token: 0x17006E81 RID: 28289
		private object this[Guid fieldId]
		{
			get
			{
				if (this.m_fc.GetFieldById(fieldId, false) == null)
				{
					return null;
				}
				if (this.m_item != null)
				{
					return this.m_item[fieldId];
				}
				return null;
			}
		}

		// Token: 0x060171E5 RID: 94693 RVA: 0x008D381A File Offset: 0x008D1A1A
		private static bool FHasCustomEmailBody(SPListItem item)
		{
			return Convert.ToBoolean(item[SPBuiltInFieldId.HasCustomEmailBody], CultureInfo.InvariantCulture);
		}

		// Token: 0x060171E6 RID: 94694 RVA: 0x008D3834 File Offset: 0x008D1A34
		internal static string GenerateEmailBodyForNewTask(SPListItem item, SPUser author)
		{
			if (item == null)
			{
				throw new ArgumentNullException();
			}
			string text;
			using (WorkflowTaskUpdateMailUtil workflowTaskUpdateMailUtil = new WorkflowTaskUpdateMailUtil(item))
			{
				workflowTaskUpdateMailUtil.m_et = WorkflowTaskUpdateMailUtil.EventType.Adding;
				workflowTaskUpdateMailUtil.m_strActionName = "WorkflowTaskEmailTitleAssign";
				workflowTaskUpdateMailUtil.m_strActorName = author.Name;
				text = workflowTaskUpdateMailUtil.GenerateEmailBody();
			}
			return text;
		}

		// Token: 0x060171E7 RID: 94695 RVA: 0x008D3894 File Offset: 0x008D1A94
		internal static string GenerateEmailBodyForTaskUpdate(SPListItem item, bool isComplete, string assigneeBefore, string assigneeAfter, string actor)
		{
			if (item == null)
			{
				throw new ArgumentNullException();
			}
			if (!WorkflowTaskUpdateMailUtil.FIsWorkflowTask(item))
			{
				return null;
			}
			if (WorkflowTaskUpdateMailUtil.FHasCustomEmailBody(item))
			{
				return null;
			}
			if (!(bool)item[SPBuiltInFieldId.SendEmailNotification] || !item.ParentList.EnableAssignToEmail)
			{
				return null;
			}
			string text;
			using (WorkflowTaskUpdateMailUtil workflowTaskUpdateMailUtil = new WorkflowTaskUpdateMailUtil(item))
			{
				workflowTaskUpdateMailUtil.m_et = WorkflowTaskUpdateMailUtil.EventType.Updating;
				workflowTaskUpdateMailUtil.m_strActorName = ((actor != null) ? actor : item.Web.CurrentUser.Name);
				workflowTaskUpdateMailUtil.m_strActionName = "WorkflowTaskEmailTitleUpdate";
				if (isComplete)
				{
					SPUser spuser = workflowTaskUpdateMailUtil.SPUserFromSPUserString((string)item[SPBuiltInFieldId.Editor]);
					if (spuser != null)
					{
						workflowTaskUpdateMailUtil.m_strActorName = spuser.Name;
					}
					workflowTaskUpdateMailUtil.m_et = WorkflowTaskUpdateMailUtil.EventType.Completing;
					workflowTaskUpdateMailUtil.m_strActionName = "WorkflowTaskEmailTitleComplete";
				}
				text = workflowTaskUpdateMailUtil.GenerateEmailBody();
			}
			return text;
		}

		// Token: 0x060171E8 RID: 94696 RVA: 0x008D3978 File Offset: 0x008D1B78
		internal static string GenerateEmailBodyForTaskUpdate(SPListItem item, bool isComplete, string assigneeBefore, string assigneeAfter)
		{
			return WorkflowTaskUpdateMailUtil.GenerateEmailBodyForTaskUpdate(item, isComplete, assigneeBefore, assigneeAfter, null);
		}

		// Token: 0x060171E9 RID: 94697 RVA: 0x008D3984 File Offset: 0x008D1B84
		internal static string GenerateEmailBodyForTaskUpdate(SPListItem item, SPItemEventProperties properties)
		{
			object obj = properties.AfterProperties["Completed"];
			bool flag = obj != null && (string)obj == "1";
			string text = (string)properties.BeforeProperties["AssignedTo"];
			string text2 = (string)properties.AfterProperties["AssignedTo"];
			return WorkflowTaskUpdateMailUtil.GenerateEmailBodyForTaskUpdate(item, flag, text, text2, properties.UserDisplayName);
		}

		// Token: 0x060171EA RID: 94698 RVA: 0x008D39F4 File Offset: 0x008D1BF4
		internal static void SendEmailForTaskDelete(SPListItem item)
		{
			if (item == null)
			{
				throw new ArgumentNullException();
			}
			if (!WorkflowTaskUpdateMailUtil.FIsWorkflowTask(item))
			{
				return;
			}
			if (WorkflowTaskUpdateMailUtil.FHasCustomEmailBody(item))
			{
				return;
			}
			if (!(bool)item[SPBuiltInFieldId.SendEmailNotification] || !item.ParentList.EnableAssignToEmail)
			{
				return;
			}
			object obj = item[SPBuiltInFieldId.AssignedTo];
			string text = ((obj == null) ? null : obj.ToString());
			if (string.IsNullOrEmpty(text))
			{
				return;
			}
			using (WorkflowTaskUpdateMailUtil workflowTaskUpdateMailUtil = new WorkflowTaskUpdateMailUtil(item))
			{
				workflowTaskUpdateMailUtil.m_et = WorkflowTaskUpdateMailUtil.EventType.Deleting;
				workflowTaskUpdateMailUtil.m_strActionName = "WorkflowTaskEmailTitleDelete";
				workflowTaskUpdateMailUtil.m_strActorName = item.Web.CurrentUser.Name;
				SPUser spuser = workflowTaskUpdateMailUtil.SPUserAssigned();
				if (spuser != null)
				{
					if (!(workflowTaskUpdateMailUtil.m_strActorName == spuser.Name))
					{
						if (SPUtility.DoesUserHavePermissions(spuser, SPBasePermissions.ViewListItems, workflowTaskUpdateMailUtil.m_web))
						{
							workflowTaskUpdateMailUtil.SendTaskDeletionMail(spuser);
						}
					}
				}
			}
		}

		// Token: 0x060171EB RID: 94699 RVA: 0x008D3AE4 File Offset: 0x008D1CE4
		private string GenerateEmailBody()
		{
			bool flag = !string.IsNullOrEmpty((string)this[SPBuiltInFieldId.OffsiteParticipant]);
			string text;
			if (flag)
			{
				text = string.Format(CultureInfo.InvariantCulture, WorkflowTaskUpdateMailUtil.GetStringEncoded("WorkflowTaskEmailTitleAssignForOffsite"), new object[]
				{
					this.StrMailToOffsite(),
					this.StrToday
				});
			}
			else
			{
				text = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, SPResource.GetString(this.m_strActionName, new object[0]), new object[] { this.m_strActorName, this.StrToday }));
			}
			if (this.m_et == WorkflowTaskUpdateMailUtil.EventType.Updating)
			{
				string text2 = string.Concat(new string[]
				{
					this.m_web.Url,
					"/",
					SPUtility.GetLayoutsFolder(this.m_web),
					"/Versions.aspx?List=",
					SPHttpUtility.UrlKeyValueEncode(this.m_list.ID.ToString()),
					"&ID=",
					Convert.ToString(this[SPBuiltInFieldId.ID], CultureInfo.InvariantCulture)
				});
				string text3 = string.Format(CultureInfo.InvariantCulture, SPResource.GetString("WorkflowTaskEmailVersionLinkUpLevel", new object[0]), new object[] { text2 });
				text = text + "<br>" + SPWorkflowUtility.StrFormattedForEmail(text3);
			}
			else if (this.m_et != WorkflowTaskUpdateMailUtil.EventType.Deleting)
			{
				text = text + "<br>" + this.StrFormattedDueDateForEmail();
			}
			string text4 = this.StrRow2(flag);
			string text5 = this.StrRow3(flag);
			return SPWorkflowUtility.StrFormattedEmailBody(this.m_list.Direction, text, text4, text5, null);
		}

		// Token: 0x060171EC RID: 94700 RVA: 0x008D3C94 File Offset: 0x008D1E94
		private string StrRow2(bool fOffsite)
		{
			string text;
			if (fOffsite)
			{
				text = (string)this[SPBuiltInFieldId.OffsiteParticipantReason];
				if (this.m_web.Site.WebApplication.ExternalWorkflowParticipantsEnabled)
				{
					text = text + ' ' + string.Format(CultureInfo.InvariantCulture, WorkflowTaskUpdateMailUtil.GetStringEncoded("WorkflowTaskEmailOffsiteSent"), new object[] { this.StrMailToOffsite() });
				}
			}
			else if (this.m_et == WorkflowTaskUpdateMailUtil.EventType.Deleting)
			{
				text = string.Format(CultureInfo.InvariantCulture, WorkflowTaskUpdateMailUtil.GetStringEncoded("WorkflowTaskEmailDeletedRow2"), new object[] { this.StrItemLink() });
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

		// Token: 0x060171ED RID: 94701 RVA: 0x008D3D5C File Offset: 0x008D1F5C
		private string StrRow3(bool fOffsite)
		{
			string text3;
			if (this.m_et == WorkflowTaskUpdateMailUtil.EventType.Completing)
			{
				string text = string.Concat(new string[]
				{
					this.m_web.Url,
					"/",
					SPUtility.GetLayoutsFolder(this.m_web),
					"/WrkStat.aspx?WorkflowInstanceID=",
					SPHttpUtility.UrlKeyValueEncode(this[SPBuiltInFieldId.WorkflowInstanceID].ToString())
				});
				string text2 = string.Format(CultureInfo.InvariantCulture, SPResource.GetString("WorkflowTaskEmailStatusLinkUpLevel", new object[0]), new object[] { text });
				text3 = text2;
			}
			else if (this.m_et == WorkflowTaskUpdateMailUtil.EventType.Deleting)
			{
				SPUser spuser = this.SPUserFromSPUserString((string)this[SPBuiltInFieldId.Author]);
				string text4;
				if (string.IsNullOrEmpty(spuser.Email))
				{
					text4 = spuser.Name;
				}
				else
				{
					text4 = string.Concat(new string[] { "<a href=\"mailto:", spuser.Email, "\">", spuser.Name, "</a>" });
				}
				text3 = string.Format(CultureInfo.InvariantCulture, WorkflowTaskUpdateMailUtil.GetStringEncoded("WorkflowTaskEmailDeletedRow3"), new object[] { text4 });
			}
			else if (fOffsite)
			{
				if (this.m_web.Site.WebApplication.ExternalWorkflowParticipantsEnabled)
				{
					text3 = string.Format(CultureInfo.InvariantCulture, SPResource.GetString("WorkflowTaskEmailInstructionsStructure1to2", new object[0]), new object[]
					{
						this.StrInstructionWait(),
						this.StrInstructionEditTask(false, true)
					});
				}
				else
				{
					text3 = string.Format(CultureInfo.InvariantCulture, SPResource.GetString("WorkflowTaskEmailInstructionsStructure1to3", new object[0]), new object[]
					{
						this.StrInstructionSend(),
						this.StrInstructionAsk(),
						this.StrInstructionEditTask(false, true)
					});
				}
			}
			else if (this[SPBuiltInFieldId.WorkflowListId] == null)
			{
				text3 = this.StrTaskInstructionsSite(false);
			}
			else
			{
				text3 = this.StrTaskInstructionsCommon(false);
			}
			return text3;
		}

		// Token: 0x060171EE RID: 94702 RVA: 0x008D3F64 File Offset: 0x008D2164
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
			return SPWorkflowUtility.StrFormattedForEmail(SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, SPResource.GetString("WorkflowTaskEmailDueBy", new object[0]), new object[] { dateTime.ToString("d", this.CurrentCultureInfo) })));
		}

		// Token: 0x060171EF RID: 94703 RVA: 0x008D3FFC File Offset: 0x008D21FC
		internal string StrTaskInstructionsCommon(bool fDownLevel)
		{
			return string.Format(CultureInfo.InvariantCulture, SPResource.GetString("WorkflowTaskEmailInstructionsStructure1to3", new object[0]), new object[]
			{
				this.StrInstructionReview(),
				WorkflowTaskUpdateMailUtil.StrInstructionPerform(),
				this.StrInstructionEditTask(fDownLevel, true)
			});
		}

		// Token: 0x060171F0 RID: 94704 RVA: 0x008D4048 File Offset: 0x008D2248
		internal string StrTaskInstructionsSite(bool fDownLevel)
		{
			return string.Format(CultureInfo.InvariantCulture, SPResource.GetString("WorkflowTaskEmailInstructionsStructure1to2", new object[0]), new object[]
			{
				WorkflowTaskUpdateMailUtil.StrInstructionPerform(),
				this.StrInstructionEditTask(fDownLevel, true)
			});
		}

		// Token: 0x060171F1 RID: 94705 RVA: 0x008D408C File Offset: 0x008D228C
		internal string StrTaskInstructionsSimple()
		{
			return string.Format(CultureInfo.InvariantCulture, SPResource.GetString("WorkflowTaskEmailInstructionsStructure1to4", new object[0]), new object[]
			{
				this.StrInstructionRequestAccess(),
				this.StrInstructionReviewTask(),
				WorkflowTaskUpdateMailUtil.StrInstructionPerform(),
				this.StrInstructionEditTask(false, false)
			});
		}

		// Token: 0x060171F2 RID: 94706 RVA: 0x008D40E0 File Offset: 0x008D22E0
		private string StrInstructionReview()
		{
			return string.Format(CultureInfo.InvariantCulture, WorkflowTaskUpdateMailUtil.GetStringEncoded("WorkflowTaskEmailInstructionReview"), new object[] { this.StrItemLink() });
		}

		// Token: 0x060171F3 RID: 94707 RVA: 0x008D4112 File Offset: 0x008D2312
		private static string StrInstructionPerform()
		{
			return WorkflowTaskUpdateMailUtil.GetStringEncoded("WorkflowTaskEmailInstructionPerform");
		}

		// Token: 0x060171F4 RID: 94708 RVA: 0x008D4120 File Offset: 0x008D2320
		private string StrInstructionEditTask(bool fDownLevel, bool fRequestAccess)
		{
			string text = SPWorkflowUtility.StrUrlDispFormTask(this.m_web, this.m_list, Convert.ToString(this[SPBuiltInFieldId.ID], CultureInfo.InvariantCulture));
			string text2 = string.Format(CultureInfo.InvariantCulture, SPResource.GetString("WorkflowTaskEmailInstructionEditTaskDownLevel", new object[0]), new object[] { text });
			if (fDownLevel)
			{
				return text2;
			}
			string text3 = SPResource.GetString("WorkflowTaskEmailInstructionEditTaskUpLevel", new object[0]);
			if (fRequestAccess)
			{
				text3 = text3 + " " + string.Format(CultureInfo.InvariantCulture, SPResource.GetString("WorkflowTaskEmailInstructionEditTaskUpLevelS2", new object[0]), new object[] { text });
			}
			return SPWorkflowUtility.StrConditional(text3, text2);
		}

		// Token: 0x060171F5 RID: 94709 RVA: 0x008D41D0 File Offset: 0x008D23D0
		private string StrInstructionRequestAccess()
		{
			string text = this.m_web.Url + "/" + SPUtility.GetLayoutsFolder(this.m_web) + "/reqacc.aspx?type=web";
			return string.Format(CultureInfo.InvariantCulture, SPResource.GetString("WorkflowTaskEmailInstructionRequestAccess", new object[0]), new object[] { text });
		}

		// Token: 0x060171F6 RID: 94710 RVA: 0x008D422C File Offset: 0x008D242C
		private string StrInstructionReviewTask()
		{
			string text = SPWorkflowUtility.StrUrlDispFormTask(this.m_web, this.m_list, Convert.ToString(this[SPBuiltInFieldId.ID], CultureInfo.InvariantCulture));
			return string.Format(CultureInfo.InvariantCulture, SPResource.GetString("WorkflowTaskEmailInstructionReviewTask", new object[0]), new object[] { text });
		}

		// Token: 0x060171F7 RID: 94711 RVA: 0x008D4288 File Offset: 0x008D2488
		private string StrInstructionWait()
		{
			return string.Format(CultureInfo.InvariantCulture, WorkflowTaskUpdateMailUtil.GetStringEncoded("WorkflowTaskEmailInstructionWait"), new object[] { this.StrMailToOffsite() });
		}

		// Token: 0x060171F8 RID: 94712 RVA: 0x008D42BC File Offset: 0x008D24BC
		private string StrInstructionSend()
		{
			return string.Format(CultureInfo.InvariantCulture, WorkflowTaskUpdateMailUtil.GetStringEncoded("WorkflowTaskEmailInstructionSend"), new object[]
			{
				this.StrMailToOffsite(),
				this.StrItemLink()
			});
		}

		// Token: 0x060171F9 RID: 94713 RVA: 0x008D42F8 File Offset: 0x008D24F8
		private string StrInstructionAsk()
		{
			return string.Format(CultureInfo.InvariantCulture, WorkflowTaskUpdateMailUtil.GetStringEncoded("WorkflowTaskEmailInstructionAsk"), new object[] { this.StrMailToOffsite() });
		}

		// Token: 0x060171FA RID: 94714 RVA: 0x008D432C File Offset: 0x008D252C
		internal string StrItemLink()
		{
			string text = null;
			if (this[SPBuiltInFieldId.WorkflowListId] != null && this[SPBuiltInFieldId.WorkflowItemId] != null)
			{
				Guid guid = new Guid((string)this[SPBuiltInFieldId.WorkflowListId]);
				SPList splist = this.m_web.Lists[guid];
				int num = Convert.ToInt32(this[SPBuiltInFieldId.WorkflowItemId], CultureInfo.InvariantCulture);
				SPListItem itemById = splist.GetItemById(num);
				if (itemById.ServerRedirected)
				{
					SPUser spuser = this.SPUserAssigned();
					if (splist.DefaultItemOpen == DefaultItemOpen.Browser || (spuser != null && !SPUtility.DoesUserHavePermissions(spuser, SPBasePermissions.OpenItems, itemById)))
					{
						string text2 = (string)itemById["ProgId"];
						string text3;
						if (SPWinOEWSSService.UsePath)
						{
							text3 = SPHttpUtility.UrlPathEncode(this.m_web.Site.MakeFullUrl(this.m_web.GetServerRelativeUrlFromUrl(itemById.Path, true, false).DecodedUrl), false);
						}
						else
						{
							text3 = SPHttpUtility.UrlPathEncode(this.m_web.Site.MakeFullUrl(this.m_web.GetServerRelativeUrlFromUrl(itemById.Url)), false);
						}
						text = SPUtility.MapToServerFileRedirect(this.m_web, text3, text2, new Guid?(itemById.UniqueId), false, -1);
					}
				}
			}
			string text4;
			string text5;
			WorkflowTaskUpdateMailUtil.SplitLink(out text4, out text5, (string)this[SPBuiltInFieldId.WorkflowLink]);
			if (text != null)
			{
				text4 = text;
			}
			if (SPWinOEWSSService.UsePath)
			{
				text4 = SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.UrlPathEncode(text4, false));
			}
			return string.Concat(new string[]
			{
				"<a href=\"",
				text4,
				"\">",
				SPHttpUtility.HtmlEncode(text5),
				"</a>"
			});
		}

		// Token: 0x060171FB RID: 94715 RVA: 0x008D44E0 File Offset: 0x008D26E0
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
			for (;;)
			{
				num3 = strLink.IndexOf(',', num);
				if (num3 < 0 || num3 >= strLink.Length - 1)
				{
					break;
				}
				if (strLink[num3 + 1] == ' ')
				{
					goto IL_0069;
				}
				stringBuilder.Append(strLink.Substring(num2, num3 + 1 - num2));
				num = num3 + 2;
				num2 = num;
			}
			return;
			IL_0069:
			stringBuilder.Append(strLink.Substring(num2, num3 - num2));
			strUrl = stringBuilder.ToString();
			if (strLink.LastIndexOf('?') < 0)
			{
				int num4 = strUrl.LastIndexOf('/');
				strTitle = strUrl.Substring(num4 + 1).Replace("%2C", ",");
				return;
			}
			strTitle = strLink.Substring(num3 + 2);
		}

		// Token: 0x060171FC RID: 94716 RVA: 0x008D45B0 File Offset: 0x008D27B0
		private string StrMailToOffsite()
		{
			if (this.m_strMailToOffsite == null)
			{
				string text = (string)this[SPBuiltInFieldId.OffsiteParticipant];
				string text2 = text;
				try
				{
					SPUser byEmail = this.m_web.SiteUsers.GetByEmail(text);
					text2 = byEmail.Name;
				}
				catch (Exception ex)
				{
					if (!SPKillSwitch.IsActivated(WorkflowTaskUpdateMailUtil.SharePoint2010WorkflowLoggingKillswitch, "5/23/2017", "SharePoint2010WorkflowLoggingKillswitch"))
					{
						ULS.SendExceptionTag(23454085U, ULSCat.msoulscat_WSS_Workflow, ex);
					}
				}
				this.m_strMailToOffsite = string.Concat(new string[] { "<a href=\"mailto:", text, "\">", text2, "</a>" });
			}
			return this.m_strMailToOffsite;
		}

		// Token: 0x060171FD RID: 94717 RVA: 0x008D4670 File Offset: 0x008D2870
		private SPUser SPUserAssigned()
		{
			if (!this.m_fGotUserAssigned)
			{
				object obj = this[SPBuiltInFieldId.AssignedTo];
				this.m_userAssigned = this.SPUserFromSPUserString((obj == null) ? null : obj.ToString());
				this.m_fGotUserAssigned = true;
			}
			return this.m_userAssigned;
		}

		// Token: 0x060171FE RID: 94718 RVA: 0x008D46B8 File Offset: 0x008D28B8
		private SPUser SPUserFromSPUserString(string str)
		{
			if (string.IsNullOrEmpty(str))
			{
				return null;
			}
			if (str.StartsWith("-1;#"))
			{
				SPUser spuser = null;
				str = str.Substring(4);
				string[] array = str.Split(new char[] { ',' });
				foreach (string text in array)
				{
					spuser = this.m_web.SiteUsers.GetByLoginNoThrow(text);
					if (spuser != null)
					{
						break;
					}
					try
					{
						spuser = this.m_web.SiteUsers.GetByEmail(text);
					}
					catch (Exception ex)
					{
						if (!SPKillSwitch.IsActivated(WorkflowTaskUpdateMailUtil.SharePoint2010WorkflowLoggingKillswitch, "5/23/2017", "SharePoint2010WorkflowLoggingKillswitch"))
						{
							ULS.SendExceptionTag(23454086U, ULSCat.msoulscat_WSS_Workflow, ex);
						}
					}
					if (spuser != null)
					{
						break;
					}
					SPPrincipalInfo spprincipalInfo = SPUtility.ResolvePrincipal(this.m_web, text, SPPrincipalType.User, SPPrincipalSource.Windows, null, true);
					if (spprincipalInfo != null)
					{
						spuser = this.m_web.SiteUsers.GetByLoginNoThrow(spprincipalInfo.LoginName);
						if (spuser != null)
						{
							break;
						}
					}
				}
				return spuser;
			}
			SPFieldUserValue spfieldUserValue = new SPFieldUserValue(this.m_web, str);
			return spfieldUserValue.User;
		}

		// Token: 0x17006E82 RID: 28290
		// (get) Token: 0x060171FF RID: 94719 RVA: 0x008D47D4 File Offset: 0x008D29D4
		internal string StrToday
		{
			get
			{
				return this.m_web.RegionalSettings.TimeZone.UTCToLocalTime(DateTime.UtcNow).ToString("d", this.CurrentCultureInfo);
			}
		}

		// Token: 0x17006E83 RID: 28291
		// (get) Token: 0x06017200 RID: 94720 RVA: 0x008D480E File Offset: 0x008D2A0E
		private CultureInfo CurrentCultureInfo
		{
			get
			{
				if (this.m_ci == null)
				{
					this.m_ci = this.m_web.Locale;
				}
				return this.m_ci;
			}
		}

		// Token: 0x06017201 RID: 94721 RVA: 0x008D482F File Offset: 0x008D2A2F
		private static string GetStringEncoded(string strName)
		{
			return SPHttpUtility.HtmlEncode(SPResource.GetString(strName, new object[0]));
		}

		// Token: 0x0400EFA4 RID: 61348
		private static readonly Guid SharePoint2010WorkflowLoggingKillswitch = new Guid("606E7305-FCBE-4515-8F56-E151398E6D7C");

		// Token: 0x0400EFA5 RID: 61349
		private WorkflowTaskUpdateMailUtil.EventType m_et;

		// Token: 0x0400EFA6 RID: 61350
		private SPWeb m_web;

		// Token: 0x0400EFA7 RID: 61351
		private CultureInfo m_ci;

		// Token: 0x0400EFA8 RID: 61352
		private SPList m_list;

		// Token: 0x0400EFA9 RID: 61353
		private SPFieldCollection m_fc;

		// Token: 0x0400EFAA RID: 61354
		private SPListItem m_item;

		// Token: 0x0400EFAB RID: 61355
		private string m_strActionName;

		// Token: 0x0400EFAC RID: 61356
		private string m_strActorName;

		// Token: 0x0400EFAD RID: 61357
		private string m_strMailToOffsite;

		// Token: 0x0400EFAE RID: 61358
		private bool m_fGotUserAssigned;

		// Token: 0x0400EFAF RID: 61359
		private SPUser m_userAssigned;

		// Token: 0x020024E3 RID: 9443
		private enum EventType
		{
			// Token: 0x0400EFB1 RID: 61361
			Adding,
			// Token: 0x0400EFB2 RID: 61362
			Updating,
			// Token: 0x0400EFB3 RID: 61363
			Completing,
			// Token: 0x0400EFB4 RID: 61364
			Deleting
		}
	}
}
