using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000890 RID: 2192
	internal sealed class SPDatabasePermissionsException : Exception
	{
		// Token: 0x060059BD RID: 22973 RVA: 0x002B22E5 File Offset: 0x002B04E5
		internal SPDatabasePermissionsException()
			: base(SPResource.GetString("DatabasePermissionsException", new object[0]))
		{
		}

		// Token: 0x060059BE RID: 22974 RVA: 0x002B22FD File Offset: 0x002B04FD
		private SPDatabasePermissionsException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
