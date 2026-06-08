using System;
using System.Reflection;
using System.Web;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x0200251A RID: 9498
	[SubsetCallableType]
	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	internal class SPListWorkflowAssociationCollection : SPWorkflowAssociationCollection
	{
		// Token: 0x060174FB RID: 95483 RVA: 0x008E6C04 File Offset: 0x008E4E04
		public SPListWorkflowAssociationCollection(SPList parentList)
		{
			if (parentList == null)
			{
				throw new ArgumentNullException();
			}
			this.m_parentList = parentList;
			this.m_parentWeb = this.m_parentList.ParentWeb;
			this.m_parentSite = this.m_parentWeb.Site;
		}

		// Token: 0x060174FC RID: 95484 RVA: 0x008E6C40 File Offset: 0x008E4E40
		public SPListWorkflowAssociationCollection(SPList parentList, SPWorkflowAssociationCollection oldColl)
		{
			if (parentList == null)
			{
				throw new ArgumentNullException();
			}
			this.m_parentList = parentList;
			this.m_parentWeb = this.m_parentList.ParentWeb;
			this.m_parentSite = this.m_parentWeb.Site;
			base.InitFromArrData(23U, oldColl.dwCount, oldColl.arrData);
		}

		// Token: 0x17006F7A RID: 28538
		// (get) Token: 0x060174FD RID: 95485 RVA: 0x008E6C99 File Offset: 0x008E4E99
		public override SPList ParentList
		{
			get
			{
				return this.m_parentList;
			}
		}

		// Token: 0x060174FE RID: 95486 RVA: 0x008E6CA4 File Offset: 0x008E4EA4
		public override SPWorkflowAssociation Add(SPWorkflowAssociation workflowAssociation)
		{
			if (workflowAssociation == null)
			{
				throw new ArgumentNullException("workflowAssociation");
			}
			if (string.IsNullOrEmpty(workflowAssociation.Name))
			{
				throw new ArgumentException(SPResource.GetString("WorkflowAssociationInvalid", new object[0]));
			}
			workflowAssociation.ParentCollection = this;
			if (!workflowAssociation.BaseTemplate.NoTaskList && string.IsNullOrEmpty(workflowAssociation.TaskListTitle) && workflowAssociation.TaskListId == Guid.Empty)
			{
				throw new ArgumentException(SPResource.GetString("WorkflowAssociationInvalid", new object[0]));
			}
			if (!workflowAssociation.BaseTemplate.NoHistoryList && string.IsNullOrEmpty(workflowAssociation.HistoryListTitle) && workflowAssociation.HistoryListId == Guid.Empty)
			{
				throw new ArgumentException(SPResource.GetString("WorkflowAssociationInvalid", new object[0]));
			}
			if (!workflowAssociation.BaseTemplate.NoTaskList && workflowAssociation.TaskListId != Guid.Empty && base.ParentWeb.Lists.GetListById(workflowAssociation.TaskListId, false) == null)
			{
				throw new ArgumentException(SPResource.GetString("WorkflowAssociationListNotInWeb", new object[0]));
			}
			if (!workflowAssociation.BaseTemplate.NoHistoryList && workflowAssociation.HistoryListId != Guid.Empty && base.ParentWeb.Lists.GetListById(workflowAssociation.HistoryListId, false) == null)
			{
				throw new ArgumentException(SPResource.GetString("WorkflowAssociationListNotInWeb", new object[0]));
			}
			if (this.ParentList == null)
			{
				throw new ArgumentNullException();
			}
			if (this.ParentList.HasExternalDataSource)
			{
				SPExternalList.ThrowNotSupportedExceptionForMethod("Add", base.GetType());
			}
			if (base.GetAssociationByName(workflowAssociation.Name, base.ParentWeb.Locale) != null)
			{
				throw new ArgumentException(SPResource.GetString("DuplicateWorkflowNameDetected", new object[] { workflowAssociation.Name }));
			}
			if ((workflowAssociation.AutoStartCreate || workflowAssociation.AutoStartChange) && string.IsNullOrEmpty(workflowAssociation.InternalNameStatusField))
			{
				workflowAssociation.InternalNameStatusField = this.ParentList.CreateWorkflowStatusColumn(workflowAssociation);
			}
			try
			{
				base.AddCore(workflowAssociation, workflowAssociation.Id, this.ParentList, true);
				SQM.DpIncrementOne(SQMDP.DATAID_WFLOWONOTHERLISTS);
			}
			catch
			{
				this.ParentList.DeleteWorkflowStatusColumn(workflowAssociation);
				throw;
			}
			return this[workflowAssociation.Id];
		}

		// Token: 0x060174FF RID: 95487 RVA: 0x008E6EE8 File Offset: 0x008E50E8
		public override void Update(SPWorkflowAssociation workflowAssociation)
		{
			if (this.ParentList == null)
			{
				throw new ArgumentNullException();
			}
			if (this.ParentList.HasExternalDataSource)
			{
				SPExternalList.ThrowNotSupportedExceptionForMethod("Update", base.GetType());
			}
			SPSecurity.SetListInHttpContext(HttpContext.Current, this.ParentList.InternalName);
			try
			{
				SPField spfield = null;
				if (!string.IsNullOrEmpty(workflowAssociation.InternalNameStatusField))
				{
					spfield = this.ParentList.Fields.GetFieldByInternalName(workflowAssociation.InternalNameStatusField);
				}
				if (spfield != null && spfield.Title != workflowAssociation.Name)
				{
					spfield.Title = workflowAssociation.Name;
					spfield.Update();
				}
			}
			catch (ArgumentException)
			{
			}
			base.UpdateCore(workflowAssociation.Id, workflowAssociation, this.ParentList);
		}

		// Token: 0x06017500 RID: 95488 RVA: 0x008E6FAC File Offset: 0x008E51AC
		public override void Remove(Guid associationId)
		{
			if (base.ParentWeb == null)
			{
				throw new ArgumentNullException();
			}
			if (this.ParentList == null)
			{
				throw new ArgumentNullException();
			}
			if (this.ParentList.HasExternalDataSource)
			{
				SPExternalList.ThrowNotSupportedExceptionForMethod("Remove", base.GetType());
			}
			ULS.SendTraceTag(4264598U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "SPListWorkflowAssociationCollection.Remove: Removing workflow status column from list {0} on site {1} for workflow association {2}", new object[]
			{
				this.ParentList.ID,
				base.ParentWeb.ID,
				associationId
			});
			this.ParentList.DeleteWorkflowStatusColumn(this[associationId]);
			SPSecurity.SetListInHttpContext(HttpContext.Current, this.ParentList.InternalName);
			ULS.SendTraceTag(4264599U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "SPListWorkflowAssociationCollection.Remove: Removing workflow association {0} from list {1} on site {2}", new object[]
			{
				associationId,
				this.ParentList.ID,
				base.ParentWeb.ID
			});
			SPRequest request = base.ParentWeb.Request;
			request.DeleteWorkflowAssociation(base.ParentWeb.Url, associationId);
			base.ParentWeb.Lists.SetListsStateAsDirty();
			base.MakeDirty();
		}

		// Token: 0x06017501 RID: 95489 RVA: 0x008E70E8 File Offset: 0x008E52E8
		internal override void GetAssociation(Guid associationIdToFetch, out uint columnCount, out uint rowCount, out object variantAssociation)
		{
			if (this.ParentList == null)
			{
				throw new ArgumentNullException();
			}
			if (this.ParentList.HasExternalDataSource)
			{
				columnCount = 0U;
				rowCount = 0U;
				variantAssociation = null;
				return;
			}
			SPSecurity.SetListInHttpContext(HttpContext.Current, this.ParentList.InternalName);
			base.GetAssociationCore(associationIdToFetch, out columnCount, out rowCount, out variantAssociation);
		}

		// Token: 0x06017502 RID: 95490 RVA: 0x008E713C File Offset: 0x008E533C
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
				SPList parentList = this.ParentList;
				if (parentList == null)
				{
					throw new ArgumentNullException();
				}
				if (!parentList.HasExternalDataSource)
				{
					SPRequest request = parentWeb.Request;
					SPSecurity.SetListInHttpContext(HttpContext.Current, parentList.InternalName);
					request.GetListWorkflowAssociationsAsSafeArray(parentWeb.Url, parentList.ID, out columnCount, out rowCount, out variantAssociations);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(926050099U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "{0}", new object[] { ex.Message });
			}
		}

		// Token: 0x17006F7B RID: 28539
		// (get) Token: 0x06017503 RID: 95491 RVA: 0x008E71E8 File Offset: 0x008E53E8
		internal override SPWorkflowAssociationCollectionType CollectionType
		{
			get
			{
				return SPWorkflowAssociationCollectionType.List;
			}
		}

		// Token: 0x0400F141 RID: 61761
		private SPList m_parentList;
	}
}
