using System;
using System.Collections;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class EntityPickerDialog : PickerDialog
{
	internal const string ColNameLobSystemInstanceName = "ColLobSystemInstanceName";

	internal const string ColNameEntityName = "ColEntityName";

	internal EntityPickerExtendedData EntityPickerExtendedData => ((EntityPicker)(object)((PickerDialog)this).EditorControl).EntityPickerExtendedData;

	public EntityPickerDialog()
		: base((PickerQueryControlBase)(object)new EntityQueryControl(), (PickerResultControlBase)new TableResultControl(), (EntityEditorWithPicker)(object)new EntityPicker())
	{
	}//IL_0006: Unknown result type (might be due to invalid IL or missing references)
	//IL_0015: Expected O, but got Unknown


	protected override void OnLoad(EventArgs e)
	{
		((PickerDialog)this).DialogTitle = StringResourceManager.GetString((LocStringId)6254);
		((Control)this).OnLoad(e);
	}

	protected override void OnPreRender(EventArgs e)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		ArrayList columnDisplayNames = ((TableResultControl)((PickerDialog)this).ResultControl).ColumnDisplayNames;
		columnDisplayNames.Add(StringResourceManager.GetString((LocStringId)6252));
		columnDisplayNames.Add(StringResourceManager.GetString((LocStringId)6253));
		ArrayList columnNames = ((TableResultControl)((PickerDialog)this).ResultControl).ColumnNames;
		columnNames.Add("ColLobSystemInstanceName");
		columnNames.Add("ColEntityName");
		ArrayList columnWidths = ((TableResultControl)((PickerDialog)this).ResultControl).ColumnWidths;
		columnWidths.Add("40%");
		columnWidths.Add("60%");
		((PickerDialog)this).OnPreRender(e);
	}
}
