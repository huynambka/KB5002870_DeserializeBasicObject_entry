using System;
using Microsoft.SharePoint.WebPartPages;
using Microsoft.Web.Design.Server;

namespace Microsoft.SharePoint
{
	// Token: 0x020016AD RID: 5805
	internal class ServerElementMarkupSource : IServerElementMarkup
	{
		// Token: 0x0600EC45 RID: 60485 RVA: 0x005C7754 File Offset: 0x005C5954
		public ServerElementMarkupSource(string source)
		{
			this._source = source;
			int length = this._source.Length;
			int num = 0;
			while (num + 1 < length && this._source[num] == '<' && this._source[num + 1] == '%')
			{
				num += 2;
				while (num + 1 < length && (this._source[num] != '%' || this._source[num + 1] != '>'))
				{
					num++;
				}
				if (num + 1 >= length)
				{
					break;
				}
				num += 2;
				while (num < length && char.IsWhiteSpace(this._source[num]))
				{
					num++;
				}
				if (num >= length)
				{
					break;
				}
			}
			if (num + 1 < length && this._source[num] == '<' && this._source[num] != '%')
			{
				this._registerDirectiveBlob = this._source.Substring(0, num);
				this._webPartMarkup = this._source.Substring(num, length - num);
			}
			else
			{
				this._registerDirectiveBlob = string.Empty;
				this._webPartMarkup = this._source;
			}
			this._tagParser = new TagParser(this._webPartMarkup, 0);
			this._restOfTheMarkup = EditingPageParser.GetMarkupAfterTag(this._webPartMarkup, this._tagParser);
			this._tagParser.ParseName();
		}

		// Token: 0x17004844 RID: 18500
		// (get) Token: 0x0600EC46 RID: 60486 RVA: 0x005C78A3 File Offset: 0x005C5AA3
		public string RegisterDirectiveBlob
		{
			get
			{
				if (this._registerDirectiveBlob == null)
				{
					return string.Empty;
				}
				return this._registerDirectiveBlob;
			}
		}

		// Token: 0x17004845 RID: 18501
		// (get) Token: 0x0600EC47 RID: 60487 RVA: 0x005C78B9 File Offset: 0x005C5AB9
		// (set) Token: 0x0600EC48 RID: 60488 RVA: 0x005C78CF File Offset: 0x005C5ACF
		public string WebPartMarkup
		{
			get
			{
				if (this._webPartMarkup == null)
				{
					return string.Empty;
				}
				return this._webPartMarkup;
			}
			set
			{
				this._webPartMarkup = value;
			}
		}

		// Token: 0x17004846 RID: 18502
		// (get) Token: 0x0600EC49 RID: 60489 RVA: 0x005C78D8 File Offset: 0x005C5AD8
		// (set) Token: 0x0600EC4A RID: 60490 RVA: 0x005C78EE File Offset: 0x005C5AEE
		public string MarkupAfterTag
		{
			get
			{
				if (this._restOfTheMarkup == null)
				{
					return string.Empty;
				}
				return this._restOfTheMarkup;
			}
			set
			{
				this._restOfTheMarkup = value;
			}
		}

		// Token: 0x17004847 RID: 18503
		// (get) Token: 0x0600EC4B RID: 60491 RVA: 0x005C78F7 File Offset: 0x005C5AF7
		public TagParser TagParser
		{
			get
			{
				return this._tagParser;
			}
		}

		// Token: 0x0600EC4C RID: 60492 RVA: 0x005C7900 File Offset: 0x005C5B00
		string IServerElementMarkup.GetAttribute(string attributeName)
		{
			if (this._tagParser.ParseAttributes())
			{
				try
				{
					string text = this._tagParser.Attributes[attributeName] as string;
					if (text == null)
					{
						return string.Empty;
					}
					return text;
				}
				catch (NotSupportedException)
				{
					return string.Empty;
				}
			}
			throw new WebPartPageUserException(SPResource.GetString("InvalidTagError", new object[0]));
		}

		// Token: 0x0600EC4D RID: 60493 RVA: 0x005C7970 File Offset: 0x005C5B70
		void IServerElementMarkup.AddAttribute(string name, string value)
		{
			this._tagParser.ModifyAttribute(name, value);
		}

		// Token: 0x17004848 RID: 18504
		// (get) Token: 0x0600EC4E RID: 60494 RVA: 0x005C7980 File Offset: 0x005C5B80
		string IServerElementMarkup.InnerHtml
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x17004849 RID: 18505
		// (get) Token: 0x0600EC4F RID: 60495 RVA: 0x005C7987 File Offset: 0x005C5B87
		string IServerElementMarkup.OuterHtml
		{
			get
			{
				return this._webPartMarkup;
			}
		}

		// Token: 0x1700484A RID: 18506
		// (get) Token: 0x0600EC50 RID: 60496 RVA: 0x005C798F File Offset: 0x005C5B8F
		string IServerElementMarkup.TagName
		{
			get
			{
				return this._tagParser.Name;
			}
		}

		// Token: 0x0400946A RID: 37994
		private string _source;

		// Token: 0x0400946B RID: 37995
		private string _webPartMarkup;

		// Token: 0x0400946C RID: 37996
		private string _restOfTheMarkup;

		// Token: 0x0400946D RID: 37997
		private TagParser _tagParser;

		// Token: 0x0400946E RID: 37998
		private string _registerDirectiveBlob;
	}
}
