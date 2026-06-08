using System;
using System.Globalization;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Backup;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPBackupRestoreHistoryObject
{
	private string m_Name;

	private Guid m_SelfId;

	private Guid m_RestoreId = Guid.Empty;

	private Guid m_ParentId;

	private SPBackupMethodType m_BackupMethod;

	private SPRestoreMethodType m_RestoreMethod;

	private DateTime m_StartTime;

	private DateTime m_EndTime;

	private bool m_IsBackup;

	private bool m_ConfigurationOnly;

	private string m_TopComponent;

	private string m_RequestedBy;

	private Guid m_TopComponentId;

	private string m_FailureMessage;

	private string m_Directory;

	private string m_DirectoryName;

	private ushort m_DirectoryNumber;

	private uint m_WarningCount;

	private uint m_ErrorCount;

	public SPBackupMethodType BackupMethod => m_BackupMethod;

	public SPRestoreMethodType RestoreMethod => m_RestoreMethod;

	public bool IsBackup => m_IsBackup;

	public bool ConfigurationOnly => m_ConfigurationOnly;

	public string FailureMessage => m_FailureMessage;

	public DateTime StartTime
	{
		get
		{
			return m_StartTime;
		}
		internal set
		{
			m_StartTime = value;
		}
	}

	public DateTime EndTime => m_EndTime;

	public Guid SelfId => m_SelfId;

	public Guid RestoreId => m_RestoreId;

	public Guid ParentId => m_ParentId;

	public string Name => m_Name;

	public string TopComponent => m_TopComponent;

	public Guid TopComponentId => m_TopComponentId;

	public string Directory => m_Directory;

	public string DirectoryName => m_DirectoryName;

	public string RequestedBy => m_RequestedBy;

	internal ushort DirectoryNumber => m_DirectoryNumber;

	public uint WarningCount => m_WarningCount;

	public uint ErrorCount => m_ErrorCount;

	public bool IsFailure
	{
		get
		{
			bool result = false;
			if (m_FailureMessage != null && m_FailureMessage.Length != 0)
			{
				result = true;
			}
			return result;
		}
	}

	internal SPBackupRestoreHistoryObject(SPBackupRestore br)
	{
		Update(br);
	}

	private SPBackupRestoreHistoryObject()
	{
	}

	internal void Update(SPBackupRestore br)
	{
		m_IsBackup = br.IsBackup;
		m_ConfigurationOnly = br.ConfigurationOnly;
		m_Name = br.Name;
		m_Directory = br.BackupDevice.Location;
		if (br.BackupDevice is SPBackupDirectoryDevice)
		{
			m_DirectoryName = ((SPBackupDirectoryDevice)br.BackupDevice).CurrentDirectoryName;
		}
		if (br.BackupDevice is SPBackupDirectoryDevice sPBackupDirectoryDevice)
		{
			m_DirectoryNumber = sPBackupDirectoryDevice.CurrentDirectoryNumber;
		}
		else
		{
			m_DirectoryNumber = 0;
		}
		m_RequestedBy = br.RequestedBy;
		m_BackupMethod = br.BackupMethod;
		m_RestoreMethod = br.RestoreMethod;
		m_StartTime = br.StartTime;
		m_EndTime = br.FinishTime;
		m_SelfId = br.Id;
		if (br is SPRestore sPRestore)
		{
			m_RestoreId = sPRestore.RestoreId;
		}
		m_FailureMessage = br.FailureMessage;
		m_ParentId = br.ParentId;
		m_TopComponent = br.TopComponent;
		m_TopComponentId = br.TopComponentId;
		m_WarningCount = br.WarningCount;
		m_ErrorCount = br.ErrorCount;
	}

	internal void GenerateXml(XmlTextWriter writer)
	{
		writer.WriteStartElement("SPHistoryObject");
		if (!string.IsNullOrEmpty(m_Name))
		{
			writer.WriteStartElement("SPName");
			writer.WriteString(m_Name);
			writer.WriteEndElement();
		}
		writer.WriteStartElement("SPId");
		writer.WriteString(m_SelfId.ToString());
		writer.WriteEndElement();
		if (!m_ParentId.Equals(Guid.Empty))
		{
			writer.WriteStartElement("SPParentID");
			writer.WriteString(m_ParentId.ToString());
			writer.WriteEndElement();
		}
		if (m_RestoreId != Guid.Empty)
		{
			writer.WriteStartElement("SPRestoreId");
			writer.WriteString(m_RestoreId.ToString());
			writer.WriteEndElement();
		}
		writer.WriteStartElement("SPRequestedBy");
		writer.WriteString(m_RequestedBy);
		writer.WriteEndElement();
		writer.WriteStartElement("SPBackupMethod");
		writer.WriteString(m_BackupMethod.ToString());
		writer.WriteEndElement();
		writer.WriteStartElement("SPRestoreMethod");
		writer.WriteString(m_RestoreMethod.ToString());
		writer.WriteEndElement();
		writer.WriteStartElement("SPStartTime");
		writer.WriteString(m_StartTime.ToString(CultureInfo.InvariantCulture));
		writer.WriteEndElement();
		if (m_EndTime >= m_StartTime)
		{
			writer.WriteStartElement("SPFinishTime");
			writer.WriteString(m_EndTime.ToString(CultureInfo.InvariantCulture));
			writer.WriteEndElement();
		}
		writer.WriteStartElement("SPIsBackup");
		writer.WriteString(m_IsBackup.ToString());
		writer.WriteEndElement();
		writer.WriteStartElement("SPConfigurationOnly");
		writer.WriteString(m_ConfigurationOnly.ToString());
		writer.WriteEndElement();
		writer.WriteStartElement("SPBackupDirectory");
		writer.WriteString(m_Directory);
		writer.WriteEndElement();
		writer.WriteStartElement("SPDirectoryName");
		writer.WriteString(m_DirectoryName);
		writer.WriteEndElement();
		if (IsBackup)
		{
			writer.WriteStartElement("SPDirectoryNumber");
			writer.WriteString(m_DirectoryNumber.ToString(CultureInfo.InvariantCulture));
			writer.WriteEndElement();
		}
		if (IsFailure)
		{
			writer.WriteStartElement("SPFailure");
			writer.WriteString(m_FailureMessage);
			writer.WriteEndElement();
		}
		writer.WriteStartElement("SPTopComponent");
		writer.WriteString(m_TopComponent);
		writer.WriteEndElement();
		writer.WriteStartElement("SPTopComponentId");
		writer.WriteString(m_TopComponentId.ToString());
		writer.WriteEndElement();
		writer.WriteStartElement("SPWarningCount");
		writer.WriteString(m_WarningCount.ToString(CultureInfo.InvariantCulture));
		writer.WriteEndElement();
		writer.WriteStartElement("SPErrorCount");
		writer.WriteString(m_ErrorCount.ToString(CultureInfo.InvariantCulture));
		writer.WriteEndElement();
		writer.WriteEndElement();
	}

	internal static SPBackupRestoreHistoryObject ReadXml(XmlTextReader reader)
	{
		SPBackupRestoreHistoryObject sPBackupRestoreHistoryObject = new SPBackupRestoreHistoryObject();
		while (reader.Read())
		{
			if (reader.IsStartElement("SPStartTime"))
			{
				sPBackupRestoreHistoryObject.m_StartTime = DateTime.Parse(reader.ReadString(), CultureInfo.InvariantCulture);
			}
			else if (reader.IsStartElement("SPFinishTime"))
			{
				sPBackupRestoreHistoryObject.m_EndTime = DateTime.Parse(reader.ReadString(), CultureInfo.InvariantCulture);
			}
			else if (reader.IsStartElement("SPErrorCount"))
			{
				uint.TryParse(reader.ReadString(), NumberStyles.None, CultureInfo.InvariantCulture, out sPBackupRestoreHistoryObject.m_ErrorCount);
			}
			else if (reader.IsStartElement("SPWarningCount"))
			{
				uint.TryParse(reader.ReadString(), NumberStyles.None, CultureInfo.InvariantCulture, out sPBackupRestoreHistoryObject.m_WarningCount);
			}
			else if (reader.IsStartElement("SPBackupMethod"))
			{
				try
				{
					sPBackupRestoreHistoryObject.m_BackupMethod = SPBackupRestoreSettings.GetBackupMethod(reader.ReadString());
				}
				catch (ArgumentException)
				{
					sPBackupRestoreHistoryObject.m_BackupMethod = SPBackupMethodType.None;
				}
			}
			else if (reader.IsStartElement("SPRestoreMethod"))
			{
				try
				{
					sPBackupRestoreHistoryObject.m_RestoreMethod = SPBackupRestoreSettings.GetRestoreMethod(reader.ReadString());
				}
				catch (ArgumentException)
				{
					sPBackupRestoreHistoryObject.m_RestoreMethod = SPRestoreMethodType.None;
				}
			}
			else if (reader.IsStartElement("SPName"))
			{
				sPBackupRestoreHistoryObject.m_Name = reader.ReadString();
			}
			else if (reader.IsStartElement("SPId"))
			{
				sPBackupRestoreHistoryObject.m_SelfId = new Guid(reader.ReadString());
			}
			else if (reader.IsStartElement("SPRestoreId"))
			{
				sPBackupRestoreHistoryObject.m_RestoreId = new Guid(reader.ReadString());
			}
			else if (reader.IsStartElement("SPParentID"))
			{
				sPBackupRestoreHistoryObject.m_ParentId = new Guid(reader.ReadString());
			}
			else if (reader.IsStartElement("SPIsBackup"))
			{
				sPBackupRestoreHistoryObject.m_IsBackup = bool.Parse(reader.ReadString());
			}
			else if (reader.IsStartElement("SPBackupDirectory"))
			{
				sPBackupRestoreHistoryObject.m_Directory = reader.ReadString();
			}
			else if (reader.IsStartElement("SPConfigurationOnly"))
			{
				sPBackupRestoreHistoryObject.m_ConfigurationOnly = bool.Parse(reader.ReadString());
			}
			else if (reader.IsStartElement("SPDirectoryName"))
			{
				sPBackupRestoreHistoryObject.m_DirectoryName = reader.ReadString();
			}
			else if (reader.IsStartElement("SPDirectoryNumber"))
			{
				if (!ushort.TryParse(reader.ReadString(), NumberStyles.None, CultureInfo.InvariantCulture, out var result))
				{
					result = 0;
				}
				sPBackupRestoreHistoryObject.m_DirectoryNumber = result;
			}
			else if (reader.IsStartElement("SPFailure"))
			{
				sPBackupRestoreHistoryObject.m_FailureMessage = reader.ReadString();
			}
			else if (reader.IsStartElement("SPTopComponent"))
			{
				sPBackupRestoreHistoryObject.m_TopComponent = reader.ReadString();
			}
			else if (reader.IsStartElement("SPTopComponentId"))
			{
				try
				{
					sPBackupRestoreHistoryObject.m_TopComponentId = new Guid(reader.ReadString());
				}
				catch (ArgumentNullException)
				{
					sPBackupRestoreHistoryObject.m_TopComponentId = Guid.Empty;
				}
				catch (FormatException)
				{
					sPBackupRestoreHistoryObject.m_TopComponentId = Guid.Empty;
				}
			}
			else if (reader.IsStartElement("SPRequestedBy"))
			{
				sPBackupRestoreHistoryObject.m_RequestedBy = reader.ReadString();
			}
			else if (reader.Name.Equals("SPHistoryObject") && reader.NodeType == XmlNodeType.EndElement)
			{
				break;
			}
		}
		return sPBackupRestoreHistoryObject;
	}
}
