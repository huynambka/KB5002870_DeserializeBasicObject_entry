using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileSimpleViewFolderFieldIterator : SPMobileSimpleViewItemFieldIterator
{
	public override string DefaultTemplateName => "Adv_MobileSimpleViewFolderFieldIterator";

	protected override void CreateChildControlsForListView()
	{
		SPField fieldByInternalName = List.Fields.GetFieldByInternalName("FileLeafRef", bThrowException: false);
		if (fieldByInternalName != null)
		{
			InstantiateFormField(fieldByInternalName);
			base.IsCustomizedRender = true;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		if (!base.IsCustomizedRender)
		{
			base.Render(writer);
			return;
		}
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "mb-list-item");
		writer.AddAttribute(HtmlTextWriterAttribute.Id, Convert.ToString(ItemId, CultureInfo.CurrentCulture));
		writer.RenderBeginTag(HtmlTextWriterTag.Table);
		writer.RenderBeginTag(HtmlTextWriterTag.Tr);
		HyperLink hyperLink = null;
		string id = "Field_Name";
		if (SPMobileUtility.FindFieldControl(id, Controls) is HyperLink hyperLink2)
		{
			SPMobilePageViewMode viewMode = (SPMobilePageViewMode)SPMobileUtility.GetViewMode();
			string value = SPMobileUtility.EncodePathAndQueryStrings(hyperLink2.NavigateUrl);
			if (viewMode == SPMobilePageViewMode.Simple)
			{
				if (!string.IsNullOrEmpty(hyperLink2.ImageUrl))
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Class, "mb-list-icon-td");
					writer.RenderBeginTag(HtmlTextWriterTag.Td);
					writer.AddAttribute(HtmlTextWriterAttribute.Href, value);
					writer.RenderBeginTag(HtmlTextWriterTag.A);
					writer.AddAttribute(HtmlTextWriterAttribute.Src, SPHttpUtility.HtmlEncode(hyperLink2.ImageUrl));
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
				id = List.ToString();
			}
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "mb-list-strip");
			writer.AddAttribute(HtmlTextWriterAttribute.Width, "100%");
			writer.RenderBeginTag(HtmlTextWriterTag.Td);
			writer.AddAttribute(HtmlTextWriterAttribute.Href, value);
			writer.RenderBeginTag(HtmlTextWriterTag.A);
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "mb-list-1tier");
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			writer.Write(SPHttpUtility.HtmlEncode(hyperLink2.Text));
			writer.RenderEndTag();
			writer.RenderEndTag();
			writer.RenderEndTag();
			if (viewMode == SPMobilePageViewMode.Detail)
			{
				if (!string.IsNullOrEmpty(hyperLink2.ImageUrl))
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Class, "mb-list-icon-td");
					writer.RenderBeginTag(HtmlTextWriterTag.Td);
					writer.AddAttribute(HtmlTextWriterAttribute.Href, value);
					writer.RenderBeginTag(HtmlTextWriterTag.A);
					writer.AddAttribute(HtmlTextWriterAttribute.Src, SPHttpUtility.HtmlEncode(hyperLink2.ImageUrl));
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
				id = List.ToString();
			}
		}
		writer.RenderEndTag();
		writer.RenderEndTag();
	}
}
