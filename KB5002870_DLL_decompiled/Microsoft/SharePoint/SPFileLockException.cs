using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPFileLockException : SPException
{
	private const string TypeSerializationName = "spldvType";

	private const string LockTypeSerializationName = "spldvLockType";

	private const string LockUserSerializationName = "spldvLockUser";

	private const string LockExpiresSerializationName = "spldvLockExpires";

	private const string LockIdSerializationName = "spldvLockId";

	private SPFileLockExceptionType m_type;

	private SPFile.SPLockType m_lockType;

	private string m_lockUser = "(unknown user)";

	private DateTime m_lockExpires;

	private string m_lockId;

	public SPFileLockExceptionType Type => m_type;

	public SPFile.SPLockType LockType => m_lockType;

	public DateTime LockExpires => m_lockExpires;

	public string LockedBy => m_lockUser;

	public string LockId => m_lockId;

	internal static string GetFileLockDisplayUser(SPFile file)
	{
		string text = null;
		try
		{
			text = (string)file.Properties["vti_sourcecontrolcheckedoutby"];
			return SPUtility.GetDisplayUserName(text);
		}
		catch (Exception)
		{
			return "(unknown user)";
		}
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "84b03d49-433e-4675-8c81-45bd5395adc9" })]
	internal static string GetFileLockString(SPFile file, SPFileLockExceptionType type)
	{
		string text = null;
		try
		{
			string fullUrl = file.FullUrl;
			switch (type)
			{
			case SPFileLockExceptionType.NoLockExists:
				return SPResource.GetString("SPFileNoLock", fullUrl);
			case SPFileLockExceptionType.SharedLockExists:
			{
				string fileLockDisplayUser2 = GetFileLockDisplayUser(file);
				return SPResource.GetString("SPFileSharedLock", fullUrl, fileLockDisplayUser2);
			}
			case SPFileLockExceptionType.ExclusiveLockExists:
			{
				string fileLockDisplayUser = GetFileLockDisplayUser(file);
				return SPResource.GetString("SPFileExclusiveLock", fullUrl, fileLockDisplayUser);
			}
			case SPFileLockExceptionType.BadLockArguments:
				return SPResource.GetString("SPFileBadLockArgs", fullUrl);
			default:
			{
				SPException ex = new SPException();
				return ex.Message;
			}
			}
		}
		catch (Exception)
		{
			SPException ex3 = new SPException();
			return ex3.Message;
		}
	}

	public SPFileLockException(string message, int errorCode, SPFileLockExceptionType type, SPFile.SPLockType lockType, string lockUser, DateTime lockExpires, string lockId)
		: base(message, errorCode)
	{
		m_type = type;
		m_lockType = lockType;
		m_lockUser = lockUser;
		m_lockExpires = lockExpires;
		m_lockId = lockId;
	}

	private SPFileLockException(SerializationInfo serializationInfo, StreamingContext context)
		: base(serializationInfo, context)
	{
		m_type = (SPFileLockExceptionType)serializationInfo.GetValue("spldvType", typeof(SPFileLockExceptionType));
		m_lockType = (SPFile.SPLockType)serializationInfo.GetValue("spldvLockType", typeof(SPFile.SPLockType));
		m_lockUser = (string)serializationInfo.GetValue("spldvLockUser", typeof(string));
		m_lockExpires = (DateTime)serializationInfo.GetValue("spldvLockExpires", typeof(DateTime));
		m_lockId = (string)serializationInfo.GetValue("spldvLockId", typeof(string));
	}

	public SPFileLockException(SPFile file, string message, int errorCode, SPFileLockExceptionType type)
		: base(message, errorCode)
	{
		if (file == null)
		{
			throw SPUtility.GetStandardArgumentNullException("file");
		}
		m_type = type;
		try
		{
			m_lockType = file.LockType;
		}
		catch (Exception)
		{
			m_lockType = SPFile.SPLockType.None;
		}
		try
		{
			m_lockExpires = (DateTime)file.Properties["vti_sourcecontrollockexpiresvalue"];
		}
		catch (Exception)
		{
			m_lockExpires = DateTime.MinValue;
		}
		try
		{
			m_lockUser = (string)file.Properties["vti_sourcecontrolcheckedoutby"];
		}
		catch (Exception)
		{
			if (m_lockType == SPFile.SPLockType.None)
			{
				m_lockUser = null;
			}
			else
			{
				m_lockUser = "(unknown user)";
			}
		}
		try
		{
			m_lockId = (string)file.Properties["vti_sourcecontrollockid"];
		}
		catch (Exception)
		{
			if (m_lockType == SPFile.SPLockType.None)
			{
				m_lockId = null;
			}
			else
			{
				m_lockId = "(unknown lock Id)";
			}
		}
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "84b03d49-433e-4675-8c81-45bd5395adc9" })]
	internal static Exception MakeGenericException(SPFile file, SPFileLockExceptionType type)
	{
		string text = "(unknown URL)";
		string text2 = "(unknown user)";
		string text3 = null;
		SPFile.SPLockType sPLockType = SPFile.SPLockType.None;
		DateTime minValue = DateTime.MinValue;
		try
		{
			sPLockType = file.LockType;
		}
		catch (Exception)
		{
			sPLockType = SPFile.SPLockType.None;
		}
		try
		{
			minValue = (DateTime)file.Properties["vti_sourcecontrollockexpiresvalue"];
		}
		catch (Exception)
		{
			minValue = DateTime.MinValue;
		}
		try
		{
			text2 = (string)file.Properties["vti_sourcecontrolcheckedoutby"];
		}
		catch (Exception)
		{
			text2 = ((sPLockType != SPFile.SPLockType.None) ? "(unknown user)" : null);
		}
		try
		{
			text3 = (string)file.Properties["vti_sourcecontrollockid"];
		}
		catch (Exception)
		{
			text3 = ((sPLockType != SPFile.SPLockType.None) ? "(unknown lock Id)" : null);
		}
		try
		{
			text = file.FullUrl;
		}
		catch (Exception)
		{
			text = "(unknown URL)";
		}
		return type switch
		{
			SPFileLockExceptionType.NoLockExists => new SPFileLockException(SPResource.GetString("SPFileNoLock", text), -2147024729, type, sPLockType, text2, minValue, text3), 
			SPFileLockExceptionType.SharedLockExists => new SPFileLockException(SPResource.GetString("SPFileSharedLock", text, text2), -2147018894, type, sPLockType, text2, minValue, text3), 
			SPFileLockExceptionType.ExclusiveLockExists => new SPFileLockException(SPResource.GetString("SPFileExclusiveLock", text, text2), -2147018887, type, sPLockType, text2, minValue, text3), 
			SPFileLockExceptionType.BadLockArguments => new SPFileLockException(SPResource.GetString("SPFileBadLockArgs", text), -2147023436, type, sPLockType, text2, minValue, text3), 
			_ => new SPException(), 
		};
	}

	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void GetObjectData(SerializationInfo serializationInfo, StreamingContext context)
	{
		if (serializationInfo == null)
		{
			throw new ArgumentNullException("serializationInfo");
		}
		base.GetObjectData(serializationInfo, context);
		serializationInfo.AddValue("spldvType", m_type, typeof(SPFileLockExceptionType));
		serializationInfo.AddValue("spldvLockType", m_lockType, typeof(SPFile.SPLockType));
		serializationInfo.AddValue("spldvLockUser", m_lockUser, typeof(string));
		serializationInfo.AddValue("spldvLockExpires", m_lockExpires, typeof(DateTime));
		serializationInfo.AddValue("spldvLockId", m_lockId, typeof(string));
	}
}
