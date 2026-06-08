using System;
using System.Collections.Specialized;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;

namespace Microsoft.SharePoint.BusinessData.Runtime
{
	// Token: 0x020036EB RID: 14059
	internal class AssociatedIdSet : MarshalByRefObject, IAssociatedIdSet
	{
		// Token: 0x0602083A RID: 133178 RVA: 0x00B42DF4 File Offset: 0x00B40FF4
		internal AssociatedIdSet(int numberOfSources)
		{
			this.sourceIds = new HybridDictionary(numberOfSources);
		}

		// Token: 0x0602083B RID: 133179 RVA: 0x00B42E08 File Offset: 0x00B41008
		public Identity GetSourceIdentity(IEntity source)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			return (Identity)this.sourceIds[source.Id];
		}

		// Token: 0x0602083C RID: 133180 RVA: 0x00B42E33 File Offset: 0x00B41033
		public Identity GetDestinationIdentity()
		{
			return this.destinationId;
		}

		// Token: 0x0602083D RID: 133181 RVA: 0x00B42E3B File Offset: 0x00B4103B
		internal void SetDestinationIdentity(Identity id)
		{
			this.destinationId = id;
		}

		// Token: 0x0602083E RID: 133182 RVA: 0x00B42E44 File Offset: 0x00B41044
		internal void SetSourceIdentity(IEntity source, Identity id)
		{
			this.sourceIds.Add(source.Id, id);
		}

		// Token: 0x0401A954 RID: 108884
		private Identity destinationId;

		// Token: 0x0401A955 RID: 108885
		private HybridDictionary sourceIds;
	}
}
