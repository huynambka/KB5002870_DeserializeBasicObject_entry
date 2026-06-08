using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class CrawledProperty
{
	internal int crawledPropertyId;

	internal string categoryName;

	internal Guid propset;

	internal string name;

	internal bool isNameEnum;

	internal int schemaId;

	internal bool isMappedToContents;

	private Schema schema;

	private bool isChanged;

	private bool isBacked;

	public string Name
	{
		get
		{
			ThrowIfNotBacked();
			return name;
		}
	}

	public string CategoryName
	{
		get
		{
			ThrowIfNotBacked();
			return categoryName;
		}
	}

	public Guid Propset
	{
		get
		{
			ThrowIfNotBacked();
			return propset;
		}
	}

	public bool IsMappedToContents
	{
		get
		{
			ThrowIfNotBacked();
			return isMappedToContents;
		}
		set
		{
			ThrowIfNotBacked();
			if (value != isMappedToContents)
			{
				isChanged = true;
				isMappedToContents = value;
			}
		}
	}

	public bool IsNameEnum
	{
		get
		{
			ThrowIfNotBacked();
			return isNameEnum;
		}
	}

	public int SchemaId
	{
		get
		{
			ThrowIfNotBacked();
			return schemaId;
		}
	}

	[Obsolete]
	public int VariantType
	{
		get
		{
			ThrowIfNotBacked();
			return 0;
		}
	}

	internal ISchemaDatabase Database => schema.Database;

	internal Schema Parent => schema;

	public override string ToString()
	{
		return crawledPropertyId.ToString();
	}

	public void Update()
	{
		schema.SecurityCheck(SearchObjectRight.Manage);
		SecurityCheckForTenant();
		ThrowIfNotBacked();
		if (isChanged)
		{
			Database.UpdateCrawledProperty(this);
			isChanged = false;
		}
	}

	[Obsolete("Use Query API for this purpose")]
	public IEnumerable GetSamples(int sampleCount)
	{
		return new List<string>();
	}

	public IEnumerable GetMappedManagedProperties()
	{
		schema.SecurityCheck(SearchObjectRight.Read);
		return Database.GetMappingsForCrawledProperty(schema, this);
	}

	internal CrawledProperty(Schema schema, string name, bool isNameEnum, int schemaId, string categoryName, Guid propset)
	{
		this.schema = schema;
		this.name = name;
		this.propset = propset;
		this.isNameEnum = isNameEnum;
		this.schemaId = schemaId;
		this.categoryName = categoryName;
		isMappedToContents = true;
	}

	internal void MarkAsBacked()
	{
		isBacked = true;
	}

	private void SecurityCheckForTenant()
	{
		if (!schema.IsSchema(schemaId))
		{
			ULS.SendTraceTag(1340641u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Not allowed to update crawled property");
			throw new UnauthorizedAccessException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.NotAllowedToUpdateCrawledProperty_FormatMessage), new object[1] { name }));
		}
	}

	private void ThrowIfNotBacked()
	{
		if (!isBacked)
		{
			ULS.SendTraceTag(1684878189u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Using deleted object");
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.ObjectDeletedException_FormatMessage), new object[2]
			{
				StringResourceManager.GetString(LocStringId.CrawledProperty_Name),
				name
			}));
		}
	}
}
