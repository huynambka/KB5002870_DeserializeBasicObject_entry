using System;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02001F40 RID: 8000
	internal class ScopedValidator : IDisposable
	{
		// Token: 0x06013CDC RID: 81116 RVA: 0x007AE3DC File Offset: 0x007AC5DC
		public ScopedValidator(IValidatable validatable)
		{
			this.validatable = validatable;
			this.validatable.Validate();
		}

		// Token: 0x06013CDD RID: 81117 RVA: 0x007AE3F6 File Offset: 0x007AC5F6
		public void Dispose()
		{
			if (this.disposed)
			{
				return;
			}
			this.disposed = true;
			this.validatable.Validate();
		}

		// Token: 0x0400CF4F RID: 53071
		private IValidatable validatable;

		// Token: 0x0400CF50 RID: 53072
		private bool disposed;
	}
}
