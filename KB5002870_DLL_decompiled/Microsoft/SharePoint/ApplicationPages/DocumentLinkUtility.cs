using System;
using System.Globalization;
using System.Text;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages;

internal static class DocumentLinkUtility
{
	public static bool GetDocumentLinkAttributes(SPListItem item, string elemName, out string onClickItem, out string onMouseDownItem)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		return GetDocumentLinkAttributes(item.Web, item.Web.GetServerRelativeUrlFromUrl(item.Url), item.File, item, elemName, out onClickItem, out onMouseDownItem);
	}

	public static bool GetDocumentLinkAttributes(SPWeb web, string documentUrl, string elemName, out string onClickItem, out string onMouseDownItem)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		if (string.IsNullOrEmpty(documentUrl))
		{
			throw new ArgumentNullException("documentUrl");
		}
		SPFile val = (SPKillSwitch.IsActivated(new Guid("2ED93355-496B-4347-B0B2-7FE4F1CEC4DD"), "09/05/2016", "Use SPResourcePath KillSwitch") ? web.GetFile(documentUrl) : web.GetFile(SPResourcePath.FromDecodedUrl(documentUrl)));
		return GetDocumentLinkAttributes(web, documentUrl, val, (val != null) ? web.GetListItem(documentUrl) : null, elemName, out onClickItem, out onMouseDownItem);
	}

	private static bool GetDocumentLinkAttributes(SPWeb web, string documentUrl, SPFile file, SPListItem item, string elemName, out string onClickItem, out string onMouseDownItem)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Invalid comparison between Unknown and I4
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Invalid comparison between Unknown and I4
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		if (string.IsNullOrEmpty(documentUrl))
		{
			throw new ArgumentNullException("documentUrl");
		}
		if (string.IsNullOrEmpty(elemName))
		{
			throw new ArgumentNullException("elemName");
		}
		onClickItem = string.Empty;
		onMouseDownItem = string.Empty;
		if (file == null)
		{
			return false;
		}
		SPList val = ((item != null) ? item.ParentList : null);
		bool flag = val != null && (int)val.BaseType == 1;
		string text = string.Empty;
		string text2 = "SharePoint.OpenDocuments.3";
		int num = 0;
		string empty = string.Empty;
		bool flag2 = item != null && item.DoesUserHavePermissionsForUI((SPBasePermissions)68719476736L);
		if (flag && ((SPItem)item)["HTML_x0020_File_x0020_Type"] != null)
		{
			text = ((SPItem)item)["HTML_x0020_File_x0020_Type"].ToString();
		}
		text2 = SPUtility.MapToControl(web, file.Url, text);
		if (val != null && (int)val.DefaultItemOpen == 1)
		{
			num = 1;
		}
		Guid? guid = null;
		if (flag && item != null)
		{
			guid = item.UniqueId;
		}
		empty = SPUtility.MapToServerFileRedirect(web, documentUrl, text, guid, false, -1);
		empty = (string.IsNullOrEmpty(empty) ? string.Empty : ("1" + empty));
		StringBuilder stringBuilder = new StringBuilder(256);
		stringBuilder.Append("return VerifyHref(");
		stringBuilder.Append(elemName);
		stringBuilder.Append(", event");
		stringBuilder.Append(", '");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(num.ToString(CultureInfo.InvariantCulture)));
		stringBuilder.Append("', '");
		if (flag2)
		{
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(text2));
		}
		stringBuilder.Append("', '");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(empty));
		stringBuilder.Append("');");
		StringBuilder stringBuilder2 = new StringBuilder(256);
		stringBuilder2.Append("DispDocItemExWithServerRedirect(");
		stringBuilder2.Append(elemName);
		stringBuilder2.Append(", event, 'FALSE', 'FALSE', 'FALSE', '");
		if (flag2)
		{
			stringBuilder2.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(text2));
		}
		stringBuilder2.Append("', '");
		stringBuilder2.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(num.ToString(CultureInfo.InvariantCulture)));
		stringBuilder2.Append("', '");
		stringBuilder2.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(empty));
		stringBuilder2.Append("'); return false;");
		onMouseDownItem = stringBuilder.ToString();
		onClickItem = stringBuilder2.ToString();
		return true;
	}
}
