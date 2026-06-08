using System;
using System.Collections;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.HtmlControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("This class is obsolete.", false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class DocumentTransformersInfo : FormComponent
{
	private ArrayList _aldt;

	private ArrayList DocumentTransformers
	{
		get
		{
			if (_aldt == null)
			{
				_aldt = base.ItemContext.Site.WebApplication.DocumentConverters.SortedList(ListItem.File.Name, fForUI: true);
			}
			return _aldt;
		}
	}

	[Obsolete("This property is obsolete.", false)]
	public override bool Visible
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (base.ItemContext.InSavePostBack)
			{
				return false;
			}
			if (base.ControlMode != SPControlMode.Display)
			{
				return false;
			}
			if (!base.ItemContext.Site.WebApplication.DocumentConversionsEnabled)
			{
				return false;
			}
			if (ListItem == null || ListItem.File == null)
			{
				return false;
			}
			return base.Visible;
		}
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		set
		{
			base.Visible = value;
		}
	}

	protected override string DefaultTemplateName => "DocumentTransformersInfo";

	[Obsolete("This property is obsolete.", false)]
	public override bool ComponentRequiresPostback => false;

	private HtmlTableRow GetConvertedDocumentRow(string anchorString)
	{
		HtmlTableRow htmlTableRow = new HtmlTableRow();
		HtmlTableCell htmlTableCell = new HtmlTableCell();
		htmlTableCell.Attributes.Add("class", "ms-formbody");
		htmlTableCell.InnerHtml = SPResource.GetString("DocTransformsConvertedDocumentLink", anchorString);
		htmlTableRow.Cells.Add(htmlTableCell);
		return htmlTableRow;
	}

	private HtmlTableRow GetParentDocumentRow(string anchorString)
	{
		HtmlTableRow htmlTableRow = new HtmlTableRow();
		HtmlTableCell htmlTableCell = new HtmlTableCell();
		htmlTableCell.Attributes.Add("class", "ms-formbody");
		htmlTableCell.InnerHtml = SPResource.GetString("DocTransformsParentDocumentLink", anchorString);
		htmlTableRow.Cells.Add(htmlTableCell);
		return htmlTableRow;
	}

	[Obsolete("This member is obsolete.", false)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		if (!Visible)
		{
			return;
		}
		HtmlTable htmlTable = (HtmlTable)TemplateContainer.FindControl("doctransforms");
		if (htmlTable == null)
		{
			throw new ArgumentException("Corrupt DocumentTransformersInfo template.");
		}
		foreach (object documentTransformer in DocumentTransformers)
		{
			SPDocumentConverter sPDocumentConverter = documentTransformer as SPDocumentConverter;
			sPDocumentConverter.LanguageCulture = Web.LanguageCulture;
			SPFile convertedFile = ListItem.File.GetConvertedFile(sPDocumentConverter.ConverterId);
			if (convertedFile != null)
			{
				string anchorString = string.Format(CultureInfo.InvariantCulture, "<a href=\"{0}\">{1}</a>", new object[2]
				{
					SPHttpUtility.UrlPathEncodeEx(SPResourcePath.GetDecodedUrlOrDefault(convertedFile.ServerRelativePath), allowHashParameter: true),
					SPHttpUtility.HtmlEncode(sPDocumentConverter.DisplayName)
				});
				htmlTable.Rows.Add(GetConvertedDocumentRow(anchorString));
			}
		}
		if (ListItem.File.SourceFile != null)
		{
			string anchorString2 = string.Format(CultureInfo.InvariantCulture, "<a href=\"{0}\">{1}</a>", new object[2]
			{
				SPHttpUtility.UrlPathEncodeEx(SPResourcePath.GetDecodedUrlOrDefault(ListItem.File.SourceFile.ServerRelativePath), allowHashParameter: true),
				SPHttpUtility.HtmlEncode(ListItem.File.SourceFile.Name)
			});
			htmlTable.Rows.Add(GetParentDocumentRow(anchorString2));
		}
	}
}
