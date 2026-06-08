using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Translation.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public abstract class ListTranslatableColumnsControl : UserControl, IFormDelegateControlSource
{
	private const string SiteFieldFormPrefix = "sitefield_";

	private const string ListFieldFormPrefix = "listfield_";

	protected Literal siteLevelFieldsTableLiteral;

	protected Literal listLevelFieldsTableLiteral;

	protected CheckBox checkBoxSiteTranslatableColumnsInherit;

	protected ScriptBlock errorMessageBlob;

	private bool parseResultInitialized;

	private bool formParseResult;

	private TranslatableColumnsStorage Storage { get; set; }

	private TranslatableList TranslatableList { get; set; }

	private TranslatableSite TranslatableSite { get; set; }

	private ListTranslatableColumns ColumnState { get; set; }

	private bool IsInheritanceChangePostback { get; set; }

	private bool FormParseResult
	{
		get
		{
			if (!parseResultInitialized)
			{
				formParseResult = base.IsPostBack && ParseForm();
			}
			return formParseResult;
		}
		set
		{
			formParseResult = value;
			parseResultInitialized = true;
		}
	}

	protected bool HasChildColumns
	{
		get
		{
			if (ColumnState != null)
			{
				return ColumnState.ListColumnState.Count > 0;
			}
			return false;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		CommonUtilities.ConfirmNotNull((object)SPContext.Current, "SPContext.Current");
		CommonUtilities.ConfirmNotNull((object)SPContext.Current.Site, "SPContext.Current.Site");
		CommonUtilities.ConfirmNotNull((object)SPContext.Current.List, "SPContext.Current.List");
		((SPSecurableObject)SPContext.Current.Site.RootWeb).CheckPermissions((SPBasePermissions)264192);
		try
		{
			TranslatableSite = TranslatableSite.GetTranslatableSite(SPContext.Current.Site);
			TranslatableList = TranslatableList.GetTranslatableList(SPContext.Current.List);
			Storage = TranslatableColumnsStorage.Create(TranslatableSite);
			ColumnState = Storage.GetListFieldsInfo(TranslatableList);
		}
		catch (ArgumentException)
		{
			Visible = false;
		}
		IsInheritanceChangePostback = false;
	}

	public void OnFormInit(object objOfInterest)
	{
	}

	public void OnFormSave(object objOfInterest)
	{
		if (FormParseResult)
		{
			List<SPField> list = new List<SPField>();
			foreach (KeyValuePair<SPField, bool> item in ColumnState.ListColumnState)
			{
				if (item.Value)
				{
					list.Add(item.Key);
				}
			}
			if (!ColumnState.InheritSite)
			{
				foreach (KeyValuePair<SPField, bool> item2 in ColumnState.SiteColumnState)
				{
					if (item2.Value)
					{
						list.Add(item2.Key);
					}
				}
			}
			try
			{
				Storage.SetListFields(TranslatableList, ColumnState.InheritSite, list);
				Storage.Update();
				return;
			}
			catch (ArgumentException innerException)
			{
				MergeColumnState();
				FormParseResult = false;
				throw new InvalidOperationException(string.Empty, innerException);
			}
		}
		throw new InvalidOperationException(string.Empty);
	}

	private bool ParseForm()
	{
		bool flag = false;
		SPFieldCollection fields = SPContext.Current.List.Fields;
		foreach (SPField item in ColumnState.ListColumnState.Keys.ToList())
		{
			ColumnState.ListColumnState[item] = false;
		}
		ColumnState.InheritSite = checkBoxSiteTranslatableColumnsInherit.Checked;
		if (IsInheritanceChangePostback)
		{
			ColumnState.SiteColumnState = Storage.GetFilteredSiteFieldsInfo(TranslatableList);
		}
		else if (!ColumnState.InheritSite)
		{
			foreach (SPField item2 in ColumnState.SiteColumnState.Keys.ToList())
			{
				ColumnState.SiteColumnState[item2] = false;
			}
		}
		foreach (string item3 in base.Request.Form)
		{
			if (item3.StartsWith("listfield_", StringComparison.Ordinal))
			{
				string input = item3.Substring("listfield_".Length);
				Guid empty = Guid.Empty;
				try
				{
					empty = Guid.Parse(input);
				}
				catch (FormatException)
				{
					continue;
				}
				if (fields.Contains(empty) && ColumnState.ListColumnState.ContainsKey(fields[empty]))
				{
					ColumnState.ListColumnState[fields[empty]] = true;
				}
				else
				{
					flag = true;
				}
			}
			else if (!ColumnState.InheritSite && !IsInheritanceChangePostback && item3.StartsWith("sitefield_", StringComparison.Ordinal))
			{
				string input2 = item3.Substring("sitefield_".Length);
				Guid empty2 = Guid.Empty;
				try
				{
					empty2 = Guid.Parse(input2);
				}
				catch (FormatException)
				{
					continue;
				}
				if (fields.Contains(empty2) && ColumnState.SiteColumnState.ContainsKey(fields[empty2]))
				{
					ColumnState.SiteColumnState[fields[empty2]] = true;
				}
				else
				{
					flag = true;
				}
			}
		}
		return !flag;
	}

	private void MergeColumnState()
	{
		ListTranslatableColumns listFieldsInfo = Storage.GetListFieldsInfo(TranslatableList);
		foreach (SPField key in listFieldsInfo.ListColumnState.Keys)
		{
			if (ColumnState.ListColumnState.ContainsKey(key))
			{
				listFieldsInfo.ListColumnState[key] = ColumnState.ListColumnState[key];
			}
		}
		if (!ColumnState.InheritSite)
		{
			return;
		}
		listFieldsInfo.InheritSite = true;
		foreach (SPField key2 in listFieldsInfo.SiteColumnState.Keys)
		{
			if (ColumnState.SiteColumnState.ContainsKey(key2))
			{
				listFieldsInfo.SiteColumnState[key2] = ColumnState.SiteColumnState[key2];
			}
		}
	}

	private static string RenderSortedTable(Dictionary<SPField, bool> tableState, string controlPrefix, bool disableControls)
	{
		StringBuilder stringBuilder = new StringBuilder();
		List<SPField> list = tableState.Keys.ToList();
		list.Sort((SPField f1, SPField f2) => string.Compare(f1.Title, f2.Title, StringComparison.CurrentCulture));
		foreach (SPField item in list)
		{
			stringBuilder.Append("<tr>");
			stringBuilder.Append("<td class='ms-cellstyle ms-vb2'>&#160;&#160;&#160;");
			stringBuilder.Append("<input type=\"checkbox\" name=\"");
			stringBuilder.Append(controlPrefix);
			stringBuilder.Append(SPHttpUtility.HtmlEncode(item.Id));
			stringBuilder.Append('"');
			if (tableState[item])
			{
				stringBuilder.Append(" checked=\"checked\"");
			}
			if (disableControls)
			{
				stringBuilder.Append(" disabled=\"disabled\"");
			}
			stringBuilder.Append("/></td>");
			stringBuilder.Append("<td class='ms-cellstyle ms-vb2'>");
			if (disableControls)
			{
				stringBuilder.Append("<span disabled=\"disabled\">");
			}
			stringBuilder.Append(SPHttpUtility.HtmlEncode(item.Title));
			if (disableControls)
			{
				stringBuilder.Append("</span>");
			}
			stringBuilder.Append("</td>");
			stringBuilder.Append("<td class='ms-cellstyle ms-vb2'>");
			if (disableControls)
			{
				stringBuilder.Append("<span disabled=\"disabled\">");
			}
			stringBuilder.Append(SPHttpUtility.HtmlEncode(item.Group));
			if (disableControls)
			{
				stringBuilder.Append("</span>");
			}
			stringBuilder.Append("</td>");
			stringBuilder.Append("</tr>");
		}
		return stringBuilder.ToString();
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		((Control)(object)errorMessageBlob).Visible = base.IsPostBack && !FormParseResult;
		checkBoxSiteTranslatableColumnsInherit.Checked = ColumnState.InheritSite;
		siteLevelFieldsTableLiteral.Text = RenderSortedTable(ColumnState.SiteColumnState, "sitefield_", ColumnState.InheritSite);
		listLevelFieldsTableLiteral.Text = RenderSortedTable(ColumnState.ListColumnState, "listfield_", disableControls: false);
	}

	protected void OnInheritanceChanged(object sender, EventArgs e)
	{
		IsInheritanceChangePostback = true;
	}
}
