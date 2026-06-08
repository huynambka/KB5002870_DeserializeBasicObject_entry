using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x020014BF RID: 5311
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPPictureLibrary : SPDocumentLibrary
	{
		// Token: 0x0600D73B RID: 55099 RVA: 0x0054FE45 File Offset: 0x0054E045
		internal SPPictureLibrary(SPListCollection lists, object[,] arrListProps, uint iRow)
			: base(lists, arrListProps, iRow)
		{
		}

		// Token: 0x170041CF RID: 16847
		// (get) Token: 0x0600D73C RID: 55100 RVA: 0x0054FE50 File Offset: 0x0054E050
		public override bool UseFormsForDisplay
		{
			get
			{
				object obj = base.Properties["vti_UseFormsForDisplay"];
				return obj == null || (int)obj != 0;
			}
		}
	}
}
