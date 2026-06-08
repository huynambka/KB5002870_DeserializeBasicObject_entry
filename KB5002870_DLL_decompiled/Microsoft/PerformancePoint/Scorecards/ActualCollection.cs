using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class ActualCollection : ElementCollectionBase<ActualCollection, KpiMeasure>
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
			using IEnumerator<KpiMeasure> enumerator = GetEnumerator();
			while (enumerator.MoveNext())
			{
				KpiMeasure current = enumerator.Current;
				current.OwnerKpiLocation = ownerKpiLocation;
			}
		}
	}

	public override ActualCollection Clone()
	{
		ActualCollection actualCollection = base.Clone();
		actualCollection.ownerKpiLocation = ownerKpiLocation;
		return actualCollection;
	}

	protected override void InsertItem(int index, KpiMeasure item)
	{
		if (item != null && !RepositoryLocation.IsNullOrEmpty(ownerKpiLocation))
		{
			item.OwnerKpiLocation = ownerKpiLocation;
		}
		base.InsertItem(index, item);
	}

	protected override void RemoveItem(int index)
	{
		if (base.Count == 1)
		{
			ArgumentOutOfRangeException ex = new ArgumentOutOfRangeException(ClientResources.GetString("Index"), ClientResources.GetString("CantDelete_LastActual"));
			throw ex;
		}
		base.RemoveItem(index);
	}
}
