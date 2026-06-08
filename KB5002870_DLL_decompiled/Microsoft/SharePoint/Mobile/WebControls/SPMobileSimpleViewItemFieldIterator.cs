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
public class SPMobileSimpleViewItemFieldIterator : SPMobileItemFieldIterator
{
	private SPField m_linkTitleField;

	public override string DefaultTemplateName => "Adv_MobileSimpleViewItemFieldIterator";

	internal SPField LinkTitleField
	{
		get
		{
			if (m_linkTitleField == null && View != null)
			{
				string text = string.Empty;
				if (View.ViewFields.Exists("LinkTitle"))
				{
					text = "LinkTitle";
				}
				else if (View.ViewFields.Exists("LinkTitleNoMenu"))
				{
					text = "LinkTitleNoMenu";
				}
				if (!string.IsNullOrEmpty(text))
				{
					m_linkTitleField = List.Fields.GetFieldByInternalName(text);
				}
			}
			return m_linkTitleField;
		}
	}

	protected override void CreateChildControlsForListView()
	{
		if (View == null)
		{
			return;
		}
		SPField sPField = null;
		string mobileSimpleViewField = View.MobileSimpleViewField;
		if (!string.IsNullOrEmpty(mobileSimpleViewField))
		{
			sPField = List.Fields.GetFieldByInternalName(mobileSimpleViewField, bThrowException: false);
			if (sPField != null)
			{
				InstantiateFormField(sPField);
			}
		}
		foreach (string viewField in View.ViewFields)
		{
			sPField = List.Fields.GetFieldByInternalName(viewField, bThrowException: false);
			if (!SPMobileUtility.IsViewFieldExcluded(sPField) && sPField != null)
			{
				InstantiateFormField(sPField);
			}
		}
		base.IsCustomizedRender = true;
	}

	internal string GetFieldValueAsText(SPField field)
	{
		if (field == null)
		{
			return string.Empty;
		}
		object value = ListItem[field.InternalName];
		return field.GetFieldValueAsText(value);
	}

	internal SPMobileStripLink GetNavigationLink(string text, string url)
	{
		SPMobileStripLink sPMobileStripLink = new SPMobileStripLink();
		sPMobileStripLink.Text = text;
		sPMobileStripLink.NavigateUrl = url;
		return sPMobileStripLink;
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
		hyperLink = SPMobileUtility.FindFieldControl(id, Controls) as HyperLink;
		if (hyperLink == null)
		{
			hyperLink = SPMobileUtility.FindFieldControl("Field", Controls) as HyperLink;
		}
		if (hyperLink != null)
		{
			string value = SPMobileUtility.EncodePathAndQueryStrings(hyperLink.NavigateUrl);
			if (!string.IsNullOrEmpty(hyperLink.ImageUrl))
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Class, "mb-list-icon-td");
				writer.RenderBeginTag(HtmlTextWriterTag.Td);
				writer.AddAttribute(HtmlTextWriterAttribute.Href, value);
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
			writer.AddAttribute(HtmlTextWriterAttribute.Href, value);
			writer.RenderBeginTag(HtmlTextWriterTag.A);
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "mb-list-1tier");
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			writer.Write(SPHttpUtility.HtmlEncode(hyperLink.Text));
			writer.RenderEndTag();
			RenderFileAttributes(writer);
			writer.RenderEndTag();
			writer.RenderEndTag();
		}
		writer.RenderEndTag();
		writer.RenderEndTag();
	}

	private void RenderFileAttributes(HtmlTextWriter writer)
	{
		HyperLink hyperLink = null;
		string id = "Field_Modified";
		if (SPMobileUtility.FindFieldControl(id, Controls) is HyperLink hyperLink2)
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "mb-list-2tier");
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			writer.Write(SPHttpUtility.HtmlEncode(hyperLink2.Text));
			hyperLink = null;
			id = "Field_Editor";
			if (SPMobileUtility.FindFieldControl(id, Controls) is HyperLink hyperLink3)
			{
				writer.Write(", ");
				writer.Write(SPHttpUtility.HtmlEncode(hyperLink3.Text));
			}
			writer.RenderEndTag();
		}
	}
}
