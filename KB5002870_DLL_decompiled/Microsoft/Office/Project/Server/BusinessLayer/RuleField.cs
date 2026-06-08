using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal struct RuleField
{
	private Guid? _uid;

	private Microsoft.Office.Project.Server.Library.Rules.ValueType? _storeDataType;

	private PSDataType? _psDataType;

	private string _fieldName;

	private string _oledbName;

	private string _displayName;

	private Microsoft.Office.Project.Server.Library.Rules.FieldSource _fieldSource;

	public Guid UID
	{
		get
		{
			return _uid.Value;
		}
		set
		{
			_uid = value;
		}
	}

	public Microsoft.Office.Project.Server.Library.Rules.ValueType StoreDataType => _storeDataType.Value;

	public PSDataType PSDataType
	{
		get
		{
			return _psDataType.Value;
		}
		set
		{
			_psDataType = value;
			_storeDataType = ProjTypeToValType(value);
		}
	}

	public string PhysicalName
	{
		get
		{
			return _fieldName;
		}
		set
		{
			_fieldName = value;
		}
	}

	public string DisplayName
	{
		get
		{
			return _displayName;
		}
		set
		{
			_displayName = value;
		}
	}

	public string OleDBName => _oledbName;

	public Microsoft.Office.Project.Server.Library.Rules.FieldSource Source => _fieldSource;

	public RuleField(string oledbName, Microsoft.Office.Project.Server.Library.Rules.FieldSource fieldSource)
	{
		_uid = null;
		_storeDataType = null;
		_psDataType = null;
		_fieldName = null;
		_displayName = null;
		_oledbName = oledbName;
		_fieldSource = fieldSource;
	}

	public static Microsoft.Office.Project.Server.Library.Rules.ValueType ProjTypeToValType(PSDataType projFieldType)
	{
		switch (projFieldType)
		{
		case PSDataType.STRING:
		case PSDataType.RTF:
		case PSDataType.HLFRIENDLYNAME:
		case PSDataType.HLTARGET:
		case PSDataType.HLLOCATION:
		case PSDataType.HLHREF:
			return Microsoft.Office.Project.Server.Library.Rules.ValueType.StringType;
		case PSDataType.PERCENT:
			return Microsoft.Office.Project.Server.Library.Rules.ValueType.IntType;
		case PSDataType.DATE:
		case PSDataType.FINISHDATE:
			return Microsoft.Office.Project.Server.Library.Rules.ValueType.DateType;
		case PSDataType.DURATION:
		case PSDataType.WORK:
		case PSDataType.ELAPSEDDUR:
			return Microsoft.Office.Project.Server.Library.Rules.ValueType.DoubleType;
		case PSDataType.COST:
			return Microsoft.Office.Project.Server.Library.Rules.ValueType.DoubleType;
		case PSDataType.NUMBER:
		case PSDataType.DOUBLE:
			return Microsoft.Office.Project.Server.Library.Rules.ValueType.DoubleType;
		case PSDataType.BOOL:
		case PSDataType.YESNO:
			return Microsoft.Office.Project.Server.Library.Rules.ValueType.BoolType;
		case PSDataType.UID:
		case PSDataType.PRIORITY:
		case PSDataType.CONSTYPE:
		case PSDataType.WORKRATE:
		case PSDataType.COSTRATE:
		case PSDataType.UNITS:
		case PSDataType.ACCRUAL:
		case PSDataType.CONTOURTYPE:
		case PSDataType.WORD:
		case PSDataType.TIMELABEL:
		case PSDataType.TIME:
		case PSDataType.LONG:
		case PSDataType.LINK:
		case PSDataType.TASKTYPE:
		case PSDataType.EXID:
		case PSDataType.WGUSER:
			return Microsoft.Office.Project.Server.Library.Rules.ValueType.IntType;
		default:
			return Microsoft.Office.Project.Server.Library.Rules.ValueType.StringType;
		}
	}
}
