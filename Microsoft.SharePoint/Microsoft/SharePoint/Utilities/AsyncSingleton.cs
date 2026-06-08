using System;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020010DB RID: 4315
	internal class AsyncSingleton<TDerived> where TDerived : new()
	{
		// Token: 0x17003486 RID: 13446
		// (get) Token: 0x0600ADA8 RID: 44456 RVA: 0x0045CE23 File Offset: 0x0045B023
		// (set) Token: 0x0600ADA9 RID: 44457 RVA: 0x0045CE2A File Offset: 0x0045B02A
		public static TDerived Singleton { get; private set; }

		// Token: 0x0600ADAA RID: 44458 RVA: 0x0045CE32 File Offset: 0x0045B032
		protected AsyncSingleton()
		{
		}

		// Token: 0x0600ADAB RID: 44459 RVA: 0x0045CE3C File Offset: 0x0045B03C
		private static void ThreadProcCreateSingleton(object state)
		{
			try
			{
				if (AsyncSingleton<TDerived>.Singleton == null)
				{
					ULS.SendTraceTag(17363743U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Verbose, "{0}: Attempting start", new object[] { typeof(TDerived).Name });
					TDerived tderived = ((default(TDerived) == null) ? new TDerived() : default(TDerived));
					AsyncSingleton<TDerived>.Singleton = tderived;
					ULS.SendTraceTag(17363744U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Verbose, "{0}: Start success", new object[] { typeof(TDerived).Name });
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(17363745U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.High, "{0}: Failed to start with error: {1}", new object[]
				{
					typeof(TDerived).Name,
					ex
				});
				AsyncSingleton<TDerived>.m_createSingletonTimer.Change(15000, -1);
			}
		}

		// Token: 0x040063B4 RID: 25524
		private static Timer m_createSingletonTimer = new Timer(new TimerCallback(AsyncSingleton<TDerived>.ThreadProcCreateSingleton), null, 0, -1);
	}
}
