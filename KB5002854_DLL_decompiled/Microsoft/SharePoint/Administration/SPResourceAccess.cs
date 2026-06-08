using System;
using System.Globalization;
using System.IO;
using System.Security.AccessControl;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Win32;
using Microsoft.Win32;

namespace Microsoft.SharePoint.Administration;

internal class SPResourceAccess
{
	private enum ResourceType
	{
		File,
		Directory,
		RegistryKey
	}

	private enum ResourcePermission
	{
		Read = 1,
		Write = 2,
		Execute = 4,
		ChangePermissions = 8,
		FullControl = 0x10
	}

	private enum ResourceSecurityGroup
	{
		WSS_WPG,
		WSS_ADMIN_WPG,
		LOCAL_SERVICE,
		NETWORK_SERVICE,
		LOCAL_SYSTEM,
		USERS,
		RESTRICTED
	}

	private static class Tracer
	{
		public static void DebugAssert(string trace, params object[] args)
		{
			string output = trace;
			if (args != null)
			{
				output = string.Format(CultureInfo.InvariantCulture, trace, args);
			}
			ULS.SendTraceTag(1635202152u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, output);
		}

		public static void TraceException(Exception e)
		{
			ULS.SendTraceTag(1635202153u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, e.ToString());
		}

		public static void TraceLogError(string trace, params object[] args)
		{
			ULS.SendTraceTag(1635202154u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, trace, args);
		}

		public static void TraceLogWarn(string trace, params object[] args)
		{
			ULS.SendTraceTag(1635202155u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, trace, args);
		}

		public static void TraceLogInfo(string trace, params object[] args)
		{
			ULS.SendTraceTag(1635202156u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, trace, args);
		}
	}

	private class RegistryHelper
	{
		public enum RegistryHive
		{
			ClassesRoot,
			CurrentConfig,
			CurrentUser,
			LocalMachine,
			Users
		}

		private RegistryKey registryHive;

		private RegistryHive hive = RegistryHive.LocalMachine;

		private string key;

		private string hiveAndKey;

		public string HiveAndKey => hiveAndKey;

		public RegistryHelper(string key, RegistryHive hive)
		{
			if (key == null || key.Length == 0)
			{
				Tracer.DebugAssert("Must have a key parameter");
				throw new ArgumentNullException("key");
			}
			switch (hive)
			{
			case RegistryHive.ClassesRoot:
				registryHive = Registry.ClassesRoot;
				break;
			case RegistryHive.CurrentConfig:
				registryHive = Registry.CurrentConfig;
				break;
			case RegistryHive.CurrentUser:
				registryHive = Registry.CurrentUser;
				break;
			case RegistryHive.LocalMachine:
				registryHive = Registry.LocalMachine;
				break;
			case RegistryHive.Users:
				registryHive = Registry.Users;
				break;
			default:
				Tracer.DebugAssert("A hive of {0} is unknown", hive);
				throw new ArgumentException(SPResource.GetString("ArgumentException", hive));
			}
			this.hive = hive;
			this.key = key;
			hiveAndKey = registryHive.Name + "\\" + key;
			Tracer.TraceLogInfo("The RegistryHelper has the key name as {0} and the registry hive as {1}", this.key, this.hive);
		}

		public string[] GetSubKeys()
		{
			string[] array = null;
			Tracer.TraceLogInfo("Trying to open registry hive {0}, key {1}", hive, key);
			using RegistryKey registryKey = registryHive.OpenSubKey(key);
			if (registryKey == null)
			{
				Tracer.TraceLogError("Failed to find registry hive {0}, key {1}", hive, key);
				throw new DirectoryNotFoundException();
			}
			if (registryKey.SubKeyCount == 0)
			{
				Tracer.TraceLogWarn("Found registry key {0}, but the SubKeyCount is zero", registryKey.Name);
				throw new IndexOutOfRangeException();
			}
			Tracer.TraceLogInfo("Found registry key {0}, and a SubKeyCount of {1}", registryKey.Name, registryKey.SubKeyCount.ToString(CultureInfo.InvariantCulture));
			array = registryKey.GetSubKeyNames();
			if (array == null || array.Length == 0)
			{
				Tracer.DebugAssert("The count for keys under {0} is {1}, but GetSubKeyNames returned an empty array?", registryKey.Name, registryKey.SubKeyCount.ToString(CultureInfo.InvariantCulture));
				throw new IndexOutOfRangeException();
			}
			return array;
		}

		public bool Exists(string name)
		{
			using RegistryKey registryKey = registryHive.OpenSubKey(key);
			if (registryKey == null)
			{
				throw new DirectoryNotFoundException();
			}
			object value = registryKey.GetValue(name);
			if (value == null)
			{
				return false;
			}
			return true;
		}

		public object GetValue(string name, Type type)
		{
			object obj = null;
			using RegistryKey registryKey = registryHive.OpenSubKey(key);
			if (registryKey == null)
			{
				throw new DirectoryNotFoundException();
			}
			obj = registryKey.GetValue(name);
			if (obj == null)
			{
				throw new FileNotFoundException();
			}
			if (!obj.GetType().Equals(type))
			{
				throw new InvalidCastException();
			}
			return obj;
		}

		public string GetStringValue(string name, bool allowEmpty)
		{
			string text = null;
			text = (string)GetValue(name, typeof(string));
			if (!allowEmpty && text.Length == 0)
			{
				throw new InvalidDataException();
			}
			return text;
		}
	}

	private const string File = "File";

	private const string Directory = "Directory";

	private const string RegistryKey = "RegKey";

	private const string LocalService = "LocalService";

	private const string NetworkService = "NetworkService";

	private const string LocalSystem = "LocalSystem";

	private const string Users = "Users";

	private const string Restricted = "RESTRICTED";

	private const int MaxResourceSecurityGroup = 6;

	private static readonly string[] SecurityGroups = new string[7]
	{
		SPConstants.WorkerProcessGroupName,
		SPConstants.AdminWorkerProcessGroupName,
		"LocalService",
		"NetworkService",
		"LocalSystem",
		"Users",
		"RESTRICTED"
	};

	private ResourceType resourceType;

	private ResourceSecurityGroup securityGroup;

	private ResourcePermission permissions;

	private string permissionsString = string.Empty;

	private string pathName;

	private RegistryKey rootRegistryKey;

	internal string SecurityGroupString => SecurityGroups[(int)securityGroup];

	internal string PermissionsString => permissionsString;

	internal SPResourceAccess(string resourceType, string resourceName, int securityGroup, string permissions)
	{
		ValidateResourceType(resourceType);
		ValidateResourceName(resourceName);
		ValidateSecurityGroup(securityGroup);
		ValidatePermissions(permissions);
	}

	private static string LookUpGroups(ResourceSecurityGroup securityGroup)
	{
		string text = null;
		Tracer.TraceLogInfo("The securityGroup value is {0}", securityGroup);
		return securityGroup switch
		{
			ResourceSecurityGroup.WSS_WPG => SecurityGroups[(int)securityGroup], 
			ResourceSecurityGroup.WSS_ADMIN_WPG => SecurityGroups[(int)securityGroup], 
			ResourceSecurityGroup.LOCAL_SERVICE => SPAdvApi32.LookupAccountByWellKnownSidType(SPAdvApi32.WELL_KNOWN_SID_TYPE.WinLocalServiceSid), 
			ResourceSecurityGroup.NETWORK_SERVICE => SPAdvApi32.LookupAccountByWellKnownSidType(SPAdvApi32.WELL_KNOWN_SID_TYPE.WinNetworkServiceSid), 
			ResourceSecurityGroup.LOCAL_SYSTEM => SPAdvApi32.LookupAccountByWellKnownSidType(SPAdvApi32.WELL_KNOWN_SID_TYPE.WinLocalSystemSid), 
			ResourceSecurityGroup.USERS => SPAdvApi32.LookupAccountByWellKnownSidType(SPAdvApi32.WELL_KNOWN_SID_TYPE.WinBuiltinUsersSid), 
			ResourceSecurityGroup.RESTRICTED => SPAdvApi32.LookupAccountByWellKnownSidType(SPAdvApi32.WELL_KNOWN_SID_TYPE.WinRestrictedCodeSid), 
			_ => throw new ArgumentException(SPResource.GetString("ArgumentException", securityGroup.ToString())), 
		};
	}

	internal void Secure()
	{
		if (resourceType == ResourceType.File)
		{
			SetFileAccessRule();
		}
		else if (resourceType == ResourceType.Directory)
		{
			SetDirectoryAccessRule();
		}
		else if (resourceType == ResourceType.RegistryKey)
		{
			SetRegistryAccessRule();
		}
	}

	private void ValidateResourceType(string type)
	{
		if (string.IsNullOrEmpty(type))
		{
			Tracer.DebugAssert("The specified resource type is null or empty");
			throw new ArgumentNullException(SPResource.GetString("ResourceTypeNullOrEmpty"));
		}
		switch (type)
		{
		case "File":
			resourceType = ResourceType.File;
			return;
		case "Directory":
			resourceType = ResourceType.Directory;
			return;
		case "RegKey":
			resourceType = ResourceType.RegistryKey;
			return;
		}
		Tracer.DebugAssert("The specified resource type {0} is invalid", type);
		throw new ArgumentException(SPResource.GetString("ResourceTypeInvalid", type));
	}

	private void ValidateResourceName(string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			Tracer.DebugAssert("The specified resource name is null or empty");
			throw new ArgumentNullException(SPResource.GetString("ResourceNameNullOrEmpty"));
		}
		if (resourceType == ResourceType.File)
		{
			FileInfo fileInfo;
			try
			{
				fileInfo = new FileInfo(name);
			}
			catch (PathTooLongException innerException)
			{
				Tracer.DebugAssert("The specified file name '{0}' is too long", name);
				throw new ArgumentException(SPResource.GetString("ArgumentException", "name"), innerException);
			}
			if (!fileInfo.Exists)
			{
				Tracer.DebugAssert("The specified file '{0}' does not exist", name);
				throw new ArgumentException(SPResource.GetString("ResourceAccessNonexistentResource", name));
			}
			pathName = name;
		}
		else if (resourceType == ResourceType.Directory)
		{
			DirectoryInfo directoryInfo;
			try
			{
				directoryInfo = new DirectoryInfo(name);
			}
			catch (PathTooLongException innerException2)
			{
				Tracer.DebugAssert("The specified directory name '{0}' is too long", name);
				throw new ArgumentException(SPResource.GetString("ArgumentException", "name"), innerException2);
			}
			if (!directoryInfo.Exists)
			{
				Tracer.DebugAssert("The specified directory '{0}' does not exist", name);
				throw new ArgumentException(SPResource.GetString("ResourceAccessNonexistentResource", name));
			}
			pathName = name;
		}
		else if (resourceType == ResourceType.RegistryKey)
		{
			ValidateAndRetrieveRegistryKeyFromString(name);
		}
	}

	private void ValidateSecurityGroup(int secGroup)
	{
		if (0 > secGroup || 6 < secGroup)
		{
			Tracer.DebugAssert("The specified security group '{0}' is not valid", secGroup);
			throw new ArgumentException(SPResource.GetString("SecurityGroupInvalid", secGroup));
		}
		securityGroup = (ResourceSecurityGroup)secGroup;
	}

	private void ValidatePermissions(string perms)
	{
		if (string.IsNullOrEmpty(perms))
		{
			Tracer.DebugAssert("The specified permissions are null or empty");
			throw new ArgumentNullException(SPResource.GetString("PermissionsNullOrEmpty"));
		}
		string[] array = perms.Split(new string[1] { "," }, StringSplitOptions.RemoveEmptyEntries);
		Tracer.TraceLogInfo("Found {0} permissions in the input permissions {1}", array.Length, perms);
		string value = string.Empty;
		bool flag = true;
		StringBuilder stringBuilder = new StringBuilder();
		string[] array2 = array;
		foreach (string text in array2)
		{
			Tracer.TraceLogInfo("Processing permission {0}", text);
			switch (text.ToUpperInvariant().Trim())
			{
			case "R":
				permissions |= ResourcePermission.Read;
				stringBuilder.Append(value);
				stringBuilder.Append(SPResource.GetString("SecureResourceReadPermissions"));
				break;
			case "W":
				permissions |= ResourcePermission.Write;
				stringBuilder.Append(value);
				stringBuilder.Append(SPResource.GetString("SecureResourceWritePermissions"));
				break;
			case "E":
				permissions |= ResourcePermission.Execute;
				stringBuilder.Append(value);
				stringBuilder.Append(SPResource.GetString("SecureResourceExecutePermissions"));
				break;
			case "D":
				permissions |= ResourcePermission.ChangePermissions;
				stringBuilder.Append(value);
				stringBuilder.Append(SPResource.GetString("SecureResourceChangePermissionsPermissions"));
				break;
			case "FC":
				permissions |= ResourcePermission.FullControl;
				stringBuilder.Append(value);
				stringBuilder.Append(SPResource.GetString("SecureResourceFullControlPermissions"));
				break;
			default:
				Tracer.DebugAssert("The specified permissions {0} are invalid", perms);
				throw new ArgumentException(SPResource.GetString("PermissionsInvalid", perms));
			}
			if (flag)
			{
				value = SPResource.GetString("PermissionsSeparator");
				flag = false;
			}
		}
		permissionsString = stringBuilder.ToString();
	}

	private void ValidateAndRetrieveRegistryKeyFromString(string registryKeyName)
	{
		if (string.IsNullOrEmpty(registryKeyName))
		{
			Tracer.DebugAssert("The specified resource name is null or empty");
			throw new ArgumentNullException(SPResource.GetString("ResourceNameNullOrEmpty"));
		}
		int num = registryKeyName.IndexOf('\\');
		if (0 >= num)
		{
			Tracer.DebugAssert("Cannot find \\ in the registry key name {0}", registryKeyName);
			throw new ArgumentException(SPResource.GetString("ResourceNameInvalid", registryKeyName));
		}
		if (registryKeyName.Length == num + 1)
		{
			Tracer.DebugAssert("\\ is the last character in the registry key name {0}", registryKeyName);
			throw new ArgumentException(SPResource.GetString("ResourceNameInvalid", registryKeyName));
		}
		string text = registryKeyName.Substring(0, num);
		Tracer.TraceLogInfo("The registry root of the registry to be secured is {0}", text);
		switch (text)
		{
		case "HKEY_CLASSES_ROOT":
			rootRegistryKey = Registry.ClassesRoot;
			break;
		case "HKEY_CURRENT_CONFIG":
			rootRegistryKey = Registry.CurrentConfig;
			break;
		case "HKEY_CURRENT_USER":
			rootRegistryKey = Registry.CurrentUser;
			break;
		case "HKEY_LOCAL_MACHINE":
			rootRegistryKey = Registry.LocalMachine;
			break;
		case "HKEY_PERFORMANCE_DATA":
			rootRegistryKey = Registry.PerformanceData;
			break;
		case "HKEY_USERS":
			rootRegistryKey = Registry.Users;
			break;
		default:
			Tracer.DebugAssert("The registry root {0} is unknown", text);
			throw new ArgumentException(SPResource.GetString("RegistryRootInvalid", text, registryKeyName));
		}
		pathName = registryKeyName.Substring(num + 1);
		Tracer.TraceLogInfo("The name of the registry to be secured is {0}", pathName);
		if (string.IsNullOrEmpty(pathName))
		{
			Tracer.DebugAssert("The registry name {0} is invalid", registryKeyName);
			throw new ArgumentException(SPResource.GetString("ResourceNameInvalid", registryKeyName));
		}
		using RegistryKey registryKey = rootRegistryKey.OpenSubKey(pathName, RegistryKeyPermissionCheck.ReadWriteSubTree);
		if (registryKey == null)
		{
			Tracer.DebugAssert("The specified registry '{0}' does not exist", registryKeyName);
			throw new ArgumentException(SPResource.GetString("ResourceAccessNonexistentResource", registryKeyName));
		}
	}

	private void SetFileAccessRule()
	{
		FileInfo fileInfo = new FileInfo(pathName);
		FileSecurity fileSecurity = fileInfo.GetAccessControl();
		FileSystemRights fileSystemRights = RetrieveFileSystemRightsFromResourceAccessPermissions(isDirectory: false);
		if (!fileSecurity.AreAccessRulesCanonical)
		{
			fileSecurity = SPProvisioningAssistant.CreateDuplicateAcl(fileSecurity);
		}
		fileSecurity.AddAccessRule(new FileSystemAccessRule(LookUpGroups(securityGroup), fileSystemRights, InheritanceFlags.None, PropagationFlags.None, AccessControlType.Allow));
		Tracer.TraceLogInfo("Securing file [{0}] by granting [{1}] permissions to [{2}]", pathName, fileSystemRights, LookUpGroups(securityGroup));
		fileInfo.SetAccessControl(fileSecurity);
	}

	private void SetDirectoryAccessRule()
	{
		DirectoryInfo directoryInfo = new DirectoryInfo(pathName);
		DirectorySecurity directorySecurity = directoryInfo.GetAccessControl();
		FileSystemRights fileSystemRights = RetrieveFileSystemRightsFromResourceAccessPermissions(isDirectory: true);
		if (!directorySecurity.AreAccessRulesCanonical)
		{
			directorySecurity = SPProvisioningAssistant.CreateDuplicateAcl(directorySecurity);
		}
		directorySecurity.AddAccessRule(new FileSystemAccessRule(LookUpGroups(securityGroup), fileSystemRights, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
		Tracer.TraceLogInfo("Securing directory [{0}] by granting [{1}] permissions to [{2}]", pathName, fileSystemRights, LookUpGroups(securityGroup));
		directoryInfo.SetAccessControl(directorySecurity);
	}

	private void SetRegistryAccessRule()
	{
		using RegistryKey registryKey = rootRegistryKey.OpenSubKey(pathName, RegistryKeyPermissionCheck.ReadWriteSubTree);
		RegistrySecurity registrySecurity = registryKey.GetAccessControl();
		RegistryRights registryRights = RetrieveRegistryRightsFromResourceAccessPermissions();
		if (!registrySecurity.AreAccessRulesCanonical)
		{
			registrySecurity = SPProvisioningAssistant.CreateDuplicateAcl<RegistrySecurity>(registrySecurity);
		}
		registrySecurity.AddAccessRule(new RegistryAccessRule(LookUpGroups(securityGroup), registryRights, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
		Tracer.TraceLogInfo("Securing registry [{0}] by granting [{1}] permissions to [{2}]", registryKey.Name, registryRights, LookUpGroups(securityGroup));
		registryKey.SetAccessControl(registrySecurity);
	}

	private FileSystemRights RetrieveFileSystemRightsFromResourceAccessPermissions(bool isDirectory)
	{
		FileSystemRights fileSystemRights = (FileSystemRights)0;
		if (ResourcePermission.Read == (permissions & ResourcePermission.Read))
		{
			fileSystemRights |= FileSystemRights.Read;
		}
		if (ResourcePermission.Write == (permissions & ResourcePermission.Write))
		{
			fileSystemRights |= FileSystemRights.Write | FileSystemRights.Delete;
			if (isDirectory)
			{
				fileSystemRights |= FileSystemRights.DeleteSubdirectoriesAndFiles;
			}
		}
		if (ResourcePermission.Execute == (permissions & ResourcePermission.Execute))
		{
			fileSystemRights |= FileSystemRights.ExecuteFile;
		}
		if (ResourcePermission.ChangePermissions == (permissions & ResourcePermission.ChangePermissions))
		{
			fileSystemRights |= FileSystemRights.ChangePermissions;
		}
		if (ResourcePermission.FullControl == (permissions & ResourcePermission.FullControl))
		{
			fileSystemRights |= FileSystemRights.FullControl;
		}
		return fileSystemRights;
	}

	private RegistryRights RetrieveRegistryRightsFromResourceAccessPermissions()
	{
		RegistryRights registryRights = (RegistryRights)0;
		if (ResourcePermission.Read == (permissions & ResourcePermission.Read))
		{
			registryRights |= RegistryRights.ExecuteKey;
		}
		if (ResourcePermission.Write == (permissions & ResourcePermission.Write))
		{
			registryRights |= RegistryRights.WriteKey | RegistryRights.Delete;
		}
		if (ResourcePermission.Execute == (permissions & ResourcePermission.Execute))
		{
			registryRights |= RegistryRights.ExecuteKey;
		}
		if (ResourcePermission.ChangePermissions == (permissions & ResourcePermission.ChangePermissions))
		{
			registryRights |= RegistryRights.ChangePermissions;
		}
		if (ResourcePermission.FullControl == (permissions & ResourcePermission.FullControl))
		{
			registryRights |= RegistryRights.FullControl;
		}
		return registryRights;
	}

	internal static void SecureResources(bool isSingleBox, EventHandler<SPResourceAccessUpdateArgs> progressUpdateEvent)
	{
		string[] array = null;
		string text = "Software\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0\\WSS" + "\\" + "ResourcesToSecure";
		Tracer.TraceLogInfo("Security registry key is {0}", text);
		RegistryHelper registryHelper = new RegistryHelper(text, RegistryHelper.RegistryHive.LocalMachine);
		Tracer.TraceLogInfo("Trying to find registry key path {0} and its sub keys", text);
		try
		{
			array = registryHelper.GetSubKeys();
		}
		catch (DirectoryNotFoundException)
		{
			Tracer.TraceLogWarn("Failed to find the {0} registry key, so no resources are being secured on the current server", text);
			throw;
		}
		catch (IndexOutOfRangeException)
		{
			Tracer.TraceLogWarn("Did not find any resources under {0}, so no resources are being secured on the current server", registryHelper.HiveAndKey);
			throw;
		}
		Tracer.TraceLogInfo("Found {0} entries under {1}", array.Length, registryHelper.HiveAndKey);
		string[] array2 = array;
		foreach (string text2 in array2)
		{
			string text3 = "Software\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0\\WSS" + "\\" + "ResourcesToSecure" + "\\" + text2;
			Tracer.TraceLogInfo("Trying to find registry key path {0} and its values", text3);
			RegistryHelper registryHelper2 = new RegistryHelper(text3, RegistryHelper.RegistryHive.LocalMachine);
			string text4 = null;
			string text5 = null;
			string text6 = null;
			int num = -1;
			string text7 = null;
			int num2 = -1;
			try
			{
				text4 = "ResourceType";
				Tracer.TraceLogInfo("Trying to find value {0} under registry {1}", text4, registryHelper2.HiveAndKey);
				text5 = registryHelper2.GetStringValue(text4, allowEmpty: false);
				text4 = "ResourceName";
				Tracer.TraceLogInfo("Trying to find value {0} under registry {1}", text4, registryHelper2.HiveAndKey);
				text6 = registryHelper2.GetStringValue(text4, allowEmpty: false);
				text4 = "SecurityGroup";
				Tracer.TraceLogInfo("Trying to find value {0} under registry {1}", text4, registryHelper2.HiveAndKey);
				num = (int)registryHelper2.GetValue(text4, typeof(int));
				text4 = "Permissions";
				Tracer.TraceLogInfo("Trying to find value {0} under registry {1}", text4, registryHelper2.HiveAndKey);
				text7 = registryHelper2.GetStringValue(text4, allowEmpty: false);
				text4 = "SingleBoxOnly";
				Tracer.TraceLogInfo("Trying to find value {0} under registry {1}", text4, registryHelper2.HiveAndKey);
				num2 = (registryHelper2.Exists(text4) ? ((int)registryHelper2.GetValue(text4, typeof(int))) : 0);
			}
			catch (FileNotFoundException ex3)
			{
				Tracer.DebugAssert("Unable to find the registry name {0} in {1}", text4, registryHelper2.HiveAndKey);
				Tracer.TraceException(ex3);
				string strMessage = SPResource.GetString("RegistryEntryFailedToAccess", text4, registryHelper2.HiveAndKey);
				throw new SPException(strMessage, ex3);
			}
			catch (InvalidCastException ex4)
			{
				Tracer.DebugAssert("The value for the registry name {0} in {1} is not the expected type", text4, registryHelper2.HiveAndKey);
				Tracer.TraceException(ex4);
				string strMessage2 = SPResource.GetString("RegistryEntryFailedToAccess", text4, registryHelper2.HiveAndKey);
				throw new SPException(strMessage2, ex4);
			}
			catch (InvalidDataException ex5)
			{
				Tracer.DebugAssert("The value for the registry name {0} in {1} is Empty", text4, registryHelper2.HiveAndKey);
				Tracer.TraceException(ex5);
				string strMessage3 = SPResource.GetString("RegistryEntryFailedToAccess", text4, registryHelper2.HiveAndKey);
				throw new SPException(strMessage3, ex5);
			}
			if (num2 == 0 || isSingleBox)
			{
				Tracer.TraceLogInfo("Securing resource [{0}] of type [{1}] with permissions [{2}] for local group [{3}]", text6, text5, text7, num);
				SPResourceAccess sPResourceAccess = new SPResourceAccess(text5, text6, num, text7);
				sPResourceAccess.Secure();
				progressUpdateEvent?.Invoke(sPResourceAccess, new SPResourceAccessUpdateArgs(text6, text5, sPResourceAccess.SecurityGroupString, sPResourceAccess.PermissionsString));
			}
		}
	}
}
