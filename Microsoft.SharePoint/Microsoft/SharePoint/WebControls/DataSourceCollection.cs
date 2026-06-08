using System;
using System.Collections;
using System.Security.Permissions;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002D00 RID: 11520
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class DataSourceCollection : CollectionBase
	{
		// Token: 0x17009160 RID: 37216
		public IDataSource this[int index]
		{
			get
			{
				return (IDataSource)base.List[index];
			}
		}

		// Token: 0x0601BDF0 RID: 114160 RVA: 0x00977DA9 File Offset: 0x00975FA9
		public int Add(IDataSource item)
		{
			return base.List.Add(item);
		}
	}
}
