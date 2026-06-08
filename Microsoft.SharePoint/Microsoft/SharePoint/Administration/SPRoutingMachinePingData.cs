using System;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B0A RID: 2826
	internal class SPRoutingMachinePingData : IComparable
	{
		// Token: 0x17002371 RID: 9073
		// (get) Token: 0x06007995 RID: 31125 RVA: 0x0038267E File Offset: 0x0038087E
		// (set) Token: 0x06007996 RID: 31126 RVA: 0x00382686 File Offset: 0x00380886
		public DateTime RemovedTime { get; set; }

		// Token: 0x17002372 RID: 9074
		// (get) Token: 0x06007997 RID: 31127 RVA: 0x0038268F File Offset: 0x0038088F
		// (set) Token: 0x06007998 RID: 31128 RVA: 0x00382697 File Offset: 0x00380897
		public int LastLogLevel { get; set; }

		// Token: 0x17002373 RID: 9075
		// (get) Token: 0x06007999 RID: 31129 RVA: 0x003826A0 File Offset: 0x003808A0
		// (set) Token: 0x0600799A RID: 31130 RVA: 0x003826A8 File Offset: 0x003808A8
		public string MachineName { get; set; }

		// Token: 0x0600799B RID: 31131 RVA: 0x003826B4 File Offset: 0x003808B4
		public int CompareTo(object obj)
		{
			SPRoutingMachinePingData sproutingMachinePingData = obj as SPRoutingMachinePingData;
			if (sproutingMachinePingData == null)
			{
				return 1;
			}
			return this.RemovedTime.CompareTo(sproutingMachinePingData.RemovedTime);
		}
	}
}
