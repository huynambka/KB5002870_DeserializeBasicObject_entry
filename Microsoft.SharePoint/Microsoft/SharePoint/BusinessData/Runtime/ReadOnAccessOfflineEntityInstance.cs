using System;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Offlining;
using Microsoft.BusinessData.Runtime;

namespace Microsoft.SharePoint.BusinessData.Runtime
{
	// Token: 0x0200371B RID: 14107
	internal class ReadOnAccessOfflineEntityInstance : ReadOnAccessEntityInstance, IOfflineEntityInstance, IEntityInstance, IInstance, IFieldValueDictionary
	{
		// Token: 0x06020A30 RID: 133680 RVA: 0x00B55143 File Offset: 0x00B53343
		public ReadOnAccessOfflineEntityInstance(IEntity entity, Identity identity, string specificFinderName, ILobSystemInstance lsi, OperationMode mode)
			: base(entity, identity, specificFinderName, lsi, mode)
		{
		}

		// Token: 0x06020A31 RID: 133681 RVA: 0x00B55154 File Offset: 0x00B53354
		protected override void EnsureData()
		{
			base.EnsureData();
			IEntityInstance entityInstance = base.InternalInstance;
			this.internalInstance = entityInstance as IOfflineEntityInstance;
		}

		// Token: 0x1700A646 RID: 42566
		// (get) Token: 0x06020A32 RID: 133682 RVA: 0x00B5517A File Offset: 0x00B5337A
		public bool IsAuthoritative
		{
			get
			{
				this.EnsureData();
				return this.internalInstance.IsAuthoritative;
			}
		}

		// Token: 0x1700A647 RID: 42567
		// (get) Token: 0x06020A33 RID: 133683 RVA: 0x00B5518D File Offset: 0x00B5338D
		public SynchronizationStatus SynchronizationStatus
		{
			get
			{
				this.EnsureData();
				return this.internalInstance.SynchronizationStatus;
			}
		}

		// Token: 0x1700A648 RID: 42568
		// (get) Token: 0x06020A34 RID: 133684 RVA: 0x00B551A0 File Offset: 0x00B533A0
		public bool HasAssociationErrors
		{
			get
			{
				this.EnsureData();
				return this.internalInstance.HasAssociationErrors;
			}
		}

		// Token: 0x06020A35 RID: 133685 RVA: 0x00B551B3 File Offset: 0x00B533B3
		public IEntityInstance GetAuthoritativeData()
		{
			if (this.internalInstance == null)
			{
				return EntityRuntime.Instance.OfflineController.ReadAuthoritative(base.ViewDefinition, base.GetIdentity(), base.LobSystemInstance);
			}
			return this.internalInstance.GetAuthoritativeData();
		}

		// Token: 0x06020A36 RID: 133686 RVA: 0x00B551EA File Offset: 0x00B533EA
		public IEntityInstance GetAuthoritativeData(out IAuthoritativeDataInformation authoritativeDataInformation)
		{
			this.EnsureData();
			return this.internalInstance.GetAuthoritativeData(out authoritativeDataInformation);
		}

		// Token: 0x06020A37 RID: 133687 RVA: 0x00B551FE File Offset: 0x00B533FE
		public void RequestRefresh()
		{
			this.EnsureData();
			this.internalInstance.RequestRefresh();
		}

		// Token: 0x06020A38 RID: 133688 RVA: 0x00B55211 File Offset: 0x00B53411
		public void MakeObsolete()
		{
			this.EnsureData();
			this.internalInstance.MakeObsolete();
		}

		// Token: 0x06020A39 RID: 133689 RVA: 0x00B55224 File Offset: 0x00B53424
		public IOperation GetFailedOperation()
		{
			this.EnsureData();
			return this.internalInstance.GetFailedOperation();
		}

		// Token: 0x06020A3A RID: 133690 RVA: 0x00B55237 File Offset: 0x00B53437
		public IOperation GetLastOperation()
		{
			this.EnsureData();
			return this.internalInstance.GetLastOperation();
		}

		// Token: 0x06020A3B RID: 133691 RVA: 0x00B5524A File Offset: 0x00B5344A
		public IOperationCollection GetAssociationOperations()
		{
			this.EnsureData();
			return this.internalInstance.GetAssociationOperations();
		}

		// Token: 0x06020A3C RID: 133692 RVA: 0x00B5525D File Offset: 0x00B5345D
		public IOperationCollection GetFailedAssociationOperations()
		{
			this.EnsureData();
			return this.internalInstance.GetFailedAssociationOperations();
		}

		// Token: 0x06020A3D RID: 133693 RVA: 0x00B55270 File Offset: 0x00B53470
		public void CancelAllInstanceOperations()
		{
			this.EnsureData();
			this.internalInstance.CancelAllInstanceOperations();
		}

		// Token: 0x06020A3E RID: 133694 RVA: 0x00B55283 File Offset: 0x00B53483
		public void GetConflictData(out ConflictData[] conflictData)
		{
			this.EnsureData();
			this.internalInstance.GetConflictData(out conflictData);
		}

		// Token: 0x06020A3F RID: 133695 RVA: 0x00B55297 File Offset: 0x00B53497
		public void ReplaceChanges()
		{
			this.EnsureData();
			this.internalInstance.ReplaceChanges();
		}

		// Token: 0x0401A9F1 RID: 109041
		private IOfflineEntityInstance internalInstance;
	}
}
