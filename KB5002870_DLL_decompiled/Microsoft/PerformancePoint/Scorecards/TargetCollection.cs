using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[KnownType(typeof(Target))]
[Serializable]
public class TargetCollection : ElementCollectionBase<TargetCollection, Target>
{
	private RepositoryLocation ownerKpiLocation = new RepositoryLocation();

	[XmlElement]
	public RepositoryLocation OwnerKpiLocation
	{
		get
		{
			return ownerKpiLocation;
		}
		set
		{
			ownerKpiLocation = ((value == null) ? new RepositoryLocation() : value.Clone());
			using IEnumerator<Target> enumerator = GetEnumerator();
			while (enumerator.MoveNext())
			{
				Target current = enumerator.Current;
				current.OwnerKpiLocation = ownerKpiLocation;
				if (current.StatedScore != null)
				{
					current.StatedScore.OwnerKpiLocation = ownerKpiLocation;
				}
			}
		}
	}

	public override TargetCollection Clone()
	{
		TargetCollection targetCollection = base.Clone();
		targetCollection.OwnerKpiLocation = ownerKpiLocation;
		return targetCollection;
	}

	protected override void InsertItem(int index, Target item)
	{
		if (item != null && !RepositoryLocation.IsNullOrEmpty(ownerKpiLocation))
		{
			item.OwnerKpiLocation = ownerKpiLocation;
			if (item.StatedScore != null)
			{
				item.StatedScore.OwnerKpiLocation = ownerKpiLocation;
			}
		}
		base.InsertItem(index, item);
	}
}
