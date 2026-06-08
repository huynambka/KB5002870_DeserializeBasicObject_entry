using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x02000196 RID: 406
	internal class MobileScriptManager
	{
		// Token: 0x0600179F RID: 6047 RVA: 0x00199869 File Offset: 0x00197A69
		public void RegisterNoScriptBlock(string codeBlock)
		{
			this.RegisterScript(codeBlock, MobileScriptManager.ScriptType.NoScriptBlock);
		}

		// Token: 0x060017A0 RID: 6048 RVA: 0x00199873 File Offset: 0x00197A73
		public void RegisterJavaScriptBlock(string codeBlock)
		{
			this.RegisterScript(codeBlock, MobileScriptManager.ScriptType.JavaScriptCodeBlock);
		}

		// Token: 0x060017A1 RID: 6049 RVA: 0x0019987D File Offset: 0x00197A7D
		public void RegisterJavaScriptExternalLink(string jsLink)
		{
			this.RegisterScript(jsLink, MobileScriptManager.ScriptType.JavaScriptExternalLink);
		}

		// Token: 0x060017A2 RID: 6050 RVA: 0x00199888 File Offset: 0x00197A88
		private void RegisterScript(string content, MobileScriptManager.ScriptType type)
		{
			if (string.IsNullOrWhiteSpace(content))
			{
				return;
			}
			if (!MobileScriptManager.IsScriptType(type))
			{
				return;
			}
			MobileScriptManager.ScriptObject scriptObject = new MobileScriptManager.ScriptObject();
			scriptObject.Content = content;
			scriptObject.Type = type;
			this.m_registeredJavaScriptList.Add(scriptObject);
		}

		// Token: 0x060017A3 RID: 6051 RVA: 0x001998C8 File Offset: 0x00197AC8
		public Control GetScriptContainer()
		{
			Control control = new Control();
			foreach (MobileScriptManager.ScriptObject scriptObject in this.m_registeredJavaScriptList)
			{
				if (MobileScriptManager.IsScriptType(scriptObject.Type) && !string.IsNullOrWhiteSpace(scriptObject.Content))
				{
					HtmlGenericControl htmlGenericControl = null;
					switch (scriptObject.Type)
					{
					case MobileScriptManager.ScriptType.JavaScriptCodeBlock:
						htmlGenericControl = new HtmlGenericControl("script");
						htmlGenericControl.Attributes.Add("type", "text/javascript");
						htmlGenericControl.InnerHtml = scriptObject.Content;
						break;
					case MobileScriptManager.ScriptType.JavaScriptExternalLink:
						htmlGenericControl = new HtmlGenericControl("script");
						htmlGenericControl.Attributes.Add("type", "text/javascript");
						htmlGenericControl.Attributes.Add("src", scriptObject.Content);
						break;
					case MobileScriptManager.ScriptType.NoScriptBlock:
						htmlGenericControl = new HtmlGenericControl("noscript");
						htmlGenericControl.InnerHtml = scriptObject.Content;
						break;
					}
					if (htmlGenericControl != null)
					{
						control.Controls.Add(htmlGenericControl);
					}
				}
			}
			this.m_registeredJavaScriptList.Clear();
			return control;
		}

		// Token: 0x060017A4 RID: 6052 RVA: 0x001999F8 File Offset: 0x00197BF8
		public string GetScriptString()
		{
			Control scriptContainer = this.GetScriptContainer();
			StringBuilder stringBuilder = new StringBuilder();
			scriptContainer.RenderControl(new HtmlTextWriter(new StringWriter(stringBuilder, CultureInfo.InvariantCulture)));
			return stringBuilder.ToString();
		}

		// Token: 0x060017A5 RID: 6053 RVA: 0x00199A30 File Offset: 0x00197C30
		private static bool IsScriptType(MobileScriptManager.ScriptType type)
		{
			switch (type)
			{
			case MobileScriptManager.ScriptType.JavaScriptCodeBlock:
			case MobileScriptManager.ScriptType.JavaScriptExternalLink:
			case MobileScriptManager.ScriptType.NoScriptBlock:
				return true;
			default:
				return false;
			}
		}

		// Token: 0x04000B00 RID: 2816
		private List<MobileScriptManager.ScriptObject> m_registeredJavaScriptList = new List<MobileScriptManager.ScriptObject>();

		// Token: 0x02000197 RID: 407
		private enum ScriptType
		{
			// Token: 0x04000B02 RID: 2818
			Unknown = -1,
			// Token: 0x04000B03 RID: 2819
			JavaScriptCodeBlock,
			// Token: 0x04000B04 RID: 2820
			JavaScriptExternalLink,
			// Token: 0x04000B05 RID: 2821
			NoScriptBlock
		}

		// Token: 0x02000198 RID: 408
		private sealed class ScriptObject
		{
			// Token: 0x17000611 RID: 1553
			// (get) Token: 0x060017A7 RID: 6055 RVA: 0x00199A69 File Offset: 0x00197C69
			// (set) Token: 0x060017A8 RID: 6056 RVA: 0x00199A71 File Offset: 0x00197C71
			public string Content
			{
				get
				{
					return this.m_content;
				}
				set
				{
					this.m_content = (string.IsNullOrWhiteSpace(value) ? string.Empty : value);
				}
			}

			// Token: 0x17000612 RID: 1554
			// (get) Token: 0x060017A9 RID: 6057 RVA: 0x00199A89 File Offset: 0x00197C89
			// (set) Token: 0x060017AA RID: 6058 RVA: 0x00199A91 File Offset: 0x00197C91
			public MobileScriptManager.ScriptType Type
			{
				get
				{
					return this.m_type;
				}
				set
				{
					if (!MobileScriptManager.IsScriptType(value))
					{
						return;
					}
					this.m_type = value;
				}
			}

			// Token: 0x04000B06 RID: 2822
			private string m_content = string.Empty;

			// Token: 0x04000B07 RID: 2823
			private MobileScriptManager.ScriptType m_type = MobileScriptManager.ScriptType.Unknown;
		}
	}
}
