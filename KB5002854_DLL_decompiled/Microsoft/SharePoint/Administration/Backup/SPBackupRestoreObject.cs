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

namespace Microsoft.SharePoint.Administration.Backup;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPBackupRestoreObject
{
	[Guid("74AF2C1B-FE58-4b38-FFAC-43E7C9365F82")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class SPPersistedObjectCollection : SPPersistedChildCollection<SPPersistedObject>
	{
		internal SPPersistedObjectCollection(SPPersistedObject obj)
			: base(obj)
		{
		}
	}

	public const string SPDescription = "SPDescription";

	public const string SPTypeName = "SPTypeName";

	public const string SPLocation = "SPLocation";

	public const string SPName = "SPName";

	public const string SPServer = "SPServer";

	public const string SPUserName = "SPUserName";

	public const string SPNewServer = "SPNewServer";

	public const string SPNewLocation = "SPNewLocation";

	public const string SPNewName = "SPNewName";

	public const string SPNewUserName = "SPNewUserName";

	public const string SPNewPassword = "SPNewPassword";

	public const string SPWebApplicationId = "WebApplicationId";

	internal const string SPRequestDifferentialBackup = "SPRequestDifferentialBackup";

	private SPBackupRestoreInformation m_Information;

	private IBackupRestore m_IBackupRestore;

	private bool m_CanBackup;

	private bool m_CanRestore;

	private bool m_MustRename;

	private SPBackupRestoreObjectCollection m_Children;

	private SPBackupRestoreObject m_Parent;

	private SPBackupRestorePhaseType m_CurrentPhase;

	public IBackupRestore IBackupRestore => m_IBackupRestore;

	public SPBackupRestoreInformation Information => m_Information;

	internal SPBackupRestoreObject Root
	{
		get
		{
			SPBackupRestoreObject sPBackupRestoreObject = this;
			while (!sPBackupRestoreObject.IsRoot)
			{
				sPBackupRestoreObject = sPBackupRestoreObject.Parent;
			}
			return sPBackupRestoreObject;
		}
	}

	public bool IsRoot => m_Parent == null;

	public SPBackupRestoreObjectCollection Children => m_Children;

	public string DisplayName
	{
		get
		{
			string parameter = Information.GetParameter("SPNewName");
			string parameter2 = Information.GetParameter("SPName");
			string text = (string.IsNullOrEmpty(parameter2) ? Name : parameter2);
			if (!string.IsNullOrEmpty(parameter) && !parameter.Equals(text))
			{
				text = SPResource.GetString("ObjectNewNameRestore", parameter, text);
			}
			return text;
		}
	}

	public string Name
	{
		get
		{
			string text = IBackupRestore.Name;
			if (string.IsNullOrEmpty(text))
			{
				SPPersistedObject sPPersistedObject = IBackupRestore as SPPersistedObject;
				if (sPPersistedObject != null)
				{
					text = sPPersistedObject.TypeName;
				}
			}
			if (string.IsNullOrEmpty(text))
			{
				text = IBackupRestore.GetType().Name;
			}
			if (IBackupRestore is SPFarm)
			{
				text = SPResource.GetString("FarmTypeName");
			}
			return text;
		}
	}

	public Guid Id => IBackupRestore.Id;

	public string FullPath => ToString();

	public SPBackupRestoreObject Parent => m_Parent;

	public bool CanRestore
	{
		get
		{
			bool result = m_CanRestore;
			if (IBackupRestore == null || Information.IsFailure)
			{
				result = false;
			}
			return result;
		}
		set
		{
			m_CanRestore = value;
		}
	}

	public bool CanBackup
	{
		get
		{
			bool result = m_CanBackup;
			if (IBackupRestore == null)
			{
				result = false;
			}
			return result;
		}
		set
		{
			m_CanBackup = value;
		}
	}

	public bool MustRename => m_MustRename;

	public SPBackupRestorePhaseType CurrentPhase
	{
		get
		{
			return m_CurrentPhase;
		}
		internal set
		{
			m_CurrentPhase = value;
		}
	}

	public bool IsFarmSelected => Information.BackupRestore.TopComponentObject.Id == Root.Id;

	internal bool CanRestoreIgnoreFailure => m_CanRestore;

	internal SPBackupRestoreObject FirstChild
	{
		get
		{
			SPBackupRestoreObject result = null;
			if (m_Children.Count > 0)
			{
				result = m_Children[0];
			}
			return result;
		}
	}

	internal SPBackupRestoreObject()
		: this(null, null)
	{
	}

	internal SPBackupRestoreObject(IBackupRestore backupRestore)
		: this(backupRestore, null)
	{
	}

	internal SPBackupRestoreObject(IBackupRestore backupRestore, SPBackupRestoreInformation arguments)
	{
		m_IBackupRestore = backupRestore;
		m_Information = arguments;
		m_CurrentPhase = SPBackupRestorePhaseType.NotStarted;
		m_CanBackup = true;
		m_CanRestore = true;
		m_Children = new SPBackupRestoreObjectCollection();
	}

	internal void SetInformation(SPBackupRestoreInformation value)
	{
		m_Information = value;
	}

	internal void SetNullParent()
	{
		if (Parent != null)
		{
			Parent.Children.Remove(this);
		}
		m_Parent = null;
	}

	internal void SetMustRename(bool mustRename)
	{
		m_MustRename = mustRename;
	}

	internal void SetIBackupRestore(IBackupRestore br)
	{
		m_IBackupRestore = br;
	}

	internal void AddSPPersistedChildren()
	{
		SPPersistedObject sPPersistedObject = IBackupRestore as SPPersistedObject;
		if (sPPersistedObject == null)
		{
			return;
		}
		SPPersistedObjectCollection sPPersistedObjectCollection = new SPPersistedObjectCollection(sPPersistedObject);
		foreach (SPPersistedObject item in sPPersistedObjectCollection)
		{
			IBackupRestore backupRestore = item as IBackupRestore;
			if (item.Id != item.ParentId && backupRestore != null)
			{
				try
				{
					backupRestore.AddBackupObjects(this);
				}
				catch (Exception ex)
				{
					string text = ex.Message + Environment.NewLine + ex.StackTrace;
					ULS.SendTraceTag(1635149174u, ULSCat.msoulscat_WSS_Backup_Restore, ULSTraceLevel.High, "{0}", text);
				}
			}
		}
	}

	public void AddChild(SPBackupRestoreObject component)
	{
		component.m_Parent = this;
		if (Information != null)
		{
			Information.BackupRestore.SetBackupInformation(component);
		}
		m_Children.Add(component);
	}

	internal void AddChildFirst(SPBackupRestoreObject component)
	{
		component.m_Parent = this;
		if (Information != null)
		{
			Information.BackupRestore.SetBackupInformation(component);
		}
		m_Children.AddFirst(component);
	}

	public SPBackupRestoreObject AddChild(IBackupRestore component)
	{
		SPBackupRestoreObject sPBackupRestoreObject = new SPBackupRestoreObject(component);
		AddChild(sPBackupRestoreObject);
		return sPBackupRestoreObject;
	}

	public bool Rename(string paramName, string inputValue)
	{
		bool result = false;
		if (Information != null && !Information.IsBackup)
		{
			Information.SetInputValue(paramName, inputValue);
			result = true;
			if (Information is SPRestoreInformation { ParentRestoreInformation: not null } sPRestoreInformation && sPRestoreInformation.ParentRestoreInformation.Self != null)
			{
				sPRestoreInformation.ParentRestoreInformation.Self.Rename(paramName, inputValue);
			}
		}
		return result;
	}

	public bool Rename(string newServer, string newLocation, string newName)
	{
		bool result = false;
		if (Information != null && !Information.IsBackup)
		{
			if (Information is SPRestoreInformation { ParentRestoreInformation: not null } sPRestoreInformation && sPRestoreInformation.ParentRestoreInformation.Self != null)
			{
				sPRestoreInformation.ParentRestoreInformation.Self.Rename(newServer, newLocation, newName);
			}
			if (string.IsNullOrEmpty(newServer))
			{
				newServer = Information.GetParameter("SPServer");
			}
			if (string.IsNullOrEmpty(newLocation))
			{
				newLocation = Information.GetParameter("SPLocation");
			}
			if (string.IsNullOrEmpty(newName))
			{
				newName = Information.GetParameter("SPName");
			}
			Information.IsReadOnly = false;
			Information.SetInputValue("SPServer", newServer);
			Information.SetInputValue("SPLocation", newLocation);
			Information.SetInputValue("SPName", newName);
			Information.IsReadOnly = true;
			result = true;
		}
		return result;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		SPBackupRestoreObject sPBackupRestoreObject = this;
		do
		{
			IBackupRestore iBackupRestore = sPBackupRestoreObject.IBackupRestore;
			if (iBackupRestore != null)
			{
				stringBuilder.Insert(0, sPBackupRestoreObject.Name);
				if (!sPBackupRestoreObject.IsRoot)
				{
					stringBuilder.Insert(0, SPBackupRestore.TreeSeparator);
				}
			}
			sPBackupRestoreObject = sPBackupRestoreObject.Parent;
		}
		while (sPBackupRestoreObject != null);
		return stringBuilder.ToString();
	}

	public SPBackupRestoreObject FindObject(Guid id)
	{
		SPBackupRestoreObject sPBackupRestoreObject = Parent;
		if (sPBackupRestoreObject == null || sPBackupRestoreObject.m_IBackupRestore == null)
		{
			sPBackupRestoreObject = this;
		}
		return FindObject(sPBackupRestoreObject, id);
	}

	public void Reparent(SPBackupRestoreObject newParent)
	{
		if (newParent == null)
		{
			throw new ArgumentNullException("newParent");
		}
		if (IsRoot)
		{
			return;
		}
		for (int i = 0; i < Parent.Children.Count; i++)
		{
			if (Parent.Children[i].Id == Id)
			{
				Parent.Children.Remove(i);
				break;
			}
		}
		m_Parent = newParent;
		if (newParent != null && newParent.Children != null)
		{
			newParent.Children.Add(this);
		}
	}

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
		foreach (SPBackupRestoreObject child in node.Children)
		{
			SPBackupRestoreObject sPBackupRestoreObject = FindObject(child, id);
			if (sPBackupRestoreObject != null)
			{
				return sPBackupRestoreObject;
			}
		}
		return null;
	}

	internal void GetXml(XmlTextWriter writer, bool forDisk)
	{
		if (IBackupRestore == null)
		{
			return;
		}
		writer.WriteStartElement("SPBackupObject");
		writer.WriteAttributeString("Name", Name);
		if (IBackupRestore != null)
		{
			writer.WriteStartElement("SPBackupRestoreClass");
			writer.WriteString(IBackupRestore.GetType().AssemblyQualifiedName);
			writer.WriteEndElement();
			writer.WriteStartElement("SPBackupSelectable");
			writer.WriteString(IBackupRestore.CanSelectForBackup.ToString());
			writer.WriteEndElement();
			writer.WriteStartElement("SPRestoreSelectable");
			writer.WriteString(IBackupRestore.CanSelectForRestore.ToString());
			writer.WriteEndElement();
		}
		writer.WriteStartElement("SPName");
		writer.WriteString(IBackupRestore.Name);
		writer.WriteEndElement();
		writer.WriteStartElement("SPId");
		writer.WriteString(Id.ToString());
		writer.WriteEndElement();
		writer.WriteStartElement("SPCanBackup");
		writer.WriteString(CanBackup.ToString());
		writer.WriteEndElement();
		writer.WriteStartElement("SPCanRestore");
		writer.WriteString(CanRestore.ToString());
		writer.WriteEndElement();
		if (Information != null)
		{
			writer.WriteStartElement("SPCurrentProgress");
			writer.WriteString(Information.CurrentProgress.ToString(CultureInfo.InvariantCulture));
			writer.WriteEndElement();
			writer.WriteStartElement("SPLastUpdate");
			writer.WriteString(Information.LastUpdate.ToString(CultureInfo.InvariantCulture));
			writer.WriteEndElement();
			writer.WriteStartElement("SPCurrentPhase");
			writer.WriteString(CurrentPhase.ToString());
			writer.WriteEndElement();
			if (forDisk)
			{
				writer.WriteStartElement("SPParameters");
				if (Information.Parameters != null)
				{
					foreach (SPBackupRestoreParameter parameter in Information.Parameters)
					{
						parameter.Serialize(writer);
					}
				}
				writer.WriteEndElement();
			}
		}
		if (Information.IsFailure)
		{
			writer.WriteStartElement("SPFailure");
			writer.WriteCData(Information.FailureMessage);
			writer.WriteEndElement();
		}
		writer.WriteEndElement();
	}

	internal static SPBackupRestoreObject ReadXml(XmlTextReader reader, SPBackupRestore spbr)
	{
		string text = null;
		string text2 = null;
		bool canRestore = false;
		bool canBackup = false;
		bool canSelectForRestore = false;
		bool canSelectForBackup = false;
		Guid id = Guid.Empty;
		string name = string.Empty;
		bool flag = !spbr.Settings.IsBackup && spbr.Settings is SPRestoreSettings && ((SPRestoreSettings)spbr.Settings).RestoreEntireFarm;
		SPBackupRestoreInformation sPBackupRestoreInformation = ((!spbr.IsBackup) ? ((SPBackupRestoreInformation)new SPRestoreInformation(spbr, null)) : ((SPBackupRestoreInformation)new SPBackupInformation(spbr, null)));
		while (reader.Read())
		{
			if (reader.IsStartElement("SPBackupRestoreClass"))
			{
				text = reader.ReadString();
			}
			else if (reader.IsStartElement("SPName"))
			{
				name = reader.ReadString();
			}
			else if (reader.IsStartElement("SPId"))
			{
				id = new Guid(reader.ReadString());
			}
			else if (reader.IsStartElement("SPCanBackup"))
			{
				canBackup = bool.Parse(reader.ReadString());
			}
			else if (reader.IsStartElement("SPCanRestore"))
			{
				canRestore = bool.Parse(reader.ReadString());
			}
			else if (reader.IsStartElement("SPBackupSelectable"))
			{
				canSelectForBackup = bool.Parse(reader.ReadString());
			}
			else if (reader.IsStartElement("SPRestoreSelectable"))
			{
				canSelectForRestore = bool.Parse(reader.ReadString());
			}
			else if (reader.IsStartElement("SPParameter"))
			{
				SPBackupRestoreParameter sPBackupRestoreParameter = SPBackupRestoreParameter.DeSerialize(reader);
				sPBackupRestoreInformation.IsReadOnly = false;
				sPBackupRestoreInformation.SetParameter(sPBackupRestoreParameter.Key, sPBackupRestoreParameter);
				sPBackupRestoreInformation.IsReadOnly = true;
				if (sPBackupRestoreParameter.Key.Equals("Id") && id.Equals(Guid.Empty))
				{
					id = new Guid(sPBackupRestoreParameter.Value);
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
		IBackupRestore backupRestore = null;
		object obj = ((flag || !typeof(SPFarm).AssemblyQualifiedName.Equals(text)) ? CreateClass(text, name, spbr) : SPFarm.Local);
		backupRestore = (IBackupRestore)obj;
		SPFarm sPFarm = backupRestore as SPFarm;
		if (sPFarm == null)
		{
			backupRestore.Id = id;
			backupRestore.Name = name;
		}
		if (flag && sPFarm != null)
		{
			backupRestore.Id = SPFarm.Local.Id;
		}
		if (!flag)
		{
			SPPersistedObject sPPersistedObject = backupRestore as SPPersistedObject;
			if (sPPersistedObject != null)
			{
				sPPersistedObject.PersistedStoreProvider = SPConfigurationDatabase.Local;
			}
		}
		if (backupRestore is IUpgradable upgradable)
		{
			upgradable.NeedsUpgrade = true;
		}
		SPBackupRestoreObject sPBackupRestoreObject = (sPBackupRestoreInformation.Self = new SPBackupRestoreObject(backupRestore, sPBackupRestoreInformation));
		if (spbr.IsBackup)
		{
			sPBackupRestoreInformation.FailureMessage = text2;
		}
		else if (!string.IsNullOrEmpty(text2))
		{
			sPBackupRestoreInformation.FailureMessage = SPResource.GetString("BackupFailedNoRestore");
		}
		if (backupRestore is GenericBackupRestore genericBackupRestore)
		{
			genericBackupRestore.RegisterErrorMessage(sPBackupRestoreInformation);
			canRestore = false;
			canBackup = false;
		}
		if (!flag && backupRestore is SPConfigurationDatabase)
		{
			canRestore = false;
		}
		sPBackupRestoreObject.m_CanBackup = canBackup;
		sPBackupRestoreObject.m_CanRestore = canRestore;
		if (backupRestore != null)
		{
			backupRestore.CanSelectForBackup = canSelectForBackup;
			backupRestore.CanSelectForRestore = canSelectForRestore;
			if (!spbr.IsBackup && spbr.RestoreMethod == SPRestoreMethodType.New && backupRestore.CanRenameOnRestore)
			{
				sPBackupRestoreObject.SetMustRename(mustRename: true);
			}
		}
		return sPBackupRestoreObject;
	}

	private static object CreateClass(string className, string name, SPBackupRestore spbr)
	{
		Type type = null;
		try
		{
			type = Type.GetType(className);
		}
		catch (FileLoadException)
		{
			return new GenericBackupRestore(SPResource.GetString("CannotLoadClass", className));
		}
		if (type == null)
		{
			return new GenericBackupRestore(SPResource.GetString("CannotLoadClass", className));
		}
		ConstructorInfo constructor = type.GetConstructor(Type.EmptyTypes);
		if (constructor == null)
		{
			return new GenericBackupRestore(SPResource.GetString("DefaultConstructorRequired", type.ToString()));
		}
		object obj = null;
		try
		{
			obj = constructor.Invoke(Type.EmptyTypes);
		}
		catch (MethodAccessException ex2)
		{
			HandleException(ex2, name, spbr);
			return new GenericBackupRestore(ex2.Message);
		}
		catch (TargetInvocationException ex3)
		{
			HandleException(ex3, name, spbr);
			return new GenericBackupRestore(ex3.Message);
		}
		catch (TargetParameterCountException e)
		{
			HandleException(e, name, spbr);
			return new GenericBackupRestore(SPResource.GetString("DefaultConstructorRequired", className));
		}
		if (obj == null)
		{
			return new GenericBackupRestore("Could not invoke class " + className);
		}
		return obj;
	}

	private static void HandleException(Exception e, string name, SPBackupRestore spbr)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(SPResource.GetString("CurrentObjectBackupRestore", name));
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
}
