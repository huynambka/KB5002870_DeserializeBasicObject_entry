using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Meetings
{
	// Token: 0x02002E8A RID: 11914
	[NonVisualControl]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class PropertyBag : Control, IDesignTimeHtmlProvider
	{
		// Token: 0x0601CD0E RID: 118030 RVA: 0x009D69CC File Offset: 0x009D4BCC
		public PropertyBag()
		{
			base.PreRender += this.HandlePreRender;
		}

		// Token: 0x0601CD0F RID: 118031 RVA: 0x009D6A01 File Offset: 0x009D4C01
		internal void AddToAttributeString(string attribute, string value)
		{
			this._attributeString = SPMenuCollection.AddAttributeToString(this._attributeString, attribute, value);
		}

		// Token: 0x0601CD10 RID: 118032 RVA: 0x009D6A18 File Offset: 0x009D4C18
		private void HandlePreRender(object sender, EventArgs e)
		{
			SPWeb contextWeb = SPControl.GetContextWeb(this.Context);
			if (!SPMeeting.IsMeetingWorkspaceWeb(contextWeb))
			{
				return;
			}
			ScriptBuilder scriptBuilder = new ScriptBuilder(false);
			string webRelativeUrlFromUrl = contextWeb.GetWebRelativeUrlFromUrl(SPGlobal.GetVTIRequestUrl(this.Page.Request, contextWeb.Request).ToString(), false, false);
			scriptBuilder.AddVariable("g_pageUrl", "\"" + SPHttpUtility.UrlPathEncodeEx(MtgUtility.GetServerRelativeUrl(contextWeb) + webRelativeUrlFromUrl, true) + "\"");
			scriptBuilder.AddVariable("g_webUrl", "\"" + SPHttpUtility.UrlPathEncodeEx(contextWeb.ServerRelativeUrl, true) + "\"");
			scriptBuilder.AddVariable("g_instanceId", "\"" + contextWeb.MeetingInformation.InstanceId + "\"");
			scriptBuilder.AddVariable("g_meetingCount", "\"" + contextWeb.MeetingCount + "\"");
			SPList homepageLib = MtgUtility.GetHomepageLib(contextWeb);
			if (homepageLib != null)
			{
				string text;
				string text2;
				Utility.SplitUrl(webRelativeUrlFromUrl, out text, out text2);
				bool flag = !SPUtility.StsCompareStrings(text, contextWeb.MeetingInformation.MakeInstanceFolder(homepageLib.RootFolder.Url));
				scriptBuilder.AddVariable("g_fPageGlobal", flag ? "1" : "0");
				string text3 = MtgUtility.GetServerRelativeUrl(contextWeb).Substring(1) + homepageLib.RootFolder.Url;
				string text4 = contextWeb.MeetingInformation.MakeInstanceFolder(text3);
				SPFolder rootFolder = homepageLib.RootFolder;
				SPListItemCollection allPages = MtgUtility.GetAllPages(homepageLib, rootFolder, text3, text4);
				scriptBuilder.AddVariable("g_meetingPagesCount", "\"" + allPages.Count + "\"");
			}
			SPPageContentManager.RegisterClientScriptBlock(this.Page, typeof(PropertyBag), "Mtg_MeetingsPropertyBag", scriptBuilder.ScriptText);
		}

		// Token: 0x0601CD11 RID: 118033 RVA: 0x009D6BE9 File Offset: 0x009D4DE9
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public string GetDesignTimeHtml()
		{
			return "<span />";
		}

		// Token: 0x0401802A RID: 98346
		private string _linkText = WebPartPageResource.GetString("MtgModifyWorkspace");

		// Token: 0x0401802B RID: 98347
		private string _attributeString = string.Empty;
	}
}
