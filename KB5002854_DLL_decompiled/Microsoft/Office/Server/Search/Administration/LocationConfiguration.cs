using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Security.Principal;
using System.Text;
using System.Xml;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Administration;

[DataContract]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class LocationConfiguration
{
	internal const int MaxUrlLength = 2048;

	internal const int MaxDescriptionLength = 256;

	internal const int MaxNameLength = 60;

	internal const int MaxQueryStringParamterLength = 512;

	internal const int MaxAuthorLength = 60;

	internal const int MaxVersionLength = 50;

	internal const string AllowedSiteGuidsSqlSeparator = ";";

	internal const string LanguagesSeparator = "#;#";

	internal const string FullVisualizationName = "full";

	internal const string SummaryVisualizationName = "summary";

	internal const string TopAnswerVisualizationName = "topanswer";

	private const string SharepointApplicationType = "application/sharepoint+xml";

	private const string RssApplicationType = "application/rss+xml";

	private const string AtomApplicationType = "application/atom+xml";

	private const string RdfApplicationType = "application/rdfrss+xml";

	internal string _Name;

	internal string _InternalName;

	private string _AdminDescription = string.Empty;

	private LocationType _Type;

	[DataMember]
	internal string typeName;

	private string _QueryReformatPattern = string.Empty;

	private string _PropertySchemaXml = string.Empty;

	private Visualization _FullVisualisation;

	private Visualization _SummaryVisualisation;

	private Visualization _TopAnswerVisualisation;

	private string _ConnectionUrlTemplate;

	private string _MoreLinkTemplate;

	private string _QueryRestriction;

	private string _KindsOfResults;

	private string _Languages;

	private bool _IsRestrictedLocation;

	private IList<Guid> _AllowedSiteCollectionGuids;

	private StringCollection _AllowedSiteCollectionUrls;

	private DateTime _CreationDate;

	private DateTime _LastModifiedDate;

	private DateTime _ExpirationDate;

	internal AuthenticationInformation _AuthInfo;

	private SearchServiceApplication _SearchApp;

	private SqlSession _SqlSession;

	private FederationDatabase _FederationDatabase;

	private SearchServiceApplicationProxy _SearchAdmin;

	private int _Id;

	private bool _AreSharepointVisualisationsLoaded;

	private bool _IsLocationCommittedToSql;

	private IDictionary<string, Visualization> _Visualisations;

	private string _Author;

	private Version _Version;

	private bool _IsPrefixPattern;

	private bool _IsDeletable = true;

	private string _DescriptionXml;

	private string _applicationType = "application/rss+xml";

	private XmlNodeList _urls;

	private string _proxyUrl;

	[DataMember]
	public string Name
	{
		get
		{
			ThrowIfRestrictedAccess();
			return _Name;
		}
		set
		{
			ThrowIfNotValidSecurity();
			DataVerification.ThrowIfInvalidString(value, "Name", StringRestrictions.MustNotBeNull | StringRestrictions.MustNotBeEmpty | StringRestrictions.MustNotBeTooLong, 60);
			_Name = value;
		}
	}

	[DataMember]
	public string InternalName
	{
		get
		{
			ThrowIfRestrictedAccess();
			return _InternalName;
		}
		set
		{
			ThrowIfNotValidSecurity();
			DataVerification.ThrowIfInvalidString(value, "InternalName", StringRestrictions.MustNotBeNull | StringRestrictions.MustNotBeEmpty | StringRestrictions.MustNotBeTooLong | StringRestrictions.MustAvoidRestrictedCharacters, 60);
			if (_IsLocationCommittedToSql)
			{
				throw new InvalidOperationException();
			}
			_InternalName = value;
		}
	}

	[DataMember]
	public string AdminDescription
	{
		get
		{
			ThrowIfRestrictedAccess();
			return _AdminDescription;
		}
		set
		{
			ThrowIfNotValidSecurity();
			DataVerification.ThrowIfInvalidString(value, "AdminDescription", StringRestrictions.MustNotBeNull | StringRestrictions.MustNotBeEmpty | StringRestrictions.MustNotBeTooLong, 256);
			_AdminDescription = value;
		}
	}

	[DataMember]
	public LocationType Type
	{
		get
		{
			ThrowIfRestrictedAccess();
			return _Type;
		}
		set
		{
			ThrowIfNotValidSecurity();
			_Type = value;
		}
	}

	[DataMember]
	public bool IsPrefixPattern
	{
		get
		{
			ThrowIfRestrictedAccess();
			return _IsPrefixPattern;
		}
		set
		{
			ThrowIfNotValidSecurity();
			_IsPrefixPattern = value;
		}
	}

	[DataMember]
	public string QueryReformatPattern
	{
		get
		{
			ThrowIfRestrictedAccess();
			return _QueryReformatPattern;
		}
		set
		{
			ThrowIfNotValidSecurity();
			_QueryReformatPattern = value;
		}
	}

	internal string PropertySchemaXml
	{
		get
		{
			ThrowIfRestrictedAccess();
			return _PropertySchemaXml;
		}
		set
		{
			ThrowIfNotValidSecurity();
			DataVerification.ThrowIfInvalidString(value, "PropertySchemaXml", StringRestrictions.MustNotBeNull | StringRestrictions.MustNotBeEmpty, 1000);
			_PropertySchemaXml = value;
		}
	}

	[DataMember]
	public string Author
	{
		get
		{
			ThrowIfRestrictedAccess();
			return _Author;
		}
		set
		{
			ThrowIfNotValidSecurity();
			DataVerification.ThrowIfInvalidString(value, "Author", StringRestrictions.MustNotBeTooLong, 60);
			_Author = value;
		}
	}

	[DataMember]
	public Version Version
	{
		get
		{
			ThrowIfRestrictedAccess();
			if (_Version == null)
			{
				_Version = new Version("1.0.0.0");
			}
			return _Version;
		}
		set
		{
			ThrowIfNotValidSecurity();
			_Version = value;
		}
	}

	[DataMember]
	public bool IsDeletable
	{
		get
		{
			ThrowIfRestrictedAccess();
			return _IsDeletable;
		}
		internal set
		{
			ThrowIfRestrictedAccess();
			_IsDeletable = value;
		}
	}

	[DataMember]
	public string DescriptionXml
	{
		get
		{
			return _DescriptionXml;
		}
		internal set
		{
			_DescriptionXml = value;
		}
	}

	[DataMember]
	public Visualization FullVisualization
	{
		get
		{
			ThrowIfRestrictedAccess();
			EnsureSharepointVisualisations();
			return _FullVisualisation;
		}
		set
		{
			ThrowIfNotValidSecurity();
			EnsureVisualisationCollection();
			if (value == null)
			{
				_FullVisualisation = value;
				if (_Visualisations.ContainsKey("full"))
				{
					_Visualisations.Remove("full");
				}
				return;
			}
			if (string.IsNullOrEmpty(value.Name) || !value.Name.Equals("full", StringComparison.Ordinal))
			{
				throw new ArgumentOutOfRangeException("value.Name");
			}
			_FullVisualisation = value;
			_FullVisualisation.Name = "full";
			_Visualisations[_FullVisualisation.Name] = _FullVisualisation;
		}
	}

	[DataMember]
	public Visualization SummaryVisualization
	{
		get
		{
			ThrowIfRestrictedAccess();
			EnsureSharepointVisualisations();
			return _SummaryVisualisation;
		}
		set
		{
			ThrowIfNotValidSecurity();
			EnsureVisualisationCollection();
			if (value == null)
			{
				_SummaryVisualisation = value;
				if (_Visualisations.ContainsKey("summary"))
				{
					_Visualisations.Remove("summary");
				}
				return;
			}
			if (string.IsNullOrEmpty(value.Name) || !value.Name.Equals("summary", StringComparison.Ordinal))
			{
				throw new ArgumentOutOfRangeException("value.Name");
			}
			_SummaryVisualisation = value;
			_SummaryVisualisation.Name = "summary";
			_Visualisations[_SummaryVisualisation.Name] = _SummaryVisualisation;
		}
	}

	[DataMember]
	public Visualization TopAnswerVisualization
	{
		get
		{
			ThrowIfRestrictedAccess();
			EnsureSharepointVisualisations();
			return _TopAnswerVisualisation;
		}
		set
		{
			ThrowIfNotValidSecurity();
			EnsureVisualisationCollection();
			if (value == null)
			{
				_TopAnswerVisualisation = value;
				if (_Visualisations.ContainsKey("topanswer"))
				{
					_Visualisations.Remove("topanswer");
				}
				return;
			}
			if (string.IsNullOrEmpty(value.Name) || !value.Name.Equals("topanswer", StringComparison.Ordinal))
			{
				throw new ArgumentOutOfRangeException("value.Name");
			}
			_TopAnswerVisualisation = value;
			_TopAnswerVisualisation.Name = "topanswer";
			_Visualisations[_TopAnswerVisualisation.Name] = _TopAnswerVisualisation;
		}
	}

	[DataMember]
	public IDictionary<string, Visualization> Visualizations
	{
		get
		{
			ThrowIfRestrictedAccess();
			if (_Visualisations == null)
			{
				return FetchAllVisualisationsFromSql();
			}
			return _Visualisations;
		}
		set
		{
			ThrowIfNotValidSecurity();
			if (value == null)
			{
				throw new ArgumentNullException("Visualizations");
			}
			_Visualisations = value;
			if (_Visualisations.Count > 0)
			{
				if (_Visualisations.ContainsKey("full"))
				{
					_FullVisualisation = _Visualisations["full"];
				}
				if (_Visualisations.ContainsKey("summary"))
				{
					_SummaryVisualisation = _Visualisations["summary"];
				}
				if (_Visualisations.ContainsKey("topanswer"))
				{
					_TopAnswerVisualisation = _Visualisations["topanswer"];
				}
			}
		}
	}

	[DataMember]
	public string ConnectionUrlTemplate
	{
		get
		{
			ThrowIfRestrictedAccess();
			return _ConnectionUrlTemplate;
		}
		set
		{
			ThrowIfNotValidSecurity();
			DataVerification.ThrowIfInvalidString(value, "ConnectionUrlTemplate", StringRestrictions.MustNotBeNull | StringRestrictions.MustNotBeEmpty | StringRestrictions.MustNotBeTooLong, 2048);
			SetConnectionUrlTemplateInternal(value);
		}
	}

	[DataMember]
	public string MoreLinkTemplate
	{
		get
		{
			ThrowIfRestrictedAccess();
			return _MoreLinkTemplate;
		}
		set
		{
			ThrowIfNotValidSecurity();
			DataVerification.ThrowIfInvalidString(value, "MoreLinkTemplate", StringRestrictions.MustNotBeNull | StringRestrictions.MustNotBeTooLong, 2048);
			SetMoreLinkTemplateInternal(value);
		}
	}

	[DataMember]
	public string QueryRestriction
	{
		get
		{
			ThrowIfRestrictedAccess();
			return _QueryRestriction;
		}
		set
		{
			ThrowIfNotValidSecurity();
			_QueryRestriction = value;
		}
	}

	[DataMember]
	public string KindsOfResults
	{
		get
		{
			ThrowIfRestrictedAccess();
			return _KindsOfResults;
		}
		set
		{
			ThrowIfNotValidSecurity();
			_KindsOfResults = value;
		}
	}

	[DataMember]
	public IList<CultureInfo> Languages
	{
		get
		{
			ThrowIfRestrictedAccess();
			if (string.IsNullOrEmpty(_Languages))
			{
				return null;
			}
			IList<CultureInfo> list = new List<CultureInfo>();
			string[] array = _Languages.Split(new string[1] { "#;#" }, StringSplitOptions.RemoveEmptyEntries);
			string[] array2 = array;
			foreach (string text in array2)
			{
				try
				{
					CultureInfo item = new CultureInfo(Convert.ToInt32(text));
					list.Add(item);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1684826673u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Ignoring exception in CultureInfo ctor while parsing the languague: {0} Exception: {1}", text, ex.ToString());
				}
			}
			if (list.Count <= 0)
			{
				return null;
			}
			return list;
		}
		set
		{
			ThrowIfNotValidSecurity();
			if (value == null || value.Count <= 0)
			{
				_Languages = null;
				return;
			}
			int num = 0;
			StringBuilder stringBuilder = new StringBuilder();
			foreach (CultureInfo item in value)
			{
				if (item != null)
				{
					if (num > 0)
					{
						stringBuilder.Append("#;#");
					}
					stringBuilder.Append(item.LCID);
					num++;
				}
			}
			if (stringBuilder != null && stringBuilder.Length > 0)
			{
				_Languages = stringBuilder.ToString();
			}
		}
	}

	[DataMember]
	public bool IsRestrictedLocation
	{
		get
		{
			ThrowIfRestrictedAccess();
			return _IsRestrictedLocation;
		}
		set
		{
			ThrowIfNotValidSecurity();
			_IsRestrictedLocation = value;
		}
	}

	[DataMember]
	public IList<Guid> AllowedSiteCollectionGuids
	{
		get
		{
			ThrowIfRestrictedAccess();
			return _AllowedSiteCollectionGuids;
		}
		set
		{
			ThrowIfNotValidSecurity();
			_AllowedSiteCollectionGuids = value;
			_AllowedSiteCollectionUrls = null;
		}
	}

	[DataMember]
	public StringCollection AllowedSiteCollectionUrls
	{
		get
		{
			ThrowIfRestrictedAccess();
			return GetCachedAllowedSiteCollectionUrls();
		}
		set
		{
			ThrowIfNotValidSecurity();
			SetAllowedSiteCollectionGuidsFromUrls(value);
			_AllowedSiteCollectionUrls = null;
		}
	}

	[DataMember]
	public DateTime CreationDate
	{
		get
		{
			ThrowIfRestrictedAccess();
			return _CreationDate;
		}
		internal set
		{
			ThrowIfRestrictedAccess();
			_CreationDate = value;
		}
	}

	[DataMember]
	public DateTime LastModifiedDate
	{
		get
		{
			ThrowIfRestrictedAccess();
			return _LastModifiedDate;
		}
		internal set
		{
			ThrowIfRestrictedAccess();
			_LastModifiedDate = value;
		}
	}

	[DataMember]
	public AuthenticationInformation AuthInfo
	{
		get
		{
			ThrowIfRestrictedAccess();
			ThrowIfCurrentUserNotAppPoolAccount();
			return _AuthInfo;
		}
		set
		{
			ThrowIfNotValidSecurity();
			_AuthInfo = value;
			if (_AuthInfo != null)
			{
				_AuthInfo.SearchApplication = SearchApplication;
			}
		}
	}

	[DataMember]
	internal int Id
	{
		get
		{
			return _Id;
		}
		private set
		{
			_Id = value;
		}
	}

	internal SearchServiceApplication SearchApplication
	{
		get
		{
			return _SearchApp;
		}
		set
		{
			_SearchApp = value;
		}
	}

	internal SearchServiceApplicationProxy SearchAdmin
	{
		get
		{
			return _SearchAdmin;
		}
		set
		{
			_SearchAdmin = value;
		}
	}

	public string ProxyUrl
	{
		get
		{
			return _proxyUrl;
		}
		set
		{
			throw new NotImplementedException();
		}
	}

	private bool AccessingRemoteFarm => (SPPersistedObject)null != (SPPersistedObject)(object)SearchAdmin;

	public LocationConfiguration()
	{
	}

	public LocationConfiguration(XmlDocument configurationXml)
	{
		initLocationConfiguration(configurationXml);
	}

	internal LocationConfiguration(SqlDataReader reader, SearchServiceApplication searchApp)
	{
		if (reader == null)
		{
			throw new ArgumentNullException("reader");
		}
		_SearchApp = searchApp;
		_SqlSession = new SqlSession(searchApp.SearchSettingsDatabaseConnectionString);
		_FederationDatabase = new FederationDatabase(searchApp);
		initLocationConfiguration(reader);
	}

	internal LocationConfiguration(SqlDataReader reader, SearchServiceApplicationProxy searchAdmin)
	{
		if (reader == null)
		{
			throw new ArgumentNullException("reader");
		}
		_SearchAdmin = searchAdmin;
		initLocationConfiguration(reader);
	}

	internal void SetIsDeletableInternal(bool IsDeletable)
	{
		_IsDeletable = IsDeletable;
	}

	internal void SetConnectionUrlTemplateInternal(string url)
	{
		_ConnectionUrlTemplate = url;
	}

	internal void SetMoreLinkTemplateInternal(string url)
	{
		_MoreLinkTemplate = url;
	}

	public void Update()
	{
		ThrowNotSupportedExceptionOnUpdateFromLegacyOM();
	}

	internal XmlDocument RetrieveLocationXml()
	{
		string text = ((!AccessingRemoteFarm) ? _FederationDatabase.GetLocationDescription(Id) : SearchAdmin.GetLocationDescription(Id));
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.PreserveWhitespace = true;
		xmlDocument.InnerXml = text;
		return xmlDocument;
	}

	public void Import(Stream stream)
	{
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.PreserveWhitespace = true;
		using (XmlReader reader = XmlReader.Create(stream))
		{
			xmlDocument.Load(reader);
		}
		initLocationConfiguration(xmlDocument);
	}

	public void Export(Stream stream)
	{
		XmlDocument xmlDocument = ExportToXml();
		xmlDocument.Save(stream);
	}

	public XmlDocument ExportToXml()
	{
		XmlElement xmlElement = null;
		XmlElement xmlElement2 = null;
		XmlElement xmlElement3 = null;
		XmlDocument xmlDocument = RetrieveLocationXml();
		if (xmlDocument == null)
		{
			xmlDocument = new XmlDocument();
			xmlElement = xmlDocument.CreateElement("OpenSearchDescription", "http://a9.com/-/spec/opensearch/1.1/");
			xmlDocument.AppendChild(xmlElement);
		}
		else
		{
			{
				IEnumerator enumerator = xmlDocument.GetElementsByTagName("OpenSearchDescription", "http://a9.com/-/spec/opensearch/1.1/").GetEnumerator();
				try
				{
					if (enumerator.MoveNext())
					{
						XmlNode xmlNode = (XmlNode)enumerator.Current;
						xmlElement = (XmlElement)xmlNode;
					}
				}
				finally
				{
					IDisposable disposable = enumerator as IDisposable;
					if (disposable != null)
					{
						disposable.Dispose();
					}
				}
			}
			if (xmlElement == null)
			{
				xmlElement = xmlDocument.CreateElement("OpenSearchDescription", "http://a9.com/-/spec/opensearch/1.1/");
				xmlDocument.AppendChild(xmlElement);
			}
		}
		if (!string.IsNullOrEmpty(Name))
		{
			replaceTextElement(xmlDocument, xmlElement, "ShortName", "http://a9.com/-/spec/opensearch/1.1/", Name);
		}
		if (!string.IsNullOrEmpty(AdminDescription))
		{
			replaceTextElement(xmlDocument, xmlElement, "Description", "http://a9.com/-/spec/opensearch/1.1/", AdminDescription);
		}
		replaceTextElement(xmlDocument, xmlElement, "Language", "http://a9.com/-/spec/opensearch/1.1/", _Languages);
		replaceTextElement(xmlDocument, xmlElement, "InternalName", "http://schemas.microsoft.com/Search/2007/location", InternalName);
		string text = null;
		switch (Type)
		{
		case LocationType.LocalSharepoint:
			text = "LocalSharepoint";
			break;
		case LocationType.OpenSearch:
			text = "OpenSearch";
			break;
		case LocationType.FASTSearch:
			text = "FASTSearch";
			break;
		}
		if (text != null)
		{
			replaceTextElement(xmlDocument, xmlElement, "LocationType", "http://schemas.microsoft.com/Search/2007/location", text);
		}
		replaceTextElement(xmlDocument, xmlElement, "ProxyUrl", "http://schemas.microsoft.com/Search/2007/location", _proxyUrl);
		if (_Version != null)
		{
			replaceTextElement(xmlDocument, xmlElement, "Version", "http://schemas.microsoft.com/Search/2007/location", _Version.ToString());
		}
		if (!string.IsNullOrEmpty(QueryRestriction))
		{
			replaceTextElement(xmlDocument, xmlElement, "QueryRestriction", "http://schemas.microsoft.com/Search/2007/location", QueryRestriction);
		}
		if (QueryReformatPattern != null)
		{
			XmlElement xmlElement4 = replaceTextElement(xmlDocument, xmlElement, "Trigger", "http://schemas.microsoft.com/Search/2007/location", QueryReformatPattern);
			xmlElement4.SetAttribute("type", IsPrefixPattern ? "Prefix" : "Regex");
		}
		replaceTextElement(xmlDocument, xmlElement, "ConnectionUrlTemplate", "http://schemas.microsoft.com/Search/2007/location", ConnectionUrlTemplate);
		replaceTextElement(xmlDocument, xmlElement, "MoreLinkTemplate", "http://schemas.microsoft.com/Search/2007/location", MoreLinkTemplate);
		replaceTextElement(xmlDocument, xmlElement, "CreationDate", "http://schemas.microsoft.com/Search/2007/location", CreationDate.ToString());
		replaceTextElement(xmlDocument, xmlElement, "LastModifiedDate", "http://schemas.microsoft.com/Search/2007/location", LastModifiedDate.ToString());
		replaceTextElement(xmlDocument, xmlElement, "ExpirationDate", "http://schemas.microsoft.com/Search/2007/location", _ExpirationDate.ToString());
		if (IsRestrictedLocation && AllowedSiteCollectionGuids != null)
		{
			replaceTextElement(xmlDocument, xmlElement, "IsRestricted", "http://schemas.microsoft.com/Search/2007/location", IsRestrictedLocation.ToString());
			replaceTextElement(xmlDocument, xmlElement, "AllowedSiteCollectionGuids", "http://schemas.microsoft.com/Search/2007/location", AllowedSiteCollectionGuids.ToString());
		}
		else
		{
			List<XmlElement> list = new List<XmlElement>();
			foreach (XmlElement item4 in xmlElement.GetElementsByTagName("IsRestricted", "http://schemas.microsoft.com/Search/2007/location"))
			{
				list.Add(item4);
			}
			foreach (XmlElement item5 in xmlElement.GetElementsByTagName("AllowedSiteCollectionGuids", "http://schemas.microsoft.com/Search/2007/location"))
			{
				list.Add(item5);
			}
			foreach (XmlElement item6 in list)
			{
				xmlElement.RemoveChild(item6);
			}
		}
		List<XmlElement> list2 = new List<XmlElement>();
		foreach (XmlElement item7 in xmlElement.GetElementsByTagName("Visualization", "http://schemas.microsoft.com/Search/2007/location"))
		{
			list2.Add(item7);
		}
		foreach (XmlElement item8 in list2)
		{
			xmlElement.RemoveChild(item8);
		}
		IDictionary<string, Visualization> visualizations = Visualizations;
		if (visualizations != null)
		{
			foreach (string key in visualizations.Keys)
			{
				Visualization visualization = visualizations[key];
				xmlElement2 = xmlDocument.CreateElement("Visualization", "http://schemas.microsoft.com/Search/2007/location");
				xmlElement.AppendChild(xmlElement2);
				xmlElement2.SetAttribute("name", key);
				xmlElement3 = xmlDocument.CreateElement("Xsl", "http://schemas.microsoft.com/Search/2007/location");
				xmlElement3.InnerXml = visualization.Xsl;
				xmlElement2.AppendChild(xmlElement3);
				xmlElement3 = xmlDocument.CreateElement("Properties", "http://schemas.microsoft.com/Search/2007/location");
				xmlElement3.InnerText = visualization.Properties;
				xmlElement2.AppendChild(xmlElement3);
				xmlElement3 = xmlDocument.CreateElement("SampleData", "http://schemas.microsoft.com/Search/2007/location");
				xmlElement3.InnerXml = visualization.SampleData;
				xmlElement2.AppendChild(xmlElement3);
			}
		}
		return xmlDocument;
	}

	internal void WriteToSQLForUpgrade(bool NewLocation, SqlSession Session)
	{
		ThrowNotSupportedExceptionOnUpdateFromLegacyOM();
	}

	internal void WriteToSQL(bool NewLocation)
	{
		ThrowNotSupportedExceptionOnUpdateFromLegacyOM();
	}

	internal bool RemoveFromSql()
	{
		ThrowNotSupportedExceptionOnUpdateFromLegacyOM();
		return false;
	}

	internal void AddOrUpdateLocationConfiguration(SearchServiceApplication searchApp, bool newLocation)
	{
		ThrowNotSupportedExceptionOnUpdateFromLegacyOM();
	}

	internal void AddLocationConfigurationOOB()
	{
		ThrowIfNotValidSecurity();
		ThrowIfRequiredFieldsNotPresentForSqlWrite();
		SqlSession sqlSession = new SqlSession(SearchApplication.SearchSettingsDatabaseConnectionString);
		_FederationDatabase = new FederationDatabase(SearchApplication);
		SqlCommand sqlCommand = null;
		try
		{
			using (sqlCommand = new SqlCommand("dbo.proc_MSS_AddLocationConfigurationOOB"))
			{
				sqlCommand.CommandType = CommandType.StoredProcedure;
				sqlCommand.Parameters.Add("@InternalName", SqlDbType.NVarChar, 60).Value = InternalName;
				sqlCommand.Parameters.Add("@DisplayName", SqlDbType.NVarChar, 60).Value = Name;
				sqlCommand.Parameters.Add("@AdminDescription", SqlDbType.NVarChar, 256).Value = AdminDescription;
				sqlCommand.Parameters.Add("@LocationType", SqlDbType.TinyInt).Value = (byte)Type;
				sqlCommand.Parameters.Add("@Author", SqlDbType.NVarChar, 60).Value = (string.IsNullOrEmpty(Author) ? Convert.DBNull : Author);
				sqlCommand.Parameters.Add("@Version", SqlDbType.NVarChar, 50).Value = Version.ToString();
				sqlCommand.Parameters.Add("@IsDeletable", SqlDbType.Bit).Value = IsDeletable;
				sqlCommand.Parameters.Add("@IsPrefixPattern", SqlDbType.Bit).Value = IsPrefixPattern;
				sqlCommand.Parameters.Add("@QueryReformatPattern", SqlDbType.NText).Value = (string.IsNullOrEmpty(QueryReformatPattern) ? Convert.DBNull : QueryReformatPattern);
				sqlCommand.Parameters.Add("@PropertySchema", SqlDbType.NText).Value = PropertySchemaXml;
				sqlCommand.Parameters.Add("@QueryRestriction", SqlDbType.NVarChar, 512).Value = (string.IsNullOrEmpty(QueryRestriction) ? Convert.DBNull : QueryRestriction);
				sqlCommand.Parameters.Add("@KindsOfResults", SqlDbType.NText).Value = (string.IsNullOrEmpty(KindsOfResults) ? Convert.DBNull : KindsOfResults);
				sqlCommand.Parameters.Add("@Languages", SqlDbType.NText).Value = ((Languages == null) ? Convert.DBNull : Languages);
				sqlCommand.Parameters.Add("@IsRestricted", SqlDbType.Bit).Value = IsRestrictedLocation;
				string text = ConvertAllowedGuidListToString(AllowedSiteCollectionGuids);
				sqlCommand.Parameters.Add("@AllowedSiteCollectionGuids", SqlDbType.NText).Value = (string.IsNullOrEmpty(text) ? Convert.DBNull : text);
				sqlCommand.Parameters.Add("@Type", SqlDbType.TinyInt).Value = (byte)AuthInfo.AuthenticationType;
				string text2 = null;
				if (AuthInfo.Data != null)
				{
					text2 = AuthInfo.Data.SerializeForSQL();
				}
				sqlCommand.Parameters.Add("@Data", SqlDbType.NText).Value = ((text2 == null) ? Convert.DBNull : text2);
				sqlCommand.Parameters.Add("@ConnectionUrlTemplate", SqlDbType.NVarChar, 2048).Value = ConnectionUrlTemplate;
				sqlCommand.Parameters.Add("@MoreUrlTemplate", SqlDbType.NVarChar, 2048).Value = MoreLinkTemplate;
				sqlCommand.Parameters.Add("@CreationDate", SqlDbType.DateTime).Value = Convert.DBNull;
				sqlCommand.Parameters["@CreationDate"].Direction = ParameterDirection.Output;
				sqlCommand.Parameters.Add("@LastModifiedDate", SqlDbType.DateTime).Value = Convert.DBNull;
				sqlCommand.Parameters["@LastModifiedDate"].Direction = ParameterDirection.Output;
				sqlCommand.Parameters.Add("@LocationDescription", SqlDbType.NText).Value = ((DescriptionXml == null) ? string.Empty : DescriptionXml);
				DescriptionXml = null;
				sqlCommand.Parameters.Add("@LocationId", SqlDbType.Int).Value = Id;
				sqlCommand.Parameters["@LocationId"].Direction = ParameterDirection.Output;
				sqlCommand.Parameters.Add("@ReturnValue", SqlDbType.Int);
				sqlCommand.Parameters["@ReturnValue"].Direction = ParameterDirection.ReturnValue;
				try
				{
					sqlSession.ExecuteNonQuery(sqlCommand);
				}
				catch (SqlException ex)
				{
					ULS.SendTraceTag(1683681u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Error while writing location configuration to the database: {0}", ex.ToString());
					if (ex.Number == 2627)
					{
						throw new DuplicateLocationException(string.Empty, ex);
					}
					throw;
				}
				if (Convert.ToInt32(sqlCommand.Parameters["@ReturnValue"].Value, CultureInfo.InvariantCulture) != 0)
				{
					ULS.SendTraceTag(1683682u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Error while writing location configuration to the database. Error Code: {0}", sqlCommand.Parameters["@ReturnValue"].Value as string);
					return;
				}
				_Id = Convert.ToInt32(sqlCommand.Parameters["@LocationId"].Value, CultureInfo.InvariantCulture);
				_CreationDate = Convert.ToDateTime(sqlCommand.Parameters["@CreationDate"].Value, CultureInfo.InvariantCulture);
				_LastModifiedDate = Convert.ToDateTime(sqlCommand.Parameters["@LastModifiedDate"].Value, CultureInfo.InvariantCulture);
			}
		}
		finally
		{
			sqlCommand?.Dispose();
		}
		if (_Visualisations != null)
		{
			foreach (string key in _Visualisations.Keys)
			{
				FederationDatabase federationDatabase = new FederationDatabase(SearchApplication);
				federationDatabase.PutLocationVisualizationOOB(Id, Visualizations[key]);
			}
		}
		_Visualisations = null;
		_IsLocationCommittedToSql = true;
	}

	private void initLocationConfiguration(SqlDataReader reader)
	{
		_Id = Convert.ToInt32(reader["Id"]);
		_Name = reader["DisplayName"] as string;
		_InternalName = reader["InternalName"] as string;
		_AdminDescription = reader["AdminDescription"] as string;
		_Type = (LocationType)Convert.ToInt32(reader["LocationType"]);
		_Author = reader["Author"] as string;
		string text = reader["Version"] as string;
		if (!string.IsNullOrEmpty(text))
		{
			_Version = new Version(text);
		}
		_IsDeletable = Convert.ToBoolean(reader["IsDeletable"]);
		_IsPrefixPattern = Convert.ToBoolean(reader["IsPrefixPattern"]);
		_QueryReformatPattern = reader["QueryReformatPattern"] as string;
		_PropertySchemaXml = reader["PropertySchema"] as string;
		_QueryRestriction = reader["QueryRestriction"] as string;
		_KindsOfResults = reader["KindsOfResults"] as string;
		_Languages = reader["Languages"] as string;
		_IsRestrictedLocation = Convert.ToBoolean(reader["IsRestricted"]);
		string allowedGuids = reader["AllowedSiteCollectionGuids"] as string;
		_AllowedSiteCollectionGuids = ConvertAllowedGuidsStringToList(allowedGuids);
		_CreationDate = Convert.ToDateTime(reader["CreationDate"]);
		_LastModifiedDate = Convert.ToDateTime(reader["LastModifiedDate"]);
		FederationAuthType type = (FederationAuthType)Convert.ToInt32(reader["Type"]);
		AuthenticationInformation authenticationInformation = new AuthenticationInformation(type);
		authenticationInformation.Data = AuthenticationData.DeserializeFromSql(reader["Data"] as string, SearchApplication);
		_AuthInfo = authenticationInformation;
		_AuthInfo.SearchApplication = SearchApplication;
		XmlDocument xDoc = RetrieveLocationXml();
		if (_Type == LocationType.Custom)
		{
			typeName = getElementString(xDoc, "LocationType", "http://schemas.microsoft.com/Search/2007/location");
		}
		_proxyUrl = getElementString(xDoc, "ProxyUrl", "http://schemas.microsoft.com/Search/2007/location");
		_IsLocationCommittedToSql = true;
	}

	private void initLocationConfiguration(XmlDocument configurationXml)
	{
		ThrowIfNotValidSecurity();
		if (configurationXml == null)
		{
			throw new ArgumentNullException("configurationXml");
		}
		_IsLocationCommittedToSql = false;
		_DescriptionXml = configurationXml.InnerXml;
		_Name = getElementString(configurationXml, "ShortName", "http://a9.com/-/spec/opensearch/1.1/");
		_InternalName = getElementString(configurationXml, "InternalName", "http://schemas.microsoft.com/Search/2007/location");
		_AdminDescription = getElementString(configurationXml, "Description", "http://a9.com/-/spec/opensearch/1.1/");
		_Languages = getElementString(configurationXml, "Language", "http://a9.com/-/spec/opensearch/1.1/");
		_CreationDate = Convert.ToDateTime(getElementString(configurationXml, "CreationDate", "http://a9.com/-/spec/opensearch/1.1/"));
		_LastModifiedDate = Convert.ToDateTime(getElementString(configurationXml, "LastModifiedDate", "http://a9.com/-/spec/opensearch/1.1/"));
		_ExpirationDate = Convert.ToDateTime(getElementString(configurationXml, "ExpirationDate", "http://schemas.microsoft.com/Search/2007/location"));
		_urls = configurationXml.GetElementsByTagName("Url", "http://a9.com/-/spec/opensearch/1.1/");
		string text = null;
		foreach (XmlElement url in _urls)
		{
			string attribute = url.GetAttribute("type");
			text = url.GetAttribute("template");
			switch (attribute)
			{
			case "application/sharepoint+xml":
				ConnectionUrlTemplate = text;
				_applicationType = attribute;
				goto end_IL_01d5;
			case "application/atom+xml":
				Type = LocationType.OpenSearch;
				ConnectionUrlTemplate = text;
				_applicationType = attribute;
				goto end_IL_01d5;
			case "application/rss+xml":
				Type = LocationType.OpenSearch;
				ConnectionUrlTemplate = text;
				_applicationType = attribute;
				goto end_IL_01d5;
			case "application/rdfrss+xml":
				Type = LocationType.OpenSearch;
				ConnectionUrlTemplate = text;
				_applicationType = attribute;
				goto end_IL_01d5;
			}
			if (_applicationType == null && !attribute.Contains("html"))
			{
				_applicationType = attribute;
				ConnectionUrlTemplate = text;
			}
			continue;
			end_IL_01d5:
			break;
		}
		text = getElementString(configurationXml, "ConnectionUrlTemplate", "http://schemas.microsoft.com/Search/2007/location");
		if (text != null)
		{
			_ConnectionUrlTemplate = text;
		}
		_MoreLinkTemplate = getElementString(configurationXml, "MoreLinkTemplate", "http://schemas.microsoft.com/Search/2007/location");
		if (_MoreLinkTemplate == null)
		{
			foreach (XmlElement url2 in _urls)
			{
				string attribute2 = url2.GetAttribute("type");
				text = url2.GetAttribute("template");
				if (attribute2.Contains("html"))
				{
					MoreLinkTemplate = text;
					break;
				}
			}
		}
		if (_MoreLinkTemplate == null)
		{
			_MoreLinkTemplate = string.Empty;
		}
		typeName = getElementString(configurationXml, "LocationType", "http://schemas.microsoft.com/Search/2007/location");
		switch (typeName)
		{
		case "LocalSharepoint":
			Type = LocationType.LocalSharepoint;
			break;
		case "OpenSearch":
			Type = LocationType.OpenSearch;
			break;
		case "FASTSearch":
			Type = LocationType.FASTSearch;
			break;
		default:
			Type = LocationType.Custom;
			break;
		case null:
			break;
		}
		if (_applicationType == "application/sharepoint+xml" && Type != LocationType.LocalSharepoint)
		{
			throw new ArgumentException(StringResourceManager.GetString(LocStringId.Federation_ConflictingSpecForLocationType));
		}
		_proxyUrl = getElementString(configurationXml, "ProxyUrl", "http://schemas.microsoft.com/Search/2007/location");
		string elementString = getElementString(configurationXml, "Version", "http://schemas.microsoft.com/Search/2007/location");
		_Version = (string.IsNullOrEmpty(elementString) ? null : new Version(elementString));
		IEnumerator enumerator3 = getElements(configurationXml, "Trigger", "http://schemas.microsoft.com/Search/2007/location").GetEnumerator();
		try
		{
			if (enumerator3.MoveNext())
			{
				XmlElement xmlElement3 = (XmlElement)enumerator3.Current;
				IsPrefixPattern = xmlElement3.GetAttribute("type") == "Prefix";
			}
		}
		finally
		{
			IDisposable disposable = enumerator3 as IDisposable;
			if (disposable != null)
			{
				disposable.Dispose();
			}
		}
		_QueryReformatPattern = getElementString(configurationXml, "Trigger", "http://schemas.microsoft.com/Search/2007/location");
		_QueryRestriction = getElementString(configurationXml, "QueryRestriction", "http://schemas.microsoft.com/Search/2007/location");
		IsRestrictedLocation = Convert.ToBoolean(getElementString(configurationXml, "IsRestricted", "http://schemas.microsoft.com/Search/2007/location"));
		string elementString2 = getElementString(configurationXml, "AllowedSiteCollectionGuids", "http://schemas.microsoft.com/Search/2007/location");
		_AllowedSiteCollectionGuids = ConvertAllowedGuidsStringToList(elementString2);
		Dictionary<string, Visualization> dictionary = new Dictionary<string, Visualization>();
		foreach (XmlElement element in getElements(configurationXml, "Visualization", "http://schemas.microsoft.com/Search/2007/location"))
		{
			Visualization value = new Visualization(element.GetAttribute("name"), element.GetElementsByTagName("Xsl")[0].InnerXml, element.GetElementsByTagName("Properties")[0].InnerText, element.GetElementsByTagName("SampleData")[0].InnerXml);
			dictionary[element.GetAttribute("name")] = value;
		}
		Visualizations = dictionary;
		AuthenticationInformation authInfo = new AuthenticationInformation((Type == LocationType.LocalSharepoint) ? FederationAuthType.LocalNTAuth : FederationAuthType.Anonymous);
		AuthInfo = authInfo;
		foreach (XmlElement element2 in getElements(configurationXml, "PropertySchema", "http://schemas.microsoft.com/Search/2007/location"))
		{
			_PropertySchemaXml = element2.OuterXml;
		}
		if (_Id > 0)
		{
			RemoveFromSql();
		}
		if (string.IsNullOrEmpty(InternalName))
		{
			InternalName = Name;
		}
	}

	private XmlElement replaceTextElement(XmlDocument xDoc, XmlElement xElem, string name, string nameSpace, string text)
	{
		XmlElement xmlElement = null;
		List<XmlElement> list = new List<XmlElement>();
		foreach (XmlElement item in xElem.GetElementsByTagName(name, nameSpace))
		{
			if (xmlElement == null && text != null)
			{
				xmlElement = item;
			}
			else
			{
				list.Add(item);
			}
		}
		foreach (XmlElement item2 in list)
		{
			xElem.RemoveChild(item2);
		}
		if (text != null)
		{
			if (xmlElement == null)
			{
				xmlElement = xDoc.CreateElement(name, nameSpace);
				xElem.AppendChild(xmlElement);
			}
			xmlElement.InnerText = text;
		}
		return xmlElement;
	}

	private XmlNodeList getElements(XmlDocument xDoc, string elementName, string nameSpace)
	{
		if (xDoc == null)
		{
			throw new ArgumentNullException("xDoc");
		}
		if (elementName == null)
		{
			throw new ArgumentNullException("elementName");
		}
		if (nameSpace == null)
		{
			throw new ArgumentNullException("nameSpace");
		}
		XmlElement xmlElement = (XmlElement)xDoc.GetElementsByTagName("OpenSearchDescription", "http://a9.com/-/spec/opensearch/1.1/")[0];
		return xmlElement.GetElementsByTagName(elementName, nameSpace);
	}

	private string getElementString(XmlDocument xDoc, string elementName, string nameSpace)
	{
		try
		{
			return getElements(xDoc, elementName, nameSpace)[0].InnerText;
		}
		catch (Exception ex)
		{
			if (!(ex is ArgumentOutOfRangeException))
			{
				ULS.SendTraceTag(1684826676u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Error getting element {0}: {1}", elementName, ex.GetType());
			}
			return null;
		}
	}

	private bool IsUniqueInternalNameValue(string InternalName)
	{
		return true;
	}

	private string ConvertAllowedGuidListToString(IList<Guid> guidList)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (guidList != null && guidList.Count > 0)
		{
			foreach (Guid guid in guidList)
			{
				stringBuilder.Append(guid.ToString());
				stringBuilder.Append(";");
			}
		}
		return stringBuilder.ToString();
	}

	private IList<Guid> ConvertAllowedGuidsStringToList(string AllowedGuids)
	{
		List<Guid> list = null;
		if (!string.IsNullOrEmpty(AllowedGuids))
		{
			string[] array = AllowedGuids.Split(new string[1] { ";" }, StringSplitOptions.RemoveEmptyEntries);
			if (array == null || array.Length <= 0)
			{
				return list;
			}
			list = new List<Guid>();
			string[] array2 = array;
			foreach (string g in array2)
			{
				try
				{
					list.Add(new Guid(g));
				}
				catch (FormatException ex)
				{
					ULS.SendTraceTag(1684826677u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Error while converting AllowedGuids string to IList: {0}", ex.ToString());
				}
				catch (ArgumentNullException ex2)
				{
					ULS.SendTraceTag(1684826678u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Error while converting AllowedGuids string to IList: {0}", ex2.ToString());
				}
				catch (OverflowException ex3)
				{
					ULS.SendTraceTag(1684826679u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Error while converting AllowedGuids string to IList: {0}", ex3.ToString());
				}
			}
		}
		return list;
	}

	private void EnsureSharepointVisualisations()
	{
		if (!_AreSharepointVisualisationsLoaded)
		{
			if (_Visualisations != null)
			{
				_AreSharepointVisualisationsLoaded = true;
			}
			else if (ReadSharepointVisualisationsFromSql())
			{
				_AreSharepointVisualisationsLoaded = true;
			}
		}
	}

	private bool ReadSharepointVisualisationsFromSql()
	{
		if (((SPPersistedObject)(object)SearchAdmin == (SPPersistedObject)null && _FederationDatabase == null) || Id == -1)
		{
			return false;
		}
		Dictionary<string, Visualization> dictionary = ((!AccessingRemoteFarm) ? _FederationDatabase.GetSharepointLocationVisualizations(Id) : SearchAdmin.GetSharepointLocationVisualizations(Id));
		_FullVisualisation = (dictionary.ContainsKey("full") ? dictionary["full"] : null);
		_SummaryVisualisation = (dictionary.ContainsKey("summary") ? dictionary["summary"] : null);
		_TopAnswerVisualisation = (dictionary.ContainsKey("topanswer") ? dictionary["topanswer"] : null);
		return true;
	}

	private void EnsureVisualisationCollection()
	{
		if (_Visualisations == null)
		{
			_Visualisations = FetchAllVisualisationsFromSql();
		}
	}

	private IDictionary<string, Visualization> FetchAllVisualisationsFromSql()
	{
		IDictionary<string, Visualization> result = new Dictionary<string, Visualization>();
		if (((SPPersistedObject)(object)SearchAdmin == (SPPersistedObject)null && _FederationDatabase == null) || Id == -1)
		{
			return result;
		}
		if (AccessingRemoteFarm)
		{
			return SearchAdmin.GetLocationVisualizations(Id);
		}
		return _FederationDatabase.GetLocationVisualisations(Id);
	}

	private void ThrowIfNotValidSecurity()
	{
		if (_IsLocationCommittedToSql)
		{
			if (!SPUtility.ValidateFormDigest())
			{
				throw new UnauthorizedAccessException();
			}
			if ((SPPersistedObject)(object)SearchApplication == (SPPersistedObject)null)
			{
				throw new UnauthorizedAccessException();
			}
			UserVerification.ThrowIfNotSearchAdmin(SearchApplication);
		}
	}

	private void ThrowIfCurrentUserNotAppPoolAccount()
	{
	}

	private bool CheckCurrentUserIsAppPoolAccount()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		SPGlobalAdmin val = new SPGlobalAdmin();
		try
		{
			IDictionary applicationPools = val.ApplicationPools;
			string name = WindowsIdentity.GetCurrent().Name;
			foreach (string key in applicationPools.Keys)
			{
				string b = applicationPools[key] as string;
				if (string.Equals(name, b, StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return false;
	}

	private void ThrowIfRequiredFieldsNotPresentForSqlWrite()
	{
		DataVerification.ThrowIfInvalidString(Name, "Name", StringRestrictions.MustNotBeNull | StringRestrictions.MustNotBeEmpty | StringRestrictions.MustNotBeTooLong, 60);
		DataVerification.ThrowIfInvalidString(InternalName, "InternalName", StringRestrictions.MustNotBeNull | StringRestrictions.MustNotBeEmpty | StringRestrictions.MustNotBeTooLong | StringRestrictions.MustAvoidRestrictedCharacters, 60);
		DataVerification.ThrowIfInvalidString(AdminDescription, "AdminDescription", StringRestrictions.MustNotBeTooLong, 256);
		DataVerification.ThrowIfInvalidString(ConnectionUrlTemplate, "ConnectionUrlTemplate", StringRestrictions.MustNotBeNull | StringRestrictions.MustNotBeTooLong, 2048);
		DataVerification.ThrowIfInvalidString(MoreLinkTemplate, "MoreLinkTemplate", StringRestrictions.MustNotBeNull | StringRestrictions.MustNotBeTooLong, 2048);
	}

	private StringCollection GetSiteCollectionUrlListFromGuids(IList<Guid> GuidList)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		if (GuidList == null || GuidList.Count <= 0)
		{
			return null;
		}
		StringCollection stringCollection = new StringCollection();
		foreach (Guid allowedSiteCollectionGuid in _AllowedSiteCollectionGuids)
		{
			SPSite val = new SPSite(allowedSiteCollectionGuid);
			try
			{
				stringCollection.Add(val.Url);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		return stringCollection;
	}

	private StringCollection GetCachedAllowedSiteCollectionUrls()
	{
		if (_AllowedSiteCollectionUrls != null && _AllowedSiteCollectionUrls.Count > 0)
		{
			return _AllowedSiteCollectionUrls;
		}
		if (_AllowedSiteCollectionGuids == null || _AllowedSiteCollectionGuids.Count <= 0)
		{
			return null;
		}
		_AllowedSiteCollectionUrls = GetSiteCollectionUrlListFromGuids(_AllowedSiteCollectionGuids);
		return _AllowedSiteCollectionUrls;
	}

	private void SetAllowedSiteCollectionGuidsFromUrls(StringCollection urlList)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		if (urlList == null || urlList.Count <= 0)
		{
			_AllowedSiteCollectionGuids = null;
			return;
		}
		IList<Guid> list = new List<Guid>();
		StringEnumerator enumerator = urlList.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				string current = enumerator.Current;
				SPSite val = new SPSite(current);
				try
				{
					list.Add(val.ID);
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
		}
		finally
		{
			if (enumerator is IDisposable disposable)
			{
				disposable.Dispose();
			}
		}
		if (list == null || list.Count <= 0)
		{
			_AllowedSiteCollectionGuids = null;
		}
		else
		{
			_AllowedSiteCollectionGuids = list;
		}
	}

	internal void ThrowIfRestrictedAccess()
	{
		if ((SPPersistedObject)null != (SPPersistedObject)(object)SearchApplication || !_IsRestrictedLocation)
		{
			return;
		}
		if (SPContext.Current == null || SPContext.Current.Site == null)
		{
			throw new UnauthorizedAccessException();
		}
		Guid guid = Guid.Empty;
		SPAdministrationWebApplication val = (((SPPersistedObject)(object)SearchApplication == (SPPersistedObject)null) ? null : SPAdministrationWebApplication.GetInstanceLocalToFarm(((SPPersistedObject)SearchApplication).Farm));
		if ((SPPersistedObject)(object)val != (SPPersistedObject)null)
		{
			SPSite val2 = ((SPWebApplication)val).Sites["/"];
			if (val2 != null)
			{
				guid = val2.ID;
			}
		}
		if (_AllowedSiteCollectionGuids != null && _AllowedSiteCollectionGuids.Count > 0)
		{
			Guid iD = SPContext.Current.Site.ID;
			if (_AllowedSiteCollectionGuids.IndexOf(iD) < 0 && (guid.Equals(Guid.Empty) || !guid.Equals(iD)))
			{
				throw new UnauthorizedAccessException();
			}
		}
	}

	internal static void ThrowNotSupportedExceptionOnUpdateFromLegacyOM()
	{
		throw new NotSupportedException(StringResourceManager.GetString(LocStringId.Federation_NotSupportedUpdateFromLegacyOM));
	}
}
