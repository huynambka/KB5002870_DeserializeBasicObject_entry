using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "SharePointSharingSettings", ServerTypeId = "07DBEBDF-94BC-4A22-843A-323551F64FAB", IsBeta = true)]
internal class SharePointSharingSettings
{
	internal string Label_Aclinv_PageDescText;

	internal string chkRequireSignInText;

	internal bool SharedWithDlgCoreVisible;

	internal bool GetLinksDialogCoreVisible;

	internal bool tabsTDVisible;

	internal bool tabCenterVisible;

	internal bool divWelcomeMessageVisible;

	internal bool lnkGetLnkItemVisible;

	internal bool lnkSharedWithDlgItemVisible;

	internal bool cblRolesVisible;

	internal bool IntendedForSharing;

	internal bool ShouldShowLockdownSharingPage;

	internal string AddToGroupEmailSubjectLines;

	internal string AddToRoleEmailSubjectLines;

	internal bool PanelViewGroupPermVisible;

	internal bool ifsSendEmailVisible;

	internal bool IfsGivePermissionsVisible;

	internal bool RadAddToGroupEnabled;

	internal bool RadAddToRoleChecked;

	internal bool RadAddToGroupChecked;

	internal bool RadAddToRoleEnabled;

	[ClientCallableProperty(SetProperty = false)]
	internal IEnumerable<string> GroupRoleDefinitionNamesLines { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal IEnumerable<string> GroupNameLines { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal IEnumerable<string> RoleDefinitionNameLines { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal string AddToGroupModeName { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal bool SharedWithEnabled { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal bool IsMobileView { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal bool TabbedDialogEnabled { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal int TabToShow { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal bool PanelGivePermissionsVisible { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal bool PanelShowHideMoreOptionsVisible { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal bool PanelSimplifiedRoleSelectorVisible { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal string txtEmailSubjectText { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal PickerSettings PickerProperties { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal string SelectedGroup { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal string UserDisplayUrl { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal string SharingCssLink { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal IEnumerable<string> RequiredScriptFileLinks { get; set; }

	internal SharePointSharingSettings()
	{
		PickerProperties = new PickerSettings();
		PanelShowHideMoreOptionsVisible = true;
		PanelGivePermissionsVisible = true;
		IfsGivePermissionsVisible = true;
		divWelcomeMessageVisible = true;
	}
}
