using System.Globalization;
using System.Runtime.Serialization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Client;

namespace Microsoft.Office.Server.Search.Query;

[ClientCallableType(Name = "Sort", ServerTypeId = "{2CD54EF7-C2B3-4405-BCE3-EC521D35A7EB}", ValueObject = true)]
[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2008/08")]
public sealed class Sort
{
	[DataMember]
	internal string strProperty;

	[DataMember]
	internal SortDirection direction;

	[ClientCallableProperty]
	public string Property
	{
		get
		{
			return strProperty;
		}
		set
		{
			strProperty = value;
		}
	}

	[ClientCallableProperty]
	public SortDirection Direction
	{
		get
		{
			return direction;
		}
		set
		{
			direction = value;
		}
	}

	public override bool Equals(object other)
	{
		if (!(other is Sort sort))
		{
			return false;
		}
		if (direction == sort.direction && string.Compare(strProperty, sort.strProperty, ignoreCase: true, CultureInfo.InvariantCulture) == 0)
		{
			return true;
		}
		return false;
	}

	public override int GetHashCode()
	{
		int num = (int)direction;
		if (strProperty == null)
		{
			return num;
		}
		return SearchAdminUtils.CombineHashCodes(strProperty.GetHashCode(), num);
	}
}
