using System;
using System.Collections;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.Db
{
	// Token: 0x02003767 RID: 14183
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	internal class DbEntityInstanceEnumerator : MarshalByRefObject, IEnumerator, IDisposable, ICloseable
	{
		// Token: 0x06020D93 RID: 134547 RVA: 0x00B60384 File Offset: 0x00B5E584
		internal DbEntityInstanceEnumerator(IDataReader dataReader, ISharedEntityState sharedEntityState)
		{
			if (dataReader == null)
			{
				throw new ArgumentNullException("dataReader");
			}
			this.sharedEntityState = sharedEntityState;
			this.dataReader = dataReader;
			this.cachedCurrent = null;
		}

		// Token: 0x06020D94 RID: 134548 RVA: 0x00B603B0 File Offset: 0x00B5E5B0
		~DbEntityInstanceEnumerator()
		{
			this.Dispose(false);
		}

		// Token: 0x1700A72A RID: 42794
		// (get) Token: 0x06020D95 RID: 134549 RVA: 0x00B603E0 File Offset: 0x00B5E5E0
		public ISharedEntityState SharedEntityState
		{
			get
			{
				return this.sharedEntityState;
			}
		}

		// Token: 0x1700A72B RID: 42795
		// (get) Token: 0x06020D96 RID: 134550 RVA: 0x00B603E8 File Offset: 0x00B5E5E8
		public virtual object Current
		{
			get
			{
				if (this.cachedCurrent == null)
				{
					GenericAdapterObject genericAdapterObject = new GenericAdapterObject(this.dataReader.FieldCount);
					for (int i = 0; i < this.dataReader.FieldCount; i++)
					{
						string name = this.dataReader.GetName(i);
						Type fieldType = this.dataReader.GetFieldType(i);
						try
						{
							object obj = this.dataReader[name];
							if (obj == DBNull.Value)
							{
								obj = null;
							}
							int num = (int)SPUtility.GetObjectSize(obj);
							if (num > 0)
							{
								this.responseSize += (long)num;
							}
							if (obj == null || obj.GetType().Equals(fieldType) || obj.GetType().IsSubclassOf(fieldType))
							{
								genericAdapterObject[name] = obj;
							}
							else
							{
								if (!fieldType.Equals(typeof(string)))
								{
									throw new RuntimeException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DbEntityInstanceEnumerator_MismatchedFieldTypes"), new object[]
									{
										name,
										fieldType.FullName,
										obj.GetType().FullName
									}));
								}
								genericAdapterObject[name] = obj.ToString();
							}
						}
						catch (IndexOutOfRangeException ex)
						{
							throw new RuntimeException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DbEntityInstanceEnumerator_MissingField"), new object[] { name }), ex);
						}
					}
					this.cachedCurrent = genericAdapterObject;
				}
				return this.cachedCurrent;
			}
		}

		// Token: 0x06020D97 RID: 134551 RVA: 0x00B60568 File Offset: 0x00B5E768
		public void Reset()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06020D98 RID: 134552 RVA: 0x00B60570 File Offset: 0x00B5E770
		public virtual bool MoveNext()
		{
			this.cachedCurrent = null;
			bool flag = false;
			if (!this.dataReader.IsClosed)
			{
				flag = this.dataReader.Read();
				if (!flag)
				{
					this.dataReader.Close();
				}
			}
			return flag;
		}

		// Token: 0x06020D99 RID: 134553 RVA: 0x00B605B0 File Offset: 0x00B5E7B0
		protected virtual void Dispose(bool disposing)
		{
			if (!this.disposed)
			{
				this.disposed = true;
				SPBandwidthUsageMonitoredScope spbandwidthUsageMonitoredScope = new SPBandwidthUsageMonitoredScope(SPBandwidthUserComponentId.BCS, SPBandwidthAccessType.DB, null)
				{
					RequestContentLen = 0,
					ResponseContentLen = (int)this.responseSize,
					Result = 200
				};
				spbandwidthUsageMonitoredScope.Dispose();
			}
		}

		// Token: 0x06020D9A RID: 134554 RVA: 0x00B605FC File Offset: 0x00B5E7FC
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06020D9B RID: 134555 RVA: 0x00B6060B File Offset: 0x00B5E80B
		public void Close()
		{
			this.dataReader.Close();
		}

		// Token: 0x0401AB1B RID: 109339
		private IDataReader dataReader;

		// Token: 0x0401AB1C RID: 109340
		private ISharedEntityState sharedEntityState;

		// Token: 0x0401AB1D RID: 109341
		private bool disposed;

		// Token: 0x0401AB1E RID: 109342
		private GenericAdapterObject cachedCurrent;

		// Token: 0x0401AB1F RID: 109343
		private long responseSize;
	}
}
