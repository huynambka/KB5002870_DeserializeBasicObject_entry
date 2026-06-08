using System;

namespace Microsoft.SharePoint.IR
{
	// Token: 0x02001BCA RID: 7114
	internal interface IIRFactory
	{
		// Token: 0x06011A21 RID: 72225
		IIRStorage<IRCollection> CreateCollection();

		// Token: 0x06011A22 RID: 72226
		IIRStorage<IRReference> CreateReference();

		// Token: 0x06011A23 RID: 72227
		IIRStorage<IRReferenceCollection> CreateReferenceCollection();
	}
}
