using Microsoft.Web.Administration;

namespace Microsoft.Office.Server.Metabase;

internal class VirtualDirectory : MetabaseObject
{
	private Application m_Application;

	public Application InternalApplication
	{
		get
		{
			return m_Application;
		}
		set
		{
			m_Application = value;
		}
	}

	public bool IsApplication => true;

	public string ApplicationPoolName
	{
		get
		{
			return m_Application.ApplicationPoolName;
		}
		set
		{
			m_Application.ApplicationPoolName = value;
		}
	}

	public string Path
	{
		get
		{
			return ((ConfigurationElementCollectionBase<VirtualDirectory>)(object)m_Application.VirtualDirectories)[0].PhysicalPath;
		}
		set
		{
			((ConfigurationElementCollectionBase<VirtualDirectory>)(object)m_Application.VirtualDirectories)[0].PhysicalPath = value;
		}
	}

	public VirtualDirectory()
	{
	}

	public VirtualDirectory(Application application)
	{
		m_Application = application;
	}

	private string GetApplicationPath()
	{
		return m_Application.Path;
	}
}
