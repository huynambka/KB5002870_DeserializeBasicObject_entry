using System;
using System.Collections.Generic;
using Microsoft.Office.Access.Server.Data;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Server.Query;

internal sealed class MetaDataCache
{
	private Dictionary<string, IObjectMetaData> m_metadata = new Dictionary<string, IObjectMetaData>(StringComparer.OrdinalIgnoreCase);

	private ISchemaProvider m_schema;

	internal IObjectMetaData this[string objectName, AccessServerObjectType objectType]
	{
		get
		{
			IObjectMetaData value = null;
			if (!m_metadata.TryGetValue(objectName, out value))
			{
				ULS.PerfmonIncrement(PCID.As14QpMetaDataCacheMissRatio, 1L);
				ULS.PerfmonEvent(PCID.As14QpMetaDataCacheMissesPerSecond);
				value = m_schema.GetMetaData(objectName, objectType);
				if (value == null)
				{
					value = null;
				}
				else
				{
					m_metadata.Add(objectName, value);
				}
			}
			else
			{
				ULS.PerfmonIncrement(PCID.As14QpMetaDataCacheHitsRatio, 1L);
				ULS.PerfmonEvent(PCID.As14QpMetaDataCacheHitsPerSecond);
			}
			ULS.PerfmonIncrement(PCID.As14QpMetaDataCacheHitsRatioBase, 1L);
			ULS.PerfmonIncrement(PCID.As14QpMetaDataCacheMissRatioBase, 1L);
			return value;
		}
	}

	internal IObjectMetaData this[string listName] => this[listName, AccessServerObjectType.Unknown];

	internal MetaDataCache(ISchemaProvider schema)
	{
		ULS.ShipAssertTag(1852535668u, ULSCat.msoulscat_ACCSRV14_Query, null != schema, "MetaDataCache.MetaDataCache: SCHEMA argument should be valid.");
		m_schema = schema;
	}

	internal SchemaField FindFieldByDisplayName(string listName, string fieldDisplayName)
	{
		return FindField(listName, fieldDisplayName, useSPInternalName: false);
	}

	internal SchemaField FindFieldBySPInternalName(string listName, string fieldSPInternalName)
	{
		return FindField(listName, fieldSPInternalName, useSPInternalName: true);
	}

	private SchemaField FindField(string listName, string fieldName, bool useSPInternalName)
	{
		if (listName == null)
		{
			foreach (IObjectMetaData value in m_metadata.Values)
			{
				SchemaField schemaField = ((!useSPInternalName) ? value.Fields.FindByDisplayName(fieldName) : value.Fields.FindBySPInternalName(fieldName));
				if (schemaField != null)
				{
					return schemaField;
				}
			}
			return null;
		}
		IObjectMetaData objectMetaData = this[listName, AccessServerObjectType.Unknown];
		if (objectMetaData == null)
		{
			return null;
		}
		if (useSPInternalName)
		{
			return objectMetaData.Fields.FindBySPInternalName(fieldName);
		}
		return objectMetaData.Fields.FindByDisplayName(fieldName);
	}
}
