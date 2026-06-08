using System;
using System.Globalization;
using System.Text;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.JsonUtilities;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class AccessRequests : LayoutsPageBase
{
	private string strIid;

	protected bool isRequestForConvJson;

	protected bool isAdminRequestForConvJson;

	protected override void OnPreInit(EventArgs e)
	{
		((LayoutsPageBase)this).OnPreInit(e);
		strIid = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "iid");
		if (!string.IsNullOrEmpty(strIid) && !((Page)this).IsPostBack)
		{
			isRequestForConvJson = true;
			if (SPRequestParameterUtility.QueryStringEquals(((Page)this).Request, "isAdminReq", "1", StringComparison.OrdinalIgnoreCase))
			{
				isAdminRequestForConvJson = true;
			}
			((Page)this).Response.AddHeader("Cache-Control", "max-age=0,no-cache,no-store");
		}
	}

	protected override void Render(HtmlTextWriter writer)
	{
		if (isRequestForConvJson)
		{
			string conversationForCallout = GetConversationForCallout(((UnsecuredLayoutsPageBase)this).Web, strIid, isAdminRequestForConvJson);
			writer.Write(conversationForCallout);
		}
	}

	internal static string GetConversationForCallout(SPWeb ctxWeb, string strIid, bool isadminReq)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		CodeToRunElevated val = null;
		StringBuilder sb = null;
		if (!isadminReq)
		{
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					//IL_0020: Unknown result type (might be due to invalid IL or missing references)
					//IL_0026: Expected O, but got Unknown
					SPSite val2 = new SPSite(SPFarm.Local, new Uri(ctxWeb.Site.Url), true, SPSecurity.GetDefaultUserToken());
					try
					{
						SPWeb val3 = val2.OpenWeb(ctxWeb.ServerRelativeUrl);
						try
						{
							GetRequestItem(strIid, val3, out var spivc2, out var reqItem2);
							if (((SPMember)ctxWeb.CurrentUser).ID == (int)reqItem2[FieldIds.RequestedByUserId])
							{
								sb = GetConversationFromRequest(sb, val3, spivc2, reqItem2, isSiteOwner: false);
							}
						}
						finally
						{
							((IDisposable)val3)?.Dispose();
						}
					}
					finally
					{
						((IDisposable)val2)?.Dispose();
					}
				};
			}
			SPSecurity.RunWithElevatedPrivileges(val);
		}
		else
		{
			GetRequestItem(strIid, ctxWeb, out var spivc, out var reqItem);
			sb = GetConversationFromRequest(sb, ctxWeb, spivc, reqItem, isSiteOwner: true);
		}
		if (sb == null)
		{
			return string.Empty;
		}
		return sb.ToString();
	}

	private static StringBuilder GetConversationFromRequest(StringBuilder sb, SPWeb web, SPListItemVersionCollection spivc, SPListItem reqItem, bool isSiteOwner)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		sb = new StringBuilder();
		sb.Append("{\"Versions\" : [");
		int num = 0;
		foreach (SPListItemVersion item in (SPBaseCollection)spivc)
		{
			SPListItemVersion val = item;
			if (num++ <= SPAccessRequestsUtility._MAX_CONV)
			{
				string text = (string)val["Conversation"];
				if (!string.IsNullOrWhiteSpace(text))
				{
					text = SPHttpUtility.HtmlEncode(text);
					string empty = string.Empty;
					string empty2 = string.Empty;
					empty2 = ((!isSiteOwner) ? SPResource.GetString(CultureInfo.CurrentUICulture, "AccessReqControlAdminName", new object[0]) : val.CreatedBy.Title);
					empty = SPAccessRequestsUtility.FindAppropriateDisplayNameForMessage(val, reqItem, empty2);
					empty = SPHttpUtility.HtmlEncode(empty);
					sb.Append("{");
					string relativeCreatedTime = SPAccessRequestsUtility.GetRelativeCreatedTime(web, val);
					sb.Append("\"User\": \"" + JsonUtility.JsonEncode(empty) + "\",");
					sb.Append("\"Time\":\"" + JsonUtility.JsonEncode(relativeCreatedTime) + "\",");
					sb.Append("\"Message\":\"" + JsonUtility.JsonEncode(text) + "\"");
					sb.Append("},");
				}
				continue;
			}
			break;
		}
		if (sb[sb.Length - 1] == ',')
		{
			sb.Remove(sb.Length - 1, 1);
		}
		sb.Append("]}");
		return sb;
	}

	private static void GetRequestItem(string strIid, SPWeb web, out SPListItemVersionCollection spivc, out SPListItem reqItem)
	{
		spivc = null;
		reqItem = null;
		try
		{
			SPList val = null;
			if (SPAccessRequestsUtility.TryGetAccessRequestList(web, ref val))
			{
				int num = int.Parse(strIid, CultureInfo.InvariantCulture);
				string[] array = new string[1] { "ReqByUser" };
				reqItem = val.GetItemByIdSelectedFields(num, array);
				spivc = reqItem.Versions;
			}
		}
		catch (Exception)
		{
		}
	}
}
