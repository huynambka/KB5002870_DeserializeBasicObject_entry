using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Linq;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class AssociationChangedEventArgs<T> : EventArgs
{
	public T Item { get; private set; }

	public AssociationChangedState State { get; private set; }

	public AssociationChangedEventArgs(T item, AssociationChangedState state)
	{
		Item = item;
		State = state;
	}
}
