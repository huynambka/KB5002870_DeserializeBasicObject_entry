using System;
using System.Collections;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class ControlEventsHost : ControlEvents
{
	private const string ClickedEventName = "Clicked";

	private Hashtable _subscribersList;

	private EventManagerHost _eventsManager;

	private WeakReference _solution;

	private Solution Solution => (Solution)_solution.Target;

	public override object this[string controlID]
	{
		get
		{
			if (!_subscribersList.Contains(controlID))
			{
				if (_eventsManager.AllowEventsHookup)
				{
					if (!ExistsListenableControlWithId(controlID))
					{
						throw OMExceptionManager.CreateInvalidControlException(controlID);
					}
					_subscribersList.Add(controlID, new ButtonEventHost(Solution));
					return _subscribersList[controlID];
				}
				throw OMExceptionManager.CreateEventBindingException("Clicked");
			}
			return _subscribersList[controlID];
		}
	}

	internal Hashtable Subscribers => _subscribersList;

	internal ControlEventsHost(EventManagerHost eventsManager, Solution solution)
	{
		_subscribersList = new Hashtable();
		_eventsManager = eventsManager;
		_solution = new WeakReference(solution);
	}

	private bool ExistsListenableControlWithId(string controlId)
	{
		if (Solution != null)
		{
			return controlId != null;
		}
		return false;
	}
}
