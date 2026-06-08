using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.Runtime
{
	// Token: 0x020036FA RID: 14074
	internal class EntityInstanceEnumeratorBase : MarshalByRefObject, IEntityInstanceEnumerator, IEnumerator<IEntityInstance>, IDisposable, IEnumerator, ICloseable
	{
		// Token: 0x0602089D RID: 133277 RVA: 0x00B465FE File Offset: 0x00B447FE
		public EntityInstanceEnumeratorBase(IEnumerator lobAdapterEnumerator, ISharedEntityState sharedEntityState)
		{
			if (lobAdapterEnumerator == null)
			{
				this.enumeratorFromAdapter = new object[0].GetEnumerator();
			}
			else
			{
				this.enumeratorFromAdapter = lobAdapterEnumerator;
			}
			this.sharedEntityState = sharedEntityState;
		}

		// Token: 0x0602089E RID: 133278 RVA: 0x00B4662C File Offset: 0x00B4482C
		~EntityInstanceEnumeratorBase()
		{
			this.Dispose(false);
		}

		// Token: 0x1700A5FF RID: 42495
		// (get) Token: 0x0602089F RID: 133279 RVA: 0x00B4665C File Offset: 0x00B4485C
		public ISharedEntityState SharedEntityState
		{
			get
			{
				return this.sharedEntityState;
			}
		}

		// Token: 0x1700A600 RID: 42496
		// (get) Token: 0x060208A0 RID: 133280 RVA: 0x00B46664 File Offset: 0x00B44864
		object IEnumerator.Current
		{
			get
			{
				return this.Current;
			}
		}

		// Token: 0x1700A601 RID: 42497
		// (get) Token: 0x060208A1 RID: 133281 RVA: 0x00B4666C File Offset: 0x00B4486C
		public virtual IEntityInstance Current
		{
			get
			{
				if (this.cachedCurrent == null)
				{
					if (this.enumeratorFromAdapter == null)
					{
						throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_EntityInstanceEnumerator_EnumeratorIsClosed"));
					}
					IEntityInstance entityInstance = null;
					try
					{
						entityInstance = new AbstractEntityInstance((SharedEntityState)this.sharedEntityState, this.enumeratorFromAdapter.Current);
					}
					catch (TargetInvocationException ex)
					{
						if (PortalLog.ShouldLog(PortalLogLevel.Critical, ULSCat.msoulscat_SPS_BusinessData))
						{
							PortalLog.LogStringTag(0, ULSCat.msoulscat_SPS_BusinessData, "Error while instantiating IEntityInstance in EntityInstanceEnumeratorBase: ", new object[0]);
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
					this.cachedCurrent = entityInstance;
				}
				return this.cachedCurrent;
			}
		}

		// Token: 0x060208A2 RID: 133282 RVA: 0x00B4675C File Offset: 0x00B4495C
		public virtual void Reset()
		{
			throw new NotSupportedException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_EntityInstanceEnumeratorBase_cs0"));
		}

		// Token: 0x060208A3 RID: 133283 RVA: 0x00B46774 File Offset: 0x00B44974
		public virtual bool MoveNext()
		{
			this.cachedCurrent = null;
			if (this.enumeratorFromAdapter == null)
			{
				throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_EntityInstanceEnumerator_EnumeratorIsClosed"));
			}
			bool flag;
			do
			{
				flag = this.enumeratorFromAdapter.MoveNext();
			}
			while (flag && this.enumeratorFromAdapter.Current == null);
			return flag;
		}

		// Token: 0x060208A4 RID: 133284 RVA: 0x00B467C2 File Offset: 0x00B449C2
		protected virtual void Dispose(bool disposing)
		{
			if (!this.disposed)
			{
				this.disposed = true;
				if (disposing)
				{
					this.Close();
				}
			}
		}

		// Token: 0x060208A5 RID: 133285 RVA: 0x00B467DC File Offset: 0x00B449DC
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x060208A6 RID: 133286 RVA: 0x00B467EC File Offset: 0x00B449EC
		public virtual void Close()
		{
			ICloseable closeable = this.enumeratorFromAdapter as ICloseable;
			if (closeable != null)
			{
				closeable.Close();
			}
			IDisposable disposable = this.enumeratorFromAdapter as IDisposable;
			if (disposable != null)
			{
				disposable.Dispose();
			}
			this.enumeratorFromAdapter = null;
		}

		// Token: 0x0401A992 RID: 108946
		private bool disposed;

		// Token: 0x0401A993 RID: 108947
		private ISharedEntityState sharedEntityState;

		// Token: 0x0401A994 RID: 108948
		private IEntityInstance cachedCurrent;

		// Token: 0x0401A995 RID: 108949
		private IEnumerator enumeratorFromAdapter;
	}
}
