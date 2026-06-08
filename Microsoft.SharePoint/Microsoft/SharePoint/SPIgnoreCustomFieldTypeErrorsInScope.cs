using System;

namespace Microsoft.SharePoint
{
	// Token: 0x02001417 RID: 5143
	internal class SPIgnoreCustomFieldTypeErrorsInScope : IDisposable
	{
		// Token: 0x0600CE8F RID: 52879 RVA: 0x005283B1 File Offset: 0x005265B1
		public SPIgnoreCustomFieldTypeErrorsInScope(SPFieldCollection collection)
		{
			this.m_collection = collection;
			this.m_prevValue = this.m_collection.IgnoreCustomFieldTypeErrors;
			this.m_collection.IgnoreCustomFieldTypeErrors = true;
		}

		// Token: 0x0600CE90 RID: 52880 RVA: 0x005283DD File Offset: 0x005265DD
		public void Dispose()
		{
			this.m_collection.IgnoreCustomFieldTypeErrors = this.m_prevValue;
		}

		// Token: 0x04008419 RID: 33817
		private SPFieldCollection m_collection;

		// Token: 0x0400841A RID: 33818
		private bool m_prevValue;
	}
}
