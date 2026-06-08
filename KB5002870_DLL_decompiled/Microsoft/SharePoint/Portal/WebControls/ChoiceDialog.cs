using System;
using System.Collections;
using System.Security.Permissions;
using System.Web;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("This control is deprecated for Taxonomy Control")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class ChoiceDialog : PickerDialog
{
	public ChoiceDialog()
		: base((PickerQueryControlBase)(object)new ChoiceQueryControl(), (PickerResultControlBase)new TableResultControl(), (EntityEditorWithPicker)(object)new ChoiceEditor())
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		ArrayList columnDisplayNames = ((TableResultControl)((PickerDialog)this).ResultControl).ColumnDisplayNames;
		columnDisplayNames.Clear();
		columnDisplayNames.Add(StringResourceManager.GetString((LocStringId)6486));
		ArrayList columnNames = ((TableResultControl)((PickerDialog)this).ResultControl).ColumnNames;
		columnNames.Clear();
		columnNames.Add("Value");
		ArrayList columnWidths = ((TableResultControl)((PickerDialog)this).ResultControl).ColumnWidths;
		columnWidths.Clear();
		columnWidths.Add("100%");
	}

	protected override void OnLoad(EventArgs e)
	{
		if (((PickerDialog)this).CustomProperty != null)
		{
			UserProfileManager userProfileManager = new UserProfileManager();
			((ChoiceEditor)(object)((PickerDialog)this).EditorControl).Property = new Property(userProfileManager.DefaultProfileSubtypeProperties.GetPropertyByName(((PickerDialog)this).CustomProperty));
			((EntityEditor)((PickerDialog)this).EditorControl).MultiSelect = ((PickerDialog)this).MultiSelect;
		}
		((PickerDialog)this).DialogTitle = StringResourceManager.GetString((LocStringId)6484);
		((PickerDialog)this).Description = StringResourceManager.GetString((LocStringId)6485);
	}
}
