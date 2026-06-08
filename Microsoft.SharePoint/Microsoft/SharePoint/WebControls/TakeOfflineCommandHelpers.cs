using System;
using System.Globalization;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200225D RID: 8797
	internal static class TakeOfflineCommandHelpers
	{
		// Token: 0x06015887 RID: 88199 RVA: 0x0084444D File Offset: 0x0084264D
		public static bool IsOfflineDisabledForList(SPList list)
		{
			return list is SPDocumentLibrary && list.BaseTemplate != SPListTemplateType.DocumentLibrary && list.BaseTemplate != SPListTemplateType.MySiteDocumentLibrary;
		}

		// Token: 0x06015888 RID: 88200 RVA: 0x00844474 File Offset: 0x00842674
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
			Guid id = list.ID;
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
			takeOfflineToClient = string.Concat(new string[]
			{
				"EnsureScriptFunc('offline.js', '",
				text,
				"', function() { ",
				text,
				"(",
				text2,
				", ",
				text3,
				", '",
				text6,
				"', ",
				text4,
				", ",
				text5,
				",'",
				id.ToString(),
				"', '",
				text7,
				"');}); return false;"
			});
			if (TakeOfflineCommandHelpers.IsOfflineDisabledForList(list))
			{
				takeOfflineDisabledScriptBooleanExpression = "true";
				return;
			}
			takeOfflineDisabledScriptBooleanExpression = "typeof navigator.msProtocols == \"object\" && !navigator.msProtocols[\"grvopen\"]";
		}
	}
}
