using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileItemFieldIterator : SPMobileComponent
{
	private ControlCollection m_directionPanelChildren;

	private List<SPFieldType> m_excludedFormFields = new List<SPFieldType>
	{
		SPFieldType.CrossProjectLink,
		SPFieldType.GridChoice
	};

	public virtual string FieldSeparatorTemplateName { get; set; }

	protected override string SubControlNumberLimitKey => "mobile_fieldnumberlimitforinputform";

	protected override bool NeedEllipsisRendering => IsEllipsisRenderingPageType;

	public override string DefaultTemplateName => "MobileItemFieldIterator";

	protected virtual SPFieldCollection ListFormFields
	{
		get
		{
			if (List == null || List.Fields == null)
			{
				return null;
			}
			SPFieldCollection fields = List.Fields;
			string fieldName = "ContentType";
			if (fields.ContainsField(fieldName) && List.ContentTypes != null)
			{
				SPContentType sPContentType = null;
				if (PageType == PAGETYPE.PAGE_NEWFORM)
				{
					sPContentType = List.ContentTypes[0];
				}
				else if (ListItem != null)
				{
					object obj = ListItem[fieldName];
					string name = Convert.ToString(obj, CultureInfo.InvariantCulture);
					sPContentType = List.ContentTypes[name];
				}
				if (sPContentType != null)
				{
					return sPContentType.Fields;
				}
			}
			return fields;
		}
	}

	protected ControlCollection DirectionPanelChildren
	{
		get
		{
			if (m_directionPanelChildren == null)
			{
				return Controls;
			}
			return m_directionPanelChildren;
		}
	}

	internal virtual bool RenderModerationStatusField => true;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		if (View != null && List != null)
		{
			Controls.Clear();
			if (IsView)
			{
				CreateChildControlsForListView();
			}
			else if (IsForm)
			{
				CreateChildControlsForListForm();
				CreateChildControlsForAttachments();
			}
		}
	}

	internal void InstantiateFormFieldSeparator()
	{
		SPMobileUtility.InstantiateSeparatorTemplate(FieldSeparatorTemplateName, DirectionPanelChildren, weightless: true);
	}

	internal void InstantiateFormField(SPField targetField)
	{
		TemplateName = DefaultTemplateName;
		if (Template != null)
		{
			SPMobileTemplateContainer sPMobileTemplateContainer = new SPMobileTemplateContainer();
			sPMobileTemplateContainer.Field = targetField;
			Template.InstantiateIn(sPMobileTemplateContainer);
			TryCreateFieldDirectionPanel(SPMobileUtility.GetFieldDirection(List, targetField));
			DirectionPanelChildren.Add(sPMobileTemplateContainer);
		}
	}

	protected void TryCreateFieldDirectionPanel(SPMobileTextDirection direction)
	{
		if (direction == SPMobileTextDirection.None)
		{
			m_directionPanelChildren = Controls;
			return;
		}
		SPMobileControlContainer sPMobileControlContainer = new SPMobileControlContainer();
		sPMobileControlContainer.Direction = direction;
		Controls.Add(sPMobileControlContainer);
		m_directionPanelChildren = sPMobileControlContainer.Controls;
	}

	protected virtual void CreateChildControlsForModStat()
	{
		if (!RenderModerationStatusField || List == null || List.Fields == null)
		{
			return;
		}
		string strName = "_ModerationStatus";
		SPField fieldByInternalName = List.Fields.GetFieldByInternalName(strName, bThrowException: false);
		if (fieldByInternalName != null && List.EnableModeration)
		{
			string fieldValueAsText = fieldByInternalName.GetFieldValueAsText(Item[fieldByInternalName.InternalName]);
			if (!string.IsNullOrEmpty(fieldValueAsText) && PageType == PAGETYPE.PAGE_DISPLAYFORM)
			{
				InstantiateFormFieldSeparator();
				InstantiateFormField(fieldByInternalName);
			}
		}
	}

	protected virtual void CreateChildControlsForAttachments()
	{
		if (List == null || List.Fields == null)
		{
			return;
		}
		string strName = "Attachments";
		SPField fieldByInternalName = List.Fields.GetFieldByInternalName(strName, bThrowException: false);
		if (fieldByInternalName != null)
		{
			string fieldValueAsText = fieldByInternalName.GetFieldValueAsText(Item[fieldByInternalName.InternalName]);
			if (!string.IsNullOrEmpty(fieldValueAsText) && Convert.ToBoolean(fieldValueAsText, CultureInfo.InvariantCulture) && (PageType == PAGETYPE.PAGE_EDITFORM || PageType == PAGETYPE.PAGE_DISPLAYFORM))
			{
				InstantiateFormFieldSeparator();
				InstantiateFormField(fieldByInternalName);
			}
		}
	}

	protected virtual void CreateChildControlsForListForm()
	{
		if (ListFormFields == null)
		{
			return;
		}
		int num = 0;
		bool flag = false;
		foreach (SPField listFormField in ListFormFields)
		{
			if (listFormField != null && !IsFormFieldExcluded(listFormField) && listFormField.Type != SPFieldType.Attachments)
			{
				if (NeedEllipsisRendering && num >= SubControlNumberLimit)
				{
					break;
				}
				num++;
				if (flag)
				{
					InstantiateFormFieldSeparator();
				}
				else
				{
					flag = true;
				}
				InstantiateFormField(listFormField);
			}
		}
		if (!NeedEllipsisRendering || num < SubControlNumberLimit)
		{
			CreateChildControlsForModStat();
		}
	}

	protected virtual bool IsVisibleField(SPField field)
	{
		if (field.Hidden)
		{
			return false;
		}
		bool flag = PageType == PAGETYPE.PAGE_NEWFORM && field.ShowInNewForm.Equals(false);
		bool flag2 = PageType == PAGETYPE.PAGE_EDITFORM && field.ShowInEditForm.Equals(false);
		bool flag3 = PageType == PAGETYPE.PAGE_DISPLAYFORM && field.ShowInDisplayForm.Equals(false);
		if (flag || flag2 || flag3)
		{
			return false;
		}
		bool flag4 = PageType == PAGETYPE.PAGE_DISPLAYFORM;
		if (field.ReadOnlyField && (field.Type != SPFieldType.Calculated || !flag4))
		{
			if (field.Type == SPFieldType.Lookup && flag4)
			{
				SPFieldLookup sPFieldLookup = field as SPFieldLookup;
				if (sPFieldLookup.CountRelated || sPFieldLookup.IsDependentLookup)
				{
					return true;
				}
			}
			if (field.HasExternalDataSource && field.ShowInDisplayForm.HasValue && field.ShowInDisplayForm.Value)
			{
				return true;
			}
			return false;
		}
		return true;
	}

	protected virtual void CreateChildControlsForListView()
	{
		string fieldSeparatorTemplateName = FieldSeparatorTemplateName;
		bool flag = SPMobileUtility.IsValidTemplateName(fieldSeparatorTemplateName);
		bool flag2 = false;
		foreach (string viewField in View.ViewFields)
		{
			SPField fieldByInternalName = List.Fields.GetFieldByInternalName(viewField);
			if (SPMobileUtility.IsViewFieldExcluded(fieldByInternalName))
			{
				continue;
			}
			if (flag2)
			{
				if (flag)
				{
					TemplateName = fieldSeparatorTemplateName;
					if (Template != null)
					{
						SPMobileTemplateContainer sPMobileTemplateContainer = new SPMobileTemplateContainer();
						Template.InstantiateIn(sPMobileTemplateContainer);
						DirectionPanelChildren.Add(sPMobileTemplateContainer);
					}
				}
			}
			else
			{
				flag2 = true;
			}
			InstantiateFormField(fieldByInternalName);
		}
	}

	[Obsolete("Use SPMobileUtility.IsViewFieldExcluded(SPField) instead.")]
	protected virtual bool IsViewFieldExcluded(SPField field)
	{
		if (field.Type == SPFieldType.Attachments || field.Type == SPFieldType.CrossProjectLink || field.Type == SPFieldType.Recurrence || (field.Type == SPFieldType.Boolean && field.InternalName == "Confidential") || (field.Type == SPFieldType.Computed && !IsComputedFieldSupported(field)))
		{
			return true;
		}
		return false;
	}

	[Obsolete("Use SPMobileUtility.IsSupportedComputedField(SPField) instead.")]
	protected virtual bool IsComputedFieldSupported(SPField field)
	{
		return SPMobileUtility.IsSupportedComputedField(field);
	}

	protected virtual bool IsFormFieldExcluded(SPField field)
	{
		if (field == null)
		{
			throw new ArgumentNullException("field");
		}
		if (m_excludedFormFields.Contains(field.Type))
		{
			return true;
		}
		bool flag = field.Type == SPFieldType.Computed && field.InternalName == "ContentType";
		bool flag2 = field.Type == SPFieldType.Integer && field.InternalName == "RelatedIssue";
		bool flag3 = field.Type == SPFieldType.Computed && field.InternalName == "PreviewOnForm";
		bool flag4 = field.InternalName == "Facilities";
		bool flag5 = field.InternalName == "FreeBusy";
		bool flag6 = field.InternalName == "Overbook";
		if (!IsVisibleField(field) || flag || flag2 || flag3 || flag4 || flag5 || flag6)
		{
			return true;
		}
		return false;
	}
}
