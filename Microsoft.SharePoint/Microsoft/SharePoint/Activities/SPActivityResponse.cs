using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Activities
{
	// Token: 0x02000226 RID: 550
	[ClientCallableType(Name = "ActivityClientResponse", ServerTypeId = "3356F279-C9C6-430D-AF57-8126E82B8BC5", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal sealed class SPActivityResponse
	{
		// Token: 0x06001D2B RID: 7467 RVA: 0x001C7319 File Offset: 0x001C5519
		internal SPActivityResponse()
		{
			this.Status = SPActivityResponse.SPActivityResponseStatus.Success;
		}

		// Token: 0x170006DD RID: 1757
		// (get) Token: 0x06001D2C RID: 7468 RVA: 0x001C7328 File Offset: 0x001C5528
		// (set) Token: 0x06001D2D RID: 7469 RVA: 0x001C7330 File Offset: 0x001C5530
		[ClientCallable(Name = "status")]
		public SPActivityResponse.SPActivityResponseStatus Status { get; set; }

		// Token: 0x170006DE RID: 1758
		// (get) Token: 0x06001D2E RID: 7470 RVA: 0x001C7339 File Offset: 0x001C5539
		// (set) Token: 0x06001D2F RID: 7471 RVA: 0x001C7341 File Offset: 0x001C5541
		[ClientCallable(Name = "message")]
		public string Message { get; set; }

		// Token: 0x170006DF RID: 1759
		// (get) Token: 0x06001D30 RID: 7472 RVA: 0x001C734A File Offset: 0x001C554A
		// (set) Token: 0x06001D31 RID: 7473 RVA: 0x001C7352 File Offset: 0x001C5552
		[ClientCallable(Name = "id")]
		public Guid Id { get; set; }

		// Token: 0x170006E0 RID: 1760
		// (get) Token: 0x06001D32 RID: 7474 RVA: 0x001C735B File Offset: 0x001C555B
		// (set) Token: 0x06001D33 RID: 7475 RVA: 0x001C7363 File Offset: 0x001C5563
		[ClientCallable(Name = "serverId")]
		public string ServerId { get; set; }

		// Token: 0x02000227 RID: 551
		[ClientCallableType]
		public enum SPActivityResponseStatus
		{
			// Token: 0x040013E5 RID: 5093
			Success,
			// Token: 0x040013E6 RID: 5094
			UnknownError,
			// Token: 0x040013E7 RID: 5095
			BadRequest,
			// Token: 0x040013E8 RID: 5096
			AccessDenied,
			// Token: 0x040013E9 RID: 5097
			ActivityNotFound,
			// Token: 0x040013EA RID: 5098
			ActivityAlreadyExists,
			// Token: 0x040013EB RID: 5099
			Disabled,
			// Token: 0x040013EC RID: 5100
			InternalError
		}
	}
}
