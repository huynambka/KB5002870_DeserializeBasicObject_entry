using System;
using System.Globalization;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class CopyUtil : UnsecuredLayoutsPageBase
{
	private const string m_dispForm = "dispform";

	private const string m_editForm = "editform";

	private string m_src;

	private SPSite m_newSite;

	private SPWeb m_newWeb;

	private string Action
	{
		get
		{
			string value = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "Action");
			if (string.IsNullOrEmpty(value))
			{
				return "dispform";
			}
			return value;
		}
	}

	private string ItemUrl
	{
		get
		{
			string requiredParam = GetRequiredParam("ItemUrl");
			return SPStringUtility.RemoveControlChars(requiredParam);
		}
	}

	private int ItemId
	{
		get
		{
			int? num = SPRequestParameterUtility.TryGetValue<int?>(((Page)this).Request, "ItemId");
			if (!num.HasValue)
			{
				HandleError();
			}
			return num.Value;
		}
	}

	private Guid ListId
	{
		get
		{
			Guid? guid = SPRequestParameterUtility.TryGetValue<Guid?>(((Page)this).Request, "ListId");
			if (!guid.HasValue)
			{
				HandleError();
			}
			return guid.Value;
		}
	}

	private Guid WebId
	{
		get
		{
			Guid? guid = SPRequestParameterUtility.TryGetValue<Guid?>(((Page)this).Request, "WebId");
			if (!guid.HasValue)
			{
				HandleError();
			}
			return guid.Value;
		}
	}

	private Guid SiteId
	{
		get
		{
			Guid? guid = SPRequestParameterUtility.TryGetValue<Guid?>(((Page)this).Request, "SiteId");
			if (!guid.HasValue)
			{
				HandleError();
			}
			return guid.Value;
		}
	}

	private bool InThisWeb => SPRequestParameterUtility.QueryStringEquals(((Page)this).Request, "InThisWeb", "1", StringComparison.Ordinal);

	private string Use => GetRequiredParam("Use");

	private bool GoToDispForm => Action == "dispform";

	private bool GoToEditForm => Action == "editform";

	private string Source
	{
		get
		{
			if (m_src == null)
			{
				m_src = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "Source");
			}
			return m_src;
		}
	}

	protected override bool AllowAnonymousAccess => true;

	protected override void OnLoad(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnLoad(e);
		((SPSecurableObject)SPContext.Current.Web).CheckPermissions((SPBasePermissions)4096);
		NavigateToItem();
	}

	private void Page_Load(object sender, EventArgs e)
	{
		NavigateToItem();
	}

	private SPWeb GetWebFromParams()
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected O, but got Unknown
		//IL_0061: Expected O, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		SPWeb result = null;
		if (!InThisWeb)
		{
			if (Use == "id")
			{
				m_newSite = new SPSite(SiteId, (SPUrlZone)0);
				result = (m_newWeb = m_newSite.OpenWeb(WebId));
			}
			else
			{
				SPSite val = new SPSite(ItemUrl);
				SPSite val2 = val;
				m_newSite = val;
				SPSite val3 = val2;
				try
				{
					if (!SPSite.ValidateDomainCompatibility(m_newSite, ((UnsecuredLayoutsPageBase)this).Web.Site))
					{
						throw new UnauthorizedAccessException();
					}
					result = (m_newWeb = m_newSite.OpenWeb());
				}
				finally
				{
					((IDisposable)val3)?.Dispose();
				}
			}
		}
		else
		{
			result = SPControl.GetContextWeb(((Control)(object)this).Context);
		}
		return result;
	}

	private SPListItem GetItemFromWeb(SPWeb web)
	{
		SPListItem result = null;
		if (Use == "id")
		{
			SPList val = web.Lists[ListId];
			result = val.GetItemById(ItemId);
		}
		else
		{
			SPFile val2 = (SPKillSwitch.IsActivated(new Guid("2C34BA8D-EB07-42CC-8E19-7F7A0B7844C2"), "09/05/2016", "Use SPResourcePath KillSwitch") ? web.GetFile(ItemUrl) : web.GetFile(SPResourcePath.FromDecodedUrl(ItemUrl)));
			if (val2 != null)
			{
				result = val2.Item;
			}
		}
		return result;
	}

	private void NavigateToItem()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		SPListItem val = null;
		SPWeb val2 = null;
		val2 = GetWebFromParams();
		val = GetItemFromWeb(val2);
		if (val == null)
		{
			throw new SPException(SPResource.GetString("ListItemNotFound", new object[0]));
		}
		string text = val2.ServerRelativeUrl;
		if (!text.EndsWith("/"))
		{
			text += "/";
		}
		text = ((!GoToEditForm) ? (text + val.ParentList.Forms[(PAGETYPE)4].Url) : (text + val.ParentList.Forms[(PAGETYPE)6].Url));
		text = text + "?ID=" + ((SPItem)val).ID.ToString(CultureInfo.InvariantCulture);
		text = text + "&RootFolder=" + SPEncode.UrlEncode(GetRootFolderForItem(val));
		if (Source != null)
		{
			text = text + "&Source=" + SPEncode.UrlEncode(Source);
		}
		Cleanup();
		SPUtility.Redirect(text, (SPRedirectFlags)1, ((Control)(object)this).Context);
	}

	private string GetRootFolderForItem(SPListItem item)
	{
		int num = item.Url.LastIndexOf('/');
		if (num < 0)
		{
			return item.Url;
		}
		string text = item.ParentList.ParentWeb.ServerRelativeUrl;
		if (!text.EndsWith("/"))
		{
			text += "/";
		}
		return text + item.Url.Substring(0, num);
	}

	private void Cleanup()
	{
		if (m_newSite != null)
		{
			m_newSite.Close();
		}
		if (m_newWeb != null)
		{
			m_newWeb.Close();
		}
	}

	private void HandleError()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		throw new SPException(SPResource.GetString("UnableToFindItemAtIdOrUrl", new object[0]));
	}

	private string GetRequiredParam(string key)
	{
		string value = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, key);
		if (string.IsNullOrEmpty(value))
		{
			HandleError();
		}
		return value;
	}
}
