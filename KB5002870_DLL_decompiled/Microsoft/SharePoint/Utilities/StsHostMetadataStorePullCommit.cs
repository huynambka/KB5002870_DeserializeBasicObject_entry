using System;
using System.Collections;
using System.Collections.Generic;
using Cobalt;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities;

internal class StsHostMetadataStorePullCommit : HostMetadataStore
{
	private class UpdateImpl : Update
	{
		private readonly StsHostMetadataStorePullCommit m_parent;

		public UpdateImpl(StsHostMetadataStorePullCommit parent)
		{
			m_parent = parent;
		}

		public override void Set(string key, PropertyValue value)
		{
			try
			{
				Hashtable hashtable = SPUtility.HashtableFromArray(m_parent.SaveBinaryParamsWithProperties.Properties);
				hashtable[CobaltMetadataKeyPrefix + key] = value.SerializeToXmlText();
				m_parent.SaveBinaryParamsWithProperties.Properties = SPUtility.ArrayFromHashtable(hashtable);
			}
			catch (InvalidOperationException)
			{
				ULS.SendTraceTag(17364429u, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Unexpected, "Failed to write property to property bag (atom was too large)");
			}
		}

		public override void Remove(string key)
		{
			Hashtable hashtable = SPUtility.HashtableFromArray(m_parent.SaveBinaryParamsWithProperties.Properties);
			hashtable[CobaltMetadataKeyPrefix + key] = null;
			m_parent.SaveBinaryParamsWithProperties.Properties = SPUtility.ArrayFromHashtable(hashtable);
		}

		public override void Abort()
		{
		}

		protected override void OnCommit()
		{
		}
	}

	private SPFile m_spFile;

	public static string CobaltMetadataKeyPrefix = "vti_cobalt_";

	public SPFileSaveBinaryParameters SaveBinaryParamsWithProperties { get; set; }

	public override string UniqueIdForCurrentUser
	{
		get
		{
			if (m_spFile == null || m_spFile.Web == null || m_spFile.Web.CurrentUser == null)
			{
				return "Unknown User";
			}
			return m_spFile.Web.CurrentUser.LoginName;
		}
	}

	public StsHostMetadataStorePullCommit(SPFile spFile, SPFileSaveBinaryParameters saveBinaryParams)
	{
		m_spFile = spFile;
		SaveBinaryParamsWithProperties = saveBinaryParams;
	}

	public override void ExecuteQuery(IEnumerable<Query> queries)
	{
		foreach (Query query in queries)
		{
			if (query is KeyQuery)
			{
				KeyQuery keyQuery = query as KeyQuery;
				object property = m_spFile.GetProperty(CobaltMetadataKeyPrefix + keyQuery.Key);
				keyQuery.Value = ((property != null) ? new Property(keyQuery.Key, PropertyValue.FromObject(property)) : null);
				break;
			}
			if (!(query is FullQuery))
			{
				continue;
			}
			FullQuery fullQuery = query as FullQuery;
			List<KeyValuePair<string, Property>> list = new List<KeyValuePair<string, Property>>();
			foreach (string key in m_spFile.Properties.Keys)
			{
				if (key.StartsWith(CobaltMetadataKeyPrefix))
				{
					PropertyValue propertyValue = PropertyValue.FromObject(m_spFile.GetProperty(key), nullIfNotCompatible: true);
					if (propertyValue != null)
					{
						string text2 = key.Substring(CobaltMetadataKeyPrefix.Length);
						list.Add(new KeyValuePair<string, Property>(text2, new Property(text2, propertyValue)));
					}
				}
			}
			fullQuery.Results = list;
		}
	}

	public override Update CreateUpdate()
	{
		if (SaveBinaryParamsWithProperties == null)
		{
			throw new InvalidOperationException("Can't update StsHostMetadataStorePullCommit without a valid hashtable");
		}
		return new UpdateImpl(this);
	}
}
