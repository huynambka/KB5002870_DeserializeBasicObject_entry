using System;

namespace Microsoft.SharePoint.Administration.Backup;

internal abstract class SPBackupRestoreHelper
{
	private SPBackupRestoreInformation m_Information;

	public SPBackupRestoreInformation Information => m_Information;

	public string Name
	{
		get
		{
			return Information.GetParameter("SPName");
		}
		internal set
		{
			Information.SetParameter("SPName", Trim(value));
		}
	}

	public string Location
	{
		get
		{
			return Information.GetParameter("SPLocation");
		}
		set
		{
			Information.SetParameter("SPLocation", Trim(value));
		}
	}

	public string Server
	{
		get
		{
			return Information.GetParameter("SPServer");
		}
		internal set
		{
			Information.SetParameter("SPServer", Trim(value));
		}
	}

	public string NewName => GetNewValue("SPName");

	public string NewLocation => GetNewValue("SPLocation");

	public string NewServer => GetNewValue("SPServer");

	public bool HasNewName => !string.IsNullOrEmpty(NewName);

	public bool HasNewLocation => !string.IsNullOrEmpty(NewLocation);

	public bool HasNewServer => !string.IsNullOrEmpty(NewServer);

	protected SPBackupRestoreHelper(SPBackupRestoreInformation info)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		m_Information = info;
	}

	protected SPBackupRestoreHelper(SPBackupRestoreInformation info, string server, string location, string name)
		: this(info)
	{
		Server = server;
		Location = location;
		Name = name;
	}

	protected string Trim(string value)
	{
		if (!string.IsNullOrEmpty(value))
		{
			return value.Trim();
		}
		return value;
	}

	protected string GetNewValue(string key)
	{
		SPBackupRestoreParameter parameterObject = Information.GetParameterObject(key);
		if (parameterObject != null)
		{
			return parameterObject.InputValue;
		}
		return string.Empty;
	}
}
