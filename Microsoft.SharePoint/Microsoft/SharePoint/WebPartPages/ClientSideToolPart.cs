using System;
using System.Text;
using System.Web.UI;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002E18 RID: 11800
	internal sealed class ClientSideToolPart : ToolPart
	{
		// Token: 0x0601C910 RID: 117008 RVA: 0x009C07D1 File Offset: 0x009BE9D1
		public ClientSideToolPart()
		{
			this.Title = WebPartPageResource.GetString("ClientSideToolPartCaption");
		}

		// Token: 0x0601C911 RID: 117009 RVA: 0x009C07EC File Offset: 0x009BE9EC
		private string CreateConfigureButton(string buttonText)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<input type=\"button\" class=\"UserButton\" data-sp-webpart-id=\"");
			stringBuilder.Append(this.clientSideWebPart.ClientSideWebPartId);
			stringBuilder.Append("\" style =\"width:140px;\" value=\"");
			stringBuilder.Append(SPHttpUtility.HtmlEncode(buttonText));
			stringBuilder.Append("\" onclick=\"");
			string text;
			if (!SPKillSwitch.IsActivated(ClientSideToolPart.scriptEncodeKillSwitch, "3/16/2018", "Prevent xss attack because we don't encode properly"))
			{
				text = string.Format("javascript:if (window.moduleLoaderPromise) {{\r\n                   window.moduleLoaderPromise.then(function(application) {{\r\n                     application.configureStart('{0}', '{1}');\r\n                   }});\r\n                 }}\r\n                 else {{\r\n                   console.error('Cannot configure start because client side application promise is not loaded.');\r\n                 }}", this.clientSideWebPart.ID, SPHttpUtility.EcmaScriptStringLiteralEncode(this.clientSideWebPart.Title));
			}
			else
			{
				text = string.Format("javascript:if (window.moduleLoaderPromise) {{\r\n                   window.moduleLoaderPromise.then(function(application) {{\r\n                     application.configureStart('{0}', '{1}');\r\n                   }});\r\n                 }}\r\n                 else {{\r\n                   console.error('Cannot configure start because client side application promise is not loaded.');\r\n                 }}", this.clientSideWebPart.ID, SPHttpUtility.HtmlEncode(this.clientSideWebPart.Title));
			}
			stringBuilder.Append(SPHttpUtility.NoEncode(text));
			stringBuilder.Append("\" />");
			return stringBuilder.ToString();
		}

		// Token: 0x0601C912 RID: 117010 RVA: 0x009C08CA File Offset: 0x009BEACA
		protected override void CreateChildControls()
		{
			this.clientSideWebPart = (ClientSideWebPart)base.ParentToolPane.SelectedAspWebPart;
			this.configureButton = this.CreateConfigureButton(WebPartPageResource.GetString("ConfigureButton"));
			base.CreateChildControls();
		}

		// Token: 0x0601C913 RID: 117011 RVA: 0x009C08FE File Offset: 0x009BEAFE
		public sealed override void ApplyChanges()
		{
			this.EnsureChildControls();
			this.clientSideWebPart.SetClientSideWebPartDataFromClient(SPRequestParameterUtility.GetValue<string>(this.Page.Request, "ClientSideToolPartData", SPRequestParameterSource.Form));
		}

		// Token: 0x0601C914 RID: 117012 RVA: 0x009C0928 File Offset: 0x009BEB28
		protected override void RenderToolPart(HtmlTextWriter output)
		{
			SPPageContentManager.RegisterHiddenField(this.Page, "ClientSideToolPartData", this.clientSideWebPart.ClientSideWebPartData);
			SPPageContentManager.RegisterHiddenField(this.Page, "ClientSideToolPartId", this.clientSideWebPart.ClientSideWebPartId.ToString());
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserGeneric", false);
			output.AddStyleAttribute(HtmlTextWriterStyle.Width, "240px");
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionHead", false);
			output.AddStyleAttribute(HtmlTextWriterStyle.FontWeight, "bold");
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			output.WriteLine(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("ClientSideWebPartConfigureLiteral")));
			output.RenderEndTag();
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionBody", false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserControlGroup", false);
			output.AddStyleAttribute("padding-bottom", "15px");
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			output.WriteLine(SPHttpUtility.NoEncode(this.configureButton));
			output.RenderEndTag();
			output.RenderEndTag();
			output.RenderEndTag();
		}

		// Token: 0x04017CD7 RID: 97495
		public const string ToolpartQualifier = "ClientSideToolPart";

		// Token: 0x04017CD8 RID: 97496
		public const string ContentField = "ClientSideToolPartData";

		// Token: 0x04017CD9 RID: 97497
		public const string IdField = "ClientSideToolPartId";

		// Token: 0x04017CDA RID: 97498
		private const string ConfigureButtonEventHandler = "javascript:if (window.moduleLoaderPromise) {{\r\n                   window.moduleLoaderPromise.then(function(application) {{\r\n                     application.configureStart('{0}', '{1}');\r\n                   }});\r\n                 }}\r\n                 else {{\r\n                   console.error('Cannot configure start because client side application promise is not loaded.');\r\n                 }}";

		// Token: 0x04017CDB RID: 97499
		private string configureButton;

		// Token: 0x04017CDC RID: 97500
		private static readonly Guid scriptEncodeKillSwitch = new Guid("{6FABDF7B-F778-4E02-8A1B-AC84B39323A9}");

		// Token: 0x04017CDD RID: 97501
		private ClientSideWebPart clientSideWebPart;
	}
}
