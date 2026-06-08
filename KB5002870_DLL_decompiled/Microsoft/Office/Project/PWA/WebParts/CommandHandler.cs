using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA.WebParts;

public class CommandHandler : ICommandObject, IEnumerable<ICommandObject>, IEnumerable
{
	private IList<ICommandObject> _items = new List<ICommandObject>();

	private string _commandId;

	private bool _enabled = true;

	private string _text;

	private string _iconSrc;

	private string _executeCommand;

	public string ClientId
	{
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return string.Empty;
		}
	}

	public string CommandId
	{
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return _commandId;
		}
	}

	public bool Enabled
	{
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return _enabled;
		}
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		set
		{
			foreach (ICommandObject item in _items)
			{
				item.Enabled = value;
			}
			_enabled = value;
		}
	}

	public string Text
	{
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return _text;
		}
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		set
		{
			foreach (ICommandObject item in _items)
			{
				item.Text = value;
			}
			_text = value;
		}
	}

	public string IconSrc
	{
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return _iconSrc;
		}
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		set
		{
			foreach (ICommandObject item in _items)
			{
				item.IconSrc = value;
			}
			_iconSrc = value;
		}
	}

	public string ExecuteCommand
	{
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return _executeCommand;
		}
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		set
		{
			foreach (ICommandObject item in _items)
			{
				item.ExecuteCommand = value;
			}
			_executeCommand = value;
		}
	}

	public string ClientWrapperClass
	{
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			throw new Exception("The method or operation is not implemented.");
		}
	}

	public void AppendItem(ICommandObject item)
	{
		_items.Add(item);
	}

	public bool RemoveItem(ICommandObject item)
	{
		return _items.Remove(item);
	}

	public CommandHandler(string commandId)
	{
		_commandId = commandId;
	}

	public void SynchronizeItems()
	{
		PropertyInfo[] properties = typeof(ICommandObject).GetProperties();
		PropertyInfo[] array = properties;
		foreach (PropertyInfo propertyInfo in array)
		{
			if (!propertyInfo.PropertyType.IsClass)
			{
				continue;
			}
			object obj = null;
			foreach (ICommandObject item in _items)
			{
				if (obj == null)
				{
					obj = propertyInfo.GetValue(item, null);
				}
			}
			if (obj == null)
			{
				continue;
			}
			foreach (ICommandObject item2 in _items)
			{
				if (propertyInfo.GetValue(item2, null) == null)
				{
					propertyInfo.SetValue(item2, obj, null);
				}
			}
		}
	}

	IEnumerator<ICommandObject> IEnumerable<ICommandObject>.GetEnumerator()
	{
		return _items.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return _items.GetEnumerator();
	}
}
