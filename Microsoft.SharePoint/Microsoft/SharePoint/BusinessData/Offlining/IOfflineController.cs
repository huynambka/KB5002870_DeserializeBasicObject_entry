using System;
using System.Collections.Generic;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Offlining;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.Runtime;

namespace Microsoft.SharePoint.BusinessData.Offlining
{
	// Token: 0x02003699 RID: 13977
	internal interface IOfflineController
	{
		// Token: 0x060206A3 RID: 132771
		Identity Create(Identity id, IView view, string lobSystemInstance, IDictionary<string, Pair<Type, object>> fieldvalues, IList<Pair<AssociationInfo, IList<Pair<IEntity, Identity>>>> associations, HashCode hash);

		// Token: 0x060206A4 RID: 132772
		IOfflineEntityInstance Read(IView view, Identity id, ILobSystemInstance lobSystemInstance, out DateTime lastRefreshAt, out AuthoritativeDataStatus status);

		// Token: 0x060206A5 RID: 132773
		IEntityInstanceEnumerator ReadMultiple(IView view, IList<Identity> identities, ILobSystemInstance lobSystemInstance, bool acceptInvalidData);

		// Token: 0x060206A6 RID: 132774
		IOfflineEntityInstance ReadPrevious(IView view, Identity id, ILobSystemInstance lobSystemInstance, int previousForOperationId);

		// Token: 0x060206A7 RID: 132775
		IOfflineEntityInstance ReadResulting(IView view, Identity id, ILobSystemInstance lobSystemInstance, int resultOfOperationId, out Guid rowId);

		// Token: 0x060206A8 RID: 132776
		IOfflineEntityInstance ReadAuthoritative(IView view, Identity id, ILobSystemInstance lobSystemInstance);

		// Token: 0x060206A9 RID: 132777
		void Update(IView view, Identity id, string lobSystemInstance, bool ignoreConflictDetection, IDictionary<string, Pair<Type, object>> fieldvalues, IList<Pair<AssociationInfo, IList<Pair<IEntity, Identity>>>> associations, byte[] currentHash, HashCode hash);

		// Token: 0x060206AA RID: 132778
		void UpdateAuthoritative(IView view, Identity id, string lobSystemInstance, IDictionary<string, Pair<Type, object>> fieldvalues, IList<Pair<AssociationInfo, IList<Pair<IEntity, Identity>>>> associations, DateTime nextRefresh, AuthoritativeDataStatus authoritativeDataStatus, HashCode hash);

		// Token: 0x060206AB RID: 132779
		void Delete(IView view, Identity id, string lobSystemInstance, bool ignoreConflicts);

		// Token: 0x060206AC RID: 132780
		void DeleteAuthoritative(IView view, Identity id, string lobSystemInstance);

		// Token: 0x060206AD RID: 132781
		IEntityInstanceEnumerator Query(IView view, IList<Pair<string, UserInputFilter>> filters, ILobSystemInstance lobSystemInstance, bool acceptInvalidData);

		// Token: 0x060206AE RID: 132782
		IEntityInstanceEnumerator QueryAssociated(IView targetView, IDictionary<Pair<AssociationInfo, IEntity>, Identity> sourceIdentities, IList<Pair<string, UserInputFilter>> filters, ILobSystemInstance lobSystemInstance, bool acceptInvalidData);

		// Token: 0x060206AF RID: 132783
		IEntityInstanceEnumerator QueryAssociatedNonForeignKey(IView targetView, IDictionary<Pair<AssociationInfo, IEntity>, Identity> sourceIdentities, IList<Pair<string, UserInputFilter>> filters, ILobSystemInstance lobSystemInstance, bool reverse, bool acceptInvalidData);

		// Token: 0x060206B0 RID: 132784
		IEntityInstanceEnumerator QueryAssociatedNonForeignKeyMultiple(IView targetView, IList<IDictionary<Pair<AssociationInfo, IEntity>, Identity>> sourceIdentities, IList<Pair<string, UserInputFilter>> filters, ILobSystemInstance lobSystemInstance, bool reverse, bool acceptInvalidData);

		// Token: 0x060206B1 RID: 132785
		IEntityInstanceEnumerator QueryAssociatedMultiple(IView targetView, IList<IDictionary<Pair<AssociationInfo, IEntity>, Identity>> sourceIdentities, IList<Pair<string, UserInputFilter>> targetFilters, ILobSystemInstance lobSystemInstance, bool acceptInvalidData);

		// Token: 0x060206B2 RID: 132786
		IAssociatedIdSetEnumerator EnumerateAssociatedNonForeignKey(IEntity inputEntity, IView outputView, IList<Identity> identities, AssociationInfo association, ILobSystemInstance lobSystemInstance, IList<Pair<string, UserInputFilter>> targetFilters, bool reverse, bool acceptInvalidData);

		// Token: 0x060206B3 RID: 132787
		void Associate(IList<Pair<IEntity, Identity>> sourceIds, Identity destinationId, AssociationInfo association, string lobSystemInstance);

		// Token: 0x060206B4 RID: 132788
		void Disassociate(IList<Pair<IEntity, Identity>> sourceIds, Identity destinationId, AssociationInfo association, string lobSystemInstance);

		// Token: 0x060206B5 RID: 132789
		IList<string> GetFieldNames(IView view);
	}
}
