using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration;

internal sealed class SPIisApplicationSettings
{
	[Flags]
	internal enum AuthenticationMode
	{
		None = 0,
		Anonymous = 1,
		WindowsNtlm = 2,
		WindowsNegotiate = 4
	}

	private enum MarshalIndex
	{
		EnabledProtocols,
		EnabledAuthenticationModes,
		Length
	}

	private HashSet<string> m_EnabledProtocols;

	private AuthenticationMode m_EnabledAuthenticationModes;

	public HashSet<string> EnabledProtocols => m_EnabledProtocols;

	public AuthenticationMode EnabledAuthenticationModes => m_EnabledAuthenticationModes;

	public SPIisApplicationSettings()
	{
		m_EnabledProtocols = new HashSet<string>();
		m_EnabledAuthenticationModes = AuthenticationMode.None;
	}

	internal SPIisApplicationSettings(object marshaledForAdminService)
	{
		if (marshaledForAdminService == null)
		{
			throw new ArgumentNullException("marshaledForAdminService");
		}
		object[] array = (object[])marshaledForAdminService;
		if (array == null || array.Length != 2)
		{
			throw new ArgumentOutOfRangeException("marshaledForAdminService");
		}
		string[] collection = (string[])array[0];
		m_EnabledProtocols = new HashSet<string>(collection);
		m_EnabledAuthenticationModes = (AuthenticationMode)array[1];
	}

	internal static object MarshalForAdminService(SPIisApplicationSettings toMarshal)
	{
		if (toMarshal == null)
		{
			return null;
		}
		object[] array = new object[2];
		string[] array2 = new string[toMarshal.m_EnabledProtocols.Count];
		toMarshal.m_EnabledProtocols.CopyTo(array2);
		array[0] = array2;
		array[1] = (int)toMarshal.m_EnabledAuthenticationModes;
		return array;
	}
}
