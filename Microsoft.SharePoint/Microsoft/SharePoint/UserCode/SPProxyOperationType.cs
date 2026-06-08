using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.UserCode
{
	// Token: 0x02001F45 RID: 8005
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPProxyOperationType : SPAutoSerializingObject, IEquatable<SPProxyOperationType>
	{
		// Token: 0x17005F8E RID: 24462
		// (get) Token: 0x06013CF2 RID: 81138 RVA: 0x007AE8E4 File Offset: 0x007ACAE4
		public string AssemblyName
		{
			get
			{
				return this.assemblyName;
			}
		}

		// Token: 0x17005F8F RID: 24463
		// (get) Token: 0x06013CF3 RID: 81139 RVA: 0x007AE8EC File Offset: 0x007ACAEC
		public string TypeName
		{
			get
			{
				return this.typeName;
			}
		}

		// Token: 0x06013CF4 RID: 81140 RVA: 0x007AE8F4 File Offset: 0x007ACAF4
		public SPProxyOperationType()
		{
		}

		// Token: 0x06013CF5 RID: 81141 RVA: 0x007AE8FC File Offset: 0x007ACAFC
		public SPProxyOperationType(string assemblyName, string typeName)
		{
			this.assemblyName = assemblyName;
			this.typeName = typeName;
		}

		// Token: 0x06013CF6 RID: 81142 RVA: 0x007AE912 File Offset: 0x007ACB12
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public bool Equals(SPProxyOperationType other)
		{
			return other != null && string.Equals(this.AssemblyName, other.AssemblyName, StringComparison.Ordinal) && string.Equals(this.TypeName, other.TypeName, StringComparison.Ordinal);
		}

		// Token: 0x0400CF56 RID: 53078
		[Persisted]
		private string assemblyName;

		// Token: 0x0400CF57 RID: 53079
		[Persisted]
		private string typeName;
	}
}
