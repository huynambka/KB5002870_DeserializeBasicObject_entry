using System;

namespace Microsoft.SharePoint.UserCode;

[Serializable]
internal sealed class SPWebPartManagerData
{
	internal string PageUrl;

	internal string ServerRelativeUrl;

	internal byte PageView;

	internal byte InitialUserMode;

	internal bool ForRender;

	internal bool CanCustomizePages;

	internal bool CanPersonalizeWebParts;

	internal bool CanAddDeleteWebParts;

	internal bool InDesignMode;
}
