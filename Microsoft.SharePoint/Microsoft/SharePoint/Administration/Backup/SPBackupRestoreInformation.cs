using System;
using System.Data.SqlClient;
using System.IO;
using System.Runtime.CompilerServices;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Deployment;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.Backup
{
	// Token: 0x02000CAB RID: 3243
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class SPBackupRestoreInformation
	{
		// Token: 0x06008B19 RID: 35609 RVA: 0x003D63E4 File Offset: 0x003D45E4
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
				}
			}
			catch
			{
				throw;
			}
			return text;
		}

		// Token: 0x06008B1A RID: 35610 RVA: 0x003D6468 File Offset: 0x003D4668
		internal SPBackupRestoreInformation(SPBackupRestore backupRestore, SPBackupRestoreObject self)
		{
			this.m_BackupRestoreObject = self;
			this.m_FileGenerator = backupRestore.FileGenerator;
			this.m_BackupRestore = backupRestore;
			this.m_Parameters = new SPBackupRestoreParameterCollection();
			this.m_CurrentProgress = new SPPercentage();
			this.m_LastUpdate = DateTime.UtcNow;
		}

		// Token: 0x170029A2 RID: 10658
		// (get) Token: 0x06008B1B RID: 35611 RVA: 0x003D64BD File Offset: 0x003D46BD
		// (set) Token: 0x06008B1C RID: 35612 RVA: 0x003D64C5 File Offset: 0x003D46C5
		internal bool IsReadOnly
		{
			get
			{
				return this.m_IsReadOnly;
			}
			set
			{
				this.m_IsReadOnly = false;
			}
		}

		// Token: 0x170029A3 RID: 10659
		// (get) Token: 0x06008B1D RID: 35613 RVA: 0x003D64CE File Offset: 0x003D46CE
		// (set) Token: 0x06008B1E RID: 35614 RVA: 0x003D64D6 File Offset: 0x003D46D6
		public SPBackupRestoreObject Self
		{
			get
			{
				return this.m_BackupRestoreObject;
			}
			internal set
			{
				this.m_BackupRestoreObject = value;
			}
		}

		// Token: 0x170029A4 RID: 10660
		// (get) Token: 0x06008B1F RID: 35615 RVA: 0x003D64E0 File Offset: 0x003D46E0
		public SPBackupRestoreObject BackupRestoreRoot
		{
			get
			{
				SPBackupRestoreObject spbackupRestoreObject = this.Self;
				if (spbackupRestoreObject != null)
				{
					while (spbackupRestoreObject.Parent != null)
					{
						spbackupRestoreObject = spbackupRestoreObject.Parent;
					}
				}
				return spbackupRestoreObject;
			}
		}

		// Token: 0x170029A5 RID: 10661
		// (get) Token: 0x06008B20 RID: 35616 RVA: 0x003D650C File Offset: 0x003D470C
		public SPBackupRestoreObject Parent
		{
			get
			{
				SPBackupRestoreObject spbackupRestoreObject = null;
				if (this.Self != null)
				{
					spbackupRestoreObject = this.Self.Parent;
				}
				return spbackupRestoreObject;
			}
		}

		// Token: 0x170029A6 RID: 10662
		// (get) Token: 0x06008B21 RID: 35617 RVA: 0x003D6530 File Offset: 0x003D4730
		public SPBackupRestoreObjectCollection Children
		{
			get
			{
				SPBackupRestoreObjectCollection spbackupRestoreObjectCollection = null;
				if (this.Self != null)
				{
					spbackupRestoreObjectCollection = this.Self.Children;
				}
				return spbackupRestoreObjectCollection;
			}
		}

		// Token: 0x170029A7 RID: 10663
		// (get) Token: 0x06008B22 RID: 35618 RVA: 0x003D6554 File Offset: 0x003D4754
		public int UpdateProgress
		{
			get
			{
				return this.m_BackupRestore.UpdateProgress;
			}
		}

		// Token: 0x170029A8 RID: 10664
		// (get) Token: 0x06008B23 RID: 35619 RVA: 0x003D6561 File Offset: 0x003D4761
		public string Location
		{
			get
			{
				return this.m_BackupRestore.BackupDevice.Location;
			}
		}

		// Token: 0x170029A9 RID: 10665
		// (get) Token: 0x06008B24 RID: 35620 RVA: 0x003D6573 File Offset: 0x003D4773
		internal SPBackupDevice BackupDevice
		{
			get
			{
				return this.m_BackupRestore.BackupDevice;
			}
		}

		// Token: 0x170029AA RID: 10666
		// (get) Token: 0x06008B25 RID: 35621 RVA: 0x003D6580 File Offset: 0x003D4780
		[Obsolete("IsRestart is not supported.")]
		public bool IsRestart
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170029AB RID: 10667
		// (get) Token: 0x06008B26 RID: 35622 RVA: 0x003D6583 File Offset: 0x003D4783
		public bool IsBackup
		{
			get
			{
				return this.m_BackupRestore.IsBackup;
			}
		}

		// Token: 0x170029AC RID: 10668
		// (get) Token: 0x06008B27 RID: 35623 RVA: 0x003D6590 File Offset: 0x003D4790
		public SPBackupMethodType BackupMethod
		{
			get
			{
				return this.m_BackupRestore.BackupMethod;
			}
		}

		// Token: 0x170029AD RID: 10669
		// (get) Token: 0x06008B28 RID: 35624 RVA: 0x003D659D File Offset: 0x003D479D
		internal SPBackupRestore BackupRestore
		{
			get
			{
				return this.m_BackupRestore;
			}
		}

		// Token: 0x170029AE RID: 10670
		// (get) Token: 0x06008B29 RID: 35625 RVA: 0x003D65A5 File Offset: 0x003D47A5
		public bool IsFailure
		{
			get
			{
				return !string.IsNullOrEmpty(this.FailureMessage);
			}
		}

		// Token: 0x170029AF RID: 10671
		// (get) Token: 0x06008B2A RID: 35626 RVA: 0x003D65B5 File Offset: 0x003D47B5
		// (set) Token: 0x06008B2B RID: 35627 RVA: 0x003D65BD File Offset: 0x003D47BD
		public string FailureMessage
		{
			get
			{
				return this.m_FailureMessage;
			}
			set
			{
				this.m_FailureMessage = value;
			}
		}

		// Token: 0x170029B0 RID: 10672
		// (get) Token: 0x06008B2C RID: 35628 RVA: 0x003D65C6 File Offset: 0x003D47C6
		public SPBackupRestoreParameterCollection Parameters
		{
			get
			{
				return this.m_Parameters;
			}
		}

		// Token: 0x170029B1 RID: 10673
		// (get) Token: 0x06008B2D RID: 35629 RVA: 0x003D65CE File Offset: 0x003D47CE
		// (set) Token: 0x06008B2E RID: 35630 RVA: 0x003D65DC File Offset: 0x003D47DC
		public int CurrentProgress
		{
			get
			{
				return this.m_CurrentProgress.Value;
			}
			set
			{
				this.m_LastUpdate = DateTime.UtcNow;
				this.m_CurrentProgress.Value = value;
				this.Log(DeploymentLogSeverity.Progress, SPResource.GetString("PercentDone", new object[] { value }));
			}
		}

		// Token: 0x170029B2 RID: 10674
		// (get) Token: 0x06008B2F RID: 35631 RVA: 0x003D6623 File Offset: 0x003D4823
		public DateTime LastUpdate
		{
			get
			{
				return this.m_LastUpdate;
			}
		}

		// Token: 0x170029B3 RID: 10675
		// (get) Token: 0x06008B30 RID: 35632 RVA: 0x003D662B File Offset: 0x003D482B
		// (set) Token: 0x06008B31 RID: 35633 RVA: 0x003D6638 File Offset: 0x003D4838
		public string ObjectGroup
		{
			get
			{
				return this.GetParameter("SPObjectGroup");
			}
			set
			{
				this.SetParameter("SPObjectGroup", value);
			}
		}

		// Token: 0x06008B32 RID: 35634 RVA: 0x003D6646 File Offset: 0x003D4846
		public void Log(SqlCommand command)
		{
			if (command == null)
			{
				throw new ArgumentNullException("command");
			}
			this.Log(DeploymentLogSeverity.Verbose, SPSqlBackupRestoreConnection.SqlCommandToString(command));
		}

		// Token: 0x06008B33 RID: 35635 RVA: 0x003D6663 File Offset: 0x003D4863
		public void Log(SPBackupRestoreLogSeverity severity, string message)
		{
			this.Log((DeploymentLogSeverity)severity, message);
		}

		// Token: 0x06008B34 RID: 35636 RVA: 0x003D666D File Offset: 0x003D486D
		public string ReverseFileMapping(string name)
		{
			return this.Parameters[name].Value;
		}

		// Token: 0x06008B35 RID: 35637 RVA: 0x003D6680 File Offset: 0x003D4880
		public string GenerateFileMapping(string name)
		{
			string text = SPBackupRestoreInformation.GenerateNextFileName(this.m_BackupRestore, this.m_FileGenerator);
			this.SetParameter(name, text);
			return text;
		}

		// Token: 0x06008B36 RID: 35638 RVA: 0x003D66A8 File Offset: 0x003D48A8
		public string GetParameter(string key)
		{
			if (this.m_Parameters.Contains(key))
			{
				return this.m_Parameters[key].Value;
			}
			SPBackupRestoreParameter spbackupRestoreParameter = null;
			if (key == "SPNewServer")
			{
				spbackupRestoreParameter = this.GetParameterObject("SPServer");
			}
			else if (key == "SPNewLocation")
			{
				spbackupRestoreParameter = this.GetParameterObject("SPLocation");
			}
			else if (key == "SPNewName")
			{
				spbackupRestoreParameter = this.GetParameterObject("SPName");
			}
			else if (key == "SPNewUserName")
			{
				spbackupRestoreParameter = this.GetParameterObject("SPUserName");
			}
			if (spbackupRestoreParameter != null && !string.IsNullOrEmpty(spbackupRestoreParameter.InputValue))
			{
				return spbackupRestoreParameter.InputValue;
			}
			return string.Empty;
		}

		// Token: 0x06008B37 RID: 35639 RVA: 0x003D6760 File Offset: 0x003D4960
		public SPBackupRestoreParameter GetParameterObject(string key)
		{
			if (!this.m_Parameters.Contains(key))
			{
				return null;
			}
			return this.m_Parameters[key];
		}

		// Token: 0x06008B38 RID: 35640 RVA: 0x003D6780 File Offset: 0x003D4980
		internal bool GetParameterAsBool(string key, bool defaultValue)
		{
			bool flag = defaultValue;
			string parameter = this.GetParameter(key);
			if (!string.IsNullOrEmpty(parameter))
			{
				try
				{
					flag = bool.Parse(parameter);
				}
				catch (FormatException)
				{
				}
			}
			return flag;
		}

		// Token: 0x06008B39 RID: 35641 RVA: 0x003D67BC File Offset: 0x003D49BC
		public void SetUserNamePassword(string userName, string password)
		{
			if (string.IsNullOrEmpty(userName))
			{
				return;
			}
			bool isReadOnly = this.IsReadOnly;
			this.IsReadOnly = false;
			this.SetInputValue("SPUserName", userName);
			this.SetParameter("SPNewPassword", password);
			bool isReadOnly2 = this.IsReadOnly;
		}

		// Token: 0x06008B3A RID: 35642 RVA: 0x003D67F4 File Offset: 0x003D49F4
		public void SetInputValue(string key, string inputValue)
		{
			if (string.IsNullOrEmpty(key) && string.IsNullOrEmpty(inputValue))
			{
				return;
			}
			if (!this.m_Parameters.Contains(key))
			{
				this.m_Parameters.SetParameter(key, inputValue);
			}
			this.m_Parameters[key].InputValue = inputValue;
		}

		// Token: 0x06008B3B RID: 35643 RVA: 0x003D6834 File Offset: 0x003D4A34
		public void SetParameter(string key, object value)
		{
			if (string.IsNullOrEmpty(key) || value == null)
			{
				return;
			}
			if (!string.Equals(key, "SPDescription") && !string.Equals(key, "SPTypeName") && !string.Equals(key, "SPObjectGroup") && this.IsReadOnly)
			{
				throw new SPException(SPResource.GetString("SetParameterDenied", new object[0]));
			}
			if (value is SPBackupRestoreParameter)
			{
				this.m_Parameters[key] = (SPBackupRestoreParameter)value;
				return;
			}
			if (this.m_Parameters.Contains(key))
			{
				this.m_Parameters[key].Value = value.ToString();
				return;
			}
			this.m_Parameters[key] = new SPBackupRestoreParameter(key, value.ToString());
		}

		// Token: 0x06008B3C RID: 35644 RVA: 0x003D68EC File Offset: 0x003D4AEC
		internal SPWebApplication FindRestoredWebApplication(Guid originalId)
		{
			SPBackupRestoreObject spbackupRestoreObject = this.Self.Root.FindObject(originalId);
			if (spbackupRestoreObject == null || !spbackupRestoreObject.CanRestore || spbackupRestoreObject.Information.IsFailure)
			{
				return null;
			}
			Guid guid = Guid.Empty;
			string parameter = spbackupRestoreObject.Information.GetParameter("WebApplicationId");
			if (string.IsNullOrEmpty(parameter))
			{
				guid = originalId;
			}
			else
			{
				guid = new Guid(parameter);
			}
			return (SPWebApplication)SPFarm.Local.GetObject(guid);
		}

		// Token: 0x06008B3D RID: 35645 RVA: 0x003D6960 File Offset: 0x003D4B60
		internal void BackupSPPersistedObjectState()
		{
			SPPersistedObject sppersistedObject = this.Self.IBackupRestore as SPPersistedObject;
			if (sppersistedObject == null)
			{
				return;
			}
			string text = this.GenerateFileMapping(this.Self.Id + "STATE.xml");
			this.SaveXml(sppersistedObject.GetStateXml(), text);
		}

		// Token: 0x06008B3E RID: 35646 RVA: 0x003D69B8 File Offset: 0x003D4BB8
		internal void LoadSPPersistedObjectState()
		{
			SPPersistedObject sppersistedObject = this.Self.IBackupRestore as SPPersistedObject;
			if (sppersistedObject == null)
			{
				return;
			}
			string text = this.ReverseFileMapping(this.Self.Id + "STATE.xml");
			XmlDocument xmlDocument = this.RetrieveXml(text);
			long num = (long)SPConstants.InvalidRowVersion;
			SPPersistedObject sppersistedObject2 = null;
			if (SPFarm.Local != null && sppersistedObject.Id != Guid.Empty)
			{
				sppersistedObject2 = SPFarm.Local.GetObject(sppersistedObject.Id);
			}
			if (sppersistedObject2 != null)
			{
				num = sppersistedObject2.Version;
			}
			else if (sppersistedObject.DependencyIds != null)
			{
				sppersistedObject.DependencyIds.Clear();
			}
			string text2 = sppersistedObject.Name;
			if (text2 == null)
			{
				text2 = string.Empty;
			}
			sppersistedObject.Initialize(SPConfigurationDatabase.Local, sppersistedObject.Id, this.Parent.Id, text2, SPObjectStatus.Online, num, xmlDocument);
		}

		// Token: 0x06008B3F RID: 35647 RVA: 0x003D6AA0 File Offset: 0x003D4CA0
		internal void Log(DeploymentLogSeverity severity, string message)
		{
			this.m_BackupRestore.Log(severity, SPResource.GetString("BackupRestoreLogMessage", new object[]
			{
				this.Self.Name,
				message
			}));
		}

		// Token: 0x06008B40 RID: 35648 RVA: 0x003D6AE0 File Offset: 0x003D4CE0
		internal void SaveXml(XmlDocument doc, string filename)
		{
			try
			{
				using (SecurityContext.RevertToSelf())
				{
					doc.Save(this.Location + filename);
				}
			}
			catch
			{
				throw;
			}
		}

		// Token: 0x06008B41 RID: 35649 RVA: 0x003D6B34 File Offset: 0x003D4D34
		internal XmlDocument RetrieveXml(string filename)
		{
			XmlDocument xmlDocument = new XmlDocument();
			XmlTextReader xmlTextReader = null;
			try
			{
				using (SecurityContext.RevertToSelf())
				{
					string text = this.Location + filename;
					FileInfo fileInfo = new FileInfo(text);
					if (!fileInfo.Exists)
					{
						throw new SPException(SPResource.GetString("BackupFileNotFound", new object[] { text }));
					}
					try
					{
						xmlTextReader = new XmlTextReader(text);
						xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
						xmlDocument.Load(xmlTextReader);
					}
					finally
					{
						if (xmlTextReader != null)
						{
							xmlTextReader.Close();
						}
					}
				}
			}
			catch
			{
				throw;
			}
			return xmlDocument;
		}

		// Token: 0x04004E25 RID: 20005
		private const string SPObjectGroup = "SPObjectGroup";

		// Token: 0x04004E26 RID: 20006
		private SPPercentage m_CurrentProgress;

		// Token: 0x04004E27 RID: 20007
		private SPBackupRestoreParameterCollection m_Parameters;

		// Token: 0x04004E28 RID: 20008
		private DateTime m_LastUpdate;

		// Token: 0x04004E29 RID: 20009
		private SPFileNameGenerator m_FileGenerator;

		// Token: 0x04004E2A RID: 20010
		private string m_FailureMessage;

		// Token: 0x04004E2B RID: 20011
		private SPBackupRestore m_BackupRestore;

		// Token: 0x04004E2C RID: 20012
		private SPBackupRestoreObject m_BackupRestoreObject;

		// Token: 0x04004E2D RID: 20013
		private bool m_IsReadOnly = true;
	}
}
