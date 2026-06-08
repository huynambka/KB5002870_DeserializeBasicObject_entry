using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPFileCheckOutException : SPException
{
	private SPFileCheckOutExceptionType m_type;

	private SPFile.SPCheckOutType m_checkoutType;

	private string m_checkoutUser = "(unknown user)";

	public SPFile.SPCheckOutType CheckOutType => m_checkoutType;

	public string CheckedOutBy => m_checkoutUser;

	public SPFileCheckOutExceptionType Type => m_type;

	public SPFileCheckOutException(string message, int errorCode, SPFileCheckOutExceptionType type, SPFile.SPCheckOutType checkoutType, string checkoutUser)
		: base(message, errorCode)
	{
		m_type = type;
		m_checkoutType = checkoutType;
		m_checkoutUser = checkoutUser;
	}

	public SPFileCheckOutException(SPFile file, string message, int errorCode, SPFileCheckOutExceptionType type)
		: base(message, errorCode)
	{
		if (file == null)
		{
			throw SPUtility.GetStandardArgumentNullException("file");
		}
		m_type = type;
		try
		{
			m_checkoutType = file.CheckOutType;
		}
		catch (Exception)
		{
			m_checkoutType = SPFile.SPCheckOutType.None;
		}
		try
		{
			m_checkoutUser = (string)file.Properties["vti_sourcecontrolcheckedoutby"];
		}
		catch (Exception)
		{
			if (m_checkoutType == SPFile.SPCheckOutType.None)
			{
				m_checkoutUser = null;
			}
			else
			{
				m_checkoutUser = "(unknown user)";
			}
		}
	}

	internal static Exception MakeGenericException(SPFile file, SPFileCheckOutExceptionType type)
	{
		string empty = string.Empty;
		SPFile.SPCheckOutType sPCheckOutType = SPFile.SPCheckOutType.None;
		string text = "(unknown user)";
		try
		{
			sPCheckOutType = file.CheckOutType;
		}
		catch (Exception)
		{
			sPCheckOutType = SPFile.SPCheckOutType.None;
		}
		try
		{
			text = (string)file.Properties["vti_sourcecontrolcheckedoutby"];
		}
		catch (Exception)
		{
			text = ((sPCheckOutType != SPFile.SPCheckOutType.None) ? "(unknown user)" : null);
		}
		try
		{
			empty = file.FullUrl;
		}
		catch (Exception)
		{
			empty = "(unknown URL)";
		}
		return type switch
		{
			SPFileCheckOutExceptionType.BadCheckOutArguments => new SPFileCheckOutException(SPResource.GetString("SPFileBadCheckOutArgs", empty), -2147023436, type, sPCheckOutType, text), 
			SPFileCheckOutExceptionType.NoCheckOutExists => new SPFileCheckOutException(SPResource.GetString("SPFileNoCheckOut", empty), -2147024738, type, sPCheckOutType, text), 
			SPFileCheckOutExceptionType.OfflineCheckOutExists => new SPFileCheckOutException(SPResource.GetString("SPFileOfflineCheckOut", empty, text), -2130575306, type, sPCheckOutType, text), 
			SPFileCheckOutExceptionType.OnlineCheckOutExists => new SPFileCheckOutException(SPResource.GetString("SPFileOnlineCheckOut", empty, text), -2130575306, type, sPCheckOutType, text), 
			_ => new SPException(), 
		};
	}
}
