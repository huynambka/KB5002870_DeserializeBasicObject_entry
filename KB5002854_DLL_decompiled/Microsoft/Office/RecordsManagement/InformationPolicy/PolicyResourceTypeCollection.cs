using System.Collections;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.RecordsManagement.InformationPolicy;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class PolicyResourceTypeCollection : IEnumerable
{
	private class Enumerator : IEnumerator
	{
		private PolicyResourceTypeCollection m_Base;

		private int m_Index;

		object IEnumerator.Current => m_Base[m_Index];

		internal Enumerator(PolicyResourceTypeCollection policyResourceTypeCollection)
		{
			m_Base = policyResourceTypeCollection;
			m_Index = -1;
		}

		bool IEnumerator.MoveNext()
		{
			m_Index++;
			return m_Index < m_Base.Count;
		}

		void IEnumerator.Reset()
		{
			m_Index = -1;
		}
	}

	private XmlNodeList m_xmlNodeList;

	public PolicyResourceType this[int index] => new PolicyResourceType(m_xmlNodeList[index]);

	public int Count => m_xmlNodeList.Count;

	internal PolicyResourceTypeCollection(XmlNodeList xmlNodeList)
	{
		m_xmlNodeList = xmlNodeList;
	}

	public IEnumerator GetEnumerator()
	{
		return new Enumerator(this);
	}
}
