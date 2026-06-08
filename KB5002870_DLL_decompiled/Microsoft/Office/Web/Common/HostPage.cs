using System.Text;
using System.Web.UI;
using Microsoft.Office.Web.Common.EnvironmentAdapters;
using Microsoft.Office.Web.Common.Util;

namespace Microsoft.Office.Web.Common;

public abstract class HostPage : Page
{
	protected abstract string WacFrameUrl { get; }

	protected abstract RegionalSettings RegionalInfo { get; }

	protected abstract string DocTitle { get; }

	protected abstract AppHostSettings AppSettings { get; }

	protected abstract string AccessToken { get; }

	protected virtual string EncodedWindowTitle
	{
		get
		{
			string valueToEncode = ((!string.IsNullOrEmpty(DocTitle)) ? DocTitle : AppSettings.AppName(RegionalInfo));
			return MsoSpHttpUtility.HtmlEncode(valueToEncode);
		}
	}

	protected virtual string EncodedFavIconUrl => MsoSpHttpUtility.NoEncode(AppSettings.FavIconPath);

	protected string EncodedBodyRtlAttribute
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (RegionalInfo.IsUIRtl)
			{
				stringBuilder.Append("dir=\"rtl\" ");
			}
			return MsoSpHttpUtility.NoEncode(stringBuilder.ToString());
		}
	}

	protected string EncodedWacIframeUrl => MsoSpHttpUtility.EcmaScriptStringLiteralEncode(WacFrameUrl);

	protected string EncodedAccessToken => MsoSpHttpUtility.EcmaScriptStringLiteralEncode(AccessToken);

	protected override void SavePageStateToPersistenceMedium(object state)
	{
	}

	protected override object LoadPageStateFromPersistenceMedium()
	{
		return null;
	}

	protected override object SaveViewState()
	{
		return null;
	}

	protected override void LoadViewState(object savedState)
	{
	}
}
