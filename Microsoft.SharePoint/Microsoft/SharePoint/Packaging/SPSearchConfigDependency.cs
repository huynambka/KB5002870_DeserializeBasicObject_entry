using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Lifecycle;

namespace Microsoft.SharePoint.Packaging
{
	// Token: 0x02001DAA RID: 7594
	internal class SPSearchConfigDependency : SPAppDeploymentGroupDependency
	{
		// Token: 0x06012C47 RID: 76871 RVA: 0x0073065F File Offset: 0x0072E85F
		internal SPSearchConfigDependency(ISearchConfigSource searchConfigSource, ISearchConfigDestination searchConfigDestination)
		{
			this.Source = searchConfigSource;
			this.Destination = searchConfigDestination;
		}

		// Token: 0x06012C48 RID: 76872 RVA: 0x00730678 File Offset: 0x0072E878
		internal override void Exchange()
		{
			Guid searchConfigWebId = this.Source.GetSearchConfigWebId();
			this.Destination.SetSearchConfigWebId(searchConfigWebId);
		}

		// Token: 0x06012C49 RID: 76873 RVA: 0x007306A0 File Offset: 0x0072E8A0
		internal override void Exchange(IEnumerable<Task> tasks)
		{
			Type type = this.Source.GetType();
			Type type2 = this.Destination.GetType();
			ISearchConfigSource searchConfigSource = null;
			ISearchConfigDestination searchConfigDestination = null;
			foreach (Task task in tasks)
			{
				Type type3 = task.GetType();
				if (type3.Equals(type))
				{
					searchConfigSource = (ISearchConfigSource)task;
				}
				else if (type3.Equals(type2))
				{
					searchConfigDestination = (ISearchConfigDestination)task;
				}
			}
			if (searchConfigSource != null)
			{
				Guid searchConfigWebId = searchConfigSource.GetSearchConfigWebId();
				searchConfigDestination.SetSearchConfigWebId(searchConfigWebId);
			}
		}

		// Token: 0x06012C4A RID: 76874 RVA: 0x00730748 File Offset: 0x0072E948
		internal override IEnumerable<Task> GetDestinationTasks(IEnumerable<Task> tasks)
		{
			List<Task> list = new List<Task>();
			Type type = this.Destination.GetType();
			foreach (Task task in tasks)
			{
				Type type2 = task.GetType();
				if (type2.Equals(type))
				{
					list.Add(task);
				}
			}
			return list;
		}

		// Token: 0x17005AD3 RID: 23251
		// (get) Token: 0x06012C4B RID: 76875 RVA: 0x007307B8 File Offset: 0x0072E9B8
		// (set) Token: 0x06012C4C RID: 76876 RVA: 0x007307C0 File Offset: 0x0072E9C0
		internal ISearchConfigDestination Destination { get; set; }

		// Token: 0x17005AD4 RID: 23252
		// (get) Token: 0x06012C4D RID: 76877 RVA: 0x007307C9 File Offset: 0x0072E9C9
		// (set) Token: 0x06012C4E RID: 76878 RVA: 0x007307D1 File Offset: 0x0072E9D1
		internal ISearchConfigSource Source { get; set; }
	}
}
