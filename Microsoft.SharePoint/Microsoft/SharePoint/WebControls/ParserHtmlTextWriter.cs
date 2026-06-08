using System;
using System.Globalization;
using System.IO;
using System.Web.UI;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02000D8A RID: 3466
	internal sealed class ParserHtmlTextWriter : HtmlTextWriter
	{
		// Token: 0x17002CF9 RID: 11513
		// (get) Token: 0x060095A1 RID: 38305 RVA: 0x004029C1 File Offset: 0x00400BC1
		public string FormAction
		{
			get
			{
				return this._formAction;
			}
		}

		// Token: 0x17002CFA RID: 11514
		// (get) Token: 0x060095A2 RID: 38306 RVA: 0x004029C9 File Offset: 0x00400BC9
		public string FormEnctype
		{
			get
			{
				return this._formEnctype;
			}
		}

		// Token: 0x17002CFB RID: 11515
		// (get) Token: 0x060095A3 RID: 38307 RVA: 0x004029D1 File Offset: 0x00400BD1
		public string StyleSheet
		{
			get
			{
				return this._stringCss.ToString();
			}
		}

		// Token: 0x060095A4 RID: 38308 RVA: 0x004029DE File Offset: 0x00400BDE
		public ParserHtmlTextWriter(TextWriter writer)
			: base(writer)
		{
			this._stringCss = new StringWriter(CultureInfo.CurrentCulture);
		}

		// Token: 0x060095A5 RID: 38309 RVA: 0x004029F7 File Offset: 0x00400BF7
		public override void RenderBeginTag(HtmlTextWriterTag tagKey)
		{
			base.RenderBeginTag(tagKey);
			if (HtmlTextWriterTag.Head == tagKey)
			{
				this._writingHead = true;
				return;
			}
			if (HtmlTextWriterTag.Style == tagKey)
			{
				this._writingStyle = true;
			}
		}

		// Token: 0x060095A6 RID: 38310 RVA: 0x00402A19 File Offset: 0x00400C19
		public override void RenderEndTag()
		{
			if (HtmlTextWriterTag.Head == base.TagKey)
			{
				this._writingHead = false;
			}
			else if (HtmlTextWriterTag.Style == base.TagKey)
			{
				this._writingStyle = false;
			}
			base.RenderEndTag();
		}

		// Token: 0x060095A7 RID: 38311 RVA: 0x00402A48 File Offset: 0x00400C48
		public override void WriteBeginTag(string tagName)
		{
			base.WriteBeginTag(tagName);
			this._writingForm = "form" == tagName;
			if (!this._writingHead)
			{
				this._writingHead = "head" == tagName;
			}
			if (!this._writingStyle)
			{
				this._writingStyle = "style" == tagName;
			}
		}

		// Token: 0x060095A8 RID: 38312 RVA: 0x00402AA0 File Offset: 0x00400CA0
		public override void WriteEndTag(string tagName)
		{
			base.WriteEndTag(tagName);
			this._writingForm = false;
			if (this._writingHead && "head" == tagName)
			{
				this._writingHead = false;
			}
			if (this._writingStyle && "style" == tagName)
			{
				this._writingStyle = false;
			}
		}

		// Token: 0x060095A9 RID: 38313 RVA: 0x00402AF3 File Offset: 0x00400CF3
		public override void Write(string s)
		{
			base.Write(s);
			if (this._writingHead && this._writingStyle)
			{
				this._stringCss.Write(s);
			}
		}

		// Token: 0x060095AA RID: 38314 RVA: 0x00402B18 File Offset: 0x00400D18
		public override void Write(char c)
		{
			base.Write(c);
			if (this._writingHead && this._writingStyle)
			{
				this._stringCss.Write(c);
			}
		}

		// Token: 0x060095AB RID: 38315 RVA: 0x00402B3D File Offset: 0x00400D3D
		public override void WriteLine(string s)
		{
			base.WriteLine(s);
			if (this._writingHead && this._writingStyle)
			{
				this._stringCss.WriteLine(s);
			}
		}

		// Token: 0x060095AC RID: 38316 RVA: 0x00402B62 File Offset: 0x00400D62
		public override void WriteAttribute(string name, string value, bool fEncode)
		{
			base.WriteAttribute(name, value, fEncode);
			if (this._writingForm)
			{
				if (name == "action")
				{
					this._formAction = value;
					return;
				}
				if (name == "enctype")
				{
					this._formEnctype = value;
				}
			}
		}

		// Token: 0x04005358 RID: 21336
		private bool _writingForm;

		// Token: 0x04005359 RID: 21337
		private string _formAction;

		// Token: 0x0400535A RID: 21338
		private string _formEnctype;

		// Token: 0x0400535B RID: 21339
		private bool _writingHead;

		// Token: 0x0400535C RID: 21340
		private bool _writingStyle;

		// Token: 0x0400535D RID: 21341
		private StringWriter _stringCss;
	}
}
