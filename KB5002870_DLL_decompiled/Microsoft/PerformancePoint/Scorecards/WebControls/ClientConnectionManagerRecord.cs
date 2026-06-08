using System.Collections.Generic;
using Microsoft.PerformancePoint.Scorecards.ServerCommon;

namespace Microsoft.PerformancePoint.Scorecards.WebControls;

public sealed class ClientConnectionManagerRecord
{
	private List<ClientWebPartRecord> _webPartRecords;

	private List<ClientParameterRecord> _parameterRecords;

	private List<ClientTransformerRecord> _transformerRecords;

	private List<ClientConnectionRecord> _connectionRecords;

	private ClientConditionalVisibilityRecord _conditionalVisibilityRecord;

	private string _renderWebPartContentUri = string.Empty;

	private string _parameterSelectionsElementId = string.Empty;

	private string _viewStateElementId = string.Empty;

	private bool _autoApplyFilterUpdates;

	private bool _saveUserFilterChoices;

	private string _activateApplyButtonFunction = string.Empty;

	public List<ClientWebPartRecord> WebPartRecords
	{
		get
		{
			if (_webPartRecords == null)
			{
				_webPartRecords = new List<ClientWebPartRecord>();
			}
			return _webPartRecords;
		}
		set
		{
			_webPartRecords = value;
		}
	}

	public List<ClientParameterRecord> ParameterRecords
	{
		get
		{
			if (_parameterRecords == null)
			{
				_parameterRecords = new List<ClientParameterRecord>();
			}
			return _parameterRecords;
		}
		set
		{
			_parameterRecords = value;
		}
	}

	public List<ClientTransformerRecord> TransformerRecords
	{
		get
		{
			if (_transformerRecords == null)
			{
				_transformerRecords = new List<ClientTransformerRecord>();
			}
			return _transformerRecords;
		}
		set
		{
			_transformerRecords = value;
		}
	}

	public List<ClientConnectionRecord> ConnectionRecords
	{
		get
		{
			if (_connectionRecords == null)
			{
				_connectionRecords = new List<ClientConnectionRecord>();
			}
			return _connectionRecords;
		}
		set
		{
			_connectionRecords = value;
		}
	}

	public ClientConditionalVisibilityRecord ConditionalVisibilityRecord
	{
		get
		{
			return _conditionalVisibilityRecord;
		}
		set
		{
			_conditionalVisibilityRecord = value;
		}
	}

	public string RenderWebPartContentUri
	{
		get
		{
			return _renderWebPartContentUri;
		}
		set
		{
			_renderWebPartContentUri = value;
		}
	}

	public string SaveParameterSelectionUri { get; set; }

	public string ParameterSelectionsElementId
	{
		get
		{
			return _parameterSelectionsElementId;
		}
		set
		{
			_parameterSelectionsElementId = value;
		}
	}

	public string ViewStateElementId
	{
		get
		{
			return _viewStateElementId;
		}
		set
		{
			_viewStateElementId = value;
		}
	}

	public bool AutoApplyFilterUpdates
	{
		get
		{
			return _autoApplyFilterUpdates;
		}
		set
		{
			_autoApplyFilterUpdates = value;
		}
	}

	public bool SaveUserFilterChoices
	{
		get
		{
			return _saveUserFilterChoices;
		}
		set
		{
			_saveUserFilterChoices = value;
		}
	}

	public string ActivateApplyButtonFunction
	{
		get
		{
			return _activateApplyButtonFunction;
		}
		set
		{
			_activateApplyButtonFunction = value;
		}
	}

	public ClientParameterRecord AddParameterRecord(string providerId, string parameterName, List<string> selections)
	{
		return AddParameterRecord(providerId, parameterName, selections, (ClientParameterUpdateAction)0);
	}

	public ClientParameterRecord AddParameterRecord(string providerId, string parameterName, List<string> selections, ClientParameterUpdateAction ajaxUpdate)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected O, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		ClientParameterRecord val = ParameterRecords.Find((ClientParameterRecord r) => r.ProviderId == providerId && r.Name == parameterName);
		if (val != null)
		{
			val.UpdateAction = ajaxUpdate;
		}
		else
		{
			val = new ClientParameterRecord(providerId, parameterName, selections, ajaxUpdate);
			ParameterRecords.Add(val);
		}
		return val;
	}
}
