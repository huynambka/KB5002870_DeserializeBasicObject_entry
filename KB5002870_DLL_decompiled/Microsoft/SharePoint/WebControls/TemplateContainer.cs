using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class TemplateContainer : TemplateBasedControl
{
	private string m_fieldName;

	private SPControlMode m_renderMode;

	private SPContext m_renderContext;

	internal string FieldName
	{
		get
		{
			if (m_fieldName == null)
			{
				Control parentTemplateBasedControl = TemplateBasedControl.GetParentTemplateBasedControl(this);
				while (parentTemplateBasedControl != null && !(parentTemplateBasedControl is FieldMetadata))
				{
					parentTemplateBasedControl = TemplateBasedControl.GetParentTemplateBasedControl(parentTemplateBasedControl);
				}
				if (parentTemplateBasedControl is FieldMetadata)
				{
					m_fieldName = ((FieldMetadata)parentTemplateBasedControl).FieldName;
				}
			}
			return m_fieldName;
		}
		set
		{
			m_fieldName = value;
		}
	}

	internal SPControlMode ControlMode
	{
		get
		{
			if (m_renderMode == SPControlMode.Invalid)
			{
				Control parentFormComponentControl = FormControlHelper.GetParentFormComponentControl(this);
				if (parentFormComponentControl != null)
				{
					if (parentFormComponentControl is FormComponent)
					{
						m_renderMode = ((FormComponent)parentFormComponentControl).ControlMode;
					}
					else
					{
						m_renderMode = ((TemplateContainer)parentFormComponentControl).ControlMode;
					}
				}
			}
			return m_renderMode;
		}
		set
		{
			m_renderMode = value;
		}
	}

	internal SPContext ItemContext
	{
		get
		{
			if (m_renderContext == null)
			{
				Control parentFormComponentControl = FormControlHelper.GetParentFormComponentControl(this);
				if (parentFormComponentControl != null)
				{
					if (parentFormComponentControl is FormComponent)
					{
						m_renderContext = ((FormComponent)parentFormComponentControl).ItemContext;
					}
					else
					{
						m_renderContext = ((TemplateContainer)parentFormComponentControl).ItemContext;
					}
				}
			}
			return m_renderContext;
		}
		set
		{
			m_renderContext = value;
		}
	}
}
