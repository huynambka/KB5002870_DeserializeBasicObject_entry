using System;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices.StsomWrappers;

internal class SPListItemVersionWrapper : ISPListItemVersionWrapper, ISPFieldWrapperValueSource
{
	private SPListItemVersion m_spListItemVersion;

	private SPListItemVersionCollection m_spListItemVersionCollection;

	private SPUser m_lastModifiedBy;

	public int VersionId => m_spListItemVersion.VersionId;

	public string VersionLabel => m_spListItemVersion.VersionLabel;

	public SPFileLevel Level => m_spListItemVersion.Level;

	public DateTime LastModifiedDateTime => m_spListItemVersion.Created;

	public ISPUserWrapper LastModifiedBy
	{
		get
		{
			if (m_lastModifiedBy == null)
			{
				return null;
			}
			return new SPUserWrapper(m_lastModifiedBy);
		}
	}

	public ISPListItemWrapper ListItem => new SPListItemWrapper(m_spListItemVersion.ListItem);

	public bool IsCurrent => m_spListItemVersion.IsCurrentVersion;

	public SPListItemVersionWrapper(SPListItemVersion spListItemVersion, SPListItemVersionCollection spListItemVersionCollection)
	{
		if (spListItemVersion == null)
		{
			throw new ArgumentNullException("spListItemVersion");
		}
		if (spListItemVersionCollection == null)
		{
			throw new ArgumentNullException("spListItemVersionCollection");
		}
		m_spListItemVersion = spListItemVersion;
		m_spListItemVersionCollection = spListItemVersionCollection;
		m_lastModifiedBy = spListItemVersion.CreatedBy.User;
	}

	public void Restore()
	{
		m_spListItemVersionCollection.RestoreByID(VersionId);
	}

	public void Delete()
	{
		m_spListItemVersion.Delete();
	}

	public object GetFieldValue(string fieldName)
	{
		if (fieldName == null)
		{
			throw new ArgumentNullException("fieldName");
		}
		return m_spListItemVersion.GetValue(fieldName);
	}

	public object GetFieldValue(ISPFieldWrapper spFieldWrapper)
	{
		if (spFieldWrapper == null)
		{
			throw new ArgumentNullException("spFieldWrapper");
		}
		if (!(spFieldWrapper is SPFieldWrapper sPFieldWrapper))
		{
			throw new InvalidOperationException("Wrapper contract violation");
		}
		object value = m_spListItemVersion.GetValue(sPFieldWrapper.InternalName);
		return SPFieldWrapperValueSourceHelper.NormalizeFieldValue(sPFieldWrapper, value);
	}

	public void Update(NamedClientValueCollection requestValues)
	{
		throw new NotImplementedException();
	}
}
