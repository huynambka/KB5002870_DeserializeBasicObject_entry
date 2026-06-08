using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "ListCreationInformation", ServerTypeId = "{e247b7fc-095e-4ea4-a4c9-c5d373723d8c}", ValueObject = true)]
internal class SPListCreationInformation
{
	private string m_title;

	private string m_description;

	private string m_url;

	private Guid m_featureId;

	private int m_templateType;

	private int m_docTemplateType;

	private string m_customSchemaXml;

	private SPListTemplate.QuickLaunchOptions m_quickLaunchOption;

	private IDictionary<string, string> m_datasrc;

	[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 255)]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallable]
	public string Title
	{
		get
		{
			return m_title;
		}
		set
		{
			m_title = value;
		}
	}

	[ClientCallable]
	public string Description
	{
		get
		{
			return m_description;
		}
		set
		{
			m_description = value;
		}
	}

	[ClientCallable]
	[PoundPercentUnsafe(ID = "2cb1206a-d63a-45d9-8926-b4334ef89bc5", AlternateNotImplemented = true)]
	public string Url
	{
		get
		{
			return m_url;
		}
		set
		{
			m_url = value;
		}
	}

	[ClientCallable]
	public Guid TemplateFeatureId
	{
		get
		{
			return m_featureId;
		}
		set
		{
			m_featureId = value;
		}
	}

	[ClientCallable]
	public int TemplateType
	{
		get
		{
			return m_templateType;
		}
		set
		{
			m_templateType = value;
		}
	}

	[ClientCallable]
	public int DocumentTemplateType
	{
		get
		{
			return m_docTemplateType;
		}
		set
		{
			m_docTemplateType = value;
		}
	}

	[ClientCallable]
	public string CustomSchemaXml
	{
		get
		{
			return m_customSchemaXml;
		}
		set
		{
			m_customSchemaXml = value;
		}
	}

	[ClientCallable]
	public SPListTemplate.QuickLaunchOptions QuickLaunchOption
	{
		get
		{
			return m_quickLaunchOption;
		}
		set
		{
			m_quickLaunchOption = value;
		}
	}

	[ClientCallableConstraint(FixedId = "ExternalDataSourceProperties", Type = ClientCallableConstraintType.Custom, Value = "It MUST be either null or a CSOM dictionary. If a dictionary is specified, it MUST have LobSystemInstance, EntityNamespace, Entity and SpecificFinder properties and their values.")]
	[ClientCallable]
	public IDictionary<string, string> DataSourceProperties
	{
		get
		{
			return m_datasrc;
		}
		set
		{
			m_datasrc = value;
		}
	}

	[ClientCallable]
	public SPListTemplate ListTemplate { get; set; }
}
