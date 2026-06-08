using System;
using System.Collections;
using System.Collections.Specialized;
using System.Text;
using System.Web;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint
{
	// Token: 0x020016AA RID: 5802
	internal class TagParser
	{
		// Token: 0x0600EC11 RID: 60433 RVA: 0x005C63CB File Offset: 0x005C45CB
		public TagParser(string s, int tagStartPos)
			: this(s, tagStartPos, false, false)
		{
		}

		// Token: 0x0600EC12 RID: 60434 RVA: 0x005C63D8 File Offset: 0x005C45D8
		public TagParser(string s, int tagStartPos, bool ignoreDuplicateAttrs, bool shouldEnforceMaxLessThan)
		{
			this._ignoreDupAttrs = ignoreDuplicateAttrs;
			this._shouldEnforceMaxLessThan = shouldEnforceMaxLessThan;
			if (s[tagStartPos] == '<')
			{
				this._tagEnd = this.FindEndOfTag(s, tagStartPos);
				if (this._tagEnd != -1 && this._tagEnd - tagStartPos > 1)
				{
					this._pageContent = s;
					this._tagStart = tagStartPos;
					this.Init();
				}
			}
		}

		// Token: 0x0600EC13 RID: 60435 RVA: 0x005C6473 File Offset: 0x005C4673
		public TagParser(string s, int tagStartPos, bool ignoreDuplicateAttrs)
			: this(s, tagStartPos, ignoreDuplicateAttrs, false)
		{
		}

		// Token: 0x0600EC14 RID: 60436 RVA: 0x005C6480 File Offset: 0x005C4680
		private void Init()
		{
			bool flag = false;
			int num = this._tagEnd - this._tagStart + 1;
			this._contentStart = this._tagStart + 1;
			this._contentEnd = this._tagEnd - 1;
			this._type = TagParser.TagType.Begin;
			if (this._pageContent[this._tagStart] == '<' && this._pageContent[this._tagEnd] == '>' && num > 2)
			{
				char c = this._pageContent[this._contentStart];
				if (c != '!')
				{
					if (c != '%')
					{
						if (c != '/')
						{
							if (this._pageContent[this._contentEnd] == '/')
							{
								this._type = TagParser.TagType.Empty;
								this._contentEnd--;
							}
						}
						else
						{
							this._type = TagParser.TagType.End;
							this._contentStart++;
						}
					}
					else if (num >= 4 && this._pageContent[this._contentEnd] == '%')
					{
						this._type = TagParser.TagType.Asp;
						this._contentStart++;
						this._contentEnd--;
						char c2 = this._pageContent[this._contentStart];
						if (c2 != '-')
						{
							if (c2 != '@')
							{
								while (char.IsWhiteSpace(this._pageContent[this._contentStart]) && this._contentStart < this._contentEnd)
								{
									this._contentStart++;
								}
								if (this._pageContent[this._contentStart] == '@')
								{
									this._type = TagParser.TagType.AspDirective;
									flag = true;
								}
							}
							else
							{
								this._type = TagParser.TagType.AspDirective;
								flag = true;
							}
						}
						else if (num >= 8 && this._pageContent[this._contentStart + 1] == '-' && this._pageContent[this._contentEnd] == '-' && this._pageContent[this._contentEnd - 1] == '-')
						{
							this._contentStart += 2;
							this._contentEnd -= 2;
							this._type = TagParser.TagType.AspComment;
							flag = true;
						}
					}
				}
				else if (num >= 7 && this._pageContent[this._contentStart + 1] == '-' && this._pageContent[this._contentStart + 2] == '-' && this._pageContent[this._contentEnd] == '-' && this._pageContent[this._contentEnd - 1] == '-')
				{
					this._contentStart += 3;
					this._contentEnd -= 2;
					this._type = TagParser.TagType.HtmlComment;
					flag = true;
				}
			}
			if (flag)
			{
				while (char.IsWhiteSpace(this._pageContent[this._contentStart]))
				{
					if (this._contentStart >= this._contentEnd)
					{
						break;
					}
					this._contentStart++;
				}
			}
			while (char.IsWhiteSpace(this._pageContent[this._contentEnd]) && this._contentEnd >= this._contentStart)
			{
				this._contentEnd--;
			}
			if (this._contentStart > this._contentEnd)
			{
				this._tagStart = (this._tagEnd = (this._contentStart = (this._contentEnd = -1)));
				this._pageContent = null;
			}
		}

		// Token: 0x0600EC15 RID: 60437 RVA: 0x005C67F0 File Offset: 0x005C49F0
		private int FindEndOfTag(string s, int startPos)
		{
			int i = startPos + 1;
			int length = s.Length;
			char c = '\0';
			bool flag = false;
			int num = 0;
			if (length - startPos > 8 && s[startPos + 1] == '%' && s[startPos + 2] == '-' && s[startPos + 3] == '-')
			{
				for (i = startPos + 4; i < length - 3; i++)
				{
					if (s[i] == '-' && s[i + 1] == '-' && s[i + 2] == '%' && s[i + 3] == '>')
					{
						return i + 3;
					}
				}
				return -1;
			}
			while (i < length)
			{
				char c2 = s[i];
				if (c2 == '<' && this._shouldEnforceMaxLessThan)
				{
					num++;
					if (num > 100)
					{
						throw new WebPartPageUserException(SPResource.GetString("BadAspx", new object[0]));
					}
				}
				if (c == '\0' && c2 == '>')
				{
					break;
				}
				if (c == '\0' && (c2 == '"' || c2 == '\''))
				{
					c = c2;
				}
				else if (c2 == c)
				{
					c = '\0';
				}
				else if (c == '\0')
				{
					if ((c2 == 'r' || c2 == 'R') && i <= length - 13 && (s[i + 1] == 'u' || s[i + 1] == 'U') && (s[i + 2] == 'n' || s[i + 2] == 'N') && (s[i + 3] == 'a' || s[i + 3] == 'A') && (s[i + 4] == 't' || s[i + 4] == 'T'))
					{
						this._containsRunAt = true;
					}
					if (!flag && (this._nameStart == -1 || this._nameEnd == -1))
					{
						bool flag2 = this.IsValidTagNameChar(c2);
						if (!flag2 && this._nameStart == -1 && c2 != '%' && c2 != '@' && c2 != '/' && !char.IsWhiteSpace(c2))
						{
							flag = true;
						}
						else if (this._nameStart == -1 && flag2)
						{
							this._nameStart = i;
						}
						else if (this._nameStart > -1 && this._nameEnd == -1 && !flag2)
						{
							if (char.IsWhiteSpace(c2) || c2 == '/')
							{
								this._nameEnd = i - 1;
							}
							else
							{
								flag = true;
								this._nameStart = (this._nameEnd = -1);
							}
						}
					}
				}
				i++;
			}
			if (this._nameStart > -1 && this._nameEnd == -1)
			{
				this._nameEnd = i - 1;
			}
			if (i >= length)
			{
				return -1;
			}
			return i;
		}

		// Token: 0x17004829 RID: 18473
		// (get) Token: 0x0600EC16 RID: 60438 RVA: 0x005C6A4C File Offset: 0x005C4C4C
		public string TagText
		{
			get
			{
				switch (this._type)
				{
				case TagParser.TagType.None:
					return "";
				case TagParser.TagType.Begin:
					return "<" + this.Tag + ">";
				case TagParser.TagType.Empty:
					return "<" + this.Tag + "/>";
				case TagParser.TagType.End:
					return "</" + this.Tag + ">";
				case TagParser.TagType.Asp:
				case TagParser.TagType.AspDirective:
					return "<%" + this.Tag + "%>";
				case TagParser.TagType.AspComment:
					return "<%--" + this.Tag + "--%>";
				case TagParser.TagType.HtmlComment:
					return "<!--" + this.Tag + "-->";
				default:
					return null;
				}
			}
		}

		// Token: 0x1700482A RID: 18474
		// (get) Token: 0x0600EC17 RID: 60439 RVA: 0x005C6B16 File Offset: 0x005C4D16
		public string BeginTagText
		{
			get
			{
				if (!this.IsEmpty)
				{
					throw new InvalidOperationException();
				}
				return "<" + this.Tag + ">";
			}
		}

		// Token: 0x1700482B RID: 18475
		// (get) Token: 0x0600EC18 RID: 60440 RVA: 0x005C6B3B File Offset: 0x005C4D3B
		public string EndTagText
		{
			get
			{
				if (this.IsAspComment || this.IsAsp || this.IsEndTag)
				{
					throw new InvalidOperationException();
				}
				return "</" + this.Name + ">";
			}
		}

		// Token: 0x1700482C RID: 18476
		// (get) Token: 0x0600EC19 RID: 60441 RVA: 0x005C6B70 File Offset: 0x005C4D70
		public bool IsValidTag
		{
			get
			{
				return this._pageContent != null;
			}
		}

		// Token: 0x1700482D RID: 18477
		// (get) Token: 0x0600EC1A RID: 60442 RVA: 0x005C6B7E File Offset: 0x005C4D7E
		private string Tag
		{
			get
			{
				return this._pageContent.Substring(this._contentStart, this._contentEnd - this._contentStart + 1);
			}
		}

		// Token: 0x1700482E RID: 18478
		// (get) Token: 0x0600EC1B RID: 60443 RVA: 0x005C6BA0 File Offset: 0x005C4DA0
		// (set) Token: 0x0600EC1C RID: 60444 RVA: 0x005C6BA8 File Offset: 0x005C4DA8
		public TagParser MatchingTag
		{
			get
			{
				return this._matchingTag;
			}
			set
			{
				if (this._matchingTag != null)
				{
					throw new InvalidOperationException();
				}
				if (value != null)
				{
					this._matchingTag = value;
				}
			}
		}

		// Token: 0x1700482F RID: 18479
		// (get) Token: 0x0600EC1D RID: 60445 RVA: 0x005C6BC4 File Offset: 0x005C4DC4
		public string InnerHtml
		{
			get
			{
				if (this.IsEmpty)
				{
					return string.Empty;
				}
				TagParser tagParser;
				TagParser tagParser2;
				if (this.IsEndTag)
				{
					tagParser = this.MatchingTag;
					tagParser2 = this;
				}
				else
				{
					tagParser = this;
					tagParser2 = this.MatchingTag;
				}
				return this._pageContent.Substring(tagParser.EndPos + 1, tagParser2.StartPos - tagParser.EndPos - 1);
			}
		}

		// Token: 0x17004830 RID: 18480
		// (get) Token: 0x0600EC1E RID: 60446 RVA: 0x005C6C20 File Offset: 0x005C4E20
		public string OuterHtml
		{
			get
			{
				if (this.IsEmpty)
				{
					return this.TagText;
				}
				TagParser tagParser;
				TagParser tagParser2;
				if (this.IsEndTag)
				{
					tagParser = this.MatchingTag;
					tagParser2 = this;
				}
				else
				{
					tagParser = this;
					tagParser2 = this.MatchingTag;
				}
				return this._pageContent.Substring(tagParser.StartPos, tagParser2.EndPos - tagParser.StartPos + 1);
			}
		}

		// Token: 0x17004831 RID: 18481
		// (get) Token: 0x0600EC1F RID: 60447 RVA: 0x005C6C78 File Offset: 0x005C4E78
		public bool IsAsp
		{
			get
			{
				return this._type == TagParser.TagType.Asp || this._type == TagParser.TagType.AspComment || this._type == TagParser.TagType.AspDirective;
			}
		}

		// Token: 0x17004832 RID: 18482
		// (get) Token: 0x0600EC20 RID: 60448 RVA: 0x005C6C97 File Offset: 0x005C4E97
		public bool IsHtmlComment
		{
			get
			{
				return this._type == TagParser.TagType.HtmlComment;
			}
		}

		// Token: 0x17004833 RID: 18483
		// (get) Token: 0x0600EC21 RID: 60449 RVA: 0x005C6CA2 File Offset: 0x005C4EA2
		public bool IsAspComment
		{
			get
			{
				return this._type == TagParser.TagType.AspComment;
			}
		}

		// Token: 0x17004834 RID: 18484
		// (get) Token: 0x0600EC22 RID: 60450 RVA: 0x005C6CB0 File Offset: 0x005C4EB0
		public bool IsServerInclude
		{
			get
			{
				return this.IsHtmlComment && this._pageContent[this._contentStart] == '#' && this._contentEnd - this._contentStart >= 7 && string.Compare("include", 0, this._pageContent, this._contentStart + 1, 7, true) == 0;
			}
		}

		// Token: 0x17004835 RID: 18485
		// (get) Token: 0x0600EC23 RID: 60451 RVA: 0x005C6D0A File Offset: 0x005C4F0A
		public bool ContainsRunAt
		{
			get
			{
				return this._containsRunAt;
			}
		}

		// Token: 0x17004836 RID: 18486
		// (get) Token: 0x0600EC24 RID: 60452 RVA: 0x005C6D12 File Offset: 0x005C4F12
		public bool IsEmpty
		{
			get
			{
				return this._type == TagParser.TagType.Empty;
			}
		}

		// Token: 0x17004837 RID: 18487
		// (get) Token: 0x0600EC25 RID: 60453 RVA: 0x005C6D1D File Offset: 0x005C4F1D
		public bool IsEndTag
		{
			get
			{
				return this._type == TagParser.TagType.End;
			}
		}

		// Token: 0x17004838 RID: 18488
		// (get) Token: 0x0600EC26 RID: 60454 RVA: 0x005C6D28 File Offset: 0x005C4F28
		public TagParser.TagType Type
		{
			get
			{
				return this._type;
			}
		}

		// Token: 0x17004839 RID: 18489
		// (get) Token: 0x0600EC27 RID: 60455 RVA: 0x005C6D30 File Offset: 0x005C4F30
		public int StartPos
		{
			get
			{
				return this._tagStart;
			}
		}

		// Token: 0x1700483A RID: 18490
		// (get) Token: 0x0600EC28 RID: 60456 RVA: 0x005C6D38 File Offset: 0x005C4F38
		public int EndPos
		{
			get
			{
				return this._tagEnd;
			}
		}

		// Token: 0x1700483B RID: 18491
		// (get) Token: 0x0600EC29 RID: 60457 RVA: 0x005C6D40 File Offset: 0x005C4F40
		public bool IsDirective
		{
			get
			{
				return this._type == TagParser.TagType.AspDirective;
			}
		}

		// Token: 0x1700483C RID: 18492
		// (get) Token: 0x0600EC2A RID: 60458 RVA: 0x005C6D4C File Offset: 0x005C4F4C
		public string Name
		{
			get
			{
				if (this._tagName == null && this._nameStart > -1 && this._nameEnd > -1)
				{
					this._tagName = this._pageContent.Substring(this._nameStart, this._nameEnd - this._nameStart + 1);
				}
				return this._tagName;
			}
		}

		// Token: 0x1700483D RID: 18493
		// (get) Token: 0x0600EC2B RID: 60459 RVA: 0x005C6D9F File Offset: 0x005C4F9F
		private int NameLength
		{
			get
			{
				if (this._nameStart == -1 && this._nameEnd == -1)
				{
					return -1;
				}
				return this._nameEnd - this._nameStart + 1;
			}
		}

		// Token: 0x1700483E RID: 18494
		// (get) Token: 0x0600EC2C RID: 60460 RVA: 0x005C6DC4 File Offset: 0x005C4FC4
		public IDictionary Attributes
		{
			get
			{
				return this._attributes;
			}
		}

		// Token: 0x1700483F RID: 18495
		// (get) Token: 0x0600EC2D RID: 60461 RVA: 0x005C6DCC File Offset: 0x005C4FCC
		public bool ContainsDuplicateAttributes
		{
			get
			{
				return this._containsDuplicateAttributes;
			}
		}

		// Token: 0x0600EC2E RID: 60462 RVA: 0x005C6DD4 File Offset: 0x005C4FD4
		public bool ParseName()
		{
			if (!this.IsValidTag)
			{
				throw new HttpException(SPResource.GetString("InvalidTagError", new object[0]));
			}
			if (this.IsHtmlComment || this.IsAspComment)
			{
				return false;
			}
			if (this._nameStart == -1 || this._nameEnd == -1)
			{
				return false;
			}
			this._attributeStartPos = this.SkipWhiteSpace(this._nameEnd + 1);
			if (this._attributeStartPos == -1)
			{
				this._attributeStartPos = this._contentEnd + 1;
			}
			return true;
		}

		// Token: 0x0600EC2F RID: 60463 RVA: 0x005C6E51 File Offset: 0x005C5051
		public int CompareName(string name)
		{
			if (name.Length != this.NameLength)
			{
				return -1;
			}
			return string.Compare(this._pageContent, this._nameStart, name, 0, name.Length, true);
		}

		// Token: 0x0600EC30 RID: 60464 RVA: 0x005C6E7D File Offset: 0x005C507D
		public int CompareName(TagParser tag)
		{
			if (this.NameLength != tag.NameLength)
			{
				return -1;
			}
			return string.Compare(this._pageContent, this._nameStart, tag._pageContent, tag._nameStart, this.NameLength, true);
		}

		// Token: 0x0600EC31 RID: 60465 RVA: 0x005C6EB4 File Offset: 0x005C50B4
		public bool ParseAttributes()
		{
			if (this._attributes != null)
			{
				return true;
			}
			if (!this.IsValidTag)
			{
				throw new HttpException(SPResource.GetString("InvalidTagError", new object[0]));
			}
			if (this._attributeStartPos == -1)
			{
				return false;
			}
			this._attributes = new HybridDictionary(true);
			if (this._attributeStartPos > this._contentEnd)
			{
				return true;
			}
			int num = this._attributeStartPos;
			while (num > this._contentStart && num <= this._contentEnd)
			{
				int num2 = this.FindEndOfAttribute(num);
				if (num2 == -1)
				{
					this._attributes = null;
					return false;
				}
				string text = this._pageContent.Substring(num, num2 - num + 1);
				num = this.SkipWhiteSpace(num2 + 1);
				string text2;
				if (num != -1 && this._pageContent[num] == '=')
				{
					num = this.SkipWhiteSpace(num + 1);
					if (num == -1)
					{
						this._attributes = null;
						return false;
					}
					num2 = this.FindEndOfToken(num);
					text2 = HttpUtility.HtmlDecode(this._pageContent.Substring(num, num2 - num + 1));
					int length = text2.Length;
					if ((length >= 2 && text2[0] == '"' && text2[length - 1] == '"') || (text2[0] == '\'' && text2[length - 1] == '\''))
					{
						text2 = text2.Substring(1, length - 2);
					}
					num = this.SkipWhiteSpace(num2 + 1);
				}
				else
				{
					text2 = string.Empty;
				}
				try
				{
					this._attributes.Add(text, text2);
				}
				catch (ArgumentException)
				{
					if (!this._ignoreDupAttrs)
					{
						throw new WebPartPageUserException(SPResource.GetString("DuplicateAttribute", new object[] { text }));
					}
					this._containsDuplicateAttributes = true;
				}
			}
			return true;
		}

		// Token: 0x0600EC32 RID: 60466 RVA: 0x005C7060 File Offset: 0x005C5260
		internal void EnsureOwnershipOfString()
		{
			if (!this._ownContent)
			{
				this._pageContent = this._pageContent.Substring(this._tagStart, this._tagEnd - this._tagStart + 1);
				this._contentStart -= this._tagStart;
				this._contentEnd -= this._tagStart;
				this._nameStart -= this._tagStart;
				this._nameEnd -= this._tagStart;
				this._attributeStartPos -= this._tagStart;
				this._ownContent = true;
			}
		}

		// Token: 0x0600EC33 RID: 60467 RVA: 0x005C7104 File Offset: 0x005C5304
		internal void AddAttribute(string attributeName, string attributeValue, bool encodeAttributeValue)
		{
			this.EnsureOwnershipOfString();
			this.ParseAttributes();
			if (this._attributes == null)
			{
				this._attributes = new HybridDictionary(true);
			}
			this._attributes.Add(attributeName, (attributeValue == null) ? string.Empty : attributeValue);
			string text;
			if (attributeValue != null)
			{
				if (encodeAttributeValue)
				{
					attributeValue = SPHttpUtility.HtmlEncode(attributeValue);
				}
				text = string.Concat(new string[] { " ", attributeName, "=\"", attributeValue, "\"" });
			}
			else
			{
				text = " " + attributeName;
			}
			this._pageContent = this._pageContent.Insert(this._contentEnd + 1, text);
			this._contentEnd += text.Length;
		}

		// Token: 0x0600EC34 RID: 60468 RVA: 0x005C71C0 File Offset: 0x005C53C0
		public void AddAttribute(string attributeName, string attributeValue)
		{
			this.AddAttribute(attributeName, attributeValue, true);
		}

		// Token: 0x0600EC35 RID: 60469 RVA: 0x005C71CC File Offset: 0x005C53CC
		public bool ModifyAttribute(string attributeName, string attributeValue, bool encodeAttributeValue)
		{
			this.ParseAttributes();
			if (this._attributes == null || this._attributes[attributeName] == null)
			{
				this.AddAttribute(attributeName, attributeValue, encodeAttributeValue);
				return true;
			}
			if (attributeValue != null && (string)this._attributes[attributeName] == attributeValue)
			{
				return true;
			}
			this.EnsureOwnershipOfString();
			int num = this._nameEnd;
			int num2 = -1;
			int num3 = -1;
			while (num >= this._nameEnd && num <= this._contentEnd)
			{
				num = this.SkipWhiteSpace(num + 1);
				int num4 = this.FindEndOfAttribute(num);
				if (num4 == -1)
				{
					return false;
				}
				if (CaseInsensitiveComparer.Default.Compare(attributeName, this._pageContent.Substring(num, num4 - num + 1)) == 0)
				{
					num2 = num4;
				}
				num = this.SkipWhiteSpace(num4 + 1);
				if (num == -1)
				{
					if (-1 != num2)
					{
						num3 = num4;
						break;
					}
					return false;
				}
				else
				{
					if (this._pageContent[num] == '=')
					{
						num = this.SkipWhiteSpace(num + 1);
						if (num == -1)
						{
							return false;
						}
						num4 = this.FindEndOfToken(num);
						num = num4;
					}
					else
					{
						num--;
					}
					if (-1 != num2)
					{
						num3 = num4;
						break;
					}
				}
			}
			if (num2 != -1 && num3 != -1)
			{
				string text;
				if (attributeValue == null)
				{
					text = string.Empty;
				}
				else
				{
					if (encodeAttributeValue)
					{
						attributeValue = SPHttpUtility.HtmlEncode(attributeValue);
					}
					text = "=\"" + attributeValue + "\"";
				}
				int num5 = text.Length - (num3 - num2);
				StringBuilder stringBuilder = new StringBuilder(this._pageContent.Length + num5);
				stringBuilder.Append(this._pageContent, 0, num2 + 1);
				stringBuilder.Append(text);
				stringBuilder.Append(this._pageContent, num3 + 1, this._pageContent.Length - (num3 + 1));
				this._attributes[attributeName] = attributeValue;
				this._pageContent = stringBuilder.ToString();
				this._contentEnd += num5;
				return true;
			}
			return false;
		}

		// Token: 0x0600EC36 RID: 60470 RVA: 0x005C7393 File Offset: 0x005C5593
		public bool ModifyAttribute(string attributeName, string attributeValue)
		{
			return this.ModifyAttribute(attributeName, attributeValue, true);
		}

		// Token: 0x0600EC37 RID: 60471 RVA: 0x005C73A0 File Offset: 0x005C55A0
		public bool RemoveAttribute(string attributeName)
		{
			this.ParseAttributes();
			if (this._attributes == null || this._attributes[attributeName] == null)
			{
				return false;
			}
			this.EnsureOwnershipOfString();
			int num = this._nameEnd;
			int num2 = -1;
			int num3 = -1;
			while (num >= this._nameEnd && num <= this._contentEnd)
			{
				num = this.SkipWhiteSpace(num + 1);
				int num4 = this.FindEndOfAttribute(num);
				if (num4 == -1)
				{
					return false;
				}
				if (CaseInsensitiveComparer.Default.Compare(attributeName, this._pageContent.Substring(num, num4 - num + 1)) == 0)
				{
					num2 = num;
				}
				num = this.SkipWhiteSpace(num4 + 1);
				if (num == -1)
				{
					if (-1 != num2)
					{
						num3 = num4;
						break;
					}
					return false;
				}
				else
				{
					if (this._pageContent[num] == '=')
					{
						num = this.SkipWhiteSpace(num + 1);
						if (num == -1)
						{
							return false;
						}
						num4 = this.FindEndOfToken(num);
						num = num4;
					}
					else
					{
						num--;
					}
					if (-1 != num2)
					{
						num3 = num4;
						break;
					}
				}
			}
			if (num2 != -1 && num3 != -1)
			{
				int num5 = num3 - num2 + 1;
				this._pageContent = this._pageContent.Remove(num2, num5);
				this._contentEnd -= num5;
				this._attributes.Remove(attributeName);
				return true;
			}
			return false;
		}

		// Token: 0x0600EC38 RID: 60472 RVA: 0x005C74C0 File Offset: 0x005C56C0
		public bool ContainsAttribute(string attr)
		{
			this.ParseAttributes();
			return attr != null && this.Attributes != null && this.Attributes.Keys.Count >= 1 && this.Attributes.Contains(attr);
		}

		// Token: 0x0600EC39 RID: 60473 RVA: 0x005C74F5 File Offset: 0x005C56F5
		private bool IsValidTagNameChar(char ch)
		{
			return char.IsLetterOrDigit(ch) || ch == ':' || ch == '.' || ch == '_';
		}

		// Token: 0x0600EC3A RID: 60474 RVA: 0x005C7510 File Offset: 0x005C5710
		private bool IsValidAttributeChar(char ch)
		{
			return char.IsLetterOrDigit(ch) || ch == '-' || ch == '_' || ch == ':';
		}

		// Token: 0x0600EC3B RID: 60475 RVA: 0x005C752C File Offset: 0x005C572C
		private int FindEndOfAttribute(int startPos)
		{
			int i = startPos;
			if (!this.IsValidAttributeChar(this._pageContent[i]))
			{
				return -1;
			}
			while (i <= this._contentEnd)
			{
				char c = this._pageContent[i];
				if (!this.IsValidAttributeChar(c))
				{
					if (char.IsWhiteSpace(c) || c == '/' || c == '=')
					{
						return i - 1;
					}
					return -1;
				}
				else
				{
					i++;
				}
			}
			return this._contentEnd;
		}

		// Token: 0x0600EC3C RID: 60476 RVA: 0x005C7594 File Offset: 0x005C5794
		private int FindEndOfToken(int startPos)
		{
			int i = startPos + 1;
			char c = '\0';
			char c2 = this._pageContent[startPos];
			if (c2 == '"' || c2 == '\'')
			{
				c = c2;
			}
			while (i <= this._contentEnd)
			{
				c2 = this._pageContent[i];
				if (c == '\0' && (char.IsWhiteSpace(c2) || c2 == '/'))
				{
					i--;
					break;
				}
				if (c2 == c)
				{
					break;
				}
				i++;
			}
			if (c != '\0' && i > this._contentEnd)
			{
				throw new HttpException(SPResource.GetString("UnterminatedStringConstantError", new object[0]));
			}
			if (i > this._contentEnd)
			{
				return this._contentEnd;
			}
			return i;
		}

		// Token: 0x0600EC3D RID: 60477 RVA: 0x005C762C File Offset: 0x005C582C
		private int SkipWhiteSpace(int pos)
		{
			int num = pos;
			while (num <= this._contentEnd && char.IsWhiteSpace(this._pageContent[num]))
			{
				num++;
			}
			if (num > this._contentEnd)
			{
				return -1;
			}
			return num;
		}

		// Token: 0x0400944E RID: 37966
		private const int MaxLessThenCount = 100;

		// Token: 0x0400944F RID: 37967
		private string _pageContent;

		// Token: 0x04009450 RID: 37968
		private bool _ownContent;

		// Token: 0x04009451 RID: 37969
		private int _tagStart = -1;

		// Token: 0x04009452 RID: 37970
		private int _tagEnd = -1;

		// Token: 0x04009453 RID: 37971
		private int _contentStart = -1;

		// Token: 0x04009454 RID: 37972
		private int _contentEnd = -1;

		// Token: 0x04009455 RID: 37973
		private int _nameStart = -1;

		// Token: 0x04009456 RID: 37974
		private int _nameEnd = -1;

		// Token: 0x04009457 RID: 37975
		private TagParser.TagType _type;

		// Token: 0x04009458 RID: 37976
		private bool _containsRunAt;

		// Token: 0x04009459 RID: 37977
		private bool _ignoreDupAttrs;

		// Token: 0x0400945A RID: 37978
		private bool _containsDuplicateAttributes;

		// Token: 0x0400945B RID: 37979
		private string _tagName;

		// Token: 0x0400945C RID: 37980
		private IDictionary _attributes;

		// Token: 0x0400945D RID: 37981
		private int _attributeStartPos = -1;

		// Token: 0x0400945E RID: 37982
		private bool _shouldEnforceMaxLessThan = true;

		// Token: 0x0400945F RID: 37983
		private TagParser _matchingTag;

		// Token: 0x020016AB RID: 5803
		public enum TagType
		{
			// Token: 0x04009461 RID: 37985
			None,
			// Token: 0x04009462 RID: 37986
			Begin,
			// Token: 0x04009463 RID: 37987
			Empty,
			// Token: 0x04009464 RID: 37988
			End,
			// Token: 0x04009465 RID: 37989
			Asp,
			// Token: 0x04009466 RID: 37990
			AspComment,
			// Token: 0x04009467 RID: 37991
			AspDirective,
			// Token: 0x04009468 RID: 37992
			HtmlComment
		}
	}
}
