using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

[Serializable]
internal class SolutionInformation : ISolutionComponent, IBinarySerializable
{
	internal sealed class SolutionFormatVersionParser : ISolutionComponent, IBinarySerializable
	{
		private Solution _solution;

		private SolutionInformation _information;

		internal SolutionFormatVersionParser(Solution solution)
		{
			_solution = solution;
		}

		internal SolutionFormatVersionParser(SolutionInformation information)
		{
			_information = information;
		}

		public void Parse(XPathNavigator documentClassNode, XmlNamespaceManager solutionNamespaceManager, ConversionContext context)
		{
			if (_information == null)
			{
				_information = _solution.Information;
			}
			XPathNavigator xPathNavigator = documentClassNode.SelectSingleNode("@solutionFormatVersion", solutionNamespaceManager);
			if (xPathNavigator != null)
			{
				_information.SolutionFormatVersion = new Version(NormalizeVersionString(xPathNavigator.Value));
			}
		}

		public void Serialize(EnhancedBinaryWriter writer)
		{
		}

		public void Deserialize(EnhancedBinaryReader reader)
		{
		}

		bool ISolutionComponent.ViewIsImmutableForFirstRequest()
		{
			return true;
		}
	}

	internal sealed class VersionStringComparer : IComparer, IComparer<string>
	{
		private static VersionStringComparer _comparer = new VersionStringComparer();

		internal static VersionStringComparer Comparer => _comparer;

		private VersionStringComparer()
		{
		}

		int IComparer.Compare(object x, object y)
		{
			string versionLeft = x as string;
			string versionRight = y as string;
			return Compare(versionLeft, versionRight);
		}

		int IComparer<string>.Compare(string x, string y)
		{
			return Compare(x, y);
		}

		internal static int Compare(string versionLeft, string versionRight)
		{
			string text = NormalizeVersionString(versionLeft);
			string text2 = NormalizeVersionString(versionRight);
			string[] array = text.Split('.');
			string[] array2 = text2.Split('.');
			for (int i = 0; i < 4; i++)
			{
				uint result = 0u;
				uint result2 = 0u;
				if (i < array.Length && !uint.TryParse(array[i], NumberStyles.Any, CultureInfo.InvariantCulture, out result))
				{
					result = 0u;
				}
				if (i < array2.Length && !uint.TryParse(array2[i], NumberStyles.Any, CultureInfo.InvariantCulture, out result2))
				{
					result2 = 0u;
				}
				if (result < result2)
				{
					return -1;
				}
				if (result > result2)
				{
					return 1;
				}
			}
			return 0;
		}
	}

	private string _version;

	private Uri _uri;

	private SolutionIdentity _solutionId;

	private string _requestUrl;

	private string _trustLevel;

	private string _trustSettings;

	private string _caption;

	protected bool _isMobileEnabled;

	private string _category;

	private string _description;

	private uint _solutionHash;

	private ClrVersion _clrVersion;

	private SecurityLevel _securityLevel;

	private List<PromotedPropertyInformation> _arrayListProps;

	private Dictionary<string, string> _manifestNamespaces;

	private bool _isMergable;

	private bool _allowClientOnlyCode;

	private bool _isListItemForm;

	private string _baseUrl;

	private bool _isWorkflowForm;

	private Version _solutionFormatVersion;

	private string _assemblyRoot;

	[NonSerialized]
	private SolutionCabinet _solutionCabinet;

	private List<string> _dataConnectionFileFileReferences;

	internal string Version => _version;

	internal SolutionIdentity SolutionId => _solutionId;

	internal Uri Name => _uri;

	internal uint SolutionHash => _solutionHash;

	internal string TrustLevel => _trustLevel;

	internal string TrustSettings => _trustSettings;

	internal string Caption => _caption;

	internal bool IsMobileEnabled
	{
		get
		{
			return _isMobileEnabled;
		}
		set
		{
			_isMobileEnabled = value;
		}
	}

	internal bool IsListItemForm
	{
		get
		{
			return _isListItemForm;
		}
		set
		{
			_isListItemForm = value;
		}
	}

	internal bool IsWorkflowForm
	{
		get
		{
			return _isWorkflowForm;
		}
		set
		{
			_isWorkflowForm = value;
		}
	}

	internal string Category => _category;

	internal string Description => _description;

	internal string AssemblyRoot
	{
		get
		{
			return _assemblyRoot;
		}
		set
		{
			_assemblyRoot = value;
		}
	}

	internal SolutionCabinet SolutionCabinet
	{
		get
		{
			return _solutionCabinet;
		}
		set
		{
			_solutionCabinet = value;
		}
	}

	internal ClrVersion ClrVersion => _clrVersion;

	internal ClientVersion MinimalClientToOpen
	{
		get
		{
			if (_solutionFormatVersion != null)
			{
				switch (_solutionFormatVersion.Major)
				{
				case 1:
					switch (_solutionFormatVersion.Minor)
					{
					case 0:
						return ClientVersion.InfoPath11;
					case 100:
						return ClientVersion.InfoPath11Sp1;
					}
					break;
				case 2:
					return ClientVersion.InfoPath12;
				case 3:
					return ClientVersion.InfoPath14;
				case 15:
					return ClientVersion.InfoPathCurrent;
				}
				return ClientVersion.InfoPathFuture;
			}
			return ClientVersion.None;
		}
	}

	internal Version SolutionFormatVersion
	{
		get
		{
			return _solutionFormatVersion;
		}
		set
		{
			_solutionFormatVersion = value;
		}
	}

	internal SecurityLevel RequestedSecurityLevel => _securityLevel;

	internal bool IsPartialTrustEnabled
	{
		get
		{
			if ((SolutionId.Model == SolutionDeploymentModel.IW || (SolutionId.Model == SolutionDeploymentModel.None && PartialTrustExecutorHelper.IsPartialTrustAppDomain)) && ClrVersion != ClrVersion.None && RequestedSecurityLevel == SecurityLevel.Domain)
			{
				return MinimalClientToOpen >= ClientVersion.InfoPath14;
			}
			return false;
		}
	}

	internal List<PromotedPropertyInformation> ListProperties => _arrayListProps;

	internal bool IsMergable => _isMergable;

	internal bool AllowClientOnlyCode => _allowClientOnlyCode;

	public string BaseUrl
	{
		get
		{
			return _baseUrl;
		}
		set
		{
			_baseUrl = value;
		}
	}

	internal static bool IsConversionInProgress
	{
		get
		{
			return GlobalStorage.GetItem<bool>(GlobalItems.IsConversionInProgress);
		}
		set
		{
			GlobalStorage.SetItem(GlobalItems.IsConversionInProgress, value);
		}
	}

	internal static bool IsVerificationInProgress
	{
		get
		{
			if (GlobalStorage.ContainsItem(GlobalItems.IsVerificationInProgress))
			{
				return GlobalStorage.GetItem<bool>(GlobalItems.IsVerificationInProgress);
			}
			return false;
		}
		set
		{
			GlobalStorage.SetItem(GlobalItems.IsVerificationInProgress, value);
		}
	}

	internal Dictionary<string, string> ManifestNameSpaces => _manifestNamespaces;

	internal List<string> DataConnectionFileFileReferences => _dataConnectionFileFileReferences;

	internal bool WorkflowEnabled
	{
		get
		{
			if (IsWorkflowForm)
			{
				return true;
			}
			if (SolutionId.Model == SolutionDeploymentModel.Admin)
			{
				FormsService formsService = FormsService.TryGetLocal();
				if ((SPPersistedObject)(object)formsService != (SPPersistedObject)null)
				{
					FormTemplate formTemplate = formsService.FormTemplates.Item(SolutionId.Id);
					if (!((SPPersistedObject)(object)formTemplate == (SPPersistedObject)null))
					{
						return formTemplate.WorkflowEnabled;
					}
					ULS.SendTraceTag(1831954484u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "SolutionInformation.WorkflowEnabled called for: SolutionId: {0}", SolutionId.DisplayValue);
				}
			}
			return false;
		}
	}

	internal SolutionInformation()
	{
		_dataConnectionFileFileReferences = new List<string>();
	}

	private static T ReadOptionalYesValue<T>(XPathNavigator documentClassNode, XmlNamespaceManager solutionNamespaceManager, string xPath, T yesValue, T noValue)
	{
		XPathNavigator xPathNavigator = documentClassNode.SelectSingleNode(xPath, solutionNamespaceManager);
		if (xPathNavigator != null && xPathNavigator.Value.Equals("yes", StringComparison.Ordinal))
		{
			return yesValue;
		}
		return noValue;
	}

	public void Parse(XPathNavigator documentClassNode, XmlNamespaceManager solutionNamespaceManager, ConversionContext context)
	{
		XPathNavigator xPathNavigator = documentClassNode.SelectSingleNode("@solutionVersion", solutionNamespaceManager);
		if (xPathNavigator != null)
		{
			_version = NormalizeVersionString(xPathNavigator.Value);
		}
		xPathNavigator = documentClassNode.SelectSingleNode("@trustLevel", solutionNamespaceManager);
		if (xPathNavigator != null)
		{
			_trustLevel = xPathNavigator.Value;
		}
		_securityLevel = ReadOptionalYesValue(documentClassNode, solutionNamespaceManager, "@requireFullTrust", SecurityLevel.FullTrust, SecurityLevel.Domain);
		xPathNavigator = documentClassNode.SelectSingleNode("@trustSetting", solutionNamespaceManager);
		if (xPathNavigator != null)
		{
			_trustSettings = xPathNavigator.Value;
		}
		xPathNavigator = documentClassNode.SelectSingleNode("xsf:fileNew/xsf:initialXmlDocument/@caption", solutionNamespaceManager);
		if (xPathNavigator != null)
		{
			_caption = xPathNavigator.Value;
		}
		_isMobileEnabled = ReadOptionalYesValue(documentClassNode, solutionNamespaceManager, "xsf:extensions/xsf:extension[@name='SolutionDefinitionExtensions']/xsf2:solutionDefinition/xsf2:server/@isMobileEnabled", yesValue: true, noValue: false);
		xPathNavigator = documentClassNode.SelectSingleNode("xsf:fileNew/xsf:initialXmlDocument/xsf:customCategory/@name", solutionNamespaceManager);
		if (xPathNavigator != null)
		{
			_category = xPathNavigator.Value;
		}
		xPathNavigator = documentClassNode.SelectSingleNode("/xsf:xDocumentClass/xsf:extensions/xsf:extension[@name='SolutionDefinitionExtensions']/xsf2:solutionDefinition/@description", solutionNamespaceManager);
		if (xPathNavigator != null)
		{
			_description = xPathNavigator.Value;
		}
		xPathNavigator = documentClassNode.SelectSingleNode("@name", solutionNamespaceManager);
		if (xPathNavigator != null)
		{
			_uri = new Uri(xPathNavigator.Value);
		}
		if (_solutionFormatVersion == null)
		{
			new SolutionFormatVersionParser(this).Parse(documentClassNode, solutionNamespaceManager, context);
		}
		_solutionHash = 0u;
		if (_version != null && _uri != null)
		{
			byte[] array;
			using (HashAlgorithm hashAlgorithm = new SHA1CryptoServiceProvider())
			{
				array = hashAlgorithm.ComputeHash(Encoding.UTF8.GetBytes(Name.ToString() + Version));
			}
			if (array.Length >= 4)
			{
				_solutionHash = (uint)(array[0] + (array[1] << 8) + (array[2] << 16) + (array[3] << 24));
			}
		}
		_clrVersion = ClrVersion.None;
		xPathNavigator = documentClassNode.SelectSingleNode("xsf:package/xsf:files/xsf:file/xsf:fileProperties/xsf:property[@name='fileType'][@type='string'][@value='rootAssembly']", solutionNamespaceManager);
		if (xPathNavigator != null)
		{
			xPathNavigator = documentClassNode.SelectSingleNode("xsf:extensions/xsf:extension[@name='SolutionDefinitionExtensions']/xsf2:solutionDefinition/xsf2:managedCode/@version", solutionNamespaceManager);
			if (xPathNavigator == null || xPathNavigator.Value == "1.0")
			{
				_clrVersion = ClrVersion.Everett;
			}
			else
			{
				_clrVersion = ClrVersion.Whidbey;
			}
		}
		xPathNavigator = documentClassNode.SelectSingleNode("/xsf:xDocumentClass/xsf:extensions/xsf:extension[@name='SolutionDefinitionExtensions']/xsf3:solutionDefinition/xsf3:baseUrl/@relativeUrlBase", solutionNamespaceManager);
		if (xPathNavigator != null)
		{
			_baseUrl = xPathNavigator.Value;
		}
		xPathNavigator = documentClassNode.SelectSingleNode("/xsf:xDocumentClass/xsf:extensions/xsf:extension[@name='SolutionDefinitionExtensions']/xsf3:solutionPropertiesExtension2009/xsf3:solutionMode/@mode", solutionNamespaceManager);
		if (xPathNavigator != null)
		{
			string value = xPathNavigator.Value;
			_isWorkflowForm = value.Equals("workflowInitAssoc", StringComparison.Ordinal);
		}
		_isListItemForm = ReadOptionalYesValue(documentClassNode, solutionNamespaceManager, "/xsf:xDocumentClass/xsf:extensions/xsf:extension[@name='SolutionDefinitionExtensions']/xsf3:solutionPropertiesExtension2009/xsf3:solutionMode/@isListEditForm", yesValue: true, noValue: false);
		ParsePromotedProperties(documentClassNode, solutionNamespaceManager);
		ParseConnectoidStore(documentClassNode, solutionNamespaceManager);
	}

	private void ParsePromotedProperties(XPathNavigator documentClassNode, XmlNamespaceManager solutionNamespaceManager)
	{
		_arrayListProps = new List<PromotedPropertyInformation>();
		XPathNodeIterator xPathNodeIterator = documentClassNode.Select("xsf:listProperties/xsf:fields/xsf:field", solutionNamespaceManager);
		foreach (XPathNavigator item in xPathNodeIterator)
		{
			PromotedPropertyInformation promotedPropertyInformation = new PromotedPropertyInformation();
			promotedPropertyInformation.PropName = item.GetAttribute("name", string.Empty);
			promotedPropertyInformation.ColumnName = item.GetAttribute("columnName", string.Empty);
			promotedPropertyInformation.Node = item.GetAttribute("node", string.Empty);
			promotedPropertyInformation.Type = item.GetAttribute("type", string.Empty);
			promotedPropertyInformation.Aggregation = item.GetAttribute("aggregation", string.Empty);
			if (!string.IsNullOrEmpty(promotedPropertyInformation.ColumnName))
			{
				string xpath = string.Format(CultureInfo.InvariantCulture, "xsf:extensions/xsf:extension[@name='SolutionDefinitionExtensions']/xsf2:solutionDefinition/xsf2:listPropertiesExtension/xsf2:fieldsExtension/xsf2:fieldExtension[@columnName='{0}']", new object[1] { promotedPropertyInformation.ColumnName });
				XPathNavigator xPathNavigator2 = documentClassNode.SelectSingleNode(xpath, solutionNamespaceManager);
				if (xPathNavigator2 != null)
				{
					promotedPropertyInformation.IsReadOnly = false;
					string attribute = xPathNavigator2.GetAttribute("readWrite", string.Empty);
					if (attribute.Equals("no", StringComparison.OrdinalIgnoreCase))
					{
						promotedPropertyInformation.IsReadOnly = true;
					}
					promotedPropertyInformation.ColumnTemplate = xPathNavigator2.GetAttribute("columnId", string.Empty);
				}
			}
			_arrayListProps.Add(promotedPropertyInformation);
		}
		_manifestNamespaces = new Dictionary<string, string>(StringComparer.Ordinal);
		foreach (KeyValuePair<string, string> item2 in documentClassNode.GetNamespacesInScope(XmlNamespaceScope.All))
		{
			_manifestNamespaces.Add(item2.Key, item2.Value);
		}
		_isMergable = false;
		XPathNavigator xPathNavigator3 = documentClassNode.SelectSingleNode("xsf:importParameters/@enabled", solutionNamespaceManager);
		if (xPathNavigator3 != null && string.Compare(xPathNavigator3.Value, "yes", StringComparison.OrdinalIgnoreCase) == 0)
		{
			_isMergable = true;
		}
		_allowClientOnlyCode = documentClassNode.SelectSingleNode("/xsf:xDocumentClass/xsf:extensions/xsf:extension[@name='SolutionDefinitionExtensions']/xsf2:solutionDefinition[@allowClientOnlyCode='yes']", solutionNamespaceManager) != null;
	}

	private void ParseConnectoidStore(XPathNavigator documentClassNode, XmlNamespaceManager solutionNamespaceManager)
	{
		XPathNodeIterator xPathNodeIterator = documentClassNode.Select("xsf:extensions/xsf:extension[@name='SolutionDefinitionExtensions']/xsf2:solutionDefinition/xsf2:dataConnections//xsf2:connectoid", solutionNamespaceManager);
		foreach (XPathNavigator item in xPathNodeIterator)
		{
			string attribute = item.GetAttribute("connectionLinkType", string.Empty);
			if (string.Compare(attribute, "store", StringComparison.OrdinalIgnoreCase) == 0)
			{
				string text = item.GetAttribute("source", string.Empty);
				if (!string.IsNullOrEmpty(text))
				{
					text = SPHttpUtility.UrlKeyValueDecode(text);
				}
				if (!_dataConnectionFileFileReferences.Contains(text))
				{
					_dataConnectionFileFileReferences.Add(FilePathUtils.GetFileNameFromUri(text));
				}
			}
		}
	}

	internal void SetSolutionId(SolutionIdentity solutionId)
	{
		_solutionId = solutionId;
	}

	public virtual void Serialize(EnhancedBinaryWriter writer)
	{
		writer.WriteStringOrNull(_version);
		writer.WriteStringOrNull((_uri != null) ? _uri.ToString() : null);
		writer.Write(_solutionHash);
		if (_solutionId == null)
		{
			writer.Write(value: false);
		}
		else
		{
			writer.Write(value: true);
			writer.Write(_solutionId);
		}
		writer.WriteStringOrNull(_requestUrl);
		writer.WriteStringOrNull(_trustLevel);
		writer.WriteStringOrNull(_trustSettings);
		writer.WriteStringOrNull(_caption);
		writer.Write(_isMobileEnabled);
		writer.WriteStringOrNull(_category);
		writer.WriteStringOrNull(_description);
		writer.Write((int)_clrVersion);
		writer.Write((int)_securityLevel);
		writer.WriteObjectList(_arrayListProps);
		writer.WriteMap(_manifestNamespaces);
		writer.Write(_isMergable);
		writer.Write(_isListItemForm);
		writer.Write(_isWorkflowForm);
		writer.WriteStringOrNull((_solutionFormatVersion == null) ? null : _solutionFormatVersion.ToString());
		writer.WriteObjectList(_dataConnectionFileFileReferences, delegate(EnhancedBinaryWriter innerWriter, string dataConnectionFileFileReference)
		{
			innerWriter.WriteStringOrNull(dataConnectionFileFileReference);
		});
		writer.WriteStringOrNull(_baseUrl);
	}

	public virtual void Deserialize(EnhancedBinaryReader reader)
	{
		_version = reader.ReadStringOrNull();
		string text = reader.ReadStringOrNull();
		if (!string.IsNullOrEmpty(text))
		{
			_uri = new Uri(text);
		}
		_solutionHash = reader.ReadUInt32();
		if (!reader.ReadBoolean())
		{
			_solutionId = null;
		}
		else
		{
			_solutionId = new SolutionIdentity();
			_solutionId.Deserialize(reader);
		}
		_requestUrl = reader.ReadStringOrNull();
		_trustLevel = reader.ReadStringOrNull();
		_trustSettings = reader.ReadStringOrNull();
		_caption = reader.ReadStringOrNull();
		_isMobileEnabled = reader.ReadBoolean();
		_category = reader.ReadStringOrNull();
		_description = reader.ReadStringOrNull();
		_clrVersion = (ClrVersion)reader.ReadInt32();
		_securityLevel = (SecurityLevel)reader.ReadInt32();
		_arrayListProps = new List<PromotedPropertyInformation>();
		reader.ReadObjectList(_arrayListProps);
		_manifestNamespaces = new Dictionary<string, string>(StringComparer.Ordinal);
		reader.ReadMap(_manifestNamespaces);
		_isMergable = reader.ReadBoolean();
		_isListItemForm = reader.ReadBoolean();
		_isWorkflowForm = reader.ReadBoolean();
		string text2 = reader.ReadStringOrNull();
		_solutionFormatVersion = ((text2 == null) ? null : new Version(text2));
		reader.ReadObjectList(_dataConnectionFileFileReferences, delegate(EnhancedBinaryReader innerReader, out string dataConnectionFileFileReference)
		{
			dataConnectionFileFileReference = innerReader.ReadStringOrNull();
		});
		_baseUrl = reader.ReadStringOrNull();
	}

	bool ISolutionComponent.ViewIsImmutableForFirstRequest()
	{
		return true;
	}

	internal static string NormalizeVersionString(string versionStr)
	{
		string[] array = versionStr.Split('.');
		uint[] array2 = new uint[4];
		int num = ((array.Length > 4) ? 4 : array.Length);
		for (int i = 0; i < num; i++)
		{
			if (!uint.TryParse(array[i], NumberStyles.Any, CultureInfo.InvariantCulture, out array2[i]))
			{
				array2[i] = 0u;
			}
		}
		for (int j = array.Length; j < 4; j++)
		{
			array2[j] = 0u;
		}
		StringBuilder stringBuilder = new StringBuilder(256);
		stringBuilder.AppendFormat("{0}.{1}.{2}.{3}", array2[0].ToString(CultureInfo.InvariantCulture), array2[1].ToString(CultureInfo.InvariantCulture), array2[2].ToString(CultureInfo.InvariantCulture), array2[3].ToString(CultureInfo.InvariantCulture));
		return stringBuilder.ToString();
	}
}
