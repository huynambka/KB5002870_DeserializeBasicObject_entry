using System;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Administration;

[Guid("E3202813-4C6E-428f-ACAB-8781CD11B4C8")]
internal sealed class ProjectProvisionSettings : SPPersistedObject
{
	[Persisted]
	private string m_Admin;

	[Persisted]
	private string m_Password;

	[Persisted]
	private Guid m_ParentWebApp;

	[Persisted]
	private string m_Path;

	[Persisted]
	private string m_PathOrig;

	[Persisted]
	private int m_Lcid;

	[Persisted]
	private int m_Operation;

	[Persisted]
	private int m_Status;

	[Persisted]
	private bool m_HostHeaderIsSiteName;

	[Persisted]
	private Guid m_SiteId;

	[Persisted]
	private string m_StatusText;

	[Persisted]
	private SPQuota m_Quota;

	[Persisted]
	private string m_ProjectServerConn;

	public string Admin
	{
		get
		{
			return m_Admin;
		}
		set
		{
			m_Admin = value;
		}
	}

	public string Password
	{
		get
		{
			return m_Password;
		}
		set
		{
			m_Password = value;
		}
	}

	public Guid ParentWebApplication
	{
		get
		{
			return m_ParentWebApp;
		}
		set
		{
			m_ParentWebApp = value;
		}
	}

	public string UrlPath
	{
		get
		{
			return m_Path;
		}
		set
		{
			m_Path = value;
		}
	}

	public string UrlPathOrig
	{
		get
		{
			return m_PathOrig ?? m_Path;
		}
		set
		{
			m_PathOrig = value;
		}
	}

	public bool HostHeaderIsSiteName
	{
		get
		{
			return m_HostHeaderIsSiteName;
		}
		set
		{
			m_HostHeaderIsSiteName = value;
		}
	}

	public string ProjectServerConnectionString
	{
		get
		{
			return m_ProjectServerConn;
		}
		set
		{
			m_ProjectServerConn = value;
		}
	}

	public int Lcid
	{
		get
		{
			return m_Lcid;
		}
		set
		{
			m_Lcid = value;
		}
	}

	public Guid SiteId
	{
		get
		{
			return m_SiteId;
		}
		set
		{
			m_SiteId = value;
		}
	}

	public ProjectProvisionType Operation
	{
		get
		{
			return (ProjectProvisionType)m_Operation;
		}
		set
		{
			m_Operation = (int)value;
		}
	}

	public ProjectProvisionStatusType ProvisionStatus
	{
		get
		{
			return (ProjectProvisionStatusType)m_Status;
		}
		set
		{
			m_Status = (int)value;
		}
	}

	public string ProvisionStatusText
	{
		get
		{
			return m_StatusText;
		}
		set
		{
			m_StatusText = value;
		}
	}

	public SPQuota Quota
	{
		get
		{
			return m_Quota;
		}
		set
		{
			m_Quota = value;
		}
	}

	public ProjectProvisionSettings()
	{
	}

	internal ProjectProvisionSettings(string name, SPPersistedObject parent)
		: base(name, parent)
	{
		m_Admin = (m_Password = (m_Path = string.Empty));
		m_ProjectServerConn = string.Empty;
		m_Status = 6;
		m_ParentWebApp = Guid.Empty;
	}

	public ProjectProvisionSettings(string name, PsiServiceApplication parent)
		: this(name, (SPPersistedObject)(object)parent)
	{
	}

	public void SetStatus(ProjectProvisionStatusType status)
	{
		if (m_Status != (int)status)
		{
			m_Status = (int)status;
			m_StatusText = ProvisionStatusToString(status);
			((SPPersistedObject)this).Update();
		}
	}

	public void SetStatus(ProjectProvisionStatusType status, string updateInfo)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(ProvisionStatusToString(status));
		stringBuilder.AppendLine(": ");
		stringBuilder.Append(updateInfo);
		m_StatusText = stringBuilder.ToString();
		m_Status = (int)status;
		((SPPersistedObject)this).Update();
	}

	public void CacheStatus(ProjectProvisionStatusType status)
	{
		if (m_Status != (int)status)
		{
			m_Status = (int)status;
			m_StatusText = ProvisionStatusToString(status);
		}
	}

	internal static string ProvisionStatusToString(ProjectProvisionStatusType type)
	{
		return type switch
		{
			ProjectProvisionStatusType.InProgress => PrjAdminResourceManager.GetLocalizedString("ProvStatus_InProgress"), 
			ProjectProvisionStatusType.InProgressCreatingWebSite => PrjAdminResourceManager.GetLocalizedString("ProvStatus_InProgressCreatingWebSite"), 
			ProjectProvisionStatusType.InProgressProvisioningDbs => PrjAdminResourceManager.GetLocalizedString("ProvStatus_InProgressProvisioningDbs"), 
			ProjectProvisionStatusType.InProgressPostProvisionSetup => PrjAdminResourceManager.GetLocalizedString("ProvStatus_InProgressPostProvisionSetup"), 
			ProjectProvisionStatusType.InProgressReportCenterSetup => PrjAdminResourceManager.GetLocalizedString("ProvStatus_InProgressReportCenterSetup"), 
			ProjectProvisionStatusType.NotStarted => PrjAdminResourceManager.GetLocalizedString("ProvStatus_NotStarted"), 
			ProjectProvisionStatusType.Failed => PrjAdminResourceManager.GetLocalizedString("ProvStatus_Failed"), 
			_ => string.Empty, 
		};
	}
}
