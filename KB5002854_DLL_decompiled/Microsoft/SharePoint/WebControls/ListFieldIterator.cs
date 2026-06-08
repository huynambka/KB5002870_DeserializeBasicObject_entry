using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ListFieldIterator : FormComponent
{
	private static readonly Guid DipMinimizedKillSwitchId = new Guid("7f4afae9-d8df-43e7-a992-93a6337eede7");

	private string m_strExcludeFields;

	public string ExcludeFields
	{
		get
		{
			return m_strExcludeFields;
		}
		set
		{
			m_strExcludeFields = value;
		}
	}

	protected override string DefaultTemplateName => "ListFieldIterator";

	public override bool ComponentRequiresPostback => false;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		Controls.Clear();
		if (ControlTemplate == null)
		{
			throw new ArgumentException("Could not find ListFieldIterator control template.");
		}
		for (int i = 0; i < base.Fields.Count; i++)
		{
			SPField sPField = base.Fields[i];
			if (!IsFieldExcluded(sPField))
			{
				TemplateContainer templateContainer = new TemplateContainer();
				Controls.Add(templateContainer);
				templateContainer.ControlMode = base.ControlMode;
				templateContainer.FieldName = sPField.InternalName;
				ControlTemplate.InstantiateIn(templateContainer);
			}
		}
	}

	protected virtual bool IsFieldExcluded(SPField field)
	{
		string value = SPRequestParameterUtility.GetValue<string>(Context.Request, "OnlyIncludeOneField");
		if (!string.IsNullOrEmpty(value) && value != field.InternalName)
		{
			return true;
		}
		if (base.ControlMode == SPControlMode.Display)
		{
			if (field.ShowInDisplayForm.HasValue && !field.ShowInDisplayForm.Value)
			{
				return true;
			}
			if (field.ShowInDisplayForm.HasValue && field.ShowInDisplayForm.Value)
			{
				return false;
			}
		}
		if (field.Hidden || field.Type == SPFieldType.Attachments || (field.ReadOnlyField && !field.HasExternalDataSource && (field.Type != SPFieldType.Calculated || base.ControlMode != SPControlMode.Display)))
		{
			if (field.Type == SPFieldType.Lookup && base.ControlMode == SPControlMode.Display)
			{
				SPFieldLookup sPFieldLookup = field as SPFieldLookup;
				if (sPFieldLookup.CountRelated)
				{
					return false;
				}
				if (sPFieldLookup.IsDependentLookup)
				{
					return false;
				}
			}
			return true;
		}
		if (field.HasExternalDataSource)
		{
			if (base.ControlMode == SPControlMode.Edit && field.ShowInEditForm == false)
			{
				return true;
			}
			if (base.ControlMode == SPControlMode.New && field.ShowInNewForm == false)
			{
				return true;
			}
		}
		if (field.Type == SPFieldType.PageSeparator && base.ControlMode == SPControlMode.Display)
		{
			return true;
		}
		if (field.InternalName == "ContentType")
		{
			return true;
		}
		SPContentType sPContentType = null;
		if (base.Item is SPListItem)
		{
			sPContentType = base.ItemContext.ContentType;
		}
		if (base.Item is SPListItem && field.Id == SPBuiltInFieldId.FileLeafRef && ((sPContentType != null && !sPContentType.CanBeFileOrFolder) || base.List == null || (base.List.BaseType != SPBaseType.DocumentLibrary && base.ControlMode != SPControlMode.New)))
		{
			return true;
		}
		if (!SPKillSwitch.IsActivated(DipMinimizedKillSwitchId, "03/29/2017", "InfoPath_DipReplacement") && field.Id == SPBuiltInFieldId.FileLeafRef && SPRequestParameterUtility.HasParameter(HttpContext.Current.Request, "Minimized"))
		{
			return true;
		}
		if (base.ControlMode != SPControlMode.Display && field is SPFieldLookup { IsDependentLookup: not false })
		{
			return true;
		}
		if (base.ControlMode == SPControlMode.New && field.ShowInNewForm.HasValue && field.ShowInNewForm == false)
		{
			return true;
		}
		if (base.ControlMode == SPControlMode.Edit && field.ShowInEditForm.HasValue && field.ShowInEditForm == false)
		{
			return true;
		}
		if (base.ControlMode == SPControlMode.Edit && base.List != null && base.List.BaseType == SPBaseType.DocumentLibrary && field.InternalName == "Title")
		{
			SPListItem listItem = base.ItemContext.ListItem;
			if (listItem != null && (string)listItem["HTML_x0020_File_x0020_Type"] == "SharePoint.WebPartPage.Document")
			{
				return true;
			}
		}
		if (base.ControlMode != SPControlMode.Display && field is SPFieldLookup { CountRelated: not false })
		{
			return true;
		}
		if (base.ControlMode != SPControlMode.Display && field is SPFieldCalculated)
		{
			return true;
		}
		if (base.ClientFormManager != null && base.ClientFormManager.ClientControlRegistered(field.InternalName, base.ControlMode))
		{
			return true;
		}
		foreach (Control item in base.FieldControlCollection)
		{
			if (item is BaseFieldControl)
			{
				BaseFieldControl baseFieldControl = (BaseFieldControl)item;
				if (baseFieldControl.Field != null && baseFieldControl.Field.InternalName == field.InternalName && baseFieldControl.ControlMode == base.ControlMode && baseFieldControl.Visible)
				{
					return true;
				}
			}
		}
		if (ExcludeFields == null)
		{
			return false;
		}
		string text = ";#" + ExcludeFields + ";#";
		string value2 = ";#" + field.InternalName + ";#";
		if (text.IndexOf(value2) != -1)
		{
			return true;
		}
		value2 = ";#" + field.Title + ";#";
		if (text.IndexOf(value2) != -1)
		{
			return true;
		}
		return false;
	}
}
