using System;
using Microsoft.Office.Project.DataEdit.Contours;
using Microsoft.Office.Project.DataEdit.Util;
using Microsoft.Office.Project.Scheduling;

namespace Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency;

internal class Assignment : IAssignmentNodeConsistency
{
	private bool _isDirty;

	private ProjectContourType _contourChanges;

	private Guid _guid;

	private double _costRegular;

	private ContourExceptions _actualExcept;

	private ContourExceptions _remainingExcept;

	private CturCost _hcostActual;

	private CturRate _rateCost;

	private bool _fMaterial;

	private RelTime _levelingDelay;

	private bool _fWork;

	private bool _fCost;

	private int _trackingMode;

	private bool _fCostIsValid;

	private Guid _mgrGuid;

	private bool _mgrUpdated;

	private Guid _ownerGuid;

	public bool IsDirty
	{
		get
		{
			return _isDirty;
		}
		set
		{
			_isDirty = value;
		}
	}

	public ProjectContourType ContourChanges => _contourChanges;

	public Guid guid
	{
		get
		{
			return _guid;
		}
		set
		{
			if (_guid != value)
			{
				_guid = value;
				_isDirty = true;
			}
		}
	}

	public double costRegular
	{
		get
		{
			return _costRegular;
		}
		set
		{
			if (_costRegular != value)
			{
				_costRegular = value;
				_isDirty = true;
			}
		}
	}

	public ContourExceptions actualExcept
	{
		get
		{
			return _actualExcept;
		}
		set
		{
			if (_actualExcept != value)
			{
				_actualExcept = value;
				_isDirty = true;
			}
		}
	}

	public ContourExceptions remainingExcept
	{
		get
		{
			return _remainingExcept;
		}
		set
		{
			if (_remainingExcept != value)
			{
				_remainingExcept = value;
				_isDirty = true;
			}
		}
	}

	public CturCost hcostActual
	{
		get
		{
			return _hcostActual;
		}
		set
		{
			if (_hcostActual != value)
			{
				_hcostActual = value;
				_isDirty = true;
			}
		}
	}

	public CturRate rateCost
	{
		get
		{
			return _rateCost;
		}
		set
		{
			if (_rateCost != value)
			{
				_rateCost = value;
				_isDirty = true;
			}
		}
	}

	public bool fMaterial
	{
		get
		{
			return _fMaterial;
		}
		set
		{
			if (_fMaterial != value)
			{
				_fMaterial = value;
				_isDirty = true;
			}
		}
	}

	public RelTime levelingDelay
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _levelingDelay;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			if (_levelingDelay != value)
			{
				_levelingDelay = value;
				_isDirty = true;
			}
		}
	}

	public bool fWork
	{
		get
		{
			return _fWork;
		}
		set
		{
			if (_fWork != value)
			{
				_fWork = value;
				_isDirty = true;
			}
		}
	}

	public bool fCost
	{
		get
		{
			return _fCost;
		}
		set
		{
			if (_fCost != value)
			{
				_fCost = value;
				_isDirty = true;
			}
		}
	}

	public int trackingMode
	{
		get
		{
			return _trackingMode;
		}
		set
		{
			if (_trackingMode != value)
			{
				_trackingMode = value;
				_isDirty = true;
			}
		}
	}

	public bool fCostIsValid
	{
		get
		{
			return _fCostIsValid;
		}
		set
		{
			if (_fCostIsValid != value)
			{
				_fCostIsValid = value;
				_isDirty = true;
			}
		}
	}

	public Guid mgrGuid
	{
		get
		{
			return _mgrGuid;
		}
		set
		{
			if (_mgrGuid != value)
			{
				_mgrGuid = value;
				_isDirty = true;
			}
		}
	}

	public bool mgrUpdated
	{
		get
		{
			return _mgrUpdated;
		}
		set
		{
			if (_mgrUpdated != value)
			{
				_mgrUpdated = value;
				_isDirty = true;
			}
		}
	}

	public Guid ownerGuid
	{
		get
		{
			return _ownerGuid;
		}
		set
		{
			if (_ownerGuid != value)
			{
				_ownerGuid = value;
				_isDirty = true;
			}
		}
	}

	public void ContourChanged(ProjectContourType contourChange)
	{
		_contourChanges |= contourChange;
	}
}
