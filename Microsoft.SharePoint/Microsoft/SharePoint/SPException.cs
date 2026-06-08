using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Win32;

namespace Microsoft.SharePoint
{
	// Token: 0x02000253 RID: 595
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[Serializable]
	public class SPException : ApplicationException
	{
		// Token: 0x06001EC5 RID: 7877 RVA: 0x001D1B7F File Offset: 0x001CFD7F
		protected SPException(SerializationInfo si, StreamingContext context)
			: base(si, context)
		{
			if (si == null)
			{
				throw new ArgumentNullException("si");
			}
			this.m_nativeErrorMessage = si.GetString("nativeErrorMessage");
			this.m_nativeStackTrace = si.GetString("nativeStackTrace");
		}

		// Token: 0x06001EC6 RID: 7878 RVA: 0x001D1BB9 File Offset: 0x001CFDB9
		public SPException()
		{
		}

		// Token: 0x06001EC7 RID: 7879 RVA: 0x001D1BC1 File Offset: 0x001CFDC1
		public SPException(string strMessage)
			: base(strMessage)
		{
		}

		// Token: 0x06001EC8 RID: 7880 RVA: 0x001D1BCA File Offset: 0x001CFDCA
		public SPException(string strMessage, int errorCode)
			: base(strMessage)
		{
			base.HResult = errorCode;
		}

		// Token: 0x06001EC9 RID: 7881 RVA: 0x001D1BDA File Offset: 0x001CFDDA
		public SPException(string strMessage, Exception innerEx)
			: base(strMessage, innerEx)
		{
		}

		// Token: 0x06001ECA RID: 7882 RVA: 0x001D1BE4 File Offset: 0x001CFDE4
		public SPException(COMException comEx)
			: base(SPException.RemoveNativeStackMessage(comEx.Message), comEx)
		{
			base.HResult = comEx.ErrorCode;
			int num = comEx.Message.IndexOf("<nativestack>", StringComparison.Ordinal);
			int num2 = comEx.Message.IndexOf("</nativestack>", StringComparison.Ordinal);
			if (num >= 0 && num2 > num)
			{
				this.m_nativeStackTrace += comEx.Message.Substring(num + "<nativestack>".Length, num2 - num - "<nativestack>".Length);
			}
			num = comEx.Message.IndexOf("<nativehr>", StringComparison.Ordinal);
			num2 = comEx.Message.IndexOf("</nativehr>", StringComparison.Ordinal);
			if (num >= 0 && num2 > num)
			{
				this.m_nativeErrorMessage = "FAILED hr detected (hr = " + comEx.Message.Substring(num + "<nativehr>".Length, num2 - num - "<nativehr>".Length) + ")\n";
			}
		}

		// Token: 0x06001ECB RID: 7883 RVA: 0x001D1CD7 File Offset: 0x001CFED7
		internal static SPException FromWin32(int win32ErrorCode)
		{
			return new SPException(SPResource.GetString("GenericUnexpectedError", new object[0]), (int)SPWin32ErrorHelper.HresultFromWin32((uint)win32ErrorCode));
		}

		// Token: 0x1700076E RID: 1902
		// (get) Token: 0x06001ECC RID: 7884 RVA: 0x001D1CF4 File Offset: 0x001CFEF4
		// (set) Token: 0x06001ECD RID: 7885 RVA: 0x001D1CFC File Offset: 0x001CFEFC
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

		// Token: 0x1700076F RID: 1903
		// (get) Token: 0x06001ECE RID: 7886 RVA: 0x001D1D05 File Offset: 0x001CFF05
		public string NativeErrorMessage
		{
			get
			{
				return this.m_nativeErrorMessage;
			}
		}

		// Token: 0x17000770 RID: 1904
		// (get) Token: 0x06001ECF RID: 7887 RVA: 0x001D1D0D File Offset: 0x001CFF0D
		public string NativeStackTrace
		{
			get
			{
				return this.m_nativeStackTrace;
			}
		}

		// Token: 0x06001ED0 RID: 7888 RVA: 0x001D1D15 File Offset: 0x001CFF15
		[SecurityCritical]
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void GetObjectData(SerializationInfo si, StreamingContext context)
		{
			base.GetObjectData(si, context);
			if (si == null)
			{
				throw new ArgumentNullException("si");
			}
			si.AddValue("nativeErrorMessage", this.m_nativeErrorMessage);
			si.AddValue("nativeStackTrace", this.m_nativeStackTrace);
		}

		// Token: 0x06001ED1 RID: 7889 RVA: 0x001D1D50 File Offset: 0x001CFF50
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

		// Token: 0x0400153A RID: 5434
		public const string ResourceStringIdentifier = "SPResourceString";

		// Token: 0x0400153B RID: 5435
		private const string NativeHrOpen = "<nativehr>";

		// Token: 0x0400153C RID: 5436
		private const string NativeHrClose = "</nativehr>";

		// Token: 0x0400153D RID: 5437
		private const string NativeStackOpen = "<nativestack>";

		// Token: 0x0400153E RID: 5438
		private const string NativeStackClose = "</nativestack>";

		// Token: 0x0400153F RID: 5439
		private string m_nativeErrorMessage;

		// Token: 0x04001540 RID: 5440
		private string m_nativeStackTrace;
	}
}
