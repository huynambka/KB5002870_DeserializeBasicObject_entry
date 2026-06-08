using System;
using System.Web.UI.MobileControls;

namespace Microsoft.SharePoint.Portal.MobileControls;

[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
internal interface IMobileControlCreator
{
	LiteralText CreateLiteralTextControl(string text, bool breakAfter);

	Label CreateLabelControl(string text, bool bold, bool breakAfter);

	TextBox CreateTextBoxControl(string text, bool breakAfter);

	TextBox CreateTextBoxControl(string text, string id, bool breakAfter);

	Link CreateLinkControl(string text, string url, bool bold, bool breakAfter, bool encodeUrl);

	Command CreateButtonControl(string text, bool breakAfter, EventHandler clickHandler);

	Image CreateImageControl(string imageUrl, bool breakAfter);

	TextView CreateTextViewControl(string text, bool bold, bool breakAfter);

	MobileControl CreatePhoneControl(string number, bool bold, bool breakAfter);

	Link CreateEmailControl(string text, string address, bool bold, bool breakAfter);

	Panel CreateLabeledValueControl(string text, string value, bool boldLabel, bool breakAfter);

	Panel CreateFormattedControls(bool breakAfter, string format, params MobileControl[] controls);

	MobileControl InstantiateTemplatedControl(string templateName);
}
