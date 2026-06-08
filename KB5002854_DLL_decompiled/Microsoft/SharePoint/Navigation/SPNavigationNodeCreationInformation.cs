using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Navigation;

[ClientCallableType(Name = "NavigationNodeCreationInformation", ServerTypeId = "{7aaaa605-79a9-4fda-ae1e-db952e5083e0}", ValueObject = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SPNavigationNodeCreationInformation
{
	private string m_title;

	private string m_url;

	private bool m_isExternal;

	private SPNavigationNode m_previousNode;

	private bool m_asLastNode;

	[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 256)]
	[ClientCallable]
	public string Title
	{
		get
		{
			return m_title;
		}
		set
		{
			m_title = value;
		}
	}

	[ClientCallable]
	public string Url
	{
		get
		{
			return m_url;
		}
		set
		{
			m_url = value;
		}
	}

	[ClientCallable]
	public bool IsExternal
	{
		get
		{
			return m_isExternal;
		}
		set
		{
			m_isExternal = value;
		}
	}

	[ClientCallable]
	public SPNavigationNode PreviousNode
	{
		get
		{
			return m_previousNode;
		}
		set
		{
			m_previousNode = value;
		}
	}

	[ClientCallable]
	public bool AsLastNode
	{
		get
		{
			return m_asLastNode;
		}
		set
		{
			m_asLastNode = value;
		}
	}
}
