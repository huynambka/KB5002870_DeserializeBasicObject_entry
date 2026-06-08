using System;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Workflow;

[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
[Serializable]
internal class SPWorkflowTemplateIdSet : SPAutoSerializingObject
{
	[Persisted]
	private Guid m_templateId;

	[Persisted]
	private Guid m_baseId;

	[Persisted]
	private string m_workflowClass;

	[Persisted]
	private string m_workflowAssm;

	[Persisted]
	private string m_codeBesideClass;

	[Persisted]
	private string m_codeBesideAssm;

	[Persisted]
	private string m_hostServiceClass;

	[Persisted]
	private string m_engineClass;

	[Persisted]
	private string m_hostServiceAssm;

	[Persisted]
	private string m_engineAssm;

	private static readonly string m_defaultWorkflowClassName = typeof(SPWinOeWorkflow).FullName;

	private static readonly string m_defaultWorkflowAssemblyName = typeof(SPWinOeWorkflow).Assembly.FullName;

	private static readonly string m_defaultHostClassName = typeof(SPWinOeHostServices).FullName;

	private static readonly string m_defaultHostAssemblyName = typeof(SPWinOeHostServices).Assembly.FullName;

	private static readonly string m_defaultEngineClassName = typeof(SPWinOeEngine).FullName;

	private static readonly string m_defaultEngineAssemblyName = typeof(SPWinOeEngine).Assembly.FullName;

	internal Guid TemplateId
	{
		get
		{
			return m_templateId;
		}
		set
		{
			m_templateId = value;
		}
	}

	internal Guid BaseId
	{
		get
		{
			return m_baseId;
		}
		set
		{
			m_baseId = value;
		}
	}

	internal string WorkflowClass
	{
		get
		{
			return m_workflowClass;
		}
		set
		{
			m_workflowClass = value;
		}
	}

	internal string WorkflowAssm
	{
		get
		{
			return m_workflowAssm;
		}
		set
		{
			m_workflowAssm = value;
		}
	}

	internal string CodeBesideClass
	{
		get
		{
			return m_codeBesideClass;
		}
		set
		{
			m_codeBesideClass = value;
		}
	}

	internal string CodeBesideAssm
	{
		get
		{
			return m_codeBesideAssm;
		}
		set
		{
			m_codeBesideAssm = value;
		}
	}

	internal string HostServiceClass
	{
		get
		{
			return m_hostServiceClass;
		}
		set
		{
			m_hostServiceClass = value;
		}
	}

	internal string HostServiceAssm
	{
		get
		{
			return m_hostServiceAssm;
		}
		set
		{
			m_hostServiceAssm = value;
		}
	}

	internal string EngineClass
	{
		get
		{
			return m_engineClass;
		}
		set
		{
			m_engineClass = value;
		}
	}

	internal string EngineAssm
	{
		get
		{
			return m_engineAssm;
		}
		set
		{
			m_engineAssm = value;
		}
	}

	internal string Xml
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			XmlTextWriter xmlTextWriter = new XmlTextWriter(new StringWriter(stringBuilder, CultureInfo.InvariantCulture));
			xmlTextWriter.WriteStartElement("WorkflowTemplateIdSet");
			xmlTextWriter.WriteAttributeString("TemplateId", TemplateId.ToString());
			xmlTextWriter.WriteAttributeString("BaseId", BaseId.ToString());
			xmlTextWriter.WriteAttributeString("WorkflowClass", WorkflowClass);
			xmlTextWriter.WriteAttributeString("WorkflowAssm", WorkflowAssm);
			xmlTextWriter.WriteAttributeString("CodeBesideClass", CodeBesideClass);
			xmlTextWriter.WriteAttributeString("CodeBesideAssm", CodeBesideAssm);
			xmlTextWriter.WriteAttributeString("HostServiceClass", HostServiceClass);
			xmlTextWriter.WriteAttributeString("HostServiceAssm", HostServiceAssm);
			xmlTextWriter.WriteAttributeString("EngineClass", EngineClass);
			xmlTextWriter.WriteAttributeString("EngineAssm", EngineAssm);
			xmlTextWriter.WriteEndElement();
			return stringBuilder.ToString();
		}
	}

	public SPWorkflowTemplateIdSet()
	{
	}

	internal SPWorkflowTemplateIdSet(Guid templateId, Guid baseId, string workflowClass, string workflowAssm, string codeBesideClass, string codeBesideAssm, string hostClass, string hostAssm, string engineClass, string engineAssm)
	{
		m_templateId = templateId;
		m_baseId = baseId;
		if (workflowAssm != null && workflowClass != null)
		{
			m_workflowClass = workflowClass;
			m_workflowAssm = workflowAssm;
		}
		else
		{
			m_workflowClass = ((workflowClass == null) ? m_defaultWorkflowClassName : workflowClass);
			m_workflowAssm = workflowAssm;
		}
		if (m_workflowClass.Contains("SPWinOe") && codeBesideAssm == null)
		{
			throw new ArgumentNullException();
		}
		m_codeBesideClass = codeBesideClass;
		m_codeBesideAssm = codeBesideAssm;
		if (m_workflowClass.Contains("SPWinOe") && (hostClass == null || hostClass == m_defaultHostClassName))
		{
			m_hostServiceClass = ((hostClass == null) ? m_defaultHostClassName : hostClass);
			m_hostServiceAssm = ((hostAssm == null) ? m_defaultHostAssemblyName : hostAssm);
		}
		else
		{
			m_hostServiceClass = hostClass;
			m_hostServiceAssm = hostAssm;
		}
		if (m_workflowClass.Contains("SPWinOe") && (engineClass == null || engineClass == m_defaultEngineClassName))
		{
			m_engineClass = ((engineClass == null) ? m_defaultEngineClassName : engineClass);
			m_engineAssm = ((engineAssm == null) ? m_defaultEngineAssemblyName : engineAssm);
			return;
		}
		if (engineClass == null || engineAssm == null)
		{
			throw new ArgumentNullException();
		}
		m_engineClass = engineClass;
		m_engineAssm = engineAssm;
	}

	internal SPWorkflowTemplateIdSet(Guid templateId, string codeBesideClass, string codeBesideAssm)
	{
		m_templateId = templateId;
		m_baseId = templateId;
		m_codeBesideClass = codeBesideClass;
		m_codeBesideAssm = codeBesideAssm;
		m_workflowClass = m_defaultWorkflowClassName;
		m_engineClass = m_defaultEngineClassName;
		m_hostServiceClass = m_defaultHostClassName;
	}

	internal SPWorkflowTemplateIdSet CreateNewAssociation()
	{
		return Factory(Guid.NewGuid());
	}

	internal SPWorkflowTemplateIdSet Factory(Guid id)
	{
		return new SPWorkflowTemplateIdSet(id, m_baseId, m_workflowClass, m_workflowAssm, m_codeBesideClass, m_codeBesideAssm, m_hostServiceClass, m_hostServiceAssm, m_engineClass, m_engineAssm);
	}
}
