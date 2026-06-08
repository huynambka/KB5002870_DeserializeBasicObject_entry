using System;
using System.Globalization;
using System.Security;
using System.Security.Permissions;
using System.Security.Principal;
using System.ServiceModel;
using System.Text;
using System.Threading;
using System.Web;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.IdentityModel.Claims;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Utilities.Win32;
using Microsoft.Win32;

namespace Microsoft.SharePoint.BusinessData.Runtime
{
	// Token: 0x0200372D RID: 14125
	internal class UserContextFilter : SystemFilter
	{
		// Token: 0x06020AB9 RID: 133817 RVA: 0x00B585C0 File Offset: 0x00B567C0
		public UserContextFilter(IFilterDescriptor fd)
			: base(fd)
		{
			if (base.FilterValuesTDCount != 1)
			{
				throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_UserContextFilter_cs0"), new object[]
				{
					base.FilterDescriptor.Id,
					base.FilterValuesTDCount
				}), base.FilterDescriptor, "TypeDescriptors", ExceptionHelper.Instance);
			}
			INamedPropertyDictionary properties = base.FilterDescriptor.GetProperties();
			object obj;
			if (properties.TryGetValue("UserContextType", out obj))
			{
				string text = obj as string;
				if (!string.IsNullOrEmpty(text))
				{
					try
					{
						this.contextType = (UserContextFilter.ContextType)Enum.Parse(typeof(UserContextFilter.ContextType), text);
					}
					catch (ArgumentException)
					{
						throw new InvalidMetadataPropertyException("UserContextType", base.FilterDescriptor.Name, typeof(IFilterDescriptor), ExceptionHelper.Instance);
					}
				}
			}
			this.userContextTypeDescriptor = base.FilterDescriptor.GetTypeDescriptors()[0];
			Type dotNetType = this.userContextTypeDescriptor.GetParameter().TypeReflector.GetDotNetType(this.userContextTypeDescriptor);
			if (!dotNetType.Equals(typeof(string)))
			{
				throw new InvalidMetadataObjectException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_UserContextFilter_cs1"), base.FilterDescriptor, "FilterType", ExceptionHelper.Instance);
			}
		}

		// Token: 0x06020ABA RID: 133818 RVA: 0x00B58738 File Offset: 0x00B56938
		internal override void SetValue()
		{
			string text = null;
			if (this.contextType == UserContextFilter.ContextType.MachineId)
			{
				if (UserContextFilter.storedMAC == null)
				{
					RegistryKey registryKey = null;
					object obj = null;
					UserContextFilter.registryPermission.Assert();
					try
					{
						registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Cryptography");
						if (registryKey != null)
						{
							obj = registryKey.GetValue("MachineGuid");
						}
					}
					catch (SecurityException)
					{
						throw new InvalidOperationException();
					}
					finally
					{
						if (registryKey != null)
						{
							registryKey.Close();
						}
						CodeAccessPermission.RevertAssert();
					}
					if (obj == null && IntPtr.Size == 4)
					{
						obj = UserContextFilter.ReadRegKey(RegistryBaseKeys.HKEY_LOCAL_MACHINE, "SOFTWARE\\Microsoft\\Cryptography", "MachineGUID");
					}
					if (obj != null)
					{
						string text2 = obj as string;
						if (!string.IsNullOrEmpty(text2))
						{
							byte[] array = new Guid(text2).ToByteArray();
							for (int i = 0; i < 16; i++)
							{
								array[i] ^= this.MachineGuidMask[i];
							}
							UserContextFilter.storedMAC = new Guid(array).ToString();
						}
					}
					if (UserContextFilter.storedMAC == null)
					{
						throw new InvalidOperationException();
					}
				}
				text = UserContextFilter.storedMAC;
			}
			else
			{
				IIdentity identity = Thread.CurrentPrincipal.Identity;
				if (identity != null && identity.IsAuthenticated)
				{
					WindowsIdentity windowsIdentity = identity as WindowsIdentity;
					if (windowsIdentity != null)
					{
						text = windowsIdentity.Name;
					}
					else if (identity is ClaimsIdentity)
					{
						string userIdentifierEncodedClaim = SPClaimProviderManager.Local.GetUserIdentifierEncodedClaim(identity);
						AccessControlEntryStruct accessControlEntryStruct = new AccessControlEntryStruct(userIdentifierEncodedClaim, null, null, 0UL);
						text = BdcAccessControlList.TranslateAceToFriendlyString(accessControlEntryStruct);
					}
				}
				if (text == null)
				{
					if (HttpContext.Current == null && ServiceSecurityContext.Current == null && identity is GenericIdentity)
					{
						UserContextFilter.securityPermission.Assert();
						try
						{
							text = WindowsIdentity.GetCurrent().Name;
							goto IL_0194;
						}
						finally
						{
							CodeAccessPermission.RevertAssert();
						}
					}
					text = "NT Authority\\Anonymous Logon";
				}
			}
			IL_0194:
			base[this.userContextTypeDescriptor] = text;
		}

		// Token: 0x06020ABB RID: 133819 RVA: 0x00B58910 File Offset: 0x00B56B10
		[SecurityPermission(SecurityAction.Assert, UnmanagedCode = true)]
		private static string ReadRegKey(UIntPtr rootKey, string keyPath, string valueName)
		{
			try
			{
				UIntPtr uintPtr;
				if (AdvApi.NativeMethods.RegOpenKeyEx(rootKey, keyPath, 0, (RegistryAccessRights)131353, out uintPtr) == Win32Error.ERROR_SUCCESS)
				{
					string text = null;
					try
					{
						int num = 1024;
						RegistryValueType registryValueType = RegistryValueType.REG_SZ;
						StringBuilder stringBuilder = new StringBuilder(num);
						if (AdvApi.NativeMethods.RegQueryValueEx(uintPtr, valueName, IntPtr.Zero, ref registryValueType, stringBuilder, ref num) == Win32Error.ERROR_SUCCESS)
						{
							text = stringBuilder.ToString();
						}
					}
					finally
					{
						AdvApi.NativeMethods.RegCloseKey(uintPtr);
					}
					return text;
				}
			}
			catch
			{
			}
			return null;
		}

		// Token: 0x0401AA14 RID: 109076
		private readonly byte[] MachineGuidMask = new byte[]
		{
			60, 247, 169, 207, 224, 136, 67, 26, 171, 18,
			154, 135, 15, 193, 115, 222
		};

		// Token: 0x0401AA15 RID: 109077
		private static SecurityPermission securityPermission = new SecurityPermission(SecurityPermissionFlag.ControlPrincipal);

		// Token: 0x0401AA16 RID: 109078
		private static RegistryPermission registryPermission = new RegistryPermission(RegistryPermissionAccess.Read, "HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\Cryptography");

		// Token: 0x0401AA17 RID: 109079
		private ITypeDescriptor userContextTypeDescriptor;

		// Token: 0x0401AA18 RID: 109080
		private UserContextFilter.ContextType contextType;

		// Token: 0x0401AA19 RID: 109081
		private static string storedMAC;

		// Token: 0x0200372E RID: 14126
		private enum ContextType
		{
			// Token: 0x0401AA1B RID: 109083
			QualifiedUserName,
			// Token: 0x0401AA1C RID: 109084
			MachineId
		}
	}
}
