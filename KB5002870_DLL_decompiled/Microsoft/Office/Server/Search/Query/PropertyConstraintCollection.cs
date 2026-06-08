using System.Collections;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query;

[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2008/08")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class PropertyConstraintCollection
{
	[DataMember]
	private List<PropertyConstraint> m_constraints;

	public int Count => m_constraints.Count;

	public PropertyConstraint this[int index] => m_constraints[index];

	internal PropertyConstraintCollection()
	{
		m_constraints = new List<PropertyConstraint>();
	}

	internal void AddConstraint(string prop, string[] values)
	{
		m_constraints.Add(new PropertyConstraint(prop, values));
	}

	public IEnumerator GetEnumerator()
	{
		return m_constraints.GetEnumerator();
	}
}
