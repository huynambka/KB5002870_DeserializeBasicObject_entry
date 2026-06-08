using System;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001643 RID: 5699
	internal class SPSecurityOnOperationScope : IDisposable
	{
		// Token: 0x0600E7F4 RID: 59380 RVA: 0x005AFFC5 File Offset: 0x005AE1C5
		internal SPSecurityOnOperationScope(SPSecurity.SPOperationCode code, SPSecurableObject obj)
		{
			SPSecurity.ValidateSecurityOnOperation(code, obj);
			this.PushParent();
		}

		// Token: 0x170046C5 RID: 18117
		// (get) Token: 0x0600E7F5 RID: 59381 RVA: 0x005AFFDC File Offset: 0x005AE1DC
		internal static SPSecurityOnOperationScope Current
		{
			get
			{
				return SPThreadContext.GetWithoutCreating<SPSecurityOnOperationScope>();
			}
		}

		// Token: 0x170046C6 RID: 18118
		// (get) Token: 0x0600E7F6 RID: 59382 RVA: 0x005AFFF0 File Offset: 0x005AE1F0
		internal SPSecurityOnOperationScope Parent
		{
			get
			{
				return this.m_Parent;
			}
		}

		// Token: 0x0600E7F7 RID: 59383 RVA: 0x005AFFF8 File Offset: 0x005AE1F8
		public void Dispose()
		{
			this.Dispose(true);
		}

		// Token: 0x0600E7F8 RID: 59384 RVA: 0x005B0001 File Offset: 0x005AE201
		protected virtual void Dispose(bool disposing)
		{
			if (this.m_Disposed)
			{
				return;
			}
			this.OnDisposing();
			if (disposing)
			{
				GC.SuppressFinalize(this);
			}
		}

		// Token: 0x0600E7F9 RID: 59385 RVA: 0x005B001B File Offset: 0x005AE21B
		protected virtual void OnDisposing()
		{
			this.PopParent();
			this.m_Disposed = true;
		}

		// Token: 0x0600E7FA RID: 59386 RVA: 0x005B002A File Offset: 0x005AE22A
		private void PushParent()
		{
			this.m_Parent = SPSecurityOnOperationScope.Current;
			if (this.m_Parent != null)
			{
				this.m_NestingLevel = this.m_Parent.m_NestingLevel + 1;
			}
			this.SetScopeInContext(this);
		}

		// Token: 0x0600E7FB RID: 59387 RVA: 0x005B0059 File Offset: 0x005AE259
		private void PopParent()
		{
			this.SetScopeInContext(this.m_Parent);
		}

		// Token: 0x0600E7FC RID: 59388 RVA: 0x005B0067 File Offset: 0x005AE267
		private void SetScopeInContext(SPSecurityOnOperationScope scope)
		{
			SPThreadContext.Set<SPSecurityOnOperationScope>(scope);
		}

		// Token: 0x040091E7 RID: 37351
		private bool m_Disposed;

		// Token: 0x040091E8 RID: 37352
		private SPSecurityOnOperationScope m_Parent;

		// Token: 0x040091E9 RID: 37353
		private int m_NestingLevel;
	}
}
