using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class KeyFiltersFormIterator : ListFieldIterator
{
	protected override string DefaultTemplateName => "KeyFiltersFormIterator";

	protected override void CreateChildControls()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		((Control)(object)this).Controls.Clear();
		foreach (SPField item in (SPBaseCollection)((FormComponent)this).Fields)
		{
			SPField val = item;
			if (!val.Hidden)
			{
				KeyFilterCompositeField keyFilterCompositeField = new KeyFilterCompositeField();
				if (KeyFiltersControl.MatchesCurrentTreeField(val.InternalName))
				{
					((FormComponent)keyFilterCompositeField).ControlMode = (SPControlMode)1;
					((Control)(object)keyFilterCompositeField).Visible = false;
				}
				else
				{
					((FormComponent)keyFilterCompositeField).ControlMode = ((FormComponent)this).ControlMode;
					((Control)(object)keyFilterCompositeField).Visible = true;
				}
				((FieldMetadata)keyFilterCompositeField).FieldName = val.InternalName;
				((Control)(object)this).Controls.Add((Control)(object)keyFilterCompositeField);
			}
		}
	}
}
