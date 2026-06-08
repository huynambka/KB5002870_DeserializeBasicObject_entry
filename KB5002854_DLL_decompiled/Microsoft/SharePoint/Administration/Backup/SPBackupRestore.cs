using System;
using System.Collections;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Web;
using System.Xml;
using Microsoft.SharePoint.Deployment;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.Backup;

internal abstract class SPBackupRestore
{
	private static readonly char[] TREE_SEPARATOR;

	private SPBackupRestoreObject m_BackupRoot;

	private IDictionary m_BackupList;

	private DateTime m_StartTime = DateTime.MinValue;

	private DateTime m_FinishTime = DateTime.MinValue;

	private Guid m_Id;

	private Guid m_ParentId;

	private SPBackupRestoreObject m_TopComponent;

	private string m_ParentTopComponent;

	private string m_CurrentItem;

	private string m_Name;

	private SPFileNameGenerator m_FileGenerator;

	private string m_FailureMessage;

	private SPBackupDevice m_BackupDevice;

	private SPBackupRestoreSettings m_Settings;

	private string m_RequestedBy;

	private DeploymentLogger m_Logger;

	private SPBackupRestoreHistory m_History;

	private bool m_UsingNetworkServices;

	internal static char TreeSeparator => TREE_SEPARATOR[0];

	internal abstract SPBackupRestorePhaseType CurrentProcess { get; }

	internal abstract int NumberOfItemsCompleted { get; }

	internal string CurrentItem
	{
		get
		{
			return m_CurrentItem;
		}
		set
		{
			m_CurrentItem = value;
		}
	}

	internal virtual int TotalBackupRestoreItems
	{
		get
		{
			int result = 0;
			if (BackupList != null)
			{
				result = BackupList.Count;
			}
			return result;
		}
	}

	internal string RequestedBy
	{
		get
		{
			return m_RequestedBy;
		}
		set
		{
			if (!string.IsNullOrEmpty(value))
			{
				m_RequestedBy = value;
			}
		}
	}

	internal SPFileNameGenerator FileGenerator => m_FileGenerator;

	internal Guid Id => m_Id;

	internal DateTime StartTime => m_StartTime;

	internal string Name => m_Name;

	internal SPBackupRestoreObject TopComponentObject
	{
		get
		{
			if (m_TopComponent == null)
			{
				SetTopComponent(BackupRoot);
			}
			return m_TopComponent;
		}
		set
		{
			SetTopComponent(value);
		}
	}

	internal string TopComponent => TopComponentObject.ToString();

	internal string ParentTopComponent => m_ParentTopComponent;

	internal Guid TopComponentId => TopComponentObject.Id;

	internal DateTime FinishTime => m_FinishTime;

	internal bool IsFailure
	{
		get
		{
			bool result = false;
			if (!string.IsNullOrEmpty(m_FailureMessage))
			{
				result = true;
			}
			return result;
		}
	}

	internal bool UsingNetworkServices
	{
		get
		{
			return m_UsingNetworkServices;
		}
		set
		{
			m_UsingNetworkServices = value;
		}
	}

	internal string FailureMessage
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

	internal bool IsBackup => m_Settings.IsBackup;

	internal bool ConfigurationOnly => m_Settings.ConfigurationOnly;

	internal int UpdateProgress => m_Settings.UpdateProgress;

	internal uint WarningCount
	{
		get
		{
			if (m_Logger == null)
			{
				return 0u;
			}
			return m_Logger.Statistics.Warnings;
		}
	}

	internal uint ErrorCount
	{
		get
		{
			if (m_Logger == null)
			{
				return 0u;
			}
			return m_Logger.Statistics.Errors;
		}
	}

	internal SPBackupDevice BackupDevice => m_BackupDevice;

	internal bool HasParent => !m_ParentId.Equals(Guid.Empty);

	internal Guid ParentId => m_ParentId;

	internal SPBackupMethodType BackupMethod => m_Settings.BackupMethod;

	internal SPRestoreMethodType RestoreMethod
	{
		get
		{
			if (!(Settings is SPRestoreSettings sPRestoreSettings))
			{
				return SPRestoreMethodType.None;
			}
			return sPRestoreSettings.RestoreMethod;
		}
	}

	internal SPBackupRestoreSettings Settings => m_Settings;

	internal SPBackupRestoreObject BackupRoot => m_BackupRoot;

	internal IDictionary BackupList => m_BackupList;

	protected IEnumerator BackupListEnumerator => m_BackupList.GetEnumerator();

	static SPBackupRestore()
	{
		char c = Path.DirectorySeparatorChar;
		if (c == '/')
		{
			c = Path.AltDirectorySeparatorChar;
			if (c == '/')
			{
				c = '\\';
			}
		}
		TREE_SEPARATOR = new char[1] { c };
	}

	internal SPBackupRestore(SPBackupRestoreSettings settings, SPBackupRestoreHistory history)
	{
		m_ParentTopComponent = string.Empty;
		m_Id = Guid.NewGuid();
		m_ParentId = Guid.Empty;
		m_Settings = settings;
		m_FileGenerator = new SPFileNameGenerator();
		m_History = history;
		m_RequestedBy = GetRequestedBy();
	}

	internal abstract bool Run(SPBackupRestoreObject backupItem);

	internal abstract bool Abort();

	internal void SetParentId(Guid id)
	{
		m_ParentId = id;
	}

	internal void SetTopComponent(SPBackupRestoreObject node)
	{
		if (node == null)
		{
			node = BackupRoot;
		}
		SetBackupInformation(node);
		m_TopComponent = node;
	}

	internal void SetParentTopComponent(string component)
	{
		m_ParentTopComponent = component;
	}

	internal void SetOnlyItem(SPBackupRestoreObject item)
	{
		SetTopComponent(item);
		Guid id = item.Id;
		SetOnlyItem(BackupRoot, id, isParent: false);
		if (item == null || item.Id.Equals(BackupRoot.Id))
		{
			ConvertBackupTreeToBackupList();
			return;
		}
		if (m_BackupList == null)
		{
			m_BackupList = new ListDictionary();
		}
		else
		{
			m_BackupList.Clear();
		}
		ConvertTreeToList(item);
	}

	internal void CreateTree(IBackupRestore root)
	{
		SPBackupRestoreObject sPBackupRestoreObject = new SPBackupRestoreObject(null);
		SetBackupInformation(sPBackupRestoreObject);
		root.AddBackupObjects(sPBackupRestoreObject);
		m_BackupRoot = sPBackupRestoreObject.FirstChild;
		m_BackupRoot.SetNullParent();
	}

	internal void SetBackupDevice(SPBackupDevice device)
	{
		m_BackupDevice = device;
		m_Logger = new DeploymentLogger(isMigration: false);
		string path = string.Empty;
		if (m_BackupDevice != null)
		{
			path = device.Location;
			m_Logger.WriteToDisk = true;
		}
		else
		{
			m_Logger.WriteToDisk = false;
		}
		path = ((!IsBackup) ? Path.Combine(path, "sprestore.log") : Path.Combine(path, "spbackup.log"));
		m_Logger.LogFullPathAndFileName = path;
		m_Logger.WriteToConsole = Settings.IsVerbose;
		Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("UsingDirectory", BackupDevice.Location));
	}

	internal void HandleFailureMessage(SPBackupRestoreObject node, Exception exception, string functionName)
	{
		FailureMessage = SPResource.GetString("OnEventNodeFailed", functionName, node.DisplayName);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(FailureMessage);
		if (node.Information.IsFailure)
		{
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("\t");
			stringBuilder.Append(node.Information.FailureMessage);
		}
		if (exception != null)
		{
			while (exception.InnerException != null && exception is TargetInvocationException)
			{
				exception = exception.InnerException;
			}
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("\t");
			stringBuilder.Append(exception.GetType().Name);
			stringBuilder.Append(": ");
			stringBuilder.Append(exception.Message);
		}
		string text = stringBuilder.ToString();
		if (!node.Information.IsFailure)
		{
			node.Information.FailureMessage = text;
		}
		Log(SPBackupRestoreLogSeverity.Error, text);
		if (exception != null)
		{
			Log(DeploymentLogSeverity.Debug, exception.StackTrace);
		}
	}

	internal void Log(SPBackupRestoreLogSeverity severity, string message)
	{
		Log((DeploymentLogSeverity)severity, message);
	}

	internal void Log(Exception e)
	{
		Log(SPBackupRestoreLogSeverity.Error, e.Message);
		Log(DeploymentLogSeverity.Debug, e.StackTrace);
	}

	[MethodImpl(MethodImplOptions.Synchronized)]
	internal void Log(DeploymentLogSeverity severity, string message)
	{
		if (m_Logger == null)
		{
			return;
		}
		try
		{
			using (SecurityContext.RevertToSelf())
			{
				m_Logger.Log(severity, message);
			}
		}
		catch
		{
			throw;
		}
	}

	internal SPBackupRestoreObjectCollection FindItems(string item)
	{
		SPBackupRestoreObjectCollection sPBackupRestoreObjectCollection = new SPBackupRestoreObjectCollection();
		if (string.IsNullOrEmpty(item) || m_BackupRoot.Name.Equals(item))
		{
			sPBackupRestoreObjectCollection.Add(m_BackupRoot);
		}
		else
		{
			Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("SearchingForItem", item));
			SPBackupRestoreObject sPBackupRestoreObject = null;
			if (item.IndexOf(TREE_SEPARATOR[0]) >= 0)
			{
				sPBackupRestoreObject = FindItem(item);
			}
			else
			{
				FindItems(BackupRoot, item, sPBackupRestoreObjectCollection);
			}
			if (sPBackupRestoreObject != null)
			{
				sPBackupRestoreObjectCollection.Add(sPBackupRestoreObject);
			}
			Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("FoundNumberOfItems", sPBackupRestoreObjectCollection.Count));
		}
		return sPBackupRestoreObjectCollection;
	}

	internal void ConvertBackupTreeToBackupList()
	{
		if (m_BackupList == null)
		{
			m_BackupList = new ListDictionary();
		}
		else
		{
			m_BackupList.Clear();
		}
		ConvertTreeToList(BackupRoot);
	}

	internal StringBuilder FormatTree(IBackupRestoreTreeFormatter format)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(format.PreChildren(m_BackupRoot, 0));
		DisplayTree(stringBuilder, format, m_BackupRoot, 1);
		stringBuilder.Append(format.PostChildren(m_BackupRoot, 0));
		return stringBuilder;
	}

	protected bool ResetWarningErrorCount(IDictionary restoreList)
	{
		if ((WarningCount != 0 || ErrorCount != 0) && m_TopComponent != null && !m_TopComponent.IsRoot)
		{
			IDictionaryEnumerator enumerator = BackupList.GetEnumerator();
			while (enumerator.MoveNext())
			{
				SPBackupRestoreObject sPBackupRestoreObject = (SPBackupRestoreObject)enumerator.Value;
				if (sPBackupRestoreObject.Information != null && sPBackupRestoreObject.Information.IsFailure)
				{
					return false;
				}
			}
			if (restoreList != null)
			{
				enumerator = BackupList.GetEnumerator();
				while (enumerator.MoveNext())
				{
					SPBackupRestoreObject sPBackupRestoreObject2 = (SPBackupRestoreObject)enumerator.Value;
					if (sPBackupRestoreObject2.Information != null && sPBackupRestoreObject2.Information.IsFailure)
					{
						return false;
					}
				}
			}
			m_Logger.Statistics.Reset();
			return true;
		}
		return true;
	}

	protected void Start()
	{
		StartSqmData();
		int num = 0;
		while (SPFarm.Local == null && num <= 3)
		{
			num++;
			Log(SPBackupRestoreLogSeverity.Warning, SPResource.GetString("WaitingForSPFarm", num, 3, num * 1000));
			Thread.Sleep(num * 1000);
		}
		if (SPFarm.Local == null)
		{
			Log(SPBackupRestoreLogSeverity.Error, SPResource.GetString("FailedToReferenceSPFarm"));
			return;
		}
		SPBackupRestoreConfigurationSettings sPBackupRestoreConfigurationSettings = SPBackupRestoreConfigurationSettings.CreateSettings(SPFarm.Local);
		if (!sPBackupRestoreConfigurationSettings.IsCurrentlyRunning)
		{
			try
			{
				sPBackupRestoreConfigurationSettings.IsCurrentlyRunning = true;
				sPBackupRestoreConfigurationSettings.Update();
			}
			catch
			{
			}
		}
		m_StartTime = DateTime.UtcNow;
		if (m_History != null)
		{
			SPBackupRestoreHistoryObject historyObject = new SPBackupRestoreHistoryObject(this);
			m_History.Insert(historyObject);
		}
		Log(SPBackupRestoreLogSeverity.Important, SPResource.GetString("StartingImportExport", IsBackup ? SPResource.GetString("Backup") : SPResource.GetString("Restore")));
		Log(SPBackupRestoreLogSeverity.None, SPResource.GetString("StartTime", DateTime.Now));
		Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("RequestedBy", m_RequestedBy));
		Settings.LogSettings(this);
	}

	protected void Stop()
	{
		m_CurrentItem = null;
		m_FinishTime = DateTime.UtcNow;
		if (m_History != null)
		{
			bool flag = false;
			for (int i = 0; i < m_History.History.Count; i++)
			{
				SPBackupRestoreHistoryObject sPBackupRestoreHistoryObject = m_History.History[i];
				Guid guid = Guid.Empty;
				if (this is SPRestore sPRestore)
				{
					guid = sPRestore.RestoreId;
				}
				if (sPBackupRestoreHistoryObject.SelfId == Id && sPBackupRestoreHistoryObject.RestoreId == guid)
				{
					sPBackupRestoreHistoryObject.Update(this);
					m_History.MakeDirty();
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				SPBackupRestoreHistoryObject historyObject = new SPBackupRestoreHistoryObject(this);
				m_History.Insert(historyObject);
			}
		}
		Log(SPBackupRestoreLogSeverity.None, SPResource.GetString("FinishTime", DateTime.Now));
		if (WarningCount != 0 && ErrorCount != 0)
		{
			Log(SPBackupRestoreLogSeverity.Important, SPResource.GetString("BackupRestorePhaseDoneWithErrorsAndWarnings"));
		}
		else if (WarningCount != 0)
		{
			Log(SPBackupRestoreLogSeverity.Important, SPResource.GetString("BackupRestorePhaseDoneWithWarnings"));
		}
		else if (ErrorCount != 0)
		{
			Log(SPBackupRestoreLogSeverity.Important, SPResource.GetString("BackupRestorePhaseDoneWithErrors"));
		}
		else
		{
			Log(SPBackupRestoreLogSeverity.Important, SPResource.GetString("BackupRestorePhaseDone"));
		}
		try
		{
			SPBackupRestoreConfigurationSettings sPBackupRestoreConfigurationSettings = SPBackupRestoreConfigurationSettings.CreateSettings(SPFarm.Local);
			sPBackupRestoreConfigurationSettings.IsCurrentlyRunning = false;
			sPBackupRestoreConfigurationSettings.Update();
		}
		catch
		{
		}
	}

	protected void LogWarningErrorCount()
	{
		Log(SPBackupRestoreLogSeverity.None, SPResource.GetString("BackupRestoreWarningCount", WarningCount));
		Log(SPBackupRestoreLogSeverity.None, SPResource.GetString("BackupRestoreErrorCount", ErrorCount));
	}

	[MethodImpl(MethodImplOptions.Synchronized)]
	internal bool GenerateXml(bool forDisk)
	{
		bool result = true;
		XmlTextWriter xmlTextWriter = null;
		FileInfo fileInfo = null;
		StreamWriter streamWriter = null;
		StringWriter stringWriter = null;
		try
		{
			using (SecurityContext.RevertToSelf())
			{
				try
				{
					if (forDisk)
					{
						string location = BackupDevice.Location;
						fileInfo = new FileInfo(Path.Combine(location, IsBackup ? "spbackup.xml" : "sprestore.xml"));
						if (fileInfo.Exists)
						{
							Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("DeletingReplacingFile", fileInfo.ToString()));
							fileInfo.Delete();
						}
						streamWriter = new StreamWriter(fileInfo.Create());
						xmlTextWriter = new XmlTextWriter(streamWriter);
						xmlTextWriter.Formatting = Formatting.Indented;
						xmlTextWriter.Indentation = 4;
					}
					else
					{
						stringWriter = new StringWriter(CultureInfo.InvariantCulture);
						xmlTextWriter = new XmlTextWriter(stringWriter);
						xmlTextWriter.Formatting = Formatting.None;
					}
					xmlTextWriter.WriteStartDocument();
					xmlTextWriter.WriteStartElement("SPBackup");
					SaveGlobalXml(xmlTextWriter);
					SaveXml(m_BackupRoot, xmlTextWriter, forDisk);
					xmlTextWriter.WriteEndElement();
					xmlTextWriter.WriteEndDocument();
					if (!forDisk)
					{
						SPBackupRestoreConfigurationSettings sPBackupRestoreConfigurationSettings = SPBackupRestoreConfigurationSettings.CreateSettings(SPFarm.Local);
						sPBackupRestoreConfigurationSettings.CurrentBackupXml = stringWriter.ToString();
						try
						{
							sPBackupRestoreConfigurationSettings.Update();
						}
						catch
						{
						}
					}
				}
				catch (Exception ex)
				{
					string message = SPResource.GetString("BackupRestoreWritingXmlFailed") + "\n\t" + ex.Message;
					Log(SPBackupRestoreLogSeverity.Error, message);
					Log(DeploymentLogSeverity.Debug, ex.StackTrace);
					result = false;
				}
				finally
				{
					if (xmlTextWriter != null)
					{
						xmlTextWriter.Flush();
						xmlTextWriter.Close();
					}
					streamWriter?.Close();
					stringWriter?.Close();
				}
			}
		}
		catch
		{
			throw;
		}
		return result;
	}

	protected void LoadXml()
	{
		XmlTextReader xmlTextReader = null;
		StreamReader streamReader = null;
		try
		{
			using (SecurityContext.RevertToSelf())
			{
				try
				{
					string location = BackupDevice.Location;
					FileInfo fileInfo = new FileInfo(location + "spbackup.xml");
					if (!fileInfo.Exists)
					{
						throw new FileNotFoundException(fileInfo.ToString());
					}
					using FileStream stream = fileInfo.OpenRead();
					streamReader = new StreamReader(stream);
					xmlTextReader = new XmlTextReader(streamReader);
					xmlTextReader.Read();
					RetrieveGlobalXml(xmlTextReader);
					RetrieveXml(xmlTextReader);
				}
				catch (Exception ex)
				{
					Log(SPBackupRestoreLogSeverity.Error, ex.Message);
					Log(DeploymentLogSeverity.Debug, ex.StackTrace);
					throw;
				}
				finally
				{
					xmlTextReader?.Close();
					streamReader?.Close();
				}
			}
		}
		catch
		{
			throw;
		}
	}

	protected SPBackupRestoreObject FindTopComponent(string component)
	{
		SPBackupRestoreObject result = null;
		SPBackupRestoreObjectCollection sPBackupRestoreObjectCollection = FindItems(component);
		if (sPBackupRestoreObjectCollection.Count != 0)
		{
			if (sPBackupRestoreObjectCollection.Count == 1)
			{
				result = sPBackupRestoreObjectCollection[0];
			}
			else
			{
				for (int i = 0; i < sPBackupRestoreObjectCollection.Count; i++)
				{
					if (component.Equals(sPBackupRestoreObjectCollection[i].ToString()))
					{
						result = sPBackupRestoreObjectCollection[i];
						break;
					}
				}
			}
		}
		return result;
	}

	private void StartSqmData()
	{
		StringBuilder stringBuilder = new StringBuilder("DATAID_");
		if (Settings.IsBackup)
		{
			stringBuilder.Append("BACKUP");
		}
		else
		{
			stringBuilder.Append("RESTORE");
		}
		if (TopComponentObject.IBackupRestore is SPFarm)
		{
			stringBuilder.Append("FARM");
		}
		else if (TopComponentObject.IBackupRestore is SPWebApplication)
		{
			stringBuilder.Append("VSERVER");
		}
		else if (TopComponentObject.IBackupRestore is SPDatabase)
		{
			stringBuilder.Append("DB");
		}
		else
		{
			stringBuilder.Append("OTHER");
		}
		if (Settings.BackupMethod == SPBackupMethodType.Differential)
		{
			stringBuilder.Append("DIFF");
		}
		else
		{
			stringBuilder.Append("FULL");
		}
		SQMDP dpID = (SQMDP)Enum.Parse(typeof(SQMDP), stringBuilder.ToString());
		SQM.DpIncrementOne(dpID);
	}

	internal static string GetRequestedBy()
	{
		if (HttpContext.Current != null && HttpContext.Current.User != null && HttpContext.Current.User.Identity != null)
		{
			return HttpContext.Current.User.Identity.Name;
		}
		return Environment.UserDomainName + "\\" + Environment.UserName;
	}

	private void FindItems(SPBackupRestoreObject currentNode, string item, SPBackupRestoreObjectCollection list)
	{
		if (string.IsNullOrEmpty(item))
		{
			list.Add(m_BackupRoot);
		}
		else
		{
			if (currentNode == null)
			{
				return;
			}
			SetBackupInformation(currentNode);
			string name = currentNode.Name;
			if (CanSelect(currentNode) && !string.IsNullOrEmpty(name))
			{
				CultureInfo serverCulture = SPGlobal.ServerCulture;
				if (string.Compare(item, name, ignoreCase: true, serverCulture) == 0 || name.ToLower(serverCulture).IndexOf(item.ToLower(serverCulture)) >= 0)
				{
					list.Add(currentNode);
				}
				SPBackupRestoreObjectCollection children = currentNode.Children;
				for (int i = 0; i < children.Count; i++)
				{
					FindItems(children[i], item, list);
				}
			}
		}
	}

	private SPBackupRestoreObject FindItem(string item)
	{
		if (string.IsNullOrEmpty(item))
		{
			return m_BackupRoot;
		}
		item = item.TrimEnd(TREE_SEPARATOR);
		string[] array = item.Split(TREE_SEPARATOR);
		SPBackupRestoreObject result = null;
		SPBackupRestoreObject sPBackupRestoreObject = m_BackupRoot;
		bool flag = true;
		SetBackupInformation(sPBackupRestoreObject);
		if (array.Length >= 1)
		{
			string name = sPBackupRestoreObject.Name;
			flag = string.Compare(array[0], name, ignoreCase: true, SPGlobal.ServerCulture) == 0;
		}
		for (int i = 1; i < array.Length; i++)
		{
			if (!flag)
			{
				break;
			}
			flag = false;
			SPBackupRestoreObjectCollection children = sPBackupRestoreObject.Children;
			for (int j = 0; j < children.Count; j++)
			{
				SPBackupRestoreObject sPBackupRestoreObject2 = children[j];
				SetBackupInformation(sPBackupRestoreObject2);
				string name2 = sPBackupRestoreObject2.Name;
				if (string.Compare(array[i], name2, ignoreCase: true, SPGlobal.ServerCulture) == 0)
				{
					flag = true;
					sPBackupRestoreObject = sPBackupRestoreObject2;
					break;
				}
			}
		}
		if (flag && CanSelect(sPBackupRestoreObject))
		{
			result = sPBackupRestoreObject;
		}
		return result;
	}

	private void SetOnlyItem(SPBackupRestoreObject node, Guid findId, bool isParent)
	{
		if (node == null)
		{
			return;
		}
		SetBackupInformation(node);
		if (!isParent)
		{
			Guid id = node.Id;
			if (findId.Equals(id))
			{
				isParent = true;
			}
		}
		if (isParent)
		{
			if (IsBackup)
			{
				node.CanBackup = true;
			}
			else if (!IsBackup && node.CanBackup && Settings is SPRestoreSettings && !((SPRestoreSettings)Settings).RestoreConfigurationDatabaseOnly)
			{
				node.CanRestore = true;
			}
		}
		else
		{
			node.CanBackup = false;
			node.CanRestore = false;
		}
		SPBackupRestoreObjectCollection children = node.Children;
		if (children != null && children.Count > 0)
		{
			for (int i = 0; i < children.Count; i++)
			{
				SetOnlyItem(children[i], findId, isParent);
			}
		}
	}

	private void ConvertTreeToList(SPBackupRestoreObject node)
	{
		if (node == null)
		{
			return;
		}
		IBackupRestore iBackupRestore = node.IBackupRestore;
		string name = node.Name;
		string text;
		bool flag;
		if (IsBackup)
		{
			text = SPResource.GetString("Backup");
			flag = node.CanBackup;
		}
		else
		{
			text = SPResource.GetString("Restore");
			flag = node.CanRestore;
		}
		SetBackupInformation(node);
		if (!flag)
		{
			if (!IsBackup && node.Information != null && node.Information.IsFailure)
			{
				string message = ((!(node.IBackupRestore is GenericBackupRestore genericBackupRestore)) ? SPResource.GetString("CannotRestoreItem", name) : SPResource.GetString("CannotRestoreLoadFailure", name, genericBackupRestore.ErrorMessage));
				Log(SPBackupRestoreLogSeverity.Warning, message);
			}
		}
		else if (iBackupRestore.Id.Equals(Guid.Empty))
		{
			node.CanBackup = false;
			node.CanRestore = false;
			string text2 = SPResource.GetString("EmptyGuid", text, name);
			node.Information.IsReadOnly = false;
			node.Information.SetParameter(SPLogSeverity.Warning.ToString(), text2);
			node.Information.IsReadOnly = true;
			Log(SPBackupRestoreLogSeverity.Warning, text2);
		}
		else if (m_BackupList.Contains(iBackupRestore.Id))
		{
			node.CanBackup = false;
			node.CanRestore = false;
			string text3 = SPResource.GetString("DuplicateGuid", text, name);
			node.Information.IsReadOnly = false;
			node.Information.SetParameter(SPLogSeverity.Warning.ToString(), text3);
			node.Information.IsReadOnly = true;
			Log(SPBackupRestoreLogSeverity.Warning, text3);
		}
		else if (string.IsNullOrEmpty(name))
		{
			node.CanBackup = false;
			node.CanRestore = false;
			string text4 = SPResource.GetString("BackupRestoreNeedName");
			node.Information.IsReadOnly = false;
			node.Information.SetParameter(SPLogSeverity.Warning.ToString(), text4);
			node.Information.IsReadOnly = true;
			Log(SPBackupRestoreLogSeverity.Warning, text4);
		}
		else
		{
			if (Settings.ConfigurationOnly && !ImplementsIBackupRestoreConfiguration(node))
			{
				node.CanBackup = false;
				node.CanRestore = false;
				return;
			}
			Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("AddingToList", text, name));
			m_BackupList.Add(iBackupRestore.Id, node);
		}
		SPBackupRestoreObjectCollection sPBackupRestoreObjectCollection = new SPBackupRestoreObjectCollection();
		SPBackupRestoreObjectCollection children = node.Children;
		if (children == null || children.Count <= 0)
		{
			return;
		}
		for (int i = 0; i < children.Count; i++)
		{
			SPBackupRestoreObject sPBackupRestoreObject = children[i];
			if (Settings.ConfigurationOnly && !ImplementsIBackupRestoreConfiguration(sPBackupRestoreObject))
			{
				sPBackupRestoreObjectCollection.Add(sPBackupRestoreObject);
			}
			ConvertTreeToList(sPBackupRestoreObject);
		}
		for (int j = 0; j < sPBackupRestoreObjectCollection.Count; j++)
		{
			SPBackupRestoreObject sPBackupRestoreObject2 = sPBackupRestoreObjectCollection[j];
			sPBackupRestoreObject2.Parent.Children.Remove(node);
			sPBackupRestoreObject2.SetNullParent();
			node.Children.Remove(sPBackupRestoreObject2);
		}
	}

	private bool ImplementsIBackupRestoreConfiguration(SPBackupRestoreObject node)
	{
		if (node.IBackupRestore is IBackupRestoreConfiguration { CanBackupRestoreAsConfiguration: not false })
		{
			return true;
		}
		return false;
	}

	private void SaveGlobalXml(XmlTextWriter writer)
	{
		writer.WriteStartElement("SPGlobalInformation");
		writer.WriteStartElement("SPId");
		writer.WriteString(m_Id.ToString());
		writer.WriteEndElement();
		if (!string.IsNullOrEmpty(Name))
		{
			writer.WriteStartElement("SPName");
			writer.WriteString(Name);
			writer.WriteEndElement();
		}
		writer.WriteStartElement("SPRequestedBy");
		writer.WriteString(m_RequestedBy);
		writer.WriteEndElement();
		writer.WriteStartElement("SPCurrentPhase");
		writer.WriteString(CurrentProcess.ToString());
		writer.WriteEndElement();
		writer.WriteStartElement("SPNetworkServices");
		writer.WriteString(XmlConvert.ToString(UsingNetworkServices));
		writer.WriteEndElement();
		if (HasParent && BackupMethod != SPBackupMethodType.Full)
		{
			writer.WriteStartElement("SPParentID");
			writer.WriteString(m_ParentId.ToString());
			writer.WriteEndElement();
		}
		writer.WriteStartElement("SPBackupMethod");
		writer.WriteString(BackupMethod.ToString());
		writer.WriteEndElement();
		if (BackupDevice is SPBackupDirectoryDevice sPBackupDirectoryDevice)
		{
			writer.WriteStartElement("SPDirectoryNumber");
			writer.WriteString(sPBackupDirectoryDevice.CurrentDirectoryNumber.ToString(CultureInfo.InvariantCulture));
			writer.WriteEndElement();
			writer.WriteStartElement("SPDirectoryName");
			writer.WriteString(sPBackupDirectoryDevice.CurrentDirectoryName);
			writer.WriteEndElement();
		}
		writer.WriteStartElement("SPTopComponent");
		writer.WriteString(TopComponent);
		writer.WriteEndElement();
		writer.WriteStartElement("SPTopComponentId");
		writer.WriteString(TopComponentId.ToString());
		writer.WriteEndElement();
		if (!string.IsNullOrEmpty(CurrentItem))
		{
			writer.WriteStartElement("SPCurrentItemName");
			writer.WriteString(CurrentItem);
			writer.WriteEndElement();
		}
		writer.WriteStartElement("SPCurrentItem");
		writer.WriteString(NumberOfItemsCompleted.ToString(CultureInfo.InvariantCulture));
		writer.WriteEndElement();
		writer.WriteStartElement("SPTotalItems");
		writer.WriteString(TotalBackupRestoreItems.ToString(CultureInfo.InvariantCulture));
		writer.WriteEndElement();
		writer.WriteStartElement("SPStartTime");
		writer.WriteString(m_StartTime.ToString(CultureInfo.InvariantCulture));
		writer.WriteEndElement();
		writer.WriteStartElement("SPFinishTime");
		writer.WriteString(m_FinishTime.ToString(CultureInfo.InvariantCulture));
		writer.WriteEndElement();
		writer.WriteStartElement("SPUpdateProgress");
		writer.WriteString(UpdateProgress.ToString(CultureInfo.InvariantCulture));
		writer.WriteEndElement();
		writer.WriteStartElement("SPConfigurationOnly");
		writer.WriteString(XmlConvert.ToString(Settings.ConfigurationOnly));
		writer.WriteEndElement();
		writer.WriteStartElement("SPBuildVersion");
		writer.WriteString(SPConfigurationDatabase.Local.BuildVersion.ToString());
		writer.WriteEndElement();
		if (Settings is SPBackupSettings { BackupThreads: >1 } sPBackupSettings)
		{
			writer.WriteStartElement("SPBackupThreads");
			writer.WriteString(sPBackupSettings.BackupThreads.ToString(CultureInfo.InvariantCulture));
			writer.WriteEndElement();
		}
		if (Settings is SPRestoreSettings { RestoreThreads: >1 } sPRestoreSettings)
		{
			writer.WriteStartElement("SPRestoreThreads");
			writer.WriteString(sPRestoreSettings.RestoreThreads.ToString(CultureInfo.InvariantCulture));
			writer.WriteEndElement();
		}
		writer.WriteStartElement("SPWarningCount");
		writer.WriteString(WarningCount.ToString(CultureInfo.InvariantCulture));
		writer.WriteEndElement();
		writer.WriteStartElement("SPErrorCount");
		writer.WriteString(ErrorCount.ToString(CultureInfo.InvariantCulture));
		writer.WriteEndElement();
		if (IsFailure)
		{
			writer.WriteStartElement("SPFailure");
			writer.WriteString(m_FailureMessage);
			writer.WriteEndElement();
		}
		writer.WriteEndElement();
	}

	private void SaveXml(SPBackupRestoreObject node, XmlTextWriter writer, bool forDisk)
	{
		if (node == null)
		{
			return;
		}
		writer.WriteStartElement("SPBackupNode");
		node.GetXml(writer, forDisk);
		SPBackupRestoreObjectCollection children = node.Children;
		if (children.Count > 0)
		{
			for (int i = 0; i < children.Count; i++)
			{
				SaveXml(children[i], writer, forDisk);
			}
		}
		writer.WriteEndElement();
	}

	private void RetrieveGlobalXml(XmlTextReader reader)
	{
		while (reader.Read())
		{
			if (reader.IsStartElement("SPName"))
			{
				m_Name = reader.ReadString();
				continue;
			}
			if (reader.Name.Equals("SPGlobalInformation") && reader.NodeType == XmlNodeType.EndElement)
			{
				break;
			}
			if (reader.IsStartElement("SPId"))
			{
				try
				{
					m_Id = new Guid(reader.ReadString());
				}
				catch (ArgumentNullException)
				{
					Log(SPBackupRestoreLogSeverity.Warning, SPResource.GetString("CouldNotConvertGuid"));
					m_Id = Guid.NewGuid();
				}
				catch (FormatException)
				{
					Log(SPBackupRestoreLogSeverity.Warning, SPResource.GetString("CouldNotConvertGuid"));
					m_Id = Guid.NewGuid();
				}
			}
			else if (reader.IsStartElement("SPBackupMethod"))
			{
				m_Settings.SetBackupMethod(reader.ReadString());
			}
			else if (reader.IsStartElement("SPDirectoryNumber"))
			{
				if (ushort.TryParse(reader.ReadString(), NumberStyles.None, CultureInfo.InvariantCulture, out var result))
				{
					m_Settings.CurrentDirectoryNumber = (ushort)(result - 1);
				}
				else
				{
					m_Settings.CurrentDirectoryNumber = 0;
				}
			}
			else if (reader.IsStartElement("SPNetworkServices"))
			{
				UsingNetworkServices = bool.Parse(reader.ReadString());
			}
			else if (reader.IsStartElement("SPBuildVersion"))
			{
				m_Settings.BuildVersion = new Version(reader.ReadString());
			}
		}
	}

	private void RetrieveXml(XmlTextReader reader)
	{
		SPBackupRestoreObject sPBackupRestoreObject = null;
		while (reader.Read())
		{
			if (reader.IsStartElement("SPBackupNode"))
			{
				SPBackupRestoreObject sPBackupRestoreObject2 = SPBackupRestoreObject.ReadXml(reader, this);
				if (sPBackupRestoreObject != null)
				{
					if (sPBackupRestoreObject2.IBackupRestore is SPManagedAccount)
					{
						sPBackupRestoreObject.AddChildFirst(sPBackupRestoreObject2);
					}
					else
					{
						sPBackupRestoreObject.AddChild(sPBackupRestoreObject2);
					}
				}
				else
				{
					m_BackupRoot = sPBackupRestoreObject2;
				}
				sPBackupRestoreObject = sPBackupRestoreObject2;
			}
			else if (reader.Name.Equals("SPBackupNode") && reader.NodeType == XmlNodeType.EndElement && sPBackupRestoreObject != null)
			{
				sPBackupRestoreObject = sPBackupRestoreObject.Parent;
			}
		}
	}

	internal void SetBackupInformation(SPBackupRestoreObject node)
	{
		if (node.Information == null && IsBackup)
		{
			node.SetInformation(new SPBackupInformation(this, node));
		}
	}

	internal void SetRestoreInformation(SPBackupRestoreObject node)
	{
		if (node.Information == null && !IsBackup)
		{
			node.SetInformation(new SPRestoreInformation(this, node));
		}
	}

	private bool CanSelect(SPBackupRestoreObject node)
	{
		if (node == null || (IsBackup && !node.IBackupRestore.CanSelectForBackup) || (!IsBackup && !node.IBackupRestore.CanSelectForRestore))
		{
			return false;
		}
		return true;
	}

	private void DisplayTree(StringBuilder buffer, IBackupRestoreTreeFormatter format, SPBackupRestoreObject node, int depth)
	{
		if (node == null || string.IsNullOrEmpty(node.Name))
		{
			return;
		}
		SetBackupInformation(node);
		buffer.Append(format.PreObject(node, depth));
		buffer.Append(format.Object(node, depth));
		buffer.Append(format.PostObject(node, depth));
		SPBackupRestoreObjectCollection children = node.Children;
		if (children.Count > 0)
		{
			buffer.Append(format.PreChildren(node, depth));
			depth++;
			for (int i = 0; i < children.Count; i++)
			{
				SPBackupRestoreObject node2 = children[i];
				DisplayTree(buffer, format, node2, depth);
			}
			depth--;
			buffer.Append(format.PostChildren(node, depth));
		}
	}

	internal virtual void LogNodeName(SPBackupRestoreObject node)
	{
		Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("CurrentObjectBackupRestore", node.Name));
	}

	internal bool RunFunction(SPBackupRestoreObject node, string functionName)
	{
		bool result = true;
		bool flag = false;
		try
		{
			LogNodeName(node);
			SPBackupRestorePhaseType sPBackupRestorePhaseType;
			if (functionName == "OnAbort")
			{
				sPBackupRestorePhaseType = SPBackupRestorePhaseType.Abort;
				flag = true;
			}
			else
			{
				sPBackupRestorePhaseType = (SPBackupRestorePhaseType)Enum.Parse(typeof(SPBackupRestorePhaseType), functionName);
			}
			bool flag2 = sPBackupRestorePhaseType == SPBackupRestorePhaseType.OnBackupComplete || sPBackupRestorePhaseType == SPBackupRestorePhaseType.OnPostRestore;
			if (!IsBackup)
			{
				SPRestoreContext.Current.Phase = sPBackupRestorePhaseType;
			}
			bool flag3 = true;
			if (this is SPBackup)
			{
				((SPBackup)this).SetBackupInformation(node);
			}
			else if (this is SPRestore)
			{
				SPRestore sPRestore = this as SPRestore;
				sPRestore.SetRestoreInformation(node);
				if (sPBackupRestorePhaseType == SPBackupRestorePhaseType.OnPreRestore)
				{
					((SPRestoreInformation)node.Information).Initializing = false;
				}
				if (sPRestore.RestoreSettings.RestoreConfigurationDatabaseOnly)
				{
					flag3 = false;
				}
			}
			node.CurrentPhase = sPBackupRestorePhaseType;
			if (flag3)
			{
				GenerateXml(forDisk: false);
			}
			node.Information.IsReadOnly = false;
			MethodInfo method = typeof(IBackupRestore).GetMethod(functionName);
			object obj = method.Invoke(node.IBackupRestore, new object[2] { this, node.Information });
			if (!bool.Parse(obj.ToString()))
			{
				result = false;
				HandleFailureMessage(node, null, functionName);
				node.CurrentPhase = SPBackupRestorePhaseType.Error;
			}
			else if (flag)
			{
				result = false;
				HandleFailureMessage(node, new SPException(SPResource.GetString("AbortingBackup")), functionName);
				node.CurrentPhase = SPBackupRestorePhaseType.Abort;
			}
			else if (flag2)
			{
				node.CurrentPhase = SPBackupRestorePhaseType.Done;
			}
		}
		catch (Exception exception)
		{
			result = false;
			HandleFailureMessage(node, exception, functionName);
			node.CurrentPhase = SPBackupRestorePhaseType.Error;
		}
		finally
		{
			node.Information.IsReadOnly = true;
		}
		return result;
	}
}
