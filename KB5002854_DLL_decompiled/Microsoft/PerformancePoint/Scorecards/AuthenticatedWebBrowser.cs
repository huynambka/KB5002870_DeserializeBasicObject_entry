using System;
using System.Windows.Forms;

namespace Microsoft.PerformancePoint.Scorecards;

public class AuthenticatedWebBrowser : WebBrowser
{
	public new void Navigate(string urlString, string targetFrameName, byte[] postData, string additionalHeaders)
	{
		if (AuthenticationManager.Instance.AuthenticationType == AuthenticationType.Forms || AuthenticationManager.Instance.AuthenticationType == AuthenticationType.Idcrl)
		{
			additionalHeaders += AuthenticationManager.Instance.GetWebBrowserAdditionalHeaders();
		}
		else if (AuthenticationManager.Instance.AuthenticationType == AuthenticationType.Windows)
		{
			_ = AuthenticationManager.Instance.UsingDefaultWinCredentials;
		}
		base.Navigate(urlString, targetFrameName, postData, additionalHeaders);
	}

	public new void Navigate(Uri url, string targetFrameName, byte[] postData, string additionalHeaders)
	{
		if (AuthenticationManager.Instance.AuthenticationType == AuthenticationType.Forms || AuthenticationManager.Instance.AuthenticationType == AuthenticationType.Idcrl)
		{
			additionalHeaders += AuthenticationManager.Instance.GetWebBrowserAdditionalHeaders();
		}
		else if (AuthenticationManager.Instance.AuthenticationType == AuthenticationType.Windows)
		{
			_ = AuthenticationManager.Instance.UsingDefaultWinCredentials;
		}
		base.Navigate(url, targetFrameName, postData, additionalHeaders);
	}

	public new void Navigate(string urlString, string targetFrameName)
	{
		Navigate(urlString, targetFrameName, null, null);
	}

	public new void Navigate(Uri url, string targetFrameName)
	{
		Navigate(url, targetFrameName, null, null);
	}

	public new void Navigate(string urlString)
	{
		Navigate(urlString, null, null, null);
	}

	public new void Navigate(Uri url)
	{
		Navigate(url, null, null, null);
	}
}
