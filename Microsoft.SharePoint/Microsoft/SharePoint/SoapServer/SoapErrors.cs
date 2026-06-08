using System;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.SoapServer
{
	// Token: 0x02001F05 RID: 7941
	internal class SoapErrors
	{
		// Token: 0x06013AD4 RID: 80596 RVA: 0x007A0B3A File Offset: 0x0079ED3A
		internal static ErrorCodeAndString GetErrorInfo(SoapErrors.SoapErrorsEnum errorEnum)
		{
			return new ErrorCodeAndString((int)(SoapErrors.s_errorRangeStart + errorEnum), SPResource.GetString(SoapErrors.s_errorIDS[(int)errorEnum], new object[0]));
		}

		// Token: 0x06013AD5 RID: 80597 RVA: 0x007A0B5C File Offset: 0x0079ED5C
		public static COMException MakeCOMException(SoapErrors.SoapErrorsEnum error, object[] args)
		{
			ErrorCodeAndString errorInfo = SoapErrors.GetErrorInfo(error);
			string text = string.Format(errorInfo.ErrorString, args);
			return new COMException(text, errorInfo.ErrorCode);
		}

		// Token: 0x0400CDB9 RID: 52665
		private static string[] s_errorIDS = new string[] { "SoapXmlArgumentError", "SoapParameterError", "SoapXmlArgumentTypeError", "SoapMethodNoID", "SoapMethodDuplicateID", "ViewGone", "ListGone", "SoapFieldNotFound", "SoapInvalidYear", "CheckInWithMissingFields" };

		// Token: 0x0400CDBA RID: 52666
		private static readonly int s_errorRangeStart = -2113929216;

		// Token: 0x02001F06 RID: 7942
		internal enum SoapErrorsEnum
		{
			// Token: 0x0400CDBC RID: 52668
			SoapXmlArgumentError,
			// Token: 0x0400CDBD RID: 52669
			SoapParameterError,
			// Token: 0x0400CDBE RID: 52670
			SoapXmlArgumentTypeError,
			// Token: 0x0400CDBF RID: 52671
			SoapMethodNoID,
			// Token: 0x0400CDC0 RID: 52672
			SoapMethodDuplicateID,
			// Token: 0x0400CDC1 RID: 52673
			ViewGone,
			// Token: 0x0400CDC2 RID: 52674
			ListGone,
			// Token: 0x0400CDC3 RID: 52675
			SoapFieldNotFound,
			// Token: 0x0400CDC4 RID: 52676
			SoapInvalidYear,
			// Token: 0x0400CDC5 RID: 52677
			CheckInWithMissingFields
		}
	}
}
