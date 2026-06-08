using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using System.Xml;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Mobile.WebControls;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint
{
	// Token: 0x0200140A RID: 5130
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public class SPBusinessDataField : SPFieldText
	{
		// Token: 0x0600CD81 RID: 52609 RVA: 0x00521460 File Offset: 0x0051F660
		public SPBusinessDataField(SPFieldCollection fields, string fieldName)
			: base(fields, fieldName)
		{
			this.m_Fields = fields;
		}

		// Token: 0x0600CD82 RID: 52610 RVA: 0x00521471 File Offset: 0x0051F671
		public SPBusinessDataField(SPFieldCollection fields, string typeName, string displayName)
			: base(fields, typeName, displayName)
		{
			this.m_Fields = fields;
		}

		// Token: 0x17003E45 RID: 15941
		// (get) Token: 0x0600CD83 RID: 52611 RVA: 0x00521484 File Offset: 0x0051F684
		internal IFieldCollection BdcFields
		{
			get
			{
				if (this.bdcFields == null)
				{
					if (this.entityName == null)
					{
						this.entityName = this.GetPropertyValueFromThreadOrList("EntityName");
					}
					if (this.entityNamespace == null)
					{
						this.entityNamespace = this.GetPropertyValueFromThreadOrList("EntityNamespace");
					}
					IEntity entity = BdcClientUtil.GetEntity(this.MetadataCatalog, this.entityNamespace, this.entityName);
					this.bdcFields = entity.GetDefaultSpecificFinderView().Fields;
				}
				return this.bdcFields;
			}
		}

		// Token: 0x17003E46 RID: 15942
		// (get) Token: 0x0600CD84 RID: 52612 RVA: 0x005214FC File Offset: 0x0051F6FC
		internal IMetadataCatalog MetadataCatalog
		{
			get
			{
				if (this.metadataCatalog == null)
				{
					SPWeb web = base.Fields.Web;
					SPSite site = web.Site;
					if (base.ParentList != null && base.ParentList.HasExternalDataSource && base.ParentList.DataSource.UsesFileBackedMetadataCatalog)
					{
						this.metadataCatalog = BdcClientUtil.GetFileBackedMetadataCatalog(web, null);
					}
					else
					{
						this.metadataCatalog = BdcClientUtil.GetMetadataCatalog(site);
					}
				}
				return this.metadataCatalog;
			}
		}

		// Token: 0x0600CD85 RID: 52613 RVA: 0x0052156C File Offset: 0x0051F76C
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public override void AnnotateField(XmlNode fieldRefNode)
		{
			base.AnnotateField(fieldRefNode);
			SPField.AddAttributeNode(fieldRefNode, "RelatedField", base.RelatedField);
			SPField.AddAttributeNode(fieldRefNode, "EntityName", this.EntityName);
			SPField.AddAttributeNode(fieldRefNode, "EntityNamespace", this.EntityNamespace);
			SPField.AddAttributeNode(fieldRefNode, "SystemInstanceName", this.SystemInstanceName);
			SPField.AddAttributeNode(fieldRefNode, "HasActions", this.HasActions.ToString());
			SPField.AddAttributeNode(fieldRefNode, "ContainsDefaultAction", this.ContainsDefaultAction.ToString());
			SPField.AddAttributeNode(fieldRefNode, "Profile", this.Profile);
			SPField.AddAttributeNode(fieldRefNode, "AllowGridEditing", "FALSE");
			if (base.ParentList.HasExternalDataSource)
			{
				SPField.AddAttributeNode(fieldRefNode, "AssociationName", base.AssociationInfo.Association.Name);
			}
		}

		// Token: 0x17003E47 RID: 15943
		// (get) Token: 0x0600CD86 RID: 52614 RVA: 0x0052163F File Offset: 0x0051F83F
		// (set) Token: 0x0600CD87 RID: 52615 RVA: 0x00521660 File Offset: 0x0051F860
		public string SystemInstanceName
		{
			get
			{
				if (this.systemInstanceName == null)
				{
					this.systemInstanceName = this.GetProperty("SystemInstance");
				}
				return this.systemInstanceName;
			}
			set
			{
				this.systemInstanceName = value;
				this.SetPropertyOnThread("SystemInstance", value.ToString(CultureInfo.InvariantCulture));
			}
		}

		// Token: 0x17003E48 RID: 15944
		// (get) Token: 0x0600CD88 RID: 52616 RVA: 0x0052167F File Offset: 0x0051F87F
		// (set) Token: 0x0600CD89 RID: 52617 RVA: 0x005216B3 File Offset: 0x0051F8B3
		public string EntityNamespace
		{
			get
			{
				if (this.entityNamespace == null)
				{
					this.entityNamespace = this.GetProperty("EntityNamespace");
					if (string.IsNullOrEmpty(this.entityNamespace))
					{
						this.PerformUpgradeCheck();
					}
				}
				return this.entityNamespace;
			}
			set
			{
				this.entityNamespace = value;
				this.SetPropertyOnThread("EntityNamespace", value.ToString(CultureInfo.InvariantCulture));
			}
		}

		// Token: 0x17003E49 RID: 15945
		// (get) Token: 0x0600CD8A RID: 52618 RVA: 0x005216D2 File Offset: 0x0051F8D2
		// (set) Token: 0x0600CD8B RID: 52619 RVA: 0x00521706 File Offset: 0x0051F906
		public string EntityName
		{
			get
			{
				if (this.entityName == null)
				{
					this.entityName = this.GetProperty("EntityName");
					if (string.IsNullOrEmpty(this.entityName))
					{
						this.PerformUpgradeCheck();
					}
				}
				return this.entityName;
			}
			set
			{
				this.entityName = value;
				this.SetPropertyOnThread("EntityName", value.ToString(CultureInfo.InvariantCulture));
			}
		}

		// Token: 0x17003E4A RID: 15946
		// (get) Token: 0x0600CD8C RID: 52620 RVA: 0x00521725 File Offset: 0x0051F925
		// (set) Token: 0x0600CD8D RID: 52621 RVA: 0x00521746 File Offset: 0x0051F946
		internal string Entity
		{
			get
			{
				if (this.o12EntityName == null)
				{
					this.o12EntityName = this.GetProperty("Entity");
				}
				return this.o12EntityName;
			}
			set
			{
				this.o12EntityName = value;
				this.SetPropertyOnThread("Entity", value.ToString(CultureInfo.InvariantCulture));
			}
		}

		// Token: 0x17003E4B RID: 15947
		// (get) Token: 0x0600CD8E RID: 52622 RVA: 0x00521765 File Offset: 0x0051F965
		// (set) Token: 0x0600CD8F RID: 52623 RVA: 0x00521786 File Offset: 0x0051F986
		public string BdcFieldName
		{
			get
			{
				if (this.bdcFieldName == null)
				{
					this.bdcFieldName = this.GetProperty("BdcField");
				}
				return this.bdcFieldName;
			}
			set
			{
				this.bdcFieldName = value;
				this.SetPropertyOnThread("BdcField", value.ToString(CultureInfo.InvariantCulture));
			}
		}

		// Token: 0x0600CD90 RID: 52624 RVA: 0x005217A8 File Offset: 0x0051F9A8
		public string[] GetSecondaryFieldsNames()
		{
			if (this.secondaryFieldsNames == null)
			{
				this.PerformUpgradeCheck();
				string property = this.GetProperty("SecondaryFieldBdcNames");
				this.secondaryFieldsNames = this.SplitSecondaryFieldNames(property);
			}
			return this.secondaryFieldsNames;
		}

		// Token: 0x0600CD91 RID: 52625 RVA: 0x005217E4 File Offset: 0x0051F9E4
		public void SetSecondaryFieldsNames(string[] names)
		{
			this.secondaryFieldsNames = names;
			string text = this.JoinSecondaryFieldNames(names);
			this.SetPropertyOnThread("SecondaryFieldBdcNames", text);
		}

		// Token: 0x17003E4C RID: 15948
		// (get) Token: 0x0600CD92 RID: 52626 RVA: 0x0052180C File Offset: 0x0051FA0C
		// (set) Token: 0x0600CD93 RID: 52627 RVA: 0x0052182D File Offset: 0x0051FA2D
		public string Profile
		{
			get
			{
				if (this.profile == null)
				{
					this.profile = this.GetProperty("Profile");
				}
				return this.profile;
			}
			set
			{
				this.profile = value;
				this.SetPropertyOnThread("Profile", value);
			}
		}

		// Token: 0x17003E4D RID: 15949
		// (get) Token: 0x0600CD94 RID: 52628 RVA: 0x00521844 File Offset: 0x0051FA44
		// (set) Token: 0x0600CD95 RID: 52629 RVA: 0x005218D4 File Offset: 0x0051FAD4
		public bool HasActions
		{
			get
			{
				if (this.m_hasActions != null)
				{
					return this.m_hasActions.Value;
				}
				string property = this.GetProperty("HasActions");
				if (string.IsNullOrEmpty(property))
				{
					return false;
				}
				bool flag;
				try
				{
					flag = bool.Parse(property);
				}
				catch (FormatException)
				{
					ULS.SendTraceTag(892497780U, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.High, "FormatException when getting the HasActions flag from the list field");
					throw new BusinessDataListConfigurationException(SPResource.GetString(Thread.CurrentThread.CurrentCulture, "Exception_BusinessDataField_cs0", new object[0]));
				}
				return flag;
			}
			set
			{
				this.m_hasActions = new bool?(value);
				this.SetPropertyOnThread("HasActions", value.ToString());
			}
		}

		// Token: 0x17003E4E RID: 15950
		// (get) Token: 0x0600CD96 RID: 52630 RVA: 0x005218F4 File Offset: 0x0051FAF4
		internal bool ContainsDefaultAction
		{
			get
			{
				bool flag = false;
				this.PerformUpgradeCheck();
				this.entityName = this.GetPropertyValueFromThreadOrList("EntityName");
				this.entityNamespace = this.GetPropertyValueFromThreadOrList("EntityNamespace");
				try
				{
					IEntity entity = BdcClientUtil.GetEntity(this.MetadataCatalog, this.entityNamespace, this.entityName);
					if (entity != null)
					{
						flag = entity.ContainsDefaultAction();
					}
				}
				catch (MetadataObjectNotFoundException)
				{
					flag = false;
				}
				return flag;
			}
		}

		// Token: 0x17003E4F RID: 15951
		// (get) Token: 0x0600CD97 RID: 52631 RVA: 0x00521968 File Offset: 0x0051FB68
		private XmlDocument SchemaXmlDoc
		{
			get
			{
				if (this.m_schemaXmlDoc == null)
				{
					string schemaXml = base.SchemaXml;
					this.m_schemaXmlDoc = new XmlDocument();
					using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(schemaXml)))
					{
						xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
						this.m_schemaXmlDoc.Load(xmlTextReader);
					}
				}
				return this.m_schemaXmlDoc;
			}
		}

		// Token: 0x17003E50 RID: 15952
		// (get) Token: 0x0600CD98 RID: 52632 RVA: 0x005219D0 File Offset: 0x0051FBD0
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public override BaseFieldControl FieldRenderingControl
		{
			get
			{
				return new BusinessDataFieldControl
				{
					FieldName = base.InternalName
				};
			}
		}

		// Token: 0x17003E51 RID: 15953
		// (get) Token: 0x0600CD99 RID: 52633 RVA: 0x005219F0 File Offset: 0x0051FBF0
		[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public override Microsoft.SharePoint.MobileControls.SPMobileBaseFieldControl FieldRenderingMobileControl
		{
			get
			{
				return new Microsoft.SharePoint.MobileControls.SPMobileBusinessDataField();
			}
		}

		// Token: 0x17003E52 RID: 15954
		// (get) Token: 0x0600CD9A RID: 52634 RVA: 0x005219F7 File Offset: 0x0051FBF7
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public override Microsoft.SharePoint.Mobile.WebControls.SPMobileBaseFieldControl FieldRenderingMobileWebControl
		{
			get
			{
				return new Microsoft.SharePoint.Mobile.WebControls.SPMobileBusinessDataField();
			}
		}

		// Token: 0x0600CD9B RID: 52635 RVA: 0x00521A00 File Offset: 0x0051FC00
		public override void OnAdded(SPAddFieldOptions op)
		{
			ULS.SendTraceTag(892497969U, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.Medium, "BusinessDataField::OnAdded called on field " + base.InternalName);
			if (this.callbackDone)
			{
				return;
			}
			this.callbackDone = true;
			if (this.m_Fields != null && this.m_Fields.List != null && this.m_Fields.List.BaseTemplate == SPListTemplateType.DocumentLibrary)
			{
				SQM.DpIncrementOne(SQMDP.DATAID_BDIWECT);
			}
			else if (this.m_Fields != null && this.m_Fields.List != null && this.m_Fields.List.BaseTemplate == SPListTemplateType.GenericList)
			{
				SQM.DpIncrementOne(SQMDP.DATAID_BDILECT);
			}
			string text = this.CreateIdField(op);
			if (text == null)
			{
				ULS.SendTraceTag(1702000182U, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.High, "BusinessDataField::OnAdded failed for " + base.InternalName + " because the column name was too long");
				return;
			}
			if (this.secondaryFieldsNames == null)
			{
				string propertyValueFromThreadOrList = this.GetPropertyValueFromThreadOrList("SecondaryFieldBdcNames");
				this.secondaryFieldsNames = this.SplitSecondaryFieldNames(propertyValueFromThreadOrList);
			}
			string text2 = this.AddNeededSecondaryFields("", new string[0], this.secondaryFieldsNames, op);
			base.SchemaXml = this.ConstructPrimaryFieldXml(text, text2, op);
			this.CleanThreadLocalStorage();
		}

		// Token: 0x0600CD9C RID: 52636 RVA: 0x00521B28 File Offset: 0x0051FD28
		public override void OnUpdated()
		{
			ULS.SendTraceTag(892497973U, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.Medium, "BusinessDataField::OnUpdated called");
			if (this.callbackDone)
			{
				return;
			}
			string property = this.GetProperty("RelatedField");
			if (property == null)
			{
				return;
			}
			string property2 = this.GetProperty("SecondaryFieldWssNames");
			string[] array = this.SplitSecondaryFieldNames(this.GetPropertyValueFromThreadOrList("SecondaryFieldBdcNames"));
			string[] array2 = this.SplitSecondaryFieldNames(this.GetProperty("SecondaryFieldBdcNames"));
			SPAddFieldOptions spaddFieldOptions = (SPAddFieldOptions)Enum.Parse(typeof(SPAddFieldOptions), this.GetProperty("AddFieldOption"), true);
			this.DeleteUnneededSecondaryFields(property2, array2, array);
			string text = this.AddNeededSecondaryFields(property2, array2, array, spaddFieldOptions);
			this.callbackDone = true;
			base.SchemaXml = this.ConstructPrimaryFieldXml(property, text, spaddFieldOptions);
			this.CleanThreadLocalStorage();
		}

		// Token: 0x0600CD9D RID: 52637 RVA: 0x00521BEC File Offset: 0x0051FDEC
		private bool IsInDefaultView()
		{
			SPView defaultView = this.m_Fields.List.DefaultView;
			return defaultView.ViewFields.Exists(base.InternalName);
		}

		// Token: 0x0600CD9E RID: 52638 RVA: 0x00521C1C File Offset: 0x0051FE1C
		private string ConstructPrimaryFieldXml(string idFieldInternalName, string secondaryFieldsInternalNames, SPAddFieldOptions op)
		{
			XmlDocument schemaXmlDoc = this.SchemaXmlDoc;
			this.AddAttributeFromThreadOrList(schemaXmlDoc, "SystemInstance");
			this.AddAttributeFromThreadOrList(schemaXmlDoc, "EntityNamespace");
			this.AddAttributeFromThreadOrList(schemaXmlDoc, "EntityName");
			this.AddAttributeFromThreadOrList(schemaXmlDoc, "BdcField");
			this.AddAttributeFromThreadOrList(schemaXmlDoc, "Profile");
			this.AddAttributeFromThreadOrList(schemaXmlDoc, "HasActions");
			this.AddAttributeFromThreadOrList(schemaXmlDoc, "SecondaryFieldBdcNames");
			this.UpdateAttributeOnField(schemaXmlDoc, "RelatedField", idFieldInternalName);
			this.UpdateAttributeOnField(schemaXmlDoc, "SecondaryFieldWssNames", secondaryFieldsInternalNames);
			this.UpdateAttributeOnField(schemaXmlDoc, "RelatedFieldBDCField", this.GetPropertyValueFromThreadOrList("IdField"));
			this.UpdateFieldStaticNames(schemaXmlDoc, "RelatedFieldWssStaticName", idFieldInternalName);
			if (secondaryFieldsInternalNames.Length > 14000)
			{
				ULS.SendTraceTag(1731227761U, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.High, "BusinessDataField::The encoded string for external data secondary fields is too large for column: " + base.Title);
			}
			this.UpdateFieldStaticNames(schemaXmlDoc, "SecondaryFieldsWssStaticNames", secondaryFieldsInternalNames);
			this.UpdateAttributeOnField(schemaXmlDoc, "AddFieldOption", op.ToString());
			return schemaXmlDoc.OuterXml;
		}

		// Token: 0x0600CD9F RID: 52639 RVA: 0x00521D1A File Offset: 0x0051FF1A
		private void UpdateFieldStaticNames(XmlDocument xmlDoc, string attributeName, string fields)
		{
			this.UpdateAttributeOnField(xmlDoc, attributeName, fields);
		}

		// Token: 0x0600CDA0 RID: 52640 RVA: 0x00521D28 File Offset: 0x0051FF28
		public override void OnDeleting()
		{
			ULS.SendTraceTag(892497976U, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.Medium, "BusinessDataField::OnDeleting called");
			if (this.callbackDone)
			{
				return;
			}
			this.callbackDone = true;
			string property = this.GetProperty("SecondaryFieldWssNames");
			string[] array = this.SplitSecondaryFieldNames(this.GetProperty("SecondaryFieldBdcNames"));
			this.DeleteAuxiliaryField(base.RelatedField);
			this.DeleteUnneededSecondaryFields(property, array, new string[0]);
		}

		// Token: 0x0600CDA1 RID: 52641 RVA: 0x00521D93 File Offset: 0x0051FF93
		private string[] SplitSecondaryFieldNames(string namesString)
		{
			if (string.IsNullOrEmpty(namesString))
			{
				return new string[0];
			}
			return BdcClientUtil.SplitStrings(namesString);
		}

		// Token: 0x0600CDA2 RID: 52642 RVA: 0x00521DAC File Offset: 0x0051FFAC
		private string[] O12SplitSecondaryFieldNames(string namesString)
		{
			if (string.IsNullOrEmpty(namesString))
			{
				return new string[0];
			}
			string[] array = namesString.Split(new char[] { ':' });
			string[] array2 = new string[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array2[i] = HttpUtility.UrlDecode(array[i]);
			}
			return array2;
		}

		// Token: 0x0600CDA3 RID: 52643 RVA: 0x00521DFF File Offset: 0x0051FFFF
		private string JoinSecondaryFieldNames(string[] nameArray)
		{
			return BdcClientUtil.CombineStrings(nameArray);
		}

		// Token: 0x0600CDA4 RID: 52644 RVA: 0x00521E08 File Offset: 0x00520008
		private void SetPropertyOnThread(string propName, string value)
		{
			LocalDataStoreSlot namedDataSlot = Thread.GetNamedDataSlot(propName);
			Thread.SetData(namedDataSlot, value);
		}

		// Token: 0x0600CDA5 RID: 52645 RVA: 0x00521E24 File Offset: 0x00520024
		private string GetPropertyValueFromThreadOrList(string propName)
		{
			string text = this.GetPropertyFromThread(propName);
			if (text == null)
			{
				text = this.GetProperty(propName);
			}
			return text;
		}

		// Token: 0x0600CDA6 RID: 52646 RVA: 0x00521E48 File Offset: 0x00520048
		private string GetPropertyFromThread(string propName)
		{
			LocalDataStoreSlot namedDataSlot = Thread.GetNamedDataSlot(propName);
			return (string)Thread.GetData(namedDataSlot);
		}

		// Token: 0x0600CDA7 RID: 52647 RVA: 0x00521E68 File Offset: 0x00520068
		private void CleanThreadLocalStorage()
		{
			Thread.FreeNamedDataSlot("SystemInstance");
			Thread.FreeNamedDataSlot("SecondaryFieldBdcNames");
			Thread.FreeNamedDataSlot("IdField");
			Thread.FreeNamedDataSlot("BdcField");
			Thread.FreeNamedDataSlot("EntityNamespace");
			Thread.FreeNamedDataSlot("EntityName");
			Thread.FreeNamedDataSlot("Profile");
			Thread.FreeNamedDataSlot("HasActions");
			Thread.FreeNamedDataSlot("Entity");
		}

		// Token: 0x0600CDA8 RID: 52648 RVA: 0x00521ED0 File Offset: 0x005200D0
		private void UpdateAttributeOnField(XmlDocument xmlDoc, string attributeName, string attributeValue)
		{
			XmlElement documentElement = xmlDoc.DocumentElement;
			XmlAttribute xmlAttribute = documentElement.Attributes[attributeName];
			if (xmlAttribute == null)
			{
				xmlAttribute = xmlDoc.CreateAttribute(attributeName);
			}
			xmlAttribute.Value = attributeValue;
			documentElement.Attributes.Append(xmlAttribute);
		}

		// Token: 0x0600CDA9 RID: 52649 RVA: 0x00521F10 File Offset: 0x00520110
		private void AddAttributeFromThreadOrList(XmlDocument xmlDoc, string propName)
		{
			this.UpdateAttributeOnField(xmlDoc, propName, this.GetPropertyValueFromThreadOrList(propName));
		}

		// Token: 0x0600CDAA RID: 52650 RVA: 0x00521F24 File Offset: 0x00520124
		private string AddNeededSecondaryFields(string wssNames, string[] oldNames, string[] newNames, SPAddFieldOptions op)
		{
			string[] array = this.SplitSecondaryFieldNames(wssNames);
			ArrayList arrayList = new ArrayList();
			int i = 0;
			while (i < newNames.Length)
			{
				string text = null;
				bool flag = false;
				for (int j = 0; j < oldNames.Length; j++)
				{
					if (oldNames[j] == newNames[i])
					{
						text = array[j];
						flag = true;
						break;
					}
				}
				if (flag)
				{
					goto IL_0057;
				}
				text = this.CreateSpFieldForBdcType(newNames[i], false, true, false, op);
				if (text != null)
				{
					goto IL_0057;
				}
				IL_005F:
				i++;
				continue;
				IL_0057:
				arrayList.Add(text);
				goto IL_005F;
			}
			string[] array2 = new string[arrayList.Count];
			int num = 0;
			foreach (object obj in arrayList)
			{
				string text2 = (string)obj;
				array2[num++] = text2;
			}
			return this.JoinSecondaryFieldNames(array2);
		}

		// Token: 0x0600CDAB RID: 52651 RVA: 0x00522008 File Offset: 0x00520208
		private void DeleteUnneededSecondaryFields(string wssNames, string[] oldNames, string[] newNames)
		{
			if (string.IsNullOrEmpty(wssNames))
			{
				return;
			}
			string[] array = this.SplitSecondaryFieldNames(wssNames);
			for (int i = 0; i < oldNames.Length; i++)
			{
				bool flag = false;
				for (int j = 0; j < newNames.Length; j++)
				{
					if (newNames[j] == oldNames[i])
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					this.DeleteAuxiliaryField(array[i]);
				}
			}
		}

		// Token: 0x0600CDAC RID: 52652 RVA: 0x00522064 File Offset: 0x00520264
		private void DeleteAuxiliaryField(string fieldName)
		{
			ULS.SendTraceTag(892498025U, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.Medium, "BusinessDataField::DeleteAuxiliaryField is about to delete field " + fieldName);
			try
			{
				SPField fieldByInternalName = this.m_Fields.GetFieldByInternalName(fieldName);
				string schemaXml = fieldByInternalName.SchemaXml;
				XmlDocument xmlDocument = new XmlDocument();
				using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(schemaXml)))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					xmlDocument.Load(xmlTextReader);
				}
				this.UpdateAttributeOnField(xmlDocument, "Hidden", "FALSE");
				this.UpdateAttributeOnField(xmlDocument, "ReadOnly", "FALSE");
				fieldByInternalName.SchemaXml = xmlDocument.OuterXml;
				base.ParentList.Fields.Delete(fieldName);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(892498026U, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.High, "Exception in BusinessDataField while deleting auxiliary field: " + ex.ToString());
			}
		}

		// Token: 0x0600CDAD RID: 52653 RVA: 0x00522150 File Offset: 0x00520350
		private string CreateIdField(SPAddFieldOptions op)
		{
			string propertyValueFromThreadOrList = this.GetPropertyValueFromThreadOrList("EntityName");
			string propertyValueFromThreadOrList2 = this.GetPropertyValueFromThreadOrList("EntityNamespace");
			if (string.IsNullOrEmpty(propertyValueFromThreadOrList) || string.IsNullOrEmpty(propertyValueFromThreadOrList2))
			{
				throw new BusinessDataListConfigurationException(SPResource.GetString(Thread.CurrentThread.CurrentCulture, "Exception_BusinessDataField_cs1", new object[0]));
			}
			return this.CreateSpFieldForBdcType(propertyValueFromThreadOrList + "_ID", true, true, true, op);
		}

		// Token: 0x0600CDAE RID: 52654 RVA: 0x005221BC File Offset: 0x005203BC
		private bool IsWssTypeNumber(Type dotNetType)
		{
			bool flag = false;
			if (dotNetType.Equals(typeof(byte)) || dotNetType.Equals(typeof(byte?)) || dotNetType.Equals(typeof(sbyte)) || dotNetType.Equals(typeof(sbyte?)) || dotNetType.Equals(typeof(decimal)) || dotNetType.Equals(typeof(decimal?)) || dotNetType.Equals(typeof(double)) || dotNetType.Equals(typeof(double?)) || dotNetType.Equals(typeof(float)) || dotNetType.Equals(typeof(float?)) || dotNetType.Equals(typeof(short)) || dotNetType.Equals(typeof(short?)) || dotNetType.Equals(typeof(int)) || dotNetType.Equals(typeof(int?)) || dotNetType.Equals(typeof(long)) || dotNetType.Equals(typeof(long?)) || dotNetType.Equals(typeof(ushort)) || dotNetType.Equals(typeof(ushort?)) || dotNetType.Equals(typeof(uint)) || dotNetType.Equals(typeof(uint?)) || dotNetType.Equals(typeof(ulong)) || dotNetType.Equals(typeof(ulong?)))
			{
				flag = true;
			}
			return flag;
		}

		// Token: 0x0600CDAF RID: 52655 RVA: 0x00522384 File Offset: 0x00520584
		private string GetWssTypeForBdcType(ITypeDescriptor typeDescriptor)
		{
			string text = "Note";
			Type dotNetType = typeDescriptor.GetParameter().TypeReflector.GetDotNetType(typeDescriptor);
			if (this.IsWssTypeNumber(dotNetType))
			{
				text = "Number";
			}
			else if (dotNetType.Equals(typeof(bool)) || dotNetType.Equals(typeof(bool?)))
			{
				text = "Boolean";
			}
			else if (dotNetType.Equals(typeof(char)) || dotNetType.Equals(typeof(char?)) || dotNetType.Equals(typeof(Guid)) || dotNetType.Equals(typeof(Guid?)))
			{
				text = "Text";
			}
			return text;
		}

		// Token: 0x0600CDB0 RID: 52656 RVA: 0x00522438 File Offset: 0x00520638
		private string CreateSpFieldForBdcType(string bdcName, bool hidden, bool readOnly, bool idField, SPAddFieldOptions op)
		{
			ITypeDescriptor typeDescriptor = null;
			string text = bdcName;
			string text2 = bdcName;
			if (!idField)
			{
				foreach (IField field in this.BdcFields)
				{
					if (field.Name == bdcName)
					{
						typeDescriptor = field.TypeDescriptor;
						text2 = typeDescriptor.Name;
					}
				}
				text = base.Title + ": ";
				if (typeDescriptor.ContainsLocalizedDisplayName())
				{
					text += typeDescriptor.GetLocalizedDisplayName();
				}
				else
				{
					text += typeDescriptor.GetDefaultDisplayName();
				}
			}
			if (text.Length > 255)
			{
				ULS.SendTraceTag(1702000183U, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.Medium, "BusinessDataField::CreateSpFieldForBdcType field creation failed because it is too long: " + text);
				return null;
			}
			ULS.SendTraceTag(892498028U, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.Medium, "BusinessDataField::CreateSpFieldForBdcType is about to create field " + text);
			string text3 = "Note";
			if (!idField)
			{
				text3 = this.GetWssTypeForBdcType(typeDescriptor);
			}
			SPField spfield = this.m_Fields.CreateNewField(text3, text);
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(spfield.SchemaXml)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			if (hidden)
			{
				this.UpdateAttributeOnField(xmlDocument, "Hidden", "TRUE");
			}
			if (readOnly)
			{
				this.UpdateAttributeOnField(xmlDocument, "ReadOnly", "TRUE");
			}
			this.UpdateAttributeOnField(xmlDocument, "BdcField", text2);
			bool flag = !hidden && this.IsInDefaultView();
			if (idField)
			{
				op &= ~SPAddFieldOptions.AddFieldToDefaultView;
			}
			return this.m_Fields.AddFieldAsXml(xmlDocument.OuterXml, flag, op);
		}

		// Token: 0x0600CDB1 RID: 52657 RVA: 0x005225F8 File Offset: 0x005207F8
		private void PerformUpgradeCheck()
		{
			if (this.upgradeCheckAttempted)
			{
				return;
			}
			this.upgradeCheckAttempted = true;
			if (!string.IsNullOrEmpty(this.GetProperty("EntityNamespace")) || !string.IsNullOrEmpty(this.GetProperty("EntityName")))
			{
				return;
			}
			if (this.MetadataCatalog == null)
			{
				return;
			}
			this.o12EntityName = this.GetPropertyValueFromThreadOrList("Entity");
			if (string.IsNullOrEmpty(this.o12EntityName))
			{
				return;
			}
			ULS.SendTraceTag(946745709U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Verbose, "Business Data field upgrade : starting upgrade of field with entity name \"{0}\".", new object[] { this.o12EntityName });
			bool flag = false;
			INamespacedEntityDictionaryDictionary entities = this.MetadataCatalog.GetEntities(this.o12EntityName);
			if (entities != null)
			{
				for (int i = 0; i < entities.Count; i++)
				{
					if (flag)
					{
						break;
					}
					INamedEntityDictionary value = entities[i].Value;
					if (value != null)
					{
						for (int j = 0; j < value.Count; j++)
						{
							if (value[j].Key == this.o12EntityName && SPBusinessDataField.TryFindLobSystemInstance(this.MetadataCatalog, entities[i].Key, this.o12EntityName, this.SystemInstanceName))
							{
								flag = true;
								this.entityName = this.o12EntityName;
								this.entityNamespace = entities[i].Key;
								if (!string.IsNullOrEmpty(this.Profile))
								{
									this.Profile = BdcClientUtil.BuildActionRedirectorUrl(this.entityNamespace, this.entityName, this.SystemInstanceName, null, null, true);
								}
								this.SetPropertyOnThread("EntityNamespace", this.entityNamespace);
								base.SetFieldAttributeValue("EntityNamespace", this.entityNamespace);
								this.SetPropertyOnThread("EntityName", this.entityName);
								base.SetFieldAttributeValue("EntityName", this.entityName);
								ULS.SendTraceTag(946745710U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Verbose, "Business Data field upgrade : matched entity \"{0}\" to namespace \"{1}\".", new object[] { this.entityName, this.entityNamespace });
							}
						}
					}
				}
			}
			try
			{
				this.SetSecondaryFieldsNames(this.O12SplitSecondaryFieldNames(this.GetProperty("SecondaryFieldBdcNames")));
				base.SetFieldAttributeValue("SecondaryFieldBdcNames", this.GetPropertyFromThread("SecondaryFieldBdcNames"));
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(946745711U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Medium, "Business Data field upgrade : failed to upgrade the secondary BDC fileds.\n{0}", new object[] { ex.ToString() });
				throw;
			}
			try
			{
				this.SetPropertyOnThread("SecondaryFieldWssNames", this.JoinSecondaryFieldNames(this.O12SplitSecondaryFieldNames(this.GetProperty("SecondaryFieldWssNames"))));
				base.SetFieldAttributeValue("SecondaryFieldWssNames", this.GetPropertyFromThread("SecondaryFieldWssNames"));
				this.SetPropertyOnThread("SecondaryFieldsWssStaticNames", this.JoinSecondaryFieldNames(this.O12SplitSecondaryFieldNames(this.GetProperty("SecondaryFieldsWssStaticNames"))));
				base.SetFieldAttributeValue("SecondaryFieldsWssStaticNames", this.GetPropertyFromThread("SecondaryFieldsWssStaticNames"));
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(946745712U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Medium, "Business Data field upgrade : failed to upgrade the secondary WSS fileds.\n{0}", new object[] { ex2.ToString() });
				throw;
			}
			if (flag)
			{
				SPSecurity.RunWithElevatedPrivileges(new WaitCallback(SPBusinessDataField.PerformUpgrade), this);
			}
			else
			{
				ULS.SendTraceTag(946745713U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.High, "Business Data field upgrade : failed to match entity \"{0}\".", new object[] { this.o12EntityName });
			}
			ULS.SendTraceTag(946745714U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Verbose, "Business Data field upgrade : ending upgrade of field with entity name \"{0}\".", new object[] { this.o12EntityName });
		}

		// Token: 0x0600CDB2 RID: 52658 RVA: 0x00522994 File Offset: 0x00520B94
		private static bool TryFindLobSystemInstance(IMetadataCatalog metadataCatalog, string entityNamespace, string entityName, string lobSystemInstanceName)
		{
			bool flag = false;
			IEntity entity = BdcClientUtil.GetEntity(metadataCatalog, entityNamespace, entityName);
			if (entity != null)
			{
				flag = entity.GetLobSystem().GetLobSystemInstances().ContainsKey(lobSystemInstanceName);
			}
			return flag;
		}

		// Token: 0x0600CDB3 RID: 52659 RVA: 0x005229C4 File Offset: 0x00520BC4
		private static void PerformUpgrade(object state)
		{
			try
			{
				SPBusinessDataField spbusinessDataField = (SPBusinessDataField)state;
				if (!spbusinessDataField.Fields.ReadOnly)
				{
					SPWeb parentWeb = spbusinessDataField.Fields.List.ParentWeb;
					bool allowUnsafeUpdates = parentWeb.AllowUnsafeUpdates;
					bool flag = spbusinessDataField.callbackDone;
					try
					{
						parentWeb.AllowUnsafeUpdates = true;
						spbusinessDataField.callbackDone = true;
						spbusinessDataField.Update();
					}
					finally
					{
						spbusinessDataField.callbackDone = flag;
						parentWeb.AllowUnsafeUpdates = allowUnsafeUpdates;
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(946745715U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Medium, "Business Data field upgrade : failed to persist the upgraded field metadata.\n{0}", new object[] { ex.ToString() });
				throw;
			}
		}

		// Token: 0x040083AB RID: 33707
		internal const string SystemInstanceFieldPropName = "SystemInstance";

		// Token: 0x040083AC RID: 33708
		internal const string SecondaryFieldWssNamesFieldPropName = "SecondaryFieldWssNames";

		// Token: 0x040083AD RID: 33709
		internal const string SecondaryFieldBdcNamesFieldPropName = "SecondaryFieldBdcNames";

		// Token: 0x040083AE RID: 33710
		internal const string IdFieldFieldPropName = "IdField";

		// Token: 0x040083AF RID: 33711
		internal const string RelatedFieldFieldPropName = "RelatedField";

		// Token: 0x040083B0 RID: 33712
		internal const string BdcFieldFieldPropName = "BdcField";

		// Token: 0x040083B1 RID: 33713
		internal const string EntityNamespaceFieldPropName = "EntityNamespace";

		// Token: 0x040083B2 RID: 33714
		internal const string EntityNameFieldPropName = "EntityName";

		// Token: 0x040083B3 RID: 33715
		internal const string O12EntityNameFieldPropName = "Entity";

		// Token: 0x040083B4 RID: 33716
		internal const string UrlFieldPropName = "Profile";

		// Token: 0x040083B5 RID: 33717
		internal const string HasActionsFieldPropName = "HasActions";

		// Token: 0x040083B6 RID: 33718
		internal const string HiddenFieldPropName = "Hidden";

		// Token: 0x040083B7 RID: 33719
		internal const string ReadOnlyFieldPropName = "ReadOnly";

		// Token: 0x040083B8 RID: 33720
		internal const string AddFieldOptionPropName = "AddFieldOption";

		// Token: 0x040083B9 RID: 33721
		internal const string SecondaryFieldsWssStaticNamesFieldPropName = "SecondaryFieldsWssStaticNames";

		// Token: 0x040083BA RID: 33722
		internal const string RelatedFieldWssStaticName = "RelatedFieldWssStaticName";

		// Token: 0x040083BB RID: 33723
		internal const string RelatedFieldBDCFieldFieldPropName = "RelatedFieldBDCField";

		// Token: 0x040083BC RID: 33724
		private SPFieldCollection m_Fields;

		// Token: 0x040083BD RID: 33725
		private bool callbackDone;

		// Token: 0x040083BE RID: 33726
		private IFieldCollection bdcFields;

		// Token: 0x040083BF RID: 33727
		private IMetadataCatalog metadataCatalog;

		// Token: 0x040083C0 RID: 33728
		private string systemInstanceName;

		// Token: 0x040083C1 RID: 33729
		private string entityNamespace;

		// Token: 0x040083C2 RID: 33730
		private string entityName;

		// Token: 0x040083C3 RID: 33731
		private string o12EntityName;

		// Token: 0x040083C4 RID: 33732
		private string bdcFieldName;

		// Token: 0x040083C5 RID: 33733
		private string[] secondaryFieldsNames;

		// Token: 0x040083C6 RID: 33734
		private string profile;

		// Token: 0x040083C7 RID: 33735
		private bool? m_hasActions;

		// Token: 0x040083C8 RID: 33736
		private XmlDocument m_schemaXmlDoc;

		// Token: 0x040083C9 RID: 33737
		private bool upgradeCheckAttempted;
	}
}
