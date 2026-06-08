using System;

namespace Microsoft.SharePoint.IR
{
	// Token: 0x02001BE7 RID: 7143
	internal class SPIRFactory : IIRFactory
	{
		// Token: 0x06011BD4 RID: 72660 RVA: 0x006DB9AD File Offset: 0x006D9BAD
		public SPIRFactory(SPWeb web)
		{
			this.web = web;
		}

		// Token: 0x06011BD5 RID: 72661 RVA: 0x006DB9BC File Offset: 0x006D9BBC
		public IIRStorage<IRCollection> CreateCollection()
		{
			return new SPIRCollection(this.web);
		}

		// Token: 0x06011BD6 RID: 72662 RVA: 0x006DB9C9 File Offset: 0x006D9BC9
		public IIRStorage<IRReference> CreateReference()
		{
			return new SPIRReference(this.web);
		}

		// Token: 0x06011BD7 RID: 72663 RVA: 0x006DB9D6 File Offset: 0x006D9BD6
		public IIRStorage<IRReferenceCollection> CreateReferenceCollection()
		{
			return new SPIRReferenceCollection(this.web);
		}

		// Token: 0x0400BA04 RID: 47620
		private SPWeb web;
	}
}
