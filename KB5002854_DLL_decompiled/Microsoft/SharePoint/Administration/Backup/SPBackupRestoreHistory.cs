using System;
using System.IO;
using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.Backup;

internal class SPBackupRestoreHistory
{
	private string m_Location;

	private SPBackupRestoreHistoryList m_HistoryObjects;

	private FileSystemWatcher m_HistoryWatcher;

	private bool m_HistoryChangedByThis;

	private bool m_AddedNew;

	internal SPBackupRestoreHistoryList History => m_HistoryObjects;

	internal SPBackupRestoreHistory(string directory)
	{
		m_Location = directory;
		m_HistoryObjects = new SPBackupRestoreHistoryList();
	}

	internal void MakeDirty()
	{
		m_AddedNew = true;
		Save();
	}

	internal void Insert(SPBackupRestoreHistoryObject historyObject)
	{
		lock (m_HistoryObjects)
		{
			m_HistoryObjects.Insert(0, historyObject);
			MakeDirty();
		}
	}

	internal void Clear()
	{
		lock (m_HistoryObjects)
		{
			m_HistoryObjects.Clear();
		}
	}

	internal void Save()
	{
		if (!m_AddedNew)
		{
			return;
		}
		try
		{
			using (SecurityContext.RevertToSelf())
			{
				DirectoryInfo directoryInfo = new DirectoryInfo(m_Location);
				if (!directoryInfo.Exists)
				{
					throw new DirectoryNotFoundException(SPResource.GetString("BackupDirNotFound", directoryInfo.ToString(), Environment.UserDomainName, Environment.UserName));
				}
				FileStream fileStream = null;
				StreamWriter streamWriter = null;
				XmlTextWriter xmlTextWriter = null;
				m_HistoryChangedByThis = true;
				FileInfo fileInfo = null;
				lock (m_HistoryObjects)
				{
					try
					{
						fileInfo = new FileInfo(m_Location + "\\spbrtoc.xml");
						fileStream = fileInfo.Create();
						streamWriter = new StreamWriter(fileStream);
						xmlTextWriter = new XmlTextWriter(streamWriter);
						xmlTextWriter.Formatting = Formatting.Indented;
						xmlTextWriter.Indentation = 4;
						xmlTextWriter.WriteStartDocument();
						xmlTextWriter.WriteStartElement("SPBackupRestoreHistory");
						for (int i = 0; i < m_HistoryObjects.Count; i++)
						{
							m_HistoryObjects[i].GenerateXml(xmlTextWriter);
						}
						xmlTextWriter.WriteEndElement();
						xmlTextWriter.WriteEndDocument();
					}
					finally
					{
						if (xmlTextWriter != null)
						{
							xmlTextWriter.Flush();
							xmlTextWriter.Close();
						}
						streamWriter?.Close();
						fileStream?.Close();
					}
				}
			}
		}
		catch
		{
			throw;
		}
	}

	internal bool Open()
	{
		bool result = true;
		try
		{
			using (SecurityContext.RevertToSelf())
			{
				DirectoryInfo directoryInfo = new DirectoryInfo(m_Location);
				if (!directoryInfo.Exists)
				{
					throw new DirectoryNotFoundException(SPResource.GetString("BackupDirNotFound", directoryInfo.ToString(), Environment.UserDomainName, Environment.UserName));
				}
				FileInfo fileInfo = new FileInfo(directoryInfo.FullName + Path.DirectorySeparatorChar + "spbrtoc.xml");
				if (!fileInfo.Exists)
				{
					result = false;
				}
				else
				{
					StreamReader streamReader = null;
					XmlTextReader xmlTextReader = null;
					FileStream fileStream = null;
					try
					{
						fileStream = fileInfo.OpenRead();
						streamReader = new StreamReader(fileStream);
						xmlTextReader = new XmlTextReader(streamReader);
						Clear();
						while (xmlTextReader.Read())
						{
							if (xmlTextReader.IsStartElement("SPHistoryObject"))
							{
								Add(SPBackupRestoreHistoryObject.ReadXml(xmlTextReader));
							}
							else if (xmlTextReader.Name.Equals("SPBackupRestoreHistory") && xmlTextReader.NodeType == XmlNodeType.EndElement)
							{
								break;
							}
						}
						if (m_HistoryWatcher == null)
						{
							m_HistoryWatcher = new FileSystemWatcher();
							m_HistoryWatcher.Path = directoryInfo.FullName;
							m_HistoryWatcher.Filter = "spbrtoc.xml";
							m_HistoryWatcher.NotifyFilter = NotifyFilters.LastWrite;
							m_HistoryWatcher.Changed += OnChanged;
							m_HistoryWatcher.Created += OnChanged;
							m_HistoryWatcher.EnableRaisingEvents = true;
						}
					}
					catch (UnauthorizedAccessException inner)
					{
						result = false;
						throw new UnauthorizedAccessException(SPResource.GetString("BackupAccessDeniedFile", fileInfo.FullName, Environment.UserDomainName, Environment.UserName), inner);
					}
					catch
					{
						result = false;
					}
					finally
					{
						xmlTextReader?.Close();
						streamReader?.Close();
						fileStream?.Close();
					}
				}
			}
		}
		catch
		{
			throw;
		}
		return result;
	}

	private void Add(SPBackupRestoreHistoryObject historyObject)
	{
		lock (m_HistoryObjects)
		{
			m_HistoryObjects.Add(historyObject);
		}
	}

	private void OnChanged(object source, FileSystemEventArgs e)
	{
		if (!m_HistoryChangedByThis)
		{
			Open();
		}
		m_HistoryChangedByThis = false;
	}
}
