using System;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.Office.Server.Discovery.Internal;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.Discovery;

public class Custodian
{
	private Case m_parentCase;

	private SPListItem m_custodianItem;

	public string LoginName
	{
		get
		{
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Expected O, but got Unknown
			object obj = m_custodianItem[DlcFieldIds.EDiscoveryUser];
			SPFieldUserValue val = (SPFieldUserValue)((obj is SPFieldUserValue) ? obj : null);
			if (val != null)
			{
				if (val.User == null)
				{
					return string.Empty;
				}
				return ((SPPrincipal)val.User).LoginName;
			}
			if (m_custodianItem[DlcFieldIds.EDiscoveryUser] is string)
			{
				val = new SPFieldUserValue(m_custodianItem.Web, (string)m_custodianItem[DlcFieldIds.EDiscoveryUser]);
				if (val.User == null)
				{
					return string.Empty;
				}
				return ((SPPrincipal)val.User).LoginName;
			}
			return string.Empty;
		}
		set
		{
			m_custodianItem[DlcFieldIds.EDiscoveryUser] = m_custodianItem.Web.EnsureUser(value);
		}
	}

	public string Name
	{
		get
		{
			return m_custodianItem[DlcFieldIds.EDiscoveryName] as string;
		}
		set
		{
			m_custodianItem[DlcFieldIds.EDiscoveryName] = value;
		}
	}

	public string Notes
	{
		get
		{
			return m_custodianItem[DlcFieldIds.EDiscoveryNotes] as string;
		}
		set
		{
			m_custodianItem[DlcFieldIds.EDiscoveryNotes] = value;
		}
	}

	public int Id => ((SPItem)m_custodianItem).ID;

	public string CanonicalId => DiscoveryObjectFactory.CreateObjectId(this);

	internal Case ParentCase
	{
		get
		{
			if (m_parentCase == null)
			{
				m_parentCase = new Case(m_custodianItem.Web);
			}
			return m_parentCase;
		}
	}

	internal SPListItem Item => m_custodianItem;

	internal int ItemId => ((SPItem)m_custodianItem).ID;

	internal event EventHandler<EventArgs> Created;

	internal event EventHandler<EventArgs> Deleting;

	public Custodian(SPListItem item, Case parentCase)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		if (item.ParentList.TemplateFeatureId != DlcFeatureIds.EDiscoveryCaseResources)
		{
			throw new ArgumentException("item.ParentList");
		}
		SPContentTypeId contentTypeId = item.ContentTypeId;
		if (!((SPContentTypeId)(ref contentTypeId)).IsChildOf(DlcContentTypeIds.Custodian))
		{
			throw new ArgumentException("item.ContentTypeId");
		}
		m_custodianItem = item;
		m_parentCase = parentCase;
	}

	public void Update()
	{
		bool flag = false;
		if (((SPItem)m_custodianItem).ID == 0)
		{
			flag = true;
		}
		((SPItem)m_custodianItem).Update();
		if (flag && this.Created != null)
		{
			this.Created(this, new EventArgs());
		}
	}

	internal void Delete()
	{
		if (this.Deleting != null)
		{
			this.Deleting(this, new EventArgs());
		}
		((SPItem)m_custodianItem).Delete();
	}
}
