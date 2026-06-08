using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.Office.DocumentManagement.MetadataNavigation;
using Microsoft.Office.Server.Utilities;
using Microsoft.Office.Server.WebControls;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.DocumentManagement.Pages;

public class MetaNavPerNodePage : LayoutsPageBase
{
	protected SPList m_list;

	protected HyperLink hlPreviewDef;

	protected HyperLink hlEditView;

	protected HyperLink hlPreviewAvail;

	protected Literal PageTitleLiteral;

	protected Literal PageTitleLiteral2;

	protected Literal PageDescriptionLiteral;

	protected GroupedItemPicker Picker;

	protected SPHtmlSelect SelectResult;

	protected SPHtmlSelect SelectCandidate;

	protected RadioButton RadioInheritYes;

	protected InputFormRadioButton RadioInheritNo;

	protected HiddenField SettingsDirty;

	protected HiddenField IsListRoot;

	protected bool m_fRootNode;

	protected bool m_fInheritsFromRootNode;

	protected MetadataNavigationSettings m_mns;

	internal NodeViewSettings m_nvs;

	protected MetaDataNavTree TreeNav1;

	protected SPList List
	{
		get
		{
			if (m_list == null)
			{
				m_list = SPContext.Current.List;
			}
			return m_list;
		}
	}

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)2048;

	protected MetadataNavigationSettings Mns
	{
		get
		{
			if (m_mns == null)
			{
				m_mns = MetadataNavigationSettings.GetMetadataNavigationSettings(List);
			}
			return m_mns;
		}
	}

	private string SourceUrl
	{
		get
		{
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Expected O, but got Unknown
			string text = ((Control)(object)this).ViewState["Source"] as string;
			try
			{
				UriBuilder uriBuilder = new UriBuilder(text);
				Guid guid = Guid.Empty;
				foreach (SPView item in (SPBaseCollection)List.Views)
				{
					SPView val = item;
					if (string.Equals(UrlUtility.EnsureTrailingSlash(SPContext.Current.Web.ServerRelativeUrl) + val.Url, uriBuilder.Path, StringComparison.OrdinalIgnoreCase))
					{
						guid = val.ID;
					}
				}
				NodeViewSettings nodeViewSettings = Mns.LookupNodeSettingsRecursiveSlow(List, (Guid)((Control)(object)this).ViewState["SourceField"], (string)((Control)(object)this).ViewState["SourceNode"]);
				if (nodeViewSettings != null)
				{
					bool flag = !nodeViewSettings.ParentCollection.IsRootLocation;
					foreach (ConfiguredView item2 in nodeViewSettings)
					{
						if (item2.ViewId == guid)
						{
							flag = item2.Index < 0;
							break;
						}
					}
					if (flag)
					{
						SPView val2 = List.Views[nodeViewSettings.DefaultViewId];
						uriBuilder.Path = UrlUtility.EnsureTrailingSlash(SPContext.Current.Web.ServerRelativeUrl) + val2.Url;
						text = uriBuilder.Uri.ToString();
					}
				}
			}
			catch (Exception)
			{
			}
			return text;
		}
		set
		{
			((Control)(object)this).ViewState["Source"] = value;
			((Control)(object)this).ViewState["SourceField"] = TreeNav1.FieldId;
			((Control)(object)this).ViewState["SourceNode"] = TreeNav1.UniqueNodeId;
		}
	}

	protected override void OnInit(EventArgs args)
	{
		((UnsecuredLayoutsPageBase)this).OnInit(args);
		TreeNav1.PerLocationPageInit(fShowNonFolderNodes: true, null);
	}

	protected override void OnLoad(EventArgs args)
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		((LayoutsPageBase)this).OnLoad(args);
		try
		{
			_ = List;
		}
		catch
		{
			SPUtility.TransferToErrorPage(string.Format(CultureInfo.InvariantCulture, (string)((TemplateControl)this).GetGlobalResourceObject("dlcdm", "MetaNavPerNode_Error_Parameter_Format"), new object[1] { "List" }));
		}
		if (List != null && List.HasExternalDataSource)
		{
			throw new SPException((string)((TemplateControl)this).GetGlobalResourceObject("dlcdm", "MetaNavSettings_VirtualListError"));
		}
		if (!PerLocationViewManager.IsPlvSupportedOnList(List))
		{
			SPUtility.TransferToErrorPage((string)((TemplateControl)this).GetGlobalResourceObject("dlcdm", "MetaNavPerNode_Error_UnsupportedList"));
		}
		TreeNav1.PerLocationPageLoad();
		bool selectedNodeChanged = TreeNav1.SelectedNodeChanged;
		if (!((Control)(object)this).Page.IsPostBack)
		{
			SourceUrl = ((Page)this).Request.QueryString["Source"];
			ViewSettingsCollection viewSettingsCollection = Mns.LookupNodeSettingsCollection(TreeNav1.FieldId);
			if (viewSettingsCollection != null && viewSettingsCollection.IsFolderHierarchy && !string.IsNullOrEmpty(TreeNav1.UniqueNodeId))
			{
				Guid guid = new Guid(TreeNav1.UniqueNodeId);
				SPListItem itemByUniqueId = List.GetItemByUniqueId(guid);
				if (itemByUniqueId != null)
				{
					SPContentTypeId contentTypeId = itemByUniqueId.ContentTypeId;
					if (((SPContentTypeId)(ref contentTypeId)).IsChildOf(DlcContentTypeIds.DocumentSet))
					{
						SPUtility.TransferToErrorPage((string)((TemplateControl)this).GetGlobalResourceObject("dlcdm", "MetaNavPerNode_DocsetBlocked"));
					}
				}
			}
		}
		m_fRootNode = Guid.Empty.Equals(TreeNav1.FieldId);
		m_nvs = Mns.LookupNodeSettingsRecursiveSlow(List, TreeNav1.FieldId, TreeNav1.UniqueNodeId);
		m_fInheritsFromRootNode = m_nvs == null || m_nvs.ParentCollection.IsRootLocation;
		if (((Control)(object)this).Page.IsPostBack)
		{
			string text = ((Page)this).Request.Form["__EVENTTARGET"];
			string text2 = ((Page)this).Request.Form["__EVENTARGUMENT"];
			Guid guid2 = Guid.Empty;
			if (!string.IsNullOrEmpty(text2))
			{
				try
				{
					guid2 = new Guid(text2);
				}
				catch (FormatException)
				{
				}
			}
			if (!Guid.Empty.Equals(guid2))
			{
				switch (text)
				{
				case "SetAsDefaultView":
					SetAsDefaultView(guid2);
					break;
				case "AddToAllLocations":
					AddToAllLocations(guid2);
					break;
				}
			}
		}
		if (!((Control)(object)this).Page.IsPostBack || selectedNodeChanged)
		{
			NodeViewSettings nodeViewSettings = Mns.LookupNodeSettings(TreeNav1.FieldId, TreeNav1.UniqueNodeId);
			if (nodeViewSettings != null && nodeViewSettings.Count != 0)
			{
				RadioInheritYes.Checked = false;
				((CheckBox)(object)RadioInheritNo).Checked = true;
			}
			else
			{
				RadioInheritYes.InputAttributes["checked"] = string.Empty;
				((CheckBox)(object)RadioInheritNo).Checked = false;
			}
			if (RadioInheritYes.Checked)
			{
				RadioInheritYes.Checked = false;
				RadioInheritYes.InputAttributes["checked"] = string.Empty;
			}
			RadioInheritYes.InputAttributes["onclick"] = "OnRadioClick()";
			((CheckBox)(object)RadioInheritNo).InputAttributes["onclick"] = "OnRadioClick()";
			SettingsDirty.Value = string.Empty;
			MetadataNavigationHierarchy obj2 = (m_fRootNode ? null : Mns.FindConfiguredHierarchy(TreeNav1.FieldId));
			TreeNav1.SetSelectedPath(PerLocationViewManager.HumanReadablePath(List, obj2?.FieldId ?? Guid.Empty, TreeNav1.UniqueNodeId, '\b'.ToString()));
			if (m_fRootNode)
			{
				((CheckBox)(object)RadioInheritNo).Checked = true;
				((WebControl)(object)RadioInheritNo).Enabled = false;
				RadioInheritYes.Enabled = false;
			}
			else
			{
				RadioInheritYes.Enabled = true;
				((WebControl)(object)RadioInheritNo).Enabled = true;
			}
			PopulatePicker(fRepopulatePicker: false, Guid.Empty, Guid.Empty);
		}
		IsListRoot.Value = (m_fRootNode ? true.ToString(CultureInfo.InvariantCulture) : string.Empty);
	}

	private void EnsureRootNodeHasCustomizedSettings()
	{
		ViewSettingsCollection viewSettingsCollection = Mns.LookupNodeSettingsCollection(Guid.Empty);
		if (viewSettingsCollection.Count == 0)
		{
			SPView defaultView = List.DefaultView;
			ConfiguredView item = new ConfiguredView(defaultView, 0);
			NodeViewSettings nodeViewSettings = new NodeViewSettings(viewSettingsCollection, string.Empty, 0);
			nodeViewSettings.Add(item);
			viewSettingsCollection.Add(nodeViewSettings);
			MetadataNavigationSettings.SetMetadataNavigationSettings(List, Mns);
		}
	}

	private void PopulatePicker(bool fRepopulatePicker, Guid defaultViewId, Guid selectedViewId)
	{
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Expected O, but got Unknown
		SPViewCollection views = List.Views;
		Dictionary<Guid, int> dictionary = new Dictionary<Guid, int>();
		if (fRepopulatePicker)
		{
			if (!Guid.Empty.Equals(defaultViewId))
			{
				dictionary.Add(defaultViewId, dictionary.Count);
			}
			foreach (string selectedId in Picker.SelectedIds)
			{
				Guid key = new Guid(selectedId);
				if (!dictionary.ContainsKey(key))
				{
					dictionary.Add(key, dictionary.Count);
				}
			}
			if (!Guid.Empty.Equals(selectedViewId) && !dictionary.ContainsKey(selectedViewId))
			{
				dictionary.Add(selectedViewId, dictionary.Count);
			}
		}
		Picker.Clear();
		if (Guid.Empty.Equals(defaultViewId))
		{
			defaultViewId = ((m_nvs == null) ? Guid.Empty : m_nvs.DefaultViewId);
		}
		if (defaultViewId != Guid.Empty)
		{
			try
			{
				SPView val = views[defaultViewId];
				if (!string.IsNullOrEmpty(val.Title))
				{
					AddViewToPicker(val, asDefault: true);
				}
				else
				{
					defaultViewId = Guid.Empty;
				}
			}
			catch (ArgumentException)
			{
				defaultViewId = Guid.Empty;
			}
		}
		foreach (SPView item in (SPBaseCollection)views)
		{
			SPView val2 = item;
			if (val2.Hidden || val2.PersonalView || !(val2.ID != defaultViewId) || string.IsNullOrEmpty(val2.Title) || !string.IsNullOrEmpty(val2.ModerationType))
			{
				continue;
			}
			AddViewToPicker(val2, asDefault: false);
			bool flag = false;
			bool flag2 = false;
			if (fRepopulatePicker)
			{
				flag2 = dictionary.ContainsKey(val2.ID);
			}
			else if (m_nvs != null)
			{
				try
				{
					ConfiguredView configuredView = m_nvs[val2.ID];
					flag2 = configuredView.Index >= 0;
					flag = true;
				}
				catch (KeyNotFoundException)
				{
				}
			}
			if (flag2)
			{
				Picker.AddInitialSelection(val2.ID.ToString(), val2.Title);
			}
			if (m_fInheritsFromRootNode && !fRepopulatePicker && !flag)
			{
				Picker.AddInitialSelection(val2.ID.ToString(), val2.Title);
			}
		}
	}

	private void AddViewToPicker(SPView view, bool asDefault)
	{
		string title = view.Title;
		string text = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, (string)((TemplateControl)this).GetGlobalResourceObject("dlcdm", "MetaNavPerNode_SetAsDefault_Format"), new object[1] { title }));
		string text2 = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, (string)((TemplateControl)this).GetGlobalResourceObject("dlcdm", "MetaNavPerNode_AddToAllLocations_Format"), new object[1] { title }));
		string text3 = SPHttpUtility.EcmaScriptStringLiteralEncode(string.Format(CultureInfo.InvariantCulture, (string)((TemplateControl)this).GetGlobalResourceObject("dlcdm", "MetaNavPerNode_AddToAllLocationsPrompt_Format"), new object[1] { title }));
		string format = "<ul>" + (m_fRootNode ? string.Empty : "<li><a href='' target='_self' onclick=\"__doPostBack('SetAsDefaultView', '{3}');return false;\">{0}</a></li>") + "<li><a href='' target='_self' onclick=\"if(!confirm('{2}')) return false; __doPostBack('AddToAllLocations', '{3}');return false;\">{1}</a></li></ul>";
		string text4 = string.Format(CultureInfo.InvariantCulture, format, text, text2, text3, view.ID.ToString());
		Picker.AddItemHtml(view.ID.ToString(), title, text4, (string)null);
		if (asDefault)
		{
			Picker.AddInitialSelection(view.ID.ToString(), title);
		}
	}

	protected void SetAsDefaultView(Guid viewId)
	{
		((CheckBox)(object)RadioInheritNo).Checked = true;
		RadioInheritYes.Checked = false;
		PopulatePicker(fRepopulatePicker: true, viewId, Guid.Empty);
		SettingsDirty.Value = "s_dirty";
	}

	protected void AddToAllLocations(Guid viewId)
	{
		SPView spView = List.Views[viewId];
		ConfiguredView cv = new ConfiguredView(spView, -1);
		Mns.AddViewToAllNodes(cv);
		MetadataNavigationSettings.SetMetadataNavigationSettings(List, Mns);
		PopulatePicker(fRepopulatePicker: true, Guid.Empty, viewId);
	}

	protected void RadioInheritYesClick(object sender, EventArgs e)
	{
		if (!m_fRootNode && RadioInheritYes.Checked)
		{
			RadioInheritYes.Checked = false;
			RadioInheritYes.InputAttributes["checked"] = string.Empty;
			SettingsDirty.Value = "s_dirty";
			m_nvs = Mns.LookupNodeSettings(TreeNav1.FieldId, TreeNav1.UniqueNodeId);
			if (m_nvs != null)
			{
				m_nvs.Clear();
			}
			m_nvs = Mns.LookupNodeSettingsRecursiveSlow(List, TreeNav1.FieldId, TreeNav1.UniqueNodeId);
			m_fInheritsFromRootNode = m_nvs == null || m_nvs.ParentCollection == null || m_nvs.ParentCollection.IsRootLocation;
			PopulatePicker(fRepopulatePicker: false, Guid.Empty, Guid.Empty);
		}
	}

	protected void ButtonCancelClick(object sender, EventArgs e)
	{
		RedirectBack();
	}

	protected void ButtonOkClick(object sender, EventArgs e)
	{
		if (ApplyChanges(fRefresh: false))
		{
			RedirectBack();
		}
	}

	protected void ButtonApplyClick(object sender, EventArgs e)
	{
		ApplyChanges(fRefresh: true);
		SettingsDirty.Value = string.Empty;
	}

	protected void RedirectBack()
	{
		string sourceUrl = SourceUrl;
		if (!string.IsNullOrEmpty(sourceUrl))
		{
			SPUtility.Redirect(sourceUrl, (SPRedirectFlags)64, HttpContext.Current);
		}
		SPUtility.Redirect(string.Format(CultureInfo.InvariantCulture, "listedit.aspx?List={0}", new object[1] { List.ID }), (SPRedirectFlags)21, HttpContext.Current);
	}

	protected bool ApplyChanges(bool fRefresh)
	{
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Expected O, but got Unknown
		EnsureRootNodeHasCustomizedSettings();
		string value = string.Empty;
		if (Picker.SelectedIds.Count == 0)
		{
			value = (string)((TemplateControl)this).GetGlobalResourceObject("dlcdm", "MetaNavPerNode_Error_NoViewsAvailable");
		}
		if (!string.IsNullOrEmpty(value))
		{
			return false;
		}
		MetadataNavigationSettings metadataNavigationSettings = MetadataNavigationSettings.GetMetadataNavigationSettings(List);
		NodeViewSettings nodeViewSettings = metadataNavigationSettings.LookupNodeSettings(TreeNav1.FieldId, TreeNav1.UniqueNodeId);
		if (nodeViewSettings != null)
		{
			nodeViewSettings.Clear();
		}
		else
		{
			ViewSettingsCollection viewSettingsCollection = metadataNavigationSettings.LookupNodeSettingsCollection(TreeNav1.FieldId);
			if (viewSettingsCollection != null)
			{
				int num = 0;
				string uniqueNodeId = TreeNav1.UniqueNodeId;
				if (viewSettingsCollection.IsFolderHierarchy)
				{
					if (!string.IsNullOrEmpty(TreeNav1.UniqueNodeId))
					{
						Guid guid = new Guid(TreeNav1.UniqueNodeId);
						SPListItem itemByUniqueId = List.GetItemByUniqueId(guid);
						if (itemByUniqueId != null)
						{
							num = ((SPItem)itemByUniqueId).ID;
						}
					}
					if (num == 0)
					{
						uniqueNodeId = string.Empty;
					}
				}
				nodeViewSettings = new NodeViewSettings(viewSettingsCollection, uniqueNodeId, num);
				viewSettingsCollection.Add(nodeViewSettings);
			}
		}
		if (nodeViewSettings != null)
		{
			if (((CheckBox)(object)RadioInheritNo).Checked)
			{
				Dictionary<Guid, SPView> dictionary = new Dictionary<Guid, SPView>();
				foreach (SPView item in (SPBaseCollection)List.Views)
				{
					SPView val = item;
					dictionary.Add(val.ID, val);
				}
				int num2 = 0;
				Guid guid2 = Guid.Empty;
				if (m_fRootNode)
				{
					guid2 = List.DefaultView.ID;
					nodeViewSettings.Add(new ConfiguredView(dictionary[guid2], num2++));
				}
				foreach (string selectedId in Picker.SelectedIds)
				{
					Guid guid3 = new Guid(selectedId);
					if (!(guid3 == guid2))
					{
						nodeViewSettings.Add(new ConfiguredView(dictionary[guid3], num2++));
						dictionary.Remove(guid3);
					}
				}
				num2 = -1;
				foreach (Guid key in dictionary.Keys)
				{
					if (!(key == guid2))
					{
						nodeViewSettings.Add(new ConfiguredView(dictionary[key], num2--));
					}
				}
			}
			MetadataNavigationSettings.SetMetadataNavigationSettings(List, metadataNavigationSettings);
			m_mns = null;
		}
		if (fRefresh)
		{
			TreeNav1.RefreshTree();
		}
		return true;
	}
}
