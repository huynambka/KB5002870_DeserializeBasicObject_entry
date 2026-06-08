using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Obsolete("Site inventory collection is no longer necessary for the new analytics platform.")]
[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPSiteInventoryUsageEntry : SPUsageEntry, ISerializableUsageEntry
{
	public enum SiteMetric
	{
		Template,
		Version,
		Language,
		ListTemplates
	}

	private Guid m_WebApplicationId;

	private string m_ServerUrl;

	private Guid m_SiteId;

	private string m_SiteUrl;

	private string m_SiteTemplate;

	private long m_SiteSize;

	private long m_MaxStorage;

	private Guid m_WebId;

	private string m_WebUrl;

	private Guid m_ParentWebId;

	private Dictionary<string, object> m_Properties;

	public override Type ParentType => typeof(SPSiteInventoryUsageProvider);

	public Guid WebApplicationId
	{
		get
		{
			return m_WebApplicationId;
		}
		set
		{
			m_WebApplicationId = value;
		}
	}

	public string ServerUrl
	{
		get
		{
			return m_ServerUrl;
		}
		set
		{
			m_ServerUrl = value;
		}
	}

	public Guid SiteId
	{
		get
		{
			return m_SiteId;
		}
		set
		{
			m_SiteId = value;
		}
	}

	public long MaxStorage
	{
		get
		{
			return m_MaxStorage;
		}
		set
		{
			m_MaxStorage = value;
		}
	}

	public string SiteUrl
	{
		get
		{
			return m_SiteUrl;
		}
		set
		{
			m_SiteUrl = value;
		}
	}

	public string SiteTemplate
	{
		get
		{
			return m_SiteTemplate;
		}
		set
		{
			m_SiteTemplate = value;
		}
	}

	public long SiteSize
	{
		get
		{
			return m_SiteSize;
		}
		set
		{
			m_SiteSize = value;
		}
	}

	public Guid WebId
	{
		get
		{
			return m_WebId;
		}
		set
		{
			m_WebId = value;
		}
	}

	public string WebUrl
	{
		get
		{
			return m_WebUrl;
		}
		set
		{
			m_WebUrl = value;
		}
	}

	public Guid ParentWebId
	{
		get
		{
			return m_ParentWebId;
		}
		set
		{
			m_ParentWebId = value;
		}
	}

	internal SPSiteInventoryUsageEntry()
	{
		m_Properties = new Dictionary<string, object>();
	}

	internal SPSiteInventoryUsageEntry(SPKeyValuePairSerializationInfo info)
	{
		info.TryGetValue<Guid>("WebApplicationId", out m_WebApplicationId);
		info.TryGetValue<string>("ServerUrl", out m_ServerUrl);
		info.TryGetValue<Guid>("SiteId", out m_SiteId);
		info.TryGetValue<string>("SiteUrl", out m_SiteUrl);
		info.TryGetValue<string>("SiteTemplate", out m_SiteTemplate);
		info.TryGetValue<long>("SiteSize", out m_SiteSize);
		info.TryGetValue<Guid>("WebId", out m_WebId);
		info.TryGetValue<string>("WebUrl", out m_WebUrl);
		info.TryGetValue<Guid>("ParentWebId", out m_ParentWebId);
		info.TryGetValue<long>("MaxStorage", out m_MaxStorage);
		string value = null;
		info.TryGetValue<string>("Metrics", out value);
		m_Properties = new Dictionary<string, object>();
		if (string.IsNullOrEmpty(value))
		{
			return;
		}
		using StringReader input = new StringReader(value);
		using XmlReader reader = XmlReader.Create(input);
		IEnumerable<KeyValuePair<string, object>> enumerable = SPKeyValuePairSerializer.Deserialize(reader);
		foreach (KeyValuePair<string, object> item in enumerable)
		{
			m_Properties.Add(item.Key, item.Value);
		}
	}

	public SPSiteInventoryUsageEntry(object[] value)
		: base(value)
	{
		string text = null;
		m_WebApplicationId = (Guid)value[SPUsageEntry.CommonColumnCount];
		m_ServerUrl = (string)value[SPUsageEntry.CommonColumnCount + 1];
		m_SiteId = (Guid)value[SPUsageEntry.CommonColumnCount + 2];
		m_SiteUrl = (string)value[SPUsageEntry.CommonColumnCount + 3];
		m_SiteTemplate = (string)value[SPUsageEntry.CommonColumnCount + 4];
		m_SiteSize = (long)value[SPUsageEntry.CommonColumnCount + 5];
		m_WebId = (Guid)value[SPUsageEntry.CommonColumnCount + 6];
		m_WebUrl = (string)value[SPUsageEntry.CommonColumnCount + 7];
		m_ParentWebId = (Guid)value[SPUsageEntry.CommonColumnCount + 8];
		text = (string)value[SPUsageEntry.CommonColumnCount + 9];
		m_MaxStorage = (long)value[SPUsageEntry.CommonColumnCount + 10];
		m_Properties = new Dictionary<string, object>();
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		using StringReader input = new StringReader(text);
		using XmlReader reader = XmlReader.Create(input);
		IEnumerable<KeyValuePair<string, object>> enumerable = SPKeyValuePairSerializer.Deserialize(reader);
		foreach (KeyValuePair<string, object> item in enumerable)
		{
			m_Properties.Add(item.Key, item.Value);
		}
	}

	public object GetMetric(SiteMetric metric)
	{
		object value = null;
		m_Properties.TryGetValue(metric.ToString(), out value);
		return value;
	}

	public void SetMetric(SiteMetric metric, object value)
	{
		m_Properties[metric.ToString()] = value;
	}

	void ISerializableUsageEntry.GetObjectData(SPKeyValuePairSerializationInfo info)
	{
		info.AddValue("WebApplicationId", m_WebApplicationId);
		info.AddValue("ServerUrl", m_ServerUrl);
		info.AddValue("SiteId", m_SiteId);
		info.AddValue("SiteUrl", m_SiteUrl);
		info.AddValue("SiteTemplate", m_SiteTemplate);
		info.AddValue("SiteSize", m_SiteSize);
		info.AddValue("WebId", m_WebId);
		info.AddValue("WebUrl", m_WebUrl);
		info.AddValue("ParentWebId", m_ParentWebId);
		info.AddValue("MaxStorage", m_MaxStorage);
		StringBuilder stringBuilder = new StringBuilder();
		using (XmlWriter writer = XmlWriter.Create(stringBuilder))
		{
			SPKeyValuePairSerializer.Serialize(writer, m_Properties);
		}
		info.AddValue("Metrics", stringBuilder.ToString());
	}
}
