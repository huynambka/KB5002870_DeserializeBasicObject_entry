using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Diagnostics.Eventing;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class TraceEventRawReaders
{
	internal unsafe static IntPtr Add(IntPtr pointer, int offset)
	{
		return (IntPtr)((byte*)(void*)pointer + offset);
	}

	internal unsafe static Guid ReadGuid(IntPtr pointer, int offset)
	{
		return *(Guid*)((byte*)pointer.ToPointer() + offset);
	}

	internal unsafe static double ReadDouble(IntPtr pointer, int offset)
	{
		return *(double*)((byte*)pointer.ToPointer() + offset);
	}

	internal unsafe static float ReadSingle(IntPtr pointer, int offset)
	{
		return *(float*)((byte*)pointer.ToPointer() + offset);
	}

	internal unsafe static long ReadInt64(IntPtr pointer, int offset)
	{
		return *(long*)((byte*)pointer.ToPointer() + offset);
	}

	internal unsafe static int ReadInt32(IntPtr pointer, int offset)
	{
		return *(int*)((byte*)pointer.ToPointer() + offset);
	}

	internal unsafe static short ReadInt16(IntPtr pointer, int offset)
	{
		return *(short*)((byte*)pointer.ToPointer() + offset);
	}

	internal unsafe static IntPtr ReadIntPtr(IntPtr pointer, int offset)
	{
		return *(IntPtr*)((byte*)pointer.ToPointer() + offset);
	}

	internal unsafe static byte ReadByte(IntPtr pointer, int offset)
	{
		return ((byte*)pointer.ToPointer())[offset];
	}

	internal unsafe static string ReadUnicodeString(IntPtr pointer, int offset)
	{
		return new string((char*)((byte*)pointer.ToPointer() + offset));
	}

	internal static string ReadAsciiString(IntPtr pointer, int offset)
	{
		return Marshal.PtrToStringAnsi((IntPtr)(pointer.ToInt64() + offset));
	}
}
