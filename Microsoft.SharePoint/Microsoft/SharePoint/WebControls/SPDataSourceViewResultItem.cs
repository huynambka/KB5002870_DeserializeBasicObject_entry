using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Reflection;
using System.Security.Permissions;
using System.Web.Configuration;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Meetings;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200239C RID: 9116
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPDataSourceViewResultItem : ICustomTypeDescriptor
	{
		// Token: 0x17006AF0 RID: 27376
		// (get) Token: 0x060165CB RID: 91595 RVA: 0x0088F4B4 File Offset: 0x0088D6B4
		public SPDataSourceView DataSourceView
		{
			get
			{
				return this.dataSourceView;
			}
		}

		// Token: 0x17006AF1 RID: 27377
		// (get) Token: 0x060165CC RID: 91596 RVA: 0x0088F4BC File Offset: 0x0088D6BC
		public object ResultItem
		{
			get
			{
				return this.resultItem;
			}
		}

		// Token: 0x17006AF2 RID: 27378
		// (get) Token: 0x060165CD RID: 91597 RVA: 0x0088F4C4 File Offset: 0x0088D6C4
		public bool UseInternalName
		{
			get
			{
				return this.useInternalName;
			}
		}

		// Token: 0x17006AF3 RID: 27379
		// (get) Token: 0x060165CE RID: 91598 RVA: 0x0088F4CC File Offset: 0x0088D6CC
		public bool IncludeHidden
		{
			get
			{
				return this.includeHidden;
			}
		}

		// Token: 0x060165CF RID: 91599 RVA: 0x0088F4D4 File Offset: 0x0088D6D4
		public SPDataSourceViewResultItem(SPDataSourceView dataSourceView, object resultItem, string[] fieldList, bool useInternalName, bool includeHidden)
		{
			this.dataSourceView = dataSourceView;
			this.resultItem = resultItem;
			this.useInternalName = useInternalName;
			this.includeHidden = includeHidden;
			this.fieldList = fieldList;
		}

		// Token: 0x060165D0 RID: 91600 RVA: 0x0088F504 File Offset: 0x0088D704
		internal static Dictionary<string, SPDataSourceViewPropertyDescriptor> CreateDescriptorDictionary(FieldInfo[] fields)
		{
			Dictionary<string, SPDataSourceViewPropertyDescriptor> dictionary = new Dictionary<string, SPDataSourceViewPropertyDescriptor>();
			foreach (FieldInfo fieldInfo in fields)
			{
				Type fieldType = fieldInfo.FieldType;
				Type typeFromHandle = typeof(SPDataSourceViewPropertyDescriptor);
				if (fieldType == typeFromHandle)
				{
					SPDataSourceViewPropertyDescriptor spdataSourceViewPropertyDescriptor = (SPDataSourceViewPropertyDescriptor)fieldInfo.GetValue(null);
					dictionary.Add(spdataSourceViewPropertyDescriptor.ColumnNameLower, spdataSourceViewPropertyDescriptor);
				}
			}
			return dictionary;
		}

		// Token: 0x060165D1 RID: 91601 RVA: 0x0088F56C File Offset: 0x0088D76C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		global::System.ComponentModel.AttributeCollection ICustomTypeDescriptor.GetAttributes()
		{
			return TypeDescriptor.GetAttributes(this, true);
		}

		// Token: 0x060165D2 RID: 91602 RVA: 0x0088F575 File Offset: 0x0088D775
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		string ICustomTypeDescriptor.GetClassName()
		{
			return TypeDescriptor.GetClassName(this, true);
		}

		// Token: 0x060165D3 RID: 91603 RVA: 0x0088F57E File Offset: 0x0088D77E
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		string ICustomTypeDescriptor.GetComponentName()
		{
			return TypeDescriptor.GetComponentName(this, true);
		}

		// Token: 0x060165D4 RID: 91604 RVA: 0x0088F587 File Offset: 0x0088D787
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		TypeConverter ICustomTypeDescriptor.GetConverter()
		{
			return TypeDescriptor.GetConverter(this, true);
		}

		// Token: 0x060165D5 RID: 91605 RVA: 0x0088F590 File Offset: 0x0088D790
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		EventDescriptor ICustomTypeDescriptor.GetDefaultEvent()
		{
			return TypeDescriptor.GetDefaultEvent(this, true);
		}

		// Token: 0x060165D6 RID: 91606 RVA: 0x0088F599 File Offset: 0x0088D799
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		PropertyDescriptor ICustomTypeDescriptor.GetDefaultProperty()
		{
			return TypeDescriptor.GetDefaultProperty(this, true);
		}

		// Token: 0x060165D7 RID: 91607 RVA: 0x0088F5A2 File Offset: 0x0088D7A2
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		object ICustomTypeDescriptor.GetEditor(Type editorBaseType)
		{
			return TypeDescriptor.GetEditor(this, editorBaseType, true);
		}

		// Token: 0x060165D8 RID: 91608 RVA: 0x0088F5AC File Offset: 0x0088D7AC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		EventDescriptorCollection ICustomTypeDescriptor.GetEvents()
		{
			return TypeDescriptor.GetEvents(this, true);
		}

		// Token: 0x060165D9 RID: 91609 RVA: 0x0088F5B5 File Offset: 0x0088D7B5
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		EventDescriptorCollection ICustomTypeDescriptor.GetEvents(Attribute[] attributes)
		{
			return TypeDescriptor.GetEvents(this, attributes, true);
		}

		// Token: 0x060165DA RID: 91610 RVA: 0x0088F5BF File Offset: 0x0088D7BF
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		object ICustomTypeDescriptor.GetPropertyOwner(PropertyDescriptor descriptor)
		{
			return this;
		}

		// Token: 0x060165DB RID: 91611 RVA: 0x0088F5C4 File Offset: 0x0088D7C4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties()
		{
			if (this.DataSourceView.PropertyDescriptorCache != null)
			{
				return this.DataSourceView.PropertyDescriptorCache;
			}
			PropertyDescriptorCollection propertyDescriptorCollection = new PropertyDescriptorCollection(null);
			if (this.ResultItem is SPListItem)
			{
				SPListItem splistItem = this.ResultItem as SPListItem;
				if (this.fieldList == null)
				{
					using (IEnumerator enumerator = splistItem.Fields.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							object obj = enumerator.Current;
							SPField spfield = (SPField)obj;
							if (this.includeHidden || !SPDataSourceView.IsFieldExcluded(spfield))
							{
								string valueForUICulture = spfield.TitleResource.GetValueForUICulture(splistItem.Web.UICulture);
								string text = (this.UseInternalName ? spfield.InternalName : valueForUICulture);
								SPDataSourceViewPropertyDescriptor spdataSourceViewPropertyDescriptor = new SPDataSourceViewPropertyDescriptor(text, SPDataSourceViewResultItem.GetListItemFieldType(splistItem.Fields, splistItem, valueForUICulture));
								propertyDescriptorCollection.Add(spdataSourceViewPropertyDescriptor);
							}
						}
						goto IL_0129;
					}
				}
				for (int i = 0; i < this.fieldList.Length; i++)
				{
					if (this.fieldList[i] != null)
					{
						string text2 = this.fieldList[i];
						SPDataSourceViewPropertyDescriptor spdataSourceViewPropertyDescriptor2 = new SPDataSourceViewPropertyDescriptor(text2, SPDataSourceViewResultItem.GetListItemFieldType(splistItem.Fields, splistItem, text2));
						propertyDescriptorCollection.Add(spdataSourceViewPropertyDescriptor2);
					}
				}
				IL_0129:
				using (Dictionary<string, SPDataSourceViewPropertyDescriptor>.Enumerator enumerator2 = SPDataSourceViewResultItem.SPListItemSystemProperties.DescriptorDictionary.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						KeyValuePair<string, SPDataSourceViewPropertyDescriptor> keyValuePair = enumerator2.Current;
						propertyDescriptorCollection.Add(keyValuePair.Value);
					}
					goto IL_0216;
				}
			}
			if (this.ResultItem is SPWeb)
			{
				using (Dictionary<string, SPDataSourceViewPropertyDescriptor>.Enumerator enumerator3 = SPDataSourceViewResultItem.SPWebSystemProperties.DescriptorDictionary.GetEnumerator())
				{
					while (enumerator3.MoveNext())
					{
						KeyValuePair<string, SPDataSourceViewPropertyDescriptor> keyValuePair2 = enumerator3.Current;
						propertyDescriptorCollection.Add(keyValuePair2.Value);
					}
					goto IL_0216;
				}
			}
			if (this.ResultItem is SPList)
			{
				using (Dictionary<string, SPDataSourceViewPropertyDescriptor>.Enumerator enumerator4 = SPDataSourceViewResultItem.SPListSystemProperties.DescriptorDictionary.GetEnumerator())
				{
					while (enumerator4.MoveNext())
					{
						KeyValuePair<string, SPDataSourceViewPropertyDescriptor> keyValuePair3 = enumerator4.Current;
						propertyDescriptorCollection.Add(keyValuePair3.Value);
					}
					goto IL_0216;
				}
			}
			throw new InvalidOperationException(SPResource.GetString("ObjectTypeNotCompatibleWithSPDataSourceViewResultItem", new object[0]));
			IL_0216:
			if (this.DataSourceView.IsResultItemSchemaHomogeneous)
			{
				this.DataSourceView.PropertyDescriptorCache = propertyDescriptorCollection;
			}
			return propertyDescriptorCollection;
		}

		// Token: 0x060165DC RID: 91612 RVA: 0x0088F838 File Offset: 0x0088DA38
		internal PropertyDescriptorCollection GetPropertyCollection()
		{
			return ((ICustomTypeDescriptor)this).GetProperties();
		}

		// Token: 0x060165DD RID: 91613 RVA: 0x0088F840 File Offset: 0x0088DA40
		internal static Type GetListItemFieldType(SPFieldCollection fields, SPListItem listItem, string fieldName)
		{
			if (SPDataSource.IsSystemPropertyName(fieldName))
			{
				PropertyDescriptor propertyDescriptor = SPDataSourceViewResultItem.SPListItemSystemProperties.DescriptorDictionary[fieldName.ToLower(CultureInfo.InvariantCulture)];
				if (propertyDescriptor == null)
				{
					throw new InvalidOperationException(SPResource.GetString("TheSpecifiedPropertyNameDoesNotExist", new object[] { fieldName }));
				}
				return propertyDescriptor.PropertyType;
			}
			else
			{
				Type fieldValueType = fields.GetField(fieldName).FieldValueType;
				if (fieldValueType != null)
				{
					return fieldValueType;
				}
				try
				{
					object value = listItem.GetValue(fieldName, false);
					if (value != null)
					{
						return value.GetType();
					}
				}
				catch (ArgumentException)
				{
				}
				return typeof(object);
			}
		}

		// Token: 0x060165DE RID: 91614 RVA: 0x0088F8E4 File Offset: 0x0088DAE4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties(Attribute[] attribute)
		{
			return ((ICustomTypeDescriptor)this).GetProperties();
		}

		// Token: 0x0400E456 RID: 58454
		private SPDataSourceView dataSourceView;

		// Token: 0x0400E457 RID: 58455
		private object resultItem;

		// Token: 0x0400E458 RID: 58456
		private bool useInternalName;

		// Token: 0x0400E459 RID: 58457
		private bool includeHidden;

		// Token: 0x0400E45A RID: 58458
		private string[] fieldList;

		// Token: 0x0200239D RID: 9117
		internal class PropertyName
		{
			// Token: 0x17006AF4 RID: 27380
			// (get) Token: 0x060165DF RID: 91615 RVA: 0x0088F8EC File Offset: 0x0088DAEC
			internal string Name
			{
				get
				{
					return this.name;
				}
			}

			// Token: 0x17006AF5 RID: 27381
			// (get) Token: 0x060165E0 RID: 91616 RVA: 0x0088F8F4 File Offset: 0x0088DAF4
			internal string NameLower
			{
				get
				{
					return this.nameLower;
				}
			}

			// Token: 0x060165E1 RID: 91617 RVA: 0x0088F8FC File Offset: 0x0088DAFC
			internal PropertyName(string name)
			{
				this.name = name;
				this.nameLower = name.ToLower(CultureInfo.InvariantCulture);
			}

			// Token: 0x0400E45B RID: 58459
			private string name;

			// Token: 0x0400E45C RID: 58460
			private string nameLower;
		}

		// Token: 0x0200239E RID: 9118
		internal class SPListItemSystemProperties
		{
			// Token: 0x0400E45D RID: 58461
			public static readonly SPDataSourceViewPropertyDescriptor Attachments = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Attachments", typeof(SPAttachmentCollection));

			// Token: 0x0400E45E RID: 58462
			public static readonly SPDataSourceViewPropertyDescriptor Audit = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Audit", typeof(SPAudit));

			// Token: 0x0400E45F RID: 58463
			public static readonly SPDataSourceViewPropertyDescriptor CopyDestinations = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "CopyDestinations", typeof(SPCopyDestinationCollection));

			// Token: 0x0400E460 RID: 58464
			public static readonly SPDataSourceViewPropertyDescriptor CopyFieldMask = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "CopyFieldMask", typeof(SPCopyFieldMask));

			// Token: 0x0400E461 RID: 58465
			public static readonly SPDataSourceViewPropertyDescriptor CopySource = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "CopySource", typeof(string));

			// Token: 0x0400E462 RID: 58466
			public static readonly SPDataSourceViewPropertyDescriptor EffectiveBasePermissions = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "EffectiveBasePermissions", typeof(SPBasePermissions));

			// Token: 0x0400E463 RID: 58467
			public static readonly SPDataSourceViewPropertyDescriptor Fields = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Fields", typeof(SPFieldCollection));

			// Token: 0x0400E464 RID: 58468
			public static readonly SPDataSourceViewPropertyDescriptor File = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "File", typeof(SPFile));

			// Token: 0x0400E465 RID: 58469
			public static readonly SPDataSourceViewPropertyDescriptor FileSystemObjectType = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "FileSystemObjectType", typeof(SPFileSystemObjectType));

			// Token: 0x0400E466 RID: 58470
			public static readonly SPDataSourceViewPropertyDescriptor FirstUniqueAncestor = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "FirstUniqueAncestor", typeof(ISecurableObject));

			// Token: 0x0400E467 RID: 58471
			public static readonly SPDataSourceViewPropertyDescriptor Folder = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Folder", typeof(SPFolder));

			// Token: 0x0400E468 RID: 58472
			public static readonly SPDataSourceViewPropertyDescriptor HasUniqueRoleAssignments = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "HasUniqueRoleAssignments", typeof(bool));

			// Token: 0x0400E469 RID: 58473
			public static readonly SPDataSourceViewPropertyDescriptor ID = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "ID", typeof(int));

			// Token: 0x0400E46A RID: 58474
			public static readonly SPDataSourceViewPropertyDescriptor Index = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Index", typeof(int));

			// Token: 0x0400E46B RID: 58475
			public static readonly SPDataSourceViewPropertyDescriptor IsNew = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "IsNew", typeof(bool));

			// Token: 0x0400E46C RID: 58476
			public static readonly SPDataSourceViewPropertyDescriptor ListItems = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "ListItems", typeof(SPListItemCollection));

			// Token: 0x0400E46D RID: 58477
			public static readonly SPDataSourceViewPropertyDescriptor ModerationInformation = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "ModerationInformation", typeof(SPModerationInformation));

			// Token: 0x0400E46E RID: 58478
			public static readonly SPDataSourceViewPropertyDescriptor Name = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Name", typeof(string));

			// Token: 0x0400E46F RID: 58479
			public static readonly SPDataSourceViewPropertyDescriptor ParentList = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "ParentList", typeof(SPList));

			// Token: 0x0400E470 RID: 58480
			public static readonly SPDataSourceViewPropertyDescriptor Properties = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Properties", typeof(Hashtable));

			// Token: 0x0400E471 RID: 58481
			public static readonly SPDataSourceViewPropertyDescriptor RecurrenceID = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "RecurrenceID", typeof(string));

			// Token: 0x0400E472 RID: 58482
			public static readonly SPDataSourceViewPropertyDescriptor ReusableAcl = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "ReusableAcl", typeof(SPReusableAcl));

			// Token: 0x0400E473 RID: 58483
			public static readonly SPDataSourceViewPropertyDescriptor RoleAssignments = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "RoleAssignments", typeof(SPRoleAssignmentCollection));

			// Token: 0x0400E474 RID: 58484
			public static readonly SPDataSourceViewPropertyDescriptor Title = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Title", typeof(string));

			// Token: 0x0400E475 RID: 58485
			public static readonly SPDataSourceViewPropertyDescriptor ToDoTasks = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "ToDoTasks", typeof(SPWorkflowTaskCollection));

			// Token: 0x0400E476 RID: 58486
			public static readonly SPDataSourceViewPropertyDescriptor UniqueId = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "UniqueId", typeof(Guid));

			// Token: 0x0400E477 RID: 58487
			public static readonly SPDataSourceViewPropertyDescriptor Url = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Url", typeof(string));

			// Token: 0x0400E478 RID: 58488
			public static readonly SPDataSourceViewPropertyDescriptor Versions = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Versions", typeof(SPListItemVersionCollection));

			// Token: 0x0400E479 RID: 58489
			public static readonly SPDataSourceViewPropertyDescriptor Web = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Web", typeof(SPWeb));

			// Token: 0x0400E47A RID: 58490
			public static readonly SPDataSourceViewPropertyDescriptor Workflows = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Workflows", typeof(SPWorkflowCollection));

			// Token: 0x0400E47B RID: 58491
			public static readonly SPDataSourceViewPropertyDescriptor Xml = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Xml", typeof(string));

			// Token: 0x0400E47C RID: 58492
			public static readonly SPDataSourceViewPropertyDescriptor HasAttachments = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "HasAttachments", typeof(bool));

			// Token: 0x0400E47D RID: 58493
			public static readonly SPDataSourceViewPropertyDescriptor HasFile = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "HasFile", typeof(bool));

			// Token: 0x0400E47E RID: 58494
			public static Dictionary<string, SPDataSourceViewPropertyDescriptor> DescriptorDictionary = SPDataSourceViewResultItem.CreateDescriptorDictionary(typeof(SPDataSourceViewResultItem.SPListItemSystemProperties).GetFields());
		}

		// Token: 0x0200239F RID: 9119
		internal class SPWebSystemProperties
		{
			// Token: 0x0400E47F RID: 58495
			public static readonly SPDataSourceViewPropertyDescriptor Alerts = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Alerts", typeof(SPAlertCollection));

			// Token: 0x0400E480 RID: 58496
			public static readonly SPDataSourceViewPropertyDescriptor AllowAnonymousAccess = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "AllowAnonymousAccess", typeof(bool));

			// Token: 0x0400E481 RID: 58497
			public static readonly SPDataSourceViewPropertyDescriptor AllowGlobalCatalog = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "AllowGlobalCatalog", typeof(bool));

			// Token: 0x0400E482 RID: 58498
			public static readonly SPDataSourceViewPropertyDescriptor AllowP2P = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "AllowP2P", typeof(bool));

			// Token: 0x0400E483 RID: 58499
			public static readonly SPDataSourceViewPropertyDescriptor AllProperties = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "AllProperties", typeof(Hashtable));

			// Token: 0x0400E484 RID: 58500
			public static readonly SPDataSourceViewPropertyDescriptor AllUsers = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "AllUsers", typeof(SPUserCollection));

			// Token: 0x0400E485 RID: 58501
			public static readonly SPDataSourceViewPropertyDescriptor AlternateCssUrl = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "AlternateCssUrl", typeof(string));

			// Token: 0x0400E486 RID: 58502
			public static readonly SPDataSourceViewPropertyDescriptor AlternateHeader = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "AlternateHeader", typeof(string));

			// Token: 0x0400E487 RID: 58503
			public static readonly SPDataSourceViewPropertyDescriptor AnonymousPermMask64 = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "AnonymousPermMask64", typeof(SPBasePermissions));

			// Token: 0x0400E488 RID: 58504
			public static readonly SPDataSourceViewPropertyDescriptor AnonymousState = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "AnonymousState", typeof(SPWeb.WebAnonymousState));

			// Token: 0x0400E489 RID: 58505
			public static readonly SPDataSourceViewPropertyDescriptor Audit = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Audit", typeof(SPAudit));

			// Token: 0x0400E48A RID: 58506
			public static readonly SPDataSourceViewPropertyDescriptor AuthenticationMode = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "AuthenticationMode", typeof(AuthenticationMode));

			// Token: 0x0400E48B RID: 58507
			public static readonly SPDataSourceViewPropertyDescriptor Author = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Author", typeof(SPUser));

			// Token: 0x0400E48C RID: 58508
			public static readonly SPDataSourceViewPropertyDescriptor AvailableContentTypes = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "AvailableContentTypes", typeof(SPContentTypeCollection));

			// Token: 0x0400E48D RID: 58509
			public static readonly SPDataSourceViewPropertyDescriptor AvailableFields = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "AvailableFields", typeof(SPFieldCollection));

			// Token: 0x0400E48E RID: 58510
			public static readonly SPDataSourceViewPropertyDescriptor Configuration = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Configuration", typeof(short));

			// Token: 0x0400E48F RID: 58511
			public static readonly SPDataSourceViewPropertyDescriptor ContentTypes = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "ContentTypes", typeof(SPContentTypeCollection));

			// Token: 0x0400E490 RID: 58512
			public static readonly SPDataSourceViewPropertyDescriptor Context = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Context", typeof(SPContext));

			// Token: 0x0400E491 RID: 58513
			public static readonly SPDataSourceViewPropertyDescriptor Created = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Created", typeof(DateTime));

			// Token: 0x0400E492 RID: 58514
			public static readonly SPDataSourceViewPropertyDescriptor CurrencyLocaleID = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "CurrencyLocaleID", typeof(int));

			// Token: 0x0400E493 RID: 58515
			public static readonly SPDataSourceViewPropertyDescriptor CurrentChangeToken = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "CurrentChangeToken", typeof(SPChangeToken));

			// Token: 0x0400E494 RID: 58516
			public static readonly SPDataSourceViewPropertyDescriptor CurrentUser = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "CurrentUser", typeof(SPUser));

			// Token: 0x0400E495 RID: 58517
			public static readonly SPDataSourceViewPropertyDescriptor CustomizationMode = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "CustomizationMode", typeof(bool));

			// Token: 0x0400E496 RID: 58518
			public static readonly SPDataSourceViewPropertyDescriptor CustomJSUrl = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "CustomJSUrl", typeof(string));

			// Token: 0x0400E497 RID: 58519
			public static readonly SPDataSourceViewPropertyDescriptor DataRetrievalServicesSettings = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "DataRetrievalServicesSettings", typeof(SPDataRetrievalServicesSettings));

			// Token: 0x0400E498 RID: 58520
			public static readonly SPDataSourceViewPropertyDescriptor DefaultUrl = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "DefaultUrl", typeof(string));

			// Token: 0x0400E499 RID: 58521
			public static readonly SPDataSourceViewPropertyDescriptor Description = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Description", typeof(string));

			// Token: 0x0400E49A RID: 58522
			public static readonly SPDataSourceViewPropertyDescriptor DocTemplates = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "DocTemplates", typeof(SPDocTemplateCollection));

			// Token: 0x0400E49B RID: 58523
			public static readonly SPDataSourceViewPropertyDescriptor EffectiveBasePermissions = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "EffectiveBasePermissions", typeof(SPBasePermissions));

			// Token: 0x0400E49C RID: 58524
			public static readonly SPDataSourceViewPropertyDescriptor EffectivePresenceEnabled = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "EffectivePresenceEnabled", typeof(bool));

			// Token: 0x0400E49D RID: 58525
			public static readonly SPDataSourceViewPropertyDescriptor EventHandlersEnabled = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "EventHandlersEnabled", typeof(bool));

			// Token: 0x0400E49E RID: 58526
			public static readonly SPDataSourceViewPropertyDescriptor EventReceivers = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "EventReceivers", typeof(SPEventReceiverDefinitionCollection));

			// Token: 0x0400E49F RID: 58527
			public static readonly SPDataSourceViewPropertyDescriptor ExecuteUrl = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "ExecuteUrl", typeof(string));

			// Token: 0x0400E4A0 RID: 58528
			public static readonly SPDataSourceViewPropertyDescriptor Exists = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Exists", typeof(bool));

			// Token: 0x0400E4A1 RID: 58529
			public static readonly SPDataSourceViewPropertyDescriptor ExternalSecurityProviderSetting = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "ExternalSecurityProviderSetting", typeof(string));

			// Token: 0x0400E4A2 RID: 58530
			public static readonly SPDataSourceViewPropertyDescriptor Features = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Features", typeof(SPFeatureCollection));

			// Token: 0x0400E4A3 RID: 58531
			public static readonly SPDataSourceViewPropertyDescriptor Fields = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Fields", typeof(SPFieldCollection));

			// Token: 0x0400E4A4 RID: 58532
			public static readonly SPDataSourceViewPropertyDescriptor FieldTypeDefinitionCollection = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "FieldTypeDefinitionCollection", typeof(SPFieldTypeDefinitionCollection));

			// Token: 0x0400E4A5 RID: 58533
			public static readonly SPDataSourceViewPropertyDescriptor Files = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Files", typeof(SPFileCollection));

			// Token: 0x0400E4A6 RID: 58534
			public static readonly SPDataSourceViewPropertyDescriptor FirstUniqueAncestor = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "FirstUniqueAncestor", typeof(ISecurableObject));

			// Token: 0x0400E4A7 RID: 58535
			public static readonly SPDataSourceViewPropertyDescriptor FirstUniqueAncestorWeb = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "FirstUniqueAncestorWeb", typeof(SPWeb));

			// Token: 0x0400E4A8 RID: 58536
			public static readonly SPDataSourceViewPropertyDescriptor FirstUniqueRoleDefinitionWeb = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "FirstUniqueRoleDefinitionWeb", typeof(SPWeb));

			// Token: 0x0400E4A9 RID: 58537
			public static readonly SPDataSourceViewPropertyDescriptor Folders = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Folders", typeof(SPFolderCollection));

			// Token: 0x0400E4AA RID: 58538
			public static readonly SPDataSourceViewPropertyDescriptor Groups = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Groups", typeof(SPGroupCollection));

			// Token: 0x0400E4AB RID: 58539
			public static readonly SPDataSourceViewPropertyDescriptor HasExternalSecurityProvider = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "HasExternalSecurityProvider", typeof(bool));

			// Token: 0x0400E4AC RID: 58540
			public static readonly SPDataSourceViewPropertyDescriptor HasUniquePerm = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "HasUniquePerm", typeof(bool));

			// Token: 0x0400E4AD RID: 58541
			public static readonly SPDataSourceViewPropertyDescriptor HasUniqueRoleAssignments = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "HasUniqueRoleAssignments", typeof(bool));

			// Token: 0x0400E4AE RID: 58542
			public static readonly SPDataSourceViewPropertyDescriptor HasUniqueRoleDefinitions = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "HasUniqueRoleDefinitions", typeof(bool));

			// Token: 0x0400E4AF RID: 58543
			public static readonly SPDataSourceViewPropertyDescriptor ID = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "ID", typeof(Guid));

			// Token: 0x0400E4B0 RID: 58544
			public static readonly SPDataSourceViewPropertyDescriptor IgnoreCheckOutLock = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "IgnoreCheckOutLock", typeof(bool));

			// Token: 0x0400E4B1 RID: 58545
			public static readonly SPDataSourceViewPropertyDescriptor IncludeSupportingFolders = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "IncludeSupportingFolders", typeof(bool));

			// Token: 0x0400E4B2 RID: 58546
			public static readonly SPDataSourceViewPropertyDescriptor IsADAccountCreationMode = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "IsADAccountCreationMode", typeof(bool));

			// Token: 0x0400E4B3 RID: 58547
			public static readonly SPDataSourceViewPropertyDescriptor IsADEmailEnabled = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "IsADEmailEnabled", typeof(bool));

			// Token: 0x0400E4B4 RID: 58548
			public static readonly SPDataSourceViewPropertyDescriptor IsParsingWebPartPage = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "IsParsingWebPartPage", typeof(bool));

			// Token: 0x0400E4B5 RID: 58549
			public static readonly SPDataSourceViewPropertyDescriptor IsRootWeb = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "IsRootWeb", typeof(bool));

			// Token: 0x0400E4B6 RID: 58550
			public static readonly SPDataSourceViewPropertyDescriptor Language = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Language", typeof(uint));

			// Token: 0x0400E4B7 RID: 58551
			public static readonly SPDataSourceViewPropertyDescriptor LastItemModifiedDate = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "LastItemModifiedDate", typeof(DateTime));

			// Token: 0x0400E4B8 RID: 58552
			public static readonly SPDataSourceViewPropertyDescriptor Lists = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Lists", typeof(SPListCollection));

			// Token: 0x0400E4B9 RID: 58553
			public static readonly SPDataSourceViewPropertyDescriptor ListTemplates = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "ListTemplates", typeof(SPListTemplateCollection));

			// Token: 0x0400E4BA RID: 58554
			public static readonly SPDataSourceViewPropertyDescriptor Locale = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Locale", typeof(CultureInfo));

			// Token: 0x0400E4BB RID: 58555
			public static readonly SPDataSourceViewPropertyDescriptor MasterUrl = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "MasterUrl", typeof(string));

			// Token: 0x0400E4BC RID: 58556
			public static readonly SPDataSourceViewPropertyDescriptor CustomMasterUrl = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "CustomMasterUrl", typeof(string));

			// Token: 0x0400E4BD RID: 58557
			public static readonly SPDataSourceViewPropertyDescriptor MeetingCount = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "MeetingCount", typeof(short));

			// Token: 0x0400E4BE RID: 58558
			public static readonly SPDataSourceViewPropertyDescriptor MeetingInformation = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "MeetingInformation", typeof(SPMeeting));

			// Token: 0x0400E4BF RID: 58559
			public static readonly SPDataSourceViewPropertyDescriptor Modules = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Modules", typeof(SPModuleCollection));

			// Token: 0x0400E4C0 RID: 58560
			public static readonly SPDataSourceViewPropertyDescriptor Name = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Name", typeof(string));

			// Token: 0x0400E4C1 RID: 58561
			public static readonly SPDataSourceViewPropertyDescriptor ParentWeb = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "ParentWeb", typeof(SPWeb));

			// Token: 0x0400E4C2 RID: 58562
			public static readonly SPDataSourceViewPropertyDescriptor ParentWebId = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "ParentWebId", typeof(Guid));

			// Token: 0x0400E4C3 RID: 58563
			public static readonly SPDataSourceViewPropertyDescriptor Permissions = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Permissions", typeof(SPPermissionCollection));

			// Token: 0x0400E4C4 RID: 58564
			public static readonly SPDataSourceViewPropertyDescriptor PersonalizationMode = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "PersonalizationMode", typeof(bool));

			// Token: 0x0400E4C5 RID: 58565
			public static readonly SPDataSourceViewPropertyDescriptor PortalMember = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "PortalMember", typeof(bool));

			// Token: 0x0400E4C6 RID: 58566
			public static readonly SPDataSourceViewPropertyDescriptor PortalName = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "PortalName", typeof(string));

			// Token: 0x0400E4C7 RID: 58567
			public static readonly SPDataSourceViewPropertyDescriptor PortalSubscriptionUrl = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "PortalSubscriptionUrl", typeof(string));

			// Token: 0x0400E4C8 RID: 58568
			public static readonly SPDataSourceViewPropertyDescriptor PortalUrl = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "PortalUrl", typeof(string));

			// Token: 0x0400E4C9 RID: 58569
			public static readonly SPDataSourceViewPropertyDescriptor PresenceEnabled = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "PresenceEnabled", typeof(bool));

			// Token: 0x0400E4CA RID: 58570
			public static readonly SPDataSourceViewPropertyDescriptor Properties = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Properties", typeof(SPPropertyBag));

			// Token: 0x0400E4CB RID: 58571
			public static readonly SPDataSourceViewPropertyDescriptor RecycleBin = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "RecycleBin", typeof(SPRecycleBinItemCollection));

			// Token: 0x0400E4CC RID: 58572
			public static readonly SPDataSourceViewPropertyDescriptor RegionalSettings = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "RegionalSettings", typeof(SPRegionalSettings));

			// Token: 0x0400E4CD RID: 58573
			public static readonly SPDataSourceViewPropertyDescriptor ReusableAcl = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "ReusableAcl", typeof(SPReusableAcl));

			// Token: 0x0400E4CE RID: 58574
			public static readonly SPDataSourceViewPropertyDescriptor RoleAssignments = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "RoleAssignments", typeof(SPRoleAssignmentCollection));

			// Token: 0x0400E4CF RID: 58575
			public static readonly SPDataSourceViewPropertyDescriptor RoleDefinitions = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "RoleDefinitions", typeof(SPRoleDefinitionCollection));

			// Token: 0x0400E4D0 RID: 58576
			public static readonly SPDataSourceViewPropertyDescriptor Roles = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Roles", typeof(SPRoleCollection));

			// Token: 0x0400E4D1 RID: 58577
			public static readonly SPDataSourceViewPropertyDescriptor RootFolder = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "RootFolder", typeof(SPFolder));

			// Token: 0x0400E4D2 RID: 58578
			public static readonly SPDataSourceViewPropertyDescriptor SafeControls = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "SafeControls", typeof(SafeControls));

			// Token: 0x0400E4D3 RID: 58579
			public static readonly SPDataSourceViewPropertyDescriptor ServerNow = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "ServerNow", typeof(DateTime));

			// Token: 0x0400E4D4 RID: 58580
			public static readonly SPDataSourceViewPropertyDescriptor ServerRelativeUrl = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "ServerRelativeUrl", typeof(string));

			// Token: 0x0400E4D5 RID: 58581
			public static readonly SPDataSourceViewPropertyDescriptor Site = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Site", typeof(SPSite));

			// Token: 0x0400E4D6 RID: 58582
			public static readonly SPDataSourceViewPropertyDescriptor SiteGroups = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "SiteGroups", typeof(SPGroupCollection));

			// Token: 0x0400E4D7 RID: 58583
			public static readonly SPDataSourceViewPropertyDescriptor SiteUserInfoList = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "SiteUserInfoList", typeof(SPList));

			// Token: 0x0400E4D8 RID: 58584
			public static readonly SPDataSourceViewPropertyDescriptor SiteUsers = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "SiteUsers", typeof(SPUserCollection));

			// Token: 0x0400E4D9 RID: 58585
			public static readonly SPDataSourceViewPropertyDescriptor SyndicationEnabled = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "SyndicationEnabled", typeof(bool));

			// Token: 0x0400E4DA RID: 58586
			public static readonly SPDataSourceViewPropertyDescriptor Theme = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Theme", typeof(string));

			// Token: 0x0400E4DB RID: 58587
			public static readonly SPDataSourceViewPropertyDescriptor ThemeCssUrl = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "ThemeCssUrl", typeof(string));

			// Token: 0x0400E4DC RID: 58588
			public static readonly SPDataSourceViewPropertyDescriptor Title = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Title", typeof(string));

			// Token: 0x0400E4DD RID: 58589
			public static readonly SPDataSourceViewPropertyDescriptor TypeCache = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "TypeCache", typeof(TypeCache));

			// Token: 0x0400E4DE RID: 58590
			public static readonly SPDataSourceViewPropertyDescriptor Url = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Url", typeof(string));

			// Token: 0x0400E4DF RID: 58591
			public static readonly SPDataSourceViewPropertyDescriptor UserInfoListId = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "UserInfoListId", typeof(Guid));

			// Token: 0x0400E4E0 RID: 58592
			public static readonly SPDataSourceViewPropertyDescriptor UserIsSiteAdmin = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "UserIsSiteAdmin", typeof(bool));

			// Token: 0x0400E4E1 RID: 58593
			public static readonly SPDataSourceViewPropertyDescriptor UserIsWebAdmin = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "UserIsWebAdmin", typeof(bool));

			// Token: 0x0400E4E2 RID: 58594
			public static readonly SPDataSourceViewPropertyDescriptor Users = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Users", typeof(SPUserCollection));

			// Token: 0x0400E4E3 RID: 58595
			public static readonly SPDataSourceViewPropertyDescriptor ViewMode = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "ViewMode", typeof(bool));

			// Token: 0x0400E4E4 RID: 58596
			public static readonly SPDataSourceViewPropertyDescriptor ViewStyles = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "ViewStyles", typeof(SPViewStyleCollection));

			// Token: 0x0400E4E5 RID: 58597
			public static readonly SPDataSourceViewPropertyDescriptor Webs = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Webs", typeof(SPWebCollection));

			// Token: 0x0400E4E6 RID: 58598
			public static readonly SPDataSourceViewPropertyDescriptor WebTemplate = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "WebTemplate", typeof(string));

			// Token: 0x0400E4E7 RID: 58599
			public static readonly SPDataSourceViewPropertyDescriptor WebTemplateId = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "WebTemplateId", typeof(int));

			// Token: 0x0400E4E8 RID: 58600
			public static Dictionary<string, SPDataSourceViewPropertyDescriptor> DescriptorDictionary = SPDataSourceViewResultItem.CreateDescriptorDictionary(typeof(SPDataSourceViewResultItem.SPWebSystemProperties).GetFields());
		}

		// Token: 0x020023A0 RID: 9120
		internal class SPListSystemProperties
		{
			// Token: 0x0400E4E9 RID: 58601
			public static readonly SPDataSourceViewPropertyDescriptor AlertTemplate = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "AlertTemplate", typeof(SPAlertTemplate));

			// Token: 0x0400E4EA RID: 58602
			public static readonly SPDataSourceViewPropertyDescriptor AllowContentTypes = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "AllowContentTypes", typeof(bool));

			// Token: 0x0400E4EB RID: 58603
			public static readonly SPDataSourceViewPropertyDescriptor AllowDeletion = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "AllowDeletion", typeof(bool));

			// Token: 0x0400E4EC RID: 58604
			public static readonly SPDataSourceViewPropertyDescriptor AllowMultiResponses = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "AllowMultiResponses", typeof(bool));

			// Token: 0x0400E4ED RID: 58605
			public static readonly SPDataSourceViewPropertyDescriptor AnonymousPermMask = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "AnonymousPermMask", typeof(SPRights));

			// Token: 0x0400E4EE RID: 58606
			public static readonly SPDataSourceViewPropertyDescriptor AnonymousPermMask64 = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "AnonymousPermMask64", typeof(SPBasePermissions));

			// Token: 0x0400E4EF RID: 58607
			public static readonly SPDataSourceViewPropertyDescriptor Audit = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Audit", typeof(SPAudit));

			// Token: 0x0400E4F0 RID: 58608
			public static readonly SPDataSourceViewPropertyDescriptor Author = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Author", typeof(SPUser));

			// Token: 0x0400E4F1 RID: 58609
			public static readonly SPDataSourceViewPropertyDescriptor BaseTemplate = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "BaseTemplate", typeof(SPListTemplateType));

			// Token: 0x0400E4F2 RID: 58610
			public static readonly SPDataSourceViewPropertyDescriptor BaseType = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "BaseType", typeof(SPBaseType));

			// Token: 0x0400E4F3 RID: 58611
			public static readonly SPDataSourceViewPropertyDescriptor CanReceiveEmail = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "CanReceiveEmail", typeof(bool));

			// Token: 0x0400E4F4 RID: 58612
			public static readonly SPDataSourceViewPropertyDescriptor ContentTypes = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "ContentTypes", typeof(SPContentTypeCollection));

			// Token: 0x0400E4F5 RID: 58613
			public static readonly SPDataSourceViewPropertyDescriptor ContentTypesEnabled = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "ContentTypesEnabled", typeof(bool));

			// Token: 0x0400E4F6 RID: 58614
			public static readonly SPDataSourceViewPropertyDescriptor Created = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Created", typeof(DateTime));

			// Token: 0x0400E4F7 RID: 58615
			public static readonly SPDataSourceViewPropertyDescriptor CurrentChangeToken = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "CurrentChangeToken", typeof(SPChangeToken));

			// Token: 0x0400E4F8 RID: 58616
			public static readonly SPDataSourceViewPropertyDescriptor DefaultView = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "DefaultView", typeof(SPView));

			// Token: 0x0400E4F9 RID: 58617
			public static readonly SPDataSourceViewPropertyDescriptor DefaultViewUrl = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "DefaultViewUrl", typeof(string));

			// Token: 0x0400E4FA RID: 58618
			public static readonly SPDataSourceViewPropertyDescriptor Description = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Description", typeof(string));

			// Token: 0x0400E4FB RID: 58619
			public static readonly SPDataSourceViewPropertyDescriptor Direction = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Direction", typeof(string));

			// Token: 0x0400E4FC RID: 58620
			public static readonly SPDataSourceViewPropertyDescriptor DraftVersionVisibility = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "DraftVersionVisibility", typeof(DraftVisibilityType));

			// Token: 0x0400E4FD RID: 58621
			public static readonly SPDataSourceViewPropertyDescriptor EffectiveBasePermissions = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "EffectiveBasePermissions", typeof(SPBasePermissions));

			// Token: 0x0400E4FE RID: 58622
			public static readonly SPDataSourceViewPropertyDescriptor EmailAlias = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "EmailAlias", typeof(string));

			// Token: 0x0400E4FF RID: 58623
			public static readonly SPDataSourceViewPropertyDescriptor EnableAssignToEmail = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "EnableAssignToEmail", typeof(bool));

			// Token: 0x0400E500 RID: 58624
			public static readonly SPDataSourceViewPropertyDescriptor EnableAttachments = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "EnableAttachments", typeof(bool));

			// Token: 0x0400E501 RID: 58625
			public static readonly SPDataSourceViewPropertyDescriptor EnableMinorVersions = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "EnableMinorVersions", typeof(bool));

			// Token: 0x0400E502 RID: 58626
			public static readonly SPDataSourceViewPropertyDescriptor EnableModeration = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "EnableModeration", typeof(bool));

			// Token: 0x0400E503 RID: 58627
			public static readonly SPDataSourceViewPropertyDescriptor EnableSyndication = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "EnableSyndication", typeof(bool));

			// Token: 0x0400E504 RID: 58628
			public static readonly SPDataSourceViewPropertyDescriptor EnableVersioning = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "EnableVersioning", typeof(bool));

			// Token: 0x0400E505 RID: 58629
			public static readonly SPDataSourceViewPropertyDescriptor EventReceivers = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "EventReceivers", typeof(SPEventReceiverDefinitionCollection));

			// Token: 0x0400E506 RID: 58630
			public static readonly SPDataSourceViewPropertyDescriptor EventSinkAssembly = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "EventSinkAssembly", typeof(string));

			// Token: 0x0400E507 RID: 58631
			public static readonly SPDataSourceViewPropertyDescriptor EventSinkClass = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "EventSinkClass", typeof(string));

			// Token: 0x0400E508 RID: 58632
			public static readonly SPDataSourceViewPropertyDescriptor EventSinkData = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "EventSinkData", typeof(string));

			// Token: 0x0400E509 RID: 58633
			public static readonly SPDataSourceViewPropertyDescriptor ExcludeFromTemplate = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "ExcludeFromTemplate", typeof(bool));

			// Token: 0x0400E50A RID: 58634
			public static readonly SPDataSourceViewPropertyDescriptor Fields = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Fields", typeof(SPFieldCollection));

			// Token: 0x0400E50B RID: 58635
			public static readonly SPDataSourceViewPropertyDescriptor FirstUniqueAncestor = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "FirstUniqueAncestor", typeof(ISecurableObject));

			// Token: 0x0400E50C RID: 58636
			public static readonly SPDataSourceViewPropertyDescriptor Flags = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Flags", typeof(uint));

			// Token: 0x0400E50D RID: 58637
			public static readonly SPDataSourceViewPropertyDescriptor ForceCheckout = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "ForceCheckout", typeof(bool));

			// Token: 0x0400E50E RID: 58638
			public static readonly SPDataSourceViewPropertyDescriptor Forms = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Forms", typeof(SPFormCollection));

			// Token: 0x0400E50F RID: 58639
			public static readonly SPDataSourceViewPropertyDescriptor HasExternalEmailHandler = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "HasExternalEmailHandler", typeof(bool));

			// Token: 0x0400E510 RID: 58640
			public static readonly SPDataSourceViewPropertyDescriptor HasUniqueRoleAssignments = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "HasUniqueRoleAssignments", typeof(bool));

			// Token: 0x0400E511 RID: 58641
			public static readonly SPDataSourceViewPropertyDescriptor Hidden = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Hidden", typeof(bool));

			// Token: 0x0400E512 RID: 58642
			public static readonly SPDataSourceViewPropertyDescriptor ID = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "ID", typeof(Guid));

			// Token: 0x0400E513 RID: 58643
			public static readonly SPDataSourceViewPropertyDescriptor ImageUrl = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "ImageUrl", typeof(string));

			// Token: 0x0400E514 RID: 58644
			public static readonly SPDataSourceViewPropertyDescriptor InternalName = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "InternalName", typeof(string));

			// Token: 0x0400E515 RID: 58645
			public static readonly SPDataSourceViewPropertyDescriptor ItemCount = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "ItemCount", typeof(int));

			// Token: 0x0400E516 RID: 58646
			public static readonly SPDataSourceViewPropertyDescriptor Items = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Items", typeof(SPListItemCollection));

			// Token: 0x0400E517 RID: 58647
			public static readonly SPDataSourceViewPropertyDescriptor LastItemDeletedDate = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "LastItemDeletedDate", typeof(DateTime));

			// Token: 0x0400E518 RID: 58648
			public static readonly SPDataSourceViewPropertyDescriptor LastItemModifiedDate = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "LastItemModifiedDate", typeof(DateTime));

			// Token: 0x0400E519 RID: 58649
			public static readonly SPDataSourceViewPropertyDescriptor Lists = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Lists", typeof(SPListCollection));

			// Token: 0x0400E51A RID: 58650
			public static readonly SPDataSourceViewPropertyDescriptor MultipleDataList = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "MultipleDataList", typeof(bool));

			// Token: 0x0400E51B RID: 58651
			public static readonly SPDataSourceViewPropertyDescriptor OnQuickLaunch = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "OnQuickLaunch", typeof(bool));

			// Token: 0x0400E51C RID: 58652
			public static readonly SPDataSourceViewPropertyDescriptor Ordered = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Ordered", typeof(bool));

			// Token: 0x0400E51D RID: 58653
			public static readonly SPDataSourceViewPropertyDescriptor ParentWeb = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "ParentWeb", typeof(SPWeb));

			// Token: 0x0400E51E RID: 58654
			public static readonly SPDataSourceViewPropertyDescriptor ParentWebUrl = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "ParentWebUrl", typeof(string));

			// Token: 0x0400E51F RID: 58655
			public static readonly SPDataSourceViewPropertyDescriptor Permissions = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Permissions", typeof(SPPermissionCollection));

			// Token: 0x0400E520 RID: 58656
			public static readonly SPDataSourceViewPropertyDescriptor Properties = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Properties", typeof(Hashtable));

			// Token: 0x0400E521 RID: 58657
			public static readonly SPDataSourceViewPropertyDescriptor PropertiesXml = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "PropertiesXml", typeof(string));

			// Token: 0x0400E522 RID: 58658
			public static readonly SPDataSourceViewPropertyDescriptor ReadSecurity = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "ReadSecurity", typeof(int));

			// Token: 0x0400E523 RID: 58659
			public static readonly SPDataSourceViewPropertyDescriptor ReusableAcl = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "ReusableAcl", typeof(SPReusableAcl));

			// Token: 0x0400E524 RID: 58660
			public static readonly SPDataSourceViewPropertyDescriptor RoleAssignments = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "RoleAssignments", typeof(SPRoleAssignmentCollection));

			// Token: 0x0400E525 RID: 58661
			public static readonly SPDataSourceViewPropertyDescriptor RootFolder = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "RootFolder", typeof(SPFolder));

			// Token: 0x0400E526 RID: 58662
			public static readonly SPDataSourceViewPropertyDescriptor RootFolderUrl = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "RootFolderUrl", typeof(string));

			// Token: 0x0400E527 RID: 58663
			public static readonly SPDataSourceViewPropertyDescriptor SchemaXml = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "SchemaXml", typeof(string));

			// Token: 0x0400E528 RID: 58664
			public static readonly SPDataSourceViewPropertyDescriptor SendToLocationName = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "SendToLocationName", typeof(string));

			// Token: 0x0400E529 RID: 58665
			public static readonly SPDataSourceViewPropertyDescriptor SendToLocationUrl = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "SendToLocationUrl", typeof(string));

			// Token: 0x0400E52A RID: 58666
			public static readonly SPDataSourceViewPropertyDescriptor ShowUser = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "ShowUser", typeof(bool));

			// Token: 0x0400E52B RID: 58667
			public static readonly SPDataSourceViewPropertyDescriptor Title = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Title", typeof(string));

			// Token: 0x0400E52C RID: 58668
			public static readonly SPDataSourceViewPropertyDescriptor Version = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Version", typeof(int));

			// Token: 0x0400E52D RID: 58669
			public static readonly SPDataSourceViewPropertyDescriptor Views = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Views", typeof(SPViewCollection));

			// Token: 0x0400E52E RID: 58670
			public static readonly SPDataSourceViewPropertyDescriptor WorkflowAssociations = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "WorkflowAssociations", typeof(SPWorkflowAssociationCollection));

			// Token: 0x0400E52F RID: 58671
			public static readonly SPDataSourceViewPropertyDescriptor WriteSecurity = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "WriteSecurity", typeof(int));

			// Token: 0x0400E530 RID: 58672
			public static Dictionary<string, SPDataSourceViewPropertyDescriptor> DescriptorDictionary = SPDataSourceViewResultItem.CreateDescriptorDictionary(typeof(SPDataSourceViewResultItem.SPListSystemProperties).GetFields());
		}
	}
}
