using System;
using System.Collections;
using System.Collections.Generic;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.Diagnostics;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class DataAdapters : ISolutionComponent, IBinarySerializable
{
	internal sealed class SolutionInfo : IBinarySerializable
	{
		private bool _hasWebServiceSubmitAdapter;

		private bool _hasWebServiceQueryAdapter;

		private bool _hasEmailAdapter;

		private bool _hasDataSetWebService;

		private bool _hasDatabaseAdapter;

		private bool _hasSharepointListQueryAdapter;

		private bool _hasXmlFileQueryAdapterWithXmlFileInSolution;

		private bool _hasXmlFileQueryAdapterWithLinkedXmlFile;

		private bool _hasSharePointSubmitAdapter;

		private bool _hasHttpSubmitAdapter;

		private bool _hasSubmitToHostAdapter;

		private bool _hasBdcSubmitAdapter;

		private bool _hasBdcQueryAdapter;

		private bool _hasRelativeDcl;

		private bool _hasAbsoluteDcl;

		private bool _hasRelativeWSQuery;

		internal bool HasWebServiceSubmitAdapter
		{
			get
			{
				return _hasWebServiceSubmitAdapter;
			}
			set
			{
				_hasWebServiceSubmitAdapter = value;
			}
		}

		internal bool HasWebServiceQueryAdapter
		{
			get
			{
				return _hasWebServiceQueryAdapter;
			}
			set
			{
				_hasWebServiceQueryAdapter = value;
			}
		}

		internal bool HasEmailAdapter
		{
			get
			{
				return _hasEmailAdapter;
			}
			set
			{
				_hasEmailAdapter = value;
			}
		}

		internal bool HasSubmitToHostAdapter
		{
			get
			{
				return _hasSubmitToHostAdapter;
			}
			set
			{
				_hasSubmitToHostAdapter = value;
			}
		}

		internal bool HasBdcSubmitAdapter
		{
			get
			{
				return _hasBdcSubmitAdapter;
			}
			set
			{
				_hasBdcSubmitAdapter = value;
			}
		}

		internal bool HasBdcQueryAdapter
		{
			get
			{
				return _hasBdcQueryAdapter;
			}
			set
			{
				_hasBdcQueryAdapter = value;
			}
		}

		internal bool HasSharePointSubmitAdapter
		{
			get
			{
				return _hasSharePointSubmitAdapter;
			}
			set
			{
				_hasSharePointSubmitAdapter = value;
			}
		}

		internal bool HasHttpSubmitAdapter
		{
			get
			{
				return _hasHttpSubmitAdapter;
			}
			set
			{
				_hasHttpSubmitAdapter = value;
			}
		}

		internal bool HasDataSetWebService
		{
			get
			{
				return _hasDataSetWebService;
			}
			set
			{
				_hasDataSetWebService = value;
			}
		}

		internal bool HasDatabaseAdapter
		{
			get
			{
				return _hasDatabaseAdapter;
			}
			set
			{
				_hasDatabaseAdapter = value;
			}
		}

		internal bool HasSharepointListQueryAdapter
		{
			get
			{
				return _hasSharepointListQueryAdapter;
			}
			set
			{
				_hasSharepointListQueryAdapter = value;
			}
		}

		internal bool HasXmlFileQueryAdapterWithXmlFileInSolution
		{
			get
			{
				return _hasXmlFileQueryAdapterWithXmlFileInSolution;
			}
			set
			{
				_hasXmlFileQueryAdapterWithXmlFileInSolution = value;
			}
		}

		internal bool HasXmlFileQueryAdapterWithLinkedXmlFile
		{
			get
			{
				return _hasXmlFileQueryAdapterWithLinkedXmlFile;
			}
			set
			{
				_hasXmlFileQueryAdapterWithLinkedXmlFile = value;
			}
		}

		internal bool HasRelativeDcl
		{
			get
			{
				return _hasRelativeDcl;
			}
			set
			{
				_hasRelativeDcl = value;
			}
		}

		internal bool HasAbsoluteDcl
		{
			get
			{
				return _hasAbsoluteDcl;
			}
			set
			{
				_hasAbsoluteDcl = value;
			}
		}

		internal bool HasRelativeWSQuery
		{
			get
			{
				return _hasRelativeWSQuery;
			}
			set
			{
				_hasRelativeWSQuery = value;
			}
		}

		internal SolutionInfo()
		{
		}

		internal SolutionInfo(EnhancedBinaryReader reader)
		{
			Deserialize(reader);
		}

		public void Serialize(EnhancedBinaryWriter writer)
		{
			writer.Write(_hasWebServiceSubmitAdapter);
			writer.Write(_hasWebServiceQueryAdapter);
			writer.Write(_hasEmailAdapter);
			writer.Write(_hasSubmitToHostAdapter);
			writer.Write(_hasBdcSubmitAdapter);
			writer.Write(_hasBdcQueryAdapter);
			writer.Write(_hasDataSetWebService);
			writer.Write(_hasSharePointSubmitAdapter);
			writer.Write(_hasHttpSubmitAdapter);
			writer.Write(_hasDatabaseAdapter);
			writer.Write(_hasSharepointListQueryAdapter);
			writer.Write(_hasXmlFileQueryAdapterWithXmlFileInSolution);
			writer.Write(_hasXmlFileQueryAdapterWithLinkedXmlFile);
			writer.Write(_hasRelativeDcl);
			writer.Write(_hasAbsoluteDcl);
			writer.Write(_hasRelativeWSQuery);
		}

		private void Deserialize(EnhancedBinaryReader reader)
		{
			_hasWebServiceSubmitAdapter = reader.ReadBoolean();
			_hasWebServiceQueryAdapter = reader.ReadBoolean();
			_hasEmailAdapter = reader.ReadBoolean();
			_hasSubmitToHostAdapter = reader.ReadBoolean();
			_hasBdcSubmitAdapter = reader.ReadBoolean();
			_hasBdcQueryAdapter = reader.ReadBoolean();
			_hasDataSetWebService = reader.ReadBoolean();
			_hasSharePointSubmitAdapter = reader.ReadBoolean();
			_hasHttpSubmitAdapter = reader.ReadBoolean();
			_hasDatabaseAdapter = reader.ReadBoolean();
			_hasSharepointListQueryAdapter = reader.ReadBoolean();
			_hasXmlFileQueryAdapterWithXmlFileInSolution = reader.ReadBoolean();
			_hasXmlFileQueryAdapterWithLinkedXmlFile = reader.ReadBoolean();
			_hasRelativeDcl = reader.ReadBoolean();
			_hasAbsoluteDcl = reader.ReadBoolean();
			_hasRelativeWSQuery = reader.ReadBoolean();
		}
	}

	private Dictionary<string, DataAdapter> _items;

	private DataAdapter[] _orderedItems;

	private Solution _solution;

	private DataAdapter _mainQueryAdapter;

	private DataAdapter _mainSubmitAdapter;

	private string _mainQueryPairedSubmitName;

	private string _submitCaption;

	private bool _disableMenuItem;

	private OnAfterSubmit _onAfterSubmit;

	private bool _refreshViewBeforeSubmit;

	private bool _showStatusDialog;

	private string _errorMessage;

	private string _successMessage;

	private bool _showSignatureReminder;

	private OnSubmitMethod _onSubmitMethod;

	private SolutionInfo _info;

	internal int Count => _orderedItems.Length;

	internal DataAdapter this[string name] => _items[name];

	internal DataAdapter this[int i] => _orderedItems[i];

	internal DataAdapter MainQueryAdapter => _mainQueryAdapter;

	internal DataAdapter MainSubmitAdapter => _mainSubmitAdapter;

	internal string MainQueryPairedSubmitName => _mainQueryPairedSubmitName;

	internal string SubmitCaption => _submitCaption;

	internal bool DisableSubmitMenuItem => _disableMenuItem;

	internal OnAfterSubmit OnAfterSubmit => _onAfterSubmit;

	internal bool RefreshViewBeforeSubmit => _refreshViewBeforeSubmit;

	internal bool ShowSuccessDialogAfterSubmit
	{
		get
		{
			if (!_showStatusDialog)
			{
				return _successMessage != null;
			}
			return true;
		}
	}

	internal bool ShowFailureDialogAfterSubmit
	{
		get
		{
			if (!_showStatusDialog)
			{
				return _errorMessage != null;
			}
			return true;
		}
	}

	internal string SubmitErrorMessage
	{
		get
		{
			if (_errorMessage == null)
			{
				return InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DataAdapterSubmitDefaultFailureMessage);
			}
			return _errorMessage;
		}
	}

	internal string SubmitSuccessMessage
	{
		get
		{
			if (_successMessage == null)
			{
				return StandardSubmitSuccessMessage;
			}
			return _successMessage;
		}
	}

	internal static string StandardSubmitSuccessMessage => InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DataAdapterSubmitDefaultSuccessMessage);

	internal bool ShowSignatureReminderForSubmit => _showSignatureReminder;

	internal OnSubmitMethod OnSubmitMethod => _onSubmitMethod;

	internal SolutionInfo Info => _info;

	internal DataAdapters(Solution solution)
	{
		_solution = solution;
		_items = new Dictionary<string, DataAdapter>(StringComparer.Ordinal);
		_info = new SolutionInfo();
	}

	void ISolutionComponent.Parse(XPathNavigator documentClassNode, XmlNamespaceManager solutionNamespaceManager, ConversionContext context)
	{
		List<DataAdapter> list = new List<DataAdapter>();
		DataAdapter dataAdapter = null;
		XPathNavigator serverConfigNode = documentClassNode.SelectSingleNode("xsf:extensions/xsf:extension[@name = 'SolutionDefinitionExtensions']/*[local-name(.)='solutionDefinition']/*[local-name(.)='dataConnections']", solutionNamespaceManager);
		ParseAuxAdapter("xsf:dataObjects/xsf:dataObject/xsf:*[local-name(.) = 'query' or local-name(.) = 'submit']/xsf:*[local-name(.) = 'webServiceAdapter' or local-name(.) = 'adoAdapter' or local-name(.) = 'xmlFileAdapter' or local-name(.) = 'sharepointListAdapter'or local-name(.) = 'emailAdapter' or local-name(.) = 'davAdapter' or local-name(.) = 'useHttpHandler'or local-name(.) = 'submitToHostAdapter'or local-name(.) = 'sharepointListAdapterRW'or local-name(.) = 'bdcAdapter']", list, solutionNamespaceManager, serverConfigNode, documentClassNode);
		ParseAuxAdapter("xsf:dataAdapters/xsf:*[local-name(.) = 'webServiceAdapter' or local-name(.) = 'adoAdapter' or local-name(.) = 'xmlFileAdapter' or local-name(.) = 'sharepointListAdapter'or local-name(.) = 'emailAdapter' or local-name(.) = 'davAdapter' or local-name(.) = 'useHttpHandler'or local-name(.) = 'submitToHostAdapter'or local-name(.) = 'sharepointListAdapterRW'or local-name(.) = 'bdcAdapter']", list, solutionNamespaceManager, serverConfigNode, documentClassNode);
		XPathNavigator xPathNavigator = documentClassNode.SelectSingleNode("xsf:extensions/xsf:extension[@name='SolutionDefinitionExtensions']/xsf2:solutionDefinition/xsf2:server[@isPreSubmitPostBackEnabled='yes']", solutionNamespaceManager);
		_refreshViewBeforeSubmit = xPathNavigator != null;
		XPathNavigator xPathNavigator2 = documentClassNode.SelectSingleNode("xsf:query", solutionNamespaceManager);
		if (xPathNavigator2 != null)
		{
			DataAdapter[] array = DataAdapter.CreateDataAdapter(xPathNavigator2.SelectSingleNode("xsf:*[local-name(.) = 'webServiceAdapter' or local-name(.) = 'adoAdapter' or local-name(.) = 'xmlFileAdapter' or local-name(.) = 'sharepointListAdapter'or local-name(.) = 'emailAdapter' or local-name(.) = 'davAdapter' or local-name(.) = 'useHttpHandler'or local-name(.) = 'submitToHostAdapter'or local-name(.) = 'sharepointListAdapterRW'or local-name(.) = 'bdcAdapter']", solutionNamespaceManager), serverConfigNode, solutionNamespaceManager, _solution, DataAdapter.CreateAdapterMode.QueryOrSubmit);
			if (array.Length >= 1)
			{
				AddAdapter(array[0]);
				list.Add(array[0]);
				_mainQueryAdapter = array[0];
			}
			if (array.Length == 2)
			{
				AddAdapter(array[1]);
				list.Add(array[1]);
				dataAdapter = array[1];
				_mainQueryPairedSubmitName = dataAdapter.Name;
			}
		}
		xPathNavigator2 = documentClassNode.SelectSingleNode("xsf:submit", solutionNamespaceManager);
		if (xPathNavigator2 != null)
		{
			_submitCaption = xPathNavigator2.GetAttribute("caption", string.Empty);
			_disableMenuItem = xPathNavigator2.GetAttribute("disableMenuItem", string.Empty).Equals("yes", StringComparison.OrdinalIgnoreCase);
			ProcessOnAfterSubmit(xPathNavigator2.GetAttribute("onAfterSubmit", string.Empty), ConverterLogLocation.Manifest(xPathNavigator2));
			_showStatusDialog = !xPathNavigator2.GetAttribute("showStatusDialog", string.Empty).Equals("no", StringComparison.OrdinalIgnoreCase);
			_showSignatureReminder = xPathNavigator2.GetAttribute("showSignatureReminder", string.Empty).Equals("yes", StringComparison.OrdinalIgnoreCase);
			_errorMessage = null;
			XPathNavigator xPathNavigator3 = xPathNavigator2.SelectSingleNode("xsf:errorMessage", solutionNamespaceManager);
			if (xPathNavigator3 != null)
			{
				_errorMessage = xPathNavigator3.Value;
			}
			_successMessage = null;
			XPathNavigator xPathNavigator4 = xPathNavigator2.SelectSingleNode("xsf:successMessage", solutionNamespaceManager);
			if (xPathNavigator4 != null)
			{
				_successMessage = xPathNavigator4.Value;
			}
			_onSubmitMethod = OnSubmitMethod.SubmitAdapter;
			XPathNavigator xPathNavigator5 = xPathNavigator2.SelectSingleNode("xsf:useScriptHandler", solutionNamespaceManager);
			if (xPathNavigator5 != null)
			{
				_onSubmitMethod = OnSubmitMethod.FormCode;
			}
			CheckAndPrepSubmitUsingRules(xPathNavigator2, solutionNamespaceManager);
			XPathNavigator xPathNavigator6 = xPathNavigator2.SelectSingleNode("xsf:useQueryAdapter", solutionNamespaceManager);
			if (xPathNavigator6 != null)
			{
				if (dataAdapter == null)
				{
					_solution.ConverterLog.Add(ConverterLogId.DataAdapterConversionErrorInvalidDefaultQuerySubmit, ConverterLogLocation.NoInformation(), _mainQueryAdapter.Name);
				}
				else
				{
					_mainSubmitAdapter = dataAdapter;
				}
			}
			XPathNavigator xPathNavigator7 = xPathNavigator2.SelectSingleNode("xsf:*[local-name(.) = 'webServiceAdapter' or local-name(.) = 'adoAdapter' or local-name(.) = 'xmlFileAdapter' or local-name(.) = 'sharepointListAdapter'or local-name(.) = 'emailAdapter' or local-name(.) = 'davAdapter' or local-name(.) = 'useHttpHandler'or local-name(.) = 'submitToHostAdapter'or local-name(.) = 'sharepointListAdapterRW'or local-name(.) = 'bdcAdapter']", solutionNamespaceManager);
			if (xPathNavigator7 != null)
			{
				DataAdapter[] array2 = DataAdapter.CreateDataAdapter(xPathNavigator7, serverConfigNode, solutionNamespaceManager, _solution, DataAdapter.CreateAdapterMode.Submit);
				AddAdapter(array2[0]);
				list.Add(array2[0]);
				_mainSubmitAdapter = array2[0];
			}
		}
		_orderedItems = list.ToArray();
		PrecomputeSqm(_orderedItems);
	}

	private void PrecomputeSqm(DataAdapter[] dataAdapters)
	{
		string text = null;
		foreach (DataAdapter dataAdapter in dataAdapters)
		{
			if (dataAdapter.GetType().Equals(typeof(DataAdapterWebServiceQuery)))
			{
				Info.HasWebServiceQueryAdapter = true;
				DataAdapterWebServiceQuery dataAdapterWebServiceQuery = (DataAdapterWebServiceQuery)dataAdapter;
				if (dataAdapterWebServiceQuery.UseDataSet)
				{
					Info.HasDataSetWebService = true;
				}
				if (!string.IsNullOrEmpty(dataAdapterWebServiceQuery.ReplaceUrl))
				{
					Info.HasRelativeWSQuery = true;
				}
			}
			if (dataAdapter.GetType().Equals(typeof(DataAdapterWebServiceSubmit)))
			{
				Info.HasWebServiceSubmitAdapter = true;
				DataAdapterWebServiceSubmit dataAdapterWebServiceSubmit = (DataAdapterWebServiceSubmit)dataAdapter;
				if (dataAdapterWebServiceSubmit.UseDataSet)
				{
					Info.HasDataSetWebService = true;
				}
				if (!string.IsNullOrEmpty(dataAdapterWebServiceSubmit.ReplaceUrl))
				{
					Info.HasRelativeWSQuery = true;
				}
			}
			if (dataAdapter.GetType().Equals(typeof(DataAdapterEmail)))
			{
				Info.HasEmailAdapter = true;
			}
			if (dataAdapter.GetType().Equals(typeof(SubmitToHostConnection)))
			{
				Info.HasSubmitToHostAdapter = true;
			}
			if (dataAdapter.GetType().Equals(typeof(DataAdapterDatabaseQuery)))
			{
				Info.HasDatabaseAdapter = true;
			}
			if (dataAdapter.GetType().Equals(typeof(DataAdapterSharepointListQuery)))
			{
				Info.HasSharepointListQueryAdapter = true;
			}
			if (dataAdapter.GetType().Equals(typeof(DataAdapterXmlFile)))
			{
				DataAdapterXmlFile dataAdapterXmlFile = dataAdapter as DataAdapterXmlFile;
				if (dataAdapterXmlFile.IsFileInSolution)
				{
					Info.HasXmlFileQueryAdapterWithXmlFileInSolution = true;
				}
				else
				{
					Info.HasXmlFileQueryAdapterWithLinkedXmlFile = true;
				}
			}
			if (dataAdapter.GetType().Equals(typeof(DataAdapterSharePointDav)))
			{
				Info.HasSharePointSubmitAdapter = true;
			}
			if (dataAdapter.GetType().Equals(typeof(DataAdapterHttpSubmit)))
			{
				Info.HasHttpSubmitAdapter = true;
			}
			if (dataAdapter.GetType().Equals(typeof(DataAdapterBdcSubmit)))
			{
				Info.HasBdcSubmitAdapter = true;
			}
			if (dataAdapter.GetType().Equals(typeof(DataAdapterBdcQuery)))
			{
				Info.HasBdcQueryAdapter = true;
			}
			if (dataAdapter.IsDclRelativeLink)
			{
				if (string.IsNullOrEmpty(text))
				{
					text = dataAdapter.DclBaseUrl;
				}
				else if (Uri.Compare(new Uri(text, UriKind.RelativeOrAbsolute), new Uri(dataAdapter.DclBaseUrl, UriKind.RelativeOrAbsolute), UriComponents.AbsoluteUri, UriFormat.SafeUnescaped, StringComparison.CurrentCulture) != 0)
				{
					_solution.ConverterLog.Add(ConverterLogId.MultipleDifferentRelativeLinks, ConverterLogLocation.NoInformation());
				}
				Info.HasRelativeDcl = true;
			}
			if (dataAdapter.IsDclStoreLink)
			{
				Info.HasAbsoluteDcl = true;
			}
		}
		if (Info.HasRelativeWSQuery)
		{
			InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSSOLUTIONDEPLOYWITHRELATIVEWSQUERY);
		}
	}

	private void CheckAndPrepSubmitUsingRules(XPathNavigator adapterNode, XmlNamespaceManager solutionNamespaceManager)
	{
		XPathNavigator xPathNavigator = adapterNode.SelectSingleNode("xsf:ruleSetAction", solutionNamespaceManager);
		if (xPathNavigator != null)
		{
			_onSubmitMethod = OnSubmitMethod.Rules;
			if (xPathNavigator.MoveToFirstAttribute())
			{
				_solution.SubmitRulesSetName = xPathNavigator.Value;
			}
		}
	}

	private void ProcessOnAfterSubmit(string onAfterSubmit, ConverterLogLocation location)
	{
		if (string.IsNullOrEmpty(onAfterSubmit))
		{
			_onAfterSubmit = OnAfterSubmit.KeepOpen;
			return;
		}
		switch (onAfterSubmit)
		{
		case "keepOpen":
			_onAfterSubmit = OnAfterSubmit.KeepOpen;
			break;
		case "openNew":
			_onAfterSubmit = OnAfterSubmit.OpenNew;
			break;
		case "close":
			_onAfterSubmit = OnAfterSubmit.Close;
			break;
		default:
			_solution.ConverterLog.Add(ConverterLogId.DataAdapterConversionErrorIllegalOnAfterSubmit, location);
			_onAfterSubmit = OnAfterSubmit.KeepOpen;
			break;
		}
	}

	private void ParseAuxAdapter(string xsfQueryString, List<DataAdapter> orderedAdapters, XmlNamespaceManager solutionNamespaceManager, XPathNavigator serverConfigNode, XPathNavigator documentClassNode)
	{
		XPathNodeIterator xPathNodeIterator = documentClassNode.Select(xsfQueryString, solutionNamespaceManager);
		while (xPathNodeIterator.MoveNext())
		{
			DataAdapter[] array = DataAdapter.CreateDataAdapter(xPathNodeIterator.Current, serverConfigNode, solutionNamespaceManager, _solution, DataAdapter.CreateAdapterMode.Query);
			AddAdapter(array[0]);
			orderedAdapters.Add(array[0]);
		}
	}

	public void Serialize(EnhancedBinaryWriter writer)
	{
		writer.WriteObjectArray(_orderedItems, delegate(EnhancedBinaryWriter innerWriter, DataAdapter item)
		{
			innerWriter.Write(item.GetType().Name);
			item.Serialize(innerWriter);
		});
		writer.WriteStringOrNull((_mainQueryAdapter != null) ? _mainQueryAdapter.Name : null);
		writer.WriteStringOrNull((_mainSubmitAdapter != null) ? _mainSubmitAdapter.Name : null);
		writer.WriteStringOrNull(_mainQueryPairedSubmitName);
		writer.WriteStringOrNull(_submitCaption);
		writer.Write(_disableMenuItem);
		writer.Write((int)_onAfterSubmit);
		writer.Write(_refreshViewBeforeSubmit);
		writer.Write(_showStatusDialog);
		writer.WriteStringOrNull(_errorMessage);
		writer.WriteStringOrNull(_successMessage);
		writer.Write(_showSignatureReminder);
		writer.Write((int)_onSubmitMethod);
		writer.Write(_info);
	}

	public void Deserialize(EnhancedBinaryReader reader)
	{
		_orderedItems = reader.ReadObjectArray(delegate(EnhancedBinaryReader innerReader, out DataAdapter item)
		{
			string typeName = reader.ReadString();
			item = DataAdapter.CreateDataAdapter(typeName, innerReader, _solution);
		});
		_items = new Dictionary<string, DataAdapter>(StringComparer.Ordinal);
		DataAdapter[] orderedItems = _orderedItems;
		foreach (DataAdapter dataAdapter in orderedItems)
		{
			_items.Add(dataAdapter.Name, dataAdapter);
		}
		string text = reader.ReadStringOrNull();
		_mainQueryAdapter = ((text == null) ? null : _items[text]);
		string text2 = reader.ReadStringOrNull();
		_mainSubmitAdapter = ((text2 == null) ? null : _items[text2]);
		_mainQueryPairedSubmitName = reader.ReadStringOrNull();
		_submitCaption = reader.ReadStringOrNull();
		_disableMenuItem = reader.ReadBoolean();
		_onAfterSubmit = (OnAfterSubmit)reader.ReadInt32();
		_refreshViewBeforeSubmit = reader.ReadBoolean();
		_showStatusDialog = reader.ReadBoolean();
		_errorMessage = reader.ReadStringOrNull();
		_successMessage = reader.ReadStringOrNull();
		_showSignatureReminder = reader.ReadBoolean();
		_onSubmitMethod = (OnSubmitMethod)reader.ReadInt32();
		_info = new SolutionInfo(reader);
	}

	bool ISolutionComponent.ViewIsImmutableForFirstRequest()
	{
		if (!Info.HasBdcQueryAdapter)
		{
			return !Info.HasBdcSubmitAdapter;
		}
		return false;
	}

	private void AddAdapter(DataAdapter dataAdapter)
	{
		if (!_items.ContainsKey(dataAdapter.Name))
		{
			_items.Add(dataAdapter.Name, dataAdapter);
			return;
		}
		_solution.ConverterLog.Add(ConverterLogId.DataAdapterConversionErrorAdapterNameAlreadyUsed, ConverterLogLocation.NoInformation(), dataAdapter.Name);
	}

	public IEnumerator GetEnumerator()
	{
		return _orderedItems.GetEnumerator();
	}

	internal bool Contains(DataAdapter value)
	{
		return _items.ContainsValue(value);
	}

	internal bool ContainsKey(string name)
	{
		return _items.ContainsKey(name);
	}

	internal bool TryGetValue(string name, out DataAdapter dataAdapter)
	{
		return _items.TryGetValue(name, out dataAdapter);
	}
}
