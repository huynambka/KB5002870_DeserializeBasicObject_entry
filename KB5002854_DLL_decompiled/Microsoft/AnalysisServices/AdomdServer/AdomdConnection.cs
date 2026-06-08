using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Security.Principal;

namespace Microsoft.AnalysisServices.AdomdServer;

public sealed class AdomdConnection
{
	private string m_mpSessionIdStr;

	private CultureInfo m_mpClientCulture;

	private GenericIdentity m_mpUserGenericIdentity;

	private EventHandler CubeOpenedEventHandler;

	private EventHandler CubeClosingEventHandler;

	public unsafe GenericIdentity User
	{
		get
		{
			//IL_002a: Expected I, but got I8
			//IL_002a: Expected I, but got I8
			//IL_003d: Expected I, but got I8
			if (m_mpUserGenericIdentity == null)
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out MDContextPolicy.SessionAccessible sessionAccessible);
				global::_003CModule_003E.MDContextPolicy_002ESessionAccessible_002E_007Bctor_007D(&sessionAccessible);
				long num = *(long*)(*(ulong*)(&sessionAccessible));
				long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
				PFIIdentity* ptr = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PFIIdentity*>)(*(ulong*)(*(long*)num + 792)))((nint)num);
				System.Runtime.CompilerServices.Unsafe.SkipInit(out PFString* ptr2);
				int num2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PFString**, int>)(*(ulong*)(*(long*)ptr + 440)))((nint)ptr, &ptr2);
				if (num2 < 0)
				{
					throw new AdomdException(num2, revertToErrorCount);
				}
				ushort* value = (ushort*)((0L == (nint)global::_003CModule_003E.PFBaseString_002EGetData((PFBaseString*)ptr2)) ? System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_11LOCGONAA_0040_003F_0024AA_003F_0024AA_0040) : global::_003CModule_003E.PFBaseString_002EGetData((PFBaseString*)ptr2));
				m_mpUserGenericIdentity = new GenericIdentity(new string((char*)value));
			}
			return m_mpUserGenericIdentity;
		}
	}

	public unsafe CultureInfo ClientCulture
	{
		get
		{
			//IL_0025: Expected I, but got I8
			if (m_mpClientCulture == null)
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out MDContextPolicy.SessionAccessible sessionAccessible);
				global::_003CModule_003E.MDContextPolicy_002ESessionAccessible_002E_007Bctor_007D(&sessionAccessible);
				long num = *(long*)(*(ulong*)(&sessionAccessible));
				long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
				System.Runtime.CompilerServices.Unsafe.SkipInit(out uint culture);
				int num2 = global::_003CModule_003E.PXSession_002EGetLocaleID((PXSession*)(num + 48), &culture);
				if (num2 < 0)
				{
					throw new AdomdException(num2, revertToErrorCount);
				}
				m_mpClientCulture = new CultureInfo((int)culture);
			}
			return m_mpClientCulture;
		}
	}

	public unsafe string SessionID
	{
		get
		{
			//IL_0026: Expected I, but got I8
			//IL_0026: Expected I, but got I8
			if (m_mpSessionIdStr == null)
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out MDContextPolicy.SessionAccessible sessionAccessible);
				global::_003CModule_003E.MDContextPolicy_002ESessionAccessible_002E_007Bctor_007D(&sessionAccessible);
				long num = *(long*)(*(ulong*)(&sessionAccessible));
				global::_GUID* ptr = global::_003CModule_003E.PFGuidBase_002E_002EAEBU_GUID_0040_0040((PFGuidBase*)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PFGuid*>)(*(ulong*)(*(long*)num + 496)))((nint)num));
				m_mpSessionIdStr = new Guid(*(uint*)ptr, *(ushort*)((ulong)(nint)ptr + 4uL), *(ushort*)((ulong)(nint)ptr + 6uL), *(byte*)((ulong)(nint)ptr + 8uL), *(byte*)((ulong)(nint)ptr + 9uL), *(byte*)((ulong)(nint)ptr + 10uL), *(byte*)((ulong)(nint)ptr + 11uL), *(byte*)((ulong)(nint)ptr + 12uL), *(byte*)((ulong)(nint)ptr + 13uL), *(byte*)((ulong)(nint)ptr + 14uL), *(byte*)((ulong)(nint)ptr + 15uL)).ToString().ToUpperInvariant();
			}
			return m_mpSessionIdStr;
		}
	}

	public unsafe event EventHandler CubeClosing
	{
		add
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out MDContextPolicy.SessionAccessible sessionAccessible);
			global::_003CModule_003E.MDContextPolicy_002ESessionAccessible_002E_007Bctor_007D(&sessionAccessible);
			CubeClosingEventHandler = (EventHandler)Delegate.Combine(CubeClosingEventHandler, value);
		}
		remove
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out MDContextPolicy.SessionAccessible sessionAccessible);
			global::_003CModule_003E.MDContextPolicy_002ESessionAccessible_002E_007Bctor_007D(&sessionAccessible);
			CubeClosingEventHandler = (EventHandler)Delegate.Remove(CubeClosingEventHandler, value);
		}
	}

	public unsafe event EventHandler CubeOpened
	{
		add
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out MDContextPolicy.SessionAccessible sessionAccessible);
			global::_003CModule_003E.MDContextPolicy_002ESessionAccessible_002E_007Bctor_007D(&sessionAccessible);
			CubeOpenedEventHandler = (EventHandler)Delegate.Combine(CubeOpenedEventHandler, value);
		}
		remove
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out MDContextPolicy.SessionAccessible sessionAccessible);
			global::_003CModule_003E.MDContextPolicy_002ESessionAccessible_002E_007Bctor_007D(&sessionAccessible);
			CubeOpenedEventHandler = (EventHandler)Delegate.Remove(CubeOpenedEventHandler, value);
		}
	}

	internal AdomdConnection()
	{
		m_mpSessionIdStr = null;
		m_mpClientCulture = null;
		m_mpUserGenericIdentity = null;
	}

	internal void raise_CubeOpenedEvent(string assemblyName, EventArgs e)
	{
		EventHandler cubeOpenedEventHandler = CubeOpenedEventHandler;
		if (cubeOpenedEventHandler != null)
		{
			PXMGDOMEventInfo in_mpEventInfo = new PXMGDOMEventInfo(2, assemblyName);
			PXMGDOMUtils.CallDelegatesAndHandleExceptions(cubeOpenedEventHandler, this, e, in_mpEventInfo);
		}
	}

	internal void raise_CubeClosingEvent(string assemblyName, EventArgs e)
	{
		EventHandler cubeClosingEventHandler = CubeClosingEventHandler;
		if (cubeClosingEventHandler != null)
		{
			PXMGDOMEventInfo in_mpEventInfo = new PXMGDOMEventInfo(3, assemblyName);
			PXMGDOMUtils.CallDelegatesAndHandleExceptions(cubeClosingEventHandler, this, e, in_mpEventInfo);
		}
	}
}
