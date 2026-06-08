using System;
using System.Collections.Generic;
using System.Linq;
using AbsBlobStore.SerializationElements;

namespace AbsBlobStore;

public class AbsContainerPool : IEquatable<AbsContainerPool>
{
	private object _logObject;

	public GeoAndManagementInfo GeoAndManagementInfo { get; private set; }

	public IEnumerable<AbsContainer> Containers { get; private set; }

	internal string ContainerName => Containers.FirstOrDefault()?.Uri.GetResourceName();

	internal object LogObject => _logObject ?? (_logObject = new
	{
		GeoRegion = GeoAndManagementInfo.GeoRegion,
		ServiceType = GeoAndManagementInfo.ServiceType.ToString(),
		Containers = Containers.Select((AbsContainer c) => c.LogObject).ToList()
	});

	public AbsContainerPool(GeoAndManagementInfo geoAndManagementInfo, IList<AbsContainer> containers)
	{
		GeoAndManagementInfo = geoAndManagementInfo;
		Containers = containers;
	}

	public AbsContainerPool(IList<AbsContainer> containers)
	{
		GeoAndManagementInfo geoAndManagementInfo = new GeoAndManagementInfo();
		if (containers.Count > 0)
		{
			geoAndManagementInfo.ServiceType = Utils.GetAbsServiceTypeFromUri(containers[0].Uri);
		}
		GeoAndManagementInfo = geoAndManagementInfo;
		Containers = containers;
	}

	internal static AbsContainerPool Deserialize(AbsContainerPoolElement element)
	{
		GeoAndManagementInfo geoAndManagementInfo = null;
		List<AbsContainer> list = new List<AbsContainer>();
		foreach (SerializationElement child in element.Children)
		{
			if (child is AbsContainerElement element2)
			{
				list.Add(AbsContainer.Deserialize(element2));
			}
			else if (child is GeoAndManagementInfoElement geoAndManagementInfoElement)
			{
				GeoAndManagementInfo geoAndManagementInfo2 = new GeoAndManagementInfo();
				geoAndManagementInfo2.GeoRegion = geoAndManagementInfoElement.GeoRegion;
				geoAndManagementInfo2.ServiceType = (AbsServiceType)geoAndManagementInfoElement.ServiceType;
				geoAndManagementInfo = geoAndManagementInfo2;
			}
		}
		return new AbsContainerPool(geoAndManagementInfo, list);
	}

	internal void Serialize(SerializationWriter writer)
	{
		AbsContainerPoolElement element = new AbsContainerPoolElement();
		writer.WriteStart(element);
		GeoAndManagementInfoElement geoAndManagementInfoElement = new GeoAndManagementInfoElement();
		geoAndManagementInfoElement.GeoRegion = GeoAndManagementInfo.GeoRegion;
		geoAndManagementInfoElement.ServiceType = (uint)GeoAndManagementInfo.ServiceType;
		GeoAndManagementInfoElement element2 = geoAndManagementInfoElement;
		writer.Write(element2);
		foreach (AbsContainer container in Containers)
		{
			container.Serialize(writer);
		}
		writer.WriteEnd(element);
	}

	public bool Equals(AbsContainerPool other)
	{
		if (other != null && GeoAndManagementInfo.Equals(other.GeoAndManagementInfo))
		{
			return Containers.SequenceEqual(other.Containers);
		}
		return false;
	}
}
