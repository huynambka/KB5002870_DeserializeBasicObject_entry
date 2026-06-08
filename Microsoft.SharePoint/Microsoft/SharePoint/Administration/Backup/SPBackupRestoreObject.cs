using System;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Deployment;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Backup
{
	// Token: 0x02000CB3 RID: 3251
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPBackupRestoreObject
	{
		// Token: 0x06008BAA RID: 35754 RVA: 0x003D7AD8 File Offset: 0x003D5CD8
		internal SPBackupRestoreObject()
			: this(null, null)
		{
		}

		// Token: 0x06008BAB RID: 35755 RVA: 0x003D7AE2 File Offset: 0x003D5CE2
		internal SPBackupRestoreObject(IBackupRestore backupRestore)
			: this(backupRestore, null)
		{
		}

		// Token: 0x06008BAC RID: 35756 RVA: 0x003D7AEC File Offset: 0x003D5CEC
		internal SPBackupRestoreObject(IBackupRestore backupRestore, SPBackupRestoreInformation arguments)
		{
			this.m_IBackupRestore = backupRestore;
			this.m_Information = arguments;
			this.m_CurrentPhase = SPBackupRestorePhaseType.NotStarted;
			this.m_CanBackup = true;
			this.m_CanRestore = true;
			this.m_Children = new SPBackupRestoreObjectCollection();
		}

		// Token: 0x170029D8 RID: 10712
		// (get) Token: 0x06008BAD RID: 35757 RVA: 0x003D7B22 File Offset: 0x003D5D22
		public IBackupRestore IBackupRestore
		{
			get
			{
				return this.m_IBackupRestore;
			}
		}

		// Token: 0x170029D9 RID: 10713
		// (get) Token: 0x06008BAE RID: 35758 RVA: 0x003D7B2A File Offset: 0x003D5D2A
		public SPBackupRestoreInformation Information
		{
			get
			{
				return this.m_Information;
			}
		}

		// Token: 0x170029DA RID: 10714
		// (get) Token: 0x06008BAF RID: 35759 RVA: 0x003D7B34 File Offset: 0x003D5D34
		internal SPBackupRestoreObject Root
		{
			get
			{
				SPBackupRestoreObject spbackupRestoreObject = this;
				while (!spbackupRestoreObject.IsRoot)
				{
					spbackupRestoreObject = spbackupRestoreObject.Parent;
				}
				return spbackupRestoreObject;
			}
		}

		// Token: 0x170029DB RID: 10715
		// (get) Token: 0x06008BB0 RID: 35760 RVA: 0x003D7B55 File Offset: 0x003D5D55
		public bool IsRoot
		{
			get
			{
				return this.m_Parent == null;
			}
		}

		// Token: 0x170029DC RID: 10716
		// (get) Token: 0x06008BB1 RID: 35761 RVA: 0x003D7B60 File Offset: 0x003D5D60
		public SPBackupRestoreObjectCollection Children
		{
			get
			{
				return this.m_Children;
			}
		}

		// Token: 0x170029DD RID: 10717
		// (get) Token: 0x06008BB2 RID: 35762 RVA: 0x003D7B68 File Offset: 0x003D5D68
		public string DisplayName
		{
			get
			{
				string parameter = this.Information.GetParameter("SPNewName");
				string parameter2 = this.Information.GetParameter("SPName");
				string text = (string.IsNullOrEmpty(parameter2) ? this.Name : parameter2);
				if (!string.IsNullOrEmpty(parameter) && !parameter.Equals(text))
				{
					text = SPResource.GetString("ObjectNewNameRestore", new object[] { parameter, text });
				}
				return text;
			}
		}

		// Token: 0x170029DE RID: 10718
		// (get) Token: 0x06008BB3 RID: 35763 RVA: 0x003D7BD8 File Offset: 0x003D5DD8
		public string Name
		{
			get
			{
				string text = this.IBackupRestore.Name;
				if (string.IsNullOrEmpty(text))
				{
					SPPersistedObject sppersistedObject = this.IBackupRestore as SPPersistedObject;
					if (sppersistedObject != null)
					{
						text = sppersistedObject.TypeName;
					}
				}
				if (string.IsNullOrEmpty(text))
				{
					text = this.IBackupRestore.GetType().Name;
				}
				if (this.IBackupRestore is SPFarm)
				{
					text = SPResource.GetString("FarmTypeName", new object[0]);
				}
				return text;
			}
		}

		// Token: 0x170029DF RID: 10719
		// (get) Token: 0x06008BB4 RID: 35764 RVA: 0x003D7C4D File Offset: 0x003D5E4D
		public Guid Id
		{
			get
			{
				return this.IBackupRestore.Id;
			}
		}

		// Token: 0x170029E0 RID: 10720
		// (get) Token: 0x06008BB5 RID: 35765 RVA: 0x003D7C5A File Offset: 0x003D5E5A
		public string FullPath
		{
			get
			{
				return this.ToString();
			}
		}

		// Token: 0x170029E1 RID: 10721
		// (get) Token: 0x06008BB6 RID: 35766 RVA: 0x003D7C62 File Offset: 0x003D5E62
		public SPBackupRestoreObject Parent
		{
			get
			{
				return this.m_Parent;
			}
		}

		// Token: 0x170029E2 RID: 10722
		// (get) Token: 0x06008BB7 RID: 35767 RVA: 0x003D7C6C File Offset: 0x003D5E6C
		// (set) Token: 0x06008BB8 RID: 35768 RVA: 0x003D7C98 File Offset: 0x003D5E98
		public bool CanRestore
		{
			get
			{
				bool flag = this.m_CanRestore;
				if (this.IBackupRestore == null || this.Information.IsFailure)
				{
					flag = false;
				}
				return flag;
			}
			set
			{
				this.m_CanRestore = value;
			}
		}

		// Token: 0x170029E3 RID: 10723
		// (get) Token: 0x06008BB9 RID: 35769 RVA: 0x003D7CA4 File Offset: 0x003D5EA4
		// (set) Token: 0x06008BBA RID: 35770 RVA: 0x003D7CC3 File Offset: 0x003D5EC3
		public bool CanBackup
		{
			get
			{
				bool flag = this.m_CanBackup;
				if (this.IBackupRestore == null)
				{
					flag = false;
				}
				return flag;
			}
			set
			{
				this.m_CanBackup = value;
			}
		}

		// Token: 0x170029E4 RID: 10724
		// (get) Token: 0x06008BBB RID: 35771 RVA: 0x003D7CCC File Offset: 0x003D5ECC
		public bool MustRename
		{
			get
			{
				return this.m_MustRename;
			}
		}

		// Token: 0x170029E5 RID: 10725
		// (get) Token: 0x06008BBC RID: 35772 RVA: 0x003D7CD4 File Offset: 0x003D5ED4
		// (set) Token: 0x06008BBD RID: 35773 RVA: 0x003D7CDC File Offset: 0x003D5EDC
		public SPBackupRestorePhaseType CurrentPhase
		{
			get
			{
				return this.m_CurrentPhase;
			}
			internal set
			{
				this.m_CurrentPhase = value;
			}
		}

		// Token: 0x170029E6 RID: 10726
		// (get) Token: 0x06008BBE RID: 35774 RVA: 0x003D7CE5 File Offset: 0x003D5EE5
		public bool IsFarmSelected
		{
			get
			{
				return this.Information.BackupRestore.TopComponentObject.Id == this.Root.Id;
			}
		}

		// Token: 0x170029E7 RID: 10727
		// (get) Token: 0x06008BBF RID: 35775 RVA: 0x003D7D0C File Offset: 0x003D5F0C
		internal bool CanRestoreIgnoreFailure
		{
			get
			{
				return this.m_CanRestore;
			}
		}

		// Token: 0x170029E8 RID: 10728
		// (get) Token: 0x06008BC0 RID: 35776 RVA: 0x003D7D14 File Offset: 0x003D5F14
		internal SPBackupRestoreObject FirstChild
		{
			get
			{
				SPBackupRestoreObject spbackupRestoreObject = null;
				if (this.m_Children.Count > 0)
				{
					spbackupRestoreObject = this.m_Children[0];
				}
				return spbackupRestoreObject;
			}
		}

		// Token: 0x06008BC1 RID: 35777 RVA: 0x003D7D3F File Offset: 0x003D5F3F
		internal void SetInformation(SPBackupRestoreInformation value)
		{
			this.m_Information = value;
		}

		// Token: 0x06008BC2 RID: 35778 RVA: 0x003D7D48 File Offset: 0x003D5F48
		internal void SetNullParent()
		{
			if (this.Parent != null)
			{
				this.Parent.Children.Remove(this);
			}
			this.m_Parent = null;
		}

		// Token: 0x06008BC3 RID: 35779 RVA: 0x003D7D6A File Offset: 0x003D5F6A
		internal void SetMustRename(bool mustRename)
		{
			this.m_MustRename = mustRename;
		}

		// Token: 0x06008BC4 RID: 35780 RVA: 0x003D7D73 File Offset: 0x003D5F73
		internal void SetIBackupRestore(IBackupRestore br)
		{
			this.m_IBackupRestore = br;
		}

		// Token: 0x06008BC5 RID: 35781 RVA: 0x003D7D7C File Offset: 0x003D5F7C
		internal void AddSPPersistedChildren()
		{
			SPPersistedObject sppersistedObject = this.IBackupRestore as SPPersistedObject;
			if (sppersistedObject == null)
			{
				return;
			}
			SPBackupRestoreObject.SPPersistedObjectCollection sppersistedObjectCollection = new SPBackupRestoreObject.SPPersistedObjectCollection(sppersistedObject);
			foreach (SPPersistedObject sppersistedObject2 in sppersistedObjectCollection)
			{
				IBackupRestore backupRestore = sppersistedObject2 as IBackupRestore;
				if (sppersistedObject2.Id != sppersistedObject2.ParentId && backupRestore != null)
				{
					try
					{
						backupRestore.AddBackupObjects(this);
					}
					catch (Exception ex)
					{
						string text = ex.Message + Environment.NewLine + ex.StackTrace;
						ULS.SendTraceTag(1635149174U, ULSCat.msoulscat_WSS_Backup_Restore, ULSTraceLevel.High, "{0}", new object[] { text });
					}
				}
			}
		}

		// Token: 0x06008BC6 RID: 35782 RVA: 0x003D7E58 File Offset: 0x003D6058
		public void AddChild(SPBackupRestoreObject component)
		{
			component.m_Parent = this;
			if (this.Information != null)
			{
				this.Information.BackupRestore.SetBackupInformation(component);
			}
			this.m_Children.Add(component);
		}

		// Token: 0x06008BC7 RID: 35783 RVA: 0x003D7E86 File Offset: 0x003D6086
		internal void AddChildFirst(SPBackupRestoreObject component)
		{
			component.m_Parent = this;
			if (this.Information != null)
			{
				this.Information.BackupRestore.SetBackupInformation(component);
			}
			this.m_Children.AddFirst(component);
		}

		// Token: 0x06008BC8 RID: 35784 RVA: 0x003D7EB4 File Offset: 0x003D60B4
		public SPBackupRestoreObject AddChild(IBackupRestore component)
		{
			SPBackupRestoreObject spbackupRestoreObject = new SPBackupRestoreObject(component);
			this.AddChild(spbackupRestoreObject);
			return spbackupRestoreObject;
		}

		// Token: 0x06008BC9 RID: 35785 RVA: 0x003D7ED0 File Offset: 0x003D60D0
		public bool Rename(string paramName, string inputValue)
		{
			bool flag = false;
			if (this.Information != null && !this.Information.IsBackup)
			{
				this.Information.SetInputValue(paramName, inputValue);
				flag = true;
				SPRestoreInformation sprestoreInformation = this.Information as SPRestoreInformation;
				if (sprestoreInformation != null && sprestoreInformation.ParentRestoreInformation != null && sprestoreInformation.ParentRestoreInformation.Self != null)
				{
					sprestoreInformation.ParentRestoreInformation.Self.Rename(paramName, inputValue);
				}
			}
			return flag;
		}

		// Token: 0x06008BCA RID: 35786 RVA: 0x003D7F3C File Offset: 0x003D613C
		public bool Rename(string newServer, string newLocation, string newName)
		{
			bool flag = false;
			if (this.Information != null && !this.Information.IsBackup)
			{
				SPRestoreInformation sprestoreInformation = this.Information as SPRestoreInformation;
				if (sprestoreInformation != null && sprestoreInformation.ParentRestoreInformation != null && sprestoreInformation.ParentRestoreInformation.Self != null)
				{
					sprestoreInformation.ParentRestoreInformation.Self.Rename(newServer, newLocation, newName);
				}
				if (string.IsNullOrEmpty(newServer))
				{
					newServer = this.Information.GetParameter("SPServer");
				}
				if (string.IsNullOrEmpty(newLocation))
				{
					newLocation = this.Information.GetParameter("SPLocation");
				}
				if (string.IsNullOrEmpty(newName))
				{
					newName = this.Information.GetParameter("SPName");
				}
				this.Information.IsReadOnly = false;
				this.Information.SetInputValue("SPServer", newServer);
				this.Information.SetInputValue("SPLocation", newLocation);
				this.Information.SetInputValue("SPName", newName);
				this.Information.IsReadOnly = true;
				flag = true;
			}
			return flag;
		}

		// Token: 0x06008BCB RID: 35787 RVA: 0x003D803C File Offset: 0x003D623C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			SPBackupRestoreObject spbackupRestoreObject = this;
			do
			{
				IBackupRestore ibackupRestore = spbackupRestoreObject.IBackupRestore;
				if (ibackupRestore != null)
				{
					stringBuilder.Insert(0, spbackupRestoreObject.Name);
					if (!spbackupRestoreObject.IsRoot)
					{
						stringBuilder.Insert(0, SPBackupRestore.TreeSeparator);
					}
				}
				spbackupRestoreObject = spbackupRestoreObject.Parent;
			}
			while (spbackupRestoreObject != null);
			return stringBuilder.ToString();
		}

		// Token: 0x06008BCC RID: 35788 RVA: 0x003D8090 File Offset: 0x003D6290
		public SPBackupRestoreObject FindObject(Guid id)
		{
			SPBackupRestoreObject spbackupRestoreObject = this.Parent;
			if (spbackupRestoreObject == null || spbackupRestoreObject.m_IBackupRestore == null)
			{
				spbackupRestoreObject = this;
			}
			return SPBackupRestoreObject.FindObject(spbackupRestoreObject, id);
		}

		// Token: 0x06008BCD RID: 35789 RVA: 0x003D80B8 File Offset: 0x003D62B8
		public void Reparent(SPBackupRestoreObject newParent)
		{
			if (newParent == null)
			{
				throw new ArgumentNullException("newParent");
			}
			if (this.IsRoot)
			{
				return;
			}
			for (int i = 0; i < this.Parent.Children.Count; i++)
			{
				if (this.Parent.Children[i].Id == this.Id)
				{
					this.Parent.Children.Remove(i);
					break;
				}
			}
			this.m_Parent = newParent;
			if (newParent != null && newParent.Children != null)
			{
				newParent.Children.Add(this);
			}
		}

		// Token: 0x06008BCE RID: 35790 RVA: 0x003D814C File Offset: 0x003D634C
		private static SPBackupRestoreObject FindObject(SPBackupRestoreObject node, Guid id)
		{
			if (node.Id == id)
			{
				return node;
			}
			if (node.Children == null)
			{
				return null;
			}
			foreach (object obj in node.Children)
			{
				SPBackupRestoreObject spbackupRestoreObject = (SPBackupRestoreObject)obj;
				SPBackupRestoreObject spbackupRestoreObject2 = SPBackupRestoreObject.FindObject(spbackupRestoreObject, id);
				if (spbackupRestoreObject2 != null)
				{
					return spbackupRestoreObject2;
				}
			}
			return null;
		}

		// Token: 0x06008BCF RID: 35791 RVA: 0x003D81D0 File Offset: 0x003D63D0
		internal void GetXml(XmlTextWriter writer, bool forDisk)
		{
			if (this.IBackupRestore == null)
			{
				return;
			}
			writer.WriteStartElement("SPBackupObject");
			writer.WriteAttributeString("Name", this.Name);
			if (this.IBackupRestore != null)
			{
				writer.WriteStartElement("SPBackupRestoreClass");
				writer.WriteString(this.IBackupRestore.GetType().AssemblyQualifiedName);
				writer.WriteEndElement();
				writer.WriteStartElement("SPBackupSelectable");
				writer.WriteString(this.IBackupRestore.CanSelectForBackup.ToString());
				writer.WriteEndElement();
				writer.WriteStartElement("SPRestoreSelectable");
				writer.WriteString(this.IBackupRestore.CanSelectForRestore.ToString());
				writer.WriteEndElement();
			}
			writer.WriteStartElement("SPName");
			writer.WriteString(this.IBackupRestore.Name);
			writer.WriteEndElement();
			writer.WriteStartElement("SPId");
			writer.WriteString(this.Id.ToString());
			writer.WriteEndElement();
			writer.WriteStartElement("SPCanBackup");
			writer.WriteString(this.CanBackup.ToString());
			writer.WriteEndElement();
			writer.WriteStartElement("SPCanRestore");
			writer.WriteString(this.CanRestore.ToString());
			writer.WriteEndElement();
			if (this.Information != null)
			{
				writer.WriteStartElement("SPCurrentProgress");
				writer.WriteString(this.Information.CurrentProgress.ToString(CultureInfo.InvariantCulture));
				writer.WriteEndElement();
				writer.WriteStartElement("SPLastUpdate");
				writer.WriteString(this.Information.LastUpdate.ToString(CultureInfo.InvariantCulture));
				writer.WriteEndElement();
				writer.WriteStartElement("SPCurrentPhase");
				writer.WriteString(this.CurrentPhase.ToString());
				writer.WriteEndElement();
				if (forDisk)
				{
					writer.WriteStartElement("SPParameters");
					if (this.Information.Parameters != null)
					{
						foreach (SPBackupRestoreParameter spbackupRestoreParameter in this.Information.Parameters)
						{
							spbackupRestoreParameter.Serialize(writer);
						}
					}
					writer.WriteEndElement();
				}
			}
			if (this.Information.IsFailure)
			{
				writer.WriteStartElement("SPFailure");
				writer.WriteCData(this.Information.FailureMessage);
				writer.WriteEndElement();
			}
			writer.WriteEndElement();
		}

		// Token: 0x06008BD0 RID: 35792 RVA: 0x003D8450 File Offset: 0x003D6650
		internal static SPBackupRestoreObject ReadXml(XmlTextReader reader, SPBackupRestore spbr)
		{
			string text = null;
			string text2 = null;
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			bool flag4 = false;
			Guid empty = Guid.Empty;
			string text3 = string.Empty;
			bool flag5 = !spbr.Settings.IsBackup && spbr.Settings is SPRestoreSettings && ((SPRestoreSettings)spbr.Settings).RestoreEntireFarm;
			SPBackupRestoreInformation spbackupRestoreInformation;
			if (spbr.IsBackup)
			{
				spbackupRestoreInformation = new SPBackupInformation(spbr, null);
			}
			else
			{
				spbackupRestoreInformation = new SPRestoreInformation(spbr, null);
			}
			while (reader.Read())
			{
				if (reader.IsStartElement("SPBackupRestoreClass"))
				{
					text = reader.ReadString();
				}
				else if (reader.IsStartElement("SPName"))
				{
					text3 = reader.ReadString();
				}
				else if (reader.IsStartElement("SPId"))
				{
					empty = new Guid(reader.ReadString());
				}
				else if (reader.IsStartElement("SPCanBackup"))
				{
					flag2 = bool.Parse(reader.ReadString());
				}
				else if (reader.IsStartElement("SPCanRestore"))
				{
					flag = bool.Parse(reader.ReadString());
				}
				else if (reader.IsStartElement("SPBackupSelectable"))
				{
					flag4 = bool.Parse(reader.ReadString());
				}
				else if (reader.IsStartElement("SPRestoreSelectable"))
				{
					flag3 = bool.Parse(reader.ReadString());
				}
				else if (reader.IsStartElement("SPParameter"))
				{
					SPBackupRestoreParameter spbackupRestoreParameter = SPBackupRestoreParameter.DeSerialize(reader);
					spbackupRestoreInformation.IsReadOnly = false;
					spbackupRestoreInformation.SetParameter(spbackupRestoreParameter.Key, spbackupRestoreParameter);
					spbackupRestoreInformation.IsReadOnly = true;
					if (spbackupRestoreParameter.Key.Equals("Id") && empty.Equals(Guid.Empty))
					{
						empty = new Guid(spbackupRestoreParameter.Value);
					}
				}
				else if (reader.IsStartElement("SPFailure"))
				{
					text2 = reader.ReadString();
				}
				else if (reader.Name.Equals("SPBackupObject") && reader.NodeType == XmlNodeType.EndElement)
				{
					break;
				}
			}
			object obj;
			if (!flag5 && typeof(SPFarm).AssemblyQualifiedName.Equals(text))
			{
				obj = SPFarm.Local;
			}
			else
			{
				obj = SPBackupRestoreObject.CreateClass(text, text3, spbr);
			}
			IBackupRestore backupRestore = (IBackupRestore)obj;
			SPFarm spfarm = backupRestore as SPFarm;
			if (spfarm == null)
			{
				backupRestore.Id = empty;
				backupRestore.Name = text3;
			}
			if (flag5 && spfarm != null)
			{
				backupRestore.Id = SPFarm.Local.Id;
			}
			if (!flag5)
			{
				SPPersistedObject sppersistedObject = backupRestore as SPPersistedObject;
				if (sppersistedObject != null)
				{
					sppersistedObject.PersistedStoreProvider = SPConfigurationDatabase.Local;
				}
			}
			IUpgradable upgradable = backupRestore as IUpgradable;
			if (upgradable != null)
			{
				upgradable.NeedsUpgrade = true;
			}
			SPBackupRestoreObject spbackupRestoreObject = new SPBackupRestoreObject(backupRestore, spbackupRestoreInformation);
			spbackupRestoreInformation.Self = spbackupRestoreObject;
			if (spbr.IsBackup)
			{
				spbackupRestoreInformation.FailureMessage = text2;
			}
			else if (!string.IsNullOrEmpty(text2))
			{
				spbackupRestoreInformation.FailureMessage = SPResource.GetString("BackupFailedNoRestore", new object[0]);
			}
			GenericBackupRestore genericBackupRestore = backupRestore as GenericBackupRestore;
			if (genericBackupRestore != null)
			{
				genericBackupRestore.RegisterErrorMessage(spbackupRestoreInformation);
				flag = false;
				flag2 = false;
			}
			if (!flag5 && backupRestore is SPConfigurationDatabase)
			{
				flag = false;
			}
			spbackupRestoreObject.m_CanBackup = flag2;
			spbackupRestoreObject.m_CanRestore = flag;
			if (backupRestore != null)
			{
				backupRestore.CanSelectForBackup = flag4;
				backupRestore.CanSelectForRestore = flag3;
				if (!spbr.IsBackup && spbr.RestoreMethod == SPRestoreMethodType.New && backupRestore.CanRenameOnRestore)
				{
					spbackupRestoreObject.SetMustRename(true);
				}
			}
			return spbackupRestoreObject;
		}

		// Token: 0x06008BD1 RID: 35793 RVA: 0x003D87AC File Offset: 0x003D69AC
		private static object CreateClass(string className, string name, SPBackupRestore spbr)
		{
			Type type = null;
			try
			{
				type = Type.GetType(className);
			}
			catch (FileLoadException)
			{
				return new GenericBackupRestore(SPResource.GetString("CannotLoadClass", new object[] { className }));
			}
			if (type == null)
			{
				return new GenericBackupRestore(SPResource.GetString("CannotLoadClass", new object[] { className }));
			}
			ConstructorInfo constructor = type.GetConstructor(Type.EmptyTypes);
			if (constructor == null)
			{
				return new GenericBackupRestore(SPResource.GetString("DefaultConstructorRequired", new object[] { type.ToString() }));
			}
			object obj = null;
			try
			{
				obj = constructor.Invoke(Type.EmptyTypes);
			}
			catch (MethodAccessException ex)
			{
				SPBackupRestoreObject.HandleException(ex, name, spbr);
				return new GenericBackupRestore(ex.Message);
			}
			catch (TargetInvocationException ex2)
			{
				SPBackupRestoreObject.HandleException(ex2, name, spbr);
				return new GenericBackupRestore(ex2.Message);
			}
			catch (TargetParameterCountException ex3)
			{
				SPBackupRestoreObject.HandleException(ex3, name, spbr);
				return new GenericBackupRestore(SPResource.GetString("DefaultConstructorRequired", new object[] { className }));
			}
			if (obj == null)
			{
				return new GenericBackupRestore("Could not invoke class " + className);
			}
			return obj;
		}

		// Token: 0x06008BD2 RID: 35794 RVA: 0x003D8908 File Offset: 0x003D6B08
		private static void HandleException(Exception e, string name, SPBackupRestore spbr)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(SPResource.GetString("CurrentObjectBackupRestore", new object[] { name }));
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("\t");
			while (e.InnerException != null)
			{
				e = e.InnerException;
			}
			stringBuilder.Append(e.GetType().Name);
			stringBuilder.Append(": ");
			stringBuilder.Append(e.Message);
			spbr.Log(DeploymentLogSeverity.Error, stringBuilder.ToString());
			spbr.Log(DeploymentLogSeverity.Debug, e.StackTrace);
		}

		// Token: 0x04004E3F RID: 20031
		public const string SPDescription = "SPDescription";

		// Token: 0x04004E40 RID: 20032
		public const string SPTypeName = "SPTypeName";

		// Token: 0x04004E41 RID: 20033
		public const string SPLocation = "SPLocation";

		// Token: 0x04004E42 RID: 20034
		public const string SPName = "SPName";

		// Token: 0x04004E43 RID: 20035
		public const string SPServer = "SPServer";

		// Token: 0x04004E44 RID: 20036
		public const string SPUserName = "SPUserName";

		// Token: 0x04004E45 RID: 20037
		public const string SPNewServer = "SPNewServer";

		// Token: 0x04004E46 RID: 20038
		public const string SPNewLocation = "SPNewLocation";

		// Token: 0x04004E47 RID: 20039
		public const string SPNewName = "SPNewName";

		// Token: 0x04004E48 RID: 20040
		public const string SPNewUserName = "SPNewUserName";

		// Token: 0x04004E49 RID: 20041
		public const string SPNewPassword = "SPNewPassword";

		// Token: 0x04004E4A RID: 20042
		public const string SPWebApplicationId = "WebApplicationId";

		// Token: 0x04004E4B RID: 20043
		internal const string SPRequestDifferentialBackup = "SPRequestDifferentialBackup";

		// Token: 0x04004E4C RID: 20044
		private SPBackupRestoreInformation m_Information;

		// Token: 0x04004E4D RID: 20045
		private IBackupRestore m_IBackupRestore;

		// Token: 0x04004E4E RID: 20046
		private bool m_CanBackup;

		// Token: 0x04004E4F RID: 20047
		private bool m_CanRestore;

		// Token: 0x04004E50 RID: 20048
		private bool m_MustRename;

		// Token: 0x04004E51 RID: 20049
		private SPBackupRestoreObjectCollection m_Children;

		// Token: 0x04004E52 RID: 20050
		private SPBackupRestoreObject m_Parent;

		// Token: 0x04004E53 RID: 20051
		private SPBackupRestorePhaseType m_CurrentPhase;

		// Token: 0x02000CB4 RID: 3252
		[Guid("74AF2C1B-FE58-4b38-FFAC-43E7C9365F82")]
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		internal sealed class SPPersistedObjectCollection : SPPersistedChildCollection<SPPersistedObject>
		{
			// Token: 0x06008BD3 RID: 35795 RVA: 0x003D89A8 File Offset: 0x003D6BA8
			internal SPPersistedObjectCollection(SPPersistedObject obj)
				: base(obj)
			{
			}
		}
	}
}
