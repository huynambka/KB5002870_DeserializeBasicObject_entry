namespace Microsoft.Office.InfoPath.Server.Controls;

internal class RibbonDefinition
{
	internal enum CommandIndex
	{
		HomeTab,
		TabCtxGroup,
		TabFormActions,
		TabSubmit,
		TabViews,
		TabSurveys,
		Save,
		SaveAs,
		Close,
		PrintView,
		Update,
		Submit,
		Views,
		CurrentViewLabel,
		QuerySelectedView,
		PopulateViews,
		SelectView,
		ClipboardGroup,
		ClipboardCut,
		ClipboardCopy,
		ClipboardPaste,
		ListTab,
		TabListCtxGroup,
		TabListFormSubmit,
		TabListFormViews,
		TabListFormSurveys,
		TabListFormActions,
		DeleteItem,
		ListDisplayTab,
		TabListDisplayCtxGroup,
		TabListDisplayManage,
		TabListDisplayClose,
		ListDisplayEdit,
		ListDisplayAlertMe,
		ListDisplayDelete,
		ListDisplayCloseId
	}

	internal static string MainFormContextualGroupId = "Ribbon.ContextualTabs.InfoPathHomeTab.CtxGroup";

	internal static string MainFormContextualGroupCommand = "InfoPathHomeTabCtxGroup";

	internal static string ListFormContextualGroupId = "Ribbon.ContextualTabs.InfoPathListTab.CtxGroup";

	internal static string ListFormContextualGroupCommand = "InfoPathListTabCtxGroup";

	internal static string ListDisplayContextualGroupId = "Ribbon.ContextualTabs.InfoPathListDisplayTab.CtxGroup";

	internal static string ListDisplayContextualGroupCommand = "InfoPathListDisplayTabCtxGroup";

	internal static string MainFormTab = "Ribbon.Tabs.InfoPathHomeTab";

	internal static string ListFormTab = "Ribbon.Tabs.InfoPathListTab";

	internal static string ListDisplayTab = "Ribbon.Tabs.InfoPathListDisplayTab";

	internal static string MainFormContextualTab = "Ribbon.ContextualTabs.InfoPathHomeTab";

	internal static string ListFormContextualTab = "Ribbon.ContextualTabs.InfoPathListTab";

	internal static string ListDisplayContextualTab = "Ribbon.ContextualTabs.InfoPathListDisplayTab";

	internal static string FormActionsGroupId = "Ribbon.Tabs.InfoPathHomeTab.FormActions";

	internal static string ViewsGroupId = "Ribbon.Tabs.InfoPathHomeTab.Views";

	internal static string UpdateGroupId = "Ribbon.Tabs.InfoPathHomeTab.Update";

	internal static string SurveyGroupId = "Ribbon.Tabs.InfoPathHomeTab.Survey";

	internal static string ListViewsGroupId = "Ribbon.Tabs.InfoPathListTab.Views";

	internal static string ListSubmitGroupId = "Ribbon.Tabs.InfoPathListTab.Commit";

	internal static string ListActionsGroupId = "Ribbon.Tabs.InfoPathListTab.Actions";

	internal static string ListSurveyGroupId = "Ribbon.Tabs.InfoPathListTab.Survey";

	internal static string EditAndCheckoutGroupId = "Ribbon.EditingTools.CPEditTab.EditAndCheckout";

	internal static string LayoutGroupId = "Ribbon.EditingTools.CPEditTab.Layout";

	internal static string StylesGroupId = "Ribbon.EditingTools.CPEditTab.Styles";

	internal static string MarkupGroupId = "Ribbon.EditingTools.CPEditTab.Markup";

	internal static string ManageGroupId = "Ribbon.Tabs.InfopathListDisplayTab.Manage";

	internal static string CloseGroupId = "Ribbon.Tabs.InfoPathListDisplayTab.Close";

	internal static string LinkBehaviourGroupId = "Ribbon.Link.Link.Behavior";

	internal static string TableStylesGroupId = "Ribbon.Table.Design.Style";

	internal static string ImageStylesGroupId = "Ribbon.Image.Image.Styles";

	internal static string SaveControlId = "Ribbon.Tabs.InfoPathHomeTab.FormActions.Controls.btnSave";

	internal static string SaveAsControlId = "Ribbon.Tabs.InfoPathHomeTab.FormActions.Controls.btnSaveAs";

	internal static string CloseControlId = "Ribbon.Tabs.InfoPathHomeTab.FormActions.Controls.btnClose";

	internal static string PrintViewLargeControlId = "Ribbon.Tabs.InfoPathHomeTab.Views.Controls.btnPrintView";

	internal static string PrintViewSmallControlId = "Ribbon.Tabs.InfoPathHomeTab.Views.Controls.btnPrintViewSmall";

	internal static string UpdateControlId = "Ribbon.Tabs.InfoPathHomeTab.Update.Controls.btnUpdate";

	internal static string ViewsControlId = "Ribbon.Tabs.InfoPathHomeTab.Views.ddViews";

	internal static string CurrentViewLabelId = "Ribbon.Tabs.InfoPathHomeTab.Views.labelCurrentView";

	internal static string SubmitControlId = "Ribbon.Tabs.InfoPathHomeTab.FormActions.Controls.btnSubmit";

	internal static string UploadFileControlId = "Ribbon.EditingTools.CPInsert.Links.UploadFile";

	internal static string InsertPictureFromComputerControlId = "Ribbon.EditingTools.CPInsert.Media.Image.Menu.Image.FromComputer";

	internal static string VideoAndAudioControlId = "Ribbon.EditingTools.CPInsert.Media.Media";

	internal static string EmbedControlId = "Ribbon.EditingTools.CPInsert.Embed.Embed";

	internal static string EditPictureFromComputerControlId = "Ribbon.Image.Image.Edit.Edit.Menu.Image.FromComputer";

	internal static string ListViewsControlId = "Ribbon.Tabs.InfoPathListTab.Views.ddViews";

	internal static string ListCurrentViewLabelId = "Ribbon.Tabs.InfoPathListTab.Views.labelCurrentView";

	internal static string ListSubmitControlId = "Ribbon.Tabs.InfoPathListTab.Commit.Controls.btnSubmit";

	internal static string ListCloseControlId = "Ribbon.Tabs.InfoPathListTab.Commit.Controls.btnClose";

	internal static string ListDeleteItemControlId = "Ribbon.Tabs.InfoPathListTab.Actions.Controls.btnDelete";

	internal static string ListDisplayEditItemControlId = "Ribbon.Tabs.InfoPathListDisplayTab.Manage.Controls.btnEdit";

	internal static string ListDisplayAlertMeControlId = "Ribbon.Tabs.InfoPathListDisplayTab.Manage.Controls.btnAlertMe";

	internal static string ListDisplayDeleteItemControlId = "Ribbon.Tabs.InfoPathListDisplayTab.Manage.Controls.btnDelete";

	internal static string ListDisplayCloseItemControlId = "Ribbon.Tabs.InfoPathListDisplayTab.Close.Controls.btnClose";

	internal static readonly string[] ListModeTrimmableControls = new string[15]
	{
		ListViewsGroupId, EditAndCheckoutGroupId, LayoutGroupId, StylesGroupId, MarkupGroupId, LinkBehaviourGroupId, TableStylesGroupId, ListViewsControlId, ImageStylesGroupId, ListDeleteItemControlId,
		UploadFileControlId, InsertPictureFromComputerControlId, EditPictureFromComputerControlId, VideoAndAudioControlId, EmbedControlId
	};

	internal static readonly string[] FormModeTrimmableControls = new string[24]
	{
		FormActionsGroupId, ViewsGroupId, UpdateGroupId, EditAndCheckoutGroupId, LayoutGroupId, StylesGroupId, MarkupGroupId, LinkBehaviourGroupId, TableStylesGroupId, ImageStylesGroupId,
		CurrentViewLabelId, SaveControlId, SaveAsControlId, CloseControlId, PrintViewLargeControlId, PrintViewSmallControlId, UpdateControlId, ViewsControlId, SubmitControlId, UploadFileControlId,
		InsertPictureFromComputerControlId, EditPictureFromComputerControlId, VideoAndAudioControlId, EmbedControlId
	};

	private RibbonDefinition()
	{
	}
}
