using System.Globalization;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal abstract class ToolbarImageButton : ToolbarButton
{
	protected abstract ServerFile Image { get; }

	internal ToolbarImageButton(Toolbar toolbar, string caption, string accessKey)
		: base(toolbar, caption, accessKey)
	{
	}

	internal override string Render(Document document, string formID, string verticalPosition, int order, string tabIndexAttribute, string accessKeyAttribute)
	{
		return string.Format(CultureInfo.InvariantCulture, "<span class=\"ToolbarButton\" onclick=\"return Toolbar.ExecuteAction('{13}', '{2}', event);\"><span style=\"vertical-align:middle;width:{9};height:{10};\" class=\"ToolbarButtonImage\" onclick=\"return Toolbar.ExecuteAction('{13}', '{2}', event);\"><span style=\"position:relative;\" ><img alt=\"\" style=\"width:{9};height:{10}\" src=\"{11}\" /><span style=\"left:-{8}; top: -{12}; clip: rect({12} {15} {14} {8}); position:absolute\"><img alt=\"\" src=\"{0}\"/></span></span></span>&nbsp;<a style='display:inline-block;' id='{13}__toolbar_{3}_button{4}' {6} {7} buttonaction='{5}' onkeydown='KeyboardService.OnKeyDown(\"{13}\", event);' onfocus=\"Toolbar.OnFocus('{13}', this);\" onblur=\"Toolbar.OnBlur('{13}', this);\" class=\"ToolbarButtonAnchor\" href=\"#\" onclick=\"return Toolbar.ExecuteAction('{13}', '{2}', event);\">{1}</a></span>", UrlManager.GetFilePath(Image), ToolbarButton.GetCaptionHtml(base.Caption, base.AccessKey), Toolbar.ToolbarButtonActionNames[(int)Action], verticalPosition, order, Toolbar.ToolbarButtonActionNames[(int)Action], tabIndexAttribute, accessKeyAttribute, UrlManager.GetImageXOffset(Image), UrlManager.GetImageWidth(Image), UrlManager.GetImageHeight(Image), UrlManager.GetFilePath(ServerFile.BlankImage), UrlManager.GetImageYOffset(Image), formID, UrlManager.GetImageBottomYOffset(Image), UrlManager.GetImageRightXOffset(Image));
	}
}
