using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000F54 RID: 3924
	[DebuggerStepThrough]
	[MessageContract(IsWrapped = false)]
	[GeneratedCode("System.ServiceModel", "3.0.0.0")]
	internal class GetUserAvailabilityRequest
	{
		// Token: 0x06009F48 RID: 40776 RVA: 0x0040D4C5 File Offset: 0x0040B6C5
		public GetUserAvailabilityRequest()
		{
		}

		// Token: 0x06009F49 RID: 40777 RVA: 0x0040D4CD File Offset: 0x0040B6CD
		public GetUserAvailabilityRequest(SerializedSecurityContextType SerializedSecurityContext, AvailabilityProxyRequestType ProxyRequestTypeHeader, GetUserAvailabilityRequestType GetUserAvailabilityRequest1)
		{
			this.SerializedSecurityContext = SerializedSecurityContext;
			this.ProxyRequestTypeHeader = ProxyRequestTypeHeader;
			this.GetUserAvailabilityRequest1 = GetUserAvailabilityRequest1;
		}

		// Token: 0x04005BAF RID: 23471
		[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
		public SerializedSecurityContextType SerializedSecurityContext;

		// Token: 0x04005BB0 RID: 23472
		[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
		public AvailabilityProxyRequestType ProxyRequestTypeHeader;

		// Token: 0x04005BB1 RID: 23473
		[MessageBodyMember(Name = "GetUserAvailabilityRequest", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages", Order = 0)]
		public GetUserAvailabilityRequestType GetUserAvailabilityRequest1;
	}
}
