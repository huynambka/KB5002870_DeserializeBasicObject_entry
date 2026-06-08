using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class ClientApplicationWebPartBase : System.Web.UI.WebControls.WebParts.WebPart, ITrackingPersonalizable
{
	private SPExternalApplication m_appInfo;

	private ClientExternalApplicationRequestToken m_requestToken;

	[ManagedLink]
	[Personalizable(PersonalizationScope.Shared)]
	public string Url
	{
		get
		{
			if (!(ViewState["Url"] is string result))
			{
				return string.Empty;
			}
			return result;
		}
		set
		{
			ViewState["Url"] = value;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	public string ApplicationXml
	{
		get
		{
			if (!(ViewState["ApplicationXml"] is string result))
			{
				return string.Empty;
			}
			return result;
		}
		set
		{
			ViewState["ApplicationXml"] = value;
			m_appInfo = null;
		}
	}

	protected string SourceUrl
	{
		get
		{
			string prefixedUrl = ((ExternalApplicationInfo == null) ? Url : ExternalApplicationInfo.Url);
			return SPUtility.GetServerRelativeUrlFromPrefixedUrl(prefixedUrl);
		}
	}

	private SPExternalApplication ExternalApplicationInfo
	{
		get
		{
			if (m_appInfo == null && !string.IsNullOrEmpty(ApplicationXml))
			{
				try
				{
					m_appInfo = SPExternalApplication.ParseFromXml(ApplicationXml, bParseMetadataOnly: true, bStrictValidation: false);
				}
				catch (Exception)
				{
					throw new SPExternalApplicationRegistrationException(SPResource.GetString("InvalidApplicationXml"));
				}
			}
			return m_appInfo;
		}
	}

	private ClientExternalApplicationRequestToken RequestToken
	{
		get
		{
			if (m_requestToken == null && ExternalApplicationInfo != null && !string.IsNullOrEmpty(ExternalApplicationInfo.LoginName))
			{
				m_requestToken = SPExternalApplicationRequestToken.CreateToken(SPContext.Current.Web, ExternalApplicationInfo.Id, ExternalApplicationInfo.LoginName);
			}
			return m_requestToken;
		}
	}

	private string ForwardRequestHandlerUrl
	{
		get
		{
			if (ExternalApplicationInfo != null && !string.IsNullOrEmpty(ExternalApplicationInfo.ForwardUrl))
			{
				string serverRelativeUrlFromPrefixedUrl = SPUtility.GetServerRelativeUrlFromPrefixedUrl(ExternalApplicationInfo.Url);
				Uri result = null;
				if (Uri.TryCreate(serverRelativeUrlFromPrefixedUrl, UriKind.Absolute, out result))
				{
					Uri result2 = null;
					if (Uri.TryCreate(result, ExternalApplicationInfo.ForwardUrl, out result2))
					{
						return result2.ToString();
					}
					throw new SPException(WebPartPageResource.GetString("FluidWebPartForwardingUrlCouldNotBeFormed"));
				}
				throw new SPException(WebPartPageResource.GetString("FluidWebPartSourceUrlMustBeAbsolute"));
			}
			return string.Empty;
		}
	}

	public bool TracksChanges
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return true;
		}
	}

	protected SPExternalApplicationRequestResult GetExternalApplicationRequestResult()
	{
		SPExternalApplicationRequestProperties sPExternalApplicationRequestProperties = null;
		SPExternalApplicationRequestResult sPExternalApplicationRequestResult = null;
		if (string.IsNullOrEmpty(SourceUrl) && string.IsNullOrEmpty(ApplicationXml))
		{
			throw new InvalidOperationException();
		}
		try
		{
			sPExternalApplicationRequestProperties = new SPExternalApplicationRequestProperties(SPContext.Current.Web, Url, ApplicationXml, (ExternalApplicationInfo == null) ? null : ExternalApplicationInfo.LoginName, (RequestToken == null) ? null : RequestToken.TokenPrefix);
			sPExternalApplicationRequestResult = SPExternalApplicationProvider.Provider.OnApplicationWebPartCreateChildControls(sPExternalApplicationRequestProperties);
		}
		catch (SPExternalApplicationRegistrationException)
		{
			throw;
		}
		if (sPExternalApplicationRequestResult != null && RequestToken != null)
		{
			RequestToken.ClientHash = sPExternalApplicationRequestResult.ClientHash;
		}
		return sPExternalApplicationRequestResult;
	}

	protected string GetInitParams()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("MS.SP.url");
		stringBuilder.Append("=");
		stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(SPContext.Current.Web.Url));
		FormDigest formDigest = FormDigest.GetCurrent(Page);
		if (formDigest == null)
		{
			formDigest = new FormDigest();
		}
		stringBuilder.Append(",");
		stringBuilder.Append("MS.SP.formDigest");
		stringBuilder.Append("=");
		stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(formDigest.DigestValue));
		stringBuilder.Append(",");
		stringBuilder.Append("MS.SP.formDigestTimeoutSeconds");
		stringBuilder.Append("=");
		stringBuilder.Append(((int)SPContext.Current.Site.WebApplication.FormDigestSettings.Timeout.TotalSeconds).ToString(CultureInfo.InvariantCulture));
		if (SPWebService.ContentService.ExternalApplicationSettings.Enabled && ExternalApplicationInfo != null)
		{
			if (RequestToken != null)
			{
				stringBuilder.Append(",");
				stringBuilder.Append("MS.SP.requestToken");
				stringBuilder.Append("=");
				stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(RequestToken.ToString()));
			}
			if (!string.IsNullOrEmpty(ForwardRequestHandlerUrl))
			{
				stringBuilder.Append(",");
				stringBuilder.Append("MS.SP.viaUrl");
				stringBuilder.Append("=");
				stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(ForwardRequestHandlerUrl));
			}
		}
		return stringBuilder.ToString();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void BeginLoad()
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void BeginSave()
	{
		if (!string.IsNullOrEmpty(ApplicationXml))
		{
			if (!SPWebService.ContentService.ExternalApplicationSettings.Enabled)
			{
				throw new SPException(SPResource.GetString("ExternalApplicationSettingsNotEnabled"));
			}
			if (ApplicationXml.Length > SPWebService.ContentService.ExternalApplicationSettings.ApplicationXMLMaximum)
			{
				throw new SPException(SPResource.GetString("ApplicationXMLTooLong"));
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void EndLoad()
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void EndSave()
	{
	}
}
