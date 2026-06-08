using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Diagnostics;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Xml;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.InfoPath.Server.Administration;

[Guid("09E0DD52-6224-4ccd-9017-74C9FC061282")]
public sealed class DataConnectionFile : SPPersistedObject, IBackupRestoreConfiguration, IBackupRestore
{
	[Persisted]
	private string _displayName;

	[Persisted]
	private string _description;

	[Persisted]
	private string _xml;

	[Persisted]
	private bool _webAccessible;

	[Persisted]
	private string _category;

	private static readonly XmlNamespaceManager _udcNamespaceManager = CreateUdcNamespaceManager();

	public string DisplayName
	{
		get
		{
			return _displayName;
		}
		set
		{
			AdminSqmHelper.Report(AdminSqmHelper.Caller.ObjectModel, AdminSqmPoints.DataConnectionFileSetDisplayName);
			if (!((SPPersistedObject)this).Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
			}
			_displayName = value;
			_xml = SetPropertyToXml("/udc:DataSource/udc:Name", _displayName, _xml);
		}
	}

	public string Description
	{
		get
		{
			return _description;
		}
		set
		{
			AdminSqmHelper.Report(AdminSqmHelper.Caller.ObjectModel, AdminSqmPoints.DataConnectionFileSetDescription);
			if (!((SPPersistedObject)this).Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
			}
			_description = value;
			_xml = SetPropertyToXml("/udc:DataSource/udc:Description", _description, _xml);
		}
	}

	public string DataConnectionFileName => ((SPPersistedObject)this).Name;

	public string Xml
	{
		get
		{
			AdminSqmHelper.Report(AdminSqmHelper.Caller.ObjectModel, AdminSqmPoints.DataConnectionFileGetXml);
			return _xml;
		}
	}

	public bool WebAccessible
	{
		get
		{
			return _webAccessible;
		}
		set
		{
			AdminSqmHelper.Report(AdminSqmHelper.Caller.ObjectModel, AdminSqmPoints.DataConnectionFileSetWebAccessible);
			if (!((SPPersistedObject)this).Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
			}
			_webAccessible = value;
		}
	}

	public bool HasDependants
	{
		get
		{
			AdminSqmHelper.Report(AdminSqmHelper.Caller.ObjectModel, AdminSqmPoints.DataConnectionFileGetHasDependants);
			FormTemplateCollection allFormTemplates = DataConnectionFileCollection.GetAllFormTemplates();
			if (allFormTemplates != null)
			{
				foreach (FormTemplate item in (SPPersistedObjectCollection<FormTemplate>)(object)allFormTemplates)
				{
					foreach (KeyValuePair<string, FormTemplate.TemplateInformation> solutionVersion in item.SolutionVersions)
					{
						FormTemplate.TemplateInformation value = solutionVersion.Value;
						foreach (string dataConnectionFileReference in value.DataConnectionFileReferences)
						{
							if (string.Compare(dataConnectionFileReference, ((SPPersistedObject)this).Name, StringComparison.OrdinalIgnoreCase) == 0)
							{
								return true;
							}
						}
					}
				}
			}
			return false;
		}
	}

	public string Category
	{
		get
		{
			return _category;
		}
		set
		{
			AdminSqmHelper.Report(AdminSqmHelper.Caller.ObjectModel, AdminSqmPoints.DataConnectionFileSetCategory);
			if (!((SPPersistedObject)this).Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
			}
			_category = value;
		}
	}

	bool IBackupRestore.CanRenameOnRestore
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return false;
		}
	}

	bool IBackupRestore.CanSelectForBackup
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return false;
		}
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		set
		{
		}
	}

	bool IBackupRestore.CanSelectForRestore
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return false;
		}
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		set
		{
		}
	}

	ulong IBackupRestore.DiskSizeRequired
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return 0uL;
		}
	}

	Guid IBackupRestore.Id
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return ((SPPersistedObject)this).Id;
		}
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		set
		{
			((SPPersistedObject)this).Id = value;
		}
	}

	string IBackupRestore.Name
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return ((SPPersistedObject)this).Name;
		}
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		set
		{
			((SPPersistedObject)this).Name = value;
		}
	}

	bool IBackupRestoreConfiguration.CanBackupRestoreAsConfiguration
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return true;
		}
	}

	private static XmlNamespaceManager CreateUdcNamespaceManager()
	{
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(new NameTable());
		xmlNamespaceManager.AddNamespace("udc", "http://schemas.microsoft.com/office/infopath/2006/udc");
		return xmlNamespaceManager;
	}

	private static string GetPropertyFromXml(string xml, string propertyXPath)
	{
		SafeXmlDocument safeXmlDocument = new SafeXmlDocument(SafeXmlSetting.BlockExternalInput);
		safeXmlDocument.SafeLoadXml(xml);
		XPathNavigator xPathNavigator = safeXmlDocument.CreateNavigator().SelectSingleNode(propertyXPath, _udcNamespaceManager);
		if (xPathNavigator != null)
		{
			return xPathNavigator.Value;
		}
		return string.Empty;
	}

	private static string SetPropertyToXml(string propertyXPath, string propertyValue, string xml)
	{
		SafeXmlDocument safeXmlDocument = new SafeXmlDocument(SafeXmlSetting.BlockExternalInput);
		safeXmlDocument.SafeLoadXml(xml);
		XPathNavigator xPathNavigator = safeXmlDocument.CreateNavigator().SelectSingleNode(propertyXPath, _udcNamespaceManager);
		if (xPathNavigator != null)
		{
			xPathNavigator.SetValue(propertyValue);
			xml = safeXmlDocument.InnerXml;
		}
		return xml;
	}

	public DataConnectionFile()
	{
	}

	internal DataConnectionFile(SPFarm parent, string name)
		: base(name, (SPPersistedObject)(object)parent)
	{
		Init();
	}

	private void Init()
	{
		_displayName = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DataConnectionFileDefaultDataConnectionFileFriendlyName);
		_description = string.Empty;
		_xml = string.Empty;
		_webAccessible = false;
		_category = string.Empty;
	}

	internal void SetXml(string xml)
	{
		if (string.IsNullOrEmpty(xml))
		{
			throw DataConnectionFileCollection.CreateException(InfoPathResourceManager.Ids.DataConnectionFileAddInvalidXmlContent);
		}
		_xml = xml;
		_displayName = GetPropertyFromXml(_xml, "/udc:DataSource/udc:Name");
		_description = GetPropertyFromXml(_xml, "/udc:DataSource/udc:Description");
	}

	public string[] EnumerateDependants()
	{
		FormTemplateCollection allFormTemplates = DataConnectionFileCollection.GetAllFormTemplates();
		if (allFormTemplates != null)
		{
			List<string> list = new List<string>();
			foreach (FormTemplate item in (SPPersistedObjectCollection<FormTemplate>)(object)allFormTemplates)
			{
				foreach (KeyValuePair<string, FormTemplate.TemplateInformation> solutionVersion in item.SolutionVersions)
				{
					FormTemplate.TemplateInformation value = solutionVersion.Value;
					foreach (string dataConnectionFileReference in value.DataConnectionFileReferences)
					{
						if (string.Compare(dataConnectionFileReference, ((SPPersistedObject)this).Name, StringComparison.OrdinalIgnoreCase) == 0)
						{
							list.Add(string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DataConnectionFileEnumDependentsOutputTemplate), new object[2] { item.FormId, value.Version }));
							break;
						}
					}
				}
			}
			return list.ToArray();
		}
		throw DataConnectionFileCollection.CreateException(InfoPathResourceManager.Ids.DataConnectionFileEnumDependentsNoReferenceFailure);
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	void IBackupRestore.AddBackupObjects(SPBackupRestoreObject parent)
	{
		if (((object)parent.IBackupRestore).GetType() == typeof(DataConnectionFileCollection))
		{
			SPBackupRestoreObject val = parent.AddChild((IBackupRestore)(object)this);
			val.Information.SetParameter("SPTypeName", (object)InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.BackupRestoreUIDataConnectionType));
			val.Information.SetParameter("SPDescription", (object)InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.BackupRestoreUIDataConnectionDescription));
		}
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	bool IBackupRestore.OnAbort(object sender, SPBackupRestoreInformation args)
	{
		return true;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	bool IBackupRestore.OnPrepareBackup(object sender, SPBackupInformation args)
	{
		return true;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	bool IBackupRestore.OnBackup(object sender, SPBackupInformation args)
	{
		return true;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	bool IBackupRestore.OnBackupComplete(object sender, SPBackupInformation args)
	{
		return true;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	bool IBackupRestore.OnPreRestore(object sender, SPRestoreInformation args)
	{
		return true;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	bool IBackupRestore.OnRestore(object sender, SPRestoreInformation args)
	{
		((SPBackupRestoreInformation)args).CurrentProgress = 50;
		DataConnectionFileCollection dataConnectionFiles = FormsService.GetLocal().DataConnectionFiles;
		DataConnectionFile dataConnectionFile = ((SPBackupRestoreInformation)args).Self.IBackupRestore as DataConnectionFile;
		DataConnectionFile dataConnectionFile2 = SPFarm.Local.GetObject(((SPPersistedObject)dataConnectionFile).Id) as DataConnectionFile;
		if ((SPPersistedObject)(object)dataConnectionFile2 == (SPPersistedObject)null)
		{
			dataConnectionFile2 = SPFarm.Local.GetObject(((SPPersistedObject)dataConnectionFile).Name, dataConnectionFiles.Parent.Id, typeof(DataConnectionFile)) as DataConnectionFile;
		}
		if ((SPPersistedObject)(object)dataConnectionFile2 == (SPPersistedObject)null)
		{
			((SPBackupRestoreInformation)args).Log((SPBackupRestoreLogSeverity)7, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.BackupRestoreLogItemRestoredNoLive));
			((SPPersistedChildCollection<DataConnectionFile>)dataConnectionFiles).Add(dataConnectionFile);
		}
		else
		{
			((SPBackupRestoreInformation)args).Log((SPBackupRestoreLogSeverity)7, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.BackupRestoreLogItemRestoredLive));
		}
		((SPBackupRestoreInformation)args).CurrentProgress = 100;
		return true;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	bool IBackupRestore.OnPostRestore(object sender, SPRestoreInformation args)
	{
		return true;
	}
}
