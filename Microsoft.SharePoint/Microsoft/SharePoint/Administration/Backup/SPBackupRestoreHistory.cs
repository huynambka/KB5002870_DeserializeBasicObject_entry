using System;
using System.IO;
using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.Backup
{
	// Token: 0x02000CA7 RID: 3239
	internal class SPBackupRestoreHistory
	{
		// Token: 0x06008AF0 RID: 35568 RVA: 0x003D55A8 File Offset: 0x003D37A8
		internal SPBackupRestoreHistory(string directory)
		{
			this.m_Location = directory;
			this.m_HistoryObjects = new SPBackupRestoreHistoryList();
		}

		// Token: 0x1700298B RID: 10635
		// (get) Token: 0x06008AF1 RID: 35569 RVA: 0x003D55C2 File Offset: 0x003D37C2
		internal SPBackupRestoreHistoryList History
		{
			get
			{
				return this.m_HistoryObjects;
			}
		}

		// Token: 0x06008AF2 RID: 35570 RVA: 0x003D55CA File Offset: 0x003D37CA
		internal void MakeDirty()
		{
			this.m_AddedNew = true;
			this.Save();
		}

		// Token: 0x06008AF3 RID: 35571 RVA: 0x003D55DC File Offset: 0x003D37DC
		internal void Insert(SPBackupRestoreHistoryObject historyObject)
		{
			lock (this.m_HistoryObjects)
			{
				this.m_HistoryObjects.Insert(0, historyObject);
				this.MakeDirty();
			}
		}

		// Token: 0x06008AF4 RID: 35572 RVA: 0x003D562C File Offset: 0x003D382C
		internal void Clear()
		{
			lock (this.m_HistoryObjects)
			{
				this.m_HistoryObjects.Clear();
			}
		}

		// Token: 0x06008AF5 RID: 35573 RVA: 0x003D5674 File Offset: 0x003D3874
		internal void Save()
		{
			if (!this.m_AddedNew)
			{
				return;
			}
			try
			{
				using (SecurityContext.RevertToSelf())
				{
					DirectoryInfo directoryInfo = new DirectoryInfo(this.m_Location);
					if (!directoryInfo.Exists)
					{
						throw new DirectoryNotFoundException(SPResource.GetString("BackupDirNotFound", new object[]
						{
							directoryInfo.ToString(),
							Environment.UserDomainName,
							Environment.UserName
						}));
					}
					FileStream fileStream = null;
					StreamWriter streamWriter = null;
					XmlTextWriter xmlTextWriter = null;
					this.m_HistoryChangedByThis = true;
					lock (this.m_HistoryObjects)
					{
						try
						{
							FileInfo fileInfo = new FileInfo(this.m_Location + "\\spbrtoc.xml");
							fileStream = fileInfo.Create();
							streamWriter = new StreamWriter(fileStream);
							xmlTextWriter = new XmlTextWriter(streamWriter);
							xmlTextWriter.Formatting = Formatting.Indented;
							xmlTextWriter.Indentation = 4;
							xmlTextWriter.WriteStartDocument();
							xmlTextWriter.WriteStartElement("SPBackupRestoreHistory");
							for (int i = 0; i < this.m_HistoryObjects.Count; i++)
							{
								this.m_HistoryObjects[i].GenerateXml(xmlTextWriter);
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
							if (streamWriter != null)
							{
								streamWriter.Close();
							}
							if (fileStream != null)
							{
								fileStream.Close();
							}
						}
					}
				}
			}
			catch
			{
				throw;
			}
		}

		// Token: 0x06008AF6 RID: 35574 RVA: 0x003D5838 File Offset: 0x003D3A38
		internal bool Open()
		{
			bool flag = true;
			try
			{
				using (SecurityContext.RevertToSelf())
				{
					DirectoryInfo directoryInfo = new DirectoryInfo(this.m_Location);
					if (!directoryInfo.Exists)
					{
						throw new DirectoryNotFoundException(SPResource.GetString("BackupDirNotFound", new object[]
						{
							directoryInfo.ToString(),
							Environment.UserDomainName,
							Environment.UserName
						}));
					}
					FileInfo fileInfo = new FileInfo(directoryInfo.FullName + Path.DirectorySeparatorChar + "spbrtoc.xml");
					if (!fileInfo.Exists)
					{
						flag = false;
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
							this.Clear();
							while (xmlTextReader.Read())
							{
								if (xmlTextReader.IsStartElement("SPHistoryObject"))
								{
									this.Add(SPBackupRestoreHistoryObject.ReadXml(xmlTextReader));
								}
								else if (xmlTextReader.Name.Equals("SPBackupRestoreHistory") && xmlTextReader.NodeType == XmlNodeType.EndElement)
								{
									break;
								}
							}
							if (this.m_HistoryWatcher == null)
							{
								this.m_HistoryWatcher = new FileSystemWatcher();
								this.m_HistoryWatcher.Path = directoryInfo.FullName;
								this.m_HistoryWatcher.Filter = "spbrtoc.xml";
								this.m_HistoryWatcher.NotifyFilter = NotifyFilters.LastWrite;
								this.m_HistoryWatcher.Changed += this.OnChanged;
								this.m_HistoryWatcher.Created += this.OnChanged;
								this.m_HistoryWatcher.EnableRaisingEvents = true;
							}
						}
						catch (UnauthorizedAccessException ex)
						{
							flag = false;
							throw new UnauthorizedAccessException(SPResource.GetString("BackupAccessDeniedFile", new object[]
							{
								fileInfo.FullName,
								Environment.UserDomainName,
								Environment.UserName
							}), ex);
						}
						catch
						{
							flag = false;
						}
						finally
						{
							if (xmlTextReader != null)
							{
								xmlTextReader.Close();
							}
							if (streamReader != null)
							{
								streamReader.Close();
							}
							if (fileStream != null)
							{
								fileStream.Close();
							}
						}
					}
				}
			}
			catch
			{
				throw;
			}
			return flag;
		}

		// Token: 0x06008AF7 RID: 35575 RVA: 0x003D5AA8 File Offset: 0x003D3CA8
		private void Add(SPBackupRestoreHistoryObject historyObject)
		{
			lock (this.m_HistoryObjects)
			{
				this.m_HistoryObjects.Add(historyObject);
			}
		}

		// Token: 0x06008AF8 RID: 35576 RVA: 0x003D5AF0 File Offset: 0x003D3CF0
		private void OnChanged(object source, FileSystemEventArgs e)
		{
			if (!this.m_HistoryChangedByThis)
			{
				this.Open();
			}
			this.m_HistoryChangedByThis = false;
		}

		// Token: 0x04004E05 RID: 19973
		private string m_Location;

		// Token: 0x04004E06 RID: 19974
		private SPBackupRestoreHistoryList m_HistoryObjects;

		// Token: 0x04004E07 RID: 19975
		private FileSystemWatcher m_HistoryWatcher;

		// Token: 0x04004E08 RID: 19976
		private bool m_HistoryChangedByThis;

		// Token: 0x04004E09 RID: 19977
		private bool m_AddedNew;
	}
}
