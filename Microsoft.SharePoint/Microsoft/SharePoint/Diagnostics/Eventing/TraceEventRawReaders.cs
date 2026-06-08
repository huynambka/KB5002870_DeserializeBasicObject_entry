using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Diagnostics.Eventing
{
	// Token: 0x020019B9 RID: 6585
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class TraceEventRawReaders
	{
		// Token: 0x060109AD RID: 68013 RVA: 0x0065ECEF File Offset: 0x0065CEEF
		internal unsafe static IntPtr Add(IntPtr pointer, int offset)
		{
			return (IntPtr)((void*)((byte*)(void*)pointer + offset));
		}

		// Token: 0x060109AE RID: 68014 RVA: 0x0065ECFE File Offset: 0x0065CEFE
		internal unsafe static Guid ReadGuid(IntPtr pointer, int offset)
		{
			return *(Guid*)((byte*)pointer.ToPointer() + offset);
		}

		// Token: 0x060109AF RID: 68015 RVA: 0x0065ED0E File Offset: 0x0065CF0E
		internal unsafe static double ReadDouble(IntPtr pointer, int offset)
		{
			return *(double*)((byte*)pointer.ToPointer() + offset);
		}

		// Token: 0x060109B0 RID: 68016 RVA: 0x0065ED1A File Offset: 0x0065CF1A
		internal unsafe static float ReadSingle(IntPtr pointer, int offset)
		{
			return *(float*)((byte*)pointer.ToPointer() + offset);
		}

		// Token: 0x060109B1 RID: 68017 RVA: 0x0065ED26 File Offset: 0x0065CF26
		internal unsafe static long ReadInt64(IntPtr pointer, int offset)
		{
			return *(long*)((byte*)pointer.ToPointer() + offset);
		}

		// Token: 0x060109B2 RID: 68018 RVA: 0x0065ED32 File Offset: 0x0065CF32
		internal unsafe static int ReadInt32(IntPtr pointer, int offset)
		{
			return *(int*)((byte*)pointer.ToPointer() + offset);
		}

		// Token: 0x060109B3 RID: 68019 RVA: 0x0065ED3E File Offset: 0x0065CF3E
		internal unsafe static short ReadInt16(IntPtr pointer, int offset)
		{
			return *(short*)((byte*)pointer.ToPointer() + offset);
		}

		// Token: 0x060109B4 RID: 68020 RVA: 0x0065ED4A File Offset: 0x0065CF4A
		internal unsafe static IntPtr ReadIntPtr(IntPtr pointer, int offset)
		{
			return *(IntPtr*)((byte*)pointer.ToPointer() + offset);
		}

		// Token: 0x060109B5 RID: 68021 RVA: 0x0065ED5A File Offset: 0x0065CF5A
		internal unsafe static byte ReadByte(IntPtr pointer, int offset)
		{
			return ((byte*)pointer.ToPointer())[offset];
		}

		// Token: 0x060109B6 RID: 68022 RVA: 0x0065ED68 File Offset: 0x0065CF68
		internal unsafe static string ReadUnicodeString(IntPtr pointer, int offset)
		{
			return new string((char*)((byte*)pointer.ToPointer() + offset));
		}

		// Token: 0x060109B7 RID: 68023 RVA: 0x0065ED88 File Offset: 0x0065CF88
		internal static string ReadAsciiString(IntPtr pointer, int offset)
		{
			return Marshal.PtrToStringAnsi((IntPtr)(pointer.ToInt64() + (long)offset));
		}
	}
}
