using System;
using System.Security.Permissions;
using System.Xml.Serialization;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02001553 RID: 5459
	[XmlType(Namespace = "http://schemas.microsoft.com/sharepoint/soap/recordsrepository/")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class RecordsRepositoryProperty
	{
		// Token: 0x04008CC4 RID: 36036
		public string Name;

		// Token: 0x04008CC5 RID: 36037
		public string DisplayName;

		// Token: 0x04008CC6 RID: 36038
		public string Value;

		// Token: 0x04008CC7 RID: 36039
		public string Type;

		// Token: 0x04008CC8 RID: 36040
		public string Other;
	}
}
