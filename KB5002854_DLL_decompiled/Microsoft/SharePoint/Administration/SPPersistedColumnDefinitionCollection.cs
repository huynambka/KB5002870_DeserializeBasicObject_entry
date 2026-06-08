using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPPersistedColumnDefinitionCollection : SPPersistedChildCollection<SPPersistedColumnDefinition>
{
	internal SPPersistedColumnDefinitionCollection(SPPersistedObject parent)
		: base(parent)
	{
	}

	public override SPPersistedColumnDefinition Add(SPPersistedColumnDefinition columnDefinition)
	{
		return base.Add(columnDefinition);
	}

	public void Remove(SPPersistedColumnDefinition columnDefinition)
	{
		if (!(columnDefinition == null))
		{
			Remove(columnDefinition.Id);
		}
	}
}
