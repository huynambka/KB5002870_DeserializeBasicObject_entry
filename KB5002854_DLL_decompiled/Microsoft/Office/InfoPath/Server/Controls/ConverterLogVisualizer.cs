using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.InfoPath.Server.Controls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
public class ConverterLogVisualizer : Control
{
	internal enum Mode
	{
		Admin,
		IW
	}

	private bool _failed;

	private bool _hasEntries;

	private Dictionary<ConverterLogRenderGroup, List<ConverterLogEntry>> _groups;

	private static Dictionary<ConverterLogRenderGroup, ServerFile> _imageFiles = CreateImageFiles();

	private static Dictionary<ConverterLogRenderGroup, InfoPathResourceManager.Ids> _anchorText = CreateAnchorText();

	private static Dictionary<ConverterLogRenderGroup, InfoPathResourceManager.Ids> _columnHeaderText = CreateColumnHeaderText();

	private static Dictionary<ConverterLogRenderGroup, ServerFile> CreateImageFiles()
	{
		Dictionary<ConverterLogRenderGroup, ServerFile> dictionary = new Dictionary<ConverterLogRenderGroup, ServerFile>(2);
		dictionary.Add(ConverterLogRenderGroup.Error, ServerFile.VerifySolutionErrorImage);
		dictionary.Add(ConverterLogRenderGroup.Warning, ServerFile.VerifySolutionWarningImage);
		return dictionary;
	}

	private static Dictionary<ConverterLogRenderGroup, InfoPathResourceManager.Ids> CreateAnchorText()
	{
		Dictionary<ConverterLogRenderGroup, InfoPathResourceManager.Ids> dictionary = new Dictionary<ConverterLogRenderGroup, InfoPathResourceManager.Ids>(2);
		dictionary.Add(ConverterLogRenderGroup.Error, InfoPathResourceManager.Ids.ConverterLogVisualizerSummaryErrorsText);
		dictionary.Add(ConverterLogRenderGroup.Warning, InfoPathResourceManager.Ids.ConverterLogVisualizerSummaryWarningsText);
		return dictionary;
	}

	private static Dictionary<ConverterLogRenderGroup, InfoPathResourceManager.Ids> CreateColumnHeaderText()
	{
		Dictionary<ConverterLogRenderGroup, InfoPathResourceManager.Ids> dictionary = new Dictionary<ConverterLogRenderGroup, InfoPathResourceManager.Ids>(2);
		dictionary.Add(ConverterLogRenderGroup.Error, InfoPathResourceManager.Ids.ConverterLogVisualizerGroupTitleErrors);
		dictionary.Add(ConverterLogRenderGroup.Warning, InfoPathResourceManager.Ids.ConverterLogVisualizerGroupTitleWarnings);
		return dictionary;
	}

	internal ConverterLogVisualizer(ConverterLog converterLog)
	{
		_groups = new Dictionary<ConverterLogRenderGroup, List<ConverterLogEntry>>(EnumComparer.IntValue(ConverterLogRenderGroup.Error));
		_groups.Add(ConverterLogRenderGroup.Error, converterLog.GetEntriesByRenderGroupForWebUI(ConverterLogRenderGroup.Error));
		_groups.Add(ConverterLogRenderGroup.Warning, converterLog.GetEntriesByRenderGroupForWebUI(ConverterLogRenderGroup.Warning));
		_hasEntries = converterLog.Count > 0;
		_failed = _groups[ConverterLogRenderGroup.Error].Count > 0;
	}

	protected override void Render(HtmlTextWriter writer)
	{
		writer.RenderBeginTag(HtmlTextWriterTag.Div);
		RenderGroup(writer, ConverterLogRenderGroup.Error);
		RenderGroup(writer, ConverterLogRenderGroup.Warning);
		writer.RenderEndTag();
	}

	internal void Visualize(Mode mode, InputFormSection deploymentDetailsSection, Panel converterLogVisualizerPanel, Label successFailureLabel, Label errorsAndWarningsLabel)
	{
		if (_failed)
		{
			successFailureLabel.Text = SPHttpUtility.HtmlEncode(InfoPathResourceManager.GetString((mode == Mode.IW) ? InfoPathResourceManager.Ids.VerifyPageActivationReportFailureMessageIW : InfoPathResourceManager.Ids.VerifyPageActivationReportFailureMessageAdmin));
		}
		else
		{
			successFailureLabel.Text = SPHttpUtility.HtmlEncode(InfoPathResourceManager.GetString((mode == Mode.IW) ? InfoPathResourceManager.Ids.VerifyPageActivationReportSuccessMessageIW : InfoPathResourceManager.Ids.VerifyPageActivationReportSuccessMessageAdmin));
		}
		if (_hasEntries)
		{
			((Control)(object)deploymentDetailsSection).Visible = true;
			converterLogVisualizerPanel.Controls.Add(this);
			errorsAndWarningsLabel.Visible = true;
			errorsAndWarningsLabel.Text = SPHttpUtility.HtmlEncode(BuildHtmlMessage());
		}
		else
		{
			((Control)(object)deploymentDetailsSection).Visible = false;
			errorsAndWarningsLabel.Visible = false;
		}
	}

	internal int GetCount(ConverterLogRenderGroup group)
	{
		return _groups[group].Count;
	}

	private static string GetLocalizedTitle(ConverterLogRenderGroup group)
	{
		return InfoPathResourceManager.GetString(_columnHeaderText[group]);
	}

	private void RenderGroup(HtmlTextWriter writer, ConverterLogRenderGroup group)
	{
		if (GetCount(group) <= 0)
		{
			return;
		}
		RenderHeader(writer, group);
		foreach (ConverterLogEntry item in _groups[group])
		{
			RenderItem(writer, item, group);
		}
		RenderFooter(writer);
	}

	private static void RenderHeader(HtmlTextWriter writer, ConverterLogRenderGroup group)
	{
		writer.AddStyleAttribute(HtmlTextWriterStyle.Width, "100%");
		writer.RenderBeginTag(HtmlTextWriterTag.Table);
		writer.RenderBeginTag(HtmlTextWriterTag.Colgroup);
		writer.Write("<col style='width:24px;' /><col /><col style='width:150px;' />");
		writer.RenderEndTag();
		writer.RenderBeginTag(HtmlTextWriterTag.Tbody);
		writer.RenderBeginTag(HtmlTextWriterTag.Tr);
		RenderHeaderColumn(writer, " ");
		RenderHeaderColumn(writer, GetLocalizedTitle(group));
		RenderHeaderColumn(writer, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.ConverterLogVisualizerFileAndLineTitle));
		writer.RenderEndTag();
		writer.RenderEndTag();
	}

	private static void RenderHeaderColumn(HtmlTextWriter writer, string columnTitle)
	{
		writer.AddAttribute(HtmlTextWriterAttribute.Valign, "top");
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-vh2");
		writer.RenderBeginTag(HtmlTextWriterTag.Th);
		SPHttpUtility.HtmlEncode(columnTitle, (TextWriter)writer);
		writer.RenderEndTag();
	}

	private static void RenderFooter(HtmlTextWriter writer)
	{
		writer.RenderEndTag();
	}

	private static void RenderItem(HtmlTextWriter writer, ConverterLogEntry entry, ConverterLogRenderGroup group)
	{
		writer.RenderBeginTag(HtmlTextWriterTag.Tr);
		writer.AddAttribute(HtmlTextWriterAttribute.Valign, "top");
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-vb2");
		writer.RenderBeginTag(HtmlTextWriterTag.Td);
		RenderIcon(writer, group);
		writer.RenderEndTag();
		writer.AddAttribute(HtmlTextWriterAttribute.Valign, "top");
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-vb2");
		writer.RenderBeginTag(HtmlTextWriterTag.Td);
		string detailedMessage = entry.DetailedMessage;
		if (!string.IsNullOrEmpty(detailedMessage))
		{
			SPHttpUtility.HtmlEncode(detailedMessage, (TextWriter)writer);
		}
		else
		{
			SPHttpUtility.HtmlEncode(entry.ShortMessage, (TextWriter)writer);
		}
		writer.RenderEndTag();
		writer.AddAttribute(HtmlTextWriterAttribute.Valign, "top");
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-vb2");
		writer.RenderBeginTag(HtmlTextWriterTag.Td);
		writer.Write(entry.Location.BuildLocationInfo());
		writer.RenderEndTag();
		writer.RenderEndTag();
	}

	private static void RenderIcon(HtmlTextWriter writer, ConverterLogRenderGroup group)
	{
		string filePath = UrlManager.GetFilePath(_imageFiles[group]);
		writer.AddAttribute(HtmlTextWriterAttribute.Src, filePath);
		writer.RenderBeginTag(HtmlTextWriterTag.Img);
		writer.RenderEndTag();
	}

	private string BuildHtmlMessage()
	{
		string text = buildHyperLink(ConverterLogRenderGroup.Error);
		string text2 = buildHyperLink(ConverterLogRenderGroup.Warning);
		string text3 = null;
		InfoPathResourceManager.Ids eid = InfoPathResourceManager.Ids.IDS_Null;
		if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2))
		{
			string format = SPHttpUtility.HtmlEncode(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.ConverterLogVisualizerSummaryErrorsAndWarnings));
			text3 = string.Format(CultureInfo.CurrentUICulture, format, new object[2] { text, text2 });
			eid = InfoPathResourceManager.Ids.ConverterLogVisualizerSummaryWithErrors;
		}
		else if (!string.IsNullOrEmpty(text))
		{
			text3 = text;
			eid = InfoPathResourceManager.Ids.ConverterLogVisualizerSummaryWithErrors;
		}
		else if (!string.IsNullOrEmpty(text2))
		{
			text3 = text2;
			eid = InfoPathResourceManager.Ids.ConverterLogVisualizerSummary;
		}
		return string.Format(CultureInfo.CurrentUICulture, InfoPathResourceManager.GetString(eid), new object[1] { text3 });
	}

	private string buildHyperLink(ConverterLogRenderGroup group)
	{
		int count = GetCount(group);
		if (count > 0)
		{
			return SPHttpUtility.HtmlEncode(string.Format(CultureInfo.CurrentUICulture, InfoPathResourceManager.GetString(_anchorText[group]), new object[1] { count }));
		}
		return null;
	}
}
