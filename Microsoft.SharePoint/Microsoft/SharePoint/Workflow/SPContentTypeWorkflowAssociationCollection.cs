using System;
using System.Reflection;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x0200251B RID: 9499
	[Parent(typeof(SPContentType))]
	[SubsetCallableType]
	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	internal class SPContentTypeWorkflowAssociationCollection : SPWorkflowAssociationCollection
	{
		// Token: 0x06017504 RID: 95492 RVA: 0x008E71EC File Offset: 0x008E53EC
		public SPContentTypeWorkflowAssociationCollection(SPContentType ct)
		{
			if (ct == null)
			{
				throw new ArgumentNullException();
			}
			this.m_ct = ct;
			if (this.m_ct.Localized)
			{
				this.m_parentWeb = ct.Web;
				this.m_parentSite = this.m_parentWeb.Site;
				return;
			}
			this.m_bDummy = true;
			base.InitFromArrData(0U, 0U, null);
		}

		// Token: 0x06017505 RID: 95493 RVA: 0x008E724C File Offset: 0x008E544C
		public SPContentTypeWorkflowAssociationCollection(SPContentType ct, SPWorkflowAssociationCollection oldColl)
		{
			if (ct == null)
			{
				throw new ArgumentNullException();
			}
			this.m_ct = ct;
			this.m_parentWeb = ct.Web;
			this.m_parentSite = this.m_parentWeb.Site;
			base.InitFromArrData(23U, oldColl.dwCount, oldColl.arrData);
		}

		// Token: 0x17006F7C RID: 28540
		// (get) Token: 0x06017506 RID: 95494 RVA: 0x008E72A0 File Offset: 0x008E54A0
		public override SPList ParentList
		{
			get
			{
				return this.m_ct.ParentList;
			}
		}

		// Token: 0x14000082 RID: 130
		// (add) Token: 0x06017507 RID: 95495 RVA: 0x008E72B0 File Offset: 0x008E54B0
		// (remove) Token: 0x06017508 RID: 95496 RVA: 0x008E72E8 File Offset: 0x008E54E8
		internal event EventHandler<SPChangeEntry> Changed;

		// Token: 0x06017509 RID: 95497 RVA: 0x008E731D File Offset: 0x008E551D
		private void OnChanged(SPChangeEntry ce)
		{
			if (this.Changed == null)
			{
				return;
			}
			this.Changed(this, ce);
		}

		// Token: 0x0601750A RID: 95498 RVA: 0x008E7335 File Offset: 0x008E5535
		internal void AttachMonitor(SPChangeMonitor cm)
		{
			if (this.m_cm != null)
			{
				this.DetachMonitor();
			}
			this.m_cm = cm;
			this.m_cm.Attach(ref this.Changed);
		}

		// Token: 0x0601750B RID: 95499 RVA: 0x008E735D File Offset: 0x008E555D
		internal void DetachMonitor()
		{
			if (this.m_cm != null)
			{
				this.m_cm.Detach(ref this.Changed);
			}
			this.m_cm = null;
		}

		// Token: 0x17006F7D RID: 28541
		// (get) Token: 0x0601750C RID: 95500 RVA: 0x008E737F File Offset: 0x008E557F
		public SPContentType ParentContentType
		{
			get
			{
				return this.m_ct;
			}
		}

		// Token: 0x0601750D RID: 95501 RVA: 0x008E7388 File Offset: 0x008E5588
		public override SPWorkflowAssociation Add(SPWorkflowAssociation workflowAssociation)
		{
			if (this.m_bDummy)
			{
				return null;
			}
			if (SPWorkflowManager.IsLegacyWorkflowDisabled(base.ParentWeb.Site))
			{
				throw new ArgumentException(SPResource.GetString("AssociateWorkflowTemplateDisabled", new object[0]));
			}
			if (workflowAssociation == null)
			{
				throw new ArgumentNullException("workflowAssociation");
			}
			if (workflowAssociation.IsDeclarative && !base.ParentWeb.Site.WebApplication.UserDefinedWorkflowsEnabled)
			{
				throw new ArgumentException(SPResource.GetString("AssociateWorkflowTemplateDisabled", new object[0]));
			}
			if (this.ParentContentType.Id.IsChildOf(SPBuiltInContentTypeId.WorkflowTask))
			{
				throw new ArgumentException(SPResource.GetString("WorkflowAssociationWithTaskContentTypeError", new object[0]));
			}
			if (base.GetAssociationByName(workflowAssociation.Name, base.ParentWeb.Locale) != null)
			{
				throw new ArgumentException(SPResource.GetString("DuplicateWorkflowNameDetected", new object[] { workflowAssociation.Name }));
			}
			workflowAssociation.ParentCollection = this;
			SPWorkflowTemplate templateByBaseID = base.ParentWeb.WorkflowTemplates.GetTemplateByBaseID(workflowAssociation.BaseTemplate.BaseId);
			if (workflowAssociation.IsDeclarative && templateByBaseID == null && !workflowAssociation.BaseTemplate.IsRootPublic)
			{
				return null;
			}
			Guid guid = this.AddCoreCT(workflowAssociation);
			SPChangeEntry spchangeEntry = new SPChangeEntry(SPChangeAction.Add, null, workflowAssociation, MethodBase.GetCurrentMethod());
			this.OnChanged(spchangeEntry);
			return this[guid];
		}

		// Token: 0x0601750E RID: 95502 RVA: 0x008E74D8 File Offset: 0x008E56D8
		private Guid AddCoreCT(SPWorkflowAssociation wa)
		{
			if (wa.TaskListId != Guid.Empty && wa.HistoryListId != Guid.Empty && wa.TaskListTitle == wa.HistoryListTitle)
			{
				throw new ArgumentException(SPResource.GetString("WorkflowAssociationSameNameForTaskHistoryListsError", new object[0]));
			}
			Guid guid = Guid.NewGuid();
			bool flag = false;
			if (this.m_ct.List != null && (wa.AutoStartCreate || wa.AutoStartChange) && string.IsNullOrEmpty(wa.InternalNameStatusField))
			{
				string text = SPWorkflowManager.StrStatusColumnForAssociation(wa);
				if (text == null)
				{
					text = this.m_ct.List.CreateWorkflowStatusColumn(wa);
					flag = true;
				}
				wa.InternalNameStatusField = text;
			}
			try
			{
				base.AddCore(wa, guid, this.m_ct.List, false);
				SQM.DpIncrementOne(SQMDP.DATAID_WFLOWONOTHERCTS);
			}
			catch
			{
				if (flag)
				{
					this.m_ct.List.DeleteWorkflowStatusColumn(wa);
				}
				throw;
			}
			return guid;
		}

		// Token: 0x0601750F RID: 95503 RVA: 0x008E75D4 File Offset: 0x008E57D4
		public override void Update(SPWorkflowAssociation workflowAssociation)
		{
			if (this.m_bDummy)
			{
				return;
			}
			SPWorkflowAssociation spworkflowAssociation = null;
			foreach (object obj in this)
			{
				SPWorkflowAssociation spworkflowAssociation2 = (SPWorkflowAssociation)obj;
				if (spworkflowAssociation2.ParentAssociationId == workflowAssociation.ParentAssociationId)
				{
					spworkflowAssociation = spworkflowAssociation2;
					break;
				}
			}
			workflowAssociation.ParentCollection = this;
			if (spworkflowAssociation == null)
			{
				SPWorkflowTemplate templateByBaseID = base.ParentWeb.WorkflowTemplates.GetTemplateByBaseID(workflowAssociation.BaseTemplate.BaseId);
				if (workflowAssociation.ContentTypePushDown && (!workflowAssociation.IsDeclarative || templateByBaseID != null || workflowAssociation.BaseTemplate.IsRootPublic))
				{
					this.Add(workflowAssociation);
				}
				return;
			}
			this.UpdateCoreCT(spworkflowAssociation, workflowAssociation);
			SPChangeEntry spchangeEntry = new SPChangeEntry(SPChangeAction.Add, null, workflowAssociation, MethodBase.GetCurrentMethod());
			this.OnChanged(spchangeEntry);
		}

		// Token: 0x06017510 RID: 95504 RVA: 0x008E76B8 File Offset: 0x008E58B8
		private void UpdateCoreCT(SPWorkflowAssociation waOld, SPWorkflowAssociation waNew)
		{
			if (waNew.TaskListId == Guid.Empty && waNew.HistoryListId == Guid.Empty && waNew.TaskListTitle == waNew.HistoryListTitle)
			{
				throw new ArgumentException(SPResource.GetString("WorkflowAssociationSameNameForTaskHistoryListsError", new object[0]));
			}
			if (this.m_ct.List != null)
			{
				try
				{
					if (!string.IsNullOrEmpty(waOld.InternalNameStatusField))
					{
						SPField fieldByInternalName = this.m_ct.List.Fields.GetFieldByInternalName(waOld.InternalNameStatusField);
						if (fieldByInternalName.Title != waNew.Name)
						{
							fieldByInternalName.Title = waNew.Name;
							fieldByInternalName.Update();
						}
					}
				}
				catch (ArgumentException ex)
				{
					ULS.SendTraceTag(2196288U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "Failed to update the status column for association with id {0}. Exception: {1}", new object[]
					{
						waNew.Id.ToString(),
						ex.ToString()
					});
				}
				base.SetUtilityLists(waNew, false);
			}
			base.UpdateCore(waOld.Id, waNew, this.m_ct.List);
		}

		// Token: 0x06017511 RID: 95505 RVA: 0x008E77E4 File Offset: 0x008E59E4
		private void PushDownAssociation(SPWorkflowAssociation associationTemplate, bool bUpdateIfExisting, MethodBase mbChangeEntry)
		{
			if (this.m_bDummy)
			{
				return;
			}
			if (SPWorkflowManager.IsLegacyWorkflowDisabled(base.ParentWeb.Site))
			{
				return;
			}
			SPWorkflowAssociation spworkflowAssociation = null;
			foreach (object obj in this)
			{
				SPWorkflowAssociation spworkflowAssociation2 = (SPWorkflowAssociation)obj;
				if (spworkflowAssociation2.ParentAssociationId == associationTemplate.ParentAssociationId)
				{
					spworkflowAssociation = spworkflowAssociation2;
					if (!bUpdateIfExisting || spworkflowAssociation.Version > associationTemplate.Version)
					{
						return;
					}
					break;
				}
			}
			associationTemplate.ParentCollection = this;
			SPWorkflowTemplate templateByBaseID = base.ParentWeb.WorkflowTemplates.GetTemplateByBaseID(associationTemplate.BaseTemplate.BaseId);
			if (!associationTemplate.IsDeclarative || associationTemplate.BaseTemplate.IsRootPublic || templateByBaseID != null)
			{
				if (associationTemplate.IsDeclarative && !base.ParentWeb.Site.UserDefinedWorkflowsEnabled)
				{
					return;
				}
				if (spworkflowAssociation != null)
				{
					this.UpdateCoreCT(spworkflowAssociation, associationTemplate);
				}
				else
				{
					this.AddCoreCT(associationTemplate);
				}
				if (mbChangeEntry != null)
				{
					SPChangeEntry spchangeEntry = new SPChangeEntry(SPChangeAction.Add, null, associationTemplate, mbChangeEntry);
					this.OnChanged(spchangeEntry);
				}
				return;
			}
		}

		// Token: 0x06017512 RID: 95506 RVA: 0x008E7904 File Offset: 0x008E5B04
		internal void UpdateOrAdd(SPWorkflowAssociation associationTemplate)
		{
			this.PushDownAssociation(associationTemplate, true, MethodBase.GetCurrentMethod());
		}

		// Token: 0x06017513 RID: 95507 RVA: 0x008E7913 File Offset: 0x008E5B13
		internal void CopyWorkflowAssociation(SPWorkflowAssociation associationTemplate)
		{
			this.PushDownAssociation(associationTemplate, false, MethodBase.GetCurrentMethod());
		}

		// Token: 0x06017514 RID: 95508 RVA: 0x008E7922 File Offset: 0x008E5B22
		public override void Remove(Guid associationId)
		{
			this.RemoveByParentId(this[associationId].ParentAssociationId);
		}

		// Token: 0x17006F7E RID: 28542
		// (get) Token: 0x06017515 RID: 95509 RVA: 0x008E7936 File Offset: 0x008E5B36
		internal override SPWorkflowAssociationCollectionType CollectionType
		{
			get
			{
				return SPWorkflowAssociationCollectionType.ContentType;
			}
		}

		// Token: 0x06017516 RID: 95510 RVA: 0x008E793C File Offset: 0x008E5B3C
		internal void RemoveByParentId(Guid id)
		{
			if (this.m_bDummy)
			{
				return;
			}
			SPWeb parentWeb = base.ParentWeb;
			if (parentWeb == null)
			{
				throw new ArgumentNullException();
			}
			SPWorkflowAssociation spworkflowAssociation = null;
			foreach (object obj in this)
			{
				SPWorkflowAssociation spworkflowAssociation2 = (SPWorkflowAssociation)obj;
				if (spworkflowAssociation2.ParentAssociationId == id)
				{
					spworkflowAssociation = spworkflowAssociation2;
					break;
				}
			}
			if (spworkflowAssociation == null)
			{
				return;
			}
			ULS.SendTraceTag(4264600U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "Removing workflow association with id {0} from content type collection {1} on site {2}", new object[]
			{
				id,
				this.ParentContentType.Id,
				parentWeb.ID
			});
			SPRequest request = parentWeb.Request;
			request.DeleteWorkflowAssociation(parentWeb.Url, spworkflowAssociation.Id);
			base.MakeDirty();
			SPChangeEntry spchangeEntry = new SPChangeEntry(SPChangeAction.Delete, id, null, MethodBase.GetCurrentMethod());
			this.OnChanged(spchangeEntry);
		}

		// Token: 0x06017517 RID: 95511 RVA: 0x008E7A4C File Offset: 0x008E5C4C
		internal void GenerateFullChangeList()
		{
			if (this.m_cm == null)
			{
				return;
			}
			this.m_cm.Reset();
			foreach (object obj in this)
			{
				SPWorkflowAssociation spworkflowAssociation = (SPWorkflowAssociation)obj;
				spworkflowAssociation.SetAllUpdatedFlags();
				SPChangeEntry spchangeEntry = new SPChangeEntry(SPChangeAction.Add, null, spworkflowAssociation, SPContentTypeWorkflowAssociationCollection.s_miUpdateOrAdd);
				this.OnChanged(spchangeEntry);
			}
		}

		// Token: 0x06017518 RID: 95512 RVA: 0x008E7AC8 File Offset: 0x008E5CC8
		internal override void GetAssociation(Guid associationIdToFetch, out uint columnCount, out uint rowCount, out object variantAssociation)
		{
			columnCount = 0U;
			rowCount = 0U;
			variantAssociation = null;
			if (this.m_bDummy)
			{
				return;
			}
			base.GetAssociationCore(associationIdToFetch, out columnCount, out rowCount, out variantAssociation);
		}

		// Token: 0x06017519 RID: 95513 RVA: 0x008E7AE8 File Offset: 0x008E5CE8
		internal override void GetWorkflowAssociations(SPWorkflowAssociationCollection workflowAssociations, out uint columnCount, out uint rowCount, out object variantAssociations)
		{
			columnCount = 0U;
			rowCount = 0U;
			variantAssociations = null;
			if (this.m_bDummy)
			{
				return;
			}
			try
			{
				SPWeb parentWeb = base.ParentWeb;
				if (parentWeb == null)
				{
					throw new ArgumentNullException();
				}
				SPContentType parentContentType = this.ParentContentType;
				if (parentContentType == null)
				{
					throw new ArgumentNullException();
				}
				if (parentContentType.Id.Length != 0)
				{
					byte[] array = parentContentType.Id.ToByteArray();
					Guid empty = Guid.Empty;
					SPRequest request = parentWeb.Request;
					request.GetContentTypeWorkflowAssociationsAsSafeArray(parentWeb.Url, ref empty, array, parentWeb.ReadCtResourceFolder, out columnCount, out rowCount, out variantAssociations);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(926050100U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "{0}", new object[] { ex.Message });
			}
		}

		// Token: 0x0400F142 RID: 61762
		private bool m_bDummy;

		// Token: 0x0400F143 RID: 61763
		private SPChangeMonitor m_cm;

		// Token: 0x0400F144 RID: 61764
		private SPContentType m_ct;

		// Token: 0x0400F146 RID: 61766
		private static readonly MethodInfo s_miUpdateOrAdd = typeof(SPContentTypeWorkflowAssociationCollection).GetMethod("UpdateOrAdd", BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.NonPublic);
	}
}
