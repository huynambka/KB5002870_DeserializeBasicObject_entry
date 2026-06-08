using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.DistributedCaching
{
	// Token: 0x02001A38 RID: 6712
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[Serializable]
	public class SPDistributedCacheServerStillConfiguringException : SPDistributedCacheException
	{
		// Token: 0x06010D32 RID: 68914 RVA: 0x00681A9E File Offset: 0x0067FC9E
		public SPDistributedCacheServerStillConfiguringException()
			: this("Exception is thrown from SPDistributedCache internal execution!")
		{
		}

		// Token: 0x06010D33 RID: 68915 RVA: 0x00681AAB File Offset: 0x0067FCAB
		public SPDistributedCacheServerStillConfiguringException(string msg)
			: base(msg)
		{
		}

		// Token: 0x06010D34 RID: 68916 RVA: 0x00681AB4 File Offset: 0x0067FCB4
		public SPDistributedCacheServerStillConfiguringException(string msg, Exception e)
			: base(msg, e)
		{
		}

		// Token: 0x06010D35 RID: 68917 RVA: 0x00681ABE File Offset: 0x0067FCBE
		protected SPDistributedCacheServerStillConfiguringException(SerializationInfo serializationInfo, StreamingContext streamingContext)
			: base(serializationInfo, streamingContext)
		{
		}
	}
}
