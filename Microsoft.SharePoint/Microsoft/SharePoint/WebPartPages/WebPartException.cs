using System;
using System.Runtime.Serialization;
using System.Web.UI.WebControls.WebParts;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002FAE RID: 12206
	[Serializable]
	internal class WebPartException : WebPartPageUserException
	{
		// Token: 0x0601D901 RID: 121089 RVA: 0x00A2ED6C File Offset: 0x00A2CF6C
		internal WebPartException(WebPart part, string message)
			: base(message)
		{
			this.SetPartInformation(part);
		}

		// Token: 0x0601D902 RID: 121090 RVA: 0x00A2ED7C File Offset: 0x00A2CF7C
		internal WebPartException(WebPart part, string message, Exception innerException)
			: base(message, innerException)
		{
			this.SetPartInformation(part);
		}

		// Token: 0x0601D903 RID: 121091 RVA: 0x00A2ED8D File Offset: 0x00A2CF8D
		protected WebPartException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		// Token: 0x1700982D RID: 38957
		// (get) Token: 0x0601D904 RID: 121092 RVA: 0x00A2ED97 File Offset: 0x00A2CF97
		internal string WebPartTypeName
		{
			get
			{
				return this._webPartTypeName;
			}
		}

		// Token: 0x0601D905 RID: 121093 RVA: 0x00A2EDA0 File Offset: 0x00A2CFA0
		private void SetPartInformation(WebPart part)
		{
			if (!part.IsStatic)
			{
				Type type = part.GetType();
				if (null != type)
				{
					this._webPartTypeName = type.Name;
				}
			}
		}

		// Token: 0x04018BB4 RID: 101300
		private string _webPartTypeName;
	}
}
