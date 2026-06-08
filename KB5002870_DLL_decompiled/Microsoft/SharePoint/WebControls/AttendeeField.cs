using System;
using System.Collections;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class AttendeeField : BaseFieldControl
{
	private PeopleEditor m_peopleEditor;

	protected override string DefaultTemplateName => "UserField";

	public override object Value
	{
		get
		{
			EnsureChildControls();
			string result = "";
			if (Page.IsPostBack)
			{
				m_peopleEditor.Validate();
			}
			ArrayList resolvedEntities = m_peopleEditor.ResolvedEntities;
			if (resolvedEntities.Count > 0)
			{
				PickerEntity pickerEntity = (PickerEntity)resolvedEntities[0];
				string value = pickerEntity.EntityData[PeopleEditor.PeopleInfo.Email] as string;
				if (string.IsNullOrEmpty(value))
				{
					throw new SPFieldValidationException(SPResource.GetString("UserMissingEmailAddress", pickerEntity.DisplayText));
				}
				result = pickerEntity.Key;
			}
			return result;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void Focus()
	{
		if (!base.InDesign)
		{
			EnsureChildControls();
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		if (base.IsFieldValueCached)
		{
			base.CreateChildControls();
		}
		else
		{
			if (Field == null)
			{
				return;
			}
			base.CreateChildControls();
			if (base.ControlMode != SPControlMode.Display)
			{
				if (base.ControlMode == SPControlMode.Edit)
				{
					throw new NotSupportedException();
				}
				m_peopleEditor = (PeopleEditor)TemplateContainer.FindControl("UserField");
				if (m_peopleEditor == null)
				{
					throw new ArgumentException(SPResource.GetString("InvalidControlTemplate", "UserField"));
				}
				m_peopleEditor.TabIndex = TabIndex;
				m_peopleEditor.CssClass = CssClass;
				m_peopleEditor.ValidatorEnabled = true;
				SPFieldText sPFieldText = (SPFieldText)Field;
				m_peopleEditor.AllowEmpty = !sPFieldText.Required;
				m_peopleEditor.MultiSelect = false;
			}
		}
	}
}
