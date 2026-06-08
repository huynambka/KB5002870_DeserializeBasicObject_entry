using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ApplicationRegistry.Search;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class EntityInstanceEnumeratorHandle
{
	private static Random randomGenerator = new Random();

	private long temporalValue;

	private int randomValue;

	internal EntityInstanceEnumeratorHandle()
	{
		temporalValue = DateTime.Now.Ticks;
		randomValue = randomGenerator.Next();
	}

	public override bool Equals(object obj)
	{
		if (obj is EntityInstanceEnumeratorHandle entityInstanceEnumeratorHandle && entityInstanceEnumeratorHandle.temporalValue == temporalValue && entityInstanceEnumeratorHandle.randomValue == randomValue)
		{
			return true;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return checked(temporalValue + randomValue).GetHashCode();
	}

	public override string ToString()
	{
		return temporalValue.ToString(CultureInfo.CurrentCulture) + ":" + randomValue.ToString(CultureInfo.CurrentCulture);
	}
}
