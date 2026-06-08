using System;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Win32;

internal static class SPMsi
{
	internal sealed class SPMsiSafeHandle : SafeHandle
	{
		public override bool IsInvalid
		{
			get
			{
				if (!base.IsClosed)
				{
					return handle == IntPtr.Zero;
				}
				return true;
			}
		}

		public SPMsiSafeHandle()
			: base(IntPtr.Zero, ownsHandle: true)
		{
		}

		protected override bool ReleaseHandle()
		{
			return 0 == MsiCloseHandle((uint)(int)handle);
		}
	}

	private const string DllImportName = "msi.dll";

	internal const int INSTALLSTATE_DEFAULT = 5;

	internal const uint INSTALLUILEVEL_NONE = 2u;

	internal const uint ERROR_SUCCESS = 0u;

	internal const uint ERROR_NO_MORE_ITEMS = 259u;

	internal const uint MSIINSTALLCONTEXT_MACHINE = 4u;

	internal const uint MSIPATCHSTATE_APPLIED = 1u;

	internal const uint MSIPATCHSTATE_SUPERSEDED = 2u;

	internal const uint MSIPATCHSTATE_OBSOLETED = 4u;

	[DllImport("msi.dll", CharSet = CharSet.Unicode)]
	internal static extern uint MsiOpenProduct(string szProduct, out SPMsiSafeHandle hProduct);

	[DllImport("msi.dll")]
	internal static extern uint MsiCloseHandle(uint hAny);

	[DllImport("msi.dll")]
	internal static extern int MsiSetInternalUI(uint dwUILevel, out IntPtr phWnd);

	[DllImport("msi.dll", CharSet = CharSet.Unicode)]
	internal static extern int MsiGetProductInfo(string szName, string szProperty, [Out] StringBuilder lpValueBuf, ref uint pcchValueBuf);

	[DllImport("msi.dll", CharSet = CharSet.Unicode)]
	internal static extern uint MsiGetProperty(SPMsiSafeHandle hInstall, string szName, StringBuilder szValueBuf, out uint pchValueBuf);

	[DllImport("msi.dll", CharSet = CharSet.Unicode)]
	internal static extern uint MsiOpenDatabase(string szDatabasePath, IntPtr szPersist, out SPMsiSafeHandle hDatabase);

	[DllImport("msi.dll", CharSet = CharSet.Unicode)]
	internal static extern uint MsiEnumProducts(uint iProductIndex, StringBuilder lpProductBuf);

	[DllImport("msi.dll", CharSet = CharSet.Unicode)]
	internal static extern uint MsiEnumPatches(string szProduct, uint iPatchIndex, StringBuilder lpPatchBuf, StringBuilder lpTransformsBuf, out uint pcchTransformsBuf);

	[DllImport("msi.dll", CharSet = CharSet.Unicode)]
	internal static extern uint MsiEnumPatchesEx(string szProductCode, string szUserSid, uint dwContext, uint dwFilter, uint dwIndex, StringBuilder szPatchCode, StringBuilder szTargetProductCode, out uint dwTargetProductContext, StringBuilder szTargetUserSid, out uint cchTargetUserSid);

	[DllImport("msi.dll", CharSet = CharSet.Unicode)]
	internal static extern uint MsiGetPatchInfoEx(string szPatchCode, string szProductCode, string szUserSid, uint dwContext, string szProperty, StringBuilder lpValue, out uint pcchValue);

	[DllImport("msi.dll", CharSet = CharSet.Unicode)]
	internal static extern uint MsiDatabaseOpenView(SPMsiSafeHandle hDatabase, string szQuery, out SPMsiSafeHandle hView);

	[DllImport("msi.dll", CharSet = CharSet.Unicode)]
	internal static extern uint MsiViewExecute(SPMsiSafeHandle hView, SPMsiSafeHandle hRecord);

	[DllImport("msi.dll", CharSet = CharSet.Unicode)]
	internal static extern uint MsiViewFetch(SPMsiSafeHandle hView, out SPMsiSafeHandle hRecord);

	[DllImport("msi.dll", CharSet = CharSet.Unicode)]
	internal static extern uint MsiRecordGetString(SPMsiSafeHandle hRecord, uint iField, StringBuilder szValueBuf, out uint cchValueBuf);

	internal static uint MsiDatabaseQuery(SPMsiSafeHandle hDatabase, string szQuery, out string result)
	{
		uint num = 0u;
		result = "";
		num = MsiDatabaseOpenView(hDatabase, szQuery, out var hView);
		if (num == 0)
		{
			using (hView)
			{
				using (SPMsiSafeHandle hRecord = new SPMsiSafeHandle())
				{
					num = MsiViewExecute(hView, hRecord);
				}
				if (num == 0)
				{
					while (true)
					{
						num = MsiViewFetch(hView, out var hRecord2);
						if (num != 0)
						{
							break;
						}
						using (hRecord2)
						{
							StringBuilder stringBuilder = new StringBuilder(1024);
							uint iField = 1u;
							uint cchValueBuf = 1024u;
							num = MsiRecordGetString(hRecord2, iField, stringBuilder, out cchValueBuf);
							if (num != 0)
							{
								break;
							}
							if (!string.IsNullOrEmpty(result))
							{
								result += " ";
							}
							result += stringBuilder.ToString();
							continue;
						}
					}
				}
			}
		}
		if (259 == num)
		{
			return 0u;
		}
		return num;
	}

	internal static uint GetPropertyUsingProductCode(string prodCode, string propertyName, out string propertyValue)
	{
		propertyValue = "";
		IntPtr phWnd = new IntPtr(0);
		MsiSetInternalUI(2u, out phWnd);
		SPMsiSafeHandle hProduct;
		uint num = MsiOpenProduct(prodCode, out hProduct);
		if (num != 0)
		{
			ULS.SendTraceTag(960061752u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "MsiOpenProduct {0} failed with {1}", prodCode, num);
		}
		else
		{
			using (hProduct)
			{
				StringBuilder stringBuilder = new StringBuilder(256);
				uint pchValueBuf = 256u;
				num = MsiGetProperty(hProduct, propertyName, stringBuilder, out pchValueBuf);
				if (num == 0)
				{
					propertyValue = stringBuilder.ToString();
				}
				else
				{
					ULS.SendTraceTag(960061753u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "MsiGetProperty of {0} on {1} failed with {2}", propertyName, prodCode, num);
				}
			}
		}
		return num;
	}
}
