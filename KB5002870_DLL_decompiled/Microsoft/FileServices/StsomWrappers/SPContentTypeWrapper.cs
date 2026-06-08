using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint;

namespace Microsoft.FileServices.StsomWrappers;

internal class SPContentTypeWrapper : ISPContentTypeWrapper
{
	private readonly SPContentType m_contentType;

	public string Description
	{
		get
		{
			return m_contentType.Description;
		}
		set
		{
			m_contentType.Description = value;
		}
	}

	public IEnumerable<ISPFieldLinkWrapper> FieldLinks => from x in ((IEnumerable)m_contentType.FieldLinks).OfType<SPFieldLink>()
		select new SPFieldLinkWrapper(x);

	public string Group
	{
		get
		{
			return m_contentType.Group;
		}
		set
		{
			m_contentType.Group = value;
		}
	}

	public bool Hidden
	{
		get
		{
			return m_contentType.Hidden;
		}
		set
		{
			m_contentType.Hidden = value;
		}
	}

	public string Id => ((object)m_contentType.Id/*cast due to .constrained prefix*/).ToString();

	public ISPWebWrapper InheritedFromWeb
	{
		get
		{
			ISPWebWrapper result = null;
			if (m_contentType.List == null)
			{
				SPWeb web = m_contentType.Collection.Web;
				if (web != null && web.ServerRelativePath != m_contentType.ScopePath)
				{
					result = new SPWebWrapper(m_contentType.Web);
				}
			}
			return result;
		}
	}

	public string Name
	{
		get
		{
			return m_contentType.Name;
		}
		set
		{
			m_contentType.Name = value;
		}
	}

	public ISPContentTypeWrapper Parent => new SPContentTypeWrapper(m_contentType.Parent);

	public bool ReadOnly
	{
		get
		{
			return m_contentType.ReadOnly;
		}
		set
		{
			m_contentType.Sealed = value;
		}
	}

	public bool Sealed
	{
		get
		{
			return m_contentType.Sealed;
		}
		set
		{
			m_contentType.Sealed = value;
		}
	}

	internal SPContentType WrappedContentType => m_contentType;

	public SPContentTypeWrapper(SPContentType contentType)
	{
		if (contentType == null)
		{
			throw new ArgumentNullException("contentType");
		}
		m_contentType = contentType;
	}

	public ISPFieldLinkWrapper AddFieldLink(ISPFieldWrapper fieldWrapper)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		SPFieldLink val = new SPFieldLink(((SPFieldWrapper)fieldWrapper).WrappedField);
		m_contentType.FieldLinks.Add(val);
		return new SPFieldLinkWrapper(val);
	}

	public void Delete()
	{
		m_contentType.Delete();
	}

	public void DeleteFieldLink(ISPFieldLinkWrapper fieldLinkWrapper)
	{
		m_contentType.FieldLinks.Delete(fieldLinkWrapper.Id);
	}

	public ISPFieldLinkWrapper GetFieldLink(Guid id)
	{
		SPFieldLink val = m_contentType.FieldLinks[id];
		if (val == null)
		{
			return null;
		}
		return new SPFieldLinkWrapper(val);
	}

	public void Update()
	{
		m_contentType.Update();
	}
}
