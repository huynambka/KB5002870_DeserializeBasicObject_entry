using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Portal.SiteDirectory;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.SiteAdmin;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class LinksCheckerLite : SiteAdminPage, ICallbackEventHandler
{
	private const char MsgDelimiter = ',';

	private const int RowLimit = 1000;

	private const int LinksBatchSize = 5;

	protected const int REFRESH_INTERVAL = 500;

	private const string MsgTypeEnumLinks = "Enum";

	private const string MsgTypeCheckLinks = "Check";

	private const string ViewQueryStringName = "v";

	private string ViewUrl;

	private string BrokenLinksViewURL;

	private string LinksCheckerFinishUrl = "LinksCheckerFinishUrl";

	protected Table StatusSummary;

	protected Label ProgressDescription;

	protected Label BrokenLinksCount;

	protected Label WorkingLinksCount;

	protected Label UnknownLinksCount;

	protected Button BtnCancel;

	protected Button BtnOk;

	protected Image ProgressImage;

	private string eventArgumentCallback;

	protected override void OnLoad(EventArgs e)
	{
		SPSite contextSite = SPControl.GetContextSite(Context);
		if (!contextSite.RootWeb.CurrentUser.IsSiteAdmin)
		{
			SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException());
		}
		base.OnLoad(e);
		if (base.IsPostBack)
		{
			return;
		}
		if (SPRequestParameterUtility.GetValue<string>(Page.Request, "v") != null)
		{
			ViewUrl = SPRequestParameterUtility.GetValue<string>(Page.Request, "v").ToString();
		}
		if (string.IsNullOrEmpty(ViewUrl))
		{
			SPUtility.Redirect("LinksCheckerWiz.aspx", (SPRedirectFlags)5, HttpContext.Current);
			return;
		}
		string text = "_LinksChecker_Script";
		if (!SPPageContentManager.IsClientScriptBlockRegistered((Page)this, text))
		{
			SPPageContentManager.RegisterClientScriptBlock((Page)this, GetType(), text, GetClientCallBackScript());
		}
		string text2 = "_LinksChecker_StartupScript";
		if (!SPPageContentManager.IsStartupScriptRegistered((Page)this, text2))
		{
			SPPageContentManager.RegisterStartupScript((Page)this, GetType(), text2, "CheckLinks()");
		}
		ClientSideProgressBar clientSideProgressBar = new ClientSideProgressBar(ProgressImage);
		clientSideProgressBar.Register(this);
		ViewState[LinksCheckerFinishUrl] = GetBrokenLinksViewURL();
		BtnOk.Attributes.Add("style", "display: none;");
		BtnCancel.Attributes.Add("style", "display: ;");
		Page.SetFocus(BtnCancel);
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		string value = "window.parent.history.back(); return false;";
		BtnCancel.Attributes.Add("onclick", value);
		BtnOk.Attributes.Add("onclick", "window.location='" + GetBrokenLinksViewURL() + "'; return false;");
	}

	protected void BtnCancel_Click(object sender, EventArgs e)
	{
		if (Page.IsValid && !base.IsCallback)
		{
			if (ViewState[LinksCheckerFinishUrl] != null)
			{
				SPUtility.Redirect(ViewState[LinksCheckerFinishUrl].ToString(), (SPRedirectFlags)0, HttpContext.Current);
			}
			else
			{
				SPUtility.Redirect("/", (SPRedirectFlags)1, HttpContext.Current);
			}
		}
	}

	protected void BtnOk_Click(object sender, EventArgs e)
	{
		if (Page.IsValid && !base.IsCallback)
		{
			SPUtility.Redirect(GetBrokenLinksViewURL(), (SPRedirectFlags)0, HttpContext.Current);
		}
	}

	private string GetBrokenLinksViewURL()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected O, but got Unknown
		if (BrokenLinksViewURL == null)
		{
			BrokenLinksViewURL = "/";
			if (ViewUrl != null)
			{
				SPWeb currentWeb;
				SPList list;
				SPView val = SiteDirectoryUtil.GetViewHierarchy(ViewUrl, out currentWeb, out list);
				try
				{
					foreach (SPView item in (SPBaseCollection)list.Views)
					{
						SPView val2 = item;
						if (string.Compare(val2.BaseViewID, "8", StringComparison.OrdinalIgnoreCase) == 0)
						{
							val = val2;
						}
					}
					if (val != null)
					{
						BrokenLinksViewURL = currentWeb.Url + "/" + val.Url;
					}
				}
				finally
				{
					SPSite val3 = null;
					if (currentWeb != null)
					{
						val3 = currentWeb.Site;
						currentWeb.Close();
					}
					if (val3 != null)
					{
						val3.Close();
					}
				}
			}
		}
		if (string.IsNullOrEmpty(BrokenLinksViewURL) || !SPUrlUtility.IsProtocolAllowed(BrokenLinksViewURL))
		{
			BrokenLinksViewURL = "/";
		}
		return BrokenLinksViewURL;
	}

	public void RaiseCallbackEvent(string eventArgument)
	{
		eventArgumentCallback = eventArgument;
	}

	public string GetCallbackResult()
	{
		return InvokeCallbackEvent(eventArgumentCallback);
	}

	protected string InvokeCallbackEvent(string eventArgument)
	{
		string viewUrl = null;
		if (string.IsNullOrEmpty(eventArgument))
		{
			throw new ArgumentNullException("eventArgument");
		}
		string[] array = eventArgument.Split(',');
		if (SPRequestParameterUtility.GetValue<string>(Page.Request, "v") != null)
		{
			viewUrl = SPRequestParameterUtility.GetValue<string>(Page.Request, "v").ToString();
		}
		if (array.GetLength(0) < 1)
		{
			throw new ArgumentOutOfRangeException("eventArgument");
		}
		SPWeb currentWeb = null;
		SPList list = null;
		SPView viewHierarchy = SiteDirectoryUtil.GetViewHierarchy(viewUrl, out currentWeb, out list);
		try
		{
			switch (array[0])
			{
			case "Enum":
				return EnumerateListItems(list, viewHierarchy);
			case "Check":
				array[0] = null;
				if (array.GetLength(0) > 10)
				{
					throw new ArgumentOutOfRangeException("eventArgument");
				}
				return CheckLinks(array, list);
			default:
				throw new ArgumentOutOfRangeException("eventArgument");
			}
		}
		finally
		{
			currentWeb.Close();
		}
	}

	private string EnumerateListItems(SPList list, SPView view)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected O, but got Unknown
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		string text = string.Empty;
		int num = 0;
		SPQuery val = new SPQuery(view);
		do
		{
			SPListItemCollection items = list.GetItems(val);
			foreach (SPListItem item in (SPBaseCollection)items)
			{
				SPListItem val2 = item;
				if (!string.IsNullOrEmpty(text))
				{
					text += ',';
				}
				text += ((SPItem)val2).ID.ToString(CultureInfo.InvariantCulture);
				num = checked(num + 1);
				if (num > 1000)
				{
					break;
				}
			}
			val.ListItemCollectionPosition = items.ListItemCollectionPosition;
		}
		while (val.ListItemCollectionPosition != null && num <= 1000);
		return text;
	}

	private string CheckLinks(string[] siteIDList, SPList list)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		checked
		{
			foreach (string text in siteIDList)
			{
				if (text != null)
				{
					SPListItem itemById = list.GetItemById(Convert.ToInt32(text, CultureInfo.InvariantCulture));
					switch (LinksCheckerProtocol.CheckAndUpdateLinkStatus(itemById))
					{
					case LinkStatus.Broken:
						num++;
						break;
					case LinkStatus.OK:
						num2++;
						break;
					default:
						num3++;
						break;
					}
				}
			}
			return num.ToString(CultureInfo.InvariantCulture) + ',' + num2.ToString(CultureInfo.InvariantCulture) + ',' + num3.ToString(CultureInfo.InvariantCulture);
		}
	}

	private string GetClientCallBackScript()
	{
		return " \r\n            var LinksList = null;\r\n            var CurrentLink = 0;\r\n            var LinksBatchSize = " + 5.ToString(CultureInfo.InvariantCulture) + ";\r\n\r\n            var Stats_Broken = 0, Stats_Unknown = 0, Stats_Working = 0;\r\n            var Stats_StartTime = '', Stats_EndTime = '';            \r\n\r\n            function UpdateStatistics(currentLink, done)\r\n            {\r\n                var format = '', status = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString((LocStringId)6582)) + "'; \r\n                var statusSummary = document.all.item('" + SPHttpUtility.EcmaScriptStringLiteralEncode(StatusSummary.ClientID) + "');\r\n                statusSummary.style.visibility = 'visible';                \r\n\r\n                if (!done)\r\n                {                    \r\n                    format = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString((LocStringId)6581)) + "'; \r\n                    status = (format.replace('{0}', currentLink.toString())).replace('{1}', LinksList.length.toString());\r\n                }\r\n                SetStatus(status);                \r\n                \r\n                format = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(BrokenLinksCount.Text) + "';\r\n                document.all.item('" + SPHttpUtility.EcmaScriptStringLiteralEncode(BrokenLinksCount.ClientID) + "').innerHTML = format.replace('{0}', Stats_Broken.toString());\r\n\r\n                format = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(WorkingLinksCount.Text) + "';\r\n                document.all.item('" + SPHttpUtility.EcmaScriptStringLiteralEncode(WorkingLinksCount.ClientID) + "').innerHTML = format.replace('{0}', Stats_Working.toString());\r\n\r\n                format = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(UnknownLinksCount.Text) + "';\r\n                document.all.item('" + SPHttpUtility.EcmaScriptStringLiteralEncode(UnknownLinksCount.ClientID) + "').innerHTML = format.replace('{0}', Stats_Unknown.toString());\r\n            }\r\n\r\n            function SetStatus(message)\r\n            {\r\n                document.all.item('" + SPHttpUtility.EcmaScriptStringLiteralEncode(ProgressDescription.ClientID) + "').innerHTML = message;\r\n                window.status = message;\r\n            }   \r\n\r\n            function LinksCheckerOnBeforeUnload()\r\n            {\r\n                return '" + SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString((LocStringId)6585)) + "';\r\n            }\r\n\r\n            function CheckLinks()\r\n            {           \r\n                Stats_StartTime = (new Date()).toLocaleString();                  \r\n                window.status = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(ProgressDescription.Text) + "';                  \r\n                window.onbeforeunload = LinksCheckerOnBeforeUnload;\r\n                var message = '" + SPHttpUtility.EcmaScriptStringLiteralEncode("Enum") + "';\r\n                                \r\n                " + GetCallBackReference("Enum") + "                 \r\n            }\r\n\r\n            function LinksCheckerCallBack(response, messageType)\r\n            {\r\n                switch(messageType)\r\n                {\r\n                    case '" + SPHttpUtility.EcmaScriptStringLiteralEncode("Enum") + "':\r\n                        LinksList = response.split('" + SPHttpUtility.EcmaScriptStringLiteralEncode(','.ToString(CultureInfo.InvariantCulture)) + "');                        \r\n                        CheckBrokenLinks();\r\n                        break;\r\n\r\n                    case '" + SPHttpUtility.EcmaScriptStringLiteralEncode("Check") + "':\r\n                        if (LinksList == null)\r\n                        {\r\n                            ReportCheckerErrors('Checkbrokenlinks called before enumeration');\r\n                        }\r\n\r\n                        var linkStatus = response.split('" + SPHttpUtility.EcmaScriptStringLiteralEncode(','.ToString(CultureInfo.InvariantCulture)) + "');\r\n                        Stats_Broken += parseInt(linkStatus[0]);\r\n                        Stats_Working += parseInt(linkStatus[1]);\r\n                        Stats_Unknown += parseInt(linkStatus[2]);\r\n                        \r\n                        CurrentLink += LinksBatchSize;\r\n                        CheckBrokenLinks();\r\n                        break;\r\n                        \r\n                    default:                        \r\n                        ReportCheckerErrors ('Unknown response message type');\r\n                }                                                   \r\n            }\r\n            \r\n            function OnCallBackError(exception, messageType)\r\n            {\r\n                ReportCheckerErrors(exception);                \r\n            }\r\n\r\n            function ReportCheckerErrors(message)\r\n            {\r\n                alert(message);\r\n                var status = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString((LocStringId)6583)) + "';\r\n                ProgressBar_Finish();\r\n                SetStatus(status);\r\n                ToggleOKButton();                \r\n            }\r\n\r\n            function ToggleOKButton()\r\n            {\r\n                \r\n                var cancelButton = document.all.item('" + SPHttpUtility.EcmaScriptStringLiteralEncode(BtnCancel.ClientID) + "');\r\n                cancelButton.style.display = 'none';\r\n                var okButton = document.all.item('" + SPHttpUtility.EcmaScriptStringLiteralEncode(BtnOk.ClientID) + "');\r\n                okButton.style.display = '';                \r\n                okButton.focus();\r\n                window.onbeforeunload = null;\r\n            }\r\n\r\n            function CheckBrokenLinks()\r\n            {\r\n                var linksCount = LinksList.length;\r\n                if ((CurrentLink >= linksCount) || (linksCount == 0) || (LinksList[0] == null) || (LinksList[0] == '')) \r\n                {\r\n                    Stats_EndTime = (new Date()).toLocaleString();\r\n                    ProgressBar_Finish();\r\n                    UpdateStatistics(linksCount, true);                    \r\n                    ToggleOKButton();\r\n                    return;\r\n                }\r\n\r\n                if (CurrentLink == 0) \r\n                {                                        \r\n                    ProgressBar_Init(linksCount);\r\n                }   \r\n                else\r\n                {             \r\n                    ProgressBar_Advance(CurrentLink);                                    \r\n                }\r\n\r\n                var maxLinks = (CurrentLink + LinksBatchSize > linksCount)? linksCount : (CurrentLink + LinksBatchSize);\r\n                UpdateStatistics(CurrentLink+1, false);\r\n\r\n                var linksIDList = '';            \r\n                for (var i=CurrentLink; i < maxLinks; i++)\r\n                {\r\n                    if ((LinksList[i] == null) || (LinksList[i] == ''))\r\n                    {\r\n                        continue;\r\n                    }                                                \r\n                    linksIDList += '" + SPHttpUtility.EcmaScriptStringLiteralEncode(','.ToString(CultureInfo.InvariantCulture)) + "' + LinksList[i];\r\n                }\r\n\r\n                var message = '" + SPHttpUtility.EcmaScriptStringLiteralEncode("Check") + "' + linksIDList;  \r\n                var callbackscript = \"" + GetCallBackReference("Check") + "\";\r\n                callbackscript = callbackscript.replace(/message/g, \"'\" + message + \"'\");\r\n                \r\n                self.setTimeout(callbackscript, " + Convert.ToString(500, CultureInfo.InvariantCulture) + ") ;\r\n            }\r\n            ";
	}

	private string GetCallBackReference(string messageType)
	{
		return base.ClientScript.GetCallbackEventReference(this, "message", "LinksCheckerCallBack", "'" + SPHttpUtility.EcmaScriptStringLiteralEncode(messageType) + "'", "OnCallBackError", useAsync: true);
	}
}
