using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.PerformancePoint.Scorecards.WebControls.Transforms;

[WebPartTransformer(typeof(ITransformableBIDataProvider), typeof(IWebPartParameters))]
public class TransformableBIDataProviderToWebPartParametersTransformer : WebPartTransformer, IWebPartParameters, IClientConnectableTransformer
{
	private string _id;

	private TransformerConfigurationRecord _configuration = new TransformerConfigurationRecord();

	private List<string> _inUseParameterNames = new List<string>();

	private ITransformableBIDataProvider _dataProvider;

	private Dictionary<string, string> _parameterValues;

	private PropertyDescriptorCollection _schema;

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

	public List<string> InUseParameterNames => _inUseParameterNames;

	public PropertyDescriptorCollection Schema => _schema;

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

	public ReadOnlyCollection<BIProviderParameter> ProviderParameters => _dataProvider.ProviderParameters;

	public ReadOnlyCollection<BIConsumerParameter> ConsumerParameters
	{
		get
		{
			List<BIConsumerParameter> list = new List<BIConsumerParameter>();
			foreach (PropertyDescriptor item2 in _schema)
			{
				BIConsumerParameter item = new BIConsumerParameter(item2.Name, acceptsMultipleValues: false, typeof(string));
				list.Add(item);
			}
			return new ReadOnlyCollection<BIConsumerParameter>(list);
		}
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

	public void GetParametersData(ParametersCallback callback)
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
		callback(_parameterValues);
	}

	private void Provider_GetResultData(ReadOnlyCollection<BIDataResult> dataResults)
	{
		_parameterValues = new Dictionary<string, string>();
		foreach (BIDataResult dataResult in dataResults)
		{
			TransformProviderConsumerRecord val = _configuration.ProviderConsumerTransformations.FindByMappingId(dataResult.MappingId);
			List<string> list = new List<string>();
			foreach (DataRow row in dataResult.DataTable.Rows)
			{
				list.Add((string)row[val.ValuesColumnName]);
			}
			string value = null;
			if (val.EncodeAsSet)
			{
				value = string.Format(CultureInfo.InvariantCulture, "{{{0}}}", new object[1] { string.Join(",", list.ToArray()) });
			}
			else if (list.Count > 0)
			{
				value = list[0];
			}
			_parameterValues.Add(val.ConsumerParameterName, value);
		}
	}

	public void SetConsumerSchema(PropertyDescriptorCollection schema)
	{
		_schema = schema;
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

	public override Control CreateConfigurationControl()
	{
		return new TransformableBIDataProviderToWebPartParametersUI(this);
	}

	protected override void LoadConfigurationState(object savedState)
	{
		ConfigurationState = (TransformerConfigurationRecord)((savedState is TransformerConfigurationRecord) ? savedState : null);
	}

	protected override object SaveConfigurationState()
	{
		return ConfigurationState;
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
}
