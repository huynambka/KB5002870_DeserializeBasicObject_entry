using System;
using Microsoft.Office.Project.DataEdit.Contours;

namespace Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency;

internal class Task : ITaskNodeConsistency
{
	private bool _isDirty;

	private Guid _guid;

	private double _costRegular;

	private Int64ContourEx _hwdtb;

	private Int64ContourEx _hawdtb;

	private bool _fSummary;

	private string _name;

	private bool _fSubProj;

	private bool _fMilestone;

	private bool _fNull;

	private Guid _parentGuid;

	private Guid _publishedGuid;

	private short _durFormat;

	private bool _fCostIsValid;

	private string _freeformStartString;

	private string _freeformFinishString;

	private string _freeformDurationString;

	private short _durFreeformFormat;

	private Guid _mgrGuid;

	private DateTime _dtConstraint;

	private short _consType;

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

	public Int64ContourEx hwdtb
	{
		get
		{
			return _hwdtb;
		}
		set
		{
			if (_hwdtb != value)
			{
				_hwdtb = value;
				_isDirty = true;
			}
		}
	}

	public Int64ContourEx hawdtb
	{
		get
		{
			return _hawdtb;
		}
		set
		{
			if (_hawdtb != value)
			{
				_hawdtb = value;
				_isDirty = true;
			}
		}
	}

	public bool fSummary
	{
		get
		{
			return _fSummary;
		}
		set
		{
			if (_fSummary != value)
			{
				_fSummary = value;
				_isDirty = true;
			}
		}
	}

	public string name
	{
		get
		{
			return _name;
		}
		set
		{
			if (_name != value)
			{
				_name = value;
				_isDirty = true;
			}
		}
	}

	public bool fSubProj
	{
		get
		{
			return _fSubProj;
		}
		set
		{
			if (_fSubProj != value)
			{
				_fSubProj = value;
				_isDirty = true;
			}
		}
	}

	public bool fMilestone
	{
		get
		{
			return _fMilestone;
		}
		set
		{
			if (_fMilestone != value)
			{
				_fMilestone = value;
				_isDirty = true;
			}
		}
	}

	public bool fNull
	{
		get
		{
			return _fNull;
		}
		set
		{
			if (_fNull != value)
			{
				_fNull = value;
				_isDirty = true;
			}
		}
	}

	public Guid parentGuid
	{
		get
		{
			return _parentGuid;
		}
		set
		{
			if (_parentGuid != value)
			{
				_parentGuid = value;
				_isDirty = true;
			}
		}
	}

	public Guid publishedGuid
	{
		get
		{
			return _publishedGuid;
		}
		set
		{
			if (_publishedGuid != value)
			{
				_publishedGuid = value;
				_isDirty = true;
			}
		}
	}

	public short durFormat
	{
		get
		{
			return _durFormat;
		}
		set
		{
			if (_durFormat != value)
			{
				_durFormat = value;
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

	public string freeformStartString
	{
		get
		{
			return _freeformStartString;
		}
		set
		{
			if (_freeformStartString != value)
			{
				_freeformStartString = value;
				_isDirty = true;
			}
		}
	}

	public string freeformFinishString
	{
		get
		{
			return _freeformFinishString;
		}
		set
		{
			if (_freeformFinishString != value)
			{
				_freeformFinishString = value;
				_isDirty = true;
			}
		}
	}

	public string freeformDurationString
	{
		get
		{
			return _freeformDurationString;
		}
		set
		{
			if (_freeformDurationString != value)
			{
				_freeformDurationString = value;
				_isDirty = true;
			}
		}
	}

	public short durFreeformFormat
	{
		get
		{
			return _durFreeformFormat;
		}
		set
		{
			if (_durFreeformFormat != value)
			{
				_durFreeformFormat = value;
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
			_mgrGuid = value;
		}
	}

	public DateTime dtConstraint
	{
		get
		{
			return _dtConstraint;
		}
		set
		{
			if (_dtConstraint != value)
			{
				_dtConstraint = value;
				_isDirty = true;
			}
		}
	}

	public short consType
	{
		get
		{
			return _consType;
		}
		set
		{
			if (_consType != value)
			{
				_consType = value;
				_isDirty = true;
			}
		}
	}
}
