using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ParseChildren(true)]
[PersistChildren(false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class TemplateBasedControl : SPControl, INamingContainer
{
	private SPContext m_renderContext;

	private SPWeb m_web;

	private string m_templateName;

	private string m_alternateTemplateName;

	private ITemplate m_template;

	private ITemplate m_customTemplate;

	private ITemplate m_alternateTemplate;

	private ITemplate m_customAlternateTemplate;

	private TemplateContainer m_templateContainer;

	private TemplateOverride m_templateOverride;

	public SPContext RenderContext
	{
		get
		{
			if (m_renderContext == null)
			{
				TemplateBasedControl parentTemplateBasedControl = GetParentTemplateBasedControl(this);
				if (parentTemplateBasedControl != null)
				{
					m_renderContext = parentTemplateBasedControl.RenderContext;
				}
				else
				{
					m_renderContext = SPContext.Current;
				}
			}
			return m_renderContext;
		}
		set
		{
			m_renderContext = value;
		}
	}

	public virtual SPWeb Web
	{
		get
		{
			if (m_web == null)
			{
				if (m_renderContext != null)
				{
					m_web = m_renderContext.Web;
				}
				else
				{
					m_web = SPControl.GetContextWeb(Context);
				}
			}
			return m_web;
		}
	}

	public override int Version
	{
		get
		{
			return Web.UIVersion;
		}
		set
		{
		}
	}

	protected virtual string DefaultTemplateName => null;

	protected virtual string DefaultAlternateTemplateName => null;

	public string TemplateName
	{
		get
		{
			if (m_templateName == null)
			{
				m_templateName = DefaultTemplateName;
			}
			return m_templateName;
		}
		set
		{
			m_templateName = value;
		}
	}

	public string AlternateTemplateName
	{
		get
		{
			if (m_alternateTemplateName == null)
			{
				m_alternateTemplateName = DefaultAlternateTemplateName;
			}
			return m_alternateTemplateName;
		}
		set
		{
			m_alternateTemplateName = value;
		}
	}

	[TemplateContainer(typeof(TemplateBasedControl))]
	public ITemplate Template
	{
		get
		{
			if (m_template == null && TemplateName != null)
			{
				m_template = SPControlTemplateManager.GetTemplateByName(TemplateName);
			}
			return m_template;
		}
		set
		{
			m_template = value;
		}
	}

	[PersistenceMode(PersistenceMode.InnerProperty)]
	[TemplateContainer(typeof(TemplateBasedControl))]
	public ITemplate CustomTemplate
	{
		get
		{
			return m_customTemplate;
		}
		set
		{
			m_customTemplate = value;
			m_template = value;
		}
	}

	[TemplateContainer(typeof(TemplateContainer))]
	public ITemplate AlternateTemplate
	{
		get
		{
			if (m_alternateTemplate == null && AlternateTemplateName != null)
			{
				m_alternateTemplate = SPControlTemplateManager.GetTemplateByName(AlternateTemplateName);
			}
			return m_alternateTemplate;
		}
		set
		{
			m_alternateTemplate = value;
		}
	}

	[PersistenceMode(PersistenceMode.InnerProperty)]
	[TemplateContainer(typeof(TemplateContainer))]
	public ITemplate CustomAlternateTemplate
	{
		get
		{
			return m_customAlternateTemplate;
		}
		set
		{
			m_customAlternateTemplate = value;
			m_alternateTemplate = value;
		}
	}

	protected virtual ITemplate ControlTemplate => Template;

	public virtual TemplateContainer TemplateContainer
	{
		get
		{
			if (m_templateContainer == null)
			{
				m_templateContainer = new TemplateContainer();
			}
			return m_templateContainer;
		}
	}

	protected TemplateOverride TemplateOverride
	{
		get
		{
			return m_templateOverride;
		}
		set
		{
			m_templateOverride = value;
		}
	}

	public override ControlCollection Controls
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			EnsureChildControls();
			return base.Controls;
		}
	}

	public static TemplateBasedControl GetParentTemplateBasedControl(Control control)
	{
		if (control != null)
		{
			Control parent = control.Parent;
			while (parent != null && !(parent is HtmlForm))
			{
				if (parent is TemplateBasedControl)
				{
					return (TemplateBasedControl)parent;
				}
				parent = parent.Parent;
			}
		}
		return null;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		EnsureChildControls();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		List<ITemplate> list = new List<ITemplate>();
		if (TemplateOverride == TemplateOverride.None && ControlTemplate != null)
		{
			list.Add(ControlTemplate);
		}
		else if (TemplateOverride == TemplateOverride.Template || (TemplateOverride == TemplateOverride.Both && Template != null))
		{
			list.Add(Template);
		}
		else if (TemplateOverride == TemplateOverride.AlternateTemplate || (TemplateOverride == TemplateOverride.Both && AlternateTemplate != null))
		{
			list.Add(AlternateTemplate);
		}
		if (list.Count > 0)
		{
			Controls.Clear();
			foreach (ITemplate item in list)
			{
				if (item != null && TemplateContainer != null)
				{
					item.InstantiateIn(TemplateContainer);
				}
			}
			Controls.Add(TemplateContainer);
		}
		else
		{
			base.CreateChildControls();
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		EnsureChildControls();
		base.Render(output);
	}
}
