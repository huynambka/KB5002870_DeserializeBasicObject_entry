using System;
using System.Net;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Navigation.REST
{
	// Token: 0x02001D3E RID: 7486
	[Serializable]
	internal sealed class NavigationServiceException : Exception
	{
		// Token: 0x06012885 RID: 75909 RVA: 0x0071B239 File Offset: 0x00719439
		private NavigationServiceException(SerializationInfo serializationInfo, StreamingContext streamingContext)
			: base(serializationInfo, streamingContext)
		{
		}

		// Token: 0x06012886 RID: 75910 RVA: 0x0071B243 File Offset: 0x00719443
		internal NavigationServiceException(HttpStatusCode httpStatusCode)
		{
			this.HttpStatusCode = httpStatusCode;
		}

		// Token: 0x06012887 RID: 75911 RVA: 0x0071B252 File Offset: 0x00719452
		internal NavigationServiceException(string message, HttpStatusCode httpStatusCode)
			: base(message)
		{
			this.HttpStatusCode = httpStatusCode;
		}

		// Token: 0x06012888 RID: 75912 RVA: 0x0071B262 File Offset: 0x00719462
		internal NavigationServiceException(string message, HttpStatusCode httpStatusCode, Exception innerException)
			: base(message, innerException)
		{
			this.HttpStatusCode = httpStatusCode;
		}

		// Token: 0x170059FC RID: 23036
		// (get) Token: 0x06012889 RID: 75913 RVA: 0x0071B273 File Offset: 0x00719473
		// (set) Token: 0x0601288A RID: 75914 RVA: 0x0071B27B File Offset: 0x0071947B
		internal HttpStatusCode HttpStatusCode { get; private set; }
	}
}
