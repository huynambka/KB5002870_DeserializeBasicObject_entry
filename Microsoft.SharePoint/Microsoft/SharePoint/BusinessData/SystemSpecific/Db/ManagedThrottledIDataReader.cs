using System;
using System.Data;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.Infrastructure.Throttle;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.Db
{
	// Token: 0x0200376F RID: 14191
	internal class ManagedThrottledIDataReader : ThrottledIDataReader
	{
		// Token: 0x06020DEE RID: 134638 RVA: 0x00B627F8 File Offset: 0x00B609F8
		public ManagedThrottledIDataReader(IDataReader dataReader, ILoadController loadController, IConnectionManager connectionManager, IDbConnection connection, bool connectionExplicitlyManaged, IDbCommand dbCommand)
			: base(dataReader, loadController)
		{
			this.manager = connectionManager as DbConnectionManager;
			this.dbConnection = connection;
			this.explicitlyManaged = connectionExplicitlyManaged;
			this.command = dbCommand;
			this.disposed = false;
		}

		// Token: 0x06020DEF RID: 134639 RVA: 0x00B6282D File Offset: 0x00B60A2D
		public override void Close()
		{
			if (!this.managerConnectionClosed && !this.explicitlyManaged)
			{
				this.manager.CloseConnection(this.dbConnection);
				this.managerConnectionClosed = true;
			}
			base.Close();
		}

		// Token: 0x06020DF0 RID: 134640 RVA: 0x00B62860 File Offset: 0x00B60A60
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (!this.disposed)
				{
					if (!this.managerConnectionClosed && !this.explicitlyManaged)
					{
						this.manager.DecrementConnectionCounter();
					}
					if (disposing)
					{
						this.command.Dispose();
						this.command = null;
						this.disposed = true;
					}
				}
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		// Token: 0x0401AB31 RID: 109361
		private DbConnectionManager manager;

		// Token: 0x0401AB32 RID: 109362
		private IDbConnection dbConnection;

		// Token: 0x0401AB33 RID: 109363
		private bool explicitlyManaged;

		// Token: 0x0401AB34 RID: 109364
		private IDbCommand command;

		// Token: 0x0401AB35 RID: 109365
		private bool disposed;

		// Token: 0x0401AB36 RID: 109366
		private bool managerConnectionClosed;
	}
}
