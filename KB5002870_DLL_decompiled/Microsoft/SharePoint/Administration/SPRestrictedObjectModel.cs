using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPRestrictedObjectModel : SPAutoSerializingObject
{
	[Persisted]
	private SPObjectModelTypeCollection m_restrictedTypes;

	public SPObjectModelTypeCollection RestrictedTypes
	{
		get
		{
			SPObjectModelTypeCollection sPObjectModelTypeCollection = m_restrictedTypes;
			if (sPObjectModelTypeCollection == null)
			{
				sPObjectModelTypeCollection = (m_restrictedTypes = new SPObjectModelTypeCollection());
			}
			return sPObjectModelTypeCollection;
		}
	}
}
