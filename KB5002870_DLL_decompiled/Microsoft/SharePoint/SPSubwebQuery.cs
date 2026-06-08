using System.ComponentModel;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "SubwebQuery", ServerTypeId = "{e3a4d63c-876b-4e24-a972-7664437146fe}", ValueObject = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SPSubwebQuery
{
	private int m_webTemplateFilter = -1;

	private int m_configurationFilter = -1;

	[ClientCallable]
	[DefaultValue(-1)]
	public int WebTemplateFilter
	{
		get
		{
			return m_webTemplateFilter;
		}
		set
		{
			m_webTemplateFilter = value;
		}
	}

	[ClientCallable]
	[DefaultValue(-1)]
	public int ConfigurationFilter
	{
		get
		{
			return m_configurationFilter;
		}
		set
		{
			m_configurationFilter = value;
		}
	}
}
