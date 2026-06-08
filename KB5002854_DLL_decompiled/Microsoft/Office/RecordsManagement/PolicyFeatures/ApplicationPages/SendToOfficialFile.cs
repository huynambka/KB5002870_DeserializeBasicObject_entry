using System;
using System.IO;
using System.Web;
using System.Web.UI;
using System.Xml;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.RecordsManagement.PolicyFeatures.ApplicationPages;

public class SendToOfficialFile : Copy
{
	protected override void OnLoad(EventArgs e)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected O, but got Unknown
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Expected I4, but got Unknown
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		base.OnLoad(e);
		if (!SPUtility.ValidateFormDigest())
		{
			throw new SPException(SPResource.GetString("PageSecurityValidationFailed", new object[0]));
		}
		string text = "SendToOfficialFileError";
		string strMoreInfo = null;
		string value = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "ID");
		Guid guid = new Guid(SPRequestParameterUtility.GetValueCheckType<Guid>(((Page)(object)this).Request, "Index"));
		OfficialFileResult val = (OfficialFileResult)2;
		string text2 = SPHttpUtility.UrlPathDecode(base.SourcePage, true);
		SPOfficialFileHost val2 = null;
		SPLongOperation val3 = new SPLongOperation((Page)(object)this);
		try
		{
			if (!string.IsNullOrEmpty(value))
			{
				val2 = SPOfficialFileHost.GetHostById(((UnsecuredLayoutsPageBase)this).Site, guid);
				if (val2 == null)
				{
					val = (OfficialFileResult)13;
				}
				else
				{
					val3.Begin();
					SPUser currentUser = SPContext.Current.Web.CurrentUser;
					val = PerformSubmission(val2, (currentUser != null) ? ((SPPrincipal)currentUser).LoginName : string.Empty, out strMoreInfo);
				}
			}
			OfficialFileResult val4 = val;
			switch ((int)val4)
			{
			case 0:
			{
				string text4 = base.Web.Url.TrimEnd('/');
				if (text2.StartsWith(text4))
				{
					text2 = text2.Substring(text4.Length);
				}
				string text5 = "SuccessMsgSendToOfficialFile";
				string text6 = value;
				XmlDocument xmlDocument = new XmlDocument();
				using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(strMoreInfo)))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					xmlDocument.Load(xmlTextReader);
				}
				XmlNode xmlNode = xmlDocument.SelectSingleNode("//Error");
				if (xmlNode != null && !string.IsNullOrEmpty(xmlNode.InnerText))
				{
					text5 = (((object)val2.Action).Equals((object)(SPOfficialFileAction)1) ? "SendToOfficialFilePostSubmissionMoveError" : "SendToOfficialFilePostSubmissionLinkError");
				}
				XmlNode xmlNode2 = xmlDocument.SelectSingleNode("//Url");
				string text7 = ((xmlNode2 != null) ? HttpUtility.HtmlDecode(xmlNode2.InnerText) : base.File.Url);
				SPUtility.TransferToSuccessPage(text5, text6, text2, text7, text7, true);
				return;
			}
			case 14:
			{
				string text3 = base.Web.Url.TrimEnd('/');
				if (text2.StartsWith(text3))
				{
					text2 = text2.Substring(text3.Length);
				}
				SPUtility.TransferToSuccessPage("FileExistsSendToOfficialFile", text2, base.File.Url, base.File.Url);
				return;
			}
			case 1:
				if (strMoreInfo.IndexOf("&Source=") < 0)
				{
					strMoreInfo = strMoreInfo + "&Source=" + SPHttpUtility.UrlKeyValueEncode(text2);
				}
				val3.End(strMoreInfo, (SPRedirectFlags)1, ((Control)(object)this).Context, string.Empty);
				break;
			case 4:
				text = "SendToOfficialFileErrorFileRejected";
				break;
			case 2:
				text = "SendToOfficialFileErrorInvalidConfig";
				break;
			case 3:
				text = "SendToOfficialFileErrorNotFound";
				break;
			case 5:
				text = "OfficialFileSubmissionFileCheckedOut";
				break;
			case 13:
				text = "OfficialFileSubmissionTargetNotFoundError";
				break;
			case 8:
				text = "SendToOfficialFileRouterError";
				break;
			default:
				if (text == null)
				{
					text = "SendToOfficialFileError";
				}
				break;
			}
			SPUtility.TransferToErrorPage(SPResource.GetString(text, new object[2] { value, strMoreInfo }));
		}
		finally
		{
			((IDisposable)val3)?.Dispose();
		}
	}

	protected override void SetControlDefaults()
	{
	}

	protected override object LoadPageStateFromPersistenceMedium()
	{
		return null;
	}

	protected virtual OfficialFileResult PerformSubmission(SPOfficialFileHost targetHost, string submitter, out string strMoreInfo)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		return base.File.SendToOfficialFile(string.Empty, targetHost, submitter, (SPOfficialFileSubmissionMode)0, ref strMoreInfo);
	}
}
