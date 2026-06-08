using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x0200136B RID: 4971
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPEventContext
	{
		// Token: 0x0600C697 RID: 50839 RVA: 0x004FE2E0 File Offset: 0x004FC4E0
		internal SPEventContext(byte[] receiverId, byte[] contextType, byte[] contextEventType, byte[] contextId, byte[] contextObjectId, byte[] contextCollectionId)
		{
			this.m_receiverId = ((receiverId != null) ? new Guid(receiverId) : Guid.Empty);
			this.m_contextType = ((contextType != null) ? new Guid(contextType) : Guid.Empty);
			this.m_contextEventType = ((contextEventType != null) ? new Guid(contextEventType) : Guid.Empty);
			this.m_contextId = ((contextId != null) ? new Guid(contextId) : Guid.Empty);
			this.m_contextObjectId = ((contextObjectId != null) ? new Guid(contextObjectId) : Guid.Empty);
			this.m_contextCollectionId = ((contextCollectionId != null) ? new Guid(contextCollectionId) : Guid.Empty);
		}

		// Token: 0x0600C698 RID: 50840 RVA: 0x004FE37D File Offset: 0x004FC57D
		internal SPEventContext(Guid receiverId, Guid contextType, Guid contextEventType, Guid contextId, Guid contextObjectId, Guid contextCollectionId)
		{
			this.m_receiverId = receiverId;
			this.m_contextType = contextType;
			this.m_contextEventType = contextEventType;
			this.m_contextId = contextId;
			this.m_contextObjectId = contextObjectId;
			this.m_contextCollectionId = contextCollectionId;
		}

		// Token: 0x17003C0B RID: 15371
		// (get) Token: 0x0600C699 RID: 50841 RVA: 0x004FE3B2 File Offset: 0x004FC5B2
		public Guid ReceiverId
		{
			get
			{
				return this.m_receiverId;
			}
		}

		// Token: 0x17003C0C RID: 15372
		// (get) Token: 0x0600C69A RID: 50842 RVA: 0x004FE3BA File Offset: 0x004FC5BA
		public Guid ContextType
		{
			get
			{
				return this.m_contextType;
			}
		}

		// Token: 0x17003C0D RID: 15373
		// (get) Token: 0x0600C69B RID: 50843 RVA: 0x004FE3C2 File Offset: 0x004FC5C2
		public Guid ContextEventType
		{
			get
			{
				return this.m_contextEventType;
			}
		}

		// Token: 0x17003C0E RID: 15374
		// (get) Token: 0x0600C69C RID: 50844 RVA: 0x004FE3CA File Offset: 0x004FC5CA
		public Guid ContextId
		{
			get
			{
				return this.m_contextId;
			}
		}

		// Token: 0x17003C0F RID: 15375
		// (get) Token: 0x0600C69D RID: 50845 RVA: 0x004FE3D2 File Offset: 0x004FC5D2
		public Guid ContextObjectId
		{
			get
			{
				return this.m_contextObjectId;
			}
		}

		// Token: 0x17003C10 RID: 15376
		// (get) Token: 0x0600C69E RID: 50846 RVA: 0x004FE3DA File Offset: 0x004FC5DA
		public Guid ContextCollectionId
		{
			get
			{
				return this.m_contextCollectionId;
			}
		}

		// Token: 0x04008082 RID: 32898
		private Guid m_receiverId;

		// Token: 0x04008083 RID: 32899
		private Guid m_contextType;

		// Token: 0x04008084 RID: 32900
		private Guid m_contextEventType;

		// Token: 0x04008085 RID: 32901
		private Guid m_contextId;

		// Token: 0x04008086 RID: 32902
		private Guid m_contextObjectId;

		// Token: 0x04008087 RID: 32903
		private Guid m_contextCollectionId;
	}
}
