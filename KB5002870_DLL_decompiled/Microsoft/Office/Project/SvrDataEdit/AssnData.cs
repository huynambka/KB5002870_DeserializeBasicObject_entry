using System;
using System.Collections.Generic;
using Microsoft.Office.Project.DataEdit.Contours;
using Microsoft.Office.Project.DataEdit.Util;
using Microsoft.Office.Project.Scheduling;

namespace Microsoft.Office.Project.SvrDataEdit;

[Serializable]
internal class AssnData : IAssnData
{
	[NonSerialized]
	private Baseline[] _baselines;

	private CustomFieldData _customFields;

	public virtual ICustomFieldData CustomFields => _customFields;

	public virtual Guid assnGuid { get; set; }

	public virtual Guid taskGuid { get; set; }

	public virtual Guid projGuid { get; set; }

	public virtual Guid rscGuid { get; set; }

	public virtual Guid mgrGuid { get; set; }

	public virtual Guid ownerGuid { get; set; }

	public virtual double wrkTotal { get; set; }

	public virtual double wrkOvt { get; set; }

	public virtual double wrkRemaining { get; set; }

	public virtual double wrkRemainingOvt { get; set; }

	public virtual double wrkActual { get; set; }

	public virtual double wrkActualOvt { get; set; }

	public virtual double wrkRegular { get; set; }

	public virtual double wrkActualForSRA { get; set; }

	public virtual double wrkActualOvtForSRA { get; set; }

	public virtual DateTime dtStart { get; set; }

	public virtual DateTime dtFinish { get; set; }

	public virtual DateTime dtStop { get; set; }

	public virtual DateTime dtResume { get; set; }

	public virtual DateTime dtActualStart { get; set; }

	public virtual DateTime dtActualFinish { get; set; }

	public virtual RelTime durDelay { get; set; }

	public virtual double costTotal { get; set; }

	public virtual double costOvt { get; set; }

	public virtual double costRemaining { get; set; }

	public virtual double costRemainingOvt { get; set; }

	public virtual double costActual { get; set; }

	public virtual double costActualOvt { get; set; }

	public virtual double costRegular { get; set; }

	public virtual CturWork hwdtb { get; set; }

	public virtual CturWork hawdtb { get; set; }

	public virtual CturWork hawdtbOvt { get; set; }

	public virtual CturWork hawdtbForSRA { get; set; }

	public virtual CturWork hawdtbOvtForSRA { get; set; }

	public virtual CturCost hcostActual { get; set; }

	public virtual CturRate rateCost { get; set; }

	public virtual double workBudget { get; set; }

	public virtual double costBudget { get; set; }

	public virtual CturWork hWorkBudget { get; set; }

	public virtual CturCost hCostBudget { get; set; }

	public virtual ContourExceptions actualExcept { get; set; }

	public virtual ContourExceptions remainingExcept { get; set; }

	public virtual double units { get; set; }

	public virtual bool fMaterial { get; set; }

	public virtual RelTime levelingDelay { get; set; }

	public virtual bool fWork { get; set; }

	public virtual bool fCost { get; set; }

	public virtual short rateTable { get; set; }

	public virtual string name { get; set; }

	public virtual double pctWrkComplete { get; set; }

	public virtual bool fCostIsValid { get; set; }

	public virtual int trackingMode { get; set; }

	public virtual Guid assnStatus { get; set; }

	public virtual bool fUpdateNeeded { get; set; }

	public virtual string submitNote { get; set; }

	public virtual bool fIsDeleted { get; set; }

	public virtual bool fIsNew { get; set; }

	public virtual int approvalStatus { get; set; }

	public virtual bool fIsUpdated { get; set; }

	public virtual bool fIsInConflict { get; set; }

	public virtual bool fRemovedByRes { get; set; }

	public virtual bool fLockedByMgr { get; set; }

	public virtual short rateScale { get; set; }

	public virtual bool fIsConfirmed { get; set; }

	public virtual bool fNewAssn { get; set; }

	public virtual bool fResponsePending { get; set; }

	public virtual short bookingType { get; set; }

	public virtual int revisionCounter { get; set; }

	public virtual DateTime submittedOn { get; set; }

	public virtual int taskManagementFlags { get; set; }

	public virtual bool fIsDelegated { get; set; }

	public virtual bool fSysIgnoreResCal { get; set; }

	public virtual bool fIsOverallocated { get; set; }

	public virtual Baseline[] baselines
	{
		get
		{
			return _baselines;
		}
		set
		{
			_baselines = value;
		}
	}

	public AssnData()
	{
		_customFields = new CustomFieldData();
	}

	public void Copy(IAssnData data)
	{
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		data.assnGuid = assnGuid;
		data.taskGuid = taskGuid;
		data.rscGuid = rscGuid;
		data.projGuid = projGuid;
		data.mgrGuid = mgrGuid;
		data.ownerGuid = ownerGuid;
		data.name = name;
		data.wrkActual = wrkActual;
		data.wrkActualForSRA = wrkActualForSRA;
		data.wrkActualOvt = wrkActualOvt;
		data.wrkActualOvtForSRA = wrkActualOvtForSRA;
		data.wrkOvt = wrkOvt;
		data.wrkRegular = wrkRegular;
		data.wrkRemaining = wrkRemaining;
		data.wrkRemainingOvt = wrkRemainingOvt;
		data.wrkTotal = wrkTotal;
		data.dtStart = dtStart;
		data.dtFinish = dtFinish;
		data.dtStop = dtStop;
		data.dtResume = dtResume;
		data.dtActualStart = dtActualStart;
		data.dtActualFinish = dtActualFinish;
		data.durDelay = durDelay;
		data.costActual = costActual;
		data.costActualOvt = costActualOvt;
		data.costOvt = costOvt;
		data.costRemaining = costRemaining;
		data.costRemainingOvt = costRemainingOvt;
		data.costRegular = costRegular;
		data.costTotal = costTotal;
		data.hwdtb = hwdtb;
		data.hawdtb = hawdtb;
		data.hawdtbOvt = hawdtbOvt;
		data.hawdtbForSRA = hawdtbForSRA;
		data.hawdtbOvtForSRA = hawdtbOvtForSRA;
		data.hcostActual = hcostActual;
		data.workBudget = workBudget;
		data.costBudget = costBudget;
		data.hWorkBudget = hWorkBudget;
		data.hCostBudget = hCostBudget;
		data.actualExcept = actualExcept;
		data.remainingExcept = remainingExcept;
		data.units = units;
		data.levelingDelay = levelingDelay;
		data.fMaterial = fMaterial;
		data.fWork = fWork;
		data.fCost = fCost;
		data.rateTable = rateTable;
		data.levelingDelay = levelingDelay;
		data.pctWrkComplete = pctWrkComplete;
		data.fCostIsValid = fCostIsValid;
		data.trackingMode = trackingMode;
		data.assnStatus = assnStatus;
		data.fUpdateNeeded = fUpdateNeeded;
		data.submitNote = submitNote;
		data.fIsDeleted = fIsDeleted;
		data.fIsNew = fIsNew;
		data.approvalStatus = approvalStatus;
		data.fIsUpdated = fIsUpdated;
		data.fIsInConflict = fIsInConflict;
		data.fRemovedByRes = fRemovedByRes;
		data.fLockedByMgr = fLockedByMgr;
		data.rateScale = rateScale;
		data.fIsConfirmed = fIsConfirmed;
		data.baselines = baselines;
		data.fNewAssn = fNewAssn;
		data.fResponsePending = fResponsePending;
		data.bookingType = bookingType;
		data.submittedOn = submittedOn;
		data.revisionCounter = revisionCounter;
		data.fIsDelegated = fIsDelegated;
		data.taskManagementFlags = taskManagementFlags;
		Dictionary<Guid, object> dictionary = new Dictionary<Guid, object>();
		CustomFields.CopyCustomFieldValuesTo(dictionary);
		foreach (KeyValuePair<Guid, object> item in dictionary)
		{
			data.CustomFields.SetCustomFieldValue(item.Key, item.Value, item.Value is List<LookupTableValueData>);
		}
	}
}
