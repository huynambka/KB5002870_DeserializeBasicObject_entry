using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.IO;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.PerformancePoint.Scorecards.WebControls.Transforms;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.PerformancePoint.Scorecards.WebControls;

[WebPartTransformer(typeof(ITransformableBIDataProvider), typeof(IBIDataProvider))]
public class TransformableBIDataProviderTransformer : WebPartTransformer, IBIDataProvider, IClientConnectableTransformer, IBIVisibilityTransformer
{
	private ITransformableBIDataProvider _dataProvider;

	private ReadOnlyCollection<BIConsumerParameter> _consumerParameters;

	private BIDataCallback _consumerDataCallback;

	private string _id = Guid.NewGuid().ToString();

	private string _dataProviderTitle;

	private string _dataProviderConnectionPointName;

	private TransformerConfigurationRecord _configuration = new TransformerConfigurationRecord();

	public ITransformableBIDataProvider Provider => _dataProvider;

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

	public string ConfigurationTag
	{
		private get
		{
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			XmlSerializer xmlSerializer = new XmlSerializer(typeof(TransformerConfigurationRecord));
			try
			{
				StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
				xmlSerializer.Serialize(stringWriter, _configuration);
				return stringWriter.ToString();
			}
			catch (InvalidOperationException ex)
			{
				throw new BpmDevException("Malformed Configuration property.", ex.InnerException);
			}
		}
		set
		{
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			XmlSerializer xmlSerializer = new XmlSerializer(typeof(TransformerConfigurationRecord));
			try
			{
				XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
				xmlReaderSettings.ConformanceLevel = ConformanceLevel.Auto;
				xmlReaderSettings.IgnoreComments = true;
				xmlReaderSettings.IgnoreWhitespace = true;
				xmlReaderSettings.IgnoreProcessingInstructions = true;
				using XmlReader xmlReader = XmlReader.Create(new StringReader(SPHttpUtility.HtmlDecode(value.Trim())), xmlReaderSettings);
				ref TransformerConfigurationRecord configuration = ref _configuration;
				object obj = xmlSerializer.Deserialize(xmlReader);
				configuration = (TransformerConfigurationRecord)((obj is TransformerConfigurationRecord) ? obj : null);
			}
			catch (InvalidOperationException ex)
			{
				throw new BpmDevException("Malformed Configuration property.", ex.InnerException);
			}
		}
	}

	public ReadOnlyCollection<BIConsumerParameter> ConsumerParameters => _consumerParameters;

	public ReadOnlyCollection<BIProviderParameter> ProviderParameters => _dataProvider.ProviderParameters;

	public string AssemblyQualifiedName => GetType().AssemblyQualifiedName;

	public string ID
	{
		get
		{
			return _id;
		}
		set
		{
			_id = value;
		}
	}

	public List<string> InUseParameterNames
	{
		get
		{
			List<string> list = new List<string>();
			foreach (TransformProviderConsumerRecord record in _configuration.ProviderConsumerTransformations.Records)
			{
				if (!list.Contains(record.ProviderParameterName))
				{
					list.Add(record.ProviderParameterName);
				}
			}
			return list;
		}
	}

	public bool IsVisibilityDefined
	{
		get
		{
			if (Provider != null && Provider.IsVisibilityDefined)
			{
				return _configuration.ConditionalVisibilityRecord.IsDefined;
			}
			return false;
		}
	}

	public string ProviderParameterName => _configuration.ConditionalVisibilityRecord.ProviderParameterName;

	public List<string> VisibilitySelections => _configuration.ConditionalVisibilityRecord.VisibilitySelections;

	public bool IsVisible
	{
		get
		{
			if (!Provider.IsVisibilityDefined)
			{
				return true;
			}
			if (Provider.VisibilitySelections == null || Provider.VisibilitySelections.Count == 0)
			{
				return false;
			}
			foreach (string visibilitySelection in VisibilitySelections)
			{
				if (Provider.VisibilitySelections.Contains(visibilitySelection))
				{
					return true;
				}
			}
			return false;
		}
	}

	public bool IsDefaultVisibility
	{
		get
		{
			if (_configuration.ConditionalVisibilityRecord.IsDefined)
			{
				return _configuration.ConditionalVisibilityRecord.IsDefaultVisibility;
			}
			return false;
		}
	}

	public string DataProviderTitle
	{
		get
		{
			return _dataProviderTitle;
		}
		set
		{
			_dataProviderTitle = value;
		}
	}

	public string DataProviderConnectionPointName
	{
		get
		{
			return _dataProviderConnectionPointName;
		}
		set
		{
			_dataProviderConnectionPointName = value;
		}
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

	protected override void LoadConfigurationState(object savedState)
	{
		ConfigurationState = (TransformerConfigurationRecord)((savedState is TransformerConfigurationRecord) ? savedState : null);
	}

	protected override object SaveConfigurationState()
	{
		return ConfigurationState;
	}

	private void ValidateTransformRecordConfiguration()
	{
		ValidateTransformRecordConsumerParameters();
		ValidateTransformRecordProviderParameters();
	}

	private void ValidateTransformRecordProviderParameters()
	{
		foreach (TransformProviderConsumerRecord record in _configuration.ProviderConsumerTransformations.Records)
		{
			BIProviderParameter bIProviderParameter = null;
			foreach (BIProviderParameter providerParameter in _dataProvider.ProviderParameters)
			{
				if (record.ProviderParameterName == providerParameter.Id)
				{
					bIProviderParameter = providerParameter;
					break;
				}
			}
			if (bIProviderParameter == null)
			{
				throw WebPartException.UnknownTransformProviderParameter(record.ProviderParameterName);
			}
			PropertyDescriptor propertyDescriptor = null;
			foreach (PropertyDescriptor item in bIProviderParameter.Schema)
			{
				if (record.ValuesColumnName == item.Name)
				{
					propertyDescriptor = item;
				}
			}
			if (propertyDescriptor == null)
			{
				throw WebPartException.InvalidTransformProviderParameterType(record.ProviderParameterName, record.TypeFullName);
			}
		}
	}

	private void ValidateTransformRecordConsumerParameters()
	{
		foreach (TransformProviderConsumerRecord record in _configuration.ProviderConsumerTransformations.Records)
		{
			BIConsumerParameter bIConsumerParameter = null;
			foreach (BIConsumerParameter consumerParameter in ConsumerParameters)
			{
				if (record.ConsumerParameterName == consumerParameter.Name)
				{
					bIConsumerParameter = consumerParameter;
					break;
				}
			}
			if (bIConsumerParameter == null)
			{
				throw WebPartException.InvalidTransformConsumerParameter(record.ConsumerParameterName);
			}
			if (record.TypeFullName != bIConsumerParameter.Type.FullName)
			{
				throw WebPartException.InvalidTransformConsumerParameterType(record.ConsumerParameterName, record.TypeFullName);
			}
		}
	}

	public override Control CreateConfigurationControl()
	{
		return new TransformableBIDataProviderToBIDataProviderUI(this);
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

	public void SetConsumerParameters(ReadOnlyCollection<BIConsumerParameter> parameters)
	{
		_consumerParameters = parameters;
	}

	public void GetData(BIDataCallback callback)
	{
		if (_configuration.ProviderConsumerTransformations.Records.Count == 0)
		{
			callback(new ReadOnlyCollection<BIData>(new List<BIData>()));
			return;
		}
		_consumerDataCallback = callback;
		ValidateTransformRecordConfiguration();
		List<BIDataRequest> list = new List<BIDataRequest>();
		foreach (TransformProviderConsumerRecord record in _configuration.ProviderConsumerTransformations.Records)
		{
			BIDataRequest item = new BIDataRequest(record);
			list.Add(item);
		}
		_dataProvider.GetResultData(Provider_GetResultData, new ReadOnlyCollection<BIDataRequest>(list), isLegacyConnection: false);
	}

	private void Provider_GetResultData(ReadOnlyCollection<BIDataResult> dataResults)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected O, but got Unknown
		List<BIData> list = new List<BIData>();
		foreach (BIDataResult dataResult in dataResults)
		{
			TransformProviderConsumerRecord val = _configuration.ProviderConsumerTransformations.FindByMappingId(dataResult.MappingId);
			if (val == null)
			{
				throw WebPartException.UnknownTransformerMessageId(dataResult.MappingId);
			}
			BIData val2 = new BIData(val.ConsumerParameterName, val.ValuesColumnName, val.DisplayColumnName, dataResult.DataValidated);
			foreach (DataRow row in dataResult.DataTable.Rows)
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				foreach (DataColumn column in dataResult.DataTable.Columns)
				{
					object obj = row[column];
					dictionary[column.ColumnName] = ((obj == DBNull.Value) ? null : obj);
				}
				val2.ProviderValues.Add(dictionary);
			}
			list.Add(val2);
		}
		_consumerDataCallback(new ReadOnlyCollection<BIData>(list));
	}

	public void GetContextData(BIContextDataCallback callback)
	{
		throw new NotImplementedException();
	}
}
