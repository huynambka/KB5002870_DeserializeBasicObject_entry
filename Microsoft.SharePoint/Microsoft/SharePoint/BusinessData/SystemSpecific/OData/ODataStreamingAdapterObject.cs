using System;
using System.IO;
using System.Security.Permissions;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.SystemSpecific;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.OData
{
	// Token: 0x0200379B RID: 14235
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal class ODataStreamingAdapterObject : IStreamingAdapterObject, IDisposable
	{
		// Token: 0x06020F7F RID: 135039 RVA: 0x00B6BB98 File Offset: 0x00B69D98
		public ODataStreamingAdapterObject(IBCSODataResponse response, IConnectionManager manager, ODataConnection connection, bool connectionExplicitlyManaged)
		{
			this.odataResponseMsg = response;
			this.connectionManager = manager;
			this.odataConnection = connection;
			this.explicitlyManaged = connectionExplicitlyManaged;
			this.stream = this.odataResponseMsg.GetStream();
		}

		// Token: 0x06020F80 RID: 135040 RVA: 0x00B6BBD0 File Offset: 0x00B69DD0
		~ODataStreamingAdapterObject()
		{
			this.Dispose(false);
		}

		// Token: 0x06020F81 RID: 135041 RVA: 0x00B6BC00 File Offset: 0x00B69E00
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06020F82 RID: 135042 RVA: 0x00B6BC0F File Offset: 0x00B69E0F
		public Stream GetStream()
		{
			if (this.disposed)
			{
				throw new ObjectDisposedException(base.GetType().FullName);
			}
			return this.stream;
		}

		// Token: 0x06020F83 RID: 135043 RVA: 0x00B6BC30 File Offset: 0x00B69E30
		protected virtual void Dispose(bool disposing)
		{
			if (!this.disposed)
			{
				if (disposing)
				{
					if (this.stream != null)
					{
						this.stream.Dispose();
						this.stream = null;
					}
					if (this.odataResponseMsg != null)
					{
						this.odataResponseMsg.Dispose();
						this.odataResponseMsg = null;
					}
					if (!this.explicitlyManaged)
					{
						this.connectionManager.CloseConnection(this.odataConnection);
					}
				}
				this.disposed = true;
			}
		}

		// Token: 0x0401ABD2 RID: 109522
		private IBCSODataResponse odataResponseMsg;

		// Token: 0x0401ABD3 RID: 109523
		private IConnectionManager connectionManager;

		// Token: 0x0401ABD4 RID: 109524
		private ODataConnection odataConnection;

		// Token: 0x0401ABD5 RID: 109525
		private bool explicitlyManaged;

		// Token: 0x0401ABD6 RID: 109526
		private Stream stream;

		// Token: 0x0401ABD7 RID: 109527
		private bool disposed;
	}
}
