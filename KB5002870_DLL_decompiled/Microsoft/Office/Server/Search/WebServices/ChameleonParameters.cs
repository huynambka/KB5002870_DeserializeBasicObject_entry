using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.WebServices;

[DataContract]
[KnownType(typeof(ChameleonParameter))]
public class ChameleonParameters
{
	[DataMember]
	private List<IChameleonParameter> parameters;

	public int Count => parameters.Count;

	public object this[int key]
	{
		get
		{
			return parameters[key].GetParameter();
		}
		set
		{
			parameters[key] = new ChameleonParameter(value);
		}
	}

	public ChameleonParameters()
	{
		parameters = new List<IChameleonParameter>();
	}

	public ChameleonParameters(object[] array)
	{
		parameters = new List<IChameleonParameter>();
		foreach (object p in array)
		{
			parameters.Add(new ChameleonParameter(p));
		}
	}

	public object FirstOrDefault()
	{
		return parameters.FirstOrDefault()?.GetParameter();
	}

	public static implicit operator ChameleonParameters(object[] array)
	{
		return new ChameleonParameters(array);
	}

	public static implicit operator object[](ChameleonParameters p)
	{
		return p.parameters.Select((IChameleonParameter i) => i.GetParameter()).ToArray();
	}

	public string GetSignature()
	{
		return string.Join(",", parameters.Select((IChameleonParameter o) => (o != null) ? o.GetType().Name : "OUT"));
	}
}
