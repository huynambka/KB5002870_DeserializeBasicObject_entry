using System;
using System.Runtime.InteropServices;
using Microsoft.Office.Server.Utilities.Win32;

namespace Microsoft.Office.Server.Search.WebControls;

internal sealed class DllWrapper
{
	[ComImport]
	[Guid("00000001-0000-0000-c000-000000000046")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	internal interface IClassFactory
	{
		void CreateInstance([MarshalAs(UnmanagedType.Interface)] object pUnkOuter, ref Guid refiid, [MarshalAs(UnmanagedType.Interface)] out object ppunk);

		void LockServer(bool fLock);
	}

	private delegate int DllGetClassObject(ref Guid ClassId, ref Guid InterfaceId, [MarshalAs(UnmanagedType.Interface)] out object ppunk);

	private IntPtr _hLib = IntPtr.Zero;

	private object _classObject;

	[DllImport("kernel32.dll")]
	private static extern IntPtr GetProcAddress([In] IntPtr hModule, [In][MarshalAs(UnmanagedType.LPStr)] string strProcName);

	public DllWrapper(string strFileName)
	{
		_hLib = SecureLibrary.Load(strFileName);
	}

	~DllWrapper()
	{
		if (_classObject != null)
		{
			Marshal.ReleaseComObject(_classObject);
			_classObject = null;
		}
		if (_hLib != IntPtr.Zero)
		{
			Kernel.FreeLibrary(_hLib);
			_hLib = IntPtr.Zero;
		}
	}

	public Delegate GetDelegateFunc(string strProcName, Type t)
	{
		IntPtr procAddress = GetProcAddress(_hLib, strProcName);
		return Marshal.GetDelegateForFunctionPointer(procAddress, t);
	}

	public object CreateInstance(Guid clsid, Guid iid)
	{
		DllGetClassObject dllGetClassObject = (DllGetClassObject)GetDelegateFunc("DllGetClassObject", typeof(DllGetClassObject));
		if (dllGetClassObject == null)
		{
			return null;
		}
		Guid InterfaceId = typeof(IClassFactory).GUID;
		if (dllGetClassObject(ref clsid, ref InterfaceId, out var ppunk) != 0)
		{
			return null;
		}
		((IClassFactory)ppunk).CreateInstance(null, ref iid, out _classObject);
		Marshal.ReleaseComObject(ppunk);
		return _classObject;
	}
}
