using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Translation.CodeBehind;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class SiteTranslatableColumns : LayoutsPageBase
{
	private const string AlphabeticParameter = "Alphabetic";

	private const string FieldFormPrefix = "field_";

	private const string ReturnUrl = "settings.aspx";

	protected DropDownList groupFilter;

	protected Label groupFilterLabel;

	protected Literal tableLiteral;

	protected ScriptBlock errorMessageBlob;

	protected HyperLink idSortAlphabeticBTN;

	protected HyperLink idSortGroupsBTN;

	private string allColumnsGroup;

	private Dictionary<SPField, bool> fieldsTranslationStatus;

	private List<SPField> sortedFields;

	private List<string> groups;

	private string AllColumnsGroup
	{
		get
		{
			if (allColumnsGroup == null)
			{
				allColumnsGroup = SPResource.GetString(CultureInfo.CurrentUICulture, "AllColumnsGroup", new object[0]);
			}
			return allColumnsGroup;
		}
	}

	private bool ShowGroups => string.IsNullOrEmpty(((Page)this).Request.QueryString["Alphabetic"]);

	private TranslatableColumnsStorage Storage { get; set; }

	private Dictionary<SPField, bool> IsFieldTranslatable
	{
		get
		{
			if (fieldsTranslationStatus == null)
			{
				fieldsTranslationStatus = Storage.GetSiteFieldsInfo();
			}
			return fieldsTranslationStatus;
		}
		set
		{
			fieldsTranslationStatus = value;
			sortedFields = null;
			groups = null;
		}
	}

	private List<SPField> SortedFields
	{
		get
		{
			if (sortedFields == null)
			{
				sortedFields = IsFieldTranslatable.Keys.ToList();
				if (ShowGroups)
				{
					sortedFields.Sort(delegate(SPField f1, SPField f2)
					{
						int num = string.Compare(f1.Group, f2.Group, StringComparison.CurrentCulture);
						return (num != 0) ? num : string.Compare(f1.Title, f2.Title, StringComparison.CurrentCulture);
					});
				}
				else
				{
					sortedFields.Sort((SPField f1, SPField f2) => string.Compare(f1.Title, f2.Title, StringComparison.CurrentCulture));
				}
			}
			return sortedFields;
		}
	}

	private List<string> SortedGroupList
	{
		get
		{
			if (groups == null && ShowGroups)
			{
				groups = new List<string>();
				foreach (SPField key in IsFieldTranslatable.Keys)
				{
					string text = key.Group;
					if (text == "_Hidden")
					{
						text = TranslationResources.GetString("TranslatableColumnsHiddenGroupName");
					}
					if (!groups.Contains(text))
					{
						groups.Add(text);
					}
				}
				groups.Sort(StringComparer.CurrentCulture);
				groups.Insert(0, AllColumnsGroup);
			}
			return groups;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		CommonUtilities.ConfirmNotNull((object)SPContext.Current, "SPContext.Current");
		CommonUtilities.ConfirmNotNull((object)SPContext.Current.Site, "SPContext.Current.Site");
		((SPSecurableObject)SPContext.Current.Site.RootWeb).CheckPermissions((SPBasePermissions)1082392576);
		TranslatableSite translatableSite = TranslatableSite.GetTranslatableSite(SPContext.Current.Site);
		Storage = TranslatableColumnsStorage.Create(translatableSite);
		if (((Control)(object)this).Page.IsPostBack)
		{
			return;
		}
		DropDownList dropDownList = groupFilter;
		bool visible = (groupFilterLabel.Visible = ShowGroups);
		dropDownList.Visible = visible;
		idSortAlphabeticBTN.Enabled = ShowGroups;
		idSortGroupsBTN.Enabled = !ShowGroups;
		if (!ShowGroups)
		{
			return;
		}
		foreach (string sortedGroup in SortedGroupList)
		{
			groupFilter.Items.Add(sortedGroup);
		}
	}

	private string RenderTable()
	{
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = ShowGroups && string.Compare(AllColumnsGroup, groupFilter.SelectedValue, StringComparison.CurrentCulture) != 0;
		foreach (SPField sortedField in SortedFields)
		{
			string text = sortedField.Group;
			if (text == "_Hidden")
			{
				text = TranslationResources.GetString("TranslatableColumnsHiddenGroupName");
			}
			if (!flag || string.Compare(groupFilter.SelectedValue, text, StringComparison.CurrentCulture) == 0)
			{
				stringBuilder.Append("<tr>");
				stringBuilder.Append("<td class='ms-cellstyle ms-vb2'>&#160;&#160;&#160;");
				stringBuilder.Append("<input type=\"checkbox\" name=\"");
				stringBuilder.Append("field_");
				stringBuilder.Append(SPHttpUtility.HtmlEncode(sortedField.Id));
				stringBuilder.Append('"');
				if (IsFieldTranslatable[sortedField])
				{
					stringBuilder.Append(" checked=\"checked\"");
				}
				stringBuilder.AppendFormat(" title=\"{0}\"", SPHttpUtility.HtmlEncode(sortedField.Title));
				stringBuilder.Append("/></td>");
				stringBuilder.Append("<td class='ms-cellstyle ms-vb2'>");
				stringBuilder.Append(SPHttpUtility.HtmlEncode(sortedField.Title));
				stringBuilder.Append("</td>");
				stringBuilder.Append("<td class='ms-cellstyle ms-vb2'>");
				stringBuilder.Append(SPHttpUtility.HtmlEncode(text));
				stringBuilder.Append("</td>");
				stringBuilder.Append("</tr>");
			}
		}
		return stringBuilder.ToString();
	}

	protected override void OnPreRender(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnPreRender(e);
		tableLiteral.Text = RenderTable();
	}

	protected void ButtonConfirmClicked(object sender, EventArgs e)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		if (!SPUtility.ValidateFormDigest())
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "PageSecurityValidationFailed", new object[0]));
		}
		SPFieldCollection availableFields = SPContext.Current.Site.RootWeb.AvailableFields;
		List<SPField> list = new List<SPField>();
		foreach (string item in ((Page)this).Request.Form)
		{
			if (item.StartsWith("field_", StringComparison.Ordinal))
			{
				string input = item.Substring("field_".Length);
				Guid empty = Guid.Empty;
				try
				{
					empty = Guid.Parse(input);
				}
				catch (FormatException)
				{
					continue;
				}
				if (availableFields.Contains(empty))
				{
					list.Add(availableFields[empty]);
				}
			}
		}
		if (ShowGroups && string.Compare(AllColumnsGroup, groupFilter.SelectedValue, StringComparison.CurrentCulture) != 0)
		{
			foreach (KeyValuePair<SPField, bool> item2 in IsFieldTranslatable)
			{
				if (string.Compare(item2.Key.Group, groupFilter.SelectedValue, StringComparison.CurrentCulture) != 0 && item2.Value)
				{
					list.Add(item2.Key);
				}
			}
		}
		try
		{
			Storage.SetSiteFields(list);
			Storage.Update();
			IsFieldTranslatable = null;
		}
		catch (ArgumentException)
		{
			IsFieldTranslatable = Storage.GetSiteFieldsInfo();
			foreach (SPField key in IsFieldTranslatable.Keys)
			{
				IsFieldTranslatable[key] = false;
			}
			foreach (SPField item3 in list)
			{
				if (IsFieldTranslatable.ContainsKey(item3))
				{
					IsFieldTranslatable[item3] = true;
				}
			}
			((Control)(object)errorMessageBlob).Visible = true;
		}
	}

	protected void ButtonCancelClick(object sender, EventArgs e)
	{
		SPUtility.Redirect("settings.aspx", (SPRedirectFlags)5, ((Control)(object)this).Context);
	}
}
