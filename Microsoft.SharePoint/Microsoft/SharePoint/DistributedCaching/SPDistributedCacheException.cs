using System;
using System.Reflection;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.DistributedCaching
{
	// Token: 0x02001A2A RID: 6698
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	public class SPDistributedCacheException : Exception
	{
		// Token: 0x06010CFA RID: 68858 RVA: 0x00681836 File Offset: 0x0067FA36
		public SPDistributedCacheException()
			: this("Exception is thrown from SPDistributedCache internal execution!")
		{
		}

		// Token: 0x06010CFB RID: 68859 RVA: 0x00681843 File Offset: 0x0067FA43
		public SPDistributedCacheException(string msg)
			: this(msg, null)
		{
		}

		// Token: 0x06010CFC RID: 68860 RVA: 0x0068184D File Offset: 0x0067FA4D
		[FileIOPermission(SecurityAction.Assert, AllFiles = FileIOPermissionAccess.PathDiscovery)]
		public SPDistributedCacheException(string msg, Exception e)
			: base(msg, e)
		{
			base.Source = Assembly.GetAssembly(base.GetType()).GetName().Name;
		}

		// Token: 0x06010CFD RID: 68861 RVA: 0x00681872 File Offset: 0x0067FA72
		protected SPDistributedCacheException(SerializationInfo serializationInfo, StreamingContext streamingContext)
			: base(serializationInfo, streamingContext)
		{
		}
	}
}
