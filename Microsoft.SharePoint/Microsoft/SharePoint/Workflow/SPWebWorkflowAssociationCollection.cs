using System;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x0200251C RID: 9500
	[SubsetCallableType]
	internal class SPWebWorkflowAssociationCollection : SPWorkflowAssociationCollection
	{
		// Token: 0x0601751B RID: 95515 RVA: 0x008E7BD1 File Offset: 0x008E5DD1
		public SPWebWorkflowAssociationCollection(SPWeb parentWeb)
		{
			if (parentWeb == null)
			{
				throw new ArgumentNullException();
			}
			this.m_parentWeb = parentWeb;
			this.m_parentSite = this.m_parentWeb.Site;
		}

		// Token: 0x0601751C RID: 95516 RVA: 0x008E7BFA File Offset: 0x008E5DFA
		public SPWebWorkflowAssociationCollection(SPWeb parentWeb, SPWorkflowAssociationCollection oldColl)
		{
			if (parentWeb == null)
			{
				throw new ArgumentNullException();
			}
			this.m_parentWeb = parentWeb;
			this.m_parentSite = this.m_parentWeb.Site;
			base.InitFromArrData(23U, oldColl.dwCount, oldColl.arrData);
		}

		// Token: 0x0601751D RID: 95517 RVA: 0x008E7C38 File Offset: 0x008E5E38
		public override SPWorkflowAssociation Add(SPWorkflowAssociation workflowAssociation)
		{
			if (workflowAssociation == null)
			{
				throw new ArgumentNullException("workflowAssociation");
			}
			if (base.ParentWeb == null)
			{
				throw new ArgumentNullException();
			}
			if (base.GetAssociationByName(workflowAssociation.Name, base.ParentWeb.Locale) != null)
			{
				throw new ArgumentException(SPResource.GetString("DuplicateWorkflowNameDetected", new object[] { workflowAssociation.Name }));
			}
			workflowAssociation.ParentCollection = this;
			try
			{
				base.AddCore(workflowAssociation, workflowAssociation.Id, null, true);
				SQM.DpIncrementOne(SQMDP.DATAID_WFLOWONSITE);
			}
			catch
			{
				throw;
			}
			return this[workflowAssociation.Id];
		}

		// Token: 0x0601751E RID: 95518 RVA: 0x008E7CDC File Offset: 0x008E5EDC
		public override void Update(SPWorkflowAssociation workflowAssociation)
		{
			base.UpdateCore(workflowAssociation.Id, workflowAssociation, null);
		}

		// Token: 0x0601751F RID: 95519 RVA: 0x008E7CEC File Offset: 0x008E5EEC
		public override void Remove(Guid associationId)
		{
			if (base.ParentWeb == null)
			{
				throw new ArgumentNullException();
			}
			ULS.SendTraceTag(4264601U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "SPWebWorkflowAssociationCollection.Remove: Removing workflow association {0} from site {1}", new object[]
			{
				associationId,
				base.ParentWeb.ID
			});
			SPRequest request = base.ParentWeb.Request;
			request.DeleteWorkflowAssociation(base.ParentWeb.Url, associationId);
			base.MakeDirty();
		}

		// Token: 0x06017520 RID: 95520 RVA: 0x008E7D65 File Offset: 0x008E5F65
		internal override void GetAssociation(Guid associationIdToFetch, out uint columnCount, out uint rowCount, out object variantAssociation)
		{
			if (this.ParentList == null)
			{
				throw new ArgumentNullException();
			}
			base.GetAssociationCore(associationIdToFetch, out columnCount, out rowCount, out variantAssociation);
		}

		// Token: 0x06017521 RID: 95521 RVA: 0x008E7D80 File Offset: 0x008E5F80
		internal override void GetWorkflowAssociations(SPWorkflowAssociationCollection workflowAssociations, out uint columnCount, out uint rowCount, out object variantAssociations)
		{
			columnCount = 0U;
			rowCount = 0U;
			variantAssociations = null;
			try
			{
				SPWeb parentWeb = base.ParentWeb;
				if (parentWeb == null)
				{
					throw new ArgumentNullException();
				}
				SPRequest request = parentWeb.Request;
				request.GetSiteWorkflowAssociationsAsSafeArray(parentWeb.Url, out columnCount, out rowCount, out variantAssociations);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1919839348U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, ex.Message);
			}
		}

		// Token: 0x17006F7F RID: 28543
		// (get) Token: 0x06017522 RID: 95522 RVA: 0x008E7DEC File Offset: 0x008E5FEC
		internal override SPWorkflowAssociationCollectionType CollectionType
		{
			get
			{
				return SPWorkflowAssociationCollectionType.Web;
			}
		}
	}
}
