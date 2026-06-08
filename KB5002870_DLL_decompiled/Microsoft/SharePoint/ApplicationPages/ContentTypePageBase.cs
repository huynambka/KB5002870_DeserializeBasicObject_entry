using System;
using System.Web.UI;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class ContentTypePageBase : LayoutsPageBase
{
	private SPContentType m_ct;

	private SPContentTypeCollection m_ctc;

	private SPList m_list;

	protected int Version
	{
		get
		{
			object obj = ((Control)(object)this).ViewState["Version"];
			if (obj == null)
			{
				return -1;
			}
			return (int)obj;
		}
		set
		{
			if (value < 0)
			{
				throw new ArgumentException("value");
			}
			((Control)(object)this).ViewState["Version"] = value;
		}
	}

	protected SPContentType ContentType
	{
		get
		{
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			if (m_ct == null)
			{
				string value = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "ctype");
				if (value == null)
				{
					throw new ArgumentException(SPResource.GetString("MissingRequiredQueryString", new object[1] { "ctype" }));
				}
				SPContentTypeId val = default(SPContentTypeId);
				((SPContentTypeId)(ref val))._002Ector(value);
				m_ct = ContentTypes[val];
			}
			return m_ct;
		}
	}

	protected SPContentTypeCollection ContentTypes
	{
		get
		{
			if (m_ctc == null)
			{
				if (CurrentList == null)
				{
					m_ctc = ((UnsecuredLayoutsPageBase)this).Web.ContentTypes;
				}
				else
				{
					m_ctc = CurrentList.ContentTypes;
				}
			}
			return m_ctc;
		}
	}

	protected SPList CurrentList
	{
		get
		{
			if (m_list == null)
			{
				Guid? value = SPRequestParameterUtility.GetValue<Guid?>(((Page)this).Request, "List");
				if (value.HasValue)
				{
					m_list = ((UnsecuredLayoutsPageBase)this).Web.Lists[value.Value];
				}
			}
			return m_list;
		}
	}

	protected string UrlFragment
	{
		get
		{
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			if (CurrentList == null)
			{
				return "ctype=" + SPHttpUtility.UrlKeyValueEncode(((object)ContentType.Id/*cast due to .constrained prefix*/).ToString());
			}
			return "ctype=" + SPHttpUtility.UrlKeyValueEncode(((object)ContentType.Id/*cast due to .constrained prefix*/).ToString()) + "&List=" + CurrentList.ID.ToString();
		}
	}

	protected bool HasSameVersion
	{
		get
		{
			if (CurrentList != null)
			{
				return Version == CurrentList.Version;
			}
			return true;
		}
	}

	protected override SPBasePermissions RightsRequired
	{
		get
		{
			if (CurrentList != null)
			{
				return (SPBasePermissions)2048;
			}
			return (SPBasePermissions)256;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		if (CurrentList != null)
		{
			((LayoutsPageBase)this).PageTarget = (ISecurableObject)(object)CurrentList;
		}
	}

	protected void TrackVersion()
	{
		if (CurrentList != null)
		{
			Version = CurrentList.Version;
		}
	}
}
