using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Lifecycle;

namespace Microsoft.SharePoint.Packaging
{
	// Token: 0x02001D93 RID: 7571
	internal class SPConnectionStringDependency : SPAppDeploymentGroupDependency
	{
		// Token: 0x06012B13 RID: 76563 RVA: 0x00727BEE File Offset: 0x00725DEE
		internal SPConnectionStringDependency(IConnectionStringSource connectionStringSource, IConnectionStringDestination connectionStringDestination)
		{
			this.Source = connectionStringSource;
			this.Destination = connectionStringDestination;
		}

		// Token: 0x06012B14 RID: 76564 RVA: 0x00727C04 File Offset: 0x00725E04
		internal override void Exchange()
		{
			string text;
			string text2;
			Guid guid;
			this.Source.GetConnectionStringParts(out text, out text2, out guid);
			this.Destination.SetConnectionStringParts(text, text2, guid);
		}

		// Token: 0x06012B15 RID: 76565 RVA: 0x00727C30 File Offset: 0x00725E30
		internal override void Exchange(IEnumerable<Task> tasks)
		{
			Type type = this.Source.GetType();
			Type type2 = this.Destination.GetType();
			IConnectionStringSource connectionStringSource = null;
			IConnectionStringDestination connectionStringDestination = null;
			foreach (Task task in tasks)
			{
				Type type3 = task.GetType();
				if (type3.Equals(type))
				{
					connectionStringSource = (IConnectionStringSource)task;
				}
				else if (type3.Equals(type2))
				{
					connectionStringDestination = (IConnectionStringDestination)task;
				}
			}
			string text;
			string text2;
			Guid guid;
			connectionStringSource.GetConnectionStringParts(out text, out text2, out guid);
			connectionStringDestination.SetConnectionStringParts(text, text2, guid);
		}

		// Token: 0x06012B16 RID: 76566 RVA: 0x00727CDC File Offset: 0x00725EDC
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

		// Token: 0x17005A9F RID: 23199
		// (get) Token: 0x06012B17 RID: 76567 RVA: 0x00727D4C File Offset: 0x00725F4C
		// (set) Token: 0x06012B18 RID: 76568 RVA: 0x00727D54 File Offset: 0x00725F54
		internal IConnectionStringDestination Destination { get; set; }

		// Token: 0x17005AA0 RID: 23200
		// (get) Token: 0x06012B19 RID: 76569 RVA: 0x00727D5D File Offset: 0x00725F5D
		// (set) Token: 0x06012B1A RID: 76570 RVA: 0x00727D65 File Offset: 0x00725F65
		internal IConnectionStringSource Source { get; set; }
	}
}
