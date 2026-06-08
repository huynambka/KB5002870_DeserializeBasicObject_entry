using System;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x02002629 RID: 9769
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPMobileListItemIterator : SPMobileComponent
	{
		// Token: 0x17007293 RID: 29331
		// (get) Token: 0x06017C1D RID: 97309 RVA: 0x00903EB8 File Offset: 0x009020B8
		public override string DefaultTemplateName
		{
			get
			{
				switch (SPMobileUtility.GetViewMode())
				{
				case SPMobilePageViewMode.Simple:
					return "MobileSimpleViewListItemIterator";
				case SPMobilePageViewMode.Detail:
					return "MobileListItemIterator";
				case SPMobilePageViewMode.Thumbnail:
					return "MobileThumbnailViewListItemIterator";
				default:
					return base.DefaultTemplateName;
				}
			}
		}

		// Token: 0x17007294 RID: 29332
		// (get) Token: 0x06017C1E RID: 97310 RVA: 0x00903EF7 File Offset: 0x009020F7
		// (set) Token: 0x06017C1F RID: 97311 RVA: 0x00903EFF File Offset: 0x009020FF
		public virtual string ListItemSeparatorTemplateName { get; set; }

		// Token: 0x06017C20 RID: 97312 RVA: 0x00903F08 File Offset: 0x00902108
		internal void InstantiateItemSeparator()
		{
			SPMobileUtility.InstantiateSeparatorTemplate(this.ListItemSeparatorTemplateName, this.Controls, true);
		}

		// Token: 0x06017C21 RID: 97313 RVA: 0x00903F1C File Offset: 0x0090211C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			this.Controls.Clear();
			bool flag = false;
			foreach (object obj in this.QueryListItems())
			{
				SPListItem splistItem = (SPListItem)obj;
				if (this.AllowView(splistItem))
				{
					if (flag)
					{
						this.InstantiateItemSeparator();
					}
					else
					{
						flag = true;
					}
					this.TemplateName = this.DefaultTemplateName;
					SPMobileTemplateContainer spmobileTemplateContainer = new SPMobileTemplateContainer();
					spmobileTemplateContainer.Item = splistItem;
					this.Template.InstantiateIn(spmobileTemplateContainer);
					this.Controls.Add(spmobileTemplateContainer);
				}
			}
			if (!flag)
			{
				string filterFieldQueryString = SPMobileUtility.GetFilterFieldQueryString();
				if (!string.IsNullOrEmpty(filterFieldQueryString))
				{
					this.Controls.Add(new Label
					{
						Text = SPResource.GetString("MobileNoItemWithFilterText", new object[0])
					});
				}
			}
		}

		// Token: 0x17007295 RID: 29333
		// (get) Token: 0x06017C22 RID: 97314 RVA: 0x00904008 File Offset: 0x00902208
		protected int RowLimit
		{
			get
			{
				return SPMobileUtility.GetRowLimit(this.Web);
			}
		}

		// Token: 0x17007296 RID: 29334
		// (get) Token: 0x06017C23 RID: 97315 RVA: 0x00904015 File Offset: 0x00902215
		// (set) Token: 0x06017C24 RID: 97316 RVA: 0x0090403E File Offset: 0x0090223E
		public virtual string QueryString
		{
			get
			{
				if (string.IsNullOrEmpty(this.m_QueryString) && this.View != null)
				{
					return this.View.Query;
				}
				return this.m_QueryString;
			}
			set
			{
				this.m_QueryString = value;
			}
		}

		// Token: 0x06017C25 RID: 97317 RVA: 0x00904047 File Offset: 0x00902247
		protected virtual SPListItemCollection QueryListItems()
		{
			return this.List.GetItems(this.ListItemQuery);
		}

		// Token: 0x17007297 RID: 29335
		// (get) Token: 0x06017C26 RID: 97318 RVA: 0x0090405C File Offset: 0x0090225C
		internal virtual SPQuery ListItemQuery
		{
			get
			{
				SPQuery spquery = new SPQuery(this.View);
				spquery.RowLimit = (uint)this.RowLimit;
				if (this.List.RootFolderUrl != this.MobileContext.CurrentFolderUrl)
				{
					spquery.Folder = this.MobileContext.CurrentFolder;
				}
				string filterFieldQueryString = SPMobileUtility.GetFilterFieldQueryString();
				string text = SPMobileUtility.GetFilterValueQueryString();
				if (!string.IsNullOrEmpty(filterFieldQueryString) && !string.IsNullOrEmpty(text))
				{
					SPField fieldByInternalName = this.List.Fields.GetFieldByInternalName(filterFieldQueryString, false);
					if (fieldByInternalName is SPFieldBoolean)
					{
						if (SPUtility.StsCompareStrings(text, SPResource.GetString("Yes", new object[0])))
						{
							text = "1";
						}
						else if (SPUtility.StsCompareStrings(text, SPResource.GetString("No", new object[0])))
						{
							text = "0";
						}
					}
					string text2 = spquery.Query;
					string text3 = ((fieldByInternalName is SPFieldMultiLineText) ? "Note" : "Text");
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Append("<Contains>");
					stringBuilder.Append("<FieldRef Name='" + SPHttpUtility.HtmlEncode(filterFieldQueryString) + "'/>");
					stringBuilder.Append(string.Concat(new string[]
					{
						"<Value Type='",
						text3,
						"'>",
						SPHttpUtility.HtmlEncode(text),
						"</Value>"
					}));
					stringBuilder.Append("</Contains>");
					string text4 = "<Where>";
					string text5 = "</Where>";
					if (text2.IndexOf(text4, StringComparison.Ordinal) == -1)
					{
						text2 = text4 + stringBuilder.ToString() + text5 + text2;
					}
					else
					{
						string text6 = text2.Replace(text4, "<Where><And>" + stringBuilder.ToString());
						text2 = text6.Replace(text5, "</And></Where>");
					}
					spquery.Query = text2;
				}
				return spquery;
			}
		}

		// Token: 0x0400F2DE RID: 62174
		private string m_QueryString = string.Empty;
	}
}
