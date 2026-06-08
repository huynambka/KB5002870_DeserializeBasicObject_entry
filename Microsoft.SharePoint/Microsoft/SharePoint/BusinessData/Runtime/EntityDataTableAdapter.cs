using System;
using System.Data;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Runtime
{
	// Token: 0x020036F8 RID: 14072
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal class EntityDataTableAdapter
	{
		// Token: 0x06020893 RID: 133267 RVA: 0x00B46378 File Offset: 0x00B44578
		public EntityDataTableAdapter(IEntityInstanceEnumerator dataSource)
		{
			if (dataSource == null)
			{
				throw new ArgumentNullException("dataSource");
			}
			this.Initialize(dataSource, 0U, -1);
		}

		// Token: 0x06020894 RID: 133268 RVA: 0x00B46397 File Offset: 0x00B44597
		public EntityDataTableAdapter(IEntityInstanceEnumerator dataSource, bool createSerializedIdColumn)
		{
			this.createSerializedIdColumn = createSerializedIdColumn;
			if (dataSource == null)
			{
				throw new ArgumentNullException("dataSource");
			}
			this.Initialize(dataSource, 0U, -1);
		}

		// Token: 0x06020895 RID: 133269 RVA: 0x00B463BD File Offset: 0x00B445BD
		public EntityDataTableAdapter(IEntityInstanceEnumerator dataSource, int rowCount)
		{
			if (dataSource == null)
			{
				throw new ArgumentNullException("dataSource");
			}
			this.Initialize(dataSource, 0U, rowCount);
		}

		// Token: 0x06020896 RID: 133270 RVA: 0x00B463DC File Offset: 0x00B445DC
		public EntityDataTableAdapter(IEntityInstanceEnumerator dataSource, int rowCount, bool createSerializedIdColumn)
		{
			this.createSerializedIdColumn = createSerializedIdColumn;
			if (dataSource == null)
			{
				throw new ArgumentNullException("dataSource");
			}
			this.Initialize(dataSource, 0U, rowCount);
		}

		// Token: 0x06020897 RID: 133271 RVA: 0x00B46402 File Offset: 0x00B44602
		public EntityDataTableAdapter(IEntityInstanceEnumerator dataSource, uint offsetFromStart, int rowCount)
		{
			if (dataSource == null)
			{
				throw new ArgumentNullException("dataSource");
			}
			this.Initialize(dataSource, offsetFromStart, rowCount);
		}

		// Token: 0x06020898 RID: 133272 RVA: 0x00B46421 File Offset: 0x00B44621
		public EntityDataTableAdapter(IEntityInstanceEnumerator dataSource, uint offsetFromStart, int rowCount, bool createSerializedIdColumn)
		{
			this.createSerializedIdColumn = createSerializedIdColumn;
			if (dataSource == null)
			{
				throw new ArgumentNullException("dataSource");
			}
			this.Initialize(dataSource, offsetFromStart, rowCount);
		}

		// Token: 0x06020899 RID: 133273 RVA: 0x00B46448 File Offset: 0x00B44648
		private void Initialize(IEntityInstanceEnumerator givenDataSource, uint offsetFromStart, int rowCount)
		{
			this.sharedEntityState = givenDataSource.SharedEntityState;
			this.dataSource = givenDataSource;
			try
			{
				this.dataTable = givenDataSource.SharedEntityState.DataTableForm.Clone();
				if (this.createSerializedIdColumn)
				{
					this.dataTable.Columns.Add(new DataColumn("BdcIdentity", typeof(string)));
				}
				this.Populate(offsetFromStart, rowCount);
			}
			finally
			{
				givenDataSource.Close();
			}
		}

		// Token: 0x1700A5FD RID: 42493
		// (get) Token: 0x0602089A RID: 133274 RVA: 0x00B464CC File Offset: 0x00B446CC
		public DataTable EntitiesAsDataTable
		{
			get
			{
				return this.dataTable;
			}
		}

		// Token: 0x1700A5FE RID: 42494
		public IEntityInstance this[int index]
		{
			get
			{
				IEntityInstance entityInstance = null;
				try
				{
					entityInstance = new AbstractEntityInstance((SharedEntityState)this.sharedEntityState, this.dataTable.Rows[index]);
				}
				catch (TargetInvocationException ex)
				{
					if (PortalLog.ShouldLog(PortalLogLevel.Critical, ULSCat.msoulscat_SPS_BusinessData))
					{
						PortalLog.LogStringTag(0, ULSCat.msoulscat_SPS_BusinessData, "Error while instantiating IEntityInstance in EntityDataTableAdapter", new object[0]);
						Exception ex2 = ex;
						int num = 1;
						while (ex2 != null)
						{
							PortalLog.LogStringTag(0, ULSCat.msoulscat_SPS_BusinessData, "Inner exception " + num + ": ", new object[0]);
							PortalLog.LogStringTag(0, ULSCat.msoulscat_SPS_BusinessData, ex2.ToString(), new object[0]);
							ex2 = ex2.InnerException;
							num++;
						}
					}
					throw ex.InnerException;
				}
				return entityInstance;
			}
		}

		// Token: 0x0602089C RID: 133276 RVA: 0x00B46594 File Offset: 0x00B44794
		private void Populate(uint offsetFromStart, int rowCount)
		{
			if (rowCount < 0)
			{
				rowCount = int.MaxValue;
			}
			int num = 0;
			while ((long)num < (long)((ulong)offsetFromStart) && this.dataSource.MoveNext())
			{
				num++;
			}
			int num2 = 0;
			while (this.dataSource.MoveNext() && num2 < rowCount)
			{
				IDataRowProvider dataRowProvider = this.dataSource.Current as IDataRowProvider;
				dataRowProvider.EntityAsFormattedDataRow(this.dataTable);
				num2++;
			}
		}

		// Token: 0x0401A987 RID: 108935
		public const string ColNameSerializedId = "BdcIdentity";

		// Token: 0x0401A988 RID: 108936
		private const int ALL_ROWS_SENTINEL = -1;

		// Token: 0x0401A989 RID: 108937
		private ISharedEntityState sharedEntityState;

		// Token: 0x0401A98A RID: 108938
		private IEntityInstanceEnumerator dataSource;

		// Token: 0x0401A98B RID: 108939
		private DataTable dataTable;

		// Token: 0x0401A98C RID: 108940
		private bool createSerializedIdColumn;
	}
}
