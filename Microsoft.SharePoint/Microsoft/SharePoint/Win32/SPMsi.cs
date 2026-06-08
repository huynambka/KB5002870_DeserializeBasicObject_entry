using System;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Win32
{
	// Token: 0x02002481 RID: 9345
	internal static class SPMsi
	{
		// Token: 0x06016EA3 RID: 93859
		[DllImport("msi.dll", CharSet = CharSet.Unicode)]
		internal static extern uint MsiOpenProduct(string szProduct, out SPMsi.SPMsiSafeHandle hProduct);

		// Token: 0x06016EA4 RID: 93860
		[DllImport("msi.dll")]
		internal static extern uint MsiCloseHandle(uint hAny);

		// Token: 0x06016EA5 RID: 93861
		[DllImport("msi.dll")]
		internal static extern int MsiSetInternalUI(uint dwUILevel, out IntPtr phWnd);

		// Token: 0x06016EA6 RID: 93862
		[DllImport("msi.dll", CharSet = CharSet.Unicode)]
		internal static extern int MsiGetProductInfo(string szName, string szProperty, [Out] StringBuilder lpValueBuf, ref uint pcchValueBuf);

		// Token: 0x06016EA7 RID: 93863
		[DllImport("msi.dll", CharSet = CharSet.Unicode)]
		internal static extern uint MsiGetProperty(SPMsi.SPMsiSafeHandle hInstall, string szName, StringBuilder szValueBuf, out uint pchValueBuf);

		// Token: 0x06016EA8 RID: 93864
		[DllImport("msi.dll", CharSet = CharSet.Unicode)]
		internal static extern uint MsiOpenDatabase(string szDatabasePath, IntPtr szPersist, out SPMsi.SPMsiSafeHandle hDatabase);

		// Token: 0x06016EA9 RID: 93865
		[DllImport("msi.dll", CharSet = CharSet.Unicode)]
		internal static extern uint MsiEnumProducts(uint iProductIndex, StringBuilder lpProductBuf);

		// Token: 0x06016EAA RID: 93866
		[DllImport("msi.dll", CharSet = CharSet.Unicode)]
		internal static extern uint MsiEnumPatches(string szProduct, uint iPatchIndex, StringBuilder lpPatchBuf, StringBuilder lpTransformsBuf, out uint pcchTransformsBuf);

		// Token: 0x06016EAB RID: 93867
		[DllImport("msi.dll", CharSet = CharSet.Unicode)]
		internal static extern uint MsiEnumPatchesEx(string szProductCode, string szUserSid, uint dwContext, uint dwFilter, uint dwIndex, StringBuilder szPatchCode, StringBuilder szTargetProductCode, out uint dwTargetProductContext, StringBuilder szTargetUserSid, out uint cchTargetUserSid);

		// Token: 0x06016EAC RID: 93868
		[DllImport("msi.dll", CharSet = CharSet.Unicode)]
		internal static extern uint MsiGetPatchInfoEx(string szPatchCode, string szProductCode, string szUserSid, uint dwContext, string szProperty, StringBuilder lpValue, out uint pcchValue);

		// Token: 0x06016EAD RID: 93869
		[DllImport("msi.dll", CharSet = CharSet.Unicode)]
		internal static extern uint MsiDatabaseOpenView(SPMsi.SPMsiSafeHandle hDatabase, string szQuery, out SPMsi.SPMsiSafeHandle hView);

		// Token: 0x06016EAE RID: 93870
		[DllImport("msi.dll", CharSet = CharSet.Unicode)]
		internal static extern uint MsiViewExecute(SPMsi.SPMsiSafeHandle hView, SPMsi.SPMsiSafeHandle hRecord);

		// Token: 0x06016EAF RID: 93871
		[DllImport("msi.dll", CharSet = CharSet.Unicode)]
		internal static extern uint MsiViewFetch(SPMsi.SPMsiSafeHandle hView, out SPMsi.SPMsiSafeHandle hRecord);

		// Token: 0x06016EB0 RID: 93872
		[DllImport("msi.dll", CharSet = CharSet.Unicode)]
		internal static extern uint MsiRecordGetString(SPMsi.SPMsiSafeHandle hRecord, uint iField, StringBuilder szValueBuf, out uint cchValueBuf);

		// Token: 0x06016EB1 RID: 93873 RVA: 0x008BE53C File Offset: 0x008BC73C
		internal static uint MsiDatabaseQuery(SPMsi.SPMsiSafeHandle hDatabase, string szQuery, out string result)
		{
			uint num = 0U;
			result = "";
			SPMsi.SPMsiSafeHandle spmsiSafeHandle;
			num = SPMsi.MsiDatabaseOpenView(hDatabase, szQuery, out spmsiSafeHandle);
			if (num == 0U)
			{
				using (spmsiSafeHandle)
				{
					using (SPMsi.SPMsiSafeHandle spmsiSafeHandle3 = new SPMsi.SPMsiSafeHandle())
					{
						num = SPMsi.MsiViewExecute(spmsiSafeHandle, spmsiSafeHandle3);
					}
					if (num == 0U)
					{
						for (;;)
						{
							SPMsi.SPMsiSafeHandle spmsiSafeHandle4;
							num = SPMsi.MsiViewFetch(spmsiSafeHandle, out spmsiSafeHandle4);
							if (num == 0U)
							{
								using (spmsiSafeHandle4)
								{
									StringBuilder stringBuilder = new StringBuilder(1024);
									uint num2 = 1U;
									uint num3 = 1024U;
									num = SPMsi.MsiRecordGetString(spmsiSafeHandle4, num2, stringBuilder, out num3);
									if (num == 0U)
									{
										if (!string.IsNullOrEmpty(result))
										{
											result += " ";
										}
										result += stringBuilder.ToString();
										continue;
									}
								}
								break;
							}
							break;
						}
					}
				}
			}
			if (259U == num)
			{
				return 0U;
			}
			return num;
		}

		// Token: 0x06016EB2 RID: 93874 RVA: 0x008BE634 File Offset: 0x008BC834
		internal static uint GetPropertyUsingProductCode(string prodCode, string propertyName, out string propertyValue)
		{
			propertyValue = "";
			IntPtr intPtr = new IntPtr(0);
			SPMsi.MsiSetInternalUI(2U, out intPtr);
			SPMsi.SPMsiSafeHandle spmsiSafeHandle;
			uint num = SPMsi.MsiOpenProduct(prodCode, out spmsiSafeHandle);
			if (num != 0U)
			{
				ULS.SendTraceTag(960061752U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "MsiOpenProduct {0} failed with {1}", new object[] { prodCode, num });
			}
			else
			{
				using (spmsiSafeHandle)
				{
					StringBuilder stringBuilder = new StringBuilder(256);
					uint num2 = 256U;
					num = SPMsi.MsiGetProperty(spmsiSafeHandle, propertyName, stringBuilder, out num2);
					if (num == 0U)
					{
						propertyValue = stringBuilder.ToString();
					}
					else
					{
						ULS.SendTraceTag(960061753U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "MsiGetProperty of {0} on {1} failed with {2}", new object[] { propertyName, prodCode, num });
					}
				}
			}
			return num;
		}

		// Token: 0x0400EB63 RID: 60259
		private const string DllImportName = "msi.dll";

		// Token: 0x0400EB64 RID: 60260
		internal const int INSTALLSTATE_DEFAULT = 5;

		// Token: 0x0400EB65 RID: 60261
		internal const uint INSTALLUILEVEL_NONE = 2U;

		// Token: 0x0400EB66 RID: 60262
		internal const uint ERROR_SUCCESS = 0U;

		// Token: 0x0400EB67 RID: 60263
		internal const uint ERROR_NO_MORE_ITEMS = 259U;

		// Token: 0x0400EB68 RID: 60264
		internal const uint MSIINSTALLCONTEXT_MACHINE = 4U;

		// Token: 0x0400EB69 RID: 60265
		internal const uint MSIPATCHSTATE_APPLIED = 1U;

		// Token: 0x0400EB6A RID: 60266
		internal const uint MSIPATCHSTATE_SUPERSEDED = 2U;

		// Token: 0x0400EB6B RID: 60267
		internal const uint MSIPATCHSTATE_OBSOLETED = 4U;

		// Token: 0x02002482 RID: 9346
		internal sealed class SPMsiSafeHandle : SafeHandle
		{
			// Token: 0x06016EB3 RID: 93875 RVA: 0x008BE71C File Offset: 0x008BC91C
			public SPMsiSafeHandle()
				: base(IntPtr.Zero, true)
			{
			}

			// Token: 0x17006DBD RID: 28093
			// (get) Token: 0x06016EB4 RID: 93876 RVA: 0x008BE72A File Offset: 0x008BC92A
			public override bool IsInvalid
			{
				get
				{
					return base.IsClosed || this.handle == IntPtr.Zero;
				}
			}

			// Token: 0x06016EB5 RID: 93877 RVA: 0x008BE746 File Offset: 0x008BC946
			protected override bool ReleaseHandle()
			{
				return 0U == SPMsi.MsiCloseHandle((uint)(int)this.handle);
			}
		}
	}
}
