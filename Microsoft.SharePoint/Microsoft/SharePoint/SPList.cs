using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Permissions;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web;
using System.Web.Configuration;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.Office.OpenWebApplication;
using Microsoft.SharePoint.Activities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.ClientSideComponent;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.DirectorySoap;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.JSGrid;
using Microsoft.SharePoint.JsonUtilities;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Meetings;
using Microsoft.SharePoint.MicroService.Internal;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.PageInstrumentation;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Sharing;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Utilities.Syndication;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.Webhooks;
using Microsoft.SharePoint.WebPartPages;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint
{
	// Token: 0x02000AE2 RID: 2786
	[SubsetCallableType(ForcePolymorphicForReturnTypes = true)]
	[ClientCallableType(Name = "List", ServerTypeId = "{D89F0B18-614E-4b4a-BAC0-FD6142B55448}", FactoryType = typeof(SPObjectFactory), ObjectUrlPathPropertyName = "Microsoft.SharePoint.SPObjectUrlPath.GetUrlPath", ObjectIdentityPropertyName = "CanonicalId", ObjectVersionPropertyName = "Version", EntityKeyPropertyNames = "ID", PatchUpdateMethodClientName = "Update", PutUpdateMethodClientName = "Update", DeleteMethodClientName = "DeleteObject", SampleUrl = "{apiroot}/web/lists({listid})", ETagPropertyName = "Version")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPList : SPSecurableObject
	{
		// Token: 0x06007589 RID: 30089 RVA: 0x00360B74 File Offset: 0x0035ED74
		internal SPList(SPListCollection lists, object[,] arrListProps, uint iRow)
		{
			this.m_Lists = lists;
			this.m_arrListProps = arrListProps;
			this.m_iRow = iRow;
			this.m_ListAttributesDict = new ListDictionary();
		}

		// Token: 0x17002219 RID: 8729
		// (get) Token: 0x0600758A RID: 30090 RVA: 0x00360BA3 File Offset: 0x0035EDA3
		public SPListCollection Lists
		{
			get
			{
				return this.m_Lists;
			}
		}

		// Token: 0x1700221A RID: 8730
		// (get) Token: 0x0600758B RID: 30091 RVA: 0x00360BAC File Offset: 0x0035EDAC
		[ClientCallable]
		public SPWeb ParentWeb
		{
			get
			{
				if (Microsoft.SharePoint.Utilities.SPUtility.StsCompareStrings(this.m_Lists.Web.ServerRelativeUrl, this.ParentWebUrl))
				{
					return this.m_Lists.Web;
				}
				if (this.m_parentWeb == null)
				{
					this.m_parentWeb = this.m_Lists.Web.Site.OpenWeb(this.ParentWebUrl);
				}
				return this.m_parentWeb;
			}
		}

		// Token: 0x1700221B RID: 8731
		// (get) Token: 0x0600758C RID: 30092 RVA: 0x00360C14 File Offset: 0x0035EE14
		[ClientCallable]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.ServerRelativeUrl)]
		public string ParentWebUrl
		{
			get
			{
				this.EnsurePropsFresh();
				return (string)this.m_arrListProps[(int)((UIntPtr)30), (int)((UIntPtr)this.m_iRow)];
			}
		}

		// Token: 0x1700221C RID: 8732
		// (get) Token: 0x0600758D RID: 30093 RVA: 0x00360C43 File Offset: 0x0035EE43
		[ClientCallable]
		public SPResourcePath ParentWebPath
		{
			get
			{
				return SPResourcePath.FromDecodedUrl(this.ParentWebUrl);
			}
		}

		// Token: 0x1700221D RID: 8733
		// (get) Token: 0x0600758E RID: 30094 RVA: 0x00360C50 File Offset: 0x0035EE50
		[ClientCallable]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		public SPFieldCollection Fields
		{
			get
			{
				if (this.m_Fields == null || this.m_Fields.IsDirty)
				{
					this.m_Fields = new SPFieldCollection(this);
				}
				return this.m_Fields;
			}
		}

		// Token: 0x0600758F RID: 30095 RVA: 0x00360C79 File Offset: 0x0035EE79
		internal void SetViewsAsDirty()
		{
			this.m_Views = null;
			this.m_LightweightViews = null;
		}

		// Token: 0x1700221E RID: 8734
		// (get) Token: 0x06007590 RID: 30096 RVA: 0x00360C89 File Offset: 0x0035EE89
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		[ClientCallable]
		public SPViewCollection Views
		{
			get
			{
				if (this.m_Views == null || this.m_Views.IsDirty)
				{
					this.m_Views = new SPViewCollection(this);
				}
				return this.m_Views;
			}
		}

		// Token: 0x1700221F RID: 8735
		// (get) Token: 0x06007591 RID: 30097 RVA: 0x00360CB4 File Offset: 0x0035EEB4
		[ClientCallable]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		public SPUserCustomActionCollection UserCustomActions
		{
			get
			{
				if (this.m_UserCustomActions == null)
				{
					SPUserCustomActionCollection spuserCustomActionCollection = new SPUserCustomActionCollection(this);
					this.m_UserCustomActions = spuserCustomActionCollection;
				}
				else
				{
					this.m_UserCustomActions.UnDirty(true);
				}
				return this.m_UserCustomActions;
			}
		}

		// Token: 0x06007592 RID: 30098 RVA: 0x00360CEB File Offset: 0x0035EEEB
		internal SPUserCustomActionCollection GetUserCustomActionsIfExists()
		{
			if (this.m_UserCustomActions == null && !this.HasListScopedUserCustomActions)
			{
				return null;
			}
			return this.UserCustomActions;
		}

		// Token: 0x17002220 RID: 8736
		// (get) Token: 0x06007593 RID: 30099 RVA: 0x00360D05 File Offset: 0x0035EF05
		// (set) Token: 0x06007594 RID: 30100 RVA: 0x00360D0D File Offset: 0x0035EF0D
		internal bool FullBlownView
		{
			get
			{
				return this.m_bFullBlownView;
			}
			set
			{
				this.m_bFullBlownView = value;
			}
		}

		// Token: 0x17002221 RID: 8737
		// (get) Token: 0x06007595 RID: 30101 RVA: 0x00360D18 File Offset: 0x0035EF18
		internal SPViewCollection LightweightViews
		{
			get
			{
				if (this.m_Views != null && !this.m_Views.IsDirty)
				{
					return this.m_Views;
				}
				if (this.m_LightweightViews == null || this.m_LightweightViews.IsDirty)
				{
					this.m_LightweightViews = new SPViewCollection(this, this.m_bFullBlownView, false);
				}
				return this.m_LightweightViews;
			}
		}

		// Token: 0x17002222 RID: 8738
		// (get) Token: 0x06007596 RID: 30102 RVA: 0x00360DF8 File Offset: 0x0035EFF8
		private static int MaxJsonLength
		{
			get
			{
				if (SPList.m_maxJsonLength > 0)
				{
					return SPList.m_maxJsonLength;
				}
				try
				{
					SPSecurity.RunWithElevatedPrivileges(delegate
					{
						Configuration configuration = WebConfigurationManager.OpenWebConfiguration("/");
						ULS.SendTraceTag(538469326U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "splist: Reading maxJsonLength from web.config {0}.", new object[] { configuration.FilePath });
						ScriptingJsonSerializationSection scriptingJsonSerializationSection = configuration.GetSection("system.web.extensions/scripting/webServices/jsonSerialization") as ScriptingJsonSerializationSection;
						SPList.m_maxJsonLength = scriptingJsonSerializationSection.MaxJsonLength;
						ULS.SendTraceTag(538469325U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "splist: Reading maxJsonLength from web.config successfully, value:{0}.", new object[] { SPList.m_maxJsonLength });
					});
				}
				catch (Exception ex)
				{
					SPList.m_maxJsonLength = 2097152;
					ULS.SendTraceTag(538469324U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "splist: A failure occurred while reading maxJsonLength from web.config, will use the default value {0}. Error:{1}", new object[]
					{
						SPList.m_maxJsonLength,
						ex.ToString()
					});
				}
				return SPList.m_maxJsonLength;
			}
		}

		// Token: 0x17002223 RID: 8739
		// (get) Token: 0x06007597 RID: 30103 RVA: 0x00360E90 File Offset: 0x0035F090
		internal IDictionary<Guid, SpecialFolderType> SpecialFolderInfo
		{
			get
			{
				if (this.m_specialFolderInfo == null)
				{
					this.m_specialFolderInfo = new Dictionary<Guid, SpecialFolderType>();
					Guid empty = Guid.Empty;
					Hashtable properties = this.RootFolder.Properties;
					if (properties != null)
					{
						SpecialFolderType[] array = new SpecialFolderType[]
						{
							SpecialFolderType.CameraRoll,
							SpecialFolderType.Desktop,
							SpecialFolderType.Documents,
							SpecialFolderType.Photos,
							SpecialFolderType.ScreenShots
						};
						foreach (SpecialFolderType specialFolderType in array)
						{
							SpecialFolderTypeInfo specialFolderTypeInfo = new SpecialFolderTypeInfo(specialFolderType);
							string text = properties[specialFolderTypeInfo.FolderGuidPropertyName] as string;
							if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out empty))
							{
								this.m_specialFolderInfo[empty] = specialFolderType;
							}
						}
					}
				}
				return this.m_specialFolderInfo;
			}
		}

		// Token: 0x17002224 RID: 8740
		// (get) Token: 0x06007598 RID: 30104 RVA: 0x00360F4B File Offset: 0x0035F14B
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		[ClientCallable]
		public SPFormCollection Forms
		{
			get
			{
				if (this.m_Forms == null || this.m_Forms.IsDirty)
				{
					this.m_Forms = new SPFormCollection(this);
				}
				return this.m_Forms;
			}
		}

		// Token: 0x17002225 RID: 8741
		// (get) Token: 0x06007599 RID: 30105 RVA: 0x00360F74 File Offset: 0x0035F174
		internal SPFormCollection LightWeightForms
		{
			get
			{
				if (this.m_Forms != null && !this.m_Forms.IsDirty)
				{
					return this.m_Forms;
				}
				if (this.m_LightweightForms == null || this.m_LightweightForms.IsDirty)
				{
					this.m_LightweightForms = new SPFormCollection(this, false);
				}
				return this.m_LightweightForms;
			}
		}

		// Token: 0x17002226 RID: 8742
		// (get) Token: 0x0600759A RID: 30106 RVA: 0x00360FC5 File Offset: 0x0035F1C5
		// (set) Token: 0x0600759B RID: 30107 RVA: 0x00360FF0 File Offset: 0x0035F1F0
		[ClientCallableProperty(SetProperty = false, ExcludeFromDefaultRetrieve = true)]
		public SPListDataSource DataSource
		{
			get
			{
				if (!this.m_bDataSourceInitialized)
				{
					if (this.HasExternalDataSource)
					{
						this.m_datasrc = SPExternalList.GetListDataSource(this);
					}
					this.m_bDataSourceInitialized = true;
				}
				return this.m_datasrc;
			}
			internal set
			{
				this.m_datasrc = value;
				this.m_datasrc.ParentList = this;
				this.m_bDataSourceInitialized = true;
			}
		}

		// Token: 0x17002227 RID: 8743
		// (get) Token: 0x0600759C RID: 30108 RVA: 0x0036100C File Offset: 0x0035F20C
		// (set) Token: 0x0600759D RID: 30109 RVA: 0x00361024 File Offset: 0x0035F224
		[ClientCallableProperty(SetProperty = false)]
		public bool HasExternalDataSource
		{
			get
			{
				return (this.Flags & 70368744177664UL) > 0UL;
			}
			internal set
			{
				if (value)
				{
					this.Flags |= 70368744177664UL;
				}
				else
				{
					this.Flags &= 18446673704965373951UL;
				}
				this.m_ListAttributesDict["HasExternalDataSource"] = value;
			}
		}

		// Token: 0x17002228 RID: 8744
		// (get) Token: 0x0600759E RID: 30110 RVA: 0x00361078 File Offset: 0x0035F278
		// (set) Token: 0x0600759F RID: 30111 RVA: 0x00361091 File Offset: 0x0035F291
		internal bool HasListScopedUserCustomActions
		{
			get
			{
				return 0UL != (this.Flags & 281474976710656UL);
			}
			set
			{
				if (value)
				{
					this.Flags |= 281474976710656UL;
				}
				else
				{
					this.Flags &= 18446462598732840959UL;
				}
				this.DirtyProps();
			}
		}

		// Token: 0x17002229 RID: 8745
		// (get) Token: 0x060075A0 RID: 30112 RVA: 0x003610CC File Offset: 0x0035F2CC
		// (set) Token: 0x060075A1 RID: 30113 RVA: 0x003610FA File Offset: 0x0035F2FA
		public virtual bool UseFormsForDisplay
		{
			get
			{
				object obj = this.Properties["vti_UseFormsForDisplay"];
				return obj == null || (int)obj != 0;
			}
			set
			{
				this.Properties["vti_UseFormsForDisplay"] = (value ? 1 : 0);
			}
		}

		// Token: 0x1700222A RID: 8746
		// (get) Token: 0x060075A2 RID: 30114 RVA: 0x00361118 File Offset: 0x0035F318
		public SPListItemCollection Items
		{
			[ClientCallableExceptionConstraint(FixedId = "c", ErrorType = typeof(SPQueryThrottledException), Condition = "There is a throttle failure.", ErrorCode = -2147024860)]
			get
			{
				SPFeatureUseProvider.LogFeatureUse("Content Management.Content.Lists.Items.Get");
				this.LogByTemplate(SPList.ListUsageKind.ItemsGet);
				return this.GetItems(new SPQuery
				{
					ViewAttributes = "Scope=\"Recursive\""
				});
			}
		}

		// Token: 0x060075A3 RID: 30115 RVA: 0x00361150 File Offset: 0x0035F350
		public SPListItemCollection GetItems(params string[] fields)
		{
			SPFeatureUseProvider.LogFeatureUse("Content Management.Content.Lists.Items.Filtered.Columns.Get");
			this.LogByTemplate(SPList.ListUsageKind.ItemsGet);
			if (fields == null)
			{
				throw new ArgumentNullException("fields");
			}
			StringBuilder stringBuilder = new StringBuilder();
			foreach (string text in fields)
			{
				if (text != null)
				{
					stringBuilder.Append("<FieldRef Name=\"" + text + "\"/>");
				}
			}
			return this.GetItems(new SPQuery
			{
				ViewAttributes = "Scope=\"Recursive\"",
				ViewFields = stringBuilder.ToString()
			});
		}

		// Token: 0x060075A4 RID: 30116 RVA: 0x003611DC File Offset: 0x0035F3DC
		public SPListItem AddItem()
		{
			SPQuery spquery = (this.HasExternalDataSource ? SPQuery.TrivialQueryExternalList : SPQuery.TrivialQuery);
			SPListItemCollection items = this.GetItems(spquery);
			return items.Add();
		}

		// Token: 0x1700222B RID: 8747
		// (get) Token: 0x060075A5 RID: 30117 RVA: 0x0036120C File Offset: 0x0035F40C
		[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.RESTful)]
		internal SPWebhookSubscriptionCollection Subscriptions
		{
			get
			{
				return new SPWebhookSubscriptionCollection(this);
			}
		}

		// Token: 0x060075A6 RID: 30118 RVA: 0x00361214 File Offset: 0x0035F414
		[PoundPercentUnsafe(Message = "Use AddItem(SPResourcePath, SPFileSystemObjectType, SPResourcePath) instead", ID = "cb5207ed-dd3e-4b49-a244-89c2c0847780")]
		public SPListItem AddItem(string folderUrl, SPFileSystemObjectType underlyingObjectType)
		{
			return this.AddItem(folderUrl, underlyingObjectType, null);
		}

		// Token: 0x060075A7 RID: 30119 RVA: 0x00361220 File Offset: 0x0035F420
		[PoundPercentUnsafe(Message = "Use AddItem(SPResourcePath, SPFileSystemObjectType, SPResourcePath) instead", ID = "5f4bc141-6227-4bd5-b29a-4b5abcfd581d")]
		public SPListItem AddItem(string folderUrl, SPFileSystemObjectType underlyingObjectType, string leafName)
		{
			if (!string.IsNullOrEmpty(folderUrl))
			{
				folderUrl = this.ParentWeb.GetServerRelativeUrlFromUrl(folderUrl);
			}
			SPQuery trivialQuery = SPQuery.TrivialQuery;
			SPListItemCollection items = this.GetItems(trivialQuery);
			return items.Add(folderUrl, underlyingObjectType, leafName);
		}

		// Token: 0x060075A8 RID: 30120 RVA: 0x0036125C File Offset: 0x0035F45C
		public SPListItem AddItem(SPResourcePath folderPath, SPFileSystemObjectType underlyingObjectType, SPResourcePath leafName)
		{
			if (!SPResourcePath.IsNullOrEmpty(folderPath))
			{
				folderPath = this.ParentWeb.GetServerRelativeUrlFromUrl(folderPath, true, false);
			}
			SPQuery trivialQuery = SPQuery.TrivialQuery;
			SPListItemCollection items = this.GetItems(trivialQuery);
			return items.Add(folderPath, underlyingObjectType, leafName);
		}

		// Token: 0x060075A9 RID: 30121 RVA: 0x00361298 File Offset: 0x0035F498
		[ClientCallableMethod(ClientMethodEndCodeSnippet = "ret.InitFromCreationInformation({0});")]
		[PoundPercentUnsafe(Message = "Use AddItemUsingPath(SPListItemCreationInformationUsingPath parameters) instead", ID = "92664b0f-4fb7-4e65-969a-55abaf610fbf")]
		internal SPListItem AddItem(SPListItemCreationInformation parameters)
		{
			SPQuery trivialQueryUtc = SPQuery.TrivialQueryUtc;
			SPListItemCollection items = this.GetItems(trivialQueryUtc);
			return items.Add(parameters);
		}

		// Token: 0x060075AA RID: 30122 RVA: 0x003612BC File Offset: 0x0035F4BC
		[ClientCallableMethod(ClientMethodEndCodeSnippet = "ret.InitFromCreationInformationUsingPath({0});", IsBeta = true)]
		internal SPListItem AddItemUsingPath(SPListItemCreationInformationUsingPath parameters)
		{
			SPQuery trivialQueryUtc = SPQuery.TrivialQueryUtc;
			SPListItemCollection items = this.GetItems(trivialQueryUtc);
			return items.Add(parameters);
		}

		// Token: 0x060075AB RID: 30123 RVA: 0x003612E0 File Offset: 0x0035F4E0
		[ClientCallableMethod(IsBeta = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
		[PoundPercentUnsafe(Message = "Use AddValidateUpdateItem(SPListItemCreationInformationUsingPath, List<SPListItemFormUpdateValue>, bool, string) instead", ID = "e8995275-93cd-4310-ab80-8124d918716c")]
		internal List<SPListItemFormUpdateValue> AddValidateUpdateItem(SPListItemCreationInformation listItemCreateInfo, [ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] List<SPListItemFormUpdateValue> formValues, bool bNewDocumentUpdate, string checkInComment)
		{
			SPListItem splistItem = this.AddItem(listItemCreateInfo);
			formValues = splistItem.ValidateUpdateListItem_Client(formValues, bNewDocumentUpdate, checkInComment);
			formValues.Add(new SPListItemFormUpdateValue
			{
				FieldName = "Id",
				FieldValue = splistItem.ID.ToString(),
				HasException = false,
				ErrorMessage = null
			});
			return formValues;
		}

		// Token: 0x060075AC RID: 30124 RVA: 0x0036133C File Offset: 0x0035F53C
		[ClientCallableMethod(Name = "AddValidateUpdateItemUsingPath", IsBeta = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
		internal List<SPListItemFormUpdateValue> AddValidateUpdateItem(SPListItemCreationInformationUsingPath listItemCreateInfo, [ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] List<SPListItemFormUpdateValue> formValues, bool bNewDocumentUpdate, string checkInComment)
		{
			SPListItem splistItem = this.AddItemUsingPath(listItemCreateInfo);
			formValues = splistItem.ValidateUpdateListItem_Client(formValues, bNewDocumentUpdate, checkInComment);
			formValues.Add(new SPListItemFormUpdateValue
			{
				FieldName = "Id",
				FieldValue = splistItem.ID.ToString(),
				HasException = false,
				ErrorMessage = null
			});
			return formValues;
		}

		// Token: 0x1700222C RID: 8748
		// (get) Token: 0x060075AD RID: 30125 RVA: 0x00361398 File Offset: 0x0035F598
		[ClientCallableProperty(Name = "Items", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
		internal SPListItemEntityCollection ItemEntitySet
		{
			get
			{
				Guid guid = new Guid("089FAD9A-B9A7-4764-9355-5187ABF99BAE");
				if (!SPKillSwitch.IsActivated(guid, "3/24/2016", "Allow item creation in folder via RootFolder query param"))
				{
					string text = string.Empty;
					if (HttpContext.Current != null)
					{
						text = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "RootFolder");
					}
					return new SPListItemEntityCollection(this, text);
				}
				return new SPListItemEntityCollection(this);
			}
		}

		// Token: 0x1700222D RID: 8749
		// (get) Token: 0x060075AE RID: 30126 RVA: 0x003613F4 File Offset: 0x0035F5F4
		public SPListItemCollection Folders
		{
			get
			{
				SPListItemCollection splistItemCollection = null;
				if (!this.HasExternalDataSource)
				{
					splistItemCollection = this.GetItems(new SPQuery
					{
						ViewAttributes = "Scope=\"RecursiveAll\"",
						Query = "<Where><Eq><FieldRef Name=\"FSObjType\" /><Value Type=\"Integer\">1</Value></Eq></Where>"
					});
				}
				return splistItemCollection;
			}
		}

		// Token: 0x1700222E RID: 8750
		// (get) Token: 0x060075AF RID: 30127 RVA: 0x00361430 File Offset: 0x0035F630
		[Obsolete("Use the RoleAssignments property instead")]
		public SPPermissionCollection Permissions
		{
			get
			{
				if (this.m_Permissions == null)
				{
					this.m_Permissions = new SPPermissionCollection(this.ParentWeb, this);
				}
				return this.m_Permissions;
			}
		}

		// Token: 0x1700222F RID: 8751
		// (get) Token: 0x060075B0 RID: 30128 RVA: 0x00361452 File Offset: 0x0035F652
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		[ClientCallable]
		public SPWorkflowAssociationCollection WorkflowAssociations
		{
			get
			{
				if (this.m_associatedWorkflowTemplates == null)
				{
					this.m_associatedWorkflowTemplates = new SPListWorkflowAssociationCollection(this);
				}
				return this.m_associatedWorkflowTemplates;
			}
		}

		// Token: 0x17002230 RID: 8752
		// (get) Token: 0x060075B1 RID: 30129 RVA: 0x0036146E File Offset: 0x0035F66E
		[ClientCallable]
		public DateTime Created
		{
			get
			{
				this.EnsurePropsFresh();
				return DateTime.SpecifyKind((DateTime)this.m_arrListProps[(int)((UIntPtr)11), (int)((UIntPtr)this.m_iRow)], DateTimeKind.Utc);
			}
		}

		// Token: 0x17002231 RID: 8753
		// (get) Token: 0x060075B2 RID: 30130 RVA: 0x00361496 File Offset: 0x0035F696
		// (set) Token: 0x060075B3 RID: 30131 RVA: 0x003614C0 File Offset: 0x0035F6C0
		[ClientCallable]
		public DateTime LastItemModifiedDate
		{
			get
			{
				this.EnsurePropsFresh();
				return DateTime.SpecifyKind((DateTime)this.m_arrListProps[(int)((UIntPtr)12), (int)((UIntPtr)this.m_iRow)], DateTimeKind.Utc);
			}
			internal set
			{
				if (value.Year >= 1970 && value.Year <= 6000)
				{
					this.m_arrListProps[(int)((UIntPtr)12), (int)((UIntPtr)this.m_iRow)] = value;
					string text = value.ToString("yyyyMMdd HH:mm:ss", CultureInfo.InvariantCulture);
					this.m_ListAttributesDict["LastItemModifiedDate"] = text;
					return;
				}
				ULS.SendTraceTag(2102617U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Invalid Date: {0}. The year must be between 1970 and 6000.", new object[] { value });
			}
		}

		// Token: 0x17002232 RID: 8754
		// (get) Token: 0x060075B4 RID: 30132 RVA: 0x0036154F File Offset: 0x0035F74F
		// (set) Token: 0x060075B5 RID: 30133 RVA: 0x00361578 File Offset: 0x0035F778
		[ClientCallable]
		public DateTime LastItemUserModifiedDate
		{
			get
			{
				this.EnsurePropsFresh();
				return DateTime.SpecifyKind((DateTime)this.m_arrListProps[(int)((UIntPtr)50), (int)((UIntPtr)this.m_iRow)], DateTimeKind.Utc);
			}
			internal set
			{
				if (value.Year >= 1970 && value.Year <= 6000)
				{
					this.m_arrListProps[(int)((UIntPtr)50), (int)((UIntPtr)this.m_iRow)] = value;
					string text = value.ToString("yyyyMMdd HH:mm:ss", CultureInfo.InvariantCulture);
					this.m_ListAttributesDict["LastItemUserModifiedDate"] = text;
					return;
				}
				ULS.SendTraceTag(19969479U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Invalid Date: {0}. The year must be between 1970 and 6000.", new object[] { value });
			}
		}

		// Token: 0x17002233 RID: 8755
		// (get) Token: 0x060075B6 RID: 30134 RVA: 0x00361607 File Offset: 0x0035F807
		[ClientCallable]
		public DateTime LastItemDeletedDate
		{
			get
			{
				this.EnsurePropsFresh();
				return DateTime.SpecifyKind((DateTime)this.m_arrListProps[(int)((UIntPtr)13), (int)((UIntPtr)this.m_iRow)], DateTimeKind.Utc);
			}
		}

		// Token: 0x17002234 RID: 8756
		// (get) Token: 0x060075B7 RID: 30135 RVA: 0x0036162F File Offset: 0x0035F82F
		internal int ListSchemaVersion
		{
			get
			{
				this.EnsurePropsFresh();
				return (int)this.m_arrListProps[(int)((UIntPtr)51), (int)((UIntPtr)this.m_iRow)];
			}
		}

		// Token: 0x17002235 RID: 8757
		// (get) Token: 0x060075B8 RID: 30136 RVA: 0x00361651 File Offset: 0x0035F851
		internal bool? HasRelatedLists
		{
			get
			{
				this.EnsurePropsFresh();
				return (bool?)this.m_arrListProps[(int)((UIntPtr)39), (int)((UIntPtr)this.m_iRow)];
			}
		}

		// Token: 0x17002236 RID: 8758
		// (get) Token: 0x060075B9 RID: 30137 RVA: 0x00361674 File Offset: 0x0035F874
		internal bool? HasRelatedCascadeLists
		{
			get
			{
				if (this.HasRelatedLists == true && this.BaseTemplate != SPListTemplateType.Posts)
				{
					SPRelatedFieldCollection relatedFields = this.GetRelatedFields(SPRelationshipDeleteBehavior.Cascade);
					return new bool?(relatedFields.Count > 0);
				}
				return null;
			}
		}

		// Token: 0x17002237 RID: 8759
		// (get) Token: 0x060075BA RID: 30138 RVA: 0x003616CC File Offset: 0x0035F8CC
		internal string InternalName
		{
			get
			{
				if (this.m_InternalName == null)
				{
					this.m_InternalName = this.ID.ToString("B").ToUpper(CultureInfo.InvariantCulture);
				}
				return this.m_InternalName;
			}
		}

		// Token: 0x17002238 RID: 8760
		// (get) Token: 0x060075BB RID: 30139 RVA: 0x0036170A File Offset: 0x0035F90A
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)]
		[ClientCallable(Name = "Id")]
		public Guid ID
		{
			get
			{
				return (Guid)this.m_arrListProps[(int)((UIntPtr)3), (int)((UIntPtr)this.m_iRow)];
			}
		}

		// Token: 0x17002239 RID: 8761
		// (get) Token: 0x060075BC RID: 30140 RVA: 0x00361725 File Offset: 0x0035F925
		internal string CanonicalId
		{
			get
			{
				return SPObjectFactory.GetListCanonicalId(this);
			}
		}

		// Token: 0x1700223A RID: 8762
		// (get) Token: 0x060075BD RID: 30141 RVA: 0x0036172D File Offset: 0x0035F92D
		// (set) Token: 0x060075BE RID: 30142 RVA: 0x00361735 File Offset: 0x0035F935
		internal PageImpressionManager PageImpressionManager { private get; set; }

		// Token: 0x1700223B RID: 8763
		// (get) Token: 0x060075BF RID: 30143 RVA: 0x00361740 File Offset: 0x0035F940
		// (set) Token: 0x060075C0 RID: 30144 RVA: 0x003617B4 File Offset: 0x0035F9B4
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		[ClientCallable]
		public string Description
		{
			get
			{
				if (CultureInfo.CurrentUICulture.LCID != this.Lists.Web.UICulture.LCID)
				{
					return this.DescriptionResource.Value;
				}
				object obj = this.m_ListAttributesDict["Description"];
				if (obj != null)
				{
					return (string)obj;
				}
				this.EnsurePropsFresh();
				return (string)this.m_arrListProps[(int)((UIntPtr)5), (int)((UIntPtr)this.m_iRow)];
			}
			set
			{
				if (!Microsoft.SharePoint.Utilities.SPUtility.StsCompareStrings(this.Description, value))
				{
					this.DescriptionResource.Value = value;
				}
				if (CultureInfo.CurrentUICulture.LCID == this.Lists.Web.UICulture.LCID)
				{
					this.m_arrListProps[(int)((UIntPtr)5), (int)((UIntPtr)this.m_iRow)] = value;
					this.m_ListAttributesDict["Description"] = value;
				}
			}
		}

		// Token: 0x1700223C RID: 8764
		// (get) Token: 0x060075C1 RID: 30145 RVA: 0x00361824 File Offset: 0x0035FA24
		internal string DescriptionNoResource
		{
			get
			{
				object obj = this.m_ListAttributesDict["Description"];
				if (obj != null)
				{
					return (string)obj;
				}
				this.EnsurePropsFresh();
				return (string)this.m_arrListProps[(int)((UIntPtr)5), (int)((UIntPtr)this.m_iRow)];
			}
		}

		// Token: 0x1700223D RID: 8765
		// (get) Token: 0x060075C2 RID: 30146 RVA: 0x0036186B File Offset: 0x0035FA6B
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		[ClientCallable]
		public SPFolder RootFolder
		{
			get
			{
				if (this.m_rootFolder == null)
				{
					this.m_rootFolder = new SPFolder(this.ParentWeb, this.RootFolderPath, true, this.RootFolderUniqueId);
				}
				return this.m_rootFolder;
			}
		}

		// Token: 0x1700223E RID: 8766
		// (get) Token: 0x060075C3 RID: 30147 RVA: 0x0036189C File Offset: 0x0035FA9C
		// (set) Token: 0x060075C4 RID: 30148 RVA: 0x0036191A File Offset: 0x0035FB1A
		[ClientCallableProperty(SetProperty = false, ExcludeFromDefaultRetrieve = true)]
		public bool IsSiteAssetsLibrary
		{
			get
			{
				if (this.m_isAttachmentLibrary == null)
				{
					int? num = this.Properties["IsAttachmentLibrary"] as int?;
					if (num != null)
					{
						this.m_isAttachmentLibrary = new bool?(num > 0);
					}
					else
					{
						this.m_isAttachmentLibrary = new bool?(false);
					}
				}
				return this.m_isAttachmentLibrary.Value;
			}
			set
			{
				this.m_isAttachmentLibrary = new bool?(value);
				this.Properties["IsAttachmentLibrary"] = (value ? 1 : 0);
			}
		}

		// Token: 0x1700223F RID: 8767
		// (get) Token: 0x060075C5 RID: 30149 RVA: 0x00361944 File Offset: 0x0035FB44
		[SuppressPoundPercentUnsafeRef(new string[] { "decd4a3a-b1c8-4e9f-951a-fb21dbc1cd94" })]
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true, IsBeta = true)]
		internal bool IsSystemList
		{
			get
			{
				if (this.m_isSystemList == null)
				{
					this.m_isSystemList = new bool?(false);
					try
					{
						bool flag;
						if (!SPKillSwitch.IsActivated(SPList.UseAuthorInsteadOfCreatorKillSwitch, "20180502", "UseAuthorInsteadOfCreatorKillSwitch"))
						{
							flag = this.AuthorLookupId == 1073741823;
						}
						else
						{
							flag = this.Creator != null && SPSecurity.IsSystemAccountName(this.Creator.LoginName);
						}
						if (this.Hidden || (this.Flags & 16UL) != 0UL || this.IsSiteAssetsLibrary || (flag && ((this.BaseType == SPBaseType.GenericList && this.BaseTemplate == SPListTemplateType.GenericList) || (this.BaseTemplate >= SPListTemplateType.DataSources && this.BaseTemplate != SPListTemplateType.MySiteDocumentLibrary))))
						{
							this.m_isSystemList = new bool?(true);
						}
						else if (this.BaseType == SPBaseType.DocumentLibrary && this.BaseTemplate == SPListTemplateType.DocumentLibrary)
						{
							if (SPGlobal.IsSPO)
							{
								string name = this.RootFolder.Name;
								if (!string.IsNullOrEmpty(name) && (name.Equals("Style Library", StringComparison.OrdinalIgnoreCase) || name.Equals("FormServerTemplates", StringComparison.OrdinalIgnoreCase)))
								{
									this.m_isSystemList = new bool?(true);
								}
							}
							else
							{
								string serverRelativeUrl = this.RootFolder.ServerRelativeUrl;
								if (!string.IsNullOrEmpty(serverRelativeUrl) && (serverRelativeUrl.EndsWith("FormServerTemplates") || serverRelativeUrl.EndsWith("Style Library")))
								{
									this.m_isSystemList = new bool?(true);
								}
							}
						}
					}
					catch (SPException ex)
					{
						ULS.SendTraceTag(19162651U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Error checking IsSystemList for list '{0}' type  {1}.  Exception: {2}", new object[] { this.Title, this.BaseType, ex });
					}
				}
				return this.m_isSystemList.Value;
			}
		}

		// Token: 0x17002240 RID: 8768
		// (get) Token: 0x060075C6 RID: 30150 RVA: 0x00361B0C File Offset: 0x0035FD0C
		// (set) Token: 0x060075C7 RID: 30151 RVA: 0x00361B5C File Offset: 0x0035FD5C
		internal bool IsCatalogLibrary
		{
			get
			{
				if (!SPKillSwitch.IsActivated(SPList.s_guidStopSetIsCatalogLibrary, "01/31/2018", "Stop set IsCatalogLibrary"))
				{
					object obj = this.m_ListAttributesDict["Catalog"];
					if (obj != null)
					{
						return (bool)obj;
					}
				}
				return (this.Flags & 16UL) != 0UL;
			}
			set
			{
				if (!SPKillSwitch.IsActivated(SPList.s_guidStopSetIsCatalogLibrary, "01/31/2018", "Stop set IsCatalogLibrary"))
				{
					if (value)
					{
						this.Flags |= 16UL;
					}
					else
					{
						this.Flags &= 18446744073709551599UL;
					}
					this.m_ListAttributesDict["Catalog"] = value;
				}
			}
		}

		// Token: 0x17002241 RID: 8769
		// (get) Token: 0x060075C8 RID: 30152 RVA: 0x00361BBC File Offset: 0x0035FDBC
		// (set) Token: 0x060075C9 RID: 30153 RVA: 0x00361C3A File Offset: 0x0035FE3A
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true, IsBeta = true)]
		internal bool IsEnterpriseGalleryLibrary
		{
			get
			{
				if (this.m_isEnterpriseGallery == null)
				{
					int? num = this.Properties["IsEnterpriseGallery"] as int?;
					if (num != null)
					{
						this.m_isEnterpriseGallery = new bool?(num > 0);
					}
					else
					{
						this.m_isEnterpriseGallery = new bool?(false);
					}
				}
				return this.m_isEnterpriseGallery.Value;
			}
			set
			{
				this.m_isEnterpriseGallery = new bool?(value);
				this.Properties["IsEnterpriseGallery"] = (value ? 1 : 0);
			}
		}

		// Token: 0x17002242 RID: 8770
		// (get) Token: 0x060075CA RID: 30154 RVA: 0x00361C64 File Offset: 0x0035FE64
		// (set) Token: 0x060075CB RID: 30155 RVA: 0x00361CD8 File Offset: 0x0035FED8
		[ClientCallable]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 255)]
		public string Title
		{
			get
			{
				if (CultureInfo.CurrentUICulture.LCID != this.Lists.Web.UICulture.LCID)
				{
					return this.TitleResource.Value;
				}
				object obj = this.m_ListAttributesDict["NewListTitle"];
				if (obj != null)
				{
					return (string)obj;
				}
				this.EnsurePropsFresh();
				return (string)this.m_arrListProps[(int)((UIntPtr)4), (int)((UIntPtr)this.m_iRow)];
			}
			set
			{
				if (!Microsoft.SharePoint.Utilities.SPUtility.StsCompareStrings(this.Title, value))
				{
					this.TitleResource.Value = value;
				}
				if (CultureInfo.CurrentUICulture.LCID == this.Lists.Web.UICulture.LCID)
				{
					this.m_arrListProps[(int)((UIntPtr)4), (int)((UIntPtr)this.m_iRow)] = value;
					this.m_ListAttributesDict["NewListTitle"] = value;
				}
				this.HasUpdatedTitle = true;
			}
		}

		// Token: 0x17002243 RID: 8771
		// (get) Token: 0x060075CC RID: 30156 RVA: 0x00361D50 File Offset: 0x0035FF50
		internal string TitleNoResource
		{
			get
			{
				object obj = this.m_ListAttributesDict["NewListTitle"];
				if (obj != null)
				{
					return (string)obj;
				}
				this.EnsurePropsFresh();
				return (string)this.m_arrListProps[(int)((UIntPtr)4), (int)((UIntPtr)this.m_iRow)];
			}
		}

		// Token: 0x17002244 RID: 8772
		// (get) Token: 0x060075CD RID: 30157 RVA: 0x00361D98 File Offset: 0x0035FF98
		internal string PeekTitle
		{
			get
			{
				string text = null;
				if (this.m_arrListProps != null)
				{
					object obj = this.m_arrListProps[(int)((UIntPtr)4), (int)((UIntPtr)this.m_iRow)];
					text = ((obj != null) ? obj.ToString() : null);
				}
				return text;
			}
		}

		// Token: 0x17002245 RID: 8773
		// (get) Token: 0x060075CE RID: 30158 RVA: 0x00361DD4 File Offset: 0x0035FFD4
		[SuppressPoundPercentUnsafeRef(new string[] { "22b2eb0f-e7c2-4cdd-883e-009263f179e6", "db2a2444-c301-4d70-a6df-38e7ac709538" })]
		internal string TitleOrFolderName
		{
			get
			{
				string rootFolderUrl = SPContext.Current.RootFolderUrl;
				if (rootFolderUrl == this.RootFolderUrl)
				{
					return this.Title;
				}
				string text = rootFolderUrl;
				int num = rootFolderUrl.IndexOf('?');
				if (num > 0)
				{
					text = text.Substring(0, num);
				}
				int num2 = text.LastIndexOf('/');
				if (num2 > 0)
				{
					text = text.Substring(num2 + 1);
				}
				return HttpUtility.UrlDecode(text);
			}
		}

		// Token: 0x17002246 RID: 8774
		// (get) Token: 0x060075CF RID: 30159 RVA: 0x00361E38 File Offset: 0x00360038
		// (set) Token: 0x060075D0 RID: 30160 RVA: 0x00361EB8 File Offset: 0x003600B8
		[ClientCallable]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.Custom, FixedId = "a", Value = "It MUST be a case insensitive 'none' or 'rtl' or 'ltr'.")]
		public string Direction
		{
			get
			{
				string text = "none";
				object obj = this.m_ListAttributesDict["Direction"];
				int num;
				if (obj != null)
				{
					num = (int)obj;
				}
				else
				{
					this.EnsurePropsFresh();
					num = (int)this.m_arrListProps[(int)((UIntPtr)15), (int)((UIntPtr)this.m_iRow)];
				}
				switch (num)
				{
				case 0:
					text = "none";
					break;
				case 1:
					text = "ltr";
					break;
				case 2:
					text = "rtl";
					break;
				}
				return text;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				int num = 0;
				string text;
				if ((text = value.ToLower()) != null)
				{
					if (!(text == "none"))
					{
						if (!(text == "ltr"))
						{
							if (text == "rtl")
							{
								num = 2;
							}
						}
						else
						{
							num = 1;
						}
					}
					else
					{
						num = 0;
					}
				}
				this.m_arrListProps[(int)((UIntPtr)15), (int)((UIntPtr)this.m_iRow)] = num;
				this.m_ListAttributesDict["Direction"] = num;
			}
		}

		// Token: 0x17002247 RID: 8775
		// (get) Token: 0x060075D1 RID: 30161 RVA: 0x00361F44 File Offset: 0x00360144
		public string PropertiesXml
		{
			get
			{
				string text;
				using (SPChunkedStringBuffer spchunkedStringBuffer = new SPChunkedStringBuffer())
				{
					using (SPXmlTextWriter spxmlTextWriter = new SPXmlTextWriter(spchunkedStringBuffer))
					{
						this.GetPropertiesXml(spxmlTextWriter, true);
						spxmlTextWriter.Flush();
					}
					text = spchunkedStringBuffer.ToString();
				}
				return text;
			}
		}

		// Token: 0x060075D2 RID: 30162 RVA: 0x00361FA8 File Offset: 0x003601A8
		[SuppressPoundPercentUnsafeRef(new string[] { "db4f906d-926d-4e8c-b00d-a1f89ed68db5" })]
		internal void GetPropertiesXml(XmlTextWriter w, bool bLocalizeUsingWebUICulture)
		{
			this.EnsurePropsFresh();
			w.WriteStartElement("List");
			for (uint num = 0U; num < 53U; num += 1U)
			{
				if (num != 41U && num != 42U && num != 43U && num != 44U)
				{
					string text = Convert.ToString((SPListCollection.ListsFields)num, CultureInfo.InvariantCulture);
					HttpContext httpContext = HttpContext.Current;
					string text2;
					if (httpContext != null && httpContext.Request != null && Microsoft.SharePoint.Utilities.SPUtility.IsMangoRequest(httpContext.Request) && num == 10U && this.BaseTemplate == SPListTemplateType.MySiteDocumentLibrary)
					{
						text2 = "101";
					}
					else if (num == 1U && !this.m_Lists.m_bFetchedAllLists)
					{
						text2 = this.DefaultViewUrl;
					}
					else if (num == 3U)
					{
						text2 = this.InternalName;
					}
					else if (num == 19U)
					{
						text2 = Convert.ToString(this.Flags32, CultureInfo.InvariantCulture);
					}
					else if (this.m_arrListProps[(int)((UIntPtr)num), (int)((UIntPtr)this.m_iRow)] is DateTime)
					{
						text2 = Microsoft.SharePoint.Utilities.SPUtility.CreateSqlStringFromDateTime((DateTime)this.m_arrListProps[(int)((UIntPtr)num), (int)((UIntPtr)this.m_iRow)]);
					}
					else if (num == 4U)
					{
						if (bLocalizeUsingWebUICulture)
						{
							text2 = (string)this.m_arrListProps[(int)((UIntPtr)4), (int)((UIntPtr)this.m_iRow)];
						}
						else
						{
							text2 = this.Title;
						}
					}
					else if (num == 5U)
					{
						if (bLocalizeUsingWebUICulture)
						{
							text2 = (string)this.m_arrListProps[(int)((UIntPtr)5), (int)((UIntPtr)this.m_iRow)];
						}
						else
						{
							text2 = this.Description;
						}
					}
					else
					{
						text2 = Convert.ToString(this.m_arrListProps[(int)((UIntPtr)num), (int)((UIntPtr)this.m_iRow)], CultureInfo.InvariantCulture);
					}
					string text3;
					if (text == "Direction" && (text3 = text2) != null)
					{
						if (!(text3 == "0"))
						{
							if (!(text3 == "1"))
							{
								if (text3 == "2")
								{
									text2 = "rtl";
								}
							}
							else
							{
								text2 = "ltr";
							}
						}
						else
						{
							text2 = "none";
						}
					}
					w.WriteAttributeString(text, text2);
				}
			}
			this.SetAttributesForPropertiesXML(w);
			w.WriteEndElement();
		}

		// Token: 0x17002248 RID: 8776
		// (get) Token: 0x060075D3 RID: 30163 RVA: 0x003621B0 File Offset: 0x003603B0
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		[ClientCallableConstraint(FixedId = "validstr", Type = ClientCallableConstraintType.Custom, Value = "It MUST be an XML document with root element's name \"List\" that conforms to ListDefinition type as defined in [MS-WSSCAML] section 2.3.2.6.")]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)]
		public string SchemaXml
		{
			get
			{
				string text;
				using (SPChunkedStringBuffer spchunkedStringBuffer = new SPChunkedStringBuffer())
				{
					using (SPXmlTextWriter spxmlTextWriter = new SPXmlTextWriter(spchunkedStringBuffer))
					{
						this.GetSchemaXml(spxmlTextWriter, true);
						spxmlTextWriter.Flush();
					}
					text = spchunkedStringBuffer.ToString();
				}
				return text;
			}
		}

		// Token: 0x17002249 RID: 8777
		// (get) Token: 0x060075D4 RID: 30164 RVA: 0x00362214 File Offset: 0x00360414
		public string SchemaXmlInCurrentUICulture
		{
			get
			{
				string text;
				using (SPChunkedStringBuffer spchunkedStringBuffer = new SPChunkedStringBuffer())
				{
					using (SPXmlTextWriter spxmlTextWriter = new SPXmlTextWriter(spchunkedStringBuffer))
					{
						this.GetSchemaXml(spxmlTextWriter, false);
						spxmlTextWriter.Flush();
					}
					text = spchunkedStringBuffer.ToString();
				}
				return text;
			}
		}

		// Token: 0x060075D5 RID: 30165 RVA: 0x00362278 File Offset: 0x00360478
		internal void GetSchemaXml(XmlTextWriter writer, bool bLocalizeUsingWebUICulture)
		{
			using (SPChunkedStringBuffer spchunkedStringBuffer = new SPChunkedStringBuffer())
			{
				using (SPXmlTextWriter spxmlTextWriter = new SPXmlTextWriter(spchunkedStringBuffer))
				{
					this.GetPropertiesXml(spxmlTextWriter, bLocalizeUsingWebUICulture);
					spxmlTextWriter.Flush();
				}
				using (SPXmlTextReader spxmlTextReader = new SPXmlTextReader(spchunkedStringBuffer))
				{
					spxmlTextReader.WhitespaceHandling = WhitespaceHandling.Significant;
					SPWeb web = this.Lists.Web;
					SPContext context = SPContext.GetContext(web);
					if (spxmlTextReader.Read() && spxmlTextReader.NodeType == XmlNodeType.Element && spxmlTextReader.IsStartElement())
					{
						writer.WriteStartElement(spxmlTextReader.Name);
						writer.WriteAttributes(spxmlTextReader, true);
						this.WriteValidationPropertiesXml(writer);
						if (bLocalizeUsingWebUICulture)
						{
							this.Fields.GetSchemaXml(writer);
						}
						else
						{
							this.Fields.GetSchemaXmlInCurrentUICulture(writer);
						}
						if (this.HasExternalDataSource)
						{
							writer.WriteRaw(this.DataSource.ToXml());
						}
						writer.WriteStartElement("RegionalSettings");
						writer.WriteElementString("Language", web.Language.ToString(CultureInfo.InvariantCulture));
						writer.WriteElementString("Locale", context.RegionalSettings.LocaleId.ToString(CultureInfo.InvariantCulture));
						writer.WriteElementString("AdvanceHijri", context.RegionalSettings.AdjustHijriDays.ToString(CultureInfo.InvariantCulture));
						writer.WriteElementString("CalendarType", context.RegionalSettings.CalendarType.ToString(CultureInfo.InvariantCulture));
						writer.WriteElementString("Time24", context.RegionalSettings.Time24.ToString(CultureInfo.InvariantCulture));
						writer.WriteElementString("TimeZone", context.RegionalSettings.TimeZone.Information.Bias.ToString(CultureInfo.InvariantCulture));
						writer.WriteElementString("SortOrder", context.RegionalSettings.CollationLCID.ToString(CultureInfo.InvariantCulture));
						writer.WriteElementString("Presence", web.EffectivePresenceEnabled.ToString(CultureInfo.InvariantCulture));
						writer.WriteEndElement();
						writer.WriteStartElement("ServerSettings");
						writer.WriteElementString("ServerVersion", Microsoft.SharePoint.Upgrade.SPUtility.CurrentBuildVersion.ToString());
						writer.WriteElementString("RecycleBinEnabled", (!this.HasExternalDataSource && web.Site.WebApplication.RecycleBinEnabled).ToString(CultureInfo.InvariantCulture));
						writer.WriteElementString("ServerRelativeUrl", web.ServerRelativeUrl);
						writer.WriteEndElement();
						writer.WriteEndElement();
					}
				}
			}
		}

		// Token: 0x1700224A RID: 8778
		// (get) Token: 0x060075D6 RID: 30166 RVA: 0x00362554 File Offset: 0x00360754
		[ClientCallableConstraint(FixedId = "a", Type = ClientCallableConstraintType.Custom, Value = "It MUST be one of the following values: GenericList, DocumentLibrary, DiscussionBoard, Survey, or Issue as specified in Microsoft.SharePoint.Client.BaseType (section x.x.x.x).")]
		[ClientCallable]
		public SPBaseType BaseType
		{
			get
			{
				return (SPBaseType)this.m_arrListProps[(int)((UIntPtr)8), (int)((UIntPtr)this.m_iRow)];
			}
		}

		// Token: 0x1700224B RID: 8779
		// (get) Token: 0x060075D7 RID: 30167 RVA: 0x0036256F File Offset: 0x0036076F
		public int Version
		{
			get
			{
				this.EnsurePropsFresh();
				return (int)this.m_arrListProps[(int)((UIntPtr)14), (int)((UIntPtr)this.m_iRow)];
			}
		}

		// Token: 0x1700224C RID: 8780
		// (get) Token: 0x060075D8 RID: 30168 RVA: 0x00362591 File Offset: 0x00360791
		// (set) Token: 0x060075D9 RID: 30169 RVA: 0x003625B4 File Offset: 0x003607B4
		[PoundPercentUnsafe(Message = "Use ImagePath instead", ID = "6ebf8b9a-cd78-4cce-84ca-6bb1b79d6efe")]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 255)]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.Custom, FixedId = "a", Value = "It MUST be a server-relative URL or an absolute URL.")]
		[ClientCallable]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		public string ImageUrl
		{
			get
			{
				this.EnsurePropsFresh();
				return (string)this.m_arrListProps[(int)((UIntPtr)6), (int)((UIntPtr)this.m_iRow)];
			}
			set
			{
				Uri uri = null;
				if (string.IsNullOrWhiteSpace(value) || value.Length > 255 || !Uri.TryCreate(value, UriKind.RelativeOrAbsolute, out uri))
				{
					throw new NotSupportedException();
				}
				this.m_arrListProps[(int)((UIntPtr)6), (int)((UIntPtr)this.m_iRow)] = value;
				this.m_ListAttributesDict["Image"] = value;
			}
		}

		// Token: 0x1700224D RID: 8781
		// (get) Token: 0x060075DA RID: 30170 RVA: 0x0036260F File Offset: 0x0036080F
		// (set) Token: 0x060075DB RID: 30171 RVA: 0x0036261C File Offset: 0x0036081C
		[ClientCallable]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 255)]
		public SPResourcePath ImagePath
		{
			get
			{
				return SPResourcePath.FromDecodedUrl(this.ImageUrl);
			}
			set
			{
				this.ImageUrl = value.DecodedUrl;
			}
		}

		// Token: 0x1700224E RID: 8782
		// (get) Token: 0x060075DC RID: 30172 RVA: 0x0036262A File Offset: 0x0036082A
		[ClientCallableConstraint(Type = ClientCallableConstraintType.Custom, FixedId = "a", Value = "It MUST be a greater than or equal to zero.")]
		[ClientCallable]
		public int ItemCount
		{
			get
			{
				this.EnsurePropsFresh();
				return (int)this.m_arrListProps[(int)((UIntPtr)20), (int)((UIntPtr)this.m_iRow)];
			}
		}

		// Token: 0x1700224F RID: 8783
		// (get) Token: 0x060075DD RID: 30173 RVA: 0x0036264C File Offset: 0x0036084C
		// (set) Token: 0x060075DE RID: 30174 RVA: 0x003626A0 File Offset: 0x003608A0
		[ClientCallable]
		public int MajorVersionLimit
		{
			get
			{
				if (!this.EnableVersioning)
				{
					return 0;
				}
				object obj = this.m_ListAttributesDict["MajorVersionLimit"];
				if (obj != null)
				{
					return (int)obj;
				}
				this.EnsurePropsFresh();
				return (int)this.m_arrListProps[(int)((UIntPtr)34), (int)((UIntPtr)this.m_iRow)];
			}
			set
			{
				if (!this.EnableVersioning || value < 0 || value > 50000)
				{
					throw new NotSupportedException();
				}
				this.m_arrListProps[(int)((UIntPtr)34), (int)((UIntPtr)this.m_iRow)] = value;
				this.m_ListAttributesDict["MajorVersionLimit"] = value;
			}
		}

		// Token: 0x17002250 RID: 8784
		// (get) Token: 0x060075DF RID: 30175 RVA: 0x003626F8 File Offset: 0x003608F8
		// (set) Token: 0x060075E0 RID: 30176 RVA: 0x00362754 File Offset: 0x00360954
		[ClientCallable]
		public int MajorWithMinorVersionsLimit
		{
			get
			{
				if (!this.EnableMinorVersions && !this.EnableModeration)
				{
					return 0;
				}
				object obj = this.m_ListAttributesDict["MajorWithMinorVersionsLimit"];
				if (obj != null)
				{
					return (int)obj;
				}
				this.EnsurePropsFresh();
				return (int)this.m_arrListProps[(int)((UIntPtr)35), (int)((UIntPtr)this.m_iRow)];
			}
			set
			{
				if ((!this.EnableMinorVersions && !this.EnableModeration) || value < 0 || value > 50000)
				{
					throw new NotSupportedException();
				}
				this.m_arrListProps[(int)((UIntPtr)35), (int)((UIntPtr)this.m_iRow)] = value;
				this.m_ListAttributesDict["MajorWithMinorVersionsLimit"] = value;
			}
		}

		// Token: 0x17002251 RID: 8785
		// (get) Token: 0x060075E1 RID: 30177 RVA: 0x003627B4 File Offset: 0x003609B4
		internal SPUser Creator
		{
			get
			{
				if (this.m_author == null)
				{
					this.ParentWeb.SiteUsers.Undirty();
					this.m_author = this.Author;
				}
				return this.m_author;
			}
		}

		// Token: 0x17002252 RID: 8786
		// (get) Token: 0x060075E2 RID: 30178 RVA: 0x003627E0 File Offset: 0x003609E0
		public SPUser Author
		{
			get
			{
				this.EnsurePropsFresh();
				int num = (int)this.m_arrListProps[(int)((UIntPtr)25), (int)((UIntPtr)this.m_iRow)];
				return this.ParentWeb.SiteUsers.GetByID(num);
			}
		}

		// Token: 0x17002253 RID: 8787
		// (get) Token: 0x060075E3 RID: 30179 RVA: 0x0036281F File Offset: 0x00360A1F
		internal int AuthorLookupId
		{
			get
			{
				this.EnsurePropsFresh();
				return (int)this.m_arrListProps[(int)((UIntPtr)25), (int)((UIntPtr)this.m_iRow)];
			}
		}

		// Token: 0x17002254 RID: 8788
		// (get) Token: 0x060075E4 RID: 30180 RVA: 0x00362844 File Offset: 0x00360A44
		// (set) Token: 0x060075E5 RID: 30181 RVA: 0x0036288C File Offset: 0x00360A8C
		[Obsolete("Use V3 style events")]
		public string EventSinkAssembly
		{
			get
			{
				object obj = this.m_ListAttributesDict["EventSinkAssembly"];
				if (obj != null)
				{
					return (string)obj;
				}
				this.EnsurePropsFresh();
				return (string)this.m_arrListProps[(int)((UIntPtr)26), (int)((UIntPtr)this.m_iRow)];
			}
			set
			{
				if (SPBaseType.DocumentLibrary != this.BaseType)
				{
					throw new NotSupportedException();
				}
				this.CheckPermissions(SPBasePermissions.ManagePermissions);
				if (value == null)
				{
					value = string.Empty;
				}
				this.m_arrListProps[(int)((UIntPtr)26), (int)((UIntPtr)this.m_iRow)] = value;
				this.m_ListAttributesDict["EventSinkAssembly"] = value;
			}
		}

		// Token: 0x17002255 RID: 8789
		// (get) Token: 0x060075E6 RID: 30182 RVA: 0x003628E8 File Offset: 0x00360AE8
		// (set) Token: 0x060075E7 RID: 30183 RVA: 0x00362930 File Offset: 0x00360B30
		[Obsolete("Use V3 style events")]
		public string EventSinkClass
		{
			get
			{
				object obj = this.m_ListAttributesDict["EventSinkClass"];
				if (obj != null)
				{
					return (string)obj;
				}
				this.EnsurePropsFresh();
				return (string)this.m_arrListProps[(int)((UIntPtr)27), (int)((UIntPtr)this.m_iRow)];
			}
			set
			{
				if (SPBaseType.DocumentLibrary != this.BaseType)
				{
					throw new NotSupportedException();
				}
				this.CheckPermissions(SPBasePermissions.ManagePermissions);
				if (value == null)
				{
					value = string.Empty;
				}
				this.m_arrListProps[(int)((UIntPtr)27), (int)((UIntPtr)this.m_iRow)] = value;
				this.m_ListAttributesDict["EventSinkClass"] = value;
			}
		}

		// Token: 0x17002256 RID: 8790
		// (get) Token: 0x060075E8 RID: 30184 RVA: 0x0036298C File Offset: 0x00360B8C
		// (set) Token: 0x060075E9 RID: 30185 RVA: 0x003629D4 File Offset: 0x00360BD4
		[Obsolete("Use V3 style events")]
		public string EventSinkData
		{
			get
			{
				object obj = this.m_ListAttributesDict["EventSinkData"];
				if (obj != null)
				{
					return (string)obj;
				}
				this.EnsurePropsFresh();
				return (string)this.m_arrListProps[(int)((UIntPtr)28), (int)((UIntPtr)this.m_iRow)];
			}
			set
			{
				if (SPBaseType.DocumentLibrary != this.BaseType)
				{
					throw new NotSupportedException();
				}
				this.CheckPermissions(SPBasePermissions.ManagePermissions);
				if (value == null)
				{
					value = string.Empty;
				}
				this.m_arrListProps[(int)((UIntPtr)28), (int)((UIntPtr)this.m_iRow)] = value;
				this.m_ListAttributesDict["EventSinkData"] = value;
			}
		}

		// Token: 0x17002257 RID: 8791
		// (get) Token: 0x060075EA RID: 30186 RVA: 0x00362A2D File Offset: 0x00360C2D
		// (set) Token: 0x060075EB RID: 30187 RVA: 0x00362A50 File Offset: 0x00360C50
		public SPBasePermissions AnonymousPermMask64
		{
			get
			{
				this.EnsurePropsFresh();
				return (SPBasePermissions)((long)this.m_arrListProps[(int)((UIntPtr)21), (int)((UIntPtr)this.m_iRow)]);
			}
			set
			{
				if (!this.HasUniqueRoleAssignments)
				{
					throw new SPException(SPResource.GetString("InheritedWeb", new object[0]));
				}
				if (value == this.AnonymousPermMask64)
				{
					return;
				}
				if ((value & SPBasePermissions.AnonymousSearchAccessList) != SPBasePermissions.EmptyMask && !this.ParentWeb.DoesUserHavePermissions(SPBasePermissions.ManagePermissions))
				{
					SPGlobal.HandleUnauthorizedAccessException(new UnauthorizedAccessException(SPResource.GetString("AnonAccessManagePermissionsRequired", new object[0])), false);
				}
				SPSecurity.SetListInHttpContext(HttpContext.Current, this.InternalName);
				SPWeb parentWeb = this.ParentWeb;
				parentWeb.Request.SetAnonymousAccessMask(parentWeb.Url, this.InternalName, (ulong)value);
				this.m_arrListProps[(int)((UIntPtr)21), (int)((UIntPtr)this.m_iRow)] = value;
			}
		}

		// Token: 0x17002258 RID: 8792
		// (get) Token: 0x060075EC RID: 30188 RVA: 0x00362B09 File Offset: 0x00360D09
		// (set) Token: 0x060075ED RID: 30189 RVA: 0x00362B12 File Offset: 0x00360D12
		[Obsolete("Use the AnonymousPermMask64 property instead")]
		public SPRights AnonymousPermMask
		{
			get
			{
				return (SPRights)this.AnonymousPermMask64;
			}
			set
			{
				this.AnonymousPermMask64 = (SPBasePermissions)((long)value);
			}
		}

		// Token: 0x17002259 RID: 8793
		// (get) Token: 0x060075EE RID: 30190 RVA: 0x00362B1C File Offset: 0x00360D1C
		[ClientCallableConstraint(Type = ClientCallableConstraintType.MinValue, Value = 0)]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxValue, Value = 2147483647)]
		[ClientCallable(Name = "BaseTemplate")]
		internal int BaseTemplate_Client
		{
			get
			{
				return (int)this.BaseTemplate;
			}
		}

		// Token: 0x1700225A RID: 8794
		// (get) Token: 0x060075EF RID: 30191 RVA: 0x00362B24 File Offset: 0x00360D24
		public SPListTemplateType BaseTemplate
		{
			get
			{
				this.EnsurePropsFresh();
				return (SPListTemplateType)this.m_arrListProps[(int)((UIntPtr)10), (int)((UIntPtr)this.m_iRow)];
			}
		}

		// Token: 0x1700225B RID: 8795
		// (get) Token: 0x060075F0 RID: 30192 RVA: 0x00362B46 File Offset: 0x00360D46
		// (set) Token: 0x060075F1 RID: 30193 RVA: 0x00362B4E File Offset: 0x00360D4E
		[Obsolete("Use the DefaultContentApprovalWorkflowId property instead")]
		public Guid DefaultApprovalWorkflowId
		{
			get
			{
				return this.DefaultContentApprovalWorkflowId;
			}
			set
			{
				this.DefaultContentApprovalWorkflowId = value;
			}
		}

		// Token: 0x1700225C RID: 8796
		// (get) Token: 0x060075F2 RID: 30194 RVA: 0x00362B58 File Offset: 0x00360D58
		// (set) Token: 0x060075F3 RID: 30195 RVA: 0x00362C30 File Offset: 0x00360E30
		[ClientCallable]
		public Guid DefaultContentApprovalWorkflowId
		{
			get
			{
				Guid guid = Guid.Empty;
				if (this.EnableMinorVersions && this.EnableModeration)
				{
					this.EnsurePropsFresh();
					object obj = this.m_arrListProps[(int)((UIntPtr)36), (int)((UIntPtr)this.m_iRow)];
					if (obj != null)
					{
						Type type = obj.GetType();
						if (type == typeof(Guid))
						{
							guid = (Guid)obj;
						}
						else if (type == typeof(byte[]))
						{
							guid = new Guid((byte[])obj);
						}
						else if (type == typeof(string))
						{
							guid = new Guid((string)obj);
						}
						SPWorkflowAssociation spworkflowAssociation = this.WorkflowAssociations[guid];
						if (spworkflowAssociation == null || spworkflowAssociation.Id == Guid.Empty)
						{
							guid = Guid.Empty;
						}
					}
				}
				return guid;
			}
			set
			{
				if (this.DefaultContentApprovalWorkflowId == value)
				{
					return;
				}
				if (!this.EnableMinorVersions || !this.EnableModeration)
				{
					throw new SPException(SPResource.GetString("AddListWorkflowListSetting", new object[0]));
				}
				SPWorkflowAssociation spworkflowAssociation = this.WorkflowAssociations[value];
				if (value != Guid.Empty && (spworkflowAssociation == null || spworkflowAssociation.Id != value))
				{
					throw new SPException(SPResource.GetString("AddListWorkflowNotExisting", new object[0]));
				}
				this.m_arrListProps[(int)((UIntPtr)36), (int)((UIntPtr)this.m_iRow)] = value;
				this.m_ListAttributesDict["DefaultWorkflowId"] = value;
			}
		}

		// Token: 0x1700225D RID: 8797
		// (get) Token: 0x060075F4 RID: 30196 RVA: 0x00362CE4 File Offset: 0x00360EE4
		[ClientCallable]
		public Guid TemplateFeatureId
		{
			get
			{
				Guid guid = Guid.Empty;
				uint num = 9U;
				this.EnsurePropsFresh();
				object obj = this.m_arrListProps[(int)((UIntPtr)num), (int)((UIntPtr)this.m_iRow)];
				if (obj != null)
				{
					Type type = obj.GetType();
					if (type == typeof(Guid))
					{
						guid = (Guid)obj;
					}
					else if (type == typeof(byte[]))
					{
						guid = new Guid((byte[])obj);
					}
					else if (type == typeof(string))
					{
						string text = (string)obj;
						if (!string.IsNullOrEmpty(text))
						{
							guid = new Guid(text);
						}
					}
				}
				return guid;
			}
		}

		// Token: 0x1700225E RID: 8798
		// (get) Token: 0x060075F5 RID: 30197 RVA: 0x00362D88 File Offset: 0x00360F88
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.ServerRelativeUrl)]
		[PoundPercentUnsafe(Message = "Use DefaultViewPath instead", ID = "db4f906d-926d-4e8c-b00d-a1f89ed68db5", AlternateNotImplemented = false)]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)]
		public string DefaultViewUrl
		{
			get
			{
				this.EnsurePropsFresh();
				string text = (string)this.m_arrListProps[(int)((UIntPtr)1), (int)((UIntPtr)this.m_iRow)];
				if (text != null)
				{
					return text;
				}
				if (this.DefaultView != null)
				{
					return this.DefaultView.ServerRelativeUrl;
				}
				return this.RootFolderUrl;
			}
		}

		// Token: 0x1700225F RID: 8799
		// (get) Token: 0x060075F6 RID: 30198 RVA: 0x00362DD4 File Offset: 0x00360FD4
		[SuppressPoundPercentUnsafeRef(new string[] { "db4f906d-926d-4e8c-b00d-a1f89ed68db5" })]
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		public SPResourcePath DefaultViewPath
		{
			get
			{
				return SPResourcePath.FromDecodedUrl(this.DefaultViewUrl);
			}
		}

		// Token: 0x17002260 RID: 8800
		// (get) Token: 0x060075F7 RID: 30199 RVA: 0x00362DE1 File Offset: 0x00360FE1
		// (set) Token: 0x060075F8 RID: 30200 RVA: 0x00362DEB File Offset: 0x00360FEB
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.Custom, FixedId = "a", Value = "Client MUST set a server-relative URL and the server MUST return a site-relative URL.")]
		[PoundPercentUnsafe(ID = "53f8d2d4-6489-43b3-bfec-c4aa2e57199c", Message = "Use DefaultEditFormPath instead.")]
		public string DefaultEditFormUrl
		{
			get
			{
				return this.GetServerRelativeDefaultFormUrl(PAGETYPE.PAGE_EDITFORM, false);
			}
			set
			{
				this.SetServerRelativeDefaultFormUrl(PAGETYPE.PAGE_EDITFORM, SPResourcePath.FromLegacyUrl(value));
			}
		}

		// Token: 0x17002261 RID: 8801
		// (get) Token: 0x060075F9 RID: 30201 RVA: 0x00362DFA File Offset: 0x00360FFA
		// (set) Token: 0x060075FA RID: 30202 RVA: 0x00362E09 File Offset: 0x00361009
		public SPResourcePath DefaultEditFormPath
		{
			get
			{
				return SPResourcePath.FromDecodedUrl(this.GetServerRelativeDefaultFormUrl(PAGETYPE.PAGE_EDITFORM, false));
			}
			set
			{
				this.SetServerRelativeDefaultFormUrl(PAGETYPE.PAGE_EDITFORM, value);
			}
		}

		// Token: 0x17002262 RID: 8802
		// (get) Token: 0x060075FB RID: 30203 RVA: 0x00362E13 File Offset: 0x00361013
		// (set) Token: 0x060075FC RID: 30204 RVA: 0x00362E1D File Offset: 0x0036101D
		[ClientCallableConstraint(Type = ClientCallableConstraintType.Custom, FixedId = "a", Value = "Client MUST set a server-relative URL and the server MUST return a site-relative URL.")]
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
		[PoundPercentUnsafe(ID = "7ab64396-22b0-4cb1-84d4-abd8ae28581d", Message = "Use DefaultNewFormPath instead.")]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)]
		public string DefaultNewFormUrl
		{
			get
			{
				return this.GetServerRelativeDefaultFormUrl(PAGETYPE.PAGE_NEWFORM, false);
			}
			set
			{
				this.SetServerRelativeDefaultFormUrl(PAGETYPE.PAGE_NEWFORM, SPResourcePath.FromLegacyUrl(value));
			}
		}

		// Token: 0x17002263 RID: 8803
		// (get) Token: 0x060075FD RID: 30205 RVA: 0x00362E2C File Offset: 0x0036102C
		// (set) Token: 0x060075FE RID: 30206 RVA: 0x00362E3B File Offset: 0x0036103B
		public SPResourcePath DefaultNewFormPath
		{
			get
			{
				return SPResourcePath.FromDecodedUrl(this.GetServerRelativeDefaultFormUrl(PAGETYPE.PAGE_NEWFORM, false));
			}
			set
			{
				this.SetServerRelativeDefaultFormUrl(PAGETYPE.PAGE_NEWFORM, value);
			}
		}

		// Token: 0x17002264 RID: 8804
		// (get) Token: 0x060075FF RID: 30207 RVA: 0x00362E45 File Offset: 0x00361045
		// (set) Token: 0x06007600 RID: 30208 RVA: 0x00362E4F File Offset: 0x0036104F
		[ClientCallableConstraint(Type = ClientCallableConstraintType.Custom, FixedId = "a", Value = "Client MUST set a server-relative URL and the server MUST return a site-relative URL.")]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)]
		[PoundPercentUnsafe(ID = "5e2f50ed-5be7-4ba3-924c-0698add70561", Message = "Use DefaultDisplayFormPath instead.")]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
		public string DefaultDisplayFormUrl
		{
			get
			{
				return this.GetServerRelativeDefaultFormUrl(PAGETYPE.PAGE_DISPLAYFORM, false);
			}
			set
			{
				this.SetServerRelativeDefaultFormUrl(PAGETYPE.PAGE_DISPLAYFORM, SPResourcePath.FromLegacyUrl(value));
			}
		}

		// Token: 0x17002265 RID: 8805
		// (get) Token: 0x06007601 RID: 30209 RVA: 0x00362E5E File Offset: 0x0036105E
		// (set) Token: 0x06007602 RID: 30210 RVA: 0x00362E6D File Offset: 0x0036106D
		public SPResourcePath DefaultDisplayFormPath
		{
			get
			{
				return SPResourcePath.FromDecodedUrl(this.GetServerRelativeDefaultFormUrl(PAGETYPE.PAGE_DISPLAYFORM, false));
			}
			set
			{
				this.SetServerRelativeDefaultFormUrl(PAGETYPE.PAGE_DISPLAYFORM, value);
			}
		}

		// Token: 0x17002266 RID: 8806
		// (get) Token: 0x06007603 RID: 30211 RVA: 0x00362E77 File Offset: 0x00361077
		[PoundPercentUnsafe(ID = "2e141746-54c8-41e1-a8a6-c2095f9d1e67", AlternateNotImplemented = true)]
		public string MobileDefaultEditFormUrl
		{
			get
			{
				return this.GetServerRelativeDefaultFormUrl(PAGETYPE.PAGE_EDITFORM, true);
			}
		}

		// Token: 0x17002267 RID: 8807
		// (get) Token: 0x06007604 RID: 30212 RVA: 0x00362E81 File Offset: 0x00361081
		[PoundPercentUnsafe(ID = "d3cc1874-ba3c-4c44-9894-4fb3591900de", AlternateNotImplemented = true)]
		public string MobileDefaultNewFormUrl
		{
			get
			{
				return this.GetServerRelativeDefaultFormUrl(PAGETYPE.PAGE_NEWFORM, true);
			}
		}

		// Token: 0x17002268 RID: 8808
		// (get) Token: 0x06007605 RID: 30213 RVA: 0x00362E8B File Offset: 0x0036108B
		[PoundPercentUnsafe(ID = "0c86a65e-b9ce-4b1b-91e5-04aba2ee2594", AlternateNotImplemented = true)]
		public string MobileDefaultDisplayFormUrl
		{
			get
			{
				return this.GetServerRelativeDefaultFormUrl(PAGETYPE.PAGE_DISPLAYFORM, true);
			}
		}

		// Token: 0x17002269 RID: 8809
		// (get) Token: 0x06007606 RID: 30214 RVA: 0x00362E98 File Offset: 0x00361098
		[PoundPercentUnsafe(ID = "a7655720-9923-468a-bb70-bacf95557411", AlternateNotImplemented = true)]
		public string MobileDefaultViewUrl
		{
			get
			{
				this.EnsurePropsFresh();
				string text = (string)this.m_arrListProps[(int)((UIntPtr)2), (int)((UIntPtr)this.m_iRow)];
				if (text != null)
				{
					return text;
				}
				return "";
			}
		}

		// Token: 0x1700226A RID: 8810
		// (get) Token: 0x06007607 RID: 30215 RVA: 0x00362ECF File Offset: 0x003610CF
		// (set) Token: 0x06007608 RID: 30216 RVA: 0x00362ED7 File Offset: 0x003610D7
		internal bool SilentlyIgnoreUnavailableEmailAliases
		{
			get
			{
				return this.m_SilentlyIgnoreUnavailableEmailAliases;
			}
			set
			{
				this.m_SilentlyIgnoreUnavailableEmailAliases = value;
			}
		}

		// Token: 0x1700226B RID: 8811
		// (get) Token: 0x06007609 RID: 30217 RVA: 0x00362EE0 File Offset: 0x003610E0
		// (set) Token: 0x0600760A RID: 30218 RVA: 0x00362F3C File Offset: 0x0036113C
		public string EmailAlias
		{
			get
			{
				object obj = this.m_ListAttributesDict["EmailAlias"];
				string text;
				if (obj != null)
				{
					text = (string)obj;
				}
				else
				{
					this.EnsurePropsFresh();
					text = (string)this.m_arrListProps[(int)((UIntPtr)29), (int)((UIntPtr)this.m_iRow)];
				}
				if (text != null && text.Length == 0)
				{
					return null;
				}
				return text;
			}
			set
			{
				if (SPMeeting.IsMeetingWorkspaceWeb(this.ParentWeb))
				{
					throw new SPException(SPResource.GetString("EmailAliasNotAllowed", new object[0]));
				}
				this.CheckPermissions(SPBasePermissions.ManageLists);
				if (value == null)
				{
					value = string.Empty;
				}
				if (!string.IsNullOrEmpty(value))
				{
					SPEmailMap.ValidateAlias(value);
				}
				if (!this.m_EmailAliasUpdated)
				{
					this.m_EmailAliasUpdated = true;
					this.m_OldEmailAlias = this.EmailAlias;
				}
				this.m_arrListProps[(int)((UIntPtr)29), (int)((UIntPtr)this.m_iRow)] = value;
				this.m_ListAttributesDict["EmailAlias"] = value;
			}
		}

		// Token: 0x1700226C RID: 8812
		// (get) Token: 0x0600760B RID: 30219 RVA: 0x00362FD2 File Offset: 0x003611D2
		public bool CanReceiveEmail
		{
			get
			{
				return (SPEmailHandler.HasHandler(this.BaseTemplate) || this.HasExternalEmailHandler) && !SPMeeting.IsMeetingWorkspaceWeb(this.ParentWeb);
			}
		}

		// Token: 0x1700226D RID: 8813
		// (get) Token: 0x0600760C RID: 30220 RVA: 0x00362FFC File Offset: 0x003611FC
		[ClientCallable]
		public SPUserResource TitleResource
		{
			get
			{
				if (this.m_TitleResource == null)
				{
					this.EnsurePropsFresh();
					string text = (string)this.m_arrListProps[(int)((UIntPtr)4), (int)((UIntPtr)this.m_iRow)];
					string text2 = this.m_arrListProps[(int)((UIntPtr)43), (int)((UIntPtr)this.m_iRow)] as string;
					if (text2 == null)
					{
						this.EnsureListsPlusPropertiesFresh();
						text2 = (string)this.m_arrListProps[(int)((UIntPtr)43), (int)((UIntPtr)this.m_iRow)];
					}
					bool flag = false;
					if (CultureInfo.CurrentUICulture.LCID != this.Lists.Web.UICulture.LCID && (string.IsNullOrEmpty(text2) || !text2.StartsWith("$Resources", StringComparison.Ordinal)))
					{
						this.m_TitleResource = this.UserResources["_ListTitle"];
						flag = true;
					}
					if (this.m_TitleResource == null)
					{
						this.m_TitleResource = new SPUserResource("_ListTitle", text, SPResourceType.SingleLine, this, text2, this.Lists.Web.UICulture, flag);
					}
					this.m_TitleResource.Class = SPResourceCategory.ListTitle;
				}
				return this.m_TitleResource;
			}
		}

		// Token: 0x1700226E RID: 8814
		// (get) Token: 0x0600760D RID: 30221 RVA: 0x00363104 File Offset: 0x00361304
		[ClientCallable]
		public SPUserResource DescriptionResource
		{
			get
			{
				if (this.m_DescriptionResource == null)
				{
					this.EnsurePropsFresh();
					string text = (string)this.m_arrListProps[(int)((UIntPtr)5), (int)((UIntPtr)this.m_iRow)];
					string text2 = this.m_arrListProps[(int)((UIntPtr)44), (int)((UIntPtr)this.m_iRow)] as string;
					if (text2 == null)
					{
						this.EnsureListsPlusPropertiesFresh();
						text2 = (string)this.m_arrListProps[(int)((UIntPtr)44), (int)((UIntPtr)this.m_iRow)];
					}
					bool flag = false;
					if (CultureInfo.CurrentUICulture.LCID != this.Lists.Web.UICulture.LCID && (string.IsNullOrEmpty(text2) || !text2.StartsWith("$Resources", StringComparison.Ordinal)))
					{
						this.m_DescriptionResource = this.UserResources["_ListDescription"];
						flag = true;
					}
					if (this.m_DescriptionResource == null)
					{
						this.m_DescriptionResource = new SPUserResource("_ListDescription", text, SPResourceType.MultiLine, this, text2, this.Lists.Web.UICulture, flag);
					}
					this.m_DescriptionResource.Class = SPResourceCategory.ListDescription;
				}
				return this.m_DescriptionResource;
			}
		}

		// Token: 0x1700226F RID: 8815
		// (get) Token: 0x0600760E RID: 30222 RVA: 0x0036320B File Offset: 0x0036140B
		public SPUserResourceCollection UserResources
		{
			get
			{
				if (this.m_resources == null)
				{
					this.m_resources = new SPUserResourceCollection(this);
				}
				return this.m_resources;
			}
		}

		// Token: 0x17002270 RID: 8816
		// (get) Token: 0x0600760F RID: 30223 RVA: 0x00363228 File Offset: 0x00361428
		internal bool HasExternalEmailHandler
		{
			get
			{
				bool flag = false;
				foreach (object obj in this.EventReceivers)
				{
					SPEventReceiverDefinition speventReceiverDefinition = (SPEventReceiverDefinition)obj;
					if (speventReceiverDefinition.Type == SPEventReceiverType.EmailReceived)
					{
						flag = true;
					}
				}
				return flag;
			}
		}

		// Token: 0x06007610 RID: 30224 RVA: 0x0036328C File Offset: 0x0036148C
		public static bool ServerTemplateCanReceiveEmail(SPListTemplateType templateType, SPWeb web)
		{
			if (web != null && SPMeeting.IsMeetingWorkspaceWeb(web))
			{
				return false;
			}
			if (SPEmailHandler.HasHandler(templateType))
			{
				return true;
			}
			SPElementProvider spelementProvider = new SPElementProvider();
			List<SPEventElement> list = spelementProvider.QueryForEventReceivers(web, templateType);
			foreach (SPEventElement speventElement in list)
			{
				SPEventReceiverDefinitionCollection speventReceiverDefinitionCollection = new SPEventReceiverDefinitionCollection(web, speventElement);
				foreach (object obj in speventReceiverDefinitionCollection)
				{
					SPEventReceiverDefinition speventReceiverDefinition = (SPEventReceiverDefinition)obj;
					if (speventReceiverDefinition.Type == SPEventReceiverType.EmailReceived)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x17002271 RID: 8817
		// (get) Token: 0x06007611 RID: 30225 RVA: 0x00363360 File Offset: 0x00361560
		[ClientCallable]
		public SPView DefaultView
		{
			get
			{
				return this.Views.DefaultView;
			}
		}

		// Token: 0x17002272 RID: 8818
		// (get) Token: 0x06007612 RID: 30226 RVA: 0x0036336D File Offset: 0x0036156D
		public SPView MobileDefaultView
		{
			get
			{
				return this.Views.MobileDefaultView;
			}
		}

		// Token: 0x17002273 RID: 8819
		// (get) Token: 0x06007613 RID: 30227 RVA: 0x0036337A File Offset: 0x0036157A
		// (set) Token: 0x06007614 RID: 30228 RVA: 0x003633A1 File Offset: 0x003615A1
		internal ulong Flags
		{
			get
			{
				this.EnsurePropsFresh();
				return Convert.ToUInt64(this.m_arrListProps[(int)((UIntPtr)19), (int)((UIntPtr)this.m_iRow)], CultureInfo.InvariantCulture);
			}
			set
			{
				this.m_arrListProps[(int)((UIntPtr)19), (int)((UIntPtr)this.m_iRow)] = value;
			}
		}

		// Token: 0x17002274 RID: 8820
		// (get) Token: 0x06007615 RID: 30229 RVA: 0x003633BE File Offset: 0x003615BE
		internal uint Flags32
		{
			get
			{
				return (uint)(this.Flags & (ulong)(-1));
			}
		}

		// Token: 0x17002275 RID: 8821
		// (get) Token: 0x06007616 RID: 30230 RVA: 0x003633CA File Offset: 0x003615CA
		// (set) Token: 0x06007617 RID: 30231 RVA: 0x003633F1 File Offset: 0x003615F1
		private ulong Flags2
		{
			get
			{
				this.EnsurePropsFresh();
				return Convert.ToUInt64(this.m_arrListProps[(int)((UIntPtr)46), (int)((UIntPtr)this.m_iRow)], CultureInfo.InvariantCulture);
			}
			set
			{
				if (this.ParentWeb.Site.ContentDatabase.SupportsAllListsFlags2)
				{
					this.m_arrListProps[(int)((UIntPtr)46), (int)((UIntPtr)this.m_iRow)] = value;
					return;
				}
				if (value != 0UL)
				{
					throw new NotSupportedException();
				}
			}
		}

		// Token: 0x17002276 RID: 8822
		// (get) Token: 0x06007618 RID: 30232 RVA: 0x00363431 File Offset: 0x00361631
		// (set) Token: 0x06007619 RID: 30233 RVA: 0x00363440 File Offset: 0x00361640
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
		public bool AllowDeletion
		{
			get
			{
				return (this.Flags & 4UL) == 0UL;
			}
			set
			{
				if (value)
				{
					this.Flags &= (ulong)(-5);
				}
				else
				{
					this.Flags |= 4UL;
				}
				this.m_ListAttributesDict["AllowDeletion"] = value;
			}
		}

		// Token: 0x0600761A RID: 30234 RVA: 0x0036347C File Offset: 0x0036167C
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ShimmedTypeOutParam)]
		public DataTable GetDataTable(SPQuery query, SPListGetDataTableOptions flags, out SPListItemCollectionPosition position)
		{
			if (query == null)
			{
				throw Microsoft.SharePoint.Utilities.SPUtility.GetStandardArgumentNullException("query");
			}
			SPListItemCollection itemsForDataTable = this.GetItemsForDataTable(query, flags);
			DataTable dataTable = itemsForDataTable.GetDataTable();
			position = itemsForDataTable.ListItemCollectionPosition;
			return dataTable;
		}

		// Token: 0x0600761B RID: 30235 RVA: 0x003634B0 File Offset: 0x003616B0
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ShimmedTypeOutParam)]
		public void AppendDataTable(SPQuery query, SPListGetDataTableOptions flags, DataTable dataTable, out SPListItemCollectionPosition position)
		{
			if (query == null)
			{
				throw Microsoft.SharePoint.Utilities.SPUtility.GetStandardArgumentNullException("query");
			}
			if (dataTable == null)
			{
				throw Microsoft.SharePoint.Utilities.SPUtility.GetStandardArgumentNullException("dataTable");
			}
			SPListItemCollection itemsForDataTable = this.GetItemsForDataTable(query, flags);
			itemsForDataTable.AppendDataTable(dataTable);
			position = itemsForDataTable.ListItemCollectionPosition;
		}

		// Token: 0x17002277 RID: 8823
		// (get) Token: 0x0600761C RID: 30236 RVA: 0x003634F4 File Offset: 0x003616F4
		// (set) Token: 0x0600761D RID: 30237 RVA: 0x00363530 File Offset: 0x00361730
		public bool EnableDeployWithDependentList
		{
			get
			{
				object obj = this.m_ListAttributesDict["DisableDeployWithDependentList"];
				if (obj != null)
				{
					return !(bool)obj;
				}
				return (this.Flags & 134217728UL) == 0UL;
			}
			set
			{
				if (value)
				{
					this.Flags &= 18446744073575333887UL;
				}
				else
				{
					this.Flags |= 134217728UL;
				}
				this.m_ListAttributesDict["DisableDeployWithDependentList"] = !value;
			}
		}

		// Token: 0x17002278 RID: 8824
		// (get) Token: 0x0600761E RID: 30238 RVA: 0x00363581 File Offset: 0x00361781
		// (set) Token: 0x0600761F RID: 30239 RVA: 0x00363584 File Offset: 0x00361784
		[Obsolete("EnableDeployList has been deprecated")]
		public bool EnableDeployingList
		{
			get
			{
				return true;
			}
			set
			{
			}
		}

		// Token: 0x17002279 RID: 8825
		// (get) Token: 0x06007620 RID: 30240 RVA: 0x00363588 File Offset: 0x00361788
		// (set) Token: 0x06007621 RID: 30241 RVA: 0x003635D0 File Offset: 0x003617D0
		public bool AllowMultiResponses
		{
			get
			{
				object obj = this.m_ListAttributesDict["AllowMultiVote"];
				if (obj != null)
				{
					return (string)obj == "on";
				}
				return (this.Flags & 2048UL) != 0UL;
			}
			set
			{
				if (!value)
				{
					this.Flags &= 18446744073709549567UL;
					this.m_ListAttributesDict["AllowMultiVote"] = "off";
					return;
				}
				if (this.BaseType != SPBaseType.Survey)
				{
					throw new SPException(SPResource.GetString("MultipleResponsesNotAllowed", new object[0]));
				}
				this.Flags |= 2048UL;
				this.m_ListAttributesDict["AllowMultiVote"] = "on";
			}
		}

		// Token: 0x1700227A RID: 8826
		// (get) Token: 0x06007622 RID: 30242 RVA: 0x00363650 File Offset: 0x00361850
		// (set) Token: 0x06007623 RID: 30243 RVA: 0x003636C4 File Offset: 0x003618C4
		[ClientCallable]
		public bool EnableAttachments
		{
			get
			{
				if (this.BaseType == SPBaseType.DocumentLibrary || this.BaseType == SPBaseType.Survey)
				{
					return false;
				}
				if (this.BaseTemplate == SPListTemplateType.Comments || this.BaseTemplate == SPListTemplateType.Categories)
				{
					return false;
				}
				if (this.HasExternalDataSource)
				{
					return false;
				}
				object obj = this.m_ListAttributesDict["DisableAttachments"];
				if (obj != null)
				{
					return (int)obj == 1;
				}
				return (this.Flags & 8UL) == 0UL;
			}
			set
			{
				if (!value)
				{
					this.Flags |= 8UL;
					this.m_ListAttributesDict["DisableAttachments"] = 2;
					return;
				}
				if (this.BaseType == SPBaseType.DocumentLibrary || this.BaseType == SPBaseType.Survey || this.HasExternalDataSource)
				{
					throw new SPException(SPResource.GetString("AttachmentsNotAllowed", new object[0]));
				}
				this.Flags &= 18446744073709551607UL;
				this.m_ListAttributesDict["DisableAttachments"] = 1;
			}
		}

		// Token: 0x1700227B RID: 8827
		// (get) Token: 0x06007624 RID: 30244 RVA: 0x00363750 File Offset: 0x00361950
		[ClientCallable]
		public bool ServerTemplateCanCreateFolders
		{
			get
			{
				if (this.BaseTemplate == SPListTemplateType.WebTemplateCatalog || this.BaseTemplate == SPListTemplateType.WebPartCatalog || this.BaseTemplate == SPListTemplateType.ListTemplateCatalog || this.BaseTemplate == SPListTemplateType.SolutionCatalog || this.BaseTemplate == SPListTemplateType.ThemeCatalog || this.BaseTemplate == SPListTemplateType.UserInformation || this.BaseTemplate == SPListTemplateType.Survey || (SPMeeting.IsMeetingWorkspaceWeb(this.ParentWeb) && this.BaseType != SPBaseType.DocumentLibrary) || this.HasExternalDataSource)
				{
					return false;
				}
				SPListTemplateCollection listTemplates = this.ParentWeb.ListTemplates;
				bool flag = true;
				foreach (object obj in listTemplates)
				{
					SPListTemplate splistTemplate = (SPListTemplate)obj;
					if (splistTemplate.Type == this.BaseTemplate)
					{
						flag = splistTemplate.AllowsFolderCreation;
						break;
					}
				}
				return flag;
			}
		}

		// Token: 0x1700227C RID: 8828
		// (get) Token: 0x06007625 RID: 30245 RVA: 0x0036382C File Offset: 0x00361A2C
		internal SPListTemplate ServerTemplate
		{
			get
			{
				return this.ParentWeb.ListTemplates.FindServerTemplate(this.TemplateFeatureId, (int)this.BaseTemplate);
			}
		}

		// Token: 0x1700227D RID: 8829
		// (get) Token: 0x06007626 RID: 30246 RVA: 0x0036384C File Offset: 0x00361A4C
		// (set) Token: 0x06007627 RID: 30247 RVA: 0x00363888 File Offset: 0x00361A88
		[ClientCallable]
		public bool EnableFolderCreation
		{
			get
			{
				object obj = this.m_ListAttributesDict["DisableFolders"];
				if (obj != null)
				{
					return !(bool)obj;
				}
				return (this.Flags & 536870912UL) == 0UL;
			}
			set
			{
				bool enableFolderCreation = this.EnableFolderCreation;
				if (value)
				{
					if (!this.ServerTemplateCanCreateFolders)
					{
						throw new SPException(SPResource.GetString("FoldersNotAllowed", new object[0]));
					}
					this.Flags &= 18446744073172680703UL;
					this.m_ListAttributesDict["DisableFolders"] = false;
				}
				else
				{
					this.Flags |= 536870912UL;
					this.m_ListAttributesDict["DisableFolders"] = true;
				}
				if (value != enableFolderCreation)
				{
					if (value)
					{
						SQM.DpIncrementOne(SQMDP.DATAID_LISTFOLDERSENABLED);
						return;
					}
					SQM.DpIncrementOne(SQMDP.DATAID_LISTFOLDERSDISABLED);
				}
			}
		}

		// Token: 0x1700227E RID: 8830
		// (get) Token: 0x06007628 RID: 30248 RVA: 0x00363930 File Offset: 0x00361B30
		// (set) Token: 0x06007629 RID: 30249 RVA: 0x0036396C File Offset: 0x00361B6C
		[ClientCallable]
		public bool EnableModeration
		{
			get
			{
				object obj = this.m_ListAttributesDict["Moderated"];
				if (obj != null)
				{
					return (bool)obj;
				}
				return (this.Flags & 1024UL) != 0UL;
			}
			[ClientCallableExceptionConstraint(FixedId = "b", Condition = "External list does not support setting the EnableModeration property to true.", ErrorType = typeof(NotSupportedException))]
			set
			{
				if (value)
				{
					if (this.HasExternalDataSource)
					{
						SPExternalList.ThrowNotSupportedValueForSetter("EnableModeration", value, base.GetType());
					}
					this.Flags |= 1024UL;
				}
				else
				{
					this.Flags &= 18446744073709550591UL;
				}
				this.m_ListAttributesDict["Moderated"] = value;
			}
		}

		// Token: 0x1700227F RID: 8831
		// (get) Token: 0x0600762A RID: 30250 RVA: 0x003639D8 File Offset: 0x00361BD8
		// (set) Token: 0x0600762B RID: 30251 RVA: 0x00363A18 File Offset: 0x00361C18
		public bool ForceDefaultContentType
		{
			get
			{
				object obj = this.m_ListAttributesDict["ForceDefaultContentType"];
				if (obj != null)
				{
					return (bool)obj;
				}
				return (this.Flags & 4294967296UL) != 0UL;
			}
			set
			{
				if (value)
				{
					this.Flags |= 4294967296UL;
				}
				else
				{
					this.Flags &= 18446744069414584319UL;
				}
				this.m_ListAttributesDict["ForceDefaultContentType"] = value;
			}
		}

		// Token: 0x17002280 RID: 8832
		// (get) Token: 0x0600762C RID: 30252 RVA: 0x00363A6C File Offset: 0x00361C6C
		// (set) Token: 0x0600762D RID: 30253 RVA: 0x00363AAC File Offset: 0x00361CAC
		public bool FetchPropertyBagForListView
		{
			get
			{
				object obj = this.m_ListAttributesDict["FetchPropertyBagForListView"];
				if (obj != null)
				{
					return (bool)obj;
				}
				return (this.Flags & 4398046511104UL) != 0UL;
			}
			set
			{
				if (value)
				{
					this.Flags |= 4398046511104UL;
				}
				else
				{
					this.Flags &= 18446739675663040511UL;
				}
				this.m_ListAttributesDict["FetchPropertyBagForListView"] = value;
			}
		}

		// Token: 0x17002281 RID: 8833
		// (get) Token: 0x0600762E RID: 30254 RVA: 0x00363B00 File Offset: 0x00361D00
		public bool IsThrottled
		{
			get
			{
				return this.EnableThrottling && (long)this.ItemCount > (long)((ulong)this.ParentWeb.Site.WebApplication.MaxItemsPerThrottledOperation);
			}
		}

		// Token: 0x17002282 RID: 8834
		// (get) Token: 0x0600762F RID: 30255 RVA: 0x00363B2B File Offset: 0x00361D2B
		internal bool IsIndexingThrottled
		{
			get
			{
				return this.EnableThrottling && this.ItemCount > (int)this.ParentWeb.Site.WebApplication.MaxItemsPerFieldIndexOperation;
			}
		}

		// Token: 0x17002283 RID: 8835
		// (get) Token: 0x06007630 RID: 30256 RVA: 0x00363B54 File Offset: 0x00361D54
		// (set) Token: 0x06007631 RID: 30257 RVA: 0x00363B90 File Offset: 0x00361D90
		[ClientCallable]
		public bool EnableVersioning
		{
			get
			{
				object obj = this.m_ListAttributesDict["VersioningEnabled"];
				if (obj != null)
				{
					return (bool)obj;
				}
				return (this.Flags & 128UL) != 0UL;
			}
			[ClientCallableExceptionConstraint(FixedId = "b", Condition = "External list does not support setting the EnableVersioning property to true.", ErrorType = typeof(NotSupportedException))]
			set
			{
				if (this.BaseType == SPBaseType.Survey)
				{
					throw new ArgumentException();
				}
				if (value)
				{
					if (this.HasExternalDataSource)
					{
						SPExternalList.ThrowNotSupportedValueForSetter("EnableVersioning", value, base.GetType());
					}
					this.Flags |= 128UL;
				}
				else
				{
					this.Flags &= 18446744073709551487UL;
					this.Flags &= 18446744073709027327UL;
					this.m_ListAttributesDict["EnableMinorVersions"] = value;
				}
				this.m_ListAttributesDict["VersioningEnabled"] = value;
			}
		}

		// Token: 0x17002284 RID: 8836
		// (get) Token: 0x06007632 RID: 30258 RVA: 0x00363C34 File Offset: 0x00361E34
		// (set) Token: 0x06007633 RID: 30259 RVA: 0x00363C7C File Offset: 0x00361E7C
		[ClientCallable]
		public bool ForceCheckout
		{
			get
			{
				if (this.BaseType != SPBaseType.DocumentLibrary)
				{
					return false;
				}
				object obj = this.m_ListAttributesDict["ForceCheckout"];
				if (obj != null)
				{
					return (bool)obj;
				}
				return (this.Flags & 262144UL) != 0UL;
			}
			set
			{
				if (value)
				{
					if (this.HasExternalDataSource)
					{
						SPExternalList.ThrowNotSupportedValueForSetter("ForceCheckout", value, base.GetType());
					}
					if (this.BaseType != SPBaseType.DocumentLibrary)
					{
						throw new SPException(SPResource.GetString("ForceCheckoutNotAllowed", new object[0]));
					}
					this.Flags |= 262144UL;
				}
				else
				{
					this.Flags &= 18446744073709289471UL;
				}
				this.m_ListAttributesDict["ForceCheckout"] = value;
			}
		}

		// Token: 0x17002285 RID: 8837
		// (get) Token: 0x06007634 RID: 30260 RVA: 0x00363D08 File Offset: 0x00361F08
		internal bool WorkflowsAssociated
		{
			get
			{
				object obj = this.m_ListAttributesDict["WorkflowsAssociated"];
				if (obj != null)
				{
					return (bool)obj;
				}
				return (this.Flags & 67108864UL) != 0UL;
			}
		}

		// Token: 0x06007635 RID: 30261 RVA: 0x00363D44 File Offset: 0x00361F44
		internal void SetWorkflowsAssociated(bool bWorkflowsAssociated)
		{
			if (bWorkflowsAssociated)
			{
				this.Flags |= 67108864UL;
			}
			else
			{
				this.Flags &= (ulong)(-67108865);
			}
			this.m_ListAttributesDict["WorkflowsAssociated"] = bWorkflowsAssociated;
		}

		// Token: 0x17002286 RID: 8838
		// (get) Token: 0x06007636 RID: 30262 RVA: 0x00363D92 File Offset: 0x00361F92
		internal bool HasUniqueScopes
		{
			get
			{
				this.EnsurePropsFresh();
				return (bool)this.m_arrListProps[(int)((UIntPtr)37), (int)((UIntPtr)this.m_iRow)];
			}
		}

		// Token: 0x17002287 RID: 8839
		// (get) Token: 0x06007637 RID: 30263 RVA: 0x00363DB4 File Offset: 0x00361FB4
		// (set) Token: 0x06007638 RID: 30264 RVA: 0x00363DE8 File Offset: 0x00361FE8
		public bool EnableThrottling
		{
			get
			{
				this.EnsurePropsFresh();
				bool flag = (bool)this.m_arrListProps[(int)((UIntPtr)38), (int)((UIntPtr)this.m_iRow)];
				return !flag;
			}
			set
			{
				bool flag = !value;
				this.SetListNoThrottle(flag);
			}
		}

		// Token: 0x06007639 RID: 30265 RVA: 0x00363E04 File Offset: 0x00362004
		internal void SetListNoThrottle(bool nothrottlevalue)
		{
			SPSite site = this.ParentWeb.Site;
			if (!site.WebApplication.Farm.CurrentUserIsAdministrator(true))
			{
				SPGlobal.HandleUnauthorizedAccessException(new UnauthorizedAccessException(), false);
				return;
			}
			SqlSession sqlSession = site.SqlSession;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_MakeExceptionForThrottle(new Guid?(site.ID), new Guid?(this.ParentWeb.ID), new Guid?(this.ID), new bool?(nothrottlevalue)))
			{
				sqlSession.ExecuteNonQuery(spsqlCommand);
			}
			if (nothrottlevalue)
			{
				ULS.SendTraceTag(19148809U, ULSCat.msoulscat_WSS_Performance, ULSTraceLevel.High, "SetListNoThrottle has disabled throttling for list [ListId:'{0}', WebId:'{1}', SiteId:'{2}']", new object[]
				{
					this.ID,
					this.ParentWeb.ID,
					site.ID
				});
			}
			this.DirtyProps();
		}

		// Token: 0x17002288 RID: 8840
		// (get) Token: 0x0600763A RID: 30266 RVA: 0x00363EF4 File Offset: 0x003620F4
		// (set) Token: 0x0600763B RID: 30267 RVA: 0x00363F3C File Offset: 0x0036213C
		[ClientCallable]
		public bool EnableMinorVersions
		{
			get
			{
				if (this.BaseType != SPBaseType.DocumentLibrary)
				{
					return false;
				}
				object obj = this.m_ListAttributesDict["EnableMinorVersions"];
				if (obj != null)
				{
					return (bool)obj;
				}
				return (this.Flags & 524288UL) != 0UL;
			}
			set
			{
				if (value)
				{
					if (this.BaseType != SPBaseType.DocumentLibrary)
					{
						throw new SPException(SPResource.GetString("MinorVersionNotAllowed", new object[0]));
					}
					this.Flags |= 524288UL;
					this.Flags |= 128UL;
					this.m_ListAttributesDict["VersioningEnabled"] = value;
				}
				else
				{
					this.Flags &= 18446744073709027327UL;
				}
				this.m_ListAttributesDict["EnableMinorVersions"] = value;
			}
		}

		// Token: 0x17002289 RID: 8841
		// (get) Token: 0x0600763C RID: 30268 RVA: 0x00363FD2 File Offset: 0x003621D2
		// (set) Token: 0x0600763D RID: 30269 RVA: 0x0036400C File Offset: 0x0036220C
		[ClientCallable]
		public DraftVisibilityType DraftVersionVisibility
		{
			get
			{
				if (this.EnableMinorVersions || this.EnableModeration)
				{
					if ((this.Flags & 1048576UL) != 0UL)
					{
						return DraftVisibilityType.Author;
					}
					if ((this.Flags & 2097152UL) != 0UL)
					{
						return DraftVisibilityType.Approver;
					}
				}
				return DraftVisibilityType.Reader;
			}
			set
			{
				switch (value)
				{
				case DraftVisibilityType.Reader:
					this.Flags &= 18446744073708503039UL;
					this.Flags &= 18446744073707454463UL;
					break;
				case DraftVisibilityType.Author:
					this.Flags |= 1048576UL;
					this.Flags &= 18446744073707454463UL;
					break;
				case DraftVisibilityType.Approver:
					this.Flags &= 18446744073708503039UL;
					this.Flags |= 2097152UL;
					break;
				default:
					throw new ArgumentException();
				}
				this.m_ListAttributesDict["DraftVersionVisibility"] = (int)value;
			}
		}

		// Token: 0x1700228A RID: 8842
		// (get) Token: 0x0600763E RID: 30270 RVA: 0x003640C4 File Offset: 0x003622C4
		// (set) Token: 0x0600763F RID: 30271 RVA: 0x0036412C File Offset: 0x0036232C
		public DefaultItemOpen DefaultItemOpen
		{
			get
			{
				if (this.IrmEnabled && (Microsoft.SharePoint.Utilities.SPUtility.ContextCompatibilityLevel < 15 || SPWOPIHost.IsWacDisabledDueToIrm(this)))
				{
					return DefaultItemOpen.PreferClient;
				}
				if ((this.Flags & 2251799813685248UL) != 0UL)
				{
					if ((this.Flags & 268435456UL) != 0UL)
					{
						return DefaultItemOpen.Browser;
					}
					return DefaultItemOpen.PreferClient;
				}
				else
				{
					if (!this.ParentWeb.Site.BrowserDocumentsEnabled)
					{
						return DefaultItemOpen.PreferClient;
					}
					return DefaultItemOpen.Browser;
				}
			}
			set
			{
				switch (value)
				{
				case DefaultItemOpen.PreferClient:
					this.Flags &= 18446744073441116159UL;
					break;
				case DefaultItemOpen.Browser:
					this.Flags |= 268435456UL;
					break;
				default:
					throw new ArgumentException();
				}
				this.Flags |= 2251799813685248UL;
				this.m_ListAttributesDict["DefaultItemOpen"] = (int)value;
				this.m_ListAttributesDict["DefaultItemOpenUseListSetting"] = true;
			}
		}

		// Token: 0x1700228B RID: 8843
		// (get) Token: 0x06007640 RID: 30272 RVA: 0x003641BD File Offset: 0x003623BD
		// (set) Token: 0x06007641 RID: 30273 RVA: 0x003641D8 File Offset: 0x003623D8
		[ClientCallableProperty(SetProperty = false, IsBeta = true)]
		public bool DefaultItemOpenUseListSetting
		{
			get
			{
				return (this.Flags & 2251799813685248UL) != 0UL;
			}
			set
			{
				if (value)
				{
					this.Flags |= 2251799813685248UL;
					this.m_ListAttributesDict["DefaultItemOpenUseListSetting"] = true;
					return;
				}
				this.Flags &= 18444492273895866367UL;
				this.m_ListAttributesDict["DefaultItemOpenUseListSetting"] = false;
			}
		}

		// Token: 0x1700228C RID: 8844
		// (get) Token: 0x06007642 RID: 30274 RVA: 0x00364244 File Offset: 0x00362444
		// (set) Token: 0x06007643 RID: 30275 RVA: 0x00364278 File Offset: 0x00362478
		public bool ExcludeFromTemplate
		{
			get
			{
				return this.HasExternalDataSource || (this.Flags & 8192UL) != 0UL;
			}
			internal set
			{
				if (!this.HasExternalDataSource)
				{
					if (value)
					{
						this.Flags |= 8192UL;
						this.m_ListAttributesDict["DontSaveInTemplate"] = true;
						return;
					}
					this.Flags &= 18446744073709543423UL;
					this.m_ListAttributesDict["DontSaveInTemplate"] = false;
				}
			}
		}

		// Token: 0x1700228D RID: 8845
		// (get) Token: 0x06007644 RID: 30276 RVA: 0x003642E4 File Offset: 0x003624E4
		// (set) Token: 0x06007645 RID: 30277 RVA: 0x00364328 File Offset: 0x00362528
		[ClientCallable]
		public bool Hidden
		{
			get
			{
				object obj = this.m_ListAttributesDict["HiddenList"];
				bool flag;
				if (obj != null)
				{
					flag = (bool)obj;
				}
				else
				{
					flag = (this.Flags & 256UL) != 0UL;
				}
				return flag;
			}
			set
			{
				if (value)
				{
					this.Flags |= 256UL;
					this.OnQuickLaunch = false;
				}
				else
				{
					this.Flags &= 18446744073709551359UL;
				}
				this.m_ListAttributesDict["HiddenList"] = value;
			}
		}

		// Token: 0x06007646 RID: 30278 RVA: 0x00364380 File Offset: 0x00362580
		private static bool IsZeroRoundTripDisabledOnFarm()
		{
			bool flag = false;
			SPFarm local = SPFarm.Local;
			if (local == null)
			{
				ULS.SendTraceTag(2887832U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Local farm does not exist.  Therefore, treating as if 0RT is enabled on the farm.");
			}
			else
			{
				object obj = local.Properties["DisableOpenFileAsync"];
				if (obj == null)
				{
					ULS.SendTraceTag(2887833U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Local farm does not have a '{0}' property.  Therefore, 0RT is enabled on the farm.", new object[] { "DisableOpenFileAsync" });
				}
				else
				{
					bool? flag2 = obj as bool?;
					if (flag2 == null)
					{
						ULS.SendTraceTag(2887834U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "'{0}' property on local farm is not boolean (actual type:{1}).  Therefore, 0RT is enabled on the farm.", new object[]
						{
							"DisableOpenFileAsync",
							obj.GetType().Name
						});
					}
					else
					{
						flag = flag2.Value;
						ULS.SendTraceTag(2887835U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Value of '{0}' property on local farm is {1}.", new object[] { "DisableOpenFileAsync", flag });
					}
				}
			}
			return flag;
		}

		// Token: 0x1700228E RID: 8846
		// (get) Token: 0x06007647 RID: 30279 RVA: 0x00364486 File Offset: 0x00362686
		private static bool UseSPResourcePath
		{
			get
			{
				return !SPKillSwitch.IsActivated(SPList.s_guidUseSPResourcePath, "09/05/2016", "Use SPResourcePath KillSwitch");
			}
		}

		// Token: 0x1700228F RID: 8847
		// (get) Token: 0x06007648 RID: 30280 RVA: 0x0036449F File Offset: 0x0036269F
		private bool CanOpenFileAsync
		{
			get
			{
				return !SPList.IsZeroRoundTripDisabledOnFarm() && (!this.IrmEnabled || !SPIrmSettingsHelper.IsSiteSubscriptionIrmEnabled(this.ParentWeb.Site)) && !this.ForceCheckout;
			}
		}

		// Token: 0x17002290 RID: 8848
		// (get) Token: 0x06007649 RID: 30281 RVA: 0x003644D0 File Offset: 0x003626D0
		internal bool EffectiveExcludeFromOfflineClient
		{
			get
			{
				bool excludeOfflineClient = this.ParentWeb.SiteSubscriptionSettingsCache.ExcludeOfflineClient;
				return excludeOfflineClient || this.ExcludeFromOfflineClient;
			}
		}

		// Token: 0x17002291 RID: 8849
		// (get) Token: 0x0600764A RID: 30282 RVA: 0x003644FC File Offset: 0x003626FC
		// (set) Token: 0x0600764B RID: 30283 RVA: 0x00364544 File Offset: 0x00362744
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
		public bool ExcludeFromOfflineClient
		{
			get
			{
				object obj = this.m_ListAttributesDict["ExcludeFromOfflineClient"];
				bool flag;
				if (obj != null)
				{
					flag = (bool)obj;
				}
				else
				{
					flag = (this.Flags & 562949953421312UL) != 0UL;
				}
				return flag;
			}
			set
			{
				if (this.HasExternalDataSource && value != this.ExcludeFromOfflineClient)
				{
					string @string = SPResource.GetString(CultureInfo.CurrentUICulture, "ExternalDataLists_UnsupportedExcludeFromOfflineClientValue", new object[] { value });
					ULS.SendTraceTag(1651521389U, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.High, @string);
					throw new NotSupportedException(@string);
				}
				if (value)
				{
					this.Flags |= 562949953421312UL;
				}
				else
				{
					this.Flags &= 18446181123756130303UL;
				}
				this.m_ListAttributesDict["ExcludeFromOfflineClient"] = value;
			}
		}

		// Token: 0x17002292 RID: 8850
		// (get) Token: 0x0600764C RID: 30284 RVA: 0x003645E4 File Offset: 0x003627E4
		// (set) Token: 0x0600764D RID: 30285 RVA: 0x0036462C File Offset: 0x0036282C
		[ClientCallableProperty]
		public bool IsApplicationList
		{
			get
			{
				object obj = this.m_ListAttributesDict["IsApplicationList"];
				bool flag;
				if (obj != null)
				{
					flag = (bool)obj;
				}
				else
				{
					flag = (this.Flags & 4503599627370496UL) != 0UL;
				}
				return flag;
			}
			set
			{
				if (value)
				{
					this.Flags |= 4503599627370496UL;
				}
				else
				{
					this.Flags &= 18442240474082181119UL;
				}
				this.m_ListAttributesDict["IsApplicationList"] = value;
			}
		}

		// Token: 0x17002293 RID: 8851
		// (get) Token: 0x0600764E RID: 30286 RVA: 0x00364680 File Offset: 0x00362880
		[ClientCallableProperty(Name = "IsCatalog")]
		internal virtual bool IsCatalog_Client
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17002294 RID: 8852
		// (get) Token: 0x0600764F RID: 30287 RVA: 0x00364683 File Offset: 0x00362883
		[ClientCallable]
		public bool IsPrivate
		{
			get
			{
				return (this.Flags & 131072UL) != 0UL;
			}
		}

		// Token: 0x17002295 RID: 8853
		// (get) Token: 0x06007650 RID: 30288 RVA: 0x0036469C File Offset: 0x0036289C
		[ClientCallable]
		public bool AllowContentTypes
		{
			get
			{
				return this.BaseTemplate != SPListTemplateType.Survey && this.BaseTemplate != SPListTemplateType.ListTemplateCatalog && this.BaseTemplate != SPListTemplateType.SolutionCatalog && this.BaseTemplate != SPListTemplateType.WebPartCatalog && this.BaseTemplate != SPListTemplateType.WebTemplateCatalog && this.BaseTemplate != SPListTemplateType.Meetings && this.BaseTemplate != SPListTemplateType.MeetingObjective && this.BaseTemplate != SPListTemplateType.MeetingUser && this.BaseTemplate != SPListTemplateType.Agenda && this.BaseTemplate != SPListTemplateType.TextBox && this.BaseTemplate != SPListTemplateType.Decision && this.BaseTemplate != SPListTemplateType.ThingsToBring && this.BaseTemplate != SPListTemplateType.HomePageLibrary && !this.HasExternalDataSource && (this.Flags & 137438953472UL) == 0UL;
			}
		}

		// Token: 0x17002296 RID: 8854
		// (get) Token: 0x06007651 RID: 30289 RVA: 0x00364770 File Offset: 0x00362970
		// (set) Token: 0x06007652 RID: 30290 RVA: 0x00364773 File Offset: 0x00362973
		[ClientCallableProperty(Name = "DocumentTemplateUrl")]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.ServerRelativeUrl)]
		internal virtual string DocumentTemplateUrl_Client
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x17002297 RID: 8855
		// (get) Token: 0x06007653 RID: 30291 RVA: 0x00364775 File Offset: 0x00362975
		// (set) Token: 0x06007654 RID: 30292 RVA: 0x0036478C File Offset: 0x0036298C
		[ClientCallable]
		public bool ContentTypesEnabled
		{
			get
			{
				return (this.Flags & 4194304UL) != 0UL;
			}
			set
			{
				if (value && !this.AllowContentTypes)
				{
					throw new InvalidOperationException("This list does not allow content types");
				}
				if (value)
				{
					this.Flags |= 4194304UL;
				}
				else
				{
					this.Flags &= 18446744073705357311UL;
				}
				this.m_ListAttributesDict["EnableContentTypes"] = value;
			}
		}

		// Token: 0x17002298 RID: 8856
		// (get) Token: 0x06007655 RID: 30293 RVA: 0x003647F0 File Offset: 0x003629F0
		// (set) Token: 0x06007656 RID: 30294 RVA: 0x0036482C File Offset: 0x00362A2C
		[ClientCallable]
		public bool MultipleDataList
		{
			get
			{
				object obj = this.m_ListAttributesDict["GlobalMtgDataList"];
				if (obj != null)
				{
					return !(bool)obj;
				}
				return (this.Flags & 32UL) != 0UL;
			}
			set
			{
				if (value)
				{
					this.Flags |= 32UL;
				}
				else
				{
					this.Flags &= 18446744073709551583UL;
				}
				this.m_ListAttributesDict["GlobalMtgDataList"] = !value;
			}
		}

		// Token: 0x17002299 RID: 8857
		// (get) Token: 0x06007657 RID: 30295 RVA: 0x0036486C File Offset: 0x00362A6C
		// (set) Token: 0x06007658 RID: 30296 RVA: 0x003648A4 File Offset: 0x00362AA4
		public bool Ordered
		{
			get
			{
				object obj = this.m_ListAttributesDict["OrderedList"];
				if (obj != null)
				{
					return (bool)obj;
				}
				return (this.Flags & 1UL) != 0UL;
			}
			set
			{
				if (this.BaseType != SPBaseType.GenericList)
				{
					throw new NotSupportedException();
				}
				if (value)
				{
					this.Flags |= 1UL;
				}
				else
				{
					this.Flags &= 18446744073709551614UL;
				}
				this.m_ListAttributesDict["OrderedList"] = value;
			}
		}

		// Token: 0x1700229A RID: 8858
		// (get) Token: 0x06007659 RID: 30297 RVA: 0x003648F9 File Offset: 0x00362AF9
		// (set) Token: 0x0600765A RID: 30298 RVA: 0x00364910 File Offset: 0x00362B10
		public bool RootWebOnly
		{
			get
			{
				return (this.Flags & 16384UL) != 0UL;
			}
			set
			{
				if (value && this.ParentWeb != this.ParentWeb.Site.RootWeb)
				{
					throw new NotSupportedException();
				}
				if (value)
				{
					this.Flags |= 16384UL;
				}
				else
				{
					this.Flags &= 18446744073709535231UL;
				}
				this.m_ListAttributesDict["RootWebOnly"] = value;
			}
		}

		// Token: 0x1700229B RID: 8859
		// (get) Token: 0x0600765B RID: 30299 RVA: 0x0036497F File Offset: 0x00362B7F
		// (set) Token: 0x0600765C RID: 30300 RVA: 0x00364994 File Offset: 0x00362B94
		public bool RequestAccessEnabled
		{
			get
			{
				return (this.Flags & 512UL) == 0UL;
			}
			set
			{
				SPWeb parentWeb = this.ParentWeb;
				if (value)
				{
					if (!parentWeb.Site.WebApplication.RequestAccessEnabled)
					{
						throw new NotSupportedException(SPResource.GetString("EmailServiceNotConfigured", new object[0]));
					}
					if (SPWebService.ContentService.CreateActiveDirectoryAccounts)
					{
						throw new NotSupportedException(SPResource.GetString("RequestAccessNotAllowedOnVirtualServer", new object[0]));
					}
					if (!parentWeb.RequestAccessEnabled)
					{
						throw new NotSupportedException(SPResource.GetString("RequestAccessNotAllowedOnWebSite", new object[0]));
					}
					if (!this.HasUniqueRoleAssignments)
					{
						throw new InvalidOperationException(SPResource.GetString("ErrorInheritedPermissions", new object[0]));
					}
				}
				SPSecurity.SetListInHttpContext(HttpContext.Current, this.InternalName);
				parentWeb.Request.SetRequestAccessInfo(parentWeb.Url, this.InternalName, 1U, value, null);
				if (value)
				{
					this.Flags &= (ulong)(-513);
					return;
				}
				this.Flags |= 512UL;
			}
		}

		// Token: 0x1700229C RID: 8860
		// (get) Token: 0x0600765D RID: 30301 RVA: 0x00364A88 File Offset: 0x00362C88
		internal bool CommentsSupported
		{
			get
			{
				if (this.BaseTemplate == SPListTemplateType.WebPageLibrary)
				{
					return true;
				}
				SPSiteSubscription siteSubscription = this.ParentWeb.Site.SiteSubscription;
				Guid guid = ((siteSubscription != null) ? siteSubscription.Id.Id : Guid.Empty);
				return this.BaseType == SPBaseType.DocumentLibrary && VariantConfiguration.IsExpFeatureToggleEnabled(ExpFeatureId.CommentsOnFiles, guid);
			}
		}

		// Token: 0x0600765E RID: 30302 RVA: 0x00364AE0 File Offset: 0x00362CE0
		internal void SetRequestAccessOnImport(bool value)
		{
			SPWeb parentWeb = this.ParentWeb;
			SPSecurity.SetListInHttpContext(HttpContext.Current, this.InternalName);
			parentWeb.Request.SetRequestAccessInfo(parentWeb.Url, this.InternalName, 1U, value, null);
			if (value)
			{
				this.Flags &= (ulong)(-513);
				return;
			}
			this.Flags |= 512UL;
		}

		// Token: 0x1700229D RID: 8861
		// (get) Token: 0x0600765F RID: 30303 RVA: 0x00364B48 File Offset: 0x00362D48
		// (set) Token: 0x06007660 RID: 30304 RVA: 0x00364B90 File Offset: 0x00362D90
		public bool ShowUser
		{
			get
			{
				object obj = this.m_ListAttributesDict["showUsernames"];
				if (obj != null)
				{
					return (string)obj == "on";
				}
				return (this.Flags & 4096UL) != 0UL;
			}
			set
			{
				if (value)
				{
					this.Flags |= 4096UL;
					this.m_ListAttributesDict["showUsernames"] = "on";
					return;
				}
				this.Flags &= 18446744073709547519UL;
				this.m_ListAttributesDict["showUsernames"] = "off";
			}
		}

		// Token: 0x1700229E RID: 8862
		// (get) Token: 0x06007661 RID: 30305 RVA: 0x00364BF4 File Offset: 0x00362DF4
		// (set) Token: 0x06007662 RID: 30306 RVA: 0x00364C40 File Offset: 0x00362E40
		public bool EnablePeopleSelector
		{
			get
			{
				object obj = this.m_ListAttributesDict["enablePeopleSelector"];
				if (obj != null)
				{
					return (string)obj == "TRUE";
				}
				return (this.Flags & 8796093022208UL) != 0UL;
			}
			set
			{
				bool enablePeopleSelector = this.EnablePeopleSelector;
				if (!this.m_bSelectorsDirty)
				{
					this.m_bSelectorsDirty = enablePeopleSelector != value;
				}
				string text;
				if (value)
				{
					this.Flags |= 8796093022208UL;
					text = "TRUE";
				}
				else
				{
					this.Flags &= 18446735277616529407UL;
					text = "FALSE";
				}
				this.m_ListAttributesDict["enablePeopleSelector"] = text;
			}
		}

		// Token: 0x1700229F RID: 8863
		// (get) Token: 0x06007663 RID: 30307 RVA: 0x00364CC0 File Offset: 0x00362EC0
		// (set) Token: 0x06007664 RID: 30308 RVA: 0x00364D0C File Offset: 0x00362F0C
		public bool EnableResourceSelector
		{
			get
			{
				object obj = this.m_ListAttributesDict["enableResourceSelector"];
				if (obj != null)
				{
					return (string)obj == "TRUE";
				}
				return (this.Flags & 35184372088832UL) != 0UL;
			}
			set
			{
				bool enableResourceSelector = this.EnableResourceSelector;
				if (!this.m_bSelectorsDirty)
				{
					this.m_bSelectorsDirty = enableResourceSelector != value;
				}
				string text;
				if (value)
				{
					this.Flags |= 35184372088832UL;
					text = "TRUE";
				}
				else
				{
					this.Flags &= 18446708889337462783UL;
					text = "FALSE";
				}
				this.m_ListAttributesDict["enableResourceSelector"] = text;
			}
		}

		// Token: 0x170022A0 RID: 8864
		// (get) Token: 0x06007665 RID: 30309 RVA: 0x00364D8C File Offset: 0x00362F8C
		// (set) Token: 0x06007666 RID: 30310 RVA: 0x00364DD4 File Offset: 0x00362FD4
		public bool AllowEveryoneViewItems
		{
			get
			{
				object obj = this.m_ListAttributesDict["AllowEveryoneViewItems"];
				if (obj != null)
				{
					return (string)obj == "TRUE";
				}
				return (this.Flags & 33554432UL) != 0UL;
			}
			set
			{
				if (value)
				{
					this.Flags |= 33554432UL;
					this.m_ListAttributesDict["AllowEveryoneViewItems"] = "TRUE";
					return;
				}
				this.Flags &= 18446744073675997183UL;
				this.m_ListAttributesDict["AllowEveryoneViewItems"] = "FALSE";
			}
		}

		// Token: 0x170022A1 RID: 8865
		// (get) Token: 0x06007667 RID: 30311 RVA: 0x00364E38 File Offset: 0x00363038
		// (set) Token: 0x06007668 RID: 30312 RVA: 0x00364E80 File Offset: 0x00363080
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
		public int ReadSecurity
		{
			get
			{
				object obj = this.m_ListAttributesDict["ReadSecurity"];
				if (obj != null)
				{
					return (int)obj;
				}
				this.EnsurePropsFresh();
				return (int)this.m_arrListProps[(int)((UIntPtr)23), (int)((UIntPtr)this.m_iRow)];
			}
			set
			{
				this.CheckPermissions(SPBasePermissions.CancelCheckout);
				if (value == 1 || value == 2)
				{
					this.m_arrListProps[(int)((UIntPtr)23), (int)((UIntPtr)this.m_iRow)] = value;
					this.m_ListAttributesDict["ReadSecurity"] = value;
					return;
				}
				throw new ArgumentException();
			}
		}

		// Token: 0x170022A2 RID: 8866
		// (get) Token: 0x06007669 RID: 30313 RVA: 0x00364ED8 File Offset: 0x003630D8
		// (set) Token: 0x0600766A RID: 30314 RVA: 0x00364F20 File Offset: 0x00363120
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
		public int WriteSecurity
		{
			get
			{
				object obj = this.m_ListAttributesDict["WriteSecurity"];
				if (obj != null)
				{
					return (int)obj;
				}
				this.EnsurePropsFresh();
				return (int)this.m_arrListProps[(int)((UIntPtr)24), (int)((UIntPtr)this.m_iRow)];
			}
			set
			{
				this.CheckPermissions(SPBasePermissions.CancelCheckout);
				if (value == 1 || value == 2 || value == 4)
				{
					this.m_arrListProps[(int)((UIntPtr)24), (int)((UIntPtr)this.m_iRow)] = value;
					this.m_ListAttributesDict["WriteSecurity"] = value;
					return;
				}
				throw new ArgumentException();
			}
		}

		// Token: 0x170022A3 RID: 8867
		// (get) Token: 0x0600766B RID: 30315 RVA: 0x00364F7C File Offset: 0x0036317C
		// (set) Token: 0x0600766C RID: 30316 RVA: 0x00365023 File Offset: 0x00363223
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
		public bool OnQuickLaunch
		{
			get
			{
				if (!this.m_bOnQuickLaunchInited)
				{
					string defaultViewUrl = this.DefaultViewUrl;
					if (defaultViewUrl == "")
					{
						this.m_bOnQuickLaunch = false;
					}
					else
					{
						SPSecurity.SetListInHttpContext(HttpContext.Current, this.InternalName);
						SPWeb parentWeb = this.ParentWeb;
						SPListTemplate serverTemplate = this.ServerTemplate;
						if (serverTemplate != null && serverTemplate.UseRootFolderForNavigation)
						{
							this.m_bOnQuickLaunch = parentWeb.Request.NavStructContainsPage(parentWeb.Url, this.RootFolderUrl);
						}
						else
						{
							this.m_bOnQuickLaunch = parentWeb.Request.NavStructContainsPage(parentWeb.Url, this.DefaultViewUrl);
						}
					}
					this.m_bOnQuickLaunchInited = true;
				}
				return this.m_bOnQuickLaunch;
			}
			set
			{
				this.m_bOnQuickLaunch = value;
				this.m_bOnQuickLaunchInited = true;
				if (value)
				{
					this.Hidden = false;
				}
				this.m_ListAttributesDict["displayOnLeft"] = (value ? "TRUE" : "FALSE");
			}
		}

		// Token: 0x170022A4 RID: 8868
		// (get) Token: 0x0600766D RID: 30317 RVA: 0x0036505C File Offset: 0x0036325C
		// (set) Token: 0x0600766E RID: 30318 RVA: 0x003650F8 File Offset: 0x003632F8
		[ClientCallableProperty]
		public SPListExperience ListExperienceOptions
		{
			get
			{
				SPListExperience splistExperience = SPListExperience.Auto;
				string text = this.m_ListAttributesDict["Experience"] as string;
				if (text != null)
				{
					string text2;
					if ((text2 = text) != null)
					{
						if (!(text2 == "New"))
						{
							if (!(text2 == "Classic"))
							{
								if (!(text2 == "Auto"))
								{
								}
							}
							else
							{
								splistExperience = SPListExperience.ClassicExperience;
							}
						}
						else
						{
							splistExperience = SPListExperience.NewExperience;
						}
					}
				}
				else
				{
					if ((this.Flags2 & 16UL) != 0UL && (this.Flags2 & 32UL) == 0UL)
					{
						splistExperience = SPListExperience.NewExperience;
					}
					if ((this.Flags2 & 32UL) != 0UL && (this.Flags2 & 16UL) == 0UL)
					{
						splistExperience = SPListExperience.ClassicExperience;
					}
				}
				return splistExperience;
			}
			set
			{
				if (value == SPListExperience.NewExperience)
				{
					this.Flags2 |= 16UL;
					this.m_ListAttributesDict["Experience"] = "New";
					ULS.SendTraceTag(17896966U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "NewListExperience");
				}
				else
				{
					this.Flags2 &= 18446744073709551599UL;
				}
				if (value == SPListExperience.ClassicExperience)
				{
					this.Flags2 |= 32UL;
					this.m_ListAttributesDict["Experience"] = "Classic";
					ULS.SendTraceTag(17896967U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "ClassicListExperience");
				}
				else
				{
					this.Flags2 &= 18446744073709551583UL;
				}
				if (value == SPListExperience.Auto)
				{
					this.m_ListAttributesDict["Experience"] = "Auto";
					ULS.SendTraceTag(17896968U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "AutoListExperience");
				}
			}
		}

		// Token: 0x170022A5 RID: 8869
		// (get) Token: 0x0600766F RID: 30319 RVA: 0x003651D8 File Offset: 0x003633D8
		// (set) Token: 0x06007670 RID: 30320 RVA: 0x00365211 File Offset: 0x00363411
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
		public bool EnableAssignToEmail
		{
			get
			{
				object obj = this.m_ListAttributesDict["EnableAssignToEmail"];
				if (obj != null)
				{
					return (bool)obj;
				}
				return (this.Flags & 64UL) != 0UL;
			}
			set
			{
				if (value)
				{
					this.Flags |= 64UL;
				}
				else
				{
					this.Flags &= 18446744073709551551UL;
				}
				this.m_ListAttributesDict["EnableAssignToEmail"] = value;
			}
		}

		// Token: 0x170022A6 RID: 8870
		// (get) Token: 0x06007671 RID: 30321 RVA: 0x0036524E File Offset: 0x0036344E
		// (set) Token: 0x06007672 RID: 30322 RVA: 0x00365264 File Offset: 0x00363464
		public bool EnableSyndication
		{
			get
			{
				return (this.Flags & 274877906944UL) == 0UL;
			}
			set
			{
				if (!value)
				{
					this.Flags |= 274877906944UL;
					this.m_ListAttributesDict["syndicationDisabled"] = "on";
					return;
				}
				if (this.HasExternalDataSource)
				{
					SPExternalList.ThrowNotSupportedValueForSetter("EnableSyndication", value, base.GetType());
				}
				this.Flags &= 18446743798831644671UL;
				this.m_ListAttributesDict["syndicationDisabled"] = "off";
			}
		}

		// Token: 0x170022A7 RID: 8871
		// (get) Token: 0x06007673 RID: 30323 RVA: 0x003652E9 File Offset: 0x003634E9
		public bool AllowRssFeeds
		{
			get
			{
				return this.ParentWeb.AllowRssFeeds && this.EnableSyndication;
			}
		}

		// Token: 0x170022A8 RID: 8872
		// (get) Token: 0x06007674 RID: 30324 RVA: 0x00365300 File Offset: 0x00363500
		// (set) Token: 0x06007675 RID: 30325 RVA: 0x0036531C File Offset: 0x0036351C
		[ClientCallable]
		public bool IrmEnabled
		{
			get
			{
				return (this.Flags & 549755813888UL) != 0UL;
			}
			[ClientCallableExceptionConstraint(FixedId = "a", Condition = "External list does not support setting the IrmEnabled property.", ErrorType = typeof(NotSupportedException))]
			set
			{
				if (value)
				{
					if (this.HasExternalDataSource)
					{
						SPExternalList.ThrowNotSupportedValueForSetter("IrmEnabled", value, base.GetType());
					}
					this.Flags |= 549755813888UL;
				}
				else
				{
					this.Flags &= 18446743523953737727UL;
				}
				this.m_ListAttributesDict["IrmEnabled"] = value;
			}
		}

		// Token: 0x170022A9 RID: 8873
		// (get) Token: 0x06007676 RID: 30326 RVA: 0x0036538E File Offset: 0x0036358E
		// (set) Token: 0x06007677 RID: 30327 RVA: 0x003653B4 File Offset: 0x003635B4
		[ClientCallable]
		public bool IrmExpire
		{
			get
			{
				return this.IrmEnabled && (this.Flags & 1099511627776UL) != 0UL;
			}
			[ClientCallableExceptionConstraint(FixedId = "a", Condition = "External list does not support setting the IrmExpire property.", ErrorType = typeof(NotSupportedException))]
			set
			{
				if (value)
				{
					if (this.HasExternalDataSource)
					{
						SPExternalList.ThrowNotSupportedValueForSetter("IrmExpire", value, base.GetType());
					}
					this.Flags |= 1099511627776UL;
				}
				else
				{
					this.Flags &= 18446742974197923839UL;
				}
				this.m_ListAttributesDict["IrmExpire"] = value;
			}
		}

		// Token: 0x170022AA RID: 8874
		// (get) Token: 0x06007678 RID: 30328 RVA: 0x00365426 File Offset: 0x00363626
		// (set) Token: 0x06007679 RID: 30329 RVA: 0x0036544C File Offset: 0x0036364C
		[ClientCallable]
		public bool IrmReject
		{
			get
			{
				return this.IrmEnabled && (this.Flags & 2199023255552UL) != 0UL;
			}
			[ClientCallableExceptionConstraint(FixedId = "a", Condition = "External list does not support setting the IrmReject property.", ErrorType = typeof(NotSupportedException))]
			set
			{
				if (value)
				{
					if (this.HasExternalDataSource)
					{
						SPExternalList.ThrowNotSupportedValueForSetter("IrmReject", value, base.GetType());
					}
					this.Flags |= 2199023255552UL;
				}
				else
				{
					this.Flags &= 18446741874686296063UL;
				}
				this.m_ListAttributesDict["IrmReject"] = value;
			}
		}

		// Token: 0x170022AB RID: 8875
		// (get) Token: 0x0600767A RID: 30330 RVA: 0x003654C0 File Offset: 0x003636C0
		// (set) Token: 0x0600767B RID: 30331 RVA: 0x00365500 File Offset: 0x00363700
		public bool EnableSchemaCaching
		{
			get
			{
				object obj = this.m_ListAttributesDict["CacheSchema"];
				if (obj != null)
				{
					return (bool)obj;
				}
				return (this.Flags & 8589934592UL) != 0UL;
			}
			set
			{
				if (value)
				{
					this.Flags |= 8589934592UL;
					this.m_ListAttributesDict["CacheSchema"] = "TRUE";
					return;
				}
				this.Flags &= 18446744065119617023UL;
				this.m_ListAttributesDict["CacheSchema"] = "FALSE";
			}
		}

		// Token: 0x170022AC RID: 8876
		// (get) Token: 0x0600767C RID: 30332 RVA: 0x00365568 File Offset: 0x00363768
		// (set) Token: 0x0600767D RID: 30333 RVA: 0x003655A8 File Offset: 0x003637A8
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public SPCalculationOptions CalculationOptions
		{
			get
			{
				SPCalculationOptions spcalculationOptions = SPCalculationOptions.None;
				if ((this.Flags & 140737488355328UL) != 0UL)
				{
					spcalculationOptions |= SPCalculationOptions.PreserveEmptyValues;
				}
				if ((this.Flags & 72057594037927936UL) != 0UL)
				{
					spcalculationOptions |= SPCalculationOptions.StrictTypeCoercion;
				}
				return spcalculationOptions;
			}
			set
			{
				if (value != SPCalculationOptions.None && this.HasExternalDataSource)
				{
					SPExternalList.ThrowNotSupportedValueForSetter("CalculationOptions", value, base.GetType());
				}
				if ((value & SPCalculationOptions.PreserveEmptyValues) != SPCalculationOptions.None)
				{
					this.Flags |= 140737488355328UL;
					this.m_ListAttributesDict["PreserveEmptyValues"] = "TRUE";
				}
				else
				{
					this.Flags &= 18446603336221196287UL;
					this.m_ListAttributesDict["PreserveEmptyValues"] = "FALSE";
				}
				if ((value & SPCalculationOptions.StrictTypeCoercion) != SPCalculationOptions.None)
				{
					this.Flags |= 72057594037927936UL;
					this.m_ListAttributesDict["StrictTypeCoercion"] = "TRUE";
					return;
				}
				this.Flags &= 18374686479671623679UL;
				this.m_ListAttributesDict["StrictTypeCoercion"] = "FALSE";
			}
		}

		// Token: 0x170022AD RID: 8877
		// (get) Token: 0x0600767E RID: 30334 RVA: 0x00365690 File Offset: 0x00363890
		// (set) Token: 0x0600767F RID: 30335 RVA: 0x003656D0 File Offset: 0x003638D0
		public bool DisableGridEditing
		{
			get
			{
				object obj = this.m_ListAttributesDict["DisableGridEditing"];
				if (obj != null)
				{
					return (bool)obj;
				}
				return (this.Flags & 9007199254740992UL) != 0UL;
			}
			set
			{
				if (value)
				{
					this.Flags |= 9007199254740992UL;
				}
				else
				{
					if (this.HasExternalDataSource)
					{
						SPExternalList.ThrowNotSupportedValueForSetter("DisableGridEditing", value, base.GetType());
					}
					this.Flags &= 18437736874454810623UL;
				}
				this.m_ListAttributesDict["DisableGridEditing"] = value;
			}
		}

		// Token: 0x170022AE RID: 8878
		// (get) Token: 0x06007680 RID: 30336 RVA: 0x00365744 File Offset: 0x00363944
		// (set) Token: 0x06007681 RID: 30337 RVA: 0x0036579C File Offset: 0x0036399C
		[ClientCallableProperty(SetProperty = false, ExcludeFromDefaultRetrieve = true)]
		public SPBrowserFileHandling BrowserFileHandling
		{
			get
			{
				object obj = this.m_ListAttributesDict["BrowserFileHandling"];
				bool flag;
				if (obj != null)
				{
					flag = !string.Equals((string)obj, "permissive", StringComparison.Ordinal);
				}
				else
				{
					flag = 0UL != (this.Flags & 18014398509481984UL);
				}
				if (!flag)
				{
					return SPBrowserFileHandling.Permissive;
				}
				return SPBrowserFileHandling.Strict;
			}
			[ClientCallableExceptionConstraint(FixedId = "1", ErrorType = typeof(ArgumentException), Condition = "The specified value MUST be SPBrowserFileHandling.Permissive or SPBrowserFileHandling.Strict")]
			set
			{
				switch (value)
				{
				case SPBrowserFileHandling.Permissive:
					this.Flags |= 18014398509481984UL;
					this.m_ListAttributesDict["BrowserFileHandling"] = "permissive";
					return;
				case SPBrowserFileHandling.Strict:
					this.Flags &= 18428729675200069631UL;
					this.m_ListAttributesDict["BrowserFileHandling"] = "strict";
					return;
				default:
					throw Microsoft.SharePoint.Utilities.SPUtility.GetStandardArgumentException("value");
				}
			}
		}

		// Token: 0x170022AF RID: 8879
		// (get) Token: 0x06007682 RID: 30338 RVA: 0x00365820 File Offset: 0x00363A20
		// (set) Token: 0x06007683 RID: 30339 RVA: 0x00365860 File Offset: 0x00363A60
		public bool NeedUpdateSiteClientTag
		{
			get
			{
				object obj = this.m_ListAttributesDict["NeedUpdateSiteClientTag"];
				if (obj != null)
				{
					return (bool)obj;
				}
				return 0UL != (this.Flags & 288230376151711744UL);
			}
			set
			{
				if (value)
				{
					this.Flags |= 288230376151711744UL;
				}
				else
				{
					this.Flags &= 18158513697557839871UL;
				}
				this.m_ListAttributesDict["NeedUpdateSiteClientTag"] = value;
			}
		}

		// Token: 0x170022B0 RID: 8880
		// (get) Token: 0x06007684 RID: 30340 RVA: 0x003658B4 File Offset: 0x00363AB4
		[ClientCallable]
		public string EntityTypeName
		{
			get
			{
				if (this.m_entityTypeName == null)
				{
					this.m_entityTypeName = SPListItemEntityMetadata.GetListEntityTypeName(this);
				}
				return this.m_entityTypeName;
			}
		}

		// Token: 0x170022B1 RID: 8881
		// (get) Token: 0x06007685 RID: 30341 RVA: 0x003658D0 File Offset: 0x00363AD0
		[ClientCallable]
		public string ListItemEntityTypeFullName
		{
			get
			{
				return "SP.Data." + this.EntityTypeName + "Item";
			}
		}

		// Token: 0x170022B2 RID: 8882
		// (get) Token: 0x06007686 RID: 30342 RVA: 0x003658E8 File Offset: 0x00363AE8
		// (set) Token: 0x06007687 RID: 30343 RVA: 0x00365928 File Offset: 0x00363B28
		public bool NavigateForFormsPages
		{
			get
			{
				object obj = this.m_ListAttributesDict["NavigateForFormsPages"];
				if (obj != null)
				{
					return (bool)obj;
				}
				return 0UL != (this.Flags & 36028797018963968UL);
			}
			set
			{
				if (value)
				{
					this.Flags |= 36028797018963968UL;
				}
				else
				{
					this.Flags &= 18410715276690587647UL;
				}
				this.m_ListAttributesDict["NavigateForFormsPages"] = value;
			}
		}

		// Token: 0x170022B3 RID: 8883
		// (get) Token: 0x06007688 RID: 30344 RVA: 0x0036597C File Offset: 0x00363B7C
		// (set) Token: 0x06007689 RID: 30345 RVA: 0x003659C8 File Offset: 0x00363BC8
		public bool EnforceDataValidation
		{
			get
			{
				string text = this.m_ListAttributesDict["EnforceDataValidation"] as string;
				if (text != null)
				{
					return string.Equals(text, "TRUE", StringComparison.Ordinal);
				}
				return (this.Flags & 1125899906842624UL) != 0UL;
			}
			set
			{
				if (value)
				{
					if (this.HasExternalDataSource)
					{
						SPExternalList.ThrowNotSupportedValueForSetter("EnforceDataValidation", value, base.GetType());
					}
					this.Flags |= 1125899906842624UL;
					this.m_ListAttributesDict["EnforceDataValidation"] = "TRUE";
					return;
				}
				this.Flags &= 18445618173802708991UL;
				this.m_ListAttributesDict["EnforceDataValidation"] = "FALSE";
			}
		}

		// Token: 0x170022B4 RID: 8884
		// (get) Token: 0x0600768A RID: 30346 RVA: 0x00365A50 File Offset: 0x00363C50
		// (set) Token: 0x0600768B RID: 30347 RVA: 0x00365A90 File Offset: 0x00363C90
		public bool ReadOnlyUI
		{
			get
			{
				object obj = this.m_ListAttributesDict["ReadOnlyUI"];
				if (obj != null)
				{
					return (bool)obj;
				}
				return (this.Flags & 576460752303423488UL) != 0UL;
			}
			set
			{
				if (value)
				{
					this.Flags |= 576460752303423488UL;
				}
				else
				{
					this.Flags &= 17870283321406128127UL;
				}
				this.m_ListAttributesDict["ReadOnlyUI"] = value;
			}
		}

		// Token: 0x170022B5 RID: 8885
		// (get) Token: 0x0600768C RID: 30348 RVA: 0x00365AE4 File Offset: 0x00363CE4
		// (set) Token: 0x0600768D RID: 30349 RVA: 0x00365B68 File Offset: 0x00363D68
		public bool IncludedInMyFilesScope
		{
			get
			{
				object obj = this.m_ListAttributesDict["IncludedInMyFilesScope"];
				if (obj != null)
				{
					bool flag = false;
					if (!bool.TryParse(obj.ToString(), out flag))
					{
						ULS.SendTraceTag(4863317U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Unexpected value '{0}' found for '{1}' attibute for listId '{2}'", new object[] { obj, "IncludedInMyFilesScope", this.ID });
					}
					return flag;
				}
				return (this.Flags & 2305843009213693952UL) != 0UL;
			}
			set
			{
				if (this.ParentWeb.WebTemplateId == 21 && this.BaseTemplate == SPListTemplateType.MySiteDocumentLibrary)
				{
					if (value)
					{
						this.Flags |= 2305843009213693952UL;
					}
					else
					{
						if (!value)
						{
							ULS.SendTraceTag(4863318U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Setting IncludedInMyFilesScope to 'true' for list [Id = '{0}', WebId = '{1}', ListTemplate = '{2}', WebTemplate = '{3}']", new object[]
							{
								this.ID,
								this.ParentWeb.ID,
								this.BaseTemplate,
								this.ParentWeb.WebTemplateId
							});
						}
						this.Flags |= 2305843009213693952UL;
						value = true;
					}
				}
				else
				{
					if (value)
					{
						ULS.SendTraceTag(4863319U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "IncludedInMyFilesScope cannot be set to 'true' for list [Id = '{0}', WebId = '{1}', ListTemplate = '{2}', WebTemplate = '{3}']", new object[]
						{
							this.ID,
							this.ParentWeb.ID,
							this.BaseTemplate,
							this.ParentWeb.WebTemplateId
						});
						throw new NotSupportedException();
					}
					this.Flags &= 16140901064495857663UL;
				}
				this.m_ListAttributesDict["IncludedInMyFilesScope"] = value;
			}
		}

		// Token: 0x170022B6 RID: 8886
		// (get) Token: 0x0600768E RID: 30350 RVA: 0x00365CC8 File Offset: 0x00363EC8
		// (set) Token: 0x0600768F RID: 30351 RVA: 0x00365D03 File Offset: 0x00363F03
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		internal bool UnrestrictedUpdate
		{
			get
			{
				if (!this.m_bUnrestrictedUpdateInited && this.ParentWeb.CurrentUser != null && this.ParentWeb.CurrentUser.ID == 1073741823)
				{
					this.m_bUnrestrictedUpdate = true;
				}
				return this.m_bUnrestrictedUpdate;
			}
			set
			{
				this.m_bUnrestrictedUpdate = value;
			}
		}

		// Token: 0x170022B7 RID: 8887
		// (get) Token: 0x06007690 RID: 30352 RVA: 0x00365D0C File Offset: 0x00363F0C
		// (set) Token: 0x06007691 RID: 30353 RVA: 0x00365D4C File Offset: 0x00363F4C
		public bool RestrictUserUpdates
		{
			get
			{
				object obj = this.m_ListAttributesDict["RestrictUserUpdates"];
				if (obj != null)
				{
					return (bool)obj;
				}
				return (this.Flags & 1152921504606846976UL) != 0UL;
			}
			set
			{
				if (value && this.BaseType == SPBaseType.DocumentLibrary)
				{
					throw new NotSupportedException();
				}
				if (((this.RestrictUserUpdates && !value) || (!this.RestrictUserUpdates && value)) && !this.UnrestrictedUpdate && this.ItemCount != 0)
				{
					throw new NotSupportedException();
				}
				if (value)
				{
					this.Flags |= 1152921504606846976UL;
				}
				else
				{
					this.Flags &= 17293822569102704639UL;
				}
				this.m_ListAttributesDict["RestrictUserUpdates"] = value;
			}
		}

		// Token: 0x170022B8 RID: 8888
		// (get) Token: 0x06007692 RID: 30354 RVA: 0x00365DE0 File Offset: 0x00363FE0
		internal override SPSecurableObjectImpl SecurableObjectImpl
		{
			get
			{
				if (this.m_SecurableObjectImpl == null)
				{
					Guid guid = (Guid)this.m_arrListProps[(int)((UIntPtr)33), (int)((UIntPtr)this.m_iRow)];
					bool flag = guid != this.ParentWeb.RoleAssignments.Id;
					this.m_SecurableObjectImpl = new SPSecurableObjectImpl(this.ParentWeb, this, guid, this.InternalName, flag, SPObjectType.List, this.InternalName);
				}
				return this.m_SecurableObjectImpl;
			}
		}

		// Token: 0x170022B9 RID: 8889
		// (get) Token: 0x06007693 RID: 30355 RVA: 0x00365E4E File Offset: 0x0036404E
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public override SPReusableAcl ReusableAcl
		{
			get
			{
				return this.GetReusableAcl(true, false);
			}
		}

		// Token: 0x06007694 RID: 30356 RVA: 0x00365E58 File Offset: 0x00364058
		internal override SPReusableAcl GetReusableAcl(bool requirePermissionCheck, bool useCache)
		{
			if (useCache && !requirePermissionCheck)
			{
				if (this.m_acl == null)
				{
					this.m_acl = new SPReusableAcl(this.m_Lists.Web.Request, this.m_Lists.Web.DefaultUrl, this.SecurableObjectImpl.ScopeId, requirePermissionCheck);
				}
				return this.m_acl;
			}
			return new SPReusableAcl(this.m_Lists.Web.Request, this.m_Lists.Web.DefaultUrl, this.SecurableObjectImpl.ScopeId, requirePermissionCheck);
		}

		// Token: 0x170022BA RID: 8890
		// (get) Token: 0x06007695 RID: 30357 RVA: 0x00365EE4 File Offset: 0x003640E4
		[PoundPercentUnsafe(ID = "db2a2444-c301-4d70-a6df-38e7ac709538")]
		internal string RootFolderUrl
		{
			get
			{
				this.EnsurePropsFresh();
				string text = (string)this.m_arrListProps[(int)((UIntPtr)22), (int)((UIntPtr)this.m_iRow)];
				if (text == null || text.Length == 0)
				{
					SPListCollection splistCollection = new SPListCollection(this.ParentWeb);
					text = splistCollection[this.ID].RootFolderUrl;
					this.m_arrListProps[(int)((UIntPtr)22), (int)((UIntPtr)this.m_iRow)] = text;
				}
				return text;
			}
		}

		// Token: 0x170022BB RID: 8891
		// (get) Token: 0x06007696 RID: 30358 RVA: 0x00365F52 File Offset: 0x00364152
		[SuppressPoundPercentUnsafeRef(new string[] { "db2a2444-c301-4d70-a6df-38e7ac709538" })]
		internal SPResourcePath RootFolderPath
		{
			get
			{
				return SPResourcePath.FromDecodedUrl(this.RootFolderUrl);
			}
		}

		// Token: 0x170022BC RID: 8892
		// (get) Token: 0x06007697 RID: 30359 RVA: 0x00365F5F File Offset: 0x0036415F
		internal Guid RootFolderUniqueId
		{
			get
			{
				this.EnsurePropsFresh();
				return (Guid)this.m_arrListProps[(int)((UIntPtr)47), (int)((UIntPtr)this.m_iRow)];
			}
		}

		// Token: 0x170022BD RID: 8893
		// (get) Token: 0x06007698 RID: 30360 RVA: 0x00365F81 File Offset: 0x00364181
		internal Hashtable Properties
		{
			get
			{
				return this.RootFolder.Properties;
			}
		}

		// Token: 0x170022BE RID: 8894
		// (get) Token: 0x06007699 RID: 30361 RVA: 0x00365F8E File Offset: 0x0036418E
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public ISet<string> IndexedRootFolderPropertyKeys
		{
			get
			{
				return this.RootFolder.IndexedPropertyKeys;
			}
		}

		// Token: 0x170022BF RID: 8895
		// (get) Token: 0x0600769A RID: 30362 RVA: 0x00365F9C File Offset: 0x0036419C
		// (set) Token: 0x0600769B RID: 30363 RVA: 0x0036609B File Offset: 0x0036429B
		public SPAlertTemplate AlertTemplate
		{
			get
			{
				SPAlertTemplateCollection spalertTemplateCollection = new SPAlertTemplateCollection((SPWebService)this.m_Lists.Web.Site.WebApplication.Parent);
				SPAlertTemplate spalertTemplate = null;
				if (this.m_bAlertTemplateIdDirty)
				{
					spalertTemplate = spalertTemplateCollection[this.m_strAlertTemplateName];
				}
				else if (this.Properties["vti_AlertTemplateName"] != null)
				{
					string text = (string)this.Properties["vti_AlertTemplateName"];
					if (!string.IsNullOrEmpty(text))
					{
						spalertTemplate = spalertTemplateCollection[text];
					}
				}
				if (spalertTemplate == null)
				{
					spalertTemplate = spalertTemplateCollection.GetDefaultTemplateOnBaseListType(this.BaseTemplate, SPAlertDeliveryChannels.Email);
				}
				if (spalertTemplate == null)
				{
					SPListTemplateType splistTemplateType = SPListTemplateType.InvalidType;
					switch (this.BaseType)
					{
					case SPBaseType.GenericList:
						splistTemplateType = SPListTemplateType.GenericList;
						break;
					case SPBaseType.DocumentLibrary:
						splistTemplateType = SPListTemplateType.DocumentLibrary;
						break;
					case SPBaseType.DiscussionBoard:
						splistTemplateType = SPListTemplateType.DiscussionBoard;
						break;
					case SPBaseType.Survey:
						splistTemplateType = SPListTemplateType.Survey;
						break;
					case SPBaseType.Issue:
						splistTemplateType = SPListTemplateType.IssueTracking;
						break;
					}
					if (splistTemplateType != SPListTemplateType.InvalidType && splistTemplateType != this.BaseTemplate)
					{
						spalertTemplate = spalertTemplateCollection.GetDefaultTemplateOnBaseListType(splistTemplateType, SPAlertDeliveryChannels.Email);
					}
				}
				return spalertTemplate;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.m_strAlertTemplateName = value.Name;
				this.m_bAlertTemplateIdDirty = true;
				this.m_bMiscPropsDirty = true;
			}
		}

		// Token: 0x170022C0 RID: 8896
		// (get) Token: 0x0600769C RID: 30364 RVA: 0x003660CC File Offset: 0x003642CC
		// (set) Token: 0x0600769D RID: 30365 RVA: 0x003661CB File Offset: 0x003643CB
		public SPAlertTemplate SmsAlertTemplate
		{
			get
			{
				SPAlertTemplateCollection spalertTemplateCollection = new SPAlertTemplateCollection((SPWebService)this.m_Lists.Web.Site.WebApplication.Parent);
				SPAlertTemplate spalertTemplate = null;
				if (this.m_bSmsAlertTemplateIdDirty)
				{
					spalertTemplate = spalertTemplateCollection[this.m_strSmsAlertTemplateName];
				}
				else if (this.Properties["vti_SmsAlertTemplateName"] != null)
				{
					string text = (string)this.Properties["vti_SmsAlertTemplateName"];
					if (!string.IsNullOrEmpty(text))
					{
						spalertTemplate = spalertTemplateCollection[text];
					}
				}
				if (spalertTemplate == null)
				{
					spalertTemplate = spalertTemplateCollection.GetDefaultTemplateOnBaseListType(this.BaseTemplate, SPAlertDeliveryChannels.Sms);
				}
				if (spalertTemplate == null)
				{
					SPListTemplateType splistTemplateType = SPListTemplateType.InvalidType;
					switch (this.BaseType)
					{
					case SPBaseType.GenericList:
						splistTemplateType = SPListTemplateType.GenericList;
						break;
					case SPBaseType.DocumentLibrary:
						splistTemplateType = SPListTemplateType.DocumentLibrary;
						break;
					case SPBaseType.DiscussionBoard:
						splistTemplateType = SPListTemplateType.DiscussionBoard;
						break;
					case SPBaseType.Survey:
						splistTemplateType = SPListTemplateType.Survey;
						break;
					case SPBaseType.Issue:
						splistTemplateType = SPListTemplateType.IssueTracking;
						break;
					}
					if (splistTemplateType != SPListTemplateType.InvalidType && splistTemplateType != this.BaseTemplate)
					{
						spalertTemplate = spalertTemplateCollection.GetDefaultTemplateOnBaseListType(splistTemplateType, SPAlertDeliveryChannels.Sms);
					}
				}
				return spalertTemplate;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.m_strSmsAlertTemplateName = value.Name;
				this.m_bSmsAlertTemplateIdDirty = true;
				this.m_bMiscPropsDirty = true;
			}
		}

		// Token: 0x170022C1 RID: 8897
		// (get) Token: 0x0600769E RID: 30366 RVA: 0x003661FC File Offset: 0x003643FC
		// (set) Token: 0x0600769F RID: 30367 RVA: 0x0036623C File Offset: 0x0036443C
		[ClientCallableProperty]
		public bool NoCrawl
		{
			get
			{
				object obj = this.m_ListAttributesDict["NoCrawl"];
				if (obj != null)
				{
					return (bool)obj;
				}
				return (this.Flags & 34359738368UL) != 0UL;
			}
			[ClientCallableExceptionConstraint(FixedId = "a", Condition = "External list does not support setting the \"NoCrawl\" property to \"true\".", ErrorType = typeof(NotSupportedException))]
			set
			{
				if (value)
				{
					this.Flags |= 34359738368UL;
				}
				else
				{
					if (this.HasExternalDataSource)
					{
						SPExternalList.ThrowNotSupportedValueForSetter("NoCrawl", value, base.GetType());
					}
					this.Flags &= 18446744039349813247UL;
				}
				this.m_ListAttributesDict["NoCrawl"] = value;
			}
		}

		// Token: 0x170022C2 RID: 8898
		// (get) Token: 0x060076A0 RID: 30368 RVA: 0x003662B0 File Offset: 0x003644B0
		// (set) Token: 0x060076A1 RID: 30369 RVA: 0x003662E8 File Offset: 0x003644E8
		[ClientCallable]
		public bool ParserDisabled
		{
			get
			{
				object obj = this.m_ListAttributesDict["ParserDisabled"];
				if (obj != null)
				{
					return (bool)obj;
				}
				return (this.Flags2 & 1UL) != 0UL;
			}
			set
			{
				if (this.HasExternalDataSource)
				{
					SPExternalList.ThrowNotSupportedValueForSetter("ParserEnabled", value, base.GetType());
				}
				if (value)
				{
					this.Flags2 |= 1UL;
				}
				else
				{
					this.Flags2 &= 18446744073709551614UL;
				}
				this.m_ListAttributesDict["ParserDisabled"] = value;
			}
		}

		// Token: 0x170022C3 RID: 8899
		// (get) Token: 0x060076A2 RID: 30370 RVA: 0x00366350 File Offset: 0x00364550
		// (set) Token: 0x060076A3 RID: 30371 RVA: 0x0036638C File Offset: 0x0036458C
		[ClientCallableProperty]
		public bool CrawlNonDefaultViews
		{
			get
			{
				object obj = this.m_ListAttributesDict["CrawlNonDefaultViews"];
				if (obj != null)
				{
					return (bool)obj;
				}
				return (this.Flags2 & 2UL) != 0UL;
			}
			[ClientCallableExceptionConstraint(FixedId = "a", Condition = "External list does not support setting the \"CrawlNonDefaultViews\" property to \"true\".", ErrorType = typeof(NotSupportedException))]
			set
			{
				if (value)
				{
					this.Flags2 |= 2UL;
				}
				else
				{
					if (this.HasExternalDataSource)
					{
						SPExternalList.ThrowNotSupportedValueForSetter("CrawlNonDefaultViews", value, base.GetType());
					}
					this.Flags2 &= 18446744073709551613UL;
				}
				this.m_ListAttributesDict["CrawlNonDefaultViews"] = value;
			}
		}

		// Token: 0x170022C4 RID: 8900
		// (get) Token: 0x060076A4 RID: 30372 RVA: 0x003663F4 File Offset: 0x003645F4
		// (set) Token: 0x060076A5 RID: 30373 RVA: 0x0036642C File Offset: 0x0036462C
		[ClientCallableProperty(SetProperty = false)]
		public bool FileSavePostProcessingEnabled
		{
			get
			{
				object obj = this.m_ListAttributesDict["FileSavePostProcessingEnabled"];
				if (obj != null)
				{
					return (bool)obj;
				}
				return (this.Flags2 & 8UL) != 0UL;
			}
			set
			{
				if (this.HasExternalDataSource)
				{
					SPExternalList.ThrowNotSupportedValueForSetter("FileSavePostProcessingEnabled", value, base.GetType());
				}
				if (value)
				{
					this.Flags2 |= 8UL;
				}
				else
				{
					this.Flags2 &= 18446744073709551607UL;
				}
				this.m_ListAttributesDict["FileSavePostProcessingEnabled"] = value;
			}
		}

		// Token: 0x170022C5 RID: 8901
		// (get) Token: 0x060076A6 RID: 30374 RVA: 0x00366494 File Offset: 0x00364694
		// (set) Token: 0x060076A7 RID: 30375 RVA: 0x003664DC File Offset: 0x003646DC
		public bool Followable
		{
			get
			{
				object obj = this.m_ListAttributesDict["Followable"];
				if (obj != null)
				{
					return (bool)obj;
				}
				this.EnsurePropsFresh();
				return (bool)this.m_arrListProps[(int)((UIntPtr)40), (int)((UIntPtr)this.m_iRow)];
			}
			set
			{
				if (value && this.HasExternalDataSource)
				{
					SPExternalList.ThrowNotSupportedValueForSetter("Followable", value, base.GetType());
				}
				this.m_ListAttributesDict["Followable"] = value;
			}
		}

		// Token: 0x170022C6 RID: 8902
		// (get) Token: 0x060076A8 RID: 30376 RVA: 0x00366515 File Offset: 0x00364715
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		[SuppressPoundPercentUnsafeRef(new string[] { "decd4a3a-b1c8-4e9f-951a-fb21dbc1cd94" })]
		public SPAudit Audit
		{
			get
			{
				if (this.m_Audit == null)
				{
					this.m_Audit = new SPAudit(this.ParentWeb, this.RootFolder.ServerRelativeUrl, SPAuditItemType.List, this);
				}
				return this.m_Audit;
			}
		}

		// Token: 0x170022C7 RID: 8903
		// (get) Token: 0x060076A9 RID: 30377 RVA: 0x00366543 File Offset: 0x00364743
		public bool RestrictedTemplateList
		{
			get
			{
				return (this.Flags & 1073741824UL) != 0UL;
			}
		}

		// Token: 0x170022C8 RID: 8904
		// (get) Token: 0x060076AA RID: 30378 RVA: 0x0036655C File Offset: 0x0036475C
		// (set) Token: 0x060076AB RID: 30379 RVA: 0x003665A4 File Offset: 0x003647A4
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull, Sequence = 0)]
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 1023L, Sequence = 1)]
		public string ValidationFormula
		{
			get
			{
				string text = this.m_ListAttributesDict["ValidationFormula"] as string;
				if (text == null)
				{
					this.EnsureListsPlusPropertiesFresh();
					text = (string)this.m_arrListProps[(int)((UIntPtr)41), (int)((UIntPtr)this.m_iRow)];
				}
				return text;
			}
			set
			{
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
					Microsoft.SharePoint.Utilities.SPUtility.ThrowArgumentExceptionWithTraceTag(859060065U, ULSCat.msoulscat_WSS_General, "value", typeof(ArgumentException), "ValidationFormulaLengthExceeded", array);
				}
				this.m_ListAttributesDict["ValidationFormula"] = value;
				this.m_arrListProps[(int)((UIntPtr)41), (int)((UIntPtr)this.m_iRow)] = value;
			}
		}

		// Token: 0x170022C9 RID: 8905
		// (get) Token: 0x060076AC RID: 30380 RVA: 0x0036665C File Offset: 0x0036485C
		internal string ValidationFormulaWithFieldInternalNames
		{
			get
			{
				string validationFormula = this.ValidationFormula;
				if (string.IsNullOrEmpty(validationFormula))
				{
					return validationFormula;
				}
				string text2;
				try
				{
					SPWeb web = this.Lists.Web;
					string text = web.Request.CallCalcEngine(6, web.Url, this.InternalName, validationFormula, null);
					text2 = text;
				}
				catch (SPException ex)
				{
					ULS.SendTraceTag(291791U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Error converting item validation formula '{0}' from display to internal form for list {1}.  Exception: {2}", new object[] { validationFormula, this.InternalName, ex });
					text2 = null;
				}
				return text2;
			}
		}

		// Token: 0x170022CA RID: 8906
		// (get) Token: 0x060076AD RID: 30381 RVA: 0x003666F4 File Offset: 0x003648F4
		// (set) Token: 0x060076AE RID: 30382 RVA: 0x0036673C File Offset: 0x0036493C
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull, Sequence = 0)]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 1024L, Sequence = 1)]
		public string ValidationMessage
		{
			get
			{
				string text = this.m_ListAttributesDict["ValidationMessage"] as string;
				if (text == null)
				{
					this.EnsureListsPlusPropertiesFresh();
					text = (string)this.m_arrListProps[(int)((UIntPtr)42), (int)((UIntPtr)this.m_iRow)];
				}
				return text;
			}
			set
			{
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
					Microsoft.SharePoint.Utilities.SPUtility.ThrowArgumentExceptionWithTraceTag(859060066U, ULSCat.msoulscat_WSS_General, "value", typeof(ArgumentException), "ValidationMessageLengthExceeded", array);
				}
				this.m_ListAttributesDict["ValidationMessage"] = value;
				this.m_arrListProps[(int)((UIntPtr)42), (int)((UIntPtr)this.m_iRow)] = value;
			}
		}

		// Token: 0x170022CB RID: 8907
		// (get) Token: 0x060076AF RID: 30383 RVA: 0x003667D4 File Offset: 0x003649D4
		public virtual Dictionary<string, object> ClientFormListData
		{
			get
			{
				if (this.m_listData == null)
				{
					this.m_listData = new Dictionary<string, object>();
					this.m_listData["Id"] = this.ID;
					this.m_listData["BaseType"] = this.BaseType;
					this.m_listData["Direction"] = this.Direction;
					this.m_listData["ListTemplateType"] = this.BaseTemplate;
					this.m_listData["DefaultItemOpen"] = this.DefaultItemOpen;
					this.m_listData["EnableVersioning"] = this.EnableVersioning;
				}
				return this.m_listData;
			}
		}

		// Token: 0x170022CC RID: 8908
		// (get) Token: 0x060076B0 RID: 30384 RVA: 0x0036689A File Offset: 0x00364A9A
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		[ClientCallable]
		public SPInformationRightsManagementSettings InformationRightsManagementSettings
		{
			[ClientCallableExceptionConstraint(FixedId = "a", ErrorCode = -2146232832, Condition = "Picture library does not support Information Rights Management settings.", ErrorType = typeof(NotSupportedException))]
			get
			{
				if (this.BaseTemplate == SPListTemplateType.PictureLibrary)
				{
					throw new NotSupportedException(SPResource.GetString("NotSupportedTemplateType", new object[0]));
				}
				return new SPInformationRightsManagementSettings(this);
			}
		}

		// Token: 0x170022CD RID: 8909
		// (get) Token: 0x060076B1 RID: 30385 RVA: 0x003668C4 File Offset: 0x00364AC4
		// (set) Token: 0x060076B2 RID: 30386 RVA: 0x00366904 File Offset: 0x00364B04
		public bool EnableManagedIndexes
		{
			get
			{
				object obj = this.m_ListAttributesDict["DisableAutoIndex"];
				if (obj != null)
				{
					return !(bool)obj;
				}
				return (this.Flags & 4611686018427387904UL) == 0UL;
			}
			set
			{
				if (value)
				{
					this.Flags &= 13835058055282163711UL;
				}
				else
				{
					this.Flags |= 4611686018427387904UL;
				}
				this.m_ListAttributesDict["DisableAutoIndex"] = !value;
			}
		}

		// Token: 0x170022CE RID: 8910
		// (get) Token: 0x060076B3 RID: 30387 RVA: 0x0036695C File Offset: 0x00364B5C
		internal int WnsSubscriptionCount
		{
			get
			{
				this.EnsurePropsFresh();
				if (this.ParentWeb.Site.ContentDatabase.SupportsGetWnsCount && this.m_cWns == -1)
				{
					using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetListWnsSubscriptionCount(new Guid?(this.ParentWeb.Site.ID), new Guid?(this.ID)))
					{
						using (SqlDataReader sqlDataReader = this.ParentWeb.Site.SqlSession.ExecuteReader(spsqlCommand))
						{
							if (sqlDataReader.Read())
							{
								this.m_cWns = sqlDataReader.GetInt32(0);
							}
						}
					}
				}
				return this.m_cWns;
			}
		}

		// Token: 0x170022CF RID: 8911
		// (get) Token: 0x060076B4 RID: 30388 RVA: 0x00366A20 File Offset: 0x00364C20
		// (set) Token: 0x060076B5 RID: 30389 RVA: 0x00366A5C File Offset: 0x00364C5C
		[ClientCallable(IsBeta = true)]
		public bool ExemptFromBlockDownloadOfNonViewableFiles
		{
			get
			{
				object obj = this.m_ListAttributesDict["ExemptFromBlockDownloadOfNonViewableFiles"];
				if (obj != null)
				{
					return (bool)obj;
				}
				return (this.Flags2 & 64UL) != 0UL;
			}
			internal set
			{
				if (this.HasExternalDataSource)
				{
					SPExternalList.ThrowNotSupportedValueForSetter("ExemptFromBlockDownloadOfNonViewableFiles", value, base.GetType());
				}
				if (value)
				{
					this.Flags2 |= 64UL;
				}
				else
				{
					this.Flags2 &= 18446744073709551551UL;
				}
				this.m_ListAttributesDict["ExemptFromBlockDownloadOfNonViewableFiles"] = value;
			}
		}

		// Token: 0x060076B6 RID: 30390 RVA: 0x00366AC2 File Offset: 0x00364CC2
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override string ToString()
		{
			return this.Title;
		}

		// Token: 0x060076B7 RID: 30391 RVA: 0x00366ACC File Offset: 0x00364CCC
		[ClientCallable]
		public SPListItemCollection GetItems([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPQuery query)
		{
			SPFeatureUseProvider.LogFeatureUse("Content Management.Content.Lists.Query.Items.Get");
			this.LogByTemplate(SPList.ListUsageKind.ItemsGet);
			if (query != null)
			{
				query.LogFeatureUse("Content Management.Content.Lists.Query.", ".Items.Get");
				if (SPRequestModule.IsCsomRestRequest(HttpContext.Current) && query.m_bExpandUserFieldState == null)
				{
					query.ExpandUserField = true;
				}
			}
			SPListItemCollection splistItemCollection = new SPListItemCollection(this, query);
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.UserEngagementLogging))
			{
				using (new SPMonitoredScope("UserEngagementLogging:GetItemsUserEvent", 5U, new ISPScopedPerformanceMonitor[]
				{
					new SPSqlQueryCounter(0)
				}))
				{
					this.LogGetItemsEngagementEvents();
				}
			}
			return splistItemCollection;
		}

		// Token: 0x060076B8 RID: 30392 RVA: 0x00366B74 File Offset: 0x00364D74
		internal SPListItemCollection GetItemsByServerRelativePaths(string[] paths, string viewFieldsXml)
		{
			if (paths == null)
			{
				throw new ArgumentNullException("paths");
			}
			if (paths.Length > 15)
			{
				ULS.SendTraceTag(25276762U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Query for more than 15 paths: {0}", new object[] { paths.Length });
				throw new NotSupportedException("Limit of 15 paths supported.");
			}
			SPSite site = this.ParentWeb.Site;
			SPStoredProceduresContent.tvpTwoStringColumnsTable tvpTwoStringColumnsTable = null;
			List<int> list = new List<int>();
			using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.ReadOnlyOpenPermissionCheck, this.ParentWeb))
			{
				using (SqlCommand sqlCommand = SPStoredProceduresContent.proc_GetItemIdsForPaths(new Guid?(site.ID), out tvpTwoStringColumnsTable, new bool?(false)))
				{
					foreach (string text in paths)
					{
						int num = text.LastIndexOf('/');
						string text2 = text.Substring(0, (num >= 0) ? num : 0);
						string text3 = text.Substring(num + 1, text.Length - (num + 1));
						tvpTwoStringColumnsTable.Add(text2, text3);
					}
					using (SqlDataReader sqlDataReader = site.SqlSession.ExecuteReader(sqlCommand))
					{
						while (sqlDataReader.Read())
						{
							if (sqlDataReader.IsDBNull(0))
							{
								ULS.SendTraceTag(25276763U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Skipping item with NULL DocLibRowId in SiteId: {0}, ListId: {1}", new object[] { site.ID, this.ID });
							}
							else
							{
								int @int = sqlDataReader.GetInt32(0);
								list.Add(@int);
							}
						}
					}
				}
			}
			return this.GetItemsFromIdsList(list, viewFieldsXml);
		}

		// Token: 0x060076B9 RID: 30393 RVA: 0x00366D60 File Offset: 0x00364F60
		internal SPListItemCollection GetItemsByUniqueIds(Guid[] uniqueIds, string viewFieldsXml)
		{
			if (uniqueIds == null)
			{
				throw new ArgumentNullException("uniqueIds");
			}
			if (uniqueIds.Length > 15)
			{
				ULS.SendTraceTag(25276764U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Query for more than 15 uniqueIds: {0}", new object[] { uniqueIds.Length });
				throw new NotSupportedException("Limit of 15 uniqueIds supported.");
			}
			SPSite site = this.ParentWeb.Site;
			if (!site.ContentDatabase.SupportsGetItemIdsForUniqueIds)
			{
				throw new NotSupportedException();
			}
			SPStoredProceduresContent.tvpArrayOfGuids tvpArrayOfGuids = null;
			List<int> list = new List<int>();
			using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.ReadOnlyOpenPermissionCheck, this.ParentWeb))
			{
				using (SqlCommand sqlCommand = SPStoredProceduresContent.proc_GetItemIdsForUniqueIds(new Guid?(site.ID), out tvpArrayOfGuids))
				{
					foreach (Guid guid in uniqueIds)
					{
						tvpArrayOfGuids.Add(guid);
					}
					using (SqlDataReader sqlDataReader = site.SqlSession.ExecuteReader(sqlCommand))
					{
						while (sqlDataReader.Read())
						{
							if (sqlDataReader.IsDBNull(0))
							{
								ULS.SendTraceTag(25276765U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Skipping item with NULL DocLibRowId in SiteId: {0}, ListId: {1}", new object[] { site.ID, this.ID });
							}
							else
							{
								int @int = sqlDataReader.GetInt32(0);
								list.Add(@int);
							}
						}
					}
				}
			}
			return this.GetItemsFromIdsList(list, viewFieldsXml);
		}

		// Token: 0x060076BA RID: 30394 RVA: 0x00366F04 File Offset: 0x00365104
		private SPListItemCollection GetItemsFromIdsList(List<int> ids, string viewFieldsXml)
		{
			if (ids == null)
			{
				throw new ArgumentNullException("ids");
			}
			if (ids.Count == 0)
			{
				throw new FileNotFoundException();
			}
			SPQuery spquery = new SPQuery();
			spquery.ViewAttributes = "Scope=\"RecursiveAll\"";
			spquery.ViewFields = viewFieldsXml;
			spquery.ViewFieldsOnly = true;
			spquery.QueryOpt = SPQuery.SPQueryOpt.ManyItemIds;
			spquery.QueryThrottleMode = SPQueryThrottleOption.Strict;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<Where>");
			stringBuilder.Append("<In>");
			stringBuilder.Append("<FieldRef Name='ID' />");
			stringBuilder.Append("<Values>");
			foreach (int num in ids)
			{
				stringBuilder.AppendFormat("<Value Type='Counter'>{0}</Value>", num.ToString(CultureInfo.InvariantCulture));
			}
			stringBuilder.Append("</Values>");
			stringBuilder.Append("</In>");
			stringBuilder.Append("</Where>");
			stringBuilder.Append("<OrderBy Override='TRUE'><FieldRef Name='ID' Ascending='TRUE' /></OrderBy>");
			spquery.Query = stringBuilder.ToString();
			return this.GetItems(spquery);
		}

		// Token: 0x060076BB RID: 30395 RVA: 0x00367028 File Offset: 0x00365228
		[ClientCallableMethod(Name = "GetItemById", CacheReturnValue = true, OperationType = OperationType.Read, ClientLibraryTargets = ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight | ClientLibraryTargets.RESTful)]
		internal SPListItem GetItemById_Client(int id)
		{
			return this.GetItemById_Client(id, true);
		}

		// Token: 0x060076BC RID: 30396 RVA: 0x00367032 File Offset: 0x00365232
		[SuppressPoundPercentUnsafeRef(new string[] { "42ccab00-b30b-40b8-a910-575fa64079d5" })]
		internal SPListItem GetItemById_Client(int id, bool bDatesInUtc)
		{
			return this.GetItemById(id.ToString(CultureInfo.InvariantCulture), id, null, false, null, bDatesInUtc);
		}

		// Token: 0x060076BD RID: 30397 RVA: 0x0036704C File Offset: 0x0036524C
		[ClientCallableMethod(Name = "GetItemByStringId", CacheReturnValue = true, OperationType = OperationType.Read, Internal = true)]
		[ClientCallableExceptionConstraint(FixedId = "listitemnotfound", ErrorCode = -2130575338, Condition = "List item does not exist, and the list is an external list.", ErrorType = typeof(SPException))]
		[ClientCallableExceptionConstraint(FixedId = "invalidformat", Condition = "sId is not a list item identifier, and the list is not an external list.", ErrorType = typeof(FormatException))]
		internal SPListItem GetItemByStringId_Client([ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)] [ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string sId)
		{
			if (this.HasExternalDataSource)
			{
				SPListDataSource dataSource = this.DataSource;
				SPQuery trivialQueryExternalListUtc = SPQuery.TrivialQueryExternalListUtc;
				SPListItemCollection items = this.GetItems(trivialQueryExternalListUtc);
				return dataSource.GetListItemByBdcIdentity(items, sId);
			}
			int num = Convert.ToInt32(sId, CultureInfo.InvariantCulture);
			return this.GetItemById_Client(num);
		}

		// Token: 0x060076BE RID: 30398 RVA: 0x00367094 File Offset: 0x00365294
		public SPListItemCollection GetItems(SPView view)
		{
			if (view == null)
			{
				throw new ArgumentNullException("view");
			}
			SPFeatureUseProvider.LogFeatureUse("Content Management.Content.Lists.View.Items.Get");
			this.LogByTemplate(SPList.ListUsageKind.ItemsGet);
			return new SPListItemCollection(this, new SPQuery(), view.InternalName);
		}

		// Token: 0x060076BF RID: 30399 RVA: 0x003670D8 File Offset: 0x003652D8
		public SPListItemCollection GetItems(SPQuery query, string viewName)
		{
			SPFeatureUseProvider.LogFeatureUse("Content Management.Content.Lists.View.Query.Items.Get");
			this.LogByTemplate(SPList.ListUsageKind.ItemsGet);
			if (query != null)
			{
				query.LogFeatureUse("Content Management.Content.Lists.View.Query.", ".Items.Get");
			}
			return new SPListItemCollection(this, query, viewName);
		}

		// Token: 0x060076C0 RID: 30400 RVA: 0x00367115 File Offset: 0x00365315
		public SPListItem GetItemById(int id)
		{
			return this.GetItemById(id, null, false, null);
		}

		// Token: 0x060076C1 RID: 30401 RVA: 0x00367124 File Offset: 0x00365324
		public SPListItem GetItemByIdSelectedFields(int id, params string[] fields)
		{
			if (fields == null)
			{
				throw new ArgumentNullException("fields");
			}
			StringBuilder stringBuilder = new StringBuilder();
			foreach (string text in fields)
			{
				if (text != null)
				{
					stringBuilder.Append("<FieldRef Name=\"" + text + "\"/>");
				}
			}
			foreach (object obj in this.Fields)
			{
				SPField spfield = (SPField)obj;
				bool flag = false;
				foreach (string text2 in fields)
				{
					if (text2 == spfield.InternalName)
					{
						flag = true;
						break;
					}
				}
				if (!flag && spfield.MustFetchByDefault)
				{
					stringBuilder.Append("<FieldRef Name=\"");
					stringBuilder.Append(spfield.InternalName);
					stringBuilder.Append("\"/>");
				}
			}
			return this.GetItemById(id, null, false, stringBuilder.ToString());
		}

		// Token: 0x060076C2 RID: 30402 RVA: 0x00367238 File Offset: 0x00365438
		public SPListItem GetItemByIdAllFields(int id)
		{
			return this.GetItemById(id, null, false, null);
		}

		// Token: 0x060076C3 RID: 30403 RVA: 0x00367298 File Offset: 0x00365498
		[ClientCallableMethod(IsBeta = true)]
		public void SetExemptFromBlockDownloadOfNonViewableFiles(bool value)
		{
			if (!SPTenantAdmin.IsCurrentUserTenantAdministrator())
			{
				ULS.SendTraceTag(22140945U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Unable to set ExemptFromBlockDownloadOfNonViewableFiles, caller is not a tenant administrator.");
				throw new UnauthorizedAccessException(SPResource.GetString("PolicyEnforcement_MustBeTenantAdmin", new object[0]));
			}
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				ULS.SendTraceTag(22140946U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Setting ExemptFromBlockDownloadOfNonViewableFiles. Value:'{0}'.", new object[] { value });
				this.ExemptFromBlockDownloadOfNonViewableFiles = value;
			});
		}

		// Token: 0x060076C4 RID: 30404 RVA: 0x003672FD File Offset: 0x003654FD
		internal SPListItem GetItemById(int id, bool cacheRowsetAndId)
		{
			return this.GetItemById(id, null, cacheRowsetAndId, null);
		}

		// Token: 0x060076C5 RID: 30405 RVA: 0x00367309 File Offset: 0x00365509
		[PoundPercentUnsafe(Message = "Use GetItemById(string strId,\r\n                                        int id,\r\n                                        SPResourcePath rootFolderPath,\r\n                                        bool cacheRowsetAndId,\r\n                                        string strViewFields,\r\n                                        bool bDatesInUtc,\r\n                                        bool? bExpandQuery) instead", ID = "d3b667de-ff8c-43e7-bec5-30981c5fde9c")]
		internal SPListItem GetItemById(int id, string strRootFolder, bool cacheRowsetAndId, string strViewFields)
		{
			return this.GetItemById(id.ToString(CultureInfo.InvariantCulture), id, strRootFolder, cacheRowsetAndId, strViewFields);
		}

		// Token: 0x060076C6 RID: 30406 RVA: 0x00367324 File Offset: 0x00365524
		private SPListItem GetItemById(int id, SPResourcePath rootFolder, bool cacheRowsetAndId, string strViewFields)
		{
			return this.GetItemById(id.ToString(CultureInfo.InvariantCulture), id, rootFolder, cacheRowsetAndId, strViewFields, false, null, false);
		}

		// Token: 0x060076C7 RID: 30407 RVA: 0x00367353 File Offset: 0x00365553
		[PoundPercentUnsafe(Message = "Use GetItemById(string strId,\r\n                                        int id,\r\n                                        SPResourcePath rootFolderPath,\r\n                                        bool cacheRowsetAndId,\r\n                                        string strViewFields,\r\n                                        bool bDatesInUtc,\r\n                                        bool? bExpandQuery) instead", ID = "1a76abca-1adc-4cb2-a960-66b7cbe731c3")]
		internal SPListItem GetItemById(string strId, int id, string strRootFolder, bool cacheRowsetAndId, string strViewFields)
		{
			return this.GetItemById(strId, id, strRootFolder, cacheRowsetAndId, strViewFields, false);
		}

		// Token: 0x060076C8 RID: 30408 RVA: 0x00367364 File Offset: 0x00365564
		[PoundPercentUnsafe(Message = "Use GetItemById(string strId,\r\n                                        int id,\r\n                                        SPResourcePath rootFolderPath,\r\n                                        bool cacheRowsetAndId,\r\n                                        string strViewFields,\r\n                                        bool bDatesInUtc,\r\n                                        bool? bExpandQuery) instead", ID = "42ccab00-b30b-40b8-a910-575fa64079d5")]
		internal SPListItem GetItemById(string strId, int id, string strRootFolder, bool cacheRowsetAndId, string strViewFields, bool bDatesInUtc)
		{
			return this.GetItemById(strId, id, strRootFolder, cacheRowsetAndId, strViewFields, bDatesInUtc, null);
		}

		// Token: 0x060076C9 RID: 30409 RVA: 0x0036738C File Offset: 0x0036558C
		[PoundPercentUnsafe(Message = "Use GetItemById(string strId,\r\n                                        int id,\r\n                                        SPResourcePath rootFolderPath,\r\n                                        bool cacheRowsetAndId,\r\n                                        string strViewFields,\r\n                                        bool bDatesInUtc,\r\n                                        bool? bExpandQuery) instead", ID = "e18bdcf4-0a95-4854-92df-9fecc2a399f6")]
		internal SPListItem GetItemById(string strId, int id, string strRootFolder, bool cacheRowsetAndId, string strViewFields, bool bDatesInUtc, bool? bExpandQuery)
		{
			SPResourcePath spresourcePath = (SPList.UseSPResourcePath ? SPResourcePath.FromNonCanonicalUrl(strRootFolder) : SPResourcePath.FromDecodedUrlUnsafe(strRootFolder, false));
			return this.GetItemById(strId, id, spresourcePath, cacheRowsetAndId, strViewFields, bDatesInUtc, bExpandQuery, false);
		}

		// Token: 0x060076CA RID: 30410 RVA: 0x003673C4 File Offset: 0x003655C4
		internal SPListItem GetItemById(string strId, int id, SPResourcePath rootFolderPath, bool cacheRowsetAndId, string strViewFields, bool bDatesInUtc, bool? bExpandQuery, bool bRenderForDataView = false)
		{
			SPQuery spquery = new SPQuery();
			if (id < 0)
			{
				spquery.Query = "<Where><Eq><FieldRef Name=\"BdcIdentity\"></FieldRef><Value>" + strId + "</Value></Eq></Where>";
			}
			else
			{
				spquery.Query = "<Where><Eq><FieldRef Name=\"ID\"></FieldRef><Value Type=\"Integer\">" + strId + "</Value></Eq></Where>";
			}
			if (id >= 0)
			{
				spquery.SingleItemId = id;
			}
			spquery.QueryOpt = SPQuery.SPQueryOpt.ItemId;
			string text;
			if (SPResourcePath.IsNullOrEmpty(rootFolderPath) || rootFolderPath.DecodedUrl == "*")
			{
				text = "Scope=\"RecursiveAll\" ";
			}
			else
			{
				text = string.Empty;
				spquery.Folder = new SPFolder(this.ParentWeb, rootFolderPath, true, Guid.Empty);
			}
			spquery.ViewAttributes = text + "ModerationType=\"Moderator\"";
			spquery.MeetingInstanceId = -2;
			spquery.CacheRowsetAndId = cacheRowsetAndId;
			if (bExpandQuery == null)
			{
				if (SPRequestModule.IsCsomRestRequest(HttpContext.Current))
				{
					spquery.ExpandUserField = true;
					spquery.RenderForDataView = true;
				}
				else
				{
					spquery.ExpandUserField = false;
				}
			}
			else
			{
				spquery.ExpandUserField = bExpandQuery.Value;
			}
			if (!SPKillSwitch.IsActivated(SPList.s_guidGetItemWIthDataViewFlag, "9/22/2015", "IncludeDataViewFlag"))
			{
				spquery.RenderForDataView = bRenderForDataView;
			}
			spquery.ViewFields = strViewFields;
			spquery.DatesInUtc = bDatesInUtc;
			spquery.RowLimit = 1U;
			SPListItemCollection items = this.GetItems(spquery);
			if ((SPContext.RenderingFromCurrentMetainfo && SPContext.GettingItemFromCurrentContextItem) || items.Count != 0)
			{
				return items[0];
			}
			if (this.IsUserInformationList)
			{
				throw new ArgumentException(SPResource.GetString("CannotFindUser", new object[0]));
			}
			throw new ArgumentException(SPResource.GetString("ItemGone", new object[0]));
		}

		// Token: 0x060076CB RID: 30411 RVA: 0x00367548 File Offset: 0x00365748
		internal SPListItemCollection GetItemsByManyIds(List<int> itemIds, uint limit, bool cacheRowsetAndId, string folderPath = "")
		{
			string text = "<Value Type='Counter'>{0}</Value>";
			StringBuilder stringBuilder = new StringBuilder();
			foreach (int num in itemIds)
			{
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, text, new object[] { num });
			}
			SPQuery spquery = new SPQuery();
			if (!SPKillSwitch.IsActivated(SPList.s_guidAddFolderPathParameter, "12/6/2017", "Allow get many items with folder path param") && !string.IsNullOrEmpty(folderPath))
			{
				spquery.Folder = this.ParentWeb.GetFolder(SPResourcePath.FromDecodedUrl(folderPath));
			}
			spquery.Query = "<Where><In><FieldRef Name='ID' /><Values>" + stringBuilder.ToString() + "</Values></In></Where>";
			spquery.QueryOpt = SPQuery.SPQueryOpt.ManyItemIds;
			spquery.RowLimit = limit;
			spquery.MeetingInstanceId = -2;
			spquery.CacheRowsetAndId = cacheRowsetAndId;
			return this.GetItems(spquery);
		}

		// Token: 0x060076CC RID: 30412 RVA: 0x0036763C File Offset: 0x0036583C
		internal SPListItemCollection GetItemsByTitle(string title, uint limit)
		{
			return this.GetItemsByTitle(title, limit, null, false);
		}

		// Token: 0x060076CD RID: 30413 RVA: 0x00367648 File Offset: 0x00365848
		[PoundPercentUnsafe(Message = "Use GetItemsByTitle(string title, uint limit, SPResourcePath rootFolderPath, bool cacheRowsetAndId) instead", ID = "9ddd71f4-d06b-486c-9183-aba59a983352")]
		internal SPListItemCollection GetItemsByTitle(string title, uint limit, string strRootFolder, bool cacheRowsetAndId)
		{
			SPResourcePath spresourcePath = (SPList.UseSPResourcePath ? SPResourcePath.FromNonCanonicalUrl(strRootFolder) : SPResourcePath.FromDecodedUrlUnsafe(strRootFolder, false));
			return this.GetItemsByTitle(title, limit, spresourcePath, cacheRowsetAndId);
		}

		// Token: 0x060076CE RID: 30414 RVA: 0x00367678 File Offset: 0x00365878
		internal SPListItemCollection GetItemsByTitle(string title, uint limit, SPResourcePath rootFolderPath, bool cacheRowsetAndId)
		{
			SPQuery spquery = new SPQuery();
			spquery.Query = "<Where><Eq><FieldRef Name=\"Title\"></FieldRef><Value Type=\"Text\">" + SPHttpUtility.XmlValueEncode(title) + "</Value></Eq></Where>";
			spquery.RowLimit = limit;
			string text;
			if (SPResourcePath.IsNullOrEmpty(rootFolderPath) || rootFolderPath.DecodedUrl == "*")
			{
				text = "Scope=\"RecursiveAll\" ";
			}
			else
			{
				text = string.Empty;
				spquery.Folder = new SPFolder(this.ParentWeb, rootFolderPath, true, Guid.Empty);
			}
			spquery.ViewAttributes = text + "ModerationType=\"Moderator\"";
			spquery.MeetingInstanceId = -2;
			spquery.CacheRowsetAndId = cacheRowsetAndId;
			return this.GetItems(spquery);
		}

		// Token: 0x060076CF RID: 30415 RVA: 0x00367715 File Offset: 0x00365915
		[ClientCallableMethod(Name = "GetItemByUniqueId", CacheReturnValue = true, OperationType = OperationType.Read, ClientLibraryTargets = ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight | ClientLibraryTargets.RESTful, IsBeta = true)]
		internal SPListItem GetItemByUniqueId_Client(Guid uniqueId)
		{
			return this.GetItemByUniqueId(uniqueId, null, true);
		}

		// Token: 0x060076D0 RID: 30416 RVA: 0x00367720 File Offset: 0x00365920
		public SPListItem GetItemByUniqueId(Guid uniqueId)
		{
			return this.GetItemByUniqueId(uniqueId, null, false);
		}

		// Token: 0x060076D1 RID: 30417 RVA: 0x0036772B File Offset: 0x0036592B
		internal SPListItem GetItemByUniqueId(Guid uniqueId, string strViewFields)
		{
			return this.GetItemByUniqueId(uniqueId, strViewFields, false);
		}

		// Token: 0x060076D2 RID: 30418 RVA: 0x00367736 File Offset: 0x00365936
		internal SPListItem GetItemByUniqueId(Guid uniqueId, string strViewFields, bool bDatesInUtc)
		{
			return this.GetItemByUniqueId(uniqueId, strViewFields, bDatesInUtc, false);
		}

		// Token: 0x060076D3 RID: 30419 RVA: 0x00367742 File Offset: 0x00365942
		internal SPListItem GetItemByUniqueId(Guid uniqueId, string strViewFields, bool bDatesInUtc, bool bExpandQuery)
		{
			return this.GetItemByUniqueId(uniqueId, strViewFields, bDatesInUtc, bExpandQuery, false);
		}

		// Token: 0x060076D4 RID: 30420 RVA: 0x00367750 File Offset: 0x00365950
		internal SPListItem GetItemByUniqueId(Guid uniqueId, string strViewFields, bool bDatesInUtc, bool bExpandQuery, bool bExpandUserField)
		{
			return this.GetItemByUniqueId(uniqueId, strViewFields, bDatesInUtc, bExpandQuery, bExpandUserField, false);
		}

		// Token: 0x060076D5 RID: 30421 RVA: 0x00367760 File Offset: 0x00365960
		internal SPListItem GetItemByUniqueId(Guid uniqueId, string strViewFields, bool bDatesInUtc, bool bExpandQuery, bool bExpandUserField, bool bViewFieldsOnly)
		{
			SPListItemCollection items = this.GetItems(new SPQuery
			{
				Query = "<Where><Eq><FieldRef Name=\"UniqueId\"></FieldRef><Value Type=\"Guid\">" + uniqueId.ToString("B") + "</Value></Eq></Where>",
				ViewAttributes = "Scope=\"RecursiveAll\" ModerationType=\"Moderator\"",
				ViewFields = strViewFields,
				ViewFieldsOnly = bViewFieldsOnly,
				MeetingInstanceId = -2,
				QueryOpt = SPQuery.SPQueryOpt.UniqueId,
				RowLimit = 1U,
				DatesInUtc = bDatesInUtc,
				ExpandUserField = bExpandUserField
			});
			if (items.Count != 0)
			{
				return items[0];
			}
			if (this.IsUserInformationList)
			{
				throw new ArgumentException(SPResource.GetString("CannotFindUser", new object[0]));
			}
			throw new ArgumentException();
		}

		// Token: 0x060076D6 RID: 30422 RVA: 0x00367810 File Offset: 0x00365A10
		internal SPListItem Search_GetItemByUniqueId(Guid uniqueId, bool bSecurityOnly)
		{
			SPQuery spquery = new SPQuery();
			spquery.Query = "<Where><Eq><FieldRef Name=\"UniqueId\"></FieldRef><Value Type=\"Guid\">" + uniqueId.ToString("B") + "</Value></Eq></Where>";
			spquery.ViewAttributes = "Scope=\"RecursiveAll\" ModerationType=\"Moderator\"";
			spquery.ViewFields = string.Empty;
			if (bSecurityOnly)
			{
				spquery.ViewFields = "<FieldRef Name=\"ID\"/><FieldRef Name=\"ScopeId\" />";
			}
			spquery.MeetingInstanceId = -2;
			spquery.QueryOpt = SPQuery.SPQueryOpt.UniqueId | SPQuery.SPQueryOpt.SearchCrawl;
			spquery.RowLimit = 1U;
			spquery.DatesInUtc = true;
			spquery.IncludeAllUserPermissions = true;
			spquery.ExpandUserField = true;
			SPListItemCollection items = this.GetItems(spquery);
			if (items.Count == 0)
			{
				ULS.SendTraceTag(20325408U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Search_GetItemByUniqueId: Unable to find Item {0} in List {1}", new object[]
				{
					uniqueId.ToString("B"),
					this.ID.ToString("B")
				});
				return null;
			}
			return items[0];
		}

		// Token: 0x060076D7 RID: 30423 RVA: 0x003678F0 File Offset: 0x00365AF0
		[ClientCallableMethod(OperationType = OperationType.Read)]
		public SPRelatedFieldCollection GetRelatedFields()
		{
			return this.GetRelatedFieldsCore(null);
		}

		// Token: 0x060076D8 RID: 30424 RVA: 0x0036790C File Offset: 0x00365B0C
		public SPRelatedFieldCollection GetRelatedFields(SPRelationshipDeleteBehavior deleteBehavior)
		{
			return this.GetRelatedFieldsCore(new SPRelationshipDeleteBehavior?(deleteBehavior));
		}

		// Token: 0x060076D9 RID: 30425 RVA: 0x0036791A File Offset: 0x00365B1A
		internal SPRelatedFieldCollection GetRelatedFieldsCore(SPRelationshipDeleteBehavior? deleteBehavior)
		{
			return new SPRelatedFieldCollection(this, deleteBehavior);
		}

		// Token: 0x060076DA RID: 30426 RVA: 0x00367924 File Offset: 0x00365B24
		[ClientCallableMethod(Name = "GetRelatedFieldsExtendedData", ClientLibraryTargets = ClientLibraryTargets.JavaScript)]
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		internal SPRelatedFieldExtendedDataCollection GetRelatedFieldsExtendedData_Client()
		{
			List<SPRelatedFieldExtendedData> list = new List<SPRelatedFieldExtendedData>();
			SPRelatedFieldCollection relatedFieldsCore = this.GetRelatedFieldsCore(null);
			if (relatedFieldsCore.Count > 0)
			{
				Microsoft.SharePoint.Utilities.SPUtility.BuildExtendedRelatedFieldsData(this.ParentWeb, list, relatedFieldsCore, false);
			}
			list.Sort(SPRelatedFieldExtendedData.ComparerInstance);
			return new SPRelatedFieldExtendedDataCollection(list);
		}

		// Token: 0x060076DB RID: 30427 RVA: 0x00367970 File Offset: 0x00365B70
		[PoundPercentUnsafe("Use GetContentTypeIdByPath(SPResourcePath path) instead", "6e642b50-6fb4-42e2-97e2-8fe29aac76be")]
		public SPContentTypeId GetContentTypeIdByUrl(string url)
		{
			if (string.IsNullOrEmpty(url))
			{
				return SPBuiltInContentTypeId.RootOfList;
			}
			SPResourcePath spresourcePath = SPResourcePath.FromNonCanonicalUrl(url);
			return this.GetContentTypeIdByPath(spresourcePath);
		}

		// Token: 0x060076DC RID: 30428 RVA: 0x0036799C File Offset: 0x00365B9C
		public SPContentTypeId GetContentTypeIdByPath(SPResourcePath path)
		{
			if (SPResourcePath.IsNullOrEmpty(path))
			{
				return SPBuiltInContentTypeId.RootOfList;
			}
			SPWeb web = this.Lists.Web;
			path = web.GetServerRelativeUrlFromUrl(path, true, false);
			SPResourcePath serverRelativeUrlFromUrl = web.GetServerRelativeUrlFromUrl(this.RootFolderPath, true, false);
			if (path.DecodedUrl.Equals(SPResourcePath.GetDecodedUrlOrDefault(serverRelativeUrlFromUrl), StringComparison.OrdinalIgnoreCase))
			{
				return SPBuiltInContentTypeId.RootOfList;
			}
			object obj;
			web.Request.GetFolderContentTypeId(SPResourcePath.ToStorePath(web.Path), SPResourcePath.ToStorePath(path), out obj);
			if (obj == null)
			{
				return SPBuiltInContentTypeId.RootOfList;
			}
			return new SPContentTypeId((byte[])obj);
		}

		// Token: 0x060076DD RID: 30429 RVA: 0x00367A2C File Offset: 0x00365C2C
		internal static void SetServerVariables(SPWeb web, string url, string QueryString)
		{
			if (url != null && QueryString != null && QueryString != string.Empty)
			{
				int num = 0;
				string text = QueryString;
				while (num != -1)
				{
					int num2 = text.IndexOf('=');
					num = text.IndexOf('&');
					if (num == 0)
					{
						text = text.Substring(num + 1);
					}
					else if ((num2 > num && num != -1) || num2 == num)
					{
						web.Request.SetVar(url, HttpUtility.UrlDecode(text), "");
						text = text.Substring(num2 + 1);
					}
					else if (num == -1)
					{
						web.Request.SetVar(url, HttpUtility.UrlDecode(text.Substring(0, num2)), HttpUtility.UrlDecode(text.Substring(num2 + 1)));
					}
					else
					{
						if (num2 > 0)
						{
							web.Request.SetVar(url, HttpUtility.UrlDecode(text.Substring(0, num2)), HttpUtility.UrlDecode(text.Substring(num2 + 1, num - (num2 + 1))));
						}
						text = text.Substring(num + 1);
					}
				}
			}
		}

		// Token: 0x060076DE RID: 30430 RVA: 0x00367B24 File Offset: 0x00365D24
		internal static void SetServerVariables(SPWeb web, string url, string QueryString, int filterFieldIndex)
		{
			if (url == null && string.IsNullOrEmpty(QueryString))
			{
				return;
			}
			Regex regex = new Regex("(?<key>(((?<base>Filter((Field)|(Value)))(?<index>[0-9]+))|([^=&]+)))(=(?<value>[^&]*))?&?", RegexOptions.ExplicitCapture | RegexOptions.CultureInvariant);
			MatchCollection matchCollection = regex.Matches(QueryString);
			int num = int.MaxValue;
			foreach (object obj in matchCollection)
			{
				Match match = (Match)obj;
				num = Math.Min(num, int.Parse(match.Groups["index"].Value, CultureInfo.InvariantCulture));
			}
			int num2 = filterFieldIndex - num + 1;
			foreach (object obj2 in matchCollection)
			{
				Match match2 = (Match)obj2;
				string text = match2.Groups["key"].Value;
				if (!string.IsNullOrEmpty(text))
				{
					string value = match2.Groups["base"].Value;
					if (!string.IsNullOrEmpty(value))
					{
						int num3 = 0;
						if (int.TryParse(match2.Groups["index"].Value, out num3))
						{
							text = value + (num3 + num2).ToString(CultureInfo.InvariantCulture);
						}
					}
					web.Request.SetVar(url, HttpUtility.UrlDecode(text), HttpUtility.UrlDecode(match2.Groups["value"].Value));
				}
			}
		}

		// Token: 0x060076DF RID: 30431 RVA: 0x00367CCC File Offset: 0x00365ECC
		[PoundPercentUnsafe(ID = "750a295a-5c3f-49b6-a495-44b07d1a93df", AlternateNotImplemented = true)]
		internal bool SubsumedByListRootFolder(string strUrl)
		{
			bool flag = false;
			if (!string.IsNullOrEmpty(strUrl))
			{
				string serverRelativeUrl = this.RootFolder.ServerRelativeUrl;
				if (Microsoft.SharePoint.Utilities.SPUtility.StsCompareStrings(strUrl, serverRelativeUrl) || Microsoft.SharePoint.Utilities.SPUtility.StsStartsWith(strUrl, serverRelativeUrl + "/"))
				{
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x060076E0 RID: 30432 RVA: 0x00367D10 File Offset: 0x00365F10
		internal void SetViewRenderParametersFromUrl(SPWeb web, string currentUrl, NameValueCollection coll, HttpContext context, ref string instanceID, ref string selectedID, ref string filterString, ref string rootFolder, ref string folderCtId, ref string paged, ref string pagedPrev, ref StringBuilder pagingTokens)
		{
			StringBuilder stringBuilder = new StringBuilder();
			string[] allKeys = coll.AllKeys;
			folderCtId = null;
			rootFolder = null;
			for (int i = 0; i < allKeys.Length; i++)
			{
				if (!string.IsNullOrEmpty(allKeys[i]))
				{
					string[] values = coll.GetValues(allKeys[i]);
					if (allKeys[i] == "SelectedID")
					{
						selectedID = values[0];
					}
					else if (allKeys[i] == "RootFolder")
					{
						rootFolder = this.ValidateRootFolder(values[0], web, this);
					}
					else if (allKeys[i] == "FolderCTID")
					{
						folderCtId = values[0];
						if (string.IsNullOrEmpty(folderCtId))
						{
							goto IL_01E4;
						}
					}
					else if (allKeys[i] == "Paged")
					{
						paged = values[0];
					}
					else if (allKeys[i] == "PagedPrev")
					{
						pagedPrev = values[0];
					}
					else if (allKeys[i].StartsWith("p_") || allKeys[i] == "PageFirstRow" || allKeys[i] == "PageLastRow")
					{
						if (pagingTokens == null)
						{
							pagingTokens = new StringBuilder();
						}
						pagingTokens.Append(allKeys[i]);
						pagingTokens.Append("=");
						pagingTokens.Append(values[0]);
						pagingTokens.Append("&");
					}
					else if (allKeys[i] == "InstanceID")
					{
						instanceID = values[0];
					}
					else if (allKeys[i].StartsWith("Filter") || allKeys[i].StartsWith("Sort"))
					{
						if (allKeys[i] != "Filter")
						{
							stringBuilder.Append(allKeys[i]);
							stringBuilder.Append("=");
							stringBuilder.Append(values[0]);
							stringBuilder.Append("&");
						}
					}
					else if (allKeys[i] == "ListViewPageUrl" && !SPSite.ValidateDomainCompatibility(SPAlternateUrl.ContextUri.AbsoluteUri, values[0]))
					{
						goto IL_01E4;
					}
					web.Request.SetVar(currentUrl, allKeys[i], values[0]);
				}
				IL_01E4:;
			}
			filterString = stringBuilder.ToString();
			if (string.IsNullOrEmpty(rootFolder))
			{
				string value = SPRequestParameterUtility.GetValue<string>(context.Request, "InplRootFolder", SPRequestParameterSource.Form);
				if (value != null)
				{
					rootFolder = this.ValidateRootFolder(value, web, this);
				}
			}
		}

		// Token: 0x060076E1 RID: 30433 RVA: 0x00367F48 File Offset: 0x00366148
		internal void SetViewRenderQueryParameters(HttpContext context, string currentUrl, SPWeb web, string listName, string viewGuid, SPView designerView, bool gridView)
		{
			string text = null;
			string text2 = null;
			string text3 = null;
			string text4 = null;
			string text5 = null;
			string text6 = null;
			string text7 = null;
			StringBuilder stringBuilder = null;
			int num = 0;
			this.SetViewRenderQueryParameters(context, currentUrl, web, listName, viewGuid, designerView, gridView, ref text, ref text2, ref text3, ref text4, ref text5, ref text6, ref text7, ref stringBuilder, ref num);
		}

		// Token: 0x060076E2 RID: 30434 RVA: 0x00367F90 File Offset: 0x00366190
		internal void SetViewRenderQueryParameters(HttpContext context, string currentUrl, SPWeb web, string listName, string viewGuid, SPView designerView, bool gridview, ref string instanceID, ref string selectedID, ref string filterString, ref string rootFolder, ref string folderCtId, ref string paged, ref string pagedPrev, ref StringBuilder pagingTokens, ref int lastFilterIndex)
		{
			SPViewContext spviewContext = null;
			if (!string.IsNullOrEmpty(viewGuid) && !string.IsNullOrEmpty(listName))
			{
				try
				{
					spviewContext = SPContext.GetContext(context, new Guid(viewGuid), new Guid(listName), web).ViewContext;
				}
				catch (Exception)
				{
				}
			}
			if (spviewContext == null)
			{
				spviewContext = SPContext.Current.ViewContext;
			}
			if (gridview && viewGuid != null)
			{
				bool flag = false;
				if (this != null)
				{
					SPView spview;
					if (designerView != null)
					{
						spview = designerView;
					}
					else
					{
						spview = this.GetView(viewGuid);
					}
					if (spview != null)
					{
						string moderationType = spview.ModerationType;
						flag = this.EnableModeration && (moderationType == null || moderationType.Length == 0);
					}
				}
				web.Request.SetVar(currentUrl, "GridView", "1");
				if (flag)
				{
					web.Request.SetVar(currentUrl, "ModListAllItemsView", "1");
				}
			}
			NameValueCollection queryString = context.Request.QueryString;
			string[] values = queryString.GetValues("View");
			string[] allKeys = queryString.AllKeys;
			string text = null;
			if (values != null && viewGuid != null && (values[0] == viewGuid || HttpUtility.UrlDecode(values[0]) == viewGuid))
			{
				this.SetViewRenderParametersFromUrl(web, currentUrl, queryString, context, ref instanceID, ref selectedID, ref filterString, ref rootFolder, ref folderCtId, ref paged, ref pagedPrev, ref pagingTokens);
				if (string.IsNullOrEmpty(spviewContext.RootFolder))
				{
					spviewContext.RootFolder = rootFolder;
				}
				if (string.IsNullOrEmpty(folderCtId) && this.ContentTypesEnabled)
				{
					folderCtId = spviewContext.FolderContentTypeId.ToString();
					web.Request.SetVar(currentUrl, "FolderCTID", folderCtId);
				}
			}
			else
			{
				if (!gridview)
				{
					StringBuilder stringBuilder = new StringBuilder();
					if (filterString != null && filterString.Length > 0)
					{
						int num = filterString.LastIndexOf("FilterField");
						if (num >= 0)
						{
							int num2 = filterString.Substring(num).IndexOf('=');
							if (num2 > 0)
							{
								text = filterString.Substring(num, num2);
							}
							else
							{
								text = filterString.Substring(num);
							}
						}
						stringBuilder.Append(filterString);
						stringBuilder.Append("&");
					}
					if (selectedID != null && selectedID.Length > 0)
					{
						stringBuilder.Append("SelectedID=");
						stringBuilder.Append(selectedID);
						stringBuilder.Append("&");
					}
					if (rootFolder != null && rootFolder.Length > 0)
					{
						stringBuilder.Append("RootFolder");
						stringBuilder.Append("=");
						stringBuilder.Append(rootFolder);
						stringBuilder.Append("&");
					}
					if (folderCtId != null && folderCtId.Length > 0)
					{
						stringBuilder.Append("FolderCTID");
						stringBuilder.Append("=");
						stringBuilder.Append(folderCtId);
						stringBuilder.Append("&");
					}
					SPList.SetServerVariables(web, currentUrl, stringBuilder.ToString());
				}
				if (values == null)
				{
					for (int i = 0; i < allKeys.Length; i++)
					{
						if (!string.IsNullOrEmpty(allKeys[i]))
						{
							string[] values2 = queryString.GetValues(allKeys[i]);
							if (allKeys[i] == "RootFolder")
							{
								rootFolder = this.ValidateRootFolder(values2[0], web, this);
							}
							else if (allKeys[i] == "FolderCTID")
							{
								folderCtId = values2[0];
								if (string.IsNullOrEmpty(folderCtId))
								{
									goto IL_036E;
								}
							}
							else if (allKeys[i] == "InstanceID")
							{
								instanceID = values2[0];
							}
							web.Request.SetVar(currentUrl, allKeys[i], values2[0]);
						}
						IL_036E:;
					}
					if (string.IsNullOrEmpty(spviewContext.RootFolder))
					{
						spviewContext.RootFolder = rootFolder;
					}
					if (string.IsNullOrEmpty(folderCtId) && this.ContentTypesEnabled)
					{
						folderCtId = spviewContext.FolderContentTypeId.ToString();
						web.Request.SetVar(currentUrl, "FolderCTID", folderCtId);
					}
				}
				else
				{
					string[] values3 = queryString.GetValues("PageView");
					if (values3 != null && values3[0] != null)
					{
						web.Request.SetVar(currentUrl, "PageView", values3[0]);
					}
				}
			}
			if (text != null && !int.TryParse(text.Substring("FilterField".Length), out lastFilterIndex))
			{
				lastFilterIndex = 0;
			}
			if (values == null || values[0] == viewGuid || HttpUtility.UrlDecode(values[0]) == viewGuid)
			{
				string text2 = "CAML_";
				NameValueCollection form = context.Request.Form;
				string[] allKeys2 = form.AllKeys;
				for (int j = 0; j < allKeys2.Length; j++)
				{
					if (allKeys2[j] != null && allKeys2[j].StartsWith(text2))
					{
						web.Request.SetVar(web.Url, allKeys2[j], form.GetValues(allKeys2[j])[0]);
					}
				}
			}
			if (SPMeeting.IsMeetingWorkspaceWeb(web))
			{
				web.MeetingInformation.InitInstanceInfo();
				if (string.IsNullOrEmpty(rootFolder))
				{
					rootFolder = web.MeetingInformation.GetListViewRootFolder(listName, null, instanceID);
				}
				if (rootFolder != null)
				{
					web.Request.SetVar(currentUrl, "RootFolder", rootFolder);
					if (HttpContext.Current != null)
					{
						HttpContext.Current.Items["mws-rootfolder-" + this.ID.ToString("D")] = rootFolder;
					}
				}
			}
		}

		// Token: 0x060076E3 RID: 30435 RVA: 0x003684E0 File Offset: 0x003666E0
		[PoundPercentUnsafe(AlternateNotImplemented = true, ID = "74a2dfbe-5400-4c61-8134-f2dc6259a10c")]
		private string ValidateRootFolder(string strRootFolder, SPWeb web, SPList list)
		{
			string serverRelativeUrlFromUrl = web.GetServerRelativeUrlFromUrl(list.RootFolderUrl);
			string text = null;
			try
			{
				text = web.GetServerRelativeUrlFromUrl(strRootFolder);
			}
			catch (UriFormatException)
			{
				text = null;
			}
			if ((text != null && text == serverRelativeUrlFromUrl) || !list.SubsumedByListRootFolder(text))
			{
				strRootFolder = null;
			}
			return strRootFolder;
		}

		// Token: 0x060076E4 RID: 30436 RVA: 0x00368534 File Offset: 0x00366734
		[ClientCallable]
		internal string RenderExtendedListFormData([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] int itemId, [ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string formId, [ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] int mode, SPRenderExtendedListFormDataOptions options, int cutoffVersion)
		{
			if (itemId <= 0)
			{
				throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "RenderListFormInvalidItemId", new object[0]));
			}
			if (mode < 1 || mode > 3)
			{
				throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "RenderListFormInvalidControlMode", new object[0]));
			}
			SPFeatureUseProvider.LogFeatureUse("Content Management.Content.Lists.Items.Id.Int32.Form.Format");
			SPContext context = SPContext.GetContext(HttpContext.Current, itemId, this.ID, this.ParentWeb);
			context.FormContext.SetFormMode((SPControlMode)mode, true);
			ClientFormManager clientFormManager = new ClientFormManager(context, formId);
			context.FormContext.ClientFormManager = clientFormManager;
			CSRListFieldIterator csrlistFieldIterator = new CSRListFieldIterator();
			csrlistFieldIterator.ControlMode = (SPControlMode)mode;
			csrlistFieldIterator.ItemContext = context;
			bool flag = (options & SPRenderExtendedListFormDataOptions.ExcludeListSchema) == SPRenderExtendedListFormDataOptions.ExcludeListSchema;
			foreach (object obj in this.ContentTypes)
			{
				SPContentType spcontentType = (SPContentType)obj;
				foreach (object obj2 in spcontentType.Fields)
				{
					SPField spfield = (SPField)obj2;
					if (csrlistFieldIterator.FieldEnabledForClientForm(spfield) || SPList.IsDocIdField(spfield))
					{
						clientFormManager.RegisterFormField(spfield, (SPControlMode)mode);
					}
				}
			}
			SPListItem listItem = context.ListItem;
			if (mode != 3)
			{
				List<string> list = new List<string> { "Author", "Editor", "Created", "Modified" };
				if ((SPRenderExtendedListFormDataOptions.IncludeAttachments & options) == SPRenderExtendedListFormDataOptions.IncludeAttachments)
				{
					list.Add("Attachments");
				}
				if (this.BaseType == SPBaseType.DocumentLibrary && this.ParentWeb.TenantTagPolicyEnabled)
				{
					list.Add("_ComplianceTag");
					if (listItem.Fields.ContainsField("ComplianceAssetId"))
					{
						list.Add("ComplianceAssetId");
					}
				}
				foreach (string text in list)
				{
					SPField fieldByInternalName = listItem.Fields.GetFieldByInternalName(text, false);
					if (fieldByInternalName != null)
					{
						clientFormManager.RegisterFormField(fieldByInternalName, SPControlMode.Display);
					}
				}
			}
			clientFormManager.ListDataOnly = flag;
			Dictionary<string, object> allFormData = clientFormManager.AllFormData;
			if (!flag)
			{
				allFormData["JSLinks"] = clientFormManager.AllJSLinkFiles;
			}
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			string text2 = javaScriptSerializer.Serialize(allFormData);
			if (SPContext.Current != null && (SPRenderExtendedListFormDataOptions.IncludeListViewData & options) == SPRenderExtendedListFormDataOptions.IncludeListViewData)
			{
				SPQuery spquery = new SPQuery();
				spquery.Query = "<Where><Eq><FieldRef Name=\"ID\"></FieldRef><Value Type=\"Integer\">" + context.ListItem.ID.ToString(CultureInfo.InvariantCulture) + "</Value></Eq></Where>";
				spquery.ViewAttributes = "Scope=\"RecursiveAll\"";
				StringBuilder stringBuilder = new StringBuilder();
				foreach (ClientFormManager.ClientFormFieldRegistrationInfo clientFormFieldRegistrationInfo in clientFormManager.RegisteredClientFields.Values)
				{
					stringBuilder.AppendFormat("<FieldRef Name=\"{0}\" />", clientFormFieldRegistrationInfo.Field.InternalName);
				}
				SPQuery spquery2 = spquery;
				spquery2.ViewFields += stringBuilder.ToString();
				string viewXml = spquery.ViewXml;
				stringBuilder.Clear();
				this.m_singleItemQueryItemId = itemId;
				int num = text2.LastIndexOf("}", StringComparison.Ordinal);
				if (num > 0)
				{
					stringBuilder.Append(text2.Substring(0, num));
				}
				else
				{
					stringBuilder.Append(text2);
				}
				stringBuilder.Append(",\"Data\":");
				this.RequireFileRef = this.CanRenderNewExperience;
				stringBuilder.Append(this.RenderListData(viewXml));
				if (!SPKillSwitch.IsActivated(SPList.s_guidRenderAppendOnlyInfo, "07/08/2017", "Render Appendonly Field values.") && (SPRenderExtendedListFormDataOptions.IncludeAppendOnlyData & options) == SPRenderExtendedListFormDataOptions.IncludeAppendOnlyData && clientFormManager.RegisteredClientFields.Values != null)
				{
					foreach (ClientFormManager.ClientFormFieldRegistrationInfo clientFormFieldRegistrationInfo2 in clientFormManager.RegisteredClientFields.Values)
					{
						if (clientFormFieldRegistrationInfo2 != null)
						{
							SPFieldMultiLineText spfieldMultiLineText = clientFormFieldRegistrationInfo2.Field as SPFieldMultiLineText;
							if (spfieldMultiLineText != null && spfieldMultiLineText.AppendOnly)
							{
								this.RenderAppendOnlyField(context, spfieldMultiLineText, listItem, stringBuilder, cutoffVersion);
							}
						}
					}
				}
				stringBuilder.Append("}");
				text2 = stringBuilder.ToString();
			}
			return text2;
		}

		// Token: 0x060076E5 RID: 30437 RVA: 0x003689BC File Offset: 0x00366BBC
		private void RenderAppendOnlyField(SPContext itemContext, SPFieldMultiLineText field, SPListItem item, StringBuilder sb, int cutoffVersion)
		{
			if (item == null || item.IsNew)
			{
				return;
			}
			if (cutoffVersion <= 0)
			{
				if (!itemContext.IsCurrentItemVersion)
				{
					cutoffVersion = itemContext.ItemVersion;
				}
				else
				{
					cutoffVersion = int.MaxValue;
				}
			}
			SPListItemVersionCollection versions = item.Versions;
			if (versions != null)
			{
				JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
				List<Dictionary<string, object>> list = new List<Dictionary<string, object>>();
				foreach (object obj in versions)
				{
					SPListItemVersion splistItemVersion = (SPListItemVersion)obj;
					if (splistItemVersion.VersionId <= cutoffVersion)
					{
						Dictionary<string, object> dictionary = new Dictionary<string, object>();
						dictionary["value"] = field.GetFieldValueAsHtml(splistItemVersion[field.InternalName]);
						dictionary["versionId"] = splistItemVersion.VersionId;
						dictionary["createdEmail"] = splistItemVersion.CreatedBy.Email;
						dictionary["createdTitle"] = splistItemVersion.CreatedBy.Title;
						dictionary["createdId"] = splistItemVersion.CreatedBy.LookupId;
						dictionary["createdTime"] = splistItemVersion.Created;
						list.Add(dictionary);
					}
				}
				if (list.Count > 0)
				{
					sb.Append(",\"");
					sb.Append(field.InternalName);
					sb.Append("\":");
					sb.Append(javaScriptSerializer.Serialize(list));
				}
			}
		}

		// Token: 0x060076E6 RID: 30438 RVA: 0x00368B4C File Offset: 0x00366D4C
		private bool SetupRibbonCustomActionProperteis(SPCustomActionElement ca)
		{
			XmlDocument xmlDocument = new XmlDocument();
			try
			{
				using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(ca.CommandUIExtension)))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					xmlDocument.Load(xmlTextReader);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(18686108U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Ribbon CustomAction CommandUiExtension Value is not valid: {0} ", new object[] { ex.Message });
				return false;
			}
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(new NameTable());
			xmlNamespaceManager.AddNamespace("wss", "http://schemas.microsoft.com/sharepoint/");
			XmlNode xmlNode = xmlDocument.SelectSingleNode("//wss:CommandUIHandlers//wss:CommandUIHandler", xmlNamespaceManager);
			XmlNode xmlNode2 = xmlDocument.SelectSingleNode("//wss:CommandUIDefinitions//wss:CommandUIDefinition/wss:Button", xmlNamespaceManager);
			if (xmlNode != null)
			{
				XmlAttributeCollection attributes = xmlNode.Attributes;
				XmlAttribute xmlAttribute = (XmlAttribute)attributes.GetNamedItem("CommandAction");
				if (xmlAttribute != null)
				{
					string value = xmlAttribute.Value;
					if (!string.IsNullOrEmpty(value))
					{
						if (value.StartsWith("javascript:", StringComparison.Ordinal))
						{
							xmlAttribute.Value = SPCustomActionElement.ReplaceUrlTokens(value, this.ParentWeb, this, null, true);
						}
						else
						{
							xmlAttribute.Value = SPCustomActionElement.ServerRelativeUrlFromTokenizedUrl(value, this.ParentWeb, this, null, true);
						}
						ca.UrlAction = xmlAttribute.Value;
					}
				}
				xmlAttribute = (XmlAttribute)attributes.GetNamedItem("EnabledScript");
				if (xmlAttribute != null)
				{
					ca.EnabledScript = xmlAttribute.Value;
				}
			}
			if (xmlNode2 != null)
			{
				XmlAttributeCollection attributes2 = xmlNode2.Attributes;
				XmlAttribute xmlAttribute2 = (XmlAttribute)attributes2.GetNamedItem("ToolTipTitle");
				if (xmlAttribute2 != null)
				{
					ca.Title = xmlAttribute2.Value;
				}
			}
			return true;
		}

		// Token: 0x060076E7 RID: 30439 RVA: 0x00368CF0 File Offset: 0x00366EF0
		private bool ExcludeCustomAction(SPCustomActionElement customAction)
		{
			if (customAction == null || customAction.Id == "FollowDocOnECB" || customAction.Id == "Ribbon.Documents.Share.Follow")
			{
				return true;
			}
			if (customAction != null)
			{
				Guid clientSideComponentId = customAction.ClientSideComponentId;
				if (customAction.ClientSideComponentId != Guid.Empty && customAction.Location != null && !customAction.Location.StartsWith("ClientSideExtension."))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x170022D0 RID: 8912
		// (get) Token: 0x060076E8 RID: 30440 RVA: 0x00368D60 File Offset: 0x00366F60
		[ClientCallable]
		internal SPCustomActionElementCollection CustomActionElements
		{
			get
			{
				SPCustomActionElementCollection spcustomActionElementCollection2;
				using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("Get CustomAction elements", TaggingUtilities.ReserveTag(17568279U), TaggingUtilities.ReserveTag(17568280U), TaggingUtilities.ReserveTag(17568281U), SPLogType.Engagement, null))
				{
					try
					{
						SPElementProvider availableProvider = SPElementProvider.GetAvailableProvider();
						List<SPCustomActionElement> list = availableProvider.QueryForECBItems(this.ParentWeb, this, true);
						SPCustomActionElementCollection spcustomActionElementCollection = new SPCustomActionElementCollection();
						foreach (SPCustomActionElement spcustomActionElement in list)
						{
							if (!this.ExcludeCustomAction(spcustomActionElement))
							{
								spcustomActionElementCollection.Add(spcustomActionElement);
							}
						}
						List<SPCustomActionElement> list2 = SPCustomActionElement.QueryForToolbarButtons(this.ParentWeb, this, null, PAGETYPE.PAGE_VIEW);
						foreach (SPCustomActionElement spcustomActionElement2 in list2)
						{
							if (!this.ExcludeCustomAction(spcustomActionElement2) && this.SetupRibbonCustomActionProperteis(spcustomActionElement2))
							{
								spcustomActionElementCollection.Add(spcustomActionElement2);
							}
						}
						spcustomActionElementCollection.AddRange(this.GetClientSideExtensionCustomActions(availableProvider));
						spreliabilityMonitor.Success(null);
						spcustomActionElementCollection2 = spcustomActionElementCollection;
					}
					catch (Exception ex)
					{
						spreliabilityMonitor.UnexpectedFailure(ex, null);
						throw;
					}
				}
				return spcustomActionElementCollection2;
			}
		}

		// Token: 0x060076E9 RID: 30441 RVA: 0x00368EB0 File Offset: 0x003670B0
		internal SPCustomActionElementCollection GetClientSideExtensionCustomActions(SPElementProvider elementProvider = null)
		{
			bool flag = !SPKillSwitch.IsActivated(SPClientSideFrameworkFlights.ClientSideExtensionTenantCheckKillSwitch, "05/17/2017", "Enable client side extensions via dev tenant") && ((SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.CustomActionsInListNext)) || SPClientSideFrameworkFlights.IsTenantDevSite());
			SPCustomActionElementCollection spcustomActionElementCollection = new SPCustomActionElementCollection();
			List<SPCustomActionElement> list = new List<SPCustomActionElement>();
			if (flag)
			{
				if (elementProvider == null)
				{
					elementProvider = SPElementProvider.GetAvailableProvider();
				}
				List<SPCustomActionElement> list2 = elementProvider.QueryForCustomActions(this.ParentWeb, this, null, "ClientSideExtension.ListViewCommandSet.ContextMenu", null);
				list.AddRange(list2);
				List<SPCustomActionElement> list3 = elementProvider.QueryForCustomActions(this.ParentWeb, this, null, "ClientSideExtension.ListViewCommandSet.CommandBar", null);
				list.AddRange(list3);
				List<SPCustomActionElement> list4 = elementProvider.QueryForCustomActions(this.ParentWeb, this, null, "ClientSideExtension.ListViewCommandSet", null);
				list.AddRange(list4);
			}
			foreach (SPCustomActionElement spcustomActionElement in list)
			{
				Guid empty = Guid.Empty;
				int num = 0;
				if (spcustomActionElement.RegistrationType != "List")
				{
					ULS.SendTraceTag(22951168U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Skip client side custom action '{0}' because the registration type {1} is not List", new object[] { spcustomActionElement.Title, spcustomActionElement.RegistrationType });
				}
				else
				{
					SPUser currentUser = SPContext.Current.Web.CurrentUser;
					if (spcustomActionElement.RequireSiteAdministrator)
					{
						if (currentUser == null || !currentUser.IsSiteAuditor)
						{
							ULS.SendTraceTag(22951169U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Skip client side custom action '{0}' because it requires the user to be site admin", new object[] { spcustomActionElement.Title });
							continue;
						}
					}
					else if (spcustomActionElement.Rights != SPBasePermissions.EmptyMask && !this.DoesUserHavePermissions(spcustomActionElement.Rights))
					{
						ULS.SendTraceTag(22951170U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Skip client side custom action '{0}' because user doesn't have the required rights: {1}", new object[]
						{
							spcustomActionElement.Title,
							spcustomActionElement.Rights.ToString()
						});
						continue;
					}
					if (string.IsNullOrWhiteSpace(spcustomActionElement.RegistrationId))
					{
						spcustomActionElementCollection.Add(spcustomActionElement);
					}
					else if (Guid.TryParse(spcustomActionElement.RegistrationId, out empty) && this.ID == empty)
					{
						spcustomActionElementCollection.Add(spcustomActionElement);
					}
					else if (int.TryParse(spcustomActionElement.RegistrationId, out num) && Convert.ToInt32(this.BaseTemplate, CultureInfo.InvariantCulture) == num)
					{
						spcustomActionElementCollection.Add(spcustomActionElement);
					}
					else
					{
						ULS.SendTraceTag(22951171U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Skip client side custom action '{0}' because it was not registered for current context with RegistrationId: {1}", new object[] { spcustomActionElement.Title, spcustomActionElement.RegistrationId });
					}
				}
			}
			return spcustomActionElementCollection;
		}

		// Token: 0x060076EA RID: 30442 RVA: 0x00369178 File Offset: 0x00367378
		[ClientCallable]
		public string RenderListFormData([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] int itemId, [ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string formId, [ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] int mode)
		{
			return this.RenderExtendedListFormData(itemId, formId, mode, SPRenderExtendedListFormDataOptions.IncludeAttachments, 0);
		}

		// Token: 0x060076EB RID: 30443 RVA: 0x00369188 File Offset: 0x00367388
		[ClientCallable]
		public string RenderListData([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string viewXml)
		{
			SPFeatureUseProvider.LogFeatureUse("Content Management.Content.Lists.Query.Items.Json.Format");
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(viewXml)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			return this.RenderListData(viewXml, new SPView(this, xmlDocument)
			{
				JSLinkInternal = "clienttemplates.js"
			});
		}

		// Token: 0x060076EC RID: 30444 RVA: 0x003691F8 File Offset: 0x003673F8
		internal static void WriteJSONKeyValuePair(TextWriter writer, string key)
		{
			writer.Write("\"{0}\":null,", key);
		}

		// Token: 0x060076ED RID: 30445 RVA: 0x00369206 File Offset: 0x00367406
		internal static void WriteJSONKeyValuePair(TextWriter writer, string key, long value)
		{
			writer.Write("\"{0}\":{1},", key, value);
		}

		// Token: 0x060076EE RID: 30446 RVA: 0x0036921A File Offset: 0x0036741A
		internal static void WriteJSONKeyValuePair(TextWriter writer, string key, bool value, bool omitTrailingComma = false)
		{
			writer.Write("\"{0}\":{1}", key, value ? "true" : "false");
			if (!omitTrailingComma)
			{
				writer.Write(",");
			}
		}

		// Token: 0x060076EF RID: 30447 RVA: 0x00369245 File Offset: 0x00367445
		internal static void WriteJSONKeyValuePair(TextWriter writer, string key, string value, bool omitQuotes = false, bool omitTrailingComma = false)
		{
			if (omitQuotes)
			{
				writer.Write("\"{0}\":{1}", key, value);
			}
			else
			{
				writer.Write("\"{0}\":\"{1}\"", key, HttpUtility.JavaScriptStringEncode(value));
			}
			if (!omitTrailingComma)
			{
				writer.Write(",");
			}
		}

		// Token: 0x060076F0 RID: 30448 RVA: 0x0036927C File Offset: 0x0036747C
		[PoundPercentUnsafe(ID = "df0079e9-991c-4656-b1b8-281f24ca6e45", AlternateNotImplemented = true)]
		private string ComputeTemplateUrl(string templateUrl, string contentTypeId, out string strOpenApp)
		{
			string text = this.ParentWebUrl;
			strOpenApp = string.Empty;
			if (!text.EndsWith("/", StringComparison.Ordinal))
			{
				text += "/";
			}
			string text2 = text + Microsoft.SharePoint.Utilities.SPUtility.ContextLayoutsFolder + "/";
			string text3;
			if (templateUrl.EndsWith("/Forms/_basicpage.htm", StringComparison.Ordinal))
			{
				text3 = text2 + "bpcf.aspx?List=" + this.IdForUrlKeyValue;
			}
			else if (templateUrl.EndsWith("/Forms/_webpartpage.htm", StringComparison.Ordinal))
			{
				text3 = text2 + "spcf.aspx?List=" + this.IdForUrlKeyValue;
			}
			else if (templateUrl.Length > "/_layouts/".Length + ".aspx".Length && templateUrl.StartsWith("/_layouts/", StringComparison.OrdinalIgnoreCase) && (templateUrl.EndsWith(".aspx", StringComparison.OrdinalIgnoreCase) || templateUrl.IndexOf(".aspx?", StringComparison.OrdinalIgnoreCase) >= 0))
			{
				string text4 = "?";
				if (!templateUrl.EndsWith(".aspx", StringComparison.OrdinalIgnoreCase))
				{
					text4 = "&";
				}
				int length = NewMenu.s_LayoutsFolderRegex.Match(templateUrl).Length;
				string text5 = templateUrl.Substring(length);
				string text6 = SPHttpUtility.UrlKeyValueEncode(this.RootFolderUrl);
				text3 = string.Concat(new string[] { text2, text5, text4, "List=", this.IdForUrlKeyValue, "&RootFolder=", text6, "&ContentTypeId=", contentTypeId });
			}
			else
			{
				if (templateUrl.StartsWith("/", StringComparison.Ordinal))
				{
					templateUrl = this.ParentWeb.Site.MakeFullUrl(templateUrl);
				}
				if (!SPKillSwitch.IsActivated(SPList.s_guidSupportXLTXTemplateContentType, "03/14/2017", "Fix contentType template url for xltx template"))
				{
					bool flag = this.DefaultItemOpen == DefaultItemOpen.PreferClient;
					text3 = Microsoft.SharePoint.Utilities.SPUtility.MapToServerFileRedirect(this.ParentWeb, templateUrl, "", 1);
					if (string.IsNullOrEmpty(text3))
					{
						text3 = Microsoft.SharePoint.Utilities.SPUtility.MapToServerFileRedirect(this.ParentWeb, templateUrl, "");
						if (string.IsNullOrEmpty(text3))
						{
							text3 = templateUrl;
							flag = true;
						}
					}
					if (flag)
					{
						string text7;
						string text8;
						Microsoft.SharePoint.Utilities.SPUtility.GetIconAndControl(this.ParentWeb, templateUrl, string.Empty, IconSize.Size16, out text7, out text8, out strOpenApp);
					}
				}
				else
				{
					if (this.DefaultItemOpen == DefaultItemOpen.PreferClient)
					{
						string text9;
						string text10;
						Microsoft.SharePoint.Utilities.SPUtility.GetIconAndControl(this.ParentWeb, templateUrl, string.Empty, IconSize.Size16, out text9, out text10, out strOpenApp);
					}
					text3 = Microsoft.SharePoint.Utilities.SPUtility.MapToServerFileRedirect(this.ParentWeb, templateUrl, "", 1);
					if (string.IsNullOrEmpty(text3))
					{
						text3 = Microsoft.SharePoint.Utilities.SPUtility.MapToServerFileRedirect(this.ParentWeb, templateUrl, "");
					}
				}
			}
			return text3;
		}

		// Token: 0x060076F1 RID: 30449 RVA: 0x003694DE File Offset: 0x003676DE
		private static bool IsDocIdField(SPField field)
		{
			return !SPKillSwitch.IsActivated(SPList.s_CheckDocIDFieldKillSwitch, "02/10/2018", "CheckDocIDFieldKillSwitch") && field.InternalName == "_dlc_DocIdUrl";
		}

		// Token: 0x060076F2 RID: 30450 RVA: 0x00369508 File Offset: 0x00367708
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public IEnumerable<SPField> GetFieldsForClientForms(SPContentType contentType, SPControlMode mode)
		{
			SPContext context = SPContext.GetContext(HttpContext.Current, -1, this.ID, this.ParentWeb);
			context.FormContext.SetFormMode(mode, true);
			CSRListFieldIterator csrlistFieldIterator = new CSRListFieldIterator();
			csrlistFieldIterator.ControlMode = mode;
			csrlistFieldIterator.ItemContext = context;
			List<SPField> list = new List<SPField>();
			foreach (object obj in contentType.Fields)
			{
				SPField spfield = (SPField)obj;
				if (csrlistFieldIterator.FieldEnabledForClientForm(spfield) || SPList.IsDocIdField(spfield))
				{
					list.Add(spfield);
				}
			}
			return list;
		}

		// Token: 0x060076F3 RID: 30451 RVA: 0x003695DC File Offset: 0x003677DC
		private Dictionary<string, object>[] GetFieldDataForClientForms(SPContentType contentType, SPControlMode mode)
		{
			SPContext context = SPContext.GetContext(HttpContext.Current, -1, this.ID, this.ParentWeb);
			context.FormContext.SetFormMode(mode, true);
			CSRListFieldIterator csrlistFieldIterator = new CSRListFieldIterator();
			csrlistFieldIterator.ControlMode = mode;
			csrlistFieldIterator.ItemContext = context;
			List<Dictionary<string, object>> list = new List<Dictionary<string, object>>();
			SPFeature spfeature = null;
			if (!SPKillSwitch.IsActivated(SPList.s_CheckDocIDFieldKillSwitch, "03/10/2018", "CheckDocIDFieldKillSwitch"))
			{
				spfeature = this.ParentWeb.Site.Features[XsltListViewWebPart.s_guidDocIdFeatureGuid];
			}
			foreach (object obj in contentType.Fields)
			{
				SPField spfield = (SPField)obj;
				if (csrlistFieldIterator.FieldEnabledForClientForm(spfield) || (spfeature != null && SPList.IsDocIdField(spfield)))
				{
					list.Add(spfield.GetJsonClientFormFieldSchema(mode));
				}
			}
			try
			{
				if (list.FindIndex((Dictionary<string, object> dict) => string.CompareOrdinal(dict["Name"].ToString(), "Attachments") == 0) <= 0)
				{
					SPField fieldByInternalName = this.Fields.GetFieldByInternalName("Attachments");
					if (fieldByInternalName != null)
					{
						list.Add(fieldByInternalName.GetJsonClientFormFieldSchema(mode));
					}
				}
			}
			catch (ArgumentException ex)
			{
				ULS.SendTraceTag(17621845U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "Error when getting Attachments field schema in List {0}: {1}", new object[] { this.Title, ex });
			}
			return list.ToArray();
		}

		// Token: 0x060076F4 RID: 30452 RVA: 0x00369768 File Offset: 0x00367968
		private Dictionary<string, object> GetFieldDataForClientForms(IList<SPContentType> contentTypes, SPControlMode mode)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			foreach (SPContentType spcontentType in contentTypes)
			{
				dictionary.Add(spcontentType.Name, this.GetFieldDataForClientForms(spcontentType, mode));
			}
			return dictionary;
		}

		// Token: 0x060076F5 RID: 30453 RVA: 0x003697C4 File Offset: 0x003679C4
		private string GetFieldDataForClientForms(IList<SPContentType> contentTypes, SPControlMode[] modes)
		{
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			javaScriptSerializer.MaxJsonLength = SPList.MaxJsonLength;
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			foreach (SPControlMode spcontrolMode in modes)
			{
				dictionary.Add(spcontrolMode.ToString(), this.GetFieldDataForClientForms(contentTypes, spcontrolMode));
			}
			return javaScriptSerializer.Serialize(dictionary);
		}

		// Token: 0x060076F6 RID: 30454 RVA: 0x00369824 File Offset: 0x00367A24
		private string GetContentTypeIdToNameMapForClientForm(IList<SPContentType> contentTypes)
		{
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			foreach (SPContentType spcontentType in this.DefaultContentTypeOrder)
			{
				dictionary.Add(spcontentType.Id.ToString(), spcontentType.Name);
			}
			return javaScriptSerializer.Serialize(dictionary);
		}

		// Token: 0x060076F7 RID: 30455 RVA: 0x003698A0 File Offset: 0x00367AA0
		private void WriteRenderModesFromContentTypes(TextWriter writer, IList<SPContentType> contentTypes)
		{
			SPControlMode[] array = new SPControlMode[]
			{
				SPControlMode.New,
				SPControlMode.Edit,
				SPControlMode.Display
			};
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			IPowerAppsFormInfo powerAppsFormData = SPFormsCustomization.GetPowerAppsFormData(this, true);
			bool flag = SPFormsSettings.HasPowerAppsFormActivated(this);
			Dictionary<string, SPFile.ListPageRenderType> dictionary2 = new Dictionary<string, SPFile.ListPageRenderType>();
			foreach (SPContentType spcontentType in contentTypes)
			{
				Dictionary<string, object> dictionary3 = new Dictionary<string, object>();
				SPControlMode[] array2 = array;
				int i = 0;
				while (i < array2.Length)
				{
					SPControlMode spcontrolMode = array2[i];
					PAGETYPE pagetype = PAGETYPE.PAGE_INVALID;
					string text = string.Empty;
					switch (spcontrolMode)
					{
					case SPControlMode.Display:
						pagetype = PAGETYPE.PAGE_DISPLAYFORM;
						text = this.DefaultDisplayFormUrl;
						break;
					case SPControlMode.Edit:
						pagetype = PAGETYPE.PAGE_EDITFORM;
						text = this.DefaultEditFormUrl;
						break;
					case SPControlMode.New:
						pagetype = PAGETYPE.PAGE_NEWFORM;
						text = this.DefaultNewFormUrl;
						break;
					}
					SPFormRenderMode spformRenderMode = SPFormRenderMode.Classic;
					string text2 = ListFormWebPart.ComputeServerRelativePageUrl(pagetype, spcontentType, this);
					if (string.IsNullOrEmpty(text2))
					{
						try
						{
							SPFile.ListPageRenderType listPageRenderType;
							if (!SPKillSwitch.IsActivated(SPList.s_PageRenderTypeCacheKillSwitch, "12/28/2017", "PageRenderTypeCacheKillSwitch"))
							{
								if (dictionary2.ContainsKey(text))
								{
									listPageRenderType = dictionary2[text];
								}
								else
								{
									SPFile file = this.ParentWeb.GetFile(text);
									listPageRenderType = file.PageRenderType;
									dictionary2[text] = listPageRenderType;
								}
							}
							else
							{
								SPFile file2 = this.ParentWeb.GetFile(text);
								listPageRenderType = file2.PageRenderType;
							}
							if (flag)
							{
								spformRenderMode = SPFormRenderMode.PowerApps;
							}
							else if (listPageRenderType != SPFile.ListPageRenderType.Modern)
							{
								spformRenderMode = SPFormRenderMode.Classic;
							}
							else
							{
								spformRenderMode = SPFormRenderMode.Modern;
							}
							goto IL_018B;
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(21629153U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, string.Format("SPList.GetRenderModesFromContentTypes: Error when trying to get {0} form file or render type from url {1}. Exception: {2}", spcontrolMode, text, ex));
							goto IL_018B;
						}
						goto IL_017F;
					}
					goto IL_017F;
					IL_018B:
					dictionary3.Add(spcontrolMode.ToString(), new Dictionary<string, int> { 
					{
						"RenderType",
						(int)spformRenderMode
					} });
					i++;
					continue;
					IL_017F:
					if (flag)
					{
						spformRenderMode = SPFormRenderMode.PowerApps;
						goto IL_018B;
					}
					spformRenderMode = SPFormRenderMode.Customized;
					goto IL_018B;
				}
				dictionary.Add(spcontentType.Name, dictionary3);
			}
			writer.Write(", \"FormRenderModes\": ");
			writer.Write(javaScriptSerializer.Serialize(dictionary));
			if (powerAppsFormData != null)
			{
				writer.Write(", \"AppId\": ");
				writer.Write(javaScriptSerializer.Serialize(powerAppsFormData.AppId));
				writer.Write(", \"AppRenderInfo\": ");
				writer.Write(javaScriptSerializer.Serialize(powerAppsFormData.AppRenderInfo));
				if (!SPKillSwitch.IsActivated(SPList.PowerAppsFormsAdditionalData, "11/28/2017", "Support passing of additional app data from PowerApps service") && powerAppsFormData.AdditionalData != null)
				{
					writer.Write(", \"AppAdditionalData\": ");
					writer.Write(javaScriptSerializer.Serialize(powerAppsFormData.AdditionalData));
				}
			}
		}

		// Token: 0x060076F8 RID: 30456 RVA: 0x00369B60 File Offset: 0x00367D60
		internal void RenderClientFormSchema(TextWriter writer)
		{
			writer.Write("\"ClientForms\": ");
			writer.Write(this.GetFieldDataForClientForms(this.DefaultContentTypeOrder, new SPControlMode[]
			{
				SPControlMode.New,
				SPControlMode.Edit
			}));
			writer.Write(", \"ContentTypeIdToNameMap\": ");
			writer.Write(this.GetContentTypeIdToNameMapForClientForm(this.DefaultContentTypeOrder));
			this.RenderEnableAttachments(writer, true, false);
			this.WriteRenderModesFromContentTypes(writer, this.DefaultContentTypeOrder);
		}

		// Token: 0x060076F9 RID: 30457 RVA: 0x00369BD0 File Offset: 0x00367DD0
		private void RenderEnableAttachments(TextWriter writer, bool needStartComma, bool needEndComma)
		{
			if (!SPKillSwitch.IsActivated(SPList.s_guidReturnEnableAttachments, "010/10/2016", "Client form return EnableContentTypes") && this.EnableAttachments)
			{
				if (needStartComma)
				{
					writer.Write(", ");
				}
				writer.Write("\"EnableAttachments\": \"true\"");
				if (needEndComma)
				{
					writer.Write(",");
				}
			}
		}

		// Token: 0x060076FA RID: 30458 RVA: 0x00369C24 File Offset: 0x00367E24
		internal void RenderSpotlightInfo(TextWriter writer, SPView view, int folderId)
		{
			writer.Write("\"SpotlightInfo\": {");
			string text;
			if (!SPKillSwitch.IsActivated(SPList.useDefaultViewSpotlightInfoGuid, "06/09/2016", "useDefaultViewSpotlightInfo"))
			{
				if (!view.ExistsInDatabase && this.DefaultView != null)
				{
					text = this.DefaultView.SpotlightInfo;
				}
				else
				{
					text = view.SpotlightInfo;
				}
			}
			else
			{
				text = view.SpotlightInfo;
			}
			if (!string.IsNullOrWhiteSpace(text) && SPContext.Current != null)
			{
				bool flag = false;
				if (!SPKillSwitch.IsActivated(SpotlightUtility.SpotlightMethodsHandleCategoriesGuid, "11/4/2016", "SpotlightMethodsHandleCategories") && SpotlightUtility.IsViewRecursive(view))
				{
					flag = true;
				}
				List<int> list = SpotlightUtility.ParseSpotlightFolderItemIds(text, folderId, flag);
				if (list != null && list.Count > 0)
				{
					int num;
					if (!SPKillSwitch.IsActivated(SPList.useDefaultViewSpotlightInfoGuid, "06/09/2016", "useDefaultViewSpotlightInfo"))
					{
						num = list.Count;
					}
					else
					{
						num = 3;
					}
					writer.Write("\"Items\": ");
					string text2 = "<View><Query><OrderBy><FieldRef Name=\"Modified\" Ascending=\"false\"></FieldRef></OrderBy><Where><In><FieldRef Name=\"ID\" /><Values>";
					if (flag)
					{
						text2 = "<View Scope=\"RecursiveAll\"><Query><OrderBy><FieldRef Name=\"Modified\" Ascending=\"false\"></FieldRef></OrderBy><Where><In><FieldRef Name=\"ID\" /><Values>";
					}
					string text3 = SpotlightUtility.GenerateSpotlightQueryViewXml(list, text2, string.Format(CultureInfo.InvariantCulture, "</Values></In></Where></Query><ViewFields><FieldRef Name=\"FSObjType\"/><FieldRef Name=\"LinkFilename\"/><FieldRef Name=\"Modified\"/><FieldRef Name=\"Editor\"/><FieldRef Name=\"FileSizeDisplay\"/><FieldRef Name=\"SharedWith\"/><FieldRef Name=\"_ip_UnifiedCompliancePolicyUIAction\"/><FieldRef Name=\"ItemChildCount\"/><FieldRef Name=\"FolderChildCount\"/></ViewFields><RowLimit Paged=\"TRUE\">{0}</RowLimit></View>", new object[] { num }));
					SPWeb web = this.Lists.Web;
					XsltListViewWebPart xsltListViewWebPart = this.InstantiateViewWithProperty(view, web, text3, this.RequireFileRef, false, false);
					xsltListViewWebPart.ClientRender = true;
					xsltListViewWebPart.RenderDataFromDataSource = true;
					xsltListViewWebPart.ecbmode = false;
					xsltListViewWebPart.RenderListDataParameters = null;
					string queryStringRootFolderUrl = SPContext.Current.QueryStringRootFolderUrl;
					if (!string.IsNullOrEmpty(queryStringRootFolderUrl))
					{
						xsltListViewWebPart.ParameterValues.Set("RootFolder", queryStringRootFolderUrl);
					}
					this.RenderListDataPrivate(xsltListViewWebPart, view, writer);
					writer.Write(", \"Order\": [");
					writer.Write(string.Join<int>(",", list));
					writer.Write("] ");
				}
				else
				{
					writer.Write("\"Items\": {}, \"Order\": []");
				}
			}
			else
			{
				writer.Write("\"Items\": {}, \"Order\": []");
			}
			writer.Write("}");
		}

		// Token: 0x060076FB RID: 30459 RVA: 0x00369E00 File Offset: 0x00368000
		[SuppressPoundPercentUnsafeRef(new string[] { "f155af96-da33-4593-a79f-2c195804f152" })]
		internal void RenderViewMetadata(TextWriter writer, SPView view)
		{
			writer.Write("\"ViewMetadata\":{");
			SPList.WriteJSONKeyValuePair(writer, "Id", view.ID.ToString(), false, false);
			SPList.WriteJSONKeyValuePair(writer, "ListViewXml", view.ListViewXml, false, false);
			SPList.WriteJSONKeyValuePair(writer, "Paged", view.Paged, false);
			SPList.WriteJSONKeyValuePair(writer, "RowLimit", (long)((ulong)view.RowLimit));
			SPList.WriteJSONKeyValuePair(writer, "ServerRelativeUrl", view.ServerRelativeUrl, false, false);
			SPList.WriteJSONKeyValuePair(writer, "Title", view.Title, false, false);
			if (!string.IsNullOrEmpty(view.Aggregations))
			{
				SPList.WriteJSONKeyValuePair(writer, "Aggregations", view.Aggregations, false, false);
				SPList.WriteJSONKeyValuePair(writer, "AggregationsStatus", view.AggregationsStatus, false, false);
			}
			if (view.DefaultView)
			{
				SPList.WriteJSONKeyValuePair(writer, "DefaultView", view.DefaultView, false);
			}
			if (view.EditorModified)
			{
				SPList.WriteJSONKeyValuePair(writer, "EditorModified", view.EditorModified, false);
			}
			if (view.Hidden)
			{
				SPList.WriteJSONKeyValuePair(writer, "Hidden", view.Hidden, false);
			}
			if (view.PersonalView)
			{
				SPList.WriteJSONKeyValuePair(writer, "PersonalView", view.PersonalView, false);
			}
			if (view.Scope != SPViewScope.Default)
			{
				SPList.WriteJSONKeyValuePair(writer, "Scope", (long)view.Scope);
			}
			SPList.WriteJSONKeyValuePair(writer, "TabularView", view.TabularView, false);
			SPList.WriteJSONKeyValuePair(writer, "ViewType", view.Type, false, true);
			writer.Write("}");
		}

		// Token: 0x060076FC RID: 30460 RVA: 0x00369F7C File Offset: 0x0036817C
		internal void RenderListContextInfo(TextWriter writer, SPView view, SPRenderListDataParameters parameters, SPRenderListDataOverrideParameters overrideParameters, bool writeListData, bool writeListSchema, bool writeListContentType, bool writeClientFormSchema, bool writeNavigation, bool writeViewMetadata, bool writePageConctextInfo)
		{
			this.RenderListContextInfo(writer, view, parameters, overrideParameters, writeListData, writeListSchema, writeListContentType, writeClientFormSchema, writeNavigation, writeViewMetadata, writePageConctextInfo, false);
		}

		// Token: 0x060076FD RID: 30461 RVA: 0x00369FA4 File Offset: 0x003681A4
		private Tuple<string, string> GenerateContentRequiredFields(SPContentType ct)
		{
			List<string> list = new List<string>();
			List<bool> list2 = new List<bool>();
			foreach (object obj in ct.FieldLinks)
			{
				SPFieldLink spfieldLink = (SPFieldLink)obj;
				if (spfieldLink.Required && !(spfieldLink.Name == "Title") && !(spfieldLink.Name == "FileLeafRef"))
				{
					SPField fieldById = this.Fields.GetFieldById(spfieldLink.Id, false);
					if (fieldById != null)
					{
						list.Add(fieldById.InternalName);
						list2.Add(fieldById is SPFieldLookup);
					}
				}
			}
			return Tuple.Create<string, string>(string.Join(",", list), string.Join<bool>(",", list2));
		}

		// Token: 0x060076FE RID: 30462 RVA: 0x0036A084 File Offset: 0x00368284
		internal void RenderListContextInfo(TextWriter writer, SPView view, SPRenderListDataParameters parameters, SPRenderListDataOverrideParameters overrideParameters, bool writeListData, bool writeListSchema, bool writeListContentType, bool writeClientFormSchema, bool writeNavigation, bool writeViewMetadata, bool writePageConctextInfo, bool writeClientSideComponentManifest)
		{
			XsltListViewWebPart xsltListViewWebPart = null;
			writer.Write("{");
			SPList.WriteJSONKeyValuePair(writer, "wpq", "", false, false);
			SPList.WriteJSONKeyValuePair(writer, "Templates", "{}", true, false);
			writer.Write("\"ListData\":");
			XsltListViewWebPart xsltListViewWebPart2 = null;
			if (writeListData)
			{
				this.RenderListData(parameters.ViewXml, view, false, parameters, overrideParameters, writer, out xsltListViewWebPart2);
				if (xsltListViewWebPart == null)
				{
					xsltListViewWebPart = xsltListViewWebPart2;
				}
			}
			else
			{
				writer.Write("null");
			}
			if (xsltListViewWebPart == null)
			{
				xsltListViewWebPart = this.InstantiateViewWithProperty(view, this.ParentWeb, parameters.ViewXml, false, false, false);
			}
			xsltListViewWebPart.RenderDataFromDataSource = true;
			xsltListViewWebPart.PrepareAndPerformTransform();
			writer.Write(",");
			writer.Write("\"ListSchema\":");
			if (writeListSchema)
			{
				this.RenderListSchema(xsltListViewWebPart, view, writer);
			}
			else
			{
				writer.Write("null");
			}
			if (writeListContentType)
			{
				IList<SPContentType> list;
				if (!parameters.DeferredRender && SPKillSwitch.IsActivated(SPList.ContentTypeFetchFolderKillSwitch, "03/17/2017", "Fetch real folder for contenttype order"))
				{
					list = new List<SPContentType>(this.DefaultContentTypeOrder);
				}
				else if (!string.IsNullOrEmpty(SPContext.Current.RootFolderUrl))
				{
					list = new List<SPContentType>(this.ParentWeb.GetFolder(SPContext.Current.RootFolderPath).ContentTypeOrder);
				}
				else
				{
					list = new List<SPContentType>(this.RootFolder.ContentTypeOrder);
				}
				writer.Write(", \"ListContenTypes\": [");
				bool flag = true;
				bool flag2 = view != null && (view.Scope == SPViewScope.FilesOnly || view.Scope == SPViewScope.Recursive);
				foreach (SPContentType spcontentType in list)
				{
					if ((!spcontentType.Id.IsFolder || !flag2 || spcontentType.Id.IsChildOf(SPBuiltInContentTypeId.DocumentSet)) && !(spcontentType.Name == "_Hidden") && !spcontentType.Hidden && (!spcontentType.Id.IsChildOf(SitePagesFeatureReceiver.SitePageContentTypeId) || (SPContext.Current != null && SPContext.Current.SiteSubscription.IsSitePagesEnabledOnSiteSubscription())))
					{
						if (flag)
						{
							flag = false;
						}
						else
						{
							writer.Write(",");
						}
						string text = spcontentType.DocumentTemplateUrl;
						if (!this.ContentTypesEnabled)
						{
							SPDocumentLibrary spdocumentLibrary = this as SPDocumentLibrary;
							if (spdocumentLibrary != null && !string.IsNullOrEmpty(spdocumentLibrary.DocumentTemplateUrl))
							{
								text = spdocumentLibrary.DocumentTemplateUrl;
								if (!SPKillSwitch.IsActivated(SPList.s_guidNormalizeTemplateUrl, "03/05/2018", "Port template URL normalization behavior from SPToolBar.AddNewDocumentMenuItem") && !string.IsNullOrEmpty(text))
								{
									text = SPUrlUtility.CombineUrl(this.ParentWeb.Url, text);
								}
							}
						}
						string text2 = string.Empty;
						if (string.IsNullOrEmpty(text) && spcontentType.Id.IsChildOf(SPBuiltInContentTypeId.DocumentSet))
						{
							text2 = NewMenu.NewFormUrl(this, SPContext.Current) + "&ContentTypeId=" + spcontentType.Id.ToString();
						}
						string name = spcontentType.Name;
						string text3;
						if (string.IsNullOrEmpty(spcontentType.Description))
						{
							text3 = SPResource.GetString("ToolBarMenuBaseContentTypeDescription", new object[] { spcontentType.Name });
						}
						else
						{
							text3 = spcontentType.Description;
						}
						writer.Write("{");
						string text4;
						SPList.WriteJSONKeyValuePair(writer, "templateUrl", this.ComputeTemplateUrl(text, spcontentType.Id.ToString(), out text4), false, false);
						if (!SPKillSwitch.IsActivated(SPList.ReturnContentTypeIdKillSwitch, "1/10/2018", "Return contentTypeId"))
						{
							SPList.WriteJSONKeyValuePair(writer, "contentTypeId", spcontentType.Id.ToString(), false, false);
						}
						if (!string.IsNullOrEmpty(text4))
						{
							SPList.WriteJSONKeyValuePair(writer, "appMap", text4, false, false);
						}
						if (!string.IsNullOrEmpty(text2))
						{
							SPList.WriteJSONKeyValuePair(writer, "docSetUrl", text2, false, false);
						}
						if (!spcontentType.Id.IsFolder && this.BaseType == SPBaseType.DocumentLibrary)
						{
							if (!string.IsNullOrEmpty(text))
							{
								string text5;
								string text6;
								Microsoft.SharePoint.Utilities.SPUtility.GetIconAndControl(this.ParentWeb, text, "", IconSize.Size16, out text5, out text6, out text4);
								SPList.WriteJSONKeyValuePair(writer, "iconUrl", text5, false, false);
							}
						}
						else
						{
							string text7;
							if (spcontentType.Id.IsFolder)
							{
								if (spcontentType.Id.IsChildOf(SPBuiltInContentTypeId.DocumentSet))
								{
									text7 = "NewDocumentSet16.png";
								}
								else
								{
									SPList.WriteJSONKeyValuePair(writer, "cTypeId", spcontentType.Id.ToString(), false, false);
									text7 = "nfolder.gif";
								}
							}
							else
							{
								SPList.WriteJSONKeyValuePair(writer, "cTypeId", spcontentType.Id.ToString(), false, false);
								text7 = "newitem.gif";
							}
							SPList.WriteJSONKeyValuePair(writer, "iconUrl", text7, false, false);
						}
						SPList.WriteJSONKeyValuePair(writer, "displayName", name, false, false);
						if (!SPKillSwitch.IsActivated(SPList.RenderContentTypeRequiredFields, "11/12/2017", "Render ContentType Required Fields in RenderListDataAsStream"))
						{
							Tuple<string, string> tuple = this.GenerateContentRequiredFields(spcontentType);
							if (!string.IsNullOrEmpty(tuple.Item1))
							{
								SPList.WriteJSONKeyValuePair(writer, "requiredFields", tuple.Item1, false, false);
								SPList.WriteJSONKeyValuePair(writer, "requiredLookups", tuple.Item2, false, false);
							}
						}
						SPList.WriteJSONKeyValuePair(writer, "description", text3, false, true);
						writer.Write("}");
					}
				}
				writer.Write("]");
			}
			writer.Write(",");
			if (writeClientFormSchema)
			{
				this.RenderClientFormSchema(writer);
				writer.Write(",");
			}
			else
			{
				this.RenderEnableAttachments(writer, false, true);
			}
			if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.Spotlight) && (parameters.RenderOptions & SPRenderListDataOptions.Spotlight) == SPRenderListDataOptions.Spotlight)
			{
				this.RenderSpotlightInfo(writer, view, this.CurrentFolderId);
				writer.Write(",");
			}
			if (!SPKillSwitch.IsActivated(new Guid("7A847683-B35C-4600-9755-6C2F048D181E"), "01/05/2016", "VisualizationInfoFlag") && (parameters.RenderOptions & SPRenderListDataOptions.Visualization) == SPRenderListDataOptions.Visualization)
			{
				SPVisualization visualizationInfo = view.VisualizationInfo;
				if (visualizationInfo != null)
				{
					SPList.WriteJSONKeyValuePair(writer, "VisualizationInfo", visualizationInfo.ToString(), false, false);
				}
			}
			if (writeViewMetadata)
			{
				this.RenderViewMetadata(writer, view);
				writer.Write(",");
			}
			SPList.WriteJSONKeyValuePair(writer, "BaseViewID", xsltListViewWebPart.IsMapView ? "MapView" : xsltListViewWebPart.View.BaseViewID, false, false);
			SPList.WriteJSONKeyValuePair(writer, "ListTemplateType", xsltListViewWebPart.TemplateType, false, false);
			SPList.WriteJSONKeyValuePair(writer, "listBaseType", (long)this.BaseType);
			SPList.WriteJSONKeyValuePair(writer, "noGroupCollapse", !xsltListViewWebPart.GroupCollapse, false);
			SPList.WriteJSONKeyValuePair(writer, "InlineEdit", xsltListViewWebPart.InlineEdit, false);
			if (!string.IsNullOrEmpty(view.OverrideSelectCommand))
			{
				SPList.WriteJSONKeyValuePair(writer, "overrideSelectCommand", view.OverrideSelectCommand, false, false);
			}
			if (!string.IsNullOrEmpty(xsltListViewWebPart.CurrentFilterOperationsQString))
			{
				SPList.WriteJSONKeyValuePair(writer, "overrideFilterQstring", xsltListViewWebPart.CurrentFilterOperationsQString, false, false);
			}
			if (!string.IsNullOrEmpty(xsltListViewWebPart.OverrideScope))
			{
				SPList.WriteJSONKeyValuePair(writer, "overrideScope", xsltListViewWebPart.OverrideScope, false, false);
			}
			SPList.WriteJSONKeyValuePair(writer, "NavigateForFormsPages", this.NavigateForFormsPages, false);
			SPList.WriteJSONKeyValuePair(writer, "BasePermissions", xsltListViewWebPart.BasePermissionsForContextInfo, true, false);
			SPUser currentUser = xsltListViewWebPart.Web.CurrentUser;
			SPList.WriteJSONKeyValuePair(writer, "CurrentUserIsSiteAdmin", currentUser != null && currentUser.IsSiteAdmin, false);
			SPList.WriteJSONKeyValuePair(writer, "IsAppWeb", xsltListViewWebPart.Web.IsAppWeb, false);
			SPList.WriteJSONKeyValuePair(writer, "AllowGridMode", xsltListViewWebPart.AllowGridMode, false);
			if (!SPKillSwitch.IsActivated(SPList.s_guidReturnListContextEnabled, "7/18/2017", "return DisableGridEditing and IRMEnabled flag"))
			{
				if (this.DisableGridEditing)
				{
					SPList.WriteJSONKeyValuePair(writer, "DisableGridEditing", this.DisableGridEditing, false);
				}
				if (this.IrmEnabled)
				{
					SPList.WriteJSONKeyValuePair(writer, "IrmEnabled", this.IrmEnabled, false);
				}
			}
			SPList.WriteJSONKeyValuePair(writer, "inGridMode", xsltListViewWebPart.InGridMode, false);
			SPList.WriteJSONKeyValuePair(writer, "listTemplate", xsltListViewWebPart.TemplateType, false, false);
			SPList.WriteJSONKeyValuePair(writer, "listName", this.InternalName, false, false);
			SPList.WriteJSONKeyValuePair(writer, "rootFolder", xsltListViewWebPart.RootFolder, false, false);
			SPList.WriteJSONKeyValuePair(writer, "view", xsltListViewWebPart.ViewForContextInfo, false, false);
			SPList.WriteJSONKeyValuePair(writer, "viewTitle", xsltListViewWebPart.ViewTitleForContextInfo, false, false);
			SPList.WriteJSONKeyValuePair(writer, "listUrlDir", xsltListViewWebPart.ListUrlDirForContextInfo, false, false);
			SPList.WriteJSONKeyValuePair(writer, "HttpPath", xsltListViewWebPart.HttpPathForContextInfo, false, false);
			SPList.WriteJSONKeyValuePair(writer, "HttpRoot", xsltListViewWebPart.HttpRootForContextInfo, false, false);
			if (SPContext.Current != null && SPContext.Current.HasRemoteContext)
			{
				SPList.WriteJSONKeyValuePair(writer, "RealHttpRoot", xsltListViewWebPart.m_realWeb.Url, false, false);
			}
			bool flag3 = SPContext.Current != null && SPContext.Current.Site != null && Microsoft.SharePoint.Utilities.SPUtility.IsNoScriptEnabled(SPContext.Current.Site);
			SPList.WriteJSONKeyValuePair(writer, "NoScriptEnabled", flag3, false);
			SPList.WriteJSONKeyValuePair(writer, "imagesPath", xsltListViewWebPart.ImagesPathForContextInfo, false, false);
			if (string.IsNullOrEmpty(xsltListViewWebPart.Web.PortalUrl))
			{
				SPList.WriteJSONKeyValuePair(writer, "PortalUrl");
			}
			else
			{
				SPList.WriteJSONKeyValuePair(writer, "PortalUrl", xsltListViewWebPart.Web.Site.PortalUrl, false, false);
			}
			SPList.WriteJSONKeyValuePair(writer, "SendToLocationName", this.SendToLocationName, false, false);
			SPList.WriteJSONKeyValuePair(writer, "SendToLocationUrl", this.SendToLocationUrl, false, false);
			SPList.WriteJSONKeyValuePair(writer, "RecycleBinEnabled", xsltListViewWebPart.Web.Site.WebApplication.RecycleBinEnabled ? 1L : 0L);
			SPList.WriteJSONKeyValuePair(writer, "OfficialFileName", xsltListViewWebPart.Web.Site.WebApplication.OfficialFileName, false, false);
			SPList.WriteJSONKeyValuePair(writer, "OfficialFileNames", xsltListViewWebPart.OfficialFileNames, false, false);
			SPList.WriteJSONKeyValuePair(writer, "WriteSecurity", this.WriteSecurity.ToString(CultureInfo.InvariantCulture), false, false);
			SPList.WriteJSONKeyValuePair(writer, "SiteTitle", xsltListViewWebPart.Web.Title, false, false);
			SPList.WriteJSONKeyValuePair(writer, "ListTitle", this.Title, false, false);
			SPList.WriteJSONKeyValuePair(writer, "displayFormUrl", xsltListViewWebPart.FormUrls.DisplayFormUrl, false, false);
			SPList.WriteJSONKeyValuePair(writer, "newFormUrl", xsltListViewWebPart.FormUrls.NewFormUrl_Encoded, false, false);
			SPList.WriteJSONKeyValuePair(writer, "editFormUrl", xsltListViewWebPart.FormUrls.EditFormUrl, false, false);
			if (!SPKillSwitch.IsActivated(SPList.s_guidMetadataNavFeatureEnabled, "4/18/2017", "MetadataNavFeatureEnabled in RenderListDataAsStream") && SPContext.Current != null && SPContext.Current.Web != null && SPContext.Current.Web.Features[SPList.s_guidMetadataNavFeatureGuid] != null)
			{
				SPList.WriteJSONKeyValuePair(writer, "metadataNavFeatureEnabled", true, false);
			}
			SPList.WriteJSONKeyValuePair(writer, "ctxId", (long)xsltListViewWebPart.ViewCounter);
			SPList.WriteJSONKeyValuePair(writer, "isXslView", true, false);
			SPList.WriteJSONKeyValuePair(writer, "IsClientRendering", true, false);
			if (currentUser != null)
			{
				SPList.WriteJSONKeyValuePair(writer, "CurrentUserId", (long)currentUser.ID);
			}
			else
			{
				SPList.WriteJSONKeyValuePair(writer, "CurrentUserId");
			}
			SPList.WriteJSONKeyValuePair(writer, "isModerated", this.EnableModeration, false);
			SPList.WriteJSONKeyValuePair(writer, "isForceCheckout", this.ForceCheckout, false);
			SPList.WriteJSONKeyValuePair(writer, "EnableMinorVersions", this.EnableMinorVersions, false);
			SPList.WriteJSONKeyValuePair(writer, "verEnabled", this.EnableVersioning, false);
			SPList.WriteJSONKeyValuePair(writer, "recursiveView", (xsltListViewWebPart.View.Flags & 4096U) != 0U, false);
			SPList.WriteJSONKeyValuePair(writer, "WorkflowsAssociated", this.WorkflowsAssociated, false);
			Guid defaultContentApprovalWorkflowId = this.DefaultContentApprovalWorkflowId;
			if (defaultContentApprovalWorkflowId != Guid.Empty)
			{
				SPList.WriteJSONKeyValuePair(writer, "DefaultContentApprovalWorkflowId", defaultContentApprovalWorkflowId.ToString(), false, false);
			}
			if (this.HasExternalDataSource)
			{
				SPList.WriteJSONKeyValuePair(writer, "ExternalDataList", true, false);
				SPListDataSource dataSource = this.DataSource;
				if (dataSource != null)
				{
					SPList.WriteJSONKeyValuePair(writer, "EntityName", dataSource.GetProperty("Entity"), false, false);
					SPList.WriteJSONKeyValuePair(writer, "EntityNamespace", dataSource.GetProperty("EntityNamespace"), false, false);
					SPList.WriteJSONKeyValuePair(writer, "SpecificFinderName", dataSource.GetProperty("SpecificFinder"), false, false);
					SPList.WriteJSONKeyValuePair(writer, "LobSystemInstanceName", dataSource.GetProperty("LobSystemInstance"), false, false);
				}
			}
			SPList.WriteJSONKeyValuePair(writer, "ContentTypesEnabled", this.ContentTypesEnabled, false);
			if (this.HasRelatedCascadeLists == true)
			{
				SPList.WriteJSONKeyValuePair(writer, "HasRelatedCascadeLists", 1L);
			}
			SPList.WriteJSONKeyValuePair(writer, "DocumentLibraryCalloutOfficeWebAppPreviewersDisabled", xsltListViewWebPart.Web.DocumentLibraryCalloutOfficeWebAppPreviewersDisabled, false);
			SPList.WriteJSONKeyValuePair(writer, "RegionalSettingsTimeZoneBias", (long)xsltListViewWebPart.RegionalSettingsTimeZoneBias);
			SPList.WriteJSONKeyValuePair(writer, "NewWOPIDocumentEnabled", xsltListViewWebPart.NewWOPIDocumentEnabled, false);
			if (xsltListViewWebPart.NewWOPIDocumentEnabled && !string.IsNullOrEmpty(xsltListViewWebPart.NewWOPIDocumentUrl))
			{
				SPList.WriteJSONKeyValuePair(writer, "NewWOPIDocumentUrl", xsltListViewWebPart.NewWOPIDocumentUrl, false, false);
			}
			if (!SPKillSwitch.IsActivated(SPList.s_guidVisioEditLicenseCheck, "08/10/2017", "KillSwitchVisioEditLicense") && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.VisioEditLicenseCheck))
			{
				SPList.WriteJSONKeyValuePair(writer, "NewWOPIDocumentTypes", (long)xsltListViewWebPart.NewWOPIDocumentTypes);
			}
			if (!SPKillSwitch.IsActivated(SPList.s_guidMsFormCanBeEnabled, "6/21/2017", "MsFormsCanBeEnabled in RenderListDataAsStream"))
			{
				SPList.WriteJSONKeyValuePair(writer, "canUserCreateMicrosoftForm", this.ParentWeb.MsFormsCanBeEnabled, false);
			}
			SPList.WriteJSONKeyValuePair(writer, "AllowCreateFolder", this.EnableFolderCreation, false);
			SPList.WriteJSONKeyValuePair(writer, "CanShareLinkForNewDocument", xsltListViewWebPart.CanShareLinkForNewDocument, false);
			if (!SPKillSwitch.IsActivated(SPList.s_guidVisioEditLicenseCheck, "08/10/2017", "KillSwitchVisioEditLicense") && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.VisioEditLicenseCheck))
			{
				if (!SPKillSwitch.IsActivated(SPList.s_guidEnforceVisioEditLicenseCheck, "12/28/2017", "KillSwitchEnforceVisioEditLicense") && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.EnforceVisioEditLicenseCheck))
				{
					SPList.WriteJSONKeyValuePair(writer, "VisioDrawingCreationEnabled", this.ParentWeb.Site.WebApplication.IsUserLicensedForEntity("VisioOnlineEdit"), false);
				}
				else
				{
					SPList.WriteJSONKeyValuePair(writer, "VisioDrawingCreationEnabled", this.ParentWeb.Site.WebApplication.IsUserLicensedForEntity("VisioOnlineEdit") || this.ParentWeb.SiteSubscriptionSettingsCache.PreviewFeaturesEnabled || VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.VisioDrawingCreation), false);
				}
			}
			else if (!SPKillSwitch.IsActivated(SPList.KillSwitchVisioEditFakeLicense, "06/18/2017", "KillSwitchVisioEditFakeLicense"))
			{
				SPList.WriteJSONKeyValuePair(writer, "VisioDrawingCreationEnabled", this.ParentWeb.SiteSubscriptionSettingsCache.PreviewFeaturesEnabled || VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.VisioDrawingCreation), false);
			}
			SPList.WriteJSONKeyValuePair(writer, "SiteTemplateId", (long)xsltListViewWebPart.Web.WebTemplateId);
			SPList.WriteJSONKeyValuePair(writer, "TenantTagPolicyEnabled", this.ParentWeb.TenantTagPolicyEnabled, false);
			SPList.WriteJSONKeyValuePair(writer, "WebExcludeFromOfflineClient", this.ParentWeb.ExcludeFromOfflineClient, false);
			SPList.WriteJSONKeyValuePair(writer, "ExcludeFromOfflineClient", this.EffectiveExcludeFromOfflineClient, true);
			if (writeNavigation)
			{
				writer.Write(",");
				writer.Write("\"Navigation\":");
				int num = (SPKillSwitch.IsActivated(SPList.s_guidSupportQuickLaunchL3, "04/18/2018", "Support 3rd level of quick launch links in modern") ? 2 : 3);
				this.ParentWeb.RenderNavigation(1025, num, writer);
			}
			if ((parameters.RenderOptions & SPRenderListDataOptions.ParentInfo) == SPRenderListDataOptions.ParentInfo)
			{
				this.RenderParentFolderInfo(xsltListViewWebPart.RootFolderPath, writer);
			}
			if (!SPKillSwitch.IsActivated(SPList.PageContextInfoInRenderListDataAsStream, "11/02/2016", "Page Context Info in RenderListDataAsStream") && writePageConctextInfo && SPContext.Current != null)
			{
				writer.Write(",");
				SPContext.Current.UpdateContextFromTarget(this);
				if (SPContext.Current.ViewContext != null)
				{
					SPContext.Current.ViewContext.ViewId = this.LightweightViews.DefaultView.ID;
				}
				if (!SPKillSwitch.IsActivated(SPList.NewExperienceInfoInRenderListDataAsStream, "11/05/2016", "New Experience Info in RenderListDataAsStream"))
				{
					XsltListViewWebPart xsltListViewWebPart3 = null;
					bool flag4 = WebPartPage.CheckShouldClientRenderBasedOnWeb(this.ParentWeb) ?? WebPartPage.CheckShouldClientRenderOnList(this, out xsltListViewWebPart3);
					SPList.WriteJSONKeyValuePair(writer, "NewExperienceRendering", flag4, false);
					if (flag4)
					{
						this.writeSPFrameworkInfo(writer, xsltListViewWebPart3);
					}
				}
				StringBuilder stringBuilder = new StringBuilder(2048);
				SPPageContextInfo.GetPageContextInfoJson(stringBuilder, false, true, -1);
				SPList.WriteJSONKeyValuePair(writer, "PageContextInfo", stringBuilder.ToString(), false, true);
			}
			writer.Write("}");
		}

		// Token: 0x060076FF RID: 30463 RVA: 0x0036B090 File Offset: 0x00369290
		private void writeSPFrameworkInfo(TextWriter writer, XsltListViewWebPart xlvwp)
		{
			if (!SPKillSwitch.IsActivated(SPList.IncludeSPFPageContextAndAssemblyUrl, "11/16/2017", "Include client-side pageContenxt and assembly url for inpace navigation to work for a page that has client-side extensions"))
			{
				bool flag = false;
				try
				{
					Guid[] array = null;
					flag = WebPartPage.CheckShouldLoadSPFramework(this.ParentWeb, this, xlvwp, out array);
					if (flag && array != null && array.Length > 0)
					{
						IClientSideComponentManifestReader clientSideComponentManifestReader;
						if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SppplatClientSideFrameworkRacerEnabled))
						{
							clientSideComponentManifestReader = RacerUtility.Instantiate<IClientSideComponentManifestReader>("SPClientSideComponentManifestReader", "splist.RenderListContextInfo");
						}
						else
						{
							clientSideComponentManifestReader = new SPClientSideComponentManifestReader();
						}
						if (clientSideComponentManifestReader == null)
						{
							throw new SPException("Fail to initialize SPClientSideComponentManifestReader.");
						}
						SPClientSideDevCookie spclientSideDevCookie = new SPClientSideDevCookie();
						SPClientSideComponentQueryResult clientSideComponentQueryResult = clientSideComponentManifestReader.GetClientSideComponentQueryResult(SPWellKnownComponentIds.ListViewHostApplicationId, spclientSideDevCookie);
						if (clientSideComponentQueryResult == null || clientSideComponentQueryResult.ManifestObject == null)
						{
							throw new SPException("Fail to obtain manifest for listVewHostApplication.");
						}
						SPClientSideApplicationManifest spclientSideApplicationManifest = clientSideComponentQueryResult.ManifestObject as SPClientSideApplicationManifest;
						if (spclientSideApplicationManifest == null)
						{
							throw new SPException("Fail to case application manifest as SPClientSideApplicationManifest.");
						}
						SPClientSideComponentQueryResultCollection clientSideComponentQueryResultCollection = clientSideComponentManifestReader.GetClientSideComponentQueryResultCollection(array, SPContext.Current.Web, spclientSideDevCookie);
						if (clientSideComponentQueryResultCollection == null || clientSideComponentQueryResultCollection.Items.Count<SPClientSideComponentQueryResult>() <= 0)
						{
							SPList.WriteJSONKeyValuePair(writer, "ShouldLoadSPFramework", false, false);
						}
						else
						{
							IClientSideAssemblyUrlGenerator clientSideAssemblyUrlGenerator;
							if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SppplatClientSideFrameworkRacerEnabled))
							{
								clientSideAssemblyUrlGenerator = RacerUtility.Instantiate<IClientSideAssemblyUrlGenerator>("SPClientSideAssemblyUrlGenerator", "splist.RenderListContextInfo");
							}
							else
							{
								clientSideAssemblyUrlGenerator = new SPClientSideAssemblyUrlGenerator();
							}
							if (clientSideAssemblyUrlGenerator == null)
							{
								throw new SPException("Fail to initialize SPClientSideAssemblyUrlGenerator.");
							}
							IClientSidePageContextGenerator clientSidePageContextGenerator;
							if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SppplatClientSideFrameworkRacerEnabled))
							{
								clientSidePageContextGenerator = RacerUtility.Instantiate<IClientSidePageContextGenerator>("SPClientSidePageContextGenerator", "splist.RenderListContextInfo");
							}
							else
							{
								clientSidePageContextGenerator = new SPClientSidePageContextGenerator();
							}
							if (clientSidePageContextGenerator == null)
							{
								throw new SPException("Fail to initialize SPClientSidePageContextGenerator.");
							}
							string assemblyUrl = clientSideAssemblyUrlGenerator.GetAssemblyUrl(spclientSideApplicationManifest, CultureInfo.CurrentCulture, false);
							string text = clientSidePageContextGenerator.GeneratePageContextJson(spclientSideApplicationManifest, clientSideComponentQueryResultCollection, false, null, null, false, null);
							if (string.IsNullOrWhiteSpace(assemblyUrl))
							{
								throw new SPException("Empty assembly Url.");
							}
							if (string.IsNullOrWhiteSpace(text))
							{
								throw new SPException("Empty SPFramework page context json.");
							}
							SPList.WriteJSONKeyValuePair(writer, "ShouldLoadSPFramework", flag, false);
							writer.Write("\"SPFrameworkClientInfo\": {");
							SPList.WriteJSONKeyValuePair(writer, "AssemblyUrl", assemblyUrl, false, false);
							SPList.WriteJSONKeyValuePair(writer, "PageContextJson", text, false, true);
							writer.Write("}");
							writer.Write(",");
						}
					}
					return;
				}
				catch (Exception ex)
				{
					SPUserEngagement.WriteLog("SPFrameworkInfoInListContextError", null);
					ULS.SendTraceTag(33568396U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPList.RenderListContextInfo, error output SPFramework client info, exception: {0}", new object[] { ex });
					SPList.WriteJSONKeyValuePair(writer, "ShouldLoadSPFramework", flag, false);
					SPUserEngagement.WriteLog("ShouldLoadSPFramework_" + (flag ? "TRUE" : "FALSE"), null);
					return;
				}
			}
			bool flag2 = WebPartPage.CheckShouldLoadSPFramework(this.ParentWeb, this, xlvwp);
			SPList.WriteJSONKeyValuePair(writer, "ShouldLoadSPFramework", flag2, false);
			SPUserEngagement.WriteLog("ShouldLoadSPFramework_" + (flag2 ? "TRUE" : "FALSE"), null);
		}

		// Token: 0x06007700 RID: 30464 RVA: 0x0036B35C File Offset: 0x0036955C
		internal static void SetViewFlags(SPView view, HttpContext Context)
		{
			view.IsGroupRender = SPRequestParameterUtility.QueryStringEquals(Context.Request, "IsGroupRender", "TRUE", StringComparison.Ordinal);
			bool flag = SPRequestParameterUtility.QueryStringEquals(Context.Request, "HasOverrideSelectCommand", "TRUE", StringComparison.Ordinal);
			string value = SPRequestParameterUtility.GetValue<string>(Context.Request, "OverrideSelectCommand", SPRequestParameterSource.Form);
			if (flag && !string.IsNullOrEmpty(value))
			{
				view.OverrideSelectCommand = value;
			}
			string value2 = SPRequestParameterUtility.GetValue<string>(Context.Request, "OverrideScope");
			if (!string.IsNullOrEmpty(value2))
			{
				SPViewScope spviewScope = SPView.ConvertStringToViewScope(value2);
				view.Scope = spviewScope;
			}
		}

		// Token: 0x06007701 RID: 30465 RVA: 0x0036B3E8 File Offset: 0x003695E8
		internal static NameValueCollection ConvertToNameValueCollection(object o)
		{
			NameValueCollection nameValueCollection = new NameValueCollection();
			PropertyDescriptorCollection properties = global::System.ComponentModel.TypeDescriptor.GetProperties(o);
			foreach (object obj in properties)
			{
				PropertyDescriptor propertyDescriptor = (PropertyDescriptor)obj;
				string name = propertyDescriptor.Name;
				string text = (string)propertyDescriptor.GetValue(o);
				if (text != null)
				{
					nameValueCollection[name] = text;
				}
			}
			return nameValueCollection;
		}

		// Token: 0x06007702 RID: 30466 RVA: 0x0036B46C File Offset: 0x0036966C
		[ClientCallableMethod(IsBeta = true, OperationType = OperationType.Read)]
		[PoundPercentUnsafe(ID = "b80f5334-1a82-4923-85d8-aff336b18208", AlternateNotImplemented = true)]
		internal static Stream GetListDataAsStream(string listFullUrl, [ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPRenderListDataParameters parameters, [ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.Path)] SPRenderListDataOverrideParameters overrideParameters)
		{
			DateTime utcNow = DateTime.UtcNow;
			Stream stream;
			try
			{
				ULS.SendTraceTag(18105561U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPList.GetListDataAsStream: Getting list data for: {0}", new object[] { listFullUrl });
				SPRemoteWeb spremoteWeb = new SPRemoteWeb(listFullUrl);
				string serverRelUrlFromFullUrl = SPUtilityInternal.GetServerRelUrlFromFullUrl(listFullUrl);
				SPList splist;
				if (SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(SPList.s_guidUseDecodedUrAttachments, "2/10/2017", "Use DecodedURL for GetListDataAsStream url"))
				{
					splist = spremoteWeb.SPWeb.GetList(SPResourcePath.FromDecodedUrl(serverRelUrlFromFullUrl));
				}
				else
				{
					splist = spremoteWeb.SPWeb.GetList(serverRelUrlFromFullUrl);
				}
				stream = splist.RenderListDataAsStream(parameters, overrideParameters);
			}
			catch (Exception ex)
			{
				string text = string.Format("SPList.GetListDataAsStream: Unhandled exception: {0}", ex);
				ULS.SendTraceTag(18105562U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, text);
				throw;
			}
			return stream;
		}

		// Token: 0x170022D1 RID: 8913
		// (get) Token: 0x06007703 RID: 30467 RVA: 0x0036B52C File Offset: 0x0036972C
		// (set) Token: 0x06007704 RID: 30468 RVA: 0x0036B534 File Offset: 0x00369734
		internal SPView RenderView { get; set; }

		// Token: 0x06007705 RID: 30469 RVA: 0x0036B540 File Offset: 0x00369740
		private static void SetQueryProperty(Dictionary<string, object> properties, string viewXml, string tagName, string propertyName)
		{
			int num = viewXml.IndexOf("<" + tagName, StringComparison.OrdinalIgnoreCase);
			if (num >= 0)
			{
				int num2 = viewXml.IndexOf("</" + tagName, StringComparison.OrdinalIgnoreCase);
				if (num2 > num)
				{
					properties.Add(propertyName, viewXml.Substring(num, num2 - num));
				}
			}
		}

		// Token: 0x06007706 RID: 30470 RVA: 0x0036B58C File Offset: 0x0036978C
		[ClientCallable]
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		internal Stream RenderListDataAsStream([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPRenderListDataParameters parameters, [ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.Path)] SPRenderListDataOverrideParameters overrideParameters)
		{
			bool allowUnsafeUpdates = this.ParentWeb.AllowUnsafeUpdates;
			Stream stream2;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("RenderListDataAsStream", TaggingUtilities.ReserveTag(20575622U), TaggingUtilities.ReserveTag(20575623U), TaggingUtilities.ReserveTag(20575624U), SPLogType.Engagement, null))
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.Add("ItemCount", this.ItemCount);
				dictionary.Add("ListTemplate", this.BaseTemplate.ToString());
				dictionary.Add("ListBaseTemplate", (int)this.BaseTemplate);
				dictionary.Add("WebTemplateId", this.ParentWeb.WebTemplateId.ToString());
				try
				{
					this.ParentWeb.AllowUnsafeUpdates = true;
					Stream stream = this.RenderListDataAsStreamInternal(parameters, overrideParameters, null);
					spreliabilityMonitor.Success(dictionary);
					stream2 = stream;
				}
				catch (SPQueryThrottledException ex)
				{
					if (!SPKillSwitch.IsActivated(SPList.s_guidLogThrottleInfo, "03/20/2017", "Log Throttle Info"))
					{
						HttpResponse response = HttpContext.Current.Response;
						if (!string.IsNullOrEmpty(response.Headers["SPGroupThrottle"]))
						{
							spreliabilityMonitor.ExpectedFailure(0U, ex, dictionary);
							throw;
						}
						if (!string.IsNullOrEmpty(overrideParameters.SortField))
						{
							dictionary.Add("RunTimeSort", overrideParameters.SortField + " " + overrideParameters.SortDir);
						}
						if (!string.IsNullOrEmpty(overrideParameters.FilterField))
						{
							dictionary.Add("RunTimeFilter", overrideParameters.FilterField + " " + overrideParameters.FilterData);
						}
						else if (!string.IsNullOrEmpty(parameters.ViewXml))
						{
							SPList.SetQueryProperty(dictionary, parameters.ViewXml, "Where>", "RunTimeFilter");
						}
						if (!string.IsNullOrEmpty(parameters.OverrideViewXml))
						{
							SPList.SetQueryProperty(dictionary, parameters.OverrideViewXml, "GroupBy ", "RunTimeGroup");
						}
						if (this.RenderView != null && this.RenderView.ListViewXml != parameters.ViewXml)
						{
							SPList.SetQueryProperty(dictionary, this.RenderView.ListViewXml, "OrderBy> ", "StaticSort");
							SPList.SetQueryProperty(dictionary, this.RenderView.ListViewXml, "Where> ", "StaticFilter");
							SPList.SetQueryProperty(dictionary, this.RenderView.ListViewXml, "GroupBy ", "StaticGroup");
						}
						if (SPAppRequestContext.Current != null)
						{
							SPAppPrincipal appPrincipal = SPAppRequestContext.Current.GetAppPrincipal(SPServiceContext.Current);
							if (appPrincipal != null)
							{
								dictionary.Add("AppId", SPWOPIHostUtility.GetAppPrincipalFromAppId(appPrincipal.NameIdentifier));
							}
						}
					}
					ULS.SendTraceTag(25778247U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "RenderListDataAsStream query hit throttling error '{0}' with error: {1}.", new object[] { dictionary, ex.Message });
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22152659U), ex, dictionary);
					throw;
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(25778248U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "RenderListDataAsStream query hit error: {0}.", new object[] { ex2.Message });
					spreliabilityMonitor.UnexpectedFailure(ex2, dictionary);
					throw;
				}
				finally
				{
					this.ParentWeb.AllowUnsafeUpdates = allowUnsafeUpdates;
				}
			}
			return stream2;
		}

		// Token: 0x06007707 RID: 30471 RVA: 0x0036B8F0 File Offset: 0x00369AF0
		private void ReplaceGroupByNodeWitOrderBy(XmlNode queryNode)
		{
			if (SPKillSwitch.IsActivated(SPList.s_guidSupportReplaceGroup, "1/30/2017", "SPListRenderSeparartion"))
			{
				return;
			}
			if (queryNode == null)
			{
				return;
			}
			XmlNode xmlNode = queryNode.SelectSingleNode("GroupBy");
			if (xmlNode == null)
			{
				return;
			}
			XmlNode firstChild = xmlNode.FirstChild;
			if (firstChild != null)
			{
				XmlNode xmlNode2 = queryNode.SelectSingleNode("OrderBy");
				if (xmlNode2 == null)
				{
					xmlNode2 = xmlNode.OwnerDocument.CreateElement("OrderBy");
					xmlNode2 = queryNode.AppendChild(xmlNode2);
				}
				XmlAttribute xmlAttribute = xmlNode.OwnerDocument.CreateAttribute("Override");
				xmlAttribute.Value = "TRUE";
				xmlNode2.Attributes.SetNamedItem(xmlAttribute);
				xmlAttribute = xmlNode.OwnerDocument.CreateAttribute("UseIndexForOrderBy");
				xmlAttribute.Value = "TRUE";
				xmlNode2.Attributes.SetNamedItem(xmlAttribute);
				XmlAttribute xmlAttribute2 = firstChild.Attributes["Name"];
				bool flag = false;
				if (xmlAttribute2 != null)
				{
					this.m_groupName = xmlAttribute2.Value;
					XmlNode xmlNode3 = xmlNode2.SelectSingleNode("FieldRef[@Name='" + this.m_groupName + "']");
					if (xmlNode3 != null)
					{
						flag = true;
					}
				}
				if (!flag)
				{
					xmlNode2.RemoveAll();
					xmlNode2.AppendChild(firstChild);
				}
			}
			queryNode.RemoveChild(xmlNode);
			if (!SPKillSwitch.IsActivated(SPList.s_guidRemoveAggregateNode, "02/15/2018", "SPListRenderRemoveAggregateNode"))
			{
				XmlNode xmlNode4 = queryNode.SelectSingleNode("Aggregations");
				if (xmlNode4 != null)
				{
					queryNode.RemoveChild(xmlNode4);
				}
			}
		}

		// Token: 0x06007708 RID: 30472 RVA: 0x0036BA44 File Offset: 0x00369C44
		internal void MergeOverrideViewXml(SPView view, SPRenderListDataParameters parameters, SPRenderListDataOverrideParameters overrideParameters)
		{
			if (view == null || (string.IsNullOrEmpty(parameters.OverrideViewXml) && !parameters.FirstGroupOnly && !parameters.ExpandGroups && !parameters.ReplaceGroup))
			{
				return;
			}
			if (!VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SPListNext))
			{
				return;
			}
			if (!string.IsNullOrEmpty(parameters.OverrideViewXml))
			{
				try
				{
					string outerXmlFromOuterXml = SPView.GetOuterXmlFromOuterXml("GroupBy", parameters.OverrideViewXml);
					if (!string.IsNullOrEmpty(outerXmlFromOuterXml))
					{
						view.GroupBy = outerXmlFromOuterXml;
					}
					if (!SPKillSwitch.IsActivated(SPList.s_guidSupportWhereInOverrideViewXml, "5/8/2017", "SupportWhereInOverrideViewXml"))
					{
						string outerXmlFromOuterXml2 = SPView.GetOuterXmlFromOuterXml("Where", parameters.OverrideViewXml);
						if (!string.IsNullOrEmpty(outerXmlFromOuterXml2))
						{
							XmlDocument xmlDocument = new XmlDocument();
							using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(outerXmlFromOuterXml2)))
							{
								xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
								xmlDocument.Load(xmlTextReader);
							}
							XmlNode xmlNode = xmlDocument.SelectSingleNode("Where");
							if (xmlNode != null && xmlNode.FirstChild != null)
							{
								XmlNode xmlNode2 = view.GetNodeFromXmlDom("Query");
								if (xmlNode2 == null)
								{
									xmlNode2 = xmlDocument.CreateElement("Query");
								}
								else
								{
									xmlNode2 = xmlDocument.ImportNode(xmlNode2, true);
								}
								XmlNode xmlNode3 = xmlNode2.SelectSingleNode("Where");
								if (xmlNode3 == null || string.IsNullOrEmpty(xmlNode3.InnerXml))
								{
									xmlNode2.AppendChild(xmlNode);
								}
								else
								{
									XmlNode xmlNode4 = xmlDocument.CreateElement("And");
									xmlNode4.InnerXml = xmlNode3.InnerXml + xmlNode.InnerXml;
									xmlNode3.InnerXml = xmlNode4.OuterXml;
								}
								view.Query = xmlNode2.InnerXml;
							}
						}
					}
					goto IL_0294;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(22889686U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Could not merge overrideViewXml '{0}' with error: {1}.", new object[] { parameters.OverrideViewXml, ex.Message });
					goto IL_0294;
				}
			}
			if (parameters.FirstGroupOnly || parameters.ExpandGroups)
			{
				XmlNode nodeFromXmlDom = view.GetNodeFromXmlDom("Query");
				if (nodeFromXmlDom != null)
				{
					XmlNode xmlNode5 = nodeFromXmlDom.SelectSingleNode("GroupBy");
					if (xmlNode5 != null)
					{
						if (parameters.ExpandGroups && string.IsNullOrEmpty(overrideParameters.DrillDown) && string.IsNullOrEmpty(overrideParameters.GroupString) && overrideParameters.IsGroupRender != "TRUE")
						{
							XmlAttribute xmlAttribute = xmlNode5.Attributes["Collapse"];
							if (xmlAttribute != null)
							{
								xmlAttribute.Value = "FALSE";
							}
						}
						if (parameters.FirstGroupOnly)
						{
							XmlNode firstChild = xmlNode5.FirstChild;
							if (firstChild != null)
							{
								XmlNode nextSibling;
								for (XmlNode xmlNode6 = firstChild.NextSibling; xmlNode6 != null; xmlNode6 = nextSibling)
								{
									nextSibling = xmlNode6.NextSibling;
									xmlNode5.RemoveChild(xmlNode6);
								}
							}
						}
					}
				}
			}
			IL_0294:
			if (parameters.ReplaceGroup)
			{
				this.ReplaceGroupByNodeWitOrderBy(view.GetNodeFromXmlDom("Query"));
			}
		}

		// Token: 0x06007709 RID: 30473 RVA: 0x0036BD34 File Offset: 0x00369F34
		internal Stream RenderListDataAsStreamInternal(SPRenderListDataParameters parameters, SPRenderListDataOverrideParameters overrideParameters, TextWriter textWriter = null)
		{
			ULS.SendTraceTag(19738636U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "SPListRender: RenderListDataAsStream");
			if (parameters == null)
			{
				parameters = new SPRenderListDataParameters();
			}
			if (this.CanRenderNewExperience)
			{
				parameters.RenderOptions |= SPRenderListDataOptions.DisableAutoHyperlink;
			}
			if (parameters.ShowStubFiles)
			{
				this.ShowStubFiles = true;
			}
			ULS.SendTraceTag(19738637U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "SPListRender:    Serializing with component manager");
			SPList.IRenderList renderList = CompMgrRoot.CreateInstance("Microsoft.SharePoint.List.RenderList") as SPList.IRenderList;
			if (renderList == null)
			{
				ULS.SendTraceTag(19738638U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "SPListRender:    Component Manager returned null, fallback to old code path");
				return this.RenderListDataAsStreamWorker(parameters, overrideParameters, textWriter);
			}
			renderList.SetList(this);
			return renderList.RenderListDataAsStream(parameters, overrideParameters, textWriter);
		}

		// Token: 0x0600770A RID: 30474 RVA: 0x0036BDE4 File Offset: 0x00369FE4
		internal Stream RenderListDataAsStreamWorker(SPRenderListDataParameters parameters, SPRenderListDataOverrideParameters overrideParameters, TextWriter textWriter)
		{
			if (parameters == null && overrideParameters == null)
			{
				throw Microsoft.SharePoint.Utilities.SPUtility.GetStandardArgumentNullException("parameters");
			}
			if (parameters == null)
			{
				parameters = new SPRenderListDataParameters();
			}
			SPView spview = null;
			string text = parameters.ViewXml;
			this.RequireFileRef = this.CanRenderNewExperience;
			this.ViewId = overrideParameters.ViewId;
			if (HttpContext.Current != null && overrideParameters != null)
			{
				SPRequest request = this.ParentWeb.Request;
				string url = this.ParentWeb.Url;
				NameValueCollection nameValueCollection = SPList.ConvertToNameValueCollection(overrideParameters);
				string[] allKeys = nameValueCollection.AllKeys;
				for (int i = 0; i < allKeys.Length; i++)
				{
					if (!string.IsNullOrEmpty(allKeys[i]))
					{
						string[] values = nameValueCollection.GetValues(allKeys[i]);
						request.SetVar(url, allKeys[i], values[0]);
						if (allKeys[i] == "View" && !string.IsNullOrEmpty(values[0]))
						{
							if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SPListNext) && this.LightweightViews.Count > 0)
							{
								spview = this.LightweightViews[new Guid(values[0])];
								spview.EnsureFullBlownXmlDocument();
							}
							else
							{
								spview = this.Views[new Guid(values[0])];
							}
							SPList.SetViewFlags(spview, HttpContext.Current);
							text = spview.ListViewXml;
						}
						else if (allKeys[i] == "Cmd" && values[0] == "EcbView")
						{
							parameters.RenderOptions = SPRenderListDataOptions.MenuView;
						}
					}
				}
			}
			if (string.IsNullOrWhiteSpace(text) && SPContext.Current != null && SPContext.Current.HasRemoteContext)
			{
				spview = SPContext.Current.GetRemoteContext().ViewContext.View;
				if (spview != null)
				{
					text = spview.ListViewXml;
				}
			}
			else if (spview == null && string.IsNullOrEmpty(text))
			{
				if (SPContext.Current != null && SPContext.Current.ViewContext != null && SPContext.Current.ViewContext.View != null)
				{
					spview = SPContext.Current.ViewContext.View;
				}
				else
				{
					spview = this.LightweightViews.DefaultView;
				}
				spview.EnsureFullBlownXmlDocument();
			}
			if (spview != null)
			{
				this.MergeOverrideViewXml(spview, parameters, overrideParameters);
				text = spview.ListViewXml;
			}
			if (parameters.RenderOptions == SPRenderListDataOptions.None || parameters.RenderOptions == SPRenderListDataOptions.EnableMediaTAUrls)
			{
				parameters.RenderOptions |= SPRenderListDataOptions.ListData;
			}
			bool flag = (parameters.RenderOptions & SPRenderListDataOptions.ContextInfo) == SPRenderListDataOptions.ContextInfo;
			bool flag2 = (parameters.RenderOptions & SPRenderListDataOptions.PageContextInfo) == SPRenderListDataOptions.PageContextInfo;
			bool flag3 = (parameters.RenderOptions & SPRenderListDataOptions.ListData) == SPRenderListDataOptions.ListData;
			bool flag4 = (parameters.RenderOptions & SPRenderListDataOptions.Spotlight) == SPRenderListDataOptions.Spotlight && SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.Spotlight);
			bool flag5 = (parameters.RenderOptions & SPRenderListDataOptions.ListSchema) == SPRenderListDataOptions.ListSchema;
			bool flag6 = (parameters.RenderOptions & SPRenderListDataOptions.ListContentType) == SPRenderListDataOptions.ListContentType;
			bool flag7 = (parameters.RenderOptions & SPRenderListDataOptions.MenuView) == SPRenderListDataOptions.MenuView;
			bool flag8 = (parameters.RenderOptions & SPRenderListDataOptions.ClientFormSchema) == SPRenderListDataOptions.ClientFormSchema;
			bool flag9 = VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.RenderListDataAsStreamLeftNavOpt);
			bool flag10 = (parameters.RenderOptions & SPRenderListDataOptions.QuickLaunch) == SPRenderListDataOptions.QuickLaunch;
			bool flag11 = flag9 && flag10;
			bool flag12 = (parameters.RenderOptions & SPRenderListDataOptions.ViewMetadata) == SPRenderListDataOptions.ViewMetadata;
			if (!flag9 && flag10)
			{
				throw new NotSupportedException();
			}
			if (flag3 && flag5 && !flag)
			{
				throw Microsoft.SharePoint.Utilities.SPUtility.GetStandardArgumentException("parameters.RenderOptions");
			}
			if (parameters.FolderServerRelativeUrl != null && !parameters.FolderServerRelativeUrl.StartsWith("/", StringComparison.Ordinal))
			{
				throw Microsoft.SharePoint.Utilities.SPUtility.GetStandardArgumentException("parameters.FolderServerRelativeUrl");
			}
			if (!string.IsNullOrWhiteSpace(parameters.Paging))
			{
				ULS.SendTraceTag(3541086U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Paging={0}", new object[] { parameters.Paging });
			}
			if ((flag9 && parameters.RenderOptions != SPRenderListDataOptions.QuickLaunch) || !flag9)
			{
				if (string.IsNullOrWhiteSpace(text))
				{
					throw Microsoft.SharePoint.Utilities.SPUtility.GetStandardArgumentNullException("parameters.ViewXml");
				}
				if (spview == null)
				{
					XmlDocument xmlDocument = new XmlDocument();
					using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(text)))
					{
						xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
						xmlDocument.Load(xmlTextReader);
					}
					spview = new SPView(this, xmlDocument);
					spview.JSLinkInternal = "clienttemplates.js";
				}
			}
			TextWriter textWriter2 = textWriter;
			Microsoft.SharePoint.Client.ChunkStringBuilder chunkStringBuilder = null;
			if (textWriter == null)
			{
				chunkStringBuilder = new Microsoft.SharePoint.Client.ChunkStringBuilder();
				textWriter2 = chunkStringBuilder.CreateTextWriter(CultureInfo.InvariantCulture);
			}
			if (this.ContentTypesEnabled)
			{
				this.ParentWeb.Request.SetVar(this.ParentWeb.Url, "RenderForGetListDataAsStream", "0");
			}
			if (flag)
			{
				this.RenderListContextInfo(textWriter2, spview, parameters, overrideParameters, flag3, flag5, flag6, flag8, flag11, flag12, flag2);
			}
			else if (flag3 && flag4)
			{
				this.RenderListDataAndSpotlight(text, spview, false, parameters, textWriter2);
			}
			else if (flag3)
			{
				bool flag13 = !SPKillSwitch.IsActivated(SPList.s_guidUseOverrideParam, "9/01/2017", "Use Override Parameters");
				this.RenderListData(text, spview, false, parameters, flag13 ? overrideParameters : null, textWriter2);
			}
			else if (flag4)
			{
				textWriter2.Write("{");
				this.RenderSpotlightInfo(textWriter2, spview, this.CurrentFolderId);
				textWriter2.Write("}");
			}
			else if (flag5)
			{
				XsltListViewWebPart xsltListViewWebPart = this.InstantiateViewWithProperty(spview, this.ParentWeb, parameters.ViewXml, false, false, false);
				xsltListViewWebPart.PrepareAndPerformTransform();
				this.RenderListSchema(xsltListViewWebPart, spview, textWriter2);
			}
			else if (flag7)
			{
				bool flag14 = overrideParameters != null && overrideParameters.CascDelWarnMessage == "1";
				this.RenderEcbView(spview, spview.InternalName, true, flag14, textWriter2);
			}
			else if (flag8)
			{
				textWriter2.Write("{");
				this.RenderClientFormSchema(textWriter2);
				if (flag11)
				{
					textWriter2.Write(",");
					textWriter2.Write("\"Navigation\":");
					this.ParentWeb.RenderNavigation(1025, 2, textWriter2);
				}
				textWriter2.Write("}");
			}
			else if (flag12)
			{
				textWriter2.Write("{");
				this.RenderViewMetadata(textWriter2, spview);
				textWriter2.Write("}");
			}
			if (RESTfulOperationContext.Current != null)
			{
				RESTfulOperationContext.Current.ResponseStreamContentType = "application/json; charset=utf-8";
			}
			if (textWriter == null && chunkStringBuilder != null)
			{
				textWriter2.Close();
				return chunkStringBuilder.CreateUTF8ReadonlyStream();
			}
			return null;
		}

		// Token: 0x0600770B RID: 30475 RVA: 0x0036C3F8 File Offset: 0x0036A5F8
		private string GetMultiFilter(string queryStr, string filterFieldName, HttpRequest Request)
		{
			if (Request == null)
			{
				return string.Empty;
			}
			Dictionary<int, string> dictionary = new Dictionary<int, string>();
			Dictionary<int, FilterOperation> dictionary2 = new Dictionary<int, FilterOperation>();
			NameValueCollection queryString = Request.QueryString;
			foreach (string text in queryString.AllKeys)
			{
				if (!string.IsNullOrEmpty(text))
				{
					if (text.StartsWith(BaseXsltListWebPart.FILTERFIELDS, StringComparison.Ordinal))
					{
						int num = int.Parse(text.Substring(BaseXsltListWebPart.FILTERFIELDSLENGTH), CultureInfo.InvariantCulture);
						string text2 = queryString.GetValues(text)[0];
						if (!(text2 == filterFieldName))
						{
							if (!dictionary2.ContainsKey(num))
							{
								dictionary2[num] = new FilterOperation
								{
									IsFromQueryString = true,
									OperationType = "In",
									IsMultipleFilter = true
								};
							}
							dictionary[num] = text2;
						}
					}
					else if (text.StartsWith(BaseXsltListWebPart.FILTERVALUES, StringComparison.Ordinal))
					{
						int num2 = int.Parse(text.Substring(BaseXsltListWebPart.FILTERVALUESLENGTH), CultureInfo.InvariantCulture);
						if (!dictionary2.ContainsKey(num2))
						{
							dictionary2[num2] = new FilterOperation
							{
								IsFromQueryString = true,
								OperationType = "In",
								IsMultipleFilter = true
							};
						}
						dictionary2[num2].FilterValue = queryString.GetValues(text)[0];
					}
				}
			}
			Dictionary<string, FilterOperation> dictionary3 = new Dictionary<string, FilterOperation>();
			foreach (int num3 in dictionary.Keys)
			{
				string text3 = dictionary[num3];
				if (!string.IsNullOrEmpty(text3))
				{
					dictionary3[text3] = dictionary2[num3];
				}
			}
			XmlElement xmlElement = SPDataSourceView.ModifyQueryForMultipleFilters(this, "<View>" + queryStr + "</View>", dictionary3);
			if (xmlElement != null)
			{
				queryStr = "<Query>" + xmlElement.FirstChild.InnerXml + "</Query>";
			}
			return queryStr;
		}

		// Token: 0x0600770C RID: 30476 RVA: 0x0036C5F0 File Offset: 0x0036A7F0
		internal string GetDistinctValues(bool bProcessQString, SPView view, string fieldName)
		{
			return this.GetDistinctValues(bProcessQString, view, fieldName, false, false);
		}

		// Token: 0x0600770D RID: 30477 RVA: 0x0036C600 File Offset: 0x0036A800
		internal string GetDistinctValues(bool bProcessQString, SPView view, string fieldName, bool excludeFieldFilteringHtml, bool allowPartialResults)
		{
			try
			{
				HttpContext httpContext = HttpContext.Current;
				string text2;
				if (bProcessQString && httpContext != null)
				{
					string text = (string)httpContext.Items["ProcessedViewXml"];
					XmlDocument xmlDocument = new XmlDocument();
					using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(text)))
					{
						xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
						xmlDocument.Load(xmlTextReader);
					}
					XmlNode xmlNode = xmlDocument.SelectSingleNode("/View/Query");
					text2 = xmlNode.InnerXml;
				}
				else
				{
					text2 = view.Query;
				}
				string text3 = string.Empty;
				SPQuery.SPQueryOpt spqueryOpt = SPQuery.SPQueryOpt.None;
				string text4 = "1";
				string text5 = string.Empty;
				DataFormDdwRuntime dataFormDdwRuntime = null;
				if (this.HasExternalDataSource)
				{
					string viewXml = view.GetViewXml();
					XsltListViewWebPart xsltListViewWebPart = this.InstantiateViewWithProperty(view, this.ParentWeb, viewXml, false, false, false);
					xsltListViewWebPart.ResolveQueryStringsToParameterValues();
					string text6 = xsltListViewWebPart.ApplyFilterToSelectCommand(viewXml);
					string filterQuery = DataFormWebPart.GetFilterQuery(xsltListViewWebPart, text6);
					dataFormDdwRuntime = new DataFormDdwRuntime();
					dataFormDdwRuntime.Wp = xsltListViewWebPart;
					text4 = int.MaxValue.ToString(CultureInfo.InvariantCulture);
					text5 = view.Method;
					text2 = filterQuery + "<OrderBy><FieldRef Name=\"" + SPHttpUtility.HtmlEncode(fieldName) + "\"/></OrderBy>";
				}
				else if (allowPartialResults && this.IsThrottled)
				{
					spqueryOpt = this.ReplaceOrderByForFilterValues(ref text2);
				}
				text3 = text3 + "<Query>" + text2 + "</Query>";
				if (!string.IsNullOrEmpty(view.ProjectedFields))
				{
					text3 = text3 + "<ProjectedFields>" + view.ProjectedFields + "</ProjectedFields>";
				}
				if (!string.IsNullOrEmpty(view.Joins))
				{
					text3 = text3 + "<Joins>" + view.Joins + "</Joins>";
				}
				SPQuery spquery = new SPQuery();
				if (spqueryOpt != SPQuery.SPQueryOpt.None)
				{
					spquery.AllowIncrementalResults = true;
					spquery.QueryOpt |= spqueryOpt | SPQuery.SPQueryOpt.IncrementalResults;
				}
				spquery.ViewXml = string.Concat(new string[]
				{
					view.PropertiesXml.Substring(0, view.PropertiesXml.Length - 2),
					">",
					this.GetMultiFilter(text3, fieldName, (httpContext == null) ? null : httpContext.Request),
					"<ViewFields><FieldRef Name='",
					SPHttpUtility.HtmlEncode(fieldName),
					"'/></ViewFields><RowLimit>",
					text4,
					"</RowLimit><ViewHeader><Fields><Field/></Fields></ViewHeader><ViewBody/><ViewFooter/><ViewEmpty><Fields><Field/></Fields></ViewEmpty>",
					text5,
					"</View>"
				});
				string text7 = string.Empty;
				if (this.HasExternalDataSource)
				{
					SPField fieldByInternalName = this.Fields.GetFieldByInternalName(fieldName);
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.AppendFormat("<SELECT id=\"diidFilter{0}\" OnChange='FilterField(\"{1}\",\"{0}\",this.options[this.selectedIndex].value, this.selectedIndex);'dir=\"\">", fieldName, fieldByInternalName.Id.ToString("B"));
					stringBuilder.AppendFormat("<OPTION SELECTED value=\"\">{0}</OPTION>", WebPartPageResource.GetString("fld_all"));
					stringBuilder.Append(SPExternalList.RenderFilterOptions(spquery, this.ParentWeb, this, fieldName, dataFormDdwRuntime, string.Empty, true));
					stringBuilder.Append("</SELECT>");
					text7 = stringBuilder.ToString();
				}
				else
				{
					text7 = this.RenderAsHtml(spquery, null, null, false, false, false, bProcessQString);
				}
				try
				{
					SPField fieldByInternalName2 = this.Fields.GetFieldByInternalName(fieldName);
					string text8 = fieldByInternalName2.GetCustomProperty("FilterAssemblyStrongName") as string;
					string text9 = fieldByInternalName2.GetCustomProperty("FilterClassName") as string;
					string text10 = "GetFilteringHtml";
					if (!excludeFieldFilteringHtml && !string.IsNullOrEmpty(text8) && !string.IsNullOrEmpty(text9) && !string.IsNullOrEmpty(text10) && httpContext != null && httpContext.Request != null)
					{
						Assembly assembly = Assembly.Load(text8);
						Type type = assembly.GetType(text9);
						object[] array = new object[]
						{
							text7,
							fieldByInternalName2,
							httpContext.Request.ServerVariables["QUERY_STRING"]
						};
						MethodInfo method = type.GetMethod(text10);
						return (string)method.Invoke(null, array);
					}
					return text7;
				}
				catch
				{
					return text7;
				}
			}
			catch
			{
			}
			return string.Empty;
		}

		// Token: 0x0600770E RID: 30478 RVA: 0x0036CA30 File Offset: 0x0036AC30
		private SPQuery.SPQueryOpt ReplaceOrderByForFilterValues(ref string strInnerQueryXml)
		{
			SPQuery.SPQueryOpt spqueryOpt = SPQuery.SPQueryOpt.None;
			string text = strInnerQueryXml;
			string text2 = "<OrderBy";
			int num = strInnerQueryXml.IndexOf(text2);
			if (num < 0)
			{
				text += "<OrderBy><FieldRef Name=\"ID\" Ascending=\"TRUE\" /></OrderBy>";
				spqueryOpt = SPQuery.SPQueryOpt.OrderByIndexID;
			}
			else
			{
				try
				{
					string text3 = "TRUE";
					string text4 = "<Query>" + strInnerQueryXml + "</Query>";
					XmlDocument xmlDocument = new XmlDocument();
					using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(text4)))
					{
						xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
						xmlDocument.Load(xmlTextReader);
					}
					XmlNode xmlNode = xmlDocument.SelectSingleNode("/Query/OrderBy");
					XmlAttributeCollection xmlAttributeCollection = xmlNode.Attributes;
					if (xmlAttributeCollection != null && xmlAttributeCollection["UseIndexForOrderBy"] != null)
					{
						return SPQuery.SPQueryOpt.None;
					}
					XmlNode firstChild = xmlNode.FirstChild;
					string text5;
					if (firstChild == null)
					{
						text5 = "ID";
					}
					else
					{
						if (firstChild.Name != "FieldRef")
						{
							return SPQuery.SPQueryOpt.None;
						}
						xmlAttributeCollection = firstChild.Attributes;
						XmlAttribute xmlAttribute = ((xmlAttributeCollection != null) ? xmlAttributeCollection["Name"] : null);
						text5 = ((xmlAttribute != null) ? xmlAttribute.Value : null);
						if (string.IsNullOrEmpty(text5))
						{
							return SPQuery.SPQueryOpt.None;
						}
						SPField fieldByInternalName = this.Fields.GetFieldByInternalName(text5, false);
						if (fieldByInternalName == null || (!fieldByInternalName.Indexed && !fieldByInternalName.IsIDField) || fieldByInternalName is SPFieldLookup)
						{
							text5 = "ID";
							spqueryOpt = SPQuery.SPQueryOpt.OrderByIndexID;
						}
						else
						{
							spqueryOpt = (fieldByInternalName.IsIDField ? SPQuery.SPQueryOpt.OrderByIndexID : SPQuery.SPQueryOpt.OrderByIndexNvp);
							if (firstChild.NextSibling == null)
							{
								return spqueryOpt;
							}
							xmlAttribute = xmlAttributeCollection["Ascending"];
							if (xmlAttribute != null && !string.IsNullOrEmpty(xmlAttribute.Value))
							{
								text3 = xmlAttribute.Value;
							}
						}
					}
					xmlNode.InnerXml = string.Concat(new string[] { "<FieldRef Name=\"", text5, "\" Ascending=\"", text3, "\" />" });
					text = xmlDocument.DocumentElement.InnerXml;
				}
				catch
				{
					ULS.SendTraceTag(22652316U, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.Verbose, "Unable to replace OrderBy for list view distinct values query.");
				}
			}
			strInnerQueryXml = text;
			return spqueryOpt;
		}

		// Token: 0x0600770F RID: 30479 RVA: 0x0036CC8C File Offset: 0x0036AE8C
		internal static void PresetContext(HttpContext Context, SPList list, SPView view, string strOverrideScope, bool bProcessQString)
		{
			if (Context != null)
			{
				Context.Items["SPList"] = list;
			}
			if (!string.IsNullOrEmpty(strOverrideScope))
			{
				SPViewScope spviewScope;
				if (strOverrideScope != null)
				{
					if (strOverrideScope == "Recursive")
					{
						spviewScope = SPViewScope.Recursive;
						goto IL_005A;
					}
					if (strOverrideScope == "RecursiveAll")
					{
						spviewScope = SPViewScope.RecursiveAll;
						goto IL_005A;
					}
					if (strOverrideScope == "FilesOnly")
					{
						spviewScope = SPViewScope.FilesOnly;
						goto IL_005A;
					}
				}
				spviewScope = SPViewScope.Default;
				IL_005A:
				view.Scope = spviewScope;
			}
			if (bProcessQString && Context != null)
			{
				Context.Items["ProcessedViewXml"] = XsltListViewWebPart.GetFilteredViewXml(list, view, "<View><Query>" + view.Query + "</Query></View>");
			}
		}

		// Token: 0x06007710 RID: 30480 RVA: 0x0036CD30 File Offset: 0x0036AF30
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		[ClientCallable]
		internal Stream RenderListFilterData([ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.Path)] SPRenderListFilterDataParameters parameters)
		{
			Microsoft.SharePoint.Client.ChunkStringBuilder chunkStringBuilder = new Microsoft.SharePoint.Client.ChunkStringBuilder();
			chunkStringBuilder.Append(this.RenderRawListFilterData(parameters));
			return chunkStringBuilder.CreateUTF8ReadonlyStream();
		}

		// Token: 0x06007711 RID: 30481 RVA: 0x0036CD58 File Offset: 0x0036AF58
		internal string RenderRawListFilterData([ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.Path)] SPRenderListFilterDataParameters parameters)
		{
			if (parameters == null)
			{
				throw Microsoft.SharePoint.Utilities.SPUtility.GetStandardArgumentNullException("parameters");
			}
			SPView spview = null;
			if (parameters.ViewId != null)
			{
				spview = this.Views[new Guid(parameters.ViewId)];
			}
			else if (!VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SPListPerfForOneDriveNext))
			{
				spview = this.DefaultView;
			}
			string fieldInternalName = parameters.FieldInternalName;
			if (spview == null)
			{
				throw Microsoft.SharePoint.Utilities.SPUtility.GetStandardArgumentNullException("parameters.View");
			}
			if (fieldInternalName == null)
			{
				throw Microsoft.SharePoint.Utilities.SPUtility.GetStandardArgumentNullException("parameters.Field");
			}
			bool flag = !string.IsNullOrEmpty(parameters.ProcessQStringToCAML);
			SPList.PresetContext(HttpContext.Current, this, spview, parameters.OverrideScope, flag);
			this.ParentWeb.Request.SetVar(this.ParentWeb.Url, "Filter", "1");
			this.ParentWeb.Request.SetVar(this.ParentWeb.Url, "FilterOnly", "1");
			return this.GetDistinctValues(flag, spview, fieldInternalName, parameters.ExcludeFieldFilteringHtml, true);
		}

		// Token: 0x06007712 RID: 30482 RVA: 0x0036CE50 File Offset: 0x0036B050
		[ClientCallable]
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		internal Stream RenderListContextMenuData([ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.Path)] SPRenderListContextMenuDataParameters parameters)
		{
			if (parameters == null)
			{
				throw Microsoft.SharePoint.Utilities.SPUtility.GetStandardArgumentNullException("parameters");
			}
			SPView spview = null;
			string field = parameters.Field;
			string itemId = parameters.ItemId;
			bool flag = parameters.CascDelWarnMessage == "1";
			if (parameters.View != null)
			{
				spview = this.Views[new Guid(parameters.View)];
			}
			if (spview == null)
			{
				throw Microsoft.SharePoint.Utilities.SPUtility.GetStandardArgumentNullException("parameters.View");
			}
			if (field == null)
			{
				throw Microsoft.SharePoint.Utilities.SPUtility.GetStandardArgumentNullException("parameters.Field");
			}
			if (itemId == null)
			{
				throw Microsoft.SharePoint.Utilities.SPUtility.GetStandardArgumentNullException("parameters.ItemId");
			}
			if (HttpContext.Current != null)
			{
				SPRequest request = this.ParentWeb.Request;
				string url = this.ParentWeb.Url;
				NameValueCollection nameValueCollection = SPList.ConvertToNameValueCollection(parameters);
				string[] allKeys = nameValueCollection.AllKeys;
				for (int i = 0; i < allKeys.Length; i++)
				{
					if (!string.IsNullOrEmpty(allKeys[i]))
					{
						string[] values = nameValueCollection.GetValues(allKeys[i]);
						request.SetVar(url, allKeys[i], values[0]);
					}
				}
			}
			Microsoft.SharePoint.Client.ChunkStringBuilder chunkStringBuilder = new Microsoft.SharePoint.Client.ChunkStringBuilder();
			TextWriter textWriter = chunkStringBuilder.CreateTextWriter(CultureInfo.InvariantCulture);
			this.RenderCtxMenuView(spview, string.Empty, field, itemId, flag, true, true, textWriter);
			if (RESTfulOperationContext.Current != null)
			{
				RESTfulOperationContext.Current.ResponseStreamContentType = "application/json; charset=utf-8";
			}
			textWriter.Close();
			return chunkStringBuilder.CreateUTF8ReadonlyStream();
		}

		// Token: 0x06007713 RID: 30483 RVA: 0x0036CF94 File Offset: 0x0036B194
		internal void RenderEcbView(SPView View, string ViewId, bool IsXslView, bool ShouldGetCascadeDeleteWarningMessage, TextWriter writer)
		{
			SPQuery spquery = new SPQuery(View);
			string text = null;
			string text2 = null;
			bool flag;
			this.PopulateEcbQuery(View, spquery, IsXslView, text, text2, out flag);
			SPListTemplateType baseTemplate = this.BaseTemplate;
			if (baseTemplate != SPListTemplateType.Events)
			{
				if (baseTemplate == SPListTemplateType.SolutionCatalog)
				{
					SPQuery spquery2 = spquery;
					spquery2.ViewFields += "<FieldRef Name='SolutionHash'/><FieldRef Name='Hash'/><FieldRef Name='SolutionGalleryItemId'/><FieldRef Name='Status'/>";
				}
			}
			else
			{
				SPQuery spquery3 = spquery;
				spquery3.ViewFields += "<FieldRef Name='MasterSeriesItemID'/><FieldRef Name='EventType'/>";
			}
			if (View.RecurrenceRowset)
			{
				spquery.ExpandRecurrence = true;
				SPQuery spquery4 = spquery;
				spquery4.ViewFields += "<FieldRef Name='fRecurrence'/>";
			}
			if (ShouldGetCascadeDeleteWarningMessage)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("<CascadeDeleteWarningMessage>");
				stringBuilder.Append(Microsoft.SharePoint.Utilities.SPUtility.GetCascadeDeleteWarningMessage(this.GetRelatedFields(SPRelationshipDeleteBehavior.Cascade), this.ParentWeb));
				stringBuilder.Append("</CascadeDeleteWarningMessage>");
				writer.Write(stringBuilder.ToString());
			}
			if (View.RecurrenceRowset)
			{
				spquery.ExpandRecurrence = true;
				SPQuery spquery5 = spquery;
				spquery5.ViewFields += "<FieldRef Name='fRecurrence'/>";
			}
			string text3 = this.RenderAsHtml(spquery, flag ? View : null, ViewId, flag, true, true, flag);
			writer.Write(text3);
		}

		// Token: 0x06007714 RID: 30484 RVA: 0x0036D0B0 File Offset: 0x0036B2B0
		internal void RenderCtxMenuView(SPView View, string ViewId, string FieldName, string ItemId, bool ShouldGetCascadeDeleteWarningMessage, bool IsXslView, bool IsCSR, TextWriter writer)
		{
			SPQuery spquery = new SPQuery(View);
			bool flag;
			this.PopulateEcbQuery(View, spquery, IsXslView, FieldName, ItemId, out flag);
			int num = ItemId.IndexOf(".", StringComparison.Ordinal);
			if (num > 0)
			{
				spquery.ExpandRecurrence = true;
				string text = ItemId.Substring(0, num);
				num = ItemId.LastIndexOf(".", StringComparison.Ordinal);
				string text2 = ItemId.Substring(num + 1);
				spquery.Query = string.Concat(new string[] { "<Where><And><Eq><FieldRef Name='ID'/><Value Type='Counter'>", text, "</Value></Eq><DateRangesOverlap><FieldRef Name='EventDate'/><FieldRef Name='EndDate'/><FieldRef Name='RecurrenceID'/><Value Type='DateTime'>", text2, "</Value></DateRangesOverlap></And></Where>" });
			}
			if (num > 0)
			{
				SPQuery spquery2 = spquery;
				spquery2.ViewFields += "<FieldRef Name='fRecurrence' />";
			}
			string text3 = this.RenderAsHtml(spquery, flag ? View : null, ViewId, flag, true);
			if (ShouldGetCascadeDeleteWarningMessage)
			{
				if (IsCSR)
				{
					text3 = text3.TrimEnd("}".ToCharArray()).TrimEnd(new char[0]) + ", \"CascadeDeleteWarningMessage\": \"" + Microsoft.SharePoint.JsonUtilities.JsonUtility.JsonEncode(Microsoft.SharePoint.Utilities.SPUtility.GetCascadeDeleteWarningMessage(this.GetRelatedFields(SPRelationshipDeleteBehavior.Cascade), this.ParentWeb)) + "\"}";
				}
				else
				{
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Append("<CascadeDeleteWarningMessage>");
					stringBuilder.Append(Microsoft.SharePoint.Utilities.SPUtility.GetCascadeDeleteWarningMessage(this.GetRelatedFields(SPRelationshipDeleteBehavior.Cascade), this.ParentWeb));
					stringBuilder.Append("</CascadeDeleteWarningMessage>");
					writer.Write(stringBuilder.ToString());
				}
			}
			writer.Write(text3);
		}

		// Token: 0x06007715 RID: 30485 RVA: 0x0036D220 File Offset: 0x0036B420
		private void RenderNavigationNode(SPSiteMapNode node, int levelToExpand, TextWriter writer, SPSiteMapProvider provider)
		{
			if (node == null || writer == null)
			{
				return;
			}
			writer.Write("{");
			SPList.WriteJSONKeyValuePair(writer, "Id", (long)node.Id);
			SPList.WriteJSONKeyValuePair(writer, "Title", node.Title, false, false);
			SPList.WriteJSONKeyValuePair(writer, "Url", node.Url, false, false);
			SPList.WriteJSONKeyValuePair(writer, "IsDocLib", node.IsDocLib, false);
			SPList.WriteJSONKeyValuePair(writer, "IsExternal", false, false);
			SPList.WriteJSONKeyValuePair(writer, "ParentId", (long)node.ParentId);
			writer.Write("\"Children\": [");
			if (levelToExpand > 0)
			{
				levelToExpand--;
				this.IterateNavigationNode(node, provider, levelToExpand, writer);
			}
			writer.Write("]");
			writer.Write("}");
		}

		// Token: 0x06007716 RID: 30486 RVA: 0x0036D2E0 File Offset: 0x0036B4E0
		private void IterateNavigationNode(SPSiteMapNode node, SPSiteMapProvider provider, int levelToExpand, TextWriter writer)
		{
			for (int i = 0; i < node.NumberOfChildren; i++)
			{
				SPSiteMapNode childNode;
				try
				{
					childNode = this.ParentWeb.CachedNavigation.GetChildNode(provider, node.Id, i);
				}
				catch (SPException)
				{
					break;
				}
				if (childNode != null)
				{
					this.RenderNavigationNode(childNode, levelToExpand, writer, provider);
					if (i < node.NumberOfChildren - 1)
					{
						writer.Write(",");
					}
				}
			}
		}

		// Token: 0x06007717 RID: 30487 RVA: 0x0036D354 File Offset: 0x0036B554
		private void PopulateEcbQuery(SPView View, SPQuery qry, bool IsXslView, string FieldName, string ItemId, out bool useXslRendering)
		{
			string text = FieldName;
			string text2 = string.Empty;
			useXslRendering = false;
			if (IsXslView)
			{
				text2 = " ListItemMenu=\"TRUE\" ";
				useXslRendering = true;
				if (string.IsNullOrEmpty(text))
				{
					SPFieldCollection fields = this.Fields;
					if (fields.GetFieldByInternalName("LinkFilename", false) != null && this.BaseType == SPBaseType.DocumentLibrary)
					{
						text = "LinkFilename";
					}
					else if (fields.GetFieldByInternalName("LinkDiscussionTitle", false) != null)
					{
						text = "LinkDiscussionTitle";
					}
					else if (fields.GetFieldByInternalName("DisplayResponse", false) != null)
					{
						text = "DisplayResponse";
					}
					else if (fields.GetFieldByInternalName("RefWhereabout", false) != null)
					{
						text = "RefWhereabout";
					}
					else if (fields.GetFieldByInternalName("LinkTitle", false) != null)
					{
						text = "LinkTitle";
					}
					else if (fields.GetFieldByInternalName("URLwMenu", false) != null)
					{
						text = "URLwMenu";
					}
					else
					{
						text2 += "LinkToItem=\"TRUE\" ";
					}
				}
				else if (!string.Equals("LinkFilename", text) && !string.Equals("LinkDiscussionTitle", text) && !string.Equals("DisplayResponse", text) && !string.Equals("URLwMenu", text) && !string.Equals("RefWhereabout", text) && !string.Equals("LinkTitle", text))
				{
					text2 += "LinkToItem=\"TRUE\" ";
				}
			}
			else
			{
				SPFieldCollection fields2 = this.Fields;
				if (string.Equals("LinkFilename", FieldName) || (string.IsNullOrEmpty(FieldName) && fields2.GetFieldByInternalName("LinkFilename2", false) != null && this.BaseType == SPBaseType.DocumentLibrary))
				{
					text = "LinkFilename2";
				}
				else if (string.Equals("LinkDiscussionTitle", FieldName) || (string.IsNullOrEmpty(FieldName) && fields2.GetFieldByInternalName("LinkDiscussionTitle2", false) != null))
				{
					text = "LinkDiscussionTitle2";
				}
				else if (string.Equals("DisplayResponse", FieldName) || (string.IsNullOrEmpty(FieldName) && fields2.GetFieldByInternalName("DisplayResponse2", false) != null))
				{
					text = "DisplayResponse2";
				}
				else if (string.Equals("RefWhereabout", FieldName) || (string.IsNullOrEmpty(FieldName) && fields2.GetFieldByInternalName("RefWhereabout2", false) != null))
				{
					text = "RefWhereabout2";
				}
				else if (string.Equals("LinkTitle", FieldName) || (string.IsNullOrEmpty(FieldName) && fields2.GetFieldByInternalName("LinkTitle2", false) != null))
				{
					text = "LinkTitle2";
				}
				else if (string.Equals("URLwMenu", FieldName) || (string.IsNullOrEmpty(FieldName) && fields2.GetFieldByInternalName("URLwMenu2", false) != null))
				{
					text = "URLwMenu2";
				}
				else
				{
					text2 = " ListItemMenu=\"TRUE\" LinkToItem=\"TRUE\"";
					useXslRendering = true;
				}
			}
			qry.ViewFields = string.Concat(new string[] { "<FieldRef Name=\"", text, "\"", text2, " />" });
			if (!this.HasExternalDataSource)
			{
				qry.ViewFields += "<FieldRef Name=\"FileLeafRef\" Explicit=\"TRUE\"/><FieldRef Name=\"FSObjType\" Explicit=\"TRUE\"/><FieldRef Name=\"Created_x0020_Date\" Explicit=\"TRUE\"/><FieldRef Name=\"FileRef\" Explicit=\"TRUE\"/><FieldRef Name=\"FileDirRef\" Explicit=\"TRUE\"/><FieldRef Name=\"ID\" Explicit=\"TRUE\"/><FieldRef Name=\"ServerUrl\" Explicit=\"TRUE\"/><FieldRef Name=\"HTML_x0020_File_x0020_Type\" Explicit=\"TRUE\"/><FieldRef Name=\"File_x0020_Type\" Explicit=\"TRUE\"/><FieldRef Name=\"PermMask\" Explicit=\"TRUE\"/><FieldRef Name=\"Author\" Explicit=\"TRUE\"/><FieldRef Name=\"CheckedOutUserId\" Explicit=\"TRUE\"/><FieldRef Name=\"_SourceUrl\" Explicit=\"TRUE\"/><FieldRef Name=\"_HasCopyDestinations\" Explicit=\"TRUE\"/><FieldRef Name=\"_CopySource\" Explicit=\"TRUE\"/><FieldRef Name=\"_ModerationStatus\" Explicit=\"TRUE\"/><FieldRef Name=\"_UIVersion\" Explicit=\"TRUE\"/><FieldRef Name=\"ContentTypeId\" Explicit=\"TRUE\"/>";
			}
			if (ItemId != null)
			{
				if (this.HasExternalDataSource)
				{
					qry.Query = "<Where><Eq><FieldRef Name='BdcIdentity'/><Value Type='Text'>" + SPHttpUtility.UrlKeyValueDecode(ItemId) + "</Value></Eq></Where>";
				}
				else
				{
					qry.Query = "<Where><Eq><FieldRef Name='ID'/><Value Type='Counter'>" + ItemId + "</Value></Eq></Where>";
				}
			}
			this.EnsureEcbViewFieldsInOverrideSelectCommand(View, qry);
		}

		// Token: 0x06007718 RID: 30488 RVA: 0x0036D684 File Offset: 0x0036B884
		private void EnsureEcbViewFieldsInOverrideSelectCommand(SPView view, SPQuery qry)
		{
			string text = string.Empty;
			string text2 = string.Empty;
			try
			{
				SPFieldCollection fields = this.Fields;
				if (view != null && !string.IsNullOrEmpty(view.OverrideSelectCommand) && qry != null && !string.IsNullOrEmpty(qry.ViewFields) && fields.GetFieldByInternalName("CheckedOutUserId", false) != null)
				{
					text = view.OverrideSelectCommand;
					text2 = qry.ViewFields;
					int num = text.IndexOf("<ViewFields>", StringComparison.OrdinalIgnoreCase);
					int num2 = text.IndexOf("</ViewFields>", StringComparison.OrdinalIgnoreCase);
					if (num > 0 && num2 > 0)
					{
						int num3 = num2 - num;
						int num4 = text.IndexOf("CheckedOutUserId", num, num3, StringComparison.OrdinalIgnoreCase);
						if (-1 == num4)
						{
							string text3 = text.Substring(0, num + "<ViewFields>".Length) + qry.ViewFields + text.Substring(num2);
							ULS.SendTraceTag(4203344U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "InplaceViewEditor.EnsureEcbViewFieldsInOverrideSelectCommand: Replaced ViewFields with [{0}] in OverrideSelectCommand for ECB menu [{1}].  New OverrideSelectCommand[{2}]", new object[] { qry.ViewFields, text, text3 });
							view.OverrideSelectCommand = text3;
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(4203345U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "InplaceViewEditor.EnsureEcbViewFieldsInOverrideSelectCommand: Failed add ECB ViewFields [{0}] to OverrideSelectCommand for ECB menu [{1}]: {2}", new object[]
				{
					text2,
					text,
					ex.ToString()
				});
			}
		}

		// Token: 0x06007719 RID: 30489 RVA: 0x0036D7E8 File Offset: 0x0036B9E8
		public string RenderListData(string viewXml, Guid viewId)
		{
			return this.RenderListData(viewXml, this.Views[viewId]);
		}

		// Token: 0x0600771A RID: 30490 RVA: 0x0036D800 File Offset: 0x0036BA00
		private string RenderListDataPrivate(XsltListViewWebPart xslWebPart, SPView view, TextWriter writer)
		{
			StringWriter stringWriter = null;
			if (writer == null)
			{
				stringWriter = new StringWriter(CultureInfo.InvariantCulture);
				writer = stringWriter;
			}
			this.RenderListData(xslWebPart, view, writer);
			if (stringWriter == null)
			{
				return null;
			}
			return stringWriter.ToString();
		}

		// Token: 0x0600771B RID: 30491 RVA: 0x0036D838 File Offset: 0x0036BA38
		private void OutputFieldList(TextWriter output, XmlNodeList fieldList, SPView view, XsltListViewWebPart webpart, bool bGroupField, bool bHasFilterRender)
		{
			int num = 0;
			foreach (object obj in fieldList)
			{
				XmlNode xmlNode = (XmlNode)obj;
				int num2 = 0;
				bool flag = true;
				output.Write("{");
				foreach (object obj2 in xmlNode.Attributes)
				{
					XmlAttribute xmlAttribute = (XmlAttribute)obj2;
					if (flag)
					{
						flag = false;
					}
					else
					{
						output.Write(",\n");
					}
					output.Write("\"");
					string text = xmlAttribute.Name;
					if (string.CompareOrdinal(text, "ListItemMenu") == 0)
					{
						text = "listItemMenu";
					}
					output.Write(text);
					output.Write("\": \"");
					output.Write(JsonWriter.EscapeJScriptString(xmlAttribute.Value));
					output.Write("\"");
					num2++;
				}
				if (bGroupField)
				{
					output.Write(",\n\"GroupField\" : \"TRUE\"");
				}
				if (bHasFilterRender)
				{
					output.Write(",\n\"Filter\" : \"");
					output.Write(JsonWriter.EscapeJScriptString(SPListNavigator.RenderFilter(xmlNode.Attributes["Name"].Value, view, webpart)));
					output.Write("\"");
				}
				XmlAttribute xmlAttribute2 = xmlNode.Attributes["Type"];
				if (xmlAttribute2 != null && xmlAttribute2.Value == "Choice")
				{
					SPFieldMultiChoice spfieldMultiChoice = view.ParentList.Fields.TryGetFieldByStaticName(xmlNode.Attributes["Name"].Value) as SPFieldMultiChoice;
					if (spfieldMultiChoice != null)
					{
						StringCollection choices = spfieldMultiChoice.Choices;
						output.Write(",\n\"Choices\" : [");
						flag = true;
						foreach (string text2 in choices)
						{
							if (flag)
							{
								flag = false;
							}
							else
							{
								output.Write(", ");
							}
							output.Write("\"");
							output.Write(JsonWriter.EscapeJScriptString(text2));
							output.Write("\"");
						}
						output.Write("]");
					}
				}
				output.Write("}\n");
				num++;
				if (num < fieldList.Count)
				{
					output.Write(",");
				}
			}
		}

		// Token: 0x0600771C RID: 30492 RVA: 0x0036DAF0 File Offset: 0x0036BCF0
		private void OutputArgument(ArgumentClassWrapper arc, TextWriter output, string argumentName)
		{
			this.OutputArgument(arc, output, argumentName, false, false);
		}

		// Token: 0x0600771D RID: 30493 RVA: 0x0036DB00 File Offset: 0x0036BD00
		private void OutputArgument(ArgumentClassWrapper arc, TextWriter output, string argumentName, bool bCheckNull, bool bEncode = false)
		{
			string text = arc.GetParameter(argumentName, string.Empty) as string;
			if (bCheckNull && string.IsNullOrEmpty(text))
			{
				return;
			}
			output.Write(",\"");
			output.Write(argumentName);
			output.Write("\" : \"");
			if (bEncode)
			{
				output.Write(JsonWriter.EscapeJScriptString(text));
			}
			else
			{
				output.Write(arc.GetParameter(argumentName, string.Empty));
			}
			output.Write("\"\n");
		}

		// Token: 0x0600771E RID: 30494 RVA: 0x0036DB78 File Offset: 0x0036BD78
		private void RenderRequiredFields(TextWriter output)
		{
			if (SPKillSwitch.IsActivated(SPList.s_guidReturnRequiredFields, "07/25/2017", "Return required fields") || this.HasExternalDataSource || this.Fields.FieldsSafeArray == null)
			{
				return;
			}
			output.Write("\"RequiredFields\" : [");
			bool flag = true;
			for (int i = 0; i < this.Fields.FieldsSafeArray.Dimension1Length; i++)
			{
				if (SPField.GetBoolValueFromString((string)this.Fields.FieldsSafeArray[7, i], this.Fields.Web.UICulture.LCID))
				{
					string text = (string)this.Fields.FieldsSafeArray[0, i];
					if (!(text == "Title") && !(text == "FileLeafRef"))
					{
						if (flag)
						{
							flag = false;
						}
						else
						{
							output.Write(", ");
						}
						output.Write("\"");
						output.Write((string)this.Fields.FieldsSafeArray[0, i]);
						output.Write("\"");
					}
				}
			}
			output.Write("],");
		}

		// Token: 0x0600771F RID: 30495 RVA: 0x0036DC94 File Offset: 0x0036BE94
		internal void RenderListSchema(XsltListViewWebPart xslWebPart, SPView view, TextWriter output)
		{
			if (xslWebPart == null || output == null || view == null)
			{
				return;
			}
			ArgumentClassWrapper arc = xslWebPart.Arc;
			bool flag = arc.GetParameter("Filter", string.Empty) as string == "1";
			output.Write("{ \"Field\": [ \n");
			XmlNodeList xmlNodeList = xslWebPart.ListViewXmlDom.SelectNodes("ViewFields/FieldRef[not(@Explicit='TRUE')]");
			XmlNodeList xmlNodeList2 = xslWebPart.ListViewXmlDom.SelectNodes("ViewFields/FieldRef[@Explicit='TRUE'] | Query/GroupBy/FieldRef[not(@Name=ViewFields/FieldRef/@Name)]");
			this.OutputFieldList(output, xmlNodeList, view, xslWebPart, false, flag);
			if (xmlNodeList2.Count > 0 && xmlNodeList.Count > 0)
			{
				output.Write(",");
			}
			this.OutputFieldList(output, xmlNodeList2, view, xslWebPart, true, flag);
			if (!string.IsNullOrEmpty(this.m_groupName))
			{
				xmlNodeList2 = xslWebPart.ListViewXmlDom.SelectNodes("Query/OrderBy/FieldRef[@Name='" + this.m_groupName + "']");
				if (xmlNodeList2.Count > 0 && xmlNodeList.Count > 0)
				{
					output.Write(",");
				}
				this.OutputFieldList(output, xmlNodeList2, view, xslWebPart, true, flag);
			}
			output.Write("],");
			XmlNodeList xmlNodeList3 = xslWebPart.ListViewXmlDom.SelectNodes("Aggregations/FieldRef");
			if (xmlNodeList3.Count > 0)
			{
				output.Write("\"Aggregate\" : {");
				int num = 0;
				foreach (object obj in xmlNodeList3)
				{
					XmlNode xmlNode = (XmlNode)obj;
					output.Write("\"");
					output.Write(xmlNode.Attributes["Name"].Value);
					output.Write("\" : \"");
					output.Write(xmlNode.Attributes["Type"].Value);
					output.Write("\"");
					num++;
					if (num < xmlNodeList3.Count)
					{
						output.Write(",");
					}
				}
				output.Write("},");
			}
			this.RenderRequiredFields(output);
			if (!string.IsNullOrEmpty(xslWebPart.JSLink))
			{
				xslWebPart.fieldJSLinkUrls.Add(xslWebPart.JSLink);
			}
			if (xslWebPart.fieldJSLinkUrls.Count > 0)
			{
				output.Write("\"JSLink\" : [");
				bool flag2 = true;
				foreach (object obj2 in xslWebPart.fieldJSLinkUrls)
				{
					string text = (string)obj2;
					string[] array = text.Split(new char[] { '|' });
					foreach (string text2 in array)
					{
						if (!(text2 == "clienttemplates.js") && !string.IsNullOrEmpty(text2))
						{
							if (flag2)
							{
								flag2 = false;
							}
							else
							{
								output.Write(", ");
							}
							output.Write("\"");
							string text3 = text2;
							if (text3.StartsWith("~", StringComparison.OrdinalIgnoreCase))
							{
								text3 = Microsoft.SharePoint.Utilities.SPUtility.GetServerRelativeUrlFromPrefixedUrl(text3);
							}
							output.Write(JsonWriter.EscapeJScriptString(SPHttpUtility.UrlPathEncode(text3, false)));
							output.Write("\"");
						}
					}
				}
				output.Write("],");
			}
			output.Write("\"LCID\" : \"");
			output.Write(arc.GetParameter("LCID", string.Empty));
			output.Write("\"");
			this.OutputArgument(arc, output, "Userid");
			if (!SPKillSwitch.IsActivated(SPList.s_guidEncodePagePath, "9/25/2016", "Encode Page Path"))
			{
				this.OutputArgument(arc, output, "PagePath", false, true);
			}
			else
			{
				this.OutputArgument(arc, output, "PagePath");
			}
			this.OutputArgument(arc, output, "ShowWebPart");
			this.OutputArgument(arc, output, "View");
			this.OutputArgument(arc, output, "RootFolderParam");
			this.OutputArgument(arc, output, "FieldSortParam");
			this.OutputArgument(arc, output, "HttpVDir");
			this.OutputArgument(arc, output, "IsDocLib");
			this.OutputArgument(arc, output, "IRMEnabled", true, false);
			output.Write(",\"UIVersion\" : \"");
			output.Write(arc.GetParameter("MasterVersion", string.Empty));
			output.Write("\",\"NoListItem\" : \"");
			object obj3 = arc.GetParameter("NoAnnouncements", string.Empty);
			output.Write(JsonWriter.EscapeJScriptString((obj3 != null) ? obj3.ToString() : string.Empty));
			output.Write("\",\"NoListItemHowTo\" : \"");
			obj3 = arc.GetParameter("NoAnnouncementsHowTo", string.Empty);
			output.Write(JsonWriter.EscapeJScriptString((obj3 != null) ? obj3.ToString() : string.Empty));
			output.Write("\"");
			Guid guid = Guid.Empty;
			SPWeb parentWeb = this.ParentWeb;
			if (parentWeb.Site.SiteSubscription != null)
			{
				guid = parentWeb.Site.SiteSubscription.Id.Id;
			}
			if (SPIrmSettingsHelper.IsRMSSettingsUIEnabled(guid) && SPIrmSettingsHelper.IsSiteSubscriptionIrmEnabled(parentWeb))
			{
				string supportedExtensions = SPInformationRightsManagementSettingsCommon.SupportedExtensions;
				output.Write(",\"RmsSupportedExtensions\" : \"");
				output.Write(JsonWriter.EscapeJScriptString(supportedExtensions));
				output.Write("\"");
			}
			XmlNode xmlNode2 = xslWebPart.ListViewXmlDom.SelectSingleNode("List");
			foreach (string text4 in new string[] { "DefaultItemOpen", "ForceCheckout", "Direction" })
			{
				output.Write(",\"" + text4 + "\" : \"");
				if (xmlNode2 != null)
				{
					XmlAttribute xmlAttribute = xmlNode2.Attributes[text4];
					if (xmlAttribute != null)
					{
						output.Write(xmlAttribute.Value);
					}
				}
				output.Write("\"");
			}
			if (xslWebPart != null && xslWebPart.ShouldRenderAsParentHierarchy)
			{
				output.Write(",\"UseParentHierarchy\" : \"");
				output.Write(xslWebPart.ShouldRenderAsParentHierarchy ? "1" : "");
				output.Write("\"");
				StringCollection stringCollection = view.ViewFields.ToStringCollection();
				string text5 = null;
				if (stringCollection.Contains("LinkTitle"))
				{
					text5 = "LinkTitle";
				}
				else if (stringCollection.Contains("LinkTitleNoMenu"))
				{
					text5 = "LinkTitleNoMenu";
				}
				else if (stringCollection.Contains("Title"))
				{
					text5 = "Title";
				}
				if (!string.IsNullOrEmpty(text5))
				{
					output.Write(",\"ParentHierarchyDisplayField\" : \"");
					output.Write(text5);
					output.Write("\"");
				}
			}
			bool flag3 = false;
			if (view != null)
			{
				if (view.TabularView)
				{
					flag3 = true;
				}
			}
			else
			{
				XmlNode namedItem = xslWebPart.ListViewXmlDom.Attributes.GetNamedItem("TabularView");
				if (namedItem == null || string.Compare(namedItem.Value, "FALSE", StringComparison.OrdinalIgnoreCase) != 0)
				{
					XmlNode namedItem2 = xslWebPart.ListViewXmlDom.Attributes.GetNamedItem("BaseViewID");
					if (namedItem2 == null || !(namedItem2.Value == "0"))
					{
						flag3 = true;
					}
				}
			}
			output.Write(",\"TabularView\" : \"");
			output.Write(flag3 ? "1" : "0");
			output.Write("\"");
			output.Write(",\"ItemCount\" : \"");
			output.Write(this.ItemCount);
			output.Write("\"");
			if (!SPKillSwitch.IsActivated(SPList.s_guidReturnViewCustomFormatter, "11/04/2017", "Return view customformatter") && view != null && !string.IsNullOrEmpty(view.CustomFormatter))
			{
				output.Write(",\"CustomFormatter\" : \"");
				output.Write(JsonWriter.EscapeJScriptString(view.CustomFormatter));
				output.Write("\"");
			}
			if (!SPKillSwitch.IsActivated(SPList.s_guidReturnViewColumnWidth, "03/16/2018", "Return view ColumnWidth") && view != null && !string.IsNullOrEmpty(view.ColumnWidth))
			{
				output.Write(",\"ColumnWidth\" : \"");
				output.Write(JsonWriter.EscapeJScriptString(view.ColumnWidth));
				output.Write("\"");
			}
			string text6 = arc.GetParameter("EffectivePresenceEnabled", string.Empty) as string;
			if (!string.IsNullOrEmpty(text6) && text6 == "1")
			{
				output.Write(",\"EffectivePresenceEnabled\" : \"");
				output.Write(arc.GetParameter("EffectivePresenceEnabled", string.Empty));
				output.Write("\"");
			}
			if (flag)
			{
				this.OutputArgument(arc, output, "Filter");
			}
			this.OutputArgument(arc, output, "PresenceAlt", true, false);
			this.OutputArgument(arc, output, "UserVanilla", true, false);
			this.OutputArgument(arc, output, "UserDispUrl", true, false);
			this.OutputArgument(arc, output, "SelectedID", true, false);
			this.OutputArgument(arc, output, "ListRight_AddListItems", true, false);
			this.OutputArgument(arc, output, "FolderRight_AddListItems", true, false);
			if (xslWebPart.InplaceSearchEnabled)
			{
				output.Write(",\"InplaceSearchEnabled\" : \"1\"\n");
			}
			if (xslWebPart.hasTitleField)
			{
				output.Write(",\"HasTitle\" : \"1\"\n");
			}
			if (view.ViewSupportsStrikeThroughOnCompleted)
			{
				output.Write(",\"StrikeThroughOnCompletedEnabled\" : \"1\"\n");
			}
			if (xslWebPart.ClientRender && !xslWebPart.DisableViewSelectorMenu)
			{
				if (xslWebPart.UseFullPivotViewSelector)
				{
					this.OutputArgument(arc, output, "RenderViewSelectorPivotMenu", true, false);
					this.OutputArgument(arc, output, "ViewSelectorPivotMenuOptions", true, false);
				}
				else
				{
					this.OutputArgument(arc, output, "RenderViewSelectorPivotMenuAsync", true, false);
					this.OutputArgument(arc, output, "ViewSelector_ViewParameters", true, false);
				}
			}
			this.OutputArgument(arc, output, "RenderSaveAsNewViewButton", true, false);
			XmlNode xmlNode3 = xslWebPart.ListViewXmlDom.SelectSingleNode("Query/GroupBy/FieldRef[1]");
			string text7 = ((xmlNode3 != null) ? xmlNode3.Attributes["Name"].Value : string.Empty);
			if (string.IsNullOrEmpty(text7))
			{
				text7 = this.m_groupName;
			}
			if (!string.IsNullOrEmpty(text7))
			{
				output.Write(",\"group1\" : \"");
				output.Write(text7);
				output.Write("\"");
			}
			XmlNode xmlNode4 = xslWebPart.ListViewXmlDom.SelectSingleNode("Query/GroupBy/FieldRef[2]");
			if (xmlNode4 != null)
			{
				output.Write(",\"group2\" : \"");
				output.Write(xmlNode4.Attributes["Name"].Value);
				output.Write("\"");
			}
			XmlNode xmlNode5 = xslWebPart.ListViewXmlDom.SelectSingleNode("Query/GroupBy[@Collapse='TRUE']");
			if (xmlNode5 != null)
			{
				output.Write(",\"Collapse\" : \"TRUE\"");
			}
			output.Write(",\"Toolbar\" : \"");
			output.Write(view.ToolbarType);
			output.WriteLine("\"");
			if (xslWebPart.SPList != null && xslWebPart.SPList.FetchPropertyBagForListView)
			{
				output.Write(",\"PropertyBag\" : ");
				output.Write("{");
				IDictionaryEnumerator enumerator3 = xslWebPart.SPList.Properties.GetEnumerator();
				bool flag4 = true;
				while (enumerator3.MoveNext())
				{
					string text8 = enumerator3.Key.ToString();
					if (!string.IsNullOrEmpty(text8))
					{
						if (flag4)
						{
							flag4 = false;
						}
						else
						{
							output.Write(",");
						}
						output.Write("\"");
						output.Write(JsonWriter.EscapeJScriptString(text8));
						output.Write("\":\"");
						string text9 = ((enumerator3.Value != null) ? enumerator3.Value.ToString() : string.Empty);
						if (!string.IsNullOrEmpty(text9))
						{
							output.Write(JsonWriter.EscapeJScriptString(text9));
						}
						output.Write("\"");
					}
				}
				output.Write("}");
			}
			if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.MediaTAEnableDriveToken))
			{
				bool flag5 = xslWebPart.RenderListDataParameters != null && xslWebPart.RenderListDataParameters.RenderOptions.HasFlag(SPRenderListDataOptions.EnableMediaTAUrls);
				if (flag5 && xslWebPart.SPList != null && xslWebPart.SPList.BaseType == SPBaseType.DocumentLibrary && xslWebPart.SPList.ParentWeb != null && xslWebPart.SPList.ParentWeb.Site != null)
				{
					Guid id = xslWebPart.SPList.ID;
					Guid id2 = xslWebPart.SPList.ParentWeb.ID;
					Guid id3 = xslWebPart.SPList.ParentWeb.Site.ID;
					string serverUrl = xslWebPart.SPList.ParentWeb.Site.ServerUrl;
					SPList.RenderMediaTAServiceInListSchema(output, xslWebPart.SPList.ParentWeb, id3, id, serverUrl);
				}
			}
			output.Write("}");
		}

		// Token: 0x06007720 RID: 30496 RVA: 0x0036E8AC File Offset: 0x0036CAAC
		private static void RenderMediaTAServiceInListSchema(TextWriter output, SPWeb spWeb, Guid siteId, Guid listId, string spServerHostUrl)
		{
			string text = string.Empty;
			if (output == null)
			{
				text = "output";
			}
			else if (spWeb == null)
			{
				text = "SPWeb";
			}
			else if (siteId == Guid.Empty)
			{
				text = "Site ID";
			}
			else if (listId == Guid.Empty)
			{
				text = "List ID";
			}
			else if (string.IsNullOrWhiteSpace(spServerHostUrl))
			{
				text = "SP ServerHost Url";
			}
			if (!string.IsNullOrEmpty(text))
			{
				ULS.SendTraceTag(21378458U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.High, "{0}: {1} is null", new object[] { "splist:RenderMediaTAServiceInListSchema", text });
				return;
			}
			Dictionary<string, string> listSchemaData;
			try
			{
				listSchemaData = MediaTAUrlGenerator.GetListSchemaData(spWeb, siteId, listId, spServerHostUrl);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(21378459U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Unexpected, "Exception in RenderMediaTAServiceInListSchema: {0}", new object[] { ex.ToString() });
				return;
			}
			foreach (KeyValuePair<string, string> keyValuePair in listSchemaData)
			{
				output.Write(string.Format(CultureInfo.InvariantCulture, ", \"{0}\" : \"", new object[] { keyValuePair.Key }));
				output.Write(JsonWriter.EscapeJScriptString(keyValuePair.Value));
				output.WriteLine("\"");
			}
		}

		// Token: 0x06007721 RID: 30497 RVA: 0x0036EA10 File Offset: 0x0036CC10
		[SuppressPoundPercentUnsafeRef(new string[] { "decd4a3a-b1c8-4e9f-951a-fb21dbc1cd94" })]
		private void RenderParentFolderInfo(SPResourcePath rootfolder, TextWriter output)
		{
			if (!SPResourcePath.IsNullOrEmpty(rootfolder))
			{
				SPFolder spfolder = new SPFolder(this.ParentWeb, rootfolder, true, Guid.Empty);
				if (!string.Equals(spfolder.ServerRelativeUrl, spfolder.ParentWeb.RootFolder.ServerRelativeUrl, StringComparison.InvariantCultureIgnoreCase) && spfolder.Exists)
				{
					bool flag = true;
					string text = string.Empty;
					try
					{
						do
						{
							spfolder = spfolder.ParentFolder;
							text = spfolder.ServerRelativeUrl;
							ulong effectiveRawPermissions = (ulong)spfolder.EffectiveRawPermissions;
							if (effectiveRawPermissions == 0UL)
							{
								break;
							}
							if (flag)
							{
								flag = false;
								output.WriteLine(", ");
								output.WriteLine("\"ParentInfo\":{\"ParentFolderInfo\": [");
								output.WriteLine("{");
							}
							else
							{
								output.WriteLine(",{");
							}
							output.WriteLine("\"{0}\": \"{1}\",", JsonWriter.EscapeJScriptString("ServerRelativeUrl"), JsonWriter.EscapeJScriptString(text));
							output.WriteLine("\"{0}\": \"{1}\"", JsonWriter.EscapeJScriptString("Permissions"), JsonWriter.EscapeJScriptString(effectiveRawPermissions.ToString("x", NumberFormatInfo.InvariantInfo)));
							output.WriteLine("}");
						}
						while (!string.Equals(spfolder.ServerRelativeUrl, spfolder.ParentWeb.RootFolder.ServerRelativeUrl, StringComparison.InvariantCultureIgnoreCase));
					}
					catch (UnauthorizedAccessException ex)
					{
						ULS.SendTraceTag(19708126U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Unauthorized to access parent spFolder permission : {0} ", new object[] { ex.Message });
					}
					finally
					{
						if (!flag)
						{
							output.WriteLine("]}");
						}
					}
				}
			}
		}

		// Token: 0x06007722 RID: 30498 RVA: 0x0036EB90 File Offset: 0x0036CD90
		[SuppressPoundPercentUnsafeRef(new string[] { "6c8a13aa-3755-4381-9241-02d009a462dd" })]
		private void RenderFolderPermissions(SPResourcePath rootfolder, TextWriter output)
		{
			SPContext spcontext = SPContext.Current;
			ulong num = 0UL;
			if (spcontext != null && (rootfolder.DecodedUrl.Equals(spcontext.QueryStringRootFolderUrl) || (rootfolder.DecodedUrl.Equals("*") && spcontext.QueryStringRootFolderUrl.Equals(""))))
			{
				num = (ulong)this.EffectiveFolderPermissions;
			}
			else
			{
				SPResourcePath spresourcePath = (SPResourcePath.IsNullOrEmpty(rootfolder) ? this.RootFolderPath : rootfolder);
				SPFolder spfolder = new SPFolder(this.ParentWeb, spresourcePath, true, Guid.Empty);
				if (spfolder.Exists)
				{
					num = (ulong)spfolder.EffectiveRawPermissions;
				}
			}
			output.WriteLine("\"FolderPermissions\" : \"0x{0}\"", num.ToString("x", NumberFormatInfo.InvariantInfo));
		}

		// Token: 0x06007723 RID: 30499 RVA: 0x0036EC3C File Offset: 0x0036CE3C
		private string GetListAuthor()
		{
			string text;
			try
			{
				text = this.Author.Name;
			}
			catch
			{
				text = string.Empty;
			}
			return text;
		}

		// Token: 0x06007724 RID: 30500 RVA: 0x0036EC74 File Offset: 0x0036CE74
		[PoundPercentUnsafe(ID = "a5eb546f-fb48-44af-9e92-3a7d812bb89a", AlternateNotImplemented = true)]
		internal string GetDefaultViewItemUrl()
		{
			string text = this.DefaultDisplayFormUrl;
			if (string.IsNullOrEmpty(text))
			{
				text = string.Empty;
			}
			return text;
		}

		// Token: 0x06007725 RID: 30501 RVA: 0x0036EC98 File Offset: 0x0036CE98
		internal uint GetCRC()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(this.NoCrawl.ToString());
			stringBuilder.Append(this.ReadSecurity.ToString());
			stringBuilder.Append(this.GetDefaultViewItemUrl());
			stringBuilder.Append(this.UseFormsForDisplay.ToString());
			stringBuilder.Append(this.DraftVersionVisibility.ToString());
			try
			{
				foreach (object obj in this.Fields)
				{
					SPField spfield = (SPField)obj;
					if (spfield.NoCrawl)
					{
						stringBuilder.Append(spfield.Id.ToString("N"));
					}
				}
			}
			catch (OutOfMemoryException)
			{
				throw;
			}
			stringBuilder.Append(this.SearchVersion.ToString(CultureInfo.InvariantCulture));
			return (uint)stringBuilder.ToString().GetHashCode();
		}

		// Token: 0x06007726 RID: 30502 RVA: 0x0036EDB8 File Offset: 0x0036CFB8
		internal static bool IsViewExcluded(SPView spView)
		{
			return spView.PersonalView || spView.Hidden;
		}

		// Token: 0x06007727 RID: 30503 RVA: 0x0036EDCC File Offset: 0x0036CFCC
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		internal void Search_GetXml(XmlTextWriter w)
		{
			if (!SPKillSwitch.IsActivated(SPList.s_guidThrowForNoIndexableContent, "9/25/2017", "CPS - throw for non-indexable content"))
			{
				bool flag = false;
				if (this.Hidden)
				{
					ULS.SendTraceTag(24949847U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "The list with ID {0} is hidden. Send empty xml.", new object[] { this.ID.ToString("B") });
					flag = true;
				}
				else if (this.NoCrawl)
				{
					ULS.SendTraceTag(24949848U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "The list with ID {0} is set with NoCrawl = true. Send empty xml.", new object[] { this.ID.ToString("B") });
					flag = true;
				}
				if (flag)
				{
					if (!SPKillSwitch.IsActivated(SPList.s_guidSendDoNotCrawlForNoIndexableContent, "10/19/2017", "CPS - send do not crawl for non-indexable content"))
					{
						w.WriteStartElement("DoNotCrawl");
						w.WriteEndElement();
						return;
					}
					throw new SPException("The list is set with NoCrawl = true, should not be crawled.", -2130575225);
				}
			}
			w.WriteStartElement("List");
			w.WriteStartElement("Metadata");
			bool flag2 = this.AnonymousPermMask64 != SPBasePermissions.EmptyMask;
			bool flag3 = (this.AnonymousPermMask64 & SPBasePermissions.ViewListItems) != SPBasePermissions.EmptyMask;
			SPBasePermissions anonymousPermMask = this.AnonymousPermMask64;
			w.WriteAttributeString("ID", this.ID.ToString("B"));
			w.WriteAttributeString("LastModified", this.LastItemModifiedDate.ToString("u", CultureInfo.InvariantCulture));
			Guid guid = new Guid("17ce30d6-5be7-4b66-8ca8-a2b0b0683cc5");
			if (!SPKillSwitch.IsActivated(guid, "02/05/2018", "CPS - Send title and description with LCID check "))
			{
				w.WriteAttributeString("Title", this.TitleNoResource);
				w.WriteAttributeString("Description", this.DescriptionNoResource);
			}
			else
			{
				w.WriteAttributeString("Title", this.Title);
				w.WriteAttributeString("Description", this.Description);
			}
			bool flag4 = !(this.ParentWeb.Site.WebApplication is SPAdministrationWebApplication) && this.ParentWeb.Site.WebApplication.IsAnonymousEnabledOnAnyZone() && SPSecurity.WebConfigAllowsAnonymous;
			w.WriteAttributeString("DefaultTitle", (!this.HasUpdatedTitle).ToString());
			w.WriteAttributeString("BaseType", this.BaseType.ToString());
			w.WriteAttributeString("BaseTemplate", this.BaseTemplate.ToString());
			w.WriteAttributeString("DefaultViewUrl", (this.DefaultViewUrl == null) ? this.RootFolderUrl : this.DefaultViewUrl);
			w.WriteAttributeString("DefaultViewItemUrl", this.GetDefaultViewItemUrl());
			w.WriteAttributeString("RootFolder", this.RootFolder.Url);
			w.WriteAttributeString("RootFolderId", this.RootFolder.UniqueId.ToString("B"));
			w.WriteAttributeString("Author", this.GetListAuthor());
			w.WriteAttributeString("ItemCount", this.ItemCount.ToString(CultureInfo.InvariantCulture));
			w.WriteAttributeString("ReadSecurity", this.ReadSecurity.ToString(CultureInfo.InvariantCulture));
			if (flag4)
			{
				w.WriteAttributeString("AllowAnonymousAccess", flag2.ToString());
				w.WriteAttributeString("AnonymousViewListItems", flag3.ToString());
				w.WriteAttributeString("AnonymousPermMask", anonymousPermMask.ToString("d"));
			}
			else
			{
				w.WriteAttributeString("AllowAnonymousAccess", false.ToString());
				w.WriteAttributeString("AnonymousViewListItems", false.ToString());
				w.WriteAttributeString("AnonymousPermMask", SPBasePermissions.EmptyMask.ToString("d"));
			}
			w.WriteAttributeString("AnonymousPermMaskRaw", this.AnonymousPermMask64.ToString("d"));
			w.WriteAttributeString("CRC", this.GetCRC().ToString(CultureInfo.InvariantCulture));
			w.WriteAttributeString("NoIndex", this.NoCrawl.ToString());
			w.WriteAttributeString("UseFormsForDisplay", this.UseFormsForDisplay.ToString());
			w.WriteAttributeString("CrawlNonDefaultViews", this.CrawlNonDefaultViews.ToString());
			using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
			{
				w.WriteAttributeString("ScopeID", this.RoleAssignments.Id.ToString("B"));
			}
			if (this.IrmEnabled && !this.IrmExpire)
			{
				w.WriteAttributeString("IsIRMProtected", true.ToString());
				w.WriteAttributeString("IRMPolicyTitle", this.InformationRightsManagementSettings.PolicyTitle);
			}
			SPGlobal.SearchXMLHelper.WriteIndexedProperties(w, this.IndexedRootFolderPropertyKeys, this.RootFolder.Properties);
			w.WriteEndElement();
			using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
			{
				w.WriteStartElement("ACL");
				this.RoleAssignments.GetXml(w, SPRoleAssignmentCollection.GetXmlFlags.IncludeDenyMask);
				w.WriteEndElement();
			}
			w.WriteStartElement("Views");
			foreach (object obj in this.Views)
			{
				SPView spview = (SPView)obj;
				try
				{
					if (!SPList.IsViewExcluded(spview))
					{
						string url = spview.Url;
						string text = spview.ID.ToString("B");
						string title = spview.Title;
						bool allowedInRootOfList = spview.AllowedInRootOfList;
						w.WriteStartElement("View");
						w.WriteAttributeString("URL", url);
						w.WriteAttributeString("ID", text);
						w.WriteAttributeString("Title", title);
						w.WriteAttributeString("AllowedInRoot", allowedInRootOfList.ToString());
						w.WriteEndElement();
					}
				}
				catch (OutOfMemoryException)
				{
					throw;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(18216929U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Exception writing view XML in GetListXml for list ID={0}. {1}", new object[]
					{
						this.ID.ToString("B"),
						ex
					});
				}
			}
			w.WriteEndElement();
			w.WriteStartElement("Schema");
			foreach (object obj2 in this.Fields)
			{
				SPField spfield = (SPField)obj2;
				bool flag5 = this.BaseType == SPBaseType.Survey && !spfield.FromBaseType;
				if ((!spfield.Hidden && !spfield.NoCrawl) || spfield.InternalName == "AccessPolicy")
				{
					w.WriteStartElement("Field");
					w.WriteAttributeString("Name", spfield.InternalName);
					w.WriteAttributeString("Title", spfield.Title);
					w.WriteAttributeString("ID", spfield.Id.ToString("N"));
					w.WriteAttributeString("SourceId", spfield.SourceId);
					w.WriteAttributeString("Indexed", spfield.Indexed.ToString());
					if (spfield.Type == SPFieldType.Invalid)
					{
						try
						{
							w.WriteAttributeString("Type", spfield.FieldTypeDefinition.BaseRenderingTypeName);
							w.WriteAttributeString("TypeAsString", spfield.TypeAsString);
							goto IL_076E;
						}
						catch
						{
							w.WriteAttributeString("Type", spfield.Type.ToString());
							goto IL_076E;
						}
						goto IL_0740;
					}
					goto IL_0740;
					IL_076E:
					SPFieldMultiLineText spfieldMultiLineText = spfield as SPFieldMultiLineText;
					if (spfieldMultiLineText != null && spfieldMultiLineText.RichText)
					{
						w.WriteAttributeString("IsRichText", true.ToString());
					}
					w.WriteAttributeString("IsMultiValued", spfield.IsMultiValued.ToString());
					w.WriteEndElement();
					continue;
					IL_0740:
					w.WriteAttributeString("Type", spfield.Type.ToString());
					w.WriteAttributeString("IsSurveyQuestion", flag5.ToString());
					goto IL_076E;
				}
			}
			w.WriteEndElement();
			w.WriteEndElement();
		}

		// Token: 0x06007728 RID: 30504 RVA: 0x0036F670 File Offset: 0x0036D870
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		internal void Search_GetItemXml(XmlTextWriter w, string uniqueId, bool securityOnly, bool removeInvalidXmlChars)
		{
			w.WriteStartElement("Item");
			SPListItem splistItem = this.Search_GetItemByUniqueId(new Guid(uniqueId), securityOnly);
			if (splistItem != null)
			{
				w.WriteStartElement("Metadata");
				w.WriteStartElement("Scope".ToLower(CultureInfo.InvariantCulture));
				bool flag = false;
				using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
				{
					SPRoleAssignmentCollection roleAssignments = splistItem.RoleAssignments;
					w.WriteAttributeString("ID".ToLowerInvariant(), roleAssignments.Id.ToString("B"));
					roleAssignments.GetXml(w, SPRoleAssignmentCollection.GetXmlFlags.IncludeDenyMask);
					flag = true;
				}
				if (!flag)
				{
					w.WriteAttributeString("ID".ToLower(CultureInfo.InvariantCulture), string.Empty);
				}
				w.WriteEndElement();
				w.WriteEndElement();
				XmlHelperFlags xmlHelperFlags = XmlHelperFlags.SkipFieldsWithInvalidName | XmlHelperFlags.ForceBrowserRender | XmlHelperFlags.IncludeDenyMask | XmlHelperFlags.TrimScopes;
				xmlHelperFlags = xmlHelperFlags.SetFlag(XmlHelperFlags.AllowRichText, true);
				xmlHelperFlags = xmlHelperFlags.SetFlag(XmlHelperFlags.RemoveInvalidXmlChars, removeInvalidXmlChars);
				using (SPChunkedStringBuffer xmlInternal = splistItem.GetXmlInternal(xmlHelperFlags))
				{
					xmlInternal.WriteRaw(w);
				}
			}
			w.WriteEndElement();
		}

		// Token: 0x06007729 RID: 30505 RVA: 0x0036F790 File Offset: 0x0036D990
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		internal void Search_GetAttachmentsXml(XmlTextWriter w, string uniqueId)
		{
			w.WriteStartElement("Item");
			SPListItem splistItem = this.Search_GetItemByUniqueId(new Guid(uniqueId), false);
			if (splistItem != null)
			{
				w.WriteAttributeString("Count", splistItem.Attachments.Count.ToString());
				for (int i = 0; i < splistItem.Attachments.Count; i++)
				{
					w.WriteStartElement("Attachment");
					w.WriteAttributeString("URL", splistItem.Attachments.UrlPrefix + splistItem.Attachments[i]);
					w.WriteEndElement();
				}
			}
			w.WriteEndElement();
		}

		// Token: 0x0600772A RID: 30506 RVA: 0x0036F8CC File Offset: 0x0036DACC
		internal bool RenderListData(XsltListViewWebPart xslWebPart, SPView view, TextWriter output)
		{
			if (xslWebPart == null || view == null || output == null)
			{
				return false;
			}
			IEnumerator<IHierarchyQueryNode> hierarchyNodes = null;
			bool flag = false;
			bool flag2 = xslWebPart.ShouldRenderAsParentHierarchy && xslWebPart.GridDataSerializer != null;
			if (flag2)
			{
				int num = SPRequestParameterUtility.GetValue<int>(xslWebPart.CurrentContext.Request, "FirstRow");
				if (num < 1)
				{
					num = 1;
				}
				hierarchyNodes = xslWebPart.GridDataSerializer.GetHierarchyQueryInterface().GetPagedHierachyRows(num - 1, (int)view.RowLimit).GetEnumerator();
			}
			SPListNavigator navigator = xslWebPart.SingleDataSource.GetXPathNavigator() as SPListNavigator;
			XmlDocument xmlDocument = null;
			output.Write("{ \"Row\" : \n");
			if (navigator == null || navigator.ListItems == null || (navigator.ListItems.Count == 0 && (!xslWebPart.IsModernUI || SPKillSwitch.IsActivated(SPList.s_guidSupportIncrementalFetch, "2/10/2016", "Support Incremental Fetch"))))
			{
				output.Write("[]");
				if (xslWebPart.ParameterValues.GetAt(DataFormWebPart.DVT_FILTERLINK) != null)
				{
					output.Write(",\"FilterLink\" : \"");
					output.Write(xslWebPart.ParameterValues.GetAt(DataFormWebPart.DVT_FILTERLINK));
					output.Write("\"");
				}
				if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.OneDriveNext))
				{
					output.Write(",");
					this.RenderFolderPermissions(xslWebPart.RootFolderPath, output);
				}
				this.AddFilterFields(xslWebPart, output);
			}
			else
			{
				output.Write("[");
				Dictionary<int, int> idToRowIndexMap = null;
				if (xslWebPart.ShouldRenderAsParentHierarchy)
				{
					idToRowIndexMap = new Dictionary<int, int>();
					int num2 = -1;
					for (int i = 0; i < navigator.AttributeNames.Count; i++)
					{
						if (((SchemaFieldInfo)navigator.AttributeNames[i]).spField.Id == SPBuiltInFieldId.ID)
						{
							num2 = i;
							break;
						}
					}
					if (num2 < 0)
					{
						throw new InvalidOperationException("Can't create a hierarchy list without the ID field.");
					}
					for (int j = 0; j < navigator.ListItems.Count; j++)
					{
						navigator._rowIndex = j;
						idToRowIndexMap.Add(Convert.ToInt32(navigator.GetRowValue(num2), CultureInfo.InvariantCulture), j);
					}
				}
				Func<bool> func;
				if (hierarchyNodes == null)
				{
					func = delegate
					{
						if (navigator._rowIndex + 1 < navigator.ListItems.Count)
						{
							navigator._rowIndex++;
							return true;
						}
						return false;
					};
				}
				else
				{
					func = delegate
					{
						if (hierarchyNodes.MoveNext())
						{
							navigator._rowIndex = idToRowIndexMap[(int)hierarchyNodes.Current.Key];
							return true;
						}
						return false;
					};
				}
				Func<bool> func2 = func;
				PageImpressionList pageImpressionList = xslWebPart.AddPageImpressionList();
				string text = null;
				string text2 = null;
				bool flag3 = false;
				if (this.PageImpressionManager == null)
				{
					this.PageImpressionManager = PageImpressionManager.GetCurrent(xslWebPart.Page);
				}
				if (this.PageImpressionManager != null && this.PageImpressionManager.Page != null)
				{
					flag3 = this.PageImpressionManager.Page.IsPaging();
					text2 = this.PageImpressionManager.Page.PageCorrelationId.ToString();
					text = this.PageImpressionManager.Page.BasePageCorrelationId.ToString();
				}
				bool flag4 = true;
				navigator._rowIndex = -1;
				navigator._groupIndex = 0;
				bool flag5 = !this.ShowStubFiles && xslWebPart.IsModernUI && !SPRequestParameterUtility.GetValue<bool>(xslWebPart.CurrentContext.Request, "ShowStubFiles");
				while (func2())
				{
					if (!flag5 || !navigator.IsStubFile())
					{
						PageImpressionListItem pageImpressionListItem = null;
						if (pageImpressionList != null)
						{
							pageImpressionListItem = pageImpressionList.AddListItem();
						}
						if (flag4)
						{
							output.WriteLine("{");
						}
						else
						{
							output.WriteLine(",{");
						}
						if (navigator._dsManager._groupInfo != null)
						{
							if (navigator.IsRowNewGroup(navigator._dsManager._groupInfo, navigator._dsManager._groupName))
							{
								navigator._groupIndex++;
								navigator._groupIndex2 = 1;
							}
							else if (navigator.IsRowNewGroup(navigator._dsManager._groupInfo2, navigator._dsManager._groupName2))
							{
								navigator._groupIndex2++;
							}
						}
						if (hierarchyNodes != null)
						{
							output.WriteLine("\"{0}\": \"{1}\",", JsonWriter.EscapeJScriptString("outlineLevel"), JsonWriter.EscapeJScriptString(hierarchyNodes.Current.OutlineLevel.ToString(CultureInfo.InvariantCulture)));
							if (hierarchyNodes.Current.IsParent)
							{
								output.WriteLine("\"{0}\": \"{1}\",", JsonWriter.EscapeJScriptString("isParent"), JsonWriter.EscapeJScriptString("1"));
							}
							if (hierarchyNodes.Current.ParentKey != null)
							{
								output.WriteLine("\"{0}\": \"{1}\",", JsonWriter.EscapeJScriptString("parentID"), JsonWriter.EscapeJScriptString(hierarchyNodes.Current.ParentKey.ToString()));
							}
							if (hierarchyNodes.Current.OutlineLevel > 1)
							{
								flag = true;
							}
						}
						bool flag6 = false;
						string text3 = string.Empty;
						string text4 = string.Empty;
						ArrayList arrayList = new ArrayList(SPExternalList.AdditionalExternalListField.Keys);
						int k = 0;
						while (k < navigator.AttributeNames.Count)
						{
							SchemaFieldInfo schemaFieldInfo = (SchemaFieldInfo)navigator.AttributeNames[k];
							SPField spField = schemaFieldInfo.spField;
							string text5 = string.Empty;
							string fieldName = schemaFieldInfo.fieldName;
							try
							{
								if (spField == null || schemaFieldInfo.spField is SPBusinessDataField || spField.Type != SPFieldType.Invalid || !string.IsNullOrEmpty(spField.JSLink))
								{
									if (spField != null && spField.HasJSonRenderer && !schemaFieldInfo.bDotField && schemaFieldInfo.virtualField == VirtualFieldType.None && !spField.IsStrFileRef && !(spField is SPFieldModStat))
									{
										spField.IsXLVWPRendering = true;
										SPFieldUser spfieldUser = spField as SPFieldUser;
										if (spfieldUser != null)
										{
											spfieldUser.m_listItems = navigator.ListItems;
											spfieldUser.m_rowIndex = navigator._rowIndex;
											spfieldUser.m_fieldIndex = schemaFieldInfo.fieldIndex;
										}
										object rowValue = navigator.GetRowValue(schemaFieldInfo);
										output.WriteLine("\"{0}\": {1}{2}", JsonWriter.EscapeJScriptString(schemaFieldInfo.fieldName), spField.RenderFieldValueAsJson(rowValue), (k < navigator.AttributeNames.Count - 1 || pageImpressionListItem != null) ? "," : string.Empty);
										if (pageImpressionListItem != null)
										{
											pageImpressionListItem.AddField(schemaFieldInfo.fieldName, rowValue);
										}
										goto IL_08D5;
									}
									text5 = schemaFieldInfo.fieldRenderer.RenderField(schemaFieldInfo, navigator);
									if (spField != null && spField.ParentList is SPDocumentLibrary && spField.InternalName == "FileLeafRef" && spField.Title == "Name" && Microsoft.SharePoint.Utilities.SPUtility.NeedsClientFileRestore(text5))
									{
										text5 = Microsoft.SharePoint.Utilities.SPUtility.GetOriginalClientFilename(text5, false);
									}
								}
								else
								{
									if (xmlDocument == null)
									{
										string text6 = this.RenderAsHtml(new SPQuery(view), view, view.InternalName, true, false, false, false, true, true);
										xmlDocument = new XmlDocument();
										using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(text6)))
										{
											xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
											xmlDocument.Load(xmlTextReader);
										}
									}
									string text7 = string.Empty;
									if (this.HasExternalDataSource)
									{
										text7 = navigator.ListItems[navigator._rowIndex].m_bdcid;
									}
									else
									{
										text7 = navigator.ListItems[navigator._rowIndex].ID.ToString(NumberFormatInfo.InvariantInfo);
									}
									XmlNode xmlNode = xmlDocument.SelectSingleNode(string.Concat(new string[]
									{
										"rows/row/field[@name='",
										schemaFieldInfo.spField.InternalName,
										"' and @rowid='",
										text7,
										"']"
									}));
									text5 = xmlNode.InnerText;
								}
							}
							catch (Exception)
							{
								text5 = string.Empty;
							}
							goto IL_0847;
							IL_08D5:
							k++;
							continue;
							IL_0847:
							if (pageImpressionListItem != null)
							{
								pageImpressionListItem.AddField(fieldName, text5);
							}
							if (this.HasExternalDataSource)
							{
								if (fieldName == "BdcIdentity")
								{
									text4 = text5;
								}
								else
								{
									if (!flag6)
									{
										flag6 = true;
										text3 = text5;
									}
									arrayList.Remove(fieldName);
									text5 = this.GetValueForAdditionalExternalListField(fieldName, text4, text5);
								}
							}
							output.WriteLine("\"{0}\": \"{1}\"{2}", JsonWriter.EscapeJScriptString(fieldName), JsonWriter.EscapeJScriptString(text5), (k < navigator.AttributeNames.Count - 1 || pageImpressionListItem != null) ? "," : string.Empty);
							goto IL_08D5;
						}
						if (pageImpressionListItem != null)
						{
							output.WriteLine("\"{0}\": \"{1}\"", JsonWriter.EscapeJScriptString("piCD"), JsonWriter.EscapeJScriptString(pageImpressionListItem.GetItemClickData()));
							if (flag3 && !string.IsNullOrEmpty(text2))
							{
								output.WriteLine(",");
								output.WriteLine("\"{0}\": \"{1}\"", JsonWriter.EscapeJScriptString("piPC"), JsonWriter.EscapeJScriptString(text2));
							}
						}
						if (this.HasExternalDataSource)
						{
							int count = arrayList.Count;
							if (count > 0)
							{
								output.WriteLine(",");
								for (int l = 0; l < count; l++)
								{
									string text8 = (string)arrayList[l];
									string valueForAdditionalExternalListField = this.GetValueForAdditionalExternalListField(text8, text4, text3);
									output.WriteLine("\"{0}\": \"{1}\"{2}", JsonWriter.EscapeJScriptString(text8), JsonWriter.EscapeJScriptString(valueForAdditionalExternalListField), (l < count - 1) ? "," : string.Empty);
								}
							}
						}
						output.WriteLine("}");
						flag4 = false;
					}
				}
				output.Write("],");
				xslWebPart.PostQueryPagingProcess();
				int num3;
				if (!flag2)
				{
					num3 = Convert.ToInt32(xslWebPart._firstRow, CultureInfo.InvariantCulture);
				}
				else
				{
					num3 = SPRequestParameterUtility.GetValue<int>(xslWebPart.CurrentContext.Request, "FirstRow");
				}
				if (num3 < 1)
				{
					num3 = 1;
				}
				if (flag2 && xslWebPart.GridDataSerializer.ExplicitRowFilterCount.Value < num3)
				{
					num3 = 1;
				}
				output.WriteLine("\"FirstRow\" : {0},", num3);
				if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.OneDriveNext))
				{
					this.RenderFolderPermissions(xslWebPart.RootFolderPath, output);
					output.Write(",");
					if (!SPKillSwitch.IsActivated(SPList.s_guidReturnRootFolderExist, "4/30/2017", "Return RowLimit") && this.m_bBadRootFolder)
					{
						output.WriteLine("\"RootFolderNotExist\" : true,");
					}
				}
				int num5;
				if (!flag2)
				{
					XmlNode xmlNode2 = xslWebPart.ListViewXmlDom.SelectSingleNode("Query/GroupBy[@Collapse='TRUE']");
					int num4 = ((navigator._groupIndex == 0 || xmlNode2 == null || this.HasExternalDataSource) ? navigator.RowCount : navigator._groupIndex);
					num5 = num3 + num4 - 1;
					if (this.BaseTemplate == SPListTemplateType.DiscussionBoard && view.IncludeRootFolder)
					{
						num5--;
					}
				}
				else
				{
					num5 = Math.Min(num3 + (int)view.RowLimit - 1, xslWebPart.GridDataSerializer.ExplicitRowFilterCount.Value);
				}
				if (!SPKillSwitch.IsActivated(SPList.s_guidReturnPageLimit, "3/10/2017", "Return RowLimit"))
				{
					output.WriteLine("\"LastRow\" : {0},", num5);
					output.WriteLine("\"RowLimit\" : {0}", view.RowLimit);
				}
				else
				{
					output.WriteLine("\"LastRow\" : {0}", num5);
				}
				StringBuilder stringBuilder = new StringBuilder();
				StringBuilder stringBuilder2 = new StringBuilder();
				string currentFilterOperationsQString = xslWebPart.CurrentFilterOperationsQString;
				string text9 = ((!SPKillSwitch.IsActivated(SPList.s_guidReturnFilterQueryString, "4/17/2017", "Return filter querystring.")) ? xslWebPart.CurrentMultiFilterQString : string.Empty);
				string text10 = null;
				if (flag2 && HttpContext.Current != null)
				{
					text10 = string.Format(CultureInfo.InvariantCulture, "SortField={0}&SortDir={1}&", new object[]
					{
						SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "SortField"),
						SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "SortDir")
					});
				}
				string remoteListQueryStringParameters = Microsoft.SharePoint.Utilities.SPUtility.GetRemoteListQueryStringParameters(true, true);
				if (num3 > 1 && !flag2)
				{
					output.Write(",\"PrevHref\" : \"");
					stringBuilder.Append(xslWebPart._pagePath);
					stringBuilder.Append("?");
					stringBuilder.Append(xslWebPart.ParameterValues.GetAt(DataFormWebPart.DVT_PREVPAGEDATA));
					xslWebPart.SetShowWebPart(out stringBuilder2);
					if (stringBuilder2 != null)
					{
						stringBuilder.Append(stringBuilder2.ToString());
					}
					stringBuilder.Append("&PageFirstRow=");
					int num6 = num3 - (int)((xslWebPart.RealRowLimit > 0U) ? xslWebPart.RealRowLimit : view.RowLimit);
					if (num6 <= 0)
					{
						num6 = 1;
					}
					stringBuilder.Append(num6);
					stringBuilder.Append("&");
					if ((!SPRequestModule.IsCsomRestRequest(HttpContext.Current) || VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SPListPerfForOneDriveNext)) && !string.IsNullOrEmpty(currentFilterOperationsQString))
					{
						stringBuilder.Append(currentFilterOperationsQString + "&");
					}
					else if (!string.IsNullOrEmpty(text9) && SPRequestModule.IsCsomRestRequest(HttpContext.Current))
					{
						stringBuilder.Append(text9 + "&");
					}
					stringBuilder.Append("View=");
					stringBuilder.Append(view.ID);
					if (!string.IsNullOrEmpty(text))
					{
						stringBuilder.Append("&");
						stringBuilder.Append("BpId");
						stringBuilder.Append("=");
						stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(text));
					}
					if (this.HasExternalDataSource)
					{
						if (!string.IsNullOrWhiteSpace(xslWebPart.ParameterValues.GetAt("dvt_sortdir")))
						{
							string text11 = xslWebPart.ParameterValues.GetAt("dvt_sortdir");
							if (text11.Equals(BaseXsltListWebPart.DESCENDING, StringComparison.OrdinalIgnoreCase))
							{
								text11 = BaseXsltListWebPart.DESC;
							}
							else if (text11.Equals(BaseXsltListWebPart.ASCENDING, StringComparison.OrdinalIgnoreCase))
							{
								text11 = BaseXsltListWebPart.ASC;
							}
							stringBuilder.AppendFormat("&{0}={1}", BaseXsltListWebPart.SORTDIR, text11);
						}
						if (!string.IsNullOrWhiteSpace(xslWebPart.ParameterValues.GetAt("dvt_sortfield")))
						{
							stringBuilder.AppendFormat("&{0}={1}", BaseXsltListWebPart.SORTFIELD, xslWebPart.ParameterValues.GetAt("dvt_sortfield"));
						}
					}
					if (remoteListQueryStringParameters != null)
					{
						stringBuilder.Append(remoteListQueryStringParameters);
					}
					output.Write(JsonWriter.EscapeJScriptString(stringBuilder.ToString()));
					output.Write("\"\n");
				}
				else if (num3 > 1 && flag2)
				{
					output.Write(",\"PrevHref\" : \"");
					stringBuilder.Append(xslWebPart._pagePath);
					stringBuilder.Append("?FirstRow=");
					stringBuilder.Append(Math.Max((long)num3 - (long)((ulong)view.RowLimit), 1L));
					if (!string.IsNullOrEmpty(text))
					{
						stringBuilder.Append("&");
						stringBuilder.Append("BpId");
						stringBuilder.Append("=");
						stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(text));
					}
					stringBuilder.Append("&");
					stringBuilder.Append(currentFilterOperationsQString);
					stringBuilder.Append(text10);
					if (remoteListQueryStringParameters != null)
					{
						stringBuilder.Append(remoteListQueryStringParameters);
					}
					output.Write(JsonWriter.EscapeJScriptString(stringBuilder.ToString()));
					output.Write("\"\n");
				}
				if (xslWebPart.ParameterValues.GetAt(DataFormWebPart.DVT_NEXTPAGEDATA) != null && view.Paged && !flag2)
				{
					stringBuilder = new StringBuilder();
					output.Write(",\"NextHref\" : \"");
					stringBuilder.Append(xslWebPart._pagePath);
					stringBuilder.Append("?");
					stringBuilder.Append(xslWebPart.ParameterValues.GetAt(DataFormWebPart.DVT_NEXTPAGEDATA));
					if (stringBuilder2 != null)
					{
						stringBuilder.Append(stringBuilder2.ToString());
					}
					stringBuilder.Append("&PageFirstRow=");
					int num7 = num5 + 1;
					stringBuilder.Append(num7);
					stringBuilder.Append("&");
					if ((!SPRequestModule.IsCsomRestRequest(HttpContext.Current) || VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SPListPerfForOneDriveNext)) && !string.IsNullOrEmpty(currentFilterOperationsQString))
					{
						stringBuilder.Append(currentFilterOperationsQString + "&");
					}
					else if (!string.IsNullOrEmpty(text9) && SPRequestModule.IsCsomRestRequest(HttpContext.Current))
					{
						stringBuilder.Append(text9 + "&");
					}
					stringBuilder.Append("View=");
					stringBuilder.Append(view.ID);
					if (!string.IsNullOrEmpty(text))
					{
						stringBuilder.Append("&");
						stringBuilder.Append("BpId");
						stringBuilder.Append("=");
						stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(text));
					}
					if (this.HasExternalDataSource)
					{
						if (!string.IsNullOrWhiteSpace(xslWebPart.ParameterValues.GetAt("dvt_sortdir")))
						{
							string text12 = xslWebPart.ParameterValues.GetAt("dvt_sortdir");
							if (text12.Equals(BaseXsltListWebPart.DESCENDING, StringComparison.OrdinalIgnoreCase))
							{
								text12 = BaseXsltListWebPart.DESC;
							}
							else if (text12.Equals(BaseXsltListWebPart.ASCENDING, StringComparison.OrdinalIgnoreCase))
							{
								text12 = BaseXsltListWebPart.ASC;
							}
							stringBuilder.AppendFormat("&{0}={1}", BaseXsltListWebPart.SORTDIR, text12);
						}
						if (!string.IsNullOrWhiteSpace(xslWebPart.ParameterValues.GetAt("dvt_sortfield")))
						{
							stringBuilder.AppendFormat("&{0}={1}", BaseXsltListWebPart.SORTFIELD, xslWebPart.ParameterValues.GetAt("dvt_sortfield"));
						}
					}
					if (remoteListQueryStringParameters != null)
					{
						stringBuilder.Append(remoteListQueryStringParameters);
					}
					output.Write(JsonWriter.EscapeJScriptString(stringBuilder.ToString()));
					output.Write("\"\n");
				}
				else if (flag2 && num5 != xslWebPart.GridDataSerializer.ExplicitRowFilterCount.Value && view.Paged)
				{
					stringBuilder = new StringBuilder();
					output.Write(",\"NextHref\" : \"");
					stringBuilder.Append(xslWebPart._pagePath);
					stringBuilder.Append("?FirstRow=");
					stringBuilder.Append(num5 + 1);
					if (!string.IsNullOrEmpty(text))
					{
						stringBuilder.Append("&");
						stringBuilder.Append("BpId");
						stringBuilder.Append("=");
						stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(text));
					}
					stringBuilder.Append("&");
					stringBuilder.Append(currentFilterOperationsQString);
					stringBuilder.Append(text10);
					if (remoteListQueryStringParameters != null)
					{
						stringBuilder.Append(remoteListQueryStringParameters);
					}
					output.Write(JsonWriter.EscapeJScriptString(stringBuilder.ToString()));
					output.Write("\"\n");
				}
				if (xslWebPart.ParameterValues.GetAt(DataFormWebPart.DVT_FILTERLINK) != null)
				{
					output.Write(",\"FilterLink\" : \"");
					output.Write(JsonWriter.EscapeJScriptString(xslWebPart.ParameterValues.GetAt(DataFormWebPart.DVT_FILTERLINK)));
					output.Write("\"\n");
				}
				if (xslWebPart.ParameterValues.GetAt("dvt_sortfield") != null)
				{
					output.Write(",\"SortField\" : \"");
					output.Write(JsonWriter.EscapeJScriptString(xslWebPart.ParameterValues.GetAt("dvt_sortfield")));
					output.Write("\"\n");
				}
				this.AddFilterFields(xslWebPart, output);
				if (xslWebPart.ParameterValues.GetAt("dvt_sortdir") != null)
				{
					output.Write(",\"SortDir\" : \"");
					output.Write(JsonWriter.EscapeJScriptString(xslWebPart.ParameterValues.GetAt("dvt_sortdir")));
					output.Write("\"\n");
				}
				output.Write(",\"ForceNoHierarchy\" : \"");
				output.Write((!flag2) ? "1" : "");
				output.Write("\"\n");
				output.Write(",\"HierarchyHasIndention\" : \"");
				output.Write(flag ? "1" : "");
				output.Write("\"\n");
			}
			if (Microsoft.SharePoint.Utilities.SPUtility.IsCompatibilityLevel15Up && this.CurrentFolderId != 0)
			{
				output.Write(",\"FolderId\" : \"");
				output.Write(this.CurrentFolderId.ToString());
				output.Write("\"\n");
			}
			if (!SPKillSwitch.IsActivated(SPList.s_guidProgIdListContextInfo, "4/23/2018", "Add ProgId to ListContextInfo"))
			{
				string currentFolderProgId = this.CurrentFolderProgId;
				if (Microsoft.SharePoint.Utilities.SPUtility.IsCompatibilityLevel15Up && currentFolderProgId != null)
				{
					output.Write(",\"CurrentFolderProgId\" : \"");
					output.Write(currentFolderProgId);
					output.Write("\"\n");
				}
			}
			output.Write("\n}");
			return true;
		}

		// Token: 0x0600772B RID: 30507 RVA: 0x00370D5C File Offset: 0x0036EF5C
		private void AddFilterFields(BaseXsltListWebPart xslWebPart, TextWriter output)
		{
			string filterFields = xslWebPart.FilterFields;
			if (!string.IsNullOrEmpty(filterFields))
			{
				output.Write(",\"FilterFields\" : \"");
				output.Write(JsonWriter.EscapeJScriptString(filterFields));
				output.Write("\"\n");
			}
		}

		// Token: 0x0600772C RID: 30508 RVA: 0x00370D9C File Offset: 0x0036EF9C
		private string GetValueForAdditionalExternalListField(string fieldName, string bdcIdentity, string originalValue)
		{
			string text = originalValue;
			switch (fieldName)
			{
			case "ID":
				text = bdcIdentity;
				break;
			case "ContentTypeId":
				text = "0x0";
				break;
			case "ContentType":
				text = "Item";
				break;
			case "PermMask":
				text = "0x" + ((ulong)this.EffectiveBasePermissionsForUI).ToString("x", NumberFormatInfo.InvariantInfo);
				break;
			case "FSObjType":
				text = "0";
				break;
			case "Attachments":
				text = "0";
				break;
			}
			return text;
		}

		// Token: 0x0600772D RID: 30509 RVA: 0x00370E9A File Offset: 0x0036F09A
		private string RenderListData(string viewXml, SPView view)
		{
			return this.RenderListData(viewXml, view, false, null, null, null);
		}

		// Token: 0x0600772E RID: 30510 RVA: 0x00370EA8 File Offset: 0x0036F0A8
		internal string RenderListData(string viewXml, SPView view, bool ecbMode, SPRenderListDataParameters parameters, SPRenderListDataOverrideParameters overrideParameters, TextWriter writer)
		{
			XsltListViewWebPart xsltListViewWebPart;
			return this.RenderListData(viewXml, view, ecbMode, parameters, overrideParameters, writer, out xsltListViewWebPart);
		}

		// Token: 0x170022D2 RID: 8914
		// (get) Token: 0x0600772F RID: 30511 RVA: 0x00370EC6 File Offset: 0x0036F0C6
		// (set) Token: 0x06007730 RID: 30512 RVA: 0x00370ECE File Offset: 0x0036F0CE
		internal bool ShowStubFiles { get; set; }

		// Token: 0x170022D3 RID: 8915
		// (get) Token: 0x06007731 RID: 30513 RVA: 0x00370ED7 File Offset: 0x0036F0D7
		// (set) Token: 0x06007732 RID: 30514 RVA: 0x00370EDF File Offset: 0x0036F0DF
		internal bool RequireFileRef { get; set; }

		// Token: 0x170022D4 RID: 8916
		// (get) Token: 0x06007733 RID: 30515 RVA: 0x00370EE8 File Offset: 0x0036F0E8
		// (set) Token: 0x06007734 RID: 30516 RVA: 0x00370EF0 File Offset: 0x0036F0F0
		internal string ViewId { get; set; }

		// Token: 0x170022D5 RID: 8917
		// (get) Token: 0x06007735 RID: 30517 RVA: 0x00370EF9 File Offset: 0x0036F0F9
		// (set) Token: 0x06007736 RID: 30518 RVA: 0x00370F01 File Offset: 0x0036F101
		internal bool IsXLVWPGroupRendering { get; set; }

		// Token: 0x170022D6 RID: 8918
		// (get) Token: 0x06007737 RID: 30519 RVA: 0x00370F0A File Offset: 0x0036F10A
		// (set) Token: 0x06007738 RID: 30520 RVA: 0x00370F12 File Offset: 0x0036F112
		internal bool ModernGroupInUTC { get; set; }

		// Token: 0x06007739 RID: 30521 RVA: 0x00370F1C File Offset: 0x0036F11C
		internal void RenderListDataAndSpotlight(string viewXml, SPView view, bool ecbMode, SPRenderListDataParameters parameters, TextWriter writer)
		{
			writer.Write("{");
			SPList.WriteJSONKeyValuePair(writer, "wpq", "", false, false);
			SPList.WriteJSONKeyValuePair(writer, "Templates", "{}", true, false);
			writer.Write("\"ListData\":");
			XsltListViewWebPart xsltListViewWebPart;
			this.RenderListData(viewXml, view, ecbMode, parameters, null, writer, out xsltListViewWebPart);
			writer.Write(",");
			this.RenderSpotlightInfo(writer, view, this.CurrentFolderId);
			writer.Write("}");
		}

		// Token: 0x0600773A RID: 30522 RVA: 0x00370FA0 File Offset: 0x0036F1A0
		private string RenderListData(string viewXml, SPView view, bool ecbMode, SPRenderListDataParameters parameters, SPRenderListDataOverrideParameters overrideParameters, TextWriter writer, out XsltListViewWebPart xslWebPart)
		{
			SPWeb web = this.Lists.Web;
			xslWebPart = this.InstantiateViewWithProperty(view, web, viewXml, this.RequireFileRef, parameters != null && parameters.ReplaceGroup, parameters != null && parameters.AddRequiredFields);
			xslWebPart.ClientRender = true;
			xslWebPart.RenderDataFromDataSource = true;
			xslWebPart.ecbmode = ecbMode;
			xslWebPart.RenderListDataParameters = parameters;
			if (overrideParameters != null)
			{
				xslWebPart.RenderListDataOverrideParameters = overrideParameters;
			}
			IDataSource dataSource = xslWebPart.GetDataSource();
			if (dataSource != null)
			{
				this.IsXLVWPGroupRendering = xslWebPart.GroupCollapse && view != null && !view.IsGroupRender;
				if (!SPKillSwitch.IsActivated(SPList.s_guidSetListGroupingFlag, "10/10/2017", "Set List Grouping flag"))
				{
					this.ModernGroupInUTC = xslWebPart.ModernGroupInUTC;
				}
				SPDataSource spdataSource = dataSource as SPDataSource;
				if (spdataSource != null)
				{
					if (!string.IsNullOrEmpty(view.OverrideSelectCommand))
					{
						spdataSource.SelectCommand = view.OverrideSelectCommand;
						spdataSource.Scope = view.Scope;
						xslWebPart.HasOverrideSelectCommand = true;
					}
					if (!SPKillSwitch.IsActivated(SPList.s_guidSingleItemQueryBypassThrottle, "6/1/2016", "Bypass lookup field throttle") && this.m_singleItemQueryItemId != 0)
					{
						spdataSource.SelectParameters.Add("ListItemId", this.m_singleItemQueryItemId.ToString());
						spdataSource.DataSourceMode = SPDataSourceMode.ListItem;
						spdataSource.DataViewRender = true;
						this.m_singleItemQueryItemId = 0;
					}
				}
			}
			xslWebPart.ResolveQueryStringsToParameterValues();
			if (!SPKillSwitch.IsActivated(SPList.s_guidNoLocForModernListGetData, "01/23/2018", "Don't do resolve for REST") && !this.RequireFileRef)
			{
				xslWebPart.ResolveParameterBindingsToParameterValues(false);
			}
			if (xslWebPart.ShouldRenderAsParentHierarchy)
			{
				xslWebPart.EnsureJSonObject();
			}
			return this.RenderListDataPrivate(xslWebPart, view, writer);
		}

		// Token: 0x0600773B RID: 30523 RVA: 0x00371140 File Offset: 0x0036F340
		public string RenderAsHtml(SPQuery query)
		{
			SPFeatureUseProvider.LogFeatureUse("Content Management.Content.Lists.Query.Items.Html.Format");
			if (this.HasExternalDataSource)
			{
				SPExternalList.ThrowNotSupportedExceptionForMethod("RenderAsHtml", base.GetType());
			}
			return this.RenderAsHtml(query, null);
		}

		// Token: 0x0600773C RID: 30524 RVA: 0x0037116C File Offset: 0x0036F36C
		internal string RenderAsHtml(SPQuery query, SPView view)
		{
			return this.RenderAsHtml(query, view, null, false, false);
		}

		// Token: 0x0600773D RID: 30525 RVA: 0x00371179 File Offset: 0x0036F379
		internal string RenderAsHtml(SPQuery query, SPView view, string viewGuid)
		{
			return this.RenderAsHtml(query, view, viewGuid, false, false);
		}

		// Token: 0x0600773E RID: 30526 RVA: 0x00371186 File Offset: 0x0036F386
		internal string RenderAsHtml(SPQuery query, SPView view, string viewGuid, bool forceXslView, bool ecbMode)
		{
			return this.RenderAsHtml(query, view, viewGuid, forceXslView, ecbMode, true, false);
		}

		// Token: 0x0600773F RID: 30527 RVA: 0x00371198 File Offset: 0x0036F398
		internal string RenderAsHtml(SPQuery query, SPView view, string viewGuid, bool forceXslView, bool ecbMode, bool renderEcb, bool ignoreQString)
		{
			return this.RenderAsHtml(query, view, viewGuid, forceXslView, ecbMode, renderEcb, ignoreQString, false, false);
		}

		// Token: 0x06007740 RID: 30528 RVA: 0x003711B8 File Offset: 0x0036F3B8
		internal string RenderAsHtml(SPQuery query, SPView view, string viewGuid, bool forceXslView, bool ecbMode, bool renderEcb, bool ignoreQString, bool renderForRenderListData, bool forceXslRender)
		{
			string text = null;
			SPWeb web = this.Lists.Web;
			string text2;
			if (forceXslView || view == null)
			{
				text2 = query.ViewXml;
			}
			else
			{
				text2 = view.SchemaXml;
			}
			string text3 = null;
			if (view != null)
			{
				Guid id = view.ID;
				text3 = view.InternalName;
			}
			if (SPMeeting.IsMeetingWorkspaceWeb(web))
			{
				web.MeetingInformation.InitInstanceInfo();
			}
			HttpContext httpContext = HttpContext.Current;
			if (httpContext != null)
			{
				SPSecurity.SetListInHttpContext(httpContext, this.InternalName);
				string text4 = SPAlternateUrl.ContextUri.ToString();
				bool? flag = SPRequestParameterUtility.TryGetValue<bool?>(httpContext.Request, "ShowInGrid", SPRequestParameterSource.QueryStringValues);
				bool flag2 = flag != null && flag.Value;
				this.SetViewRenderQueryParameters(httpContext, text4, web, this.InternalName, (text3 != null) ? text3 : viewGuid, view, flag2);
				if (ignoreQString)
				{
					web.Request.SetVar(text4, "IgnoreQString", "True");
				}
			}
			if (forceXslView || (view != null && view.IsXslView))
			{
				bool flag3 = !SPKillSwitch.IsActivated(SPList.s_guidCheckQueryString, "7/10/2017", "Check Full QueryString for inplview");
				bool flag4 = (flag3 ? SPRequestParameterUtility.QueryStringEquals(httpContext.Request, "IsCSR", "TRUE", StringComparison.Ordinal) : SPRequestParameterUtility.HasParameter(httpContext.Request, "IsCSR"));
				bool flag5 = (flag3 ? SPRequestParameterUtility.QueryStringEquals(httpContext.Request, "IsRibbon", "TRUE", StringComparison.Ordinal) : SPRequestParameterUtility.HasParameter(httpContext.Request, "IsRibbon"));
				bool flag6 = SPRequestParameterUtility.QueryStringEquals(httpContext.Request, "Cmd", "Grid", StringComparison.OrdinalIgnoreCase);
				bool flag7 = SPRequestParameterUtility.QueryStringEquals(httpContext.Request, "Cmd", "GridCSRHybrid", StringComparison.OrdinalIgnoreCase);
				if (ecbMode && flag4 && !flag5)
				{
					if (SPRequestParameterUtility.QueryStringEquals(httpContext.Request, "CustomAction", "TRUE", StringComparison.OrdinalIgnoreCase))
					{
						text = SPCustomActionElement.RenderECBItemsAsHtml(this.ParentWeb, this);
						text += "<CustomAction/>";
					}
					if (!this.HasExternalDataSource)
					{
						text += this.RenderListData(text2, view, ecbMode, null, null, null);
					}
				}
				else if (ecbMode || flag6 || flag7 || !flag4 || flag5 || forceXslRender)
				{
					XsltListViewWebPart xsltListViewWebPart = this.InstantiateViewWithProperty(view, web, text2, false, false, false);
					xsltListViewWebPart.InGridMode = flag6;
					xsltListViewWebPart.ecbmode = ecbMode;
					xsltListViewWebPart.renderForRenderListData = renderForRenderListData;
					IDataSource dataSource = xsltListViewWebPart.GetDataSource();
					if (dataSource != null && !string.IsNullOrEmpty(view.OverrideSelectCommand))
					{
						SPDataSource spdataSource = dataSource as SPDataSource;
						if (spdataSource != null)
						{
							spdataSource.SelectCommand = view.OverrideSelectCommand;
							spdataSource.Scope = view.Scope;
							xsltListViewWebPart.HasOverrideSelectCommand = true;
						}
					}
					if (flag7)
					{
						return this.RenderJsGridCSRHybrid(view, text2, xsltListViewWebPart);
					}
					if (flag6)
					{
						xsltListViewWebPart.ResolveQueryStringsToParameterValues();
						xsltListViewWebPart.EnsureJSonObject();
						return Serializer.Shared.SerializeToJson(xsltListViewWebPart.GridDataSerializer);
					}
					xsltListViewWebPart.PrepareAndPerformTransform();
					return xsltListViewWebPart._partContent;
				}
				else
				{
					text = this.RenderListData(text2, view);
				}
			}
			else
			{
				bool flag8 = false;
				bool flag9 = false;
				SPStringCallback spstringCallback = new SPStringCallback();
				SPList.SetFilterQryOptRequestVar(web, query);
				web.Request.RenderViewAsHtml(web.Url, this.InternalName, text3, text2, null, spstringCallback, out flag8, out flag9);
				string text5 = null;
				if (renderEcb)
				{
					SPCustomActionElement.RenderECBItemsAsHtml(web, this);
				}
				if (string.IsNullOrEmpty(text5))
				{
					text = spstringCallback.StringResult;
				}
				else
				{
					StringBuilder stringBuilder = new StringBuilder(spstringCallback.StringResult.Length + text5.Length);
					stringBuilder.Append(spstringCallback.StringResult);
					stringBuilder.Append(text5);
					text = stringBuilder.ToString();
				}
			}
			return text;
		}

		// Token: 0x06007741 RID: 30529 RVA: 0x00371528 File Offset: 0x0036F728
		private static void SetFilterQryOptRequestVar(SPWeb web, SPQuery query)
		{
			if (web == null || query == null)
			{
				return;
			}
			if ((query.QueryOpt & (SPQuery.SPQueryOpt.OrderByIndexNvp | SPQuery.SPQueryOpt.OrderByIndexID)) != SPQuery.SPQueryOpt.None && (query.QueryOpt & SPQuery.SPQueryOpt.IncrementalResults) != SPQuery.SPQueryOpt.None)
			{
				web.Request.SetVar(web.Url, "FilterQryOpt", ((uint)query.QueryOpt).ToString(CultureInfo.InvariantCulture));
			}
		}

		// Token: 0x06007742 RID: 30530 RVA: 0x00371584 File Offset: 0x0036F784
		internal string RenderJsGridCSRHybrid(SPView view, string viewXml, XsltListViewWebPart xslWebPart)
		{
			HttpContext.Current.Response.ContentType = "application/json";
			string text = this.RenderListData(viewXml, view);
			xslWebPart.ResolveQueryStringsToParameterValues();
			xslWebPart.EnsureJSonObject();
			string text2 = Serializer.Shared.SerializeToJson(xslWebPart.GridDataSerializer);
			Dictionary<string, string> dictionary = new Dictionary<string, string>
			{
				{ "CSRData", text },
				{ "JSGridSchema", text2 }
			};
			return Serializer.Shared.SerializeToJson(dictionary);
		}

		// Token: 0x06007743 RID: 30531 RVA: 0x003715F8 File Offset: 0x0036F7F8
		internal XsltListViewWebPart InstantiateViewWithProperty(SPView view, SPWeb web, string viewXml, bool bRequireFileRef = false, bool bReplaceGroup = false, bool bAddRequiredFields = false)
		{
			XsltListViewWebPart xsltListViewWebPart = new XsltListViewWebPart();
			xsltListViewWebPart.RequireFileRefField = bRequireFileRef;
			xsltListViewWebPart.AddRequiredFields = bAddRequiredFields;
			xsltListViewWebPart.GroupName = this.m_groupName;
			if (view != null && web != null && (view.AllUsersProperties != null || view.PerUserProperties != null))
			{
				XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(WebPartNameTable.GlobalNameTable());
				SPWebPartManager spwebPartManager = web.WebPartManager;
				if (spwebPartManager == null)
				{
					spwebPartManager = new SPWebPartManager();
				}
				Type type = xsltListViewWebPart.GetType();
				Guid webPartTypeID = SPWebPartReflectionHelper.GetWebPartTypeID(type);
				SPSerializationBinder spserializationBinder = new SPSerializationBinder(spwebPartManager);
				BinaryWebPartDeserializer binaryWebPartDeserializer = BinaryWebPartDeserializer.CreateBinaryDeserializer(spwebPartManager, spserializationBinder, xmlNamespaceManager, webPartTypeID, type.Assembly.FullName, type.FullName, Guid.Empty, null, null, null, null, view.PerUserProperties, view.AllUsersProperties, view.WebPartIdProperty, null, null, type, web, null, BinaryWebPartDeserializerFlag.None, null, null);
				xsltListViewWebPart = (XsltListViewWebPart)binaryWebPartDeserializer.Deserialize();
				xsltListViewWebPart.InitializeCacheType(spwebPartManager);
				xsltListViewWebPart.PartCacheUpdate(spwebPartManager, view.PartCache, null);
			}
			xsltListViewWebPart.ListName = this.InternalName;
			xsltListViewWebPart.SPList = this;
			xsltListViewWebPart.XmlDefinition = viewXml;
			if (bReplaceGroup && !string.IsNullOrEmpty(viewXml))
			{
				this.ReplaceGroupByNodeWitOrderBy(xsltListViewWebPart.ListViewXmlDom.SelectSingleNode("Query"));
				if (view != null && !SPKillSwitch.IsActivated(SPList.s_guidSupportReplaceGroup, "2/20/2017", "SPListGroupSupport") && xsltListViewWebPart.ListViewXmlDom.SelectSingleNode("ViewFields") == null)
				{
					XmlNode nodeFromXmlDom = view.GetNodeFromXmlDom("ViewFields");
					if (nodeFromXmlDom != null)
					{
						xsltListViewWebPart.ListViewXmlDom.AppendChild(xsltListViewWebPart.ListViewXmlDom.OwnerDocument.ImportNode(nodeFromXmlDom, true));
					}
				}
			}
			if (bRequireFileRef && !string.IsNullOrEmpty(this.ViewId) && !string.IsNullOrEmpty(viewXml) && xsltListViewWebPart.ListViewXmlDom != null && xsltListViewWebPart.ListViewXmlDom.SelectSingleNode("ViewFields") == null)
			{
				SPView spview = this.LightweightViews[new Guid(this.ViewId)];
				if (spview != null)
				{
					xsltListViewWebPart.ListViewXmlDom.AppendChild(xsltListViewWebPart.ListViewXmlDom.OwnerDocument.ImportNode(spview.GetNodeFromXmlDom("ViewFields"), true));
				}
			}
			xsltListViewWebPart.view = view;
			if (view != null)
			{
				xsltListViewWebPart.StorageKeyInternal = view.ID;
			}
			if (this.PageImpressionManager != null)
			{
				xsltListViewWebPart.RegisterWebPartForLogging(this.PageImpressionManager);
			}
			return xsltListViewWebPart;
		}

		// Token: 0x06007744 RID: 30532 RVA: 0x00371830 File Offset: 0x0036FA30
		[Obsolete("Use SPList.GetItems(SPQuery) instead.")]
		public uint GetDistinctFieldValues(SPField field, out object[,] columnItems)
		{
			uint num = 0U;
			columnItems = null;
			if (field == null)
			{
				throw new ArgumentNullException("field");
			}
			if (field.Type != SPFieldType.Text && field.Type != SPFieldType.Number && field.Type != SPFieldType.Currency && field.Type != SPFieldType.DateTime && field.Type != SPFieldType.Boolean)
			{
				throw new Exception(SPResource.GetString("CantGetDistinctValuesException", new object[0]));
			}
			string text = string.Empty;
			string text2 = "<SELECT";
			string text3 = "</SELECT>";
			string text4 = "OPTION";
			string text5 = "Value";
			try
			{
				SPQuery spquery = new SPQuery();
				spquery.DatesInUtc = true;
				spquery.ViewXml = "<View><Query></Query><ViewFields><FieldRef Name='" + SPHttpUtility.HtmlEncode(field.InternalName) + "'/></ViewFields><RowLimit>1</RowLimit><ViewHeader><Fields><Field/></Fields></ViewHeader><ViewBody/><ViewFooter/><ViewEmpty><Fields><Field/></Fields></ViewEmpty></View>";
				SPWeb parentWeb = this.ParentWeb;
				parentWeb.Request.SetVar(parentWeb.Url, "Filter", "1");
				parentWeb.Request.SetVar(parentWeb.Url, "FilterOnly", "1");
				text = this.RenderAsHtml(spquery);
			}
			catch (SPException)
			{
			}
			int num2 = text.IndexOf(text2, StringComparison.Ordinal);
			int num3 = text.IndexOf(text3, num2 + text2.Length, StringComparison.Ordinal);
			if (num2 > -1 && num3 > num2)
			{
				List<string> list = new List<string>();
				string text6 = text.Substring(num2, num3 + text3.Length - num2);
				text6 = text6.Replace("SELECTED", "");
				using (StringReader stringReader = new StringReader(text6))
				{
					using (XmlTextReader xmlTextReader = new XmlTextReader(stringReader))
					{
						xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
						string text7 = string.Empty;
						xmlTextReader.Normalization = true;
						while (xmlTextReader.Read())
						{
							switch (xmlTextReader.NodeType)
							{
							case XmlNodeType.Element:
								if (xmlTextReader.LocalName.Equals(text4))
								{
									text7 = xmlTextReader.GetAttribute(text5);
								}
								break;
							case XmlNodeType.Text:
								xmlTextReader.ReadContentAsString();
								if (!string.IsNullOrEmpty(text7))
								{
									list.Add(text7);
								}
								text7 = null;
								break;
							}
						}
					}
				}
				num = (uint)list.Count;
				columnItems = new object[1, (int)((UIntPtr)num)];
				int num4 = 0;
				foreach (string text8 in list)
				{
					columnItems[0, num4] = text8;
					num4++;
				}
			}
			return num;
		}

		// Token: 0x06007745 RID: 30533 RVA: 0x00371ACC File Offset: 0x0036FCCC
		[ClientCallable]
		public void SaveAsTemplate(string strFileName, string strName, string strDescription, bool bSaveData)
		{
			try
			{
				ULS.SendTraceTag(3536675U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SPList.SaveAsTemplate: begin");
				if (this.HasExternalDataSource)
				{
					SPExternalList.ThrowNotSupportedExceptionForMethod("SaveAsTemplate", base.GetType());
				}
				try
				{
					SPWeb parentWeb = this.ParentWeb;
					if (SPMeeting.IsMeetingWorkspaceWeb(parentWeb))
					{
						parentWeb.MeetingInformation.InitInstanceInfo();
					}
					SPRequest request = parentWeb.Request;
					string url = parentWeb.Url;
					string internalName = this.InternalName;
					SPSecurity.SetListInHttpContext(HttpContext.Current, this.InternalName);
					if (!Microsoft.SharePoint.Utilities.SPUtility.StsEndsWith(strFileName, ".stp"))
					{
						strFileName += ".stp";
					}
					request.SaveListAsTemplate(url, internalName, strFileName, strName, strDescription, bSaveData);
					ULS.SendTraceTag(3536704U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SPList.SaveAsTemplate: success");
				}
				catch (Exception ex)
				{
					SPGlobal.HandleException(ex);
				}
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(3536705U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SPList.SaveAsTemplate: fail. {0}", new object[] { ex2 });
				throw;
			}
		}

		// Token: 0x06007746 RID: 30534 RVA: 0x00371BD8 File Offset: 0x0036FDD8
		private SPListItemCollection GetItemsForDataTable(SPQuery query, SPListGetDataTableOptions flags)
		{
			query.ViewFieldsOnly = true;
			query.ConsiderManagedPipe = true;
			query.DataTableOptions = flags;
			return this.GetItems(query);
		}

		// Token: 0x06007747 RID: 30535 RVA: 0x00371BF8 File Offset: 0x0036FDF8
		private void UpdateDirectoryManagementService(string oldAlias, string newAlias)
		{
			if (oldAlias == newAlias && !this.m_ForceUpdateDms)
			{
				return;
			}
			SPIncomingEmailService value = SPFarm.Local.Services.GetValue<SPIncomingEmailService>("");
			SPDirectoryManagementProxy directoryManagementService = value.DirectoryManagementService;
			if (oldAlias != null)
			{
				RequestStatus requestStatus;
				try
				{
					using (SecurityContext.RevertToSelf())
					{
						requestStatus = directoryManagementService.DeleteContact(oldAlias, this.ParentWeb.CurrentUser.LoginName);
					}
				}
				catch
				{
					throw;
				}
				if (requestStatus != RequestStatus.Success && RequestStatus.PendingApproval != requestStatus && RequestStatus.ObjectNotFound != requestStatus)
				{
					ULS.SendTraceTag(1860692U, ULSCat.msoulscat_WSS_Email, ULSTraceLevel.High, "Unexpected RequestStatus received from the directory service when deleting alias: {1}. Status: {0}", new object[] { requestStatus, oldAlias });
					throw new SPException();
				}
			}
			if (newAlias != null)
			{
				RequestStatus requestStatus2;
				try
				{
					using (SecurityContext.RevertToSelf())
					{
						ContactFlags contactFlags;
						if (value.DLsRequireAuthenticatedSenders)
						{
							contactFlags = ContactFlags.OnlyAllowAuthenticatedEmail;
						}
						else
						{
							contactFlags = ContactFlags.None;
						}
						string text = this.ParentWeb.Site.WebApplication.IncomingEmailServerAddress;
						if (string.IsNullOrEmpty(text))
						{
							text = value.ServerAddress;
						}
						string text2 = this.ParentWeb.Title;
						string text3 = this.Title;
						if (text2.Length > 64)
						{
							text2 = text2.Substring(0, 64);
						}
						if (text3.Length > 64)
						{
							text3 = text3.Substring(0, 64);
						}
						requestStatus2 = directoryManagementService.CreateContact(newAlias, text2, text3, newAlias + "@" + text, contactFlags, this.ParentWeb.CurrentUser.LoginName);
					}
				}
				catch
				{
					throw;
				}
				if (RequestStatus.DuplicateAlias == requestStatus2)
				{
					throw new SPException(SPResource.GetString("EmailAliasInUse", new object[0]));
				}
				if (requestStatus2 != RequestStatus.Success && RequestStatus.PendingApproval != requestStatus2)
				{
					ULS.SendTraceTag(1860693U, ULSCat.msoulscat_WSS_Email, ULSTraceLevel.High, "Unexpected RequestStatus received from the directory service when creating new alias: {1}. Status: {0}", new object[] { requestStatus2, newAlias });
					throw new SPException();
				}
			}
		}

		// Token: 0x06007748 RID: 30536 RVA: 0x00371DF8 File Offset: 0x0036FFF8
		[ClientCallableMethod]
		internal int ReserveListItemId()
		{
			uint num = 0U;
			SPWeb parentWeb = this.ParentWeb;
			SPSecurity.SetListInHttpContext(HttpContext.Current, this.InternalName);
			if (!this.DoesUserHavePermissions(SPBasePermissions.AddListItems))
			{
				ULS.SendTraceTag(505427791U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "ReserveListItemId SPBasePermissions.AddListItems failed on SiteId: {0} WebId: {1} ListId: {2}", new object[]
				{
					this.ParentWeb.Site.ID,
					this.ParentWeb.ID,
					this.ID
				});
			}
			parentWeb.Request.ReserveItemIdsForWorkflow(parentWeb.Url, this.InternalName, 1, out num);
			return (int)num;
		}

		// Token: 0x06007749 RID: 30537 RVA: 0x00371E9A File Offset: 0x0037009A
		internal void RefreshEmailAlias()
		{
			this.EmailAlias = this.EmailAlias;
			this.m_ForceUpdateDms = true;
		}

		// Token: 0x0600774A RID: 30538 RVA: 0x00371EB0 File Offset: 0x003700B0
		private void TraceListOperation(string operation, bool recordStack)
		{
			ULSTraceLevel ulstraceLevel = ULSTraceLevel.Verbose;
			ULSCat msoulscat_WSS_General = ULSCat.msoulscat_WSS_General;
			if (ULS.ShouldTrace(msoulscat_WSS_General, ulstraceLevel))
			{
				string text = string.Empty;
				if (recordStack)
				{
					text = Microsoft.SharePoint.Utilities.SPUtility.StackTraceString(1);
				}
				ULS.SendTraceTag(959802230U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Executing list operation ({0}) on list id {1}, version@{2} :\n{3}", new object[] { operation, this.InternalName, this.Version, text });
			}
		}

		// Token: 0x0600774B RID: 30539 RVA: 0x00371F1C File Offset: 0x0037011C
		[ClientCallable]
		[ClientCallableExceptionConstraint(FixedId = "c", ErrorCode = -2130575342, Condition = "List with this title already exists.", ErrorType = typeof(SPException))]
		[ClientCallableExceptionConstraint(FixedId = "formula1", ErrorCode = -2130575273, Condition = "Data validation criteria in the ValidataionFormula property is not supported.", ErrorType = typeof(SPException))]
		[ClientCallableExceptionConstraint(FixedId = "versionmismatch", ErrorCode = -2130575305, Condition = "Current version of the list is older than one in the database.", ErrorType = typeof(SPException))]
		public void Update()
		{
			this.Update(false);
		}

		// Token: 0x0600774C RID: 30540 RVA: 0x00371F28 File Offset: 0x00370128
		[SuppressPoundPercentUnsafeRef(new string[] { "db2a2444-c301-4d70-a6df-38e7ac709538" })]
		public void Update(bool bFromMigration)
		{
			SPFeatureUseProvider.LogFeatureUse("Content Management.Content.Lists.Set");
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("ListUpdate", TaggingUtilities.ReserveTag(4248661U), TaggingUtilities.ReserveTag(4248662U), TaggingUtilities.ReserveTag(4536030U), PCID.SPListUpdateStart, PCID.SPListUpdateSuccess, SPLogType.Engagement, null))
			{
				try
				{
					if (this.m_bSendToLocationSet)
					{
						this.m_ListAttributesDict["SendToLocationName"] = this.m_SendToLocationName;
						this.m_ListAttributesDict["SendToLocationUrl"] = this.m_SendToLocationUrl;
					}
					if (this.m_EmailAliasUpdated)
					{
						SPIncomingEmailService value = SPFarm.Local.Services.GetValue<SPIncomingEmailService>("");
						bool useDirectoryManagementService = value.UseDirectoryManagementService;
						if (useDirectoryManagementService)
						{
							this.UpdateDirectoryManagementService(this.m_OldEmailAlias, this.EmailAlias);
						}
						try
						{
							SPEmailMap spemailMap = new SPEmailMap();
							if (this.EmailAlias == null)
							{
								spemailMap.DeleteAliasForList(this);
							}
							else
							{
								spemailMap.AssignAlias(this.EmailAlias, this);
							}
						}
						catch (Exception ex)
						{
							if (useDirectoryManagementService)
							{
								this.UpdateDirectoryManagementService(this.EmailAlias, this.m_OldEmailAlias);
							}
							if (!this.SilentlyIgnoreUnavailableEmailAliases)
							{
								throw;
							}
							this.m_arrListProps[(int)((UIntPtr)29), (int)((UIntPtr)this.m_iRow)] = string.Empty;
							this.m_ListAttributesDict["EmailAlias"] = string.Empty;
							ULS.SendTraceTag(946433640U, ULSCat.msoulscat_WSS_Email, ULSTraceLevel.Verbose, "The e-mail alias {0} could not be added to the list with URL {1}.  The error was: {2}", new object[] { this.EmailAlias, this.RootFolderUrl, ex.Message });
						}
					}
					this.EnsurePropsFresh();
					SPWeb parentWeb = this.ParentWeb;
					SPRequest request = parentWeb.Request;
					string url = parentWeb.Url;
					request.ClearAllVars(url);
					IDictionaryEnumerator enumerator = this.m_ListAttributesDict.GetEnumerator();
					while (enumerator.MoveNext())
					{
						request.SetVar(url, enumerator.Key.ToString(), (enumerator.Value == null) ? null : enumerator.Value.ToString());
					}
					string text = this.m_arrListProps[(int)((UIntPtr)14), (int)((UIntPtr)this.m_iRow)].ToString();
					request.SetVar(url, "owshiddenversion", text);
					SPSecurity.SetListInHttpContext(HttpContext.Current, this.InternalName);
					if (this.m_TitleResource != null)
					{
						this.m_TitleResource.Update();
					}
					if (this.m_DescriptionResource != null)
					{
						this.m_DescriptionResource.Update();
					}
					this.TraceListOperation("Update", true);
					request.SetListProps(url, this.InternalName, bFromMigration);
					this.m_ListAttributesDict.Clear();
					this.DirtyProps();
					if (this.m_EmailAliasUpdated && !string.IsNullOrEmpty(this.EmailAlias))
					{
						SPEmailHandler handler = SPEmailHandler.GetHandler(this);
						if (handler != null)
						{
							handler.EnsureFields();
						}
					}
					this.m_EmailAliasUpdated = false;
					this.m_OldEmailAlias = null;
					this.m_ForceUpdateDms = false;
					bool flag = SPKillSwitch.IsActivated(new Guid("dfe70779-f080-4c07-a276-4c1499c90fe9"), "01/31/2018", "Support ListUpdated audit event while suppressing FolderModified.");
					using (flag ? null : SPAuditLog.SuppressActivityLoggingScope.CreateGlobalSuppression())
					{
						if (this.m_bMiscPropsDirty || this.m_rootFolder != null)
						{
							SPFolder rootFolder = this.RootFolder;
							if (this.m_bAlertTemplateIdDirty)
							{
								rootFolder.Properties["vti_AlertTemplateName"] = this.m_strAlertTemplateName;
							}
							if (this.m_bSmsAlertTemplateIdDirty)
							{
								rootFolder.Properties["vti_SmsAlertTemplateName"] = this.m_strSmsAlertTemplateName;
							}
							rootFolder.Update();
							this.m_bMiscPropsDirty = false;
							this.m_bAlertTemplateIdDirty = false;
						}
						if (this.m_bSelectorsDirty)
						{
							this.UpdateEventListDefaultContentType();
							this.RootFolder.Update();
							this.m_bSelectorsDirty = false;
						}
					}
					if (!flag)
					{
						SPList.WriteListActivityLog(this, SharePointAuditOperation.ListUpdated, "", default(Guid), true);
					}
					spreliabilityMonitor.Success(null);
				}
				catch (Exception ex2)
				{
					if (ex2 is SPException)
					{
						SPException ex3 = ex2 as SPException;
						int errorCode = ex3.ErrorCode;
						if (errorCode <= -2130575282)
						{
							if (errorCode <= -2130575342)
							{
								if (errorCode != -2147023080)
								{
									if (errorCode != -2130575342)
									{
										goto IL_04F8;
									}
									spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(4536027U), ex2, null);
									goto IL_04F8;
								}
							}
							else
							{
								if (errorCode == -2130575309)
								{
									spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6112515U), ex2, null);
									goto IL_04F8;
								}
								if (errorCode == -2130575305)
								{
									spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(4536026U), ex2, null);
									goto IL_04F8;
								}
								if (errorCode != -2130575282)
								{
									goto IL_04F8;
								}
							}
						}
						else
						{
							if (errorCode <= -2130575199)
							{
								switch (errorCode)
								{
								case -2130575273:
								case -2130575272:
								case -2130575271:
								case -2130575270:
									break;
								default:
									if (errorCode == -2130575258)
									{
										spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(4845983U), ex2, null);
										goto IL_04F8;
									}
									if (errorCode != -2130575199)
									{
										goto IL_04F8;
									}
									break;
								}
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(5615884U), ex2, null);
								goto IL_04F8;
							}
							if (errorCode != -2130245277)
							{
								if (errorCode == -2130239206)
								{
									spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(8235168U), ex2, null);
									goto IL_04F8;
								}
								if (errorCode != -2130239147)
								{
									goto IL_04F8;
								}
							}
						}
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(4536028U), ex2, null);
						IL_04F8:
						if (!string.IsNullOrWhiteSpace(ex3.Message) && ex3.Message.Equals(SPResource.GetString("EmailAliasInUse", new object[0]), StringComparison.CurrentCulture))
						{
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6112516U), ex2, null);
						}
					}
					else if (ex2 is UnauthorizedAccessException)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(4536029U), ex2, null);
					}
					spreliabilityMonitor.UnexpectedFailure(ex2, null);
					throw;
				}
			}
		}

		// Token: 0x0600774D RID: 30541 RVA: 0x00372508 File Offset: 0x00370708
		[ClientCallableMethod(OperationType = OperationType.Read, CacheReturnValue = true)]
		public SPView GetView(Guid viewGuid)
		{
			SPFeatureUseProvider.LogFeatureUse("Content Management.Content.Lists.Views.Items.Id.Guid.Get");
			SPViewCollection views = this.Views;
			if (viewGuid != Guid.Empty)
			{
				return views[viewGuid];
			}
			return views.DefaultView;
		}

		// Token: 0x0600774E RID: 30542 RVA: 0x00372544 File Offset: 0x00370744
		[ClientCallableMethod(Name = "BulkValidateUpdateListItems", IsBeta = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
		internal List<SPListItemFormUpdateValue> BulkValidateUpdateListItems_Client([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] List<int> itemIds, [ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] List<SPListItemFormUpdateValue> formValues, bool bNewDocumentUpdate, string checkInComment, string folderPath = "")
		{
			List<SPListItemFormUpdateValue> list4;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("Validate and update multiple list items", TaggingUtilities.ReserveTag(24663699U), TaggingUtilities.ReserveTag(24663700U), TaggingUtilities.ReserveTag(24663701U), SPLogType.Engagement, null))
			{
				SPListItemCollection itemsByManyIds = this.GetItemsByManyIds(itemIds, (uint)itemIds.Count, true, folderPath);
				List<SPListItem> list = new List<SPListItem>();
				foreach (object obj in itemsByManyIds)
				{
					SPListItem splistItem = (SPListItem)obj;
					list.Add(splistItem);
				}
				List<SPListItemFormUpdateValue> list2 = new List<SPListItemFormUpdateValue>();
				foreach (SPListItem splistItem2 in list)
				{
					try
					{
						List<SPListItemFormUpdateValue> list3 = splistItem2.ValidateUpdateListItem_Client(formValues, bNewDocumentUpdate, checkInComment);
						list2.AddRange(list3);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(24663702U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Could not update list item {0} with Error: {1}", new object[] { splistItem2.ID, ex.Message });
						list2.Add(new SPListItemFormUpdateValue
						{
							ItemId = splistItem2.ID,
							HasException = true,
							ErrorMessage = ex.Message
						});
					}
				}
				spreliabilityMonitor.Success(null);
				list4 = list2;
			}
			return list4;
		}

		// Token: 0x0600774F RID: 30543 RVA: 0x00372714 File Offset: 0x00370914
		internal SPView TryGetView(Guid viewGuid)
		{
			SPViewCollection views = this.Views;
			if (viewGuid != Guid.Empty)
			{
				return views.TryGetById(viewGuid);
			}
			return views.DefaultView;
		}

		// Token: 0x06007750 RID: 30544 RVA: 0x00372743 File Offset: 0x00370943
		internal SPView GetView(string viewGuid)
		{
			if (viewGuid != null && viewGuid != "")
			{
				return this.GetView(new Guid(viewGuid));
			}
			return this.GetView(Guid.Empty);
		}

		// Token: 0x06007751 RID: 30545 RVA: 0x00372770 File Offset: 0x00370970
		public SPView GetUncustomizedViewByBaseViewId(int baseViewId)
		{
			SPWeb parentWeb = this.ParentWeb;
			string text;
			parentWeb.Request.GetUncustomizedViewByBaseViewId(parentWeb.Url, this.InternalName, baseViewId, out text);
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(text)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			return new SPView(this.Views, xmlDocument);
		}

		// Token: 0x06007752 RID: 30546 RVA: 0x003727E8 File Offset: 0x003709E8
		public SPView GetDefaultViewForContentType(SPContentTypeId id)
		{
			return this.Views.GetDefaultViewForContentType(id);
		}

		// Token: 0x06007753 RID: 30547 RVA: 0x003727F8 File Offset: 0x003709F8
		public string GetPropertiesXmlForUncustomizedViews()
		{
			SPWeb parentWeb = this.ParentWeb;
			string text;
			parentWeb.Request.GetPropertiesXmlForUncustomizedViews(parentWeb.Url, this.InternalName, out text);
			return text;
		}

		// Token: 0x06007754 RID: 30548 RVA: 0x00372828 File Offset: 0x00370A28
		internal List<SPView> GetUncustomizedViewsMinimal()
		{
			List<SPView> list = new List<SPView>();
			string propertiesXmlForUncustomizedViews = this.GetPropertiesXmlForUncustomizedViews();
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(propertiesXmlForUncustomizedViews)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			XmlNodeList childNodes = xmlDocument.FirstChild.ChildNodes;
			foreach (object obj in childNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				XmlDocument xmlDocument2 = new XmlDocument();
				using (XmlTextReader xmlTextReader2 = new XmlTextReader(new StringReader(xmlNode.OuterXml)))
				{
					xmlTextReader2.DtdProcessing = DtdProcessing.Prohibit;
					xmlDocument2.Load(xmlTextReader2);
				}
				list.Add(new SPView(this.Views, xmlDocument2));
			}
			return list;
		}

		// Token: 0x06007755 RID: 30549 RVA: 0x0037292C File Offset: 0x00370B2C
		[Obsolete("Use WorkflowAssociations.Add() instead")]
		public SPWorkflowAssociation AddWorkflowAssociation(SPWorkflowAssociation workflowAssociation)
		{
			if (SPWorkflowManager.IsLegacyWorkflowDisabled(this.ParentWeb.Site))
			{
				throw new ArgumentException(SPResource.GetString("AssociateWorkflowTemplateDisabled", new object[0]));
			}
			if (workflowAssociation == null)
			{
				throw new ArgumentNullException();
			}
			if (string.IsNullOrEmpty(workflowAssociation.Name) || (string.IsNullOrEmpty(workflowAssociation.TaskListTitle) && workflowAssociation.TaskListId == Guid.Empty) || (string.IsNullOrEmpty(workflowAssociation.HistoryListTitle) && workflowAssociation.HistoryListId == Guid.Empty))
			{
				throw new ArgumentException();
			}
			if (workflowAssociation.IsDeclarative && !this.ParentWeb.Site.UserDefinedWorkflowsEnabled)
			{
				throw new ArgumentException(SPResource.GetString("AssociateWorkflowTemplateDisabled", new object[0]));
			}
			if ((workflowAssociation.HistoryListId != Guid.Empty && this.Lists.GetListById(workflowAssociation.HistoryListId, false) == null) || (workflowAssociation.TaskListId != Guid.Empty && this.Lists.GetListById(workflowAssociation.TaskListId, false) == null))
			{
				throw new ArgumentException(SPResource.GetString("WorkflowAssociationListNotInWeb", new object[0]));
			}
			SPWorkflowAssociation spworkflowAssociation = this.WorkflowAssociations.Add(workflowAssociation);
			this.Lists.SetListsStateAsDirty();
			return spworkflowAssociation;
		}

		// Token: 0x06007756 RID: 30550 RVA: 0x00372A66 File Offset: 0x00370C66
		[Obsolete("Use WorkflowAssociations.Remove() instead")]
		public void RemoveWorkflowAssociation(SPWorkflowAssociation workflowAssociation)
		{
			this.DeleteWorkflowStatusColumn(workflowAssociation);
			this.WorkflowAssociations.Remove(workflowAssociation.Id);
			this.Lists.SetListsStateAsDirty();
		}

		// Token: 0x06007757 RID: 30551 RVA: 0x00372A8B File Offset: 0x00370C8B
		[Obsolete("Use WorkflowAssociations.Update() instead")]
		public void UpdateWorkflowAssociation(SPWorkflowAssociation workflowAssociation)
		{
			this.WorkflowAssociations.Update(workflowAssociation);
			this.Lists.SetListsStateAsDirty();
		}

		// Token: 0x06007758 RID: 30552 RVA: 0x00372AA4 File Offset: 0x00370CA4
		internal string CreateWorkflowStatusColumn(SPWorkflowAssociation wa)
		{
			if (wa.StatusColumn)
			{
				return this.CreateWorkflowStatusColumn(wa.Name, wa.BaseTemplate);
			}
			return null;
		}

		// Token: 0x06007759 RID: 30553 RVA: 0x00372AC4 File Offset: 0x00370CC4
		internal string CreateWorkflowStatusColumn(string name, SPWorkflowTemplate workflowTemplate)
		{
			if (this.DefaultView != null && this.DefaultView.GetLookupFieldCount() >= this.ParentWeb.Site.WebApplication.MaxQueryLookupFields)
			{
				return "ows_";
			}
			StringCollection statusChoices = workflowTemplate.GetStatusChoices(this.ParentWeb);
			string text = this.Fields.Add(name, SPFieldType.WorkflowStatus, false, true, statusChoices);
			string statusUrl = workflowTemplate.StatusUrl;
			SPFieldWorkflowStatus spfieldWorkflowStatus = this.Fields.GetFieldByInternalName(text) as SPFieldWorkflowStatus;
			spfieldWorkflowStatus.Init(statusUrl, null);
			spfieldWorkflowStatus.Update();
			return text;
		}

		// Token: 0x0600775A RID: 30554 RVA: 0x00372B4C File Offset: 0x00370D4C
		internal void DeleteWorkflowStatusColumn(SPWorkflowAssociation wa)
		{
			try
			{
				if (wa.InternalNameStatusField != null)
				{
					bool flag = false;
					foreach (object obj in this.WorkflowAssociations)
					{
						SPWorkflowAssociation spworkflowAssociation = (SPWorkflowAssociation)obj;
						if (!(spworkflowAssociation.Id == wa.Id) && string.CompareOrdinal(spworkflowAssociation.InternalNameStatusField, wa.InternalNameStatusField) == 0)
						{
							flag = true;
							break;
						}
					}
					if (!flag)
					{
						string internalNameStatusField = wa.InternalNameStatusField;
						SPField fieldByInternalName = this.Fields.GetFieldByInternalName(internalNameStatusField);
						fieldByInternalName.ReadOnlyField = false;
						fieldByInternalName.Update();
						this.Fields.Delete(internalNameStatusField);
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(913585781U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Could not delete workflow status column: {0} ", new object[] { ex.Message });
			}
		}

		// Token: 0x0600775B RID: 30555 RVA: 0x00372C4C File Offset: 0x00370E4C
		internal void PrepForWorkflowTemplate(SPWorkflowTemplate wt)
		{
			if (this.BaseTemplate != SPListTemplateType.Tasks)
			{
				throw new ArgumentException(SPResource.GetString("NonTaskListForWorkflow", new object[0]));
			}
			bool flag = false;
			bool flag2 = this.ContentTypes.ContainsDescendantOf(SPBuiltInContentTypeId.WorkflowTask);
			foreach (SPContentTypeId spcontentTypeId in wt.TaskListContentTypeIds)
			{
				if (!this.ContentTypes.ContainsImmediateChildOf(spcontentTypeId))
				{
					SPContentType spcontentType = this.ParentWeb.AvailableContentTypes[spcontentTypeId];
					if (spcontentType == null)
					{
						throw new ArgumentException(SPResource.GetString("RequestedWorkflowTaskContentTypeNotFound", new object[0]));
					}
					if (!spcontentTypeId.IsChildOf(SPBuiltInContentTypeId.WorkflowTask))
					{
						throw new ArgumentException(SPResource.GetString("NonWorkflowTaskUsedForWorkflow", new object[0]));
					}
					if (!flag2 || (spcontentType.List == null && !this.ContentTypes.ContainsImmediateChildOf(spcontentType.Id)) || (spcontentType.List != null && this.ContentTypes[spcontentType.Id] == null))
					{
						if (this.ContentTypes[spcontentType.Name] != null)
						{
							spcontentType = new SPContentType(spcontentTypeId, this.ContentTypes, spcontentType.Name + wt.Id.ToString());
						}
						this.ContentTypes.Add(spcontentType);
						flag = true;
					}
				}
			}
			if (!flag2)
			{
				SPView defaultView = this.Views.DefaultView;
				SPContentType spcontentType2 = this.ParentWeb.AvailableContentTypes[wt.TaskListContentTypeId];
				SPFieldCollection spfieldCollection = ((spcontentType2 != null) ? spcontentType2.Fields : null);
				if (spfieldCollection != null && defaultView != null && !defaultView.ReadOnlyView)
				{
					defaultView.ViewFields.Add(spfieldCollection[SPBuiltInFieldId.WorkflowLink]);
					defaultView.ViewFields.Add(spfieldCollection[SPBuiltInFieldId.WorkflowOutcome]);
					defaultView.Update();
				}
				this.EnableAssignToEmail = true;
				this.EnableVersioning = true;
				flag = true;
			}
			if (this.FieldIndexes.GetFieldIndexById(SPBuiltInFieldId.GUID, false) == null)
			{
				this.FieldIndexes.Add(this.Fields[SPBuiltInFieldId.GUID]);
				flag = true;
			}
			if (this.FieldIndexes.GetFieldIndexById(SPBuiltInFieldId.WorkflowInstanceID, false) == null)
			{
				this.FieldIndexes.Add(this.Fields[SPBuiltInFieldId.WorkflowInstanceID]);
				flag = true;
			}
			if (flag)
			{
				this.Update();
			}
		}

		// Token: 0x0600775C RID: 30556 RVA: 0x00372EA2 File Offset: 0x003710A2
		internal bool IsTaskBasedList()
		{
			return this.BaseTemplate == SPListTemplateType.Tasks || this.BaseTemplate == SPListTemplateType.GanttTasks || this.BaseTemplate == SPListTemplateType.TasksWithTimelineAndHierarchy;
		}

		// Token: 0x0600775D RID: 30557 RVA: 0x00372ECC File Offset: 0x003710CC
		internal void PrepForWorkflow(SPContentType ct)
		{
			if (this.BaseTemplate != SPListTemplateType.Tasks)
			{
				throw new ArgumentException(SPResource.GetString("NonTaskListForWorkflow", new object[0]));
			}
			if (ct == null)
			{
				throw new ArgumentNullException();
			}
			if (!ct.Id.IsChildOf(SPBuiltInContentTypeId.WorkflowTask))
			{
				throw new ArgumentException(SPResource.GetString("NonWorkflowTaskUsedForWorkflow", new object[0]));
			}
			SPContentTypeCollection contentTypes = this.ContentTypes;
			bool flag = contentTypes.ContainsDescendantOf(SPBuiltInContentTypeId.WorkflowTask);
			if (!flag || (ct.List == null && !contentTypes.ContainsImmediateChildOf(ct.Id)) || (ct.List != null && contentTypes[ct.Id] == null))
			{
				contentTypes.Add(ct);
			}
			if (!flag)
			{
				SPView defaultView = this.Views.DefaultView;
				SPFieldCollection fields = ct.Fields;
				if (defaultView != null && !defaultView.ReadOnlyView)
				{
					defaultView.ViewFields.Add(fields[SPBuiltInFieldId.WorkflowLink]);
					defaultView.ViewFields.Add(fields[SPBuiltInFieldId.WorkflowOutcome]);
					defaultView.Update();
				}
				this.EnableAssignToEmail = true;
				this.EnableVersioning = true;
				this.Update();
			}
		}

		// Token: 0x0600775E RID: 30558 RVA: 0x00372FDF File Offset: 0x003711DF
		internal void ShowWorkflowStatusField(SPWorkflowAssociation wa, int itemId)
		{
			this.ShowHideWorkflowStatusField(wa, itemId, true);
		}

		// Token: 0x0600775F RID: 30559 RVA: 0x00372FEA File Offset: 0x003711EA
		internal void ShowWorkflowStatusFieldElev(SPWorkflowAssociation waElev)
		{
			this.ShowHideWorkflowStatusFieldElev(waElev, true);
		}

		// Token: 0x06007760 RID: 30560 RVA: 0x0037310C File Offset: 0x0037130C
		private void ShowHideWorkflowStatusField(SPWorkflowAssociation wa, int itemId, bool bShow)
		{
			try
			{
				if (!bShow || !wa.StatusColumnShown)
				{
					if (wa.StatusColumn)
					{
						SPView spview;
						if (this.BaseType == SPBaseType.Survey)
						{
							spview = this.Views.GetViewByBaseViewId("2");
						}
						else
						{
							spview = this.DefaultView;
						}
						if (spview != null && !spview.ReadOnlyView && spview.ViewFields.Exists(wa.InternalNameStatusField) != bShow)
						{
							SPSecurity.RunWithElevatedPrivileges(delegate
							{
								using (SPSite spsite = new SPSite(this.ParentWeb.Site.ID))
								{
									spsite.AllowUnsafeUpdates = true;
									using (SPWeb spweb = spsite.OpenWeb(this.ParentWeb.ID))
									{
										spweb.AllowUnsafeUpdates = true;
										lock (SPWorkflowManager.LockObjects.ObjForString("ShowHideWorkflowStatus" + this.ID.ToString()))
										{
											SPList splist = spweb.Lists[this.ID];
											splist.ShowHideWorkflowStatusFieldElev(wa.InternalNameStatusField, null, wa.Id, itemId, bShow, false);
										}
									}
								}
							});
						}
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x06007761 RID: 30561 RVA: 0x003731D8 File Offset: 0x003713D8
		private void ShowHideWorkflowStatusFieldElev(SPWorkflowAssociation waElev, bool bShow)
		{
			try
			{
				if (!bShow || !waElev.StatusColumnShown)
				{
					if (waElev.StatusColumn)
					{
						this.ShowHideWorkflowStatusFieldElev(waElev.InternalNameStatusField, waElev, Guid.Empty, -1, bShow, false);
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x06007762 RID: 30562 RVA: 0x00373224 File Offset: 0x00371424
		private void ShowHideWorkflowStatusFieldElev(string strInternalNameStatusField, SPWorkflowAssociation waElev, Guid associationId, int itemId, bool bShow, bool bCheckedNoOp)
		{
			if (string.IsNullOrEmpty(strInternalNameStatusField))
			{
				return;
			}
			if (bShow && waElev == null && (associationId == Guid.Empty || itemId < 0))
			{
				return;
			}
			SPView spview;
			if (this.BaseType == SPBaseType.Survey)
			{
				spview = this.Views.GetViewByBaseViewId("2");
			}
			else
			{
				spview = this.DefaultView;
			}
			if (spview == null || spview.ReadOnlyView)
			{
				return;
			}
			if (!bCheckedNoOp && spview.ViewFields.Exists(waElev.InternalNameStatusField) == bShow)
			{
				return;
			}
			bool catchAccessDeniedException = SPSecurity.CatchAccessDeniedException;
			try
			{
				SPSecurity.CatchAccessDeniedException = false;
				if (bShow)
				{
					spview.ViewFields.Add(strInternalNameStatusField);
					if (waElev == null)
					{
						waElev = SPWorkflowAssociationCollection.GetAssociationForListItemById(this.GetItemById(itemId), associationId);
					}
					else if (waElev.IsReadOnly)
					{
						waElev = SPWorkflowAssociationCollection.RefreshAssociationForListItem(this.GetItemById(itemId), waElev);
					}
					waElev.StatusColumnShown = true;
					waElev.Update();
				}
				else
				{
					spview.ViewFields.Delete(strInternalNameStatusField);
				}
				spview.Update();
			}
			catch (SPException)
			{
				this.DirtyProps();
			}
			catch (UnauthorizedAccessException)
			{
				this.DirtyProps();
			}
			finally
			{
				SPSecurity.CatchAccessDeniedException = catchAccessDeniedException;
			}
		}

		// Token: 0x06007763 RID: 30563 RVA: 0x0037334C File Offset: 0x0037154C
		protected internal virtual void SetAttributesForPropertiesXML(XmlTextWriter w)
		{
			w.WriteAttributeString("AllowDeletion", this.AllowDeletion.ToString());
			w.WriteAttributeString("AllowMultiResponses", this.AllowMultiResponses.ToString());
			w.WriteAttributeString("EnableAttachments", this.EnableAttachments.ToString());
			w.WriteAttributeString("EnableModeration", this.EnableModeration.ToString());
			w.WriteAttributeString("EnableVersioning", this.EnableVersioning.ToString());
			w.WriteAttributeString("HasExternalDataSource", this.HasExternalDataSource.ToString(CultureInfo.InvariantCulture));
			w.WriteAttributeString("Hidden", this.Hidden.ToString());
			w.WriteAttributeString("MultipleDataList", this.MultipleDataList.ToString());
			w.WriteAttributeString("Ordered", this.Ordered.ToString());
			w.WriteAttributeString("ShowUser", this.ShowUser.ToString());
			w.WriteAttributeString("EnablePeopleSelector", this.EnablePeopleSelector.ToString());
			w.WriteAttributeString("EnableResourceSelector", this.EnableResourceSelector.ToString());
			w.WriteAttributeString("EnableMinorVersion", this.EnableMinorVersions.ToString());
			w.WriteAttributeString("RequireCheckout", this.ForceCheckout.ToString());
			w.WriteAttributeString("ThrottleListOperations", this.IsThrottled.ToString());
			w.WriteAttributeString("ExcludeFromOfflineClient", this.EffectiveExcludeFromOfflineClient.ToString());
			w.WriteAttributeString("CanOpenFileAsync", this.CanOpenFileAsync.ToString());
			w.WriteAttributeString("EnableFolderCreation", this.EnableFolderCreation.ToString());
			w.WriteAttributeString("IrmEnabled", this.IrmEnabled.ToString());
			w.WriteAttributeString("IrmSyncable", this.IrmEnabled.ToString());
			w.WriteAttributeString("IsApplicationList", this.IsApplicationList.ToString());
			w.WriteAttributeString("PreserveEmptyValues", ((this.Flags & 140737488355328UL) != 0UL).ToString());
			w.WriteAttributeString("StrictTypeCoercion", ((this.Flags & 72057594037927936UL) != 0UL).ToString());
			w.WriteAttributeString("EnforceDataValidation", this.EnforceDataValidation.ToString());
			w.WriteAttributeString("MaxItemsPerThrottledOperation", this.ParentWeb.Site.WebApplication.MaxItemsPerThrottledOperation.ToString(CultureInfo.InvariantCulture));
		}

		// Token: 0x06007764 RID: 30564 RVA: 0x0037361C File Offset: 0x0037181C
		private void WriteValidationPropertiesXml(XmlTextWriter w)
		{
			string validationFormulaWithFieldInternalNames = this.ValidationFormulaWithFieldInternalNames;
			string validationMessage = this.ValidationMessage;
			if (string.IsNullOrEmpty(validationFormulaWithFieldInternalNames) && string.IsNullOrEmpty(validationMessage))
			{
				return;
			}
			w.WriteStartElement("Validation");
			if (!string.IsNullOrEmpty(validationMessage))
			{
				w.WriteAttributeString("Message", validationMessage);
			}
			if (!string.IsNullOrEmpty(validationFormulaWithFieldInternalNames))
			{
				w.WriteString(validationFormulaWithFieldInternalNames);
			}
			w.WriteEndElement();
			if (!string.IsNullOrEmpty(validationFormulaWithFieldInternalNames))
			{
				w.WriteStartElement("ValidationDisplayNames");
				w.WriteString(validationFormulaWithFieldInternalNames);
				w.WriteEndElement();
			}
		}

		// Token: 0x06007765 RID: 30565 RVA: 0x0037369C File Offset: 0x0037189C
		private Guid DeleteCore(DeleteOp deleteOp)
		{
			Guid guid2;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("ListDelete", TaggingUtilities.ReserveTag(4248664U), TaggingUtilities.ReserveTag(4248665U), TaggingUtilities.ReserveTag(4536064U), SPLogType.Engagement, null))
			{
				try
				{
					SPWeb parentWeb = this.ParentWeb;
					Guid guid;
					parentWeb.Request.DeleteList(parentWeb.Url, this.InternalName, (uint)deleteOp, out guid);
					this.m_Lists.SetListsStateAsDirty();
					spreliabilityMonitor.Success(null);
					guid2 = guid;
				}
				catch (Exception ex)
				{
					if (ex is SPException)
					{
						SPException ex2 = ex as SPException;
						if (ex2 is SPQueryThrottledException)
						{
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(4536031U), ex, null);
						}
						else
						{
							int errorCode = ex2.ErrorCode;
							if (errorCode != -2147016498)
							{
								if (errorCode != -2130575299)
								{
									if (errorCode == -2130575157)
									{
										spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(4536034U), ex, null);
									}
								}
								else
								{
									spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(4536033U), ex, null);
								}
							}
							else
							{
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(4536032U), ex, null);
							}
						}
					}
					else if (ex is UnauthorizedAccessException)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(4536035U), ex, null);
					}
					spreliabilityMonitor.UnexpectedFailure(ex, null);
					throw;
				}
			}
			return guid2;
		}

		// Token: 0x06007766 RID: 30566 RVA: 0x003737F0 File Offset: 0x003719F0
		[ClientCallableExceptionConstraint(FixedId = "a", ErrorCode = -2130575157, Condition = "This list cannot be deleted because it has related lists with relationship behavior constraints.", ErrorType = typeof(SPException))]
		[ClientCallableExceptionConstraint(FixedId = "listnotdeletable", ErrorCode = -2147016498, Condition = "The list can not be deleted.", ErrorType = typeof(SPException))]
		[ClientCallableExceptionConstraint(FixedId = "listuniquenotdeletable", ErrorCode = -2130575299, Condition = "The list can not be deleted.", ErrorType = typeof(SPException))]
		[ClientCallableMethod(Name = "DeleteObject", RemoveThisObjectFromParentCollection = true)]
		public void Delete()
		{
			SPFeatureUseProvider.LogFeatureUse("Content Management.Content.Lists.Remove");
			this.DeleteCore(DeleteOp.Delete);
		}

		// Token: 0x06007767 RID: 30567 RVA: 0x00373804 File Offset: 0x00371A04
		[ClientCallableExceptionConstraint(FixedId = "listuniquenotdeletable", ErrorCode = -2130575299, Condition = "The list can not be deleted.", ErrorType = typeof(SPException))]
		[ClientCallableExceptionConstraint(FixedId = "a", ErrorCode = -2130575157, Condition = "This list cannot be deleted because it has related lists with relationship behavior constraints.", ErrorType = typeof(SPException))]
		[ClientCallableExceptionConstraint(FixedId = "listnotdeletable", ErrorCode = -2147016498, Condition = "The list can not be deleted.", ErrorType = typeof(SPException))]
		[ClientCallableMethod(RemoveThisObjectFromParentCollection = true)]
		public Guid Recycle()
		{
			SPFeatureUseProvider.LogFeatureUse("Content Management.Content.Lists.Close");
			return this.DeleteCore(DeleteOp.Recycle);
		}

		// Token: 0x170022D7 RID: 8919
		// (get) Token: 0x06007768 RID: 30568 RVA: 0x00373817 File Offset: 0x00371A17
		[ClientCallable]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		public SPContentTypeCollection ContentTypes
		{
			get
			{
				if (this.m_ctcol == null)
				{
					this.m_ctcol = new SPContentTypeCollection(this);
				}
				return this.m_ctcol;
			}
		}

		// Token: 0x06007769 RID: 30569 RVA: 0x00373833 File Offset: 0x00371A33
		internal SPContentTypeCollection GetContentTypes(IList<Exception> exceptions)
		{
			if (this.m_ctcol == null)
			{
				this.m_ctcol = new SPContentTypeCollection(this, exceptions);
			}
			return this.m_ctcol;
		}

		// Token: 0x0600776A RID: 30570 RVA: 0x00373850 File Offset: 0x00371A50
		public SPContentTypeId GetDirectChildContentType(SPContentTypeId contentTypeId)
		{
			SPContentTypeCollection contentTypes = this.ContentTypes;
			int generations = contentTypeId.Generations;
			foreach (object obj in contentTypes)
			{
				SPContentType spcontentType = (SPContentType)obj;
				SPContentTypeId id = spcontentType.Id;
				if (id.IsChildOf(contentTypeId) && id.Generations == generations + 1)
				{
					return id;
				}
			}
			throw new ArgumentException();
		}

		// Token: 0x0600776B RID: 30571 RVA: 0x003738E0 File Offset: 0x00371AE0
		internal void ResetContentTypes()
		{
			this.m_ctcol = null;
		}

		// Token: 0x170022D8 RID: 8920
		// (get) Token: 0x0600776C RID: 30572 RVA: 0x003738EC File Offset: 0x00371AEC
		internal IList<SPContentType> DefaultContentTypeOrder
		{
			get
			{
				IList<SPContentType> list = new List<SPContentType>();
				foreach (object obj in this.ContentTypes)
				{
					SPContentType spcontentType = (SPContentType)obj;
					if (spcontentType.IsAllowedInContentTypeOrder)
					{
						list.Add(spcontentType);
					}
				}
				return list;
			}
		}

		// Token: 0x170022D9 RID: 8921
		// (get) Token: 0x0600776D RID: 30573 RVA: 0x00373954 File Offset: 0x00371B54
		[ClientCallable]
		public SPEventReceiverDefinitionCollection EventReceivers
		{
			get
			{
				if (this.m_eventReceivers == null)
				{
					this.m_eventReceivers = new SPEventReceiverDefinitionCollection(this);
				}
				return this.m_eventReceivers;
			}
		}

		// Token: 0x0600776E RID: 30574 RVA: 0x00373970 File Offset: 0x00371B70
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedMethod)]
		protected void EnsurePropsFresh()
		{
			if ((int)this.m_arrListProps[(int)((UIntPtr)14), (int)((UIntPtr)this.m_iRow)] != -1)
			{
				return;
			}
			SPSecurity.SetListInHttpContext(HttpContext.Current, this.InternalName);
			SP2DSafeArrayWriter sp2DSafeArrayWriter = new SP2DSafeArrayWriter();
			int num = 0;
			this.m_Lists.Web.Request.GetListsWithCallback(this.m_Lists.Web.DefaultUrl, SPResourcePath.ToStorePath(this.m_Lists.Web.DefaultPath), this.m_Lists.Web.ID, this.InternalName, (int)this.BaseType, -1, -1, this.m_Lists.m_dwGetListFlags, (uint)this.m_Lists.m_filterFlags, this.m_Lists.m_bPrefetchMetadata, this.m_Lists.m_bSecurityTrim, this.m_Lists.m_bGetSecurityData, this.m_Lists.m_bPrefetchRelatedFields, sp2DSafeArrayWriter, out num);
			int rowCount = sp2DSafeArrayWriter.RowCount;
			uint columnCount = (uint)sp2DSafeArrayWriter.ColumnCount;
			for (uint num2 = 0U; num2 < columnCount; num2 += 1U)
			{
				this.m_arrListProps[(int)((UIntPtr)num2), (int)((UIntPtr)this.m_iRow)] = sp2DSafeArrayWriter.ChunkedDataArray[(int)num2, 0];
			}
		}

		// Token: 0x0600776F RID: 30575 RVA: 0x00373A90 File Offset: 0x00371C90
		private void EnsureListsPlusPropertiesFresh()
		{
			if (!this.m_FetchedListsPlusProps)
			{
				uint dwGetListFlags = this.m_Lists.m_dwGetListFlags;
				try
				{
					this.m_Lists.m_dwGetListFlags |= 32U;
					this.DirtyProps();
					this.EnsurePropsFresh();
					this.m_FetchedListsPlusProps = true;
				}
				finally
				{
					this.m_Lists.m_dwGetListFlags = dwGetListFlags;
				}
			}
		}

		// Token: 0x06007770 RID: 30576 RVA: 0x00373AF8 File Offset: 0x00371CF8
		internal void DirtyProps()
		{
			this.m_arrListProps[(int)((UIntPtr)14), (int)((UIntPtr)this.m_iRow)] = -1;
			this.m_cWns = -1;
			this.m_fieldIndexes = null;
			this.m_Lists.Web.Request.ClearListCache();
		}

		// Token: 0x06007771 RID: 30577 RVA: 0x00373B38 File Offset: 0x00371D38
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.MarshalByRefObject)]
		public void WriteRssFeed(Stream outputStream)
		{
			this.WriteRssFeed(outputStream, -1);
		}

		// Token: 0x06007772 RID: 30578 RVA: 0x00373B44 File Offset: 0x00371D44
		internal void EnsureRssView()
		{
			StringCollection stringCollection = new StringCollection();
			if (this.Views.GetViewByDisplayName("RssView", false) == null)
			{
				this.Views.Add("RssView", stringCollection, string.Empty, 25U, false, false);
			}
			SPView spview = this.Views["RssView"];
			spview.Hidden = true;
			SPViewFieldCollection viewFields = spview.ViewFields;
			viewFields.DeleteAll();
			foreach (object obj in this.Fields)
			{
				SPField spfield = (SPField)obj;
				if (SPRssUtility.CanIncludeInDescription(spfield) && !SPRssUtility.IsAutomaticallyMapped(spfield) && spfield.Reorderable)
				{
					viewFields.Add(spfield);
				}
			}
			spview.Update();
		}

		// Token: 0x06007773 RID: 30579 RVA: 0x00373C1C File Offset: 0x00371E1C
		public void EnsureRssSettings()
		{
			string text = RssDefault.ListChannelTitle(this.ParentWeb, this);
			string text2 = RssDefault.ListChannelDescription(this.ParentWeb, this);
			string text3 = RssDefault.ImageUrl(this.ParentWeb);
			SPFolder rootFolder = this.RootFolder;
			Hashtable properties = rootFolder.Properties;
			string text4 = "vti_rss_";
			properties[text4 + "DisplayOnQuicklaunch"] = 0;
			properties[text4 + "DisplayRssIcon"] = 1;
			properties[text4 + "LimitDescriptionLength"] = RssDefault.LimitDescriptionLength;
			properties[text4 + "ChannelTitle"] = text;
			properties[text4 + "ChannelDescription"] = text2;
			properties[text4 + "ChannelImageUrl"] = text3;
			properties[text4 + "ItemLimit"] = (int)RssDefault.ItemLimit;
			properties[text4 + "DayLimit"] = (int)RssDefault.DayLimit;
			rootFolder.Update();
			this.EnsureRssView();
		}

		// Token: 0x06007774 RID: 30580 RVA: 0x00373D36 File Offset: 0x00371F36
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.MarshalByRefObject)]
		public void WriteRssFeed(Stream outputStream, int meetingInstanceId)
		{
			this.WriteRssFeed(outputStream, meetingInstanceId, null);
		}

		// Token: 0x06007775 RID: 30581 RVA: 0x00373D41 File Offset: 0x00371F41
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.MarshalByRefObject)]
		public void WriteRssFeed(Stream outputStream, int meetingInstanceId, SPView spView)
		{
			new SPRssUtility().GenerateRssListFeed(this, outputStream, meetingInstanceId, spView);
		}

		// Token: 0x06007776 RID: 30582 RVA: 0x00373D51 File Offset: 0x00371F51
		public SPChangeCollection GetChanges()
		{
			return this.GetChanges(new SPChangeQuery(true, true));
		}

		// Token: 0x06007777 RID: 30583 RVA: 0x00373D60 File Offset: 0x00371F60
		public SPChangeCollection GetChanges(SPChangeToken changeToken)
		{
			return new SPChangeCollection(this, new SPChangeQuery(true, true)
			{
				ChangeTokenStart = changeToken
			});
		}

		// Token: 0x06007778 RID: 30584 RVA: 0x00373D83 File Offset: 0x00371F83
		public SPChangeCollection GetChanges(SPChangeToken changeToken, SPChangeToken changeTokenEnd)
		{
			return this.GetChanges(changeToken, changeTokenEnd, false, 1000L);
		}

		// Token: 0x06007779 RID: 30585 RVA: 0x00373D94 File Offset: 0x00371F94
		internal SPChangeCollection GetChanges(SPChangeToken changeToken, SPChangeToken changeTokenEnd, bool ignoreStartNotFoundError, long fetchLimit)
		{
			return new SPChangeCollection(this, new SPChangeQuery(true, true)
			{
				ChangeTokenStart = changeToken,
				ChangeTokenEnd = changeTokenEnd,
				IgnoreStartTokenNotFoundError = ignoreStartNotFoundError,
				FetchLimit = fetchLimit
			});
		}

		// Token: 0x0600777A RID: 30586 RVA: 0x00373DCD File Offset: 0x00371FCD
		[ClientCallable]
		public SPChangeCollection GetChanges([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPChangeQuery query)
		{
			return new SPChangeCollection(this, query);
		}

		// Token: 0x0600777B RID: 30587 RVA: 0x00373DD8 File Offset: 0x00371FD8
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		[ClientCallableMethod(Name = "GetListItemChangesSinceToken", CacheReturnValue = false, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
		internal Stream GetListItemChangesSinceToken(SPChangeLogItemQuery query)
		{
			if (query == null)
			{
				throw new ArgumentNullException("query");
			}
			if (RESTfulOperationContext.Current != null && HttpContext.Current != null)
			{
				HttpContext.Current.Response.ContentType = "text/xml";
			}
			if (string.IsNullOrEmpty(query.Query))
			{
				query.Query = "<Query />";
			}
			if (string.IsNullOrEmpty(query.Contains))
			{
				query.Contains = "<Contains />";
			}
			if (string.IsNullOrEmpty(query.ViewFields))
			{
				query.ViewFields = "<ViewFields />";
			}
			if (string.IsNullOrEmpty(query.RowLimit))
			{
				query.RowLimit = "0";
			}
			SPListItemChangesHelper splistItemChangesHelper = new SPListItemChangesHelper(HttpContext.Current, this, query.ViewName);
			SPChunkedStringBuffer listItemChangesSinceTokenCore = splistItemChangesHelper.GetListItemChangesSinceTokenCore(this.ID.ToString(), query.ViewName, query.Query, query.ViewFields, query.RowLimit, query.QueryOptions, string.IsNullOrEmpty(query.ChangeToken) ? null : query.ChangeToken, query.Contains, null, null, false);
			if (listItemChangesSinceTokenCore != null)
			{
				listItemChangesSinceTokenCore.Insert(0, "<?xml version=\"1.0\" encoding=\"utf-8\" ?><GetListItemChangesSinceTokenResult>");
				listItemChangesSinceTokenCore.Append("</GetListItemChangesSinceTokenResult>");
				return listItemChangesSinceTokenCore.CreateUTF8ReadonlyStream();
			}
			return null;
		}

		// Token: 0x170022DA RID: 8922
		// (get) Token: 0x0600777C RID: 30588 RVA: 0x00373F04 File Offset: 0x00372104
		[ClientCallableProperty(Name = "Activities", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true, ExcludeFromDefaultRetrieve = true)]
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		internal SPActivityEntitySet Activities
		{
			get
			{
				if (SPContext.Current != null && !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.GetListActivities))
				{
					return null;
				}
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				SPActivityEntitySet spactivityEntitySet2;
				using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPList.Activities", TaggingUtilities.ReserveTag(21780165U), TaggingUtilities.ReserveTag(21780166U), TaggingUtilities.ReserveTag(21780167U), SPLogType.Engagement, dictionary))
				{
					SPActivityEntitySet spactivityEntitySet = null;
					try
					{
						this.CheckPermissions(SPBasePermissions.ViewListItems);
						spactivityEntitySet = new SPActivityEntitySet(this);
						spreliabilityMonitor.Success(dictionary);
					}
					catch (UnauthorizedAccessException ex)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21780168U), ex, null);
						throw;
					}
					catch (Exception ex2)
					{
						ULS.SendTraceTag(21780169U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPList.Activities: Exception while getting SPList Activities. Exception: [{0}]", new object[] { ex2 });
						spreliabilityMonitor.UnexpectedFailure(ex2, null);
						throw;
					}
					spactivityEntitySet2 = spactivityEntitySet;
				}
				return spactivityEntitySet2;
			}
		}

		// Token: 0x0600777D RID: 30589 RVA: 0x00373FF8 File Offset: 0x003721F8
		[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.RESTful, Name = "getFileExtendedActivities", OperationType = OperationType.Read, IsBeta = true)]
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		internal SPActivityEntitySet GetFileExtendedActivities(List<Guid> docIds, bool badgeOnly = false)
		{
			if (docIds == null || docIds.Count < 1)
			{
				ULS.SendTraceTag(34940114U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPList.GetFileExtendedActivities: the input docIds is empty");
				throw new ArgumentNullException("docIds");
			}
			if (SPContext.Current != null && !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.GetListFileExtendedActivities))
			{
				return null;
			}
			if (docIds.Count<Guid>() > 50)
			{
				ULS.SendTraceTag(34940115U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPList.GetFileExtendedActivities: Number of DocIDs should not be more than 50.");
				throw new ArgumentOutOfRangeException("Max number of DocIDs allowed = 50.");
			}
			if (this.ParentWeb == null || this.ParentWeb.CurrentUser == null)
			{
				ULS.SendTraceTag(34940116U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPList.GetFileExtendedActivities: Cannot get current user information.");
				throw new InvalidOperationException("SPList.GetFileExtendedActivities: Cannot get current user information");
			}
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("DocIds", string.Join<Guid>(",", docIds.ToArray<Guid>()));
			SPActivityEntitySet spactivityEntitySet2;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPList.GetFileExtendedActivities", TaggingUtilities.ReserveTag(34940117U), TaggingUtilities.ReserveTag(34940118U), TaggingUtilities.ReserveTag(34940119U), SPComponentId.SPActivities, SPFeatureId.SPActivities_Badging, SPOperationId.SPActivities_GetFileExtendedActivities, SPLogType.Engagement, dictionary))
			{
				SPActivityEntitySet spactivityEntitySet = null;
				try
				{
					this.CheckPermissions(SPBasePermissions.ViewListItems);
					spactivityEntitySet = SPActivityEntitySet.GetFileExtendedActivityEntitySet(this, docIds, this.ParentWeb.CurrentUser.ID, badgeOnly);
					spreliabilityMonitor.Success(dictionary);
				}
				catch (UnauthorizedAccessException ex)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(34940120U), ex, null);
					throw;
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(34940121U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPList.GetFileExtendedActivities: Exception while getting SPList FileExtendedActivities. Exception: [{0}]", new object[] { ex2 });
					spreliabilityMonitor.UnexpectedFailure(ex2, null);
					throw;
				}
				spactivityEntitySet2 = spactivityEntitySet;
			}
			return spactivityEntitySet2;
		}

		// Token: 0x0600777E RID: 30590 RVA: 0x003741C0 File Offset: 0x003723C0
		internal SPActivityCollection GetFileExtendedActivityProperties(List<Guid> docIds, bool badgeOnly = false)
		{
			if (docIds == null || docIds.Count < 1)
			{
				ULS.SendTraceTag(33855327U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPList.GetFileExtendedActivityProperties: the input docIds is empty");
				throw new ArgumentNullException("docIds");
			}
			if (SPContext.Current != null && !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.GetListFileExtendedActivities))
			{
				return null;
			}
			if (docIds.Count > 50)
			{
				ULS.SendTraceTag(33855328U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPList.GetFileExtendedActivityProperties: Number of DocIDs should not be more than 50.");
				throw new ArgumentException("Max number of DocIDs allowed = 50.");
			}
			if (this.ParentWeb == null || this.ParentWeb.CurrentUser == null)
			{
				ULS.SendTraceTag(33855329U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPList.GetFileExtendedActivityProperties: Cannot get current user information.");
				throw new InvalidOperationException("SPList.GetFileExtendedActivityProperties: Cannot get current user information");
			}
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("DocIds", string.Join<Guid>(",", docIds.ToArray<Guid>()));
			SPActivityCollection spactivityCollection2;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPList.GetFileExtendedActivityProperties", TaggingUtilities.ReserveTag(33855330U), TaggingUtilities.ReserveTag(33855331U), TaggingUtilities.ReserveTag(33855360U), SPComponentId.SPActivities, SPFeatureId.SPActivities_Badging, SPOperationId.SPActivities_GetFileExtendedActivities, SPLogType.Engagement, dictionary))
			{
				SPActivityCollection spactivityCollection = null;
				try
				{
					this.CheckPermissions(SPBasePermissions.ViewListItems);
					SPActivityQuery fileExtendedActivityQuery = SPActivityQuery.GetFileExtendedActivityQuery(docIds, this.ParentWeb.CurrentUser.ID);
					fileExtendedActivityQuery.RequireSecurityTrim = true;
					spactivityCollection = new SPActivityCollection(this, fileExtendedActivityQuery, null, SPActivityCollection.ActivityQueryScope.BadgeQuery, badgeOnly);
					spreliabilityMonitor.Success(dictionary);
				}
				catch (UnauthorizedAccessException ex)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(33855361U), ex, null);
					throw;
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(33855362U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPList.GetFileExtendedActivityProperties: Exception while getting SPList FileExtendedActivities. Exception: [{0}]", new object[] { ex2 });
					spreliabilityMonitor.UnexpectedFailure(ex2, null);
					throw;
				}
				spactivityCollection2 = spactivityCollection;
			}
			return spactivityCollection2;
		}

		// Token: 0x170022DB RID: 8923
		// (get) Token: 0x0600777F RID: 30591 RVA: 0x00374398 File Offset: 0x00372598
		[ClientCallable]
		public SPChangeToken CurrentChangeToken
		{
			get
			{
				return new SPChangeToken(this);
			}
		}

		// Token: 0x170022DC RID: 8924
		// (get) Token: 0x06007780 RID: 30592 RVA: 0x003743A0 File Offset: 0x003725A0
		internal SPChangeToken EarliestChangeToken
		{
			get
			{
				return new SPChangeToken(this, true);
			}
		}

		// Token: 0x170022DD RID: 8925
		// (get) Token: 0x06007781 RID: 30593 RVA: 0x003743A9 File Offset: 0x003725A9
		public override SPSecurableObject FirstUniqueAncestorSecurableObject
		{
			get
			{
				if (this.RoleAssignments.Id == this.ParentWeb.RoleAssignments.Id)
				{
					return this.ParentWeb.FirstUniqueAncestorSecurableObject;
				}
				return this;
			}
		}

		// Token: 0x170022DE RID: 8926
		// (get) Token: 0x06007782 RID: 30594 RVA: 0x003743DA File Offset: 0x003725DA
		internal bool FetchedInfoForCurrentFolder
		{
			get
			{
				return this.m_bFetchedInfoForCurrentFolder;
			}
		}

		// Token: 0x170022DF RID: 8927
		// (get) Token: 0x06007783 RID: 30595 RVA: 0x003743E2 File Offset: 0x003725E2
		public override SPBasePermissions EffectiveBasePermissions
		{
			get
			{
				if (!this.m_bFetchedEffectivePermMask)
				{
					this.m_EffectivePermMask = this.GetEffectiveBasePermissions(true);
					this.m_bFetchedEffectivePermMask = true;
				}
				return this.m_EffectivePermMask | SPSecurity.PermissionsAdded.Permissions;
			}
		}

		// Token: 0x06007784 RID: 30596 RVA: 0x00374414 File Offset: 0x00372614
		internal SPBasePermissions GetEffectiveBasePermissions(bool includeExternalDataSourcePerms)
		{
			SPWeb parentWeb = this.ParentWeb;
			SPBasePermissions spbasePermissions = (SPBasePermissions)parentWeb.Request.GetWebListPermMask(parentWeb.Url, this.InternalName);
			if (includeExternalDataSourcePerms && this.HasExternalDataSource)
			{
				try
				{
					SPListDataSource dataSource = this.DataSource;
					if (!dataSource.HasCreator)
					{
						spbasePermissions &= ~SPBasePermissions.AddListItems;
					}
					if (!dataSource.HasUpdater)
					{
						spbasePermissions &= ~SPBasePermissions.EditListItems;
					}
					if (!dataSource.SupportsDelete)
					{
						spbasePermissions &= ~SPBasePermissions.DeleteListItems;
					}
				}
				catch (SPException ex)
				{
					Exception ex2;
					for (ex2 = ex; ex2 != null; ex2 = ex2.InnerException)
					{
						if (ex2 is MetadataObjectNotFoundException)
						{
							ULS.SendTraceTag(2213650U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Entity has been deleted, ListItems permissions removed as they can not be evaluated.");
							spbasePermissions &= ~SPBasePermissions.AddListItems;
							spbasePermissions &= ~SPBasePermissions.EditListItems;
							spbasePermissions &= ~SPBasePermissions.DeleteListItems;
							break;
						}
					}
					if (ex2 == null)
					{
						throw;
					}
				}
			}
			return spbasePermissions;
		}

		// Token: 0x170022E0 RID: 8928
		// (get) Token: 0x06007785 RID: 30597 RVA: 0x003744E4 File Offset: 0x003726E4
		public SPBasePermissions EffectiveBasePermissionsForUI
		{
			get
			{
				if (!this.ReadOnlyUI)
				{
					return this.EffectiveBasePermissions;
				}
				return this.EffectiveBasePermissions & ~(SPBasePermissions.AddListItems | SPBasePermissions.EditListItems | SPBasePermissions.DeleteListItems | SPBasePermissions.ApproveItems | SPBasePermissions.DeleteVersions | SPBasePermissions.CancelCheckout);
			}
		}

		// Token: 0x170022E1 RID: 8929
		// (get) Token: 0x06007786 RID: 30598 RVA: 0x00374502 File Offset: 0x00372702
		[ClientCallableProperty(Name = "EffectiveBasePermissions", ExcludeFromDefaultRetrieve = true)]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		internal SPBasePermissions_Client EffectiveBasePermissions_Client
		{
			get
			{
				return new SPBasePermissions_Client(this.EffectiveBasePermissions);
			}
		}

		// Token: 0x170022E2 RID: 8930
		// (get) Token: 0x06007787 RID: 30599 RVA: 0x0037450F File Offset: 0x0037270F
		[ClientCallableProperty(Name = "EffectiveBasePermissionsForUI", ExcludeFromDefaultRetrieve = true)]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		internal SPBasePermissions_Client EffectiveBasePermissionsForUI_Client
		{
			get
			{
				return new SPBasePermissions_Client(this.EffectiveBasePermissionsForUI);
			}
		}

		// Token: 0x170022E3 RID: 8931
		// (get) Token: 0x06007788 RID: 30600 RVA: 0x0037451C File Offset: 0x0037271C
		public SPBasePermissions EffectiveFolderPermissions
		{
			get
			{
				this.EnsureCurrentFolderInfo();
				return this.m_EffectivePermMaskForCurrentFolder | SPSecurity.PermissionsAdded.Permissions;
			}
		}

		// Token: 0x170022E4 RID: 8932
		// (get) Token: 0x06007789 RID: 30601 RVA: 0x00374535 File Offset: 0x00372735
		public SPBasePermissions EffectiveFolderPermissionsForUI
		{
			get
			{
				if (!this.ReadOnlyUI)
				{
					return this.EffectiveFolderPermissions;
				}
				return this.EffectiveFolderPermissions & ~(SPBasePermissions.AddListItems | SPBasePermissions.EditListItems | SPBasePermissions.DeleteListItems | SPBasePermissions.ApproveItems | SPBasePermissions.DeleteVersions | SPBasePermissions.CancelCheckout);
			}
		}

		// Token: 0x0600778A RID: 30602 RVA: 0x00374554 File Offset: 0x00372754
		private void EnsureCurrentFolderInfo()
		{
			if (!this.m_bFetchedInfoForCurrentFolder)
			{
				SPWeb parentWeb = this.ParentWeb;
				string text = null;
				SPContext spcontext = SPContext.Current;
				if (spcontext != null)
				{
					text = spcontext.QueryStringRootFolderUrl;
				}
				if (string.IsNullOrEmpty(text))
				{
					this.m_EffectivePermMaskForCurrentFolder = this.EffectiveBasePermissions;
				}
				else
				{
					bool flag;
					SPBasePermissions listCurrentFolderInfo = (SPBasePermissions)parentWeb.Request.GetListCurrentFolderInfo(parentWeb.Url, this.InternalName, out this.m_CurrentFolderId, out flag);
					if (flag)
					{
						this.m_EffectivePermMaskForCurrentFolder = listCurrentFolderInfo;
					}
					else
					{
						SPListItem splistItem = null;
						try
						{
							if (SPList.UseSPResourcePath)
							{
								splistItem = parentWeb.GetItem(SPResourcePath.FromDecodedUrl(text), false, false, false, new string[0]);
							}
							else
							{
								splistItem = parentWeb.GetItem(text, false, false, false, new string[0]);
							}
						}
						catch (UriFormatException)
						{
							splistItem = null;
						}
						if (splistItem == null)
						{
							this.m_EffectivePermMaskForCurrentFolder = this.EffectiveBasePermissions;
							if (spcontext != null)
							{
								spcontext.QueryStringRootFolderUrl = null;
							}
							this.m_bBadRootFolder = true;
						}
						else
						{
							this.m_EffectivePermMaskForCurrentFolder = splistItem.EffectiveBasePermissions;
							this.m_CurrentFolderId = splistItem.ID;
							if (!SPKillSwitch.IsActivated(SPList.s_guidProgIdListContextInfo, "4/23/2018", "Add ProgId to ListContextInfo"))
							{
								this.m_CurrentFolderProgId = splistItem.ProgId;
							}
						}
					}
				}
				this.m_bFetchedInfoForCurrentFolder = true;
			}
		}

		// Token: 0x0600778B RID: 30603 RVA: 0x00374684 File Offset: 0x00372884
		public override void CheckPermissions(SPBasePermissions permissionMask)
		{
			SPSecurity.SetListInHttpContext(HttpContext.Current, this.InternalName);
			base.CheckPermissions(permissionMask);
		}

		// Token: 0x0600778C RID: 30604 RVA: 0x0037469D File Offset: 0x0037289D
		public bool DoesUserHavePermissionsForUI(SPBasePermissions permissionMask)
		{
			return permissionMask == SPBasePermissions.EmptyMask || (this.EffectiveBasePermissionsForUI & permissionMask) == permissionMask;
		}

		// Token: 0x0600778D RID: 30605 RVA: 0x003746B1 File Offset: 0x003728B1
		public bool DoesUserHavePermissions(SPBasePermissions permissionMask, bool checkFolder)
		{
			if (checkFolder)
			{
				return (this.EffectiveFolderPermissions & permissionMask) == permissionMask;
			}
			return (this.EffectiveBasePermissions & permissionMask) == permissionMask;
		}

		// Token: 0x0600778E RID: 30606 RVA: 0x003746CD File Offset: 0x003728CD
		public bool DoesUserHavePermissionsForUI(SPBasePermissions permissionMask, bool checkFolder)
		{
			if (checkFolder)
			{
				return (this.EffectiveFolderPermissionsForUI & permissionMask) == permissionMask;
			}
			return (this.EffectiveBasePermissionsForUI & permissionMask) == permissionMask;
		}

		// Token: 0x0600778F RID: 30607 RVA: 0x003746E9 File Offset: 0x003728E9
		public override SPBasePermissions GetUserEffectivePermissions(string userName)
		{
			return Microsoft.SharePoint.Utilities.SPUtility.GetPermissions(userName, this.ParentWeb, this, false);
		}

		// Token: 0x06007790 RID: 30608 RVA: 0x003746F9 File Offset: 0x003728F9
		[ClientCallableMethod(Name = "GetUserEffectivePermissions", OperationType = OperationType.Read)]
		internal SPBasePermissions_Client GetUserEffectivePermissions_Client([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string userName)
		{
			if (string.IsNullOrEmpty(userName))
			{
				throw new ArgumentNullException("userName");
			}
			return new SPBasePermissions_Client(this.GetUserEffectivePermissions(userName));
		}

		// Token: 0x06007791 RID: 30609 RVA: 0x0037471A File Offset: 0x0037291A
		internal override SPBasePermissions GetUserEffectivePermissionsOptimized(SPUser user)
		{
			return Microsoft.SharePoint.Utilities.SPUtility.GetPermissionsOptimized(user, this.ParentWeb, this);
		}

		// Token: 0x06007792 RID: 30610 RVA: 0x00374729 File Offset: 0x00372929
		public override SPPermissionInfo GetUserEffectivePermissionInfo(string userName)
		{
			return Microsoft.SharePoint.Utilities.SPUtility.GetPermissionInfo(userName, this.ParentWeb, this);
		}

		// Token: 0x06007793 RID: 30611 RVA: 0x00374738 File Offset: 0x00372938
		public bool DoesUserHavePermissions(SPUser user, SPBasePermissions permissionMask)
		{
			return Microsoft.SharePoint.Utilities.SPUtility.DoesUserHavePermissions(user, permissionMask, this);
		}

		// Token: 0x06007794 RID: 30612 RVA: 0x00374742 File Offset: 0x00372942
		internal void ThrowIfResetRoleInheritanceNotAllowed()
		{
		}

		// Token: 0x06007795 RID: 30613 RVA: 0x00374744 File Offset: 0x00372944
		[ClientCallable]
		public override void ResetRoleInheritance()
		{
			this.ThrowIfResetRoleInheritanceNotAllowed();
			base.ResetRoleInheritance();
			this.m_arrListProps[(int)((UIntPtr)33), (int)((UIntPtr)this.m_iRow)] = this.SecurableObjectImpl.ScopeId;
		}

		// Token: 0x06007796 RID: 30614 RVA: 0x00374777 File Offset: 0x00372977
		[ClientCallable]
		public override void BreakRoleInheritance(bool copyRoleAssignments, bool clearSubscopes)
		{
			base.BreakRoleInheritance(copyRoleAssignments, clearSubscopes);
			this.m_arrListProps[(int)((UIntPtr)33), (int)((UIntPtr)this.m_iRow)] = this.SecurableObjectImpl.ScopeId;
		}

		// Token: 0x170022E5 RID: 8933
		// (get) Token: 0x06007797 RID: 30615 RVA: 0x003747A6 File Offset: 0x003729A6
		// (set) Token: 0x06007798 RID: 30616 RVA: 0x003747BC File Offset: 0x003729BC
		public string SendToLocationName
		{
			get
			{
				if (this.m_SendToLocationName == null)
				{
					this.SplitSendToLocationProperties();
				}
				return this.m_SendToLocationName;
			}
			set
			{
				if (value == null || value.Length > 255)
				{
					throw new ArgumentException();
				}
				this.m_bSendToLocationSet = true;
				this.m_SendToLocationName = value;
			}
		}

		// Token: 0x170022E6 RID: 8934
		// (get) Token: 0x06007799 RID: 30617 RVA: 0x003747E2 File Offset: 0x003729E2
		// (set) Token: 0x0600779A RID: 30618 RVA: 0x003747F8 File Offset: 0x003729F8
		public string SendToLocationUrl
		{
			get
			{
				if (this.m_SendToLocationUrl == null)
				{
					this.SplitSendToLocationProperties();
				}
				return this.m_SendToLocationUrl;
			}
			set
			{
				if (value == null || value.Length > 255)
				{
					throw new ArgumentException();
				}
				this.m_SendToLocationUrl = value;
				this.m_bSendToLocationSet = true;
			}
		}

		// Token: 0x0600779B RID: 30619 RVA: 0x00374820 File Offset: 0x00372A20
		private void SplitSendToLocationProperties()
		{
			string text = (string)this.m_arrListProps[(int)((UIntPtr)32), (int)((UIntPtr)this.m_iRow)];
			if (text == null)
			{
				this.m_SendToLocationName = "";
				this.m_SendToLocationUrl = "";
				return;
			}
			string[] array = text.Split(new char[] { '|' });
			if (array.Length != 2)
			{
				this.m_SendToLocationName = "";
				this.m_SendToLocationUrl = "";
				return;
			}
			this.m_SendToLocationName = array[0];
			this.m_SendToLocationUrl = array[1];
		}

		// Token: 0x0600779C RID: 30620 RVA: 0x003748A8 File Offset: 0x00372AA8
		internal string CalculateCompositeSendToLocation()
		{
			string text = "";
			string text2 = "";
			if (!string.IsNullOrEmpty(this.SendToLocationName))
			{
				text = this.SendToLocationName.Replace("|", "");
			}
			if (!string.IsNullOrEmpty(this.SendToLocationUrl))
			{
				text2 = this.SendToLocationUrl.Replace("|", "");
			}
			return text + "|" + text2;
		}

		// Token: 0x170022E7 RID: 8935
		// (get) Token: 0x0600779D RID: 30621 RVA: 0x00374914 File Offset: 0x00372B14
		// (set) Token: 0x0600779E RID: 30622 RVA: 0x00374930 File Offset: 0x00372B30
		internal string ResourceListId
		{
			get
			{
				SPFieldLookup resourcesField = this.GetResourcesField();
				return resourcesField.LookupList;
			}
			set
			{
				if (value != null)
				{
					SPList listById = this.Lists.GetListById(new Guid(value), false);
					if (listById == null)
					{
						ULS.SendTraceTag(912815989U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Specified list does not exist, the guid of the list is {0}", new object[] { value });
					}
					else if (listById.BaseTemplate != SPListTemplateType.Facility)
					{
						Microsoft.SharePoint.Utilities.SPUtility.ThrowSPExceptionWithTraceTag(912816177U, ULSCat.msoulscat_WSS_General, "AcceptOnlyIdForResourceList", new object[] { listById.BaseTemplate });
					}
				}
				SPFieldLookup resourcesField = this.GetResourcesField();
				ULS.SendTraceTag(3441434U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPList::ResourceListId_get() Setting value of ResourceListId for list {0} to {1}", new object[] { this.ID, value });
				resourcesField.LookupList = value;
				resourcesField.Update();
			}
		}

		// Token: 0x0600779F RID: 30623 RVA: 0x003749FC File Offset: 0x00372BFC
		private SPFieldLookup GetResourcesField()
		{
			SPFieldLookup spfieldLookup = this.Fields.GetFieldByInternalName("Facilities", false) as SPFieldLookup;
			if (spfieldLookup == null)
			{
				Microsoft.SharePoint.Utilities.SPUtility.ThrowSPExceptionWithTraceTag(912816185U, ULSCat.msoulscat_WSS_General, "CantFindFacilitiesField", new object[] { this.BaseTemplate });
			}
			return spfieldLookup;
		}

		// Token: 0x060077A0 RID: 30624 RVA: 0x00374A50 File Offset: 0x00372C50
		internal void FixFieldsFromColumnTemplate()
		{
			SPWeb parentWeb = this.ParentWeb;
			SPSite site = parentWeb.Site;
			SqlSession sqlSession = site.SqlSession;
			HybridDictionary hybridDictionary = new HybridDictionary();
			using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.ReadOnlyOpenPermissionCheck, this))
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_ListUnghostedFieldTemplatesInList(new Guid?(site.ID), new Guid?(parentWeb.ID), new Guid?(this.ID)))
				{
					spsqlCommand.CommandTimeout = 0;
					using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(spsqlCommand))
					{
						while (sqlDataReader.Read())
						{
							Guid guid = (Guid)sqlDataReader[0];
							hybridDictionary[guid] = sqlDataReader[1] as string;
						}
					}
				}
			}
			Dictionary<Guid, bool> dictionary = SPBaseFieldId.FieldIdsOfBaseType(this.BaseType);
			if (dictionary != null)
			{
				string text = site.ServerRelativeUrl;
				if (Microsoft.SharePoint.Utilities.SPUtility.StsStartsWith(text, "/"))
				{
					text = text.Substring(1);
				}
				using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.ReadOnlyOpenPermissionCheck, this))
				{
					SPStoredProceduresContent.tvpArrayOfGuids tvpArrayOfGuids;
					using (SPSqlCommand spsqlCommand2 = SPStoredProceduresContent.proc_GetUnghostedBaseFieldTemplateInSite(new Guid?(site.ID), text, out tvpArrayOfGuids))
					{
						foreach (Guid guid2 in dictionary.Keys)
						{
							tvpArrayOfGuids.Add(guid2);
						}
						using (SqlDataReader sqlDataReader2 = sqlSession.ExecuteReader(spsqlCommand2))
						{
							for (;;)
							{
								if (!sqlDataReader2.Read())
								{
									if (!sqlDataReader2.NextResult())
									{
										break;
									}
								}
								else if (!sqlDataReader2.IsDBNull(1))
								{
									Guid guid3 = (Guid)sqlDataReader2[0];
									hybridDictionary[guid3] = sqlDataReader2[1] as string;
								}
							}
						}
					}
				}
			}
			HybridDictionary hybridDictionary2 = new HybridDictionary();
			foreach (object obj in hybridDictionary.Keys)
			{
				Guid guid4 = (Guid)obj;
				SPField spfield = this.Fields[guid4];
				string text2 = hybridDictionary[guid4] as string;
				if (spfield != null)
				{
					if (spfield.Type == SPFieldType.Calculated || spfield.Type == SPFieldType.Computed)
					{
						hybridDictionary2[guid4] = text2;
					}
					else
					{
						this.fixFieldShema(spfield, text2);
					}
				}
			}
			foreach (object obj2 in hybridDictionary2.Keys)
			{
				Guid guid5 = (Guid)obj2;
				SPField spfield2 = this.Fields[guid5];
				string text3 = hybridDictionary[guid5] as string;
				this.fixFieldShema(spfield2, text3);
			}
		}

		// Token: 0x060077A1 RID: 30625 RVA: 0x00374DAC File Offset: 0x00372FAC
		private void fixFieldShema(SPField fld, string strXml)
		{
			bool flag = false;
			Guid id = fld.Id;
			SPWeb parentWeb = this.ParentWeb;
			if (!string.IsNullOrEmpty(strXml) && fld.FromBaseType)
			{
				string fieldAttributeValue = fld.GetFieldAttributeValue("Type");
				string text = null;
				string schemaXml = fld.SchemaXml;
				int num = strXml.IndexOf(">", StringComparison.OrdinalIgnoreCase);
				int num2 = schemaXml.IndexOf(">", StringComparison.OrdinalIgnoreCase);
				if (num >= 0)
				{
					string text2 = strXml.Substring(0, num);
					int num3 = text2.IndexOf(" Type=", StringComparison.OrdinalIgnoreCase);
					if (num3 > 0)
					{
						num3++;
						text2 = text2.Substring(num3);
						num3 = text2.IndexOf("\"", StringComparison.OrdinalIgnoreCase);
						if (num3 > 0)
						{
							int num4 = text2.IndexOf("\"", num3 + 1, StringComparison.OrdinalIgnoreCase);
							if (num4 > num3)
							{
								text = text2.Substring(num3 + 1, num4 - num3 - 1);
							}
						}
					}
					flag = fieldAttributeValue != text;
					if (fld.Type == SPFieldType.Computed)
					{
						strXml = strXml.Substring(0, num) + schemaXml.Substring(num2);
					}
				}
			}
			if (fld.Type == SPFieldType.Lookup && !flag)
			{
				SPFieldLookup spfieldLookup = fld as SPFieldLookup;
				if (spfieldLookup != null)
				{
					strXml = this.EnsureLookupFieldSchemaXmlHasList(spfieldLookup.LookupList, strXml);
				}
			}
			if (!fld.FromBaseType || !flag)
			{
				if (SPLocalizationCollection.HasLocalizations(strXml))
				{
					using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
					{
						try
						{
							SPLocalizationCollection fieldLocalizations = this.ParentWeb.FieldLocalizations;
							if (fieldLocalizations != null)
							{
								fieldLocalizations.Localize(strXml, out strXml);
							}
						}
						catch (UnauthorizedAccessException)
						{
						}
					}
				}
				try
				{
					if (fld is SPFieldDateTime && parentWeb.RegionalSettings.CalendarType != 1)
					{
						SPField spfield = parentWeb.AvailableFields[id] as SPFieldDateTime;
						if (spfield != null && !string.IsNullOrEmpty(spfield.DefaultValue) && spfield.DefaultValue.EndsWith("Z", StringComparison.OrdinalIgnoreCase))
						{
							XmlDocument xmlDocument = new XmlDocument();
							using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(strXml)))
							{
								xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
								xmlDocument.Load(xmlTextReader);
							}
							XmlElement xmlElement = xmlDocument.DocumentElement.SelectSingleNode("Default") as XmlElement;
							if (xmlElement != null)
							{
								int calendarType;
								if (!SPGlobal.GetNamedIntItem(xmlDocument.DocumentElement, "CalType", out calendarType) || calendarType == 0)
								{
									calendarType = (int)parentWeb.RegionalSettings.CalendarType;
								}
								string innerText = xmlElement.InnerText;
								xmlElement.InnerText = Microsoft.SharePoint.Utilities.SPUtility.GregorianISOToIntlISODate(parentWeb, innerText, calendarType);
								fld.SchemaXml = xmlDocument.DocumentElement.OuterXml;
							}
							else
							{
								fld.SchemaXml = strXml;
							}
						}
						else
						{
							fld.SchemaXml = strXml;
						}
					}
					else
					{
						fld.SchemaXml = strXml;
					}
				}
				catch (SPException ex)
				{
					ULS.SendTraceTag(2142736U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Error Update Field with id '{0}' for list {1} with schema {2},  Exception: {3}", new object[]
					{
						id.ToString("B"),
						this.InternalName,
						strXml,
						ex
					});
				}
			}
		}

		// Token: 0x060077A2 RID: 30626 RVA: 0x003750F4 File Offset: 0x003732F4
		private string EnsureLookupFieldSchemaXmlHasList(string strLookupList, string strXml)
		{
			if (string.IsNullOrEmpty(strLookupList))
			{
				return strXml;
			}
			if (string.IsNullOrEmpty(strXml))
			{
				return strXml;
			}
			XmlDocument xmlDocument = new XmlDocument();
			try
			{
				using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(strXml)))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					xmlDocument.Load(xmlTextReader);
				}
			}
			catch (Exception)
			{
				using (XmlTextReader xmlTextReader2 = new XmlTextReader(new StringReader(SPStringUtility.RemoveControlChars(strXml))))
				{
					xmlTextReader2.DtdProcessing = DtdProcessing.Prohibit;
					xmlDocument.Load(xmlTextReader2);
				}
			}
			XmlNode documentElement = xmlDocument.DocumentElement;
			string namedStringItem = SPGlobal.GetNamedStringItem(documentElement, "Type");
			if (string.IsNullOrEmpty(namedStringItem) || SPField.GetFieldType(namedStringItem) != SPFieldType.Lookup)
			{
				return strXml;
			}
			if (string.IsNullOrEmpty(SPGlobal.GetNamedStringItem(documentElement, "List")))
			{
				SPGlobal.SetNamedStringItem(documentElement.OwnerDocument, documentElement, "List", strLookupList);
				return documentElement.OuterXml;
			}
			return strXml;
		}

		// Token: 0x060077A3 RID: 30627 RVA: 0x003751F0 File Offset: 0x003733F0
		public bool IsContentTypeAllowed(SPContentTypeId id)
		{
			if (this.BaseType == SPBaseType.DocumentLibrary)
			{
				return (id.IsFile || id.IsNonDiscussionFolder) && (!id.IsChildOf(SPBuiltInContentTypeId.WikiDocument) || this.BaseTemplate == SPListTemplateType.WebPageLibrary);
			}
			return !id.IsFile;
		}

		// Token: 0x060077A4 RID: 30628 RVA: 0x00375242 File Offset: 0x00373442
		public bool IsContentTypeAllowed(SPContentType ct)
		{
			if (ct == null)
			{
				throw new ArgumentNullException("ct");
			}
			return this.IsContentTypeAllowed(ct.Id);
		}

		// Token: 0x170022E8 RID: 8936
		// (get) Token: 0x060077A5 RID: 30629 RVA: 0x0037525E File Offset: 0x0037345E
		public SPFieldIndexCollection FieldIndexes
		{
			get
			{
				if (this.m_fieldIndexes == null)
				{
					this.m_fieldIndexes = new SPFieldIndexCollection(this);
				}
				return this.m_fieldIndexes;
			}
		}

		// Token: 0x170022E9 RID: 8937
		// (get) Token: 0x060077A6 RID: 30630 RVA: 0x0037527C File Offset: 0x0037347C
		internal string SyncType
		{
			get
			{
				string text = null;
				if (this.TemplateFeatureId != Guid.Empty)
				{
					int baseTemplate = (int)this.BaseTemplate;
					SPFeatureDefinition definition = SPFeatureDefinition.GetDefinition(this.TemplateFeatureId, null, this.Lists.Web);
					SPListTemplateElement featureListTemplateElement = SPElementProvider.GetFeatureListTemplateElement(this.TemplateFeatureId, definition, baseTemplate.ToString(CultureInfo.InvariantCulture), this.Lists.Web.LanguageCulture);
					text = featureListTemplateElement.SyncType;
				}
				if (text == null && this.AllowContentTypes)
				{
					if (this.BaseType == SPBaseType.DocumentLibrary)
					{
						text = "documents";
					}
					else if (this.BaseTemplate == SPListTemplateType.Events)
					{
						text = "calendar";
					}
					else if (this.BaseTemplate == SPListTemplateType.Contacts)
					{
						text = "contacts";
					}
					else if (this.IsTaskBasedList())
					{
						text = "tasks";
					}
					else if (this.BaseTemplate == SPListTemplateType.DiscussionBoard)
					{
						text = "discussions";
					}
				}
				return text;
			}
		}

		// Token: 0x170022EA RID: 8938
		// (get) Token: 0x060077A7 RID: 30631 RVA: 0x0037534D File Offset: 0x0037354D
		[PoundPercentUnsafe(ID = "0fdb41cc-547b-4b0f-bee5-eb81188f4c9e", AlternateNotImplemented = true)]
		internal string EditFormUrl
		{
			get
			{
				if (this.m_strEditFormUrl == null)
				{
					this.m_strEditFormUrl = this.Forms[PAGETYPE.PAGE_EDITFORM].Url;
				}
				return this.m_strEditFormUrl;
			}
		}

		// Token: 0x170022EB RID: 8939
		// (get) Token: 0x060077A8 RID: 30632 RVA: 0x00375374 File Offset: 0x00373574
		internal bool IsUserInformationList
		{
			get
			{
				return this.ID.Equals(this.Lists.Web.UserInfoListId);
			}
		}

		// Token: 0x060077A9 RID: 30633 RVA: 0x003753A0 File Offset: 0x003735A0
		internal void ProvisionField(SPField fld, SPAddFieldOptions op, bool bRecurAllowed, bool bAddToDefaultView, Dictionary<Guid, bool> dictAdd)
		{
			if (this.Fields.GetFieldById(fld.Id, false) == null)
			{
				dictAdd[fld.Id] = true;
				if (bRecurAllowed)
				{
					IList<Guid> fieldRefIds = fld.FieldRefIds;
					if (fieldRefIds != null)
					{
						foreach (Guid guid in fieldRefIds)
						{
							if (!dictAdd.ContainsKey(guid))
							{
								SPField spfield = this.ParentWeb.AvailableFields[guid];
								this.ProvisionField(spfield, op, spfield.FieldRefIds != null && spfield.FieldRefIds.Count > 0, false, dictAdd);
							}
						}
					}
				}
				SPFieldMultiLineText spfieldMultiLineText = fld as SPFieldMultiLineText;
				SPFieldCalculated spfieldCalculated = fld as SPFieldCalculated;
				if (spfieldCalculated != null)
				{
					spfieldCalculated.Formula = spfieldCalculated.DisplayFormulaFromListFields(this.Fields);
				}
				if (spfieldMultiLineText != null && spfieldMultiLineText.RichText && this.BaseType == SPBaseType.DocumentLibrary)
				{
					spfieldMultiLineText.RichText = false;
					this.Fields.AddFieldAsXml(spfieldMultiLineText.SchemaXmlWithResourceTokens, bAddToDefaultView, op);
				}
				else
				{
					this.Fields.AddFieldAsXml(fld.SchemaXmlWithResourceTokens, bAddToDefaultView, op);
				}
				if (!fld.TitleResource.ResxBased)
				{
					SPField spfield2 = this.Fields[fld.Id];
					spfield2.TitleResource.CopyValues(fld.TitleResource);
					spfield2.TitleResource.UpdateInternal();
				}
				if (!fld.DescriptionResource.ResxBased)
				{
					SPField spfield3 = this.Fields[fld.Id];
					spfield3.DescriptionResource.CopyValues(fld.DescriptionResource);
					spfield3.DescriptionResource.UpdateInternal();
				}
			}
		}

		// Token: 0x170022EC RID: 8940
		// (get) Token: 0x060077AA RID: 30634 RVA: 0x0037554C File Offset: 0x0037374C
		internal int CurrentFolderId
		{
			get
			{
				this.EnsureCurrentFolderInfo();
				return this.m_CurrentFolderId;
			}
		}

		// Token: 0x170022ED RID: 8941
		// (get) Token: 0x060077AB RID: 30635 RVA: 0x0037555A File Offset: 0x0037375A
		internal string CurrentFolderProgId
		{
			get
			{
				this.EnsureCurrentFolderInfo();
				return this.m_CurrentFolderProgId;
			}
		}

		// Token: 0x060077AC RID: 30636 RVA: 0x00375568 File Offset: 0x00373768
		internal string GetKnowledge(string syncScope)
		{
			string text = "vti_Knowledge";
			if (!string.IsNullOrEmpty(syncScope))
			{
				text = text + "_" + syncScope;
			}
			return (string)this.Properties[text];
		}

		// Token: 0x060077AD RID: 30637 RVA: 0x003755A4 File Offset: 0x003737A4
		internal static string GenerateKnowledgePropertyName(string syncScope)
		{
			string text = "vti_Knowledge";
			if (!string.IsNullOrEmpty(syncScope))
			{
				text = text + "_" + syncScope;
			}
			return text;
		}

		// Token: 0x060077AE RID: 30638 RVA: 0x003755D0 File Offset: 0x003737D0
		internal void DirtySPFormCollection()
		{
			if (this.m_Forms != null)
			{
				ULS.SendTraceTag(842490987U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Dirty the SPFormCollection and list cache for list {0}", new object[] { this.ID.ToString("B") });
				this.m_Forms.SetDirty();
				this.DirtyProps();
			}
			if (this.m_LightweightForms != null)
			{
				ULS.SendTraceTag(842490988U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Dirty the light weight SPFormCollection and list cache for list {0}", new object[] { this.ID.ToString("B") });
				this.m_LightweightForms.SetDirty();
				this.DirtyProps();
			}
		}

		// Token: 0x060077AF RID: 30639 RVA: 0x00375678 File Offset: 0x00373878
		[SuppressPoundPercentUnsafeRef(new string[] { "84f83502-8ddb-49c4-bef3-cb34efedf683" })]
		private void SetServerRelativeDefaultFormUrl(PAGETYPE pageType, SPResourcePath serverRelativeUrl)
		{
			bool flag = false;
			bool flag2 = false;
			SPForm spform = null;
			if (PAGETYPE.PAGE_EDITFORM != pageType && PAGETYPE.PAGE_DISPLAYFORM != pageType && PAGETYPE.PAGE_NEWFORM != pageType)
			{
				Microsoft.SharePoint.Utilities.SPUtility.ThrowSPExceptionWithTraceTag(859060067U, ULSCat.msoulscat_WSS_General, "InvalidPageTypeForAForm", new object[]
				{
					pageType.ToString(),
					PAGETYPE.PAGE_EDITFORM.ToString(),
					PAGETYPE.PAGE_DISPLAYFORM.ToString(),
					PAGETYPE.PAGE_NEWFORM.ToString()
				});
			}
			if (SPResourcePath.IsNullOrEmpty(serverRelativeUrl))
			{
				Microsoft.SharePoint.Utilities.SPUtility.ThrowArgumentExceptionWithTraceTag(859060068U, ULSCat.msoulscat_WSS_General, "serverRelativeUrl", typeof(ArgumentNullException));
			}
			if (this.IsUserInformationList)
			{
				Microsoft.SharePoint.Utilities.SPUtility.ThrowSPExceptionWithTraceTag(1647600234U, ULSCat.msoulscat_WSS_General, "CantCustomizeFormsForUserInformationList", new object[0]);
			}
			try
			{
				spform = this.Forms[serverRelativeUrl];
			}
			catch (ArgumentException ex)
			{
				ULS.SendTraceTag(842490989U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "An ArgumentException was thrown trying to get an SPForm for Url {0}.  This may indicate that the SPFormCollection is out of date.  Will refresh the collection and try again.  Details: {1}", new object[]
				{
					SPResourcePath.ToDecodedUrl(serverRelativeUrl),
					ex.ToString()
				});
				this.DirtySPFormCollection();
				spform = this.Forms[serverRelativeUrl];
			}
			if (pageType != spform.Type)
			{
				Microsoft.SharePoint.Utilities.SPUtility.ThrowSPExceptionWithTraceTag(859060069U, ULSCat.msoulscat_WSS_General, "SPFormUrlDoesNotMatchPageType", new object[]
				{
					SPResourcePath.ToDecodedUrl(serverRelativeUrl),
					pageType.ToString(),
					spform.Type.ToString(),
					pageType.ToString()
				});
			}
			SPFile spfile = this.ParentWeb.GetFile(spform.ServerRelativePath);
			SPLimitedWebPartManager splimitedWebPartManager = spfile.GetLimitedWebPartManager(PersonalizationScope.Shared);
			foreach (object obj in splimitedWebPartManager.WebParts)
			{
				global::System.Web.UI.WebControls.WebParts.WebPart webPart = (global::System.Web.UI.WebControls.WebParts.WebPart)obj;
				IListWebPart listWebPart = webPart as IListWebPart;
				if (listWebPart != null && pageType == listWebPart.PageType)
				{
					flag = true;
					ULS.SendTraceTag(842490990U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "The web part {0} of page type {1} implements IListWebPart.  SPViewFlags for the web part are {2}.", new object[]
					{
						webPart.GetType().ToString(),
						pageType.ToString(),
						listWebPart.ViewFlags.ToString()
					});
					if (SPViewFlags.Default != (listWebPart.ViewFlags & SPViewFlags.Default))
					{
						listWebPart.ViewFlags |= SPViewFlags.Default;
						ULS.SendTraceTag(842490991U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "The {0} SPViewFlag was added and current SPViewFlags were changed to {1}.", new object[]
						{
							SPViewFlags.Default.ToString(),
							listWebPart.ViewFlags.ToString()
						});
						splimitedWebPartManager.SaveChanges(webPart);
						flag2 = true;
					}
				}
			}
			if (!flag)
			{
				Microsoft.SharePoint.Utilities.SPUtility.ThrowSPExceptionWithTraceTag(859060070U, ULSCat.msoulscat_WSS_General, "SPFormNotFoundThatImplementsIListWebPart", new object[] { SPResourcePath.ToDecodedUrl(serverRelativeUrl) });
			}
			ULS.SendTraceTag(842490992U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "New default form is {0}, page type {1}", new object[]
			{
				spform.Url,
				spform.Type.ToString()
			});
			foreach (object obj2 in this.Forms)
			{
				SPForm spform2 = (SPForm)obj2;
				bool flag3 = Microsoft.SharePoint.Utilities.SPUtility.StsCompareStrings(spform.Url, spform2.Url);
				ULS.SendTraceTag(842490993U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Inspecting form {0}, page type {1} to change it to a non-default form.", new object[]
				{
					spform2.Url,
					spform2.Type.ToString()
				});
				if (!flag3 && spform.Type == spform2.Type)
				{
					spfile = this.ParentWeb.GetFile(spform2.ServerRelativePath);
					splimitedWebPartManager = spfile.GetLimitedWebPartManager(PersonalizationScope.Shared);
					foreach (object obj3 in splimitedWebPartManager.WebParts)
					{
						global::System.Web.UI.WebControls.WebParts.WebPart webPart2 = (global::System.Web.UI.WebControls.WebParts.WebPart)obj3;
						IListWebPart listWebPart2 = webPart2 as IListWebPart;
						if (listWebPart2 != null && pageType == listWebPart2.PageType)
						{
							ULS.SendTraceTag(842490994U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "The web part {0} of page type {1} implements IListWebPart.  SPViewFlags for the web part are {2}.", new object[]
							{
								webPart2.GetType().ToString(),
								pageType.ToString(),
								listWebPart2.ViewFlags.ToString()
							});
							if (SPViewFlags.Default == (listWebPart2.ViewFlags & SPViewFlags.Default))
							{
								listWebPart2.ViewFlags &= ~SPViewFlags.Default;
								if (SPViewFlags.None == listWebPart2.ViewFlags)
								{
									listWebPart2.ViewFlags = SPViewFlags.Html;
								}
								ULS.SendTraceTag(842490995U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "The {0} SPViewFlag was removed and current SPViewFlags were changed to {1}.", new object[]
								{
									SPViewFlags.Default.ToString(),
									listWebPart2.ViewFlags.ToString()
								});
								splimitedWebPartManager.SaveChanges(webPart2);
								flag2 = true;
							}
						}
					}
				}
			}
			if (flag2)
			{
				this.DirtySPFormCollection();
			}
		}

		// Token: 0x060077B0 RID: 30640 RVA: 0x00375C38 File Offset: 0x00373E38
		private string GetServerRelativeDefaultFormUrl(PAGETYPE pageType, bool useMobileForm)
		{
			if (PAGETYPE.PAGE_EDITFORM != pageType && PAGETYPE.PAGE_DISPLAYFORM != pageType && PAGETYPE.PAGE_NEWFORM != pageType)
			{
				Microsoft.SharePoint.Utilities.SPUtility.ThrowSPExceptionWithTraceTag(859060071U, ULSCat.msoulscat_WSS_General, "InvalidPageTypeForAForm", new object[]
				{
					pageType.ToString(),
					PAGETYPE.PAGE_EDITFORM.ToString(),
					PAGETYPE.PAGE_DISPLAYFORM.ToString(),
					PAGETYPE.PAGE_NEWFORM.ToString()
				});
			}
			SPForm spform = this.Forms[pageType];
			if (spform == null)
			{
				ULS.SendTraceTag(842490996U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Failed to find the default form for PAGETYPE {0}.  Details: {1}", new object[]
				{
					pageType.ToString(),
					Microsoft.SharePoint.Utilities.SPUtility.StackTraceString(ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable)
				});
				return null;
			}
			string text;
			if (useMobileForm)
			{
				text = spform.MobileUrl;
				if (!string.IsNullOrEmpty(text))
				{
					text = this.ParentWeb.GetServerRelativeUrlFromUrl(text);
				}
			}
			else
			{
				text = spform.ServerRelativeUrl;
			}
			return text;
		}

		// Token: 0x170022EE RID: 8942
		// (get) Token: 0x060077B1 RID: 30641 RVA: 0x00375D20 File Offset: 0x00373F20
		public string ListViewWebPartKey
		{
			get
			{
				return "lvwpguid:" + SPHttpUtility.UrlKeyValueEncode(this.ID.ToString()) + ";" + SPHttpUtility.UrlKeyValueEncode(this.Title);
			}
		}

		// Token: 0x170022EF RID: 8943
		// (get) Token: 0x060077B2 RID: 30642 RVA: 0x00375D60 File Offset: 0x00373F60
		internal string IdForUrlKeyValue
		{
			get
			{
				if (this.m_encodedListId == null)
				{
					this.m_encodedListId = SPHttpUtility.UrlKeyValueEncode(this.InternalName);
				}
				return this.m_encodedListId;
			}
		}

		// Token: 0x060077B3 RID: 30643 RVA: 0x00375D81 File Offset: 0x00373F81
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.CollectionOfSPTypesReturnType)]
		public Collection<SPListItemInfo> GetItemsWithUniquePermissions()
		{
			return this.GetItemsWithUniquePermissions(int.MaxValue, false);
		}

		// Token: 0x060077B4 RID: 30644 RVA: 0x00375D8F File Offset: 0x00373F8F
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.CollectionOfSPTypesReturnType)]
		public Collection<SPListItemInfo> GetItemsWithUniquePermissions(int maxItemToReturn, bool folderOnly)
		{
			this.ParentWeb.CheckCurrentUserIsSiteAdmin();
			return this.GetItemsWithUniquePermissionsInternal(maxItemToReturn, folderOnly);
		}

		// Token: 0x060077B5 RID: 30645 RVA: 0x00375DA4 File Offset: 0x00373FA4
		[ClientCallableMethod(Name = "GetBloomFilter", IsBeta = true)]
		public SPListBloomFilter GetBloomFilter(int startItemId)
		{
			if (!VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SPListBloomFilter))
			{
				ULS.SendTraceTag(24168466U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "The SPListBloomFilter flight is not enabled.");
				throw new SPExperimentalFeatureException();
			}
			SPListBloomFilterGenerator splistBloomFilterGenerator = new SPListBloomFilterGenerator(this);
			splistBloomFilterGenerator.GenerateBloomFilter(startItemId);
			return splistBloomFilterGenerator.BloomFilter;
		}

		// Token: 0x060077B6 RID: 30646 RVA: 0x00375DF4 File Offset: 0x00373FF4
		[ClientCallableMethod(Name = "GetBloomFilterWithCustomFields", IsBeta = true)]
		public SPListBloomFilter GetBloomFilterWithCustomFields(int listItemStartingID, List<string> internalFieldNames)
		{
			if (!VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SPListBloomFilter))
			{
				ULS.SendTraceTag(24168467U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "The SPListBloomFilter flight is not enabled.");
				throw new SPExperimentalFeatureException();
			}
			SPListBloomFilterGenerator splistBloomFilterGenerator = new SPListBloomFilterGenerator(this, internalFieldNames);
			splistBloomFilterGenerator.GenerateBloomFilter(listItemStartingID);
			return splistBloomFilterGenerator.BloomFilter;
		}

		// Token: 0x060077B7 RID: 30647 RVA: 0x00375E44 File Offset: 0x00374044
		internal Collection<SPListItemInfo> GetItemsWithUniquePermissionsInternal(int maxItemToReturn, bool folderOnly)
		{
			Collection<SPListItemInfo> collection = new Collection<SPListItemInfo>();
			if (!this.HasUniqueScopes)
			{
				return collection;
			}
			bool flag = SPBaseType.DocumentLibrary == this.BaseType;
			bool flag2 = SPBaseType.Issue == this.BaseType;
			bool flag3 = SPListTemplateType.Links == this.BaseTemplate;
			int num = (flag ? 0 : ((flag2 || flag3) ? 1 : 2));
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_SecGetItemsWithUniquePermissions(new Guid?(this.ParentWeb.Site.ID), new Guid?(this.ParentWeb.ID), new Guid?(this.ID), new int?(num), new int?(maxItemToReturn), new bool?(folderOnly)))
			{
				using (SqlDataReader sqlDataReader = this.ParentWeb.Site.SqlSession.ExecuteReader(spsqlCommand))
				{
					if (sqlDataReader.HasRows)
					{
						while (sqlDataReader.Read())
						{
							string @string = sqlDataReader.GetString(0);
							int @int = sqlDataReader.GetInt32(1);
							string text = (sqlDataReader.IsDBNull(2) ? null : sqlDataReader.GetString(2));
							bool boolean = sqlDataReader.GetBoolean(3);
							SPListItemInfo splistItemInfo = new SPListItemInfo(@string, @int, text, boolean);
							collection.Add(splistItemInfo);
						}
					}
				}
			}
			return collection;
		}

		// Token: 0x060077B8 RID: 30648 RVA: 0x00375F94 File Offset: 0x00374194
		internal Collection<SPListItemInfo> GetItemsWithUniquePermissionsPaged(int maxItemToReturn, bool folderOnly, string lastScopeUrl)
		{
			this.ParentWeb.CheckCurrentUserIsSiteAdmin();
			if (lastScopeUrl == null)
			{
				lastScopeUrl = "";
			}
			return this.GetItemsWithUniquePermissionsPagedInternal(maxItemToReturn, folderOnly, lastScopeUrl);
		}

		// Token: 0x060077B9 RID: 30649 RVA: 0x00375FB4 File Offset: 0x003741B4
		internal Collection<SPListItemInfo> GetItemsWithUniquePermissionsPagedInternal(int maxItemToReturn, bool folderOnly, string lastScopeUrl)
		{
			Collection<SPListItemInfo> collection = new Collection<SPListItemInfo>();
			if (!this.HasUniqueScopes)
			{
				return collection;
			}
			if (!this.ParentWeb.Site.ContentDatabase.SupportsGetItemsWithUniquePermissionsPaged)
			{
				ULS.SendTraceTag(21878107U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPList.GetItemsWithUniquePermissionsPagedInternal: Cannot get items with unique permissions because the ContentDB is not upgraded");
				throw new NotSupportedException("Cannot support paging since ContentDB is not upgraded");
			}
			bool flag = SPBaseType.DocumentLibrary == this.BaseType;
			bool flag2 = SPBaseType.Issue == this.BaseType;
			bool flag3 = SPListTemplateType.Links == this.BaseTemplate;
			int num = (flag ? 0 : ((flag2 || flag3) ? 1 : 2));
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_SecGetItemsWithUniquePermissionsPaged(new Guid?(this.ParentWeb.Site.ID), new Guid?(this.ParentWeb.ID), new Guid?(this.ID), new int?(num), new int?(maxItemToReturn), new bool?(folderOnly), lastScopeUrl))
			{
				using (SqlDataReader sqlDataReader = this.ParentWeb.Site.SqlSession.ExecuteReader(spsqlCommand))
				{
					if (sqlDataReader.HasRows)
					{
						while (sqlDataReader.Read())
						{
							string @string = sqlDataReader.GetString(0);
							int @int = sqlDataReader.GetInt32(1);
							string text = (sqlDataReader.IsDBNull(2) ? null : sqlDataReader.GetString(2));
							bool boolean = sqlDataReader.GetBoolean(3);
							SPListItemInfo splistItemInfo = new SPListItemInfo(@string, @int, text, boolean);
							collection.Add(splistItemInfo);
						}
					}
				}
			}
			return collection;
		}

		// Token: 0x060077BA RID: 30650 RVA: 0x0037613C File Offset: 0x0037433C
		private void UpdateEventListDefaultContentType()
		{
			if (this.BaseTemplate != SPListTemplateType.Events || !this.ContentTypesEnabled)
			{
				return;
			}
			SPContentTypeId[] array = new SPContentTypeId[]
			{
				SPBuiltInContentTypeId.ScheduleAndResourceReservation,
				SPBuiltInContentTypeId.ResourceReservation,
				SPBuiltInContentTypeId.Schedule,
				SPBuiltInContentTypeId.Event
			};
			Dictionary<SPContentTypeId, SPContentType> dictionary = new Dictionary<SPContentTypeId, SPContentType>();
			foreach (SPContentTypeId spcontentTypeId in array)
			{
				foreach (object obj in this.ContentTypes)
				{
					SPContentType spcontentType = (SPContentType)obj;
					SPContentTypeId id = spcontentType.Id;
					if (id.IsChildOf(spcontentTypeId) && id.Generations == spcontentTypeId.Generations + 1)
					{
						dictionary[spcontentTypeId] = spcontentType;
						break;
					}
				}
			}
			HashSet<SPContentTypeId> hashSet = new HashSet<SPContentTypeId>();
			if (!this.EnablePeopleSelector && !this.EnableResourceSelector)
			{
				hashSet.Add(SPBuiltInContentTypeId.Event);
			}
			else if (this.EnablePeopleSelector && !this.EnableResourceSelector)
			{
				hashSet.Add(SPBuiltInContentTypeId.Schedule);
			}
			else if (!this.EnablePeopleSelector && this.EnableResourceSelector)
			{
				hashSet.Add(SPBuiltInContentTypeId.ResourceReservation);
			}
			else
			{
				hashSet.Add(SPBuiltInContentTypeId.ResourceReservation);
				hashSet.Add(SPBuiltInContentTypeId.ScheduleAndResourceReservation);
			}
			List<SPContentType> list = new List<SPContentType>();
			foreach (SPContentTypeId spcontentTypeId2 in array)
			{
				if (hashSet.Contains(spcontentTypeId2))
				{
					if (!dictionary.ContainsKey(spcontentTypeId2))
					{
						SPContentType spcontentType2 = this.ParentWeb.AvailableContentTypes[spcontentTypeId2];
						if (spcontentType2 == null)
						{
							goto IL_01EC;
						}
						dictionary[spcontentTypeId2] = this.ContentTypes.Add(spcontentType2);
					}
					list.Add(dictionary[spcontentTypeId2]);
				}
				IL_01EC:;
			}
			this.RootFolder.UniqueContentTypeOrder = list;
		}

		// Token: 0x060077BB RID: 30651 RVA: 0x00376360 File Offset: 0x00374560
		[ClientCallable]
		public string SaveAsNewView(string oldName, string newName, bool privateView, Uri uri)
		{
			string text5;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPListSaveAsNewView", TaggingUtilities.ReserveTag(17597505U), TaggingUtilities.ReserveTag(17597506U), TaggingUtilities.ReserveTag(17597507U), SPLogType.Engagement, null))
			{
				SPView spview = null;
				NameValueCollection nameValueCollection = new NameValueCollection();
				Dictionary<string, FilterOperation> dictionary = new Dictionary<string, FilterOperation>();
				Guid guid;
				if (!Guid.TryParse(oldName, out guid))
				{
					ArgumentException ex = new ArgumentException("oldName is not a valid GUID", "oldName");
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17597508U), ex, null);
					throw ex;
				}
				string text = string.Empty;
				string text2 = string.Empty;
				string text3 = string.Empty;
				spview = this.Views[guid];
				text3 = spview.ListViewXml;
				string text4 = uri.ToString();
				nameValueCollection = this.parseUrlInplaceview(text4);
				if (nameValueCollection != null)
				{
					try
					{
						dictionary = this.GetFilterOperationsFromUrl(nameValueCollection);
					}
					catch (ArgumentException ex2)
					{
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17597509U), ex2, null);
						throw new ArgumentException(ex2.Message, "uri");
					}
					string[] values = nameValueCollection.GetValues("SortField");
					string[] values2 = nameValueCollection.GetValues("SortDir");
					if (values != null && values2 != null)
					{
						if (values.Length > 1 || values2.Length > 1)
						{
							ArgumentException ex3 = new ArgumentException("More than one sort field or direction specified", "uri");
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17597510U), ex3, null);
							throw ex3;
						}
						try
						{
							this.Fields.GetField(values[0]);
						}
						catch (Exception ex4)
						{
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17597511U), ex4, null);
							throw ex4;
						}
						text = values[0];
						text2 = ((values2[0] == "Desc") ? "descending" : "ascending");
					}
					else if (values != null || values2 != null)
					{
						ArgumentException ex5 = new ArgumentException("Must specify both SortField and SortDir, or neither", "uri");
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17597512U), ex5, null);
						throw ex5;
					}
				}
				if (dictionary != null)
				{
					XmlElement xmlElement = SPDataSourceView.ModifyQueryForMultipleFilters(this, text3, dictionary);
					if (xmlElement != null)
					{
						text3 = xmlElement.OuterXml;
					}
					else
					{
						text3 = DataFormWebPart.ApplyFilterToSelectCommandHelper(text3, dictionary, false, newName, this);
					}
				}
				if (text.Length > 0)
				{
					XmlElement xmlElement2 = DataFormWebPart.SetAdHocSortClauseForSPDataSource(text, text2, text3);
					text3 = xmlElement2.OuterXml;
				}
				SPView spview2 = this.Views.GetViewByDisplayName(newName, false);
				if (spview2 == null)
				{
					SPViewCollection.SPViewType spviewType = SPViewCollection.StringToSPViewType(spview.Type);
					spview2 = this.Views.Add(newName, spview.ViewFields.ToStringCollection(), spview.Query, spview.RowLimit, spview.Paged, false, spviewType, privateView);
				}
				spview2.SetViewXml(text3);
				spview2.Update();
				text4 = spview2.ServerRelativeUrl;
				if (privateView)
				{
					text4 = text4.Substring(0, text4.LastIndexOf('/'));
					text4 += "/PersonalViews.aspx?PageView=Personal&ShowWebPart=";
					text4 += spview2.InternalName;
				}
				spreliabilityMonitor.Success(null);
				text5 = text4;
			}
			return text5;
		}

		// Token: 0x060077BC RID: 30652 RVA: 0x00376674 File Offset: 0x00374874
		[ClientCallable(IsBeta = true)]
		internal SPView CreateMappedView(SPAppViewCreationInfo appViewCreationInfo, SPVisualizationAppTarget visualizationTarget)
		{
			if (!SPKillSwitch.IsActivated(SPList.CreatePublicAppViewKillSwitchId, "11/15/2016", "Create public app view by default"))
			{
				return PowerAppUtilities.CreateAppView(this, appViewCreationInfo, visualizationTarget);
			}
			return PowerAppUtilities.CreateAppView(this, appViewCreationInfo, true, visualizationTarget);
		}

		// Token: 0x060077BD RID: 30653 RVA: 0x003766A0 File Offset: 0x003748A0
		[ClientCallable(IsBeta = true)]
		internal SPVisualizationAppSynchronizationResult ValidateAppName(string appDisplayName)
		{
			SPVisualizationAppSynchronizationResult spvisualizationAppSynchronizationResult = new SPVisualizationAppSynchronizationResult();
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("ValidateAppName", TaggingUtilities.ReserveTag(22873570U), TaggingUtilities.ReserveTag(22873571U), TaggingUtilities.ReserveTag(22873600U), SPLogType.Engagement, null))
			{
				try
				{
					ULS.SendTraceTag(22873601U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Validating app name " + appDisplayName);
					ResourceProviderSyncUtility.ValidateAppName(spvisualizationAppSynchronizationResult, this, appDisplayName);
					spreliabilityMonitor.Success(null);
				}
				catch (Exception ex)
				{
					ULS.SendExceptionTag(22873602U, ULSCat.msoulscat_WSS_General, ex);
					throw;
				}
			}
			return spvisualizationAppSynchronizationResult;
		}

		// Token: 0x060077BE RID: 30654 RVA: 0x00376748 File Offset: 0x00374948
		[ClientCallable(IsBeta = true)]
		internal SPView PublishMappedView(Guid appId, SPVisualizationAppTarget visualizationTarget)
		{
			return PowerAppUtilities.PublishAppView(this, appId, visualizationTarget);
		}

		// Token: 0x060077BF RID: 30655 RVA: 0x00376752 File Offset: 0x00374952
		[ClientCallable(IsBeta = true)]
		internal SPView UnpublishMappedView(Guid appId, SPVisualizationAppTarget visualizationTarget)
		{
			return PowerAppUtilities.UnpublishAppView(this, appId, visualizationTarget);
		}

		// Token: 0x060077C0 RID: 30656 RVA: 0x0037675C File Offset: 0x0037495C
		[ClientCallable(IsBeta = true)]
		internal SPVisualizationAppSynchronizationResult GetMappedApp(Guid appId, SPVisualizationAppTarget visualizationAppTarget)
		{
			return PowerAppUtilities.GetMappedApp(this, appId, visualizationAppTarget);
		}

		// Token: 0x060077C1 RID: 30657 RVA: 0x00376766 File Offset: 0x00374966
		[ClientCallable(IsBeta = true)]
		internal SPVisualizationAppSynchronizationResult GetMappedApps(SPVisualizationAppTarget visualizationAppTarget)
		{
			return PowerAppUtilities.GetMappedApps(this, visualizationAppTarget);
		}

		// Token: 0x060077C2 RID: 30658 RVA: 0x00376770 File Offset: 0x00374970
		[ClientCallable(IsBeta = true)]
		internal SPFlowSynchronizationResult SyncFlowTemplates(string category = null)
		{
			SPFlowSynchronizationResult spflowSynchronizationResult = new SPFlowSynchronizationResult();
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SyncFlowTemplates", TaggingUtilities.ReserveTag(19173848U), TaggingUtilities.ReserveTag(19173849U), TaggingUtilities.ReserveTag(19173850U), SPLogType.Engagement, null))
			{
				ResourceProviderSyncUtility.SyncFlowTemplatesInfo(spflowSynchronizationResult, this, category);
				spreliabilityMonitor.Success(null);
			}
			return spflowSynchronizationResult;
		}

		// Token: 0x060077C3 RID: 30659 RVA: 0x003767DC File Offset: 0x003749DC
		[ClientCallable(IsBeta = true)]
		internal SPFlowSynchronizationResult SyncFlowInstances()
		{
			SPFlowSynchronizationResult spflowSynchronizationResult = new SPFlowSynchronizationResult();
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SyncFlowInstances", TaggingUtilities.ReserveTag(19173851U), TaggingUtilities.ReserveTag(19173852U), TaggingUtilities.ReserveTag(19173853U), SPLogType.Engagement, null))
			{
				ResourceProviderSyncUtility.SyncFlowInstancesInfo(spflowSynchronizationResult, this);
				spreliabilityMonitor.Success(null);
			}
			return spflowSynchronizationResult;
		}

		// Token: 0x060077C4 RID: 30660 RVA: 0x00376848 File Offset: 0x00374A48
		[ClientCallable(IsBeta = true)]
		internal SPFlowSynchronizationResult SyncFlowInstance(Guid flowID)
		{
			SPFlowSynchronizationResult spflowSynchronizationResult = new SPFlowSynchronizationResult();
			Guid guid = new Guid("27F85AEA-E8BE-4295-AF38-056FFE0A6920");
			if (!SPKillSwitch.IsActivated(guid, "11/10/2017", "Allow fetching information about a single flow instance"))
			{
				using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SyncFlowInstance", TaggingUtilities.ReserveTag(25448471U), TaggingUtilities.ReserveTag(25448472U), TaggingUtilities.ReserveTag(25448473U), SPLogType.Engagement, null))
				{
					ResourceProviderSyncUtility.SyncFlowInstance(spflowSynchronizationResult, this, flowID);
					spreliabilityMonitor.Success(null);
				}
			}
			return spflowSynchronizationResult;
		}

		// Token: 0x060077C5 RID: 30661 RVA: 0x003768D0 File Offset: 0x00374AD0
		[ClientCallable(IsBeta = true)]
		internal SPFlowSynchronizationResult SyncFlowCallbackUrl(string flowId)
		{
			SPFlowSynchronizationResult spflowSynchronizationResult = new SPFlowSynchronizationResult();
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SyncFlowCallbackUrl", TaggingUtilities.ReserveTag(20490315U), TaggingUtilities.ReserveTag(20490316U), TaggingUtilities.ReserveTag(20490317U), SPLogType.Engagement, null))
			{
				ResourceProviderSyncUtility.SyncFlowInstanceCallbackUrl(spflowSynchronizationResult, this, flowId);
				spreliabilityMonitor.Success(null);
			}
			return spflowSynchronizationResult;
		}

		// Token: 0x060077C6 RID: 30662 RVA: 0x0037693C File Offset: 0x00374B3C
		private NameValueCollection parseUrlInplaceview(string url)
		{
			NameValueCollection nameValueCollection = new NameValueCollection();
			url = url.Replace('-', '&').Replace("&&", "-");
			url = HttpUtility.UrlDecode(url);
			int num = url.IndexOf('=');
			if (num == -1)
			{
				return null;
			}
			NameValueCollection nameValueCollection2 = HttpUtility.ParseQueryString(url.Substring(num + 1));
			foreach (object obj in nameValueCollection2)
			{
				string text = (string)obj;
				string text2 = nameValueCollection2[text];
				if (text.StartsWith("FilterField", StringComparison.Ordinal))
				{
					SPField field = this.Fields.GetField(text2);
					string displayNameSrcField = field.DisplayNameSrcField;
					if (displayNameSrcField != null)
					{
						nameValueCollection.Add(text, displayNameSrcField);
					}
					else
					{
						nameValueCollection.Add(text, text2);
					}
				}
				else
				{
					nameValueCollection.Add(text, text2);
				}
			}
			return nameValueCollection;
		}

		// Token: 0x060077C7 RID: 30663 RVA: 0x00376A2C File Offset: 0x00374C2C
		internal Dictionary<string, FilterOperation> GetFilterOperationsFromUrl(NameValueCollection coll)
		{
			Dictionary<string, FilterOperation> dictionary = new Dictionary<string, FilterOperation>();
			Dictionary<int, string> dictionary2 = new Dictionary<int, string>();
			Dictionary<int, string> dictionary3 = new Dictionary<int, string>();
			HashSet<int> hashSet = new HashSet<int>();
			HashSet<int> hashSet2 = new HashSet<int>();
			Regex regex;
			if (!SPKillSwitch.IsActivated(SPList.s_guidHandleLookupIdQueryParam, "4/23/2018", "Handle lookupId query param"))
			{
				regex = new Regex("^Filter(Field|Value|LookupId)s?([1-9]|10)$");
			}
			else
			{
				regex = new Regex("^Filter(Field|Value)s?([1-9]|10)$");
			}
			foreach (string text in coll.AllKeys)
			{
				string text2 = coll.GetValues(text)[0];
				if (!string.IsNullOrEmpty(text))
				{
					Match match = regex.Match(text);
					if (match.Success)
					{
						int num = int.Parse(match.Groups[2].Value);
						if (match.Groups[1].Value == "Field" && !dictionary2.ContainsKey(num))
						{
							dictionary2.Add(num, text2);
						}
						else if (match.Groups[1].Value == "Value" && !dictionary3.ContainsKey(num))
						{
							dictionary3.Add(num, text2);
							if (text.StartsWith("FilterValues"))
							{
								hashSet.Add(num);
							}
						}
						else if (text.StartsWith("FilterLookupId") && !SPKillSwitch.IsActivated(SPList.s_guidHandleLookupIdQueryParam, "4/23/2018", "Handle lookupId query param"))
						{
							hashSet2.Add(num);
						}
					}
				}
			}
			for (int j = 1; j <= 10; j++)
			{
				string text3;
				bool flag = dictionary2.TryGetValue(j, out text3);
				string text4;
				bool flag2 = dictionary3.TryGetValue(j, out text4);
				if (flag && flag2)
				{
					FilterOperation filterOperation = new FilterOperation
					{
						FilterValue = text4,
						IsFromQueryString = true,
						OperationType = "Eq"
					};
					if (hashSet.Contains(j))
					{
						filterOperation.IsMultipleFilter = true;
						filterOperation.OperationType = "In";
					}
					if (hashSet2.Contains(j) && !SPKillSwitch.IsActivated(SPList.s_guidHandleLookupIdQueryParam, "4/23/2018", "Handle lookupId query param"))
					{
						filterOperation.IsFieldLookupId = true;
					}
					dictionary.Add(text3, filterOperation);
				}
				else
				{
					if (flag)
					{
						throw new ArgumentException(string.Concat(new object[] { "Found FilterField(s)", j, " but not FilterValue(s)", j }));
					}
					if (flag2)
					{
						throw new ArgumentException(string.Concat(new object[] { "Found FilterValue(s)", j, " but not FilterField(s)", j }));
					}
				}
			}
			return dictionary;
		}

		// Token: 0x170022F0 RID: 8944
		// (get) Token: 0x060077C8 RID: 30664 RVA: 0x00376CE0 File Offset: 0x00374EE0
		// (set) Token: 0x060077C9 RID: 30665 RVA: 0x00376D11 File Offset: 0x00374F11
		internal int SearchVersion
		{
			get
			{
				object obj = this.Properties["vti_searchversion"];
				return (obj is int) ? ((int)obj) : 0;
			}
			set
			{
				this.Properties["vti_searchversion"] = value;
				this.m_bMiscPropsDirty = true;
			}
		}

		// Token: 0x170022F1 RID: 8945
		// (get) Token: 0x060077CA RID: 30666 RVA: 0x00376D30 File Offset: 0x00374F30
		// (set) Token: 0x060077CB RID: 30667 RVA: 0x00376D54 File Offset: 0x00374F54
		internal bool HasUpdatedTitle
		{
			get
			{
				return this.Properties["vti_HasUpdatedTitle"] != null;
			}
			private set
			{
				this.Properties["vti_HasUpdatedTitle"] = 1;
				this.m_bMiscPropsDirty = true;
			}
		}

		// Token: 0x060077CC RID: 30668 RVA: 0x00376D73 File Offset: 0x00374F73
		internal bool CanManageSharingLinkForNewDocument(bool isReadWrite, bool checkFolder)
		{
			return SPShareByLinkImplementation.CanManageSharingLinkForNewDocument(this, checkFolder, isReadWrite, SPShareByLinkHelper.SharingType.Default);
		}

		// Token: 0x060077CD RID: 30669 RVA: 0x00376D80 File Offset: 0x00374F80
		[ClientCallable]
		[PoundPercentUnsafe(ID = "bcc9d538-f45d-4e8e-9903-ffaa2143af43", AlternateNotImplemented = true)]
		internal string CreateDocumentAndGetEditLink(string fileName, string folderPath, int documentTemplateType, string templateUrl)
		{
			if (!VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.TouchAppDocCreation))
			{
				ULS.SendTraceTag(5646024U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "The TouchAppDocCreation flight is not enabled.");
				throw new NotSupportedException();
			}
			if (documentTemplateType <= 0 || documentTemplateType >= 9)
			{
				throw new ArgumentException("Document template type is out of range.", "documentTemplateType");
			}
			SPFolder spfolder;
			if (SPList.UseSPResourcePath)
			{
				SPResourcePath spresourcePath = this.RootFolderPath;
				if (!string.IsNullOrEmpty(folderPath))
				{
					spresourcePath = SPUrlUtility.CombineUrl(spresourcePath, SPResourcePath.FromDecodedUrl(folderPath));
				}
				spfolder = this.ParentWeb.GetFolder(spresourcePath);
			}
			else
			{
				spfolder = this.ParentWeb.GetFolder(this.RootFolderUrl + "/" + folderPath);
			}
			if (!spfolder.Exists)
			{
				throw new ArgumentException("The folder does not exist.", "folderPath");
			}
			if (spfolder.ParentList.ID != this.ID)
			{
				throw new ArgumentException("The folder does not exist in the current list.", "folderPath");
			}
			if (documentTemplateType == 4)
			{
				SPResourcePath spresourcePath2 = (SPKillSwitch.IsActivated(SPList.CreateDocumentKillSwitch, "10/31/2016", "CreateDocumentKillSwitch") ? SPResourcePath.FromNonCanonicalUrl(fileName) : SPResourcePath.FromDecodedUrl(fileName));
				return this.CreateContainerDocument(spresourcePath2, spfolder, "OneNote.Notebook").GetWOPIFrameUrl(SPWOPIFrameAction.Edit);
			}
			if (!string.IsNullOrEmpty(templateUrl))
			{
				if (!SPKillSwitch.IsActivated(SPList.WacDocCreatePerfKillSwitch, "9/30/2016", "WacDocCrationPerf"))
				{
					return this.CreateDocumentInternal(fileName, spfolder, templateUrl).GetWOPIFrameUrl(SPWOPIFrameAction.Edit);
				}
				return this.CreateDocument(fileName, spfolder, templateUrl).GetWOPIFrameUrl(SPWOPIFrameAction.Edit);
			}
			else
			{
				if (!SPKillSwitch.IsActivated(SPList.WacDocCreatePerfKillSwitch, "9/30/2016", "WacDocCrationPerf"))
				{
					return this.CreateDocumentInternal(fileName, spfolder, (SPDocumentTemplateType)documentTemplateType).GetWOPIFrameUrl(SPWOPIFrameAction.Edit);
				}
				return this.CreateDocument(fileName, spfolder, (SPDocumentTemplateType)documentTemplateType).GetWOPIFrameUrl(SPWOPIFrameAction.Edit);
			}
		}

		// Token: 0x060077CE RID: 30670 RVA: 0x00376F18 File Offset: 0x00375118
		[ClientCallable(IsBeta = true)]
		[PoundPercentUnsafe(ID = "a3139c2a-55c1-4de3-b671-78e781696f74", AlternateNotImplemented = true)]
		internal string CreateDocumentWithDefaultName(string folderPath, string extension)
		{
			if (!SPKillSwitch.IsActivated(SPList.WopiCreateNewKillSwitch, "4/14/2017", "WopiCreateDocument support."))
			{
				return this.CreateDocumentWithDefaultNameEx(folderPath, extension, false).Name;
			}
			string text;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("CreateDocumentWithDefaultName", TaggingUtilities.ReserveTag(16835525U), TaggingUtilities.ReserveTag(16835526U), TaggingUtilities.ReserveTag(16835527U), SPLogType.Engagement, null))
			{
				try
				{
					if (string.IsNullOrWhiteSpace(extension) || extension.Contains('.'))
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22913416U), "CreateDocumentWithDefaultName extension is null.", null);
						throw new ArgumentException(SPResource.GetString("InvalidExtension", new object[0]), "extension");
					}
					SPFolder spfolder;
					if (SPList.UseSPResourcePath)
					{
						SPResourcePath spresourcePath = this.RootFolderPath;
						if (!string.IsNullOrEmpty(folderPath))
						{
							spresourcePath = SPUrlUtility.CombineUrl(spresourcePath, SPResourcePath.FromDecodedUrl(folderPath));
						}
						spfolder = this.ParentWeb.GetFolder(spresourcePath);
					}
					else
					{
						spfolder = this.ParentWeb.GetFolder(SPUrlUtility.CombineUrl(this.RootFolderUrl, folderPath));
					}
					if (!spfolder.Exists)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22913417U), "CreateDocumentWithDefaultName target folder does not exist.", null);
						throw new ArgumentException(SPResource.GetString("FolderDoesNotExist", new object[0]), "folderPath");
					}
					if (spfolder.ParentList.ID != this.ID)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22913418U), "CreateDocumentWithDefaultName target folder parentID mismatch.", null);
						throw new ArgumentException(SPResource.GetString("FolderDoesNotExistInCurrentList", new object[0]), "folderPath");
					}
					byte[] bytes = Encoding.ASCII.GetBytes("");
					using (MemoryStream memoryStream = new MemoryStream(bytes))
					{
						string name = this.CreateDocument(string.Empty, spfolder, extension, memoryStream).Name;
						spreliabilityMonitor.Success(null);
						text = name;
					}
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(ex, null);
					throw;
				}
			}
			return text;
		}

		// Token: 0x060077CF RID: 30671 RVA: 0x00377130 File Offset: 0x00375330
		internal SPListItem CreateDocumentWithDefaultNameEx(string folderPath, string extension, bool isAbsoluteUrl = false)
		{
			SPListItem splistItem2;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("CreateDocumentWithDefaultName", TaggingUtilities.ReserveTag(22913419U), TaggingUtilities.ReserveTag(22913420U), TaggingUtilities.ReserveTag(22913421U), SPLogType.Engagement, null))
			{
				try
				{
					if (string.IsNullOrWhiteSpace(extension) || extension.Contains('.'))
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22913422U), "CreateDocumentWithDefaultNameEx extension is null.", null);
						throw new ArgumentException(SPResource.GetString("InvalidExtension", new object[0]), "extension");
					}
					Guid guid = new Guid("7C305D5A-C5B8-498D-B361-8A2529163554");
					SPFolder spfolder;
					if (!SPKillSwitch.IsActivated(guid, "02/12/2018", "support createNew in DocLib SubFolder."))
					{
						if (isAbsoluteUrl)
						{
							spfolder = this.ParentWeb.GetFolder(SPResourcePath.FromDecodedUrl(folderPath));
						}
						else if (SPList.UseSPResourcePath)
						{
							SPResourcePath spresourcePath = this.RootFolderPath;
							if (!string.IsNullOrEmpty(folderPath))
							{
								spresourcePath = SPUrlUtility.CombineUrl(spresourcePath, SPResourcePath.FromDecodedUrl(folderPath));
							}
							spfolder = this.ParentWeb.GetFolder(spresourcePath);
						}
						else
						{
							spfolder = this.ParentWeb.GetFolder(SPUrlUtility.CombineUrl(this.RootFolderUrl, folderPath));
						}
					}
					else if (SPList.UseSPResourcePath)
					{
						SPResourcePath spresourcePath2 = this.RootFolderPath;
						if (!string.IsNullOrEmpty(folderPath))
						{
							spresourcePath2 = SPUrlUtility.CombineUrl(spresourcePath2, SPResourcePath.FromDecodedUrl(folderPath));
						}
						spfolder = this.ParentWeb.GetFolder(spresourcePath2);
					}
					else
					{
						spfolder = this.ParentWeb.GetFolder(SPUrlUtility.CombineUrl(this.RootFolderUrl, folderPath));
					}
					if (!spfolder.Exists)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22913423U), "CreateDocumentWithDefaultName target folder does not exist.", null);
						throw new ArgumentException(SPResource.GetString("FolderDoesNotExist", new object[0]), "folderPath");
					}
					if (spfolder.ParentList.ID != this.ID)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22913424U), "CreateDocumentWithDefaultName target folder parentID mismatch.", null);
						throw new ArgumentException(SPResource.GetString("FolderDoesNotExistInCurrentList", new object[0]), "folderPath");
					}
					byte[] bytes = Encoding.ASCII.GetBytes("");
					using (MemoryStream memoryStream = new MemoryStream(bytes))
					{
						SPListItem splistItem = this.CreateDocument(string.Empty, spfolder, extension, memoryStream);
						spreliabilityMonitor.Success(null);
						splistItem2 = splistItem;
					}
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(ex, null);
					throw;
				}
			}
			return splistItem2;
		}

		// Token: 0x060077D0 RID: 30672 RVA: 0x003773A8 File Offset: 0x003755A8
		internal SPListItem CreateContainerDocument(SPResourcePath filePath, SPFolder targetFolder, string progId)
		{
			SPListItem splistItem2;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("CreateContainerDocument", TaggingUtilities.ReserveTag(7120342U), TaggingUtilities.ReserveTag(7120343U), TaggingUtilities.ReserveTag(7120344U), SPLogType.Engagement, null))
			{
				if (SPResourcePath.IsNullOrEmpty(filePath))
				{
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(7120345U), "fileName is not set.", null);
					throw new ArgumentException("fileName is not set", "fileName");
				}
				try
				{
					if (targetFolder.SubFolders[filePath].Exists)
					{
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(7120346U), SPResource.GetString("FileNameExists", new object[0]), null);
						throw new SPException(SPResource.GetString("FileNameExists", new object[0]));
					}
				}
				catch (ArgumentException)
				{
				}
				try
				{
					SPListItem splistItem = null;
					SPList documentLibrary = targetFolder.DocumentLibrary;
					if (documentLibrary != null)
					{
						splistItem = documentLibrary.AddItem(targetFolder.Path, SPFileSystemObjectType.Folder, filePath);
					}
					if (splistItem == null)
					{
						SPFolder spfolder = targetFolder.SubFolders.Add(filePath, null);
						targetFolder.Update();
						splistItem = spfolder.Item;
					}
					splistItem.ProgId = progId;
					splistItem.Update();
					spreliabilityMonitor.Success(null);
					splistItem2 = splistItem;
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(ex, null);
					throw;
				}
			}
			return splistItem2;
		}

		// Token: 0x060077D1 RID: 30673 RVA: 0x003774F4 File Offset: 0x003756F4
		[ClientCallable]
		[PoundPercentUnsafe(AlternateNotImplemented = true, ID = "3b35949b-f117-483b-8322-da8f244e1489")]
		internal SPListItem CreateDocument(string fileName, SPFolder targetFolder, SPDocumentTemplateType templateType)
		{
			SPFile spfile = this.CreateDocumentInternal(fileName, targetFolder, templateType);
			if (spfile != null)
			{
				return spfile.Item;
			}
			return null;
		}

		// Token: 0x060077D2 RID: 30674 RVA: 0x00377518 File Offset: 0x00375718
		[PoundPercentUnsafe(AlternateNotImplemented = true, ID = "f7b7593a-65e7-4530-81ca-057461d4c0ff")]
		internal SPFile CreateDocumentInternal(string fileName, SPFolder targetFolder, SPDocumentTemplateType templateType)
		{
			SPFile spfile2;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("CreateDocumentFromTemplateType", TaggingUtilities.ReserveTag(5252418U), TaggingUtilities.ReserveTag(5252420U), TaggingUtilities.ReserveTag(6104333U), SPLogType.Engagement, null))
			{
				try
				{
					if (templateType <= SPDocumentTemplateType.Invalid || templateType >= SPDocumentTemplateType.Max)
					{
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(5252419U), "invalid templateType.", null);
						throw new SPException(SPResource.GetString("InvalidDoclibTemplateType", new object[] { templateType }));
					}
					SPFile spfile = this.CreateDocumentCore(fileName, targetFolder, string.Empty, null, null, templateType);
					if (spfile != null)
					{
						spreliabilityMonitor.Success(null);
					}
					else
					{
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(5252421U), "CreateDocument newItem is null.", null);
					}
					spfile2 = spfile;
				}
				catch (Exception ex)
				{
					if (ex is SPException)
					{
						SPException ex2 = ex as SPException;
						int errorCode = ex2.ErrorCode;
						if (errorCode <= -2130575282)
						{
							if (errorCode <= -2147023080)
							{
								if (errorCode == -2147024738)
								{
									goto IL_016A;
								}
								if (errorCode != -2147023080)
								{
									goto IL_0190;
								}
							}
							else
							{
								if (errorCode == -2147018894)
								{
									goto IL_017E;
								}
								if (errorCode != -2130575282)
								{
									goto IL_0190;
								}
							}
						}
						else if (errorCode <= -2130245361)
						{
							if (errorCode == -2130575257)
							{
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6104334U), ex, null);
								goto IL_0190;
							}
							if (errorCode != -2130245361)
							{
								goto IL_0190;
							}
							goto IL_016A;
						}
						else if (errorCode != -2130245277)
						{
							if (errorCode == -2130245250)
							{
								goto IL_017E;
							}
							if (errorCode != -2130239147)
							{
								goto IL_0190;
							}
						}
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6354594U), ex, null);
						goto IL_0190;
						IL_016A:
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6165398U), ex, null);
						goto IL_0190;
						IL_017E:
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6165399U), ex, null);
					}
					IL_0190:
					spreliabilityMonitor.UnexpectedFailure(ex, null);
					throw;
				}
			}
			return spfile2;
		}

		// Token: 0x060077D3 RID: 30675 RVA: 0x00377700 File Offset: 0x00375900
		[ClientCallableMethod(Name = "CreateDocumentFromTemplateStream")]
		[PoundPercentUnsafe(AlternateNotImplemented = true, ID = "269942b9-b4dd-4f20-908a-ab0332596cd6")]
		internal SPListItem CreateDocument(string fileName, SPFolder targetFolder, string extension, Stream templateStream)
		{
			SPListItem splistItem;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("CreateDocumentFromTemplateStream", TaggingUtilities.ReserveTag(6898949U), TaggingUtilities.ReserveTag(6898950U), TaggingUtilities.ReserveTag(6898951U), SPLogType.Engagement, null))
			{
				if (templateStream == null)
				{
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(6898952U), "CreateDocumentFromTemplateBytes templateStream is null.", null);
					throw new ArgumentNullException("templateStream");
				}
				splistItem = this.CreateDocumentInternal(fileName, targetFolder, extension, null, templateStream, spreliabilityMonitor);
			}
			return splistItem;
		}

		// Token: 0x060077D4 RID: 30676 RVA: 0x00377788 File Offset: 0x00375988
		[ClientCallableMethod(Name = "CreateDocumentFromTemplateBytes")]
		[PoundPercentUnsafe(AlternateNotImplemented = true, ID = "a55dbd9d-66e7-4ad1-94a3-f8457f6d1baf")]
		internal SPListItem CreateDocument(string fileName, SPFolder targetFolder, byte[] templateBytes, string extension)
		{
			SPListItem splistItem;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("CreateDocumentFromTemplateBytes", TaggingUtilities.ReserveTag(5252422U), TaggingUtilities.ReserveTag(6104335U), TaggingUtilities.ReserveTag(6104336U), SPLogType.Engagement, null))
			{
				if (templateBytes == null || templateBytes.Length == 0)
				{
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(5252423U), "CreateDocumentFromTemplateBytes templateBytes is empty or null.", null);
					throw new ArgumentNullException("templateBytes");
				}
				splistItem = this.CreateDocumentInternal(fileName, targetFolder, extension, templateBytes, null, spreliabilityMonitor);
			}
			return splistItem;
		}

		// Token: 0x060077D5 RID: 30677 RVA: 0x00377814 File Offset: 0x00375A14
		[PoundPercentUnsafe(AlternateNotImplemented = true, ID = "f7b7593a-65e7-4530-81ca-057461d4c0ff")]
		internal SPListItem CreateDocumentInternal(string fileName, SPFolder targetFolder, string extension, byte[] templateBytes, Stream templateStream, SPReliabilityMonitor monitor)
		{
			SPFile spfile = this.CreateDocumentInternalWorker(fileName, targetFolder, extension, templateBytes, templateStream, monitor);
			if (spfile == null)
			{
				return null;
			}
			return spfile.Item;
		}

		// Token: 0x060077D6 RID: 30678 RVA: 0x0037783C File Offset: 0x00375A3C
		[PoundPercentUnsafe(ID = "d270f1b0-d355-4b90-9b06-707a6063e59e")]
		internal SPFile CreateDocumentInternalWorker(string fileName, SPFolder targetFolder, string extension, byte[] templateBytes, Stream templateStream, SPReliabilityMonitor monitor)
		{
			SPFile spfile2;
			try
			{
				SPFile spfile = null;
				if (spfile != null)
				{
					spfile = this.CreateDocumentCore(fileName, targetFolder, extension, templateBytes, null, SPDocumentTemplateType.Invalid);
				}
				else
				{
					spfile = this.CreateDocumentCore(fileName, targetFolder, extension, null, templateStream, SPDocumentTemplateType.Invalid);
				}
				if (spfile != null)
				{
					monitor.Success(null);
				}
				else
				{
					monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(5252425U), "CreateDocumentFromTemplateBytes newItem is null.", null);
				}
				spfile2 = spfile;
			}
			catch (Exception ex)
			{
				monitor.UnexpectedFailure(ex, null);
				throw;
			}
			return spfile2;
		}

		// Token: 0x060077D7 RID: 30679 RVA: 0x003778B4 File Offset: 0x00375AB4
		private bool SupportsZeroByteTemplateFile(SPDocumentTemplateType templateType)
		{
			return templateType == SPDocumentTemplateType.Word || templateType == SPDocumentTemplateType.Excel || templateType == SPDocumentTemplateType.PowerPoint;
		}

		// Token: 0x060077D8 RID: 30680 RVA: 0x003778C4 File Offset: 0x00375AC4
		[PoundPercentUnsafe(AlternateNotImplemented = true, ID = "fd45d33b-7053-4d33-9bf2-f9083846e5b3")]
		private SPFile CreateDocumentCore(string fileName, SPFolder targetFolder, string extension, byte[] templateBytes, Stream templateStream, SPDocumentTemplateType templateType)
		{
			uint num = TaggingUtilities.ReserveTag(5252426U);
			uint num2 = TaggingUtilities.ReserveTag(5252431U);
			uint num3 = TaggingUtilities.ReserveTag(6165400U);
			SPFile spfile2;
			using (new SPMonitoredScope("CreateDocumentCore", TraceSeverity.High, new ISPScopedPerformanceMonitor[0]))
			{
				using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("CreateDocumentCore", num, num2, num3, SPLogType.Engagement, null))
				{
					try
					{
						if (targetFolder == null)
						{
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(5252427U), "targetFolder Null", null);
							throw new ArgumentNullException("targetFolder");
						}
						if (targetFolder.ParentList.ID != this.ID)
						{
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(5252428U), "targetFolder does not belong to the current list", null);
							throw new ArgumentException("targetFolder does not belong to the current list", "targetFolder");
						}
						if (templateType == SPDocumentTemplateType.Invalid && string.IsNullOrEmpty(fileName) && string.IsNullOrEmpty(extension))
						{
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(5252429U), "fileName and file extension both undefined while templateType is not used", null);
							throw new ArgumentNullException("fileName");
						}
						ULS.SendTraceTag(3991680U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, string.Concat(new string[]
						{
							"CreateDocument Start: creating new document ",
							string.IsNullOrEmpty(fileName) ? "<default file>" : fileName,
							", folder: ",
							targetFolder.Name,
							(templateType != SPDocumentTemplateType.Invalid) ? (", templateType:" + templateType) : (", templateBytes length: " + ((templateBytes != null) ? ((long)templateBytes.Length) : templateStream.Length))
						}));
						if (templateType != SPDocumentTemplateType.Invalid)
						{
							string text = string.Empty;
							if (SPList.TemplateTypeInfo.ContainsKey(templateType))
							{
								text = ((DocumentTemplateInformation)SPList.TemplateTypeInfo[templateType]).filePath;
							}
							string versionedGenericSetupPath = Microsoft.SharePoint.Utilities.SPUtility.GetVersionedGenericSetupPath("template\\" + this.ParentWeb.Language.ToString(CultureInfo.InvariantCulture) + "\\sts\\doctemp\\", this.ParentWeb.Site.CompatibilityLevel);
							if (!string.IsNullOrEmpty(text))
							{
								text = versionedGenericSetupPath + text;
							}
							if (string.IsNullOrEmpty(fileName))
							{
								fileName = SPList.GetNewFileNameForTemplate(targetFolder, Path.GetExtension(text));
							}
							Guid guid = new Guid("BE7AE367-8300-44DC-AAFF-DF41B15DAF49");
							if (!SPKillSwitch.IsActivated(guid, "1/24/2016", "UseZeroByteTemplate") && this.SupportsZeroByteTemplateFile(templateType))
							{
								templateBytes = new byte[0];
								goto IL_02D8;
							}
							if (SPList.s_templateFileDcit.ContainsKey(text))
							{
								templateBytes = SPList.s_templateFileDcit[text];
								goto IL_02D8;
							}
							using (SecurityContext.RevertToSelf())
							{
								using (FileStream fileStream = global::System.IO.File.OpenRead(text))
								{
									templateBytes = new byte[fileStream.Length];
									fileStream.Read(templateBytes, 0, (int)fileStream.Length);
									fileStream.Close();
								}
								SPList.s_templateFileDcit[text] = templateBytes;
								goto IL_02D8;
							}
						}
						if (string.IsNullOrEmpty(fileName))
						{
							fileName = SPList.GetNewFileNameForTemplate(targetFolder, extension);
						}
						IL_02D8:
						SPFile spfile = null;
						try
						{
							spfile = this.CommitFileToFolder(fileName, templateBytes, templateStream, targetFolder);
						}
						catch (Exception ex)
						{
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(5252430U), ex, null);
							throw;
						}
						if (spfile != null)
						{
							spreliabilityMonitor.Success(null);
							ULS.SendTraceTag(3991681U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "CreateDocument Success: created new document " + spfile.Name);
						}
						else if (templateBytes == null && templateStream == null)
						{
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(6165401U), "CreateDocumentCore failed with null item created, template bytes/stream empty", null);
						}
						else
						{
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(5252432U), "CreateDocumentCore failed with null item created", null);
						}
						spfile2 = spfile;
					}
					catch (Exception ex2)
					{
						if (ex2 is SPException)
						{
							SPException ex3 = ex2 as SPException;
							int errorCode = ex3.ErrorCode;
							if (errorCode <= -2130575282)
							{
								if (errorCode <= -2147023080)
								{
									if (errorCode == -2147024738)
									{
										goto IL_0438;
									}
									if (errorCode != -2147023080)
									{
										goto IL_0460;
									}
								}
								else
								{
									if (errorCode == -2147018894)
									{
										goto IL_044D;
									}
									if (errorCode != -2130575282)
									{
										goto IL_0460;
									}
								}
							}
							else if (errorCode <= -2130245361)
							{
								if (errorCode == -2130575257)
								{
									spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6165402U), ex2, null);
									goto IL_0460;
								}
								if (errorCode != -2130245361)
								{
									goto IL_0460;
								}
								goto IL_0438;
							}
							else if (errorCode != -2130245277)
							{
								if (errorCode == -2130245250)
								{
									goto IL_044D;
								}
								if (errorCode != -2130239147)
								{
									goto IL_0460;
								}
							}
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6354595U), ex2, null);
							goto IL_0460;
							IL_0438:
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6165403U), ex2, null);
							goto IL_0460;
							IL_044D:
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6165404U), ex2, null);
						}
						IL_0460:
						spreliabilityMonitor.UnexpectedFailure(ex2, null);
						throw;
					}
				}
			}
			return spfile2;
		}

		// Token: 0x060077D9 RID: 30681 RVA: 0x00377DE8 File Offset: 0x00375FE8
		[PoundPercentUnsafe(Message = "Use CreateDocument(SPResoucePath, SPFolder, SPResourcePath) instead", ID = "9a2eb328-afe8-49b4-b8e4-dbbaf6c29cdf")]
		[ClientCallableMethod(Name = "CreateDocumentFromTemplate")]
		internal SPListItem CreateDocument(string fileName, SPFolder targetFolder, string templateUrl)
		{
			SPFile spfile = this.CreateDocumentInternal(SPResourcePath.FromLegacyUrl(fileName), targetFolder, SPResourcePath.FromLegacyUrl(templateUrl));
			if (spfile != null)
			{
				return spfile.Item;
			}
			return null;
		}

		// Token: 0x060077DA RID: 30682 RVA: 0x00377E14 File Offset: 0x00376014
		[ClientCallableMethod(Name = "CreateDocumentFromTemplateUsingPath")]
		internal SPListItem CreateDocument(SPResourcePath filePath, SPFolder targetFolder, SPResourcePath templatePath)
		{
			if (SPResourcePath.IsNullOrEmpty(filePath))
			{
				filePath = SPResourcePath.EmptyPath;
			}
			if (SPResourcePath.IsNullOrEmpty(templatePath))
			{
				templatePath = SPResourcePath.EmptyPath;
			}
			SPFile spfile = this.CreateDocumentInternal(filePath, targetFolder, templatePath);
			if (spfile != null)
			{
				return spfile.Item;
			}
			return null;
		}

		// Token: 0x060077DB RID: 30683 RVA: 0x00377E54 File Offset: 0x00376054
		[PoundPercentUnsafe(Message = "Use CreateDocumentInternal(SPResourcePath, SPFolder, SPResourcePath) instead", ID = "f1e3e168-632b-4347-a67e-b236c3b579d9")]
		private SPFile CreateDocumentInternal(string fileName, SPFolder targetFolder, string templateUrl)
		{
			return this.CreateDocumentInternal(SPResourcePath.FromLegacyUrl(fileName), targetFolder, SPResourcePath.FromLegacyUrl(templateUrl));
		}

		// Token: 0x060077DC RID: 30684 RVA: 0x00377E6C File Offset: 0x0037606C
		private SPFile CreateDocumentInternal(SPResourcePath filePath, SPFolder targetFolder, SPResourcePath templatePath)
		{
			SPFile spfile2;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("CreateDocumentFromTemplatePath", TaggingUtilities.ReserveTag(22062242U), TaggingUtilities.ReserveTag(22062243U), TaggingUtilities.ReserveTag(22062272U), SPLogType.Engagement, null))
			{
				try
				{
					if (targetFolder == null)
					{
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22062273U), "CreateDocument targetFolder is null", null);
						throw new ArgumentNullException("targetFolder");
					}
					if (targetFolder.ParentList.ID != this.ID)
					{
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22062274U), "CreateDocument targetFolder parentID is not current listID", null);
						throw new ArgumentException("targetFolder does not belong to the current list", "targetFolder");
					}
					if (SPResourcePath.IsNullOrEmpty(templatePath))
					{
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22062275U), "CreateDocument templatePath is null", null);
						throw new ArgumentNullException("templatePath");
					}
					ULS.SendTraceTag(22062276U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, string.Concat(new string[]
					{
						"CreateDocument Start: creating new document ",
						SPResourcePath.IsNullOrEmpty(filePath) ? "<default file>" : filePath.ToString(),
						", folder: ",
						targetFolder.Name,
						", templatePath: ",
						templatePath.ToString()
					}));
					if (SPResourcePath.IsNullOrEmpty(filePath))
					{
						filePath = SPResourcePath.FromDecodedUrl(SPList.GetNewFileNameForTemplate(targetFolder, Path.GetExtension(templatePath.DecodedUrl)));
					}
					SPFile spfile;
					using (Stream stream = this.ParentWeb.GetFileFromWeb(this.ParentWeb.GetServerRelativePathFromPath(templatePath)).OpenBinaryStream())
					{
						spfile = this.CommitFileToFolder(filePath.DecodedUrl, null, stream, targetFolder);
					}
					if (spfile != null)
					{
						spreliabilityMonitor.Success(null);
						ULS.SendTraceTag(22062277U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "CreateDocument Success: created new document " + spfile.Name);
					}
					else
					{
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22062278U), "CreateDocumentFromTemplate newItem is not created.", null);
					}
					spfile2 = spfile;
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22062279U), ex, null);
					throw;
				}
			}
			return spfile2;
		}

		// Token: 0x060077DD RID: 30685 RVA: 0x003780A8 File Offset: 0x003762A8
		[PoundPercentUnsafe(ID = "0b666e56-60ef-4ee5-9b48-60955ab507dc", AlternateNotImplemented = true)]
		private SPFile CommitFileToFolder(string fileName, byte[] fileContents, Stream stream, SPFolder targetFolder)
		{
			SPFileCollectionAddParameters spfileCollectionAddParameters = new SPFileCollectionAddParameters();
			spfileCollectionAddParameters.AutoCheckoutOnInvalidData = true;
			spfileCollectionAddParameters.CheckRequiredFields = true;
			spfileCollectionAddParameters.Overwrite = false;
			if (fileContents != null)
			{
				return targetFolder.Files.Add(SPResourcePath.FromDecodedUrl(fileName), fileContents, spfileCollectionAddParameters);
			}
			if (stream != null)
			{
				return targetFolder.Files.Add(SPResourcePath.FromDecodedUrl(fileName), stream, spfileCollectionAddParameters);
			}
			return null;
		}

		// Token: 0x060077DE RID: 30686 RVA: 0x00378104 File Offset: 0x00376304
		[PoundPercentUnsafe(ID = "0cd6cdf4-d818-4fd4-8f05-73b927721b16", AlternateNotImplemented = true)]
		private static string GetNewFileNameForTemplate(SPFolder folder, string templateExtension)
		{
			if (folder == null)
			{
				throw new ArgumentNullException("folder");
			}
			string text = string.Empty;
			string text2 = string.Empty;
			bool flag = false;
			templateExtension = ((templateExtension.IndexOf('.') == -1) ? ('.' + templateExtension) : templateExtension);
			string text3;
			if ((text3 = templateExtension) != null)
			{
				if (text3 == ".dotx" || text3 == ".docx")
				{
					text = "WOPIDefaultName_Word";
					goto IL_00DF;
				}
				if (text3 == ".xlsx")
				{
					text = "WOPIDefaultName_Excel";
					goto IL_00DF;
				}
				if (text3 == ".pptx")
				{
					text = "WOPIDefaultName_PowerPoint";
					goto IL_00DF;
				}
				if (text3 == ".vsdx")
				{
					if (!SPKillSwitch.IsActivated(SPList.KillSwitchVisioEditFakeLicense, "06/18/2017", "KillSwitchVisioEditFakeLicense"))
					{
						text = "WOPIDefaultName_Visio";
						goto IL_00DF;
					}
					if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.VisioDrawingCreation))
					{
						text = "WOPIDefaultName_Visio";
						goto IL_00DF;
					}
					flag = true;
					goto IL_00DF;
				}
			}
			flag = true;
			IL_00DF:
			if (!flag)
			{
				text = SPResource.GetString(CultureInfo.CurrentUICulture, text, new object[0]);
				ActionEntry actionEntryForTemplate = SPList.GetActionEntryForTemplate(templateExtension, null);
				text2 = SPList.GetNewFileExtension(actionEntryForTemplate, templateExtension);
			}
			else
			{
				templateExtension = templateExtension.Trim(new char[] { '.' });
				text = SPResource.GetString(CultureInfo.CurrentUICulture, "DefaultName_File", new object[] { templateExtension.ToUpper(CultureInfo.CurrentUICulture) });
				text2 = "." + templateExtension.ToLower(CultureInfo.CurrentUICulture);
			}
			return folder.GetUniqueFilename(text + text2, string.Empty, string.Empty);
		}

		// Token: 0x060077DF RID: 30687 RVA: 0x00378288 File Offset: 0x00376488
		internal static ActionEntry GetActionEntryForTemplate(string extension, string progId)
		{
			List<ActionEntry> discoveryActionEntries = SPWOPIHost.DiscoveryActionEntries;
			WopiZone wopizone = SPWOPIHost.GetWOPIZone();
			return WopiOM.GetActionEntryForDocType(discoveryActionEntries, wopizone, WopiAction.EditNew, extension, progId);
		}

		// Token: 0x060077E0 RID: 30688 RVA: 0x003782AC File Offset: 0x003764AC
		internal static string GetNewFileExtension(ActionEntry entry, string templateExtension)
		{
			string text = string.Empty;
			if (entry == null)
			{
				ULS.SendTraceTag(5252439U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "GetNewFileExtension: the wac discovery ActionEntry is null for WopiHost Zone: {0} extension: {1}", new object[]
				{
					SPWOPIHost.GetWOPIZone(),
					templateExtension
				});
			}
			else
			{
				text = (string.IsNullOrEmpty(entry.NewExtension) ? templateExtension : entry.NewExtension);
			}
			if (string.IsNullOrEmpty(text))
			{
				return null;
			}
			if (text[0] != '.')
			{
				return string.Format(CultureInfo.InvariantCulture, ".{0}", new object[] { text });
			}
			return text;
		}

		// Token: 0x170022F2 RID: 8946
		// (get) Token: 0x060077E1 RID: 30689 RVA: 0x0037833C File Offset: 0x0037653C
		internal static Hashtable TemplateTypeInfo
		{
			get
			{
				if (SPList.s_templateTypeInfo == null)
				{
					Interlocked.CompareExchange<Hashtable>(ref SPList.s_templateTypeInfo, new Hashtable
					{
						{
							SPDocumentTemplateType.Word,
							new DocumentTemplateInformation(SPDocumentTemplateType.Word, ".dotx", "word\\wdtmpl.dotx", SPWOPIAction.EditNew)
						},
						{
							SPDocumentTemplateType.Excel,
							new DocumentTemplateInformation(SPDocumentTemplateType.Excel, ".xlsx", "xl\\xltmpl.xlsx", SPWOPIAction.EditNew)
						},
						{
							SPDocumentTemplateType.PowerPoint,
							new DocumentTemplateInformation(SPDocumentTemplateType.PowerPoint, ".pptx", "ppt\\pptmpl.pptx", SPWOPIAction.EditNew)
						},
						{
							SPDocumentTemplateType.OneNote,
							new DocumentTemplateInformation(SPDocumentTemplateType.OneNote, ".onepkg", "onenote\\template.onepkg", SPWOPIAction.EditNew)
						},
						{
							SPDocumentTemplateType.Visio,
							new DocumentTemplateInformation(SPDocumentTemplateType.Visio, ".vsdx", "visio\\vztmpl.vsdx", SPWOPIAction.EditNew)
						},
						{
							SPDocumentTemplateType.ExcelForm,
							new DocumentTemplateInformation(SPDocumentTemplateType.ExcelForm, ".xlsx", "xl\\xltmpl.xlsx", SPWOPIAction.FormEdit)
						}
					}, null);
				}
				return SPList.s_templateTypeInfo;
			}
		}

		// Token: 0x060077E2 RID: 30690 RVA: 0x00378438 File Offset: 0x00376638
		internal string EnsureWnsNotification(Uri channel, string notificationId, uint expirationHours, string webPushAppServerPublicKey, out DateTime creationTime, out DateTime expirationTime)
		{
			if (string.IsNullOrWhiteSpace(notificationId))
			{
				notificationId = Guid.NewGuid().ToString("D");
			}
			SPWnsNotifcationMgr.EnsureNotificationChannel(this, channel, notificationId, expirationHours, webPushAppServerPublicKey, out creationTime, out expirationTime);
			this.m_cWns = -1;
			return notificationId;
		}

		// Token: 0x060077E3 RID: 30691 RVA: 0x00378478 File Offset: 0x00376678
		public bool ClearWnsNotification(string notificationId)
		{
			this.m_cWns = -1;
			return SPWnsNotifcationMgr.ClearNotificationChannel(this, notificationId, false);
		}

		// Token: 0x060077E4 RID: 30692 RVA: 0x00378489 File Offset: 0x00376689
		internal bool ClearWnsNotification(string notificationId, bool deleteAll)
		{
			this.m_cWns = -1;
			return SPWnsNotifcationMgr.ClearNotificationChannel(this, notificationId, deleteAll);
		}

		// Token: 0x060077E5 RID: 30693 RVA: 0x0037849A File Offset: 0x0037669A
		internal bool GetWnsNotification(string notificationId, out Uri channelUri, out DateTime creationTime, out DateTime expirationTime)
		{
			return SPWnsNotifcationMgr.GetNotificationChannel(this, notificationId, out channelUri, out creationTime, out expirationTime);
		}

		// Token: 0x060077E6 RID: 30694 RVA: 0x003784A7 File Offset: 0x003766A7
		internal void NotifyWnsSubscribers(WnsReasonCode reasonCode)
		{
			this.ParentWeb.Request.NotifyWnsSubscribers(this.ID, reasonCode);
		}

		// Token: 0x060077E7 RID: 30695 RVA: 0x003784C0 File Offset: 0x003766C0
		internal void RequestResetResync(Guid deviceId)
		{
			if (deviceId == Guid.Empty)
			{
				throw new ArgumentException("deviceId cannot be the empty Guid.");
			}
			ULS.SendTraceTag(23086225U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "SPList.RequestResetResync called on device: {0}", new object[] { deviceId.ToString() });
			this.ParentWeb.Site.LogChange(SPChangeCollection.SPChangeTypeSQL.SystemModify, SPChangeCollection.SPChangeObjectType.Folder, this.ParentWeb, this, null, new Guid?(deviceId), new Guid?(this.RootFolderUniqueId), this.RootFolder.ServerRelativeUrl.TrimStart(new char[] { '/' }));
			this.NotifyWnsSubscribers(WnsReasonCode.WnsResyncRequested);
		}

		// Token: 0x060077E8 RID: 30696 RVA: 0x00378570 File Offset: 0x00376770
		internal void LogByTemplate(SPList.ListUsageKind usageKind)
		{
			string text = null;
			string text2 = null;
			switch (this.BaseType)
			{
			case SPBaseType.GenericList:
				switch (this.BaseTemplate)
				{
				case SPListTemplateType.Posts:
				{
					string text3 = "Blog";
					switch (usageKind)
					{
					case SPList.ListUsageKind.ItemGet:
						text = text3 + "Passive";
						break;
					case SPList.ListUsageKind.ItemNew:
						text = text3 + "Active";
						break;
					case SPList.ListUsageKind.ItemRemove:
						text = text3 + "Active";
						break;
					case SPList.ListUsageKind.ItemSet:
						text = text3 + "Active";
						break;
					case SPList.ListUsageKind.ItemsGet:
						text = text3 + "Passive";
						break;
					case SPList.ListUsageKind.ItemsMove:
						text = text3 + "Passive";
						break;
					}
					break;
				}
				case SPListTemplateType.Comments:
				{
					string text4 = "Blog";
					switch (usageKind)
					{
					case SPList.ListUsageKind.ItemGet:
						text = text4 + "Passive";
						break;
					case SPList.ListUsageKind.ItemNew:
						text = text4 + "Active";
						break;
					case SPList.ListUsageKind.ItemRemove:
						text = text4 + "Active";
						break;
					case SPList.ListUsageKind.ItemSet:
						text = text4 + "Active";
						break;
					case SPList.ListUsageKind.ItemsGet:
						text = text4 + "Passive";
						break;
					case SPList.ListUsageKind.ItemsMove:
						text = text4 + "Passive";
						break;
					}
					break;
				}
				case SPListTemplateType.Categories:
				{
					string text5 = "Blog";
					switch (usageKind)
					{
					case SPList.ListUsageKind.ItemGet:
						text = text5 + "Passive";
						break;
					case SPList.ListUsageKind.ItemNew:
						text = text5 + "Active";
						break;
					case SPList.ListUsageKind.ItemRemove:
						text = text5 + "Active";
						break;
					case SPList.ListUsageKind.ItemSet:
						text = text5 + "Active";
						break;
					case SPList.ListUsageKind.ItemsGet:
						text = text5 + "Passive";
						break;
					case SPList.ListUsageKind.ItemsMove:
						text = text5 + "Passive";
						break;
					}
					break;
				}
				}
				break;
			case SPBaseType.DocumentLibrary:
			{
				SPListTemplateType baseTemplate = this.BaseTemplate;
				if (baseTemplate == SPListTemplateType.WebPageLibrary)
				{
					string text6 = "Wiki";
					switch (usageKind)
					{
					case SPList.ListUsageKind.ItemGet:
						text = text6 + "Passive";
						break;
					case SPList.ListUsageKind.ItemNew:
						text = text6 + "Active";
						break;
					case SPList.ListUsageKind.ItemRemove:
						text = text6 + "Active";
						break;
					case SPList.ListUsageKind.ItemSet:
						text = text6 + "Active";
						break;
					case SPList.ListUsageKind.ItemsGet:
						text = text6 + "Passive";
						break;
					case SPList.ListUsageKind.ItemsMove:
						text = text6 + "Passive";
						break;
					}
				}
				break;
			}
			}
			string text7 = "Content Management.Content." + SPList.ListTempateTypeFeatureName(this.BaseTemplate);
			switch (usageKind)
			{
			case SPList.ListUsageKind.ItemGet:
				text2 = text7 + ".Item.Get";
				break;
			case SPList.ListUsageKind.ItemNew:
				text2 = text7 + ".Item.New";
				break;
			case SPList.ListUsageKind.ItemRemove:
				text2 = text7 + ".Item.Remove";
				break;
			case SPList.ListUsageKind.ItemSet:
				text2 = text7 + ".Item.Set";
				break;
			case SPList.ListUsageKind.ItemsGet:
				text2 = text7 + ".Items.Get";
				break;
			case SPList.ListUsageKind.ItemsMove:
				text2 = text7 + ".Items.Move";
				break;
			}
			if (text != null)
			{
				SPUserEngagement.WriteLog(text, null);
			}
			if (text2 != null)
			{
				SPFeatureUseProvider.LogFeatureUse(text2);
			}
		}

		// Token: 0x060077E9 RID: 30697 RVA: 0x003788C0 File Offset: 0x00376AC0
		internal static string ListTempateTypeFeatureName(SPListTemplateType listTemplateType)
		{
			if (listTemplateType <= SPListTemplateType.Holidays)
			{
				if (listTemplateType <= SPListTemplateType.MaintenanceLogs)
				{
					if (listTemplateType <= SPListTemplateType.AccessRequest)
					{
						switch (listTemplateType)
						{
						case SPListTemplateType.InvalidType:
							return "InvalidList";
						case SPListTemplateType.NoListTemplate:
							return "NoTemplateList";
						default:
							switch (listTemplateType)
							{
							case SPListTemplateType.GenericList:
								return "CustomList";
							case SPListTemplateType.DocumentLibrary:
								return "Document.Library";
							case SPListTemplateType.Survey:
								return "Survey.Responses";
							case SPListTemplateType.Links:
								return "Link";
							case SPListTemplateType.Announcements:
								return "Announcement";
							case SPListTemplateType.Contacts:
								return "Contact";
							case SPListTemplateType.Events:
								return "Calendar";
							case SPListTemplateType.Tasks:
								return "Task";
							case SPListTemplateType.DiscussionBoard:
								return "DiscussionBoard";
							case SPListTemplateType.PictureLibrary:
								return "Picture.Library";
							case SPListTemplateType.DataSources:
								return "Site.DataSources";
							case SPListTemplateType.WebTemplateCatalog:
								return "WebTemplate.Catalog";
							case SPListTemplateType.UserInformation:
								return "User";
							case SPListTemplateType.WebPartCatalog:
								return "WebPart.Catalog";
							case SPListTemplateType.ListTemplateCatalog:
								return "ListTemplate.Catalog";
							case SPListTemplateType.XMLForm:
								return "XMLForm";
							case SPListTemplateType.MasterPageCatalog:
								return "MasterPage.Catalog";
							case SPListTemplateType.NoCodeWorkflows:
								return "Workflow.Declarative.Library";
							case SPListTemplateType.WorkflowProcess:
								return "Workflow.CustomAction.Library";
							case SPListTemplateType.WebPageLibrary:
								return "Wiki";
							case SPListTemplateType.CustomGrid:
								return "CustomGrid.List";
							case SPListTemplateType.SolutionCatalog:
								return "Site.SolutionCatalog";
							case SPListTemplateType.NoCodePublic:
								return "Workflow.Declarative.Site.Library";
							case SPListTemplateType.ThemeCatalog:
								return "Site.Theme.Catalog";
							case SPListTemplateType.DesignCatalog:
								return "Design.Catalog";
							case SPListTemplateType.AppDataCatalog:
								return "AppData.Catalog";
							case SPListTemplateType.DataConnectionLibrary:
								return "DataConnection.Library";
							case SPListTemplateType.WorkflowHistory:
								return "Workflow.History";
							case SPListTemplateType.GanttTasks:
								return "Project.Tasks";
							case SPListTemplateType.HelpLibrary:
								return "Help.Library";
							case SPListTemplateType.AccessRequest:
								return "AccessRequest.List";
							}
							break;
						}
					}
					else
					{
						if (listTemplateType == SPListTemplateType.TasksWithTimelineAndHierarchy)
						{
							return "TasksWithTimelineAndHierarchy.List";
						}
						if (listTemplateType == SPListTemplateType.MaintenanceLogs)
						{
							return "MaintenanceLog.List";
						}
					}
				}
				else if (listTemplateType <= SPListTemplateType.Categories)
				{
					switch (listTemplateType)
					{
					case SPListTemplateType.Meetings:
						return "MeetingWorkspace.Series.List";
					case SPListTemplateType.Agenda:
						return "MeetingWorkspace.Agenda.List";
					case SPListTemplateType.MeetingUser:
						return "MeetingWorkspace.Attendee.List";
					case (SPListTemplateType)203:
					case (SPListTemplateType)205:
					case (SPListTemplateType)206:
					case (SPListTemplateType)208:
					case (SPListTemplateType)209:
						break;
					case SPListTemplateType.Decision:
						return "MeetingWorkspace.Decision.List";
					case SPListTemplateType.MeetingObjective:
						return "MeetingWorkspace.Objective.List";
					case SPListTemplateType.TextBox:
						return "MeetingWorkspace.TextBox.List";
					case SPListTemplateType.ThingsToBring:
						return "MeetingWorkspace.ThingsToBring.List";
					case SPListTemplateType.HomePageLibrary:
						return "MeetingWorkspace.Page.Library";
					default:
						switch (listTemplateType)
						{
						case SPListTemplateType.Posts:
							return "Blog.Post";
						case SPListTemplateType.Comments:
							return "Blog.Comment";
						case SPListTemplateType.Categories:
							return "Blog.Category";
						}
						break;
					}
				}
				else
				{
					switch (listTemplateType)
					{
					case SPListTemplateType.Facility:
						return "GroupWorkSite.Facility";
					case SPListTemplateType.Whereabouts:
						return "GroupWorkSite.Whereabouts";
					case SPListTemplateType.CallTrack:
						return "GroupWorkSite.CallTrack";
					case SPListTemplateType.Circulation:
						return "GroupWorkSite.Circulation";
					default:
						switch (listTemplateType)
						{
						case SPListTemplateType.Timecard:
							return "GroupWorkSite.Timecard";
						case SPListTemplateType.Holidays:
							return "Holiday";
						}
						break;
					}
				}
			}
			else if (listTemplateType <= SPListTemplateType.IssueTracking)
			{
				if (listTemplateType <= SPListTemplateType.ExternalList)
				{
					if (listTemplateType == SPListTemplateType.IMEDic)
					{
						return "GroupWorkSite.IME.Dictionary";
					}
					if (listTemplateType == SPListTemplateType.ExternalList)
					{
						return "External.List";
					}
				}
				else
				{
					if (listTemplateType == SPListTemplateType.MySiteDocumentLibrary)
					{
						return "PersonalSite.DocumentLibrary";
					}
					if (listTemplateType == SPListTemplateType.IssueTracking)
					{
						return "IssueTracking";
					}
				}
			}
			else if (listTemplateType <= SPListTemplateType.HealthReports)
			{
				if (listTemplateType == SPListTemplateType.AdminTasks)
				{
					return "Administration.Task";
				}
				switch (listTemplateType)
				{
				case SPListTemplateType.HealthRules:
					return "HealthAnalyzer.Rule";
				case SPListTemplateType.HealthReports:
					return "HealthAnalyzer.Report";
				}
			}
			else
			{
				if (listTemplateType == SPListTemplateType.DeveloperSiteDraftApps)
				{
					return "DeveloperSites.DraftApp";
				}
				if (listTemplateType == SPListTemplateType.AccessApp)
				{
					return "AccessApps";
				}
			}
			return "UnknownList(" + listTemplateType.ToString("D") + ")";
		}

		// Token: 0x060077EA RID: 30698 RVA: 0x00378DE4 File Offset: 0x00376FE4
		[ClientCallable]
		internal string GetSpecialFolderUrl(SpecialFolderType type, bool bForceCreate, Guid existingFolderGuid)
		{
			SPResourcePath specialFolderPath = this.GetSpecialFolderPath(type, bForceCreate, existingFolderGuid);
			return SPResourcePath.GetDecodedUrlOrDefault(specialFolderPath);
		}

		// Token: 0x060077EB RID: 30699 RVA: 0x00378E04 File Offset: 0x00377004
		[SuppressPoundPercentUnsafeRef(new string[] { "decd4a3a-b1c8-4e9f-951a-fb21dbc1cd94", "a87ae0f8-dfb2-4a68-b320-d94a97bd1f34", "d874fd62-9113-478a-8779-38c4cd6387de" })]
		internal SPResourcePath GetSpecialFolderPath(SpecialFolderType type, bool bForceCreate, Guid existingFolderGuid)
		{
			SaveToOneDriveFailure saveToOneDriveFailure = SaveToOneDriveFailure.NoFailure;
			SPResourcePath spresourcePath;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SaveToOneDrive", TaggingUtilities.ReserveTag(6821463U), TaggingUtilities.ReserveTag(6821464U), TaggingUtilities.ReserveTag(6821465U), SPLogType.Engagement, null))
			{
				try
				{
					if (type == SpecialFolderType.AppRoot && SPAppRequestContext.Current == null)
					{
						ULS.SendTraceTag(17115328U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "GetSpecialFolderUrl :: The type is set to AppRoot but SPAppRequestContext.Current is null");
						SPUserEngagement.WriteLog("SaveToOneDriveReturnEmpty", null);
						spresourcePath = SPResourcePath.EmptyPath;
					}
					else
					{
						if (this.BaseTemplate != SPListTemplateType.MySiteDocumentLibrary)
						{
							ULS.SendTraceTag(6821466U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Unsupported List Template (ListTemplate = {0}). Only MySiteDocumentLibrary is supported.", new object[] { this.BaseTemplate });
							saveToOneDriveFailure = SaveToOneDriveFailure.ListTemplateNotSupported;
							throw new InvalidOperationException("Unsupported List Template. Only MySiteDocumentLibrary is supported.");
						}
						SpecialFolderTypeInfo specialFolderTypeInfo = new SpecialFolderTypeInfo(type);
						ULS.SendTraceTag(6821467U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Fetching the {0} Folder in List [ParentWebUrl = {1}, ListId = {2}].", new object[]
						{
							specialFolderTypeInfo.TypeName,
							this.ParentWeb.Url.ToString(),
							this.ID.ToString()
						});
						bool flag = false;
						Guid guid;
						if (!this.RootFolder.Properties.ContainsKey(specialFolderTypeInfo.FolderGuidPropertyName))
						{
							guid = Guid.Empty;
						}
						else
						{
							Guid.TryParse(this.RootFolder.Properties[specialFolderTypeInfo.FolderGuidPropertyName].ToString(), out guid);
						}
						if (guid == Guid.Empty && existingFolderGuid != Guid.Empty)
						{
							guid = existingFolderGuid;
						}
						if (guid != Guid.Empty)
						{
							ULS.SendTraceTag(6821468U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Folder's UniqueId retrieved from the List (FolderUniqueId = {0}).", new object[] { guid.ToString() });
							SPFolder folder = this.ParentWeb.GetFolder(guid);
							if (folder.Exists)
							{
								ULS.SendTraceTag(6821469U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Folder with UniqueId {0} found in the List (FolderServerRelativeUrl = {1}).", new object[]
								{
									guid.ToString(),
									folder.ServerRelativeUrl.ToString()
								});
								SPUserEngagement.WriteLog("SaveToOneDriveReturnFolder", null);
								return folder.ServerRelativePath;
							}
							ULS.SendTraceTag(6821470U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Folder with UniqueId {0} no longer exists in the List. Need to recreate the Folder.", new object[] { guid.ToString() });
							flag = true;
						}
						else
						{
							ULS.SendTraceTag(6821471U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "No Folder UniqueId stored in the List. Need to create the Folder.");
						}
						if (!bForceCreate)
						{
							ULS.SendTraceTag(6821472U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "ForceCreate = {0}. Returning without creating the Folder.", new object[] { bForceCreate.ToString() });
							SPUserEngagement.WriteLog("SaveToOneDriveReturnEmpty", null);
							spresourcePath = SPResourcePath.EmptyPath;
						}
						else
						{
							if (!this.EnableFolderCreation)
							{
								ULS.SendTraceTag(6821473U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Folder creation is disabled in the List.");
								saveToOneDriveFailure = SaveToOneDriveFailure.FolderCreationDisabled;
								string text = string.Format("Can't create the {0} Folder in this List right now.", specialFolderTypeInfo.TypeName);
								throw new InvalidOperationException(text);
							}
							SPSite site = SPContext.Current.Site;
							SPUser owner = site.Owner;
							SPUser currentUser = SPContext.Current.Web.CurrentUser;
							SPAppRequestContext spappRequestContext = SPAppRequestContext.Current;
							bool flag2 = spappRequestContext != null && spappRequestContext.IsAppOnlyRequest;
							bool flag3 = false;
							if (DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.AllowCreationOfSpecialFoldersFromPersonalSiteHost, null, null) && SPContext.Current != null && SPContext.Current.Web != null && SPContext.Current.Web.WebTemplateId == 54 && currentUser != null && currentUser.LoginName != null && currentUser.LoginName.Equals(this.ParentWeb.Site.Owner.LoginName))
							{
								ULS.SendTraceTag(17069595U, ULSCat.msoulscat_WSS_RESTfulListData, ULSTraceLevel.Medium, "AllowCreationOfSpecialFoldersFromPersonalSiteHost feature is enabled. WebTemplateId is MySiteHost. Current user is site owner. Hence, setting allowCreationFromPersonalSiteHost to true");
								flag3 = true;
							}
							if (currentUser == null || (!currentUser.LoginName.Equals(owner.LoginName) && !flag3 && !flag2))
							{
								ULS.SendTraceTag(6821474U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Current User (UserLoginName = {0}) is not the Site Owner (SiteUrl = {1}, OwnerLoginName = {2}). Only the Site Owner can create the {3} Folder.", new object[]
								{
									(currentUser == null) ? "Anonymous User" : currentUser.LoginName,
									site.Url,
									owner.LoginName,
									specialFolderTypeInfo.TypeName
								});
								saveToOneDriveFailure = SaveToOneDriveFailure.CurrentUserNotSiteOwner;
								string text2 = string.Format("Current User is not the Site Owner. Only the Site Owner can create the {0} Folder.", specialFolderTypeInfo.TypeName);
								throw new InvalidOperationException(text2);
							}
							SPFolder spfolder;
							if (type == SpecialFolderType.AppRoot)
							{
								ULS.SendTraceTag(17115329U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SpecialFolderType is AppRoot and hence we will create the special folder under Apps folder.");
								SPFolder folder2 = this.ParentWeb.GetFolder(this.GetSpecialFolderPath(SpecialFolderType.Apps, bForceCreate, Guid.Empty));
								spfolder = this.GetOrCreateSpecialFolder(specialFolderTypeInfo.FolderLocalizedName, folder2);
							}
							else if (type == SpecialFolderType.CameraRoll || type == SpecialFolderType.ScreenShots)
							{
								ULS.SendTraceTag(23343307U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SpecialFolderType is {0} and hence we will create the special folder under Photos.", new object[] { type });
								SPFolder folder3 = this.ParentWeb.GetFolder(this.GetSpecialFolderPath(SpecialFolderType.Photos, bForceCreate, Guid.Empty));
								spfolder = this.GetOrCreateSpecialFolder(specialFolderTypeInfo.FolderLocalizedName, folder3);
							}
							else if (type == SpecialFolderType.Templates)
							{
								ULS.SendTraceTag(23343308U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SpecialFolderType is {0} and hence we will create the special folder under Documents.", new object[] { type });
								SPFolder folder4 = this.ParentWeb.GetFolder(this.GetSpecialFolderPath(SpecialFolderType.Documents, bForceCreate, Guid.Empty));
								spfolder = this.GetOrCreateSpecialFolder(specialFolderTypeInfo.FolderLocalizedName, folder4);
							}
							else
							{
								ULS.SendTraceTag(17115330U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SpecialFolderType is not AppRoot and hence we will create the special folder under the list root folder.");
								spfolder = this.GetOrCreateSpecialFolder(specialFolderTypeInfo.FolderLocalizedName, this.RootFolder);
							}
							this.RootFolder.Properties[specialFolderTypeInfo.FolderGuidPropertyName] = spfolder.UniqueId.ToString();
							this.RootFolder.Update();
							ULS.SendTraceTag(6821475U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Created the {0} Folder (FolderName = {1}, FolderServerRelativeUrl = {2}, FolderUniqueId = {3}).", new object[] { specialFolderTypeInfo.TypeName, spfolder.Name, spfolder.ServerRelativeUrl, spfolder.UniqueId });
							if (flag)
							{
								SPUserEngagement.WriteLog("SaveToOneDriveRecreateAndReturnFolder", null);
							}
							else
							{
								SPUserEngagement.WriteLog("SaveToOneDriveCreateAndReturnFolder", null);
							}
							spresourcePath = spfolder.ServerRelativePath;
						}
					}
				}
				catch (Exception ex)
				{
					if (ex is InvalidOperationException)
					{
						ex.Data["GetSpecialFolderUrlFailure"] = saveToOneDriveFailure;
						switch (saveToOneDriveFailure)
						{
						case SaveToOneDriveFailure.FolderCreationDisabled:
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6821505U), ex, null);
							break;
						case SaveToOneDriveFailure.ListTemplateNotSupported:
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6821504U), ex, null);
							break;
						case SaveToOneDriveFailure.CurrentUserNotSiteOwner:
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6821506U), ex, null);
							break;
						}
					}
					spreliabilityMonitor.UnexpectedFailure(ex, null);
					throw;
				}
			}
			return spresourcePath;
		}

		// Token: 0x060077EC RID: 30700 RVA: 0x003794F0 File Offset: 0x003776F0
		private SPFolder GetOrCreateSpecialFolder(string localizedName, SPFolder parentFolder)
		{
			try
			{
				SPFolder folder = this.ParentWeb.GetFolder(SPResourcePath.FromDecodedUrl(SPUrlUtility.CombineUrl(parentFolder.ServerRelativeUrl, localizedName)));
				if (folder.Exists && !folder.Item.HasUniqueRoleAssignments && !this.RootFolder.Properties.ContainsValue(folder.UniqueId.ToString()))
				{
					return folder;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(23343309U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Exception querying for existing special folder : {0}", new object[] { ex.ToString() });
			}
			ULS.SendTraceTag(23343310U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "No item found matching the criteria. Creating a new folder.");
			SPResourcePath uniqueFilename = parentFolder.GetUniqueFilename(SPResourcePath.FromDecodedUrl(localizedName), SPResourcePath.FromDecodedUrl(" "), SPResourcePath.EmptyPath);
			return parentFolder.SubFolders.Add(uniqueFilename, null);
		}

		// Token: 0x060077ED RID: 30701 RVA: 0x003795FC File Offset: 0x003777FC
		[ClientCallable]
		internal string GetWebDavUrl(string sourceUrl)
		{
			string text = "";
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPList_GetWebDavUrl", TaggingUtilities.ReserveTag(7350159U), TaggingUtilities.ReserveTag(7350160U), TaggingUtilities.ReserveTag(7350161U), SPLogType.Diagnostic, null))
			{
				if (!Microsoft.SharePoint.Utilities.SPUtility.RemoveIETrustZoneEnabled(this) || string.IsNullOrEmpty(sourceUrl))
				{
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(7350165U), string.Format("GetWebDavUrl - Unexpected API access - url: {0}, flightEnabled: {1}", sourceUrl, VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.RemoveIETrustZone).ToString()), null);
					throw new NotSupportedException();
				}
				SPSite site = this.ParentWeb.Site;
				string absoluteUri = site.PrimaryUri.AbsoluteUri;
				if (SPUrlUtility.IsUrlFull(sourceUrl) && sourceUrl.IndexOf(absoluteUri, StringComparison.OrdinalIgnoreCase) == -1)
				{
					string text2 = "GetWebDavUrl - the source url must be a full url under the specified site";
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17131547U), text2, null);
					throw new ArgumentException(text2);
				}
				ULS.SendTraceTag(7685248U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "GetWebDavUrl - Site has primaryUri, {0}", new object[] { absoluteUri });
				string text3 = this.ConstructWebDavHostName(absoluteUri);
				ULS.SendTraceTag(7685250U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "GetWebDavUrl - Constructed webDavHostName {0}", new object[] { text3 });
				if (string.IsNullOrEmpty(text3))
				{
					string text4 = "GetWebDavUrl - Site host name doesn't have 3 segments: " + absoluteUri;
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(7350164U), text4, null);
					throw new FormatException(text4);
				}
				List<SPSiteUrl> urls;
				try
				{
					urls = site.GetUrls();
				}
				catch (ArgumentException ex)
				{
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(7350162U), ex, null);
					throw;
				}
				text = sourceUrl.Replace(absoluteUri, text3);
				Uri webDavUri = new Uri(text3);
				if (!urls.Exists((SPSiteUrl spSiteUrl) => spSiteUrl.Url.Equals(webDavUri)))
				{
					try
					{
						ULS.SendTraceTag(7935895U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "GetWebDavUrl - Setting url {0}", new object[] { text3 });
						site.SetWebDavUrl(webDavUri);
					}
					catch (ArgumentException ex2)
					{
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(7350163U), ex2, null);
						throw;
					}
				}
				ULS.SendTraceTag(7685251U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "GetWebDavUrl - WebDavUrl to return {0}", new object[] { text });
				spreliabilityMonitor.Success(null);
			}
			return text;
		}

		// Token: 0x060077EE RID: 30702 RVA: 0x00379888 File Offset: 0x00377A88
		private string ConstructWebDavHostName(string hostName)
		{
			string text = "";
			string[] array = hostName.Split(new char[] { '.' });
			if (array.Length == 3)
			{
				string[] array2;
				(array2 = array)[0] = array2[0] + ((this.BaseTemplate == SPListTemplateType.MySiteDocumentLibrary) ? "files" : "-files");
				text = string.Join(".", array);
			}
			return text;
		}

		// Token: 0x170022F3 RID: 8947
		// (get) Token: 0x060077EF RID: 30703 RVA: 0x003798E8 File Offset: 0x00377AE8
		[ClientCallable]
		internal CreatablesInfo CreatablesInfo
		{
			get
			{
				if (!VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.TouchAppDocCreation))
				{
					ULS.SendTraceTag(5646025U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "The TouchAppDocCreation flight is not enabled.");
					throw new NotSupportedException();
				}
				return new CreatablesInfo(this);
			}
		}

		// Token: 0x060077F0 RID: 30704 RVA: 0x00379920 File Offset: 0x00377B20
		internal Tuple<int, int, int> EnsureManagedIndexes()
		{
			ULS.SendTraceTag(5908499U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Start processing managed indexes for list [SiteID={0}, ListID={1}, IsDocLib={2}, ItemCount={3}, ViewCount={4}, IndexCount={5}].", new object[]
			{
				this.ParentWeb.ID.ToString(),
				this.ID.ToString(),
				this.BaseType == SPBaseType.DocumentLibrary,
				this.ItemCount,
				this.Views.Count,
				this.FieldIndexes.Count
			});
			Dictionary<SPView, HashSet<SPField>> dictionary = new Dictionary<SPView, HashSet<SPField>>();
			HashSet<SPField> hashSet = null;
			bool flag = false;
			int num = 0;
			foreach (object obj in this.Views)
			{
				SPView spview = (SPView)obj;
				if (SPKillSwitch.IsActivated(SPList.s_guidAutoIndexOrderBy2, "4/5/2017", "SNAP_AutoIndexOrderBy2"))
				{
					HashSet<SPField> indexableFieldsFromQuery = spview.GetIndexableFieldsFromQuery();
					if (indexableFieldsFromQuery != null && indexableFieldsFromQuery.Count > 0)
					{
						dictionary.Add(spview, indexableFieldsFromQuery);
						bool flag2 = false;
						foreach (SPField spfield in indexableFieldsFromQuery)
						{
							if (spfield.Indexed)
							{
								flag2 = true;
								break;
							}
						}
						if (!flag2)
						{
							flag = true;
						}
						num++;
					}
				}
				else
				{
					IndexableFieldInfo indexableFieldInfoFromQuery = spview.GetIndexableFieldInfoFromQuery();
					if (indexableFieldInfoFromQuery != null)
					{
						HashSet<SPField> whereFields = indexableFieldInfoFromQuery.WhereFields;
						if (whereFields != null && whereFields.Count > 0)
						{
							bool flag3 = false;
							dictionary.Add(spview, indexableFieldInfoFromQuery.WhereFields);
							foreach (SPField spfield2 in indexableFieldInfoFromQuery.WhereFields)
							{
								if (spfield2.Indexed && !spfield2.IsIndexExpired)
								{
									flag3 = true;
									break;
								}
							}
							if (!flag3)
							{
								flag = true;
							}
						}
						SPField orderByField = indexableFieldInfoFromQuery.OrderByField;
						if (orderByField != null)
						{
							if (hashSet == null)
							{
								hashSet = new HashSet<SPField>();
							}
							hashSet.Add(orderByField);
							if (!orderByField.Indexed || orderByField.IsIndexExpired)
							{
								flag = true;
							}
						}
						num++;
					}
				}
			}
			HashSet<SPField> hashSet2 = null;
			if (flag)
			{
				hashSet2 = this.CalculateManagedIndexes(dictionary, hashSet);
			}
			int num2 = this.RemoveAutoIndexesForFields(hashSet2);
			int num3 = this.AddAutoIndexesForFields(hashSet2);
			ULS.SendTraceTag(5908501U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Done with processing managed indexes for list [SiteID={0}, ListID={1}, IsDocLib={2}, ItemCount={3}, ViewCount={4}, IndexCount={5}].", new object[]
			{
				this.ParentWeb.ID.ToString(),
				this.ID.ToString(),
				this.BaseType == SPBaseType.DocumentLibrary,
				this.ItemCount,
				this.Views.Count,
				this.FieldIndexes.Count
			});
			return new Tuple<int, int, int>(num, num2, num3);
		}

		// Token: 0x060077F1 RID: 30705 RVA: 0x00379CA0 File Offset: 0x00377EA0
		private HashSet<SPField> CalculateManagedIndexes(Dictionary<SPView, HashSet<SPField>> indexableFieldLists, HashSet<SPField> orderByFields)
		{
			HashSet<SPField> hashSet = new HashSet<SPField>();
			while (indexableFieldLists != null && indexableFieldLists.Count > 0)
			{
				Dictionary<SPField, HashSet<SPView>> dictionary = new Dictionary<SPField, HashSet<SPView>>();
				foreach (KeyValuePair<SPView, HashSet<SPField>> keyValuePair in indexableFieldLists)
				{
					foreach (SPField spfield in keyValuePair.Value)
					{
						if (!dictionary.ContainsKey(spfield))
						{
							HashSet<SPView> hashSet2 = new HashSet<SPView>();
							dictionary.Add(spfield, hashSet2);
						}
						dictionary[spfield].Add(keyValuePair.Key);
					}
				}
				KeyValuePair<SPField, HashSet<SPView>> keyValuePair2 = dictionary.OrderByDescending<KeyValuePair<SPField, HashSet<SPView>>, int>((KeyValuePair<SPField, HashSet<SPView>> x) => x.Value.Count).First<KeyValuePair<SPField, HashSet<SPView>>>();
				hashSet.Add(keyValuePair2.Key);
				foreach (SPView spview in keyValuePair2.Value)
				{
					if (indexableFieldLists.ContainsKey(spview))
					{
						indexableFieldLists.Remove(spview);
					}
				}
			}
			if (orderByFields != null)
			{
				foreach (SPField spfield2 in orderByFields)
				{
					if (!hashSet.Contains(spfield2))
					{
						hashSet.Add(spfield2);
					}
				}
			}
			return hashSet;
		}

		// Token: 0x060077F2 RID: 30706 RVA: 0x00379E4C File Offset: 0x0037804C
		private int RemoveAutoIndexesForFields(HashSet<SPField> indexableFields)
		{
			int num = this.FieldIndexes.Count;
			int num2 = 0;
			if (num == 0)
			{
				ULS.SendTraceTag(5908502U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "List contains no indexed fields. [SiteID={0}, ListID={1}, IsDocLib={2}, ItemCount={3}, ViewCount={4}, IndexCount={5}]", new object[]
				{
					this.ParentWeb.ID.ToString(),
					this.ID.ToString(),
					this.BaseType == SPBaseType.DocumentLibrary,
					this.ItemCount,
					this.Views.Count,
					num
				});
				return num2;
			}
			bool flag = SPKillSwitch.IsActivated(SPList.s_guidRemoveStaleAutoIndexes, "8/4/2017", "SNAP_RemoveStaleAutoIndexes");
			SPFieldIndex[] array = new SPFieldIndex[num];
			this.FieldIndexes.CopyTo(array, 0);
			foreach (SPFieldIndex spfieldIndex in array)
			{
				if (flag)
				{
					SPField fieldById = this.Fields.GetFieldById(spfieldIndex.GetField(0), true);
					if (fieldById.AutoIndexed && (fieldById.IndexExpiration == null || fieldById.IsIndexExpired) && (indexableFields == null || !indexableFields.Contains(fieldById)))
					{
						spfieldIndex.Delete();
						num--;
						num2++;
					}
				}
				else if (spfieldIndex.FieldCount <= 1)
				{
					SPField fieldById2 = this.Fields.GetFieldById(spfieldIndex.GetField(0), false);
					if (fieldById2 != null && fieldById2.AutoIndexed)
					{
						bool flag2 = false;
						if (indexableFields == null)
						{
							if (fieldById2.IsIndexExpired)
							{
								flag2 = true;
							}
						}
						else if ((fieldById2.IndexExpiration == null || fieldById2.IsIndexExpired) && !indexableFields.Contains(fieldById2))
						{
							flag2 = true;
						}
						if (flag2)
						{
							spfieldIndex.Delete();
							num--;
							num2++;
							ULS.SendTraceTag(5908504U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "The managed index [{0}] on field [ID={1}, Name={2}, Type={3}] for list [SiteID={4}, ListID={5}, IsDocLib={6}, ItemCount={7}, ViewCount={8}, IndexCount={9}] is no longer used or has expired, and has been deleted.", new object[]
							{
								spfieldIndex.ToString(),
								fieldById2.Id.ToString(),
								fieldById2.Title,
								fieldById2.Type.ToString(),
								this.ParentWeb.ID.ToString(),
								this.ID.ToString(),
								this.BaseType == SPBaseType.DocumentLibrary,
								this.ItemCount,
								this.Views.Count,
								num
							});
						}
					}
				}
			}
			return num2;
		}

		// Token: 0x060077F3 RID: 30707 RVA: 0x0037A128 File Offset: 0x00378328
		private int AddAutoIndexesForFields(HashSet<SPField> indexableFields)
		{
			int num = this.FieldIndexes.Count;
			int num2 = 0;
			if (indexableFields == null || indexableFields.Count == 0)
			{
				ULS.SendTraceTag(5908505U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "There are no indexable fields available for list [SiteID={0}, ListID={1}, IsDocLib={2}, ItemCount={3}, ViewCount={4}, IndexCount={5}]. No indexes will be added.", new object[]
				{
					this.ParentWeb.ID.ToString(),
					this.ID.ToString(),
					this.BaseType == SPBaseType.DocumentLibrary,
					this.ItemCount,
					this.Views.Count,
					num
				});
				return num2;
			}
			foreach (SPField spfield in indexableFields)
			{
				if (!spfield.Indexed)
				{
					if (num >= SPFieldIndexCollection.Capacity)
					{
						ULS.SendTraceTag(5908507U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Cannot create new managed indexes. This list has reached the limit of [{0}] field indexes. ListID={2}, IsDocLib={3}, ItemCount={4}, ViewCount={5}, IndexCount={6}]", new object[]
						{
							SPFieldIndexCollection.Capacity.ToString(),
							this.ParentWeb.ID.ToString(),
							this.ID.ToString(),
							this.BaseType == SPBaseType.DocumentLibrary,
							this.ItemCount,
							this.Views.Count,
							num
						});
						break;
					}
					this.FieldIndexes.Add(spfield, true);
					num++;
					num2++;
					ULS.SendTraceTag(5908506U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Added new managed index on field [ID={0}, Name={1}, Type={2}] for list [SiteID={3}, ListID={4}, IsDocLib={5}, ItemCount={6}, ViewCount={7}, IndexCount={8}].", new object[]
					{
						spfield.Id.ToString(),
						spfield.Title,
						spfield.Type.ToString(),
						this.ParentWeb.ID.ToString(),
						this.ID.ToString(),
						this.BaseType == SPBaseType.DocumentLibrary,
						this.ItemCount,
						this.Views.Count,
						num
					});
				}
				else if (spfield.IndexExpiration != null)
				{
					spfield.RemoveFieldAttributeValue("IndexExpiration");
					spfield.Update();
				}
			}
			return num2;
		}

		// Token: 0x060077F4 RID: 30708 RVA: 0x0037A408 File Offset: 0x00378608
		private void LogGetItemsEngagementEvents()
		{
			string text = "VisitedListOrLibrary";
			if (this.BaseTemplate == (SPListTemplateType)550)
			{
				text = "VisitedFollowedDocumentsLibrary";
			}
			if (SPContext.IsCurrentContextInitialized && SPContext.Current.ViewContext != null && SPContext.Current.ViewContext.View != null && SPContext.Current.ViewContext.View.BaseViewID == "54")
			{
				text = "VisitedSharedWithMe";
			}
			this.WriteListEngagementEvent(text);
		}

		// Token: 0x060077F5 RID: 30709 RVA: 0x0037A480 File Offset: 0x00378680
		private void WriteListEngagementEvent(string eventName)
		{
			if (this == null)
			{
				return;
			}
			SPUserEngagement.WriteLog(eventName, new Dictionary<string, object>
			{
				{
					"WebTemplateId",
					(this.ParentWeb != null) ? this.ParentWeb.WebTemplateId : 0
				},
				{ "ListTemplateId", this.BaseTemplate }
			});
		}

		// Token: 0x170022F4 RID: 8948
		// (get) Token: 0x060077F6 RID: 30710 RVA: 0x0037A4DC File Offset: 0x003786DC
		private bool ForceNewExperienceForLists
		{
			get
			{
				bool flag = false;
				HttpContext httpContext = HttpContext.Current;
				if (httpContext != null)
				{
					HttpCookie httpCookie = httpContext.Request.Cookies["splfnu"];
					if (httpCookie != null && httpCookie.Value == "1")
					{
						flag = true;
					}
					else
					{
						flag = !string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(httpContext.Request, "TryNewExperience"));
						if (flag)
						{
							httpCookie = new HttpCookie("splfnu");
							httpCookie.Value = "1";
							httpContext.Response.Cookies.Set(httpCookie);
						}
					}
				}
				return flag;
			}
		}

		// Token: 0x170022F5 RID: 8949
		// (get) Token: 0x060077F7 RID: 30711 RVA: 0x0037A568 File Offset: 0x00378768
		internal bool CanRenderNewExperience
		{
			get
			{
				return SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SPListNext) && (this.BaseTemplate == SPListTemplateType.DocumentLibrary || this.BaseTemplate == SPListTemplateType.PictureLibrary || (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SupportIssueTrackingList) && (this.BaseTemplate == SPListTemplateType.Contacts || this.BaseTemplate == SPListTemplateType.IssueTracking || this.BaseTemplate == SPListTemplateType.CustomGrid)) || (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SupportMoreModernLibrary) && (this.BaseTemplate == SPListTemplateType.PromotedLinks || this.BaseTemplate == SPListTemplateType.XMLForm || this.BaseTemplate == (SPListTemplateType)850 || this.BaseTemplate == (SPListTemplateType)851)) || (this.BaseTemplate == SPListTemplateType.Announcements && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SPListNextAnnouncement)) || (this.BaseTemplate == SPListTemplateType.Links && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SPListNextLinkedList)) || this.BaseTemplate == SPListTemplateType.WebPageLibrary || (this.BaseTemplate == SPListTemplateType.GenericList && (!VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SPListNextLibrariesOnly) || this.ForceNewExperienceForLists)));
			}
		}

		// Token: 0x170022F6 RID: 8950
		// (get) Token: 0x060077F8 RID: 30712 RVA: 0x0037A69C File Offset: 0x0037889C
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true, IsBeta = true)]
		internal SPFile.ListPageRenderType PageRenderType
		{
			get
			{
				SPFile.ListPageRenderType listPageRenderType;
				if (this.ShouldRenderNewExperience(out listPageRenderType, false))
				{
					return SPFile.ListPageRenderType.Modern;
				}
				return listPageRenderType;
			}
		}

		// Token: 0x060077F9 RID: 30713 RVA: 0x0037A6B8 File Offset: 0x003788B8
		internal bool ShouldRenderNewExperience(out SPFile.ListPageRenderType renderType, bool bLogging)
		{
			renderType = SPFile.ListPageRenderType.Undefined;
			if (SPContext.Current == null)
			{
				return false;
			}
			Dictionary<string, object> dictionary = null;
			string text = (SPFarm.IsSPO ? "Tenant" : "Farm Setting");
			if (!SPKillSwitch.IsActivated(SPList.ClassicVsModern, "12/12/2016", "Instrumentation for classic versus modern") && bLogging)
			{
				dictionary = new Dictionary<string, object>();
				dictionary.Add("ListTemplate", SPContext.Current.ListTemplate.ToString());
				dictionary.Add("WebTemplateId", SPContext.Current.Web.WebTemplateId.ToString());
			}
			if (!this.CanRenderNewExperience)
			{
				ULS.SendTraceTag(18124889U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPListNext - Not Supported");
				SPUserEngagement.WriteLog("SPListNext_NotSupported", null);
				renderType = SPFile.ListPageRenderType.ListTypeNoSupportForModernMode;
				if (dictionary != null)
				{
					dictionary.Add("Reason", "FeatureNotAvailable");
					dictionary.Add("IsModern", false);
					SPUserEngagement.WriteLog("RenderModernOrCLassic", dictionary);
				}
				return false;
			}
			if (Microsoft.SharePoint.Utilities.SPUtility.ConvertToServiceRelUrl(this.RootFolderUrl, this.ParentWebUrl) == "DropOffLibrary" && this.BaseTemplate == SPListTemplateType.DocumentLibrary)
			{
				ULS.SendTraceTag(22593988U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPListNext - DropOffLibrary");
				SPUserEngagement.WriteLog("SPListNext_DropOffLibrary", null);
				renderType = SPFile.ListPageRenderType.ListTypeNoSupportForModernMode;
				if (dictionary != null)
				{
					dictionary.Add("Reason", "DropOffLibrary");
					dictionary.Add("IsModern", false);
					SPUserEngagement.WriteLog("RenderModernOrCLassic", dictionary);
				}
				return false;
			}
			if (Microsoft.SharePoint.Utilities.SPUtility.IsShareByLinkGuestUser())
			{
				ULS.SendTraceTag(19789142U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPListNext - Force anonymous user");
				SPUserEngagement.WriteLog("SPListNext_ForceAnonymousUser", null);
				renderType = SPFile.ListPageRenderType.AnonymousUser;
				if (dictionary != null)
				{
					dictionary.Add("Reason", "AnonymousUser");
					dictionary.Add("IsModern", true);
					SPUserEngagement.WriteLog("RenderModernOrCLassic", dictionary);
				}
				return true;
			}
			if (Microsoft.SharePoint.Utilities.SPUtility.IsEmailAuthenticationGuestUser())
			{
				ULS.SendTraceTag(23738381U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPListNext - Force email authentication guest user");
				SPUserEngagement.WriteLog("SPListNext_ForceEmailAuthenticationGuestUser", null);
				renderType = SPFile.ListPageRenderType.AnonymousUser;
				if (dictionary != null)
				{
					dictionary.Add("Reason", "EmailAuthenticationGuestUser");
					dictionary.Add("IsModern", true);
					SPUserEngagement.WriteLog("RenderModernOrCLassic", dictionary);
				}
				return true;
			}
			if (this.ListExperienceOptions == SPListExperience.ClassicExperience)
			{
				ULS.SendTraceTag(18124890U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPListNext - ListSettings OFF");
				SPUserEngagement.WriteLog("SPListNext_ListSettingsOFF", null);
				renderType = SPFile.ListPageRenderType.ListSettingOff;
				if (dictionary != null)
				{
					dictionary.Add("Reason", "ListSetting_OFF");
					dictionary.Add("IsModern", false);
					SPUserEngagement.WriteLog("RenderModernOrCLassic", dictionary);
				}
				return false;
			}
			if (this.ListExperienceOptions == SPListExperience.NewExperience)
			{
				ULS.SendTraceTag(18124891U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPListNext - ListSettings ON");
				SPUserEngagement.WriteLog("SPListNext_ListSettingsON", null);
				renderType = SPFile.ListPageRenderType.Modern;
				if (dictionary != null)
				{
					dictionary.Add("Reason", "ListSetting_ON");
					dictionary.Add("IsModern", true);
					SPUserEngagement.WriteLog("RenderModernOrCLassic", dictionary);
				}
				return true;
			}
			if (this.ParentWeb.Site.Features[SPList.SPListNextSiteOptOut] != null)
			{
				ULS.SendTraceTag(18124892U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPListNext - Site OFF");
				SPUserEngagement.WriteLog("SPListNext_SiteOFF", null);
				renderType = SPFile.ListPageRenderType.SiteSettingOff;
				if (dictionary != null)
				{
					dictionary.Add("Reason", "SiteSetting_OFF");
					dictionary.Add("IsModern", false);
					SPUserEngagement.WriteLog("RenderModernOrCLassic", dictionary);
				}
				return false;
			}
			if (this.ParentWeb.Features[SPList.SPListNextWebOptOut] != null)
			{
				ULS.SendTraceTag(18124893U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPListNext - Web OFF");
				SPUserEngagement.WriteLog("SPListNext_WebOFF", null);
				renderType = SPFile.ListPageRenderType.WebSettingOff;
				if (dictionary != null)
				{
					dictionary.Add("Reason", "WebSetting_OFF");
					dictionary.Add("IsModern", false);
					SPUserEngagement.WriteLog("RenderModernOrCLassic", dictionary);
				}
				return false;
			}
			if ((!SPFarm.IsSPO && SPFarm.Local.SPListUserExperienceVersion == SPListUserExperienceVersion.Version2) || !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SPListNextSettings) || !this.ParentWeb.SiteSubscriptionSettingsCache.SPListNewUXOff)
			{
				ULS.SendTraceTag(18124894U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, string.Format("SPListNext - {0} ON", text));
				SPUserEngagement.WriteLog(string.Format("SPListNext_{0}ON", text), null);
				renderType = SPFile.ListPageRenderType.Modern;
				if (dictionary != null)
				{
					dictionary.Add("Reason", "TenantSetting_ON");
					dictionary.Add("IsModern", true);
					SPUserEngagement.WriteLog("RenderModernOrCLassic", dictionary);
				}
				return true;
			}
			ULS.SendTraceTag(18124895U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, string.Format("SPListNext - {0} OFF", text));
			SPUserEngagement.WriteLog(string.Format("SPListNext_{0}OFF", text), null);
			renderType = SPFile.ListPageRenderType.TenantSettingOff;
			if (dictionary != null)
			{
				dictionary.Add("Reason", "TenantSetting_OFF");
				dictionary.Add("IsModern", false);
				SPUserEngagement.WriteLog("RenderModernOrCLassic", dictionary);
			}
			return false;
		}

		// Token: 0x170022F7 RID: 8951
		// (get) Token: 0x060077FA RID: 30714 RVA: 0x0037AB73 File Offset: 0x00378D73
		internal string DefaultComplianceTag
		{
			get
			{
				this.EnsurePropsFresh();
				return (string)this.m_arrListProps[(int)((UIntPtr)48), (int)((UIntPtr)this.m_iRow)];
			}
		}

		// Token: 0x170022F8 RID: 8952
		// (get) Token: 0x060077FB RID: 30715 RVA: 0x0037AB95 File Offset: 0x00378D95
		internal int DefaultComplianceFlags
		{
			get
			{
				this.EnsurePropsFresh();
				return (int)this.m_arrListProps[(int)((UIntPtr)49), (int)((UIntPtr)this.m_iRow)];
			}
		}

		// Token: 0x060077FC RID: 30716 RVA: 0x0037ABB7 File Offset: 0x00378DB7
		internal void SetListDefaultComplianceTag(string complianceTag, int complianceFlags, bool bSyncToItems)
		{
			this.SetListDefaultComplianceTagInternal(complianceTag, complianceFlags, 0, DateTime.MinValue, bSyncToItems);
		}

		// Token: 0x060077FD RID: 30717 RVA: 0x0037ABC8 File Offset: 0x00378DC8
		internal void SetListDefaultComplianceTagInternal(string complianceTag, int complianceFlags, int complianceTagUserId, DateTime complianceTagWrittentime, bool bSyncToItems)
		{
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SetListDefaultTag", TaggingUtilities.ReserveTag(36741524U), TaggingUtilities.ReserveTag(36741525U), TaggingUtilities.ReserveTag(36741526U), SPLogType.Engagement, null))
			{
				if (this.ParentWeb.Site.ContentDatabase.SupportsComplianceTag)
				{
					if ((complianceFlags | 1 | 4) != 5)
					{
						string text = "The complianceFlags has unsupported bit.";
						ULS.SendTraceTag(18715271U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, text);
						throw new NotSupportedException(text);
					}
					if (this.BaseType != SPBaseType.DocumentLibrary && SPKillSwitch.IsActivated(SPListItem.ComplianceTagEveryWhereKillSwitch, "8/31/2017", "ComplianceTagEveryWhereKillSwitch"))
					{
						string text2 = "Sorry, labels can only be applied to document library.";
						ULS.SendTraceTag(24508320U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, text2);
						Exception ex = new NotSupportedException(text2);
						throw ex;
					}
					if (SPKillSwitch.IsActivated(SPList.AddTagNameToAuditLog, "3/31/2017", "AddTagNameToAuditLog"))
					{
						SPFile.WriteFolderActivityLog(this.RootFolder, SharePointAuditOperation.ComplianceSettingChanged, null, null);
					}
					else
					{
						SPFile.WriteFileActivityLog(this.ParentWeb, this.RootFolderUniqueId, this.ID, this.RootFolderUrl, SPFileSystemObjectType.Folder, null, this.RootFolderUrl, this.ParentWeb.WebTemplateId, this.ParentWeb.CurrentUser.LoginName, null, null, SharePointAuditOperation.ComplianceSettingChanged, default(Guid), default(Guid), this.ParentWeb.ID, null, this.DefaultComplianceTag, complianceTag, 0L);
					}
					if (string.IsNullOrEmpty(complianceTag) && ((complianceFlags & 1) == 1 || (complianceFlags & 4) == 4))
					{
						string text3 = "When ComplianceTag is NULL, The complianceFlags cannot have TagPolicyHold  bit.";
						ULS.SendTraceTag(18715272U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, text3);
						throw new NotSupportedException(text3);
					}
					int num = ~complianceFlags;
					this.ParentWeb.Request.SetListItemComplianceTag(this.ParentWeb.Url, this.InternalName, 0, complianceTag, Convert.ToInt32(complianceFlags), Convert.ToInt32(complianceTagUserId), (complianceTagWrittentime == DateTime.MinValue) ? null : ((ulong)complianceTagWrittentime.Ticks), Convert.ToInt32(num), false, false, false, false);
					this.DirtyProps();
					if (bSyncToItems)
					{
						using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.ManageWeb))
						{
							foreach (object obj in new SPWorkItemCollection(this.ParentWeb.Site, this.ParentWeb, null, SPComplianceSyncDefaultTagWIJD.SyncDefaultComplianceTagsWIType, this.ID)
							{
								GetAllWorkItems = true
							})
							{
								SPWorkItem spworkItem = (SPWorkItem)obj;
								spworkItem.Delete();
							}
							this.ParentWeb.Site.AddWorkItem(Guid.NewGuid(), DateTime.UtcNow, SPComplianceSyncDefaultTagWIJD.SyncDefaultComplianceTagsWIType, Guid.Empty, new Guid?(this.ParentWeb.ID), this.ID, 0, false, new Guid?(Guid.Empty), new Guid?(Guid.Empty), this.ParentWeb.CurrentUser.ID, null, "", new Guid?(Guid.Empty), true, true);
						}
					}
				}
				spreliabilityMonitor.Success(null);
			}
		}

		// Token: 0x060077FE RID: 30718 RVA: 0x0037AF0C File Offset: 0x0037910C
		internal static void WriteListActivityLog(SPList list, SharePointAuditOperation listActivity, string userLoginName = "", Guid webIdForAuditing = default(Guid), bool auditUserListsOnly = true)
		{
			if (list == null || list.ParentWeb == null)
			{
				return;
			}
			if (SPAuditLog.Enabled)
			{
				if (auditUserListsOnly && (list.IsCatalogLibrary || list.Hidden || list.IsSystemList || list.IsApplicationList))
				{
					ULS.SendTraceTag(36230234U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "SPList.WriteListActivityLog: Skipping List Auditing event [{0}] because List [{1}] is a non-user facing list.", new object[] { listActivity, list.InternalName });
					return;
				}
				if (list.ParentWeb == null)
				{
					ULS.SendTraceTag(36230235U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "SPList.WriteListActivityLog: spWeb is null, skipping audit.");
					return;
				}
				try
				{
					SPWeb parentWeb = list.ParentWeb;
					SharePointListOperationAuditRecord sharePointListOperationAuditRecord = new SharePointListOperationAuditRecord();
					sharePointListOperationAuditRecord.ItemType = ItemType.List.ToString();
					sharePointListOperationAuditRecord.ListId = new Guid?(list.ID);
					sharePointListOperationAuditRecord.Operation = listActivity.FastToString();
					sharePointListOperationAuditRecord.SetUserProperties(parentWeb, false);
					sharePointListOperationAuditRecord.SetOrganizationId(parentWeb);
					Uri uri = new Uri(parentWeb.Url.EndsWith("/") ? parentWeb.Url : (parentWeb.Url + "/"));
					sharePointListOperationAuditRecord.ObjectId = SPUrlUtility.CombineUrl(uri.ToString(), list.RootFolderUrl);
					Guid guid = ((parentWeb != null) ? parentWeb.Site.ID : Guid.Empty);
					if (guid != Guid.Empty)
					{
						sharePointListOperationAuditRecord.Site = new Guid?(guid);
					}
					Guid guid2 = ((webIdForAuditing != Guid.Empty) ? webIdForAuditing : ((parentWeb != null) ? parentWeb.ID : Guid.Empty));
					if (guid2 != Guid.Empty)
					{
						sharePointListOperationAuditRecord.WebId = new Guid?(guid2);
					}
					Dictionary<string, KeyValuePair<bool, string>> dictionary = new Dictionary<string, KeyValuePair<bool, string>>();
					dictionary.Add("SiteId", new KeyValuePair<bool, string>(false, guid.ToString()));
					dictionary.Add("WebId", new KeyValuePair<bool, string>(false, guid2.ToString()));
					dictionary.Add("ListId", new KeyValuePair<bool, string>(false, list.ID.ToString()));
					dictionary.Add("WebTemplateId", new KeyValuePair<bool, string>(false, list.ParentWeb.WebTemplateId.ToString()));
					dictionary.Add("Type", new KeyValuePair<bool, string>(false, sharePointListOperationAuditRecord.ItemType));
					if (parentWeb != null && parentWeb.Site != null)
					{
						dictionary.Add("ContentDbId", new KeyValuePair<bool, string>(false, parentWeb.Site.ContentDatabaseId.ToString()));
					}
					SPAuditLog.WriteAudit(sharePointListOperationAuditRecord, dictionary);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(36230236U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Exception in SPList.LogAuditListActivityRecord() Error message: {0}", new object[] { ex });
				}
			}
		}

		// Token: 0x060077FF RID: 30719 RVA: 0x0037B1D8 File Offset: 0x003793D8
		[ClientCallableMethod(IsBeta = true, OperationType = OperationType.Read)]
		public SPCheckedOutFileCollection GetCheckedOutFiles()
		{
			if (this.BaseType != SPBaseType.DocumentLibrary)
			{
				throw new NotSupportedException("List does not support Checked Out Files");
			}
			SPDocumentLibrary spdocumentLibrary = (SPDocumentLibrary)this;
			return new SPCheckedOutFileCollection(spdocumentLibrary, spdocumentLibrary.CheckedOutFiles);
		}

		// Token: 0x040043C1 RID: 17345
		private const string ItemContentType = "Item";

		// Token: 0x040043C2 RID: 17346
		private const string ItemContentTypeId = "0x0";

		// Token: 0x040043C3 RID: 17347
		private const string k_strAlertTemplateName = "vti_AlertTemplateName";

		// Token: 0x040043C4 RID: 17348
		private const string k_strSmsAlertTemplateName = "vti_SmsAlertTemplateName";

		// Token: 0x040043C5 RID: 17349
		private const string k_strKnowledgePropertyName = "vti_Knowledge";

		// Token: 0x040043C6 RID: 17350
		internal const string k_strUseFormsForDisplayPropertyName = "vti_UseFormsForDisplay";

		// Token: 0x040043C7 RID: 17351
		private const string k_strHasUpdatedTitle = "vti_HasUpdatedTitle";

		// Token: 0x040043C8 RID: 17352
		private const string c_styleLibDatabaseLocation = "Style Library";

		// Token: 0x040043C9 RID: 17353
		private const string c_formsTempLibDatabaseLocation = "FormServerTemplates";

		// Token: 0x040043CA RID: 17354
		private const int maxSendToNameLen = 255;

		// Token: 0x040043CB RID: 17355
		private const int maxSendToUrlLen = 255;

		// Token: 0x040043CC RID: 17356
		private const int DEFAULT_MAX_JSON_LENGTH = 2097152;

		// Token: 0x040043CD RID: 17357
		private const string c_isEnterpriseGallery = "IsEnterpriseGallery";

		// Token: 0x040043CE RID: 17358
		private const string ZeroRoundTripDisabledPropertyName = "DisableOpenFileAsync";

		// Token: 0x040043CF RID: 17359
		private const string CheckoutUserIdFieldName = "CheckedOutUserId";

		// Token: 0x040043D0 RID: 17360
		private const string ViewFieldsStartTag = "<ViewFields>";

		// Token: 0x040043D1 RID: 17361
		private const string ViewFieldsEndTag = "</ViewFields>";

		// Token: 0x040043D2 RID: 17362
		private const string c_FilterOnly = "FilterOnly";

		// Token: 0x040043D3 RID: 17363
		private const string c_Filter = "Filter";

		// Token: 0x040043D4 RID: 17364
		internal const SPBasePermissions PermissionsToRemoveForReadOnlyUI = SPBasePermissions.AddListItems | SPBasePermissions.EditListItems | SPBasePermissions.DeleteListItems | SPBasePermissions.ApproveItems | SPBasePermissions.DeleteVersions | SPBasePermissions.CancelCheckout;

		// Token: 0x040043D5 RID: 17365
		private const string ForceNewExperienceForListsCookieName = "splfnu";

		// Token: 0x040043D6 RID: 17366
		private const string ForceNewExperienceForListsQueryStringParameterKey = "TryNewExperience";

		// Token: 0x040043D7 RID: 17367
		private static Guid s_guidMetadataNavFeatureGuid = new Guid("7201d6a4-a5d3-49a1-8c19-19c4bac6e668");

		// Token: 0x040043D8 RID: 17368
		private static Guid s_guidSingleItemQueryBypassThrottle = new Guid("{B0D1737B-681A-4516-98D1-92714CE8B47C}");

		// Token: 0x040043D9 RID: 17369
		private static Guid s_guidUseSPResourcePath = new Guid("{2E56261A-EB6F-41C7-9DF3-332E804A08C9}");

		// Token: 0x040043DA RID: 17370
		private static Guid s_guidGetItemWIthDataViewFlag = new Guid("{E0985290-E6A6-49AC-892B-D72F6916757D}");

		// Token: 0x040043DB RID: 17371
		private static Guid s_guidEncodePagePath = new Guid("{481B91EC-3BA0-4E61-9392-D175ACC2D1BA}");

		// Token: 0x040043DC RID: 17372
		private static Guid s_guidReturnEnableAttachments = new Guid("{7FE5E99D-CE5B-4D18-A6FC-0AA3FC35B490}");

		// Token: 0x040043DD RID: 17373
		internal static Guid s_guidSupportReplaceGroup = new Guid("{F710A7AF-2F3C-493C-8F3C-862B9AF110FB}");

		// Token: 0x040043DE RID: 17374
		private static Guid s_guidLogThrottleInfo = new Guid("D7D9AAB0-6709-42A5-8DCB-BB10C2C11A45");

		// Token: 0x040043DF RID: 17375
		private static Guid s_guidUseDecodedUrAttachments = new Guid("F43DF5EB-4EB1-4675-90AA-CCD23A368EA2");

		// Token: 0x040043E0 RID: 17376
		private static Guid s_guidSupportIncrementalFetch = new Guid("27A05397-D571-42A4-A476-1513E3D9B947");

		// Token: 0x040043E1 RID: 17377
		private static Guid s_guidReturnPageLimit = new Guid("2E076314-5C9D-4BB8-8D17-430F0E96268C");

		// Token: 0x040043E2 RID: 17378
		private static Guid s_guidSupportXLTXTemplateContentType = new Guid("A5325C4B-4F6F-46AC-9365-86913702260A");

		// Token: 0x040043E3 RID: 17379
		private static Guid s_guidMetadataNavFeatureEnabled = new Guid("A0BB7BF1-0C11-4140-826C-82CFCE3F14EF");

		// Token: 0x040043E4 RID: 17380
		private static Guid s_guidReturnFilterQueryString = new Guid("D34C3EC1-19D1-4BD4-B17F-5A764DFD6536");

		// Token: 0x040043E5 RID: 17381
		private static Guid s_guidReturnRootFolderExist = new Guid("6714A626-7F1B-4A7D-9C7B-D8BF3CAA117A");

		// Token: 0x040043E6 RID: 17382
		private static Guid s_guidMsFormCanBeEnabled = new Guid("F78E2BDA-D32D-430E-B42F-E96742BF4CBA");

		// Token: 0x040043E7 RID: 17383
		private static Guid s_guidReturnViewCustomFormatter = new Guid("5C9AB025-1985-4297-8A00-02057FD4B271");

		// Token: 0x040043E8 RID: 17384
		private static Guid s_guidCheckQueryString = new Guid("AE915124-CAAD-4073-89B3-3517E6787EF4");

		// Token: 0x040043E9 RID: 17385
		private static Guid s_guidRenderAppendOnlyInfo = new Guid("14090F13-4C07-4735-A72C-5E093D13E647");

		// Token: 0x040043EA RID: 17386
		private static Guid s_guidReturnListContextEnabled = new Guid("C451EB69-3335-4FF9-ACBD-8380C4B51C3E");

		// Token: 0x040043EB RID: 17387
		private static Guid s_guidReturnRequiredFields = new Guid("C4171A04-0338-409B-956D-ED9C5F7322A9");

		// Token: 0x040043EC RID: 17388
		private static Guid s_guidVisioEditLicenseCheck = new Guid("75D2F2A7-BAAA-4FE4-A315-D9C10A9F33AE");

		// Token: 0x040043ED RID: 17389
		private static Guid s_guidThrowForNoIndexableContent = new Guid("a9f299fc-36a0-4e63-b279-d2c0a65ec85f");

		// Token: 0x040043EE RID: 17390
		private static Guid s_guidSetListGroupingFlag = new Guid("6006AC95-4C57-4ACD-9D20-73182BC3D1EB");

		// Token: 0x040043EF RID: 17391
		private static Guid s_guidSendDoNotCrawlForNoIndexableContent = new Guid("6a4a68f2-7c72-4bbc-90f9-49d601bdbc3a");

		// Token: 0x040043F0 RID: 17392
		private static Guid s_guidAddFolderPathParameter = new Guid("FFF90477-96F8-4717-BB45-7F4F7DABD341");

		// Token: 0x040043F1 RID: 17393
		private static Guid s_guidEnforceVisioEditLicenseCheck = new Guid("aec820b0-20a9-4be2-abf8-106d4b42db09");

		// Token: 0x040043F2 RID: 17394
		private static Guid s_guidNoLocForModernListGetData = new Guid("{95FF7AAA-4D6B-4824-88B5-89AF68BB815F}");

		// Token: 0x040043F3 RID: 17395
		private static Guid s_guidStopSetIsCatalogLibrary = new Guid("B04696CD-BCFA-4058-A746-96375141AB02");

		// Token: 0x040043F4 RID: 17396
		private static Guid s_guidRemoveAggregateNode = new Guid("{97AD1D91-13BF-459D-9316-A6C9E9BF846B}");

		// Token: 0x040043F5 RID: 17397
		internal static Guid s_guidSupportQuickLaunchL3 = new Guid("869DDA5C-8273-4623-B04A-52878AC27748");

		// Token: 0x040043F6 RID: 17398
		private static Guid s_guidNormalizeTemplateUrl = new Guid("{BA6E9B3C-609D-41D6-9EA3-96A4360334BE}");

		// Token: 0x040043F7 RID: 17399
		private static Guid s_guidReturnViewColumnWidth = new Guid("1930B83E-04E7-4A35-8ABF-0602732B5B09");

		// Token: 0x040043F8 RID: 17400
		private static Guid s_guidHandleLookupIdQueryParam = new Guid("4a5e6af9-4de1-4907-b0c2-e157149ad210");

		// Token: 0x040043F9 RID: 17401
		private static Guid s_guidProgIdListContextInfo = new Guid("B71DFF47-0668-4E9C-B123-865A5BC7F571");

		// Token: 0x040043FA RID: 17402
		protected internal SPListCollection m_Lists;

		// Token: 0x040043FB RID: 17403
		internal bool m_bDataSourceInitialized;

		// Token: 0x040043FC RID: 17404
		private SPListDataSource m_datasrc;

		// Token: 0x040043FD RID: 17405
		protected internal object[,] m_arrListProps;

		// Token: 0x040043FE RID: 17406
		protected internal uint m_iRow;

		// Token: 0x040043FF RID: 17407
		protected internal ListDictionary m_ListAttributesDict;

		// Token: 0x04004400 RID: 17408
		private string m_InternalName;

		// Token: 0x04004401 RID: 17409
		private bool m_bOnQuickLaunchInited;

		// Token: 0x04004402 RID: 17410
		private bool m_bOnQuickLaunch;

		// Token: 0x04004403 RID: 17411
		private SPFieldCollection m_Fields;

		// Token: 0x04004404 RID: 17412
		private SPFormCollection m_Forms;

		// Token: 0x04004405 RID: 17413
		private SPFormCollection m_LightweightForms;

		// Token: 0x04004406 RID: 17414
		private SPViewCollection m_Views;

		// Token: 0x04004407 RID: 17415
		private SPViewCollection m_LightweightViews;

		// Token: 0x04004408 RID: 17416
		private SPSecurableObjectImpl m_SecurableObjectImpl;

		// Token: 0x04004409 RID: 17417
		private SPReusableAcl m_acl;

		// Token: 0x0400440A RID: 17418
		protected SPPermissionCollection m_Permissions;

		// Token: 0x0400440B RID: 17419
		private bool m_EmailAliasUpdated;

		// Token: 0x0400440C RID: 17420
		private bool m_SilentlyIgnoreUnavailableEmailAliases;

		// Token: 0x0400440D RID: 17421
		private bool m_ForceUpdateDms;

		// Token: 0x0400440E RID: 17422
		private bool m_bMiscPropsDirty;

		// Token: 0x0400440F RID: 17423
		private string m_strAlertTemplateName;

		// Token: 0x04004410 RID: 17424
		private bool m_bAlertTemplateIdDirty;

		// Token: 0x04004411 RID: 17425
		private string m_strSmsAlertTemplateName;

		// Token: 0x04004412 RID: 17426
		private bool m_bSmsAlertTemplateIdDirty;

		// Token: 0x04004413 RID: 17427
		private string m_OldEmailAlias;

		// Token: 0x04004414 RID: 17428
		private static readonly Guid useDefaultViewSpotlightInfoGuid = Guid.Parse("{adfa2ed7-a2b9-454f-8285-cf8bc2931534}");

		// Token: 0x04004415 RID: 17429
		private SPListWorkflowAssociationCollection m_associatedWorkflowTemplates;

		// Token: 0x04004416 RID: 17430
		private bool m_bSendToLocationSet;

		// Token: 0x04004417 RID: 17431
		private string m_SendToLocationName;

		// Token: 0x04004418 RID: 17432
		private string m_SendToLocationUrl;

		// Token: 0x04004419 RID: 17433
		private SPAudit m_Audit;

		// Token: 0x0400441A RID: 17434
		private bool m_FetchedListsPlusProps;

		// Token: 0x0400441B RID: 17435
		private SPFieldIndexCollection m_fieldIndexes;

		// Token: 0x0400441C RID: 17436
		private SPUserResourceCollection m_resources;

		// Token: 0x0400441D RID: 17437
		private SPUserResource m_TitleResource;

		// Token: 0x0400441E RID: 17438
		private SPUserResource m_DescriptionResource;

		// Token: 0x0400441F RID: 17439
		private SPUserCustomActionCollection m_UserCustomActions;

		// Token: 0x04004420 RID: 17440
		private bool m_bUnrestrictedUpdate;

		// Token: 0x04004421 RID: 17441
		private bool m_bUnrestrictedUpdateInited;

		// Token: 0x04004422 RID: 17442
		private int m_cWns = -1;

		// Token: 0x04004423 RID: 17443
		private int m_singleItemQueryItemId;

		// Token: 0x04004424 RID: 17444
		internal SPListItemCollection filteredItemsForHierarchy;

		// Token: 0x04004425 RID: 17445
		internal SPQuery queryForHierarchy;

		// Token: 0x04004426 RID: 17446
		private SPWeb m_parentWeb;

		// Token: 0x04004427 RID: 17447
		internal string projectFieldsString;

		// Token: 0x04004428 RID: 17448
		internal string joinsString;

		// Token: 0x04004429 RID: 17449
		private bool m_bFullBlownView;

		// Token: 0x0400442A RID: 17450
		private static int m_maxJsonLength;

		// Token: 0x0400442B RID: 17451
		private Dictionary<Guid, SpecialFolderType> m_specialFolderInfo;

		// Token: 0x0400442C RID: 17452
		private SPFolder m_rootFolder;

		// Token: 0x0400442D RID: 17453
		private bool? m_isAttachmentLibrary;

		// Token: 0x0400442E RID: 17454
		private bool? m_isSystemList;

		// Token: 0x0400442F RID: 17455
		private static readonly Guid UseAuthorInsteadOfCreatorKillSwitch = Guid.Parse("9ba403fe-5a2e-4d07-8c99-4372e2211fa8");

		// Token: 0x04004430 RID: 17456
		private bool? m_isEnterpriseGallery;

		// Token: 0x04004431 RID: 17457
		private SPUser m_author;

		// Token: 0x04004432 RID: 17458
		private bool m_bSelectorsDirty;

		// Token: 0x04004433 RID: 17459
		private string m_entityTypeName;

		// Token: 0x04004434 RID: 17460
		private Dictionary<string, object> m_listData;

		// Token: 0x04004435 RID: 17461
		private static readonly Guid PowerAppsWinOverClassic = new Guid("a5c4fd3d-a432-4ec6-909f-ba38b6128edd");

		// Token: 0x04004436 RID: 17462
		private static readonly Guid PowerAppsFormsAdditionalData = new Guid("8A2B2E38-EB99-497A-9CEB-1488157E5016");

		// Token: 0x04004437 RID: 17463
		internal static readonly Guid s_PageRenderTypeCacheKillSwitch = new Guid("776A1075-630F-48FF-BA54-2A1EC691CFA8");

		// Token: 0x04004438 RID: 17464
		private static readonly Guid s_CheckDocIDFieldKillSwitch = new Guid("A4593420-BDBD-4EAE-AC30-BC109F1E1A78");

		// Token: 0x04004439 RID: 17465
		private static readonly Guid PageContextInfoInRenderListDataAsStream = new Guid("D21839A9-9E25-4218-A27A-027176EF466C");

		// Token: 0x0400443A RID: 17466
		private static readonly Guid NewExperienceInfoInRenderListDataAsStream = new Guid("0A11F208-C67B-4E45-BCBC-E960DD224295");

		// Token: 0x0400443B RID: 17467
		private static readonly Guid ContentTypeFetchFolderKillSwitch = new Guid("595D9D0C-0103-4C88-9913-88F54491FD95");

		// Token: 0x0400443C RID: 17468
		private static readonly Guid KillSwitchVisioEditFakeLicense = new Guid("BDE14C63-89F3-40C1-80AA-136EF1076BE6");

		// Token: 0x0400443D RID: 17469
		private static readonly Guid RenderContentTypeRequiredFields = new Guid("C59F63CD-9E22-44FB-89EF-0C5E57255892");

		// Token: 0x0400443E RID: 17470
		internal static readonly Guid IncludeSPFPageContextAndAssemblyUrl = new Guid("D39E9DCA-6F26-4E7F-8688-6EBDF0E80C80");

		// Token: 0x0400443F RID: 17471
		private static readonly Guid ReturnContentTypeIdKillSwitch = new Guid("8FEB0CE8-0273-4F6D-A31D-05D9109CD400");

		// Token: 0x04004440 RID: 17472
		private static readonly Guid s_guidSupportWhereInOverrideViewXml = new Guid("859A6D70-134C-4A87-8D77-73B6A5D00069");

		// Token: 0x04004441 RID: 17473
		internal static readonly Guid s_guidUseOverrideParam = new Guid("84a995c4-a4d6-4312-b36e-3d2487cc080a");

		// Token: 0x04004442 RID: 17474
		private SPContentTypeCollection m_ctcol;

		// Token: 0x04004443 RID: 17475
		private SPEventReceiverDefinitionCollection m_eventReceivers;

		// Token: 0x04004444 RID: 17476
		private bool m_bFetchedEffectivePermMask;

		// Token: 0x04004445 RID: 17477
		private SPBasePermissions m_EffectivePermMask;

		// Token: 0x04004446 RID: 17478
		private bool m_bFetchedInfoForCurrentFolder;

		// Token: 0x04004447 RID: 17479
		private SPBasePermissions m_EffectivePermMaskForCurrentFolder;

		// Token: 0x04004448 RID: 17480
		private int m_CurrentFolderId;

		// Token: 0x04004449 RID: 17481
		private string m_CurrentFolderProgId;

		// Token: 0x0400444A RID: 17482
		private string m_groupName;

		// Token: 0x0400444B RID: 17483
		private bool m_bBadRootFolder;

		// Token: 0x0400444C RID: 17484
		private string m_strEditFormUrl;

		// Token: 0x0400444D RID: 17485
		private string m_encodedListId;

		// Token: 0x0400444E RID: 17486
		private static readonly Guid CreatePublicAppViewKillSwitchId = new Guid("EBD26660-9D03-4B34-AD9C-16BCCDC0289C");

		// Token: 0x0400444F RID: 17487
		private static SPVolatileCache<string, byte[]> s_templateFileDcit = new SPVolatileCache<string, byte[]>();

		// Token: 0x04004450 RID: 17488
		private static Hashtable s_templateTypeInfo;

		// Token: 0x04004451 RID: 17489
		private static Guid s_guidAutoIndexOrderBy2 = new Guid("e0d6ab52-e1ad-4de5-9f2d-2ff0b8abe18c");

		// Token: 0x04004452 RID: 17490
		private static Guid s_guidDNSEntryReduction = new Guid("1228C333-218C-4EAA-A4D9-A12752072829");

		// Token: 0x04004453 RID: 17491
		private static readonly Guid s_guidRemoveStaleAutoIndexes = new Guid("52d8c3a2-6f78-4d49-a52d-7d907d696204");

		// Token: 0x04004454 RID: 17492
		private static Guid WacDocCreatePerfKillSwitch = new Guid("39D2CFD9-30D7-46EF-B2D0-2DA10FC9FEF3");

		// Token: 0x04004455 RID: 17493
		private static Guid CreateDocumentKillSwitch = new Guid("7D3D260C-2441-4E50-97C1-F393EB3EC597");

		// Token: 0x04004456 RID: 17494
		private static Guid WopiCreateNewKillSwitch = new Guid("DB7B05FB-5FFA-4AC9-A018-2551D8D73A53");

		// Token: 0x04004457 RID: 17495
		internal static readonly Guid SPListNextWebOptOut = Guid.Parse("52E14B6F-B1BB-4969-B89B-C4FAA56745EF");

		// Token: 0x04004458 RID: 17496
		internal static readonly Guid SPListNextSiteOptOut = Guid.Parse("E3540C7D-6BEA-403C-A224-1A12EAFEE4C4");

		// Token: 0x04004459 RID: 17497
		private static readonly Guid ClassicVsModern = new Guid("e8eaacc2-89bf-4f85-919d-059ad3f0eb0b");

		// Token: 0x0400445A RID: 17498
		private static readonly Guid AddTagNameToAuditLog = new Guid("8402CE2B-5B21-4620-8ECB-FD3DF59A04D4");

		// Token: 0x02000AE3 RID: 2787
		public interface IRenderList
		{
			// Token: 0x06007804 RID: 30724
			void SetList(SPList list);

			// Token: 0x06007805 RID: 30725
			Stream RenderListDataAsStream(SPRenderListDataParameters parameters, SPRenderListDataOverrideParameters overrideParameters, TextWriter textWriter);
		}

		// Token: 0x02000AE4 RID: 2788
		internal enum ListUsageKind
		{
			// Token: 0x04004466 RID: 17510
			ItemGet,
			// Token: 0x04004467 RID: 17511
			ItemNew,
			// Token: 0x04004468 RID: 17512
			ItemRemove,
			// Token: 0x04004469 RID: 17513
			ItemSet,
			// Token: 0x0400446A RID: 17514
			ItemsGet,
			// Token: 0x0400446B RID: 17515
			ItemsMove
		}
	}
}
