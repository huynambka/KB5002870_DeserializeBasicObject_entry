using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Win32;

namespace Microsoft.SharePoint;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPException : ApplicationException
{
	public const string ResourceStringIdentifier = "SPResourceString";

	private const string NativeHrOpen = "<nativehr>";

	private const string NativeHrClose = "</nativehr>";

	private const string NativeStackOpen = "<nativestack>";

	private const string NativeStackClose = "</nativestack>";

	private string m_nativeErrorMessage;

	private string m_nativeStackTrace;

	public int ErrorCode
	{
		get
		{
			return base.HResult;
		}
		internal set
		{
			base.HResult = value;
		}
	}

	public string NativeErrorMessage => m_nativeErrorMessage;

	public string NativeStackTrace => m_nativeStackTrace;

	protected SPException(SerializationInfo si, StreamingContext context)
		: base(si, context)
	{
		if (si == null)
		{
			throw new ArgumentNullException("si");
		}
		m_nativeErrorMessage = si.GetString("nativeErrorMessage");
		m_nativeStackTrace = si.GetString("nativeStackTrace");
	}

	public SPException()
	{
	}

	public SPException(string strMessage)
		: base(strMessage)
	{
	}

	public SPException(string strMessage, int errorCode)
		: base(strMessage)
	{
		base.HResult = errorCode;
	}

	public SPException(string strMessage, Exception innerEx)
		: base(strMessage, innerEx)
	{
	}

	public SPException(COMException comEx)
		: base(RemoveNativeStackMessage(comEx.Message), comEx)
	{
		base.HResult = comEx.ErrorCode;
		int num = comEx.Message.IndexOf("<nativestack>", StringComparison.Ordinal);
		int num2 = comEx.Message.IndexOf("</nativestack>", StringComparison.Ordinal);
		if (num >= 0 && num2 > num)
		{
			m_nativeStackTrace += comEx.Message.Substring(num + "<nativestack>".Length, num2 - num - "<nativestack>".Length);
		}
		num = comEx.Message.IndexOf("<nativehr>", StringComparison.Ordinal);
		num2 = comEx.Message.IndexOf("</nativehr>", StringComparison.Ordinal);
		if (num >= 0 && num2 > num)
		{
			m_nativeErrorMessage = "FAILED hr detected (hr = " + comEx.Message.Substring(num + "<nativehr>".Length, num2 - num - "<nativehr>".Length) + ")\n";
		}
	}

	internal static SPException FromWin32(int win32ErrorCode)
	{
		return new SPException(SPResource.GetString("GenericUnexpectedError"), (int)SPWin32ErrorHelper.HresultFromWin32((uint)win32ErrorCode));
	}

	[SecurityCritical]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void GetObjectData(SerializationInfo si, StreamingContext context)
	{
		base.GetObjectData(si, context);
		if (si == null)
		{
			throw new ArgumentNullException("si");
		}
		si.AddValue("nativeErrorMessage", m_nativeErrorMessage);
		si.AddValue("nativeStackTrace", m_nativeStackTrace);
	}

	internal static string RemoveNativeStackMessage(string errorText)
	{
		int num = errorText.IndexOf("<nativehr>", StringComparison.Ordinal);
		int num2 = errorText.IndexOf("</nativehr>", StringComparison.Ordinal);
		if (num >= 0 && num2 > num)
		{
			errorText = errorText.Remove(num, num2 - num + "</nativehr>".Length);
		}
		num = errorText.IndexOf("<nativestack>", StringComparison.Ordinal);
		num2 = errorText.IndexOf("</nativestack>", StringComparison.Ordinal);
		if (num >= 0 && num2 > num)
		{
			errorText = errorText.Remove(num, num2 - num + "</nativestack>".Length);
		}
		return errorText;
	}
}
