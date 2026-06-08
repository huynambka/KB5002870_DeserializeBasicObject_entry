using System.Collections.Generic;
using System.Globalization;
using System.Web.Script.Serialization;

namespace Microsoft.PerformancePoint.Scorecards.ServerCommon;

public sealed class ClientUpdateParameterRecord
{
	private string _clientId;

	private string _name;

	private List<string> _selections;

	public string ClientId
	{
		get
		{
			return _clientId;
		}
		set
		{
			_clientId = value;
		}
	}

	public string Name
	{
		get
		{
			return _name;
		}
		set
		{
			_name = value;
		}
	}

	public List<string> Selections => _selections;

	public ClientUpdateParameterRecord(string clientId, string name, List<string> selections)
	{
		_clientId = clientId;
		_name = name;
		_selections = selections;
	}

	public static string GenerateClientUpdateParametersJavaScript(List<ClientUpdateParameterRecord> updateParameters)
	{
		return string.Format(CultureInfo.InvariantCulture, "PPSMA.ClientConnectionManager.get_instance().updateParameters({0});", new object[1] { new JavaScriptSerializer().Serialize(updateParameters) });
	}
}
