using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Microsoft.SharePoint.Client;

public sealed class ClientServiceEventArgs : EventArgs
{
	private ReadOnlyCollection<object> m_objects;

	internal new static readonly ClientServiceEventArgs Empty = new ClientServiceEventArgs();

	public ReadOnlyCollection<object> RequestedObjects => m_objects;

	private ClientServiceEventArgs()
	{
		m_objects = new ReadOnlyCollection<object>(new List<object>());
	}

	internal ClientServiceEventArgs(ReadOnlyCollection<object> objects)
	{
		if (objects == null)
		{
			throw new ArgumentNullException("objects");
		}
		m_objects = objects;
	}
}
