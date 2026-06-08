using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x020013AB RID: 5035
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[Serializable]
	public sealed class SPFileLockException : SPException
	{
		// Token: 0x17003CEA RID: 15594
		// (get) Token: 0x0600C949 RID: 51529 RVA: 0x005075F0 File Offset: 0x005057F0
		public SPFileLockExceptionType Type
		{
			get
			{
				return this.m_type;
			}
		}

		// Token: 0x17003CEB RID: 15595
		// (get) Token: 0x0600C94A RID: 51530 RVA: 0x005075F8 File Offset: 0x005057F8
		public SPFile.SPLockType LockType
		{
			get
			{
				return this.m_lockType;
			}
		}

		// Token: 0x17003CEC RID: 15596
		// (get) Token: 0x0600C94B RID: 51531 RVA: 0x00507600 File Offset: 0x00505800
		public DateTime LockExpires
		{
			get
			{
				return this.m_lockExpires;
			}
		}

		// Token: 0x17003CED RID: 15597
		// (get) Token: 0x0600C94C RID: 51532 RVA: 0x00507608 File Offset: 0x00505808
		public string LockedBy
		{
			get
			{
				return this.m_lockUser;
			}
		}

		// Token: 0x17003CEE RID: 15598
		// (get) Token: 0x0600C94D RID: 51533 RVA: 0x00507610 File Offset: 0x00505810
		public string LockId
		{
			get
			{
				return this.m_lockId;
			}
		}

		// Token: 0x0600C94E RID: 51534 RVA: 0x00507618 File Offset: 0x00505818
		internal static string GetFileLockDisplayUser(SPFile file)
		{
			string text = null;
			try
			{
				text = (string)file.Properties["vti_sourcecontrolcheckedoutby"];
				text = SPUtility.GetDisplayUserName(text);
			}
			catch (Exception)
			{
				text = "(unknown user)";
			}
			return text;
		}

		// Token: 0x0600C94F RID: 51535 RVA: 0x00507660 File Offset: 0x00505860
		[SuppressPoundPercentUnsafeRef(new string[] { "84b03d49-433e-4675-8c81-45bd5395adc9" })]
		internal static string GetFileLockString(SPFile file, SPFileLockExceptionType type)
		{
			string text = null;
			try
			{
				string fullUrl = file.FullUrl;
				switch (type)
				{
				case SPFileLockExceptionType.BadLockArguments:
					text = SPResource.GetString("SPFileBadLockArgs", new object[] { fullUrl });
					break;
				case SPFileLockExceptionType.SharedLockExists:
				{
					string fileLockDisplayUser = SPFileLockException.GetFileLockDisplayUser(file);
					text = SPResource.GetString("SPFileSharedLock", new object[] { fullUrl, fileLockDisplayUser });
					break;
				}
				case SPFileLockExceptionType.ExclusiveLockExists:
				{
					string fileLockDisplayUser2 = SPFileLockException.GetFileLockDisplayUser(file);
					text = SPResource.GetString("SPFileExclusiveLock", new object[] { fullUrl, fileLockDisplayUser2 });
					break;
				}
				case SPFileLockExceptionType.NoLockExists:
					text = SPResource.GetString("SPFileNoLock", new object[] { fullUrl });
					break;
				default:
				{
					SPException ex = new SPException();
					text = ex.Message;
					break;
				}
				}
			}
			catch (Exception)
			{
				SPException ex2 = new SPException();
				text = ex2.Message;
			}
			return text;
		}

		// Token: 0x0600C950 RID: 51536 RVA: 0x00507754 File Offset: 0x00505954
		public SPFileLockException(string message, int errorCode, SPFileLockExceptionType type, SPFile.SPLockType lockType, string lockUser, DateTime lockExpires, string lockId)
			: base(message, errorCode)
		{
			this.m_type = type;
			this.m_lockType = lockType;
			this.m_lockUser = lockUser;
			this.m_lockExpires = lockExpires;
			this.m_lockId = lockId;
		}

		// Token: 0x0600C951 RID: 51537 RVA: 0x00507790 File Offset: 0x00505990
		private SPFileLockException(SerializationInfo serializationInfo, StreamingContext context)
			: base(serializationInfo, context)
		{
			this.m_type = (SPFileLockExceptionType)serializationInfo.GetValue("spldvType", typeof(SPFileLockExceptionType));
			this.m_lockType = (SPFile.SPLockType)serializationInfo.GetValue("spldvLockType", typeof(SPFile.SPLockType));
			this.m_lockUser = (string)serializationInfo.GetValue("spldvLockUser", typeof(string));
			this.m_lockExpires = (DateTime)serializationInfo.GetValue("spldvLockExpires", typeof(DateTime));
			this.m_lockId = (string)serializationInfo.GetValue("spldvLockId", typeof(string));
		}

		// Token: 0x0600C952 RID: 51538 RVA: 0x00507850 File Offset: 0x00505A50
		public SPFileLockException(SPFile file, string message, int errorCode, SPFileLockExceptionType type)
			: base(message, errorCode)
		{
			if (file == null)
			{
				throw SPUtility.GetStandardArgumentNullException("file");
			}
			this.m_type = type;
			try
			{
				this.m_lockType = file.LockType;
			}
			catch (Exception)
			{
				this.m_lockType = SPFile.SPLockType.None;
			}
			try
			{
				this.m_lockExpires = (DateTime)file.Properties["vti_sourcecontrollockexpiresvalue"];
			}
			catch (Exception)
			{
				this.m_lockExpires = DateTime.MinValue;
			}
			try
			{
				this.m_lockUser = (string)file.Properties["vti_sourcecontrolcheckedoutby"];
			}
			catch (Exception)
			{
				if (this.m_lockType == SPFile.SPLockType.None)
				{
					this.m_lockUser = null;
				}
				else
				{
					this.m_lockUser = "(unknown user)";
				}
			}
			try
			{
				this.m_lockId = (string)file.Properties["vti_sourcecontrollockid"];
			}
			catch (Exception)
			{
				if (this.m_lockType == SPFile.SPLockType.None)
				{
					this.m_lockId = null;
				}
				else
				{
					this.m_lockId = "(unknown lock Id)";
				}
			}
		}

		// Token: 0x0600C953 RID: 51539 RVA: 0x00507978 File Offset: 0x00505B78
		[SuppressPoundPercentUnsafeRef(new string[] { "84b03d49-433e-4675-8c81-45bd5395adc9" })]
		internal static Exception MakeGenericException(SPFile file, SPFileLockExceptionType type)
		{
			string text = "(unknown URL)";
			string text2 = "(unknown user)";
			string text3 = null;
			SPFile.SPLockType splockType = SPFile.SPLockType.None;
			DateTime dateTime = DateTime.MinValue;
			try
			{
				splockType = file.LockType;
			}
			catch (Exception)
			{
				splockType = SPFile.SPLockType.None;
			}
			try
			{
				dateTime = (DateTime)file.Properties["vti_sourcecontrollockexpiresvalue"];
			}
			catch (Exception)
			{
				dateTime = DateTime.MinValue;
			}
			try
			{
				text2 = (string)file.Properties["vti_sourcecontrolcheckedoutby"];
			}
			catch (Exception)
			{
				if (splockType == SPFile.SPLockType.None)
				{
					text2 = null;
				}
				else
				{
					text2 = "(unknown user)";
				}
			}
			try
			{
				text3 = (string)file.Properties["vti_sourcecontrollockid"];
			}
			catch (Exception)
			{
				if (splockType == SPFile.SPLockType.None)
				{
					text3 = null;
				}
				else
				{
					text3 = "(unknown lock Id)";
				}
			}
			try
			{
				text = file.FullUrl;
			}
			catch (Exception)
			{
				text = "(unknown URL)";
			}
			switch (type)
			{
			case SPFileLockExceptionType.BadLockArguments:
				return new SPFileLockException(SPResource.GetString("SPFileBadLockArgs", new object[] { text }), -2147023436, type, splockType, text2, dateTime, text3);
			case SPFileLockExceptionType.SharedLockExists:
				return new SPFileLockException(SPResource.GetString("SPFileSharedLock", new object[] { text, text2 }), -2147018894, type, splockType, text2, dateTime, text3);
			case SPFileLockExceptionType.ExclusiveLockExists:
				return new SPFileLockException(SPResource.GetString("SPFileExclusiveLock", new object[] { text, text2 }), -2147018887, type, splockType, text2, dateTime, text3);
			case SPFileLockExceptionType.NoLockExists:
				return new SPFileLockException(SPResource.GetString("SPFileNoLock", new object[] { text }), -2147024729, type, splockType, text2, dateTime, text3);
			default:
				return new SPException();
			}
		}

		// Token: 0x0600C954 RID: 51540 RVA: 0x00507B48 File Offset: 0x00505D48
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
		public override void GetObjectData(SerializationInfo serializationInfo, StreamingContext context)
		{
			if (serializationInfo == null)
			{
				throw new ArgumentNullException("serializationInfo");
			}
			base.GetObjectData(serializationInfo, context);
			serializationInfo.AddValue("spldvType", this.m_type, typeof(SPFileLockExceptionType));
			serializationInfo.AddValue("spldvLockType", this.m_lockType, typeof(SPFile.SPLockType));
			serializationInfo.AddValue("spldvLockUser", this.m_lockUser, typeof(string));
			serializationInfo.AddValue("spldvLockExpires", this.m_lockExpires, typeof(DateTime));
			serializationInfo.AddValue("spldvLockId", this.m_lockId, typeof(string));
		}

		// Token: 0x0400820D RID: 33293
		private const string TypeSerializationName = "spldvType";

		// Token: 0x0400820E RID: 33294
		private const string LockTypeSerializationName = "spldvLockType";

		// Token: 0x0400820F RID: 33295
		private const string LockUserSerializationName = "spldvLockUser";

		// Token: 0x04008210 RID: 33296
		private const string LockExpiresSerializationName = "spldvLockExpires";

		// Token: 0x04008211 RID: 33297
		private const string LockIdSerializationName = "spldvLockId";

		// Token: 0x04008212 RID: 33298
		private SPFileLockExceptionType m_type;

		// Token: 0x04008213 RID: 33299
		private SPFile.SPLockType m_lockType;

		// Token: 0x04008214 RID: 33300
		private string m_lockUser = "(unknown user)";

		// Token: 0x04008215 RID: 33301
		private DateTime m_lockExpires;

		// Token: 0x04008216 RID: 33302
		private string m_lockId;
	}
}
