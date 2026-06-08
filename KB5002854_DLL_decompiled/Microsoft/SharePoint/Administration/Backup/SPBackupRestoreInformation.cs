using System;
using System.Data.SqlClient;
using System.IO;
using System.Runtime.CompilerServices;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Deployment;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.Backup;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SPBackupRestoreInformation
{
	private const string SPObjectGroup = "SPObjectGroup";

	private SPPercentage m_CurrentProgress;

	private SPBackupRestoreParameterCollection m_Parameters;

	private DateTime m_LastUpdate;

	private SPFileNameGenerator m_FileGenerator;

	private string m_FailureMessage;

	private SPBackupRestore m_BackupRestore;

	private SPBackupRestoreObject m_BackupRestoreObject;

	private bool m_IsReadOnly = true;

	internal bool IsReadOnly
	{
		get
		{
			return m_IsReadOnly;
		}
		set
		{
			m_IsReadOnly = false;
		}
	}

	public SPBackupRestoreObject Self
	{
		get
		{
			return m_BackupRestoreObject;
		}
		internal set
		{
			m_BackupRestoreObject = value;
		}
	}

	public SPBackupRestoreObject BackupRestoreRoot
	{
		get
		{
			SPBackupRestoreObject sPBackupRestoreObject = Self;
			if (sPBackupRestoreObject != null)
			{
				while (sPBackupRestoreObject.Parent != null)
				{
					sPBackupRestoreObject = sPBackupRestoreObject.Parent;
				}
			}
			return sPBackupRestoreObject;
		}
	}

	public SPBackupRestoreObject Parent
	{
		get
		{
			SPBackupRestoreObject result = null;
			if (Self != null)
			{
				result = Self.Parent;
			}
			return result;
		}
	}

	public SPBackupRestoreObjectCollection Children
	{
		get
		{
			SPBackupRestoreObjectCollection result = null;
			if (Self != null)
			{
				result = Self.Children;
			}
			return result;
		}
	}

	public int UpdateProgress => m_BackupRestore.UpdateProgress;

	public string Location => m_BackupRestore.BackupDevice.Location;

	internal SPBackupDevice BackupDevice => m_BackupRestore.BackupDevice;

	[Obsolete("IsRestart is not supported.")]
	public bool IsRestart => false;

	public bool IsBackup => m_BackupRestore.IsBackup;

	public SPBackupMethodType BackupMethod => m_BackupRestore.BackupMethod;

	internal SPBackupRestore BackupRestore => m_BackupRestore;

	public bool IsFailure => !string.IsNullOrEmpty(FailureMessage);

	public string FailureMessage
	{
		get
		{
			return m_FailureMessage;
		}
		set
		{
			m_FailureMessage = value;
		}
	}

	public SPBackupRestoreParameterCollection Parameters => m_Parameters;

	public int CurrentProgress
	{
		get
		{
			return m_CurrentProgress.Value;
		}
		set
		{
			m_LastUpdate = DateTime.UtcNow;
			m_CurrentProgress.Value = value;
			Log(DeploymentLogSeverity.Progress, SPResource.GetString("PercentDone", value));
		}
	}

	public DateTime LastUpdate => m_LastUpdate;

	public string ObjectGroup
	{
		get
		{
			return GetParameter("SPObjectGroup");
		}
		set
		{
			SetParameter("SPObjectGroup", value);
		}
	}

	[MethodImpl(MethodImplOptions.Synchronized)]
	private static string GenerateNextFileName(SPBackupRestore br, SPFileNameGenerator fileGenerator)
	{
		string text = null;
		bool flag = false;
		try
		{
			using (SecurityContext.RevertToSelf())
			{
				while (!flag)
				{
					text = fileGenerator.NextFileName();
					FileInfo fileInfo = new FileInfo(br.BackupDevice.Location + text);
					if (!fileInfo.Exists)
					{
						FileStream fileStream = fileInfo.Create();
						fileStream.Close();
						flag = true;
					}
				}
				return text;
			}
		}
		catch
		{
			throw;
		}
	}

	internal SPBackupRestoreInformation(SPBackupRestore backupRestore, SPBackupRestoreObject self)
	{
		m_BackupRestoreObject = self;
		m_FileGenerator = backupRestore.FileGenerator;
		m_BackupRestore = backupRestore;
		m_Parameters = new SPBackupRestoreParameterCollection();
		m_CurrentProgress = new SPPercentage();
		m_LastUpdate = DateTime.UtcNow;
	}

	public void Log(SqlCommand command)
	{
		if (command == null)
		{
			throw new ArgumentNullException("command");
		}
		Log(DeploymentLogSeverity.Verbose, SPSqlBackupRestoreConnection.SqlCommandToString(command));
	}

	public void Log(SPBackupRestoreLogSeverity severity, string message)
	{
		Log((DeploymentLogSeverity)severity, message);
	}

	public string ReverseFileMapping(string name)
	{
		return Parameters[name].Value;
	}

	public string GenerateFileMapping(string name)
	{
		string text = GenerateNextFileName(m_BackupRestore, m_FileGenerator);
		SetParameter(name, text);
		return text;
	}

	public string GetParameter(string key)
	{
		if (!m_Parameters.Contains(key))
		{
			SPBackupRestoreParameter sPBackupRestoreParameter = null;
			switch (key)
			{
			case "SPNewServer":
				sPBackupRestoreParameter = GetParameterObject("SPServer");
				break;
			case "SPNewLocation":
				sPBackupRestoreParameter = GetParameterObject("SPLocation");
				break;
			case "SPNewName":
				sPBackupRestoreParameter = GetParameterObject("SPName");
				break;
			case "SPNewUserName":
				sPBackupRestoreParameter = GetParameterObject("SPUserName");
				break;
			}
			if (sPBackupRestoreParameter != null && !string.IsNullOrEmpty(sPBackupRestoreParameter.InputValue))
			{
				return sPBackupRestoreParameter.InputValue;
			}
			return string.Empty;
		}
		return m_Parameters[key].Value;
	}

	public SPBackupRestoreParameter GetParameterObject(string key)
	{
		if (!m_Parameters.Contains(key))
		{
			return null;
		}
		return m_Parameters[key];
	}

	internal bool GetParameterAsBool(string key, bool defaultValue)
	{
		bool result = defaultValue;
		string parameter = GetParameter(key);
		if (!string.IsNullOrEmpty(parameter))
		{
			try
			{
				result = bool.Parse(parameter);
			}
			catch (FormatException)
			{
			}
		}
		return result;
	}

	public void SetUserNamePassword(string userName, string password)
	{
		if (!string.IsNullOrEmpty(userName))
		{
			_ = IsReadOnly;
			IsReadOnly = false;
			SetInputValue("SPUserName", userName);
			SetParameter("SPNewPassword", password);
			_ = IsReadOnly;
		}
	}

	public void SetInputValue(string key, string inputValue)
	{
		if (!string.IsNullOrEmpty(key) || !string.IsNullOrEmpty(inputValue))
		{
			if (!m_Parameters.Contains(key))
			{
				m_Parameters.SetParameter(key, inputValue);
			}
			m_Parameters[key].InputValue = inputValue;
		}
	}

	public void SetParameter(string key, object value)
	{
		if (!string.IsNullOrEmpty(key) && value != null)
		{
			if (!string.Equals(key, "SPDescription") && !string.Equals(key, "SPTypeName") && !string.Equals(key, "SPObjectGroup") && IsReadOnly)
			{
				throw new SPException(SPResource.GetString("SetParameterDenied"));
			}
			if (value is SPBackupRestoreParameter)
			{
				m_Parameters[key] = (SPBackupRestoreParameter)value;
			}
			else if (m_Parameters.Contains(key))
			{
				m_Parameters[key].Value = value.ToString();
			}
			else
			{
				m_Parameters[key] = new SPBackupRestoreParameter(key, value.ToString());
			}
		}
	}

	internal SPWebApplication FindRestoredWebApplication(Guid originalId)
	{
		SPBackupRestoreObject sPBackupRestoreObject = Self.Root.FindObject(originalId);
		if (sPBackupRestoreObject == null || !sPBackupRestoreObject.CanRestore || sPBackupRestoreObject.Information.IsFailure)
		{
			return null;
		}
		Guid empty = Guid.Empty;
		string parameter = sPBackupRestoreObject.Information.GetParameter("WebApplicationId");
		empty = ((!string.IsNullOrEmpty(parameter)) ? new Guid(parameter) : originalId);
		return (SPWebApplication)SPFarm.Local.GetObject(empty);
	}

	internal void BackupSPPersistedObjectState()
	{
		SPPersistedObject sPPersistedObject = Self.IBackupRestore as SPPersistedObject;
		if (!(sPPersistedObject == null))
		{
			string filename = GenerateFileMapping(string.Concat(Self.Id, "STATE.xml"));
			SaveXml(sPPersistedObject.GetStateXml(), filename);
		}
	}

	internal void LoadSPPersistedObjectState()
	{
		SPPersistedObject sPPersistedObject = Self.IBackupRestore as SPPersistedObject;
		if (!(sPPersistedObject == null))
		{
			string filename = ReverseFileMapping(string.Concat(Self.Id, "STATE.xml"));
			XmlDocument state = RetrieveXml(filename);
			long version = SPConstants.InvalidRowVersion;
			SPPersistedObject sPPersistedObject2 = null;
			if (SPFarm.Local != null && sPPersistedObject.Id != Guid.Empty)
			{
				sPPersistedObject2 = SPFarm.Local.GetObject(sPPersistedObject.Id);
			}
			if (sPPersistedObject2 != null)
			{
				version = sPPersistedObject2.Version;
			}
			else if (sPPersistedObject.DependencyIds != null)
			{
				sPPersistedObject.DependencyIds.Clear();
			}
			string text = sPPersistedObject.Name;
			if (text == null)
			{
				text = string.Empty;
			}
			sPPersistedObject.Initialize(SPConfigurationDatabase.Local, sPPersistedObject.Id, Parent.Id, text, SPObjectStatus.Online, version, state);
		}
	}

	internal void Log(DeploymentLogSeverity severity, string message)
	{
		m_BackupRestore.Log(severity, SPResource.GetString("BackupRestoreLogMessage", Self.Name, message));
	}

	internal void SaveXml(XmlDocument doc, string filename)
	{
		try
		{
			using (SecurityContext.RevertToSelf())
			{
				doc.Save(Location + filename);
			}
		}
		catch
		{
			throw;
		}
	}

	internal XmlDocument RetrieveXml(string filename)
	{
		XmlDocument xmlDocument = new XmlDocument();
		XmlTextReader xmlTextReader = null;
		try
		{
			using (SecurityContext.RevertToSelf())
			{
				string text = Location + filename;
				FileInfo fileInfo = new FileInfo(text);
				if (!fileInfo.Exists)
				{
					throw new SPException(SPResource.GetString("BackupFileNotFound", text));
				}
				try
				{
					xmlTextReader = new XmlTextReader(text);
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					xmlDocument.Load(xmlTextReader);
					return xmlDocument;
				}
				finally
				{
					xmlTextReader?.Close();
				}
			}
		}
		catch
		{
			throw;
		}
	}
}
