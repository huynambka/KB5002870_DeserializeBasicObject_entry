using System;
using System.Security.Permissions;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebPartPages;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPAttachedProperty
{
	private object m_value;

	private bool m_isPersonalizable;

	private PersonalizationScope m_scope;

	private bool m_fixup;

	private bool m_convertServerLinksToRelative;

	public object Value
	{
		get
		{
			return m_value;
		}
		set
		{
			m_value = value;
		}
	}

	public bool IsPersonalizable => m_isPersonalizable;

	public PersonalizationScope Scope
	{
		get
		{
			if (!m_isPersonalizable)
			{
				throw new InvalidOperationException();
			}
			return m_scope;
		}
	}

	public bool Fixup
	{
		get
		{
			if (!m_isPersonalizable)
			{
				throw new InvalidOperationException();
			}
			if (PersonalizationScope.Shared != m_scope)
			{
				return false;
			}
			return m_fixup;
		}
		set
		{
			m_fixup = value;
		}
	}

	public bool ConvertServerLinksToRelative
	{
		get
		{
			if (!m_isPersonalizable)
			{
				throw new InvalidOperationException();
			}
			if (PersonalizationScope.Shared != m_scope)
			{
				return false;
			}
			return m_convertServerLinksToRelative;
		}
		set
		{
			m_convertServerLinksToRelative = value;
		}
	}

	public SPAttachedProperty(object value, bool isPersonalizable, PersonalizationScope scope)
	{
		m_value = value;
		m_isPersonalizable = isPersonalizable;
		m_scope = scope;
	}
}
