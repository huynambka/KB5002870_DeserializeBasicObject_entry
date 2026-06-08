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
	// Token: 0x0200257B RID: 9595
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPMobileSimpleViewFolderFieldIterator : SPMobileSimpleViewItemFieldIterator
	{
		// Token: 0x170070C1 RID: 28865
		// (get) Token: 0x060177F3 RID: 96243 RVA: 0x008F3BBA File Offset: 0x008F1DBA
		public override string DefaultTemplateName
		{
			get
			{
				return "Adv_MobileSimpleViewFolderFieldIterator";
			}
		}

		// Token: 0x060177F4 RID: 96244 RVA: 0x008F3BC4 File Offset: 0x008F1DC4
		protected override void CreateChildControlsForListView()
		{
			SPField fieldByInternalName = this.List.Fields.GetFieldByInternalName("FileLeafRef", false);
			if (fieldByInternalName != null)
			{
				base.InstantiateFormField(fieldByInternalName);
				base.IsCustomizedRender = true;
			}
		}

		// Token: 0x060177F5 RID: 96245 RVA: 0x008F3BFC File Offset: 0x008F1DFC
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
			if (hyperLink != null)
			{
				SPMobilePageViewMode viewMode = (SPMobilePageViewMode)SPMobileUtility.GetViewMode();
				string text2 = SPMobileUtility.EncodePathAndQueryStrings(hyperLink.NavigateUrl);
				if (viewMode == SPMobilePageViewMode.Simple)
				{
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
					text = this.List.ToString();
				}
				writer.AddAttribute(HtmlTextWriterAttribute.Class, "mb-list-strip");
				writer.AddAttribute(HtmlTextWriterAttribute.Width, "100%");
				writer.RenderBeginTag(HtmlTextWriterTag.Td);
				writer.AddAttribute(HtmlTextWriterAttribute.Href, text2);
				writer.RenderBeginTag(HtmlTextWriterTag.A);
				writer.AddAttribute(HtmlTextWriterAttribute.Class, "mb-list-1tier");
				writer.RenderBeginTag(HtmlTextWriterTag.Div);
				writer.Write(SPHttpUtility.HtmlEncode(hyperLink.Text));
				writer.RenderEndTag();
				writer.RenderEndTag();
				writer.RenderEndTag();
				if (viewMode == SPMobilePageViewMode.Detail)
				{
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
					text = this.List.ToString();
				}
			}
			writer.RenderEndTag();
			writer.RenderEndTag();
		}
	}
}
