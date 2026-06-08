using System;
using System.Collections;
using System.Reflection;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint.Workflow;

[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
[Parent(typeof(SPContentType))]
[SubsetCallableType]
internal class SPContentTypeWorkflowAssociationCollection : SPWorkflowAssociationCollection
{
	private bool m_bDummy;

	private SPChangeMonitor m_cm;

	private SPContentType m_ct;

	private static readonly MethodInfo s_miUpdateOrAdd = typeof(SPContentTypeWorkflowAssociationCollection).GetMethod("UpdateOrAdd", BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.NonPublic);

	public override SPList ParentList => m_ct.ParentList;

	public SPContentType ParentContentType => m_ct;

	internal override SPWorkflowAssociationCollectionType CollectionType => SPWorkflowAssociationCollectionType.ContentType;

	internal event EventHandler<SPChangeEntry> Changed;

	public SPContentTypeWorkflowAssociationCollection(SPContentType ct)
	{
		if (ct == null)
		{
			throw new ArgumentNullException();
		}
		m_ct = ct;
		if (m_ct.Localized)
		{
			m_parentWeb = ct.Web;
			m_parentSite = m_parentWeb.Site;
		}
		else
		{
			m_bDummy = true;
			InitFromArrData(0u, 0u, null);
		}
	}

	public SPContentTypeWorkflowAssociationCollection(SPContentType ct, SPWorkflowAssociationCollection oldColl)
	{
		if (ct == null)
		{
			throw new ArgumentNullException();
		}
		m_ct = ct;
		m_parentWeb = ct.Web;
		m_parentSite = m_parentWeb.Site;
		InitFromArrData(23u, oldColl.dwCount, oldColl.arrData);
	}

	private void OnChanged(SPChangeEntry ce)
	{
		if (this.Changed != null)
		{
			this.Changed(this, ce);
		}
	}

	internal void AttachMonitor(SPChangeMonitor cm)
	{
		if (m_cm != null)
		{
			DetachMonitor();
		}
		m_cm = cm;
		m_cm.Attach(ref this.Changed);
	}

	internal void DetachMonitor()
	{
		if (m_cm != null)
		{
			m_cm.Detach(ref this.Changed);
		}
		m_cm = null;
	}

	public override SPWorkflowAssociation Add(SPWorkflowAssociation workflowAssociation)
	{
		if (m_bDummy)
		{
			return null;
		}
		if (SPWorkflowManager.IsLegacyWorkflowDisabled(base.ParentWeb.Site))
		{
			throw new ArgumentException(SPResource.GetString("AssociateWorkflowTemplateDisabled"));
		}
		if (workflowAssociation == null)
		{
			throw new ArgumentNullException("workflowAssociation");
		}
		if (workflowAssociation.IsDeclarative && !base.ParentWeb.Site.WebApplication.UserDefinedWorkflowsEnabled)
		{
			throw new ArgumentException(SPResource.GetString("AssociateWorkflowTemplateDisabled"));
		}
		if (ParentContentType.Id.IsChildOf(SPBuiltInContentTypeId.WorkflowTask))
		{
			throw new ArgumentException(SPResource.GetString("WorkflowAssociationWithTaskContentTypeError"));
		}
		if (GetAssociationByName(workflowAssociation.Name, base.ParentWeb.Locale) != null)
		{
			throw new ArgumentException(SPResource.GetString("DuplicateWorkflowNameDetected", workflowAssociation.Name));
		}
		workflowAssociation.ParentCollection = this;
		SPWorkflowTemplate templateByBaseID = base.ParentWeb.WorkflowTemplates.GetTemplateByBaseID(workflowAssociation.BaseTemplate.BaseId);
		if (workflowAssociation.IsDeclarative && templateByBaseID == null && !workflowAssociation.BaseTemplate.IsRootPublic)
		{
			return null;
		}
		Guid associationId = AddCoreCT(workflowAssociation);
		SPChangeEntry ce = new SPChangeEntry(SPChangeAction.Add, null, workflowAssociation, MethodBase.GetCurrentMethod());
		OnChanged(ce);
		return this[associationId];
	}

	private Guid AddCoreCT(SPWorkflowAssociation wa)
	{
		if (wa.TaskListId != Guid.Empty && wa.HistoryListId != Guid.Empty && wa.TaskListTitle == wa.HistoryListTitle)
		{
			throw new ArgumentException(SPResource.GetString("WorkflowAssociationSameNameForTaskHistoryListsError"));
		}
		Guid guid = Guid.NewGuid();
		bool flag = false;
		if (m_ct.List != null && (wa.AutoStartCreate || wa.AutoStartChange) && string.IsNullOrEmpty(wa.InternalNameStatusField))
		{
			string text = SPWorkflowManager.StrStatusColumnForAssociation(wa);
			if (text == null)
			{
				text = m_ct.List.CreateWorkflowStatusColumn(wa);
				flag = true;
			}
			wa.InternalNameStatusField = text;
		}
		try
		{
			AddCore(wa, guid, m_ct.List, forceUtilityListCreation: false);
			SQM.DpIncrementOne(SQMDP.DATAID_WFLOWONOTHERCTS);
			return guid;
		}
		catch
		{
			if (flag)
			{
				m_ct.List.DeleteWorkflowStatusColumn(wa);
			}
			throw;
		}
	}

	public override void Update(SPWorkflowAssociation workflowAssociation)
	{
		if (m_bDummy)
		{
			return;
		}
		SPWorkflowAssociation sPWorkflowAssociation = null;
		IEnumerator enumerator = GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				SPWorkflowAssociation sPWorkflowAssociation2 = (SPWorkflowAssociation)enumerator.Current;
				if (sPWorkflowAssociation2.ParentAssociationId == workflowAssociation.ParentAssociationId)
				{
					sPWorkflowAssociation = sPWorkflowAssociation2;
					break;
				}
			}
		}
		finally
		{
			IDisposable disposable = enumerator as IDisposable;
			if (disposable != null)
			{
				disposable.Dispose();
			}
		}
		workflowAssociation.ParentCollection = this;
		if (sPWorkflowAssociation == null)
		{
			SPWorkflowTemplate templateByBaseID = base.ParentWeb.WorkflowTemplates.GetTemplateByBaseID(workflowAssociation.BaseTemplate.BaseId);
			if (workflowAssociation.ContentTypePushDown && (!workflowAssociation.IsDeclarative || templateByBaseID != null || workflowAssociation.BaseTemplate.IsRootPublic))
			{
				Add(workflowAssociation);
			}
		}
		else
		{
			UpdateCoreCT(sPWorkflowAssociation, workflowAssociation);
			SPChangeEntry ce = new SPChangeEntry(SPChangeAction.Add, null, workflowAssociation, MethodBase.GetCurrentMethod());
			OnChanged(ce);
		}
	}

	private void UpdateCoreCT(SPWorkflowAssociation waOld, SPWorkflowAssociation waNew)
	{
		if (waNew.TaskListId == Guid.Empty && waNew.HistoryListId == Guid.Empty && waNew.TaskListTitle == waNew.HistoryListTitle)
		{
			throw new ArgumentException(SPResource.GetString("WorkflowAssociationSameNameForTaskHistoryListsError"));
		}
		if (m_ct.List != null)
		{
			try
			{
				if (!string.IsNullOrEmpty(waOld.InternalNameStatusField))
				{
					SPField fieldByInternalName = m_ct.List.Fields.GetFieldByInternalName(waOld.InternalNameStatusField);
					if (fieldByInternalName.Title != waNew.Name)
					{
						fieldByInternalName.Title = waNew.Name;
						fieldByInternalName.Update();
					}
				}
			}
			catch (ArgumentException ex)
			{
				ULS.SendTraceTag(2196288u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "Failed to update the status column for association with id {0}. Exception: {1}", waNew.Id.ToString(), ex.ToString());
			}
			SetUtilityLists(waNew, forceUtilityListCreation: false);
		}
		UpdateCore(waOld.Id, waNew, m_ct.List);
	}

	private void PushDownAssociation(SPWorkflowAssociation associationTemplate, bool bUpdateIfExisting, MethodBase mbChangeEntry)
	{
		if (m_bDummy || SPWorkflowManager.IsLegacyWorkflowDisabled(base.ParentWeb.Site))
		{
			return;
		}
		SPWorkflowAssociation sPWorkflowAssociation = null;
		IEnumerator enumerator = GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				SPWorkflowAssociation sPWorkflowAssociation2 = (SPWorkflowAssociation)enumerator.Current;
				if (sPWorkflowAssociation2.ParentAssociationId == associationTemplate.ParentAssociationId)
				{
					sPWorkflowAssociation = sPWorkflowAssociation2;
					if (!bUpdateIfExisting || sPWorkflowAssociation.Version > associationTemplate.Version)
					{
						return;
					}
					break;
				}
			}
		}
		finally
		{
			IDisposable disposable = enumerator as IDisposable;
			if (disposable != null)
			{
				disposable.Dispose();
			}
		}
		associationTemplate.ParentCollection = this;
		SPWorkflowTemplate templateByBaseID = base.ParentWeb.WorkflowTemplates.GetTemplateByBaseID(associationTemplate.BaseTemplate.BaseId);
		if ((!associationTemplate.IsDeclarative || associationTemplate.BaseTemplate.IsRootPublic || templateByBaseID != null) && (!associationTemplate.IsDeclarative || base.ParentWeb.Site.UserDefinedWorkflowsEnabled))
		{
			if (sPWorkflowAssociation != null)
			{
				UpdateCoreCT(sPWorkflowAssociation, associationTemplate);
			}
			else
			{
				AddCoreCT(associationTemplate);
			}
			if (mbChangeEntry != null)
			{
				SPChangeEntry ce = new SPChangeEntry(SPChangeAction.Add, null, associationTemplate, mbChangeEntry);
				OnChanged(ce);
			}
		}
	}

	internal void UpdateOrAdd(SPWorkflowAssociation associationTemplate)
	{
		PushDownAssociation(associationTemplate, bUpdateIfExisting: true, MethodBase.GetCurrentMethod());
	}

	internal void CopyWorkflowAssociation(SPWorkflowAssociation associationTemplate)
	{
		PushDownAssociation(associationTemplate, bUpdateIfExisting: false, MethodBase.GetCurrentMethod());
	}

	public override void Remove(Guid associationId)
	{
		RemoveByParentId(this[associationId].ParentAssociationId);
	}

	internal void RemoveByParentId(Guid id)
	{
		if (m_bDummy)
		{
			return;
		}
		SPWeb parentWeb = base.ParentWeb;
		if (parentWeb == null)
		{
			throw new ArgumentNullException();
		}
		SPWorkflowAssociation sPWorkflowAssociation = null;
		IEnumerator enumerator = GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				SPWorkflowAssociation sPWorkflowAssociation2 = (SPWorkflowAssociation)enumerator.Current;
				if (sPWorkflowAssociation2.ParentAssociationId == id)
				{
					sPWorkflowAssociation = sPWorkflowAssociation2;
					break;
				}
			}
		}
		finally
		{
			IDisposable disposable = enumerator as IDisposable;
			if (disposable != null)
			{
				disposable.Dispose();
			}
		}
		if (sPWorkflowAssociation != null)
		{
			ULS.SendTraceTag(4264600u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "Removing workflow association with id {0} from content type collection {1} on site {2}", id, ParentContentType.Id, parentWeb.ID);
			SPRequest request = parentWeb.Request;
			request.DeleteWorkflowAssociation(parentWeb.Url, sPWorkflowAssociation.Id);
			MakeDirty();
			SPChangeEntry ce = new SPChangeEntry(SPChangeAction.Delete, id, null, MethodBase.GetCurrentMethod());
			OnChanged(ce);
		}
	}

	internal void GenerateFullChangeList()
	{
		if (m_cm == null)
		{
			return;
		}
		m_cm.Reset();
		IEnumerator enumerator = GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				SPWorkflowAssociation sPWorkflowAssociation = (SPWorkflowAssociation)enumerator.Current;
				sPWorkflowAssociation.SetAllUpdatedFlags();
				SPChangeEntry ce = new SPChangeEntry(SPChangeAction.Add, null, sPWorkflowAssociation, s_miUpdateOrAdd);
				OnChanged(ce);
			}
		}
		finally
		{
			IDisposable disposable = enumerator as IDisposable;
			if (disposable != null)
			{
				disposable.Dispose();
			}
		}
	}

	internal override void GetAssociation(Guid associationIdToFetch, out uint columnCount, out uint rowCount, out object variantAssociation)
	{
		columnCount = 0u;
		rowCount = 0u;
		variantAssociation = null;
		if (!m_bDummy)
		{
			GetAssociationCore(associationIdToFetch, out columnCount, out rowCount, out variantAssociation);
		}
	}

	internal override void GetWorkflowAssociations(SPWorkflowAssociationCollection workflowAssociations, out uint columnCount, out uint rowCount, out object variantAssociations)
	{
		columnCount = 0u;
		rowCount = 0u;
		variantAssociations = null;
		if (m_bDummy)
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
			SPContentType parentContentType = ParentContentType;
			if (parentContentType == null)
			{
				throw new ArgumentNullException();
			}
			if (parentContentType.Id.Length != 0)
			{
				byte[] varContentTypeIdBytes = parentContentType.Id.ToByteArray();
				Guid pListId = Guid.Empty;
				SPRequest request = parentWeb.Request;
				request.GetContentTypeWorkflowAssociationsAsSafeArray(parentWeb.Url, ref pListId, varContentTypeIdBytes, parentWeb.ReadCtResourceFolder, out columnCount, out rowCount, out variantAssociations);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(926050100u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "{0}", ex.Message);
		}
	}
}
