using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x02002577 RID: 9591
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileSimpleViewItemFieldIterator : SPMobileItemFieldIterator
	{
		// Token: 0x170070BA RID: 28858
		// (get) Token: 0x060177DF RID: 96223 RVA: 0x008F33AF File Offset: 0x008F15AF
		public override string DefaultTemplateName
		{
			get
			{
				return "Adv_MobileSimpleViewItemFieldIterator";
			}
		}

		// Token: 0x060177E0 RID: 96224 RVA: 0x008F33B8 File Offset: 0x008F15B8
		protected override void CreateChildControlsForListView()
		{
			if (this.View == null)
			{
				return;
			}
			string mobileSimpleViewField = this.View.MobileSimpleViewField;
			if (!string.IsNullOrEmpty(mobileSimpleViewField))
			{
				SPField spfield = this.List.Fields.GetFieldByInternalName(mobileSimpleViewField, false);
				if (spfield != null)
				{
					base.InstantiateFormField(spfield);
				}
			}
			foreach (object obj in this.View.ViewFields)
			{
				string text = (string)obj;
				SPField spfield = this.List.Fields.GetFieldByInternalName(text, false);
				if (!SPMobileUtility.IsViewFieldExcluded(spfield) && spfield != null)
				{
					base.InstantiateFormField(spfield);
				}
			}
			base.IsCustomizedRender = true;
		}

		// Token: 0x060177E1 RID: 96225 RVA: 0x008F347C File Offset: 0x008F167C
		internal string GetFieldValueAsText(SPField field)
		{
			if (field == null)
			{
				return string.Empty;
			}
			object obj = this.ListItem[field.InternalName];
			return field.GetFieldValueAsText(obj);
		}

		// Token: 0x060177E2 RID: 96226 RVA: 0x008F34AC File Offset: 0x008F16AC
		internal SPMobileStripLink GetNavigationLink(string text, string url)
		{
			return new SPMobileStripLink
			{
				Text = text,
				NavigateUrl = url
			};
		}

		// Token: 0x170070BB RID: 28859
		// (get) Token: 0x060177E3 RID: 96227 RVA: 0x008F34D0 File Offset: 0x008F16D0
		internal SPField LinkTitleField
		{
			get
			{
				if (this.m_linkTitleField == null && this.View != null)
				{
					string text = string.Empty;
					if (this.View.ViewFields.Exists("LinkTitle"))
					{
						text = "LinkTitle";
					}
					else if (this.View.ViewFields.Exists("LinkTitleNoMenu"))
					{
						text = "LinkTitleNoMenu";
					}
					if (!string.IsNullOrEmpty(text))
					{
						this.m_linkTitleField = this.List.Fields.GetFieldByInternalName(text);
					}
				}
				return this.m_linkTitleField;
			}
		}

		// Token: 0x060177E4 RID: 96228 RVA: 0x008F3554 File Offset: 0x008F1754
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter writer)
		{
			if (!base.IsCustomizedRender)
			{
				base.Render(writer);
				return;
			}
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "mb-list-item");
			writer.AddAttribute(HtmlTextWriterAttribute.Id, Convert.ToString(this.ItemId, CultureInfo.CurrentCulture));
			writer.RenderBeginTag(HtmlTextWriterTag.Table);
			writer.RenderBeginTag(HtmlTextWriterTag.Tr);
			string text = "Field_Name";
			HyperLink hyperLink = SPMobileUtility.FindFieldControl(text, this.Controls) as HyperLink;
			if (hyperLink == null)
			{
				hyperLink = SPMobileUtility.FindFieldControl("Field", this.Controls) as HyperLink;
			}
			if (hyperLink != null)
			{
				string text2 = SPMobileUtility.EncodePathAndQueryStrings(hyperLink.NavigateUrl);
				if (!string.IsNullOrEmpty(hyperLink.ImageUrl))
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Class, "mb-list-icon-td");
					writer.RenderBeginTag(HtmlTextWriterTag.Td);
					writer.AddAttribute(HtmlTextWriterAttribute.Href, text2);
					writer.RenderBeginTag(HtmlTextWriterTag.A);
					writer.AddAttribute(HtmlTextWriterAttribute.Src, SPHttpUtility.HtmlEncode(hyperLink.ImageUrl));
					writer.AddAttribute(HtmlTextWriterAttribute.Class, "mb-list-icon");
					writer.RenderBeginTag(HtmlTextWriterTag.Img);
					writer.RenderEndTag();
					writer.RenderEndTag();
					writer.RenderEndTag();
				}
				else
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Class, "mb-list-empty-td");
					writer.RenderBeginTag(HtmlTextWriterTag.Td);
					writer.RenderEndTag();
				}
				writer.AddAttribute(HtmlTextWriterAttribute.Class, "mb-list-strip");
				writer.RenderBeginTag(HtmlTextWriterTag.Td);
				writer.AddAttribute(HtmlTextWriterAttribute.Href, text2);
				writer.RenderBeginTag(HtmlTextWriterTag.A);
				writer.AddAttribute(HtmlTextWriterAttribute.Class, "mb-list-1tier");
				writer.RenderBeginTag(HtmlTextWriterTag.Div);
				writer.Write(SPHttpUtility.HtmlEncode(hyperLink.Text));
				writer.RenderEndTag();
				this.RenderFileAttributes(writer);
				writer.RenderEndTag();
				writer.RenderEndTag();
			}
			writer.RenderEndTag();
			writer.RenderEndTag();
		}

		// Token: 0x060177E5 RID: 96229 RVA: 0x008F36E4 File Offset: 0x008F18E4
		private void RenderFileAttributes(HtmlTextWriter writer)
		{
			string text = "Field_Modified";
			HyperLink hyperLink = SPMobileUtility.FindFieldControl(text, this.Controls) as HyperLink;
			if (hyperLink == null)
			{
				return;
			}
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "mb-list-2tier");
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			writer.Write(SPHttpUtility.HtmlEncode(hyperLink.Text));
			text = "Field_Editor";
			hyperLink = SPMobileUtility.FindFieldControl(text, this.Controls) as HyperLink;
			if (hyperLink != null)
			{
				writer.Write(", ");
				writer.Write(SPHttpUtility.HtmlEncode(hyperLink.Text));
			}
			writer.RenderEndTag();
		}

		// Token: 0x0400F1FF RID: 61951
		private SPField m_linkTitleField;
	}
}
