using System;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;
using System.Security;
using Microsoft.Win32.SafeHandles;

namespace Microsoft.SharePoint.Win32
{
	// Token: 0x0200248F RID: 9359
	[SuppressUnmanagedCodeSecurity]
	internal sealed class SPNtDsApi32
	{
		// Token: 0x06016ED7 RID: 93911 RVA: 0x008BF181 File Offset: 0x008BD381
		private SPNtDsApi32()
		{
		}

		// Token: 0x06016ED8 RID: 93912 RVA: 0x008BF18C File Offset: 0x008BD38C
		internal static string TranslateUserName(string name, SPNtDsApi32.DS_NAME_FORMAT formatOffered, SPNtDsApi32.DS_NAME_FORMAT formatDesired)
		{
			if (string.IsNullOrEmpty(name))
			{
				return name;
			}
			string text = null;
			IntPtr intPtr = IntPtr.Zero;
			try
			{
				using (SPNtDsApi32.SafeDirectoryServiceHandle safeDirectoryServiceHandle = SPNtDsApi32.SafeDirectoryServiceHandle.Bind())
				{
					int num = SPNtDsApi32.UnsafeNativeMethods.DsCrackNames(safeDirectoryServiceHandle, SPNtDsApi32.DS_NAME_FLAGS.DS_NAME_NO_FLAGS, formatOffered, formatDesired, 1, new string[] { name }, out intPtr);
					if (num != 0)
					{
						throw new Win32Exception(num);
					}
					SPNtDsApi32.DS_NAME_RESULT ds_NAME_RESULT = (SPNtDsApi32.DS_NAME_RESULT)Marshal.PtrToStructure(intPtr, typeof(SPNtDsApi32.DS_NAME_RESULT));
					IntPtr intPtr2;
					SPNtDsApi32.DS_NAME_RESULT_ITEM ds_NAME_RESULT_ITEM;
					if (ds_NAME_RESULT.items == 1)
					{
						intPtr2 = ds_NAME_RESULT.pointerToItem;
						ds_NAME_RESULT_ITEM = (SPNtDsApi32.DS_NAME_RESULT_ITEM)Marshal.PtrToStructure(intPtr2, typeof(SPNtDsApi32.DS_NAME_RESULT_ITEM));
						if (SPNtDsApi32.DS_NAME_ERROR.DS_NAME_ERROR_DOMAIN_ONLY == ds_NAME_RESULT_ITEM.Status)
						{
							SPNetApi32.DomainControllerInfo domainControllerInfo = SPNetApi32.GetDomainControllerInfo(ds_NAME_RESULT_ITEM.Domain);
							if (!string.IsNullOrEmpty(domainControllerInfo.DomainControllerName) && !string.IsNullOrEmpty(domainControllerInfo.DomainName))
							{
								using (SPNtDsApi32.SafeDirectoryServiceHandle safeDirectoryServiceHandle2 = SPNtDsApi32.SafeDirectoryServiceHandle.Bind(domainControllerInfo.DomainControllerName, domainControllerInfo.DomainName))
								{
									num = SPNtDsApi32.UnsafeNativeMethods.DsCrackNames(safeDirectoryServiceHandle2, SPNtDsApi32.DS_NAME_FLAGS.DS_NAME_NO_FLAGS, formatOffered, formatDesired, 1, new string[] { name }, out intPtr);
								}
							}
						}
						if (num != 0)
						{
							throw new Win32Exception(num);
						}
					}
					if (IntPtr.Zero == intPtr)
					{
						throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "An unexpected error occurred while translating user name '{0}' to a Windows account name.", new object[] { name }));
					}
					ds_NAME_RESULT = (SPNtDsApi32.DS_NAME_RESULT)Marshal.PtrToStructure(intPtr, typeof(SPNtDsApi32.DS_NAME_RESULT));
					if (ds_NAME_RESULT.items != 1)
					{
						throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Name '{0}' could not translated to a Windows account name.", new object[] { name }));
					}
					intPtr2 = ds_NAME_RESULT.pointerToItem;
					ds_NAME_RESULT_ITEM = (SPNtDsApi32.DS_NAME_RESULT_ITEM)Marshal.PtrToStructure(intPtr2, typeof(SPNtDsApi32.DS_NAME_RESULT_ITEM));
					if (ds_NAME_RESULT_ITEM.Status != SPNtDsApi32.DS_NAME_ERROR.DS_NAME_NO_ERROR)
					{
						throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "An error occurred while translating user name '{0}' to a Windows account name. ({1})", new object[] { name, ds_NAME_RESULT_ITEM.Status }));
					}
					text = ds_NAME_RESULT_ITEM.Name;
				}
			}
			finally
			{
				if (intPtr != IntPtr.Zero)
				{
					SPNtDsApi32.UnsafeNativeMethods.DsFreeNameResult(intPtr);
					intPtr = IntPtr.Zero;
				}
			}
			return text;
		}

		// Token: 0x02002490 RID: 9360
		internal enum DS_NAME_FLAGS
		{
			// Token: 0x0400EBD1 RID: 60369
			DS_NAME_NO_FLAGS,
			// Token: 0x0400EBD2 RID: 60370
			DS_NAME_FLAG_SYNTACTICAL_ONLY,
			// Token: 0x0400EBD3 RID: 60371
			DS_NAME_FLAG_EVAL_AT_DC
		}

		// Token: 0x02002491 RID: 9361
		internal enum DS_NAME_ERROR
		{
			// Token: 0x0400EBD5 RID: 60373
			DS_NAME_NO_ERROR,
			// Token: 0x0400EBD6 RID: 60374
			DS_NAME_ERROR_RESOLVING,
			// Token: 0x0400EBD7 RID: 60375
			DS_NAME_ERROR_NOT_FOUND,
			// Token: 0x0400EBD8 RID: 60376
			DS_NAME_ERROR_NOT_UNIQUE,
			// Token: 0x0400EBD9 RID: 60377
			DS_NAME_ERROR_NO_MAPPING,
			// Token: 0x0400EBDA RID: 60378
			DS_NAME_ERROR_DOMAIN_ONLY,
			// Token: 0x0400EBDB RID: 60379
			DS_NAME_ERROR_NO_SYNTACTICAL_MAPPING
		}

		// Token: 0x02002492 RID: 9362
		internal enum DS_NAME_FORMAT : uint
		{
			// Token: 0x0400EBDD RID: 60381
			DS_UNKNOWN_NAME,
			// Token: 0x0400EBDE RID: 60382
			DS_FQDN_1779_NAME,
			// Token: 0x0400EBDF RID: 60383
			DS_NT4_ACCOUNT_NAME,
			// Token: 0x0400EBE0 RID: 60384
			DS_DISPLAY_NAME,
			// Token: 0x0400EBE1 RID: 60385
			DS_UNIQUE_ID_NAME = 6U,
			// Token: 0x0400EBE2 RID: 60386
			DS_CANONICAL_NAME,
			// Token: 0x0400EBE3 RID: 60387
			DS_USER_PRINCIPAL_NAME,
			// Token: 0x0400EBE4 RID: 60388
			DS_CANONICAL_NAME_EX,
			// Token: 0x0400EBE5 RID: 60389
			DS_SERVICE_PRINCIPAL_NAME,
			// Token: 0x0400EBE6 RID: 60390
			DS_SID_OR_SID_HISTORY_NAME
		}

		// Token: 0x02002493 RID: 9363
		[SuppressUnmanagedCodeSecurity]
		private static class UnsafeNativeMethods
		{
			// Token: 0x06016ED9 RID: 93913
			[DllImport("ntdsapi.dll", CharSet = CharSet.Unicode)]
			internal static extern int DsCrackNames(SPNtDsApi32.SafeDirectoryServiceHandle directoryServiceHandle, SPNtDsApi32.DS_NAME_FLAGS flags, SPNtDsApi32.DS_NAME_FORMAT formatOffered, SPNtDsApi32.DS_NAME_FORMAT formatDesired, int cNames, [MarshalAs(UnmanagedType.LPArray, ArraySubType = UnmanagedType.LPWStr)] string[] names, out IntPtr result);

			// Token: 0x06016EDA RID: 93914
			[DllImport("ntdsapi.dll", CharSet = CharSet.Unicode)]
			internal static extern void DsFreeNameResult(IntPtr result);
		}

		// Token: 0x02002494 RID: 9364
		internal struct DS_NAME_RESULT
		{
			// Token: 0x0400EBE7 RID: 60391
			public int items;

			// Token: 0x0400EBE8 RID: 60392
			public IntPtr pointerToItem;
		}

		// Token: 0x02002495 RID: 9365
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
		internal struct DS_NAME_RESULT_ITEM
		{
			// Token: 0x0400EBE9 RID: 60393
			public SPNtDsApi32.DS_NAME_ERROR Status;

			// Token: 0x0400EBEA RID: 60394
			[MarshalAs(UnmanagedType.LPWStr)]
			public string Domain;

			// Token: 0x0400EBEB RID: 60395
			[MarshalAs(UnmanagedType.LPWStr)]
			public string Name;
		}

		// Token: 0x02002496 RID: 9366
		[SuppressUnmanagedCodeSecurity]
		internal sealed class SafeDirectoryServiceHandle : SafeHandleZeroOrMinusOneIsInvalid
		{
			// Token: 0x06016EDB RID: 93915 RVA: 0x008BF3F0 File Offset: 0x008BD5F0
			private SafeDirectoryServiceHandle()
				: base(true)
			{
			}

			// Token: 0x06016EDC RID: 93916 RVA: 0x008BF3F9 File Offset: 0x008BD5F9
			public static SPNtDsApi32.SafeDirectoryServiceHandle Bind()
			{
				return SPNtDsApi32.SafeDirectoryServiceHandle.Bind(null, null);
			}

			// Token: 0x06016EDD RID: 93917 RVA: 0x008BF404 File Offset: 0x008BD604
			public static SPNtDsApi32.SafeDirectoryServiceHandle Bind(string domainControllerName, string dnsDomainName)
			{
				SPNtDsApi32.SafeDirectoryServiceHandle safeDirectoryServiceHandle;
				int num = SPNtDsApi32.SafeDirectoryServiceHandle.DsBind(domainControllerName, dnsDomainName, out safeDirectoryServiceHandle);
				if (num != 0)
				{
					safeDirectoryServiceHandle.SetHandleAsInvalid();
					throw new Win32Exception(num);
				}
				return safeDirectoryServiceHandle;
			}

			// Token: 0x06016EDE RID: 93918 RVA: 0x008BF42C File Offset: 0x008BD62C
			protected override bool ReleaseHandle()
			{
				return 0 == SPNtDsApi32.SafeDirectoryServiceHandle.DsUnBind(this.handle);
			}

			// Token: 0x06016EDF RID: 93919
			[DllImport("ntdsapi.dll", CharSet = CharSet.Unicode)]
			private static extern int DsBind(string domainControllerName, string dnsDomainName, out SPNtDsApi32.SafeDirectoryServiceHandle directoryServiceHandle);

			// Token: 0x06016EE0 RID: 93920
			[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
			[DllImport("ntdsapi.dll", CharSet = CharSet.Unicode)]
			private static extern int DsUnBind(IntPtr directoryServiceHandle);
		}
	}
}
