using System;
using System.Collections;
using System.Threading;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.Search.Query;

internal class TimeZoneManager
{
	private static Hashtable _GlobalTimeZones;

	internal static SPTimeZone LookupTimeZone(int timeZoneID)
	{
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Expected O, but got Unknown
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		if (timeZoneID < 0)
		{
			return null;
		}
		try
		{
			if (_GlobalTimeZones == null)
			{
				Hashtable hashtable = new Hashtable();
				SPTimeZoneCollection globalTimeZones = SPRegionalSettings.GlobalTimeZones;
				if (globalTimeZones != null)
				{
					foreach (SPTimeZone item in (SPBaseCollection)globalTimeZones)
					{
						SPTimeZone val = item;
						hashtable.Add(Convert.ToInt32(val.ID), val);
					}
				}
				Interlocked.Exchange(ref _GlobalTimeZones, hashtable);
			}
			return (SPTimeZone)_GlobalTimeZones[timeZoneID];
		}
		catch (Exception)
		{
			return null;
		}
	}
}
