using System;
using System.Runtime.Serialization;
using Microsoft.Office.Server.Search.Administration;

namespace Microsoft.Office.Server.Search.Query;

[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2008/08")]
[Obsolete("This class is replaced by the query property bag, using the keys SearchAlert.PropBagKey_ChangeType and SearchAlert.PropBagKey_AlertBaselineTime.")]
public sealed class AlertInfo : ICloneable
{
	internal DateTime lastUpdateTime;

	internal AlertChangeType changeType;

	[DataMember]
	public DateTime LastUpdateTime
	{
		get
		{
			return lastUpdateTime;
		}
		set
		{
			lastUpdateTime = value;
		}
	}

	[DataMember]
	public AlertChangeType ChangeType
	{
		get
		{
			return changeType;
		}
		set
		{
			changeType = value;
		}
	}

	public override bool Equals(object other)
	{
		if (!(other is AlertInfo alertInfo))
		{
			return false;
		}
		if (lastUpdateTime == alertInfo.lastUpdateTime && changeType == alertInfo.changeType)
		{
			return true;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return SearchAdminUtils.CombineHashCodes(lastUpdateTime.GetHashCode(), (int)changeType);
	}

	public object Clone()
	{
		AlertInfo alertInfo = new AlertInfo();
		alertInfo.LastUpdateTime = LastUpdateTime;
		alertInfo.ChangeType = ChangeType;
		return alertInfo;
	}

	public override string ToString()
	{
		return $"{LastUpdateTime.ToString()},{ChangeType.ToString()}";
	}
}
