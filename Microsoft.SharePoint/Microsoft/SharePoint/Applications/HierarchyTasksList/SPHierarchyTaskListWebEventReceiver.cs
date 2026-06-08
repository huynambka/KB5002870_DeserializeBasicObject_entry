using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Applications.HierarchyTasksList
{
	// Token: 0x02001AF7 RID: 6903
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class SPHierarchyTaskListWebEventReceiver : SPWebEventReceiver
	{
		// Token: 0x060112E1 RID: 70369 RVA: 0x006AA41C File Offset: 0x006A861C
		public override void WebProvisioned(SPWebEventProperties properties)
		{
			base.WebProvisioned(properties);
			IEnumerable<SPList> enumerable = from l in properties.Web.Lists.OfType<SPList>()
				where l.BaseTemplate == SPListTemplateType.TasksWithTimelineAndHierarchy
				select l;
			foreach (SPList splist in enumerable)
			{
				SPHierarchyTaskListWebEventReceiver.UpdateOldProperties(properties.Web, splist);
			}
		}

		// Token: 0x060112E2 RID: 70370 RVA: 0x006AA4A4 File Offset: 0x006A86A4
		private static string ComputeNewMppName(SPWeb web, SPList list)
		{
			string text = SPHierarchyTaskListWebEventReceiver.KeepLettersDigitsAndSpaces(web.Title);
			string text2 = SPHierarchyTaskListWebEventReceiver.KeepLettersDigitsAndSpaces(list.Title);
			return string.Format(CultureInfo.InvariantCulture, "{0}-{1}.mpp", new object[] { text, text2 });
		}

		// Token: 0x060112E3 RID: 70371 RVA: 0x006AA4E8 File Offset: 0x006A86E8
		private static string ComputeWebRelativeFileUrl(string mppName)
		{
			return "SiteAssets/" + SPHierarchyTaskListWebEventReceiver.StripQueryStringFromMppUrl(mppName);
		}

		// Token: 0x060112E4 RID: 70372 RVA: 0x006AA4FC File Offset: 0x006A86FC
		private static SPFile GetFile(SPWeb web, string webRelativeUrl)
		{
			SPFile spfile;
			try
			{
				spfile = web.GetFile(webRelativeUrl);
			}
			catch (FileNotFoundException)
			{
				spfile = null;
			}
			return spfile;
		}

		// Token: 0x060112E5 RID: 70373 RVA: 0x006AA52C File Offset: 0x006A872C
		private static string KeepLettersDigitsAndSpaces(string title)
		{
			StringBuilder stringBuilder = new StringBuilder(title);
			int i = 0;
			int length = stringBuilder.Length;
			while (i < length)
			{
				char c = stringBuilder[i];
				if (!char.IsLetterOrDigit(c) && c != ' ')
				{
					stringBuilder[i] = '_';
				}
				i++;
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060112E6 RID: 70374 RVA: 0x006AA578 File Offset: 0x006A8778
		private static string StripQueryStringFromMppUrl(string mppName)
		{
			int num = mppName.IndexOf('?');
			if (num > 0)
			{
				return mppName.Substring(0, num);
			}
			return mppName;
		}

		// Token: 0x060112E7 RID: 70375 RVA: 0x006AA59C File Offset: 0x006A879C
		private static void UpdateOldProperties(SPWeb web, SPList list)
		{
			string text = list.Properties["MppUrl"] as string;
			if (string.IsNullOrEmpty(text))
			{
				ULS.SendTraceTag(2471886U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "No {0} on the list {1}", new object[] { "MppUrl", list.ID });
				return;
			}
			ULS.SendTraceTag(2471882U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Found mpp '{0}' for the list '{1}'", new object[] { text, list.ID });
			string text2 = SPHierarchyTaskListWebEventReceiver.ComputeWebRelativeFileUrl(text);
			SPFile file = SPHierarchyTaskListWebEventReceiver.GetFile(web, text2);
			if (file == null || !file.Exists)
			{
				ULS.SendTraceTag(2491228U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "List points to an mpp that doesn't exist; removing the {0} property", new object[] { "MppUrl" });
				list.Properties.Remove("MppUrl");
				list.Update();
				SPHierarchyTaskListEventReceiver.CleanupNewHierarchyList(list);
				return;
			}
			string text3 = SPHierarchyTaskListWebEventReceiver.ComputeNewMppName(web, list);
			string text4 = SPHierarchyTaskListWebEventReceiver.ComputeWebRelativeFileUrl(text3);
			SPFile file2 = SPHierarchyTaskListWebEventReceiver.GetFile(web, text4);
			if (file2 == null || !file2.Exists)
			{
				ULS.SendTraceTag(2491226U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Moving \"{0}\" to \"{1}\"", new object[] { text2, text4 });
				file.MoveTo(text4);
				list.Properties["MppUrl"] = text3;
				list.Update();
				return;
			}
			ULS.SendTraceTag(2491227U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "There's already a file at \"{0}\" so not updating the list", new object[] { text4 });
		}

		// Token: 0x0400B67F RID: 46719
		private const string MPP_URL_LIST_PROP_KEY = "MppUrl";
	}
}
