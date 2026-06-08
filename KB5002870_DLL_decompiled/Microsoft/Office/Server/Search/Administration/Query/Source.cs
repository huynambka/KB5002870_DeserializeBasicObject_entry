using System;
using System.IO;
using System.Xml.Linq;
using Microsoft.Office.Server.Search.Query.Rules;

namespace Microsoft.Office.Server.Search.Administration.Query;

public sealed class Source : ISource
{
	internal const string LocalSharePointSourceGuid = "8413CD39-2156-4E00-B54D-11EFD9ABDB89";

	internal const string LocalPeopleSourceGuid = "B09A7990-05EA-4AF9-81EF-EDFAB16C4E31";

	internal const string BestBetSourceGuid = "88279E87-6B55-4CD7-99A3-2CC5CC2E4924";

	internal const string LocalSharePointVideoSourceGuid = "78B793CE-7956-4669-AA3B-451FC5DEFEBF";

	internal const string AcronymDefinitionSourceGuid = "50fe6aad-274f-4f99-a5f4-5ed05999db7c";

	internal const string PersonalFavoritesSourceGuid = "CD0B4EA8-749C-4bcb-9C27-3CD8355BB774";

	private SourceRecord _source;

	internal static readonly string LocalSharePointSourceName = SearchAdminUtils.GetSanitizedStringForSql(StringResourceManager.GetString(LocStringId.Search_Federation_Source_LocalSharePoint));

	internal static readonly string LocalPeopleSourceName = SearchAdminUtils.GetSanitizedStringForSql(StringResourceManager.GetString(LocStringId.Search_Federation_Source_LocalPeople));

	internal static readonly string BestBetSourceName = SearchAdminUtils.GetSanitizedStringForSql(StringResourceManager.GetString(LocStringId.Search_Federation_Source_BestBet));

	internal static readonly string LocalSharePointVideoSourceName = SearchAdminUtils.GetSanitizedStringForSql(StringResourceManager.GetString(LocStringId.Search_Federation_Source_LocalVideo));

	internal static readonly string AcronymDefinitionSourceName = SearchAdminUtils.GetSanitizedStringForSql(StringResourceManager.GetString(LocStringId.Search_Federation_Source_AcronymDefinition));

	internal static readonly string PersonalFavoritesSourceName = SearchAdminUtils.GetSanitizedStringForSql(StringResourceManager.GetString(LocStringId.Search_Federation_Source_PersonalFavorites));

	internal static readonly string LocalSharePointReportsAndDataSourceGuid = "203FBA36-2763-4060-9931-911AC8C0583B";

	internal static readonly string LocalSharePointReportsAndDataSourceName = SearchAdminUtils.GetSanitizedStringForSql(StringResourceManager.GetString(LocStringId.Search_Federation_Source_LocalReportsAndData));

	internal static readonly string RecentlyChangedItemsSourceGuid = "BA63BBAE-FA9C-42C0-B027-9A878F16557C";

	internal static readonly string RecentlyChangedItemsSourceName = SearchAdminUtils.GetSanitizedStringForSql(StringResourceManager.GetString(LocStringId.Search_Source_RecentlyChangedItems));

	internal static readonly string ItemsMatchingATagSourceGuid = "E1327B9C-2B8C-4B23-99C9-3730CB29C3F7";

	internal static readonly string ItemsMatchingATagSourceName = SearchAdminUtils.GetSanitizedStringForSql(StringResourceManager.GetString(LocStringId.Search_Source_Items_Matching_A_Tag));

	internal static readonly string ItemsMatchingAContentTypeSourceGuid = "5DC9F503-801E-4CED-8A2C-5D1237132419";

	internal static readonly string ItemsMatchingAContentTypeSourceName = SearchAdminUtils.GetSanitizedStringForSql(StringResourceManager.GetString(LocStringId.Search_Source_Items_Matching_A_Content_Type));

	internal static readonly string ItemsRelatedToCurrentUserSourceGuid = "48FEC42E-4A92-48CE-8363-C2703A40E67D";

	internal static readonly string ItemsRelatedToCurrentUserSourceName = SearchAdminUtils.GetSanitizedStringForSql(StringResourceManager.GetString(LocStringId.Search_Source_Items_Related_To_Current_User));

	internal static readonly string RecommendedItemsSourceGuid = "EC675252-14FA-4FBE-84DD-8D098ED74181";

	internal static readonly string RecommendedItemsSourceName = SearchAdminUtils.GetSanitizedStringForSql(StringResourceManager.GetString(LocStringId.Search_Source_Recommended_Items));

	internal static readonly string ItemsWithSameKeywordSourceGuid = "5C069288-1D17-454A-8AC6-9C642A065F48";

	internal static readonly string ItemsWithSameKeywordSourceName = SearchAdminUtils.GetSanitizedStringForSql(StringResourceManager.GetString(LocStringId.Search_Source_Items_With_Same_Keyword));

	internal static readonly string PopularItemsSourceGuid = "97C71DB1-58CE-4891-8B64-585BC2326C12";

	internal static readonly string PopularItemsSourceName = SearchAdminUtils.GetSanitizedStringForSql(StringResourceManager.GetString(LocStringId.Search_Source_Popular));

	internal static readonly string VideosSourceGuid = "F343424C-5514-445D-A3C2-E54710B02CE2";

	internal static readonly string VideosSourceName = SearchAdminUtils.GetSanitizedStringForSql(StringResourceManager.GetString(LocStringId.Search_Source_Videos));

	internal static readonly string PicturesSourceGuid = "38403C8C-3975-41A8-826E-717F2D41568A";

	internal static readonly string PicturesSourceName = SearchAdminUtils.GetSanitizedStringForSql(StringResourceManager.GetString(LocStringId.Search_Source_Pictures));

	internal static readonly string PagesSourceGuid = "5E34578E-4D08-4EDC-8BF3-002ACF3CDBCC";

	internal static readonly string PagesSourceName = SearchAdminUtils.GetSanitizedStringForSql(StringResourceManager.GetString(LocStringId.Search_Source_Pages));

	internal static readonly string DocumentsSourceGuid = "E7EC8CEE-DED8-43C9-BEB5-436B54B31E84";

	internal static readonly string DocumentsSourceName = SearchAdminUtils.GetSanitizedStringForSql(StringResourceManager.GetString(LocStringId.Search_Source_Documents));

	internal static readonly string WikiSourceGuid = "9479BF85-E257-4318-B5A8-81A180F5FAA1";

	internal static readonly string WikiSourceName = SearchAdminUtils.GetSanitizedStringForSql(StringResourceManager.GetString(LocStringId.Search_Source_Wiki));

	internal static readonly string ConversationsSourceGuid = "459dd1b7-216f-4386-9709-287d5d22f568";

	internal static readonly string ConversationsSourceName = SearchAdminUtils.GetSanitizedStringForSql(StringResourceManager.GetString(LocStringId.Search_Source_Conversations));

	internal static readonly string GraphSourceGuid = "02329DFC-758E-4532-9C60-492FA63D4C45";

	internal static readonly Guid GraphSourceId = new Guid(GraphSourceGuid);

	internal static readonly string GraphSourceName = SearchAdminUtils.GetSanitizedStringForSql(StringResourceManager.GetString(LocStringId.Search_Source_Graph));

	internal static readonly string PropertyRetrievalSourceGuid = "93B3A2B7-2D47-4CD8-86F9-6A63E61FCE3D";

	internal static readonly Guid PropertyRetrievalId = new Guid(PropertyRetrievalSourceGuid);

	internal static readonly int DefaultConnectionTimeout = 15000;

	internal static readonly int DefaultMaximumResponseLength = int.MaxValue;

	internal static readonly int DefaultResponseLength = 64;

	internal static readonly int DefaultIndexOffset = 0;

	internal static readonly Guid LocalPeopleSourceId = new Guid("B09A7990-05EA-4AF9-81EF-EDFAB16C4E31");

	internal static readonly Guid LocalSharePointSourceId = new Guid("8413CD39-2156-4E00-B54D-11EFD9ABDB89");

	public Guid Id => _source.Id;

	public bool Active => _source.Active;

	public bool HasPermissionToReadAuthInfo => _source.HasPermissionToReadAuthInfo;

	public AuthenticationInformation AuthInfo
	{
		get
		{
			_source.ThrowIfNotPermittedToAccessAuthInfo();
			return _source.AuthInfo;
		}
		set
		{
			_source.ThrowIfNotPermittedToAccessAuthInfo();
			_source.AuthInfo = value;
		}
	}

	public bool BuiltIn => _source.BuiltIn;

	public int ConnectionTimeout
	{
		get
		{
			return _source.ConnectionTimeout;
		}
		set
		{
			SetConnectionTimeout(value);
		}
	}

	public string ConnectionUrlTemplate
	{
		get
		{
			return _source.ConnectionUrlTemplate;
		}
		set
		{
			_source.ConnectionUrlTemplate = value;
		}
	}

	public DateTime CreatedDate => _source.CreatedDate;

	public string Description
	{
		get
		{
			return _source.Description;
		}
		set
		{
			SetDescription(value);
		}
	}

	public int IndexOffset
	{
		get
		{
			return _source.IndexOffset;
		}
		set
		{
			SetIndexOffset(value);
		}
	}

	public DateTime LastModifiedDate => _source.LastModifiedDate;

	public int MaximumResponseLength
	{
		get
		{
			return _source.MaximumResponseLength;
		}
		set
		{
			SetMaximumResponseLength(value);
		}
	}

	public string Name
	{
		get
		{
			return _source.Name;
		}
		set
		{
			SetName(value);
		}
	}

	public SearchObjectOwner Owner => _source.Owner;

	public Guid ProviderId
	{
		get
		{
			return _source.ProviderId;
		}
		set
		{
			_source.ProviderId = value;
		}
	}

	public QueryTransform QueryTransform => _source.QueryTransform;

	private FederationManager _manager { get; set; }

	internal static int DescriptionMaxLength => SourceRecord.Members.Description.MaxLength;

	internal static int NameMaxLength => SourceRecord.Members.Name.MaxLength;

	public void Commit()
	{
		if (_manager == null)
		{
			throw new InvalidOperationException("Cannot commit a source that is not associated to a FederationManager!");
		}
		_manager.CommitSource(_source);
	}

	public void Activate()
	{
		if (_manager == null)
		{
			throw new InvalidOperationException("Cannot activate a source that is not associated to a FederationManager!");
		}
		_manager.UpdateResultSourceActiveValue(_source, active: true);
	}

	public void Deactivate()
	{
		if (_manager == null)
		{
			throw new InvalidOperationException("Cannot deactivate a source that is not associated to a FederationManager!");
		}
		_manager.UpdateResultSourceActiveValue(_source, active: false);
	}

	public bool CanEdit()
	{
		if (_manager == null)
		{
			return false;
		}
		return _manager.EnsureCanEdit(this, throwException: false);
	}

	public QueryTransform CreateQueryTransform(QueryTransformProperties overrideProperties, string queryTemplate)
	{
		if (!string.IsNullOrWhiteSpace(queryTemplate))
		{
			_source.QueryTransform = new QueryTransform(overrideProperties, queryTemplate);
			_source.QueryTransform.ParentType = QueryTransformParentType.Source;
			_source.QueryTransform.ParentId = Id;
		}
		else
		{
			_source.QueryTransform = null;
		}
		return _source.QueryTransform;
	}

	public QueryTransform CreateQueryTransform(string queryTemplate)
	{
		return CreateQueryTransform(null, queryTemplate);
	}

	internal void ExportForUI(Stream stream)
	{
		ExportForUI().Save(stream);
	}

	internal XDocument ExportForUI()
	{
		if (string.IsNullOrEmpty(Name))
		{
			throw new InvalidOperationException("Can not export a source without a name.");
		}
		XElement xElement = new XElement(SourceXmlConstants.Root, SourceXmlConstants.DefaultAttribute);
		xElement.Add(new XElement(SourceXmlConstants.OpenSearch.ShortName, Name));
		if (!string.IsNullOrEmpty(Description))
		{
			xElement.Add(new XElement(SourceXmlConstants.OpenSearch.Description, Description));
		}
		return new XDocument(SourceXmlConstants.Declaration, xElement);
	}

	public void ImportFromFederatedLocation(string filePath)
	{
		if (string.IsNullOrWhiteSpace(filePath))
		{
			throw new ArgumentNullException("filePath");
		}
		ImportFromFederatedLocation(XDocument.Load(filePath));
	}

	public void ImportFromFederatedLocation(Stream stream)
	{
		if (stream == null)
		{
			throw new ArgumentNullException("stream");
		}
		ImportFromFederatedLocation(XDocument.Load(stream));
	}

	private void ImportFromFederatedLocation(XDocument document)
	{
		if (document == null)
		{
			throw new ArgumentNullException("document");
		}
		XElement root = document.Root;
		ThrowIfRootIsInvalid(root);
		string name = ReadName(root);
		string text = ReadElement(root, SourceXmlConstants.OpenSearch.Description);
		Guid guid = ReadProviderId(root);
		int indexOffset;
		string connectionUrlTemplate = ReadConnectionUrlTemplateAndIndexOffset(root, guid, out indexOffset);
		Name = name;
		if (text != null)
		{
			Description = text;
		}
		ProviderId = guid;
		if (guid == SearchProvider.OpenSearchProviderGuid)
		{
			ConnectionUrlTemplate = connectionUrlTemplate;
			IndexOffset = indexOffset;
		}
	}

	private static void ThrowIfRootIsInvalid(XElement root)
	{
		if (root == null)
		{
			throw new InvalidOperationException("Unable to import due to null root.", new ArgumentNullException("root"));
		}
		if (root.Name != SourceXmlConstants.OpenSearch.OpenSearchDescription)
		{
			throw new InvalidOperationException($"Unable to import since found invalid root name: [Found: {root.Name}], [Expected: {SourceXmlConstants.OpenSearch.OpenSearchDescription}]");
		}
	}

	private static string ReadName(XElement root)
	{
		string text = ReadElement(root, LocationXmlConstants.InternalName);
		if (string.IsNullOrWhiteSpace(text))
		{
			text = ReadElement(root, SourceXmlConstants.OpenSearch.LongName);
			if (string.IsNullOrWhiteSpace(text))
			{
				text = ReadElement(root, SourceXmlConstants.OpenSearch.ShortName);
				if (string.IsNullOrWhiteSpace(text))
				{
					throw new InvalidOperationException($"Unable to import since found null or empty value for all {SourceXmlConstants.OpenSearch.ShortName}, {SourceXmlConstants.OpenSearch.LongName}, and {LocationXmlConstants.InternalName}.");
				}
			}
		}
		return text;
	}

	private static Guid ReadProviderId(XElement root)
	{
		XElement xElement = root.Element(LocationXmlConstants.LocationType);
		if (xElement != null)
		{
			if (!Enum.TryParse<LocationType>(xElement.Value, ignoreCase: true, out var result))
			{
				throw new InvalidOperationException($"Unable to import since found invalid location type: [Found: {xElement.Value}], [Expected: {LocationType.LocalSharepoint} or {LocationType.OpenSearch}]");
			}
			switch (result)
			{
			case LocationType.LocalSharepoint:
			{
				string value = ReadElement(root, LocationXmlConstants.QueryRestriction);
				if ("scope:\"People\"".Equals(value, StringComparison.OrdinalIgnoreCase))
				{
					return SearchProvider.LocalPeopleProviderGuid;
				}
				return SearchProvider.LocalSharePointProviderGuid;
			}
			case LocationType.OpenSearch:
				return SearchProvider.OpenSearchProviderGuid;
			default:
				throw new InvalidOperationException($"Unable to import since found invalid location type: [Found: {xElement.Value}], [Expected: {LocationType.LocalSharepoint} or {LocationType.OpenSearch}]");
			}
		}
		return SearchProvider.OpenSearchProviderGuid;
	}

	private static string ReadConnectionUrlTemplateAndIndexOffset(XElement root, Guid providerId, out int indexOffset)
	{
		indexOffset = DefaultIndexOffset;
		string text = null;
		if (providerId == SearchProvider.OpenSearchProviderGuid)
		{
			text = ReadElement(root, LocationXmlConstants.ConnectionUrlTemplate);
			if (string.IsNullOrWhiteSpace(text))
			{
				foreach (XElement item2 in root.Elements(SourceXmlConstants.OpenSearch.Url))
				{
					string item = ReadAttribute(item2, SourceXmlConstants.OpenSearch.UrlAttributes.Type);
					if (!SourceXmlConstants.OpenSearch.UrlAttributes.ApplicationTypes.Contains(item))
					{
						continue;
					}
					text = ReadAttribute(item2, SourceXmlConstants.OpenSearch.UrlAttributes.Template);
					if (!string.IsNullOrWhiteSpace(text))
					{
						if (!int.TryParse(ReadAttribute(item2, SourceXmlConstants.OpenSearch.UrlAttributes.IndexOffset), out indexOffset))
						{
							indexOffset = DefaultIndexOffset;
						}
						break;
					}
				}
			}
			if (string.IsNullOrWhiteSpace(text))
			{
				throw new InvalidOperationException($"Unable to import since found null or empty value for both {SourceXmlConstants.OpenSearch.Url}#{SourceXmlConstants.OpenSearch.UrlAttributes.Template} and {LocationXmlConstants.ConnectionUrlTemplate}.");
			}
		}
		return text;
	}

	private static string ReadElement(XElement parent, XName name)
	{
		return parent.Element(name)?.Value;
	}

	private static string ReadAttribute(XElement parent, XName name)
	{
		return parent.Attribute(name)?.Value;
	}

	internal Source(FederationManager manager, SourceRecord source)
	{
		if (manager == null)
		{
			throw new ArgumentNullException("manager");
		}
		if (source == null)
		{
			throw new ArgumentNullException("source");
		}
		_manager = manager;
		_source = source;
	}

	private void SetDescription(string Description)
	{
		SourceRecord.Members.Description.Validate(Description);
		_source.Description = Description;
	}

	private void SetName(string Name)
	{
		string text = ((Name != null) ? Name.Trim() : Name);
		SourceRecord.Members.Name.Validate(text);
		_source.Name = text;
	}

	private void SetConnectionTimeout(int ConnectionTimeout)
	{
		if (ConnectionTimeout <= 0)
		{
			throw new ArgumentOutOfRangeException("ConnectionTimeout", ConnectionTimeout, "ConnectionTimeout must be a positive integer.");
		}
		_source.ConnectionTimeout = ConnectionTimeout;
	}

	private void SetMaximumResponseLength(int MaximumResponseLength)
	{
		if (MaximumResponseLength == 0 || MaximumResponseLength < -1)
		{
			throw new ArgumentOutOfRangeException("MaximumResponseLength", MaximumResponseLength, "MaximumResponseLength must be -1 or a positive integer.");
		}
		_source.MaximumResponseLength = MaximumResponseLength;
	}

	private void SetIndexOffset(int IndexOffset)
	{
		if (IndexOffset < 0)
		{
			throw new ArgumentOutOfRangeException("IndexOffset", IndexOffset, "IndexOffset must be 0 or a positive integer.");
		}
		_source.IndexOffset = IndexOffset;
	}

	internal void SetQueryTransform(QueryTransform queryTransform)
	{
		_source.QueryTransform = queryTransform;
	}

	internal SourceRecord GetSourceRecord()
	{
		return _source;
	}
}
