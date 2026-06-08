using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Mobile.WebControls;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint
{
	// Token: 0x020013F5 RID: 5109
	[SubsetCallableType]
	[ClientCallableType(Name = "FieldChoice", ServerTypeId = "a0b73943-fabc-47d3-b2c8-ec41b1216b1d")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPFieldChoice : SPFieldMultiChoice
	{
		// Token: 0x0600CC53 RID: 52307 RVA: 0x0051C044 File Offset: 0x0051A244
		public SPFieldChoice(SPFieldCollection fields, string fieldName)
			: base(fields, fieldName)
		{
		}

		// Token: 0x0600CC54 RID: 52308 RVA: 0x0051C059 File Offset: 0x0051A259
		public SPFieldChoice(SPFieldCollection fields, string typeName, string displayName)
			: base(fields, typeName, displayName)
		{
		}

		// Token: 0x0600CC55 RID: 52309 RVA: 0x0051C06F File Offset: 0x0051A26F
		internal SPFieldChoice(SPFieldCollection fields, int index)
			: base(fields, index)
		{
		}

		// Token: 0x17003DC5 RID: 15813
		// (get) Token: 0x0600CC56 RID: 52310 RVA: 0x0051C084 File Offset: 0x0051A284
		public override Type FieldValueType
		{
			get
			{
				return typeof(string);
			}
		}

		// Token: 0x17003DC6 RID: 15814
		// (get) Token: 0x0600CC57 RID: 52311 RVA: 0x0051C090 File Offset: 0x0051A290
		public override object PreviewValueTyped
		{
			get
			{
				object defaultValueTyped = this.DefaultValueTyped;
				if (defaultValueTyped != null && defaultValueTyped is string)
				{
					return defaultValueTyped;
				}
				if (base.Choices.Count > 0)
				{
					return base.Choices[0];
				}
				return null;
			}
		}

		// Token: 0x17003DC7 RID: 15815
		// (get) Token: 0x0600CC58 RID: 52312 RVA: 0x0051C0CD File Offset: 0x0051A2CD
		internal override bool IsMultiValued
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17003DC8 RID: 15816
		// (get) Token: 0x0600CC59 RID: 52313 RVA: 0x0051C0D0 File Offset: 0x0051A2D0
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public override BaseFieldControl FieldRenderingControl
		{
			get
			{
				BaseFieldControl baseFieldControl;
				switch (this.EditFormat)
				{
				case SPChoiceFormatType.Dropdown:
					baseFieldControl = new DropDownChoiceField();
					break;
				case SPChoiceFormatType.RadioButtons:
					baseFieldControl = new RadioButtonChoiceField();
					break;
				default:
					return null;
				}
				baseFieldControl.FieldName = base.InternalName;
				return baseFieldControl;
			}
		}

		// Token: 0x17003DC9 RID: 15817
		// (get) Token: 0x0600CC5A RID: 52314 RVA: 0x0051C113 File Offset: 0x0051A313
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
		public override Microsoft.SharePoint.MobileControls.SPMobileBaseFieldControl FieldRenderingMobileControl
		{
			get
			{
				return new Microsoft.SharePoint.MobileControls.SPMobileChoiceField();
			}
		}

		// Token: 0x17003DCA RID: 15818
		// (get) Token: 0x0600CC5B RID: 52315 RVA: 0x0051C11A File Offset: 0x0051A31A
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public override Microsoft.SharePoint.Mobile.WebControls.SPMobileBaseFieldControl FieldRenderingMobileWebControl
		{
			get
			{
				return new Microsoft.SharePoint.Mobile.WebControls.SPMobileChoiceField();
			}
		}

		// Token: 0x17003DCB RID: 15819
		// (get) Token: 0x0600CC5C RID: 52316 RVA: 0x0051C124 File Offset: 0x0051A324
		// (set) Token: 0x0600CC5D RID: 52317 RVA: 0x0051C167 File Offset: 0x0051A367
		[ClientCallable]
		public SPChoiceFormatType EditFormat
		{
			get
			{
				string fieldAttributeValue = base.GetFieldAttributeValue("Format", 16);
				if (fieldAttributeValue != null && fieldAttributeValue != string.Empty)
				{
					return (SPChoiceFormatType)Enum.Parse(SPChoiceFormatType.Dropdown.GetType(), fieldAttributeValue);
				}
				return SPChoiceFormatType.Dropdown;
			}
			set
			{
				base.SetFieldAttributeValue("Format", Convert.ToString(value));
			}
		}

		// Token: 0x17003DCC RID: 15820
		// (get) Token: 0x0600CC5E RID: 52318 RVA: 0x0051C180 File Offset: 0x0051A380
		public override bool Sortable
		{
			get
			{
				return base.GetFieldAttributeValue("Sortable", 34) != "FALSE";
			}
		}

		// Token: 0x17003DCD RID: 15821
		// (get) Token: 0x0600CC5F RID: 52319 RVA: 0x0051C199 File Offset: 0x0051A399
		public StringCollection ChoicesJumpTo
		{
			get
			{
				this.InitChoiceJumpToCollection();
				return this.m_choicesJumpTo;
			}
		}

		// Token: 0x0600CC60 RID: 52320 RVA: 0x0051C1A7 File Offset: 0x0051A3A7
		public void AddChoiceJumpTo(string choice)
		{
			this.m_choicesJumpTo.Add(choice);
		}

		// Token: 0x0600CC61 RID: 52321 RVA: 0x0051C1B6 File Offset: 0x0051A3B6
		public void RemoveChoiceJumpTo(string choice)
		{
			this.m_choicesJumpTo.Remove(choice);
		}

		// Token: 0x17003DCE RID: 15822
		// (get) Token: 0x0600CC62 RID: 52322 RVA: 0x0051C1C4 File Offset: 0x0051A3C4
		// (set) Token: 0x0600CC63 RID: 52323 RVA: 0x0051C1D1 File Offset: 0x0051A3D1
		public string FillinChoiceJumpTo
		{
			get
			{
				return base.GetFieldAttributeValue("JumpToFillinChoice");
			}
			set
			{
				if (!string.IsNullOrEmpty(value))
				{
					base.SetFieldAttributeValue("JumpToFillinChoice", value);
					return;
				}
				base.RemoveFieldAttributeValue("JumpToFillinChoice");
			}
		}

		// Token: 0x0600CC64 RID: 52324 RVA: 0x0051C1F8 File Offset: 0x0051A3F8
		private void InitChoiceJumpToCollection()
		{
			if (this.m_bChoiceJumpToInited)
			{
				return;
			}
			if (base.NodeChoices == null)
			{
				base.InitFieldNodes();
			}
			if (base.NodeChoices == null)
			{
				base.NodeChoices = base.Node.OwnerDocument.CreateElement("CHOICES");
				base.Node.AppendChild(base.NodeChoices);
				this.m_bChoiceJumpToInited = true;
				return;
			}
			XmlNodeList childNodes = base.NodeChoices.ChildNodes;
			for (int i = 0; i < childNodes.Count; i++)
			{
				XmlAttribute xmlAttribute = ((childNodes.Item(i).Attributes != null) ? childNodes.Item(i).Attributes["JumpTo"] : null);
				if (xmlAttribute != null)
				{
					this.m_choicesJumpTo.Add(xmlAttribute.Value.Trim());
				}
				else
				{
					this.m_choicesJumpTo.Add(null);
				}
			}
			this.m_bChoiceJumpToInited = true;
		}

		// Token: 0x0600CC65 RID: 52325 RVA: 0x0051C2D0 File Offset: 0x0051A4D0
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedMethod)]
		protected override void UpdateInternal()
		{
			base.InitChoiceCollection();
			this.InitChoiceJumpToCollection();
			base.NodeChoices.RemoveAll();
			int num = 0;
			foreach (string text in base.Choices)
			{
				XmlNode xmlNode = base.Node.OwnerDocument.CreateElement("CHOICE");
				xmlNode.InnerText = text;
				if (this.m_choicesJumpTo.Count > num && !string.IsNullOrEmpty(this.m_choicesJumpTo[num]))
				{
					XmlAttribute xmlAttribute = base.Node.OwnerDocument.CreateAttribute("JumpTo");
					xmlAttribute.Value = this.m_choicesJumpTo[num];
					xmlNode.Attributes.Append(xmlAttribute);
				}
				base.NodeChoices.AppendChild(xmlNode);
				num++;
			}
		}

		// Token: 0x0600CC66 RID: 52326 RVA: 0x0051C3C8 File Offset: 0x0051A5C8
		public override object GetFieldValue(string value)
		{
			return value;
		}

		// Token: 0x0600CC67 RID: 52327 RVA: 0x0051C3CB File Offset: 0x0051A5CB
		internal override bool IsOperationSupported(SPDataCompOp op)
		{
			return op == SPDataCompOp.Eq || op == SPDataCompOp.Neq || op == SPDataCompOp.IsNull || op == SPDataCompOp.IsNotNull;
		}

		// Token: 0x0600CC68 RID: 52328 RVA: 0x0051C3E8 File Offset: 0x0051A5E8
		public override Dictionary<string, object> GetJsonClientFormFieldSchema(SPControlMode mode)
		{
			if (this.m_fieldSchema == null)
			{
				this.m_fieldSchema = base.GetJsonClientFormFieldSchema(mode);
				this.m_fieldSchema["Choices"] = base.Choices;
				this.m_fieldSchema["FormatType"] = this.EditFormat;
			}
			return this.m_fieldSchema;
		}

		// Token: 0x17003DCF RID: 15823
		// (get) Token: 0x0600CC69 RID: 52329 RVA: 0x0051C444 File Offset: 0x0051A644
		// (set) Token: 0x0600CC6A RID: 52330 RVA: 0x0051C484 File Offset: 0x0051A684
		public override string JSLink
		{
			get
			{
				string jslink = base.JSLink;
				if (!string.IsNullOrEmpty(jslink))
				{
					return jslink;
				}
				if (base.GetType() == typeof(SPFieldChoice))
				{
					return "clienttemplates.js";
				}
				return string.Empty;
			}
			set
			{
				base.JSLink = value;
			}
		}

		// Token: 0x0600CC6B RID: 52331 RVA: 0x0051C48D File Offset: 0x0051A68D
		public override string RenderFieldValueAsJson(object value)
		{
			return null;
		}

		// Token: 0x04008359 RID: 33625
		private bool m_bChoiceJumpToInited;

		// Token: 0x0400835A RID: 33626
		private StringCollection m_choicesJumpTo = new StringCollection();

		// Token: 0x0400835B RID: 33627
		private Dictionary<string, object> m_fieldSchema;
	}
}
