using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.ApplicationPages;

public class ListFormRedirect : LayoutsPageBase
{
	private PAGETYPE m_FormType = (PAGETYPE)(-1);

	private string m_RedirectUrl;

	private string RedirectFormUrl
	{
		get
		{
			if (m_RedirectUrl == null)
			{
				m_RedirectUrl = ((UnsecuredLayoutsPageBase)this).Web.Url;
			}
			return m_RedirectUrl;
		}
	}

	protected override bool AllowAnonymousAccess => true;

	protected override string MobilePageUrl
	{
		get
		{
			InitializeQueryStringMembers();
			return SPMobileUtility.AppendMobileQueryString(RedirectFormUrl, true);
		}
	}

	private void NavigateAway()
	{
		SPUtility.Redirect(RedirectFormUrl, (SPRedirectFlags)0, ((Control)(object)this).Context);
	}

	private void InitializeQueryStringMembers()
	{
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Invalid comparison between Unknown and I4
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Expected I4, but got Unknown
		//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b3: Invalid comparison between Unknown and I4
		//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0389: Unknown result type (might be due to invalid IL or missing references)
		//IL_0390: Invalid comparison between Unknown and I4
		//IL_0396: Unknown result type (might be due to invalid IL or missing references)
		//IL_039c: Invalid comparison between Unknown and I4
		HashSet<string> outstandingKeys = new HashSet<string> { "PageType", "ListId", "Id", "Source", "ContentTypeId" };
		int? value = SPRequestParameterUtility.GetValue<int?>(((Page)this).Request, "PageType");
		Guid? value2 = SPRequestParameterUtility.GetValue<Guid?>(((Page)this).Request, "ListId");
		string value3 = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "Id");
		string value4 = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "Source");
		string value5 = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "ContentTypeId");
		if (!value2.HasValue || !value.HasValue)
		{
			return;
		}
		SPList val = ((UnsecuredLayoutsPageBase)this).Web.Lists[value2.Value];
		StringBuilder stringBuilder = new StringBuilder();
		m_FormType = (PAGETYPE)value.Value;
		string text = null;
		char value6 = '?';
		if ((int)m_FormType != -1)
		{
			if ((int)m_FormType == 0)
			{
				stringBuilder.Append(val.DefaultViewUrl);
			}
			else
			{
				if (!string.IsNullOrEmpty(value5))
				{
					SPContentType val2 = null;
					try
					{
						val2 = val.ContentTypes.GetById(value5);
					}
					catch (ArgumentException)
					{
					}
					if (val2 != null)
					{
						text = ListFormWebPart.ComputeServerRelativePageUrl(m_FormType, val2, val);
					}
				}
				if (!string.IsNullOrEmpty(text) && !SPFormsSettings.HasPowerAppsFormActivated(val))
				{
					if (text.Contains("?"))
					{
						value6 = '&';
					}
					stringBuilder.Append(((UnsecuredLayoutsPageBase)this).Web.GetServerRelativeUrlFromUrl(text));
					stringBuilder.Append(value6);
					stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode("List", val.ID.ToString()));
					value6 = '&';
				}
				else
				{
					SPForm val3 = val.Forms[m_FormType];
					if (val3 != null)
					{
						stringBuilder.Append(((UnsecuredLayoutsPageBase)this).Web.GetServerRelativeUrlFromUrl(val3.Url));
					}
					else
					{
						PAGETYPE formType = m_FormType;
						switch (formType - 4)
						{
						case 2:
							SPUtility.ThrowSPExceptionWithTraceTag(1647600235u, ULSCat.msoulscat_WSS_General, "CantFindDefaultEditFormForList", new object[1] { val.Title });
							break;
						case 0:
							SPUtility.ThrowSPExceptionWithTraceTag(1647600236u, ULSCat.msoulscat_WSS_General, "CantFindDefaultDisplayFormForList", new object[1] { val.Title });
							break;
						case 4:
							SPUtility.ThrowSPExceptionWithTraceTag(1647600237u, ULSCat.msoulscat_WSS_General, "CantFindDefaultNewFormForList", new object[1] { val.Title });
							break;
						}
					}
				}
			}
			if ((int)m_FormType != 8 && (int)m_FormType != 0)
			{
				if (!string.IsNullOrEmpty(value3))
				{
					stringBuilder.Append(value6);
					stringBuilder.Append("ID=");
					stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(value3));
					value6 = '&';
				}
				if (!string.IsNullOrEmpty(value4))
				{
					stringBuilder.Append(value6);
					stringBuilder.Append("Source=");
					stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(value4));
					value6 = '&';
				}
			}
			else if (!string.IsNullOrEmpty(value4))
			{
				stringBuilder.Append(value6);
				stringBuilder.Append("Source=");
				stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(value4));
				value6 = '&';
			}
			if (value5 != null)
			{
				stringBuilder.Append(value6);
				stringBuilder.Append("ContentTypeId=");
				stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(value5));
				value6 = '&';
			}
			if (val != null && (int)val.BaseTemplate == 106 && (int)m_FormType == 8)
			{
				outstandingKeys.Add("CalendarAllday");
				string value7 = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "CalendarAllday");
				if (value7 != null)
				{
					stringBuilder.Append(value6);
					stringBuilder.Append("CalendarAllday").Append("=");
					stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(value7));
					value6 = '&';
				}
				outstandingKeys.Add("CalendarTime");
				string value8 = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "CalendarTime");
				if (value8 != null)
				{
					stringBuilder.Append(value6);
					stringBuilder.Append("CalendarTime").Append("=");
					stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(value8));
					value6 = '&';
				}
			}
			IEnumerable<string> enumerable = from key in ((Page)this).Request.QueryString.Keys.OfType<string>()
				where !outstandingKeys.Contains(key, StringComparer.OrdinalIgnoreCase)
				select key;
			foreach (string item in enumerable)
			{
				string value9 = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, item);
				if (value9 != null)
				{
					stringBuilder.Append(value6);
					stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(item));
					stringBuilder.Append("=");
					stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(value9));
					value6 = '&';
				}
			}
		}
		m_RedirectUrl = stringBuilder.ToString();
	}

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		InitializeQueryStringMembers();
		SPUtility.SetBrowserCacheHeaders(HttpContext.Current);
		NavigateAway();
	}
}
