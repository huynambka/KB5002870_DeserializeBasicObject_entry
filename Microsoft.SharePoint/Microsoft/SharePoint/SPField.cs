using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web;
using System.Xml;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Mobile.WebControls;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint
{
	// Token: 0x02001187 RID: 4487
	[SubsetCallableType(ForcePolymorphicForReturnTypes = true)]
	[ClientCallableType(Name = "Field", ServerTypeId = "{C4121B04-0F57-4b1d-A145-D25426B16480}", FactoryType = typeof(SPObjectFactory), ObjectUrlPathPropertyName = "Microsoft.SharePoint.SPObjectUrlPath.GetUrlPath", ObjectIdentityPropertyName = "CanonicalId", EntityKeyPropertyNames = "Id", PatchUpdateMethodClientName = "Update", PutUpdateMethodClientName = "Update", DeleteMethodClientName = "DeleteObject", PublicServerStub = true, SampleUrl = "{apiroot}/web/lists({listid})/fields({fieldid})")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPField
	{
		// Token: 0x0600B3C6 RID: 46022 RVA: 0x0048487C File Offset: 0x00482A7C
		public SPField(SPFieldCollection fields, string fieldName)
		{
			this.m_Fields = fields;
			this.m_strInterName = fieldName;
			this.m_Index = this.m_Fields.GetIndexForInternalName(this.m_strInterName);
		}

		// Token: 0x0600B3C7 RID: 46023 RVA: 0x0048491C File Offset: 0x00482B1C
		internal SPField(SPFieldCollection fields, int ifld)
		{
			this.m_Fields = fields;
			this.m_Index = ifld;
			this.InitInternalName();
		}

		// Token: 0x0600B3C8 RID: 46024 RVA: 0x004849AC File Offset: 0x00482BAC
		internal SPField(SPFieldCollection fields, int ifld, string typeName)
		{
			this.m_Fields = fields;
			this.m_Index = ifld;
			this.InitInternalName();
			this.m_strTypeNameExternalData = typeName;
		}

		// Token: 0x0600B3C9 RID: 46025 RVA: 0x00484A40 File Offset: 0x00482C40
		public SPField(SPFieldCollection fields, string typeName, string displayName)
		{
			if (fields == null || string.IsNullOrEmpty(typeName) || string.IsNullOrEmpty(displayName))
			{
				throw new ArgumentNullException();
			}
			this.m_Fields = fields;
			XmlDocument xmlDocument = new XmlDocument();
			XmlElement documentElement = xmlDocument.DocumentElement;
			this.m_node = xmlDocument.CreateElement("Field");
			this.OnInitFieldNode();
			if (this.HasExternalDataSource)
			{
				this.m_strInterName = displayName;
				this.m_strTypeNameExternalData = typeName;
				this.m_Index = this.m_Fields.GetIndexForInternalName(this.m_strInterName);
				return;
			}
			this.SetFieldAttributeValue("Type", typeName);
			this.SetFieldAttributeValue("DisplayName", displayName);
		}

		// Token: 0x0600B3CA RID: 46026 RVA: 0x00484B45 File Offset: 0x00482D45
		protected internal virtual void OnInitFieldNode()
		{
		}

		// Token: 0x17003605 RID: 13829
		// (get) Token: 0x0600B3CB RID: 46027 RVA: 0x00484B48 File Offset: 0x00482D48
		public SPFieldTypeDefinition FieldTypeDefinition
		{
			get
			{
				if (this.m_fieldTypeDefinition == null)
				{
					this.m_fieldTypeDefinition = SPField.GetFieldTypeDefinitionForType(this.Fields, this.TypeAsString);
					if (this.m_fieldTypeDefinition == null)
					{
						string @string = SPResource.GetString("InvalidFieldType", new object[] { this.TypeAsString });
						SPUtility.ThrowArgumentExceptionWithTraceTag(1651389750U, ULSCat.msoulscat_WSS_General, @string, typeof(ArgumentException));
					}
				}
				return this.m_fieldTypeDefinition;
			}
		}

		// Token: 0x17003606 RID: 13830
		// (get) Token: 0x0600B3CC RID: 46028 RVA: 0x00484BB8 File Offset: 0x00482DB8
		internal bool IsTaxField
		{
			get
			{
				return this.TypeAsString.Equals("TaxonomyFieldType", StringComparison.OrdinalIgnoreCase) || this.TypeAsString.Equals("TaxonomyFieldTypeMulti", StringComparison.OrdinalIgnoreCase);
			}
		}

		// Token: 0x17003607 RID: 13831
		// (get) Token: 0x0600B3CD RID: 46029 RVA: 0x00484BE0 File Offset: 0x00482DE0
		private SPChunked2DObjectArray FieldsSA
		{
			get
			{
				if (this.HasExternalDataSource)
				{
					SPExternalList.ThrowNotSupportedExceptionForProperty("FieldsSA", true, base.GetType());
				}
				if (this.Fields.IsDirty)
				{
					this.Fields.Undirty(false);
					this.m_node = null;
					this.m_Index = this.Fields.GetIndexForInternalName(this.m_strInterName);
				}
				return this.Fields.FieldsSafeArray;
			}
		}

		// Token: 0x17003608 RID: 13832
		// (get) Token: 0x0600B3CE RID: 46030 RVA: 0x00484C48 File Offset: 0x00482E48
		private object[] FieldsSAFullXML
		{
			get
			{
				if (this.Fields.IsDirty || this.Fields.FieldsSafeArrayFullXML == null)
				{
					this.Fields.Undirty(true);
					this.m_node = null;
					this.m_Index = this.Fields.GetIndexForInternalName(this.m_strInterName);
				}
				return this.Fields.FieldsSafeArrayFullXML;
			}
		}

		// Token: 0x17003609 RID: 13833
		// (set) Token: 0x0600B3CF RID: 46031 RVA: 0x00484CA4 File Offset: 0x00482EA4
		internal Guid FeatureId
		{
			set
			{
				this.m_featureId = value;
			}
		}

		// Token: 0x1700360A RID: 13834
		// (set) Token: 0x0600B3D0 RID: 46032 RVA: 0x00484CAD File Offset: 0x00482EAD
		internal Guid SolutionId
		{
			set
			{
				this.m_solutionId = value;
			}
		}

		// Token: 0x1700360B RID: 13835
		// (get) Token: 0x0600B3D1 RID: 46033 RVA: 0x00484CB8 File Offset: 0x00482EB8
		internal XmlNode Node
		{
			get
			{
				if (this.m_strInterName == null)
				{
					return this.m_node;
				}
				if (this.m_node == null)
				{
					object[] fieldsSAFullXML = this.FieldsSAFullXML;
					if (fieldsSAFullXML != null)
					{
						string text = (string)fieldsSAFullXML[this.m_Index];
						XmlDocument xmlDocument = new XmlDocument();
						try
						{
							using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(text)))
							{
								xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
								xmlDocument.Load(xmlTextReader);
							}
						}
						catch (Exception)
						{
							using (XmlTextReader xmlTextReader2 = new XmlTextReader(new StringReader(SPStringUtility.RemoveControlChars(text))))
							{
								xmlTextReader2.DtdProcessing = DtdProcessing.Prohibit;
								xmlDocument.Load(xmlTextReader2);
							}
						}
						this.m_node = xmlDocument.DocumentElement;
						this.OnInitFieldNode();
					}
				}
				return this.m_node;
			}
		}

		// Token: 0x0600B3D2 RID: 46034 RVA: 0x00484D9C File Offset: 0x00482F9C
		internal static void AddAttributeNode(XmlNode fieldRefNode, string attributeName, string attributeValue)
		{
			SPFieldUtility.AddAttributeNode(fieldRefNode, attributeName, attributeValue);
		}

		// Token: 0x0600B3D3 RID: 46035 RVA: 0x00484DA8 File Offset: 0x00482FA8
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public virtual void AnnotateField(XmlNode fieldRefNode)
		{
			SPField.AddAttributeNode(fieldRefNode, "FieldType", this.TypeAsString);
			if (this.Required)
			{
				SPField.AddAttributeNode(fieldRefNode, "Required", "TRUE");
			}
			SPField spfield = this;
			string text = (this.ParentList.HasExternalDataSource ? string.Empty : this.DisplayNameSrcField);
			if (!string.IsNullOrEmpty(text))
			{
				spfield = this.ParentList.Fields.GetFieldByInternalName(text, false);
				if (spfield == null)
				{
					spfield = this;
				}
			}
			else
			{
				text = this.InternalName;
			}
			SPField.AddAttributeNode(fieldRefNode, "RealFieldName", text);
			string direction = spfield.Direction;
			if (!string.IsNullOrEmpty(direction) && !string.Equals(direction, "none", StringComparison.OrdinalIgnoreCase))
			{
				SPField.AddAttributeNode(fieldRefNode, "Direction", direction);
			}
			SPField.AddAttributeNode(fieldRefNode, "Name", this.InternalName);
			SPField.AddAttributeNode(fieldRefNode, "DisplayName", this.Title);
			SPField.AddAttributeNode(fieldRefNode, "ID", this.Id.ToString());
			if (!SPKillSwitch.IsActivated(SPField.s_AddFieldStaticNameKillSwitchId, "5/18/2017", "AddFieldStaticNameKillSwitch"))
			{
				SPField.AddAttributeNode(fieldRefNode, "StaticName", this.StaticName);
			}
			if (spfield.ReadOnlyField || spfield.Type == SPFieldType.Attachments)
			{
				SPField.AddAttributeNode(fieldRefNode, "ReadOnly", "TRUE");
			}
			if (this.CAMLRendering)
			{
				SPField.AddAttributeNode(fieldRefNode, "CAMLRendering", "TRUE");
			}
			if (spfield.Type == SPFieldType.URL)
			{
				SPField.AddAttributeNode(fieldRefNode, "Format", (((SPFieldUrl)spfield).DisplayFormat == SPUrlFieldFormatType.Image) ? "Image" : "Hyperlink");
			}
			if (!this.Sortable)
			{
				SPField.AddAttributeNode(fieldRefNode, XsltListViewWebPart.sortable, "FALSE");
			}
			if (!string.IsNullOrEmpty(this.ClassInfo))
			{
				SPField.AddAttributeNode(fieldRefNode, "ClassInfo", this.ClassInfo);
			}
			if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DocLibAccessbility))
			{
				SPField.AddAttributeNode(fieldRefNode, "role", this.TypeAsString);
				SPField.AddAttributeNode(fieldRefNode, "ariaLabel", this.Title);
			}
			if (!SPKillSwitch.IsActivated(SPField.s_ReturnFromBaseTypeKillswitch, "7/04/2017", "Return BaseType in Field Schema") && this.FromBaseType)
			{
				SPField.AddAttributeNode(fieldRefNode, "FromBaseType", "TRUE");
			}
		}

		// Token: 0x1700360C RID: 13836
		// (get) Token: 0x0600B3D4 RID: 46036 RVA: 0x00484FC4 File Offset: 0x004831C4
		internal XmlNode NodeLocalized
		{
			get
			{
				string text = null;
				XmlNode xmlNode = null;
				if (this.HasExternalDataSource)
				{
					StringBuilder stringBuilder = new StringBuilder();
					using (XmlTextWriter xmlTextWriter = new XmlTextWriter(new StringWriter(stringBuilder, CultureInfo.InvariantCulture)))
					{
						SPExternalList.GenerateFieldSchemaXml(this, xmlTextWriter);
					}
					text = stringBuilder.ToString();
				}
				else
				{
					text = this.Fields.Web.Request.LocalizeText(this.SchemaXmlWithResourceTokens, (uint)this.Fields.Web.UICulture.LCID, "core", true);
				}
				if (!string.IsNullOrEmpty(text))
				{
					XmlDocument xmlDocument = new XmlDocument();
					try
					{
						using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(text)))
						{
							xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
							xmlDocument.Load(xmlTextReader);
						}
					}
					catch (Exception)
					{
						using (XmlTextReader xmlTextReader2 = new XmlTextReader(new StringReader(SPStringUtility.RemoveControlChars(text))))
						{
							xmlTextReader2.DtdProcessing = DtdProcessing.Prohibit;
							xmlDocument.Load(xmlTextReader2);
						}
					}
					xmlNode = xmlDocument.DocumentElement;
				}
				return xmlNode;
			}
		}

		// Token: 0x1700360D RID: 13837
		// (get) Token: 0x0600B3D5 RID: 46037 RVA: 0x004850F8 File Offset: 0x004832F8
		internal SPFieldCollection Fields
		{
			get
			{
				return this.m_Fields;
			}
		}

		// Token: 0x1700360E RID: 13838
		// (get) Token: 0x0600B3D6 RID: 46038 RVA: 0x00485100 File Offset: 0x00483300
		private SPWeb Web
		{
			get
			{
				return this.Fields.Web;
			}
		}

		// Token: 0x1700360F RID: 13839
		// (get) Token: 0x0600B3D7 RID: 46039 RVA: 0x00485110 File Offset: 0x00483310
		[ClientCallableConstraint(FixedId = "2", Type = ClientCallableConstraintType.NotNull)]
		[ClientCallableConstraint(FixedId = "1", Type = ClientCallableConstraintType.NotEmpty)]
		[ClientCallable]
		public virtual string TypeDisplayName
		{
			get
			{
				string text;
				try
				{
					text = this.FieldTypeDefinition.TypeDisplayName;
				}
				catch (ArgumentException)
				{
					text = this.TypeAsString;
				}
				return text;
			}
		}

		// Token: 0x17003610 RID: 13840
		// (get) Token: 0x0600B3D8 RID: 46040 RVA: 0x00485148 File Offset: 0x00483348
		// (set) Token: 0x0600B3D9 RID: 46041 RVA: 0x0048515F File Offset: 0x0048335F
		public string XPath
		{
			get
			{
				if (this.HasExternalDataSource)
				{
					return null;
				}
				return this.GetFieldAttributeValue("Node");
			}
			set
			{
				if (this.HasExternalDataSource)
				{
					if (!string.IsNullOrEmpty(value))
					{
						SPExternalList.ThrowNotSupportedValueForSetter("XPath", value, base.GetType());
						return;
					}
				}
				else
				{
					this.SetFieldAttributeValue("Node", value);
				}
			}
		}

		// Token: 0x17003611 RID: 13841
		// (get) Token: 0x0600B3DA RID: 46042 RVA: 0x00485190 File Offset: 0x00483390
		// (set) Token: 0x0600B3DB RID: 46043 RVA: 0x00485198 File Offset: 0x00483398
		internal bool LimitLength { get; set; }

		// Token: 0x17003612 RID: 13842
		// (get) Token: 0x0600B3DC RID: 46044 RVA: 0x004851A1 File Offset: 0x004833A1
		// (set) Token: 0x0600B3DD RID: 46045 RVA: 0x004851B8 File Offset: 0x004833B8
		public string AggregationFunction
		{
			get
			{
				if (this.HasExternalDataSource)
				{
					return null;
				}
				return this.GetFieldAttributeValue("Aggregation");
			}
			set
			{
				if (this.HasExternalDataSource)
				{
					if (!string.IsNullOrEmpty(value))
					{
						SPExternalList.ThrowNotSupportedValueForSetter("AggregationFunction", value, base.GetType());
						return;
					}
				}
				else
				{
					this.SetFieldAttributeValue("Aggregation", value);
				}
			}
		}

		// Token: 0x17003613 RID: 13843
		// (get) Token: 0x0600B3DE RID: 46046 RVA: 0x004851E9 File Offset: 0x004833E9
		// (set) Token: 0x0600B3DF RID: 46047 RVA: 0x00485200 File Offset: 0x00483400
		public string PrimaryPITarget
		{
			get
			{
				if (this.HasExternalDataSource)
				{
					return null;
				}
				return this.GetFieldAttributeValue("PrimaryPITarget");
			}
			set
			{
				if (this.HasExternalDataSource)
				{
					if (!string.IsNullOrEmpty(value))
					{
						SPExternalList.ThrowNotSupportedValueForSetter("PrimaryPITarget", value, base.GetType());
						return;
					}
				}
				else
				{
					this.SetFieldAttributeValue("PrimaryPITarget", value);
				}
			}
		}

		// Token: 0x17003614 RID: 13844
		// (get) Token: 0x0600B3E0 RID: 46048 RVA: 0x00485231 File Offset: 0x00483431
		// (set) Token: 0x0600B3E1 RID: 46049 RVA: 0x00485248 File Offset: 0x00483448
		public string PrimaryPIAttribute
		{
			get
			{
				if (this.HasExternalDataSource)
				{
					return null;
				}
				return this.GetFieldAttributeValue("PrimaryPIAttribute");
			}
			set
			{
				if (this.HasExternalDataSource)
				{
					if (!string.IsNullOrEmpty(value))
					{
						SPExternalList.ThrowNotSupportedValueForSetter("PrimaryPIAttribute", value, base.GetType());
						return;
					}
				}
				else
				{
					this.SetFieldAttributeValue("PrimaryPIAttribute", value);
				}
			}
		}

		// Token: 0x17003615 RID: 13845
		// (get) Token: 0x0600B3E2 RID: 46050 RVA: 0x00485279 File Offset: 0x00483479
		// (set) Token: 0x0600B3E3 RID: 46051 RVA: 0x00485290 File Offset: 0x00483490
		public string PITarget
		{
			get
			{
				if (this.HasExternalDataSource)
				{
					return null;
				}
				return this.GetFieldAttributeValue("PITarget");
			}
			set
			{
				if (this.HasExternalDataSource)
				{
					if (!string.IsNullOrEmpty(value))
					{
						SPExternalList.ThrowNotSupportedValueForSetter("PITarget", value, base.GetType());
						return;
					}
				}
				else
				{
					this.SetFieldAttributeValue("PITarget", value);
				}
			}
		}

		// Token: 0x17003616 RID: 13846
		// (get) Token: 0x0600B3E4 RID: 46052 RVA: 0x004852C1 File Offset: 0x004834C1
		// (set) Token: 0x0600B3E5 RID: 46053 RVA: 0x004852D8 File Offset: 0x004834D8
		public string PIAttribute
		{
			get
			{
				if (this.HasExternalDataSource)
				{
					return null;
				}
				return this.GetFieldAttributeValue("PIAttribute");
			}
			set
			{
				if (this.HasExternalDataSource)
				{
					SPExternalList.ThrowNotSupportedValueForSetter("PIAttribute", value, base.GetType());
					return;
				}
				this.SetFieldAttributeValue("PIAttribute", value);
			}
		}

		// Token: 0x17003617 RID: 13847
		// (get) Token: 0x0600B3E6 RID: 46054 RVA: 0x00485304 File Offset: 0x00483504
		[ClientCallableConstraint(FixedId = "2", Type = ClientCallableConstraintType.NotNull)]
		[ClientCallableConstraint(FixedId = "1", Type = ClientCallableConstraintType.NotEmpty)]
		[ClientCallable]
		public string TypeShortDescription
		{
			get
			{
				string text;
				try
				{
					text = this.FieldTypeDefinition.TypeShortDescription;
				}
				catch (ArgumentException)
				{
					text = this.TypeAsString;
				}
				return text;
			}
		}

		// Token: 0x17003618 RID: 13848
		// (get) Token: 0x0600B3E7 RID: 46055 RVA: 0x0048533C File Offset: 0x0048353C
		public virtual Type FieldValueType
		{
			get
			{
				SPFieldType type = this.Type;
				if (type == SPFieldType.Guid)
				{
					return typeof(Guid);
				}
				return null;
			}
		}

		// Token: 0x17003619 RID: 13849
		// (get) Token: 0x0600B3E8 RID: 46056 RVA: 0x00485361 File Offset: 0x00483561
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public virtual BaseFieldControl FieldRenderingControl
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700361A RID: 13850
		// (get) Token: 0x0600B3E9 RID: 46057 RVA: 0x00485364 File Offset: 0x00483564
		[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public virtual Microsoft.SharePoint.MobileControls.SPMobileBaseFieldControl FieldRenderingMobileControl
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700361B RID: 13851
		// (get) Token: 0x0600B3EA RID: 46058 RVA: 0x00485367 File Offset: 0x00483567
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public virtual Microsoft.SharePoint.Mobile.WebControls.SPMobileBaseFieldControl FieldRenderingMobileWebControl
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700361C RID: 13852
		// (get) Token: 0x0600B3EB RID: 46059 RVA: 0x0048536A File Offset: 0x0048356A
		public SPList ParentList
		{
			get
			{
				return this.Fields.List;
			}
		}

		// Token: 0x1700361D RID: 13853
		// (get) Token: 0x0600B3EC RID: 46060 RVA: 0x00485377 File Offset: 0x00483577
		internal bool IsLookupToDocsField
		{
			get
			{
				if (this.isSpecialLookup != null)
				{
					return this.isSpecialLookup.Value;
				}
				this.isSpecialLookup = new bool?(SPListItem.IsLookupToDocsField(this.InternalName));
				return this.isSpecialLookup.Value;
			}
		}

		// Token: 0x1700361E RID: 13854
		// (get) Token: 0x0600B3ED RID: 46061 RVA: 0x004853B4 File Offset: 0x004835B4
		internal bool IsLookupStorageMetricsList
		{
			get
			{
				if (this.m_bLookupToStorageMetrics == null)
				{
					SPFieldLookup spfieldLookup = this as SPFieldLookup;
					this.m_bLookupToStorageMetrics = new bool?(spfieldLookup != null && (spfieldLookup.LookupList == "StorageMetrics" || (spfieldLookup.LookupListAttribute == "Docs" && spfieldLookup.LookupListInternal == "StorageMetrics")));
				}
				return this.m_bLookupToStorageMetrics.Value;
			}
		}

		// Token: 0x1700361F RID: 13855
		// (get) Token: 0x0600B3EE RID: 46062 RVA: 0x0048542C File Offset: 0x0048362C
		internal bool IsLookupToDocsToStreams
		{
			get
			{
				if (this.m_bLookupToDocsToStreams == null)
				{
					SPFieldLookup spfieldLookup = this as SPFieldLookup;
					this.m_bLookupToDocsToStreams = new bool?(spfieldLookup != null && (spfieldLookup.LookupList == "DocsToStreams" || (spfieldLookup.LookupListAttribute == "Docs" && spfieldLookup.LookupListInternal == "DocsToStreams")));
				}
				return this.m_bLookupToDocsToStreams.Value;
			}
		}

		// Token: 0x17003620 RID: 13856
		// (get) Token: 0x0600B3EF RID: 46063 RVA: 0x004854A4 File Offset: 0x004836A4
		private bool IsLookupToGlobalList
		{
			get
			{
				if (SPField.s_dictGlobalLists == null)
				{
					Hashtable hashtable = new Hashtable();
					Array names = Enum.GetNames(typeof(SPField.GlobalList));
					foreach (object obj in names)
					{
						string text = (string)obj;
						hashtable[text] = string.Empty;
					}
					Interlocked.CompareExchange<Hashtable>(ref SPField.s_dictGlobalLists, hashtable, null);
				}
				string fieldAttributeValue = this.GetFieldAttributeValue("List");
				return !string.IsNullOrEmpty(fieldAttributeValue) && SPField.s_dictGlobalLists.ContainsKey(fieldAttributeValue);
			}
		}

		// Token: 0x17003621 RID: 13857
		// (get) Token: 0x0600B3F0 RID: 46064 RVA: 0x00485554 File Offset: 0x00483754
		internal bool IsIDField
		{
			get
			{
				return this.ColName == "tp_ID";
			}
		}

		// Token: 0x17003622 RID: 13858
		// (get) Token: 0x0600B3F1 RID: 46065 RVA: 0x00485568 File Offset: 0x00483768
		internal bool MustFetchByDefault
		{
			get
			{
				string fieldAttributeValue = this.GetFieldAttributeValue("List");
				return string.IsNullOrEmpty(fieldAttributeValue) || !(fieldAttributeValue != SPField.GlobalList.Docs.ToString());
			}
		}

		// Token: 0x17003623 RID: 13859
		// (get) Token: 0x0600B3F2 RID: 46066 RVA: 0x0048559F File Offset: 0x0048379F
		public bool DefaultListField
		{
			get
			{
				return !this.HasExternalDataSource && this.GetFieldBoolValue("DefaultListField");
			}
		}

		// Token: 0x17003624 RID: 13860
		// (get) Token: 0x0600B3F3 RID: 46067 RVA: 0x004855B8 File Offset: 0x004837B8
		internal bool IsDateTimeField
		{
			get
			{
				SPFieldLookup spfieldLookup = this as SPFieldLookup;
				if (spfieldLookup != null)
				{
					SPWeb spweb = ((this.ParentList != null) ? this.ParentList.ParentWeb : SPControl.GetContextWeb(HttpContext.Current));
					SPField showField = spfieldLookup.GetShowField(spweb, spfieldLookup.LookupField);
					if (showField is SPFieldDateTime)
					{
						return true;
					}
				}
				return this.Type == SPFieldType.DateTime || (this is SPFieldCalculated && (this as SPFieldCalculated).OutputType == SPFieldType.DateTime);
			}
		}

		// Token: 0x17003625 RID: 13861
		// (get) Token: 0x0600B3F4 RID: 46068 RVA: 0x0048562A File Offset: 0x0048382A
		internal string TypeAsKnownString
		{
			get
			{
				if (this.Type != SPFieldType.Invalid || this.CAMLRendering)
				{
					return this.TypeAsString;
				}
				return this.FieldTypeDefinition.BaseRenderingTypeName;
			}
		}

		// Token: 0x17003626 RID: 13862
		// (get) Token: 0x0600B3F5 RID: 46069 RVA: 0x0048564E File Offset: 0x0048384E
		// (set) Token: 0x0600B3F6 RID: 46070 RVA: 0x00485656 File Offset: 0x00483856
		internal bool IsXLVWPRendering
		{
			get
			{
				return this.isXLVWPRendering;
			}
			set
			{
				this.isXLVWPRendering = value;
			}
		}

		// Token: 0x17003627 RID: 13863
		// (get) Token: 0x0600B3F7 RID: 46071 RVA: 0x0048565F File Offset: 0x0048385F
		// (set) Token: 0x0600B3F8 RID: 46072 RVA: 0x00485667 File Offset: 0x00483867
		internal bool IsXLVWPGroupRendering { get; set; }

		// Token: 0x17003628 RID: 13864
		// (get) Token: 0x0600B3F9 RID: 46073 RVA: 0x00485670 File Offset: 0x00483870
		// (set) Token: 0x0600B3FA RID: 46074 RVA: 0x00485678 File Offset: 0x00483878
		internal bool IsXLVWPConnection
		{
			get
			{
				return this.isXLVWPConnection;
			}
			set
			{
				this.isXLVWPConnection = value;
			}
		}

		// Token: 0x17003629 RID: 13865
		// (get) Token: 0x0600B3FB RID: 46075 RVA: 0x00485681 File Offset: 0x00483881
		// (set) Token: 0x0600B3FC RID: 46076 RVA: 0x00485689 File Offset: 0x00483889
		internal bool IsFormRendering { get; set; }

		// Token: 0x1700362A RID: 13866
		// (get) Token: 0x0600B3FD RID: 46077 RVA: 0x00485694 File Offset: 0x00483894
		internal bool IsStrFileRef
		{
			get
			{
				if (this.isStrFileRef != null)
				{
					return this.isStrFileRef.Value;
				}
				this.isStrFileRef = new bool?(this.InternalName == "FileRef" || this.InternalName == "FileDirRef");
				return this.isStrFileRef.Value;
			}
		}

		// Token: 0x1700362B RID: 13867
		// (get) Token: 0x0600B3FE RID: 46078 RVA: 0x004856F5 File Offset: 0x004838F5
		[ClientCallable]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)]
		public string InternalName
		{
			get
			{
				return this.m_strInterName;
			}
		}

		// Token: 0x1700362C RID: 13868
		// (get) Token: 0x0600B3FF RID: 46079 RVA: 0x004856FD File Offset: 0x004838FD
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		[ClientCallable]
		public string EntityPropertyName
		{
			get
			{
				return SPListItemEntityMetadata.GetEntityPropertyName(this);
			}
		}

		// Token: 0x1700362D RID: 13869
		// (get) Token: 0x0600B400 RID: 46080 RVA: 0x00485708 File Offset: 0x00483908
		[ClientCallable]
		public Guid Id
		{
			get
			{
				if (object.Equals(this.m_Id, Guid.Empty) && !this.HasExternalDataSource)
				{
					string fieldAttributeValue = this.GetFieldAttributeValue("ID", 1);
					if (!string.IsNullOrEmpty(fieldAttributeValue))
					{
						this.m_Id = new Guid(fieldAttributeValue);
					}
				}
				return this.m_Id;
			}
		}

		// Token: 0x1700362E RID: 13870
		// (get) Token: 0x0600B401 RID: 46081 RVA: 0x00485760 File Offset: 0x00483960
		internal string CanonicalId
		{
			get
			{
				return SPObjectFactory.GetFieldCanonicalId(this);
			}
		}

		// Token: 0x1700362F RID: 13871
		// (get) Token: 0x0600B402 RID: 46082 RVA: 0x00485768 File Offset: 0x00483968
		// (set) Token: 0x0600B403 RID: 46083 RVA: 0x00485780 File Offset: 0x00483980
		[ClientCallable]
		public virtual bool Indexed
		{
			get
			{
				return !this.HasExternalDataSource && this.GetFieldBoolValue("Indexed");
			}
			set
			{
				this.SetFieldIndexedValues(value, false, null);
			}
		}

		// Token: 0x17003630 RID: 13872
		// (get) Token: 0x0600B404 RID: 46084 RVA: 0x0048579E File Offset: 0x0048399E
		[ClientCallable]
		internal bool AutoIndexed
		{
			get
			{
				return !this.HasExternalDataSource && this.GetFieldBoolValue("AutoIndexed");
			}
		}

		// Token: 0x17003631 RID: 13873
		// (get) Token: 0x0600B405 RID: 46085 RVA: 0x004857B8 File Offset: 0x004839B8
		internal DateTime? IndexExpiration
		{
			get
			{
				if (this.HasExternalDataSource)
				{
					return null;
				}
				DateTime? dateTime = null;
				string fieldAttributeValue = this.GetFieldAttributeValue("IndexExpiration");
				DateTime dateTime2;
				if (!string.IsNullOrEmpty(fieldAttributeValue) && DateTime.TryParseExact(fieldAttributeValue, "yyyy'-'MM'-'dd'T'HH':'mm':'ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out dateTime2))
				{
					dateTime = new DateTime?(dateTime2);
				}
				return dateTime;
			}
		}

		// Token: 0x17003632 RID: 13874
		// (get) Token: 0x0600B406 RID: 46086 RVA: 0x00485814 File Offset: 0x00483A14
		internal bool IsIndexExpired
		{
			get
			{
				if (this.HasExternalDataSource)
				{
					return false;
				}
				DateTime? indexExpiration = this.IndexExpiration;
				return indexExpiration != null && indexExpiration < DateTime.UtcNow;
			}
		}

		// Token: 0x17003633 RID: 13875
		// (get) Token: 0x0600B407 RID: 46087 RVA: 0x00485860 File Offset: 0x00483A60
		internal SPFieldIndexStatus IndexStatus
		{
			get
			{
				string text = this.GetFieldAttributeValue("IndexAddingWorkId");
				if (text != null)
				{
					return SPFieldIndexStatus.Enabling;
				}
				text = this.GetFieldAttributeValue("IndexDeletingWorkId");
				if (text != null)
				{
					return SPFieldIndexStatus.Disabling;
				}
				return this.Indexed ? SPFieldIndexStatus.Indexed : SPFieldIndexStatus.None;
			}
		}

		// Token: 0x0600B408 RID: 46088 RVA: 0x004858A0 File Offset: 0x00483AA0
		internal void SetGradualIndexWorkItemId(SPFieldIndexStatus status, Guid workItemId)
		{
			switch (status)
			{
			case SPFieldIndexStatus.None:
			case SPFieldIndexStatus.Indexed:
				this.RemoveFieldAttributeValue("IndexAddingWorkId");
				this.RemoveFieldAttributeValue("IndexDeletingWorkId");
				return;
			case SPFieldIndexStatus.Enabling:
				this.RemoveFieldAttributeValue("IndexDeletingWorkId");
				this.SetFieldAttributeValue("IndexAddingWorkId", workItemId.ToString("B"));
				return;
			case SPFieldIndexStatus.Disabling:
				this.RemoveFieldAttributeValue("IndexAddingWorkId");
				this.SetFieldAttributeValue("IndexDeletingWorkId", workItemId.ToString("B"));
				return;
			default:
				throw new ArgumentException("Unexpected value for field index status");
			}
		}

		// Token: 0x0600B409 RID: 46089 RVA: 0x00485934 File Offset: 0x00483B34
		internal void SetFieldIndexedValues(bool bIndexed, bool bAutoIndexed, DateTime? expiration)
		{
			if (this.HasExternalDataSource)
			{
				if (bIndexed)
				{
					SPExternalList.ThrowNotSupportedValueForSetter("Indexed", bIndexed, base.GetType());
				}
				if (bAutoIndexed)
				{
					SPExternalList.ThrowNotSupportedValueForSetter("AutoIndexed", bAutoIndexed, base.GetType());
				}
				if (expiration != null)
				{
					SPExternalList.ThrowNotSupportedValueForSetter("IndexExpiration", bAutoIndexed, base.GetType());
					return;
				}
			}
			else
			{
				this.SetFieldBoolValue("Indexed", bIndexed);
				if (bIndexed || bIndexed == bAutoIndexed)
				{
					if (!bAutoIndexed)
					{
						this.RemoveFieldAttributeValue("AutoIndexed");
						this.RemoveFieldAttributeValue("IndexExpiration");
						return;
					}
					this.SetFieldBoolValue("AutoIndexed", bAutoIndexed);
					if (expiration != null)
					{
						this.SetFieldAttributeValue("IndexExpiration", expiration.Value.ToString("s"));
						return;
					}
					this.RemoveFieldAttributeValue("IndexExpiration");
					return;
				}
				else
				{
					ULS.SendTraceTag(5908498U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "The following field indexed value combination is invalid: Indexed = [{0}], AutoIndexed = [{1}].", new object[]
					{
						bIndexed.ToString(),
						bAutoIndexed.ToString()
					});
				}
			}
		}

		// Token: 0x17003634 RID: 13876
		// (get) Token: 0x0600B40A RID: 46090 RVA: 0x00485A44 File Offset: 0x00483C44
		// (set) Token: 0x0600B40B RID: 46091 RVA: 0x00485A5B File Offset: 0x00483C5B
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
		public virtual bool NoCrawl
		{
			get
			{
				return this.HasExternalDataSource || this.GetFieldBoolValue("NoCrawl");
			}
			set
			{
				if (this.HasExternalDataSource)
				{
					if (!value)
					{
						SPExternalList.ThrowNotSupportedValueForSetter("NoCrawl", value, base.GetType());
						return;
					}
				}
				else
				{
					this.SetFieldBoolValue("NoCrawl", value);
				}
			}
		}

		// Token: 0x0600B40C RID: 46092 RVA: 0x00485A8C File Offset: 0x00483C8C
		private static bool IsIndexableLookup(SPFieldLookup fldLookup)
		{
			return !fldLookup.IsDependentLookup && !fldLookup.AllowMultipleValues && !fldLookup.CountRelated && !fldLookup.IsLookupToGlobalList;
		}

		// Token: 0x0600B40D RID: 46093 RVA: 0x00485AB4 File Offset: 0x00483CB4
		private SPField.InternalIndexableStatus CanIndex(bool bComposite)
		{
			SPField.InternalIndexableStatus internalIndexableStatus = SPField.InternalIndexableStatus.NotIndexable;
			if (!this.Filterable && !this.FilterableNoRecurrence)
			{
				return internalIndexableStatus;
			}
			SPFieldType spfieldType = this.Type;
			if (spfieldType == SPFieldType.Invalid)
			{
				try
				{
					spfieldType = (SPFieldType)Enum.Parse(typeof(SPFieldType), this.FieldTypeDefinition.BaseRenderingTypeName);
				}
				catch (ArgumentException)
				{
				}
			}
			SPFieldType spfieldType2 = spfieldType;
			switch (spfieldType2)
			{
			case SPFieldType.Integer:
				if (this.Id != SPBuiltInFieldId._UIVersion)
				{
					return SPField.InternalIndexableStatus.Indexable;
				}
				return SPField.InternalIndexableStatus.NotIndexable;
			case SPFieldType.Text:
				if (bComposite || this.Id == SPBuiltInFieldId._UIVersionString)
				{
					return SPField.InternalIndexableStatus.NotIndexable;
				}
				return SPField.InternalIndexableStatus.Indexable;
			case SPFieldType.Note:
			case SPFieldType.Counter:
			case SPFieldType.URL:
			case SPFieldType.Computed:
			case SPFieldType.Threading:
				goto IL_016D;
			case SPFieldType.DateTime:
				return SPField.InternalIndexableStatus.LimitedIndexable;
			case SPFieldType.Choice:
				if (!bComposite)
				{
					return SPField.InternalIndexableStatus.Indexable;
				}
				return SPField.InternalIndexableStatus.NotIndexable;
			case SPFieldType.Lookup:
				break;
			case SPFieldType.Boolean:
				if (this.Id != SPBuiltInFieldId._HasCopyDestinations)
				{
					return SPField.InternalIndexableStatus.Indexable;
				}
				return SPField.InternalIndexableStatus.NotIndexable;
			case SPFieldType.Number:
			case SPFieldType.Currency:
				return SPField.InternalIndexableStatus.Indexable;
			case SPFieldType.Guid:
				if (!bComposite || (this.Id != SPBuiltInFieldId.WorkflowInstanceID && this.Id != SPBuiltInFieldId.GUID))
				{
					return SPField.InternalIndexableStatus.Indexable;
				}
				return SPField.InternalIndexableStatus.NotIndexable;
			default:
				if (spfieldType2 != SPFieldType.User)
				{
					if (spfieldType2 != SPFieldType.ContentTypeId)
					{
						goto IL_016D;
					}
					if (this.Id == SPBuiltInFieldId.ContentTypeId)
					{
						return SPField.InternalIndexableStatus.Indexable;
					}
					return SPField.InternalIndexableStatus.NotIndexable;
				}
				break;
			}
			SPFieldLookup spfieldLookup = this as SPFieldLookup;
			if (spfieldLookup != null && SPField.IsIndexableLookup(spfieldLookup))
			{
				return SPField.InternalIndexableStatus.Indexable;
			}
			return SPField.InternalIndexableStatus.NotIndexable;
			IL_016D:
			return SPField.InternalIndexableStatus.NotIndexable;
		}

		// Token: 0x17003635 RID: 13877
		// (get) Token: 0x0600B40E RID: 46094 RVA: 0x00485C44 File Offset: 0x00483E44
		public bool Indexable
		{
			get
			{
				SPField.InternalIndexableStatus internalIndexableStatus = this.CanIndex(false);
				return internalIndexableStatus != SPField.InternalIndexableStatus.NotIndexable;
			}
		}

		// Token: 0x17003636 RID: 13878
		// (get) Token: 0x0600B40F RID: 46095 RVA: 0x00485C60 File Offset: 0x00483E60
		public SPCompositeIndexableStatus CompositeIndexable
		{
			get
			{
				if (!this.m_bCmpIxStatusInit)
				{
					SPField.InternalIndexableStatus internalIndexableStatus = this.CanIndex(true);
					if (internalIndexableStatus == SPField.InternalIndexableStatus.NotIndexable)
					{
						this.m_statusCmpIx = SPCompositeIndexableStatus.NotCompositeIndexable;
					}
					else if (internalIndexableStatus == SPField.InternalIndexableStatus.LimitedIndexable)
					{
						this.m_statusCmpIx = SPCompositeIndexableStatus.AsLastFieldInIndex;
					}
					else
					{
						this.m_statusCmpIx = SPCompositeIndexableStatus.AsAnyFieldInIndex;
					}
					this.m_bCmpIxStatusInit = true;
				}
				return this.m_statusCmpIx;
			}
		}

		// Token: 0x0600B410 RID: 46096 RVA: 0x00485CAC File Offset: 0x00483EAC
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		internal SPFieldIndex EnableIndex()
		{
			if (SPKillSwitch.IsActivated(SPField.s_guidGradualIndex, "11/1/2017", "SNAP_GradualIndex"))
			{
				throw new InvalidOperationException();
			}
			SPList parentList = this.ParentList;
			if (parentList == null)
			{
				throw new InvalidOperationException();
			}
			parentList.CheckPermissions(SPBasePermissions.ManageLists);
			if (!this.Indexable)
			{
				throw new InvalidOperationException();
			}
			if (this.IndexStatus != SPFieldIndexStatus.None)
			{
				ULS.SendTraceTag(34177808U, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.High, "Cannot add field index because index state is [{0}]. FieldId: {1}", new object[] { this.IndexStatus, this.Id });
				throw new InvalidOperationException();
			}
			if (!parentList.IsIndexingThrottled)
			{
				this.Indexed = true;
				this.Update();
			}
			else
			{
				this.CreateIndexWorkItem(parentList, SPFieldIndexStatus.Enabling);
			}
			return this.ParentList.FieldIndexes.GetFieldIndexById(this.Id, false);
		}

		// Token: 0x0600B411 RID: 46097 RVA: 0x00485D80 File Offset: 0x00483F80
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		internal SPFieldIndexStatus DisableIndex()
		{
			if (SPKillSwitch.IsActivated(SPField.s_guidGradualIndex, "11/1/2017", "SNAP_GradualIndex"))
			{
				throw new InvalidOperationException();
			}
			SPList parentList = this.ParentList;
			if (parentList == null)
			{
				throw new InvalidOperationException();
			}
			parentList.CheckPermissions(SPBasePermissions.ManageLists);
			if (!this.Indexed)
			{
				ULS.SendTraceTag(34177809U, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.High, "Cannot delete field index because index state is [{0}]. FieldId: {1}", new object[] { this.IndexStatus, this.Id });
				throw new InvalidOperationException();
			}
			SPFieldIndexStatus spfieldIndexStatus;
			if (!parentList.IsIndexingThrottled)
			{
				this.Indexed = false;
				this.Update();
				spfieldIndexStatus = SPFieldIndexStatus.None;
			}
			else
			{
				this.CreateIndexWorkItem(parentList, SPFieldIndexStatus.Disabling);
				spfieldIndexStatus = SPFieldIndexStatus.Disabling;
			}
			return spfieldIndexStatus;
		}

		// Token: 0x0600B412 RID: 46098 RVA: 0x00485E34 File Offset: 0x00484034
		private void CreateIndexWorkItem(SPList list, SPFieldIndexStatus status)
		{
			bool flag = false;
			Guid guid;
			if (status == SPFieldIndexStatus.Enabling)
			{
				flag = true;
				guid = SPGradualIndexJobDefinition.AddIndexSubTypeId;
			}
			else
			{
				if (status != SPFieldIndexStatus.Disabling)
				{
					throw new InvalidOperationException();
				}
				guid = SPGradualIndexJobDefinition.RemoveIndexSubTypeId;
			}
			SPWeb parentWeb = list.ParentWeb;
			SPSite site = parentWeb.Site;
			string startingPayload = SPGradualIndexPosition.GetStartingPayload(parentWeb, this, flag);
			Guid guid2 = site.AddWorkItem(Guid.NewGuid(), DateTime.UtcNow, SPGradualIndexJobDefinition.GradualIndexTypeId, guid, new Guid?(parentWeb.ID), list.ID, 0, true, new Guid?(this.Id), new Guid?(Guid.Empty), parentWeb.CurrentUser.ID, null, startingPayload, new Guid?(Guid.Empty), false, true, SPAddWorkItemFlags.UniqueByItemGuid);
			this.SetGradualIndexWorkItemId(status, guid2);
			if (status == SPFieldIndexStatus.Disabling)
			{
				this.Indexed = false;
			}
			this.Update();
			this.UpdateIndexWorkItem(site, parentWeb, guid2, SPGradualIndexWorkItemStage.Processing);
		}

		// Token: 0x0600B413 RID: 46099 RVA: 0x00485EFC File Offset: 0x004840FC
		private void UpdateIndexWorkItem(SPSite site, SPWeb web, Guid workItemId, SPGradualIndexWorkItemStage stage)
		{
			using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.ManageWeb))
			{
				SPWorkItemCollection spworkItemCollection = new SPWorkItemCollection(site.ContentDatabase, web, this.ParentList, SPGradualIndexJobDefinition.GradualIndexTypeId, this.ParentList.ID);
				SPWorkItem spworkItem = spworkItemCollection[workItemId];
				if (spworkItem == null)
				{
					ULS.SendTraceTag(34177810U, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.High, "Unable to re-fetch gradual index work item state. Unable to set state to [{0}]. WorkItemId: {1}", new object[] { stage, workItemId });
				}
				else
				{
					SPGradualIndexJobDefinition.UpdateWorkItemStage(spworkItemCollection, spworkItem, stage);
				}
			}
		}

		// Token: 0x17003637 RID: 13879
		// (get) Token: 0x0600B414 RID: 46100 RVA: 0x00485FA0 File Offset: 0x004841A0
		// (set) Token: 0x0600B415 RID: 46101 RVA: 0x00485FD3 File Offset: 0x004841D3
		[ClientCallableConstraint(FixedId = "1", Type = ClientCallableConstraintType.Custom, Value = "The value can not be set to FALSE for the built-in fields or for the site columns")]
		[ClientCallable]
		public bool EnforceUniqueValues
		{
			get
			{
				string text = null;
				if (!this.HasExternalDataSource)
				{
					text = this.GetFieldAttributeValue("EnforceUniqueValues");
				}
				return text == "TRUE";
			}
			[ClientCallableExceptionConstraint(FixedId = "1", Condition = "If the list has an external data source and tying to set UCC to true", ErrorType = typeof(NotSupportedException))]
			set
			{
				if (this.HasExternalDataSource)
				{
					if (value)
					{
						SPExternalList.ThrowNotSupportedValueForSetter("EnforceUniqueValues", value, base.GetType());
						return;
					}
				}
				else
				{
					this.SetFieldBoolValue("EnforceUniqueValues", value);
				}
			}
		}

		// Token: 0x17003638 RID: 13880
		// (get) Token: 0x0600B416 RID: 46102 RVA: 0x00486004 File Offset: 0x00484204
		internal bool CanValidate
		{
			get
			{
				switch (this.Type)
				{
				case SPFieldType.Integer:
				case SPFieldType.Text:
				case SPFieldType.DateTime:
				case SPFieldType.Choice:
				case SPFieldType.Number:
				case SPFieldType.Currency:
					return true;
				}
				return false;
			}
		}

		// Token: 0x17003639 RID: 13881
		// (get) Token: 0x0600B417 RID: 46103 RVA: 0x00486050 File Offset: 0x00484250
		public string AuthoringInfo
		{
			get
			{
				if (this.HasExternalDataSource)
				{
					return null;
				}
				if (this.m_strAuthoringInfo == null)
				{
					string fieldAttributeValue = this.GetFieldAttributeValue("AuthoringInfo");
					this.m_strAuthoringInfo = SPUtility.GetLocalizedString(fieldAttributeValue, "core", (uint)CultureInfo.CurrentUICulture.LCID);
				}
				return this.m_strAuthoringInfo;
			}
		}

		// Token: 0x1700363A RID: 13882
		// (get) Token: 0x0600B418 RID: 46104 RVA: 0x0048609C File Offset: 0x0048429C
		internal string TitleAttribute
		{
			get
			{
				return this.GetFieldAttributeValue("DisplayName", 3);
			}
		}

		// Token: 0x1700363B RID: 13883
		// (get) Token: 0x0600B419 RID: 46105 RVA: 0x004860AC File Offset: 0x004842AC
		private CultureInfo ScopeWebCulture
		{
			get
			{
				if (this.ParentList != null || this.Scope == this.Web.ServerRelativeUrl)
				{
					return this.Web.UICulture;
				}
				if (SPContext.Current != null && SPContext.Current.ScopeWebs.ContainsKey(this.Scope))
				{
					return SPContext.Current.ScopeWebs[this.Scope].UICulture;
				}
				CultureInfo uiculture;
				using (SPWeb spweb = this.Web.Site.OpenWeb(this.Scope))
				{
					if (SPContext.Current != null)
					{
						SPContext.Current.ScopeWebs[this.Scope] = spweb;
					}
					uiculture = spweb.UICulture;
				}
				return uiculture;
			}
		}

		// Token: 0x1700363C RID: 13884
		// (get) Token: 0x0600B41A RID: 46106 RVA: 0x00486178 File Offset: 0x00484378
		// (set) Token: 0x0600B41B RID: 46107 RVA: 0x00486200 File Offset: 0x00484400
		[ClientCallable]
		public string Title
		{
			get
			{
				string text;
				if (this.TitleResource == null || CultureInfo.CurrentUICulture.LCID == this.ScopeWebCulture.LCID)
				{
					if (this.HasExternalDataSource)
					{
						text = SPExternalList.GetSPFieldDisplayName(this);
					}
					else
					{
						text = this.GetFieldAttributeValue("DisplayName", 3);
					}
					if (!string.IsNullOrEmpty(text) && text.StartsWith("$Resources", StringComparison.Ordinal))
					{
						text = SPUtility.GetLocalizedString(text, "core", (uint)CultureInfo.CurrentUICulture.LCID);
					}
				}
				else
				{
					text = this.TitleResource.Value;
				}
				return text;
			}
			set
			{
				if (!this.Title.Equals(value, StringComparison.Ordinal))
				{
					bool flag = false;
					if (this.TitleResource != null)
					{
						if (!SPKillSwitch.IsActivated(SPField.s_TitleSetCheckPermsKillswitch, "4/24/2017", "Check Manage list Permissions before calling methods with side effect"))
						{
							this.CheckManageFieldPermissions(true);
						}
						flag = value.StartsWith("$Resources", StringComparison.Ordinal);
						if (flag)
						{
							this.TitleResource.ResxResourceId = value;
						}
						else
						{
							this.TitleResource.Value = value;
						}
					}
					if (flag || CultureInfo.CurrentUICulture.LCID == this.ScopeWebCulture.LCID)
					{
						this.SetFieldAttributeValue("DisplayName", value);
						return;
					}
					if (this.TitleResource != null)
					{
						this.SetFieldAttributeValue("DisplayName", this.TitleResource.GetValueForUICulture(this.ScopeWebCulture));
					}
				}
			}
		}

		// Token: 0x1700363D RID: 13885
		// (get) Token: 0x0600B41C RID: 46108 RVA: 0x004862C0 File Offset: 0x004844C0
		[ClientCallable]
		public SPUserResource TitleResource
		{
			get
			{
				if (this.HasExternalDataSource)
				{
					return null;
				}
				if (this.m_titleResource == null && !string.IsNullOrEmpty(this.InternalName))
				{
					string text = this.GetFieldAttributeValue("DisplayName", 3);
					string text2 = null;
					bool flag = false;
					SPWeb spweb;
					if (this.ParentList != null || this.Scope == this.Web.ServerRelativeUrl)
					{
						spweb = this.Web;
					}
					else if (SPContext.Current != null && SPContext.Current.ScopeWebs.ContainsKey(this.Scope))
					{
						spweb = SPContext.Current.ScopeWebs[this.Scope];
					}
					else
					{
						spweb = this.Web.Site.OpenWeb(this.Scope);
						flag = true;
						if (SPContext.Current != null)
						{
							SPContext.Current.ScopeWebs[this.Scope] = spweb;
						}
					}
					if (CultureInfo.CurrentUICulture.LCID == spweb.UICulture.LCID || (!string.IsNullOrEmpty(text) && text.StartsWith("$Resources", StringComparison.Ordinal)))
					{
						text2 = text;
						text = SPUtility.GetLocalizedString(text2, "core", (uint)spweb.UICulture.LCID);
						if (this.Fields.List != null)
						{
							this.m_titleResource = new SPUserResource("_FieldTitle" + this.InternalName, text, SPResourceType.SingleLine, this.Fields.List, text2, spweb.UICulture, false);
						}
						else
						{
							this.m_titleResource = new SPUserResource("_FieldTitle" + this.InternalName, text, SPResourceType.SingleLine, spweb, text2, spweb.UICulture, false);
						}
					}
					else
					{
						if (string.IsNullOrEmpty(text))
						{
							ULS.SendTraceTag(1664573813U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "The following field doesn't have a localized display name.  A blank value will be used instead: {0}", new object[] { this.InternalName });
						}
						if (this.Fields.List != null)
						{
							this.m_titleResource = this.Fields.List.UserResources["_FieldTitle" + this.InternalName];
						}
						else
						{
							this.m_titleResource = spweb.UserResources["_FieldTitle" + this.InternalName];
						}
						if (this.m_titleResource == null)
						{
							if (this.Fields.List != null)
							{
								this.m_titleResource = new SPUserResource("_FieldTitle" + this.InternalName, text, SPResourceType.SingleLine, this.Fields.List, text2, spweb.UICulture, false);
							}
							else
							{
								this.m_titleResource = new SPUserResource("_FieldTitle" + this.InternalName, text, SPResourceType.SingleLine, spweb, text2, spweb.UICulture, false);
							}
						}
					}
					if (flag)
					{
						spweb.Close();
					}
				}
				return this.m_titleResource;
			}
		}

		// Token: 0x1700363E RID: 13886
		// (get) Token: 0x0600B41D RID: 46109 RVA: 0x0048655C File Offset: 0x0048475C
		[ClientCallable]
		public SPUserResource DescriptionResource
		{
			get
			{
				if (this.HasExternalDataSource)
				{
					return null;
				}
				if (this.m_descriptionResource == null && !string.IsNullOrEmpty(this.InternalName))
				{
					string text = this.GetFieldAttributeValueNotNull("Description");
					string text2 = null;
					bool flag = false;
					SPWeb spweb;
					if (this.ParentList != null || this.Scope == this.Web.ServerRelativeUrl)
					{
						spweb = this.Web;
					}
					else
					{
						spweb = this.Web.Site.OpenWeb(this.Scope);
						flag = true;
					}
					if (CultureInfo.CurrentUICulture.LCID == spweb.UICulture.LCID || (!string.IsNullOrEmpty(text) && text.StartsWith("$Resources", StringComparison.Ordinal)))
					{
						text2 = text;
						text = SPUtility.GetLocalizedString(text2, "core", (uint)spweb.UICulture.LCID);
						if (this.Fields.List != null)
						{
							this.m_descriptionResource = new SPUserResource("_FieldDesc" + this.InternalName, text, SPResourceType.MultiLine, this.Fields.List, text2, spweb.UICulture, false);
						}
						else
						{
							this.m_descriptionResource = new SPUserResource("_FieldDesc" + this.InternalName, text, SPResourceType.MultiLine, spweb, text2, spweb.UICulture, false);
						}
					}
					else
					{
						if (string.IsNullOrEmpty(text))
						{
							ULS.SendTraceTag(1714517092U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "The following field doesn't have a localized display name.  A blank value will be used instead: {0}", new object[] { this.InternalName });
						}
						if (this.Fields.List != null)
						{
							this.m_descriptionResource = this.Fields.List.UserResources["_FieldDesc" + this.InternalName];
						}
						else
						{
							this.m_descriptionResource = spweb.UserResources["_FieldDesc" + this.InternalName];
						}
						if (this.m_descriptionResource == null)
						{
							if (this.Fields.List != null)
							{
								this.m_descriptionResource = new SPUserResource("_FieldDesc" + this.InternalName, text, SPResourceType.MultiLine, this.Fields.List, text2, spweb.UICulture, false);
							}
							else
							{
								this.m_descriptionResource = new SPUserResource("_FieldDesc" + this.InternalName, text, SPResourceType.MultiLine, spweb, text2, spweb.UICulture, false);
							}
						}
					}
					if (flag)
					{
						spweb.Close();
					}
				}
				return this.m_descriptionResource;
			}
		}

		// Token: 0x1700363F RID: 13887
		// (get) Token: 0x0600B41E RID: 46110 RVA: 0x004867A4 File Offset: 0x004849A4
		// (set) Token: 0x0600B41F RID: 46111 RVA: 0x00486828 File Offset: 0x00484A28
		[ClientCallable]
		public string Description
		{
			get
			{
				string text;
				if (this.DescriptionResource == null || CultureInfo.CurrentUICulture.LCID == this.ScopeWebCulture.LCID)
				{
					if (this.HasExternalDataSource)
					{
						text = string.Empty;
					}
					else
					{
						text = this.GetFieldAttributeValueNotNull("Description");
					}
					if (!string.IsNullOrEmpty(text) && text.StartsWith("$Resources", StringComparison.Ordinal))
					{
						text = SPUtility.GetLocalizedString(text, "core", (uint)CultureInfo.CurrentUICulture.LCID);
					}
				}
				else
				{
					text = this.DescriptionResource.Value;
				}
				return text;
			}
			set
			{
				if (!this.Description.Equals(value, StringComparison.Ordinal))
				{
					bool flag = false;
					if (this.DescriptionResource != null)
					{
						flag = value.StartsWith("$Resources", StringComparison.Ordinal);
						if (flag)
						{
							this.DescriptionResource.ResxResourceId = value;
						}
						else
						{
							this.DescriptionResource.Value = value;
						}
					}
					if (flag || CultureInfo.CurrentUICulture.LCID == this.ScopeWebCulture.LCID)
					{
						if (string.IsNullOrEmpty(value))
						{
							this.RemoveFieldAttributeValue("Description");
							return;
						}
						this.SetFieldAttributeValue("Description", value);
						return;
					}
					else if (this.DescriptionResource != null)
					{
						this.SetFieldAttributeValue("Description", this.DescriptionResource.GetValueForUICulture(this.ScopeWebCulture));
					}
				}
			}
		}

		// Token: 0x17003640 RID: 13888
		// (get) Token: 0x0600B420 RID: 46112 RVA: 0x004868E0 File Offset: 0x00484AE0
		// (set) Token: 0x0600B421 RID: 46113 RVA: 0x00486926 File Offset: 0x00484B26
		public string RelatedField
		{
			get
			{
				string text = null;
				if (this.HasExternalDataSource)
				{
					SPBusinessDataField spbusinessDataField = this as SPBusinessDataField;
					if (spbusinessDataField != null)
					{
						text = spbusinessDataField.InternalName.Replace("bdil_", "bdilid_");
					}
				}
				else
				{
					text = this.GetFieldAttributeValue("RelatedField");
				}
				return text;
			}
			set
			{
				if (this.HasExternalDataSource)
				{
					SPExternalList.ThrowNotSupportedExceptionForProperty("RelatedField", false, base.GetType());
				}
				this.SetFieldAttributeValue("RelatedField", value);
			}
		}

		// Token: 0x17003641 RID: 13889
		// (get) Token: 0x0600B422 RID: 46114 RVA: 0x00486950 File Offset: 0x00484B50
		// (set) Token: 0x0600B423 RID: 46115 RVA: 0x004869B0 File Offset: 0x00484BB0
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 128)]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		[ClientCallable]
		public string Group
		{
			get
			{
				if (this.HasExternalDataSource)
				{
					return null;
				}
				string text = this.GetFieldAttributeValue("Group");
				if (text == null || text.Length == 0)
				{
					text = SPResource.GetString(CultureInfo.CurrentUICulture, "CustomColumnsGroup", new object[0]);
				}
				else
				{
					text = SPUtility.GetLocalizedString(text, "core", (uint)CultureInfo.CurrentUICulture.LCID);
				}
				return text;
			}
			[ClientCallableExceptionConstraint(FixedId = "SPField_Exception_Group_Setter_HasExternalDataSource", ErrorType = typeof(NotSupportedException), Condition = "If this field belongs to a list that has an external data source.")]
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (this.HasExternalDataSource)
				{
					SPExternalList.ThrowNotSupportedExceptionForProperty("Group", false, base.GetType());
				}
				value = value.Trim();
				if (value.Length > 128)
				{
					throw new SPException(SPResource.GetString("StringValueTooLong", new object[] { 128 }));
				}
				this.SetFieldAttributeValue("Group", value);
			}
		}

		// Token: 0x17003642 RID: 13890
		// (get) Token: 0x0600B424 RID: 46116 RVA: 0x00486A2B File Offset: 0x00484C2B
		public virtual object PreviewValueTyped
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17003643 RID: 13891
		// (get) Token: 0x0600B425 RID: 46117 RVA: 0x00486A30 File Offset: 0x00484C30
		public virtual object DefaultValueTyped
		{
			get
			{
				if (!this.m_defaultValueTypedSet || this.m_Fields.IsDirty)
				{
					if (this.DefaultValue != null)
					{
						this.m_defaultValueTyped = this.DefaultValue;
					}
					else if (!this.HasExternalDataSource)
					{
						XmlNode nodeInFieldSchema = this.GetNodeInFieldSchema("DefaultFormula");
						if (nodeInFieldSchema != null)
						{
							SPWeb spweb = this.Web;
							if (spweb == null && this.ParentList != null)
							{
								spweb = this.ParentList.ParentWeb;
							}
							if (spweb == null)
							{
								HttpContext httpContext = HttpContext.Current;
								if (httpContext != null)
								{
									spweb = SPControl.GetContextWeb(httpContext);
								}
							}
							if (spweb != null)
							{
								string text = SPGlobal.HtmlDecode(nodeInFieldSchema.InnerText);
								this.m_defaultValueTyped = spweb.Request.CallCalcEngine(3, spweb.Url, null, text, this.TypeAsString);
							}
						}
					}
					this.m_defaultValueTypedSet = true;
				}
				return this.m_defaultValueTyped;
			}
		}

		// Token: 0x17003644 RID: 13892
		// (get) Token: 0x0600B426 RID: 46118 RVA: 0x00486AF0 File Offset: 0x00484CF0
		// (set) Token: 0x0600B427 RID: 46119 RVA: 0x00486B34 File Offset: 0x00484D34
		[ClientCallable]
		public virtual string DefaultValue
		{
			get
			{
				if (this.HasExternalDataSource)
				{
					return null;
				}
				XmlNode nodeInFieldSchema = this.GetNodeInFieldSchema("Default");
				if (nodeInFieldSchema == null)
				{
					return null;
				}
				return SPUtility.GetLocalizedString(nodeInFieldSchema.InnerText, "core", this.Web.Language);
			}
			[ClientCallableExceptionConstraint(FixedId = "1", ErrorCode = -1, Condition = "The list that the field belongs to has an external data source", ErrorType = typeof(NotSupportedException))]
			set
			{
				if (this.HasExternalDataSource)
				{
					SPExternalList.ThrowNotSupportedExceptionForProperty("DefaultValue", false, base.GetType());
				}
				XmlNode node = this.Node;
				XmlNode xmlNode = null;
				XmlNode xmlNode2 = null;
				XmlNode xmlNode3 = null;
				for (int i = 0; i < node.ChildNodes.Count; i++)
				{
					string name = node.ChildNodes.Item(i).Name;
					if (name == "DefaultFormula")
					{
						xmlNode2 = node.ChildNodes.Item(i);
					}
					else if (name == "FieldRefs")
					{
						xmlNode3 = node.ChildNodes.Item(i);
					}
					else if (name == "Default")
					{
						xmlNode = node.ChildNodes.Item(i);
					}
				}
				if (xmlNode2 != null)
				{
					node.RemoveChild(xmlNode2);
				}
				if (xmlNode3 != null)
				{
					node.RemoveChild(xmlNode3);
				}
				if (xmlNode != null)
				{
					xmlNode.InnerText = value;
					return;
				}
				XmlNode xmlNode4 = node.OwnerDocument.CreateElement("Default");
				xmlNode4.InnerText = value;
				node.AppendChild(xmlNode4);
			}
		}

		// Token: 0x17003645 RID: 13893
		// (get) Token: 0x0600B428 RID: 46120 RVA: 0x00486C34 File Offset: 0x00484E34
		// (set) Token: 0x0600B429 RID: 46121 RVA: 0x00486CE4 File Offset: 0x00484EE4
		[ClientCallable]
		public string DefaultFormula
		{
			get
			{
				if (this.Fields.List == null && this.Fields.Web == null)
				{
					throw new SPException(SPResource.GetString("NotAvailOnDetachedField", new object[0]));
				}
				if (this.HasExternalDataSource)
				{
					return null;
				}
				XmlNode nodeInFieldSchema = this.GetNodeInFieldSchema("DefaultFormula");
				if (nodeInFieldSchema == null)
				{
					return null;
				}
				string text = SPGlobal.HtmlDecode(nodeInFieldSchema.InnerText);
				if (text != null)
				{
					string text2 = string.Empty;
					if (this.Fields.List != null)
					{
						SPWeb web = this.Fields.Web;
						text2 = this.Fields.List.InternalName;
						text = web.Request.CallCalcEngine(5, web.Url, text2, text, null);
					}
				}
				return text;
			}
			set
			{
				if (this.Fields.ReadOnly)
				{
					throw new SPException(SPResource.GetString("NotAvailOnDetachedField", new object[0]));
				}
				if (string.IsNullOrEmpty(value))
				{
					return;
				}
				if (this.HasExternalDataSource)
				{
					SPExternalList.ThrowNotSupportedValueForSetter("DefaultFormula", value, base.GetType());
				}
				string text = value.Trim();
				if (text.Substring(0, 1) != "=")
				{
					text = "=" + text;
				}
				XmlNode node = this.Node;
				int num = -1;
				int num2 = -1;
				int num3 = -1;
				for (int i = 0; i < node.ChildNodes.Count; i++)
				{
					string name = node.ChildNodes.Item(i).Name;
					if (name == "DefaultFormula")
					{
						num2 = i;
					}
					if (name == "FieldRefs")
					{
						num3 = i;
					}
					if (name == "Default")
					{
						num = i;
					}
				}
				if (num >= 0)
				{
					node.RemoveChild(node.ChildNodes.Item(num));
				}
				if (num3 >= 0)
				{
					node.RemoveChild(node.ChildNodes.Item(num3));
				}
				if (num2 >= 0)
				{
					node.ChildNodes.Item(num2).InnerText = text;
					return;
				}
				XmlNode xmlNode = node.OwnerDocument.CreateElement("DefaultFormula");
				xmlNode.InnerText = text;
				node.AppendChild(xmlNode);
			}
		}

		// Token: 0x0600B42A RID: 46122 RVA: 0x00486E3C File Offset: 0x0048503C
		internal void ClearDefaultValueAndDefaultFormula()
		{
			XmlNode node = this.Node;
			XmlNode xmlNode = null;
			XmlNode xmlNode2 = null;
			XmlNode xmlNode3 = null;
			for (int i = 0; i < node.ChildNodes.Count; i++)
			{
				string name = node.ChildNodes.Item(i).Name;
				if (name == "DefaultFormula")
				{
					xmlNode2 = node.ChildNodes.Item(i);
				}
				else if (name == "FieldRefs")
				{
					xmlNode3 = node.ChildNodes.Item(i);
				}
				else if (name == "Default")
				{
					xmlNode = node.ChildNodes.Item(i);
				}
			}
			if (xmlNode2 != null)
			{
				node.RemoveChild(xmlNode2);
			}
			if (xmlNode3 != null)
			{
				node.RemoveChild(xmlNode3);
			}
			if (xmlNode != null)
			{
				node.RemoveChild(xmlNode);
			}
		}

		// Token: 0x17003646 RID: 13894
		// (get) Token: 0x0600B42B RID: 46123 RVA: 0x00486F00 File Offset: 0x00485100
		// (set) Token: 0x0600B42C RID: 46124 RVA: 0x00486F98 File Offset: 0x00485198
		[ClientCallable]
		public string ValidationFormula
		{
			get
			{
				SPFieldCollection fields = this.Fields;
				SPWeb web = fields.Web;
				SPList list = fields.List;
				if (list == null && web == null)
				{
					SPUtility.ThrowSPExceptionWithTraceTag(859059820U, ULSCat.msoulscat_WSS_General, "NotAvailOnDetachedField", new object[0]);
				}
				XmlNode xmlNode = null;
				if (!this.HasExternalDataSource)
				{
					xmlNode = this.GetNodeInFieldSchema("Validation");
				}
				if (xmlNode == null)
				{
					return null;
				}
				string text = SPGlobal.HtmlDecode(xmlNode.InnerText);
				if (!string.IsNullOrEmpty(text) && list != null)
				{
					text = web.Request.CallCalcEngine(4, web.Url, list.InternalName, text, null);
				}
				return text;
			}
			set
			{
				if (this.Fields.ReadOnly)
				{
					SPUtility.ThrowSPExceptionWithTraceTag(859059821U, ULSCat.msoulscat_WSS_General, "NotAvailOnDetachedField", new object[0]);
				}
				if (!this.CanValidate)
				{
					SPUtility.ThrowSPExceptionWithTraceTag(859059822U, ULSCat.msoulscat_WSS_General, "ValidationUnsupportedFieldType", new object[0]);
				}
				if (string.IsNullOrEmpty(value))
				{
					value = string.Empty;
				}
				else
				{
					value = value.Trim();
				}
				if (value.Length > 0 && value[0] != '=')
				{
					value = "=" + value;
				}
				if ((long)value.Length > 1024L)
				{
					object[] array = new object[] { 1024L };
					SPUtility.ThrowArgumentExceptionWithTraceTag(859059823U, ULSCat.msoulscat_WSS_General, "value", typeof(ArgumentException), "ValidationFormulaLengthExceeded", array);
				}
				XmlNode xmlNode = this.GetNodeInFieldSchema("Validation");
				if (value.Length > 0)
				{
					if (xmlNode == null)
					{
						XmlNode node = this.Node;
						XmlDocument ownerDocument = node.OwnerDocument;
						xmlNode = ownerDocument.CreateElement("Validation");
						node.AppendChild(xmlNode);
					}
					else
					{
						xmlNode.Attributes.RemoveNamedItem("Script");
					}
					xmlNode.InnerText = value;
					return;
				}
				if (xmlNode != null)
				{
					if (SPGlobal.GetNamedStringItem(xmlNode, "Message") == null)
					{
						this.Node.RemoveChild(xmlNode);
						return;
					}
					xmlNode.InnerText = null;
					xmlNode.Attributes.RemoveNamedItem("Script");
				}
			}
		}

		// Token: 0x17003647 RID: 13895
		// (get) Token: 0x0600B42D RID: 46125 RVA: 0x00487104 File Offset: 0x00485304
		// (set) Token: 0x0600B42E RID: 46126 RVA: 0x0048716C File Offset: 0x0048536C
		[ClientCallableConstraint(FixedId = "1", Type = ClientCallableConstraintType.MaxLength, Value = 1024L)]
		[ClientCallable]
		public string ValidationMessage
		{
			get
			{
				if (this.Fields.List == null && this.Fields.Web == null)
				{
					SPUtility.ThrowSPExceptionWithTraceTag(859059826U, ULSCat.msoulscat_WSS_General, "NotAvailOnDetachedField", new object[0]);
				}
				XmlNode xmlNode = null;
				if (!this.HasExternalDataSource)
				{
					xmlNode = this.GetNodeInFieldSchema("Validation");
				}
				if (xmlNode == null)
				{
					return null;
				}
				return SPGlobal.GetNamedStringItem(xmlNode, "Message");
			}
			set
			{
				if (this.Fields.ReadOnly)
				{
					SPUtility.ThrowSPExceptionWithTraceTag(859059831U, ULSCat.msoulscat_WSS_General, "NotAvailOnDetachedField", new object[0]);
				}
				if (!this.CanValidate)
				{
					SPUtility.ThrowSPExceptionWithTraceTag(859059833U, ULSCat.msoulscat_WSS_General, "ValidationUnsupportedFieldType", new object[0]);
				}
				if (string.IsNullOrEmpty(value))
				{
					value = string.Empty;
				}
				else
				{
					value = value.Trim();
				}
				if ((long)value.Length > 1024L)
				{
					object[] array = new object[] { 1024L };
					SPUtility.ThrowArgumentExceptionWithTraceTag(859059834U, ULSCat.msoulscat_WSS_General, "value", typeof(ArgumentException), "ValidationMessageLengthExceeded", array);
				}
				XmlNode xmlNode = this.GetNodeInFieldSchema("Validation");
				if (value.Length > 0)
				{
					if (xmlNode == null)
					{
						XmlNode node = this.Node;
						XmlDocument ownerDocument = node.OwnerDocument;
						xmlNode = ownerDocument.CreateElement("Validation");
						node.AppendChild(xmlNode);
					}
					SPGlobal.SetNamedStringItem(xmlNode.OwnerDocument, xmlNode, "Message", value);
					return;
				}
				if (xmlNode == null)
				{
					return;
				}
				if (string.IsNullOrEmpty(xmlNode.InnerText))
				{
					this.Node.RemoveChild(xmlNode);
					return;
				}
				xmlNode.Attributes.RemoveNamedItem("Message");
			}
		}

		// Token: 0x17003648 RID: 13896
		// (get) Token: 0x0600B42F RID: 46127 RVA: 0x004872A8 File Offset: 0x004854A8
		public string ValidationEcmaScript
		{
			get
			{
				string text = null;
				XmlNode nodeInFieldSchema = this.GetNodeInFieldSchema("Validation");
				if (nodeInFieldSchema != null)
				{
					text = SPGlobal.GetNamedStringItem(nodeInFieldSchema, "Script");
				}
				if (string.IsNullOrEmpty(text))
				{
					text = "function(x){return 1}";
				}
				return text;
			}
		}

		// Token: 0x17003649 RID: 13897
		// (get) Token: 0x0600B430 RID: 46128 RVA: 0x004872E1 File Offset: 0x004854E1
		internal string ColName
		{
			get
			{
				return this.GetFieldAttributeValue("ColName");
			}
		}

		// Token: 0x1700364A RID: 13898
		// (get) Token: 0x0600B431 RID: 46129 RVA: 0x004872F0 File Offset: 0x004854F0
		internal int RowOrdinal
		{
			get
			{
				int num = 0;
				this.GetFieldIntValue("RowOrdinal", out num);
				if (num >= 0)
				{
					return num;
				}
				return 0;
			}
		}

		// Token: 0x1700364B RID: 13899
		// (get) Token: 0x0600B432 RID: 46130 RVA: 0x00487314 File Offset: 0x00485514
		// (set) Token: 0x0600B433 RID: 46131 RVA: 0x004873C0 File Offset: 0x004855C0
		internal string Customization
		{
			get
			{
				if (this.m_customizationIsSet)
				{
					return this.m_customization;
				}
				if (this.m_customizationIsDirty)
				{
					this.m_customization = this.CustomProperties.Xml;
					this.m_customizationIsDirty = false;
				}
				else
				{
					XmlNode node = this.Node;
					if (node == null)
					{
						return this.m_customization;
					}
					for (int i = 0; i < node.ChildNodes.Count; i++)
					{
						string name = node.ChildNodes.Item(i).Name;
						if (name == "Customization")
						{
							this.m_customization = node.ChildNodes.Item(i).InnerXml;
							break;
						}
					}
				}
				this.m_customizationIsSet = true;
				return this.m_customization;
			}
			set
			{
				this.m_customization = value;
				XmlNode node = this.Node;
				for (int i = 0; i < node.ChildNodes.Count; i++)
				{
					string name = node.ChildNodes.Item(i).Name;
					if (name == "Customization")
					{
						node.RemoveChild(node.ChildNodes.Item(i));
						break;
					}
				}
				if (!string.IsNullOrEmpty(value))
				{
					XmlNode xmlNode = node.OwnerDocument.CreateElement("Customization");
					xmlNode.InnerXml = value;
					node.AppendChild(xmlNode);
				}
				this.m_customizationIsSet = true;
				this.m_customizationIsDirty = false;
				this.m_customProperties = null;
			}
		}

		// Token: 0x1700364C RID: 13900
		// (get) Token: 0x0600B434 RID: 46132 RVA: 0x00487464 File Offset: 0x00485664
		private SPSimpleItem CustomProperties
		{
			get
			{
				if (this.m_customProperties == null)
				{
					SPFieldTypeDefinitionCollection fieldTypeDefinitionCollectionInternal = this.Fields.Web.FieldTypeDefinitionCollectionInternal;
					string propertySchema = fieldTypeDefinitionCollectionInternal[this.TypeAsString].PropertySchema;
					if (!string.IsNullOrEmpty(propertySchema))
					{
						SPFieldCollection spfieldCollection = new SPFieldCollection(this.Fields.Web, propertySchema);
						this.m_customProperties = new SPSimpleItem(spfieldCollection, this.Customization);
					}
				}
				return this.m_customProperties;
			}
		}

		// Token: 0x1700364D RID: 13901
		// (get) Token: 0x0600B435 RID: 46133 RVA: 0x004874CE File Offset: 0x004856CE
		// (set) Token: 0x0600B436 RID: 46134 RVA: 0x00487500 File Offset: 0x00485700
		[ClientCallable(Name = "FieldTypeKind")]
		public SPFieldType Type
		{
			get
			{
				if (this.m_type == null)
				{
					this.m_type = new SPFieldType?(SPField.GetFieldType(this.TypeAsString));
				}
				return this.m_type.Value;
			}
			[ClientCallableExceptionConstraint(FixedId = "SPField_Exception_FieldTypeKind_Setter_HasExternalDataSource", ErrorType = typeof(NotSupportedException), Condition = "If this field belongs to a list that has an external data source and FieldTypeKind is changed.")]
			set
			{
				if (this.HasExternalDataSource)
				{
					SPExternalList.ThrowNotSupportedValueForSetter("Type", value, base.GetType());
				}
				this.SetFieldAttributeValue("Type", Enum.GetName(SPFieldType.Invalid.GetType(), value));
				this.m_type = new SPFieldType?(SPField.GetFieldType(this.TypeAsString));
			}
		}

		// Token: 0x1700364E RID: 13902
		// (get) Token: 0x0600B437 RID: 46135 RVA: 0x00487564 File Offset: 0x00485764
		// (set) Token: 0x0600B438 RID: 46136 RVA: 0x00487592 File Offset: 0x00485792
		[ClientCallable]
		[ClientCallableConstraint(FixedId = "1", Type = ClientCallableConstraintType.NotEmpty)]
		[ClientCallableConstraint(FixedId = "2", Type = ClientCallableConstraintType.NotNull)]
		public string TypeAsString
		{
			get
			{
				string text;
				if (this.HasExternalDataSource)
				{
					text = this.m_strTypeNameExternalData;
				}
				else
				{
					text = this.GetFieldAttributeValue("Type", 2);
				}
				return text;
			}
			[ClientCallableExceptionConstraint(FixedId = "1", Condition = "If the list has an external data source", ErrorType = typeof(NotSupportedException))]
			set
			{
				if (this.HasExternalDataSource)
				{
					SPExternalList.ThrowNotSupportedValueForSetter("TypeAsString", value, base.GetType());
				}
				this.SetFieldAttributeValue("Type", value);
			}
		}

		// Token: 0x1700364F RID: 13903
		// (get) Token: 0x0600B439 RID: 46137 RVA: 0x004875BC File Offset: 0x004857BC
		internal bool NeedsCollation
		{
			get
			{
				SPFieldType type = this.Type;
				return type == SPFieldType.Text || type == SPFieldType.Choice || type == SPFieldType.URL;
			}
		}

		// Token: 0x17003650 RID: 13904
		// (get) Token: 0x0600B43A RID: 46138 RVA: 0x004875E8 File Offset: 0x004857E8
		// (set) Token: 0x0600B43B RID: 46139 RVA: 0x00487648 File Offset: 0x00485848
		public bool? ShowInDisplayForm
		{
			get
			{
				if (this.HasExternalDataSource)
				{
					return new bool?(SPExternalList.ShowFieldInDisplayForm(this));
				}
				string fieldAttributeValue = this.GetFieldAttributeValue("ShowInDisplayForm", 11);
				if (fieldAttributeValue == "TRUE")
				{
					return new bool?(true);
				}
				if (fieldAttributeValue == "FALSE")
				{
					return new bool?(false);
				}
				return null;
			}
			set
			{
				if (this.HasExternalDataSource && value != null)
				{
					SPExternalList.ThrowNotSupportedValueForSetter("ShowInDisplayForm", value.Value, base.GetType());
				}
				if (value == null)
				{
					this.Node.Attributes.RemoveNamedItem("ShowInDisplayForm");
					return;
				}
				if (value.Value)
				{
					this.SetFieldAttributeValue("ShowInDisplayForm", "TRUE");
					return;
				}
				this.SetFieldAttributeValue("ShowInDisplayForm", "FALSE");
			}
		}

		// Token: 0x17003651 RID: 13905
		// (get) Token: 0x0600B43C RID: 46140 RVA: 0x004876D0 File Offset: 0x004858D0
		// (set) Token: 0x0600B43D RID: 46141 RVA: 0x00487730 File Offset: 0x00485930
		public bool? ShowInEditForm
		{
			get
			{
				if (this.HasExternalDataSource)
				{
					return new bool?(SPExternalList.ShowFieldInEditForm(this));
				}
				string fieldAttributeValue = this.GetFieldAttributeValue("ShowInEditForm", 13);
				if (fieldAttributeValue == "TRUE")
				{
					return new bool?(true);
				}
				if (fieldAttributeValue == "FALSE")
				{
					return new bool?(false);
				}
				return null;
			}
			set
			{
				if (this.HasExternalDataSource && value != null)
				{
					SPExternalList.ThrowNotSupportedValueForSetter("ShowInEditForm", value.Value, base.GetType());
				}
				if (value == null)
				{
					this.Node.Attributes.RemoveNamedItem("ShowInEditForm");
					return;
				}
				if (value.Value)
				{
					this.SetFieldAttributeValue("ShowInEditForm", "TRUE");
					return;
				}
				this.SetFieldAttributeValue("ShowInEditForm", "FALSE");
			}
		}

		// Token: 0x17003652 RID: 13906
		// (get) Token: 0x0600B43E RID: 46142 RVA: 0x004877B8 File Offset: 0x004859B8
		// (set) Token: 0x0600B43F RID: 46143 RVA: 0x00487818 File Offset: 0x00485A18
		public bool? ShowInListSettings
		{
			get
			{
				if (this.HasExternalDataSource)
				{
					return new bool?(SPExternalList.ShowFieldInListSettings(this));
				}
				string fieldAttributeValue = this.GetFieldAttributeValue("ShowInListSettings", 17);
				if (fieldAttributeValue == "TRUE")
				{
					return new bool?(true);
				}
				if (fieldAttributeValue == "FALSE")
				{
					return new bool?(false);
				}
				return null;
			}
			set
			{
				if (this.HasExternalDataSource && value != null)
				{
					SPExternalList.ThrowNotSupportedValueForSetter("ShowInListSettings", value.Value, base.GetType());
				}
				if (value == null)
				{
					this.Node.Attributes.RemoveNamedItem("ShowInListSettings");
					return;
				}
				if (value.Value)
				{
					this.SetFieldAttributeValue("ShowInListSettings", "TRUE");
					return;
				}
				this.SetFieldAttributeValue("ShowInListSettings", "FALSE");
			}
		}

		// Token: 0x17003653 RID: 13907
		// (get) Token: 0x0600B440 RID: 46144 RVA: 0x004878A0 File Offset: 0x00485AA0
		// (set) Token: 0x0600B441 RID: 46145 RVA: 0x00487900 File Offset: 0x00485B00
		public bool? ShowInNewForm
		{
			get
			{
				if (this.HasExternalDataSource)
				{
					return new bool?(SPExternalList.ShowFieldInNewForm(this));
				}
				string fieldAttributeValue = this.GetFieldAttributeValue("ShowInNewForm", 12);
				if (fieldAttributeValue == "TRUE")
				{
					return new bool?(true);
				}
				if (fieldAttributeValue == "FALSE")
				{
					return new bool?(false);
				}
				return null;
			}
			set
			{
				if (this.HasExternalDataSource && value != null)
				{
					SPExternalList.ThrowNotSupportedValueForSetter("ShowInNewForm", value.Value, base.GetType());
				}
				if (value == null)
				{
					this.Node.Attributes.RemoveNamedItem("ShowInNewForm");
					return;
				}
				if (value.Value)
				{
					this.SetFieldAttributeValue("ShowInNewForm", "TRUE");
					return;
				}
				this.SetFieldAttributeValue("ShowInNewForm", "FALSE");
			}
		}

		// Token: 0x17003654 RID: 13908
		// (get) Token: 0x0600B442 RID: 46146 RVA: 0x00487988 File Offset: 0x00485B88
		// (set) Token: 0x0600B443 RID: 46147 RVA: 0x004879B4 File Offset: 0x00485BB4
		public bool? ShowInViewForms
		{
			get
			{
				if (this.HasExternalDataSource)
				{
					return null;
				}
				return this.GetFieldAttributeTriValue("ShowInViewForms", 19);
			}
			set
			{
				if (this.HasExternalDataSource && value != null)
				{
					SPExternalList.ThrowNotSupportedValueForSetter("ShowInViewForms", value.Value, base.GetType());
				}
				this.SetFieldAttributeTriValue("ShowInViewForms", value);
			}
		}

		// Token: 0x0600B444 RID: 46148 RVA: 0x004879EF File Offset: 0x00485BEF
		[ClientCallableMethod(Name = "SetShowInDisplayForm")]
		internal void SetShowInDisplayForm(bool value)
		{
			this.ShowInDisplayForm = new bool?(value);
			this.Update();
		}

		// Token: 0x0600B445 RID: 46149 RVA: 0x00487A03 File Offset: 0x00485C03
		[ClientCallableMethod(Name = "SetShowInEditForm")]
		internal void SetShowInEditForm(bool value)
		{
			this.ShowInEditForm = new bool?(value);
			this.Update();
		}

		// Token: 0x0600B446 RID: 46150 RVA: 0x00487A17 File Offset: 0x00485C17
		[ClientCallableMethod(Name = "SetShowInNewForm")]
		internal void SetShowInNewForm(bool value)
		{
			this.ShowInNewForm = new bool?(value);
			this.Update();
		}

		// Token: 0x0600B447 RID: 46151 RVA: 0x00487A2C File Offset: 0x00485C2C
		private bool? GetFieldAttributeTriValue(string strAttribute, int icol)
		{
			string fieldAttributeValue = this.GetFieldAttributeValue(strAttribute, icol);
			if (fieldAttributeValue == "TRUE")
			{
				return new bool?(true);
			}
			if (fieldAttributeValue == "FALSE")
			{
				return new bool?(false);
			}
			return null;
		}

		// Token: 0x0600B448 RID: 46152 RVA: 0x00487A74 File Offset: 0x00485C74
		private void SetFieldAttributeTriValue(string strAttribute, bool? value)
		{
			if (value == null)
			{
				this.Node.Attributes.RemoveNamedItem(strAttribute);
				return;
			}
			if (value.Value)
			{
				this.SetFieldAttributeValue(strAttribute, "TRUE");
				return;
			}
			this.SetFieldAttributeValue(strAttribute, "FALSE");
		}

		// Token: 0x17003655 RID: 13909
		// (get) Token: 0x0600B449 RID: 46153 RVA: 0x00487AC1 File Offset: 0x00485CC1
		[ClientCallable]
		public bool FromBaseType
		{
			get
			{
				return !this.HasExternalDataSource && this.GetFieldBoolValue("FromBaseType");
			}
		}

		// Token: 0x17003656 RID: 13910
		// (get) Token: 0x0600B44A RID: 46154 RVA: 0x00487AD8 File Offset: 0x00485CD8
		private bool RecreateIfMissing
		{
			get
			{
				return !this.HasExternalDataSource && this.GetFieldBoolValue("RecreateIfMissing");
			}
		}

		// Token: 0x0600B44B RID: 46155 RVA: 0x00487AF0 File Offset: 0x00485CF0
		private void CheckManageFieldPermissions(bool bCheckSitePermission = false)
		{
			if (this.m_Fields != null)
			{
				if (this.ParentList != null)
				{
					this.ParentList.CheckPermissions(SPBasePermissions.ManageLists);
					return;
				}
				if (bCheckSitePermission)
				{
					this.m_Fields.Web.CheckPermissions(SPBasePermissions.ManageLists);
					return;
				}
				if (!this.m_Fields.Web.CurrentUser.IsSiteAdmin)
				{
					throw new UnauthorizedAccessException(SPResource.GetString("NeedToBeSiteAdmin", new object[0]));
				}
			}
		}

		// Token: 0x17003657 RID: 13911
		// (get) Token: 0x0600B44C RID: 46156 RVA: 0x00487B66 File Offset: 0x00485D66
		// (set) Token: 0x0600B44D RID: 46157 RVA: 0x00487B80 File Offset: 0x00485D80
		[ClientCallableProperty]
		public bool Sealed
		{
			get
			{
				return this.HasExternalDataSource || this.GetFieldBoolValue("Sealed");
			}
			set
			{
				this.CheckManageFieldPermissions(false);
				if (SPBuiltInFieldId.Contains(this.Id))
				{
					throw new InvalidOperationException();
				}
				if (this.HasExternalDataSource && !value)
				{
					SPExternalList.ThrowNotSupportedValueForSetter("Sealed", value, base.GetType());
				}
				this.SetFieldBoolValue("Sealed", value);
				this.UpdateCore(true);
			}
		}

		// Token: 0x17003658 RID: 13912
		// (get) Token: 0x0600B44E RID: 46158 RVA: 0x00487BDC File Offset: 0x00485DDC
		[ClientCallable]
		public bool CanBeDeleted
		{
			get
			{
				if (this.AllowDeletion != null)
				{
					return this.AllowDeletion.Value;
				}
				return !this.FromBaseType && !this.Sealed && !this.RecreateIfMissing;
			}
		}

		// Token: 0x17003659 RID: 13913
		// (get) Token: 0x0600B44F RID: 46159 RVA: 0x00487C24 File Offset: 0x00485E24
		// (set) Token: 0x0600B450 RID: 46160 RVA: 0x00487C80 File Offset: 0x00485E80
		public bool? AllowDeletion
		{
			get
			{
				if (this.HasExternalDataSource)
				{
					return new bool?(false);
				}
				string fieldAttributeValue = this.GetFieldAttributeValue("AllowDeletion", 18);
				if (fieldAttributeValue == "TRUE")
				{
					return new bool?(true);
				}
				if (fieldAttributeValue == "FALSE")
				{
					return new bool?(false);
				}
				return null;
			}
			set
			{
				this.CheckManageFieldPermissions(false);
				if (this.HasExternalDataSource && value != null)
				{
					SPExternalList.ThrowNotSupportedValueForSetter("AllowDeletion", value.Value, base.GetType());
				}
				if (value == null)
				{
					this.Node.Attributes.RemoveNamedItem("AllowDeletion");
					return;
				}
				if (value.Value)
				{
					this.SetFieldAttributeValue("AllowDeletion", "TRUE");
					return;
				}
				this.SetFieldAttributeValue("AllowDeletion", "FALSE");
			}
		}

		// Token: 0x1700365A RID: 13914
		// (get) Token: 0x0600B451 RID: 46161 RVA: 0x00487D10 File Offset: 0x00485F10
		public bool CanToggleHidden
		{
			get
			{
				if (this.HasExternalDataSource)
				{
					return false;
				}
				XmlAttributeCollection attributes = this.Node.Attributes;
				XmlNode namedItem = attributes.GetNamedItem("CanToggleHidden");
				if (namedItem != null)
				{
					return namedItem.Value == "TRUE" || namedItem.Value == "-1";
				}
				return attributes.GetNamedItem("Hidden") == null;
			}
		}

		// Token: 0x1700365B RID: 13915
		// (get) Token: 0x0600B452 RID: 46162 RVA: 0x00487D78 File Offset: 0x00485F78
		// (set) Token: 0x0600B453 RID: 46163 RVA: 0x00487D90 File Offset: 0x00485F90
		public string DisplaySize
		{
			get
			{
				if (this.HasExternalDataSource)
				{
					return null;
				}
				return this.GetFieldAttributeValue("DisplaySize", 6);
			}
			set
			{
				if (this.HasExternalDataSource && !string.IsNullOrEmpty(value))
				{
					SPExternalList.ThrowNotSupportedValueForSetter("DisplaySize", value, base.GetType());
				}
				this.SetFieldAttributeValue("DisplaySize", value);
			}
		}

		// Token: 0x1700365C RID: 13916
		// (get) Token: 0x0600B454 RID: 46164 RVA: 0x00487DC0 File Offset: 0x00485FC0
		// (set) Token: 0x0600B455 RID: 46165 RVA: 0x00487DDD File Offset: 0x00485FDD
		[ClientCallable]
		public bool Required
		{
			get
			{
				if (this.HasExternalDataSource)
				{
					return SPExternalList.IsFieldRequired(this);
				}
				return this.GetFieldBoolValue("Required", 7);
			}
			[ClientCallableExceptionConstraint(FixedId = "SPField_Exception_Required_HasExternalDataSource", ErrorType = typeof(NotSupportedException), Condition = "If this field belongs to a list that has an external data source and Required is set to true.")]
			set
			{
				if (this.HasExternalDataSource && value)
				{
					SPExternalList.ThrowNotSupportedValueForSetter("Required", value, base.GetType());
				}
				this.SetFieldBoolValue("Required", value);
			}
		}

		// Token: 0x1700365D RID: 13917
		// (get) Token: 0x0600B456 RID: 46166 RVA: 0x00487E10 File Offset: 0x00486010
		// (set) Token: 0x0600B457 RID: 46167 RVA: 0x00487E74 File Offset: 0x00486074
		[ClientCallable]
		public bool ReadOnlyField
		{
			get
			{
				if (this.m_bReadOnlyField != null)
				{
					return this.m_bReadOnlyField.Value;
				}
				if (this.HasExternalDataSource)
				{
					this.m_bReadOnlyField = new bool?(SPExternalList.IsFieldReadOnly(this));
				}
				else
				{
					this.m_bReadOnlyField = new bool?(this.GetFieldBoolValue("ReadOnly", 5));
				}
				return this.m_bReadOnlyField.Value;
			}
			[ClientCallableExceptionConstraint(FixedId = "1", Condition = "Thrown when attempting to change the value of ReadOnlyField when this field has an external data source.", ErrorType = typeof(NotSupportedException))]
			set
			{
				if (this.HasExternalDataSource && value != this.ReadOnlyField)
				{
					string @string = SPResource.GetString(CultureInfo.CurrentUICulture, "ExternalDataLists_ReadOnlyFieldSetterValueNotSupported", new object[]
					{
						value,
						this.Title,
						this.ParentList.RootFolderUrl
					});
					ULS.SendTraceTag(1667789367U, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.High, @string);
					throw new NotSupportedException(@string);
				}
				this.m_bReadOnlyField = new bool?(value);
				this.SetFieldBoolValue("ReadOnly", value);
			}
		}

		// Token: 0x1700365E RID: 13918
		// (get) Token: 0x0600B458 RID: 46168 RVA: 0x00487EFC File Offset: 0x004860FC
		// (set) Token: 0x0600B459 RID: 46169 RVA: 0x00487F2C File Offset: 0x0048612C
		[ClientCallable]
		public bool Hidden
		{
			get
			{
				bool flag;
				if (this.HasExternalDataSource)
				{
					flag = SPExternalList.IsFieldHidden(this);
				}
				else
				{
					flag = this.GetFieldBoolValue("Hidden", 4);
				}
				return flag;
			}
			set
			{
				if (!this.CanToggleHidden)
				{
					throw new SPException(SPResource.GetString("HiddenAttributeUpdateNotAllowed", new object[0]))
					{
						Data = { { "SPResourceString", "HiddenAttributeUpdateNotAllowed" } }
					};
				}
				this.SetFieldBoolValue("Hidden", value);
				this.SetFieldBoolValue("CanToggleHidden", true);
			}
		}

		// Token: 0x1700365F RID: 13919
		// (get) Token: 0x0600B45A RID: 46170 RVA: 0x00487F88 File Offset: 0x00486188
		// (set) Token: 0x0600B45B RID: 46171 RVA: 0x00487FBE File Offset: 0x004861BE
		[ClientCallable]
		public string Direction
		{
			get
			{
				string text = "none";
				object obj = null;
				if (!this.HasExternalDataSource)
				{
					obj = this.GetFieldAttributeValue("Direction", 26);
				}
				if (obj != null)
				{
					text = (string)obj;
				}
				return text;
			}
			[ClientCallableExceptionConstraint(FixedId = "1", ErrorCode = -1, Condition = "The list that the field belongs to has an external data source and direction is not equal to none.", ErrorType = typeof(NotSupportedException))]
			set
			{
				if (this.HasExternalDataSource && value != "none")
				{
					SPExternalList.ThrowNotSupportedValueForSetter("Direction", value, base.GetType());
				}
				this.SetFieldAttributeValue("Direction", value);
			}
		}

		// Token: 0x17003660 RID: 13920
		// (get) Token: 0x0600B45C RID: 46172 RVA: 0x00487FF3 File Offset: 0x004861F3
		// (set) Token: 0x0600B45D RID: 46173 RVA: 0x0048800A File Offset: 0x0048620A
		public string JumpToField
		{
			get
			{
				if (this.HasExternalDataSource)
				{
					return null;
				}
				return this.GetFieldAttributeValue("JumpTo");
			}
			set
			{
				if (this.HasExternalDataSource && value != null)
				{
					SPExternalList.ThrowNotSupportedValueForSetter("JumpToField", value, base.GetType());
				}
				if (!string.IsNullOrEmpty(value))
				{
					this.SetFieldAttributeValue("JumpTo", value);
					return;
				}
				this.RemoveFieldAttributeValue("JumpTo");
			}
		}

		// Token: 0x17003661 RID: 13921
		// (get) Token: 0x0600B45E RID: 46174 RVA: 0x0048804C File Offset: 0x0048624C
		// (set) Token: 0x0600B45F RID: 46175 RVA: 0x004880D4 File Offset: 0x004862D4
		public virtual string IMEMode
		{
			get
			{
				SPWeb web = this.Fields.Web;
				if (web == null)
				{
					throw new SPException(SPResource.GetString("NotAvailOnDetachedField", new object[0]));
				}
				uint lcid = (uint)web.Locale.LCID;
				if (lcid != 1028U && lcid != 2052U && lcid != 3076U && lcid != 4100U && lcid != 1041U && lcid != 1042U)
				{
					return null;
				}
				if (this.HasExternalDataSource)
				{
					return null;
				}
				return this.GetFieldAttributeValue("IMEMode");
			}
			set
			{
				if (this.HasExternalDataSource && value != this.IMEMode)
				{
					SPExternalList.ThrowNotSupportedValueForSetter("IMEMode", value, base.GetType());
				}
				if (this.Fields.ReadOnly)
				{
					throw new SPException(SPResource.GetString("NotAvailOnDetachedField", new object[0]));
				}
				this.SetFieldAttributeValue("IMEMode", value);
			}
		}

		// Token: 0x17003662 RID: 13922
		// (get) Token: 0x0600B460 RID: 46176 RVA: 0x00488138 File Offset: 0x00486338
		internal virtual bool ShowInVersionHistoryDefault
		{
			get
			{
				return !this.Hidden && !this.ReadOnlyField;
			}
		}

		// Token: 0x17003663 RID: 13923
		// (get) Token: 0x0600B461 RID: 46177 RVA: 0x00488150 File Offset: 0x00486350
		// (set) Token: 0x0600B462 RID: 46178 RVA: 0x0048818D File Offset: 0x0048638D
		public bool ShowInVersionHistory
		{
			get
			{
				if (this.HasExternalDataSource)
				{
					return false;
				}
				string fieldAttributeValue = this.GetFieldAttributeValue("ShowInVersionHistory");
				if (string.IsNullOrEmpty(fieldAttributeValue))
				{
					return this.ShowInVersionHistoryDefault;
				}
				return this.GetFieldBoolValue("ShowInVersionHistory");
			}
			set
			{
				if (this.HasExternalDataSource && value)
				{
					SPExternalList.ThrowNotSupportedValueForSetter("ShowInVersionHistory", value, base.GetType());
				}
				this.SetFieldBoolValue("ShowInVersionHistory", value);
			}
		}

		// Token: 0x17003664 RID: 13924
		// (get) Token: 0x0600B463 RID: 46179 RVA: 0x004881C0 File Offset: 0x004863C0
		internal bool CAMLRendering
		{
			get
			{
				if (this.HasExternalDataSource)
				{
					return false;
				}
				string fieldAttributeValueFromSA = this.GetFieldAttributeValueFromSA("CAMLRendering", 34);
				return fieldAttributeValueFromSA != null && fieldAttributeValueFromSA == "TRUE";
			}
		}

		// Token: 0x17003665 RID: 13925
		// (get) Token: 0x0600B464 RID: 46180 RVA: 0x004881F8 File Offset: 0x004863F8
		internal bool ServerRender
		{
			get
			{
				if (this.HasExternalDataSource)
				{
					return false;
				}
				string fieldAttributeValueFromSA = this.GetFieldAttributeValueFromSA("ServerRender", 38);
				return fieldAttributeValueFromSA != null && fieldAttributeValueFromSA == "TRUE";
			}
		}

		// Token: 0x17003666 RID: 13926
		// (get) Token: 0x0600B465 RID: 46181 RVA: 0x00488230 File Offset: 0x00486430
		[ClientCallable]
		public virtual bool Sortable
		{
			get
			{
				bool flag;
				if (this.HasExternalDataSource)
				{
					flag = !this.InternalName.StartsWith("bdil", StringComparison.Ordinal);
				}
				else
				{
					SPFieldLookup spfieldLookup = this as SPFieldLookup;
					flag = (spfieldLookup == null || !spfieldLookup.AllowMultipleValues) && this.GetFieldAttributeValue("Sortable", 20) != "FALSE";
				}
				return flag;
			}
		}

		// Token: 0x17003667 RID: 13927
		// (get) Token: 0x0600B466 RID: 46182 RVA: 0x00488294 File Offset: 0x00486494
		internal string ClassInfo
		{
			get
			{
				string text = null;
				if (!this.HasExternalDataSource)
				{
					text = this.GetFieldAttributeValue("ClassInfo", 21);
				}
				return text;
			}
		}

		// Token: 0x17003668 RID: 13928
		// (get) Token: 0x0600B467 RID: 46183 RVA: 0x004882BC File Offset: 0x004864BC
		// (set) Token: 0x0600B468 RID: 46184 RVA: 0x00488364 File Offset: 0x00486564
		public bool ListItemMenu
		{
			get
			{
				if (this.fListItemMenu == null)
				{
					if (this.HasExternalDataSource)
					{
						this.fListItemMenu = new bool?(false);
					}
					else if (this.ListItemMenuAllowed != SPField.ListItemMenuState.Allowed)
					{
						if (this.ListItemMenuAllowed == SPField.ListItemMenuState.Required)
						{
							this.fListItemMenu = new bool?(true);
						}
						else
						{
							this.fListItemMenu = new bool?(false);
						}
					}
					else if (this.GetFieldAttributeValue("ListItemMenu", 28) == "TRUE")
					{
						this.fListItemMenu = new bool?(true);
					}
					else
					{
						this.fListItemMenu = new bool?(SPField.GUIDHasListItemMenu(this.Id));
					}
				}
				return this.fListItemMenu.Value;
			}
			set
			{
				if (this.ListItemMenuAllowed == SPField.ListItemMenuState.Allowed)
				{
					if (this.HasExternalDataSource)
					{
						this.SetFieldAttributeValue("ListItemMenu", value ? "TRUE" : "FALSE");
					}
					this.fListItemMenu = new bool?(value);
				}
			}
		}

		// Token: 0x17003669 RID: 13929
		// (get) Token: 0x0600B469 RID: 46185 RVA: 0x004883A0 File Offset: 0x004865A0
		// (set) Token: 0x0600B46A RID: 46186 RVA: 0x00488404 File Offset: 0x00486604
		public SPField.ListItemMenuState ListItemMenuAllowed
		{
			get
			{
				if (!this.HasExternalDataSource)
				{
					string fieldAttributeValue = this.GetFieldAttributeValue("ListItemMenuAllowed", 30);
					string text;
					if ((text = fieldAttributeValue) != null)
					{
						if (text == "Prohibited")
						{
							this.fListItemMenuAllowed = SPField.ListItemMenuState.Prohibited;
							goto IL_0050;
						}
						if (text == "Required")
						{
							this.fListItemMenuAllowed = SPField.ListItemMenuState.Required;
							goto IL_0050;
						}
					}
					this.fListItemMenuAllowed = SPField.ListItemMenuState.Allowed;
				}
				IL_0050:
				return this.fListItemMenuAllowed;
			}
			set
			{
				if (!this.HasExternalDataSource)
				{
					if (value == SPField.ListItemMenuState.Prohibited)
					{
						this.SetFieldAttributeValue("ListItemMenuAllowed", "Prohibited");
					}
					else if (value == SPField.ListItemMenuState.Required)
					{
						this.SetFieldAttributeValue("ListItemMenuAllowed", "Required");
					}
					else
					{
						this.RemoveFieldAttributeValue("ListItemMenuAllowed");
					}
					this.fListItemMenuAllowed = value;
				}
			}
		}

		// Token: 0x1700366A RID: 13930
		// (get) Token: 0x0600B46B RID: 46187 RVA: 0x0048845C File Offset: 0x0048665C
		// (set) Token: 0x0600B46C RID: 46188 RVA: 0x004884E6 File Offset: 0x004866E6
		public bool LinkToItem
		{
			get
			{
				if (this.fLinkToItem == null)
				{
					if (this.HasExternalDataSource)
					{
						this.fLinkToItem = new bool?(false);
					}
					else if (this.LinkToItemAllowed != SPField.ListItemMenuState.Allowed)
					{
						if (this.LinkToItemAllowed == SPField.ListItemMenuState.Required)
						{
							this.fLinkToItem = new bool?(true);
						}
						else
						{
							this.fLinkToItem = new bool?(false);
						}
					}
					else
					{
						this.fLinkToItem = new bool?(this.GetFieldAttributeValue("LinkToItem", 29) == "TRUE");
					}
				}
				return this.fLinkToItem.Value;
			}
			set
			{
				if (this.fLinkToItemAllowed == SPField.ListItemMenuState.Allowed)
				{
					if (this.HasExternalDataSource)
					{
						this.SetFieldAttributeValue("LinkToItem", value ? "TRUE" : "FALSE");
					}
					this.fLinkToItem = new bool?(value);
				}
			}
		}

		// Token: 0x1700366B RID: 13931
		// (get) Token: 0x0600B46D RID: 46189 RVA: 0x00488520 File Offset: 0x00486720
		// (set) Token: 0x0600B46E RID: 46190 RVA: 0x00488584 File Offset: 0x00486784
		public SPField.ListItemMenuState LinkToItemAllowed
		{
			get
			{
				if (!this.HasExternalDataSource)
				{
					string fieldAttributeValue = this.GetFieldAttributeValue("LinkToItemAllowed", 31);
					string text;
					if ((text = fieldAttributeValue) != null)
					{
						if (text == "Prohibited")
						{
							this.fLinkToItemAllowed = SPField.ListItemMenuState.Prohibited;
							goto IL_0050;
						}
						if (text == "Required")
						{
							this.fLinkToItemAllowed = SPField.ListItemMenuState.Required;
							goto IL_0050;
						}
					}
					this.fLinkToItemAllowed = SPField.ListItemMenuState.Allowed;
				}
				IL_0050:
				return this.fLinkToItemAllowed;
			}
			set
			{
				if (!this.HasExternalDataSource)
				{
					if (value == SPField.ListItemMenuState.Prohibited)
					{
						this.SetFieldAttributeValue("LinkToItemAllowed", "Prohibited");
					}
					else if (value == SPField.ListItemMenuState.Required)
					{
						this.SetFieldAttributeValue("LinkToItemAllowed", "Required");
					}
					else
					{
						this.RemoveFieldAttributeValue("LinkToItemAllowed");
					}
					this.fLinkToItemAllowed = value;
				}
			}
		}

		// Token: 0x1700366C RID: 13932
		// (get) Token: 0x0600B46F RID: 46191 RVA: 0x004885DC File Offset: 0x004867DC
		// (set) Token: 0x0600B470 RID: 46192 RVA: 0x00488666 File Offset: 0x00486866
		public bool CalloutMenu
		{
			get
			{
				if (this.fCalloutMenu == null)
				{
					if (this.HasExternalDataSource)
					{
						this.fCalloutMenu = new bool?(false);
					}
					else if (this.CalloutMenuAllowed != SPField.ListItemMenuState.Allowed)
					{
						if (this.CalloutMenuAllowed == SPField.ListItemMenuState.Required)
						{
							this.fCalloutMenu = new bool?(true);
						}
						else
						{
							this.fCalloutMenu = new bool?(false);
						}
					}
					else
					{
						this.fCalloutMenu = new bool?(this.GetFieldAttributeValue("CalloutMenu", 40) == "TRUE");
					}
				}
				return this.fCalloutMenu.Value;
			}
			set
			{
				if (this.fCalloutMenuAllowed == SPField.ListItemMenuState.Allowed && !this.HasExternalDataSource)
				{
					this.SetFieldAttributeValue("CalloutMenu", value ? "TRUE" : "FALSE");
					this.fCalloutMenu = new bool?(value);
				}
			}
		}

		// Token: 0x1700366D RID: 13933
		// (get) Token: 0x0600B471 RID: 46193 RVA: 0x004886A0 File Offset: 0x004868A0
		// (set) Token: 0x0600B472 RID: 46194 RVA: 0x00488704 File Offset: 0x00486904
		public SPField.ListItemMenuState CalloutMenuAllowed
		{
			get
			{
				if (!this.HasExternalDataSource)
				{
					string fieldAttributeValue = this.GetFieldAttributeValue("CalloutMenuAllowed", 41);
					string text;
					if ((text = fieldAttributeValue) != null)
					{
						if (text == "Prohibited")
						{
							this.fCalloutMenuAllowed = SPField.ListItemMenuState.Prohibited;
							goto IL_0050;
						}
						if (text == "Required")
						{
							this.fCalloutMenuAllowed = SPField.ListItemMenuState.Required;
							goto IL_0050;
						}
					}
					this.fCalloutMenuAllowed = SPField.ListItemMenuState.Allowed;
				}
				IL_0050:
				return this.fCalloutMenuAllowed;
			}
			set
			{
				if (!this.HasExternalDataSource)
				{
					if (value == SPField.ListItemMenuState.Prohibited)
					{
						this.SetFieldAttributeValue("CalloutMenuAllowed", "Prohibited");
					}
					else if (value == SPField.ListItemMenuState.Required)
					{
						this.SetFieldAttributeValue("CalloutMenuAllowed", "Required");
					}
					else
					{
						this.RemoveFieldAttributeValue("CalloutMenuAllowed");
					}
					this.fCalloutMenuAllowed = value;
				}
			}
		}

		// Token: 0x1700366E RID: 13934
		// (get) Token: 0x0600B473 RID: 46195 RVA: 0x0048875A File Offset: 0x0048695A
		internal string DisplayNameSrcField
		{
			get
			{
				return this.GetFieldAttributeValue("DisplayNameSrcField", 22);
			}
		}

		// Token: 0x1700366F RID: 13935
		// (get) Token: 0x0600B474 RID: 46196 RVA: 0x0048876C File Offset: 0x0048696C
		[ClientCallable]
		public virtual bool Filterable
		{
			get
			{
				bool flag;
				if (this.HasExternalDataSource)
				{
					flag = SPExternalList.IsFieldFilterable(this);
				}
				else
				{
					flag = this.GetFieldAttributeValue("Filterable", 23) != "FALSE";
				}
				return flag;
			}
		}

		// Token: 0x17003670 RID: 13936
		// (get) Token: 0x0600B475 RID: 46197 RVA: 0x004887A8 File Offset: 0x004869A8
		public virtual bool FilterableNoRecurrence
		{
			get
			{
				return !this.HasExternalDataSource && this.GetFieldAttributeValue("FilterableNoRecurrence") == "TRUE";
			}
		}

		// Token: 0x17003671 RID: 13937
		// (get) Token: 0x0600B476 RID: 46198 RVA: 0x004887DC File Offset: 0x004869DC
		public bool Reorderable
		{
			get
			{
				return !this.HasExternalDataSource && ((this.XPath != null && !this.Hidden) || (!(this.InternalName == "ContentType") && this.Type != SPFieldType.Attachments && !this.Hidden && (!this.ReadOnlyField || this.Type == SPFieldType.Calculated)));
			}
		}

		// Token: 0x17003672 RID: 13938
		// (get) Token: 0x0600B477 RID: 46199 RVA: 0x0048884C File Offset: 0x00486A4C
		public bool CanBeDisplayedInEditForm
		{
			get
			{
				if (!this.Reorderable)
				{
					return false;
				}
				SPFieldType type = this.Type;
				return type != SPFieldType.Computed && type != SPFieldType.File && type != SPFieldType.Integer && type != SPFieldType.Recurrence && type != SPFieldType.CrossProjectLink && type != SPFieldType.AllDayEvent && (type != SPFieldType.Lookup || !(this as SPFieldLookup).IsDependentLookup);
			}
		}

		// Token: 0x17003673 RID: 13939
		// (get) Token: 0x0600B478 RID: 46200 RVA: 0x0048889C File Offset: 0x00486A9C
		internal bool HasFieldReferences
		{
			get
			{
				bool flag = false;
				if (!this.HasExternalDataSource)
				{
					flag = !string.IsNullOrEmpty((string)this.FieldsSA[49, this.m_Index]);
				}
				return flag;
			}
		}

		// Token: 0x17003674 RID: 13940
		// (get) Token: 0x0600B479 RID: 46201 RVA: 0x004888D8 File Offset: 0x00486AD8
		internal string[] InternalFieldReferences
		{
			get
			{
				string[] array = null;
				if (!this.HasExternalDataSource)
				{
					string text = (string)this.FieldsSA[49, this.m_Index];
					if (!string.IsNullOrEmpty(text))
					{
						array = text.Split(new char[] { ';' });
					}
				}
				return array;
			}
		}

		// Token: 0x17003675 RID: 13941
		// (get) Token: 0x0600B47A RID: 46202 RVA: 0x00488928 File Offset: 0x00486B28
		public string[] FieldReferences
		{
			get
			{
				string[] internalFieldReferences = this.InternalFieldReferences;
				if (internalFieldReferences != null)
				{
					for (int i = 0; i < internalFieldReferences.Length; i++)
					{
						string text = internalFieldReferences[i];
						if (text.EndsWith("#original", StringComparison.Ordinal))
						{
							internalFieldReferences[i] = text.Substring(0, text.Length - "#original".Length);
						}
					}
				}
				return internalFieldReferences;
			}
		}

		// Token: 0x0600B47B RID: 46203 RVA: 0x0048897C File Offset: 0x00486B7C
		internal void ReplaceFieldChild(SPField fldNew, string tagName)
		{
			XmlNode nodeInFieldSchema = this.GetNodeInFieldSchema(tagName);
			XmlNode nodeInFieldSchema2 = fldNew.GetNodeInFieldSchema(tagName);
			XmlDocument ownerDocument = this.Node.OwnerDocument;
			XmlNode xmlNode = null;
			if (nodeInFieldSchema2 != null)
			{
				xmlNode = ownerDocument.ImportNode(nodeInFieldSchema2, true);
			}
			if (xmlNode == null)
			{
				if (nodeInFieldSchema != null)
				{
					this.Node.RemoveChild(nodeInFieldSchema);
					return;
				}
			}
			else
			{
				if (nodeInFieldSchema != null)
				{
					this.Node.ReplaceChild(xmlNode, nodeInFieldSchema);
					return;
				}
				this.Node.AppendChild(xmlNode);
			}
		}

		// Token: 0x0600B47C RID: 46204 RVA: 0x004889E8 File Offset: 0x00486BE8
		private bool FixFieldRefs()
		{
			XmlNode nodeInFieldSchema = this.GetNodeInFieldSchema("FieldRefs");
			if (nodeInFieldSchema == null)
			{
				return false;
			}
			if (nodeInFieldSchema.ChildNodes == null)
			{
				return false;
			}
			bool flag = false;
			int count = nodeInFieldSchema.ChildNodes.Count;
			int i = count - 1;
			while (i >= 0)
			{
				XmlNode xmlNode = nodeInFieldSchema.ChildNodes[i];
				string namedStringItem = SPGlobal.GetNamedStringItem(xmlNode, "Name");
				string namedStringItem2 = SPGlobal.GetNamedStringItem(xmlNode, "ID");
				Guid guid = Guid.Empty;
				if (!string.IsNullOrEmpty(namedStringItem2))
				{
					try
					{
						guid = new Guid(namedStringItem2);
						if (this.Fields.GetFieldById(guid, false) == null)
						{
							nodeInFieldSchema.RemoveChild(xmlNode);
							flag = true;
						}
						goto IL_00B9;
					}
					catch (FormatException)
					{
						goto IL_00B9;
					}
					goto IL_0095;
				}
				goto IL_0095;
				IL_00B9:
				i--;
				continue;
				IL_0095:
				if (!string.IsNullOrEmpty(namedStringItem) && this.Fields.GetFieldByInternalName(namedStringItem, false) == null)
				{
					nodeInFieldSchema.RemoveChild(xmlNode);
					flag = true;
					goto IL_00B9;
				}
				goto IL_00B9;
			}
			return flag;
		}

		// Token: 0x17003676 RID: 13942
		// (get) Token: 0x0600B47D RID: 46205 RVA: 0x00488ACC File Offset: 0x00486CCC
		internal IList<Guid> FieldRefIds
		{
			get
			{
				XmlNode nodeInFieldSchema = this.GetNodeInFieldSchema("FieldRefs");
				if (nodeInFieldSchema == null)
				{
					return null;
				}
				XmlNodeList childNodes = nodeInFieldSchema.ChildNodes;
				if (childNodes == null)
				{
					return null;
				}
				List<Guid> list = new List<Guid>(childNodes.Count);
				for (int i = 0; i < childNodes.Count; i++)
				{
					try
					{
						Guid guid = new Guid(SPGlobal.GetNamedStringItem(childNodes[i], "ID"));
						list.Add(guid);
					}
					catch (FormatException)
					{
					}
					catch (ArgumentNullException)
					{
					}
				}
				return list;
			}
		}

		// Token: 0x0600B47E RID: 46206 RVA: 0x00488B58 File Offset: 0x00486D58
		internal void SetSchemaXmlForMigration(string value)
		{
			bool isMigration = this.m_isMigration;
			this.m_isMigration = true;
			this.SchemaXml = value;
			this.m_isMigration = isMigration;
		}

		// Token: 0x17003677 RID: 13943
		// (get) Token: 0x0600B47F RID: 46207 RVA: 0x00488B84 File Offset: 0x00486D84
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
		public string SchemaXmlWithResourceTokens
		{
			get
			{
				if (this.HasExternalDataSource)
				{
					StringBuilder stringBuilder = new StringBuilder(256);
					using (XmlTextWriter xmlTextWriter = new XmlTextWriter(new StringWriter(stringBuilder, CultureInfo.InvariantCulture)))
					{
						SPExternalList.GenerateFieldSchemaXml(this, xmlTextWriter);
						xmlTextWriter.Flush();
					}
					return stringBuilder.ToString();
				}
				string text;
				if (this.m_node == null)
				{
					text = (string)this.FieldsSAFullXML[this.m_Index];
				}
				else
				{
					text = this.Node.OuterXml;
				}
				return text;
			}
		}

		// Token: 0x0600B480 RID: 46208 RVA: 0x00488C14 File Offset: 0x00486E14
		internal string GenerateSchemaXmlForExport(bool addOverWriteAttribute, bool removeSealedAttribute)
		{
			string text = this.SchemaXml;
			text = SPUtility.RemoveXmlAttributeWithNameFromFirstNode(text, "Field", "Version");
			if (removeSealedAttribute)
			{
				text = SPUtility.RemoveXmlAttributeWithNameFromFirstNode(text, "Field", "Sealed");
			}
			if (addOverWriteAttribute)
			{
				string text2 = "Overwrite" + "=\"TRUE\"";
				text = SPUtility.AddXmlAttributeToFirstNode(text, "Field", text2);
			}
			return text;
		}

		// Token: 0x17003678 RID: 13944
		// (get) Token: 0x0600B481 RID: 46209 RVA: 0x00488C70 File Offset: 0x00486E70
		// (set) Token: 0x0600B482 RID: 46210 RVA: 0x00488D04 File Offset: 0x00486F04
		[ClientCallable]
		[ClientCallableConstraint(FixedId = "validstr", Type = ClientCallableConstraintType.Custom, Value = "It MUST be an XML document that conforms to the FieldDefinition type as defined in [MS-WSSCAML] document or a string that is null or empty.")]
		public string SchemaXml
		{
			get
			{
				string text;
				if (this.HasExternalDataSource)
				{
					StringBuilder stringBuilder = new StringBuilder();
					using (XmlTextWriter xmlTextWriter = new XmlTextWriter(new StringWriter(stringBuilder, CultureInfo.InvariantCulture)))
					{
						SPExternalList.GenerateFieldSchemaXml(this, xmlTextWriter);
					}
					text = stringBuilder.ToString();
				}
				else
				{
					text = this.Fields.Web.Request.LocalizeText(this.SchemaXmlWithResourceTokens, (uint)this.Fields.Web.UICulture.LCID, "core", true);
				}
				return text;
			}
			[ClientCallableExceptionConstraint(FixedId = "1", Condition = "The list that the field belongs to has an external data source and the set value is not an empty or a null string.", ErrorType = typeof(NotSupportedException))]
			set
			{
				try
				{
					if (this.HasExternalDataSource)
					{
						if (!string.IsNullOrEmpty(value))
						{
							SPExternalList.ThrowNotSupportedValueForSetter("SchemaXml", value, base.GetType());
						}
					}
					else
					{
						if (this.Fields.ReadOnly)
						{
							ULS.SendTraceTag(3441425U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPField::SchemaXml_set() The following field was set to ReadOnly but an attempt to set it was made: {0}", new object[] { this.InternalName });
							throw new SPException(SPResource.GetString("NotAvailOnDetachedField", new object[0]));
						}
						XmlDocument xmlDocument = new XmlDocument();
						using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(value)))
						{
							xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
							xmlDocument.Load(xmlTextReader);
						}
						XmlElement documentElement = xmlDocument.DocumentElement;
						if (!SPWebPartManager.CanUserScript(this.Web))
						{
							XmlAttribute xmlAttribute = documentElement.Attributes["JSLink"];
							if (xmlAttribute != null)
							{
								documentElement.Attributes.Remove(xmlAttribute);
							}
						}
						if (documentElement.Attributes["ID"] == null)
						{
							XmlAttribute xmlAttribute2 = xmlDocument.CreateAttribute("ID");
							xmlAttribute2.Value = this.Id.ToString("B");
							documentElement.Attributes.Append(xmlAttribute2);
						}
						else
						{
							documentElement.Attributes["ID"].Value = this.Id.ToString("B");
						}
						if (this.Sealed)
						{
							XmlAttribute xmlAttribute3 = xmlDocument.CreateAttribute("Sealed");
							xmlAttribute3.Value = "TRUE";
							xmlDocument.DocumentElement.Attributes.Append(xmlAttribute3);
						}
						else if (SPBuiltInFieldId.Contains(this.Id))
						{
							XmlAttribute xmlAttribute3 = xmlDocument.CreateAttribute("Sealed");
							xmlAttribute3.Value = "FALSE";
							xmlDocument.DocumentElement.Attributes.Append(xmlAttribute3);
						}
						if (this.Fields.List == null)
						{
							if (this.Hidden)
							{
								XmlAttribute xmlAttribute4 = xmlDocument.CreateAttribute("Hidden");
								xmlAttribute4.Value = "TRUE";
								xmlDocument.DocumentElement.Attributes.Append(xmlAttribute4);
							}
							if (xmlDocument.DocumentElement.Attributes["Group"] == null && this.Group.Length > 0 && this.Group != SPResource.GetString("CustomColumnsGroup", new object[0]))
							{
								XmlAttribute xmlAttribute4 = xmlDocument.CreateAttribute("Group");
								xmlAttribute4.Value = this.Group;
								xmlDocument.DocumentElement.Attributes.Append(xmlAttribute4);
							}
							if (this.ReadOnlyField)
							{
								XmlAttribute xmlAttribute4 = xmlDocument.CreateAttribute("ReadOnly");
								xmlAttribute4.Value = "TRUE";
								xmlDocument.DocumentElement.Attributes.Append(xmlAttribute4);
							}
						}
						XmlAttribute xmlAttribute5 = documentElement.Attributes["Version"];
						if (xmlAttribute5 == null)
						{
							xmlAttribute5 = xmlDocument.CreateAttribute("Version");
							documentElement.Attributes.Append(xmlAttribute5);
						}
						this.SetVersion(this.Version + 1);
						xmlAttribute5.Value = this.Version.ToString(SPCodeReader.FormatProvider);
						if (this.Type == SPFieldType.ModStat || this.Type == SPFieldType.Computed)
						{
							if (documentElement.ChildNodes.Count == 0)
							{
								documentElement.InnerXml = this.Node.InnerXml;
							}
							if (documentElement.Attributes["ColName"] == null && this.Node.Attributes["ColName"] != null)
							{
								XmlAttribute xmlAttribute6 = xmlDocument.CreateAttribute("ColName");
								xmlAttribute6.Value = this.Node.Attributes["ColName"].Value;
								documentElement.Attributes.Append(xmlAttribute6);
							}
							if (this.Type == SPFieldType.ModStat)
							{
								if (documentElement.Attributes["FromBaseType"] == null)
								{
									XmlAttribute xmlAttribute7 = xmlDocument.CreateAttribute("FromBaseType");
									documentElement.Attributes.Append(xmlAttribute7);
								}
								documentElement.Attributes["FromBaseType"].Value = "TRUE";
							}
						}
						XmlElement xmlElement = this.Node as XmlElement;
						if (this.Type == SPFieldType.Lookup)
						{
							SPFieldLookup spfieldLookup = this as SPFieldLookup;
							if (spfieldLookup != null && spfieldLookup.IsDependentLookup)
							{
								SPUtility.ValidateXmlForDepLookup(xmlElement, documentElement);
							}
						}
						if (!SPKillSwitch.IsActivated(SPField.s_gOSafeNoteFieldDefaultValueKillSwitchId, "1/13/2018", "OSafeNoteFieldDefaultValueKillSwitch") && this.Type == SPFieldType.Note && this.Web != null)
						{
							XmlNodeList childNodes = documentElement.ChildNodes;
							XmlNode xmlNode = null;
							for (int i = 0; i < childNodes.Count; i++)
							{
								XmlNode xmlNode2 = childNodes.Item(i);
								if (xmlNode2.Name == "Default")
								{
									xmlNode = xmlNode2;
									break;
								}
							}
							if (xmlNode != null)
							{
								SPStringCallback spstringCallback = new SPStringCallback();
								this.Web.Request.GetSafeHtml(xmlNode.InnerText, false, spstringCallback);
								xmlNode.InnerText = spstringCallback.StringResult;
							}
						}
						if (this.Fields.List != null && xmlElement.Attributes["Name"] != null)
						{
							if (documentElement.Attributes["Name"] == null)
							{
								XmlAttribute xmlAttribute8 = xmlDocument.CreateAttribute("Name");
								documentElement.Attributes.Append(xmlAttribute8);
							}
							documentElement.Attributes["Name"].Value = xmlElement.Attributes["Name"].Value;
						}
						if (documentElement.Attributes["StaticName"] == null && xmlElement.Attributes["StaticName"] != null)
						{
							XmlAttribute xmlAttribute8 = xmlDocument.CreateAttribute("StaticName");
							documentElement.Attributes.Append(xmlAttribute8);
							documentElement.Attributes["StaticName"].Value = xmlElement.Attributes["StaticName"].Value;
						}
						if (documentElement.Attributes["SourceID"] == null && xmlElement.Attributes["SourceID"] != null)
						{
							XmlAttribute xmlAttribute8 = xmlDocument.CreateAttribute("SourceID");
							documentElement.Attributes.Append(xmlAttribute8);
							documentElement.Attributes["SourceID"].Value = xmlElement.Attributes["SourceID"].Value;
						}
						string outerXml = xmlDocument.DocumentElement.OuterXml;
						bool namedBoolItem = SPGlobal.GetNamedBoolItem(xmlDocument.DocumentElement, "RichText");
						if (this.Fields.List != null)
						{
							SPSecurity.SetListInHttpContext(HttpContext.Current, this.Fields.List.InternalName);
							SPWeb web = this.Fields.Web;
							ULS.SendTraceTag(3441426U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPField::SchemaXml_set() About to call to unmanaged layer to set SchemaXML for a field on a list possibly set for field: {0} with value {1}:", new object[] { this.InternalName, outerXml });
							web.Request.UpdateField(web.Url, this.Fields.List.InternalName, outerXml);
							this.Fields.SetFieldsStateAsDirty();
							ULS.SendTraceTag(3441427U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPField::SchemaXml_set() Call to unmanaged layer returned. Field Schema possibly set for field: {0}", new object[] { this.InternalName });
						}
						else
						{
							string text = string.Empty;
							List<Guid> list = null;
							List<string> list2 = null;
							foreach (object obj in xmlDocument.DocumentElement.ChildNodes)
							{
								XmlNode xmlNode3 = (XmlNode)obj;
								if (xmlNode3.Name == "Formula")
								{
									text = xmlNode3.InnerText;
									list = new List<Guid>();
									list2 = new List<string>();
									SPField.ParseFormula(this.Fields.Web, text, list, list2);
									break;
								}
							}
							ULS.SendTraceTag(3441428U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPField::SchemaXml_set() Updating field in SPWeb for field: {0} with value {1}:", new object[] { this.InternalName, outerXml });
							this.UpdateSchemaXmlInWeb(outerXml, false, namedBoolItem, false, text, list2, list);
							ULS.SendTraceTag(3441429U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPField::SchemaXml_set() Updating field in SPWeb complete, possibly successful.");
						}
						if (!this.m_isMigration)
						{
							this.Fields.SetFieldsStateAsDirty();
						}
						this.m_node = null;
						this.OnUpdated();
					}
				}
				catch (Exception ex)
				{
					SPWeb web2 = this.Web;
					string text2 = ((web2 == null) ? web2.Url : "(unknown)");
					ULS.SendTraceTag(3286543U, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.Medium, "Exception ({0}) trying to set the SchemaXml of SPField with Id={1}, Name={2}, WebUrl={3}", new object[]
					{
						ex.ToString(),
						this.m_Id.ToString(),
						this.InternalName ?? "(unknown)",
						text2
					});
					throw;
				}
			}
		}

		// Token: 0x17003679 RID: 13945
		// (get) Token: 0x0600B483 RID: 46211 RVA: 0x004895D8 File Offset: 0x004877D8
		// (set) Token: 0x0600B484 RID: 46212 RVA: 0x004895E0 File Offset: 0x004877E0
		public bool PushChangesToLists
		{
			get
			{
				return this.m_bPushdown;
			}
			set
			{
				this.m_bPushdown = value;
			}
		}

		// Token: 0x1700367A RID: 13946
		// (get) Token: 0x0600B485 RID: 46213 RVA: 0x004895EC File Offset: 0x004877EC
		public int Version
		{
			get
			{
				int num = 0;
				if (!this.HasExternalDataSource)
				{
					this.GetFieldIntValue("Version", out num);
					num = ((num >= 0) ? num : 0);
				}
				return num;
			}
		}

		// Token: 0x1700367B RID: 13947
		// (get) Token: 0x0600B486 RID: 46214 RVA: 0x0048961C File Offset: 0x0048781C
		// (set) Token: 0x0600B487 RID: 46215 RVA: 0x00489688 File Offset: 0x00487888
		public string TranslationXml
		{
			get
			{
				if (this.m_strTranslation == null && !this.HasExternalDataSource)
				{
					if (this.Fields.List != null)
					{
						this.m_strTranslation = string.Empty;
					}
					else
					{
						XmlNode xmlNode = this.Node.SelectSingleNode("Translations");
						if (xmlNode != null)
						{
							this.m_strTranslation = xmlNode.OuterXml;
						}
						else
						{
							this.m_strTranslation = string.Empty;
						}
					}
				}
				return this.m_strTranslation;
			}
			set
			{
				if (this.HasExternalDataSource)
				{
					if (!string.IsNullOrEmpty(value))
					{
						SPExternalList.ThrowNotSupportedValueForSetter("TranslationXml", value, base.GetType());
					}
					return;
				}
				if (this.Fields.List != null)
				{
					throw new SPException(SPResource.GetString("CannotTranslateField", new object[0]));
				}
				this.m_strTranslation = value;
				XmlElement xmlElement = this.Node as XmlElement;
				XmlElement xmlElement2 = xmlElement.SelectSingleNode("Translations") as XmlElement;
				if (this.m_strTranslation.Length <= 0)
				{
					if (xmlElement2 != null)
					{
						xmlElement.RemoveChild(xmlElement2);
					}
					return;
				}
				XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(this.m_strTranslation));
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlTextReader.MoveToContent();
				string text = xmlTextReader.ReadInnerXml();
				xmlTextReader.Close();
				if (xmlElement2 != null)
				{
					xmlElement.InnerXml = text;
					return;
				}
				xmlElement2 = xmlElement.OwnerDocument.CreateElement("Translations");
				xmlElement2.InnerXml = text;
				xmlElement.AppendChild(xmlElement2);
			}
		}

		// Token: 0x1700367C RID: 13948
		// (get) Token: 0x0600B488 RID: 46216 RVA: 0x00489770 File Offset: 0x00487970
		public string SourceId
		{
			get
			{
				string text;
				if (this.HasExternalDataSource)
				{
					text = "http://schemas.microsoft.com/sharepoint/v3";
				}
				else
				{
					text = this.GetFieldAttributeValue("SourceID");
					if (text == null || text.Length == 0)
					{
						if (this.Fields.List != null)
						{
							text = this.Fields.List.ID.ToString("B");
						}
						else if (this.Fields.Web != null)
						{
							text = this.Fields.Web.ID.ToString("B");
						}
						else
						{
							text = string.Empty;
						}
					}
				}
				return text;
			}
		}

		// Token: 0x1700367D RID: 13949
		// (get) Token: 0x0600B489 RID: 46217 RVA: 0x00489808 File Offset: 0x00487A08
		// (set) Token: 0x0600B48A RID: 46218 RVA: 0x00489898 File Offset: 0x00487A98
		[ClientCallable]
		public string StaticName
		{
			get
			{
				string text = null;
				if (this.HasExternalDataSource)
				{
					text = this.InternalName;
				}
				else
				{
					text = this.GetFieldAttributeValue("StaticName");
					if (string.IsNullOrEmpty(text))
					{
						if (this.Fields.List == null)
						{
							text = this.InternalName;
						}
						else
						{
							SPWeb web = this.Fields.Web;
							try
							{
								SPField spfield = web.AvailableFields[this.Id];
								text = spfield.StaticName;
							}
							catch (ArgumentException)
							{
								text = this.InternalName;
							}
						}
					}
				}
				return text;
			}
			[ClientCallableExceptionConstraint(FixedId = "SPField_Exception_StaticName_Setter_HasExternalDataSource", ErrorType = typeof(NotSupportedException), Condition = "If this field belongs to a list that has an external data source and StaticName is changed.")]
			set
			{
				if (this.HasExternalDataSource)
				{
					if (value != this.InternalName)
					{
						SPExternalList.ThrowNotSupportedValueForSetter("StaticName", value, base.GetType());
						return;
					}
				}
				else
				{
					this.SetFieldAttributeValue("StaticName", value);
				}
			}
		}

		// Token: 0x1700367E RID: 13950
		// (get) Token: 0x0600B48B RID: 46219 RVA: 0x004898D0 File Offset: 0x00487AD0
		public bool UsedInWebContentTypes
		{
			get
			{
				bool flag = false;
				if (!this.HasExternalDataSource)
				{
					if (this.m_cUsage < 0)
					{
						if (this.Fields != null && this.Fields.List == null && this.Fields.Web != null)
						{
							SPWeb web = this.Fields.Web;
							SPSite site = web.Site;
							SqlSession sqlSession = site.SqlSession;
							using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_IsFieldTemplateUsedInContentTypeTemplate(new Guid?(site.ID), new Guid?(this.Id)))
							{
								sqlSession.ExecuteNonQuery(spsqlCommand);
								this.m_cUsage = spsqlCommand.ReturnValue;
								goto IL_00A2;
							}
						}
						this.m_cUsage = 0;
					}
					IL_00A2:
					flag = this.m_cUsage > 0;
				}
				return flag;
			}
		}

		// Token: 0x1700367F RID: 13951
		// (get) Token: 0x0600B48C RID: 46220 RVA: 0x0048999C File Offset: 0x00487B9C
		[ClientCallable]
		public string Scope
		{
			get
			{
				return this.Fields.GetScope(this.m_Index);
			}
		}

		// Token: 0x17003680 RID: 13952
		// (get) Token: 0x0600B48D RID: 46221 RVA: 0x004899AF File Offset: 0x00487BAF
		internal bool HasExternalDataSource
		{
			get
			{
				return this.m_Fields.HasExternalDataSource;
			}
		}

		// Token: 0x17003681 RID: 13953
		// (get) Token: 0x0600B48E RID: 46222 RVA: 0x004899BC File Offset: 0x00487BBC
		internal IField CorrespondingEntityField
		{
			get
			{
				IField field = null;
				if (this.HasExternalDataSource && this.m_Index > 0 && this.m_Index < this.m_Fields.m_cfldViableSPFields)
				{
					int num = this.m_Fields.ViableSPFieldsIndex[this.m_Index];
					field = this.m_Fields.EntityFieldCollection[num];
				}
				return field;
			}
		}

		// Token: 0x17003682 RID: 13954
		// (get) Token: 0x0600B48F RID: 46223 RVA: 0x00489A15 File Offset: 0x00487C15
		// (set) Token: 0x0600B490 RID: 46224 RVA: 0x00489A1D File Offset: 0x00487C1D
		internal AssociationFieldInfo AssociationInfo
		{
			get
			{
				return this.m_associnfoForBusinessDataOnly;
			}
			set
			{
				this.m_associnfoForBusinessDataOnly = value;
			}
		}

		// Token: 0x17003683 RID: 13955
		// (get) Token: 0x0600B491 RID: 46225 RVA: 0x00489A26 File Offset: 0x00487C26
		internal bool HasJSonRenderer
		{
			get
			{
				if (this.hasJSonRenderer != null)
				{
					return this.hasJSonRenderer.Value;
				}
				this.hasJSonRenderer = new bool?(this.RenderFieldValueAsJson(null) != null);
				return this.hasJSonRenderer.Value;
			}
		}

		// Token: 0x0600B492 RID: 46226 RVA: 0x00489A64 File Offset: 0x00487C64
		public virtual string RenderFieldValueAsJson(object value)
		{
			return null;
		}

		// Token: 0x0600B493 RID: 46227 RVA: 0x00489A67 File Offset: 0x00487C67
		internal string JSonString(string data)
		{
			return "\"" + JsonWriter.EscapeJScriptString(data) + "\"";
		}

		// Token: 0x0600B494 RID: 46228 RVA: 0x00489A80 File Offset: 0x00487C80
		public virtual Dictionary<string, object> GetJsonClientFormFieldSchema(SPControlMode mode)
		{
			if (this.m_fieldSchema == null)
			{
				this.m_fieldSchema = new Dictionary<string, object>();
				this.m_fieldSchema["Id"] = this.Id;
				this.m_fieldSchema["Title"] = this.Title;
				if (!SPKillSwitch.IsActivated(SPField.s_gJsonInternalNameAndStaticNameKillSwitchId, "5/23/2017", "GetJsonInternalNameAndStaticNameKillSwitch"))
				{
					this.m_fieldSchema["InternalName"] = this.InternalName;
					this.m_fieldSchema["StaticName"] = this.StaticName;
				}
				this.m_fieldSchema["Hidden"] = this.Hidden;
				this.m_fieldSchema["IMEMode"] = this.IMEMode;
				this.m_fieldSchema["Name"] = this.InternalName;
				this.m_fieldSchema["Required"] = this.Required;
				this.m_fieldSchema["Direction"] = this.Direction;
				this.m_fieldSchema["FieldType"] = this.TypeAsString;
				this.m_fieldSchema["Description"] = this.Description;
				this.m_fieldSchema["ReadOnlyField"] = this.ReadOnlyField;
				this.m_fieldSchema["IsAutoHyperLink"] = this.Type == SPFieldType.Text && !this.ReadOnlyField && !this.Hidden;
				this.m_fieldSchema["Type"] = this.GetTypeOrBaseTypeIfTypeIsInvalid().ToString();
				this.m_fieldSchema["DefaultValue"] = this.DefaultValue;
				this.m_fieldSchema["DefaultValueTyped"] = this.DefaultValueTyped;
			}
			return this.m_fieldSchema;
		}

		// Token: 0x17003684 RID: 13956
		// (get) Token: 0x0600B495 RID: 46229 RVA: 0x00489C59 File Offset: 0x00487E59
		// (set) Token: 0x0600B496 RID: 46230 RVA: 0x00489C8C File Offset: 0x00487E8C
		[ClientCallable]
		public virtual string JSLink
		{
			get
			{
				if (string.IsNullOrEmpty(this.m_jsLink) && !this.HasExternalDataSource)
				{
					this.m_jsLink = this.GetFieldAttributeValueFromSA("JSLink", 37);
				}
				return this.m_jsLink;
			}
			set
			{
				if (SPWebPartManager.CanUserScript(this.Web))
				{
					this.SetFieldAttributeValue("JSLink", value);
					return;
				}
				ULS.SendTraceTag(9200710U, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.Monitorable, "Failed to Set SPfield.JSLink for Field {0} in List{1} at Web {2}", new object[]
				{
					this.Title,
					this.ParentList.Title,
					this.ParentList.ParentWeb.Url
				});
			}
		}

		// Token: 0x17003685 RID: 13957
		// (get) Token: 0x0600B497 RID: 46231 RVA: 0x00489CFC File Offset: 0x00487EFC
		// (set) Token: 0x0600B498 RID: 46232 RVA: 0x00489E3C File Offset: 0x0048803C
		[ClientCallable(IsBeta = true)]
		public virtual Guid ClientSideComponentId
		{
			get
			{
				Guid guid;
				try
				{
					if (this.HasExternalDataSource)
					{
						guid = Guid.Empty;
					}
					else
					{
						if (this.m_clientSideComponentId == null)
						{
							this.m_clientSideComponentId = new Guid?(Guid.Empty);
							string fieldAttributeValueFromSA = this.GetFieldAttributeValueFromSA("ClientSideComponentId", 44);
							if (!string.IsNullOrWhiteSpace(fieldAttributeValueFromSA))
							{
								Guid empty = Guid.Empty;
								if (Guid.TryParse(fieldAttributeValueFromSA, out empty))
								{
									this.m_clientSideComponentId = new Guid?(empty);
								}
								else
								{
									ULS.SendTraceTag(20834141U, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.Monitorable, "Failed to Get SPfield.ClientSideComponentId for Field {0} in List{1} at Web {2}, property string value '{3}'is null, or can not be converted to Guid", new object[]
									{
										this.Title,
										this.ParentList.Title,
										this.ParentList.ParentWeb.Url,
										fieldAttributeValueFromSA
									});
								}
							}
						}
						guid = this.m_clientSideComponentId.Value;
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(20834142U, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.Monitorable, "Failed to Get SPfield.ClientSideComponentId for Field {0} in List{1} at Web {2}, exception: {3}", new object[]
					{
						this.Title,
						this.ParentList.Title,
						this.ParentList.ParentWeb.Url,
						ex
					});
					guid = Guid.Empty;
				}
				return guid;
			}
			set
			{
				if (this.HasExternalDataSource)
				{
					if (value != Guid.Empty)
					{
						SPExternalList.ThrowNotSupportedValueForSetter("ClientSideComponentId", value, base.GetType());
						return;
					}
				}
				else
				{
					this.m_clientSideComponentId = null;
					this.SetFieldAttributeValue("ClientSideComponentId", value.ToString());
				}
			}
		}

		// Token: 0x17003686 RID: 13958
		// (get) Token: 0x0600B499 RID: 46233 RVA: 0x00489E9A File Offset: 0x0048809A
		// (set) Token: 0x0600B49A RID: 46234 RVA: 0x00489EB7 File Offset: 0x004880B7
		[ClientCallable(IsBeta = true)]
		public virtual string ClientSideComponentProperties
		{
			get
			{
				if (this.HasExternalDataSource)
				{
					return "";
				}
				return this.GetFieldAttributeValueFromSA("ClientSideComponentProperties", 46);
			}
			set
			{
				if (this.HasExternalDataSource)
				{
					if (!string.IsNullOrEmpty(value))
					{
						SPExternalList.ThrowNotSupportedValueForSetter("ClientSideComponentProperties", value, base.GetType());
						return;
					}
				}
				else
				{
					this.SetFieldAttributeValue("ClientSideComponentProperties", value);
				}
			}
		}

		// Token: 0x17003687 RID: 13959
		// (get) Token: 0x0600B49B RID: 46235 RVA: 0x00489EE8 File Offset: 0x004880E8
		// (set) Token: 0x0600B49C RID: 46236 RVA: 0x00489F05 File Offset: 0x00488105
		[ClientCallable(IsBeta = true)]
		public virtual string CustomFormatter
		{
			get
			{
				if (this.HasExternalDataSource)
				{
					return string.Empty;
				}
				return this.GetFieldAttributeValueFromSA("CustomFormatter", 48);
			}
			set
			{
				if (this.HasExternalDataSource)
				{
					if (!string.IsNullOrEmpty(value))
					{
						SPExternalList.ThrowNotSupportedValueForSetter("CustomFormatter", value, base.GetType());
						return;
					}
				}
				else
				{
					this.SetFieldAttributeValue("CustomFormatter", value);
				}
			}
		}

		// Token: 0x17003688 RID: 13960
		// (get) Token: 0x0600B49D RID: 46237 RVA: 0x00489F36 File Offset: 0x00488136
		// (set) Token: 0x0600B49E RID: 46238 RVA: 0x00489F68 File Offset: 0x00488168
		[ClientCallable(IsBeta = true)]
		public virtual bool PinnedToFiltersPane
		{
			get
			{
				return !SPKillSwitch.IsActivated(SPField.s_gPinnedToFiltersPaneKillswitch, "2/3/2017", "PinnedToFiltersPaneKillswitch") && !this.HasExternalDataSource && this.GetFieldBoolValue("PinnedToFiltersPane", 45);
			}
			set
			{
				if (!SPKillSwitch.IsActivated(SPField.s_gPinnedToFiltersPaneKillswitch, "12/13/2016", "PinnedToFiltersPaneKillswitch"))
				{
					if (this.HasExternalDataSource)
					{
						SPExternalList.ThrowNotSupportedValueForSetter("PinnedToFiltersPane", value, base.GetType());
					}
					this.SetFieldBoolValue("PinnedToFiltersPane", value);
				}
			}
		}

		// Token: 0x17003689 RID: 13961
		// (get) Token: 0x0600B49F RID: 46239 RVA: 0x00489FB8 File Offset: 0x004881B8
		// (set) Token: 0x0600B4A0 RID: 46240 RVA: 0x0048A020 File Offset: 0x00488220
		[ClientCallable(IsBeta = true)]
		public virtual SPField.ShowInFiltersPaneStatus ShowInFiltersPane
		{
			get
			{
				if (!SPKillSwitch.IsActivated(SPField.s_gShowInFiltersPaneKillswitch, "3/20/2016", "ShowInFiltersPaneKillswitch") && !this.HasExternalDataSource)
				{
					string fieldAttributeValueFromSA = this.GetFieldAttributeValueFromSA("ShowInFiltersPane", 47);
					try
					{
						return (SPField.ShowInFiltersPaneStatus)Enum.Parse(typeof(SPField.ShowInFiltersPaneStatus), fieldAttributeValueFromSA);
					}
					catch (ArgumentException)
					{
					}
					return SPField.ShowInFiltersPaneStatus.Auto;
				}
				return SPField.ShowInFiltersPaneStatus.Auto;
			}
			set
			{
				if (!SPKillSwitch.IsActivated(SPField.s_gShowInFiltersPaneKillswitch, "3/20/2016", "ShowInFiltersPaneKillswitch") && !this.HasExternalDataSource)
				{
					this.SetFieldAttributeValue("ShowInFiltersPane", Enum.GetName(typeof(SPField.ShowInFiltersPaneStatus), value));
				}
			}
		}

		// Token: 0x1700368A RID: 13962
		// (get) Token: 0x0600B4A1 RID: 46241 RVA: 0x0048A06C File Offset: 0x0048826C
		internal virtual bool HasClientFieldTemplate
		{
			get
			{
				return !string.IsNullOrEmpty(this.JSLink);
			}
		}

		// Token: 0x1700368B RID: 13963
		// (get) Token: 0x0600B4A2 RID: 46242 RVA: 0x0048A07C File Offset: 0x0048827C
		internal virtual bool IsMultiValued
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700368C RID: 13964
		// (get) Token: 0x0600B4A3 RID: 46243 RVA: 0x0048A07F File Offset: 0x0048827F
		// (set) Token: 0x0600B4A4 RID: 46244 RVA: 0x0048A087 File Offset: 0x00488287
		internal bool IsInstalledProperly
		{
			get
			{
				return this.m_bInstalledProperly;
			}
			set
			{
				this.m_bInstalledProperly = value;
			}
		}

		// Token: 0x0600B4A5 RID: 46245 RVA: 0x0048A090 File Offset: 0x00488290
		private void InitInternalName()
		{
			if (!this.HasExternalDataSource)
			{
				this.m_strInterName = (string)this.FieldsSA[0, this.m_Index];
				return;
			}
			if (this.m_Index == 0)
			{
				this.m_strInterName = "BdcIdentity";
				return;
			}
			this.m_strInterName = SPExternalList.ComputeSPFieldNameFromBdcFieldName(this.Web, this.CorrespondingEntityField.Name);
		}

		// Token: 0x0600B4A6 RID: 46246 RVA: 0x0048A0F3 File Offset: 0x004882F3
		protected internal virtual bool HasValue(object value)
		{
			return value != DBNull.Value && value != null;
		}

		// Token: 0x0600B4A7 RID: 46247 RVA: 0x0048A103 File Offset: 0x00488303
		public virtual string GetFieldValueAsText(object value)
		{
			if (value == null)
			{
				return string.Empty;
			}
			return value.ToString();
		}

		// Token: 0x0600B4A8 RID: 46248 RVA: 0x0048A114 File Offset: 0x00488314
		public virtual string GetFieldValueAsHtml(object value)
		{
			return SPHttpUtility.HtmlEncode(this.GetFieldValueAsText(value));
		}

		// Token: 0x0600B4A9 RID: 46249 RVA: 0x0048A122 File Offset: 0x00488322
		public virtual string GetFieldValueForEdit(object value)
		{
			return this.GetFieldValueAsText(value);
		}

		// Token: 0x0600B4AA RID: 46250 RVA: 0x0048A12C File Offset: 0x0048832C
		public virtual object GetFieldValueForClientRender(SPItem item, SPControlMode mode)
		{
			if (item == null || mode == SPControlMode.Invalid)
			{
				return string.Empty;
			}
			if (mode == SPControlMode.Display)
			{
				return this.GetFieldValueAsText(item[this.InternalName]);
			}
			if (mode == SPControlMode.Edit)
			{
				return this.GetFieldValueForEdit(item[this.InternalName]);
			}
			return this.GetFieldValueForEdit(this.DefaultValueTyped);
		}

		// Token: 0x0600B4AB RID: 46251 RVA: 0x0048A17F File Offset: 0x0048837F
		public virtual string GetValidatedString(object value)
		{
			if (value == null)
			{
				return null;
			}
			return value.ToString();
		}

		// Token: 0x0600B4AC RID: 46252 RVA: 0x0048A18C File Offset: 0x0048838C
		public virtual object GetFieldValue(string value)
		{
			return value;
		}

		// Token: 0x0600B4AD RID: 46253 RVA: 0x0048A18F File Offset: 0x0048838F
		internal virtual void CheckRequiredValue(string value)
		{
			if (string.IsNullOrEmpty(value) && this.Required)
			{
				throw new SPFieldValidationException(SPResource.GetString("MissingRequiredField", new object[0]));
			}
		}

		// Token: 0x0600B4AE RID: 46254 RVA: 0x0048A1B7 File Offset: 0x004883B7
		public virtual void ParseAndSetValue(SPListItem item, string value)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			item[this.InternalName] = this.ParseValue(item, value);
		}

		// Token: 0x0600B4AF RID: 46255 RVA: 0x0048A1DB File Offset: 0x004883DB
		public virtual object ParseValue(SPListItem item, string value)
		{
			this.CheckRequiredValue(value);
			if (string.IsNullOrEmpty(value))
			{
				return null;
			}
			return value;
		}

		// Token: 0x0600B4B0 RID: 46256 RVA: 0x0048A1EF File Offset: 0x004883EF
		[ClientCallable(Name = "ValidateSetValue")]
		public void ValidateParseAndSetValue([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPListItem item, string value)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			item[this.InternalName] = this.ValidateAndParseValue(item, value);
		}

		// Token: 0x0600B4B1 RID: 46257 RVA: 0x0048A213 File Offset: 0x00488413
		public virtual object ValidateAndParseValue(SPListItem item, string value)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			this.CheckRequiredValue(value);
			return this.ParseValue(item, value);
		}

		// Token: 0x0600B4B2 RID: 46258 RVA: 0x0048A234 File Offset: 0x00488434
		public virtual string GetProperty(string propertyName)
		{
			if (string.IsNullOrEmpty(propertyName))
			{
				throw new ArgumentNullException();
			}
			string text = null;
			switch (propertyName)
			{
			case "Type":
				return this.TypeAsString;
			case "InternalName":
				return this.InternalName;
			case "Title":
				return this.Title;
			case "Description":
				return this.Description;
			case "DefaultFormula":
				return this.DefaultFormula;
			case "DefaultValue":
				return this.DefaultValue;
			}
			if (!this.HasExternalDataSource)
			{
				text = this.GetFieldAttributeValue(propertyName);
			}
			return text;
		}

		// Token: 0x0600B4B3 RID: 46259 RVA: 0x0048A32F File Offset: 0x0048852F
		public object GetCustomProperty(string propertyName)
		{
			if (string.IsNullOrEmpty(propertyName))
			{
				throw new ArgumentNullException();
			}
			if (this.CustomProperties == null)
			{
				return null;
			}
			return this.CustomProperties[propertyName];
		}

		// Token: 0x0600B4B4 RID: 46260 RVA: 0x0048A355 File Offset: 0x00488555
		public void SetCustomProperty(string propertyName, object propertyValue)
		{
			if (string.IsNullOrEmpty(propertyName))
			{
				throw new ArgumentNullException();
			}
			if (this.CustomProperties == null)
			{
				return;
			}
			this.CustomProperties[propertyName] = propertyValue;
			this.m_customizationIsDirty = true;
			this.m_customizationIsSet = false;
		}

		// Token: 0x0600B4B5 RID: 46261 RVA: 0x0048A389 File Offset: 0x00488589
		public virtual void OnAdded(SPAddFieldOptions op)
		{
		}

		// Token: 0x0600B4B6 RID: 46262 RVA: 0x0048A38B File Offset: 0x0048858B
		public virtual void OnAddingToContentType(SPContentType contentType)
		{
		}

		// Token: 0x0600B4B7 RID: 46263 RVA: 0x0048A38D File Offset: 0x0048858D
		public virtual void OnDeletingFromContentType(SPContentType contentType)
		{
		}

		// Token: 0x0600B4B8 RID: 46264 RVA: 0x0048A38F File Offset: 0x0048858F
		public virtual void OnUpdated()
		{
		}

		// Token: 0x0600B4B9 RID: 46265 RVA: 0x0048A391 File Offset: 0x00488591
		public virtual void OnDeleting()
		{
		}

		// Token: 0x0600B4BA RID: 46266 RVA: 0x0048A393 File Offset: 0x00488593
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override string ToString()
		{
			return this.Title;
		}

		// Token: 0x0600B4BB RID: 46267 RVA: 0x0048A39C File Offset: 0x0048859C
		[ClientCallableExceptionConstraint(FixedId = "3", ErrorCode = -2130246236, Condition = "Trying to change the type of a field which does not allow duplicate values.", ErrorType = typeof(SPException))]
		[ClientCallableExceptionConstraint(FixedId = "2", ErrorCode = -2130246238, Condition = "Tying to un-index a field which does not allow duplicate values.", ErrorType = typeof(SPException))]
		[ClientCallable(Name = "UpdateAndPushChanges", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
		[ClientCallableExceptionConstraint(FixedId = "6", ErrorCode = -2130246331, Condition = "Trying to change the type of a field which is also changing to be indexed or which is already indexed.", ErrorType = typeof(SPException))]
		public void Update(bool pushChangesToLists)
		{
			bool pushChangesToLists2 = this.PushChangesToLists;
			this.PushChangesToLists = pushChangesToLists;
			this.Update();
			this.PushChangesToLists = pushChangesToLists2;
		}

		// Token: 0x0600B4BC RID: 46268 RVA: 0x0048A3C4 File Offset: 0x004885C4
		[ClientCallableExceptionConstraint(FixedId = "3", ErrorCode = -2130246236, Condition = "Trying to change the type of a field which does not allow duplicate values.", ErrorType = typeof(SPException))]
		[ClientCallableExceptionConstraint(FixedId = "2", ErrorCode = -2130246238, Condition = "Tying to un-index a field which does not allow duplicate values.", ErrorType = typeof(SPException))]
		[ClientCallableExceptionConstraint(FixedId = "6", ErrorCode = -2130246331, Condition = "Trying to change the type of a field which is also changing to be indexed or which is already indexed.", ErrorType = typeof(SPException))]
		[ClientCallable]
		public virtual void Update()
		{
			if (this.m_titleResource != null)
			{
				this.m_titleResource.UpdateInternal();
			}
			if (this.m_descriptionResource != null)
			{
				this.m_descriptionResource.UpdateInternal();
			}
			this.UpdateCore(false);
			if (this.PushChangesToLists)
			{
				this.TryUpdateChangesToDownLists();
			}
		}

		// Token: 0x0600B4BD RID: 46269 RVA: 0x0048A404 File Offset: 0x00488604
		internal void TryUpdateChangesToDownLists()
		{
			try
			{
				object obj = this.Web.Site.WebApplication.Properties["EnableFieldUpdateToDownLists"];
				if (obj == null || obj.GetType() != typeof(bool) || !(bool)obj)
				{
					return;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(527820868U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failed to get web application properties 'EnableFieldUpdateToDownLists': {0}", new object[] { ex.ToString() });
				return;
			}
			ICollection<SPFieldTemplateUsage> collection = this.ListsFieldUsedIn();
			foreach (SPFieldTemplateUsage spfieldTemplateUsage in collection)
			{
				try
				{
					SPList splist = this.Web.Lists[spfieldTemplateUsage.ListID];
					if (splist != null)
					{
						SPField fieldByInternalName = splist.Fields.GetFieldByInternalName(this.InternalName);
						fieldByInternalName.Title = this.Title;
						fieldByInternalName.Update();
					}
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(527820867U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failed to update field {0} to down fields: {1}", new object[]
					{
						this.InternalName,
						ex2.ToString()
					});
				}
			}
		}

		// Token: 0x0600B4BE RID: 46270 RVA: 0x0048A568 File Offset: 0x00488768
		internal void UpdateCore(bool bToggleSealed)
		{
			try
			{
				if (this.Fields.ReadOnly)
				{
					throw new SPException(SPResource.GetString("NotAvailOnDetachedField", new object[0]));
				}
				this.SetVersion(this.Version + 1);
				if (!bToggleSealed)
				{
					if (this.m_customizationIsDirty)
					{
						this.Customization = this.CustomProperties.Xml;
					}
					if (this.Fields.List != null)
					{
						SPSecurity.SetListInHttpContext(HttpContext.Current, this.Fields.List.InternalName);
						if (this.InternalName == "ContentType" && this.Indexed)
						{
							this.Indexed = false;
							SPField field = this.Fields.GetField("ContentTypeId");
							if (field != null && !field.Indexed)
							{
								field.Indexed = true;
								field.Update();
							}
						}
						SPWeb web = this.Fields.Web;
						web.Request.UpdateField(web.Url, this.Fields.List.InternalName, this.Node.OuterXml);
					}
					else
					{
						this.UpdateInWeb(bToggleSealed);
					}
				}
				else if (this.Fields.List != null)
				{
					SPWeb web2 = this.Fields.Web;
					web2.Request.SealField(web2.Url, this.Fields.List.InternalName, this.Node.OuterXml);
				}
				else
				{
					this.UpdateInWeb(bToggleSealed);
				}
				this.Fields.SetFieldsStateAsDirty();
				this.m_node = null;
				this.OnUpdated();
			}
			catch (Exception ex)
			{
				SPWeb web3 = this.Web;
				string text = ((web3 == null) ? web3.Url : "(unknown)");
				ULS.SendTraceTag(3286544U, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.Medium, "Exception ({0}) trying to Update SPField with Id={1}, Name={2}, WebUrl={3}", new object[]
				{
					ex.ToString(),
					this.m_Id.ToString(),
					this.InternalName ?? "(unknown)",
					text
				});
				throw;
			}
		}

		// Token: 0x0600B4BF RID: 46271 RVA: 0x0048A778 File Offset: 0x00488978
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public ICollection<SPFieldTemplateUsage> ListsFieldUsedIn()
		{
			List<SPFieldTemplateUsage> list = new List<SPFieldTemplateUsage>();
			SqlDataReader sqlDataReader;
			using (this.GetSqlDataForPushdown(out sqlDataReader))
			{
				using (sqlDataReader)
				{
					if (sqlDataReader != null)
					{
						while (sqlDataReader.Read())
						{
							list.Add(new SPFieldTemplateUsage
							{
								WebID = (Guid)sqlDataReader[0],
								ListID = (Guid)sqlDataReader[1]
							});
						}
						sqlDataReader.Close();
					}
				}
			}
			return list;
		}

		// Token: 0x0600B4C0 RID: 46272 RVA: 0x0048A814 File Offset: 0x00488A14
		[ClientCallableMethod(Name = "DeleteObject", RemoveThisObjectFromParentCollection = true)]
		[ClientCallableExceptionConstraint(FixedId = "3", ErrorType = typeof(InvalidOperationException), Condition = "The field cannot be deleted because it does not allow deletion.")]
		public void Delete()
		{
			this.Fields.Delete(this.InternalName);
		}

		// Token: 0x0600B4C1 RID: 46273 RVA: 0x0048A828 File Offset: 0x00488A28
		internal static SPFieldType GetFieldType(string strType)
		{
			if (SPField.s_dictType == null)
			{
				Hashtable hashtable = new Hashtable();
				Array values = Enum.GetValues(typeof(SPFieldType));
				foreach (object obj in values)
				{
					SPFieldType spfieldType = (SPFieldType)obj;
					hashtable[Enum.GetName(typeof(SPFieldType), spfieldType)] = spfieldType;
				}
				hashtable["LookupMulti"] = hashtable["Lookup"];
				hashtable["UserMulti"] = hashtable["User"];
				Interlocked.CompareExchange<Hashtable>(ref SPField.s_dictType, hashtable, null);
			}
			if (SPField.s_dictType == null)
			{
				ULS.SendTraceTag(2221014U, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.High, "Cannot find the FieldType", new object[] { strType });
				return SPFieldType.Invalid;
			}
			object obj2 = SPField.s_dictType[strType];
			if (obj2 != null)
			{
				return (SPFieldType)obj2;
			}
			return SPFieldType.Invalid;
		}

		// Token: 0x0600B4C2 RID: 46274 RVA: 0x0048A93C File Offset: 0x00488B3C
		internal static string SqlBinaryFromGuid(Guid id)
		{
			byte[] array = id.ToByteArray();
			StringBuilder stringBuilder = new StringBuilder(34);
			stringBuilder.Append("0x");
			foreach (byte b in array)
			{
				stringBuilder.AppendFormat("{0:x2}", b);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600B4C3 RID: 46275 RVA: 0x0048A98F File Offset: 0x00488B8F
		internal void SetHidden(bool value)
		{
			this.SetFieldBoolValue("Hidden", value);
		}

		// Token: 0x0600B4C4 RID: 46276 RVA: 0x0048A9A0 File Offset: 0x00488BA0
		internal string GetFieldAttributeValueNotNull(string attrName)
		{
			string namedStringItem = SPGlobal.GetNamedStringItem(this.Node, attrName);
			if (namedStringItem == null)
			{
				return string.Empty;
			}
			return namedStringItem;
		}

		// Token: 0x0600B4C5 RID: 46277 RVA: 0x0048A9C4 File Offset: 0x00488BC4
		private string GetFieldAttributeValueFromSA(string attrName, int columnNumberInSA)
		{
			if (!this.HasExternalDataSource)
			{
				return (string)this.FieldsSA[columnNumberInSA, this.m_Index];
			}
			if (this.m_node == null)
			{
				return string.Empty;
			}
			return SPGlobal.GetNamedStringItem(this.Node, attrName);
		}

		// Token: 0x0600B4C6 RID: 46278 RVA: 0x0048AA00 File Offset: 0x00488C00
		internal string GetFieldAttributeValue(string attrName, int columnNumberInSA)
		{
			if (this.m_node == null)
			{
				if (this.HasExternalDataSource)
				{
					SPExternalList.ThrowNotSupportedExceptionForMethod("GetFieldAttributeValue", base.GetType());
				}
				return (string)this.FieldsSA[columnNumberInSA, this.m_Index];
			}
			return SPGlobal.GetNamedStringItem(this.Node, attrName);
		}

		// Token: 0x0600B4C7 RID: 46279 RVA: 0x0048AA53 File Offset: 0x00488C53
		internal string GetFieldAttributeValue(string attrName)
		{
			if (this.HasExternalDataSource)
			{
				SPExternalList.ThrowNotSupportedExceptionForMethod("GetFieldAttributeValue", base.GetType());
			}
			return SPGlobal.GetNamedStringItem(this.Node, attrName);
		}

		// Token: 0x0600B4C8 RID: 46280 RVA: 0x0048AA7C File Offset: 0x00488C7C
		internal string SetFieldAttributeValue(string attrName, string attrValue)
		{
			if (this.Node == null)
			{
				string @string = SPResource.GetString("FieldCannotBeUpdated", new object[] { this.Title });
				throw new SPException(@string);
			}
			return SPGlobal.SetNamedStringItem(this.Node.OwnerDocument, this.Node, attrName, attrValue);
		}

		// Token: 0x0600B4C9 RID: 46281 RVA: 0x0048AACC File Offset: 0x00488CCC
		private static bool GUIDHasListItemMenu(Guid FieldId)
		{
			return FieldId == SPBuiltInFieldId.URLwMenu || FieldId == SPBuiltInFieldId.LinkTitle || FieldId == SPBuiltInFieldId.LinkFilename || FieldId == SPBuiltInFieldId.LinkDiscussionTitle;
		}

		// Token: 0x0600B4CA RID: 46282 RVA: 0x0048AB02 File Offset: 0x00488D02
		internal bool RemoveFieldAttributeValue(string attrName)
		{
			return this.Node.Attributes.RemoveNamedItem(attrName) != null;
		}

		// Token: 0x0600B4CB RID: 46283 RVA: 0x0048AB1C File Offset: 0x00488D1C
		internal static bool GetBoolValueFromString(string val, int LCID)
		{
			if (!string.IsNullOrEmpty(val) && (val.Equals("$Resources:core,True_Unless_Jpn") || val.Equals("$Resources:core,True_Unless_Jpn;")))
			{
				return CultureInfo.CurrentUICulture.LCID != 1041;
			}
			return !string.IsNullOrEmpty(val) && (string.Equals(val, "TRUE", StringComparison.OrdinalIgnoreCase) || SPUtility.GetLocalizedString(val, "core", (uint)LCID) == "TRUE" || val == "-1" || val == "1");
		}

		// Token: 0x0600B4CC RID: 46284 RVA: 0x0048ABAC File Offset: 0x00488DAC
		internal bool GetFieldBoolValue(string attrName, int columnNumberInSA)
		{
			if (this.m_node == null)
			{
				string text = (string)this.FieldsSA[columnNumberInSA, this.m_Index];
				return SPField.GetBoolValueFromString(text, this.Fields.Web.UICulture.LCID);
			}
			return SPGlobal.GetNamedBoolItem(this.Node, attrName);
		}

		// Token: 0x0600B4CD RID: 46285 RVA: 0x0048AC01 File Offset: 0x00488E01
		internal bool GetFieldBoolValue(string attrName)
		{
			return SPGlobal.GetNamedBoolItem(this.Node, attrName);
		}

		// Token: 0x0600B4CE RID: 46286 RVA: 0x0048AC0F File Offset: 0x00488E0F
		internal bool SetFieldBoolValue(string attrName, bool attrValue)
		{
			return SPGlobal.SetNamedBoolItem(this.Node.OwnerDocument, this.Node, attrName, attrValue);
		}

		// Token: 0x0600B4CF RID: 46287 RVA: 0x0048AC29 File Offset: 0x00488E29
		internal bool GetFieldIntValue(string attrName, out int outInt)
		{
			return SPGlobal.GetNamedIntItem(this.Node, attrName, out outInt);
		}

		// Token: 0x0600B4D0 RID: 46288 RVA: 0x0048AC38 File Offset: 0x00488E38
		internal int SetFieldIntValue(string attrName, int attrValue)
		{
			return SPGlobal.SetNamedIntItem(this.Node.OwnerDocument, this.Node, attrName, attrValue);
		}

		// Token: 0x0600B4D1 RID: 46289 RVA: 0x0048AC54 File Offset: 0x00488E54
		internal XmlNode GetNodeFromXmlDom(string nodeName)
		{
			XmlNodeList childNodes = this.Node.ChildNodes;
			for (int i = 0; i < childNodes.Count; i++)
			{
				if (childNodes.Item(i).Name == nodeName)
				{
					return childNodes.Item(i);
				}
			}
			return null;
		}

		// Token: 0x0600B4D2 RID: 46290 RVA: 0x0048AC9C File Offset: 0x00488E9C
		internal string SetInnerXmlForNode(string nodeName, string xml)
		{
			XmlNode xmlNode = this.GetNodeFromXmlDom(nodeName);
			if (xml != null)
			{
				if (xmlNode == null)
				{
					xmlNode = this.Node.OwnerDocument.CreateElement(nodeName);
					this.Node.AppendChild(xmlNode);
				}
				xmlNode.InnerXml = xml;
				return xml;
			}
			if (xmlNode != null)
			{
				xmlNode.ParentNode.RemoveChild(xmlNode);
			}
			return null;
		}

		// Token: 0x0600B4D3 RID: 46291 RVA: 0x0048ACF0 File Offset: 0x00488EF0
		internal void SetVersion(int value)
		{
			this.SetFieldIntValue("Version", value);
		}

		// Token: 0x0600B4D4 RID: 46292 RVA: 0x0048AD00 File Offset: 0x00488F00
		private XmlNode GetNodeInFieldSchema(string nodeName)
		{
			XmlNodeList childNodes = this.Node.ChildNodes;
			for (int i = 0; i < childNodes.Count; i++)
			{
				XmlNode xmlNode = childNodes.Item(i);
				if (xmlNode.Name == nodeName)
				{
					return xmlNode;
				}
			}
			return null;
		}

		// Token: 0x0600B4D5 RID: 46293 RVA: 0x0048AD44 File Offset: 0x00488F44
		private void UpdateInWeb(bool bToggleSealed)
		{
			SPFieldCalculated spfieldCalculated = this as SPFieldCalculated;
			if (spfieldCalculated != null)
			{
				List<Guid> list = new List<Guid>();
				List<string> list2 = new List<string>();
				if (spfieldCalculated.Formula != null)
				{
					SPField.ParseFormula(this.Fields.Web, spfieldCalculated.Formula, list, list2);
				}
				this.UpdateSchemaXmlInWeb(this.Node.OuterXml, bToggleSealed, false, false, spfieldCalculated.Formula, list2, list);
				return;
			}
			string namedStringItem = SPGlobal.GetNamedStringItem(this.Node, "RelationshipDeleteBehavior");
			if (!string.IsNullOrEmpty(namedStringItem) && string.Compare(namedStringItem, "None", true, CultureInfo.InvariantCulture) != 0)
			{
				throw new SPException(SPResource.GetString("LookupRelationshipsSiteColumnsCannotHaveRI", new object[0]));
			}
			string namedStringItem2 = SPGlobal.GetNamedStringItem(this.Node, "EnforceUniqueValues");
			if (!string.IsNullOrEmpty(namedStringItem2) && string.Compare(namedStringItem2, "true", true, CultureInfo.InvariantCulture) == 0)
			{
				Guid guid = new Guid(SPGlobal.GetNamedStringItem(this.Node, "ID"));
				if (SPUtility.IsBuiltInFieldDisallowingUniqueness(guid))
				{
					throw new SPException(SPResource.GetString("EnforceUniqueValuesDisallowedOnBuiltInFieldId", new object[0]));
				}
			}
			if (this.IsLookupStorageMetricsList)
			{
				string text = this.InternalName;
				if (string.IsNullOrEmpty(text))
				{
					text = this.Id.ToString("B");
				}
				ULS.SendTraceTag(19019394U, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.Medium, "Update will customize StorageMetrics field. Field: '{0}'", new object[] { text });
			}
			this.UpdateSchemaXmlInWeb(this.Node.OuterXml, bToggleSealed, false, false, string.Empty, null, null);
		}

		// Token: 0x0600B4D6 RID: 46294 RVA: 0x0048AEBC File Offset: 0x004890BC
		public void RevertCustomizations()
		{
			if (!SPBuiltInFieldId.Contains(this.Id))
			{
				throw new SPException(SPResource.GetString("AccessDenied", new object[0]));
			}
			if (this.Fields.List != null || this.Fields.FromContentType)
			{
				throw new SPException(SPResource.GetString("AccessDenied", new object[0]));
			}
			this.UpdateSchemaXmlInWeb(null, false, false, true, string.Empty, null, null);
			this.Fields.SetFieldsStateAsDirty();
		}

		// Token: 0x0600B4D7 RID: 46295 RVA: 0x0048AF38 File Offset: 0x00489138
		private void UpdateSchemaXmlInWeb(string strXml, bool bToggleSealed, bool bRichText, bool bRevertCustomization, string strFmla, List<string> fldTitles, List<Guid> fids)
		{
			SPWeb web = this.Fields.Web;
			web.CheckAccessContentTypesPermission(true);
			SPSite site = web.Site;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_UpdateContentTypeInScope(new Guid?(site.ID), new byte?(0), web.StoreRelativeUrl, this.Id.ToByteArray(), (strXml == null) ? string.Empty : strXml, bRevertCustomization ? null : new int?(this.Version - 1), (this.m_featureId != Guid.Empty) ? new Guid?(this.m_featureId) : null, (this.m_solutionId != Guid.Empty) ? new Guid?(this.m_solutionId) : null, new bool?(false)))
			{
				site.SqlSession.ExecuteNonQuery(spsqlCommand);
				int returnValue = spsqlCommand.ReturnValue;
				if (returnValue == 1150)
				{
					this.SetVersion(this.Version - 1);
					ULS.SendTraceTag(3441430U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPField::UpdateSchemaXmlInWeb() site.SqlSession.ExecuteNonQuery({0}) returned an error ({1}).", new object[] { spsqlCommand.CommandText, returnValue });
					throw new SPException(SPResource.GetString("UpdatedConcurrencyException", new object[0]));
				}
				ULS.SendTraceTag(3441431U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPField::UpdateSchemaXmlInWeb() site.SqlSession.ExecuteNonQuery({0}) successfully executed.", new object[] { spsqlCommand.CommandText });
			}
			if (this.PushChangesToLists)
			{
				ULS.SendTraceTag(3441432U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPField::UpdateSchemaXmlInWeb() Pushing field schema updates to all lists in the web.");
				bool flag = fldTitles != null && fldTitles.Count > 0;
				string text = web.ServerRelativeUrl;
				if (!text.EndsWith("/", StringComparison.Ordinal))
				{
					text += "/";
				}
				StringBuilder stringBuilder = new StringBuilder();
				SqlDataReader sqlDataReader;
				using (this.GetSqlDataForPushdown(out sqlDataReader))
				{
					using (sqlDataReader)
					{
						bool flag2 = !bToggleSealed && SPLocalizationCollection.HasLocalizations(strXml);
						if (sqlDataReader != null)
						{
							HybridDictionary hybridDictionary = new HybridDictionary();
							HybridDictionary hybridDictionary2 = null;
							HybridDictionary hybridDictionary3 = null;
							Guid guid = Guid.Empty;
							Guid guid2 = Guid.Empty;
							while (sqlDataReader.Read())
							{
								Guid guid3 = (Guid)sqlDataReader[0];
								Guid guid4 = (Guid)sqlDataReader[1];
								if (guid2 != guid4)
								{
									hybridDictionary3 = new HybridDictionary();
								}
								hybridDictionary3[this.Id] = true;
								if (guid != guid3)
								{
									hybridDictionary2 = new HybridDictionary();
								}
								hybridDictionary2[guid4] = hybridDictionary3;
								guid2 = guid4;
								hybridDictionary[guid3] = hybridDictionary2;
								guid = guid3;
							}
							sqlDataReader.Close();
							using (IEnumerator enumerator = hybridDictionary.Keys.GetEnumerator())
							{
								while (enumerator.MoveNext())
								{
									object obj = enumerator.Current;
									Guid guid5 = (Guid)obj;
									SPWeb spweb = this.Fields.Web.Site.OpenWeb(guid5);
									string text2 = spweb.ServerRelativeUrl;
									if (!text2.EndsWith("/", StringComparison.Ordinal))
									{
										text2 += "/";
									}
									string text3 = strXml;
									if (text == "/" || text2.StartsWith(text, StringComparison.OrdinalIgnoreCase))
									{
										if (flag2)
										{
											SPLocalizationCollection fieldLocalizations = spweb.GetFieldLocalizations(spweb.LanguageCulture);
											fieldLocalizations.Localize(strXml, out text3);
										}
										hybridDictionary2 = hybridDictionary[guid5] as HybridDictionary;
										foreach (object obj2 in hybridDictionary2.Keys)
										{
											Guid guid6 = (Guid)obj2;
											try
											{
												SPList splist = spweb.Lists[guid6];
												if (!splist.HasExternalDataSource)
												{
													hybridDictionary3 = hybridDictionary2[guid6] as HybridDictionary;
													SPFieldCollection fields = splist.Fields;
													foreach (object obj3 in hybridDictionary3.Keys)
													{
														Guid guid7 = (Guid)obj3;
														try
														{
															SPField spfield = fields[guid7];
															bool indexed = spfield.Indexed;
															if (bToggleSealed)
															{
																spfield.Sealed = this.Sealed;
															}
															else if (splist.BaseType == SPBaseType.DocumentLibrary)
															{
																SPFieldMultiLineText spfieldMultiLineText = spfield as SPFieldMultiLineText;
																SPFieldMultiLineText spfieldMultiLineText2 = this as SPFieldMultiLineText;
																if (spfieldMultiLineText != null && !spfieldMultiLineText.RichText && (bRichText || (spfieldMultiLineText2 != null && spfieldMultiLineText2.RichText)))
																{
																	spfieldMultiLineText.SchemaXml = text3;
																	spfieldMultiLineText.RichText = false;
																	spfieldMultiLineText.Update();
																}
																else
																{
																	if (flag)
																	{
																		text3 = this.FixFormula(splist, text3, strFmla, fldTitles, fids);
																	}
																	spfield.SchemaXml = text3;
																}
															}
															else
															{
																if (flag)
																{
																	text3 = this.FixFormula(splist, text3, strFmla, fldTitles, fids);
																}
																spfield.SchemaXml = text3;
															}
															if (spfield is SPFieldComputed)
															{
																spfield = spfield.Fields[spfield.Id];
																if (spfield.FixFieldRefs())
																{
																	spfield.SchemaXml = spfield.SchemaXml;
																}
															}
															if (indexed && !spfield.Fields[spfield.Id].Indexed && spfield.Indexable)
															{
																spfield = spfield.Fields[spfield.Id];
																spfield.Indexed = true;
																spfield.Update();
															}
														}
														catch (SPException ex)
														{
															stringBuilder.AppendFormat("{0} : {1}\n", splist.RootFolderUrl, ex.Message);
														}
														catch (ArgumentException ex2)
														{
															stringBuilder.AppendFormat("{0} : {1}\n", splist.RootFolderUrl, ex2.Message);
														}
													}
												}
											}
											catch (SPException ex3)
											{
												if (ex3.ErrorCode != -2130575322)
												{
													throw;
												}
											}
										}
									}
									spweb.Close();
								}
								goto IL_05F5;
							}
						}
						ULS.SendTraceTag(3441433U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPField::UpdateSchemaXmlInWeb() using (SPSqlCommand cmd = GetSqlDataForPushdown(out rdr)) failed!! rdr is NULL.");
						IL_05F5:;
					}
				}
				if (stringBuilder.Length > 0)
				{
					throw new SPException(stringBuilder.ToString());
				}
			}
		}

		// Token: 0x0600B4D8 RID: 46296 RVA: 0x0048B64C File Offset: 0x0048984C
		private SPSqlCommand GetSqlDataForPushdown(out SqlDataReader reader)
		{
			SPSite site = this.Fields.Web.Site;
			SqlSession sqlSession = site.SqlSession;
			SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_ListsUsingFieldTemplate(new Guid?(site.ID), this.Id.ToByteArray(), new int?(SPBaseFieldId.BaseTypesFromFieldId(this.Id)));
			reader = sqlSession.ExecuteReader(spsqlCommand);
			return spsqlCommand;
		}

		// Token: 0x0600B4D9 RID: 46297 RVA: 0x0048B6B0 File Offset: 0x004898B0
		private string FixFormula(SPList list, string strXml, string strFmla, List<string> fldTitles, List<Guid> fids)
		{
			string text = strFmla;
			bool flag = false;
			Dictionary<Guid, bool> dictionary = null;
			for (int i = 0; i < fids.Count; i++)
			{
				Guid guid = fids[i];
				SPAddFieldOptions spaddFieldOptions = SPAddFieldOptions.AddToAllContentTypes;
				SPField spfield = list.Fields.GetFieldById(guid, false);
				if (spfield == null)
				{
					if (dictionary == null)
					{
						dictionary = new Dictionary<Guid, bool>();
						if (!list.ContentTypesEnabled)
						{
							spaddFieldOptions = SPAddFieldOptions.AddToDefaultContentType;
						}
						else
						{
							spaddFieldOptions = SPAddFieldOptions.AddToAllContentTypes;
						}
						spaddFieldOptions |= SPAddFieldOptions.AddFieldInternalNameHint;
					}
					SPField spfield2 = list.ParentWeb.AvailableFields[guid];
					list.ProvisionField(spfield2, spaddFieldOptions, true, false, dictionary);
					spfield = list.Fields.GetFieldById(guid, false);
					if (spfield2.Title != spfield2.InternalName)
					{
						flag = true;
					}
				}
				if (spfield != null)
				{
					text = text.Replace("[" + fldTitles[i] + "]", "[" + spfield.Title + "]");
					flag = true;
				}
			}
			if (flag)
			{
				XmlDocument xmlDocument = new XmlDocument();
				using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(strXml)))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					xmlDocument.Load(xmlTextReader);
				}
				XmlElement xmlElement = xmlDocument.DocumentElement.SelectSingleNode("Formula") as XmlElement;
				if (xmlElement != null)
				{
					xmlElement.InnerText = text;
				}
				return xmlDocument.DocumentElement.OuterXml;
			}
			return strXml;
		}

		// Token: 0x0600B4DA RID: 46298 RVA: 0x0048B818 File Offset: 0x00489A18
		private static string ParseOneFieldFormula(string strFmla, string strInvalid, string strBadName)
		{
			int num = strInvalid.IndexOf(strBadName);
			int num2 = num + strBadName.Length;
			string text = strInvalid.Substring(num2).Replace(" ", string.Empty);
			int num3 = text.Length;
			int num4 = strFmla.Length - 1;
			while (num3 > 0 && num4 > 0)
			{
				if (strFmla[num4] != ' ')
				{
					num3--;
				}
				num4--;
			}
			string text2 = strFmla.Substring(num, num4 - num + 1);
			text2 = text2.Trim();
			if (text2.StartsWith("[") && text2.EndsWith("]"))
			{
				return strFmla;
			}
			return string.Concat(new string[]
			{
				strFmla.Substring(0, num),
				"[",
				text2,
				"]",
				strFmla.Substring(num4 + 1)
			});
		}

		// Token: 0x0600B4DB RID: 46299 RVA: 0x0048B8F8 File Offset: 0x00489AF8
		private static string GetConvertedFormula(SPWeb web, string strFmla)
		{
			string text = "<Fields></Fields>";
			return web.Request.CallCalcEngine(0, web.Url, null, strFmla, text);
		}

		// Token: 0x0600B4DC RID: 46300 RVA: 0x0048B924 File Offset: 0x00489B24
		internal static string GetFormulaBadColumnNameToken(SPWeb web)
		{
			string convertedFormula = SPField.GetConvertedFormula(web, "=nosuchfield");
			if (convertedFormula.StartsWith("="))
			{
				return convertedFormula.Substring(1);
			}
			return convertedFormula;
		}

		// Token: 0x0600B4DD RID: 46301 RVA: 0x0048B954 File Offset: 0x00489B54
		internal static string ResolveFormulaFieldName(SPWeb web, string strFmla, string strInvalidIn, string strBadNameIn)
		{
			string text = strFmla;
			string text2 = (string.IsNullOrEmpty(strInvalidIn) ? SPField.GetConvertedFormula(web, strFmla) : strInvalidIn);
			string text3 = strBadNameIn;
			if (string.IsNullOrEmpty(text3))
			{
				text3 = SPField.GetFormulaBadColumnNameToken(web);
			}
			int num = text2.IndexOf(text3);
			if (num >= 0)
			{
				int num2 = text2.IndexOf(text3, num + text3.Length);
				if (num2 < 0)
				{
					return SPField.ParseOneFieldFormula(strFmla, text2, text3);
				}
				string text4 = "=" + text2.Substring(num2);
				string text5 = "=" + strFmla.Substring(num);
				while (text5.Length > 1 && SPField.GetConvertedFormula(web, text5) != text4)
				{
					text5 = "=" + text5.Substring(2);
				}
				if (text5.Length > 1)
				{
					string text6 = text2.Substring(0, text2.Length - text4.Length + 1);
					string text7 = strFmla.Substring(0, strFmla.Length - text5.Length + 1);
					text = SPField.ParseOneFieldFormula(text7, text6, text3) + SPField.ResolveFormulaFieldName(web, text5, text4, text3).Substring(1);
				}
			}
			return text;
		}

		// Token: 0x0600B4DE RID: 46302 RVA: 0x0048BA70 File Offset: 0x00489C70
		private static string RemoveparenthesisFromFormula(string strFmla)
		{
			StringBuilder stringBuilder = new StringBuilder(strFmla.Length);
			int num = 0;
			foreach (char c in strFmla)
			{
				if (c == '[')
				{
					num++;
				}
				if (c == ']')
				{
					num--;
				}
				if (num == 0 && (c == '(' || c == ')'))
				{
					stringBuilder.Append(' ');
				}
				else
				{
					stringBuilder.Append(c);
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600B4DF RID: 46303 RVA: 0x0048BADC File Offset: 0x00489CDC
		internal static string ParseFormula(SPWeb web, string strFmlaIn, List<Guid> fids, List<string> fldTitles)
		{
			return SPField.ParseFormula(web, strFmlaIn, fids, fldTitles, null);
		}

		// Token: 0x0600B4E0 RID: 46304 RVA: 0x0048BDE8 File Offset: 0x00489FE8
		private static IEnumerable<string> GetTokensFromFormula(string strFmla)
		{
			SPFarm local = SPFarm.Local;
			foreach (object obj in SPField.s_regexCalcToken.Matches(strFmla))
			{
				Match match = (Match)obj;
				string fieldNameToLookUp = match.Value;
				if (fieldNameToLookUp.Length > 2 && fieldNameToLookUp[0] == '"' && fieldNameToLookUp[fieldNameToLookUp.Length - 1] == '"')
				{
					ULS.SendTraceTag(6821843U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Skipping token {0} in formula", new object[] { fieldNameToLookUp });
				}
				else if (fieldNameToLookUp.Length > 2 && fieldNameToLookUp[0] == '[' && fieldNameToLookUp[fieldNameToLookUp.Length - 1] == ']')
				{
					ULS.SendTraceTag(6821844U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "Returning delimited token {0} in formula", new object[] { fieldNameToLookUp });
					yield return fieldNameToLookUp.Substring(1, fieldNameToLookUp.Length - 2);
				}
				else
				{
					ULS.SendTraceTag(6821845U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Returning undelimited token {0} in formula", new object[] { fieldNameToLookUp });
					yield return fieldNameToLookUp;
				}
			}
			yield break;
		}

		// Token: 0x0600B4E1 RID: 46305 RVA: 0x0048BE08 File Offset: 0x0048A008
		internal static string ParseFormula(SPWeb web, string strFmlaIn, List<Guid> fids, List<string> fldTitles, List<string> fldInternalNames)
		{
			string text = SPField.RemoveparenthesisFromFormula(strFmlaIn);
			text = SPField.ResolveFormulaFieldName(web, text, null, null);
			SPFieldCollection availableFields = web.AvailableFields;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<Fields>");
			foreach (string text2 in SPField.GetTokensFromFormula(text))
			{
				SPField spfield = availableFields.GetFieldByDisplayName(text2, false);
				if (spfield == null)
				{
					spfield = availableFields.GetFieldByInternalName(text2, false);
				}
				if (spfield != null)
				{
					if (spfield.Hidden && !(spfield is SPFieldCalculated))
					{
						SPField spfield2 = null;
						foreach (object obj in availableFields)
						{
							SPField spfield3 = (SPField)obj;
							if (spfield.Title == spfield3.Title && (!spfield3.Hidden || spfield3 is SPFieldCalculated))
							{
								spfield2 = spfield3;
								break;
							}
						}
						if (spfield2 != null && spfield2 != spfield)
						{
							spfield = spfield2;
						}
					}
					if (fids != null)
					{
						fids.Add(spfield.Id);
					}
					if (fldTitles != null)
					{
						fldTitles.Add(spfield.Title);
					}
					if (fldInternalNames != null)
					{
						fldInternalNames.Add(spfield.InternalName);
					}
					stringBuilder.Append(spfield.SchemaXml);
				}
			}
			stringBuilder.Append("</Fields>");
			return stringBuilder.ToString();
		}

		// Token: 0x0600B4E2 RID: 46306 RVA: 0x0048BFA0 File Offset: 0x0048A1A0
		internal virtual int Compare(string lhs, string rhs, params object[] argsRest)
		{
			return string.Compare(lhs, rhs, StringComparison.Ordinal);
		}

		// Token: 0x0600B4E3 RID: 46307 RVA: 0x0048BFAA File Offset: 0x0048A1AA
		internal virtual bool IsOperationSupported(SPDataCompOp op)
		{
			return false;
		}

		// Token: 0x0600B4E4 RID: 46308 RVA: 0x0048BFB0 File Offset: 0x0048A1B0
		private static SPFieldTypeDefinition GetFieldTypeDefinitionForType(SPFieldCollection fields, string strType)
		{
			SPFieldTypeDefinitionCollection fieldTypeDefinitionCollection = fields.Web.FieldTypeDefinitionCollection;
			if (strType == "LookupMulti")
			{
				strType = "Lookup";
			}
			else if (strType == "UserMulti")
			{
				strType = "User";
			}
			else if (strType == "Error")
			{
				strType = "Invalid";
			}
			return fieldTypeDefinitionCollection[strType];
		}

		// Token: 0x0600B4E5 RID: 46309 RVA: 0x0048C010 File Offset: 0x0048A210
		internal SPFieldType GetTypeOrBaseTypeIfTypeIsInvalid()
		{
			return SPField.GetTypeOrBaseTypeIfTypeIsInvalid(this.Fields, this.TypeAsString);
		}

		// Token: 0x0600B4E6 RID: 46310 RVA: 0x0048C024 File Offset: 0x0048A224
		internal static SPFieldType GetTypeOrBaseTypeIfTypeIsInvalid(SPFieldCollection fields, string strType)
		{
			SPFieldType spfieldType = SPField.GetFieldType(strType);
			if (spfieldType == SPFieldType.Invalid)
			{
				try
				{
					SPFieldTypeDefinition fieldTypeDefinitionForType = SPField.GetFieldTypeDefinitionForType(fields, strType);
					if (fieldTypeDefinitionForType != null)
					{
						spfieldType = SPField.GetFieldType(fieldTypeDefinitionForType.BaseRenderingTypeName);
					}
				}
				catch (ArgumentException)
				{
				}
			}
			return spfieldType;
		}

		// Token: 0x040066FF RID: 26367
		private const string DefaultValidationEcmaScript = "function(x){return 1}";

		// Token: 0x04006700 RID: 26368
		internal const string c_fldRequired = "Required";

		// Token: 0x04006701 RID: 26369
		internal const string c_fldProhibited = "Prohibited";

		// Token: 0x04006702 RID: 26370
		private SPFieldCollection m_Fields;

		// Token: 0x04006703 RID: 26371
		private XmlNode m_node;

		// Token: 0x04006704 RID: 26372
		private int m_Index = -1;

		// Token: 0x04006705 RID: 26373
		private string m_strInterName;

		// Token: 0x04006706 RID: 26374
		internal string m_strTypeNameExternalData;

		// Token: 0x04006707 RID: 26375
		private SPFieldTypeDefinition m_fieldTypeDefinition;

		// Token: 0x04006708 RID: 26376
		private static Hashtable s_dictType;

		// Token: 0x04006709 RID: 26377
		private static Hashtable s_dictGlobalLists;

		// Token: 0x0400670A RID: 26378
		private string m_customization;

		// Token: 0x0400670B RID: 26379
		private bool m_customizationIsSet;

		// Token: 0x0400670C RID: 26380
		private bool m_customizationIsDirty;

		// Token: 0x0400670D RID: 26381
		private SPSimpleItem m_customProperties;

		// Token: 0x0400670E RID: 26382
		private object m_defaultValueTyped;

		// Token: 0x0400670F RID: 26383
		private bool m_defaultValueTypedSet;

		// Token: 0x04006710 RID: 26384
		private bool m_bPushdown;

		// Token: 0x04006711 RID: 26385
		private string m_strTranslation;

		// Token: 0x04006712 RID: 26386
		private int m_cUsage = -1;

		// Token: 0x04006713 RID: 26387
		private bool m_isMigration;

		// Token: 0x04006714 RID: 26388
		private SPUserResource m_titleResource;

		// Token: 0x04006715 RID: 26389
		private SPUserResource m_descriptionResource;

		// Token: 0x04006716 RID: 26390
		private Guid m_featureId = Guid.Empty;

		// Token: 0x04006717 RID: 26391
		private Guid m_solutionId = Guid.Empty;

		// Token: 0x04006718 RID: 26392
		private static Guid s_AddFieldStaticNameKillSwitchId = new Guid("{8F728D11-F250-46C3-87CE-99B476F27E8E}");

		// Token: 0x04006719 RID: 26393
		private bool? isSpecialLookup = null;

		// Token: 0x0400671A RID: 26394
		private bool? m_bLookupToStorageMetrics = null;

		// Token: 0x0400671B RID: 26395
		private bool? m_bLookupToDocsToStreams = null;

		// Token: 0x0400671C RID: 26396
		private bool isXLVWPRendering;

		// Token: 0x0400671D RID: 26397
		private bool isXLVWPConnection;

		// Token: 0x0400671E RID: 26398
		private bool? isStrFileRef;

		// Token: 0x0400671F RID: 26399
		private Guid m_Id = Guid.Empty;

		// Token: 0x04006720 RID: 26400
		private bool m_bCmpIxStatusInit;

		// Token: 0x04006721 RID: 26401
		private SPCompositeIndexableStatus m_statusCmpIx;

		// Token: 0x04006722 RID: 26402
		internal static readonly Guid s_guidGradualIndex = new Guid("3da1f819-adfd-41fc-bb09-b69541223d3d");

		// Token: 0x04006723 RID: 26403
		private string m_strAuthoringInfo;

		// Token: 0x04006724 RID: 26404
		private static Guid s_TitleSetCheckPermsKillswitch = new Guid("{0C222963-EC6D-4D42-9ABF-90FBEE72D168}");

		// Token: 0x04006725 RID: 26405
		private static Guid s_ReturnFromBaseTypeKillswitch = new Guid("789A3280-4A66-4413-B94C-274EA853714F");

		// Token: 0x04006726 RID: 26406
		private SPFieldType? m_type;

		// Token: 0x04006727 RID: 26407
		private bool? m_bReadOnlyField;

		// Token: 0x04006728 RID: 26408
		private bool? fListItemMenu;

		// Token: 0x04006729 RID: 26409
		private SPField.ListItemMenuState fListItemMenuAllowed;

		// Token: 0x0400672A RID: 26410
		private bool? fLinkToItem;

		// Token: 0x0400672B RID: 26411
		private SPField.ListItemMenuState fLinkToItemAllowed;

		// Token: 0x0400672C RID: 26412
		private bool? fCalloutMenu;

		// Token: 0x0400672D RID: 26413
		private SPField.ListItemMenuState fCalloutMenuAllowed;

		// Token: 0x0400672E RID: 26414
		private AssociationFieldInfo m_associnfoForBusinessDataOnly;

		// Token: 0x0400672F RID: 26415
		private bool? hasJSonRenderer = null;

		// Token: 0x04006730 RID: 26416
		private static Guid s_gJsonInternalNameAndStaticNameKillSwitchId = new Guid("{91162706-CA84-4623-BE29-9C6EF9E3C6FB}");

		// Token: 0x04006731 RID: 26417
		internal static Guid s_gOSafeNoteFieldDefaultValueKillSwitchId = new Guid("{AC4452EB-69D2-4A25-AA6B-847A088C007D}");

		// Token: 0x04006732 RID: 26418
		private Dictionary<string, object> m_fieldSchema;

		// Token: 0x04006733 RID: 26419
		private string m_jsLink;

		// Token: 0x04006734 RID: 26420
		private Guid? m_clientSideComponentId;

		// Token: 0x04006735 RID: 26421
		private static Guid s_gPinnedToFiltersPaneKillswitch = new Guid("{93563D0C-EF6E-42F5-8691-314BF777035C}");

		// Token: 0x04006736 RID: 26422
		private static Guid s_gShowInFiltersPaneKillswitch = new Guid("{09F02E76-1CDC-4CDF-A5C4-EBA0D084C5A6}");

		// Token: 0x04006737 RID: 26423
		private bool m_bInstalledProperly = true;

		// Token: 0x04006738 RID: 26424
		private static Regex s_regexCalcToken = new Regex("([\\p{L}\\p{N}\\p{M}_\\$'\\\\]([\\p{L}\\p{N}\\p{M}.\\\\\"#'!\\$_\\[\\]]|[\\P{Cn}-[\\u0000-\\u00FE]])*|\"[^\"]*\"|\\[[^\\]]*\\])", RegexOptions.ExplicitCapture | RegexOptions.CultureInvariant);

		// Token: 0x02001188 RID: 4488
		private enum InternalIndexableStatus
		{
			// Token: 0x0400673D RID: 26429
			NotIndexable,
			// Token: 0x0400673E RID: 26430
			LimitedIndexable,
			// Token: 0x0400673F RID: 26431
			Indexable
		}

		// Token: 0x02001189 RID: 4489
		private enum GlobalList
		{
			// Token: 0x04006741 RID: 26433
			Lists,
			// Token: 0x04006742 RID: 26434
			Docs,
			// Token: 0x04006743 RID: 26435
			WebParts,
			// Token: 0x04006744 RID: 26436
			ComMd,
			// Token: 0x04006745 RID: 26437
			Webs,
			// Token: 0x04006746 RID: 26438
			Workflow,
			// Token: 0x04006747 RID: 26439
			WFTemp,
			// Token: 0x04006748 RID: 26440
			Solutions,
			// Token: 0x04006749 RID: 26441
			AppPrincipals,
			// Token: 0x0400674A RID: 26442
			StorageMetrics
		}

		// Token: 0x0200118A RID: 4490
		public enum ListItemMenuState
		{
			// Token: 0x0400674C RID: 26444
			Allowed,
			// Token: 0x0400674D RID: 26445
			Required,
			// Token: 0x0400674E RID: 26446
			Prohibited
		}

		// Token: 0x0200118B RID: 4491
		[ClientCallableType(ServerTypeId = "{D4B49338-2843-419F-87AA-28E11DED36B6}", IsBeta = true)]
		public enum ShowInFiltersPaneStatus
		{
			// Token: 0x04006750 RID: 26448
			Auto,
			// Token: 0x04006751 RID: 26449
			Pinned,
			// Token: 0x04006752 RID: 26450
			Removed
		}
	}
}
