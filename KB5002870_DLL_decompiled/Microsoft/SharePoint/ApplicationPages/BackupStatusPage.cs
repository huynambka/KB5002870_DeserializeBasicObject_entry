using System;
using System.Globalization;
using System.IO;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class BackupStatusPage : BackupAdminPageBase
{
	internal class BackupOutputWriter : BackupAdminPageBase
	{
		private static SPWeb m_Web;

		public static bool Run(TextWriter textWriter, SPWeb web)
		{
			m_Web = web;
			SPBackupRestoreConfigurationSettings val = SPBackupRestoreConfigurationSettings.CreateSettings(SPFarm.Local);
			if (string.IsNullOrEmpty(val.CurrentBackupXml))
			{
				return false;
			}
			string currentBackupLocation = val.CurrentBackupLocation;
			XmlTextReader xmlTextReader = null;
			StringReader stringReader = null;
			try
			{
				_ = val.CurrentIsBackup;
				stringReader = new StringReader(val.CurrentBackupXml);
				xmlTextReader = new XmlTextReader(stringReader);
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				textWriter.Write("    <table cellpadding=\"0\" cellspacing=\"0\" border=\"0\" width=\"100%\" style=\"margin-top:8px\">");
				textWriter.Write("\r\n    <tr><td class=\"ms-sectionline\" height=\"1px\"><img src=\"{1}\" width=\"1\" height=\"1\" alt=\"\" /></td></tr>\r\n    <tr><td class=\"ms-linksectionheader\" style=\"padding:4px;\">{0}</td></tr>", val.CurrentIsBackup ? SPHttpUtility.HtmlEncode(SPResource.GetString("Backup", new object[0])) : SPHttpUtility.HtmlEncode(SPResource.GetString("Restore", new object[0])), AdminPageNames.BlankImage);
				WriteBlankLine(textWriter, 3);
				textWriter.WriteLine("    </table>");
				textWriter.WriteLine("    <tr>\r\n      <td style=\"border-left:solid 1px #CCCCCC; border-right:solid 1px #CCCCCC\">");
				RetrieveGlobalXml(xmlTextReader, textWriter, currentBackupLocation);
				textWriter.WriteLine("    </td>\r\n  </tr>\r\n  <tr>\r\n    <td class=\"ms-gb\" style=\"border-left:solid 1px #CCCCCC; border-right:solid 1px #CCCCCC; border-bottom:solid 1px #CCCCCC\">");
				RetrieveBackupObjects(xmlTextReader, textWriter);
				textWriter.WriteLine("    </td>\r\n  </tr>");
			}
			catch
			{
				return false;
			}
			finally
			{
				xmlTextReader?.Close();
				stringReader?.Close();
			}
			return true;
		}

		private static void RetrieveGlobalXml(XmlTextReader reader, TextWriter textWriter, string directoryName)
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0415: Unknown result type (might be due to invalid IL or missing references)
			//IL_0421: Unknown result type (might be due to invalid IL or missing references)
			//IL_0436: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
			reader.ReadToDescendant("SPGlobalInformation");
			string value = null;
			string value2 = null;
			string value3 = null;
			string text = null;
			string text2 = null;
			SPBackupMethodType backupMethod = (SPBackupMethodType)0;
			SPRestoreMethodType val = (SPRestoreMethodType)0;
			SPBackupRestorePhaseType currentPhase = (SPBackupRestorePhaseType)(-1);
			string text3 = null;
			DateTime dateTime = DateTime.MinValue;
			DateTime dateTime2 = DateTime.MinValue;
			int num = 0;
			int num2 = 0;
			int warningCount = 0;
			int errorCount = 0;
			string value4 = null;
			bool flag = false;
			while (reader.Read())
			{
				if (reader.IsStartElement("SPRequestedBy"))
				{
					value = reader.ReadString();
				}
				else if (reader.IsStartElement("SPTopComponent"))
				{
					value2 = reader.ReadString();
				}
				else if (reader.IsStartElement("SPCurrentItemName"))
				{
					text3 = reader.ReadString();
				}
				else if (reader.IsStartElement("SPCurrentItem"))
				{
					num = int.Parse(reader.ReadString());
				}
				else if (reader.IsStartElement("SPTotalItems"))
				{
					num2 = int.Parse(reader.ReadString());
				}
				else if (reader.IsStartElement("SPId"))
				{
					value3 = reader.ReadString();
				}
				else if (reader.IsStartElement("SPConfigurationOnly"))
				{
					flag = bool.Parse(reader.ReadString());
				}
				else if (reader.IsStartElement("SPBackupThreads"))
				{
					text = reader.ReadString();
				}
				else if (reader.IsStartElement("SPRestoreThreads"))
				{
					text2 = reader.ReadString();
				}
				else if (reader.IsStartElement("SPCurrentPhase"))
				{
					currentPhase = (SPBackupRestorePhaseType)Enum.Parse(typeof(SPBackupRestorePhaseType), reader.ReadString());
				}
				else if (reader.IsStartElement("SPBackupMethod"))
				{
					backupMethod = (SPBackupMethodType)Enum.Parse(typeof(SPBackupMethodType), reader.ReadString());
				}
				else if (reader.IsStartElement("SPRestoreMethod"))
				{
					val = (SPRestoreMethodType)Enum.Parse(typeof(SPRestoreMethodType), reader.ReadString());
				}
				else if (reader.IsStartElement("SPStartTime"))
				{
					dateTime = DateTime.Parse(reader.ReadString(), CultureInfo.InvariantCulture);
				}
				else if (reader.IsStartElement("SPFinishTime"))
				{
					dateTime2 = DateTime.Parse(reader.ReadString(), CultureInfo.InvariantCulture);
				}
				else if (reader.IsStartElement("SPWarningCount"))
				{
					warningCount = int.Parse(reader.ReadString());
				}
				else if (reader.IsStartElement("SPErrorCount"))
				{
					errorCount = int.Parse(reader.ReadString());
				}
				else if (reader.IsStartElement("SPFailure"))
				{
					value4 = reader.ReadString();
				}
				else if (reader.Name.Equals("SPGlobalInformation") && reader.NodeType == XmlNodeType.EndElement)
				{
					break;
				}
			}
			textWriter.WriteLine("  <!-- BEGIN: Table Global Information -->");
			textWriter.WriteLine("  <table border=\"0\" cellspacing=\"0\" cellpadding=\"2\" style=\"margin:10px 10px 10px 10px\" id=\"GlobalInformationId\">");
			WriteGlobalValue(textWriter, SPResource.GetString("BackupStatusRequestedBy", new object[0]), value);
			WriteGlobalValue(textWriter, SPResource.GetString("BackupStatusCurrentPhase", new object[0]), BackupAdminPageBase.LocalizeCurrentPhase(currentPhase, warningCount, errorCount));
			if (!string.IsNullOrEmpty(text3))
			{
				WriteGlobalValue(textWriter, SPResource.GetString("BackupStatusCurrentItem", new object[0]), num + "/" + num2 + " (" + text3 + ")");
			}
			if (dateTime != DateTime.MinValue)
			{
				WriteGlobalValue(textWriter, SPResource.GetString("BackupStatusStartTime", new object[0]), SPUtility.FormatDate(m_Web, dateTime, (SPDateFormat)0));
			}
			if (dateTime2 > dateTime)
			{
				WriteGlobalValue(textWriter, SPResource.GetString("BackupStatusFinishTime", new object[0]), SPUtility.FormatDate(m_Web, dateTime2, (SPDateFormat)0));
			}
			if (flag)
			{
				WriteGlobalValue(textWriter, SPResource.GetString("BackupConfigurationOnly", new object[0]), SPResource.GetString("Yes", new object[0]));
			}
			WriteGlobalValue(textWriter, SPResource.GetString("BackupStatusTopComponent", new object[0]), value2);
			WriteGlobalValue(textWriter, SPResource.GetString("BackupStatusBackupId", new object[0]), value3);
			WriteGlobalValue(textWriter, SPResource.GetString("BackupStatusDirectory", new object[0]), directoryName, ltr: true);
			WriteGlobalValue(textWriter, SPResource.GetString("BackupStatusBackupMethod", new object[0]), BackupAdminPageBase.LocalizeBackupMethod(backupMethod));
			if ((int)val != 0)
			{
				WriteGlobalValue(textWriter, SPResource.GetString("BackupStatusRestoreMethod", new object[0]), BackupAdminPageBase.LocalizeRestoreMethod(val));
			}
			if (!string.IsNullOrEmpty(text))
			{
				WriteGlobalValue(textWriter, SPResource.GetString("BackupStatusBackupThreads", new object[0]), text.ToString(CultureInfo.InvariantCulture));
			}
			if (!string.IsNullOrEmpty(text2))
			{
				WriteGlobalValue(textWriter, SPResource.GetString("BackupStatusRestoreThreads", new object[0]), text2.ToString(CultureInfo.InvariantCulture));
			}
			WriteGlobalValue(textWriter, SPResource.GetString("BackupStatusWarningCount", new object[0]), warningCount.ToString(CultureInfo.InvariantCulture));
			WriteGlobalValue(textWriter, SPResource.GetString("BackupStatusErrorCount", new object[0]), errorCount.ToString(CultureInfo.InvariantCulture));
			if (!string.IsNullOrEmpty(value4))
			{
				WriteGlobalValue(textWriter, SPResource.GetString("BackupStatusFailureMessage", new object[0]), value4, ltr: false, allowSimpleFormatting: true);
			}
			textWriter.WriteLine("  </table>");
			textWriter.WriteLine("  <!-- END: Table Global Information -->");
		}

		internal static void WriteGlobalValue(TextWriter writer, string name, string value, bool ltr, bool allowSimpleFormatting)
		{
			string text = null;
			text = ((!allowSimpleFormatting) ? SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(value) : SPHttpUtility.HtmlEncode(value));
			if (ltr)
			{
				text = "<span dir=\"ltr\">" + text + "</span>";
			}
			writer.WriteLine("    <tr>\r\n      <td class=\"ms-descriptiontext\" style=\"padding-left:4px; width:20%\" valign=\"top\">{0}</td>\r\n      <td class=\"ms-descriptiontext\">{1}</td>\r\n    </tr>", SPHttpUtility.HtmlEncode(name), text);
		}

		internal static void WriteGlobalValue(TextWriter writer, string name, string value, bool ltr)
		{
			WriteGlobalValue(writer, name, value, ltr, allowSimpleFormatting: false);
		}

		internal static void WriteGlobalValue(TextWriter writer, string name, string value)
		{
			WriteGlobalValue(writer, name, value, ltr: false);
		}

		internal static void WriteBlankLine(TextWriter writer, int colSpan)
		{
			writer.WriteLine("    <tr><td class=\"ms-sectionline\" colspan=\"{0}\"><img src=\"{1}\" height=\"1\"  width=\"1\" alt=\"\" /></td></tr>", colSpan, AdminPageNames.BlankImage);
		}

		private static void RetrieveBackupObjects(XmlTextReader reader, TextWriter textWriter)
		{
			textWriter.WriteLine("  <!-- BEGIN: Table Tree Data -->");
			textWriter.WriteLine("  <table border=\"0\" cellspacing=\"0\" cellpadding=\"0\" class=\"ms-propertysheet\" width=\"100%\" id=\"TreeDataId\">\r\n    <thead>\r\n      <tr>\r\n        <th class=\"ms-vh2\" style=\"padding-left: 4px;padding-top: 2px;padding-bottom: 3px;\">{0}</th>\r\n        <th class=\"ms-vh2\" style=\"padding-left: 4px;padding-top: 2px;padding-bottom: 3px;\">{1}</th>\r\n        <th class=\"ms-vh2\" style=\"padding-left: 4px;padding-top: 2px;padding-bottom: 3px;\">{2}</th>\r\n        <th class=\"ms-vh2\" style=\"padding-left: 4px;padding-top: 2px;padding-bottom: 3px;\">{3}</th>\r\n      </tr>\r\n    </thead>\r\n    <tbody>", SPHttpUtility.HtmlEncode(SPResource.GetString("BackupStatusName", new object[0])), SPHttpUtility.HtmlEncode(SPResource.GetString("BackupStatusProgress", new object[0])), SPHttpUtility.HtmlEncode(SPResource.GetString("BackupStatusLastUpdate", new object[0])), SPHttpUtility.HtmlEncode(SPResource.GetString("BackupStatusFailureMessage", new object[0])));
			while (reader.Read())
			{
				if (reader.IsStartElement("SPBackupObject"))
				{
					WriteBlankLine(textWriter, 4);
					ReadXml(reader, textWriter);
				}
			}
			textWriter.WriteLine("    </tbody>\r\n   </table>");
			textWriter.WriteLine("  <!-- END: Table Tree Data -->");
		}

		internal static void ReadXml(XmlTextReader reader, TextWriter textWriter)
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			string text = null;
			DateTime dateTime = DateTime.MinValue;
			string text2 = null;
			SPBackupRestorePhaseType currentPhase = (SPBackupRestorePhaseType)(-1);
			text = reader.GetAttribute("Name");
			while (reader.Read())
			{
				if (!reader.IsStartElement("SPId"))
				{
					if (reader.IsStartElement("SPCurrentProgress"))
					{
						reader.ReadString();
					}
					else if (reader.IsStartElement("SPCurrentPhase"))
					{
						currentPhase = (SPBackupRestorePhaseType)Enum.Parse(typeof(SPBackupRestorePhaseType), reader.ReadString());
					}
					else if (reader.IsStartElement("SPLastUpdate"))
					{
						dateTime = DateTime.Parse(reader.ReadString(), CultureInfo.InvariantCulture);
					}
					else if (reader.IsStartElement("SPFailure"))
					{
						text2 = reader.ReadString();
					}
					else if (reader.Name.Equals("SPBackupObject") && reader.NodeType == XmlNodeType.EndElement)
					{
						break;
					}
				}
			}
			textWriter.Write("    <tr>\r\n      <td style=\"padding:6px\" class=\"ms-descriptiontext\" valign=\"top\" nowrap=\"nowrap\">\r\n        <img src=\"{1}\" height=\"1\"  alt=\"\" width=\"{0}\" />", (reader.Depth - 2) * 25, AdminPageNames.BlankImage);
			textWriter.WriteLine("{0}", SPHttpUtility.HtmlEncode(text));
			textWriter.WriteLine("        </td>");
			WriteObjectValue(textWriter, SPHttpUtility.HtmlEncode(BackupAdminPageBase.LocalizeCurrentPhase(currentPhase, 0, 0)), wrap: true);
			WriteObjectValue(textWriter, SPHttpUtility.NoEncode(SPUtility.FormatDate(m_Web, dateTime, (SPDateFormat)0)), wrap: true);
			WriteObjectValue(textWriter, SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(text2), wrap: false);
			textWriter.WriteLine("     </tr>");
		}

		private static void WriteObjectValue(TextWriter writer, string encodedValue, bool wrap)
		{
			writer.WriteLine("      <td style=\"padding:6px\" class=\"ms-descriptiontext\" valign=\"top\" {1}>{0}</td>", encodedValue, wrap ? string.Empty : " nowrap=\"nowrap\"");
		}
	}

	protected ToolBarButton idViewHistory;

	protected ToolBarButton idDeleteBackupJob;

	protected string ServiceRunningJobUrl = "/_admin/ServiceRunningJobs.aspx";

	protected string ServiceJobDefinitionsUrl = "/_admin/ServiceJobDefinitions.aspx";

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (!Page.IsPostBack)
		{
			string value = SPRequestParameterUtility.GetValue<string>(base.Request, "dir");
			if (!string.IsNullOrEmpty(value))
			{
				idViewHistory.NavigateUrl = SPHttpUtility.NoEncode("/_admin/BackupHistory.aspx?dir=" + SPHttpUtility.UrlKeyValueEncode(value));
			}
			else
			{
				idViewHistory.NavigateUrl = SPHttpUtility.NoEncode("/_admin/BackupHistory.aspx");
			}
		}
	}

	protected void Refresh_Click(object sender, EventArgs e)
	{
	}

	protected void DeleteBackupJob_Click(object sender, EventArgs e)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Invalid comparison between Unknown and I4
		if (base.HasBackupJobDef && (int)base.BackupJobStatus == 3)
		{
			((SPPersistedObject)base.BackupRestoreJobDef).Delete();
		}
		SPUtility.Redirect("BackupStatus.aspx", (SPRedirectFlags)17, Context);
	}

	protected void Ok_Click(object sender, EventArgs e)
	{
		SPUtility.Redirect(PageToRedirectOnCancel, (SPRedirectFlags)17, Context);
	}

	protected void Abort_Click(object sender, EventArgs e)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		Guid? value = SPRequestParameterUtility.GetValue<Guid?>(base.Request, "guid");
		SPBackupRestoreConsoleObject currentlyRunning = SPBackupRestoreConsole.CurrentlyRunning;
		if (currentlyRunning != null)
		{
			Guid guid = (value.HasValue ? value.Value : currentlyRunning.Id);
			if (currentlyRunning.Id.Equals(guid) && !SPBackupRestoreConsole.Abort(guid))
			{
				throw new SPException(SPResource.GetString("CouldNotAbort", new object[0]));
			}
		}
	}

	protected bool DisplayTree(TextWriter textWriter, SPWeb web)
	{
		return BackupOutputWriter.Run(textWriter, web);
	}
}
