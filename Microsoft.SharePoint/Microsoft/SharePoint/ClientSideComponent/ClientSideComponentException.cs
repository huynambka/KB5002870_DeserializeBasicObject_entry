using System;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x0200109D RID: 4253
	internal class ClientSideComponentException : Exception
	{
		// Token: 0x0600ABB7 RID: 43959 RVA: 0x00450DFE File Offset: 0x0044EFFE
		public ClientSideComponentException(ClientSideComponentException.ErrorType errorType, string message)
			: base(errorType.ToString() + " - " + message)
		{
			this.Error = errorType;
		}

		// Token: 0x0600ABB8 RID: 43960 RVA: 0x00450E23 File Offset: 0x0044F023
		public ClientSideComponentException(ClientSideComponentException.ErrorType errorType)
			: base(errorType.ToString())
		{
			this.Error = errorType;
		}

		// Token: 0x0600ABB9 RID: 43961 RVA: 0x00450E3D File Offset: 0x0044F03D
		public ClientSideComponentException(ClientSideComponentException.ErrorType errorType, string message, Exception innerException)
			: base(errorType.ToString() + " - " + message, innerException)
		{
			this.Error = errorType;
		}

		// Token: 0x17003408 RID: 13320
		// (get) Token: 0x0600ABBA RID: 43962 RVA: 0x00450E63 File Offset: 0x0044F063
		// (set) Token: 0x0600ABBB RID: 43963 RVA: 0x00450E6B File Offset: 0x0044F06B
		public ClientSideComponentException.ErrorType Error { get; private set; }

		// Token: 0x0200109E RID: 4254
		public enum ErrorType
		{
			// Token: 0x04006273 RID: 25203
			InvalidContext = 1,
			// Token: 0x04006274 RID: 25204
			InvalidComponentManifestList,
			// Token: 0x04006275 RID: 25205
			ComponentIdNotFound,
			// Token: 0x04006276 RID: 25206
			BuildIdNotFound,
			// Token: 0x04006277 RID: 25207
			NoComponentId
		}
	}
}
