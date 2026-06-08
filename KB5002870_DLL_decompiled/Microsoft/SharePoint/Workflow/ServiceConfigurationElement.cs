using System;
using System.Configuration;
using System.Globalization;
using System.Reflection;

namespace Microsoft.SharePoint.Workflow;

internal sealed class ServiceConfigurationElement : ConfigurationElement
{
	private Type m_classType;

	private object m_class;

	private Assembly m_assembly;

	[ConfigurationProperty("Class", IsRequired = true)]
	public string Class
	{
		get
		{
			return (string)base["Class"];
		}
		set
		{
			base["Class"] = value;
		}
	}

	[ConfigurationProperty("Assembly", IsRequired = true)]
	public string Assembly
	{
		get
		{
			return (string)base["Assembly"];
		}
		set
		{
			base["Assembly"] = value;
		}
	}

	internal Type ClassType
	{
		get
		{
			if (m_classType == null)
			{
				if (m_class != null)
				{
					m_classType = ClassObject.GetType();
				}
				else
				{
					m_classType = AssemblyObject.GetType(Class);
				}
			}
			return m_classType;
		}
	}

	internal SPWorkflowExternalDataExchangeService ClassObject
	{
		get
		{
			if (m_class == null)
			{
				m_class = AssemblyObject.CreateInstance(Class, ignoreCase: false, BindingFlags.Default, null, null, CultureInfo.CurrentCulture, null);
			}
			return m_class as SPWorkflowExternalDataExchangeService;
		}
		set
		{
			m_class = value;
		}
	}

	internal Assembly AssemblyObject
	{
		get
		{
			if (m_assembly == null)
			{
				m_assembly = System.Reflection.Assembly.Load(Assembly);
			}
			return m_assembly;
		}
	}
}
