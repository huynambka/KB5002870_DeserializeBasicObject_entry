using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.DocumentManagement.MetadataNavigation;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.Office.Server.WebControls;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.DocumentManagement.Pages;

public class MetaNavSettingsPage : LayoutsPageBase
{
	private const SPRedirectFlags PageRedirectFlags = (SPRedirectFlags)69;

	protected SPList list;

	protected MetadataNavigationSettings metaNavSettings;

	protected GroupedItemPicker groupedHierarchyPicker;

	protected GroupedItemPicker groupedKeyFilterPicker;

	protected HyperLink indexColumnsPageLink;

	protected RadioButton autoIndexingYesRadioButton;

	protected RadioButton autoIndexingNoRadioButton;

	protected LargeListContextInformation LargeListInfoPanelOperationWarn;

	protected PlaceHolder PanelGenericInformationBar;

	protected InputFormCustomValidator LargeListOperationValidator;

	protected InputFormCustomValidator IndexCountValidator;

	public static readonly SPBasePermissions RequiredRightsMask = (SPBasePermissions)2048;

	private FieldIndexDictionary currentIndicesToDelete = new FieldIndexDictionary();

	private FieldIndexDictionary listAvailableIndices = new FieldIndexDictionary();

	protected override SPBasePermissions RightsRequired => RequiredRightsMask;

	public MetaNavSettingsPage()
	{
		((LayoutsPageBase)this).RightsCheckMode = (RightsCheckModes)1;
	}

	protected override void OnLoad(EventArgs args)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		((LayoutsPageBase)this).OnLoad(args);
		list = SPContext.Current.List;
		if (list != null && list.HasExternalDataSource)
		{
			throw new SPException((string)((TemplateControl)this).GetGlobalResourceObject("dlcdm", "MetaNavSettings_VirtualListError"));
		}
		if (!((Control)(object)this).Page.IsPostBack)
		{
			metaNavSettings = MetadataNavigationSettings.GetMetadataNavigationSettings(list);
			autoIndexingYesRadioButton.Checked = metaNavSettings.AutomaticallyManageListIndexing;
			autoIndexingNoRadioButton.Checked = !metaNavSettings.AutomaticallyManageListIndexing;
			MetadataNavigationHierarchy metadataNavigationHierarchy = MetadataNavigationHierarchy.CreateFolderHierarchy();
			groupedHierarchyPicker.AddItem(metadataNavigationHierarchy.FieldId.ToString(), metadataNavigationHierarchy.FieldDisplayName, (string)((TemplateControl)this).GetGlobalResourceObject("dlcdm", "MetaNavSettings_FolderFieldDescription"), string.Empty);
			InitializeGroupedItemPicker(groupedHierarchyPicker, metaNavSettings.ConfiguredHierarchies, list.Fields);
			InitializeGroupedItemPicker(groupedKeyFilterPicker, metaNavSettings.ConfiguredKeyFilters, list.Fields);
		}
		indexColumnsPageLink.NavigateUrl = string.Concat("IndexedColumns.aspx?List=", SPContext.Current.ListId, "&Source=MetaNavSettings.aspx");
		indexColumnsPageLink.Text = (string)HttpContext.GetGlobalResourceObject("dlcdm", "MetaNavSettings_IndexAutoManagement_GotToIndexColsLinkText", CultureInfo.CurrentUICulture);
		LargeListInfoPanelOperationWarn.GenerateMessageText();
		if (autoIndexingYesRadioButton.Checked)
		{
			LargeListInfoPanelOperationWarn.Style[HtmlTextWriterStyle.Display] = "default";
		}
		else
		{
			LargeListInfoPanelOperationWarn.Style[HtmlTextWriterStyle.Display] = "none";
		}
		PanelGenericInformationBar.Visible = LargeListInfoPanelOperationWarn.Visible;
	}

	private string GetFieldDescription<TItemType>(TItemType hierarchyOrFilter) where TItemType : MetadataNavigationItem
	{
		string text = string.Empty;
		SPField val = hierarchyOrFilter.TryGetFieldObject(SPContext.Current.List.Fields);
		if (val != null)
		{
			text = val.FieldTypeDefinition.TypeDisplayName + " - " + val.Description;
			if (string.IsNullOrEmpty(val.Description))
			{
				text += (string)((TemplateControl)this).GetGlobalResourceObject("dlcdm", "MetaNavSettings_NoFieldDescription");
			}
		}
		return text;
	}

	private void InitializeGroupedItemPicker<TItemType>(GroupedItemPicker groupedPicker, MetadataNavigationCollection<TItemType> configuredItems, SPFieldCollection fieldsToVerifyAgainst) where TItemType : MetadataNavigationItem, new()
	{
		MetadataNavigationCollection<TItemType> nodesWithNoField = null;
		MetadataNavigationCollection<TItemType> invalidTypeNodes = null;
		MetadataNavigationCollection<TItemType> metadataNavigationCollection = null;
		metadataNavigationCollection = MetadataNavigationSettings.ReconcileAgainstFieldCollection(configuredItems, fieldsToVerifyAgainst, out nodesWithNoField, out invalidTypeNodes);
		foreach (TItemType item in metadataNavigationCollection)
		{
			TItemType current = item;
			if (!metaNavSettings.HideFoldersNode || current.FieldId != MetadataNavigationItem.SpecialFieldIdFolder)
			{
				groupedPicker.AddSelectedItem(current.FieldId.ToString(), current.FieldDisplayName);
			}
		}
		MetadataNavigationCollection<TItemType> invalidTypeNodes2 = null;
		MetadataNavigationCollection<TItemType> metadataNavigationCollection2 = MetadataNavigationSettings.FilterUnsupportedTypes(fieldsToVerifyAgainst, out invalidTypeNodes2);
		foreach (TItemType item2 in metadataNavigationCollection2)
		{
			TItemType current2 = item2;
			if (MetadataNavigationItem.SpecialFieldIdFolder != current2.FieldId)
			{
				groupedPicker.AddItem(current2.FieldId.ToString(), current2.FieldDisplayName, GetFieldDescription(current2), string.Empty);
			}
		}
	}

	protected void BtnSave_Click(object sender, EventArgs e)
	{
		CalculateSettingsChangeOperations();
		SetIndexingOperationValidatorState();
		((Page)(object)this).Validate();
		if (((Page)this).IsValid)
		{
			PerformSaveOperations();
		}
	}

	private void CalculateSettingsChangeOperations()
	{
		SPList sourceList = SPContext.Current.List;
		metaNavSettings = GetNewSettingsValuesFromUI();
		listAvailableIndices = FieldIndexDictionary.GetAvailableIndicesForList(sourceList, includeMultiValueLookup: false);
		currentIndicesToDelete = new FieldIndexDictionary();
		if (autoIndexingYesRadioButton.Checked)
		{
			metaNavSettings.DetermineIndexingChanges(listAvailableIndices, out currentIndicesToDelete);
		}
	}

	private void PerformSaveOperations()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		SPList currentList = SPContext.Current.List;
		MetadataNavigationSettings.SetMetadataNavigationSettings(SPContext.Current.List, metaNavSettings);
		string pageToRedirect = GetPageToRedirect();
		if (autoIndexingYesRadioButton.Checked)
		{
			SPLongOperation val = new SPLongOperation((Page)(object)this);
			try
			{
				val.LeadingHTML = (string)((TemplateControl)this).GetGlobalResourceObject("dlcdm", "MetaNavSettings_IndexAutoManagement_LongOperationMessage");
				val.Begin();
				metaNavSettings.ExecuteIndexingChanges(currentList, listAvailableIndices, currentIndicesToDelete);
				MetadataNavigationSettings.SetMetadataNavigationSettings(SPContext.Current.List, metaNavSettings, updateListIndexing: false, requiresListUpdate: false);
				val.End(pageToRedirect, (SPRedirectFlags)69, ((Control)(object)this).Context, (string)null);
				return;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		SPUtility.Redirect(pageToRedirect, (SPRedirectFlags)69, ((Control)(object)this).Context);
	}

	private void SetIndexingOperationValidatorState()
	{
		bool flag = autoIndexingYesRadioButton.Checked;
		((WebControl)(object)LargeListOperationValidator).Enabled = flag && !LargeListContextInformation.CanPerformLargeListOperation;
		((WebControl)(object)IndexCountValidator).Enabled = autoIndexingYesRadioButton.Checked;
	}

	protected void LargeListOperationValidator_ServerValidate(object sender, ServerValidateEventArgs e)
	{
		if (e != null)
		{
			e.IsValid = LargeListContextInformation.CanPerformLargeListOperation || !autoIndexingYesRadioButton.Checked;
		}
	}

	protected void IndexCountValidator_ServerValidate(object sender, ServerValidateEventArgs e)
	{
		if (e == null)
		{
			return;
		}
		if (autoIndexingYesRadioButton.Checked)
		{
			int num = listAvailableIndices.Count - currentIndicesToDelete.Count;
			int num2 = num;
			foreach (FieldIndexRef managedFieldIndex in metaNavSettings.ManagedFieldIndices)
			{
				if (!listAvailableIndices.Contains(managedFieldIndex.FieldIndexKey))
				{
					num2++;
				}
			}
			e.IsValid = num2 <= SPFieldIndexCollection.Capacity;
		}
		else
		{
			e.IsValid = true;
		}
	}

	private MetadataNavigationSettings GetNewSettingsValuesFromUI()
	{
		SPList val = SPContext.Current.List;
		MetadataNavigationSettings settingsForList = MetadataNavigationSettings.GetMetadataNavigationSettings(val);
		settingsForList.AutomaticallyManageListIndexing = autoIndexingYesRadioButton.Checked;
		List<Guid> list = new List<Guid>();
		List<MetadataNavigationHierarchy> list2 = new List<MetadataNavigationHierarchy>();
		foreach (MetadataNavigationHierarchy configuredHierarchy in settingsForList.ConfiguredHierarchies)
		{
			if (((List<string>)groupedHierarchyPicker.SelectedIds).Contains(configuredHierarchy.FieldId.ToString()))
			{
				list.Add(configuredHierarchy.FieldId);
			}
			else
			{
				list2.Add(configuredHierarchy);
			}
		}
		list2.ForEach(delegate(MetadataNavigationHierarchy h)
		{
			if (h.IsFolderHierarchy)
			{
				settingsForList.HideFoldersNode = true;
			}
			else
			{
				settingsForList.ConfiguredHierarchies.Remove(h);
			}
		});
		foreach (string selectedId in groupedHierarchyPicker.SelectedIds)
		{
			MetadataNavigationHierarchy metadataNavigationHierarchy = null;
			Guid guid = new Guid(selectedId);
			if (MetadataNavigationItem.SpecialFieldIdFolder == guid)
			{
				settingsForList.HideFoldersNode = false;
			}
			if (!list.Contains(guid))
			{
				if (MetadataNavigationItem.SpecialFieldIdContentType == guid)
				{
					SPField val2 = val.Fields[SPBuiltInFieldId.ContentType];
					metadataNavigationHierarchy = new MetadataNavigationHierarchy();
					metadataNavigationHierarchy.InitializeForContentType(val2.Title);
				}
				else
				{
					SPField hierarchyField = val.Fields[guid];
					metadataNavigationHierarchy = new MetadataNavigationHierarchy(hierarchyField);
				}
				if (metadataNavigationHierarchy != null)
				{
					settingsForList.AddConfiguredHierarchy(metadataNavigationHierarchy);
				}
			}
		}
		bool flag = false;
		foreach (MetadataNavigationHierarchy configuredHierarchy2 in settingsForList.ConfiguredHierarchies)
		{
			if (configuredHierarchy2.IsFolderHierarchy)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			ULS.SendTraceTag(1701197175u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Unexpected, "Unexpected: no Folders node in configured hierarchies!");
			settingsForList.AddConfiguredHierarchy(MetadataNavigationHierarchy.CreateFolderHierarchy());
		}
		settingsForList.ClearConfiguredKeyFilters();
		foreach (string selectedId2 in groupedKeyFilterPicker.SelectedIds)
		{
			Guid guid2 = new Guid(selectedId2);
			MetadataNavigationKeyFilter metadataNavigationKeyFilter;
			if (MetadataNavigationItem.SpecialFieldIdContentType == guid2)
			{
				SPField val3 = val.Fields[SPBuiltInFieldId.ContentType];
				metadataNavigationKeyFilter = new MetadataNavigationKeyFilter();
				metadataNavigationKeyFilter.InitializeForContentType(val3.Title);
			}
			else
			{
				SPField hierarchyField2 = val.Fields[guid2];
				metadataNavigationKeyFilter = new MetadataNavigationKeyFilter(hierarchyField2);
			}
			settingsForList.AddConfiguredKeyFilter(metadataNavigationKeyFilter);
		}
		return settingsForList;
	}

	protected void BtnCancel_Click(object sender, EventArgs e)
	{
		SPUtility.Redirect(GetPageToRedirect(), (SPRedirectFlags)69, ((Control)(object)this).Context);
	}

	private static string GetPageToRedirect()
	{
		string text = "listedit.aspx?List=" + SPHttpUtility.UrlKeyValueEncode(SPContext.Current.List.ID);
		if (string.IsNullOrEmpty(text))
		{
			text = SPContext.Current.List.DefaultViewUrl;
		}
		return text;
	}
}
