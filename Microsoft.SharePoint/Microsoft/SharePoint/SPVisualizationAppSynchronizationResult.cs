using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x020011D5 RID: 4565
	[ClientCallableType(ServerTypeId = "CE91BEFA-B1C4-459E-BAC5-18CEB35E037C", IsBeta = true, Name = "VisualizationAppSynchronizationResult")]
	internal class SPVisualizationAppSynchronizationResult
	{
		// Token: 0x170036F1 RID: 14065
		// (get) Token: 0x0600B666 RID: 46694 RVA: 0x00493828 File Offset: 0x00491A28
		[ClientCallableProperty]
		public SPVisualizationAppMappedViewCollection AppMappedViews
		{
			get
			{
				if (this.m_appMappedViews == null)
				{
					this.m_appMappedViews = new SPVisualizationAppMappedViewCollection();
				}
				return this.m_appMappedViews;
			}
		}

		// Token: 0x170036F2 RID: 14066
		// (get) Token: 0x0600B667 RID: 46695 RVA: 0x00493843 File Offset: 0x00491A43
		// (set) Token: 0x0600B668 RID: 46696 RVA: 0x0049384B File Offset: 0x00491A4B
		[ClientCallableProperty(SetProperty = false)]
		public SPVisualizationAppSynchronizationStatus SynchronizationStatus { get; set; }

		// Token: 0x170036F3 RID: 14067
		// (get) Token: 0x0600B669 RID: 46697 RVA: 0x00493854 File Offset: 0x00491A54
		// (set) Token: 0x0600B66A RID: 46698 RVA: 0x0049385C File Offset: 0x00491A5C
		[ClientCallableProperty(SetProperty = false)]
		public string SynchronizationData { get; set; }

		// Token: 0x04006B1D RID: 27421
		private SPVisualizationAppMappedViewCollection m_appMappedViews;
	}
}
