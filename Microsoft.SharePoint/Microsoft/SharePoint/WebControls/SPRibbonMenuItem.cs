using System;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002305 RID: 8965
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPRibbonMenuItem : IComparable<SPRibbonMenuItem>
	{
		// Token: 0x0601602C RID: 90156 RVA: 0x0086AEB8 File Offset: 0x008690B8
		public SPRibbonMenuItem(string text, SPRibbonCommand command, string imageUrl)
		{
			if (text == null)
			{
				throw new ArgumentNullException("text");
			}
			if (command == null)
			{
				throw new ArgumentNullException("command");
			}
			this.m_Text = text;
			this.m_Command = command;
			this.m_ImageUrl = imageUrl;
		}

		// Token: 0x1700690A RID: 26890
		// (get) Token: 0x0601602D RID: 90157 RVA: 0x0086AEF1 File Offset: 0x008690F1
		public SPRibbonCommand Command
		{
			get
			{
				return this.m_Command;
			}
		}

		// Token: 0x1700690B RID: 26891
		// (get) Token: 0x0601602E RID: 90158 RVA: 0x0086AEF9 File Offset: 0x008690F9
		public string Text
		{
			get
			{
				return this.m_Text;
			}
		}

		// Token: 0x1700690C RID: 26892
		// (get) Token: 0x0601602F RID: 90159 RVA: 0x0086AF01 File Offset: 0x00869101
		public string ImageUrl
		{
			get
			{
				return this.m_ImageUrl;
			}
		}

		// Token: 0x06016030 RID: 90160 RVA: 0x0086AF0C File Offset: 0x0086910C
		internal void Render(XmlWriter writer, string menuItemId)
		{
			writer.WriteStartElement("Button");
			writer.WriteAttributeString("Id", menuItemId);
			writer.WriteAttributeString("Command", this.m_Command.Id);
			writer.WriteAttributeString("LabelText", this.m_Text);
			if (!string.IsNullOrEmpty(this.m_ImageUrl))
			{
				writer.WriteAttributeString("Image16by16", this.m_ImageUrl);
			}
			writer.WriteEndElement();
		}

		// Token: 0x06016031 RID: 90161 RVA: 0x0086AF7B File Offset: 0x0086917B
		int IComparable<SPRibbonMenuItem>.CompareTo(SPRibbonMenuItem other)
		{
			return this.m_Text.CompareTo(other.m_Text);
		}

		// Token: 0x0400E1DB RID: 57819
		private string m_Text;

		// Token: 0x0400E1DC RID: 57820
		private SPRibbonCommand m_Command;

		// Token: 0x0400E1DD RID: 57821
		private string m_ImageUrl;
	}
}
