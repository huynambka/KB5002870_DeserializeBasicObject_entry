using System;
using System.Collections;
using System.Collections.Generic;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02001722 RID: 5922
	[ClientCallableType(Name = "WebPartDefinitionCollection", ServerTypeId = "{01c986b2-57a6-49fb-b8f1-df159f5b2349}", CollectionChildItemType = typeof(SPWebPartDefinition), SampleUrl = "{apiroot}/web/getfilebyserverrelativeurl({FileRelativeUrl})/GetLimitedWebPartManager({PersonalizationScopeId})/WebParts")]
	internal class SPWebPartDefinitionCollection : IEnumerable<SPWebPartDefinition>, IEnumerable
	{
		// Token: 0x0600F500 RID: 62720 RVA: 0x005FC2E1 File Offset: 0x005FA4E1
		internal SPWebPartDefinitionCollection(SPLimitedWebPartCollection webParts)
		{
			this.m_webParts = webParts;
		}

		// Token: 0x17004B91 RID: 19345
		// (get) Token: 0x0600F501 RID: 62721 RVA: 0x005FC2F0 File Offset: 0x005FA4F0
		public int Count
		{
			get
			{
				return this.m_webParts.Count;
			}
		}

		// Token: 0x0600F502 RID: 62722 RVA: 0x005FC400 File Offset: 0x005FA600
		public IEnumerator<SPWebPartDefinition> GetEnumerator()
		{
			for (int i = 0; i < this.m_webParts.Count; i++)
			{
				WebPart webPart = this.m_webParts[i];
				Guid id = this.m_webParts.LimitedWebPartManager.GetStorageKey(webPart);
				yield return new SPWebPartDefinition(id, webPart, this.m_webParts.LimitedWebPartManager);
			}
			yield break;
		}

		// Token: 0x0600F503 RID: 62723 RVA: 0x005FC41C File Offset: 0x005FA61C
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x17004B92 RID: 19346
		public SPWebPartDefinition this[Guid id]
		{
			[ClientCallableMethod(Name = "GetById", CacheReturnValue = true, OperationType = OperationType.Read)]
			get
			{
				WebPart webPart = this.m_webParts[id];
				return new SPWebPartDefinition(id, webPart, this.m_webParts.LimitedWebPartManager);
			}
		}

		// Token: 0x17004B93 RID: 19347
		public SPWebPartDefinition this[string controlId]
		{
			[ClientCallableExceptionConstraint(FixedId = "System.ArgumentOutOfRangeException$0", ErrorType = typeof(ArgumentOutOfRangeException), Condition = "There is no WebPartDefinition object in the collection with a ControlId property equal to the controlId parameter.")]
			[ClientCallableMethod(Name = "GetByControlId", CacheReturnValue = true, OperationType = OperationType.Read)]
			get
			{
				WebPart webPart = this.m_webParts[controlId];
				if (webPart == null)
				{
					throw new ArgumentOutOfRangeException("controlId");
				}
				Guid storageKey = WSSProps.GetStorageKey(webPart, this.m_webParts.LimitedWebPartManager.WebPartManager.AttachedProperties);
				return new SPWebPartDefinition(storageKey, webPart, this.m_webParts.LimitedWebPartManager);
			}
		}

		// Token: 0x04009824 RID: 38948
		private SPLimitedWebPartCollection m_webParts;
	}
}
