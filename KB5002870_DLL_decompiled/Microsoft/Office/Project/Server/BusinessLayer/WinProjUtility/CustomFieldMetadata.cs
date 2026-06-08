using System;
using System.Runtime.InteropServices;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility;

internal class CustomFieldMetadata
{
	private Guid _guid;

	private int _pid;

	private CustomField.LocalType _propType;

	private int _maxValues;

	private Guid _ltGuid = Guid.Empty;

	private ContainerID _cntrId;

	private VarEnum _varType;

	private bool _isEnterprise;

	private bool _isWorkflowControlled;

	private bool _isMultilineText;

	internal Guid Guid => _guid;

	internal int Pid => _pid;

	internal CustomField.LocalType PropertyType => _propType;

	internal int MaxValues => _maxValues;

	internal Guid LookupTableGuid => _ltGuid;

	internal bool HasLookupTable => Guid.Empty != _ltGuid;

	internal ContainerID ContainerID => _cntrId;

	internal VarEnum VarType => _varType;

	internal bool IsEnterprise => _isEnterprise;

	internal bool IsHiddenFromWinproj
	{
		get
		{
			if (!_isWorkflowControlled)
			{
				return _isMultilineText;
			}
			return true;
		}
	}

	internal CustomFieldMetadata(Guid guid, int pid, CustomField.LocalType propType, int maxValues, Guid ltGuid, ContainerID cntrId, bool isEnterprise, bool isWorkflowControlled, bool isMultilineText)
	{
		_guid = guid;
		_pid = pid;
		_propType = propType;
		_maxValues = maxValues;
		_ltGuid = ltGuid;
		_cntrId = cntrId;
		_isEnterprise = isEnterprise;
		_isWorkflowControlled = isWorkflowControlled;
		_isMultilineText = isMultilineText;
		if (Guid.Empty != _ltGuid)
		{
			_varType = VarEnum.VT_CLSID;
		}
		else
		{
			_varType = WinProjUtility.GetVarType(_propType);
		}
	}
}
