using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.JsonUtilities;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA.WebParts;

public class CommandHandlerGroup : IJsonSerializable, IEnumerable
{
	private IDictionary<string, CommandHandler> _handlers;

	public CommandHandler this[string commandId]
	{
		get
		{
			if (_handlers == null)
			{
				_handlers = new Dictionary<string, CommandHandler>();
			}
			if (!_handlers.ContainsKey(commandId))
			{
				_handlers[commandId] = new CommandHandler(commandId);
			}
			return _handlers[commandId];
		}
		set
		{
			if (_handlers == null)
			{
				_handlers = new Dictionary<string, CommandHandler>();
			}
			if (!_handlers.ContainsKey(commandId))
			{
				_handlers[commandId] = new CommandHandler(commandId);
			}
			_handlers[commandId] = value;
		}
	}

	public void ClearAll()
	{
		_handlers = null;
	}

	public void SynchronizeAll()
	{
		if (_handlers == null)
		{
			return;
		}
		foreach (string key in _handlers.Keys)
		{
			_handlers[key].SynchronizeItems();
		}
	}

	public IEnumerator GetEnumerator()
	{
		return _handlers.Values.GetEnumerator();
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public string ToJson(Serializer s)
	{
		Dictionary<string, List<object>> dictionary = new Dictionary<string, List<object>>();
		if (_handlers != null)
		{
			foreach (string key in _handlers.Keys)
			{
				dictionary[key] = new List<object>();
				foreach (ICommandObject item in (IEnumerable<ICommandObject>)_handlers[key])
				{
					dictionary[key].Add(new object[2] { item.ClientId, item.ClientWrapperClass });
				}
			}
		}
		if (s != null)
		{
			return s.SerializeToJson((object)dictionary);
		}
		return Serializer.Shared.SerializeToJson((object)dictionary);
	}
}
