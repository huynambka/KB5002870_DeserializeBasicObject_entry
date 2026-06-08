using System;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Xml.Serialization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:sharepoint:CacheableWebPart")]
public abstract class CacheableWebPart : WebPartLoc
{
	private HtmlTextWriter m_htwBaseWriter;

	private StringWriter m_swPartOutput;

	private int m_nCacheTimeout;

	private bool m_fCachePerUser;

	private string m_strCachedOutput;

	[DefaultValue(0)]
	[Resources("CacheableWebpart_Property_CacheTimeout_Text", "", "")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public int CacheTimeout
	{
		get
		{
			return m_nCacheTimeout;
		}
		set
		{
			m_nCacheTimeout = value;
		}
	}

	[DefaultValue(false)]
	[Resources("CacheableWebpart_Property_CachePerUser_Text", "", "")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public bool CachePerUser
	{
		get
		{
			return m_fCachePerUser;
		}
		set
		{
			m_fCachePerUser = value;
		}
	}

	[Browsable(false)]
	public Storage CacheStorageType
	{
		get
		{
			if (!m_fCachePerUser)
			{
				return (Storage)2;
			}
			return (Storage)1;
		}
	}

	protected virtual string CacheKey => "__SPS_Page_Output_Cache__";

	protected bool CachedOutputIsAvailable
	{
		get
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			if (CacheTimeout <= 0)
			{
				return false;
			}
			if (m_strCachedOutput != null)
			{
				return true;
			}
			m_strCachedOutput = (string)((WebPart)this).PartCacheRead(CacheStorageType, GetCacheKey());
			if (m_strCachedOutput != null)
			{
				return true;
			}
			return false;
		}
	}

	private string CachedOutput
	{
		get
		{
			if (CachedOutputIsAvailable)
			{
				return m_strCachedOutput;
			}
			return null;
		}
	}

	private string GetCacheKey()
	{
		return CacheKey + "_" + CultureInfo.CurrentUICulture.LCID.ToString(CultureInfo.InvariantCulture);
	}

	public bool RenderCachedOutput(ref HtmlTextWriter output)
	{
		if (output == null)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)7065), "output");
		}
		PortalLog.EnterFunctionTag(926508900u, ULSCat.msoulscat_cacheablewebpart_cs, "CacheableWebPart::RenderCachedOutput");
		if (CachedOutputIsAvailable)
		{
			output.Write(CachedOutput);
			PortalLog.LeaveFunctionTag(926036075u, ULSCat.msoulscat_cacheablewebpart_cs, "CacheableWebPart::RenderCachedOutput (got cached data)");
			return true;
		}
		if (CacheTimeout <= 0)
		{
			PortalLog.LeaveFunctionTag(926036076u, ULSCat.msoulscat_cacheablewebpart_cs, "CacheableWebPart::RenderCachedOutput (dit not get cached data)");
			return false;
		}
		m_htwBaseWriter = output;
		m_swPartOutput = new StringWriter(CultureInfo.CurrentCulture);
		output = new HtmlTextWriter(m_swPartOutput);
		PortalLog.LeaveFunctionTag(926036077u, ULSCat.msoulscat_cacheablewebpart_cs, "CacheableWebPart::RenderCachedOutput (dit not get cached data)");
		return false;
	}

	public void StoreCachedOutput(ref HtmlTextWriter output)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (m_htwBaseWriter != null && m_swPartOutput != null)
		{
			string text = m_swPartOutput.ToString();
			((WebPart)this).PartCacheWrite(CacheStorageType, GetCacheKey(), (object)text, TimeSpan.FromSeconds(CacheTimeout));
			m_htwBaseWriter.Write(text);
			output = m_htwBaseWriter;
		}
	}
}
