using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ApplicationPages;

namespace Microsoft.SharePoint.WebControls;

public sealed class SPServiceApplicationProxyGroupAssociationElement
{
	private SPPersistedObject m_PersistedObject;

	private SPWebApplication m_WebApplication;

	private SPServiceApplication m_ServiceApplication;

	private SPServiceApplicationProxyGroupAssociationElementType m_Type;

	internal Guid Id
	{
		get
		{
			if ((SPPersistedObject)null != (SPPersistedObject)(object)m_ServiceApplication)
			{
				return ((SPPersistedObject)m_ServiceApplication).Id;
			}
			return ((SPPersistedObject)m_WebApplication).Id;
		}
	}

	internal string DisplayName
	{
		get
		{
			if ((SPPersistedObject)null != (SPPersistedObject)(object)m_ServiceApplication)
			{
				return ((SPPersistedObject)m_ServiceApplication).DisplayName;
			}
			string text = ((SPPersistedObject)m_WebApplication).Name;
			if (string.IsNullOrEmpty(text))
			{
				text = m_WebApplication.DefaultServerComment;
			}
			return text;
		}
	}

	internal SPServiceApplicationProxyGroup ServiceApplicationProxyGroup
	{
		get
		{
			if ((SPPersistedObject)null != (SPPersistedObject)(object)m_WebApplication)
			{
				return m_WebApplication.ServiceApplicationProxyGroup;
			}
			return m_ServiceApplication.ServiceApplicationProxyGroup;
		}
		set
		{
			if ((SPPersistedObject)null != (SPPersistedObject)(object)m_WebApplication)
			{
				m_WebApplication.ServiceApplicationProxyGroup = value;
			}
			else
			{
				m_ServiceApplication.ServiceApplicationProxyGroup = value;
			}
		}
	}

	internal string Url
	{
		get
		{
			string result = null;
			if ((SPPersistedObject)null != (SPPersistedObject)(object)m_WebApplication)
			{
				Uri responseUri = m_WebApplication.GetResponseUri((SPUrlZone)0);
				result = responseUri.ToString();
			}
			return result;
		}
	}

	internal SPServiceApplicationProxyGroupAssociationElementType ElementType => m_Type;

	internal SPServiceApplicationProxyGroupAssociationElement(Guid applicationId)
	{
		if (Guid.Empty == applicationId)
		{
			throw new ArgumentOutOfRangeException("applicationId");
		}
		m_PersistedObject = SPFarm.LocalOrThrow.GetObject(applicationId);
		ref SPServiceApplication serviceApplication = ref m_ServiceApplication;
		SPPersistedObject persistedObject = m_PersistedObject;
		serviceApplication = (SPServiceApplication)(object)((persistedObject is SPServiceApplication) ? persistedObject : null);
		if ((SPPersistedObject)null != (SPPersistedObject)(object)m_ServiceApplication)
		{
			m_Type = SPServiceApplicationProxyGroupAssociationElementType.ServiceApplication;
		}
		else
		{
			ref SPWebApplication webApplication = ref m_WebApplication;
			SPPersistedObject persistedObject2 = m_PersistedObject;
			webApplication = (SPWebApplication)(object)((persistedObject2 is SPWebApplication) ? persistedObject2 : null);
			m_Type = SPServiceApplicationProxyGroupAssociationElementType.WebApplication;
		}
		if ((SPPersistedObject)null == (SPPersistedObject)(object)m_ServiceApplication && (SPPersistedObject)null == (SPPersistedObject)(object)m_WebApplication)
		{
			throw new InvalidOperationException(AdminUtil.GetResource("InvalidObject"));
		}
	}

	internal SPServiceApplicationProxyGroupAssociationElement(SPWebApplication webApplication)
	{
		if ((SPPersistedObject)null == (SPPersistedObject)(object)webApplication)
		{
			throw new ArgumentNullException("webApplication");
		}
		m_WebApplication = webApplication;
		m_Type = SPServiceApplicationProxyGroupAssociationElementType.WebApplication;
	}

	internal SPServiceApplicationProxyGroupAssociationElement(SPServiceApplication serviceApplication)
	{
		if ((SPPersistedObject)null == (SPPersistedObject)(object)serviceApplication)
		{
			throw new ArgumentNullException("serviceApplication");
		}
		m_ServiceApplication = serviceApplication;
		m_Type = SPServiceApplicationProxyGroupAssociationElementType.ServiceApplication;
	}

	internal void Update()
	{
		m_PersistedObject.Update();
	}
}
