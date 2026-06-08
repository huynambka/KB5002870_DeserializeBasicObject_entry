using System;
using System.Collections;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x02002511 RID: 9489
	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	[SubsetCallableType]
	[ClientCallableType(Name = "WorkflowTemplate", ServerTypeId = "{36de6dbb-60d6-4131-b47f-e895798e1e93}", FactoryType = typeof(SPObjectFactory), ObjectUrlPathPropertyName = "Microsoft.SharePoint.SPObjectUrlPath.GetUrlPath", ObjectIdentityPropertyName = "CanonicalId", SampleUrl = "{apiroot}/web/workflowtemplates({workflowtemplateid})")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	public sealed class SPWorkflowTemplate : SPAutoSerializingObject, IComparer, ICloneable
	{
		// Token: 0x060173F5 RID: 95221 RVA: 0x008E2A44 File Offset: 0x008E0C44
		internal SPWorkflowTemplate()
		{
		}

		// Token: 0x060173F6 RID: 95222 RVA: 0x008E2AC8 File Offset: 0x008E0CC8
		internal SPWorkflowTemplate(string associationUrl, string instantiationUrl, string modificationUrl, string statusUrl, SPContentTypeId taskListContentTypeId, SPWorkflowTemplateIdSet templateIdSet)
		{
			if (!string.IsNullOrEmpty(associationUrl))
			{
				this.m_associationUrl = associationUrl;
			}
			this.m_instantiationUrl = instantiationUrl;
			if (!string.IsNullOrEmpty(modificationUrl))
			{
				this.m_modificationUrl = modificationUrl;
			}
			if (!string.IsNullOrEmpty(statusUrl))
			{
				this.m_statusUrl = statusUrl;
			}
			if (taskListContentTypeId != SPBuiltInContentTypeId.System)
			{
				this.m_strCTIDTask = taskListContentTypeId.ToString();
			}
			this.m_templateIdSet = templateIdSet;
			this.m_htMetadata = new Hashtable();
		}

		// Token: 0x060173F7 RID: 95223 RVA: 0x008E2BB4 File Offset: 0x008E0DB4
		internal SPWorkflowTemplate(string name, string associationUrl, string instantiationUrl, string modificationUrl, string statusUrl, SPContentTypeId taskListContentTypeId, SPWorkflowTemplateIdSet templateIdSet)
		{
			this.SetName(name);
			if (!string.IsNullOrEmpty(associationUrl))
			{
				this.m_associationUrl = associationUrl;
			}
			this.m_instantiationUrl = instantiationUrl;
			if (!string.IsNullOrEmpty(modificationUrl))
			{
				this.m_modificationUrl = modificationUrl;
			}
			if (!string.IsNullOrEmpty(statusUrl))
			{
				this.m_statusUrl = statusUrl;
			}
			if (taskListContentTypeId != SPBuiltInContentTypeId.System)
			{
				this.m_strCTIDTask = taskListContentTypeId.ToString();
			}
			this.m_templateIdSet = templateIdSet;
			this.m_htMetadata = new Hashtable();
		}

		// Token: 0x060173F8 RID: 95224 RVA: 0x008E2CAC File Offset: 0x008E0EAC
		internal SPWorkflowTemplate(string name, string associationUrl, string instantiationUrl, string modificationUrl, string statusUrl, SPContentTypeId taskListContentTypeId, SPWorkflowTemplateIdSet templateIdSet, Hashtable metadata)
		{
			this.SetName(name);
			if (!string.IsNullOrEmpty(associationUrl))
			{
				this.m_associationUrl = associationUrl;
			}
			this.m_instantiationUrl = instantiationUrl;
			if (!string.IsNullOrEmpty(modificationUrl))
			{
				this.m_modificationUrl = modificationUrl;
			}
			if (!string.IsNullOrEmpty(statusUrl))
			{
				this.m_statusUrl = statusUrl;
			}
			if (taskListContentTypeId != SPBuiltInContentTypeId.System)
			{
				this.m_strCTIDTask = taskListContentTypeId.ToString();
			}
			this.m_templateIdSet = templateIdSet;
			this.m_htMetadata = metadata;
		}

		// Token: 0x17006F07 RID: 28423
		// (get) Token: 0x060173F9 RID: 95225 RVA: 0x008E2D9E File Offset: 0x008E0F9E
		internal SPWorkflowTemplateIdSet TemplateIdSet
		{
			get
			{
				return this.m_templateIdSet;
			}
		}

		// Token: 0x17006F08 RID: 28424
		// (get) Token: 0x060173FA RID: 95226 RVA: 0x008E2DA6 File Offset: 0x008E0FA6
		internal string CanonicalId
		{
			get
			{
				return SPObjectFactory.GetWorkflowTemplateCanonicalId(this);
			}
		}

		// Token: 0x17006F09 RID: 28425
		// (get) Token: 0x060173FB RID: 95227 RVA: 0x008E2DAE File Offset: 0x008E0FAE
		[ClientCallable]
		public Guid Id
		{
			get
			{
				return this.m_templateIdSet.TemplateId;
			}
		}

		// Token: 0x17006F0A RID: 28426
		// (get) Token: 0x060173FC RID: 95228 RVA: 0x008E2DBB File Offset: 0x008E0FBB
		public Guid BaseId
		{
			get
			{
				return this.m_templateIdSet.BaseId;
			}
		}

		// Token: 0x17006F0B RID: 28427
		// (get) Token: 0x060173FD RID: 95229 RVA: 0x008E2DC8 File Offset: 0x008E0FC8
		[ClientCallable]
		public bool IsDeclarative
		{
			get
			{
				return this.m_templateIdSet.CodeBesideAssm != null && this.m_templateIdSet.CodeBesideAssm.StartsWith("<Xoml") && this.m_templateIdSet.CodeBesideAssm.EndsWith(".dll>");
			}
		}

		// Token: 0x17006F0C RID: 28428
		// (get) Token: 0x060173FE RID: 95230 RVA: 0x008E2E05 File Offset: 0x008E1005
		// (set) Token: 0x060173FF RID: 95231 RVA: 0x008E2E0D File Offset: 0x008E100D
		internal bool AllowMultipleWorkflows
		{
			get
			{
				return this.m_allowMultipleWorkflows;
			}
			set
			{
				this.m_allowMultipleWorkflows = value;
			}
		}

		// Token: 0x17006F0D RID: 28429
		// (get) Token: 0x06017400 RID: 95232 RVA: 0x008E2E16 File Offset: 0x008E1016
		[ClientCallable]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 255)]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)]
		public string Name
		{
			get
			{
				return this.m_strName;
			}
		}

		// Token: 0x06017401 RID: 95233 RVA: 0x008E2E1E File Offset: 0x008E101E
		internal void SetName(string name)
		{
			this.m_strName = SPWorkflowTemplate.RectifyString(name);
		}

		// Token: 0x17006F0E RID: 28430
		// (get) Token: 0x06017402 RID: 95234 RVA: 0x008E2E2C File Offset: 0x008E102C
		[ClientCallableConstraint(Type = ClientCallableConstraintType.RelativeUrl)]
		[ClientCallable]
		public string AssociationUrl
		{
			get
			{
				if (!string.IsNullOrEmpty(this.m_associationUrl) && this.m_associationUrl.StartsWith("~layouts/", StringComparison.Ordinal))
				{
					return SPUtility.GetServerRelativeUrlFromPrefixedUrl(this.m_associationUrl);
				}
				return this.m_associationUrl;
			}
		}

		// Token: 0x17006F0F RID: 28431
		// (get) Token: 0x06017403 RID: 95235 RVA: 0x008E2E60 File Offset: 0x008E1060
		public string InstantiationUrl
		{
			get
			{
				if (!string.IsNullOrEmpty(this.m_instantiationUrl) && this.m_instantiationUrl.StartsWith("~layouts/", StringComparison.Ordinal))
				{
					return SPUtility.GetServerRelativeUrlFromPrefixedUrl(this.m_instantiationUrl);
				}
				return this.m_instantiationUrl;
			}
		}

		// Token: 0x17006F10 RID: 28432
		// (get) Token: 0x06017404 RID: 95236 RVA: 0x008E2E94 File Offset: 0x008E1094
		public string ModificationUrl
		{
			get
			{
				if (!string.IsNullOrEmpty(this.m_modificationUrl) && this.m_modificationUrl.StartsWith("~layouts/", StringComparison.Ordinal))
				{
					return SPUtility.GetServerRelativeUrlFromPrefixedUrl(this.m_modificationUrl);
				}
				return this.m_modificationUrl;
			}
		}

		// Token: 0x17006F11 RID: 28433
		// (get) Token: 0x06017405 RID: 95237 RVA: 0x008E2EC8 File Offset: 0x008E10C8
		public string StatusUrl
		{
			get
			{
				if (!string.IsNullOrEmpty(this.m_statusUrl) && this.m_statusUrl.StartsWith("~layouts/", StringComparison.Ordinal))
				{
					return SPUtility.GetServerRelativeUrlFromPrefixedUrl(this.m_statusUrl);
				}
				return this.m_statusUrl;
			}
		}

		// Token: 0x17006F12 RID: 28434
		// (get) Token: 0x06017406 RID: 95238 RVA: 0x008E2EFC File Offset: 0x008E10FC
		public SPContentTypeId TaskListContentTypeId
		{
			get
			{
				if (this.m_strCTIDTask == null)
				{
					this.m_strCTIDTask = SPBuiltInContentTypeId.WorkflowTask.ToString();
				}
				return new SPContentTypeId(this.m_strCTIDTask);
			}
		}

		// Token: 0x17006F13 RID: 28435
		// (get) Token: 0x06017407 RID: 95239 RVA: 0x008E2F38 File Offset: 0x008E1138
		// (set) Token: 0x06017408 RID: 95240 RVA: 0x008E2F73 File Offset: 0x008E1173
		internal SPContentTypeId[] TaskListContentTypeIds
		{
			get
			{
				if (this.m_taskContentTypes == null)
				{
					this.m_taskContentTypes = new SPContentTypeId[] { this.TaskListContentTypeId };
				}
				return this.m_taskContentTypes;
			}
			set
			{
				this.m_taskContentTypes = value;
			}
		}

		// Token: 0x17006F14 RID: 28436
		// (get) Token: 0x06017409 RID: 95241 RVA: 0x008E2F7C File Offset: 0x008E117C
		// (set) Token: 0x0601740A RID: 95242 RVA: 0x008E2F84 File Offset: 0x008E1184
		[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 255)]
		[ClientCallableProperty(SetProperty = false)]
		public string Description
		{
			get
			{
				return this.m_strDescription;
			}
			set
			{
				this.m_strDescription = value;
			}
		}

		// Token: 0x17006F15 RID: 28437
		// (get) Token: 0x0601740B RID: 95243 RVA: 0x008E2F8D File Offset: 0x008E118D
		// (set) Token: 0x0601740C RID: 95244 RVA: 0x008E2F95 File Offset: 0x008E1195
		[ClientCallableProperty(SetProperty = false)]
		public bool AllowManual
		{
			get
			{
				return this.m_bAllowManual;
			}
			set
			{
				this.m_bAllowManual = value;
			}
		}

		// Token: 0x17006F16 RID: 28438
		// (get) Token: 0x0601740D RID: 95245 RVA: 0x008E2F9E File Offset: 0x008E119E
		// (set) Token: 0x0601740E RID: 95246 RVA: 0x008E2FA6 File Offset: 0x008E11A6
		public SPBasePermissions PermissionsManual
		{
			get
			{
				return this.m_bpermManual;
			}
			set
			{
				this.m_bpermManual = value | SPBasePermissions.EditListItems;
			}
		}

		// Token: 0x17006F17 RID: 28439
		// (get) Token: 0x0601740F RID: 95247 RVA: 0x008E2FB2 File Offset: 0x008E11B2
		[ClientCallable(Name = "PermissionsManual")]
		internal SPBasePermissions_Client PermissionsManual_Client
		{
			get
			{
				return new SPBasePermissions_Client(this.m_bpermManual);
			}
		}

		// Token: 0x17006F18 RID: 28440
		// (get) Token: 0x06017410 RID: 95248 RVA: 0x008E2FBF File Offset: 0x008E11BF
		// (set) Token: 0x06017411 RID: 95249 RVA: 0x008E2FC7 File Offset: 0x008E11C7
		public int AutoCleanupDays
		{
			get
			{
				return this.m_autoCleanupDays;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentException();
				}
				this.m_autoCleanupDays = value;
			}
		}

		// Token: 0x17006F19 RID: 28441
		// (get) Token: 0x06017412 RID: 95250 RVA: 0x008E2FDA File Offset: 0x008E11DA
		// (set) Token: 0x06017413 RID: 95251 RVA: 0x008E2FE2 File Offset: 0x008E11E2
		[ClientCallableProperty(SetProperty = false)]
		public bool AutoStartCreate
		{
			get
			{
				return this.m_bAutoStartCreate;
			}
			set
			{
				this.m_bAutoStartCreate = value;
			}
		}

		// Token: 0x17006F1A RID: 28442
		// (get) Token: 0x06017414 RID: 95252 RVA: 0x008E2FEB File Offset: 0x008E11EB
		// (set) Token: 0x06017415 RID: 95253 RVA: 0x008E2FF3 File Offset: 0x008E11F3
		[ClientCallableProperty(SetProperty = false)]
		public bool AutoStartChange
		{
			get
			{
				return this.m_bAutoStartChange;
			}
			set
			{
				this.m_bAutoStartChange = value;
			}
		}

		// Token: 0x17006F1B RID: 28443
		// (get) Token: 0x06017416 RID: 95254 RVA: 0x008E2FFC File Offset: 0x008E11FC
		// (set) Token: 0x06017417 RID: 95255 RVA: 0x008E3004 File Offset: 0x008E1204
		public bool AllowDefaultContentApproval
		{
			get
			{
				return this.m_bAllowDefaultContentApproval;
			}
			set
			{
				this.m_bAllowDefaultContentApproval = value;
			}
		}

		// Token: 0x17006F1C RID: 28444
		// (get) Token: 0x06017418 RID: 95256 RVA: 0x008E300D File Offset: 0x008E120D
		// (set) Token: 0x06017419 RID: 95257 RVA: 0x008E3015 File Offset: 0x008E1215
		public bool StatusColumn
		{
			get
			{
				return this.m_bStatusColumn;
			}
			set
			{
				this.m_bStatusColumn = value;
			}
		}

		// Token: 0x17006F1D RID: 28445
		// (get) Token: 0x0601741A RID: 95258 RVA: 0x008E301E File Offset: 0x008E121E
		// (set) Token: 0x0601741B RID: 95259 RVA: 0x008E3026 File Offset: 0x008E1226
		public bool CompressInstanceData
		{
			get
			{
				return this.m_bUseInstanceDataCompression;
			}
			set
			{
				this.m_bUseInstanceDataCompression = value;
			}
		}

		// Token: 0x17006F1E RID: 28446
		// (get) Token: 0x0601741C RID: 95260 RVA: 0x008E302F File Offset: 0x008E122F
		// (set) Token: 0x0601741D RID: 95261 RVA: 0x008E3037 File Offset: 0x008E1237
		public bool AllowAsyncManualStart
		{
			get
			{
				return this.m_bAllowAsyncManualStart;
			}
			set
			{
				this.m_bAllowAsyncManualStart = value;
			}
		}

		// Token: 0x17006F1F RID: 28447
		// (get) Token: 0x0601741E RID: 95262 RVA: 0x008E3040 File Offset: 0x008E1240
		internal Hashtable MetaData
		{
			get
			{
				return this.m_htMetadata;
			}
		}

		// Token: 0x17006F20 RID: 28448
		// (get) Token: 0x0601741F RID: 95263 RVA: 0x008E3048 File Offset: 0x008E1248
		// (set) Token: 0x06017420 RID: 95264 RVA: 0x008E3050 File Offset: 0x008E1250
		internal int OwnerID
		{
			get
			{
				return this.m_ownerID;
			}
			set
			{
				this.m_ownerID = value;
			}
		}

		// Token: 0x17006F21 RID: 28449
		// (get) Token: 0x06017421 RID: 95265 RVA: 0x008E3059 File Offset: 0x008E1259
		internal bool IsRootPublic
		{
			get
			{
				return !string.IsNullOrEmpty((string)this["Visibility"]) && (string)this["Visibility"] == "RootPublic";
			}
		}

		// Token: 0x17006F22 RID: 28450
		// (get) Token: 0x06017422 RID: 95266 RVA: 0x008E3090 File Offset: 0x008E1290
		// (set) Token: 0x06017423 RID: 95267 RVA: 0x008E30C8 File Offset: 0x008E12C8
		public string AssociationData
		{
			get
			{
				string text = null;
				try
				{
					text = (string)this["AssociationData"];
				}
				catch
				{
				}
				return text;
			}
			set
			{
				this["AssociationData"] = value;
			}
		}

		// Token: 0x17006F23 RID: 28451
		// (get) Token: 0x06017424 RID: 95268 RVA: 0x008E30D6 File Offset: 0x008E12D6
		// (set) Token: 0x06017425 RID: 95269 RVA: 0x008E30DE File Offset: 0x008E12DE
		internal SPWorkflowTemplateCollection ParentCollection
		{
			get
			{
				return this.m_parentCollection;
			}
			set
			{
				this.m_parentCollection = value;
			}
		}

		// Token: 0x17006F24 RID: 28452
		// (get) Token: 0x06017426 RID: 95270 RVA: 0x008E30E7 File Offset: 0x008E12E7
		// (set) Token: 0x06017427 RID: 95271 RVA: 0x008E30EF File Offset: 0x008E12EF
		internal bool NoTaskList
		{
			get
			{
				return this.m_noTaskList;
			}
			set
			{
				this.m_noTaskList = value;
			}
		}

		// Token: 0x17006F25 RID: 28453
		// (get) Token: 0x06017428 RID: 95272 RVA: 0x008E30F8 File Offset: 0x008E12F8
		// (set) Token: 0x06017429 RID: 95273 RVA: 0x008E3100 File Offset: 0x008E1300
		internal bool NoHistoryList
		{
			get
			{
				return this.m_noHistoryList;
			}
			set
			{
				this.m_noHistoryList = value;
			}
		}

		// Token: 0x17006F26 RID: 28454
		public object this[string property]
		{
			get
			{
				return this.m_htMetadata[property];
			}
			set
			{
				this.m_htMetadata[property] = value;
			}
		}

		// Token: 0x0601742C RID: 95276 RVA: 0x008E3128 File Offset: 0x008E1328
		internal void SetProperty(string property, string strValue)
		{
			FieldInfo fieldInfo = null;
			object obj = null;
			Type type = null;
			PropertyInfo propertyInfo = base.GetType().GetProperty(property, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.GetProperty | BindingFlags.SetProperty);
			if (propertyInfo != null)
			{
				if (propertyInfo.CanWrite)
				{
					type = propertyInfo.PropertyType;
				}
			}
			else
			{
				fieldInfo = base.GetType().GetField(property, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.GetField | BindingFlags.SetField);
				if (fieldInfo != null)
				{
					type = fieldInfo.FieldType;
				}
			}
			if (type != null)
			{
				if (type.IsEnum)
				{
					type = Enum.GetUnderlyingType(type);
				}
				if (type == typeof(Guid))
				{
					obj = new Guid(strValue);
				}
				else if (type == typeof(bool))
				{
					obj = Convert.ToBoolean(strValue, CultureInfo.InvariantCulture);
				}
				else if (type == typeof(int))
				{
					obj = Convert.ToInt32(strValue, CultureInfo.InvariantCulture);
				}
				else if (type == typeof(uint))
				{
					obj = Convert.ToUInt32(strValue, CultureInfo.InvariantCulture);
				}
				else if (type == typeof(ulong))
				{
					obj = SPUtility.StringToUInt64(strValue);
				}
				else if (type == typeof(long))
				{
					obj = Convert.ToInt64(strValue, CultureInfo.InvariantCulture);
				}
				else
				{
					propertyInfo = null;
					fieldInfo = null;
				}
			}
			if (propertyInfo != null && propertyInfo.CanWrite)
			{
				propertyInfo.SetValue(this, obj, null);
				return;
			}
			if (fieldInfo != null)
			{
				fieldInfo.SetValue(this, obj);
				return;
			}
			this.m_htMetadata[property] = strValue;
		}

		// Token: 0x0601742D RID: 95277 RVA: 0x008E32C0 File Offset: 0x008E14C0
		internal object GetProperty(string property)
		{
			FieldInfo field = base.GetType().GetField(property);
			if (field != null && field.IsPublic)
			{
				return field.GetValue(this);
			}
			PropertyInfo property2 = base.GetType().GetProperty(property);
			if (property2 != null && property2.CanRead)
			{
				return property2.GetValue(this, null);
			}
			return this.m_htMetadata[property];
		}

		// Token: 0x0601742E RID: 95278 RVA: 0x008E3328 File Offset: 0x008E1528
		public StringCollection GetStatusChoices(SPWeb web)
		{
			this.m_StatusChoices = new StringCollection();
			string text = (string)this["StatusColumnValues"];
			if (text != null)
			{
				this.ReadStatusChoiceXML(text);
			}
			else
			{
				this.m_StatusChoices.Add(SPResource.GetString(web.LanguageCulture, "WorkflowStatusNotStarted", new object[0]));
				this.m_StatusChoices.Add(SPResource.GetString(web.LanguageCulture, "WorkflowStatusFailedToStart", new object[0]));
				this.m_StatusChoices.Add(SPResource.GetString(web.LanguageCulture, "WorkflowStatusInProgress", new object[0]));
				this.m_StatusChoices.Add(SPResource.GetString(web.LanguageCulture, "WorkflowStatusFaulting", new object[0]));
				this.m_StatusChoices.Add(SPResource.GetString(web.LanguageCulture, "WorkflowStatusStoppedByUser", new object[0]));
				this.m_StatusChoices.Add(SPResource.GetString(web.LanguageCulture, "WorkflowStatusCompleted", new object[0]));
				this.m_StatusChoices.Add(SPResource.GetString("WorkflowStatusFailedToStartRetry", new object[0]));
				this.m_StatusChoices.Add(SPResource.GetString("WorkflowStatusFaultingRetry", new object[0]));
				this.m_StatusChoices.Add(string.Empty);
			}
			text = (string)this["ExtendedStatusColumnValues"];
			if (text != null)
			{
				while (this.m_StatusChoices.Count < 15)
				{
					this.m_StatusChoices.Add(string.Empty);
				}
				this.ReadStatusChoiceXML(text);
			}
			return this.m_StatusChoices;
		}

		// Token: 0x0601742F RID: 95279 RVA: 0x008E34B8 File Offset: 0x008E16B8
		private void ReadStatusChoiceXML(string statusXml)
		{
			if (statusXml != null)
			{
				XmlTextReader xmlTextReader = new XmlTextReader(new StringReader("<Root>" + statusXml + "</Root>"));
				xmlTextReader.WhitespaceHandling = WhitespaceHandling.Significant;
				xmlTextReader.Read();
				while (!xmlTextReader.EOF)
				{
					xmlTextReader.Read();
					if (xmlTextReader.IsStartElement() && xmlTextReader.LocalName == "StatusColumnValue")
					{
						string text = xmlTextReader.ReadString();
						if (text.Length > 100)
						{
							text.Remove(101);
						}
						this.m_StatusChoices.Add(text);
					}
				}
			}
		}

		// Token: 0x06017430 RID: 95280 RVA: 0x008E3544 File Offset: 0x008E1744
		public static bool IsCategoryApplicable(string strAllCategs, string[] rgReqCateg)
		{
			if (rgReqCateg == null)
			{
				return false;
			}
			if (string.IsNullOrEmpty(strAllCategs))
			{
				strAllCategs = "List;#ContentType";
			}
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			string text = strAllCategs.ToLower(invariantCulture);
			foreach (string text2 in rgReqCateg)
			{
				if (text2 != null)
				{
					string text3 = text2.ToLower(invariantCulture);
					if (text.Equals(text3) || text.StartsWith(text3 + ";#") || text.EndsWith(";#" + text3) || text.Contains(";#" + text3 + ";#"))
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06017431 RID: 95281 RVA: 0x008E35EA File Offset: 0x008E17EA
		internal static string RectifyString(string str)
		{
			if (str == null)
			{
				throw new ArgumentNullException();
			}
			str = str.Trim();
			if (str.Length <= 0)
			{
				throw new ArgumentException();
			}
			if (str.Length > 255)
			{
				str = str.Substring(0, 255);
			}
			return str;
		}

		// Token: 0x17006F27 RID: 28455
		// (get) Token: 0x06017432 RID: 95282 RVA: 0x008E3628 File Offset: 0x008E1828
		public string Xml
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder();
				XmlTextWriter xmlTextWriter = new XmlTextWriter(new StringWriter(stringBuilder, CultureInfo.InvariantCulture));
				xmlTextWriter.WriteStartElement("WorkflowTemplate");
				xmlTextWriter.WriteAttributeString("Name", this.Name);
				xmlTextWriter.WriteAttributeString("Description", this.Description);
				if (this.AllowMultipleWorkflows)
				{
					xmlTextWriter.WriteAttributeString("AllowMultipleWorkflows", this.AllowMultipleWorkflows.ToString());
				}
				if (this.InstantiationUrl != null)
				{
					xmlTextWriter.WriteAttributeString("InstantiationUrl", this.InstantiationUrl);
				}
				xmlTextWriter.WriteRaw(this.TemplateIdSet.Xml);
				if (!string.IsNullOrEmpty(this.AssociationData))
				{
					xmlTextWriter.WriteStartElement("AssociationData");
					try
					{
						XmlSerializer xmlSerializer = new XmlSerializer(typeof(string));
						xmlSerializer.Serialize(xmlTextWriter, this.AssociationData);
					}
					catch
					{
					}
					finally
					{
						xmlTextWriter.WriteEndElement();
					}
				}
				Hashtable metaData = this.MetaData;
				xmlTextWriter.WriteStartElement("Metadata");
				foreach (object obj in metaData)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					string text = (string)dictionaryEntry.Key;
					xmlTextWriter.WriteStartElement(text);
					try
					{
						if (text != "AssociationData")
						{
							if (dictionaryEntry.Value == null)
							{
								throw new ArgumentNullException("m_htMetadata[key]");
							}
							XmlSerializer xmlSerializer2 = new XmlSerializer(dictionaryEntry.Value.GetType());
							xmlSerializer2.Serialize(xmlTextWriter, dictionaryEntry.Value);
						}
					}
					catch
					{
					}
					finally
					{
						xmlTextWriter.WriteEndElement();
					}
				}
				xmlTextWriter.WriteEndElement();
				xmlTextWriter.WriteEndElement();
				return stringBuilder.ToString();
			}
		}

		// Token: 0x06017433 RID: 95283 RVA: 0x008E380C File Offset: 0x008E1A0C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		int IComparer.Compare(object o1, object o2)
		{
			SPWorkflowTemplate spworkflowTemplate = (SPWorkflowTemplate)o1;
			SPWorkflowTemplate spworkflowTemplate2 = (SPWorkflowTemplate)o2;
			if (spworkflowTemplate == null && spworkflowTemplate2 == null)
			{
				return 0;
			}
			if (spworkflowTemplate == null)
			{
				return -1;
			}
			if (spworkflowTemplate2 == null)
			{
				return 1;
			}
			return spworkflowTemplate.TemplateIdSet.TemplateId.CompareTo(spworkflowTemplate2.TemplateIdSet.TemplateId);
		}

		// Token: 0x06017434 RID: 95284 RVA: 0x008E3857 File Offset: 0x008E1A57
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public object Clone()
		{
			return base.MemberwiseClone();
		}

		// Token: 0x17006F28 RID: 28456
		// (get) Token: 0x06017435 RID: 95285 RVA: 0x008E385F File Offset: 0x008E1A5F
		// (set) Token: 0x06017436 RID: 95286 RVA: 0x008E3867 File Offset: 0x008E1A67
		internal bool IsPrivateTemplate
		{
			get
			{
				return this.m_isPrivateTemplate;
			}
			set
			{
				this.m_isPrivateTemplate = value;
			}
		}

		// Token: 0x0400F0BC RID: 61628
		private const int k_cchNameMax = 255;

		// Token: 0x0400F0BD RID: 61629
		[Persisted]
		private SPWorkflowTemplateIdSet m_templateIdSet;

		// Token: 0x0400F0BE RID: 61630
		[Persisted]
		internal SPWorkflowAssociationCollection.Configuration m_configuration;

		// Token: 0x0400F0BF RID: 61631
		internal string m_strName;

		// Token: 0x0400F0C0 RID: 61632
		[Persisted]
		internal string m_strDescription;

		// Token: 0x0400F0C1 RID: 61633
		[Persisted]
		private bool m_bAllowManual = true;

		// Token: 0x0400F0C2 RID: 61634
		[Persisted]
		internal SPBasePermissions m_bpermManual = SPBasePermissions.EditListItems;

		// Token: 0x0400F0C3 RID: 61635
		[Persisted]
		private bool m_bAutoStartCreate = true;

		// Token: 0x0400F0C4 RID: 61636
		[Persisted]
		private bool m_bAutoStartChange = true;

		// Token: 0x0400F0C5 RID: 61637
		[Persisted]
		private bool m_bStatusColumn = true;

		// Token: 0x0400F0C6 RID: 61638
		[Persisted]
		private bool m_bUseInstanceDataCompression = true;

		// Token: 0x0400F0C7 RID: 61639
		[Persisted]
		private bool m_bAllowAsyncManualStart;

		// Token: 0x0400F0C8 RID: 61640
		[Persisted]
		internal int m_autoCleanupDays = 60;

		// Token: 0x0400F0C9 RID: 61641
		[Persisted]
		private bool m_allowMultipleWorkflows;

		// Token: 0x0400F0CA RID: 61642
		[Persisted]
		private string m_associationUrl = "";

		// Token: 0x0400F0CB RID: 61643
		[Persisted]
		private string m_instantiationUrl = SPUtility.ContextLayoutsFolder + "/IniWrkflIp.aspx";

		// Token: 0x0400F0CC RID: 61644
		[Persisted]
		private string m_modificationUrl;

		// Token: 0x0400F0CD RID: 61645
		[Persisted]
		private string m_statusUrl = SPUtility.ContextLayoutsFolder + "/WrkStat.aspx";

		// Token: 0x0400F0CE RID: 61646
		[Persisted]
		private string m_strCTIDTask;

		// Token: 0x0400F0CF RID: 61647
		[Persisted]
		private bool m_bAllowDefaultContentApproval;

		// Token: 0x0400F0D0 RID: 61648
		[NonSerialized]
		private SPWorkflowTemplateCollection m_parentCollection;

		// Token: 0x0400F0D1 RID: 61649
		[NonSerialized]
		private SPContentTypeId[] m_taskContentTypes;

		// Token: 0x0400F0D2 RID: 61650
		private Hashtable m_htMetadata;

		// Token: 0x0400F0D3 RID: 61651
		[NonSerialized]
		private bool m_noTaskList;

		// Token: 0x0400F0D4 RID: 61652
		[NonSerialized]
		private bool m_noHistoryList;

		// Token: 0x0400F0D5 RID: 61653
		private int m_ownerID = -1;

		// Token: 0x0400F0D6 RID: 61654
		private StringCollection m_StatusChoices;

		// Token: 0x0400F0D7 RID: 61655
		private bool m_isPrivateTemplate;
	}
}
