using System.Globalization;
using System.Web.UI;

namespace Microsoft.SharePoint.ApplicationPages.Calendar;

internal static class EntityRenderer
{
	private const string c_cssEntityCell = "ms-acal-entity-cell";

	private const string c_cssEntityDiv = "ms-acal-entity";

	private const string c_cssEntityButtonsDiv = "ms-acal-entitybuttons";

	private const string c_cssResourceSelectDiv = "ms-acal-entity-res";

	private const string c_cssEntityNameSpan = "ms-acal-entity-name";

	private const string c_cssEntityInput = "ms-acal-entity-input ms-input";

	private const string c_offscreenHtml = "<span class=\"ms-offscreen\">{0}</span>";

	private const string c_imageHtml = "<img border=\"0\" src=\"{0}\" alt=\"{1}\"/>";

	private const string c_removeAnchorHtml = "<a evtid=\"entity_remove\" title=\"{1}\" class=\"ms-acal-remove\" href=\"javascript:void(0);\">{0}</a>";

	private const string c_resourceAnchorHtml = "<a evtid=\"add_resource\" title=\"{1}\" href=\"javascript:void(0);\">{0} {1}</a>";

	private const string c_usersAnchorHtml = "<a evtid=\"add_users\" title=\"{1}\" href=\"javascript:void(0);\">{0}</a>";

	private const string c_resolveEntityAnchorHtml = "<a evtid=\"resolve_entity\" title=\"{1}\" href=\"javascript:void(0);\">{0}</a>";

	internal static void RenderEntityCell(HtmlTextWriter writer, string entityName, bool v3ui, string layoutsFolder)
	{
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-acal-entity-cell");
		writer.RenderBeginTag(HtmlTextWriterTag.Th);
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-acal-entity");
		writer.RenderBeginTag(HtmlTextWriterTag.Div);
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-acal-entity-name");
		writer.RenderBeginTag(HtmlTextWriterTag.Span);
		if (entityName != null)
		{
			writer.WriteEncodedText(entityName);
		}
		else
		{
			writer.Write("&#160;");
		}
		writer.RenderEndTag();
		if (!v3ui)
		{
			string text = "/" + layoutsFolder + "/images/calremovent.gif";
			string text2 = SPResource.GetString("CalendarRemoveEntityToolTip");
			string text3 = string.Format(CultureInfo.InvariantCulture, "<img border=\"0\" src=\"{0}\" alt=\"{1}\"/>", new object[2] { text, text2 }) + string.Format(CultureInfo.InvariantCulture, "<span class=\"ms-offscreen\">{0}</span>", new object[1] { text2 }) + string.Format(CultureInfo.InvariantCulture, "<span class=\"ms-offscreen\">{0}</span>", new object[1] { "" });
			writer.Write(string.Format(CultureInfo.InvariantCulture, "<a evtid=\"entity_remove\" title=\"{1}\" class=\"ms-acal-remove\" href=\"javascript:void(0);\">{0}</a>", new object[2] { text3, text2 }));
		}
		writer.RenderEndTag();
		writer.RenderEndTag();
	}

	internal static void RenderEntityHeader(HtmlTextWriter writer)
	{
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-acal-entity-cell");
		writer.RenderBeginTag(HtmlTextWriterTag.Th);
		writer.RenderBeginTag(HtmlTextWriterTag.Div);
		writer.Write("&#160;");
		writer.RenderEndTag();
		writer.RenderEndTag();
	}

	internal static void RenderSelector(HtmlTextWriter writer, bool people, bool resource, string layoutsFolder)
	{
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-acal-entity-cell");
		writer.RenderBeginTag(HtmlTextWriterTag.Th);
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-acal-entity");
		writer.RenderBeginTag(HtmlTextWriterTag.Div);
		if (people)
		{
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			writer.Write(SPResource.GetString("CalendarAddPersonTitle"));
			writer.RenderEndTag();
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			writer.AddAttribute(HtmlTextWriterAttribute.Type, "text");
			writer.AddAttribute(HtmlTextWriterAttribute.Title, SPResource.GetString("PeopleEditorTitle"));
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-acal-entity-input ms-input");
			writer.RenderBeginTag(HtmlTextWriterTag.Input);
			writer.RenderEndTag();
			writer.RenderEndTag();
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-acal-entitybuttons");
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			string text = "/" + layoutsFolder + "/images/checknames.png";
			string text2 = "/" + layoutsFolder + "/images/addressbook.gif";
			string text3 = string.Format(CultureInfo.InvariantCulture, "<img border=\"0\" src=\"{0}\" alt=\"{1}\"/>", new object[2]
			{
				text,
				SPResource.GetString("PeoplePickerCheckNamesToolTip")
			});
			writer.Write(string.Format(CultureInfo.InvariantCulture, "<a evtid=\"resolve_entity\" title=\"{1}\" href=\"javascript:void(0);\">{0}</a>", new object[2]
			{
				text3,
				SPResource.GetString("PeoplePickerCheckNamesToolTip")
			}));
			string text4 = string.Format(CultureInfo.InvariantCulture, "<img border=\"0\" src=\"{0}\" alt=\"{1}\"/>", new object[2]
			{
				text2,
				SPResource.GetString("PickerDialogBrowseButtonToolTip")
			});
			writer.Write(string.Format(CultureInfo.InvariantCulture, "<a evtid=\"add_users\" title=\"{1}\" href=\"javascript:void(0);\">{0}</a>", new object[2]
			{
				text4,
				SPResource.GetString("PickerDialogBrowseButtonToolTip")
			}));
			writer.RenderEndTag();
		}
		if (resource)
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-acal-entity-res");
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			string text5 = SPResource.GetString("CalendarAddResourcesLinkTitle");
			string text6 = "/" + layoutsFolder + "/images/caladdres.png";
			string text7 = string.Format(CultureInfo.InvariantCulture, "<img border=\"0\" src=\"{0}\" alt=\"{1}\"/>", new object[2] { text6, text5 });
			writer.Write(string.Format(CultureInfo.InvariantCulture, "<a evtid=\"add_resource\" title=\"{1}\" href=\"javascript:void(0);\">{0} {1}</a>", new object[2] { text7, text5 }));
			writer.RenderEndTag();
		}
		writer.RenderEndTag();
		writer.RenderEndTag();
	}
}
