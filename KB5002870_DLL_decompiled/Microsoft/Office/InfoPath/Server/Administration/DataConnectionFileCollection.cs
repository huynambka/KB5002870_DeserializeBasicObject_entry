using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using Microsoft.Office.InfoPath.Server.Diagnostics;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.Xml;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.InfoPath.Server.Administration;

[Guid("F1C0C17B-0C07-4e44-92A9-4445922E301F")]
public sealed class DataConnectionFileCollection : SPPersistedChildCollection<DataConnectionFile>, IBackupRestoreConfiguration, IBackupRestore
{
	private static readonly Guid Id = new Guid("6ee67f3d-ddc3-4a2c-90db-1722ee7f4797");

	internal SPPersistedObject Parent => ((SPPersistedObjectCollection<DataConnectionFile>)(object)this).Parent;

	internal SPFarm Farm => ((SPPersistedObjectCollection<DataConnectionFile>)(object)this).Parent.Farm;

	public override DataConnectionFile this[string name] => GetItem(name);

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
			return true;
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
			return true;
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
			return Id;
		}
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		set
		{
		}
	}

	string IBackupRestore.Name
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.BackupRestoreUIDataConnectionsName);
		}
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		set
		{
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

	[Obsolete("Not for public consumption. Use FormService.GetLocal().DataConnectionFiles instead.")]
	public DataConnectionFileCollection()
		: base((SPPersistedObject)(object)SPFarm.Local)
	{
	}

	internal DataConnectionFileCollection(SPFarm parent)
		: base((SPPersistedObject)(object)parent)
	{
	}

	internal static InfoPathLocalizedException CreateException(InfoPathResourceManager.Ids id)
	{
		return CreateException(id, new string[0]);
	}

	internal static InfoPathLocalizedException CreateException(InfoPathResourceManager.Ids id, params string[] args)
	{
		return new InfoPathLocalizedException(id, args);
	}

	internal static FormTemplateCollection GetAllFormTemplates()
	{
		FormTemplateCollection result = null;
		FormsService formsService = FormsService.TryGetLocal();
		if ((SPPersistedObject)(object)formsService != (SPPersistedObject)null)
		{
			result = formsService.FormTemplates;
		}
		return result;
	}

	private static string Canonicalize(string input)
	{
		if (!string.IsNullOrEmpty(input))
		{
			input = SPHttpUtility.UrlKeyValueDecode(input);
			StringBuilder stringBuilder = new StringBuilder(input.ToLowerInvariant());
			stringBuilder[0] = char.ToUpperInvariant(stringBuilder[0]);
			return stringBuilder.ToString();
		}
		return input;
	}

	internal bool ContainsLeafFile(string leafFileName)
	{
		return (SPPersistedObject)(object)((SPPersistedObjectCollection<DataConnectionFile>)(object)this).GetValue<DataConnectionFile>(Canonicalize(leafFileName)) != (SPPersistedObject)null;
	}

	private DataConnectionFile GetItem(string leafFileName)
	{
		DataConnectionFile value = ((SPPersistedObjectCollection<DataConnectionFile>)(object)this).GetValue<DataConnectionFile>(Canonicalize(leafFileName));
		if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
		{
			throw new KeyNotFoundException();
		}
		return value;
	}

	private void AddFile(DataConnectionFile dataConnectionFile)
	{
		base.Add(dataConnectionFile);
	}

	private void RemoveFile(DataConnectionFile dataConnectionFile)
	{
		base.Remove(((SPPersistedObject)dataConnectionFile).Id);
	}

	public bool Add(string fullFileName, bool webAccessible, bool overwrite, string category)
	{
		AdminSqmHelper.Report(AdminSqmHelper.Caller.ObjectModel, AdminSqmPoints.DataConnectionFileCollectionAdd);
		if (!Farm.CurrentUserIsAdministrator())
		{
			throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
		}
		bool overwriteNotAllowedError;
		return AddInternal(fullFileName, webAccessible, overwrite, category, out overwriteNotAllowedError);
	}

	internal bool AddInternal(string fullFileName, bool webAccessible, bool overwrite, string category, out bool overwriteNotAllowedError)
	{
		if (!Farm.CurrentUserIsAdministrator())
		{
			throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
		}
		overwriteNotAllowedError = false;
		bool flag = false;
		if (string.IsNullOrEmpty(fullFileName))
		{
			throw CreateException(InfoPathResourceManager.Ids.DataConnectionFileInvalidFileNameFailure);
		}
		string fileNameFromUriNoEncoding = FilePathUtils.GetFileNameFromUriNoEncoding(fullFileName);
		if (SPUrlUtility.IndexOfIllegalCharInUrlLeafName(fileNameFromUriNoEncoding) >= 0)
		{
			throw CreateException(InfoPathResourceManager.Ids.DataConnectionFileInvalidFileNameError);
		}
		string extension = Path.GetExtension(fileNameFromUriNoEncoding);
		if (!string.IsNullOrEmpty(extension))
		{
			SPAdministrationWebApplication instanceLocalToFarm = SPAdministrationWebApplication.GetInstanceLocalToFarm(Farm);
			extension = extension.Substring(1);
			foreach (string blockedFileExtension in ((SPWebApplication)instanceLocalToFarm).BlockedFileExtensions)
			{
				if (string.Equals(extension, blockedFileExtension, StringComparison.OrdinalIgnoreCase))
				{
					throw CreateException(InfoPathResourceManager.Ids.DataConnectionFileBlockedExtensionError, fileNameFromUriNoEncoding);
				}
			}
		}
		if (ContainsLeafFile(fileNameFromUriNoEncoding))
		{
			if (!overwrite)
			{
				overwriteNotAllowedError = true;
				throw CreateException(InfoPathResourceManager.Ids.DataConnectionFileOverwriteFailure, fileNameFromUriNoEncoding);
			}
			flag = true;
		}
		DataConnectionFile dataConnectionFile = new DataConnectionFile(Farm, Canonicalize(fileNameFromUriNoEncoding));
		try
		{
			SafeXmlDocument safeXmlDocument = new SafeXmlDocument(SafeXmlSetting.BlockExternalInput);
			using (FileStream inStream = new FileStream(fullFileName, FileMode.Open))
			{
				safeXmlDocument.SafeLoad(inStream);
			}
			dataConnectionFile.SetXml(safeXmlDocument.OuterXml);
		}
		catch (WebException ex)
		{
			throw CreateException(InfoPathResourceManager.Ids.DataConnectionFileAddGenericFailure, fileNameFromUriNoEncoding, ex.Message);
		}
		catch (XmlException ex2)
		{
			throw CreateException(InfoPathResourceManager.Ids.DataConnectionFileAddGenericFailure, fileNameFromUriNoEncoding, ex2.Message);
		}
		catch (SecurityException ex3)
		{
			throw CreateException(InfoPathResourceManager.Ids.DataConnectionFileAddGenericFailure, fileNameFromUriNoEncoding, ex3.Message);
		}
		catch (FileNotFoundException ex4)
		{
			throw CreateException(InfoPathResourceManager.Ids.DataConnectionFileAddGenericFailure, fileNameFromUriNoEncoding, ex4.Message);
		}
		catch (UriFormatException ex5)
		{
			throw CreateException(InfoPathResourceManager.Ids.DataConnectionFileAddGenericFailure, fileNameFromUriNoEncoding, ex5.Message);
		}
		dataConnectionFile.WebAccessible = webAccessible;
		dataConnectionFile.Category = category;
		if (flag)
		{
			RemoveFile(GetItem(fileNameFromUriNoEncoding));
		}
		AddFile(dataConnectionFile);
		return flag;
	}

	public void Remove(string leafFileName)
	{
		AdminSqmHelper.Report(AdminSqmHelper.Caller.ObjectModel, AdminSqmPoints.DataConnectionFileCollectionRemove);
		if (!Farm.CurrentUserIsAdministrator())
		{
			throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
		}
		RemoveInternal(leafFileName);
	}

	internal void RemoveInternal(string leafFileName)
	{
		if (ContainsLeafFile(leafFileName))
		{
			DataConnectionFile item = GetItem(leafFileName);
			RemoveFile(item);
			return;
		}
		throw CreateException(InfoPathResourceManager.Ids.DataConnectionFileRemoveGenericFailure, leafFileName, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DataConnectionFileRemoveFileNotFoundFailure));
	}

	public string[] Enumerate(string mode)
	{
		EnumMode enumMode;
		return EnumerateInternal(mode, out enumMode);
	}

	internal string[] EnumerateInternal(string mode, out EnumMode enumMode)
	{
		enumMode = EnumMode.emAll;
		string[] array = new string[0];
		if (string.IsNullOrEmpty(mode) || string.Compare(mode, "a", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(mode, "all", StringComparison.OrdinalIgnoreCase) == 0)
		{
			enumMode = EnumMode.emAll;
		}
		else
		{
			if (string.Compare(mode, "u", StringComparison.OrdinalIgnoreCase) != 0 && string.Compare(mode, "unreferenced", StringComparison.OrdinalIgnoreCase) != 0)
			{
				throw CreateException(InfoPathResourceManager.Ids.DataConnectionFileEnumInvalidModeFailure);
			}
			enumMode = EnumMode.emUnreferenced;
		}
		if (enumMode == EnumMode.emAll)
		{
			if (((SPPersistedObjectCollection<DataConnectionFile>)(object)this).Count > 0)
			{
				array = new string[((SPPersistedObjectCollection<DataConnectionFile>)(object)this).Count];
				int num = 0;
				foreach (DataConnectionFile item in (SPPersistedObjectCollection<DataConnectionFile>)(object)this)
				{
					array[num] = ((SPPersistedObject)item).Name;
					num++;
				}
			}
		}
		else
		{
			List<string> list = new List<string>();
			foreach (DataConnectionFile item2 in (SPPersistedObjectCollection<DataConnectionFile>)(object)this)
			{
				if (!GetItem(((SPPersistedObject)item2).Name).HasDependants)
				{
					list.Add(((SPPersistedObject)item2).Name);
				}
			}
			if (list.Count > 0)
			{
				array = list.ToArray();
			}
		}
		return array;
	}

	internal string[] EnumerateDependents(string leafFileName)
	{
		if (ContainsLeafFile(leafFileName))
		{
			return GetItem(leafFileName).EnumerateDependants();
		}
		throw CreateException(InfoPathResourceManager.Ids.DataConnectionFileFileNotFoundFailure, leafFileName);
	}

	internal string GetProperty(string leafFileName, string propertyName)
	{
		if (ContainsLeafFile(leafFileName))
		{
			if (string.Compare(propertyName, "WebAccessible", StringComparison.OrdinalIgnoreCase) == 0)
			{
				if (!GetItem(leafFileName).WebAccessible)
				{
					return "false";
				}
				return "true";
			}
			if (string.Compare(propertyName, "HasDependants", StringComparison.OrdinalIgnoreCase) == 0)
			{
				if (!GetItem(leafFileName).HasDependants)
				{
					return "false";
				}
				return "true";
			}
			if (string.Compare(propertyName, "Category", StringComparison.OrdinalIgnoreCase) == 0)
			{
				return GetItem(leafFileName).Category;
			}
			throw CreateException(InfoPathResourceManager.Ids.DataConnectionFileGetPropertyGenericFailure, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DataConnectionFileGetPropertyInvalidPropertyFailure));
		}
		throw CreateException(InfoPathResourceManager.Ids.DataConnectionFileFileNotFoundFailure, leafFileName);
	}

	internal void SetProperty(string leafFileName, string propertyName, string propertyValue)
	{
		if (ContainsLeafFile(leafFileName))
		{
			DataConnectionFile item = GetItem(leafFileName);
			if (string.Compare(propertyName, "WebAccessible", StringComparison.OrdinalIgnoreCase) == 0)
			{
				if (string.Compare(propertyValue, bool.TrueString, StringComparison.OrdinalIgnoreCase) == 0)
				{
					item.WebAccessible = true;
				}
				else
				{
					if (string.Compare(propertyValue, bool.FalseString, StringComparison.OrdinalIgnoreCase) != 0)
					{
						throw CreateException(InfoPathResourceManager.Ids.DataConnectionFileGetPropertyGenericFailure, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DataConnectionFileSetPropertyInvalidPropertyValueFailure));
					}
					item.WebAccessible = false;
				}
			}
			else
			{
				if (string.Compare(propertyName, "Category", StringComparison.OrdinalIgnoreCase) != 0)
				{
					throw CreateException(InfoPathResourceManager.Ids.DataConnectionFileGetPropertyGenericFailure, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DataConnectionFileGetPropertyInvalidPropertyFailure));
				}
				item.Category = propertyValue;
			}
			((SPPersistedObject)item).Update();
			return;
		}
		throw CreateException(InfoPathResourceManager.Ids.DataConnectionFileFileNotFoundFailure, leafFileName);
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	void IBackupRestore.AddBackupObjects(SPBackupRestoreObject parent)
	{
		SPBackupRestoreObject val = parent.AddChild((IBackupRestore)(object)this);
		val.Information.SetParameter("SPTypeName", (object)InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.BackupRestoreUIDataConnectionsType));
		val.Information.SetParameter("SPDescription", (object)InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.BackupRestoreUIDataConnectionsDescription));
		foreach (DataConnectionFile item in (SPPersistedObjectCollection<DataConnectionFile>)(object)this)
		{
			((IBackupRestore)item).AddBackupObjects(val);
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
		return true;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	bool IBackupRestore.OnPostRestore(object sender, SPRestoreInformation args)
	{
		return true;
	}
}
