using System;
using System.Globalization;
using System.Web.UI;

namespace Microsoft.SharePoint.ApplicationPages.Calendar
{
	// Token: 0x02000D34 RID: 3380
	internal static class EntityRenderer
	{
		// Token: 0x06009058 RID: 36952 RVA: 0x003E8EFC File Offset: 0x003E70FC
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
				string @string = SPResource.GetString("CalendarRemoveEntityToolTip", new object[0]);
				string text2 = string.Format(CultureInfo.InvariantCulture, "<img border=\"0\" src=\"{0}\" alt=\"{1}\"/>", new object[] { text, @string }) + string.Format(CultureInfo.InvariantCulture, "<span class=\"ms-offscreen\">{0}</span>", new object[] { @string }) + string.Format(CultureInfo.InvariantCulture, "<span class=\"ms-offscreen\">{0}</span>", new object[] { "" });
				writer.Write(string.Format(CultureInfo.InvariantCulture, "<a evtid=\"entity_remove\" title=\"{1}\" class=\"ms-acal-remove\" href=\"javascript:void(0);\">{0}</a>", new object[] { text2, @string }));
			}
			writer.RenderEndTag();
			writer.RenderEndTag();
		}

		// Token: 0x06009059 RID: 36953 RVA: 0x003E9027 File Offset: 0x003E7227
		internal static void RenderEntityHeader(HtmlTextWriter writer)
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-acal-entity-cell");
			writer.RenderBeginTag(HtmlTextWriterTag.Th);
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			writer.Write("&#160;");
			writer.RenderEndTag();
			writer.RenderEndTag();
		}

		// Token: 0x0600905A RID: 36954 RVA: 0x003E9060 File Offset: 0x003E7260
		internal static void RenderSelector(HtmlTextWriter writer, bool people, bool resource, string layoutsFolder)
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-acal-entity-cell");
			writer.RenderBeginTag(HtmlTextWriterTag.Th);
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-acal-entity");
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			if (people)
			{
				writer.RenderBeginTag(HtmlTextWriterTag.Div);
				writer.Write(SPResource.GetString("CalendarAddPersonTitle", new object[0]));
				writer.RenderEndTag();
				writer.RenderBeginTag(HtmlTextWriterTag.Div);
				writer.AddAttribute(HtmlTextWriterAttribute.Type, "text");
				writer.AddAttribute(HtmlTextWriterAttribute.Title, SPResource.GetString("PeopleEditorTitle", new object[0]));
				writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-acal-entity-input ms-input");
				writer.RenderBeginTag(HtmlTextWriterTag.Input);
				writer.RenderEndTag();
				writer.RenderEndTag();
				writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-acal-entitybuttons");
				writer.RenderBeginTag(HtmlTextWriterTag.Div);
				string text = "/" + layoutsFolder + "/images/checknames.png";
				string text2 = "/" + layoutsFolder + "/images/addressbook.gif";
				string text3 = string.Format(CultureInfo.InvariantCulture, "<img border=\"0\" src=\"{0}\" alt=\"{1}\"/>", new object[]
				{
					text,
					SPResource.GetString("PeoplePickerCheckNamesToolTip", new object[0])
				});
				writer.Write(string.Format(CultureInfo.InvariantCulture, "<a evtid=\"resolve_entity\" title=\"{1}\" href=\"javascript:void(0);\">{0}</a>", new object[]
				{
					text3,
					SPResource.GetString("PeoplePickerCheckNamesToolTip", new object[0])
				}));
				string text4 = string.Format(CultureInfo.InvariantCulture, "<img border=\"0\" src=\"{0}\" alt=\"{1}\"/>", new object[]
				{
					text2,
					SPResource.GetString("PickerDialogBrowseButtonToolTip", new object[0])
				});
				writer.Write(string.Format(CultureInfo.InvariantCulture, "<a evtid=\"add_users\" title=\"{1}\" href=\"javascript:void(0);\">{0}</a>", new object[]
				{
					text4,
					SPResource.GetString("PickerDialogBrowseButtonToolTip", new object[0])
				}));
				writer.RenderEndTag();
			}
			if (resource)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-acal-entity-res");
				writer.RenderBeginTag(HtmlTextWriterTag.Div);
				string @string = SPResource.GetString("CalendarAddResourcesLinkTitle", new object[0]);
				string text5 = "/" + layoutsFolder + "/images/caladdres.png";
				string text6 = string.Format(CultureInfo.InvariantCulture, "<img border=\"0\" src=\"{0}\" alt=\"{1}\"/>", new object[] { text5, @string });
				writer.Write(string.Format(CultureInfo.InvariantCulture, "<a evtid=\"add_resource\" title=\"{1}\" href=\"javascript:void(0);\">{0} {1}</a>", new object[] { text6, @string }));
				writer.RenderEndTag();
			}
			writer.RenderEndTag();
			writer.RenderEndTag();
		}

		// Token: 0x040050DD RID: 20701
		private const string c_cssEntityCell = "ms-acal-entity-cell";

		// Token: 0x040050DE RID: 20702
		private const string c_cssEntityDiv = "ms-acal-entity";

		// Token: 0x040050DF RID: 20703
		private const string c_cssEntityButtonsDiv = "ms-acal-entitybuttons";

		// Token: 0x040050E0 RID: 20704
		private const string c_cssResourceSelectDiv = "ms-acal-entity-res";

		// Token: 0x040050E1 RID: 20705
		private const string c_cssEntityNameSpan = "ms-acal-entity-name";

		// Token: 0x040050E2 RID: 20706
		private const string c_cssEntityInput = "ms-acal-entity-input ms-input";

		// Token: 0x040050E3 RID: 20707
		private const string c_offscreenHtml = "<span class=\"ms-offscreen\">{0}</span>";

		// Token: 0x040050E4 RID: 20708
		private const string c_imageHtml = "<img border=\"0\" src=\"{0}\" alt=\"{1}\"/>";

		// Token: 0x040050E5 RID: 20709
		private const string c_removeAnchorHtml = "<a evtid=\"entity_remove\" title=\"{1}\" class=\"ms-acal-remove\" href=\"javascript:void(0);\">{0}</a>";

		// Token: 0x040050E6 RID: 20710
		private const string c_resourceAnchorHtml = "<a evtid=\"add_resource\" title=\"{1}\" href=\"javascript:void(0);\">{0} {1}</a>";

		// Token: 0x040050E7 RID: 20711
		private const string c_usersAnchorHtml = "<a evtid=\"add_users\" title=\"{1}\" href=\"javascript:void(0);\">{0}</a>";

		// Token: 0x040050E8 RID: 20712
		private const string c_resolveEntityAnchorHtml = "<a evtid=\"resolve_entity\" title=\"{1}\" href=\"javascript:void(0);\">{0}</a>";
	}
}
