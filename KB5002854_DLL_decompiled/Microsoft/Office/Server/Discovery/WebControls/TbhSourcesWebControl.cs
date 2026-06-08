using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Web.UI;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Discovery.WebControls;

[DefaultProperty("Text")]
[ToolboxData("<{0}:TbhSourcesWebControl runat=server></{0}:TbhSourcesWebControl>")]
public class TbhSourcesWebControl : DiscoverySourcesWebControl
{
	internal const string TimeBasedHoldKey = "tbhKey";

	private Dictionary<string, string> sourcesPropertyBag;

	protected override Uri ManageSourcesUrl => new Uri(SPUtility.GetWebLayoutsFolder(SPContext.Current.Web) + "AddSources.aspx");

	protected override string ManageSourcesLink => SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryAddNewLink;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);

	protected override string TooManySourcesErrorMessage => SPUtility.GetLocalizedString("$Resources:dlccore,TbhCollectionsTooManySourcesWarning;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);

	protected override string TableCss => "discovery-source-table";

	protected override string ContainerCss => "sourcePickerContainer";

	protected override string NoSourcesSelectedMessage => Utility.GetFormatedResxResourceString(SPContext.Current.Web, "$Resources:dlccore,TbhNoSourcesSelected;", ManageSourcesLink);

	protected override bool IncludePreservationStatus => true;

	protected override bool ShowSourceType => false;

	protected override bool ShowItems => true;

	protected override bool ShowSize => true;

	protected override Dictionary<string, string> AddSourcesPropertyBag
	{
		get
		{
			if (sourcesPropertyBag == null)
			{
				sourcesPropertyBag = new Dictionary<string, string>();
				sourcesPropertyBag.Add("tbhKey", string.Empty);
			}
			return sourcesPropertyBag;
		}
	}
}
