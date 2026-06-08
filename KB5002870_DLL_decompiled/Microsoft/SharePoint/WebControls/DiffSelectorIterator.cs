using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class DiffSelectorIterator : FormComponent
{
	private string m_DiffPageUrl = "/" + SPUtility.ContextLayoutsFolder + "/VersionDiff.aspx";

	private DropDownList listOfAvailableVersionToCompare;

	public string DiffPageUrl
	{
		get
		{
			return m_DiffPageUrl;
		}
		set
		{
			m_DiffPageUrl = value;
		}
	}

	protected override string DefaultTemplateName
	{
		get
		{
			if (Version > 3)
			{
				return "DiffSelectorIterator";
			}
			return "DiffSelectorIteratorV3";
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		Controls.Clear();
		if (ControlTemplate == null)
		{
			throw new ArgumentException(SPResource.GetString("MissingControlTemplate"));
		}
		SPContext renderContext = base.RenderContext;
		if (renderContext.List == null)
		{
			throw new SPException(SPResource.GetString("ListGone"));
		}
		if (ListItem.ID == 0)
		{
			throw new SPException(SPResource.GetString("ItemGone"));
		}
		int? num = SPRequestParameterUtility.TryGetValue<int?>(renderContext.HttpRequestContext.Request, "VersionNo");
		int num2 = -1;
		if (num.HasValue)
		{
			num2 = num.Value;
		}
		if (num2 < 0 && ListItem != null)
		{
			num2 = (int)ListItem["_UIVersion"];
		}
		StringBuilder stringBuilder = new StringBuilder(renderContext.Web.Url);
		stringBuilder.Append(DiffPageUrl);
		stringBuilder.Append("?List=");
		stringBuilder.Append(renderContext.ListId.ToString("B", CultureInfo.InvariantCulture));
		stringBuilder.Append("&ID=");
		stringBuilder.Append(renderContext.ItemId.ToString(CultureInfo.InvariantCulture));
		stringBuilder.Append("&ComparedVersionNo=");
		string value = stringBuilder.ToString();
		SPListItemVersionCollection versions = renderContext.ListItem.Versions;
		string text = null;
		string text2 = null;
		int num3 = -1;
		int num4 = -1;
		TemplateContainer templateContainer = new TemplateContainer();
		templateContainer.TemplateName = ((Version <= 3) ? "DiffSelectorDropdownListV3" : "DiffSelectorDropdownList");
		listOfAvailableVersionToCompare = SPDiffUtility.FindChildControlByIdRecursive(templateContainer, "VersionDiffDropDownList") as DropDownList;
		if (listOfAvailableVersionToCompare == null)
		{
			throw new SPException(SPResource.GetString("InvalidControlTemplate", "VersionDiffDropDownList"));
		}
		string text3 = SPRequestParameterUtility.TryGetValueCheckType<int>(renderContext.HttpRequestContext.Request, "ComparedVersionNo");
		TemplateContainer templateContainer2;
		HyperLink hyperLink;
		foreach (SPListItemVersion item in versions)
		{
			DateTime data = (DateTime)item["Modified"];
			text = SPFieldDateTime.GetFieldValueAsText(data, renderContext.Web, SPDateFormat.DateTime);
			num3 = item.VersionId;
			text = "<span>" + SPHttpUtility.HtmlEncode(item.VersionLabel) + "</span> " + SPHttpUtility.HtmlEncode(text);
			if (num4 == -1)
			{
				num4 = num3;
				text2 = text;
				continue;
			}
			templateContainer2 = new TemplateContainer();
			Controls.Add(templateContainer2);
			ControlTemplate.InstantiateIn(templateContainer2);
			hyperLink = (HyperLink)templateContainer2.FindControl("DiffVersion");
			if (hyperLink != null)
			{
				StringBuilder stringBuilder2 = new StringBuilder(value);
				stringBuilder2.Append(num3.ToString(CultureInfo.InvariantCulture));
				stringBuilder2.Append("&VersionNo=");
				stringBuilder2.Append(num4.ToString(CultureInfo.InvariantCulture));
				hyperLink.NavigateUrl = SPHttpUtility.UrlPathEncodeEx(stringBuilder2.ToString(), allowHashParameter: true);
				if (num4 == num2)
				{
					hyperLink.CssClass = "static menu-item selected";
					text2 = text2 + "<label class=\"ms-hidden\">" + SPResource.GetString("CurrentlySelected") + "</label>";
					Controls.Add(templateContainer);
				}
				if (num3 < num2)
				{
					stringBuilder2 = new StringBuilder(value);
					stringBuilder2.Append(num3);
					stringBuilder2.Append("&VersionNo=");
					stringBuilder2.Append(num2);
					listOfAvailableVersionToCompare.Items.Add(new ListItem(SPHttpUtility.NoEncode(item.VersionLabel), SPHttpUtility.UrlPathEncodeEx(stringBuilder2.ToString(), allowHashParameter: true)));
					if (!string.IsNullOrEmpty(text3) && text3.Equals(num3.ToString(CultureInfo.InvariantCulture)))
					{
						listOfAvailableVersionToCompare.SelectedIndex = listOfAvailableVersionToCompare.Items.Count - 1;
					}
				}
				hyperLink.Text = SPHttpUtility.NoEncode(text2);
			}
			num4 = num3;
			text2 = text;
		}
		listOfAvailableVersionToCompare.SelectedIndexChanged += listOfAvailableVersionToCompare_SelectedIndexChanged;
		listOfAvailableVersionToCompare.AutoPostBack = true;
		templateContainer2 = new TemplateContainer();
		Controls.Add(templateContainer2);
		ControlTemplate.InstantiateIn(templateContainer2);
		hyperLink = (HyperLink)templateContainer2.FindControl("DiffVersion");
		if (hyperLink != null)
		{
			StringBuilder stringBuilder3 = new StringBuilder(value);
			stringBuilder3.Append(num3.ToString(CultureInfo.InvariantCulture));
			stringBuilder3.Append("&VersionNo=");
			stringBuilder3.Append(num4.ToString(CultureInfo.InvariantCulture));
			hyperLink.NavigateUrl = SPHttpUtility.UrlPathEncodeEx(stringBuilder3.ToString(), allowHashParameter: true);
			if (num4 == num2)
			{
				hyperLink.CssClass = "static menu-item selected";
				text2 = text2 + "<label class=\"ms-hidden\">" + SPResource.GetString("CurrentlySelected") + "</label>";
			}
			hyperLink.Text = SPHttpUtility.NoEncode(text2);
		}
	}

	private void listOfAvailableVersionToCompare_SelectedIndexChanged(object sender, EventArgs e)
	{
		SPUtility.Redirect(listOfAvailableVersionToCompare.SelectedValue, SPRedirectFlags.DoNotEncodeUrl, Context);
	}
}
