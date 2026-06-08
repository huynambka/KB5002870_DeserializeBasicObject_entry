using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class Category
{
	internal string name;

	internal string newName;

	private int crawledPropertyCount = -1;

	internal bool discoverNewProperties;

	internal bool mapToContents;

	internal bool fullTextQueriable;

	internal bool retrievable;

	internal bool queryable;

	internal bool multipleValues;

	internal bool scoped;

	internal bool matchExistingManagedProperty;

	internal int maxIndexedStringLength;

	internal int maxNonIndexedStringLength;

	internal string matchIgnorePrefix;

	internal string matchIgnoreSuffix;

	internal List<Guid> propsets;

	private Schema schema;

	private bool isPopulated;

	private bool isChanged;

	private bool isBacked;

	public string Name
	{
		get
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			return newName;
		}
		set
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			if (!DataVerification.IsValidString(value, StringRestrictions.MustNotBeNull | StringRestrictions.MustNotBeEmpty | StringRestrictions.MustNotBeTooLong, Schema.MaxCharactersInName, out var message))
			{
				message = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.ObjectInvalidName_FormatMessage), new object[3]
				{
					StringResourceManager.GetString(LocStringId.Category_Name),
					value,
					message
				});
				ULS.SendTraceTag(2115798u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "{0}", message);
				throw new InvalidNameException(message);
			}
			if (value != newName)
			{
				isChanged = true;
				newName = value;
			}
		}
	}

	public int CrawledPropertyCount => 0;

	private int CrawledPropertyCountInternal
	{
		get
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			if (crawledPropertyCount < 0)
			{
				crawledPropertyCount = Database.GetCrawledPropertyCount(propsets, schema);
			}
			return crawledPropertyCount;
		}
	}

	public bool Queryable
	{
		get
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			return queryable;
		}
		set
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			if (value != queryable)
			{
				isChanged = true;
				queryable = value;
			}
		}
	}

	public bool Scoped
	{
		get
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			return scoped;
		}
		set
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			if (value != scoped)
			{
				isChanged = true;
				scoped = value;
			}
		}
	}

	public bool MatchExistingManagedProperty
	{
		get
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			return matchExistingManagedProperty;
		}
		set
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			if (value != matchExistingManagedProperty)
			{
				isChanged = true;
				matchExistingManagedProperty = value;
			}
		}
	}

	public string MatchIgnorePrefix
	{
		get
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			return matchIgnorePrefix;
		}
		set
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			if (value != matchIgnorePrefix)
			{
				isChanged = true;
				matchIgnorePrefix = value;
			}
		}
	}

	public string MatchIgnoreSuffix
	{
		get
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			return matchIgnoreSuffix;
		}
		set
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			if (value != matchIgnoreSuffix)
			{
				isChanged = true;
				matchIgnoreSuffix = value;
			}
		}
	}

	public int MaxIndexedStringLength
	{
		get
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			return maxIndexedStringLength;
		}
		set
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			if (value != maxIndexedStringLength)
			{
				isChanged = true;
				maxIndexedStringLength = value;
			}
		}
	}

	public int MaxNonIndexedStringLength
	{
		get
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			return maxNonIndexedStringLength;
		}
		set
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			if (value != maxNonIndexedStringLength)
			{
				isChanged = true;
				maxNonIndexedStringLength = value;
			}
		}
	}

	public bool MultipleValues
	{
		get
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			return multipleValues;
		}
		set
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			if (value != multipleValues)
			{
				isChanged = true;
				multipleValues = value;
			}
		}
	}

	public bool AutoCreateNewManagedProperties
	{
		get
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			if (!fullTextQueriable && !retrievable)
			{
				return queryable;
			}
			return true;
		}
		set
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			if (value != fullTextQueriable || value != retrievable || value != queryable)
			{
				isChanged = true;
				fullTextQueriable = value;
				retrievable = value;
				queryable = value;
				if (retrievable && maxIndexedStringLength == 0 && maxNonIndexedStringLength == 0)
				{
					maxNonIndexedStringLength = 4000;
				}
			}
		}
	}

	public bool FullTextQueriable
	{
		get
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			return fullTextQueriable;
		}
		set
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			if (value != fullTextQueriable)
			{
				isChanged = true;
				fullTextQueriable = value;
			}
		}
	}

	public bool Retrievable
	{
		get
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			return retrievable;
		}
		set
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			if (value != retrievable)
			{
				isChanged = true;
				retrievable = value;
				if (retrievable && maxIndexedStringLength == 0 && maxNonIndexedStringLength == 0)
				{
					maxNonIndexedStringLength = 4000;
				}
			}
		}
	}

	public bool DiscoverNewProperties
	{
		get
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			return discoverNewProperties;
		}
		set
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			if (value != discoverNewProperties)
			{
				isChanged = true;
				discoverNewProperties = value;
			}
		}
	}

	public bool MapToContents
	{
		get
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			return mapToContents;
		}
		set
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			if (value != mapToContents)
			{
				isChanged = true;
				mapToContents = value;
			}
		}
	}

	internal ISchemaDatabase Database => schema.Database;

	internal Schema Parent => schema;

	public bool Contains(Guid propset)
	{
		ThrowIfNotBacked();
		EnsurePopulated();
		return propsets.Contains(propset);
	}

	public IEnumerable QueryCrawledProperties(string filter, int maxProperties, Guid lastPropset, string lastPropertyName, bool forwardDirection)
	{
		schema.SecurityCheck(SearchObjectRight.Read);
		return Database.QueryCrawledProperties(schema, name, filter, maxProperties, lastPropset, lastPropertyName, forwardDirection);
	}

	[Obsolete("VariantType is no longer supported. Use GetCrawledProperty(Guid,string) instead.")]
	public CrawledProperty GetCrawledProperty(Guid propset, string propertyName, int variantType)
	{
		return GetCrawledProperty(propset, propertyName);
	}

	public CrawledProperty GetCrawledProperty(Guid propset, string propertyName)
	{
		schema.SecurityCheck(SearchObjectRight.Read);
		return GetCrawledPropertyInternal(propset, propertyName);
	}

	internal CrawledProperty GetCrawledPropertyInternal(Guid propset, string propertyName)
	{
		if (!propsets.Contains(propset))
		{
			string text = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.PropsetGuidNotContainedInCategory), new object[2] { propset, name });
			ULS.SendTraceTag(1684878181u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, text);
			throw new ObjectNotFoundException(text);
		}
		return Database.GetCrawledProperty(schema, propset, propertyName);
	}

	public IEnumerable<CrawledProperty> GetAllCrawledProperties()
	{
		schema.SecurityCheck(SearchObjectRight.Read);
		return Database.GetAllCrawledProperties(schema, name);
	}

	public IEnumerable GetUnmappedCrawledProperties()
	{
		schema.SecurityCheck(SearchObjectRight.Read);
		return Database.GetUnmappedCrawledProperties(schema, name);
	}

	[Obsolete("VariantType is no longer supported. Use GetCrawledProperty(string,bool,Guid) instead.")]
	public CrawledProperty CreateCrawledProperty(string propertyName, bool isNameEnum, Guid propset, int variantType)
	{
		return CreateCrawledProperty(propertyName, isNameEnum, propset);
	}

	public CrawledProperty CreateCrawledProperty(string propertyName, bool isNameEnum, Guid propset)
	{
		schema.SecurityCheck(SearchObjectRight.Manage);
		return CreateCrawledPropertyInternal(propertyName, isNameEnum, propset);
	}

	internal CrawledProperty CreateCrawledPropertyInternal(string propertyName, bool isNameEnum, Guid propset)
	{
		if (!DataVerification.IsValidString(propertyName, StringRestrictions.MustNotBeNull | StringRestrictions.MustNotBeEmpty | StringRestrictions.MustNotBeTooLong | StringRestrictions.MustNotContainControlCharacters, Schema.MaxCharactersInCrawledPropName, out var message))
		{
			message = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.ObjectInvalidName_FormatMessage), new object[3]
			{
				StringResourceManager.GetString(LocStringId.CrawledProperty_Name),
				propertyName,
				message
			});
			ULS.SendTraceTag(2115799u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Crawled property name has invalid format");
			throw new InvalidNameException(message);
		}
		if (!propsets.Contains(propset))
		{
			message = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.PropsetGuidNotContainedInCategory), new object[2] { propset, name });
			ULS.SendTraceTag(1684878182u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, message);
			throw new CouldNotModifySchemaException(message);
		}
		if (isNameEnum && !int.TryParse(propertyName, out var _))
		{
			message = StringResourceManager.GetString(LocStringId.CrawledPropertyWithIsEnumMustBeNumber);
			ULS.SendTraceTag(1340640u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, message);
			throw new InvalidNameException(message);
		}
		CrawledProperty crawledProperty = new CrawledProperty(schema, propertyName, isNameEnum, schema.GetSchemaIdForWrite(), name, propset);
		crawledProperty.isMappedToContents = mapToContents;
		Database.AddCrawledProperty(crawledProperty);
		crawledProperty.MarkAsBacked();
		return crawledProperty;
	}

	[Obsolete("VariantType is no longer supported. Use CreateOrGetCrawledProperty(string,bool,Guid) instead.")]
	public CrawledProperty CreateOrGetCrawledProperty(string propertyName, bool isNameEnum, Guid propset, int variantType)
	{
		return CreateOrGetCrawledProperty(propertyName, isNameEnum, propset);
	}

	public CrawledProperty CreateOrGetCrawledProperty(string propertyName, bool isNameEnum, Guid propset)
	{
		CrawledProperty crawledProperty = null;
		try
		{
			crawledProperty = GetCrawledProperty(propset, propertyName);
		}
		catch (ObjectNotFoundException)
		{
			ULS.SendTraceTag(1684878183u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Property set {0} or crawled property not found", propset.ToString());
		}
		catch (DatabaseException)
		{
			ULS.SendTraceTag(1684878185u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "SqlError getting property");
		}
		if (crawledProperty == null)
		{
			crawledProperty = CreateCrawledProperty(propertyName, isNameEnum, propset);
		}
		if (crawledProperty != null && !crawledProperty.IsMappedToContents)
		{
			crawledProperty.IsMappedToContents = true;
			crawledProperty.Update();
		}
		return crawledProperty;
	}

	public void Delete()
	{
		SecurityCheckForCentralAdmin();
		ThrowIfNotBacked();
		Database.DeleteUnmappedCrawledProperties(this);
		if (CrawledPropertyCountInternal > 0)
		{
			throw new CouldNotModifySchemaException(StringResourceManager.GetString(LocStringId.Category_Error_CouldNotDeleteNotEmpty_Text));
		}
		Database.DropCategory(this);
		isBacked = false;
		schema.AllCategories.Remove(this);
	}

	public void Update()
	{
		SecurityCheckForCentralAdmin();
		ThrowIfNotBacked();
		if (isChanged)
		{
			Database.UpdateCategory(this);
			name = newName;
			isChanged = false;
		}
	}

	public void DeleteUnmappedProperties()
	{
		SecurityCheckForCentralAdmin();
		ThrowIfNotBacked();
		if (!schema.IsSchemaWithoutModifications)
		{
			Database.DeleteUnmappedCrawledProperties(this);
		}
	}

	internal Category(Schema schema, string name, Guid propset)
	{
		this.schema = schema;
		this.name = name;
		newName = name;
		propsets = new List<Guid>();
		propsets.Add(propset);
		isPopulated = true;
	}

	internal void MarkAsBacked()
	{
		isBacked = true;
	}

	internal void AddPropset(Guid propset)
	{
		propsets.Add(propset);
	}

	internal IEnumerator GetPropsets()
	{
		return propsets.GetEnumerator();
	}

	internal IEnumerable<Guid> Propsets()
	{
		return propsets;
	}

	private void SecurityCheckForCentralAdmin()
	{
		UserVerification.ThrowIfNotSearchAdmin(schema.SearchApplication);
		if (!Parent.IsCentralAdmin)
		{
			throw new UnauthorizedAccessException(StringResourceManager.GetString(LocStringId.SecurityCheckForCentralAdmin_Exception));
		}
	}

	private void ThrowIfNotBacked()
	{
		if (!isBacked)
		{
			ULS.SendTraceTag(1684878186u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Using deleted object {0}", name);
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.ObjectDeletedException_FormatMessage), new object[2]
			{
				StringResourceManager.GetString(LocStringId.Category_Name),
				name
			}));
		}
	}

	private void EnsurePopulated()
	{
		if (!isPopulated)
		{
			Populate();
		}
	}

	private void Populate()
	{
		isPopulated = true;
	}
}
