namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal sealed class RulesState
{
	internal const int MaximumStackDepth = 15;

	private int _currentStackDepth;

	private bool _exceededMaximumStackDepth;

	private bool _addedWarning;

	private bool _exitRuleSet;

	private RepeatingElementState _repeatingElement;

	internal RepeatingElementState RepeatingElement
	{
		get
		{
			return _repeatingElement;
		}
		set
		{
			_repeatingElement = value;
		}
	}

	internal static int MaxStackDepth => 15;

	internal bool ExitRuleSet
	{
		get
		{
			return _exitRuleSet;
		}
		set
		{
			_exitRuleSet = value;
		}
	}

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
			}
		}
	}

	internal bool ExceededMaximumStackDepth => _exceededMaximumStackDepth;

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

	internal RulesState()
	{
		ResetStateOnRoundtrip();
	}

	private void ResetStateOnRoundtrip()
	{
		_addedWarning = false;
		_exitRuleSet = false;
		ResetStateOnEvent();
	}

	internal void ResetStateOnEvent()
	{
		_currentStackDepth = 0;
		_exceededMaximumStackDepth = false;
		_exitRuleSet = false;
		_repeatingElement = RepeatingElementState.UnInitialized;
	}
}
