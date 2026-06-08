using System;
using System.Globalization;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.Office.Server.Search.Query;

[ClientCallableType(Name = "ReorderingRule", ServerTypeId = "{D8566F46-74B1-4d92-BA88-0EFD23B36F71}", ValueObject = true)]
[DataContract]
[Serializable]
public sealed class ReorderingRule
{
	[NonSerialized]
	internal const int customRange = 10;

	[ClientCallable]
	[DataMember]
	public ReorderingRuleMatchType MatchType { get; set; }

	[ClientCallable]
	[DataMember]
	public string MatchValue { get; set; }

	[ClientCallable]
	[DataMember]
	public int Boost { get; set; }

	internal int CustomRange => 10;

	public override string ToString()
	{
		return ((int)MatchType).ToString(CultureInfo.InvariantCulture) + "_" + Boost.ToString(CultureInfo.InvariantCulture) + "_" + MatchValue;
	}

	public void Parse(string value)
	{
		string[] array = value.Split(new char[1] { '_' }, 3);
		if (array.Length != 3)
		{
			throw new ArgumentException("value should be in a format Type_Boost_Value");
		}
		int matchType = int.Parse(array[0]);
		MatchType = (ReorderingRuleMatchType)matchType;
		Boost = int.Parse(array[1]);
		MatchValue = array[2];
	}
}
