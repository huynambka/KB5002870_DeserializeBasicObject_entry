using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Security;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.UserProfiles.ADImport;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.UserProfiles.AdminUI;
using Microsoft.SharePoint.Portal.WebControls.UserProfileHelper;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class UserProfileServiceImportStatisticsWebPart : UserProfileServiceStatisticsWebPartBase
{
	internal const string ID_ACTION = "__SYNCACTION__";

	internal const string ACTION_STOP = "STOP";

	internal const string ACTION_PAUSEADIMPORT = "PAUSE";

	internal const string ACTION_RESUMEADIMPORT = "RESUME";

	private SPObjectStatus m_FIMStatus;

	private SynchronizationStatus syncStatus;

	private bool isSyncRunning;

	private LocStringId statusStringId;

	private LocStringId runningActionStringVal;

	private string m_strIncrSche;

	private bool isADImportEnabled;

	private bool noILMUsed;

	protected override void OnInit(object sender, EventArgs e)
	{
		SPPageContentManager.RegisterHiddenField(((Control)(object)this).Page, "__SYNCACTION__", "");
		string text = "_stopprofilesynchronizationjs";
		if (!SPPageContentManager.IsClientScriptBlockRegistered(((Control)(object)this).Page, text))
		{
			SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((object)this).GetType(), text, _StopProfileSynchronizationJS());
		}
	}

	protected static void StopSynchronization()
	{
		try
		{
			using (DS.getRevertedSecurityContextIfUnderWebContext())
			{
				if ((SPPersistedObject)(object)ProfileAdminPage.CurrentApplication != (SPPersistedObject)null)
				{
					new UserProfileConfigManager(ProfileAdminPage.CurrentApplicationProxy, ProfileAdminPage.CurrentPartitionId)?.StopSynchronization();
				}
			}
		}
		catch (Exception)
		{
			throw;
		}
	}

	protected static void PauseADImport()
	{
		try
		{
			using (DS.getRevertedSecurityContextIfUnderWebContext())
			{
				if ((SPPersistedObject)(object)ProfileAdminPage.CurrentApplication != (SPPersistedObject)null)
				{
					UserProfileApplication currentApplication = ProfileAdminPage.CurrentApplication;
					UserProfileADImportJob job = currentApplication.GetJob<UserProfileADImportJob>();
					if ((SPPersistedObject)(object)job != (SPPersistedObject)null)
					{
						((SPJobDefinition)job).IsDisabled = true;
						((SPPersistedObject)job).Update();
					}
				}
			}
		}
		catch (Exception)
		{
			throw;
		}
	}

	protected static void ResumeADImport()
	{
		try
		{
			using (DS.getRevertedSecurityContextIfUnderWebContext())
			{
				if ((SPPersistedObject)(object)ProfileAdminPage.CurrentApplication != (SPPersistedObject)null)
				{
					UserProfileApplication currentApplication = ProfileAdminPage.CurrentApplication;
					UserProfileADImportJob job = currentApplication.GetJob<UserProfileADImportJob>();
					if ((SPPersistedObject)(object)job != (SPPersistedObject)null)
					{
						((SPJobDefinition)job).IsDisabled = false;
						((SPPersistedObject)job).Update();
					}
				}
			}
		}
		catch (Exception)
		{
			throw;
		}
	}

	private static string _StopProfileSynchronizationJS()
	{
		using (Microsoft.Office.Server.Security.SecurityContext.RevertToSelf())
		{
			StringBuilder stringBuilder = new StringBuilder(1024);
			UserProfileApplication currentApplication = ProfileAdminPage.CurrentApplication;
			ArrayList arrayList = new ArrayList();
			string text = currentApplication.DumpSynchronizationStatusToFile();
			if (!string.IsNullOrEmpty(text))
			{
				FileInfo fileInfo = new FileInfo(text);
				if (fileInfo.Exists)
				{
					StreamReader streamReader = null;
					try
					{
						streamReader = fileInfo.OpenText();
						string text2 = "";
						while ((text2 = streamReader.ReadLine()) != null)
						{
							arrayList.Add(text2);
						}
					}
					catch (Exception)
					{
					}
					finally
					{
						streamReader?.Close();
					}
				}
			}
			stringBuilder.AppendLine("\r\n                            function StopProfileSynchronization()\r\n                            {\r\n                                if (confirm('" + SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString((LocStringId)7984)) + "'))\r\n                                {\r\n                                     document.forms[0].elements[\"" + SPHttpUtility.NoEncode("__SYNCACTION__") + "\"].value = \"" + SPHttpUtility.NoEncode("STOP") + "\"; \r\n                                     document.forms[0].submit();\r\n                                }\r\n                            }\r\n                         ");
			stringBuilder.AppendLine("\r\n                            function PauseProfileADImport()\r\n                            {\r\n                                if (confirm('" + SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString((LocStringId)8320)) + "'))\r\n                                {\r\n                                     document.forms[0].elements[\"" + SPHttpUtility.NoEncode("__SYNCACTION__") + "\"].value = \"" + SPHttpUtility.NoEncode("PAUSE") + "\"; \r\n                                     document.forms[0].submit();\r\n                                }\r\n                            }\r\n                         ");
			stringBuilder.AppendLine("\r\n                            function ResumeProfileADImport()\r\n                            {\r\n                                if (confirm('" + SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString((LocStringId)8321)) + "'))\r\n                                {\r\n                                     document.forms[0].elements[\"" + SPHttpUtility.NoEncode("__SYNCACTION__") + "\"].value = \"" + SPHttpUtility.NoEncode("RESUME") + "\"; \r\n                                     document.forms[0].submit();\r\n                                }\r\n                            }\r\n                         ");
			stringBuilder.AppendLine("\r\n                            function ShowSynchronizationStatus()\r\n                            {\r\n                        ");
			if (arrayList != null && arrayList.Count > 0)
			{
				stringBuilder.AppendLine("\r\n                            wnd = window.open('', '', 'status=no, menubar=no, resizable=no, scrollbars=yes, toolbar=no, location=no, directories=no');\r\n                    ");
				foreach (string item in arrayList)
				{
					stringBuilder.AppendLine("\r\n                        wnd.document.writeln(\"" + item + "\" );\r\n                        wnd.document.writeln('<br>');\r\n                    ");
				}
			}
			stringBuilder.AppendLine("\r\n                        }\r\n                ");
			return stringBuilder.ToString();
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void RenderWebPart(HtmlTextWriter writer)
	{
		if (!m_HideWebpart)
		{
			StopProcessingRequestIfNotNeeded();
			writer.WriteLine("<table width=\"100%\" cellspacing='0' cellpadding='0' border='0'>");
			string sectionTitle = StringResourceManager.GetString((LocStringId)7822);
			UserProfileServiceStatisticsWebPartBase.RenderSectionHeader(sectionTitle, writer);
			RenderSectionContents(writer);
			writer.WriteLine("</table>");
		}
	}

	internal override void _LoadStatusAndSettings()
	{
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		if (!ProfileAdminPage.CurrentApplicationProxy.CheckAdministrationAccess(UserProfileApplicationAdminRights.ManageProfiles))
		{
			m_HideWebpart = true;
			return;
		}
		if (ProfileAdminPage.CurrentApplicationProxy.IsUpscaleILMUsed)
		{
			m_Upscale = true;
			return;
		}
		if (((Control)(object)this).Page.IsPostBack)
		{
			string value = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "__SYNCACTION__", (SPRequestParameterSource)1);
			if (value != null)
			{
				switch (value.Trim())
				{
				case "STOP":
					StopSynchronization();
					break;
				case "PAUSE":
					PauseADImport();
					break;
				case "RESUME":
					ResumeADImport();
					break;
				}
			}
		}
		UserProfileApplication currentApplication = ProfileAdminPage.CurrentApplication;
		using (DS.getRevertedSecurityContextIfUnderWebContext())
		{
			SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
			bool allowUnsafeUpdates = contextWeb.AllowUnsafeUpdates;
			try
			{
				contextWeb.AllowUnsafeUpdates = true;
				if (!ProfileAdminPage.CurrentApplication.NoILMUsed)
				{
					noILMUsed = false;
					isADImportEnabled = false;
					ProfileSynchronizationServiceInstance iLMService = currentApplication.GetILMService();
					if ((SPPersistedObject)(object)iLMService == (SPPersistedObject)null)
					{
						m_FIMStatus = (SPObjectStatus)2;
					}
					else
					{
						m_FIMStatus = ((SPPersistedObject)iLMService).Status;
					}
					UserProfileImportJob job = currentApplication.GetJob<UserProfileImportJob>();
					m_strIncrSche = AdminUIGlobal.GetScheduleString(job);
					isSyncRunning = job.IsSynchronizationRunning;
					if (isSyncRunning)
					{
						if (currentApplication.SynchronizationRunStopping)
						{
							statusStringId = (LocStringId)3047;
						}
						else
						{
							statusStringId = (LocStringId)3470;
						}
					}
					else
					{
						statusStringId = (LocStringId)3468;
					}
					syncStatus = job.SynchronizationStatus;
					return;
				}
				m_FIMStatus = (SPObjectStatus)2;
				syncStatus = null;
				isSyncRunning = false;
				noILMUsed = true;
				isADImportEnabled = false;
				UserProfileADImportJob job2 = currentApplication.GetJob<UserProfileADImportJob>();
				if (!((SPPersistedObject)(object)job2 != (SPPersistedObject)null))
				{
					return;
				}
				isADImportEnabled = true;
				m_strIncrSche = AdminUIGlobal.GetScheduleString(job2);
				if (!((SPJobDefinition)job2).IsDisabled)
				{
					isSyncRunning = UserProfileImportJob.IsTimerJobRunning(job2);
					if (isSyncRunning)
					{
						if (currentApplication.SynchronizationRunStopping)
						{
							statusStringId = (LocStringId)3047;
							return;
						}
						statusStringId = (LocStringId)3470;
						runningActionStringVal = (LocStringId)8320;
					}
					else
					{
						statusStringId = (LocStringId)3468;
					}
				}
				else
				{
					runningActionStringVal = (LocStringId)8321;
				}
			}
			finally
			{
				contextWeb.AllowUnsafeUpdates = allowUnsafeUpdates;
			}
		}
	}

	private void RenderSectionContents(HtmlTextWriter writer)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Invalid comparison between Unknown and I4
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Invalid comparison between Unknown and I4
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Invalid comparison between Unknown and I4
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Invalid comparison between Unknown and I4
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Invalid comparison between Unknown and I4
		if (m_Upscale)
		{
			string text = StringResourceManager.GetString((LocStringId)7823);
			writer.Write("<tr class=\"ms-profilebody\"><td height=\"16px\" colspan=2>");
			SPHttpUtility.HtmlEncode(text, (TextWriter)writer);
			writer.WriteLine("</td></tr>");
			return;
		}
		if ((int)m_FIMStatus != 0)
		{
			string text2 = "";
			if ((int)m_FIMStatus != 2)
			{
				text2 = (((int)m_FIMStatus != 4) ? StringResourceManager.GetString((LocStringId)7828) : StringResourceManager.GetString((LocStringId)7827));
			}
			else if (!noILMUsed)
			{
				text2 = StringResourceManager.GetString((LocStringId)7826);
			}
			else if (isADImportEnabled)
			{
				writer.Write("<tr class=\"ms-profilebody\"><td height=\"16px\">");
				SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7833), (TextWriter)writer);
				writer.WriteLine("</td><td>");
				SPHttpUtility.HtmlEncode(m_strIncrSche, (TextWriter)writer);
				writer.WriteLine("</td></tr>");
				writer.Write("<tr class=\"ms-profilebody\"><td height=\"16px\">");
				SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7824), (TextWriter)writer);
				writer.WriteLine("</td><td>");
				SPHttpUtility.HtmlEncode(StringResourceManager.GetString(statusStringId), (TextWriter)writer);
				if ((int)runningActionStringVal == 8320)
				{
					writer.WriteLine("</td><td>");
					writer.Write("<a style=\"padding-left:5px;\" href=\"javascript:PauseProfileADImport()\" >");
					SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)8320), (TextWriter)writer);
					writer.Write("</a>");
				}
				else if ((int)runningActionStringVal == 8321)
				{
					writer.WriteLine("</td><td>");
					writer.Write("<a style=\"padding-left:5px;\" href=\"javascript:ResumeProfileADImport()\" >");
					SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)8321), (TextWriter)writer);
					writer.Write("</a>");
				}
				writer.WriteLine("</td></tr>");
			}
			else
			{
				text2 = StringResourceManager.GetString((LocStringId)7829);
			}
			writer.Write("<tr class=\"ms-profilebody\"><td height=\"16px\" colspan=2>");
			SPHttpUtility.HtmlEncode(text2, (TextWriter)writer);
			writer.WriteLine("</td></tr>");
			return;
		}
		writer.Write("<tr class=\"ms-profilebody\"><td height=\"16px\">");
		SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7833), (TextWriter)writer);
		writer.WriteLine("</td><td>");
		SPHttpUtility.HtmlEncode(m_strIncrSche, (TextWriter)writer);
		writer.WriteLine("</td></tr>");
		writer.Write("<tr class=\"ms-profilebody\"><td height=\"16px\">");
		SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7824), (TextWriter)writer);
		writer.WriteLine("</td><td>");
		writer.Write("<a style=\"padding-left:5px;\" href=\"javascript:ShowSynchronizationStatus()\" >");
		SPHttpUtility.HtmlEncode(StringResourceManager.GetString(statusStringId), (TextWriter)writer);
		writer.Write("</a>");
		if ((int)statusStringId == 3470)
		{
			writer.WriteLine("</td><td>");
			writer.Write("<a style=\"padding-left:5px;\" href=\"javascript:StopProfileSynchronization()\" >");
			SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)5182), (TextWriter)writer);
			writer.Write("</a>");
		}
		writer.WriteLine("</td></tr>");
		if (syncStatus == null)
		{
			return;
		}
		string text3 = StringResourceManager.GetString((LocStringId)7834);
		string text4 = StringResourceManager.GetString((LocStringId)6070);
		foreach (SynchronizationRunStatus item in (IEnumerable<SynchronizationRunStatus>)syncStatus)
		{
			if (item.State == SynchronizationState.Running)
			{
				writer.Write("<tr class=\"ms-profilebody\"><td height=\"8px\">");
				writer.WriteLine("</td></tr>");
				if (!string.IsNullOrEmpty(item.ConnectionName) && string.Compare(item.ConnectionName, "MOSS", StringComparison.OrdinalIgnoreCase) != 0)
				{
					writer.Write("<tr class=\"ms-profilebody\"><td height=\"16px\">");
					SPHttpUtility.HtmlEncode(text4, (TextWriter)writer);
					writer.WriteLine("</td><td>");
					SPHttpUtility.HtmlEncode(item.ConnectionName, (TextWriter)writer);
					writer.WriteLine("</td></tr>");
				}
				int num = checked(item.Adds + item.NoChanges + item.Updates + item.Deletes);
				string text5 = UserProfileConfigManager.GetSynchronizationStageString(item.Stage);
				if (num >= 0)
				{
					text5 = text5 + " (" + num + ")";
				}
				writer.Write("<tr class=\"ms-profilebody\"><td height=\"16px\">");
				SPHttpUtility.HtmlEncode(text3, (TextWriter)writer);
				writer.WriteLine("</td><td>");
				SPHttpUtility.HtmlEncode(text5, (TextWriter)writer);
				writer.WriteLine("</td></tr>");
			}
		}
	}
}
