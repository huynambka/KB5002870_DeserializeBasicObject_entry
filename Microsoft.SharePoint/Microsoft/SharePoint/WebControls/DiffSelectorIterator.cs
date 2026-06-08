using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020023F7 RID: 9207
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class DiffSelectorIterator : FormComponent
	{
		// Token: 0x17006C5D RID: 27741
		// (get) Token: 0x060169B0 RID: 92592 RVA: 0x008A4163 File Offset: 0x008A2363
		// (set) Token: 0x060169B1 RID: 92593 RVA: 0x008A416B File Offset: 0x008A236B
		public string DiffPageUrl
		{
			get
			{
				return this.m_DiffPageUrl;
			}
			set
			{
				this.m_DiffPageUrl = value;
			}
		}

		// Token: 0x17006C5E RID: 27742
		// (get) Token: 0x060169B2 RID: 92594 RVA: 0x008A4174 File Offset: 0x008A2374
		protected override string DefaultTemplateName
		{
			get
			{
				if (this.Version > 3)
				{
					return "DiffSelectorIterator";
				}
				return "DiffSelectorIteratorV3";
			}
		}

		// Token: 0x060169B3 RID: 92595 RVA: 0x008A418C File Offset: 0x008A238C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			this.Controls.Clear();
			if (this.ControlTemplate == null)
			{
				throw new ArgumentException(SPResource.GetString("MissingControlTemplate", new object[0]));
			}
			SPContext renderContext = base.RenderContext;
			if (renderContext.List == null)
			{
				throw new SPException(SPResource.GetString("ListGone", new object[0]));
			}
			if (this.ListItem.ID == 0)
			{
				throw new SPException(SPResource.GetString("ItemGone", new object[0]));
			}
			int? num = SPRequestParameterUtility.TryGetValue<int?>(renderContext.HttpRequestContext.Request, "VersionNo");
			int num2 = -1;
			if (num != null)
			{
				num2 = num.Value;
			}
			if (num2 < 0 && this.ListItem != null)
			{
				num2 = (int)this.ListItem["_UIVersion"];
			}
			StringBuilder stringBuilder = new StringBuilder(renderContext.Web.Url);
			stringBuilder.Append(this.DiffPageUrl);
			stringBuilder.Append("?List=");
			stringBuilder.Append(renderContext.ListId.ToString("B", CultureInfo.InvariantCulture));
			stringBuilder.Append("&ID=");
			stringBuilder.Append(renderContext.ItemId.ToString(CultureInfo.InvariantCulture));
			stringBuilder.Append("&ComparedVersionNo=");
			string text = stringBuilder.ToString();
			SPListItemVersionCollection versions = renderContext.ListItem.Versions;
			string text2 = null;
			int num3 = -1;
			int num4 = -1;
			TemplateContainer templateContainer = new TemplateContainer();
			templateContainer.TemplateName = ((this.Version <= 3) ? "DiffSelectorDropdownListV3" : "DiffSelectorDropdownList");
			this.listOfAvailableVersionToCompare = SPDiffUtility.FindChildControlByIdRecursive(templateContainer, "VersionDiffDropDownList") as DropDownList;
			if (this.listOfAvailableVersionToCompare == null)
			{
				throw new SPException(SPResource.GetString("InvalidControlTemplate", new object[] { "VersionDiffDropDownList" }));
			}
			string text3 = SPRequestParameterUtility.TryGetValueCheckType<int>(renderContext.HttpRequestContext.Request, "ComparedVersionNo");
			TemplateContainer templateContainer2;
			HyperLink hyperLink;
			foreach (object obj in versions)
			{
				SPListItemVersion splistItemVersion = (SPListItemVersion)obj;
				DateTime dateTime = (DateTime)splistItemVersion["Modified"];
				string text4 = SPFieldDateTime.GetFieldValueAsText(dateTime, renderContext.Web, SPDateFormat.DateTime);
				num3 = splistItemVersion.VersionId;
				text4 = "<span>" + SPHttpUtility.HtmlEncode(splistItemVersion.VersionLabel) + "</span> " + SPHttpUtility.HtmlEncode(text4);
				if (num4 == -1)
				{
					num4 = num3;
					text2 = text4;
				}
				else
				{
					templateContainer2 = new TemplateContainer();
					this.Controls.Add(templateContainer2);
					this.ControlTemplate.InstantiateIn(templateContainer2);
					hyperLink = (HyperLink)templateContainer2.FindControl("DiffVersion");
					if (hyperLink != null)
					{
						StringBuilder stringBuilder2 = new StringBuilder(text);
						stringBuilder2.Append(num3.ToString(CultureInfo.InvariantCulture));
						stringBuilder2.Append("&VersionNo=");
						stringBuilder2.Append(num4.ToString(CultureInfo.InvariantCulture));
						hyperLink.NavigateUrl = SPHttpUtility.UrlPathEncodeEx(stringBuilder2.ToString(), true);
						if (num4 == num2)
						{
							hyperLink.CssClass = "static menu-item selected";
							text2 = text2 + "<label class=\"ms-hidden\">" + SPResource.GetString("CurrentlySelected", new object[0]) + "</label>";
							this.Controls.Add(templateContainer);
						}
						if (num3 < num2)
						{
							stringBuilder2 = new StringBuilder(text);
							stringBuilder2.Append(num3);
							stringBuilder2.Append("&VersionNo=");
							stringBuilder2.Append(num2);
							this.listOfAvailableVersionToCompare.Items.Add(new ListItem(SPHttpUtility.NoEncode(splistItemVersion.VersionLabel), SPHttpUtility.UrlPathEncodeEx(stringBuilder2.ToString(), true)));
							if (!string.IsNullOrEmpty(text3) && text3.Equals(num3.ToString(CultureInfo.InvariantCulture)))
							{
								this.listOfAvailableVersionToCompare.SelectedIndex = this.listOfAvailableVersionToCompare.Items.Count - 1;
							}
						}
						hyperLink.Text = SPHttpUtility.NoEncode(text2);
					}
					num4 = num3;
					text2 = text4;
				}
			}
			this.listOfAvailableVersionToCompare.SelectedIndexChanged += this.listOfAvailableVersionToCompare_SelectedIndexChanged;
			this.listOfAvailableVersionToCompare.AutoPostBack = true;
			templateContainer2 = new TemplateContainer();
			this.Controls.Add(templateContainer2);
			this.ControlTemplate.InstantiateIn(templateContainer2);
			hyperLink = (HyperLink)templateContainer2.FindControl("DiffVersion");
			if (hyperLink != null)
			{
				StringBuilder stringBuilder3 = new StringBuilder(text);
				stringBuilder3.Append(num3.ToString(CultureInfo.InvariantCulture));
				stringBuilder3.Append("&VersionNo=");
				stringBuilder3.Append(num4.ToString(CultureInfo.InvariantCulture));
				hyperLink.NavigateUrl = SPHttpUtility.UrlPathEncodeEx(stringBuilder3.ToString(), true);
				if (num4 == num2)
				{
					hyperLink.CssClass = "static menu-item selected";
					text2 = text2 + "<label class=\"ms-hidden\">" + SPResource.GetString("CurrentlySelected", new object[0]) + "</label>";
				}
				hyperLink.Text = SPHttpUtility.NoEncode(text2);
			}
		}

		// Token: 0x060169B4 RID: 92596 RVA: 0x008A469C File Offset: 0x008A289C
		private void listOfAvailableVersionToCompare_SelectedIndexChanged(object sender, EventArgs e)
		{
			SPUtility.Redirect(this.listOfAvailableVersionToCompare.SelectedValue, SPRedirectFlags.DoNotEncodeUrl, this.Context);
		}

		// Token: 0x0400E7C8 RID: 59336
		private string m_DiffPageUrl = "/" + SPUtility.ContextLayoutsFolder + "/VersionDiff.aspx";

		// Token: 0x0400E7C9 RID: 59337
		private DropDownList listOfAvailableVersionToCompare;
	}
}
