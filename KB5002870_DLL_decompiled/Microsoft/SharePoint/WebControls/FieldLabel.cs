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
[ParseChildren(true)]
[PersistChildren(false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class FieldLabel : FieldMetadata
{
	private static readonly Guid DipMinTemplateKillSwitchId = new Guid("e6adafb9-cfed-42f9-97fb-9395cd09402c");

	private string m_displayTemplateName;

	private ITemplate m_displayTemplate;

	protected override string DefaultTemplateName
	{
		get
		{
			if (!SPKillSwitch.IsActivated(DipMinTemplateKillSwitchId, "03/24/2017", "InfoPath_DipReplacement"))
			{
				if (SPRequestParameterUtility.HasParameter(HttpContext.Current.Request, "Minimized"))
				{
					return "FieldLabelDefaultMin";
				}
				return "FieldLabelDefault";
			}
			return "FieldLabelDefault";
		}
	}

	protected override string DefaultAlternateTemplateName
	{
		get
		{
			if (!SPKillSwitch.IsActivated(DipMinTemplateKillSwitchId, "03/24/2017", "InfoPath_DipReplacement"))
			{
				if (SPRequestParameterUtility.HasParameter(HttpContext.Current.Request, "Minimized"))
				{
					return "FieldLabelRequiredMin";
				}
				return "FieldLabelRequired";
			}
			return "FieldLabelRequired";
		}
	}

	protected virtual string DefaultDisplayTemplateName => "FieldLabelForDisplay";

	public string DisplayTemplateName
	{
		get
		{
			if (m_displayTemplateName == null)
			{
				m_displayTemplateName = DefaultDisplayTemplateName;
			}
			return m_displayTemplateName;
		}
		set
		{
			m_displayTemplateName = value;
		}
	}

	[TemplateContainer(typeof(FormComponent))]
	public ITemplate DisplayTemplate
	{
		get
		{
			if (m_displayTemplate == null && DisplayTemplateName != null)
			{
				m_displayTemplate = SPControlTemplateManager.GetTemplateByName(DisplayTemplateName);
			}
			return m_displayTemplate;
		}
		set
		{
			m_displayTemplate = value;
		}
	}

	protected override ITemplate ControlTemplate
	{
		get
		{
			if (Field == null)
			{
				return null;
			}
			if (base.ControlMode == SPControlMode.Display)
			{
				return DisplayTemplate;
			}
			if (Field.Required)
			{
				return base.AlternateTemplate;
			}
			return base.Template;
		}
	}
}
