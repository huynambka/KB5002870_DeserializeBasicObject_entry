using System;

namespace Microsoft.SharePoint.WebPartPages.Communication;

[Obsolete("Use System.Web.UI.WebControls.WebParts.IWebPartTable instead")]
public delegate void PartialListReadyEventHandler(object sender, PartialListReadyEventArgs e);
