using System;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020010F6 RID: 4342
	internal class AsyncSingletonWrapper<TObject> : AsyncSingleton<AsyncSingletonWrapper<TObject>> where TObject : new()
	{
		// Token: 0x170034D2 RID: 13522
		// (get) Token: 0x0600AEE2 RID: 44770 RVA: 0x0046673C File Offset: 0x0046493C
		public new static TObject Singleton
		{
			get
			{
				if (AsyncSingleton<AsyncSingletonWrapper<TObject>>.Singleton == null)
				{
					return default(TObject);
				}
				return AsyncSingleton<AsyncSingletonWrapper<TObject>>.Singleton.m_object;
			}
		}

		// Token: 0x04006433 RID: 25651
		private TObject m_object = ((default(TObject) == null) ? new TObject() : default(TObject));
	}
}
