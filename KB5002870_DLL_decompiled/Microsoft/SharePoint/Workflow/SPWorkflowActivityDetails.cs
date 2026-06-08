using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Workflow;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPWorkflowActivityDetails
{
	private string m_type;

	private string m_name;

	private SPWorkflowActivityStatus m_status;

	private string m_shapeId;

	private string m_extendedActivityDetails;

	public string Type
	{
		get
		{
			return m_type;
		}
		set
		{
			m_type = value;
		}
	}

	public string Name
	{
		get
		{
			return m_name;
		}
		set
		{
			m_name = value;
		}
	}

	public SPWorkflowActivityStatus Status
	{
		get
		{
			return m_status;
		}
		set
		{
			m_status = value;
		}
	}

	public string ShapeId
	{
		get
		{
			return m_shapeId;
		}
		set
		{
			m_shapeId = value;
		}
	}

	public string ExtendedActivityDetails
	{
		get
		{
			return m_extendedActivityDetails;
		}
		set
		{
			m_extendedActivityDetails = value;
		}
	}
}
