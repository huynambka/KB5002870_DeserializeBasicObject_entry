using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Fields;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Publishing.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SummaryLinkFieldControl : BaseFieldControl
{
	private ContentDirection direction;

	private PartChromeType chromeType = PartChromeType.None;

	private string title = "";

	private string description = "";

	private string mainXslLink = "";

	private string headerXslLink = "";

	private string itemXslLink = "";

	private SummaryLinkWebPart wrappedControl;

	public override object Value
	{
		get
		{
			((Control)(object)this).EnsureChildControls();
			return wrappedControl.SummaryLinkValue;
		}
		set
		{
			((Control)(object)this).EnsureChildControls();
			wrappedControl.SummaryLinkValue = (value as SummaryLinkFieldValue) ?? new SummaryLinkFieldValue(value as string);
		}
	}

	public ContentDirection Direction
	{
		get
		{
			return direction;
		}
		set
		{
			direction = value;
		}
	}

	public PartChromeType ChromeType
	{
		get
		{
			return chromeType;
		}
		set
		{
			chromeType = value;
		}
	}

	public string Title
	{
		get
		{
			return title;
		}
		set
		{
			title = value;
		}
	}

	public string Description
	{
		get
		{
			return description;
		}
		set
		{
			description = value;
		}
	}

	public string MainXslLink
	{
		get
		{
			return mainXslLink;
		}
		set
		{
			mainXslLink = value;
		}
	}

	public string HeaderXslLink
	{
		get
		{
			return headerXslLink;
		}
		set
		{
			headerXslLink = value;
		}
	}

	public string ItemXslLink
	{
		get
		{
			return itemXslLink;
		}
		set
		{
			itemXslLink = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		SummaryLinkWebPart summaryLinkWebPart = new SummaryLinkWebPart(this);
		wrappedControl = summaryLinkWebPart;
		((Control)(object)wrappedControl).ID = ((Control)(object)this).ID;
		((Panel)(object)wrappedControl).Direction = direction;
		((Part)(object)wrappedControl).ChromeType = chromeType;
		((Part)(object)wrappedControl).Title = title;
		((Part)(object)wrappedControl).Description = description;
		wrappedControl.MainXslLink = mainXslLink;
		wrappedControl.ItemXslLink = itemXslLink;
		wrappedControl.HeaderXslLink = headerXslLink;
		((WebPart)wrappedControl).SuppressWebPartChrome = true;
		((WebPart)wrappedControl).Width = "100%";
		SummaryLinkFieldValue summaryLinkFieldValue = null;
		PublishingPage publishingPage = PublishingPage.TryGetPublishingPage(SPContext.Current.ListItem);
		if (publishingPage != null)
		{
			SPField field = ((FieldMetadata)this).Field;
			if (field == null)
			{
				ULS.SendTraceTag(7440199u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "SummaryLinkFieldControl Field property is null. Field name: {0}", ((FieldMetadata)this).FieldName);
			}
			else
			{
				object obj = ((SPItem)publishingPage.ListItem)[field.InternalName];
				summaryLinkFieldValue = ((!(obj is string serializedValue)) ? (obj as SummaryLinkFieldValue) : new SummaryLinkFieldValue(serializedValue));
				if (summaryLinkFieldValue == null && obj != null)
				{
					ULS.SendTraceTag(7440200u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Element is not one of the expected types SummaryLinkFieldValue or string. Type is: {0}", obj.GetType().ToString());
				}
			}
		}
		if (summaryLinkFieldValue == null)
		{
			summaryLinkFieldValue = new SummaryLinkFieldValue();
		}
		wrappedControl.SummaryLinkValue = summaryLinkFieldValue;
		if (!((BaseFieldControl)this).IsFieldValueCached)
		{
			((Control)(object)this).Controls.Add((Control)(object)wrappedControl);
		}
	}

	protected override void RenderFieldForDisplay(HtmlTextWriter output)
	{
		output.Write("<div id=\"" + SPHttpUtility.HtmlEncode(((Control)(object)this).ClientID) + "__ControlWrapper_" + SPHttpUtility.HtmlEncode(((object)this).GetType().Name) + "\" style=\"display:inline\">");
		((Control)(object)this).RenderChildren(output);
		output.Write("</div>");
	}

	protected override void RenderFieldForInput(HtmlTextWriter output)
	{
		output.Write("<div id=\"" + SPHttpUtility.HtmlEncode(((Control)(object)this).ClientID) + "__ControlWrapper_" + SPHttpUtility.HtmlEncode(((object)this).GetType().Name) + "\" width=\"100%\">");
		((Control)(object)this).RenderChildren(output);
		output.Write("</div>");
	}
}
