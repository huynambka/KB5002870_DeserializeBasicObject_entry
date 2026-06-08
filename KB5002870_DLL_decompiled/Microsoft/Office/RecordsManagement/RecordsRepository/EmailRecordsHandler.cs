using System;
using System.Collections;
using System.Globalization;
using Microsoft.Office.DocumentManagement;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.Office.RecordsManagement.Holds;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.RecordsManagement.RecordsRepository;

internal class EmailRecordsHandler
{
	private const string MKEY_EmailUseSecurity = "vti_emailusesecurity";

	private const string MKEY_EmailSaveAttachments = "vti_emailsaveattachments";

	private const string STANDARD_EMAIL_ADDRESS = "recordscenter";

	private const string MKEY_EmailSaveOriginal = "vti_emailsaveoriginal";

	private const string s_strRecordSeriesProperty = "label";

	private const string s_strMailboxProperty = "mailbox";

	private const string s_strSubjectProperty = "subject";

	private const string s_strSenderProperty = "sender";

	private const string s_strAmpersand = "&nbsp;";

	internal const string s_strWebPropSubmittedRecordsListID = "EmailSubmittedRecordsListID";

	internal static void EnsureSetupSubmittedRecordsList(SPWeb web)
	{
		ULS.SendTraceTag(880440693u, ULSCat.msoulscat_DLC_OfficialFile, ULSTraceLevel.Medium, "Beginning setup of submitted records list.");
		SPList val = Utility.UniqueListManager.EnsureSetupList("EmailSubmittedRecordsListID", web, "$Resources:dlccore, EmailRouting_EmailListTitle;", "$Resources:dlccore, EmailRouting_EmailListDesc;", EcmCommonUrls.Id.EmailRouting, (SPListTemplateType)104, fOnQuickLaunch: false, fHidden: true);
		val.EmailAlias = "recordscenter";
		SPFolder rootFolder = val.RootFolder;
		rootFolder.Properties["vti_emailusesecurity"] = 1;
		rootFolder.Properties["vti_emailsaveattachments"] = 1;
		rootFolder.Properties["vti_emailsaveoriginal"] = 0;
		rootFolder.Update();
		int num = 100;
		bool flag = false;
		int num2 = 1;
		do
		{
			try
			{
				val.Update();
				flag = true;
			}
			catch (Exception)
			{
				if (num2 >= num - 1)
				{
					throw;
				}
				flag = false;
				val.EmailAlias = "recordscenter" + UniqueExtension.GetUniqueExtension();
				num2++;
			}
		}
		while (!flag && num2 < num);
		Hold.AllowListDeletion(val, fAllow: false);
	}

	internal static void ProcessItem(SPListItem item)
	{
		//IL_025f: Expected O, but got Unknown
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		if (item == null)
		{
			throw new ArgumentException();
		}
		SPWeb parentWeb = item.ParentList.ParentWeb;
		try
		{
			string strRecordSeries = null;
			string strMailbox = null;
			string text = string.Empty;
			RecordsRepositoryProperty[] array = null;
			SPAttachmentCollection attachments = item.Attachments;
			if (attachments.Count == 0)
			{
				string @string = SPResourcePath.GetDecodedUrlOrDefault(parentWeb.Path) + "/" + SPResourcePath.GetDecodedUrlOrDefault(item.ParentList.RootFolder.Path) + "/Forms/DispForm.aspx?ID=" + ((SPItem)item).ID.ToString(CultureInfo.InvariantCulture);
				ULSEvent.eventDlcRtgInvalidMailNoAttachments_ss.Send(SPResourcePath.GetDecodedUrlOrDefault(parentWeb.Path), @string);
				return;
			}
			try
			{
				text = (string)((SPItem)item)["Body"];
			}
			catch
			{
			}
			string text2 = attachments[0];
			array = GetOfficialFilePropsFromBody(parentWeb, SPHttpUtility.ConvertSimpleHtmlToText(text, text.Length), text2, out strRecordSeries, out strMailbox);
			if (array == null)
			{
				array = (RecordsRepositoryProperty[])(object)new RecordsRepositoryProperty[0];
			}
			if (string.IsNullOrEmpty(strMailbox))
			{
				ULSEvent.eventDlcRtgCantResolveMailbox_s.Send(strMailbox);
				return;
			}
			for (int num = attachments.Count - 1; num >= 0; num--)
			{
				bool flag = false;
				try
				{
					string text3 = SPUrlUtility.CombineUrl(attachments.UrlPrefix, text2);
					byte[] fileToSubmit = parentWeb.GetFile(SPResourcePath.FromDecodedUrl(text3)).OpenBinary();
					string strResultInfo = string.Empty;
					OfficialFileResult val = OfficialFileCore.SubmitFile(parentWeb, fileToSubmit, array, strRecordSeries, text3, strMailbox, string.IsNullOrEmpty(strMailbox), out strResultInfo);
					string text4 = ((object)val).ToString();
					switch (text4.ToUpper(CultureInfo.InvariantCulture))
					{
					case "UNKNOWNERROR":
					case "NOTFOUND":
					case "INVALIDUSER":
					case "INVALIDARGUMENT":
					case "INVALIDCONFIGURATION":
						flag = false;
						throw new SPException(string.Format(CultureInfo.InvariantCulture, Utility.GetResourceString(PolicyResourceManager.Ids.RecordsRepositorySMTP_ErrInvalidConfig), new object[1] { text3 }));
					case "FILEREJECTED":
					case "MOREINFORMATION":
						flag = true;
						break;
					default:
						flag = true;
						break;
					}
				}
				catch (SPException ex)
				{
					SPException ex2 = ex;
					ULSEvent.eventDlcRtgCantSubmitAttachment_s.Send(((object)ex2).ToString());
				}
				if (flag)
				{
					attachments.Delete(attachments[num]);
				}
			}
			if (attachments.Count == 0)
			{
				((SPItem)item).Delete();
			}
			else
			{
				((SPItem)item).Update();
			}
		}
		catch (Exception ex3)
		{
			ULSEvent.eventDlcRtgCantSubmitEmail_s.Send(ex3.ToString());
		}
	}

	internal static RecordsRepositoryProperty[] GetOfficialFilePropsFromBody(SPWeb web, string strBody, string emailFileName, out string strRecordSeries, out string strMailbox)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected O, but got Unknown
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Expected O, but got Unknown
		strRecordSeries = null;
		strMailbox = null;
		if (string.IsNullOrEmpty(strBody))
		{
			return null;
		}
		ArrayList arrayList = new ArrayList();
		RecordsRepositoryProperty val = null;
		string[] separator = new string[1] { " \n" };
		char[] array = new char[1] { ':' };
		strBody = strBody.Trim();
		string[] array2 = strBody.Split(separator, StringSplitOptions.None);
		int num = array2.Length;
		int num2 = 0;
		while (num2 < num)
		{
			val = new RecordsRepositoryProperty();
			string[] array3 = array2[num2].Split(array, 2, StringSplitOptions.None);
			if (array3.Length != 2)
			{
				break;
			}
			val.Value = array3[1].Trim();
			if (string.Compare(array3[0], "label", StringComparison.OrdinalIgnoreCase) == 0)
			{
				strRecordSeries = val.Value;
				val.Name = "ContentType";
				val.Type = "TexT";
			}
			else
			{
				val.Name = MapToContentTypeColumn(array3[0], out var coltype);
				val.Type = coltype;
			}
			val.Other = string.Empty;
			if (val.Name == EmailRouterFieldNames.Submitter)
			{
				SPPrincipalInfo val2 = null;
				if (!string.IsNullOrEmpty(val.Value))
				{
					val2 = SPUtility.ResolvePrincipal(web, val.Value, (SPPrincipalType)1, (SPPrincipalSource)2, (SPUserCollection)null, true);
					if (val2 != null)
					{
						strMailbox = val2.LoginName;
						val.Value = "-1" + Microsoft.Office.DocumentManagement.CommonUtility.LookUpFieldDelimiter + val2.LoginName;
					}
				}
			}
			string empty = string.Empty;
			while (++num2 < num)
			{
				empty = array2[num2];
				if (string.IsNullOrEmpty(empty) || empty.Contains(array[0].ToString()))
				{
					break;
				}
				RecordsRepositoryProperty obj = val;
				obj.Value += empty.Trim();
				RecordsRepositoryProperty obj2 = val;
				obj2.Value += "\n";
			}
			arrayList.Add(val);
		}
		val = new RecordsRepositoryProperty();
		val.Name = SPBuiltInFieldNames.FileLeafRef;
		val.Value = emailFileName;
		val.Type = "File";
		arrayList.Add(val);
		if (arrayList.Count == 0)
		{
			return null;
		}
		return (RecordsRepositoryProperty[])arrayList.ToArray(typeof(RecordsRepositoryProperty));
	}

	private static string MapToContentTypeColumn(string emailColumnName, out string coltype)
	{
		coltype = "Note";
		if (string.IsNullOrEmpty(emailColumnName))
		{
			return string.Empty;
		}
		string result = emailColumnName;
		if (string.Compare(emailColumnName, "Subject", StringComparison.OrdinalIgnoreCase) == 0)
		{
			result = EmailRouterFieldNames.Subject;
			coltype = "Text";
		}
		else if (string.Compare(emailColumnName, "Mailbox", StringComparison.OrdinalIgnoreCase) == 0)
		{
			result = EmailRouterFieldNames.Submitter;
			coltype = "User";
		}
		else if (string.Compare(emailColumnName, "To", StringComparison.OrdinalIgnoreCase) == 0)
		{
			result = EmailRouterFieldNames.To;
		}
		else if (string.Compare(emailColumnName, "From", StringComparison.OrdinalIgnoreCase) == 0)
		{
			result = EmailRouterFieldNames.From;
			coltype = "Text";
		}
		else if (string.Compare(emailColumnName, "Cc", StringComparison.OrdinalIgnoreCase) == 0)
		{
			result = EmailRouterFieldNames.Cc;
		}
		else if (string.Compare(emailColumnName, "bcc", StringComparison.OrdinalIgnoreCase) == 0)
		{
			result = EmailRouterFieldNames.Bcc;
		}
		else if (string.Compare(emailColumnName, "SentUTC", StringComparison.OrdinalIgnoreCase) == 0)
		{
			result = EmailRouterFieldNames.SentUTC;
			coltype = "DateTime";
		}
		else if (string.Compare(emailColumnName, "ReceivedUTC", StringComparison.OrdinalIgnoreCase) == 0)
		{
			result = EmailRouterFieldNames.ReceivedUTC;
			coltype = "DateTime";
		}
		else
		{
			switch (emailColumnName.ToUpperInvariant())
			{
			case "SENDER":
			case "ORIGINAL-SENDER":
			case "MESSAGE-ID":
			case "label":
				coltype = "Text";
				break;
			}
		}
		return result;
	}

	internal static void ProcessEmailRecords(SPWeb web, TimerJobUtility tju)
	{
		if (tju == null)
		{
			throw new ArgumentNullException("tju");
		}
		SPList emailList = Utility.UniqueListManager.GetList("EmailSubmittedRecordsListID", web, fThrowIfNotFound: false);
		if (emailList == null)
		{
			ULSEvent.eventDlcRtgCantFindEmailSubmittedList.Send();
			return;
		}
		tju.ProcessListItems(emailList, fIterateInReverseOrder: true, delegate(SPListItem item)
		{
			SPListItem itemById = emailList.GetItemById(((SPItem)item).ID);
			ProcessItem(itemById);
		}, delegate(SPListItem item, Exception e)
		{
			ULSEvent.eventDlcRtgProcessingFailedItem_ss.Send(item.Url, e.ToString());
			return false;
		});
	}
}
