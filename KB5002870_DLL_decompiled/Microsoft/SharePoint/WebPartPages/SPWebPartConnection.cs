using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages.Communication;

namespace Microsoft.SharePoint.WebPartPages;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ParseChildren(true, "SPTransformers")]
[TypeConverter(typeof(ExpandableObjectConverter))]
public sealed class SPWebPartConnection
{
	private const string DefaultID = "default";

	private string _consumerConnectionPointID;

	private ConsumerConnectionPoint _consumerConnectionPoint;

	private string _consumerID;

	private System.Web.UI.WebControls.WebParts.WebPart _consumer;

	private bool _consumerIsNotAuthorized;

	private bool _deleted;

	private bool _isCrossPageDisabled;

	private bool _ensureCrossPageProxyCalled;

	private string _id;

	private bool _isActive;

	private bool _isShared;

	private bool _isStatic;

	private bool _isEnabled = true;

	private string _providerConnectionPointID;

	private ProviderConnectionPoint _providerConnectionPoint;

	private string _providerID;

	private System.Web.UI.WebControls.WebParts.WebPart _provider;

	private bool _providerIsNotAuthorized;

	private SPWebPartTransformerCollection _transformers;

	private SPWebPartManager _manager;

	private string _crossPageConnectionID;

	private string _sourcePageUrl;

	private string _targetPageUrl;

	private string _crossPageSchema;

	private ConnectionAgent _connectionAgent;

	private bool _isConnectionAgentProvider;

	private bool _isConnectionAgentProviderChecked;

	private Connection _v2connection;

	private bool _isProviderV2InterfaceChecked;

	private bool _isConsumerV2InterfaceChecked;

	private bool _isProviderAspInterfaceChecked;

	private bool _isConsumerAspInterfaceChecked;

	private bool _isProviderV2Interface;

	private bool _isConsumerV2Interface;

	private bool _isProviderAspInterface;

	private bool _isConsumerAspInterface;

	private static readonly Guid c_LogConnectionKilLSwitch = new Guid("04913042-1432-4AB7-9D79-FD63DA9D49E1");

	[DefaultValue("")]
	public string CrossPageConnectionID
	{
		get
		{
			if (_crossPageConnectionID == null)
			{
				return string.Empty;
			}
			return _crossPageConnectionID;
		}
		set
		{
			_crossPageConnectionID = value;
		}
	}

	[DefaultValue("")]
	public string SourcePageUrl
	{
		get
		{
			if (_sourcePageUrl == null)
			{
				return string.Empty;
			}
			return _sourcePageUrl;
		}
		set
		{
			if (TargetPageUrl.Length > 0 && !string.IsNullOrEmpty(value))
			{
				throw new InvalidOperationException(WebPartPageResource.GetString("SPWebPartConnection_TargetUrlAlreadyExists"));
			}
			_sourcePageUrl = value;
		}
	}

	[DefaultValue("")]
	public string TargetPageUrl
	{
		get
		{
			if (_targetPageUrl == null)
			{
				return string.Empty;
			}
			return _targetPageUrl;
		}
		set
		{
			if (SourcePageUrl.Length > 0 && !string.IsNullOrEmpty(value))
			{
				throw new InvalidOperationException(WebPartPageResource.GetString("SPWebPartConnection_SourceUrlAlreadyExists"));
			}
			_targetPageUrl = value;
		}
	}

	[DefaultValue("")]
	public string CrossPageSchema
	{
		get
		{
			if (_crossPageSchema == null)
			{
				return string.Empty;
			}
			return _crossPageSchema;
		}
		set
		{
			_crossPageSchema = value;
		}
	}

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public System.Web.UI.WebControls.WebParts.WebPart Consumer
	{
		get
		{
			EnsureCrossPageProxy();
			if (_consumer == null && !_consumerIsNotAuthorized)
			{
				if (ConsumerID.Length == 0)
				{
					throw new InvalidOperationException(WebPartPageResource.GetString("SPWebPartConnection_ConsumerIDNotSet"));
				}
				if (_manager != null)
				{
					_consumer = _manager.FindWebPartByID(ConsumerID);
					if (_consumer != null && !_manager.IsAuthorized(_consumer))
					{
						_consumerIsNotAuthorized = true;
						_consumer = null;
					}
				}
			}
			return _consumer;
		}
	}

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public ConsumerConnectionPoint ConsumerConnectionPoint
	{
		get
		{
			EnsureCrossPageProxy();
			if (_consumerConnectionPoint == null)
			{
				System.Web.UI.WebControls.WebParts.WebPart consumer = Consumer;
				if (consumer != null && _manager != null)
				{
					_consumerConnectionPoint = _manager.GetConsumerConnectionPoints(consumer)[ConsumerConnectionPointID];
				}
			}
			return _consumerConnectionPoint;
		}
	}

	[DefaultValue("default")]
	public string ConsumerConnectionPointID
	{
		get
		{
			if (string.IsNullOrEmpty(_consumerConnectionPointID))
			{
				return "default";
			}
			return _consumerConnectionPointID;
		}
		set
		{
			_consumerConnectionPointID = value;
		}
	}

	[DefaultValue("")]
	public string ConsumerID
	{
		get
		{
			if (_consumerID == null)
			{
				return string.Empty;
			}
			return _consumerID;
		}
		set
		{
			_consumerID = value;
		}
	}

	internal bool Deleted
	{
		get
		{
			return _deleted;
		}
		set
		{
			_deleted = value;
		}
	}

	[DefaultValue("")]
	public string ID
	{
		get
		{
			if (_id == null)
			{
				return string.Empty;
			}
			return _id;
		}
		set
		{
			_id = value;
		}
	}

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public bool IsActive => _isActive;

	internal bool IsCrossPageDisabled
	{
		get
		{
			EnsureCrossPageProxy();
			return _isCrossPageDisabled;
		}
	}

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public bool IsShared => _isShared;

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public bool IsStatic => _isStatic;

	[DefaultValue(true)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public bool IsEnabled
	{
		get
		{
			return _isEnabled;
		}
		set
		{
			_isEnabled = value;
		}
	}

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public System.Web.UI.WebControls.WebParts.WebPart Provider
	{
		get
		{
			EnsureCrossPageProxy();
			if (_provider == null && !_providerIsNotAuthorized)
			{
				if (ProviderID.Length == 0)
				{
					throw new InvalidOperationException(WebPartPageResource.GetString("SPWebPartConnection_ProviderIDNotSet"));
				}
				if (_manager != null)
				{
					_provider = _manager.FindWebPartByID(ProviderID);
					if (_provider != null && !_manager.IsAuthorized(_provider))
					{
						_providerIsNotAuthorized = true;
						_provider = null;
					}
				}
			}
			return _provider;
		}
	}

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public ProviderConnectionPoint ProviderConnectionPoint
	{
		get
		{
			EnsureCrossPageProxy();
			if (_providerConnectionPoint == null)
			{
				System.Web.UI.WebControls.WebParts.WebPart provider = Provider;
				if (provider != null && _manager != null)
				{
					_providerConnectionPoint = _manager.GetProviderConnectionPoints(provider)[ProviderConnectionPointID];
				}
			}
			return _providerConnectionPoint;
		}
	}

	[DefaultValue("default")]
	public string ProviderConnectionPointID
	{
		get
		{
			if (string.IsNullOrEmpty(_providerConnectionPointID))
			{
				return "default";
			}
			return _providerConnectionPointID;
		}
		set
		{
			_providerConnectionPointID = value;
		}
	}

	[DefaultValue("")]
	public string ProviderID
	{
		get
		{
			if (_providerID == null)
			{
				return string.Empty;
			}
			return _providerID;
		}
		set
		{
			_providerID = value;
		}
	}

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public WebPartTransformer Transformer
	{
		get
		{
			if (_transformers == null || _transformers.Count == 0)
			{
				return null;
			}
			return _transformers[0];
		}
	}

	[Browsable(false)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[PersistenceMode(PersistenceMode.InnerDefaultProperty)]
	public SPWebPartTransformerCollection SPTransformers
	{
		get
		{
			if (_transformers == null)
			{
				_transformers = new SPWebPartTransformerCollection();
			}
			return _transformers;
		}
	}

	internal SPWebPartManager SPWebPartManager => _manager;

	internal ConnectionAgent ConnectionAgent
	{
		get
		{
			if (_connectionAgent == null && _manager != null)
			{
				if (IsProviderV2Interface && IsConsumerAspInterface)
				{
					_connectionAgent = ((WebPart)Provider).GetConnectionAgentByInterfaceName(ProviderConnectionPointID);
				}
				else if (IsProviderAspInterface && IsConsumerV2Interface)
				{
					_connectionAgent = ((WebPart)Consumer).GetConnectionAgentByInterfaceName(ConsumerConnectionPointID);
				}
			}
			return _connectionAgent;
		}
	}

	internal bool IsConnectionAgentProvider
	{
		get
		{
			if (!_isConnectionAgentProviderChecked)
			{
				if (IsProviderV2Interface && IsConsumerAspInterface)
				{
					_isConnectionAgentProvider = true;
				}
				_isConnectionAgentProviderChecked = true;
			}
			return _isConnectionAgentProvider;
		}
	}

	internal Connection V2Connection
	{
		get
		{
			return _v2connection;
		}
		set
		{
			_v2connection = value;
		}
	}

	internal bool IsProviderV2Interface
	{
		get
		{
			if (!_isProviderV2InterfaceChecked)
			{
				_isProviderV2Interface = _manager.IsV2Interface(Provider, ProviderConnectionPointID);
				_isProviderV2InterfaceChecked = true;
			}
			return _isProviderV2Interface;
		}
	}

	internal bool IsConsumerV2Interface
	{
		get
		{
			if (!_isConsumerV2InterfaceChecked)
			{
				_isConsumerV2Interface = _manager.IsV2Interface(Consumer, ConsumerConnectionPointID);
				_isConsumerV2InterfaceChecked = true;
			}
			return _isConsumerV2Interface;
		}
	}

	internal bool IsProviderAspInterface
	{
		get
		{
			if (!_isProviderAspInterfaceChecked)
			{
				if (IsProviderCrossPageProxy)
				{
					_isProviderAspInterface = true;
				}
				else
				{
					_isProviderAspInterface = _manager.IsAspInterface(Provider, ProviderConnectionPointID);
				}
				_isProviderAspInterfaceChecked = true;
			}
			return _isProviderAspInterface;
		}
	}

	internal bool IsConsumerAspInterface
	{
		get
		{
			if (!_isConsumerAspInterfaceChecked)
			{
				if (IsConsumerCrossPageProxy)
				{
					_isConsumerAspInterface = true;
				}
				else
				{
					_isConsumerAspInterface = _manager.IsAspInterface(Consumer, ConsumerConnectionPointID);
				}
				_isConsumerAspInterfaceChecked = true;
			}
			return _isConsumerAspInterface;
		}
	}

	internal bool IsCrossPage
	{
		get
		{
			if (SourcePageUrl.Length <= 0)
			{
				return TargetPageUrl.Length > 0;
			}
			return true;
		}
	}

	internal bool IsConsumerCrossPageProxy => TargetPageUrl.Length > 0;

	internal bool IsProviderCrossPageProxy => SourcePageUrl.Length > 0;

	internal bool IsProviderStorageWebPart
	{
		get
		{
			if (TargetPageUrl.Length <= 0)
			{
				return false;
			}
			return true;
		}
	}

	internal System.Web.UI.WebControls.WebParts.WebPart StorageWebPart
	{
		get
		{
			if (TargetPageUrl.Length <= 0)
			{
				return Consumer;
			}
			return Provider;
		}
	}

	public SPWebPartConnection()
	{
		_isStatic = true;
		_isShared = true;
	}

	internal void Activate()
	{
		if (!SPKillSwitch.IsActivated(c_LogConnectionKilLSwitch, "9/30/2017", "Instrumentation for classic versus modern"))
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			if (Consumer != null)
			{
				dictionary.Add("Consumer", Consumer.ToString());
			}
			if (Provider != null)
			{
				dictionary.Add("Provider", Provider.ToString());
			}
			dictionary.Add("IsCrossPage", IsCrossPage);
			dictionary.Add("ConsumerId", ConsumerConnectionPointID);
			dictionary.Add("ProviderId", ProviderConnectionPointID);
			SPUserEngagement.WriteLog("WebpartConnection", dictionary);
		}
		SPTransformers.SetReadOnly();
		EnsureCrossPageProxy();
		if (IsCrossPageDisabled)
		{
			return;
		}
		System.Web.UI.WebControls.WebParts.WebPart provider = Provider;
		System.Web.UI.WebControls.WebParts.WebPart consumer = Consumer;
		Control control = null;
		Control control2 = null;
		if (IsProviderV2Interface && IsConsumerV2Interface)
		{
			throw new InvalidOperationException(WebPartPageResource.GetString("SPWebPartConnection_NotSupportV2ToV2", ProviderID, ProviderConnectionPointID, ConsumerID, ConsumerConnectionPointID));
		}
		if (IsProviderV2Interface && IsConsumerAspInterface)
		{
			control = ConnectionAgent;
			control2 = SPWebPartManager.ToControl(consumer);
			ConnectionAgent.AspWebParts[this] = Consumer;
			ConnectionAgent.AspConnectionPointIDs[this] = ConsumerConnectionPointID;
		}
		else if (IsProviderAspInterface && IsConsumerV2Interface)
		{
			control = SPWebPartManager.ToControl(provider);
			control2 = ConnectionAgent;
			ConnectionAgent.AspWebParts[this] = Provider;
			ConnectionAgent.AspConnectionPointIDs[this] = ProviderConnectionPointID;
		}
		else if (IsProviderAspInterface && IsConsumerAspInterface)
		{
			control = SPWebPartManager.ToControl(provider);
			control2 = SPWebPartManager.ToControl(consumer);
		}
		ProviderConnectionPoint providerConnectionPoint = ProviderConnectionPoint;
		if (!providerConnectionPoint.GetEnabled(control))
		{
			_manager.SetConnectErrorMessageInternal(consumer, WebPartPageResource.GetString("SPWebPartConnection_DisabledConnectionPoint", providerConnectionPoint.DisplayName, provider.DisplayTitle));
			return;
		}
		ConsumerConnectionPoint consumerConnectionPoint = ConsumerConnectionPoint;
		if (!consumerConnectionPoint.GetEnabled(control2))
		{
			_manager.SetConnectErrorMessageInternal(consumer, WebPartPageResource.GetString("SPWebPartConnection_DisabledConnectionPoint", consumerConnectionPoint.DisplayName, consumer.DisplayTitle));
		}
		else
		{
			if (_manager.GetWebPartIsClosed(provider) || _manager.GetWebPartIsClosed(consumer))
			{
				return;
			}
			WebPartTransformer transformer = Transformer;
			if (transformer == null)
			{
				if (providerConnectionPoint.InterfaceType == consumerConnectionPoint.InterfaceType)
				{
					ConnectionInterfaceCollection secondaryInterfaces = providerConnectionPoint.GetSecondaryInterfaces(control);
					if (consumerConnectionPoint.SupportsConnection(control2, secondaryInterfaces))
					{
						object data = providerConnectionPoint.GetObject(control);
						consumerConnectionPoint.SetObject(control2, data);
						_isActive = true;
					}
					else if (provider != null && consumer != null)
					{
						_manager.SetConnectErrorMessageInternal(consumer, WebPartPageResource.GetString("SPWebPartConnection_IncompatibleSecondaryInterfaces", consumerConnectionPoint.DisplayName, consumer.DisplayTitle, providerConnectionPoint.DisplayName, provider.DisplayTitle));
					}
				}
				else if (provider != null && consumer != null)
				{
					_manager.SetConnectErrorMessageInternal(consumer, WebPartPageResource.GetString("SPWebPartConnection_NoCommonInterface", providerConnectionPoint.DisplayName, provider.DisplayTitle, consumerConnectionPoint.DisplayName, consumer.DisplayTitle));
				}
				return;
			}
			Type type = transformer.GetType();
			if (!_manager.AvailableTransformers.Contains(type))
			{
				string connectErrorMessage = ((HttpContext.Current == null || !HttpContext.Current.IsCustomErrorEnabled) ? WebPartPageResource.GetString("SPWebPartConnection_TransformerNotAvailable", type.FullName) : WebPartPageResource.GetString("SPWebPartConnection_TransformerNotAvailable"));
				_manager.SetConnectErrorMessageInternal(consumer, connectErrorMessage);
			}
			Type consumerType = WebPartTransformerAttribute.GetConsumerType(type);
			Type providerType = WebPartTransformerAttribute.GetProviderType(type);
			if (providerConnectionPoint.InterfaceType == consumerType && providerType == consumerConnectionPoint.InterfaceType)
			{
				if (consumerConnectionPoint.SupportsConnection(control2, new ConnectionInterfaceCollection()))
				{
					object providerData = providerConnectionPoint.GetObject(control);
					object data2 = transformer.Transform(providerData);
					consumerConnectionPoint.SetObject(control2, data2);
					_isActive = true;
				}
				else if (consumer != null)
				{
					_manager.SetConnectErrorMessageInternal(consumer, WebPartPageResource.GetString("SPWebPartConnection_ConsumerRequiresSecondaryInterfaces", consumerConnectionPoint.DisplayName, consumer.DisplayTitle));
				}
			}
			else if (providerConnectionPoint.InterfaceType != consumerType)
			{
				string connectErrorMessage2 = ((HttpContext.Current == null || !HttpContext.Current.IsCustomErrorEnabled) ? WebPartPageResource.GetString("SPWebPartConnection_IncompatibleProviderTransformerWithType", providerConnectionPoint.DisplayName, provider.ID, type.FullName) : WebPartPageResource.GetString("SPWebPartConnection_IncompatibleProviderTransformer", providerConnectionPoint.DisplayName, provider.ID));
				_manager.SetConnectErrorMessageInternal(consumer, connectErrorMessage2);
			}
			else
			{
				string connectErrorMessage3 = ((HttpContext.Current == null || !HttpContext.Current.IsCustomErrorEnabled) ? WebPartPageResource.GetString("SPWebPartConnection_IncompatibleConsumerTransformerWithType", type.FullName, consumerConnectionPoint.DisplayName, consumer.DisplayTitle) : WebPartPageResource.GetString("SPWebPartConnection_IncompatibleConsumerTransformerWithType", consumerConnectionPoint.DisplayName, consumer.DisplayTitle));
				_manager.SetConnectErrorMessageInternal(consumer, connectErrorMessage3);
			}
		}
	}

	internal bool ConflictsWith(SPWebPartConnection otherSPConnection)
	{
		if (!ConflictsWithConsumer(otherSPConnection))
		{
			return ConflictsWithProvider(otherSPConnection);
		}
		return true;
	}

	internal bool ConflictsWithConsumer(SPWebPartConnection otherSPConnection)
	{
		if (!ConsumerConnectionPoint.AllowsMultipleConnections && Consumer == otherSPConnection.Consumer)
		{
			return ConsumerConnectionPoint == otherSPConnection.ConsumerConnectionPoint;
		}
		return false;
	}

	internal bool ConflictsWithProvider(SPWebPartConnection otherSPConnection)
	{
		if (!ProviderConnectionPoint.AllowsMultipleConnections && Provider == otherSPConnection.Provider)
		{
			return ProviderConnectionPoint == otherSPConnection.ProviderConnectionPoint;
		}
		return false;
	}

	private void EnsureCrossPageProxy()
	{
		if (!_ensureCrossPageProxyCalled)
		{
			if (TargetPageUrl.Length > 0)
			{
				CreateAspCrossPageSource();
			}
			else if (SourcePageUrl.Length > 0)
			{
				CreateAspCrossPageTarget();
			}
			_ensureCrossPageProxyCalled = true;
		}
	}

	private void CreateAspCrossPageSource()
	{
		SPWeb web = _manager.Web;
		Uri fullUrl = _manager.FullUrl;
		Uri uri = new Uri(fullUrl, TargetPageUrl);
		if (!uri.OriginalString.StartsWith("unsaved://") && !SPUtility.RedirectValidate(uri.OriginalString, web))
		{
			throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationCrossPageSameSite"));
		}
		_consumer = SPWebPartManager.GetAspCrossPageSource(this);
		_consumerConnectionPoint = _manager.GetDirectConsumerConnectionPoints(_consumer)["Parameters"];
	}

	private void CreateAspCrossPageTarget()
	{
		string aspCrossPageQueryString = _manager.AspCrossPageQueryString;
		string[] array = null;
		if (!string.IsNullOrEmpty(aspCrossPageQueryString))
		{
			array = aspCrossPageQueryString.Split(':');
			if (array[0] == ID)
			{
				_provider = SPWebPartManager.GetAspCrossPageTarget(this);
				_providerConnectionPoint = _manager.GetDirectProviderConnectionPoints(_provider)["Parameters"];
			}
			else
			{
				_isCrossPageDisabled = true;
			}
		}
		else
		{
			_isCrossPageDisabled = true;
		}
	}

	internal void SetIsShared(bool isShared)
	{
		_isShared = isShared;
	}

	internal void SetIsStatic(bool isStatic)
	{
		_isStatic = isStatic;
	}

	internal void SetIsEnabled(bool isEnabled)
	{
		_isEnabled = isEnabled;
	}

	internal void SetTransformer(WebPartTransformer transformer)
	{
		if (SPTransformers.Count == 0)
		{
			SPTransformers.Add(transformer);
		}
		else
		{
			SPTransformers[0] = transformer;
		}
	}

	internal void SetWebPartManager(SPWebPartManager spwpm)
	{
		_manager = spwpm;
	}

	public override string ToString()
	{
		return GetType().Name;
	}

	internal static PropertyDescriptorCollection CreateSchemaFromStringArrays(ArrayList fieldNameList, ArrayList fieldDisplayNameList, ArrayList fieldDescriptionList)
	{
		string[] array = null;
		if (fieldNameList != null && fieldNameList.Count > 0)
		{
			array = new string[fieldNameList.Count];
			fieldNameList.CopyTo(array);
		}
		string[] array2 = null;
		if (fieldDisplayNameList != null && fieldDisplayNameList.Count > 0)
		{
			array2 = new string[fieldDisplayNameList.Count];
			fieldDisplayNameList.CopyTo(array2);
		}
		string[] array3 = null;
		if (fieldDescriptionList != null && fieldDescriptionList.Count > 0)
		{
			array3 = new string[fieldDescriptionList.Count];
			fieldDescriptionList.CopyTo(array3);
		}
		return CreateSchemaFromStringArrays(array, array2, array3);
	}

	internal static PropertyDescriptorCollection CreateSchemaFromStringArrays(string[] fieldNames, string[] fieldDisplayNames, string[] fieldDescriptions)
	{
		PropertyDescriptorCollection props = null;
		DataTable table = null;
		CreateSchemaAndTableFromStringArrays(fieldNames, fieldDisplayNames, fieldDescriptions, out props, out table);
		return props;
	}

	internal static void CreateSchemaAndTableFromStringArrays(string[] fieldNames, string[] fieldDisplayNames, string[] fieldDescriptions, out PropertyDescriptorCollection props, out DataTable table)
	{
		PropertyDescriptorCollection propertyDescriptorCollection = new PropertyDescriptorCollection(null);
		props = new PropertyDescriptorCollection(null);
		table = new DataTable();
		table.Locale = CultureInfo.InvariantCulture;
		if (fieldNames == null || fieldNames.Length <= 0)
		{
			return;
		}
		for (int i = 0; i < fieldNames.Length; i++)
		{
			DataColumn dataColumn = new DataColumn();
			dataColumn.ColumnName = fieldNames[i];
			table.Columns.Add(dataColumn);
		}
		DataRow row = table.NewRow();
		table.Rows.Add(row);
		propertyDescriptorCollection = TypeDescriptor.GetProperties(table.DefaultView[0]);
		table.Clear();
		for (int j = 0; j < fieldNames.Length; j++)
		{
			string displayName = null;
			if (fieldDisplayNames != null && j < fieldDisplayNames.Length)
			{
				displayName = fieldDisplayNames[j];
			}
			SPPropertyDescriptor value = new SPPropertyDescriptor(propertyDescriptorCollection[j], displayName);
			props.Add(value);
		}
	}

	private static void SerializeSchemaXml(PropertyDescriptor property, XmlTextWriter xmlWriter, ConnectionEncoding encoding)
	{
		switch (encoding)
		{
		case ConnectionEncoding.HtmlEncode:
			if (property != null)
			{
				xmlWriter.WriteRaw("<Property ");
				xmlWriter.WriteRaw("Name='" + Encode(Encode(property.Name, encoding), encoding) + "' ");
				if (property.DisplayName != null && property.DisplayName.Length > 0)
				{
					xmlWriter.WriteRaw("DisplayName='" + Encode(Encode(property.DisplayName, encoding), encoding) + "' ");
				}
				if (property.Description != null && property.Description.Length > 0)
				{
					xmlWriter.WriteRaw("Description='" + Encode(Encode(property.Description, encoding), encoding) + "' ");
				}
				xmlWriter.WriteRaw("></Property>");
			}
			break;
		case ConnectionEncoding.ConnectionEncode:
			if (property != null)
			{
				xmlWriter.WriteStartElement("Property");
				xmlWriter.WriteAttributeString("Name", Encode(property.Name, encoding));
				if (property.DisplayName != null && property.DisplayName.Length > 0)
				{
					xmlWriter.WriteAttributeString("DisplayName", Encode(property.DisplayName, encoding));
				}
				if (property.Description != null && property.Description.Length > 0)
				{
					xmlWriter.WriteAttributeString("Description", Encode(property.Description, encoding));
				}
				xmlWriter.WriteEndElement();
			}
			break;
		}
	}

	internal static void SerializeSchemaXml(PropertyDescriptorCollection properties, XmlTextWriter xmlWriter, ConnectionEncoding encoding)
	{
		switch (encoding)
		{
		case ConnectionEncoding.HtmlEncode:
			if (properties == null || properties.Count <= 0)
			{
				break;
			}
			xmlWriter.WriteRaw("<Properties>");
			foreach (PropertyDescriptor property2 in properties)
			{
				SerializeSchemaXml(property2, xmlWriter, encoding);
			}
			xmlWriter.WriteRaw("</Properties>");
			break;
		case ConnectionEncoding.ConnectionEncode:
			if (properties == null || properties.Count <= 0)
			{
				break;
			}
			xmlWriter.WriteStartElement("Properties");
			foreach (PropertyDescriptor property3 in properties)
			{
				SerializeSchemaXml(property3, xmlWriter, encoding);
			}
			xmlWriter.WriteEndElement();
			break;
		}
	}

	internal static bool DeserializeSchemaXml(string schemaString, out PropertyDescriptorCollection schema)
	{
		schema = new PropertyDescriptorCollection(null);
		ArrayList arrayList = new ArrayList();
		ArrayList arrayList2 = new ArrayList();
		ArrayList arrayList3 = new ArrayList();
		if (!string.IsNullOrEmpty(schemaString))
		{
			XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(schemaString));
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			if (xmlTextReader.Read() && xmlTextReader.NodeType == XmlNodeType.Element && xmlTextReader.LocalName == "Properties")
			{
				while (xmlTextReader.Read() && xmlTextReader.NodeType == XmlNodeType.Element && xmlTextReader.LocalName == "Property")
				{
					if (xmlTextReader.MoveToAttribute("Name"))
					{
						arrayList.Add(xmlTextReader.Value);
						if (xmlTextReader.MoveToAttribute("DisplayName"))
						{
							arrayList2.Add(xmlTextReader.Value);
						}
						else
						{
							arrayList2.Add(string.Empty);
						}
						if (xmlTextReader.MoveToAttribute("Description"))
						{
							arrayList3.Add(xmlTextReader.Value);
						}
						else
						{
							arrayList3.Add(string.Empty);
						}
						xmlTextReader.MoveToElement();
						continue;
					}
					return false;
				}
				if (arrayList.Count > 0)
				{
					schema = CreateSchemaFromStringArrays(arrayList, arrayList2, arrayList3);
				}
			}
		}
		return true;
	}

	internal static string Encode(string connectionParam, ConnectionEncoding encoding)
	{
		string text = connectionParam;
		switch (encoding)
		{
		case ConnectionEncoding.ConnectionEncode:
			if (text != null)
			{
				text = text.Replace("%", Uri.HexEscape('%'));
				text = text.Replace(",", Uri.HexEscape(','));
				text = text.Replace(";", Uri.HexEscape(';'));
			}
			break;
		case ConnectionEncoding.HtmlEncode:
			text = SPHttpUtility.HtmlEncode(text);
			break;
		}
		return text;
	}

	internal static bool IsCrossPageCompatibleType(Type connectionType, bool isProvider)
	{
		if (isProvider && connectionType == typeof(IWebPartRow))
		{
			return true;
		}
		if (connectionType == typeof(IWebPartParameters))
		{
			return true;
		}
		return false;
	}
}
