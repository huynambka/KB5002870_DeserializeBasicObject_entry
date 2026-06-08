using System;
using System.Collections;
using System.Globalization;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Help;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.ApplicationPages;

public abstract class HelpPageBase : UnsecuredLayoutsPageBase, IRequiresCultureInfo
{
	protected PlaceHolder m_mainPlaceHolder;

	protected string m_sPageTitle;

	protected string m_sKeyCrossRef;

	protected string[] m_sCidHCManifestIds;

	protected string m_sXidContextRelatedId;

	protected string m_sTidHelpItemId;

	protected string m_sSqToSearchFor;

	private bool m_bLcidInited;

	private uint m_nUiLcid;

	protected int m_nPgPageStart;

	public string PageTitle
	{
		get
		{
			if (string.IsNullOrEmpty(m_sPageTitle))
			{
				m_sPageTitle = SPResource.GetString("HelpDefaultPageTitle", new object[0]);
			}
			return m_sPageTitle;
		}
	}

	protected uint UiLcid => m_nUiLcid;

	bool IRequiresCultureInfo.RequiresCultureInfo => false;

	protected void EnsureLcidInited()
	{
		if (m_bLcidInited)
		{
			return;
		}
		CultureInfo cultureInfo = null;
		string text = null;
		uint result = 0u;
		Utility.SetThreadCulture(((UnsecuredLayoutsPageBase)this).Web);
		try
		{
			text = SPRequestParameterUtility.TryGetValueCheckType<int>(((Page)this).Request, "lcid");
			if (text == null)
			{
				cultureInfo = CultureInfo.CurrentUICulture;
				text = cultureInfo.LCID.ToString(CultureInfo.InvariantCulture);
			}
			if (!uint.TryParse(text, out result))
			{
				result = (uint)CultureInfo.CurrentUICulture.LCID;
			}
			result = HelpContextManager.GetOverriddenHelpLocale(result);
		}
		catch
		{
			result = (uint)CultureInfo.CurrentUICulture.LCID;
		}
		if (result == 0)
		{
			uint result2;
			if (text == null)
			{
				result = (uint)CultureInfo.CurrentUICulture.LCID;
			}
			else if (uint.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out result2))
			{
				result = result2;
			}
		}
		if (result == 0)
		{
			result = (uint)CultureInfo.CurrentUICulture.LCID;
		}
		if (result >= 0)
		{
			m_nUiLcid = result;
		}
		m_bLcidInited = true;
	}

	protected override void InitializeCulture()
	{
		int culture = -1;
		CultureInfo cultureInfo = null;
		try
		{
			EnsureLcidInited();
			culture = (int)UiLcid;
			cultureInfo = new CultureInfo(culture, useUserOverride: false);
			Utility.SetThreadCulture(cultureInfo, cultureInfo, false);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(959734638u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ServerHelp, (ULSTraceLevel)20, "{0}", new object[1] { string.Format(CultureInfo.InvariantCulture, "For lcid = {0} , unanticipated problem , {1}", new object[2]
			{
				culture.ToString(CultureInfo.InvariantCulture),
				ex.ToString()
			}) });
		}
	}

	protected virtual void ProcessQueryString()
	{
		ArrayList arrayList = new ArrayList();
		m_sKeyCrossRef = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "key");
		m_sTidHelpItemId = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "tid");
		m_sXidContextRelatedId = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "xid");
		m_sSqToSearchFor = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "sq");
		int num = 0;
		while (num < 16)
		{
			string value = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "cid" + num.ToString(CultureInfo.InvariantCulture));
			if (string.IsNullOrEmpty(value))
			{
				break;
			}
			num++;
			arrayList.Add(value);
		}
		if (0 < arrayList.Count)
		{
			m_sCidHCManifestIds = (string[])arrayList.ToArray(typeof(string));
		}
		else if (!string.IsNullOrEmpty(m_sTidHelpItemId))
		{
			int num2 = m_sTidHelpItemId.LastIndexOf('.');
			if (num2 > 0)
			{
				m_sCidHCManifestIds = new string[1] { m_sTidHelpItemId.Substring(0, num2) + ".manifest" };
			}
		}
		if (m_sCidHCManifestIds == null)
		{
			m_sCidHCManifestIds = new string[0];
		}
		m_nPgPageStart = SPRequestParameterUtility.TryGetValue<int?>(((Page)this).Request, "pg") ?? 1;
		if (m_nPgPageStart < 1)
		{
			m_nPgPageStart = 1;
		}
	}

	protected string GetCssClassName(string elementName)
	{
		if ("body" == elementName)
		{
			return "ms-HPMainBody";
		}
		return string.Empty;
	}

	protected void SqmCalls()
	{
		uint num = 0u;
		int num2 = 20;
		uint num3 = 10000u;
		try
		{
			uint num4;
			if (string.IsNullOrEmpty(m_sKeyCrossRef))
			{
				num4 = num3;
			}
			else
			{
				StringBuilder stringBuilder = new StringBuilder(32);
				string text = m_sKeyCrossRef.ToUpper(CultureInfo.InvariantCulture);
				int num5 = ((text.Length < 4) ? text.Length : 4);
				for (int i = 0; i < num5; i++)
				{
					int num6 = Convert.ToInt32(text[i], CultureInfo.InvariantCulture) - num2;
					if (num6 < 0)
					{
						num6 = 0;
					}
					else if (num6 > 99)
					{
						num6 = 99;
					}
					stringBuilder.Append(num6.ToString("d2", CultureInfo.InvariantCulture));
				}
				num4 = ((stringBuilder.Length > 0) ? Convert.ToUInt32(stringBuilder.ToString(), CultureInfo.InvariantCulture) : num3);
			}
			SQM.AddTo2WideStream((SQMDP)5978, num4, num);
		}
		catch (Exception)
		{
		}
	}
}
