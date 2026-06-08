using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x02001479 RID: 5241
	[ClientCallableType(Name = "FileCollectionAddParameters", ServerTypeId = "{19ECCEE3-91D5-4335-9AFC-CD7FE47E5493}", ValueObject = true, IsBeta = true)]
	internal sealed class SPFileCollectionAddParameters_Client
	{
		// Token: 0x1700409F RID: 16543
		// (get) Token: 0x0600D3CE RID: 54222 RVA: 0x00541A59 File Offset: 0x0053FC59
		// (set) Token: 0x0600D3CF RID: 54223 RVA: 0x00541A61 File Offset: 0x0053FC61
		[ClientCallable]
		public bool Overwrite { get; set; }

		// Token: 0x170040A0 RID: 16544
		// (get) Token: 0x0600D3D0 RID: 54224 RVA: 0x00541A6A File Offset: 0x0053FC6A
		// (set) Token: 0x0600D3D1 RID: 54225 RVA: 0x00541A72 File Offset: 0x0053FC72
		[ClientCallable]
		public bool EnsureUniqueFileName { get; set; }
	}
}
