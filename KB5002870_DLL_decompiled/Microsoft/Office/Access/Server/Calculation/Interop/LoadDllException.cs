using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using _003CCppImplementationDetails_003E;

namespace Microsoft.Office.Access.Server.Calculation.Interop;

internal class LoadDllException : Exception
{
	private string m_stSystemError;

	internal string SystemError => m_stSystemError;

	internal LoadDllException(string message, int getLastError, Exception inner)
		: base(message + SetHResultError(getLastError), inner)
	{
	}

	internal LoadDllException(string message, int getLastError)
		: base(message + SetHResultError(getLastError))
	{
	}

	internal LoadDllException(string message, uint getLastError, Exception inner)
		: base(message + SetWin32Error(getLastError), inner)
	{
	}

	internal LoadDllException(string message, uint getLastError)
		: base(message + SetWin32Error(getLastError))
	{
	}

	private unsafe string SetWin32Error(uint nLastError)
	{
		//IL_002b: Expected I, but got I8
		//IL_002b: Expected I, but got I8
		m_stSystemError = string.Empty;
		if (nLastError == 0)
		{
			return string.Empty;
		}
		System.Runtime.CompilerServices.Unsafe.SkipInit(out _0024ArrayType_0024_0024_0024BY0EAA_0040D _0024ArrayType_0024_0024_0024BY0EAA_0040D);
		if (global::_003CModule_003E.FormatMessageA(4608u, null, nLastError, 0u, (sbyte*)(&_0024ArrayType_0024_0024_0024BY0EAA_0040D), 1024u, null) == 0)
		{
			uint lastError = global::_003CModule_003E.GetLastError();
			m_stSystemError = string.Format(CultureInfo.InvariantCulture, "Could not get LastError error string. FormatMessage API call returned error {0}", lastError);
		}
		else
		{
			m_stSystemError = new string((sbyte*)(&_0024ArrayType_0024_0024_0024BY0EAA_0040D));
		}
		return m_stSystemError;
	}

	private string SetHResultError(int hr)
	{
		m_stSystemError = string.Empty;
		if (hr != 0)
		{
			m_stSystemError = string.Format(CultureInfo.InvariantCulture, "Error returned is: {0}", hr);
		}
		return m_stSystemError;
	}
}
