using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x020013AA RID: 5034
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPFileCheckOutException : SPException
	{
		// Token: 0x17003CE7 RID: 15591
		// (get) Token: 0x0600C943 RID: 51523 RVA: 0x005073B0 File Offset: 0x005055B0
		public SPFile.SPCheckOutType CheckOutType
		{
			get
			{
				return this.m_checkoutType;
			}
		}

		// Token: 0x17003CE8 RID: 15592
		// (get) Token: 0x0600C944 RID: 51524 RVA: 0x005073B8 File Offset: 0x005055B8
		public string CheckedOutBy
		{
			get
			{
				return this.m_checkoutUser;
			}
		}

		// Token: 0x17003CE9 RID: 15593
		// (get) Token: 0x0600C945 RID: 51525 RVA: 0x005073C0 File Offset: 0x005055C0
		public SPFileCheckOutExceptionType Type
		{
			get
			{
				return this.m_type;
			}
		}

		// Token: 0x0600C946 RID: 51526 RVA: 0x005073C8 File Offset: 0x005055C8
		public SPFileCheckOutException(string message, int errorCode, SPFileCheckOutExceptionType type, SPFile.SPCheckOutType checkoutType, string checkoutUser)
			: base(message, errorCode)
		{
			this.m_type = type;
			this.m_checkoutType = checkoutType;
			this.m_checkoutUser = checkoutUser;
		}

		// Token: 0x0600C947 RID: 51527 RVA: 0x005073F4 File Offset: 0x005055F4
		public SPFileCheckOutException(SPFile file, string message, int errorCode, SPFileCheckOutExceptionType type)
			: base(message, errorCode)
		{
			if (file == null)
			{
				throw SPUtility.GetStandardArgumentNullException("file");
			}
			this.m_type = type;
			try
			{
				this.m_checkoutType = file.CheckOutType;
			}
			catch (Exception)
			{
				this.m_checkoutType = SPFile.SPCheckOutType.None;
			}
			try
			{
				this.m_checkoutUser = (string)file.Properties["vti_sourcecontrolcheckedoutby"];
			}
			catch (Exception)
			{
				if (this.m_checkoutType == SPFile.SPCheckOutType.None)
				{
					this.m_checkoutUser = null;
				}
				else
				{
					this.m_checkoutUser = "(unknown user)";
				}
			}
		}

		// Token: 0x0600C948 RID: 51528 RVA: 0x0050749C File Offset: 0x0050569C
		internal static Exception MakeGenericException(SPFile file, SPFileCheckOutExceptionType type)
		{
			string text = string.Empty;
			SPFile.SPCheckOutType spcheckOutType = SPFile.SPCheckOutType.None;
			string text2 = "(unknown user)";
			try
			{
				spcheckOutType = file.CheckOutType;
			}
			catch (Exception)
			{
				spcheckOutType = SPFile.SPCheckOutType.None;
			}
			try
			{
				text2 = (string)file.Properties["vti_sourcecontrolcheckedoutby"];
			}
			catch (Exception)
			{
				if (spcheckOutType == SPFile.SPCheckOutType.None)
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
				text = file.FullUrl;
			}
			catch (Exception)
			{
				text = "(unknown URL)";
			}
			switch (type)
			{
			case SPFileCheckOutExceptionType.BadCheckOutArguments:
				return new SPFileCheckOutException(SPResource.GetString("SPFileBadCheckOutArgs", new object[] { text }), -2147023436, type, spcheckOutType, text2);
			case SPFileCheckOutExceptionType.OnlineCheckOutExists:
				return new SPFileCheckOutException(SPResource.GetString("SPFileOnlineCheckOut", new object[] { text, text2 }), -2130575306, type, spcheckOutType, text2);
			case SPFileCheckOutExceptionType.OfflineCheckOutExists:
				return new SPFileCheckOutException(SPResource.GetString("SPFileOfflineCheckOut", new object[] { text, text2 }), -2130575306, type, spcheckOutType, text2);
			case SPFileCheckOutExceptionType.NoCheckOutExists:
				return new SPFileCheckOutException(SPResource.GetString("SPFileNoCheckOut", new object[] { text }), -2147024738, type, spcheckOutType, text2);
			default:
				return new SPException();
			}
		}

		// Token: 0x0400820A RID: 33290
		private SPFileCheckOutExceptionType m_type;

		// Token: 0x0400820B RID: 33291
		private SPFile.SPCheckOutType m_checkoutType;

		// Token: 0x0400820C RID: 33292
		private string m_checkoutUser = "(unknown user)";
	}
}
