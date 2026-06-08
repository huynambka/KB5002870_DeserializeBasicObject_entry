using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.PerformancePoint.Scorecards.WebControls.Transforms;

[WebPartTransformer(typeof(ITransformableBIDataProvider), typeof(IFilterValues))]
public class TransformableBIDataProviderToFilterValuesTransformer : WebPartTransformer, IFilterValues, IClientConnectableTransformer
{
	private ITransformableBIDataProvider _dataProvider;

	private ReadOnlyCollection<ConsumerParameter> _consumerParameters;

	private List<string> _parameterValues = new List<string>();

	private string _id;

	private TransformerConfigurationRecord _configuration = new TransformerConfigurationRecord();

	private List<string> _inUseParameterNames = new List<string>();

	public ReadOnlyCollection<BIProviderParameter> ProviderParameters => _dataProvider.ProviderParameters;

	public ReadOnlyCollection<BIConsumerParameter> ConsumerParameters
	{
		get
		{
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Invalid comparison between Unknown and I4
			List<BIConsumerParameter> list = new List<BIConsumerParameter>();
			foreach (ConsumerParameter consumerParameter in _consumerParameters)
			{
				BIConsumerParameter item = new BIConsumerParameter(consumerParameter.Name, (int)consumerParameter.Capabilities == 4, typeof(string));
				list.Add(item);
			}
			return new ReadOnlyCollection<BIConsumerParameter>(list);
		}
	}

	public string ParameterName
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return _configuration.ProviderConsumerTransformations.Records[0].ConsumerParameterName;
		}
	}

	public ReadOnlyCollection<string> ParameterValues
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			if (_dataProvider != null && _dataProvider.ProviderParameters != null)
			{
				_inUseParameterNames = new List<string>();
				List<BIDataRequest> list = new List<BIDataRequest>();
				foreach (TransformProviderConsumerRecord record in _configuration.ProviderConsumerTransformations.Records)
				{
					BIDataRequest bIDataRequest = new BIDataRequest(record);
					list.Add(bIDataRequest);
					_inUseParameterNames.Add(bIDataRequest.ProviderParameterName);
				}
				_dataProvider.GetResultData(Provider_GetResultData, new ReadOnlyCollection<BIDataRequest>(list), isLegacyConnection: true);
			}
			return new ReadOnlyCollection<string>(_parameterValues);
		}
	}

	public string AssemblyQualifiedName => GetType().AssemblyQualifiedName;

	public string ID
	{
		get
		{
			if (string.IsNullOrEmpty(_id))
			{
				_id = Guid.NewGuid().ToString("N");
			}
			return _id;
		}
		set
		{
			_id = value;
		}
	}

	[Personalizable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public TransformerConfigurationRecord ConfigurationState
	{
		get
		{
			return _configuration;
		}
		set
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Expected O, but got Unknown
			if (value == null)
			{
				_configuration = new TransformerConfigurationRecord();
				return;
			}
			if (!value.IsValid())
			{
				throw WebPartException.InvalidTransformerConfigurationRecord();
			}
			_configuration = value;
		}
	}

	public List<string> InUseParameterNames => _inUseParameterNames;

	[CLSCompliant(false)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public void SetConsumerParameters(ReadOnlyCollection<ConsumerParameter> parameters)
	{
		_consumerParameters = parameters;
	}

	public BIProviderParameter LookupProviderParameter(string id)
	{
		foreach (BIProviderParameter providerParameter in _dataProvider.ProviderParameters)
		{
			if (providerParameter.Id == id)
			{
				return providerParameter;
			}
		}
		return null;
	}

	public override object Transform(object providerData)
	{
		_dataProvider = providerData as ITransformableBIDataProvider;
		if (_dataProvider == null)
		{
			throw WebPartException.UnknownProviderException();
		}
		return this;
	}

	private void Provider_GetResultData(ReadOnlyCollection<BIDataResult> dataResults)
	{
		_parameterValues = new List<string>();
		foreach (BIDataResult dataResult in dataResults)
		{
			TransformProviderConsumerRecord val = _configuration.ProviderConsumerTransformations.FindByMappingId(dataResult.MappingId);
			List<string> list = new List<string>();
			foreach (DataRow row in dataResult.DataTable.Rows)
			{
				list.Add((string)row[val.ValuesColumnName]);
			}
			if (val.EncodeAsSet)
			{
				string item = null;
				if (list.Count > 0)
				{
					item = string.Format(CultureInfo.InvariantCulture, "{{{0}}}", new object[1] { string.Join(",", list.ToArray()) });
				}
				_parameterValues.Add(item);
			}
			else
			{
				_parameterValues.AddRange(list);
			}
		}
	}

	public override Control CreateConfigurationControl()
	{
		return new TransformableBIDataProviderToFilterValuesUI(this);
	}

	protected override void LoadConfigurationState(object savedState)
	{
		ConfigurationState = (TransformerConfigurationRecord)((savedState is TransformerConfigurationRecord) ? savedState : null);
	}

	protected override object SaveConfigurationState()
	{
		return ConfigurationState;
	}

	public void LoadConfiguration(string configuration)
	{
		JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
		_configuration = javaScriptSerializer.Deserialize<TransformerConfigurationRecord>(configuration);
	}

	public string SaveConfiguration()
	{
		JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
		return javaScriptSerializer.Serialize(_configuration);
	}
}
