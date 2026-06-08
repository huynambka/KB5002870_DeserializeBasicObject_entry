using System.Collections.Generic;
using System.Xml.XPath;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal sealed class CalculationsState
{
	internal const int MaximumStackDepth = 15;

	private int _currentStackDepth;

	private bool _exceededMaximumStackDepth;

	private bool _ignoreCalculationsVerification;

	private bool _addedWarning;

	private List<XPathNavigator>[] _liveTargetsMatrix;

	internal int CurrentStackDepth
	{
		get
		{
			return _currentStackDepth;
		}
		set
		{
			_currentStackDepth = value;
			if (_currentStackDepth > 15)
			{
				_exceededMaximumStackDepth = true;
				_ignoreCalculationsVerification = true;
			}
		}
	}

	internal bool ExceededMaximumStackDepth => _exceededMaximumStackDepth;

	internal bool IgnoreCalculationsVerification
	{
		get
		{
			return _ignoreCalculationsVerification;
		}
		set
		{
			_ignoreCalculationsVerification = value;
		}
	}

	internal bool AddedWarning
	{
		get
		{
			return _addedWarning;
		}
		set
		{
			_addedWarning = value;
		}
	}

	internal CalculationsState()
	{
		ResetStateOnRoundtrip();
	}

	private void ResetStateOnRoundtrip()
	{
		_addedWarning = false;
		_ignoreCalculationsVerification = false;
		_liveTargetsMatrix = null;
		ResetStateOnEvent();
	}

	internal void ResetStateOnEvent()
	{
		_currentStackDepth = 0;
		_exceededMaximumStackDepth = false;
	}

	internal List<XPathNavigator> GetLiveTargets(int calculationCount, int index)
	{
		if (_liveTargetsMatrix == null)
		{
			_liveTargetsMatrix = new List<XPathNavigator>[calculationCount];
		}
		if (_liveTargetsMatrix[index] == null)
		{
			_liveTargetsMatrix[index] = new List<XPathNavigator>(1);
		}
		return _liveTargetsMatrix[index];
	}
}
