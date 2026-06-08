using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.WebServices;

[DataContract]
public class ChameleonParameter : IChameleonParameter
{
	[DataMember]
	private object value;

	public ChameleonParameter(object p)
	{
		value = p;
	}

	public object GetParameter()
	{
		return value;
	}
}
