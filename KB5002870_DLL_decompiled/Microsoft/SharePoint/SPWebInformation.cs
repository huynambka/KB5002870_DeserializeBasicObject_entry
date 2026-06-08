using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "WebInformation", ServerTypeId = "{f847686b-8e42-401c-88e4-b5ed4261a788}", SampleUrl = "{apiroot}/web/webinfos({webid})")]
internal class SPWebInformation
{
	private DateTime m_created;

	private string m_description;

	private Guid m_id;

	private uint m_language;

	private DateTime m_lastItemModifiedDate;

	private DateTime m_lastItemUserModifiedDate;

	private string m_title;

	private int m_webTemplateId;

	private string m_serverRelativeUrl;

	private string m_webTemplate;

	private short m_configuration;

	[ClientCallable]
	public DateTime Created => m_created;

	[ClientCallable]
	public string Description => m_description;

	[ClientCallable]
	public Guid Id => m_id;

	[ClientCallableProperty(RESTfulPropertyType = typeof(int))]
	public uint Language => m_language;

	[ClientCallable]
	public string Title => m_title;

	[ClientCallable]
	public int WebTemplateId => m_webTemplateId;

	[ClientCallable]
	public DateTime LastItemModifiedDate => m_lastItemModifiedDate;

	[ClientCallable]
	public DateTime LastItemUserModifiedDate => m_lastItemUserModifiedDate;

	[ClientCallable]
	public string ServerRelativeUrl => m_serverRelativeUrl;

	[ClientCallable]
	public string WebTemplate => m_webTemplate;

	[ClientCallable]
	public short Configuration => m_configuration;

	public SPWebInformation(DateTime created, string description, Guid id, uint language, DateTime lastItemModifiedDate, string title, int webTemplateId, string serverRelativeUrl, string webTemplate, short configuration, DateTime? lastItemUserModifiedDate = null)
	{
		m_created = created;
		m_description = description;
		m_id = id;
		m_language = language;
		m_lastItemModifiedDate = lastItemModifiedDate;
		m_title = title;
		m_webTemplateId = WebTemplateId;
		m_serverRelativeUrl = serverRelativeUrl;
		m_webTemplate = webTemplate;
		m_configuration = configuration;
		m_lastItemUserModifiedDate = lastItemUserModifiedDate ?? lastItemModifiedDate;
	}
}
