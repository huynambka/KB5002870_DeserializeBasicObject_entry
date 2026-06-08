using System;
using System.Data;
using System.Linq;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.Queue;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Events;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class Rules : BusinessObject
{
	public Rules(IPlatformContext context)
		: base(context)
	{
	}

	public virtual DataSet GetProjectsForOwner()
	{
		return _context.Dal.Operational.Rules.GetProjectsForOwner(_context.ResId);
	}

	public virtual DataSet GetMgrResourcesOrderByName()
	{
		return _context.Dal.Operational.Rules.GetMgrResourcesOrderByName(_context.ResId);
	}

	public virtual DataSet ReadRulesSummaryForMgr()
	{
		return _context.Dal.Operational.Rules.ReadRulesSummaryForMgr(_context.ResId);
	}

	public virtual DataSet ReadProjectsForRule(Guid ruleUID)
	{
		return _context.Dal.Operational.Rules.ReadProjectsForRule(ruleUID);
	}

	public virtual DataSet ReadRevertedProjectsForRule(Guid ruleUID)
	{
		return _context.Dal.Operational.Rules.ReadRevertedProjectsForRule(ruleUID, _context.ResId);
	}

	public virtual DataSet ReadResourcesForRule(Guid ruleUID)
	{
		return _context.Dal.Operational.Rules.ReadResourcesForRule(ruleUID);
	}

	public virtual DataSet ReadRevertedResourcesForRule(Guid ruleUID)
	{
		return _context.Dal.Operational.Rules.ReadRevertedResourcesForRule(ruleUID, _context.ResId);
	}

	public virtual DataSet ReadDelegToResourcesForRule(Guid ruleUID)
	{
		return _context.Dal.Operational.Rules.ReadDelegToResourcesForRule(ruleUID);
	}

	public virtual DataSet ReadRevertedDelegToResourcesForRule(Guid ruleUID)
	{
		return _context.Dal.Operational.Rules.ReadRevertedDelegToResourcesForRule(ruleUID, _context.ResId);
	}

	public virtual void ReplaceRule(Guid ruleUID, RulesDataSet ds)
	{
		if (ds.Rules.Rows.Count != 1)
		{
			_context.Error.AddGeneralErrorTag(880424564u, ULSCat.msoulscat_PS_ProjectServerGeneral, "Incorrect use of function.", PSErrorID.GeneralInvalidOperation);
		}
		if (_context.Error.HasErrors)
		{
			return;
		}
		Guid rULE_UID = ds.Rules[0].RULE_UID;
		foreach (RulesDataSet.RulesListsRow rulesList in ds.RulesLists)
		{
			if (rulesList.RULE_UID != rULE_UID)
			{
				_context.Error.AddGeneralErrorTag(880424565u, ULSCat.msoulscat_PS_ProjectServerGeneral, "Incorrect use of function.", PSErrorID.GeneralInvalidOperation);
			}
		}
		if (_context.Error.HasErrors)
		{
			return;
		}
		CheckPermissions(ds);
		if (_context.Error.HasErrors)
		{
			return;
		}
		Validation validation = new Validation(_context, RulesDal._RulesTableInfo, ds.Rules);
		Validation.CheckDataRowStatesForCreate(ds, _context);
		validation.ValidateChanges();
		Validation validation2 = new Validation(_context, RulesDal._RulesListsTableInfo, ds.Rules);
		Validation.CheckDataRowStatesForCreate(ds, _context);
		validation2.ValidateChanges();
		if (_context.Error.HasErrors)
		{
			return;
		}
		Guid[] array = new Guid[1] { ruleUID };
		bool flag = !FirePreDeleteEvent(array);
		bool flag2 = !FirePreCreateEvent(ds);
		if (flag || flag2)
		{
			_context.Error.SendTraceTag(4012257u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Verbose, "ReplaceRule - rule was not updated because a pre-event handler cancelled the operation. [deletePreEventCancelled={0}][createPreEventCancelled={1}]", flag, flag2);
			return;
		}
		_context.Dal.BeginTransaction();
		DeleteRules(array, fireEvents: false);
		if (_context.Error.HasErrors)
		{
			_context.Dal.RollbackTransaction();
			return;
		}
		ds.EnforceConstraints = false;
		ds.Rules[0].RULE_UID = ruleUID;
		foreach (RulesDataSet.RulesListsRow rulesList2 in ds.RulesLists)
		{
			rulesList2.RULE_UID = ruleUID;
		}
		ds.EnforceConstraints = true;
		UpdateRulesWrk(ds, fireEvents: false);
		if (_context.Error.HasErrors)
		{
			_context.Dal.RollbackTransaction();
			return;
		}
		_context.Dal.CommitTransaction();
		FirePostDeleteEvent(array);
		FirePostCreateEvent(ds);
	}

	public virtual void CopyRule(Guid ruleUID)
	{
		Guid resId = _context.ResId;
		using (IProjectServerDataReader projectServerDataReader = _context.Dal.Operational.Rules.ReadRuleOwner(ruleUID))
		{
			if (projectServerDataReader.Read())
			{
				Guid guid = (Guid)projectServerDataReader.GetValue(1);
				if (guid != resId)
				{
					_context.Error.AddGeneralErrorTag(880424566u, ULSCat.msoulscat_PS_ProjectServerGeneral, "An attempt is being made to copy a rule that does not belong to the authenticated user.", PSErrorID.GeneralSecurityAccessDenied);
				}
			}
			else
			{
				_context.Error.AddGeneralErrorTag(880424567u, ULSCat.msoulscat_PS_ProjectServerGeneral, "An attempt is being made to copy a rule that does not belong to the authenticated user.", PSErrorID.GeneralSecurityAccessDenied);
			}
		}
		if (!_context.Error.HasErrors && FirePreCopyEvent(new Guid[1] { ruleUID }))
		{
			_context.Dal.Operational.Rules.CopyRule(ruleUID, PSResourceManager.PSI.GetString("RULES_COPY_PREFIX"));
			FirePostCopyEvent(new Guid[1] { ruleUID });
		}
	}

	public virtual RulesDataSet ReadRule(Guid ruleUID)
	{
		RulesDataSet rulesDataSet = _context.Dal.Operational.Rules.ReadSingleRuleForMgr(_context.ResId, ruleUID);
		if (rulesDataSet.Rules.Rows.Count != 1)
		{
			_context.Error.AddGeneralErrorTag(880424568u, ULSCat.msoulscat_PS_ProjectServerGeneral, "An attempt is being made to read a rule that does not belong to the authenticated user.", PSErrorID.GeneralSecurityAccessDenied);
		}
		if (_context.Error.HasErrors)
		{
			return null;
		}
		return rulesDataSet;
	}

	public virtual RulesFieldListDataSet ReadRulesFieldList(int lcid)
	{
		RuleFields ruleFields = new RuleFields(_context, lcid, buildLookupTable: false);
		RulesFieldListDataSet rulesFieldListDataSet = _context.Dal.Operational.Rules.ReadCustomFieldNames();
		foreach (RulesFieldListDataSet.RulesFieldListRow rulesField in rulesFieldListDataSet.RulesFieldList)
		{
			rulesField.VALIDATION_TYPE = (int)RuleField.ProjTypeToValType((PSDataType)rulesField.MD_PROP_TYPE_ENUM);
		}
		RuleField[] fields = ruleFields.Fields;
		for (int i = 0; i < fields.Length; i++)
		{
			RuleField ruleField = fields[i];
			rulesFieldListDataSet.RulesFieldList.AddRulesFieldListRow(ruleField.UID, ruleField.DisplayName, (int)ruleField.PSDataType, (int)ruleField.Source, (int)ruleField.StoreDataType);
		}
		return rulesFieldListDataSet;
	}

	public virtual void CreateRules(RulesDataSet ds)
	{
		if (ds == null)
		{
			_context.Error.AddGeneralErrorTag(913780791u, ULSCat.msoulscat_PS_ProjectServerGeneral, "Invalid Parameter", PSErrorID.GeneralParameterCannotBeNull);
			return;
		}
		CheckPermissions(ds);
		Validation validation = new Validation(_context, RulesDal._RulesTableInfo, ds.Rules);
		Validation.CheckDataRowStatesForCreate(ds, _context);
		validation.ValidateChanges();
		Validation validation2 = new Validation(_context, RulesDal._RulesListsTableInfo, ds.Rules);
		Validation.CheckDataRowStatesForCreate(ds, _context);
		validation2.ValidateChanges();
		if (!_context.Error.HasErrors)
		{
			UpdateRulesWrk(ds, fireEvents: true);
		}
	}

	public void DeleteRules(Guid[] ruleUIDs)
	{
		DeleteRules(ruleUIDs, fireEvents: true);
	}

	private void DeleteRules(Guid[] ruleUIDs, bool fireEvents)
	{
		if (ruleUIDs == null)
		{
			return;
		}
		Guid resId = _context.ResId;
		foreach (Guid ruleuid in ruleUIDs)
		{
			using (IProjectServerDataReader projectServerDataReader = _context.Dal.Operational.Rules.ReadRuleOwner(ruleuid))
			{
				if (projectServerDataReader.Read())
				{
					Guid guid = (Guid)projectServerDataReader.GetValue(1);
					if (!(guid != resId))
					{
						continue;
					}
					_context.Error.AddGeneralErrorTag(880424569u, ULSCat.msoulscat_PS_ProjectServerGeneral, "An attempt is being made to delete a rule that does not belong to the authenticated user.", PSErrorID.GeneralSecurityAccessDenied);
				}
				else
				{
					_context.Error.AddGeneralErrorTag(880424570u, ULSCat.msoulscat_PS_ProjectServerGeneral, "An attempt is being made to delete a rule that does not belong to the authenticated user.", PSErrorID.GeneralSecurityAccessDenied);
				}
			}
			break;
		}
		if (!fireEvents || FirePreDeleteEvent(ruleUIDs))
		{
			foreach (Guid ruleuid2 in ruleUIDs)
			{
				_context.Dal.Operational.Rules.DeleteRule(ruleuid2);
			}
			if (fireEvents)
			{
				FirePostDeleteEvent(ruleUIDs);
			}
		}
	}

	public virtual void QueueProcessRule(Guid jobUID, Guid ruleUID)
	{
		RulesMessage msg = new RulesMessage(_context.ResId, ruleUID);
		Enqueue(jobUID, QueueConstants.QueueMsgType.RulesProcessSingleForManager, QueueConstants.QueueMsgPriority.StandardPriority, msg);
	}

	public virtual void QueueProcessAllRules(Guid jobUID)
	{
		RulesMessage msg = new RulesMessage(_context.ResId);
		Enqueue(jobUID, QueueConstants.QueueMsgType.RulesProcessAllForManager, QueueConstants.QueueMsgPriority.StandardPriority, msg);
	}

	internal void QueueProcessAllAutoRules(Guid jobUID, Guid mgrUID)
	{
		RulesDataSet rulesDataSet = _context.Dal.Operational.Rules.ReadRulesForMgr(mgrUID);
		if (rulesDataSet != null && rulesDataSet.Rules.Count > 0 && rulesDataSet.Rules.OfType<RulesDataSet.RulesRow>().Any((RulesDataSet.RulesRow dr) => !dr.IsRULE_IS_AUTOMATICNull() && dr.RULE_IS_AUTOMATIC))
		{
			RulesMessage msg = new RulesMessage(mgrUID);
			Enqueue(jobUID, QueueConstants.QueueMsgType.RulesProcessAllAutoForManager, QueueConstants.QueueMsgPriority.StandardPriority, msg);
		}
	}

	internal void QueueProcessRulesWithCorrelation(Guid jobUID, Guid mgrUID, Guid correlationUid)
	{
		RulesDataSet rulesDataSet = _context.Dal.Operational.Rules.ReadRulesForMgr(mgrUID);
		if (rulesDataSet != null && rulesDataSet.Rules.Count > 0 && rulesDataSet.Rules.OfType<RulesDataSet.RulesRow>().Any((RulesDataSet.RulesRow dr) => !dr.IsRULE_IS_AUTOMATICNull() && dr.RULE_IS_AUTOMATIC))
		{
			RulesMessage messageBody = new RulesMessage(mgrUID);
			QueueSystem queueSystem = new QueueSystem(_context);
			Sender queueSender = queueSystem.GetQueueSender();
			queueSender.BeginMessageGroup(QueueConstants.QueueMsgType.RulesProcessAllAutoForManager, QueueConstants.QueueMsgPriority.StandardPriority, correlationUid, jobUID);
			queueSender.Send(messageBody);
			queueSender.EndMessageGroup();
		}
	}

	private bool FirePreCreateEvent(RulesDataSet ds)
	{
		ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(_context);
		RulesPreCreateEventArgs e = new RulesPreCreateEventArgs(ds);
		e = serverEventManager.Rules.FireCreating(_context, e);
		if (_context.Error.LastError != PSErrorID.GeneralActionCanceledByEventHandler)
		{
			return !e.Cancel;
		}
		return false;
	}

	private void FirePostCreateEvent(RulesDataSet ds)
	{
		ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(_context);
		RulesPostCreateEventArgs e = new RulesPostCreateEventArgs(ds);
		serverEventManager.Rules.FireCreated(_context, e);
	}

	private bool FirePreDeleteEvent(Guid[] uids)
	{
		ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(_context);
		RulesPreDeleteEventArgs e = new RulesPreDeleteEventArgs(uids);
		e = serverEventManager.Rules.FireDeleting(_context, e);
		if (_context.Error.LastError != PSErrorID.GeneralActionCanceledByEventHandler)
		{
			return !e.Cancel;
		}
		return false;
	}

	private void FirePostDeleteEvent(Guid[] uids)
	{
		ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(_context);
		RulesPostDeleteEventArgs e = new RulesPostDeleteEventArgs(uids);
		serverEventManager.Rules.FireDeleted(_context, e);
	}

	private bool FirePreCopyEvent(Guid[] uids)
	{
		ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(_context);
		RulesPreCopyEventArgs e = new RulesPreCopyEventArgs(uids);
		e = serverEventManager.Rules.FireCopying(_context, e);
		if (_context.Error.LastError != PSErrorID.GeneralActionCanceledByEventHandler)
		{
			return !e.Cancel;
		}
		return false;
	}

	private void FirePostCopyEvent(Guid[] uids)
	{
		ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(_context);
		RulesPostCopyEventArgs e = new RulesPostCopyEventArgs(uids);
		serverEventManager.Rules.FireCopied(_context, e);
	}

	private void Enqueue(Guid jobUID, QueueConstants.QueueMsgType type, QueueConstants.QueueMsgPriority priority, RulesMessage msg)
	{
		QueueSystem queueSystem = new QueueSystem(_context);
		Sender queueSender = queueSystem.GetQueueSender();
		queueSender.BeginMessageGroup(type, priority, msg.Manager, jobUID);
		queueSender.Send(msg);
		queueSender.EndMessageGroup();
	}

	private void CheckPermissions(RulesDataSet ds)
	{
		Guid resId = _context.ResId;
		foreach (RulesDataSet.RulesRow row in ds.Rules.Rows)
		{
			if (row.RES_UID_MGR != resId)
			{
				_context.Error.AddRowErrorTag(880424752u, ULSCat.msoulscat_PS_ProjectServerGeneral, row, PSErrorID.GeneralSecurityAccessDenied);
			}
		}
	}

	private void UpdateRulesWrk(RulesDataSet ds, bool fireEvents)
	{
		if (!fireEvents || FirePreCreateEvent(ds))
		{
			_context.Dal.Operational.Rules.UpdateRules(ds);
			if (fireEvents)
			{
				FirePostCreateEvent(ds);
			}
		}
	}
}
