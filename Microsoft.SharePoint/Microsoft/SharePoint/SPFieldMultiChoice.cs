using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Mobile.WebControls;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint
{
	// Token: 0x020013F4 RID: 5108
	[ClientCallableType(Name = "FieldMultiChoice", ServerTypeId = "{284C160F-3783-4344-A471-80E032719F26}")]
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPFieldMultiChoice : SPField
	{
		// Token: 0x0600CC2F RID: 52271 RVA: 0x0051B8B0 File Offset: 0x00519AB0
		internal SPFieldMultiChoice(SPFieldCollection fields, int index)
			: base(fields, index)
		{
		}

		// Token: 0x0600CC30 RID: 52272 RVA: 0x0051B8D0 File Offset: 0x00519AD0
		public SPFieldMultiChoice(SPFieldCollection fields, string fieldName)
			: base(fields, fieldName)
		{
		}

		// Token: 0x0600CC31 RID: 52273 RVA: 0x0051B8F0 File Offset: 0x00519AF0
		public SPFieldMultiChoice(SPFieldCollection fields, string typeName, string displayName)
			: base(fields, typeName, displayName)
		{
		}

		// Token: 0x17003DB7 RID: 15799
		// (get) Token: 0x0600CC32 RID: 52274 RVA: 0x0051B911 File Offset: 0x00519B11
		// (set) Token: 0x0600CC33 RID: 52275 RVA: 0x0051B919 File Offset: 0x00519B19
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
		protected XmlNode NodeChoices
		{
			get
			{
				return this.m_NodeChoices;
			}
			set
			{
				this.m_NodeChoices = value;
			}
		}

		// Token: 0x17003DB8 RID: 15800
		// (get) Token: 0x0600CC34 RID: 52276 RVA: 0x0051B922 File Offset: 0x00519B22
		public override Type FieldValueType
		{
			get
			{
				return typeof(SPFieldMultiChoiceValue);
			}
		}

		// Token: 0x17003DB9 RID: 15801
		// (get) Token: 0x0600CC35 RID: 52277 RVA: 0x0051B930 File Offset: 0x00519B30
		public override object PreviewValueTyped
		{
			get
			{
				SPFieldMultiChoiceValue spfieldMultiChoiceValue = new SPFieldMultiChoiceValue();
				if (this.Choices.Count > 0)
				{
					int num = Math.Min(3, this.Choices.Count);
					for (int i = 0; i < num; i++)
					{
						spfieldMultiChoiceValue.Add(this.Choices[i]);
					}
				}
				return spfieldMultiChoiceValue;
			}
		}

		// Token: 0x17003DBA RID: 15802
		// (get) Token: 0x0600CC36 RID: 52278 RVA: 0x0051B982 File Offset: 0x00519B82
		internal override bool IsMultiValued
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17003DBB RID: 15803
		// (get) Token: 0x0600CC37 RID: 52279 RVA: 0x0051B988 File Offset: 0x00519B88
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public override BaseFieldControl FieldRenderingControl
		{
			get
			{
				return new CheckBoxChoiceField
				{
					FieldName = base.InternalName
				};
			}
		}

		// Token: 0x17003DBC RID: 15804
		// (get) Token: 0x0600CC38 RID: 52280 RVA: 0x0051B9A8 File Offset: 0x00519BA8
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
		public override Microsoft.SharePoint.MobileControls.SPMobileBaseFieldControl FieldRenderingMobileControl
		{
			get
			{
				return new Microsoft.SharePoint.MobileControls.SPMobileMultiChoiceField();
			}
		}

		// Token: 0x17003DBD RID: 15805
		// (get) Token: 0x0600CC39 RID: 52281 RVA: 0x0051B9AF File Offset: 0x00519BAF
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public override Microsoft.SharePoint.Mobile.WebControls.SPMobileBaseFieldControl FieldRenderingMobileWebControl
		{
			get
			{
				return new Microsoft.SharePoint.Mobile.WebControls.SPMobileMultiChoiceField();
			}
		}

		// Token: 0x17003DBE RID: 15806
		// (get) Token: 0x0600CC3A RID: 52282 RVA: 0x0051B9B6 File Offset: 0x00519BB6
		// (set) Token: 0x0600CC3B RID: 52283 RVA: 0x0051B9C3 File Offset: 0x00519BC3
		[ClientCallable]
		public bool FillInChoice
		{
			get
			{
				return base.GetFieldBoolValue("FillInChoice");
			}
			set
			{
				base.SetFieldBoolValue("FillInChoice", value);
			}
		}

		// Token: 0x17003DBF RID: 15807
		// (get) Token: 0x0600CC3C RID: 52284 RVA: 0x0051B9D2 File Offset: 0x00519BD2
		public StringCollection Choices
		{
			get
			{
				this.InitChoiceCollection();
				return this.m_choices;
			}
		}

		// Token: 0x0600CC3D RID: 52285 RVA: 0x0051B9E0 File Offset: 0x00519BE0
		public void AddChoice(string choice)
		{
			this.m_choices.Add(choice);
		}

		// Token: 0x0600CC3E RID: 52286 RVA: 0x0051B9EF File Offset: 0x00519BEF
		public void RemoveChoice(string choice)
		{
			this.m_choices.Remove(choice);
		}

		// Token: 0x17003DC0 RID: 15808
		// (get) Token: 0x0600CC3F RID: 52287 RVA: 0x0051BA00 File Offset: 0x00519C00
		// (set) Token: 0x0600CC40 RID: 52288 RVA: 0x0051BA2C File Offset: 0x00519C2C
		[ClientCallable(Name = "Choices")]
		internal string[] MultiChoices
		{
			get
			{
				StringCollection choices = this.Choices;
				string[] array = new string[choices.Count];
				choices.CopyTo(array, 0);
				return array;
			}
			set
			{
				StringCollection stringCollection = new StringCollection();
				if (value != null)
				{
					stringCollection.AddRange(value);
				}
				this.UpdateChoiceCollection(stringCollection);
			}
		}

		// Token: 0x17003DC1 RID: 15809
		// (get) Token: 0x0600CC41 RID: 52289 RVA: 0x0051BA50 File Offset: 0x00519C50
		[ClientCallableConstraint(FixedId = "MappingsXML", Type = ClientCallableConstraintType.Custom, Value = "MUST be NULL or XML that is valid according to the schema for MAPPINGDEFINITION specified in [MS-WSSCAML], 2.3.2.12.1.")]
		[ClientCallable]
		public string Mappings
		{
			get
			{
				if (this.m_mappings == null)
				{
					XmlNodeList childNodes = base.Node.ChildNodes;
					for (int i = 0; i < childNodes.Count; i++)
					{
						if (childNodes.Item(i).Name == "MAPPINGS")
						{
							this.m_mappings = childNodes.Item(i).OuterXml;
							break;
						}
					}
				}
				return this.m_mappings;
			}
		}

		// Token: 0x17003DC2 RID: 15810
		// (get) Token: 0x0600CC42 RID: 52290 RVA: 0x0051BAB4 File Offset: 0x00519CB4
		internal string MappingsLocalized
		{
			get
			{
				if (this.m_mappingsLocalized == null)
				{
					XmlNodeList childNodes = base.NodeLocalized.ChildNodes;
					for (int i = 0; i < childNodes.Count; i++)
					{
						if (childNodes.Item(i).Name == "MAPPINGS")
						{
							this.m_mappingsLocalized = childNodes.Item(i).OuterXml;
							break;
						}
					}
				}
				return this.m_mappingsLocalized;
			}
		}

		// Token: 0x0600CC43 RID: 52291 RVA: 0x0051BB18 File Offset: 0x00519D18
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedMethod)]
		protected void InitFieldNodes()
		{
			XmlNodeList childNodes = base.Node.ChildNodes;
			for (int i = 0; i < childNodes.Count; i++)
			{
				if (childNodes.Item(i).Name == "CHOICES")
				{
					this.NodeChoices = childNodes.Item(i);
					return;
				}
			}
		}

		// Token: 0x0600CC44 RID: 52292 RVA: 0x0051BB68 File Offset: 0x00519D68
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedMethod)]
		protected void InitChoiceCollection()
		{
			if (this.m_bChoiceInited)
			{
				return;
			}
			if (this.NodeChoices == null)
			{
				this.InitFieldNodes();
			}
			if (this.NodeChoices == null)
			{
				this.NodeChoices = base.Node.OwnerDocument.CreateElement("CHOICES");
				base.Node.AppendChild(this.NodeChoices);
				this.m_bChoiceInited = true;
				return;
			}
			XmlNodeList childNodes = this.NodeChoices.ChildNodes;
			for (int i = 0; i < childNodes.Count; i++)
			{
				string innerText = childNodes.Item(i).InnerText;
				this.m_choices.Add(SPUtility.GetLocalizedString(innerText.Trim(), "core", base.Fields.Web.Language));
			}
			this.m_bChoiceInited = true;
		}

		// Token: 0x0600CC45 RID: 52293 RVA: 0x0051BC28 File Offset: 0x00519E28
		internal void UpdateChoiceCollection(StringCollection choices)
		{
			if (this.NodeChoices == null)
			{
				this.InitFieldNodes();
			}
			if (this.NodeChoices == null)
			{
				this.NodeChoices = base.Node.OwnerDocument.CreateElement("CHOICES");
				base.Node.AppendChild(this.NodeChoices);
			}
			else
			{
				this.NodeChoices.RemoveAll();
			}
			this.m_choices = choices;
			for (int i = 0; i < this.m_choices.Count; i++)
			{
				XmlNode xmlNode = base.Node.OwnerDocument.CreateElement("CHOICE");
				xmlNode.InnerText = this.m_choices[i].Trim();
				this.NodeChoices.AppendChild(xmlNode);
			}
			this.m_bChoiceInited = true;
		}

		// Token: 0x0600CC46 RID: 52294 RVA: 0x0051BCE4 File Offset: 0x00519EE4
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedMethod)]
		protected virtual void UpdateInternal()
		{
			this.InitChoiceCollection();
			this.NodeChoices.RemoveAll();
			foreach (string text in this.m_choices)
			{
				XmlNode xmlNode = base.Node.OwnerDocument.CreateElement("CHOICE");
				xmlNode.InnerText = text;
				this.NodeChoices.AppendChild(xmlNode);
			}
		}

		// Token: 0x0600CC47 RID: 52295 RVA: 0x0051BD6C File Offset: 0x00519F6C
		public override void Update()
		{
			this.UpdateInternal();
			base.Update();
		}

		// Token: 0x17003DC3 RID: 15811
		// (get) Token: 0x0600CC48 RID: 52296 RVA: 0x0051BD7A File Offset: 0x00519F7A
		public override bool Sortable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600CC49 RID: 52297 RVA: 0x0051BD7D File Offset: 0x00519F7D
		public override object GetFieldValue(string value)
		{
			if (string.IsNullOrEmpty(value))
			{
				return null;
			}
			return new SPFieldMultiChoiceValue(value);
		}

		// Token: 0x0600CC4A RID: 52298 RVA: 0x0051BD90 File Offset: 0x00519F90
		public override string GetFieldValueAsText(object value)
		{
			if (value == null)
			{
				return string.Empty;
			}
			SPFieldMultiChoiceValue spfieldMultiChoiceValue = value as SPFieldMultiChoiceValue;
			if (spfieldMultiChoiceValue == null)
			{
				spfieldMultiChoiceValue = new SPFieldMultiChoiceValue((string)value);
			}
			StringBuilder stringBuilder = new StringBuilder(255);
			for (int i = 0; i < spfieldMultiChoiceValue.Count; i++)
			{
				string text = spfieldMultiChoiceValue[i];
				if (!string.IsNullOrEmpty(text))
				{
					if (stringBuilder.Length > 0)
					{
						stringBuilder.Append(this.m_listSeparator);
					}
					stringBuilder.Append(text);
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600CC4B RID: 52299 RVA: 0x0051BE0C File Offset: 0x0051A00C
		public override string GetFieldValueAsHtml(object value)
		{
			if (base.IsXLVWPRendering)
			{
				return this.GetFieldValueAsText(value);
			}
			return base.GetFieldValueAsHtml(value);
		}

		// Token: 0x0600CC4C RID: 52300 RVA: 0x0051BE25 File Offset: 0x0051A025
		internal override bool IsOperationSupported(SPDataCompOp op)
		{
			return op == SPDataCompOp.IsNull || op == SPDataCompOp.IsNotNull;
		}

		// Token: 0x0600CC4D RID: 52301 RVA: 0x0051BE3C File Offset: 0x0051A03C
		public override Dictionary<string, object> GetJsonClientFormFieldSchema(SPControlMode mode)
		{
			if (this.m_fieldSchema == null)
			{
				this.m_fieldSchema = base.GetJsonClientFormFieldSchema(mode);
				this.m_fieldSchema["FillInChoice"] = this.FillInChoice;
				this.m_fieldSchema["MultiChoices"] = this.MultiChoices;
			}
			return this.m_fieldSchema;
		}

		// Token: 0x17003DC4 RID: 15812
		// (get) Token: 0x0600CC4E RID: 52302 RVA: 0x0051BE98 File Offset: 0x0051A098
		// (set) Token: 0x0600CC4F RID: 52303 RVA: 0x0051BED8 File Offset: 0x0051A0D8
		public override string JSLink
		{
			get
			{
				string jslink = base.JSLink;
				if (!string.IsNullOrEmpty(jslink))
				{
					return jslink;
				}
				if (base.GetType() == typeof(SPFieldMultiChoice))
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

		// Token: 0x0600CC50 RID: 52304 RVA: 0x0051BEE4 File Offset: 0x0051A0E4
		public override object ValidateAndParseValue(SPListItem item, string value)
		{
			this.CheckRequiredValue(value);
			if (SPUtility.InvalidLengthForDocumentLibrary(base.ParentList, value))
			{
				throw new SPFieldValidationException(SPResource.GetString(CultureInfo.CurrentUICulture, "InputLengthGreaterThanMaxLength", new object[] { 255L }));
			}
			return this.ParseValue(item, value);
		}

		// Token: 0x0600CC51 RID: 52305 RVA: 0x0051BF3C File Offset: 0x0051A13C
		public override object GetFieldValueForClientRender(SPItem item, SPControlMode mode)
		{
			if (item == null || mode == SPControlMode.Invalid)
			{
				return string.Empty;
			}
			this.m_listSeparator = "; ";
			object obj;
			if (mode == SPControlMode.Display)
			{
				obj = this.GetFieldValueAsText(item[base.InternalName]);
			}
			else if (mode == SPControlMode.Edit)
			{
				obj = item[base.InternalName];
			}
			else
			{
				obj = this.DefaultValueTyped;
			}
			if (obj != null)
			{
				return obj;
			}
			return string.Empty;
		}

		// Token: 0x0600CC52 RID: 52306 RVA: 0x0051BFA0 File Offset: 0x0051A1A0
		public override string RenderFieldValueAsJson(object value)
		{
			if (value == null)
			{
				return base.JSonString(string.Empty);
			}
			SPFieldMultiChoiceValue spfieldMultiChoiceValue = value as SPFieldMultiChoiceValue;
			if (spfieldMultiChoiceValue == null)
			{
				spfieldMultiChoiceValue = new SPFieldMultiChoiceValue((string)value);
			}
			bool flag = true;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[");
			for (int i = 0; i < spfieldMultiChoiceValue.Count; i++)
			{
				string text = spfieldMultiChoiceValue[i];
				if (!string.IsNullOrEmpty(text))
				{
					if (stringBuilder.Length > 0 && !flag)
					{
						stringBuilder.Append(",");
					}
					stringBuilder.Append(base.JSonString(text));
					flag = false;
				}
			}
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x04008352 RID: 33618
		private bool m_bChoiceInited;

		// Token: 0x04008353 RID: 33619
		private XmlNode m_NodeChoices;

		// Token: 0x04008354 RID: 33620
		private StringCollection m_choices = new StringCollection();

		// Token: 0x04008355 RID: 33621
		private string m_mappings;

		// Token: 0x04008356 RID: 33622
		private string m_mappingsLocalized;

		// Token: 0x04008357 RID: 33623
		private string m_listSeparator = ", ";

		// Token: 0x04008358 RID: 33624
		private Dictionary<string, object> m_fieldSchema;
	}
}
