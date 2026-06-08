using System;
using System.Collections;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "TimeZoneCollection", ServerTypeId = "117cbf47-7e74-4165-b26b-c24180ab2095", CollectionChildItemType = typeof(SPTimeZone), CollectionIndexerMethodClientName = "GetById", SampleUrl = "{apiroot}/web/RegionalSettings/TimeZones")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public class SPTimeZoneCollection : SPBaseCollection
{
	private ArrayList m_rgTimeZones;

	public override int Count
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return m_rgTimeZones.Count;
		}
	}

	public SPTimeZone this[int index] => (SPTimeZone)m_rgTimeZones[index];

	internal override bool IsDirty => false;

	internal SPTimeZoneCollection(object[,] rgTz)
	{
		m_rgTimeZones = new ArrayList();
		int length = rgTz.GetLength(1);
		for (int i = 0; i < length; i++)
		{
			ushort wID = Convert.ToUInt16(rgTz[0, i], CultureInfo.InvariantCulture);
			string strDisplay = Convert.ToString(rgTz[1, i], CultureInfo.InvariantCulture);
			m_rgTimeZones.Add(new SPTimeZone(wID, strDisplay));
		}
	}

	[ClientCallableMethod(CacheReturnValue = true)]
	internal SPTimeZone GetById(int id)
	{
		for (int i = 0; i < Count; i++)
		{
			SPTimeZone sPTimeZone = this[i];
			if (sPTimeZone.Id == id)
			{
				return sPTimeZone;
			}
		}
		throw new ArgumentOutOfRangeException("id");
	}

	internal TimeZoneInfo GetTimeZoneInfoById(int id)
	{
		for (int i = 0; i < Count; i++)
		{
			SPTimeZone sPTimeZone = this[i];
			if (sPTimeZone.Id == id)
			{
				return TimeZoneInfo.FindSystemTimeZoneById(sPTimeZone.KeyName);
			}
		}
		throw new ArgumentOutOfRangeException("id");
	}

	internal override object ItemAtIndex(int iIndex)
	{
		return this[iIndex];
	}

	internal override void Undirty()
	{
	}
}
