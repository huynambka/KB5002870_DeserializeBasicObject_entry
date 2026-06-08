using System;
using System.Globalization;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Backup
{
	// Token: 0x02000CA9 RID: 3241
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPBackupRestoreHistoryObject
	{
		// Token: 0x06008AFF RID: 35583 RVA: 0x003D5B60 File Offset: 0x003D3D60
		internal SPBackupRestoreHistoryObject(SPBackupRestore br)
		{
			this.Update(br);
		}

		// Token: 0x06008B00 RID: 35584 RVA: 0x003D5B7A File Offset: 0x003D3D7A
		private SPBackupRestoreHistoryObject()
		{
		}

		// Token: 0x1700298E RID: 10638
		// (get) Token: 0x06008B01 RID: 35585 RVA: 0x003D5B8D File Offset: 0x003D3D8D
		public SPBackupMethodType BackupMethod
		{
			get
			{
				return this.m_BackupMethod;
			}
		}

		// Token: 0x1700298F RID: 10639
		// (get) Token: 0x06008B02 RID: 35586 RVA: 0x003D5B95 File Offset: 0x003D3D95
		public SPRestoreMethodType RestoreMethod
		{
			get
			{
				return this.m_RestoreMethod;
			}
		}

		// Token: 0x17002990 RID: 10640
		// (get) Token: 0x06008B03 RID: 35587 RVA: 0x003D5B9D File Offset: 0x003D3D9D
		public bool IsBackup
		{
			get
			{
				return this.m_IsBackup;
			}
		}

		// Token: 0x17002991 RID: 10641
		// (get) Token: 0x06008B04 RID: 35588 RVA: 0x003D5BA5 File Offset: 0x003D3DA5
		public bool ConfigurationOnly
		{
			get
			{
				return this.m_ConfigurationOnly;
			}
		}

		// Token: 0x17002992 RID: 10642
		// (get) Token: 0x06008B05 RID: 35589 RVA: 0x003D5BAD File Offset: 0x003D3DAD
		public string FailureMessage
		{
			get
			{
				return this.m_FailureMessage;
			}
		}

		// Token: 0x17002993 RID: 10643
		// (get) Token: 0x06008B06 RID: 35590 RVA: 0x003D5BB5 File Offset: 0x003D3DB5
		// (set) Token: 0x06008B07 RID: 35591 RVA: 0x003D5BBD File Offset: 0x003D3DBD
		public DateTime StartTime
		{
			get
			{
				return this.m_StartTime;
			}
			internal set
			{
				this.m_StartTime = value;
			}
		}

		// Token: 0x17002994 RID: 10644
		// (get) Token: 0x06008B08 RID: 35592 RVA: 0x003D5BC6 File Offset: 0x003D3DC6
		public DateTime EndTime
		{
			get
			{
				return this.m_EndTime;
			}
		}

		// Token: 0x17002995 RID: 10645
		// (get) Token: 0x06008B09 RID: 35593 RVA: 0x003D5BCE File Offset: 0x003D3DCE
		public Guid SelfId
		{
			get
			{
				return this.m_SelfId;
			}
		}

		// Token: 0x17002996 RID: 10646
		// (get) Token: 0x06008B0A RID: 35594 RVA: 0x003D5BD6 File Offset: 0x003D3DD6
		public Guid RestoreId
		{
			get
			{
				return this.m_RestoreId;
			}
		}

		// Token: 0x17002997 RID: 10647
		// (get) Token: 0x06008B0B RID: 35595 RVA: 0x003D5BDE File Offset: 0x003D3DDE
		public Guid ParentId
		{
			get
			{
				return this.m_ParentId;
			}
		}

		// Token: 0x17002998 RID: 10648
		// (get) Token: 0x06008B0C RID: 35596 RVA: 0x003D5BE6 File Offset: 0x003D3DE6
		public string Name
		{
			get
			{
				return this.m_Name;
			}
		}

		// Token: 0x17002999 RID: 10649
		// (get) Token: 0x06008B0D RID: 35597 RVA: 0x003D5BEE File Offset: 0x003D3DEE
		public string TopComponent
		{
			get
			{
				return this.m_TopComponent;
			}
		}

		// Token: 0x1700299A RID: 10650
		// (get) Token: 0x06008B0E RID: 35598 RVA: 0x003D5BF6 File Offset: 0x003D3DF6
		public Guid TopComponentId
		{
			get
			{
				return this.m_TopComponentId;
			}
		}

		// Token: 0x1700299B RID: 10651
		// (get) Token: 0x06008B0F RID: 35599 RVA: 0x003D5BFE File Offset: 0x003D3DFE
		public string Directory
		{
			get
			{
				return this.m_Directory;
			}
		}

		// Token: 0x1700299C RID: 10652
		// (get) Token: 0x06008B10 RID: 35600 RVA: 0x003D5C06 File Offset: 0x003D3E06
		public string DirectoryName
		{
			get
			{
				return this.m_DirectoryName;
			}
		}

		// Token: 0x1700299D RID: 10653
		// (get) Token: 0x06008B11 RID: 35601 RVA: 0x003D5C0E File Offset: 0x003D3E0E
		public string RequestedBy
		{
			get
			{
				return this.m_RequestedBy;
			}
		}

		// Token: 0x1700299E RID: 10654
		// (get) Token: 0x06008B12 RID: 35602 RVA: 0x003D5C16 File Offset: 0x003D3E16
		internal ushort DirectoryNumber
		{
			get
			{
				return this.m_DirectoryNumber;
			}
		}

		// Token: 0x1700299F RID: 10655
		// (get) Token: 0x06008B13 RID: 35603 RVA: 0x003D5C1E File Offset: 0x003D3E1E
		public uint WarningCount
		{
			get
			{
				return this.m_WarningCount;
			}
		}

		// Token: 0x170029A0 RID: 10656
		// (get) Token: 0x06008B14 RID: 35604 RVA: 0x003D5C26 File Offset: 0x003D3E26
		public uint ErrorCount
		{
			get
			{
				return this.m_ErrorCount;
			}
		}

		// Token: 0x170029A1 RID: 10657
		// (get) Token: 0x06008B15 RID: 35605 RVA: 0x003D5C30 File Offset: 0x003D3E30
		public bool IsFailure
		{
			get
			{
				bool flag = false;
				if (this.m_FailureMessage != null && this.m_FailureMessage.Length != 0)
				{
					flag = true;
				}
				return flag;
			}
		}

		// Token: 0x06008B16 RID: 35606 RVA: 0x003D5C58 File Offset: 0x003D3E58
		internal void Update(SPBackupRestore br)
		{
			this.m_IsBackup = br.IsBackup;
			this.m_ConfigurationOnly = br.ConfigurationOnly;
			this.m_Name = br.Name;
			this.m_Directory = br.BackupDevice.Location;
			if (br.BackupDevice is SPBackupDirectoryDevice)
			{
				this.m_DirectoryName = ((SPBackupDirectoryDevice)br.BackupDevice).CurrentDirectoryName;
			}
			SPBackupDirectoryDevice spbackupDirectoryDevice = br.BackupDevice as SPBackupDirectoryDevice;
			if (spbackupDirectoryDevice != null)
			{
				this.m_DirectoryNumber = spbackupDirectoryDevice.CurrentDirectoryNumber;
			}
			else
			{
				this.m_DirectoryNumber = 0;
			}
			this.m_RequestedBy = br.RequestedBy;
			this.m_BackupMethod = br.BackupMethod;
			this.m_RestoreMethod = br.RestoreMethod;
			this.m_StartTime = br.StartTime;
			this.m_EndTime = br.FinishTime;
			this.m_SelfId = br.Id;
			SPRestore sprestore = br as SPRestore;
			if (sprestore != null)
			{
				this.m_RestoreId = sprestore.RestoreId;
			}
			this.m_FailureMessage = br.FailureMessage;
			this.m_ParentId = br.ParentId;
			this.m_TopComponent = br.TopComponent;
			this.m_TopComponentId = br.TopComponentId;
			this.m_WarningCount = br.WarningCount;
			this.m_ErrorCount = br.ErrorCount;
		}

		// Token: 0x06008B17 RID: 35607 RVA: 0x003D5D88 File Offset: 0x003D3F88
		internal void GenerateXml(XmlTextWriter writer)
		{
			writer.WriteStartElement("SPHistoryObject");
			if (!string.IsNullOrEmpty(this.m_Name))
			{
				writer.WriteStartElement("SPName");
				writer.WriteString(this.m_Name);
				writer.WriteEndElement();
			}
			writer.WriteStartElement("SPId");
			writer.WriteString(this.m_SelfId.ToString());
			writer.WriteEndElement();
			if (!this.m_ParentId.Equals(Guid.Empty))
			{
				writer.WriteStartElement("SPParentID");
				writer.WriteString(this.m_ParentId.ToString());
				writer.WriteEndElement();
			}
			if (this.m_RestoreId != Guid.Empty)
			{
				writer.WriteStartElement("SPRestoreId");
				writer.WriteString(this.m_RestoreId.ToString());
				writer.WriteEndElement();
			}
			writer.WriteStartElement("SPRequestedBy");
			writer.WriteString(this.m_RequestedBy);
			writer.WriteEndElement();
			writer.WriteStartElement("SPBackupMethod");
			writer.WriteString(this.m_BackupMethod.ToString());
			writer.WriteEndElement();
			writer.WriteStartElement("SPRestoreMethod");
			writer.WriteString(this.m_RestoreMethod.ToString());
			writer.WriteEndElement();
			writer.WriteStartElement("SPStartTime");
			writer.WriteString(this.m_StartTime.ToString(CultureInfo.InvariantCulture));
			writer.WriteEndElement();
			if (this.m_EndTime >= this.m_StartTime)
			{
				writer.WriteStartElement("SPFinishTime");
				writer.WriteString(this.m_EndTime.ToString(CultureInfo.InvariantCulture));
				writer.WriteEndElement();
			}
			writer.WriteStartElement("SPIsBackup");
			writer.WriteString(this.m_IsBackup.ToString());
			writer.WriteEndElement();
			writer.WriteStartElement("SPConfigurationOnly");
			writer.WriteString(this.m_ConfigurationOnly.ToString());
			writer.WriteEndElement();
			writer.WriteStartElement("SPBackupDirectory");
			writer.WriteString(this.m_Directory);
			writer.WriteEndElement();
			writer.WriteStartElement("SPDirectoryName");
			writer.WriteString(this.m_DirectoryName);
			writer.WriteEndElement();
			if (this.IsBackup)
			{
				writer.WriteStartElement("SPDirectoryNumber");
				writer.WriteString(this.m_DirectoryNumber.ToString(CultureInfo.InvariantCulture));
				writer.WriteEndElement();
			}
			if (this.IsFailure)
			{
				writer.WriteStartElement("SPFailure");
				writer.WriteString(this.m_FailureMessage);
				writer.WriteEndElement();
			}
			writer.WriteStartElement("SPTopComponent");
			writer.WriteString(this.m_TopComponent);
			writer.WriteEndElement();
			writer.WriteStartElement("SPTopComponentId");
			writer.WriteString(this.m_TopComponentId.ToString());
			writer.WriteEndElement();
			writer.WriteStartElement("SPWarningCount");
			writer.WriteString(this.m_WarningCount.ToString(CultureInfo.InvariantCulture));
			writer.WriteEndElement();
			writer.WriteStartElement("SPErrorCount");
			writer.WriteString(this.m_ErrorCount.ToString(CultureInfo.InvariantCulture));
			writer.WriteEndElement();
			writer.WriteEndElement();
		}

		// Token: 0x06008B18 RID: 35608 RVA: 0x003D60A0 File Offset: 0x003D42A0
		internal static SPBackupRestoreHistoryObject ReadXml(XmlTextReader reader)
		{
			SPBackupRestoreHistoryObject spbackupRestoreHistoryObject = new SPBackupRestoreHistoryObject();
			while (reader.Read())
			{
				if (reader.IsStartElement("SPStartTime"))
				{
					spbackupRestoreHistoryObject.m_StartTime = DateTime.Parse(reader.ReadString(), CultureInfo.InvariantCulture);
				}
				else if (reader.IsStartElement("SPFinishTime"))
				{
					spbackupRestoreHistoryObject.m_EndTime = DateTime.Parse(reader.ReadString(), CultureInfo.InvariantCulture);
				}
				else if (reader.IsStartElement("SPErrorCount"))
				{
					uint.TryParse(reader.ReadString(), NumberStyles.None, CultureInfo.InvariantCulture, out spbackupRestoreHistoryObject.m_ErrorCount);
				}
				else if (reader.IsStartElement("SPWarningCount"))
				{
					uint.TryParse(reader.ReadString(), NumberStyles.None, CultureInfo.InvariantCulture, out spbackupRestoreHistoryObject.m_WarningCount);
				}
				else
				{
					if (reader.IsStartElement("SPBackupMethod"))
					{
						try
						{
							spbackupRestoreHistoryObject.m_BackupMethod = SPBackupRestoreSettings.GetBackupMethod(reader.ReadString());
							continue;
						}
						catch (ArgumentException)
						{
							spbackupRestoreHistoryObject.m_BackupMethod = SPBackupMethodType.None;
							continue;
						}
					}
					if (reader.IsStartElement("SPRestoreMethod"))
					{
						try
						{
							spbackupRestoreHistoryObject.m_RestoreMethod = SPBackupRestoreSettings.GetRestoreMethod(reader.ReadString());
							continue;
						}
						catch (ArgumentException)
						{
							spbackupRestoreHistoryObject.m_RestoreMethod = SPRestoreMethodType.None;
							continue;
						}
					}
					if (reader.IsStartElement("SPName"))
					{
						spbackupRestoreHistoryObject.m_Name = reader.ReadString();
					}
					else if (reader.IsStartElement("SPId"))
					{
						spbackupRestoreHistoryObject.m_SelfId = new Guid(reader.ReadString());
					}
					else if (reader.IsStartElement("SPRestoreId"))
					{
						spbackupRestoreHistoryObject.m_RestoreId = new Guid(reader.ReadString());
					}
					else if (reader.IsStartElement("SPParentID"))
					{
						spbackupRestoreHistoryObject.m_ParentId = new Guid(reader.ReadString());
					}
					else if (reader.IsStartElement("SPIsBackup"))
					{
						spbackupRestoreHistoryObject.m_IsBackup = bool.Parse(reader.ReadString());
					}
					else if (reader.IsStartElement("SPBackupDirectory"))
					{
						spbackupRestoreHistoryObject.m_Directory = reader.ReadString();
					}
					else if (reader.IsStartElement("SPConfigurationOnly"))
					{
						spbackupRestoreHistoryObject.m_ConfigurationOnly = bool.Parse(reader.ReadString());
					}
					else if (reader.IsStartElement("SPDirectoryName"))
					{
						spbackupRestoreHistoryObject.m_DirectoryName = reader.ReadString();
					}
					else if (reader.IsStartElement("SPDirectoryNumber"))
					{
						ushort num;
						if (!ushort.TryParse(reader.ReadString(), NumberStyles.None, CultureInfo.InvariantCulture, out num))
						{
							num = 0;
						}
						spbackupRestoreHistoryObject.m_DirectoryNumber = num;
					}
					else if (reader.IsStartElement("SPFailure"))
					{
						spbackupRestoreHistoryObject.m_FailureMessage = reader.ReadString();
					}
					else if (reader.IsStartElement("SPTopComponent"))
					{
						spbackupRestoreHistoryObject.m_TopComponent = reader.ReadString();
					}
					else
					{
						if (reader.IsStartElement("SPTopComponentId"))
						{
							try
							{
								spbackupRestoreHistoryObject.m_TopComponentId = new Guid(reader.ReadString());
								continue;
							}
							catch (ArgumentNullException)
							{
								spbackupRestoreHistoryObject.m_TopComponentId = Guid.Empty;
								continue;
							}
							catch (FormatException)
							{
								spbackupRestoreHistoryObject.m_TopComponentId = Guid.Empty;
								continue;
							}
						}
						if (reader.IsStartElement("SPRequestedBy"))
						{
							spbackupRestoreHistoryObject.m_RequestedBy = reader.ReadString();
						}
						else if (reader.Name.Equals("SPHistoryObject") && reader.NodeType == XmlNodeType.EndElement)
						{
							break;
						}
					}
				}
			}
			return spbackupRestoreHistoryObject;
		}

		// Token: 0x04004E0B RID: 19979
		private string m_Name;

		// Token: 0x04004E0C RID: 19980
		private Guid m_SelfId;

		// Token: 0x04004E0D RID: 19981
		private Guid m_RestoreId = Guid.Empty;

		// Token: 0x04004E0E RID: 19982
		private Guid m_ParentId;

		// Token: 0x04004E0F RID: 19983
		private SPBackupMethodType m_BackupMethod;

		// Token: 0x04004E10 RID: 19984
		private SPRestoreMethodType m_RestoreMethod;

		// Token: 0x04004E11 RID: 19985
		private DateTime m_StartTime;

		// Token: 0x04004E12 RID: 19986
		private DateTime m_EndTime;

		// Token: 0x04004E13 RID: 19987
		private bool m_IsBackup;

		// Token: 0x04004E14 RID: 19988
		private bool m_ConfigurationOnly;

		// Token: 0x04004E15 RID: 19989
		private string m_TopComponent;

		// Token: 0x04004E16 RID: 19990
		private string m_RequestedBy;

		// Token: 0x04004E17 RID: 19991
		private Guid m_TopComponentId;

		// Token: 0x04004E18 RID: 19992
		private string m_FailureMessage;

		// Token: 0x04004E19 RID: 19993
		private string m_Directory;

		// Token: 0x04004E1A RID: 19994
		private string m_DirectoryName;

		// Token: 0x04004E1B RID: 19995
		private ushort m_DirectoryNumber;

		// Token: 0x04004E1C RID: 19996
		private uint m_WarningCount;

		// Token: 0x04004E1D RID: 19997
		private uint m_ErrorCount;
	}
}
