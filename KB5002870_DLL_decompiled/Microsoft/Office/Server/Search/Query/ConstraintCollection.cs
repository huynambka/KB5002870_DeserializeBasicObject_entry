using System.Collections;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.Query;

[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2008/08")]
internal abstract class ConstraintCollection : Constraint, IEnumerable
{
	[DataMember]
	private List<Constraint> m_constraints;

	public int Count => m_constraints.Count;

	public Constraint this[int index] => m_constraints[index];

	internal ConstraintCollection()
	{
		m_constraints = new List<Constraint>();
	}

	public void Add(Constraint constraint)
	{
		m_constraints.Add(constraint);
	}

	public IEnumerator GetEnumerator()
	{
		return m_constraints.GetEnumerator();
	}

	public void Clear()
	{
		m_constraints.Clear();
	}
}
