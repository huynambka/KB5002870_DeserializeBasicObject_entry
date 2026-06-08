using System;
using System.Text;
using System.Web.UI;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages;

internal sealed class ClientSideToolPart : ToolPart
{
	public const string ToolpartQualifier = "ClientSideToolPart";

	public const string ContentField = "ClientSideToolPartData";

	public const string IdField = "ClientSideToolPartId";

	private const string ConfigureButtonEventHandler = "javascript:if (window.moduleLoaderPromise) {{\r\n                   window.moduleLoaderPromise.then(function(application) {{\r\n                     application.configureStart('{0}', '{1}');\r\n                   }});\r\n                 }}\r\n                 else {{\r\n                   console.error('Cannot configure start because client side application promise is not loaded.');\r\n                 }}";

	private string configureButton;

	private static readonly Guid scriptEncodeKillSwitch = new Guid("{6FABDF7B-F778-4E02-8A1B-AC84B39323A9}");

	private ClientSideWebPart clientSideWebPart;

	public ClientSideToolPart()
	{
		Title = WebPartPageResource.GetString("ClientSideToolPartCaption");
	}

	private string CreateConfigureButton(string buttonText)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<input type=\"button\" class=\"UserButton\" data-sp-webpart-id=\"");
		stringBuilder.Append(clientSideWebPart.ClientSideWebPartId);
		stringBuilder.Append("\" style =\"width:140px;\" value=\"");
		stringBuilder.Append(SPHttpUtility.HtmlEncode(buttonText));
		stringBuilder.Append("\" onclick=\"");
		string valueToEncode = (SPKillSwitch.IsActivated(scriptEncodeKillSwitch, "3/16/2018", "Prevent xss attack because we don't encode properly") ? $"javascript:if (window.moduleLoaderPromise) {{\r\n                   window.moduleLoaderPromise.then(function(application) {{\r\n                     application.configureStart('{clientSideWebPart.ID}', '{SPHttpUtility.HtmlEncode(clientSideWebPart.Title)}');\r\n                   }});\r\n                 }}\r\n                 else {{\r\n                   console.error('Cannot configure start because client side application promise is not loaded.');\r\n                 }}" : $"javascript:if (window.moduleLoaderPromise) {{\r\n                   window.moduleLoaderPromise.then(function(application) {{\r\n                     application.configureStart('{clientSideWebPart.ID}', '{SPHttpUtility.EcmaScriptStringLiteralEncode(clientSideWebPart.Title)}');\r\n                   }});\r\n                 }}\r\n                 else {{\r\n                   console.error('Cannot configure start because client side application promise is not loaded.');\r\n                 }}");
		stringBuilder.Append(SPHttpUtility.NoEncode(valueToEncode));
		stringBuilder.Append("\" />");
		return stringBuilder.ToString();
	}

	protected override void CreateChildControls()
	{
		clientSideWebPart = (ClientSideWebPart)base.ParentToolPane.SelectedAspWebPart;
		configureButton = CreateConfigureButton(WebPartPageResource.GetString("ConfigureButton"));
		base.CreateChildControls();
	}

	public sealed override void ApplyChanges()
	{
		EnsureChildControls();
		clientSideWebPart.SetClientSideWebPartDataFromClient(SPRequestParameterUtility.GetValue<string>(Page.Request, "ClientSideToolPartData", SPRequestParameterSource.Form));
	}

	protected override void RenderToolPart(HtmlTextWriter output)
	{
		SPPageContentManager.RegisterHiddenField(Page, "ClientSideToolPartData", clientSideWebPart.ClientSideWebPartData);
		SPPageContentManager.RegisterHiddenField(Page, "ClientSideToolPartId", clientSideWebPart.ClientSideWebPartId.ToString());
		output.AddAttribute(HtmlTextWriterAttribute.Class, "UserGeneric", fEncode: false);
		output.AddStyleAttribute(HtmlTextWriterStyle.Width, "240px");
		output.RenderBeginTag(HtmlTextWriterTag.Div);
		output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionHead", fEncode: false);
		output.AddStyleAttribute(HtmlTextWriterStyle.FontWeight, "bold");
		output.RenderBeginTag(HtmlTextWriterTag.Div);
		output.WriteLine(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("ClientSideWebPartConfigureLiteral")));
		output.RenderEndTag();
		output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionBody", fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Div);
		output.AddAttribute(HtmlTextWriterAttribute.Class, "UserControlGroup", fEncode: false);
		output.AddStyleAttribute("padding-bottom", "15px");
		output.RenderBeginTag(HtmlTextWriterTag.Div);
		output.WriteLine(SPHttpUtility.NoEncode(configureButton));
		output.RenderEndTag();
		output.RenderEndTag();
		output.RenderEndTag();
	}
}
