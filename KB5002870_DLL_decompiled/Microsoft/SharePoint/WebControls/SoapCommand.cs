using System.Web.UI;
using System.Web.UI.WebControls;

namespace Microsoft.SharePoint.WebControls;

[ParseChildren(false)]
internal class SoapCommand
{
	private string _url;

	private string _port;

	private string _serviceName;

	private string _action;

	private string _envelope;

	private ParameterCollection _parameters;

	public string Url
	{
		get
		{
			return _url;
		}
		set
		{
			_url = value;
		}
	}

	public string Port
	{
		get
		{
			return _port;
		}
		set
		{
			_port = value;
		}
	}

	public string ServiceName
	{
		get
		{
			return _serviceName;
		}
		set
		{
			_serviceName = value;
		}
	}

	public string Action
	{
		get
		{
			return _action;
		}
		set
		{
			_action = value;
		}
	}

	public string Envelope
	{
		get
		{
			return _envelope;
		}
		set
		{
			_envelope = value;
		}
	}

	public ParameterCollection Parameters
	{
		get
		{
			return _parameters;
		}
		set
		{
			_parameters = value;
		}
	}

	public SoapCommand()
	{
		_url = (_port = (_serviceName = (_action = (_envelope = string.Empty))));
	}
}
