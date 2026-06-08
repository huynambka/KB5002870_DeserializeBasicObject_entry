using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.AccessControl;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Win32;
using Microsoft.Win32;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200099E RID: 2462
	internal class SPResourceAccess
	{
		// Token: 0x060065DF RID: 26079 RVA: 0x003017A0 File Offset: 0x002FF9A0
		internal SPResourceAccess(string resourceType, string resourceName, int securityGroup, string permissions)
		{
			this.ValidateResourceType(resourceType);
			this.ValidateResourceName(resourceName);
			this.ValidateSecurityGroup(securityGroup);
			this.ValidatePermissions(permissions);
		}

		// Token: 0x060065E0 RID: 26080 RVA: 0x003017D0 File Offset: 0x002FF9D0
		private static string LookUpGroups(SPResourceAccess.ResourceSecurityGroup securityGroup)
		{
			SPResourceAccess.Tracer.TraceLogInfo("The securityGroup value is {0}", new object[] { securityGroup });
			string text;
			switch (securityGroup)
			{
			case SPResourceAccess.ResourceSecurityGroup.WSS_WPG:
				text = SPResourceAccess.SecurityGroups[(int)securityGroup];
				break;
			case SPResourceAccess.ResourceSecurityGroup.WSS_ADMIN_WPG:
				text = SPResourceAccess.SecurityGroups[(int)securityGroup];
				break;
			case SPResourceAccess.ResourceSecurityGroup.LOCAL_SERVICE:
				text = SPAdvApi32.LookupAccountByWellKnownSidType(SPAdvApi32.WELL_KNOWN_SID_TYPE.WinLocalServiceSid);
				break;
			case SPResourceAccess.ResourceSecurityGroup.NETWORK_SERVICE:
				text = SPAdvApi32.LookupAccountByWellKnownSidType(SPAdvApi32.WELL_KNOWN_SID_TYPE.WinNetworkServiceSid);
				break;
			case SPResourceAccess.ResourceSecurityGroup.LOCAL_SYSTEM:
				text = SPAdvApi32.LookupAccountByWellKnownSidType(SPAdvApi32.WELL_KNOWN_SID_TYPE.WinLocalSystemSid);
				break;
			case SPResourceAccess.ResourceSecurityGroup.USERS:
				text = SPAdvApi32.LookupAccountByWellKnownSidType(SPAdvApi32.WELL_KNOWN_SID_TYPE.WinBuiltinUsersSid);
				break;
			case SPResourceAccess.ResourceSecurityGroup.RESTRICTED:
				text = SPAdvApi32.LookupAccountByWellKnownSidType(SPAdvApi32.WELL_KNOWN_SID_TYPE.WinRestrictedCodeSid);
				break;
			default:
				throw new ArgumentException(SPResource.GetString("ArgumentException", new object[] { securityGroup.ToString() }));
			}
			return text;
		}

		// Token: 0x17001CE4 RID: 7396
		// (get) Token: 0x060065E1 RID: 26081 RVA: 0x0030188D File Offset: 0x002FFA8D
		internal string SecurityGroupString
		{
			get
			{
				return SPResourceAccess.SecurityGroups[(int)this.securityGroup];
			}
		}

		// Token: 0x17001CE5 RID: 7397
		// (get) Token: 0x060065E2 RID: 26082 RVA: 0x0030189B File Offset: 0x002FFA9B
		internal string PermissionsString
		{
			get
			{
				return this.permissionsString;
			}
		}

		// Token: 0x060065E3 RID: 26083 RVA: 0x003018A3 File Offset: 0x002FFAA3
		internal void Secure()
		{
			if (this.resourceType == SPResourceAccess.ResourceType.File)
			{
				this.SetFileAccessRule();
				return;
			}
			if (this.resourceType == SPResourceAccess.ResourceType.Directory)
			{
				this.SetDirectoryAccessRule();
				return;
			}
			if (this.resourceType == SPResourceAccess.ResourceType.RegistryKey)
			{
				this.SetRegistryAccessRule();
			}
		}

		// Token: 0x060065E4 RID: 26084 RVA: 0x003018D4 File Offset: 0x002FFAD4
		private void ValidateResourceType(string type)
		{
			if (string.IsNullOrEmpty(type))
			{
				SPResourceAccess.Tracer.DebugAssert("The specified resource type is null or empty", new object[0]);
				throw new ArgumentNullException(SPResource.GetString("ResourceTypeNullOrEmpty", new object[0]));
			}
			if (type != null)
			{
				if (type == "File")
				{
					this.resourceType = SPResourceAccess.ResourceType.File;
					return;
				}
				if (type == "Directory")
				{
					this.resourceType = SPResourceAccess.ResourceType.Directory;
					return;
				}
				if (type == "RegKey")
				{
					this.resourceType = SPResourceAccess.ResourceType.RegistryKey;
					return;
				}
			}
			SPResourceAccess.Tracer.DebugAssert("The specified resource type {0} is invalid", new object[] { type });
			throw new ArgumentException(SPResource.GetString("ResourceTypeInvalid", new object[] { type }));
		}

		// Token: 0x060065E5 RID: 26085 RVA: 0x00301988 File Offset: 0x002FFB88
		private void ValidateResourceName(string name)
		{
			if (string.IsNullOrEmpty(name))
			{
				SPResourceAccess.Tracer.DebugAssert("The specified resource name is null or empty", new object[0]);
				throw new ArgumentNullException(SPResource.GetString("ResourceNameNullOrEmpty", new object[0]));
			}
			if (this.resourceType == SPResourceAccess.ResourceType.File)
			{
				FileInfo fileInfo;
				try
				{
					fileInfo = new FileInfo(name);
				}
				catch (PathTooLongException ex)
				{
					SPResourceAccess.Tracer.DebugAssert("The specified file name '{0}' is too long", new object[] { name });
					throw new ArgumentException(SPResource.GetString("ArgumentException", new object[] { "name" }), ex);
				}
				if (!fileInfo.Exists)
				{
					SPResourceAccess.Tracer.DebugAssert("The specified file '{0}' does not exist", new object[] { name });
					throw new ArgumentException(SPResource.GetString("ResourceAccessNonexistentResource", new object[] { name }));
				}
				this.pathName = name;
				return;
			}
			else
			{
				if (this.resourceType != SPResourceAccess.ResourceType.Directory)
				{
					if (this.resourceType == SPResourceAccess.ResourceType.RegistryKey)
					{
						this.ValidateAndRetrieveRegistryKeyFromString(name);
					}
					return;
				}
				DirectoryInfo directoryInfo;
				try
				{
					directoryInfo = new DirectoryInfo(name);
				}
				catch (PathTooLongException ex2)
				{
					SPResourceAccess.Tracer.DebugAssert("The specified directory name '{0}' is too long", new object[] { name });
					throw new ArgumentException(SPResource.GetString("ArgumentException", new object[] { "name" }), ex2);
				}
				if (!directoryInfo.Exists)
				{
					SPResourceAccess.Tracer.DebugAssert("The specified directory '{0}' does not exist", new object[] { name });
					throw new ArgumentException(SPResource.GetString("ResourceAccessNonexistentResource", new object[] { name }));
				}
				this.pathName = name;
				return;
			}
		}

		// Token: 0x060065E6 RID: 26086 RVA: 0x00301B24 File Offset: 0x002FFD24
		private void ValidateSecurityGroup(int secGroup)
		{
			if (0 > secGroup || 6 < secGroup)
			{
				SPResourceAccess.Tracer.DebugAssert("The specified security group '{0}' is not valid", new object[] { secGroup });
				throw new ArgumentException(SPResource.GetString("SecurityGroupInvalid", new object[] { secGroup }));
			}
			this.securityGroup = (SPResourceAccess.ResourceSecurityGroup)secGroup;
		}

		// Token: 0x060065E7 RID: 26087 RVA: 0x00301B7C File Offset: 0x002FFD7C
		private void ValidatePermissions(string perms)
		{
			if (string.IsNullOrEmpty(perms))
			{
				SPResourceAccess.Tracer.DebugAssert("The specified permissions are null or empty", new object[0]);
				throw new ArgumentNullException(SPResource.GetString("PermissionsNullOrEmpty", new object[0]));
			}
			string[] array = perms.Split(new string[] { "," }, StringSplitOptions.RemoveEmptyEntries);
			SPResourceAccess.Tracer.TraceLogInfo("Found {0} permissions in the input permissions {1}", new object[] { array.Length, perms });
			string text = string.Empty;
			bool flag = true;
			StringBuilder stringBuilder = new StringBuilder();
			string[] array2 = array;
			int i = 0;
			while (i < array2.Length)
			{
				string text2 = array2[i];
				SPResourceAccess.Tracer.TraceLogInfo("Processing permission {0}", new object[] { text2 });
				string text3;
				if ((text3 = text2.ToUpperInvariant().Trim()) != null)
				{
					if (!(text3 == "R"))
					{
						if (!(text3 == "W"))
						{
							if (!(text3 == "E"))
							{
								if (!(text3 == "D"))
								{
									if (!(text3 == "FC"))
									{
										goto IL_0205;
									}
									this.permissions |= SPResourceAccess.ResourcePermission.FullControl;
									stringBuilder.Append(text);
									stringBuilder.Append(SPResource.GetString("SecureResourceFullControlPermissions", new object[0]));
								}
								else
								{
									this.permissions |= SPResourceAccess.ResourcePermission.ChangePermissions;
									stringBuilder.Append(text);
									stringBuilder.Append(SPResource.GetString("SecureResourceChangePermissionsPermissions", new object[0]));
								}
							}
							else
							{
								this.permissions |= SPResourceAccess.ResourcePermission.Execute;
								stringBuilder.Append(text);
								stringBuilder.Append(SPResource.GetString("SecureResourceExecutePermissions", new object[0]));
							}
						}
						else
						{
							this.permissions |= SPResourceAccess.ResourcePermission.Write;
							stringBuilder.Append(text);
							stringBuilder.Append(SPResource.GetString("SecureResourceWritePermissions", new object[0]));
						}
					}
					else
					{
						this.permissions |= SPResourceAccess.ResourcePermission.Read;
						stringBuilder.Append(text);
						stringBuilder.Append(SPResource.GetString("SecureResourceReadPermissions", new object[0]));
					}
					if (flag)
					{
						text = SPResource.GetString("PermissionsSeparator", new object[0]);
						flag = false;
					}
					i++;
					continue;
				}
				IL_0205:
				SPResourceAccess.Tracer.DebugAssert("The specified permissions {0} are invalid", new object[] { perms });
				throw new ArgumentException(SPResource.GetString("PermissionsInvalid", new object[] { perms }));
			}
			this.permissionsString = stringBuilder.ToString();
		}

		// Token: 0x060065E8 RID: 26088 RVA: 0x00301DFC File Offset: 0x002FFFFC
		private void ValidateAndRetrieveRegistryKeyFromString(string registryKeyName)
		{
			if (string.IsNullOrEmpty(registryKeyName))
			{
				SPResourceAccess.Tracer.DebugAssert("The specified resource name is null or empty", new object[0]);
				throw new ArgumentNullException(SPResource.GetString("ResourceNameNullOrEmpty", new object[0]));
			}
			int num = registryKeyName.IndexOf('\\');
			if (0 >= num)
			{
				SPResourceAccess.Tracer.DebugAssert("Cannot find \\ in the registry key name {0}", new object[] { registryKeyName });
				throw new ArgumentException(SPResource.GetString("ResourceNameInvalid", new object[] { registryKeyName }));
			}
			if (registryKeyName.Length == num + 1)
			{
				SPResourceAccess.Tracer.DebugAssert("\\ is the last character in the registry key name {0}", new object[] { registryKeyName });
				throw new ArgumentException(SPResource.GetString("ResourceNameInvalid", new object[] { registryKeyName }));
			}
			string text = registryKeyName.Substring(0, num);
			SPResourceAccess.Tracer.TraceLogInfo("The registry root of the registry to be secured is {0}", new object[] { text });
			string text2;
			if ((text2 = text) != null)
			{
				if (<PrivateImplementationDetails>{9F70301D-3870-4DC8-9087-EB73B3C71230}.$$method0x60064af-1 == null)
				{
					<PrivateImplementationDetails>{9F70301D-3870-4DC8-9087-EB73B3C71230}.$$method0x60064af-1 = new Dictionary<string, int>(6)
					{
						{ "HKEY_CLASSES_ROOT", 0 },
						{ "HKEY_CURRENT_CONFIG", 1 },
						{ "HKEY_CURRENT_USER", 2 },
						{ "HKEY_LOCAL_MACHINE", 3 },
						{ "HKEY_PERFORMANCE_DATA", 4 },
						{ "HKEY_USERS", 5 }
					};
				}
				int num2;
				if (<PrivateImplementationDetails>{9F70301D-3870-4DC8-9087-EB73B3C71230}.$$method0x60064af-1.TryGetValue(text2, out num2))
				{
					switch (num2)
					{
					case 0:
						this.rootRegistryKey = Registry.ClassesRoot;
						break;
					case 1:
						this.rootRegistryKey = Registry.CurrentConfig;
						break;
					case 2:
						this.rootRegistryKey = Registry.CurrentUser;
						break;
					case 3:
						this.rootRegistryKey = Registry.LocalMachine;
						break;
					case 4:
						this.rootRegistryKey = Registry.PerformanceData;
						break;
					case 5:
						this.rootRegistryKey = Registry.Users;
						break;
					default:
						goto IL_01BD;
					}
					this.pathName = registryKeyName.Substring(num + 1);
					SPResourceAccess.Tracer.TraceLogInfo("The name of the registry to be secured is {0}", new object[] { this.pathName });
					if (string.IsNullOrEmpty(this.pathName))
					{
						SPResourceAccess.Tracer.DebugAssert("The registry name {0} is invalid", new object[] { registryKeyName });
						throw new ArgumentException(SPResource.GetString("ResourceNameInvalid", new object[] { registryKeyName }));
					}
					using (RegistryKey registryKey = this.rootRegistryKey.OpenSubKey(this.pathName, RegistryKeyPermissionCheck.ReadWriteSubTree))
					{
						if (registryKey == null)
						{
							SPResourceAccess.Tracer.DebugAssert("The specified registry '{0}' does not exist", new object[] { registryKeyName });
							throw new ArgumentException(SPResource.GetString("ResourceAccessNonexistentResource", new object[] { registryKeyName }));
						}
					}
					return;
				}
			}
			IL_01BD:
			SPResourceAccess.Tracer.DebugAssert("The registry root {0} is unknown", new object[] { text });
			throw new ArgumentException(SPResource.GetString("RegistryRootInvalid", new object[] { text, registryKeyName }));
		}

		// Token: 0x060065E9 RID: 26089 RVA: 0x003020E0 File Offset: 0x003002E0
		private void SetFileAccessRule()
		{
			FileInfo fileInfo = new FileInfo(this.pathName);
			FileSecurity fileSecurity = fileInfo.GetAccessControl();
			FileSystemRights fileSystemRights = this.RetrieveFileSystemRightsFromResourceAccessPermissions(false);
			if (!fileSecurity.AreAccessRulesCanonical)
			{
				fileSecurity = SPProvisioningAssistant.CreateDuplicateAcl<FileSecurity>(fileSecurity);
			}
			fileSecurity.AddAccessRule(new FileSystemAccessRule(SPResourceAccess.LookUpGroups(this.securityGroup), fileSystemRights, InheritanceFlags.None, PropagationFlags.None, AccessControlType.Allow));
			SPResourceAccess.Tracer.TraceLogInfo("Securing file [{0}] by granting [{1}] permissions to [{2}]", new object[]
			{
				this.pathName,
				fileSystemRights,
				SPResourceAccess.LookUpGroups(this.securityGroup)
			});
			fileInfo.SetAccessControl(fileSecurity);
		}

		// Token: 0x060065EA RID: 26090 RVA: 0x0030216C File Offset: 0x0030036C
		private void SetDirectoryAccessRule()
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(this.pathName);
			DirectorySecurity directorySecurity = directoryInfo.GetAccessControl();
			FileSystemRights fileSystemRights = this.RetrieveFileSystemRightsFromResourceAccessPermissions(true);
			if (!directorySecurity.AreAccessRulesCanonical)
			{
				directorySecurity = SPProvisioningAssistant.CreateDuplicateAcl<DirectorySecurity>(directorySecurity);
			}
			directorySecurity.AddAccessRule(new FileSystemAccessRule(SPResourceAccess.LookUpGroups(this.securityGroup), fileSystemRights, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
			SPResourceAccess.Tracer.TraceLogInfo("Securing directory [{0}] by granting [{1}] permissions to [{2}]", new object[]
			{
				this.pathName,
				fileSystemRights,
				SPResourceAccess.LookUpGroups(this.securityGroup)
			});
			directoryInfo.SetAccessControl(directorySecurity);
		}

		// Token: 0x060065EB RID: 26091 RVA: 0x003021F8 File Offset: 0x003003F8
		private void SetRegistryAccessRule()
		{
			using (RegistryKey registryKey = this.rootRegistryKey.OpenSubKey(this.pathName, RegistryKeyPermissionCheck.ReadWriteSubTree))
			{
				RegistrySecurity registrySecurity = registryKey.GetAccessControl();
				RegistryRights registryRights = this.RetrieveRegistryRightsFromResourceAccessPermissions();
				if (!registrySecurity.AreAccessRulesCanonical)
				{
					registrySecurity = SPProvisioningAssistant.CreateDuplicateAcl<RegistrySecurity>(registrySecurity);
				}
				registrySecurity.AddAccessRule(new RegistryAccessRule(SPResourceAccess.LookUpGroups(this.securityGroup), registryRights, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
				SPResourceAccess.Tracer.TraceLogInfo("Securing registry [{0}] by granting [{1}] permissions to [{2}]", new object[]
				{
					registryKey.Name,
					registryRights,
					SPResourceAccess.LookUpGroups(this.securityGroup)
				});
				registryKey.SetAccessControl(registrySecurity);
			}
		}

		// Token: 0x060065EC RID: 26092 RVA: 0x003022A4 File Offset: 0x003004A4
		private FileSystemRights RetrieveFileSystemRightsFromResourceAccessPermissions(bool isDirectory)
		{
			FileSystemRights fileSystemRights = (FileSystemRights)0;
			if (SPResourceAccess.ResourcePermission.Read == (this.permissions & SPResourceAccess.ResourcePermission.Read))
			{
				fileSystemRights |= FileSystemRights.Read;
			}
			if (SPResourceAccess.ResourcePermission.Write == (this.permissions & SPResourceAccess.ResourcePermission.Write))
			{
				fileSystemRights |= FileSystemRights.WriteData | FileSystemRights.AppendData | FileSystemRights.WriteExtendedAttributes | FileSystemRights.WriteAttributes | FileSystemRights.Delete;
				if (isDirectory)
				{
					fileSystemRights |= FileSystemRights.DeleteSubdirectoriesAndFiles;
				}
			}
			if (SPResourceAccess.ResourcePermission.Execute == (this.permissions & SPResourceAccess.ResourcePermission.Execute))
			{
				fileSystemRights |= FileSystemRights.ExecuteFile;
			}
			if (SPResourceAccess.ResourcePermission.ChangePermissions == (this.permissions & SPResourceAccess.ResourcePermission.ChangePermissions))
			{
				fileSystemRights |= FileSystemRights.ChangePermissions;
			}
			if (SPResourceAccess.ResourcePermission.FullControl == (this.permissions & SPResourceAccess.ResourcePermission.FullControl))
			{
				fileSystemRights |= FileSystemRights.FullControl;
			}
			return fileSystemRights;
		}

		// Token: 0x060065ED RID: 26093 RVA: 0x0030231C File Offset: 0x0030051C
		private RegistryRights RetrieveRegistryRightsFromResourceAccessPermissions()
		{
			RegistryRights registryRights = (RegistryRights)0;
			if (SPResourceAccess.ResourcePermission.Read == (this.permissions & SPResourceAccess.ResourcePermission.Read))
			{
				registryRights |= RegistryRights.ExecuteKey;
			}
			if (SPResourceAccess.ResourcePermission.Write == (this.permissions & SPResourceAccess.ResourcePermission.Write))
			{
				registryRights |= RegistryRights.SetValue | RegistryRights.CreateSubKey | RegistryRights.Delete | RegistryRights.ReadPermissions;
			}
			if (SPResourceAccess.ResourcePermission.Execute == (this.permissions & SPResourceAccess.ResourcePermission.Execute))
			{
				registryRights |= RegistryRights.ExecuteKey;
			}
			if (SPResourceAccess.ResourcePermission.ChangePermissions == (this.permissions & SPResourceAccess.ResourcePermission.ChangePermissions))
			{
				registryRights |= RegistryRights.ChangePermissions;
			}
			if (SPResourceAccess.ResourcePermission.FullControl == (this.permissions & SPResourceAccess.ResourcePermission.FullControl))
			{
				registryRights |= RegistryRights.FullControl;
			}
			return registryRights;
		}

		// Token: 0x060065EE RID: 26094 RVA: 0x00302390 File Offset: 0x00300590
		internal static void SecureResources(bool isSingleBox, EventHandler<SPResourceAccessUpdateArgs> progressUpdateEvent)
		{
			string[] array = null;
			string text = "Software\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0\\WSS" + "\\" + "ResourcesToSecure";
			SPResourceAccess.Tracer.TraceLogInfo("Security registry key is {0}", new object[] { text });
			SPResourceAccess.RegistryHelper registryHelper = new SPResourceAccess.RegistryHelper(text, SPResourceAccess.RegistryHelper.RegistryHive.LocalMachine);
			SPResourceAccess.Tracer.TraceLogInfo("Trying to find registry key path {0} and its sub keys", new object[] { text });
			try
			{
				array = registryHelper.GetSubKeys();
			}
			catch (DirectoryNotFoundException)
			{
				SPResourceAccess.Tracer.TraceLogWarn("Failed to find the {0} registry key, so no resources are being secured on the current server", new object[] { text });
				throw;
			}
			catch (IndexOutOfRangeException)
			{
				SPResourceAccess.Tracer.TraceLogWarn("Did not find any resources under {0}, so no resources are being secured on the current server", new object[] { registryHelper.HiveAndKey });
				throw;
			}
			SPResourceAccess.Tracer.TraceLogInfo("Found {0} entries under {1}", new object[] { array.Length, registryHelper.HiveAndKey });
			foreach (string text2 in array)
			{
				string text3 = string.Concat(new string[] { "Software\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0\\WSS", "\\", "ResourcesToSecure", "\\", text2 });
				SPResourceAccess.Tracer.TraceLogInfo("Trying to find registry key path {0} and its values", new object[] { text3 });
				SPResourceAccess.RegistryHelper registryHelper2 = new SPResourceAccess.RegistryHelper(text3, SPResourceAccess.RegistryHelper.RegistryHive.LocalMachine);
				string text4 = null;
				string text5 = null;
				string text6 = null;
				int num = -1;
				string text7 = null;
				int num2 = -1;
				try
				{
					text4 = "ResourceType";
					SPResourceAccess.Tracer.TraceLogInfo("Trying to find value {0} under registry {1}", new object[] { text4, registryHelper2.HiveAndKey });
					text5 = registryHelper2.GetStringValue(text4, false);
					text4 = "ResourceName";
					SPResourceAccess.Tracer.TraceLogInfo("Trying to find value {0} under registry {1}", new object[] { text4, registryHelper2.HiveAndKey });
					text6 = registryHelper2.GetStringValue(text4, false);
					text4 = "SecurityGroup";
					SPResourceAccess.Tracer.TraceLogInfo("Trying to find value {0} under registry {1}", new object[] { text4, registryHelper2.HiveAndKey });
					num = (int)registryHelper2.GetValue(text4, typeof(int));
					text4 = "Permissions";
					SPResourceAccess.Tracer.TraceLogInfo("Trying to find value {0} under registry {1}", new object[] { text4, registryHelper2.HiveAndKey });
					text7 = registryHelper2.GetStringValue(text4, false);
					text4 = "SingleBoxOnly";
					SPResourceAccess.Tracer.TraceLogInfo("Trying to find value {0} under registry {1}", new object[] { text4, registryHelper2.HiveAndKey });
					if (registryHelper2.Exists(text4))
					{
						num2 = (int)registryHelper2.GetValue(text4, typeof(int));
					}
					else
					{
						num2 = 0;
					}
				}
				catch (FileNotFoundException ex)
				{
					SPResourceAccess.Tracer.DebugAssert("Unable to find the registry name {0} in {1}", new object[] { text4, registryHelper2.HiveAndKey });
					SPResourceAccess.Tracer.TraceException(ex);
					string @string = SPResource.GetString("RegistryEntryFailedToAccess", new object[] { text4, registryHelper2.HiveAndKey });
					throw new SPException(@string, ex);
				}
				catch (InvalidCastException ex2)
				{
					SPResourceAccess.Tracer.DebugAssert("The value for the registry name {0} in {1} is not the expected type", new object[] { text4, registryHelper2.HiveAndKey });
					SPResourceAccess.Tracer.TraceException(ex2);
					string string2 = SPResource.GetString("RegistryEntryFailedToAccess", new object[] { text4, registryHelper2.HiveAndKey });
					throw new SPException(string2, ex2);
				}
				catch (InvalidDataException ex3)
				{
					SPResourceAccess.Tracer.DebugAssert("The value for the registry name {0} in {1} is Empty", new object[] { text4, registryHelper2.HiveAndKey });
					SPResourceAccess.Tracer.TraceException(ex3);
					string string3 = SPResource.GetString("RegistryEntryFailedToAccess", new object[] { text4, registryHelper2.HiveAndKey });
					throw new SPException(string3, ex3);
				}
				if (num2 == 0 || isSingleBox)
				{
					SPResourceAccess.Tracer.TraceLogInfo("Securing resource [{0}] of type [{1}] with permissions [{2}] for local group [{3}]", new object[] { text6, text5, text7, num });
					SPResourceAccess spresourceAccess = new SPResourceAccess(text5, text6, num, text7);
					spresourceAccess.Secure();
					if (progressUpdateEvent != null)
					{
						progressUpdateEvent(spresourceAccess, new SPResourceAccessUpdateArgs(text6, text5, spresourceAccess.SecurityGroupString, spresourceAccess.PermissionsString));
					}
				}
			}
		}

		// Token: 0x04003CB0 RID: 15536
		private const string File = "File";

		// Token: 0x04003CB1 RID: 15537
		private const string Directory = "Directory";

		// Token: 0x04003CB2 RID: 15538
		private const string RegistryKey = "RegKey";

		// Token: 0x04003CB3 RID: 15539
		private const string LocalService = "LocalService";

		// Token: 0x04003CB4 RID: 15540
		private const string NetworkService = "NetworkService";

		// Token: 0x04003CB5 RID: 15541
		private const string LocalSystem = "LocalSystem";

		// Token: 0x04003CB6 RID: 15542
		private const string Users = "Users";

		// Token: 0x04003CB7 RID: 15543
		private const string Restricted = "RESTRICTED";

		// Token: 0x04003CB8 RID: 15544
		private const int MaxResourceSecurityGroup = 6;

		// Token: 0x04003CB9 RID: 15545
		private static readonly string[] SecurityGroups = new string[]
		{
			SPConstants.WorkerProcessGroupName,
			SPConstants.AdminWorkerProcessGroupName,
			"LocalService",
			"NetworkService",
			"LocalSystem",
			"Users",
			"RESTRICTED"
		};

		// Token: 0x04003CBA RID: 15546
		private SPResourceAccess.ResourceType resourceType;

		// Token: 0x04003CBB RID: 15547
		private SPResourceAccess.ResourceSecurityGroup securityGroup;

		// Token: 0x04003CBC RID: 15548
		private SPResourceAccess.ResourcePermission permissions;

		// Token: 0x04003CBD RID: 15549
		private string permissionsString = string.Empty;

		// Token: 0x04003CBE RID: 15550
		private string pathName;

		// Token: 0x04003CBF RID: 15551
		private RegistryKey rootRegistryKey;

		// Token: 0x0200099F RID: 2463
		private enum ResourceType
		{
			// Token: 0x04003CC1 RID: 15553
			File,
			// Token: 0x04003CC2 RID: 15554
			Directory,
			// Token: 0x04003CC3 RID: 15555
			RegistryKey
		}

		// Token: 0x020009A0 RID: 2464
		private enum ResourcePermission
		{
			// Token: 0x04003CC5 RID: 15557
			Read = 1,
			// Token: 0x04003CC6 RID: 15558
			Write,
			// Token: 0x04003CC7 RID: 15559
			Execute = 4,
			// Token: 0x04003CC8 RID: 15560
			ChangePermissions = 8,
			// Token: 0x04003CC9 RID: 15561
			FullControl = 16
		}

		// Token: 0x020009A1 RID: 2465
		private enum ResourceSecurityGroup
		{
			// Token: 0x04003CCB RID: 15563
			WSS_WPG,
			// Token: 0x04003CCC RID: 15564
			WSS_ADMIN_WPG,
			// Token: 0x04003CCD RID: 15565
			LOCAL_SERVICE,
			// Token: 0x04003CCE RID: 15566
			NETWORK_SERVICE,
			// Token: 0x04003CCF RID: 15567
			LOCAL_SYSTEM,
			// Token: 0x04003CD0 RID: 15568
			USERS,
			// Token: 0x04003CD1 RID: 15569
			RESTRICTED
		}

		// Token: 0x020009A2 RID: 2466
		private static class Tracer
		{
			// Token: 0x060065F0 RID: 26096 RVA: 0x00302898 File Offset: 0x00300A98
			public static void DebugAssert(string trace, params object[] args)
			{
				string text = trace;
				if (args != null)
				{
					text = string.Format(CultureInfo.InvariantCulture, trace, args);
				}
				ULS.SendTraceTag(1635202152U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, text);
			}

			// Token: 0x060065F1 RID: 26097 RVA: 0x003028C9 File Offset: 0x00300AC9
			public static void TraceException(Exception e)
			{
				ULS.SendTraceTag(1635202153U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, e.ToString());
			}

			// Token: 0x060065F2 RID: 26098 RVA: 0x003028E2 File Offset: 0x00300AE2
			public static void TraceLogError(string trace, params object[] args)
			{
				ULS.SendTraceTag(1635202154U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, trace, args);
			}

			// Token: 0x060065F3 RID: 26099 RVA: 0x003028F7 File Offset: 0x00300AF7
			public static void TraceLogWarn(string trace, params object[] args)
			{
				ULS.SendTraceTag(1635202155U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, trace, args);
			}

			// Token: 0x060065F4 RID: 26100 RVA: 0x0030290C File Offset: 0x00300B0C
			public static void TraceLogInfo(string trace, params object[] args)
			{
				ULS.SendTraceTag(1635202156U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, trace, args);
			}
		}

		// Token: 0x020009A3 RID: 2467
		private class RegistryHelper
		{
			// Token: 0x060065F5 RID: 26101 RVA: 0x00302924 File Offset: 0x00300B24
			public RegistryHelper(string key, SPResourceAccess.RegistryHelper.RegistryHive hive)
			{
				if (key == null || key.Length == 0)
				{
					SPResourceAccess.Tracer.DebugAssert("Must have a key parameter", new object[0]);
					throw new ArgumentNullException("key");
				}
				switch (hive)
				{
				case SPResourceAccess.RegistryHelper.RegistryHive.ClassesRoot:
					this.registryHive = Registry.ClassesRoot;
					break;
				case SPResourceAccess.RegistryHelper.RegistryHive.CurrentConfig:
					this.registryHive = Registry.CurrentConfig;
					break;
				case SPResourceAccess.RegistryHelper.RegistryHive.CurrentUser:
					this.registryHive = Registry.CurrentUser;
					break;
				case SPResourceAccess.RegistryHelper.RegistryHive.LocalMachine:
					this.registryHive = Registry.LocalMachine;
					break;
				case SPResourceAccess.RegistryHelper.RegistryHive.Users:
					this.registryHive = Registry.Users;
					break;
				default:
					SPResourceAccess.Tracer.DebugAssert("A hive of {0} is unknown", new object[] { hive });
					throw new ArgumentException(SPResource.GetString("ArgumentException", new object[] { hive }));
				}
				this.hive = hive;
				this.key = key;
				this.hiveAndKey = this.registryHive.Name + "\\" + key;
				SPResourceAccess.Tracer.TraceLogInfo("The RegistryHelper has the key name as {0} and the registry hive as {1}", new object[] { this.key, this.hive });
			}

			// Token: 0x17001CE6 RID: 7398
			// (get) Token: 0x060065F6 RID: 26102 RVA: 0x00302A52 File Offset: 0x00300C52
			public string HiveAndKey
			{
				get
				{
					return this.hiveAndKey;
				}
			}

			// Token: 0x060065F7 RID: 26103 RVA: 0x00302A5C File Offset: 0x00300C5C
			public string[] GetSubKeys()
			{
				string[] array = null;
				SPResourceAccess.Tracer.TraceLogInfo("Trying to open registry hive {0}, key {1}", new object[] { this.hive, this.key });
				using (RegistryKey registryKey = this.registryHive.OpenSubKey(this.key))
				{
					if (registryKey == null)
					{
						SPResourceAccess.Tracer.TraceLogError("Failed to find registry hive {0}, key {1}", new object[] { this.hive, this.key });
						throw new DirectoryNotFoundException();
					}
					if (registryKey.SubKeyCount == 0)
					{
						SPResourceAccess.Tracer.TraceLogWarn("Found registry key {0}, but the SubKeyCount is zero", new object[] { registryKey.Name });
						throw new IndexOutOfRangeException();
					}
					SPResourceAccess.Tracer.TraceLogInfo("Found registry key {0}, and a SubKeyCount of {1}", new object[]
					{
						registryKey.Name,
						registryKey.SubKeyCount.ToString(CultureInfo.InvariantCulture)
					});
					array = registryKey.GetSubKeyNames();
					if (array == null || array.Length == 0)
					{
						SPResourceAccess.Tracer.DebugAssert("The count for keys under {0} is {1}, but GetSubKeyNames returned an empty array?", new object[]
						{
							registryKey.Name,
							registryKey.SubKeyCount.ToString(CultureInfo.InvariantCulture)
						});
						throw new IndexOutOfRangeException();
					}
				}
				return array;
			}

			// Token: 0x060065F8 RID: 26104 RVA: 0x00302BA4 File Offset: 0x00300DA4
			public bool Exists(string name)
			{
				bool flag;
				using (RegistryKey registryKey = this.registryHive.OpenSubKey(this.key))
				{
					if (registryKey == null)
					{
						throw new DirectoryNotFoundException();
					}
					if (registryKey.GetValue(name) == null)
					{
						flag = false;
					}
					else
					{
						flag = true;
					}
				}
				return flag;
			}

			// Token: 0x060065F9 RID: 26105 RVA: 0x00302BFC File Offset: 0x00300DFC
			public object GetValue(string name, Type type)
			{
				object obj = null;
				using (RegistryKey registryKey = this.registryHive.OpenSubKey(this.key))
				{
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
				}
				return obj;
			}

			// Token: 0x060065FA RID: 26106 RVA: 0x00302C68 File Offset: 0x00300E68
			public string GetStringValue(string name, bool allowEmpty)
			{
				string text = (string)this.GetValue(name, typeof(string));
				if (!allowEmpty && text.Length == 0)
				{
					throw new InvalidDataException();
				}
				return text;
			}

			// Token: 0x04003CD2 RID: 15570
			private RegistryKey registryHive;

			// Token: 0x04003CD3 RID: 15571
			private SPResourceAccess.RegistryHelper.RegistryHive hive = SPResourceAccess.RegistryHelper.RegistryHive.LocalMachine;

			// Token: 0x04003CD4 RID: 15572
			private string key;

			// Token: 0x04003CD5 RID: 15573
			private string hiveAndKey;

			// Token: 0x020009A4 RID: 2468
			public enum RegistryHive
			{
				// Token: 0x04003CD7 RID: 15575
				ClassesRoot,
				// Token: 0x04003CD8 RID: 15576
				CurrentConfig,
				// Token: 0x04003CD9 RID: 15577
				CurrentUser,
				// Token: 0x04003CDA RID: 15578
				LocalMachine,
				// Token: 0x04003CDB RID: 15579
				Users
			}
		}
	}
}
