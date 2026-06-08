using System.Collections.Generic;

namespace Microsoft.PerformancePoint.Scorecards.ServerCommon;

public sealed class ClientParameterRecord
{
	private string _providerId;

	private string _name;

	private List<string> _selections;

	private ClientParameterUpdateAction _updateAction;

	public string ProviderId
	{
		get
		{
			return _providerId;
		}
		set
		{
			_providerId = value;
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

	public List<string> Selections
	{
		get
		{
			return _selections;
		}
		set
		{
			_selections = value;
		}
	}

	public ClientParameterUpdateAction UpdateAction
	{
		get
		{
			return _updateAction;
		}
		set
		{
			_updateAction = value;
		}
	}

	public ClientParameterRecord(string providerId, string name, List<string> selections, ClientParameterUpdateAction ajaxUpdate)
	{
		_providerId = providerId;
		_name = name;
		_selections = selections;
		_updateAction = ajaxUpdate;
	}

	public ClientParameterRecord(string providerId, string name, List<string> selections)
	{
		_providerId = providerId;
		_name = name;
		_selections = selections;
		_updateAction = ClientParameterUpdateAction.AjaxRender;
	}

	public ClientParameterRecord()
	{
	}

	public void Validate()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(_providerId) || string.IsNullOrEmpty(_name) || _selections == null)
		{
			throw new BpmRenderingException(ServerCommonResources.GetString("Ajax_InvalidClientParameterRecord"), (ErrorCode)21203);
		}
	}
}
