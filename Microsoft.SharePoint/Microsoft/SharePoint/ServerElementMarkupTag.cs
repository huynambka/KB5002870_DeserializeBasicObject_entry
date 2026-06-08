using System;
using Microsoft.SharePoint.WebPartPages;
using Microsoft.Web.Design.Server;

namespace Microsoft.SharePoint
{
	// Token: 0x020016AC RID: 5804
	internal class ServerElementMarkupTag : IServerElementMarkup
	{
		// Token: 0x0600EC3E RID: 60478 RVA: 0x005C7669 File Offset: 0x005C5869
		public ServerElementMarkupTag(TagParser tagParser)
		{
			this._tagParser = tagParser;
		}

		// Token: 0x17004840 RID: 18496
		// (get) Token: 0x0600EC3F RID: 60479 RVA: 0x005C7678 File Offset: 0x005C5878
		public TagParser TagParser
		{
			get
			{
				return this._tagParser;
			}
		}

		// Token: 0x0600EC40 RID: 60480 RVA: 0x005C7680 File Offset: 0x005C5880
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

		// Token: 0x0600EC41 RID: 60481 RVA: 0x005C76F0 File Offset: 0x005C58F0
		void IServerElementMarkup.AddAttribute(string name, string value)
		{
			this._tagParser.ModifyAttribute(name, value, false);
		}

		// Token: 0x17004841 RID: 18497
		// (get) Token: 0x0600EC42 RID: 60482 RVA: 0x005C7701 File Offset: 0x005C5901
		string IServerElementMarkup.InnerHtml
		{
			get
			{
				if (this._tagParser.IsEmpty)
				{
					return string.Empty;
				}
				return this._tagParser.InnerHtml;
			}
		}

		// Token: 0x17004842 RID: 18498
		// (get) Token: 0x0600EC43 RID: 60483 RVA: 0x005C7721 File Offset: 0x005C5921
		string IServerElementMarkup.OuterHtml
		{
			get
			{
				if (this._tagParser.IsEmpty)
				{
					return this._tagParser.TagText;
				}
				return this._tagParser.OuterHtml;
			}
		}

		// Token: 0x17004843 RID: 18499
		// (get) Token: 0x0600EC44 RID: 60484 RVA: 0x005C7747 File Offset: 0x005C5947
		string IServerElementMarkup.TagName
		{
			get
			{
				return this._tagParser.Name;
			}
		}

		// Token: 0x04009469 RID: 37993
		private TagParser _tagParser;
	}
}
