using System;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
[XmlSchemaProvider("CreateRepositoryLocationSchema")]
public class RepositoryLocation : IXmlSerializable, IEquatable<RepositoryLocation>, IComparable<RepositoryLocation>, IDiffable
{
	private const string attrNameItemUrlValue = "itemUrlValue";

	private const string attrNameItemUrl = "ItemUrl";

	private const string attrNameItemType = "ItemType";

	private const string attrNameItemGuid = "ItemGuid";

	private const string attrNameSPSiteCollection = "SpSiteCollectionGuid";

	private const string attrNameSPSite = "SpSiteGuid";

	private const string attrNameSPList = "SpListGuid";

	private const string regExItemId = "/(\\d+)_\\.\\d{3}$";

	private string itemUrl = string.Empty;

	private FirstClassObjectType itemType;

	private Guid itemGuid = Guid.Empty;

	private Guid spSiteCollectionId = Guid.Empty;

	private Guid spSiteId = Guid.Empty;

	private Guid spListId = Guid.Empty;

	private Guid hashGuid;

	public string ItemUrl => itemUrl;

	public FirstClassObjectType ItemType => itemType;

	public Guid ItemGuid => itemGuid;

	public Guid SPSiteCollectionId => spSiteCollectionId;

	public Guid SPSiteId => spSiteId;

	public Guid SPListId => spListId;

	public Guid TempFcoGuid
	{
		get
		{
			if (FirstClassObjectType.TempReportView != ItemType)
			{
				return Guid.Empty;
			}
			return ItemGuid;
		}
	}

	public Guid HashGuid
	{
		get
		{
			if (Guid.Empty == hashGuid)
			{
				byte[] bytes = new UTF8Encoding().GetBytes(ToString());
				byte[] array = new MD5CryptoServiceProvider().ComputeHash(bytes);
				if (array != null)
				{
					hashGuid = new Guid(array);
				}
			}
			return hashGuid;
		}
	}

	public static FirstClassObjectType GetFirstClassObjectType(FCOContentType fcoContentType)
	{
		return fcoContentType switch
		{
			FCOContentType.PpsDashboard => FirstClassObjectType.Dashboard, 
			FCOContentType.PpsScorecard => FirstClassObjectType.Scorecard, 
			FCOContentType.PpsKpi => FirstClassObjectType.Kpi, 
			FCOContentType.PpsReportView => FirstClassObjectType.ReportView, 
			FCOContentType.PpsIndicator => FirstClassObjectType.Indicator, 
			FCOContentType.PpsDataSource => FirstClassObjectType.DataSource, 
			FCOContentType.PpsFilter => FirstClassObjectType.Filter, 
			_ => FirstClassObjectType.None, 
		};
	}

	public RepositoryLocation()
	{
		itemUrl = string.Empty;
	}

	public RepositoryLocation(string itemUrl)
	{
		InitUrl(itemUrl);
	}

	private void InitUrl(string url)
	{
		if (!string.IsNullOrEmpty(url))
		{
			itemUrl = Helper.FixUpUrl(url);
		}
	}

	public RepositoryLocation(string itemUrl, FirstClassObjectType type, Guid itemId, Guid siteCollectionId, Guid siteId, Guid listId)
	{
		InitUrl(itemUrl);
		itemType = type;
		itemGuid = itemId;
		spSiteCollectionId = siteCollectionId;
		spSiteId = siteId;
		spListId = listId;
	}

	public RepositoryLocation(string listUrl, int index)
	{
		if (!string.IsNullOrEmpty(listUrl))
		{
			string text = Helper.FixUpUrl(listUrl);
			string text2 = string.Format(CultureInfo.CurrentCulture, Constants.SPItemIdFormat, new object[1] { index });
			itemUrl = string.Format(CultureInfo.CurrentCulture, "{0}/{1}", new object[2] { text, text2 });
		}
	}

	public RepositoryLocation(Guid tempFcoGuid)
	{
		itemType = FirstClassObjectType.TempReportView;
		itemGuid = tempFcoGuid;
	}

	public override bool Equals(object obj)
	{
		RepositoryLocation other = obj as RepositoryLocation;
		if (obj == null)
		{
			return false;
		}
		return Equals(other);
	}

	public override int GetHashCode()
	{
		return ToString().GetHashCode();
	}

	public override string ToString()
	{
		if (!IsTempFco())
		{
			return ItemUrl;
		}
		return ItemGuid.ToString("B");
	}

	public static RepositoryLocation CreateFromString(string locationStr)
	{
		RepositoryLocation repositoryLocation;
		if (string.IsNullOrEmpty(locationStr))
		{
			repositoryLocation = new RepositoryLocation();
		}
		else if (locationStr.StartsWith("{", StringComparison.Ordinal) && locationStr.EndsWith("}", StringComparison.Ordinal))
		{
			try
			{
				repositoryLocation = new RepositoryLocation(new Guid(locationStr));
			}
			catch (FormatException)
			{
				repositoryLocation = new RepositoryLocation();
			}
			catch (OverflowException)
			{
				repositoryLocation = new RepositoryLocation();
			}
			catch (ArgumentNullException)
			{
				repositoryLocation = new RepositoryLocation();
			}
		}
		else
		{
			repositoryLocation = new RepositoryLocation(locationStr);
		}
		repositoryLocation.Validate();
		return repositoryLocation;
	}

	public string ToUriString()
	{
		return Uri.EscapeDataString(ToString());
	}

	public static RepositoryLocation CreateFromUriString(string str)
	{
		return CreateFromString(Uri.UnescapeDataString(str));
	}

	public static RepositoryLocation Empty()
	{
		return new RepositoryLocation();
	}

	public bool IsEmpty()
	{
		if (string.IsNullOrEmpty(ItemUrl))
		{
			return Guid.Empty == ItemGuid;
		}
		return false;
	}

	public static bool IsNullOrEmpty(RepositoryLocation location)
	{
		return location?.IsEmpty() ?? true;
	}

	public bool IsFixedValuesDataSource()
	{
		return ItemUrl.Equals(Constants.FixedValuesDataSourceLocationKey, StringComparison.OrdinalIgnoreCase);
	}

	public bool IsBuiltInIndicator()
	{
		return ItemUrl.StartsWith("/PPSBUILTININDICATOR", StringComparison.OrdinalIgnoreCase);
	}

	public bool IsValid()
	{
		if (string.IsNullOrEmpty(ItemUrl))
		{
			return IsTempFco();
		}
		return true;
	}

	public bool IsTempFco()
	{
		if (FirstClassObjectType.TempReportView == ItemType)
		{
			return Guid.Empty != ItemGuid;
		}
		return false;
	}

	public void Validate()
	{
		if (IsEmpty())
		{
			throw new BpmException(ClientResources.GetString("SPItemLocationInvalid"), ErrorCode.RepositoryLocationEmpty);
		}
		if (!IsTempFco())
		{
			if (ItemUrl.Length > Constants.UriLength)
			{
				throw new BpmException(ClientResources.GetString("SPRepositoryLocationUrlLength"), ErrorCode.RepositoryLocationUrlLength);
			}
			if (!Uri.TryCreate(ItemUrl, UriKind.Relative, out var _))
			{
				throw new BpmException(string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("SPNeedRelativeUrl"), new object[1] { ItemUrl }), ErrorCode.RepositoryLocationAbsoluteUrl);
			}
		}
	}

	public string GetListUrl()
	{
		if (string.IsNullOrEmpty(ItemUrl))
		{
			return string.Empty;
		}
		if (ItemUrl.EndsWith(Constants.DatasourceFileExt, StringComparison.Ordinal) || Regex.IsMatch(ItemUrl, "/(\\d+)_\\.\\d{3}$"))
		{
			return ItemUrl.Substring(0, ItemUrl.LastIndexOf("/", StringComparison.Ordinal));
		}
		return ItemUrl;
	}

	public int GetItemId()
	{
		int result = -1;
		if (string.IsNullOrEmpty(ItemUrl))
		{
			return -1;
		}
		Match match = Regex.Match(ItemUrl, "/(\\d+)_\\.\\d{3}$");
		if (2 == match.Groups.Count && 1 == match.Groups[1].Captures.Count)
		{
			string s = match.Groups[1].Captures[0].ToString();
			int.TryParse(s, out result);
		}
		return result;
	}

	public XmlSchema GetSchema()
	{
		return null;
	}

	public void ReadXml(XmlReader reader)
	{
		if (reader == null)
		{
			throw new ArgumentNullException("reader");
		}
		itemUrl = reader.GetAttribute("ItemUrl") ?? reader.GetAttribute("itemUrlValue");
		itemType = readXmlFirstClassObjectType(reader, "ItemType");
		itemGuid = readXmlGuid(reader, "ItemGuid");
		spSiteCollectionId = readXmlGuid(reader, "SpSiteCollectionGuid");
		spSiteId = readXmlGuid(reader, "SpSiteGuid");
		spListId = readXmlGuid(reader, "SpListGuid");
		reader.Skip();
	}

	private static FirstClassObjectType readXmlFirstClassObjectType(XmlReader reader, string elementName)
	{
		try
		{
			string attribute = reader.GetAttribute(elementName);
			return (attribute != null) ? ((FirstClassObjectType)Enum.Parse(typeof(FirstClassObjectType), attribute)) : FirstClassObjectType.None;
		}
		catch
		{
			return FirstClassObjectType.None;
		}
	}

	private static Guid readXmlGuid(XmlReader reader, string elementName)
	{
		try
		{
			string attribute = reader.GetAttribute(elementName);
			return (attribute == null) ? Guid.Empty : new Guid(attribute);
		}
		catch
		{
			return Guid.Empty;
		}
	}

	public void WriteXml(XmlWriter writer)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		writer.WriteAttributeString("ItemUrl", ItemUrl);
		if (ItemType != FirstClassObjectType.None)
		{
			writer.WriteAttributeString("ItemType", ItemType.ToString());
		}
		if (ItemGuid != Guid.Empty)
		{
			writer.WriteAttributeString("ItemGuid", ItemGuid.ToString("D"));
		}
		if (SPSiteCollectionId != Guid.Empty)
		{
			writer.WriteAttributeString("SpSiteCollectionGuid", SPSiteCollectionId.ToString("D"));
		}
		if (SPSiteId != Guid.Empty)
		{
			writer.WriteAttributeString("SpSiteGuid", SPSiteId.ToString("D"));
		}
		if (SPListId != Guid.Empty)
		{
			writer.WriteAttributeString("SpListGuid", SPListId.ToString("D"));
		}
	}

	public static XmlQualifiedName CreateRepositoryLocationSchema(XmlSchemaSet schemaSet)
	{
		if (schemaSet == null)
		{
			throw new ArgumentNullException("schemaSet");
		}
		XmlSchema xmlSchema = new XmlSchema();
		xmlSchema.TargetNamespace = "https://www.microsoft.com/performancepoint/scorecards";
		XmlSchema xmlSchema2 = xmlSchema;
		XmlSchemaSimpleType xmlSchemaSimpleType = new XmlSchemaSimpleType();
		XmlSchemaSimpleTypeRestriction xmlSchemaSimpleTypeRestriction = new XmlSchemaSimpleTypeRestriction();
		xmlSchemaSimpleTypeRestriction.BaseTypeName = new XmlQualifiedName("string", "http://www.w3.org/2001/XMLSchema");
		XmlSchemaPatternFacet xmlSchemaPatternFacet = new XmlSchemaPatternFacet();
		xmlSchemaPatternFacet.Value = "[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12}";
		xmlSchemaSimpleTypeRestriction.Facets.Add(xmlSchemaPatternFacet);
		xmlSchemaSimpleType.Content = xmlSchemaSimpleTypeRestriction;
		XmlSchemas xmlSchemas = new XmlSchemas();
		XmlReflectionImporter xmlReflectionImporter = new XmlReflectionImporter();
		XmlTypeMapping xmlTypeMapping = xmlReflectionImporter.ImportTypeMapping(typeof(FirstClassObjectType), "https://www.microsoft.com/performancepoint/scorecards");
		XmlSchemaExporter xmlSchemaExporter = new XmlSchemaExporter(xmlSchemas);
		xmlSchemaExporter.ExportTypeMapping(xmlTypeMapping);
		foreach (XmlSchema item in xmlSchemas)
		{
			if (item.TargetNamespace == xmlSchema2.TargetNamespace)
			{
				foreach (XmlSchemaObject item2 in item.Items)
				{
					xmlSchema2.Items.Add(item2);
				}
			}
			else
			{
				schemaSet.Add(item);
			}
		}
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		xmlSchemaComplexType.Name = "RepositoryLocation";
		XmlSchemaComplexType xmlSchemaComplexType2 = xmlSchemaComplexType;
		XmlSchemaAttribute xmlSchemaAttribute = new XmlSchemaAttribute();
		xmlSchemaAttribute.Name = "ItemUrl";
		XmlSchemaAttribute xmlSchemaAttribute2 = xmlSchemaAttribute;
		xmlSchemaAttribute2.Use = XmlSchemaUse.Required;
		xmlSchemaAttribute2.SchemaTypeName = new XmlQualifiedName("string", "http://www.w3.org/2001/XMLSchema");
		xmlSchemaComplexType2.Attributes.Add(xmlSchemaAttribute2);
		XmlSchemaAttribute xmlSchemaAttribute3 = new XmlSchemaAttribute();
		xmlSchemaAttribute3.Name = "ItemType";
		XmlSchemaAttribute xmlSchemaAttribute4 = xmlSchemaAttribute3;
		xmlSchemaAttribute4.Use = XmlSchemaUse.Optional;
		xmlSchemaAttribute4.SchemaTypeName = new XmlQualifiedName("FirstClassObjectType", "https://www.microsoft.com/performancepoint/scorecards");
		xmlSchemaAttribute4.DefaultValue = FirstClassObjectType.None.ToString();
		xmlSchemaComplexType2.Attributes.Add(xmlSchemaAttribute4);
		XmlSchemaAttribute xmlSchemaAttribute5 = new XmlSchemaAttribute();
		xmlSchemaAttribute5.Name = "ItemGuid";
		XmlSchemaAttribute xmlSchemaAttribute6 = xmlSchemaAttribute5;
		xmlSchemaAttribute6.Use = XmlSchemaUse.Optional;
		xmlSchemaAttribute6.DefaultValue = Guid.Empty.ToString("D");
		xmlSchemaAttribute6.SchemaType = xmlSchemaSimpleType;
		xmlSchemaComplexType2.Attributes.Add(xmlSchemaAttribute6);
		XmlSchemaAttribute xmlSchemaAttribute7 = new XmlSchemaAttribute();
		xmlSchemaAttribute7.Name = "SpSiteCollectionGuid";
		XmlSchemaAttribute xmlSchemaAttribute8 = xmlSchemaAttribute7;
		xmlSchemaAttribute8.Use = XmlSchemaUse.Optional;
		xmlSchemaAttribute8.DefaultValue = Guid.Empty.ToString("D");
		xmlSchemaAttribute8.SchemaType = xmlSchemaSimpleType;
		xmlSchemaComplexType2.Attributes.Add(xmlSchemaAttribute8);
		XmlSchemaAttribute xmlSchemaAttribute9 = new XmlSchemaAttribute();
		xmlSchemaAttribute9.Name = "SpSiteGuid";
		XmlSchemaAttribute xmlSchemaAttribute10 = xmlSchemaAttribute9;
		xmlSchemaAttribute10.Use = XmlSchemaUse.Optional;
		xmlSchemaAttribute10.DefaultValue = Guid.Empty.ToString("D");
		xmlSchemaAttribute10.SchemaType = xmlSchemaSimpleType;
		xmlSchemaComplexType2.Attributes.Add(xmlSchemaAttribute10);
		XmlSchemaAttribute xmlSchemaAttribute11 = new XmlSchemaAttribute();
		xmlSchemaAttribute11.Name = "SpListGuid";
		XmlSchemaAttribute xmlSchemaAttribute12 = xmlSchemaAttribute11;
		xmlSchemaAttribute12.Use = XmlSchemaUse.Optional;
		xmlSchemaAttribute12.DefaultValue = Guid.Empty.ToString("D");
		xmlSchemaAttribute12.SchemaType = xmlSchemaSimpleType;
		xmlSchemaComplexType2.Attributes.Add(xmlSchemaAttribute12);
		xmlSchema2.Items.Add(xmlSchemaComplexType2);
		schemaSet.Add(xmlSchema2);
		return xmlSchemaComplexType2.QualifiedName;
	}

	public bool Equals(RepositoryLocation other)
	{
		if (other != null && other.ItemUrl.Equals(ItemUrl, StringComparison.OrdinalIgnoreCase) && other.ItemType == ItemType)
		{
			return other.ItemGuid.Equals(ItemGuid);
		}
		return false;
	}

	public int CompareTo(RepositoryLocation other)
	{
		if (other == null)
		{
			return 1;
		}
		if (IsTempFco() && other.IsTempFco())
		{
			return ItemGuid.CompareTo(other.ItemGuid);
		}
		if (IsTempFco() || other.IsTempFco())
		{
			return 1;
		}
		return string.Compare(ItemUrl, other.ItemUrl, StringComparison.Ordinal);
	}

	public RepositoryLocation Clone()
	{
		if (IsTempFco())
		{
			return new RepositoryLocation(ItemGuid);
		}
		return new RepositoryLocation(ItemUrl, ItemType, ItemGuid, SPSiteCollectionId, SPSiteId, SPListId);
	}

	public virtual DiffCollection Diff(object oldValue)
	{
		if (!(oldValue is RepositoryLocation repositoryLocation))
		{
			throw new NotSupportedException();
		}
		DiffCollection diffCollection = new DiffCollection();
		Helper.CheckDiff(diffCollection, ClientResources.GetString("RepositoryLocation_ItemUrl"), ItemUrl, repositoryLocation.ItemUrl);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("RepositoryLocation_ItemType"), ItemType, repositoryLocation.ItemType);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("RepositoryLocation_ItemGuid"), ItemGuid, repositoryLocation.ItemGuid);
		return diffCollection;
	}
}
