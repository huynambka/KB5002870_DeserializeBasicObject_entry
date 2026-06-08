using System;

namespace Microsoft.SharePoint.Deployment;

internal abstract class DeploymentLookupField
{
	private Guid m_webId;

	private Guid m_sourceLookupListId;

	private string m_fieldInternalName;

	private bool m_isFixed;

	internal Guid WebId
	{
		get
		{
			return m_webId;
		}
		set
		{
			m_webId = value;
		}
	}

	internal Guid LookupListId
	{
		get
		{
			return m_sourceLookupListId;
		}
		set
		{
			m_sourceLookupListId = value;
		}
	}

	internal string FieldName
	{
		get
		{
			return m_fieldInternalName;
		}
		set
		{
			m_fieldInternalName = value;
		}
	}

	internal bool IsFixed
	{
		get
		{
			return m_isFixed;
		}
		set
		{
			m_isFixed = value;
		}
	}

	internal DeploymentLookupField(Guid webId, Guid sourceLookupListId, string fieldInternalName)
	{
		WebId = webId;
		LookupListId = sourceLookupListId;
		FieldName = fieldInternalName;
	}
}
