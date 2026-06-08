using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class TimephasedWorkCollection : ITimephasedWorkCollection, IEnumerable<ITimephasedWork>, IEnumerable
{
	private IEnumerable<ITimephasedWork> _workItems;

	public Guid Id { get; private set; }

	public string Name { get; private set; }

	internal TimephasedWorkCollection(IEnumerable<ITimephasedWork> workItems, Guid id, string name)
	{
		_workItems = workItems;
		Name = name;
		Id = id;
	}

	public IEnumerator<ITimephasedWork> GetEnumerator()
	{
		return _workItems.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
