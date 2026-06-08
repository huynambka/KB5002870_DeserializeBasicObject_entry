using System;
using System.Data;
using System.IO;
using System.Security.Permissions;
using Microsoft.BusinessData.SystemSpecific;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.Db
{
	// Token: 0x0200376B RID: 14187
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal class DbStreamingAdapterObject : IStreamingAdapterObject, IDisposable
	{
		// Token: 0x06020DA9 RID: 134569 RVA: 0x00B609E2 File Offset: 0x00B5EBE2
		public DbStreamingAdapterObject(Stream stream, IDataReader dataReader)
		{
			this.stream = stream;
			this.dataReader = dataReader;
		}

		// Token: 0x06020DAA RID: 134570 RVA: 0x00B609F8 File Offset: 0x00B5EBF8
		~DbStreamingAdapterObject()
		{
			this.Dispose(false);
		}

		// Token: 0x06020DAB RID: 134571 RVA: 0x00B60A28 File Offset: 0x00B5EC28
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06020DAC RID: 134572 RVA: 0x00B60A37 File Offset: 0x00B5EC37
		public Stream GetStream()
		{
			if (this.disposed)
			{
				throw new ObjectDisposedException(base.GetType().FullName);
			}
			return this.stream;
		}

		// Token: 0x06020DAD RID: 134573 RVA: 0x00B60A58 File Offset: 0x00B5EC58
		protected virtual void Dispose(bool disposing)
		{
			if (!this.disposed && disposing)
			{
				if (this.stream != null)
				{
					this.stream.Dispose();
				}
				this.dataReader.Close();
				this.dataReader.Dispose();
			}
			this.disposed = true;
		}

		// Token: 0x0401AB26 RID: 109350
		private Stream stream;

		// Token: 0x0401AB27 RID: 109351
		private IDataReader dataReader;

		// Token: 0x0401AB28 RID: 109352
		private bool disposed;
	}
}
