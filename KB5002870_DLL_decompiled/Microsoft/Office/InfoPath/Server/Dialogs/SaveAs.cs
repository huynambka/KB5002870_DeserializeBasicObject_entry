using System;
using System.Text;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.Dialogs;

[Serializable]
internal class SaveAs : BaseDialog
{
	internal enum SaveMessageColor
	{
		Normal,
		Red
	}

	internal enum SpecialValueDerived
	{
		ErrorMessage = 10,
		SaveFolder,
		SuggestedFileName,
		RedErrorMessage,
		SaveFolderTitle
	}

	private string _errorMessage;

	private SaveMessageColor _saveMessageColor;

	private string _saveFolder;

	private string _saveFolderTitle;

	private string _suggestedFileName;

	internal static DialogManifest SaveAsManifest = DialogManifest.GetDialogManifest("SaveAs");

	internal override DialogManifest DialogManifest => SaveAsManifest;

	internal override uint Height => 220u;

	internal override uint Width => 500u;

	internal override string ControlToFocus => "dialog_saveas_filename";

	internal SaveAs()
	{
		Initialize(string.Empty, SaveMessageColor.Normal, string.Empty, string.Empty);
	}

	internal SaveAs(string errorMessage, SaveMessageColor saveMessageColor, string saveFolder, string suggestedFileName)
	{
		Initialize(errorMessage, saveMessageColor, saveFolder, suggestedFileName);
	}

	private void Initialize(string errorMessage, SaveMessageColor saveMessageColor, string saveFolder, string suggestedFileName)
	{
		_errorMessage = errorMessage;
		_saveMessageColor = saveMessageColor;
		_saveFolderTitle = saveFolder;
		_saveFolder = saveFolder;
		_suggestedFileName = suggestedFileName;
		_title = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.SaveAsDialogTitle);
		if (_saveFolder.Length > 48)
		{
			_saveFolder = _saveFolder.Substring(0, 44) + "...";
		}
		_saveFolder = "[" + _saveFolder + "]";
		base.Buttons.Add(new DialogButton(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.Save), "this.setAttribute('disabled','true');Dialog.Save(document.getElementById('dialog_saveas_filename').value,document.getElementById('dialog_saveas_filename').value=='',false);", terminating: false, defaultButton: true));
		base.Buttons.Add(new DialogButton(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.AlertButtonCancel), "", terminating: true, defaultButton: false));
	}

	internal override void RenderDialogBody(DialogTemplateWriter writer, BrowserType browserType)
	{
		writer.WriteStartElement(HtmlElement.Div);
		writer.WriteStartAttribute(HtmlAttribute.Style);
		writer.WriteAttributeValue("overflow:hidden;margin-bottom:10px;");
		writer.WriteSpecialAttributeValue(13, HtmlEncodingType.NoEncoding);
		writer.WriteEndAttribute();
		writer.WriteSpecialElementValue(10, HtmlEncodingType.NoEncoding);
		writer.WriteEndElement();
		writer.WriteStartElement(HtmlElement.Table);
		writer.WriteAttribute(HtmlAttribute.Cellpadding, "0px");
		writer.WriteAttribute(HtmlAttribute.Cellspacing, "0px");
		writer.WriteAttribute(HtmlAttribute.Class, "DialogLayoutTable");
		writer.WriteStartElement(HtmlElement.TBody);
		writer.WriteStartElement(HtmlElement.TR);
		writer.WriteStartElement(HtmlElement.TD);
		writer.WriteAttribute(HtmlAttribute.Style, "font-weight:bold;padding-top:5px;padding-bottom:5px;width:150px;");
		writer.WriteElementValue(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.SaveAsDialogFileName));
		writer.WriteStartElement(HtmlElement.Span);
		writer.WriteAttribute(HtmlAttribute.Style, "color:Red;font-size:8pt;");
		writer.WriteElementValue("*");
		writer.WriteEndElement();
		writer.WriteEndElement();
		writer.WriteStartElement(HtmlElement.TD);
		writer.WriteAttribute(HtmlAttribute.Style, "color:#333333;font-weight:bold;padding-top:5px;padding-bottom:5px;");
		writer.WriteStartElement(HtmlElement.Input);
		writer.WriteAttribute(HtmlAttribute.Id, "dialog_saveas_filename");
		writer.WriteAttribute(HtmlAttribute.Type, "text");
		writer.WriteAttribute(HtmlAttribute.Style, "width:280px;");
		writer.WriteAttribute(HtmlAttribute.Title, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.SaveAsDialogFileName));
		writer.WriteStartAttribute(HtmlAttribute.Value);
		writer.WriteSpecialAttributeValue(12, HtmlEncodingType.NoEncoding);
		writer.WriteEndAttribute();
		if (browserType == BrowserType.Netscape)
		{
			writer.WriteAttribute(HtmlAttribute.AutoComplete, "off");
		}
		writer.WriteEndElement();
		writer.WriteEndElement();
		writer.WriteEndElement();
		writer.WriteStartElement(HtmlElement.TR);
		writer.WriteStartElement(HtmlElement.TD);
		writer.WriteAttribute(HtmlAttribute.Style, "font-weight:bold;padding-top:5px;padding-bottom:5px;width:150px;");
		writer.WriteElementValue(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.SaveAsDialogSaveIn));
		writer.WriteEndElement();
		writer.WriteStartElement(HtmlElement.TD);
		writer.WriteAttribute(HtmlAttribute.Style, "color:#333333;font-weight:bold;padding-top:5px;padding-bottom:5px;");
		writer.WriteStartAttribute(HtmlAttribute.Title);
		writer.WriteSpecialAttributeValue(14, HtmlEncodingType.NoEncoding);
		writer.WriteEndAttribute();
		writer.WriteSpecialElementValue(11, HtmlEncodingType.NoEncoding);
		writer.WriteEndElement();
		writer.WriteEndElement();
		writer.WriteEndElement();
		writer.WriteEndElement();
	}

	protected override void RenderGetDialogDataFunctionBodyContents(StringBuilder stringBuilder)
	{
		BaseDialog.RenderSpecialValueStringDefinition(stringBuilder, 10, _errorMessage);
		BaseDialog.RenderSpecialValueStringDefinition(stringBuilder, 11, _saveFolder);
		BaseDialog.RenderSpecialValueStringDefinition(stringBuilder, 12, _suggestedFileName);
		BaseDialog.RenderSpecialValueStringDefinition(stringBuilder, 13, (_saveMessageColor == SaveMessageColor.Red) ? "color:red;" : "");
		BaseDialog.RenderSpecialValueStringDefinition(stringBuilder, 14, _saveFolderTitle);
	}
}
