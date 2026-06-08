using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPImportContext
{
	private const string s_CallContextCache = "SP_CALL_MIGRATION_CONTEXT_CACHE";

	private SPDeploymentStatus m_DeploymentStatus;

	private bool m_IsRunning;

	private bool m_FixingBrokenLookups;

	private bool m_RetainObjectIdentity;

	public static SPImportContext Current
	{
		get
		{
			SPImportContext sPImportContext = SPThreadContext.GetWithoutCreating<SPImportContext>();
			if (sPImportContext == null)
			{
				sPImportContext = new SPImportContext();
				SPThreadContext.Set(sPImportContext);
			}
			return sPImportContext;
		}
	}

	public SPDeploymentStatus Status
	{
		get
		{
			return m_DeploymentStatus;
		}
		internal set
		{
			m_DeploymentStatus = value;
		}
	}

	public bool IsRunning
	{
		get
		{
			return m_IsRunning;
		}
		internal set
		{
			m_IsRunning = value;
		}
	}

	public bool FixingBrokenLookups
	{
		get
		{
			return m_FixingBrokenLookups;
		}
		internal set
		{
			m_FixingBrokenLookups = value;
		}
	}

	public bool RetainObjectIdentity
	{
		get
		{
			return m_RetainObjectIdentity;
		}
		internal set
		{
			m_RetainObjectIdentity = value;
		}
	}

	private SPImportContext()
	{
	}
}
