using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002340 RID: 9024
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class SolutionItemButton : FormButton
	{
		// Token: 0x0601622A RID: 90666 RVA: 0x008785C8 File Offset: 0x008767C8
		public SolutionItemButton(string id, string operation, string text)
		{
			this.m_id = id;
			this.m_operation = operation;
			this.m_text = text;
		}

		// Token: 0x17006996 RID: 27030
		// (get) Token: 0x0601622B RID: 90667 RVA: 0x008785E5 File Offset: 0x008767E5
		public override string ButtonID
		{
			get
			{
				if (base.ButtonID == null)
				{
					return this.m_id;
				}
				return base.ButtonID;
			}
		}

		// Token: 0x17006997 RID: 27031
		// (get) Token: 0x0601622C RID: 90668 RVA: 0x008785FC File Offset: 0x008767FC
		// (set) Token: 0x0601622D RID: 90669 RVA: 0x0087864F File Offset: 0x0087684F
		public override bool Visible
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return base.List != null && base.List.BaseTemplate == SPListTemplateType.SolutionCatalog && this.ControlMode == SPControlMode.Display && SPRequestParameterUtility.QueryStringEquals(this.Page.Request, "Op", this.m_operation, StringComparison.Ordinal) && base.Visible;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				base.Visible = value;
			}
		}

		// Token: 0x0601622E RID: 90670 RVA: 0x00878658 File Offset: 0x00876858
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			if (this.Visible)
			{
				if (string.IsNullOrEmpty(base.Text))
				{
					base.Text = SPHttpUtility.NoEncode(this.m_text);
				}
				bool flag = true;
				if (base.ListItem != null)
				{
					flag = SPUtility.ParseBoolean(base.ListItem.Properties["SolutionHasAssemblies"]);
				}
				SPSite spsite = null;
				if (base.Web != null && base.Web.Site != null)
				{
					spsite = base.Web.Site;
				}
				try
				{
					SPUserSolution.EnsureCurrentUserCanActivateSolution(spsite, flag);
				}
				catch (UnauthorizedAccessException ex)
				{
					SPGlobal.HandleUnauthorizedAccessException(ex, false);
				}
			}
		}

		// Token: 0x0601622F RID: 90671 RVA: 0x00878700 File Offset: 0x00876900
		internal string GetRedirectUrl()
		{
			string text = this.RedirectUrl;
			if (base.Item is SPListItem)
			{
				SPListItem splistItem = base.Item as SPListItem;
				string url = splistItem.Url;
				string text2 = SPUtility.GetUrlKeyValue(text, "RootFolder");
				if (!string.IsNullOrEmpty(text2))
				{
					text2 = splistItem.ParentList.ParentWeb.GetWebRelativeUrlFromUrl(SPHttpUtility.UrlKeyValueDecode(text2));
				}
				if (SPUtility.StsCompareStrings(url, text2))
				{
					int num = this.RedirectUrl.IndexOf('?');
					text = this.RedirectUrl.Substring(0, num);
					string urlDirectory = SPUtility.GetUrlDirectory(text2);
					if (!string.IsNullOrEmpty(urlDirectory))
					{
						text = text + "?RootFolder=" + SPHttpUtility.UrlKeyValueEncode("/" + urlDirectory);
					}
				}
			}
			return text;
		}

		// Token: 0x06016230 RID: 90672 RVA: 0x008787B8 File Offset: 0x008769B8
		internal void CloseAction()
		{
			string redirectUrl = this.GetRedirectUrl();
			if (base.ItemContext.IsPopUI)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("<script type='text/javascript'>window.frameElement.cancelPopUp();window.frameElement.navigateParent('");
				stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.UrlPathEncode(redirectUrl, false)));
				stringBuilder.Append("');</script>");
				this.Context.Response.Write(stringBuilder);
				this.Context.Response.Flush();
				this.Context.Response.End();
				return;
			}
			SPUtility.Redirect(redirectUrl, SPRedirectFlags.Default, this.Context);
		}

		// Token: 0x06016231 RID: 90673 RVA: 0x0087884C File Offset: 0x00876A4C
		[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		internal void ActivateItem()
		{
			if (base.ListItem != null)
			{
				string text = base.ListItem["SolutionId"] as string;
				if (!string.IsNullOrEmpty(text) && base.ListItem.Web != null && base.ListItem.Web.Site != null)
				{
					SPUserSolutionCollection solutions = base.ListItem.Web.Site.Solutions;
					if (solutions != null)
					{
						SPUserSolution spuserSolution = solutions.Add(base.ListItem.ID);
						if (spuserSolution.HasAssemblies && !SPUserCodeService.Local.IsEnabled)
						{
							throw new InvalidOperationException(SPResource.GetString("ActivatingSolutionFailedUserCodeServiceNotRunning", new object[0]));
						}
						if (!solutions.EnsureSiteCollectionFeaturesActivated(spuserSolution, true))
						{
							solutions.Remove(spuserSolution);
							throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "CannotInstallOlderVersionWebSolutions", new object[0]));
						}
					}
				}
			}
			this.CloseAction();
		}

		// Token: 0x06016232 RID: 90674 RVA: 0x00878934 File Offset: 0x00876B34
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		internal void DeactivateItem()
		{
			if (base.ListItem != null)
			{
				string text = base.ListItem["SolutionId"] as string;
				if (!string.IsNullOrEmpty(text) && base.ListItem.Web != null && base.ListItem.Web.Site != null)
				{
					SPUserSolutionCollection solutions = base.ListItem.Web.Site.Solutions;
					if (solutions != null)
					{
						Guid guid = new Guid(text);
						SPUserSolution spuserSolution = solutions[guid];
						solutions.Remove(spuserSolution);
					}
				}
			}
			this.CloseAction();
		}

		// Token: 0x06016233 RID: 90675 RVA: 0x008789BC File Offset: 0x00876BBC
		internal bool IsSandboxedCodeActivationAllowed()
		{
			bool flag = true;
			if (!SPUtility.IsSandboxedCodeActivationCapabilityFlighted())
			{
				return true;
			}
			if (base.ListItem.Web != null && base.ListItem.Web.Site != null && base.ListItem.Properties != null && SPUtility.ParseBoolean(base.ListItem.Properties["SolutionHasAssemblies"]))
			{
				string text = base.ItemContext.ListItem["SolutionId"] as string;
				if (!string.IsNullOrEmpty(text))
				{
					flag = SPUserSolutionCollection.IsSandboxedCodeActivationAllowed(base.ListItem.Web.Site);
				}
			}
			return flag;
		}

		// Token: 0x0400E34E RID: 58190
		private string m_id;

		// Token: 0x0400E34F RID: 58191
		private string m_operation;

		// Token: 0x0400E350 RID: 58192
		private string m_text;
	}
}
