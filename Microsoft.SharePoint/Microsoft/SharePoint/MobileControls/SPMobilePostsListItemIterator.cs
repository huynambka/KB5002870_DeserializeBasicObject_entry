using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x0200265E RID: 9822
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobilePostsListItemIterator : SPMobileListItemIterator
	{
		// Token: 0x170072CD RID: 29389
		// (get) Token: 0x06017CDE RID: 97502 RVA: 0x00906A4D File Offset: 0x00904C4D
		public override SPList List
		{
			get
			{
				return MoblogUtility.GetPostsList(this.MobileContext);
			}
		}

		// Token: 0x170072CE RID: 29390
		// (get) Token: 0x06017CDF RID: 97503 RVA: 0x00906A5A File Offset: 0x00904C5A
		public override string DefaultTemplateName
		{
			get
			{
				return "MobilePostsListItemIterator";
			}
		}

		// Token: 0x170072CF RID: 29391
		// (get) Token: 0x06017CE0 RID: 97504 RVA: 0x00906A64 File Offset: 0x00904C64
		internal override SPQuery ListItemQuery
		{
			get
			{
				return new SPQuery
				{
					Query = this.QueryString,
					RowLimit = (uint)base.RowLimit,
					ViewFields = "<FieldRef Name=\"PublishedDate\"/><FieldRef Name=\"PostCategory\"/><FieldRef Name=\"Author\"/><FieldRef Name=\"NumComments\"/><FieldRef Name=\"_Level\"/><FieldRef Name=\"Title\"/>"
				};
			}
		}

		// Token: 0x170072D0 RID: 29392
		// (get) Token: 0x06017CE1 RID: 97505 RVA: 0x00906A9D File Offset: 0x00904C9D
		internal string TargetCategory
		{
			get
			{
				return MoblogUtility.GetCategory();
			}
		}

		// Token: 0x170072D1 RID: 29393
		// (get) Token: 0x06017CE2 RID: 97506 RVA: 0x00906AA4 File Offset: 0x00904CA4
		private string CurrentUserName
		{
			get
			{
				if (this.Web != null && this.Web.CurrentUser != null)
				{
					return this.Web.CurrentUser.Name;
				}
				return string.Empty;
			}
		}

		// Token: 0x170072D2 RID: 29394
		// (get) Token: 0x06017CE3 RID: 97507 RVA: 0x00906AD4 File Offset: 0x00904CD4
		public override string QueryString
		{
			get
			{
				string text = "<OrderBy><FieldRef Name='PublishedDate' Ascending='FALSE' /><FieldRef Name='ID' Ascending='FALSE' /></OrderBy>";
				string text2 = "<Eq><FieldRef Name='_Level' /><Value Type='Text'>" + 1.ToString(CultureInfo.InvariantCulture) + "</Value></Eq>";
				string text3 = "<Eq><FieldRef Name='PostCategory' /><Value Type='Text'>" + SPHttpUtility.HtmlEncode(this.TargetCategory) + "</Value></Eq>";
				string text4 = "<Eq><FieldRef Name='Author' /><Value Type='Text'>" + SPHttpUtility.HtmlEncode(this.CurrentUserName) + "</Value></Eq>";
				string text5 = "<Leq><FieldRef Name='PublishedDate' /><Value Type='DateTime'><Today/></Value></Leq>";
				string text6 = "ViewType";
				int urlKeyValueAsInt = SPMobileUtility.GetUrlKeyValueAsInt(this.Context, text6);
				if (urlKeyValueAsInt != 2)
				{
					if (!string.IsNullOrEmpty(this.TargetCategory))
					{
						string text7 = text;
						text = string.Concat(new string[] { text7, "<Where><And><And>", text2, text3, "</And>", text5, "</And></Where>" });
					}
					else
					{
						string text8 = text;
						text = string.Concat(new string[] { text8, "<Where><And>", text2, text5, "</And></Where>" });
					}
				}
				else if (string.IsNullOrEmpty(this.TargetCategory))
				{
					string text9 = text;
					text = string.Concat(new string[] { text9, "<Where><And><And>", text2, text4, "</And>", text5, "</And></Where>" });
				}
				else
				{
					string text10 = text;
					text = string.Concat(new string[] { text10, "<Where><And><And>", text2, text3, "</And><And>", text4, text5, "</And></And></Where>" });
				}
				return text;
			}
		}
	}
}
