using System;
using System.Globalization;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

internal static class TakeOfflineCommandHelpers
{
	public static bool IsOfflineDisabledForList(SPList list)
	{
		if (list is SPDocumentLibrary && list.BaseTemplate != SPListTemplateType.DocumentLibrary && list.BaseTemplate != SPListTemplateType.MySiteDocumentLibrary)
		{
			return true;
		}
		return false;
	}

	public static void GetScriptCode(SPWeb web, SPList list, SPContext context, out string takeOfflineToClient, out string takeOfflineDisabledScriptBooleanExpression)
	{
		int num = 2;
		if (context != null && !string.IsNullOrEmpty(context.RootFolderUrl) && !string.Equals(context.RootFolderUrl, list.RootFolderUrl, StringComparison.OrdinalIgnoreCase))
		{
			num = 3;
		}
		string text = "TakeOfflineToClientReal";
		string text2 = SPHttpUtility.EcmaScriptStringLiteralEncode(num.ToString(CultureInfo.InvariantCulture));
		string text3 = SPHttpUtility.EcmaScriptStringLiteralEncode(web.WebTemplateId.ToString(CultureInfo.InvariantCulture));
		string text4 = SPHttpUtility.EcmaScriptStringLiteralEncode(((int)list.BaseType).ToString(CultureInfo.InvariantCulture));
		string text5 = SPHttpUtility.EcmaScriptStringLiteralEncode(((int)list.BaseTemplate).ToString(CultureInfo.InvariantCulture));
		Guid iD = list.ID;
		string text6 = SPHttpUtility.EcmaScriptStringLiteralEncode(web.Url);
		string text7 = string.Empty;
		if (num == 3)
		{
			text7 = context.RootFolderUrl.Trim();
			string text8 = list.RootFolderUrl.Trim();
			if (!string.IsNullOrEmpty(text8) && text7.IndexOf(text8, 0, StringComparison.Ordinal) == 0)
			{
				text7 = text7.Substring(text8.Length);
			}
			text7 = SPHttpUtility.EcmaScriptStringLiteralEncode(text7);
		}
		if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SyncOfflinePopup))
		{
			text = "TakeOfflineToClientWithPopup";
		}
		takeOfflineToClient = "EnsureScriptFunc('offline.js', '" + text + "', function() { " + text + "(" + text2 + ", " + text3 + ", '" + text6 + "', " + text4 + ", " + text5 + ",'" + iD.ToString() + "', '" + text7 + "');}); return false;";
		if (IsOfflineDisabledForList(list))
		{
			takeOfflineDisabledScriptBooleanExpression = "true";
		}
		else
		{
			takeOfflineDisabledScriptBooleanExpression = "typeof navigator.msProtocols == \"object\" && !navigator.msProtocols[\"grvopen\"]";
		}
	}
}
