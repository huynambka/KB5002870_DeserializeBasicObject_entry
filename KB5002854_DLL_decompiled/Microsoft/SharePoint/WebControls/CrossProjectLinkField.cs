using System;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class CrossProjectLinkField : BaseFieldControl
{
	private CheckBox m_checkboxControl;

	private HyperLink m_hyperLinkControl;

	private Panel m_panel;

	private bool m_bInstanceItem;

	private bool m_bExceptionItem;

	private string m_linkUrlFieldName;

	private string LinkUrlFieldName
	{
		get
		{
			if (string.IsNullOrEmpty(m_linkUrlFieldName))
			{
				m_linkUrlFieldName = SPGlobal.GetFieldRefAttrValueByType(Field.Node, "Name", "LinkURL");
			}
			return m_linkUrlFieldName;
		}
	}

	private string LinkUrl
	{
		get
		{
			string text = null;
			if (ListItem != null)
			{
				object obj = ListItem[LinkUrlFieldName];
				if (obj is string)
				{
					SPFieldUrlValue sPFieldUrlValue = new SPFieldUrlValue(obj as string);
					text = sPFieldUrlValue.Url;
					if (!string.IsNullOrEmpty(text))
					{
						text = text.Replace(", ", ",, ");
					}
				}
			}
			return text;
		}
	}

	public override object Value
	{
		get
		{
			EnsureChildControls();
			if (base.ControlMode != SPControlMode.Display && m_checkboxControl.Checked)
			{
				return true;
			}
			return false;
		}
		set
		{
			if (value != null)
			{
				EnsureChildControls();
				if ((bool)value && (ListItem == null || ListItem[LinkUrlFieldName] != null))
				{
					m_checkboxControl.Checked = true;
				}
				else
				{
					m_checkboxControl.Checked = false;
				}
			}
		}
	}

	protected override string DefaultTemplateName => "CrossProjectLinkField";

	public override void UpdateFieldValueInItem()
	{
		EnsureChildControls();
		if (m_checkboxControl != null && base.ControlMode != SPControlMode.Display && Page.IsPostBack)
		{
			PostBackProcessHelper();
		}
		base.UpdateFieldValueInItem();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void Focus()
	{
		EnsureChildControls();
		m_checkboxControl.Focus();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		SPField field = Field;
		if (field == null)
		{
			return;
		}
		if (base.ControlMode == SPControlMode.Display)
		{
			if (Page.IsPostBack && !string.IsNullOrEmpty(LinkUrl))
			{
				ListItem.SetExtraInfo(LinkUrlFieldName, LinkUrl, "CPLink#");
			}
			return;
		}
		base.CreateChildControls();
		string rawID = SPRequestParameterUtility.GetValue<string>(Context.Request, "ID");
		if (ListItem != null && !string.IsNullOrEmpty(ListItem.RecurrenceID))
		{
			rawID = ListItem.RecurrenceID;
		}
		m_bInstanceItem = SPUtility.IsInstanceID(rawID);
		m_bExceptionItem = SPUtility.IsExceptionID(rawID) || SPUtility.IsDeletedExceptionID(rawID);
		m_checkboxControl = (CheckBox)TemplateContainer.FindControl("CrossProjectLinkField");
		if (m_checkboxControl == null)
		{
			throw new ArgumentException("Corrupted CrossProjectLinkField template.");
		}
		m_checkboxControl.ToolTip = field.Title;
		m_checkboxControl.TabIndex = TabIndex;
		m_checkboxControl.Visible = !m_bInstanceItem && !m_bExceptionItem;
		m_panel = (Panel)TemplateContainer.FindControl("CrossProjectLinkModifyPanel");
		if (m_panel == null)
		{
			throw new ArgumentException("Corrupted CrossProjectLinkField template.");
		}
		if (!m_bInstanceItem && !m_bExceptionItem)
		{
			string fieldRefValueByType = SPGlobal.GetFieldRefValueByType(Field.Node, "LinkURL");
			m_checkboxControl.Text = fieldRefValueByType;
			m_panel.Visible = true;
		}
		else
		{
			m_panel.Visible = false;
		}
		if (base.ControlMode != SPControlMode.Edit || Page.IsPostBack)
		{
			return;
		}
		string fieldAttributeValue = field.GetFieldAttributeValue("Format");
		if (!(fieldAttributeValue == "EventList"))
		{
			return;
		}
		object obj = null;
		object obj2 = null;
		object obj3 = null;
		string linkUrlFieldName = LinkUrlFieldName;
		string fieldRefAttrValueByType = SPGlobal.GetFieldRefAttrValueByType(Field.Node, "Name", "EventType");
		string fieldRefAttrValueByType2 = SPGlobal.GetFieldRefAttrValueByType(Field.Node, "Name", "RecurrenceId");
		if (ListItem == null)
		{
			return;
		}
		obj = ListItem[linkUrlFieldName];
		obj2 = ListItem[fieldRefAttrValueByType];
		obj3 = ListItem[fieldRefAttrValueByType2];
		if (!(obj is string) || string.IsNullOrEmpty(obj as string))
		{
			return;
		}
		m_hyperLinkControl = (HyperLink)TemplateContainer.FindControl("ProjectLink");
		if (m_hyperLinkControl == null)
		{
			throw new ArgumentException("Corrupted CrossProjectLinkField template. Can't find ProjectLink control.");
		}
		SPFieldUrlValue sPFieldUrlValue = new SPFieldUrlValue(obj as string);
		string text = sPFieldUrlValue.Url;
		SPRecurrenceEventType sPRecurrenceEventType = SPRecurrenceEventType.Event_None;
		if (obj2 != null && (sPRecurrenceEventType = (SPRecurrenceEventType)Convert.ToInt32(obj2)) != SPRecurrenceEventType.Event_Single && sPRecurrenceEventType != SPRecurrenceEventType.Event_None)
		{
			string text2 = ((ListItem.IsInstanceId || ListItem.IsExceptionId) ? ListItem.RecurrenceID : string.Empty);
			if (!string.IsNullOrEmpty(text2) && obj3 != null)
			{
				text2 = $"{((DateTime)obj3).Year:d4}{((DateTime)obj3).Month:d2}{((DateTime)obj3).Day:d2}";
			}
			if (!string.IsNullOrEmpty(text2) && Convert.ToInt32(text2) > 0)
			{
				text = ((-1 >= text.IndexOf("?")) ? (text + "?") : (text + "&"));
				text += "InstanceID";
				text += "=";
				text += text2;
			}
		}
		m_hyperLinkControl.Visible = true;
		m_hyperLinkControl.NavigateUrl = text.ToString();
		m_hyperLinkControl.Text = sPFieldUrlValue.Url;
	}

	private void PostBackProcessHelper()
	{
		string text = null;
		string linkUrlFieldName = LinkUrlFieldName;
		if (base.ControlMode == SPControlMode.Edit && ListItem != null)
		{
			text = LinkUrl;
		}
		if (m_checkboxControl.Checked)
		{
			ListItem.SetExtraInfo("NewForms", "1", "NewForms#");
			if (string.IsNullOrEmpty(text))
			{
				base.RedirectUrl = ConstructLink();
			}
			else
			{
				ListItem.SetExtraInfo(linkUrlFieldName, text, "CPLink#");
			}
		}
		if (!m_checkboxControl.Checked && !string.IsNullOrEmpty(text) && ListItem != null)
		{
			ListItem[linkUrlFieldName] = string.Empty;
		}
	}

	private string ConstructLink()
	{
		StringBuilder stringBuilder = new StringBuilder();
		string fieldRefAttrValueByType = SPGlobal.GetFieldRefAttrValueByType(Field.Node, "Name", "LinkURL");
		string fieldRefAttrValueByType2 = SPGlobal.GetFieldRefAttrValueByType(Field.Node, "CreateURL", "LinkURL");
		if (!string.IsNullOrEmpty(fieldRefAttrValueByType2))
		{
			stringBuilder.Append(base.List.ParentWebUrl);
			if (!SPUtilityInternal.StsEndsWith(base.List.ParentWebUrl, "/"))
			{
				stringBuilder.Append("/");
			}
			stringBuilder.Append(SPUtility.GetLayoutsFolder(base.List.ParentWeb) + "/");
			stringBuilder.Append(fieldRefAttrValueByType2);
			stringBuilder.Append("?FieldSource=");
			stringBuilder.Append(Field.InternalName);
			stringBuilder.Append("&CPLinkSource=");
			stringBuilder.Append(fieldRefAttrValueByType);
			stringBuilder.Append("&List=");
			stringBuilder.Append(base.List.InternalName);
			if (ListItem.ID != 0)
			{
				stringBuilder.Append("&Item=");
				stringBuilder.Append(ListItem.ID);
			}
			else
			{
				base.ItemContext.FormContext.NeedIDForNewMWS = true;
			}
			base.ItemContext.FormContext.WantRedirectForMWS = true;
		}
		return stringBuilder.ToString();
	}
}
