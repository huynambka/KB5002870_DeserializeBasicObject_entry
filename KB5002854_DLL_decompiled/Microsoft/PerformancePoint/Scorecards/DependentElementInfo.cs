using System;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class DependentElementInfo
{
	private RepositoryListCollection dependentLists;

	private FirstClassElementCollection dependentElements;

	[XmlArray]
	public RepositoryListCollection DependentLists => dependentLists;

	[XmlArray]
	public FirstClassElementCollection DependentElements => dependentElements;

	public DependentElementInfo()
	{
		dependentLists = new RepositoryListCollection();
		dependentElements = new FirstClassElementCollection();
	}
}
