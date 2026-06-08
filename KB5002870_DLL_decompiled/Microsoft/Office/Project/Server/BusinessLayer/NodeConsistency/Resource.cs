using System;
using Microsoft.Office.Project.DataEdit.Contours;

namespace Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency;

internal class Resource : IResourceNodeConsistency
{
	private bool _isDirty;

	private Guid _guid;

	private Guid _entRscGuid;

	private DateTime _dtFrom;

	private DateTime _dtTo;

	private double _costRegular;

	private bool _fCostIsValid;

	private short _bookingType;

	private CturRate _rateTableA;

	private CturRate _rateTableB;

	private CturRate _rateTableC;

	private CturRate _rateTableD;

	private CturRate _rateTableE;

	private string _name;

	private bool _isEnt;

	private bool _isTeam;

	private Guid _defaultOwnerGuid;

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

	public Guid entRscGuid
	{
		get
		{
			return _entRscGuid;
		}
		set
		{
			if (_entRscGuid != value)
			{
				_entRscGuid = value;
				_isDirty = true;
			}
		}
	}

	public DateTime dtFrom
	{
		get
		{
			return _dtFrom;
		}
		set
		{
			if (_dtFrom != value)
			{
				_dtFrom = value;
				_isDirty = true;
			}
		}
	}

	public DateTime dtTo
	{
		get
		{
			return _dtTo;
		}
		set
		{
			if (_dtTo != value)
			{
				_dtTo = value;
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

	public short bookingType
	{
		get
		{
			return _bookingType;
		}
		set
		{
			if (_bookingType != value)
			{
				_bookingType = value;
				_isDirty = true;
			}
		}
	}

	public CturRate rateTableA
	{
		get
		{
			return _rateTableA;
		}
		set
		{
			if (_rateTableA != value)
			{
				_rateTableA = value;
				_isDirty = true;
			}
		}
	}

	public CturRate rateTableB
	{
		get
		{
			return _rateTableB;
		}
		set
		{
			if (_rateTableB != value)
			{
				_rateTableB = value;
				_isDirty = true;
			}
		}
	}

	public CturRate rateTableC
	{
		get
		{
			return _rateTableC;
		}
		set
		{
			if (_rateTableC != value)
			{
				_rateTableC = value;
				_isDirty = true;
			}
		}
	}

	public CturRate rateTableD
	{
		get
		{
			return _rateTableD;
		}
		set
		{
			if (_rateTableD != value)
			{
				_rateTableD = value;
				_isDirty = true;
			}
		}
	}

	public CturRate rateTableE
	{
		get
		{
			return _rateTableE;
		}
		set
		{
			if (_rateTableE != value)
			{
				_rateTableE = value;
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

	public bool isEnt
	{
		get
		{
			return _isEnt;
		}
		set
		{
			if (_isEnt != value)
			{
				_isEnt = value;
				_isDirty = true;
			}
		}
	}

	public bool isTeam
	{
		get
		{
			return _isTeam;
		}
		set
		{
			if (_isTeam != value)
			{
				_isTeam = value;
				_isDirty = true;
			}
		}
	}

	public Guid defaultOwnerGuid
	{
		get
		{
			return _defaultOwnerGuid;
		}
		set
		{
			if (_defaultOwnerGuid != value)
			{
				_defaultOwnerGuid = value;
				_isDirty = true;
			}
		}
	}
}
