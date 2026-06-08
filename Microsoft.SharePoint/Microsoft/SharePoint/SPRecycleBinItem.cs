using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x020015DF RID: 5599
	[SubsetCallableType]
	[ClientCallableType(Name = "RecycleBinItem", ServerTypeId = "{5ebf462e-9e9a-440c-992b-abbb3916563d}", FactoryType = typeof(SPObjectFactory), ObjectUrlPathPropertyName = "ObjectUrlPath", EntityKeyPropertyNames = "ID", DeleteMethodClientName = "DeleteObject", ObjectIdentityPropertyName = "CanonicalId", SampleUrl = "{apiroot}/web/RecycleBin({recyclebinitemid})")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPRecycleBinItem : IComparable
	{
		// Token: 0x0600E435 RID: 58421 RVA: 0x0059C3DC File Offset: 0x0059A5DC
		internal SPRecycleBinItem(SPRecycleBinItemCollection items, int index)
		{
			this.m_items = items;
			this.m_index = index;
			this.m_properties = items.m_properties;
			this.m_id = new Guid((byte[])this.m_properties[11, this.m_index]);
		}

		// Token: 0x0600E436 RID: 58422 RVA: 0x0059C42C File Offset: 0x0059A62C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		int IComparable.CompareTo(object o)
		{
			SPRecycleBinItem sprecycleBinItem = (SPRecycleBinItem)o;
			int num = 0;
			if (this.ItemType == SPRecycleBinItemType.List || this.ItemType == SPRecycleBinItemType.FolderWithLists)
			{
				num--;
			}
			if (sprecycleBinItem.ItemType == SPRecycleBinItemType.List || sprecycleBinItem.ItemType == SPRecycleBinItemType.FolderWithLists)
			{
				num++;
			}
			if (num != 0)
			{
				return num;
			}
			num = this.DirName.CompareTo(sprecycleBinItem.DirName);
			if (num != 0)
			{
				return num;
			}
			num = this.Title.CompareTo(sprecycleBinItem.Title);
			if (num != 0)
			{
				return num;
			}
			return this.ID.CompareTo(sprecycleBinItem.ID);
		}

		// Token: 0x170045A3 RID: 17827
		// (get) Token: 0x0600E437 RID: 58423 RVA: 0x0059C4B7 File Offset: 0x0059A6B7
		private object[,] Properties
		{
			get
			{
				return this.m_properties;
			}
		}

		// Token: 0x170045A4 RID: 17828
		// (get) Token: 0x0600E438 RID: 58424 RVA: 0x0059C4C0 File Offset: 0x0059A6C0
		public SPWeb Web
		{
			get
			{
				if (this.m_web == null && this.ItemType != SPRecycleBinItemType.Web)
				{
					if (this.m_items.Web != null)
					{
						this.m_web = this.m_items.Web;
					}
					else
					{
						Guid guid = new Guid((byte[])this.Properties[17, this.m_index]);
						if (this.m_items.m_dictWebs.ContainsKey(guid))
						{
							this.m_web = this.m_items.m_dictWebs[guid];
						}
						else
						{
							this.m_web = this.m_items.Site.AllWebs[guid];
							this.m_items.m_dictWebs.Add(guid, this.m_web);
						}
					}
				}
				return this.m_web;
			}
		}

		// Token: 0x170045A5 RID: 17829
		// (get) Token: 0x0600E439 RID: 58425 RVA: 0x0059C589 File Offset: 0x0059A789
		private SPWeb RecycleBinWeb
		{
			get
			{
				return this.m_items.Web;
			}
		}

		// Token: 0x170045A6 RID: 17830
		// (get) Token: 0x0600E43A RID: 58426 RVA: 0x0059C598 File Offset: 0x0059A798
		internal Guid WebId
		{
			get
			{
				if (this.m_web != null)
				{
					return this.m_web.ID;
				}
				if (this.m_items.Web != null)
				{
					return this.m_items.Web.ID;
				}
				return new Guid((byte[])this.Properties[17, this.m_index]);
			}
		}

		// Token: 0x170045A7 RID: 17831
		// (get) Token: 0x0600E43B RID: 58427 RVA: 0x0059C5F4 File Offset: 0x0059A7F4
		private SPSite Site
		{
			get
			{
				if (this.m_items.Site != null)
				{
					return this.m_items.Site;
				}
				return this.m_items.Web.Site;
			}
		}

		// Token: 0x170045A8 RID: 17832
		// (get) Token: 0x0600E43C RID: 58428 RVA: 0x0059C61F File Offset: 0x0059A81F
		private SPWebApplication WebApplication
		{
			get
			{
				return this.Site.WebApplication;
			}
		}

		// Token: 0x170045A9 RID: 17833
		// (get) Token: 0x0600E43D RID: 58429 RVA: 0x0059C62C File Offset: 0x0059A82C
		[ClientCallable(Name = "Id")]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)]
		public Guid ID
		{
			get
			{
				return this.m_id;
			}
		}

		// Token: 0x170045AA RID: 17834
		// (get) Token: 0x0600E43E RID: 58430 RVA: 0x0059C634 File Offset: 0x0059A834
		internal string CanonicalId
		{
			get
			{
				return SPObjectFactory.GetRecycleBinItemCanonicalId(this.m_items, this);
			}
		}

		// Token: 0x170045AB RID: 17835
		// (get) Token: 0x0600E43F RID: 58431 RVA: 0x0059C642 File Offset: 0x0059A842
		internal Uri ObjectUrlPath
		{
			get
			{
				return SPObjectUrlPath.GetUrlPath(this.m_items, this);
			}
		}

		// Token: 0x170045AC RID: 17836
		// (get) Token: 0x0600E440 RID: 58432 RVA: 0x0059C650 File Offset: 0x0059A850
		[ClientCallableConstraint(Type = ClientCallableConstraintType.Custom, FixedId = "a", Value = "It MUST NOT be None")]
		[ClientCallable]
		public SPRecycleBinItemState ItemState
		{
			get
			{
				return (SPRecycleBinItemState)((byte)this.Properties[14, this.m_index]);
			}
		}

		// Token: 0x170045AD RID: 17837
		// (get) Token: 0x0600E441 RID: 58433 RVA: 0x0059C66A File Offset: 0x0059A86A
		[ClientCallable]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.Custom, FixedId = "a", Value = "It MUST NOT be None")]
		public SPRecycleBinItemType ItemType
		{
			get
			{
				return (SPRecycleBinItemType)((byte)this.Properties[12, this.m_index]);
			}
		}

		// Token: 0x170045AE RID: 17838
		// (get) Token: 0x0600E442 RID: 58434 RVA: 0x0059C684 File Offset: 0x0059A884
		internal SPRecycleBinItemType OriginalItemType
		{
			get
			{
				return (SPRecycleBinItemType)((byte)this.Properties[13, this.m_index]);
			}
		}

		// Token: 0x170045AF RID: 17839
		// (get) Token: 0x0600E443 RID: 58435 RVA: 0x0059C69E File Offset: 0x0059A89E
		[ClientCallable]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 255)]
		public string Title
		{
			get
			{
				return (string)this.Properties[0, this.m_index];
			}
		}

		// Token: 0x0600E444 RID: 58436 RVA: 0x0059C6B8 File Offset: 0x0059A8B8
		internal static string GetTitleAlternative(string leafName)
		{
			if (!string.IsNullOrEmpty(leafName))
			{
				int num = 0;
				while (num < leafName.Length && char.IsDigit(leafName, num))
				{
					num++;
				}
				if (num > 0)
				{
					return SPResource.GetString("IdAsTitle", new object[] { leafName.Substring(0, num) });
				}
			}
			return string.Empty;
		}

		// Token: 0x170045B0 RID: 17840
		// (get) Token: 0x0600E445 RID: 58437 RVA: 0x0059C710 File Offset: 0x0059A910
		internal string TitleAlternative
		{
			get
			{
				return SPRecycleBinItem.GetTitleAlternative(this.LeafName);
			}
		}

		// Token: 0x170045B1 RID: 17841
		// (get) Token: 0x0600E446 RID: 58438 RVA: 0x0059C71D File Offset: 0x0059A91D
		[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 256)]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.RelativeUrl)]
		[ClientCallable]
		public string DirName
		{
			get
			{
				return (string)this.Properties[1, this.m_index];
			}
		}

		// Token: 0x170045B2 RID: 17842
		// (get) Token: 0x0600E447 RID: 58439 RVA: 0x0059C736 File Offset: 0x0059A936
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		[ClientCallable(IsBeta = true)]
		public SPResourcePath DirNamePath
		{
			get
			{
				return SPResourcePath.FromDecodedUrl((string)this.Properties[1, this.m_index]);
			}
		}

		// Token: 0x170045B3 RID: 17843
		// (get) Token: 0x0600E448 RID: 58440 RVA: 0x0059C754 File Offset: 0x0059A954
		[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 260)]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		[ClientCallableConstraint(FixedId = "illegalchars", Type = ClientCallableConstraintType.Custom, Value = "It MUST NOT contain the following characters: ([\"#%\\*:<>?\\\\|\\x7F]). ")]
		[ClientCallable]
		public string LeafName
		{
			get
			{
				return (string)this.Properties[2, this.m_index];
			}
		}

		// Token: 0x170045B4 RID: 17844
		// (get) Token: 0x0600E449 RID: 58441 RVA: 0x0059C76D File Offset: 0x0059A96D
		[ClientCallable(IsBeta = true)]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		[ClientCallableConstraint(FixedId = "illegalchars", Type = ClientCallableConstraintType.Custom, Value = "It MUST NOT contain the following characters: ([\"#%\\*:<>?\\\\|\\x7F]). ")]
		public SPResourcePath LeafNamePath
		{
			get
			{
				return SPResourcePath.FromDecodedUrl((string)this.Properties[2, this.m_index]);
			}
		}

		// Token: 0x170045B5 RID: 17845
		// (get) Token: 0x0600E44A RID: 58442 RVA: 0x0059C78C File Offset: 0x0059A98C
		[ClientCallable]
		public SPUser Author
		{
			get
			{
				int authorId = this.AuthorId;
				if (authorId == -1)
				{
					return null;
				}
				if (this.Web != null)
				{
					return this.Web.SiteUsers.GetByID(authorId);
				}
				if (this.Site != null && this.Site.RootWeb != null)
				{
					return this.Site.RootWeb.SiteUsers.GetByID(authorId);
				}
				return null;
			}
		}

		// Token: 0x170045B6 RID: 17846
		// (get) Token: 0x0600E44B RID: 58443 RVA: 0x0059C7F0 File Offset: 0x0059A9F0
		public int AuthorId
		{
			get
			{
				object obj = this.Properties[3, this.m_index];
				if (obj == null)
				{
					return -1;
				}
				return (int)obj;
			}
		}

		// Token: 0x170045B7 RID: 17847
		// (get) Token: 0x0600E44C RID: 58444 RVA: 0x0059C81B File Offset: 0x0059AA1B
		[ClientCallable]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		public string AuthorName
		{
			get
			{
				return (string)this.Properties[4, this.m_index];
			}
		}

		// Token: 0x170045B8 RID: 17848
		// (get) Token: 0x0600E44D RID: 58445 RVA: 0x0059C834 File Offset: 0x0059AA34
		[ClientCallable]
		public string AuthorEmail
		{
			get
			{
				return (string)this.Properties[5, this.m_index];
			}
		}

		// Token: 0x170045B9 RID: 17849
		// (get) Token: 0x0600E44E RID: 58446 RVA: 0x0059C850 File Offset: 0x0059AA50
		[ClientCallable]
		public SPUser DeletedBy
		{
			get
			{
				int num = (int)this.Properties[8, this.m_index];
				if (this.Web != null)
				{
					return this.Web.SiteUsers.GetByID(num);
				}
				if (this.Site != null && this.Site.RootWeb != null)
				{
					return this.Site.RootWeb.SiteUsers.GetByID(num);
				}
				return null;
			}
		}

		// Token: 0x170045BA RID: 17850
		// (get) Token: 0x0600E44F RID: 58447 RVA: 0x0059C8BC File Offset: 0x0059AABC
		public int DeletedById
		{
			get
			{
				return (int)this.Properties[8, this.m_index];
			}
		}

		// Token: 0x170045BB RID: 17851
		// (get) Token: 0x0600E450 RID: 58448 RVA: 0x0059C8D5 File Offset: 0x0059AAD5
		[ClientCallable]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		public string DeletedByName
		{
			get
			{
				return (string)this.Properties[9, this.m_index];
			}
		}

		// Token: 0x170045BC RID: 17852
		// (get) Token: 0x0600E451 RID: 58449 RVA: 0x0059C8EF File Offset: 0x0059AAEF
		[ClientCallable]
		public string DeletedByEmail
		{
			get
			{
				return (string)this.Properties[10, this.m_index];
			}
		}

		// Token: 0x170045BD RID: 17853
		// (get) Token: 0x0600E452 RID: 58450 RVA: 0x0059C909 File Offset: 0x0059AB09
		[ClientCallable]
		internal string DeletedDateLocalFormatted
		{
			get
			{
				if (SPContext.Current == null)
				{
					return string.Empty;
				}
				return SPUtility.FormatDate(SPContext.Current.Web, this.DeletedDate, SPDateFormat.DateTime);
			}
		}

		// Token: 0x170045BE RID: 17854
		// (get) Token: 0x0600E453 RID: 58451 RVA: 0x0059C92E File Offset: 0x0059AB2E
		[ClientCallable]
		public DateTime DeletedDate
		{
			get
			{
				return DateTime.SpecifyKind(SPUtility.CreateDateTimeFromSqlString((string)this.Properties[6, this.m_index]), DateTimeKind.Utc);
			}
		}

		// Token: 0x170045BF RID: 17855
		// (get) Token: 0x0600E454 RID: 58452 RVA: 0x0059C952 File Offset: 0x0059AB52
		[ClientCallable]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.MinValue, Value = 0)]
		public long Size
		{
			get
			{
				return (long)this.Properties[7, this.m_index];
			}
		}

		// Token: 0x170045C0 RID: 17856
		// (get) Token: 0x0600E455 RID: 58453 RVA: 0x0059C96B File Offset: 0x0059AB6B
		public string ProgId
		{
			get
			{
				return (string)this.Properties[16, this.m_index];
			}
		}

		// Token: 0x0600E456 RID: 58454 RVA: 0x0059C985 File Offset: 0x0059AB85
		[ClientCallableMethod(Name = "MoveToSecondStage")]
		internal void MoveToSecondStage_Client()
		{
			if (this.WebApplication.SecondStageRecycleBinQuota == 0)
			{
				this.Delete();
				return;
			}
			this.MoveToSecondStage();
		}

		// Token: 0x0600E457 RID: 58455 RVA: 0x0059C9A4 File Offset: 0x0059ABA4
		public void MoveToSecondStage()
		{
			if (this.ItemState != SPRecycleBinItemState.FirstStageRecycleBin)
			{
				throw new InvalidOperationException();
			}
			if (this.WebApplication.SecondStageRecycleBinQuota == 0)
			{
				throw new InvalidOperationException();
			}
			if (SPUtility.ShouldSecurityTrimRecycleBin(this.RecycleBinWeb) && this.DeletedById != this.RecycleBinWeb.CurrentUser.ID)
			{
				Guid[] array = new Guid[] { this.ID };
				if (!SPRecycleBinUtility.MoveToSecondStage(this.Site, this.RecycleBinWeb, array, false, false))
				{
					throw new InvalidOperationException();
				}
			}
			else if (!SPRecycleBinUtility.MoveToSecondStage(this.Site, this.RecycleBinWeb, this.ID))
			{
				throw new InvalidOperationException();
			}
			this.m_items.SetAsDirty();
		}

		// Token: 0x0600E458 RID: 58456 RVA: 0x0059CA5C File Offset: 0x0059AC5C
		[ClientCallableMethod(Name = "DeleteObject", RemoveThisObjectFromParentCollection = true)]
		public void Delete()
		{
			int num;
			if (SPUtility.ShouldSecurityTrimRecycleBin(this.RecycleBinWeb) && this.DeletedById != this.RecycleBinWeb.CurrentUser.ID)
			{
				Guid[] array = new Guid[] { this.ID };
				if (SPRecycleBinUtility.CanManageRecycleBinItemByIds(this.RecycleBinWeb, array)[this.ID])
				{
					num = SPRecycleBinUtility.DeleteSingle(this.Site, this.RecycleBinWeb, this.ID, false);
				}
				else
				{
					num = 1168;
				}
			}
			else
			{
				num = SPRecycleBinUtility.Delete(this.Site, this.RecycleBinWeb, this.ID);
			}
			if ((-2147024896 | num) == -2147024860)
			{
				throw new SPQueryThrottledException();
			}
			if (num != 0)
			{
				throw new InvalidOperationException();
			}
			this.m_items.SetAsDirty();
			this.DeleteApp();
		}

		// Token: 0x0600E459 RID: 58457 RVA: 0x0059CB2B File Offset: 0x0059AD2B
		internal void DeleteApp()
		{
			this.DeleteApp(null);
		}

		// Token: 0x0600E45A RID: 58458 RVA: 0x0059CB34 File Offset: 0x0059AD34
		internal void DeleteApp(SPWeb scopedWeb)
		{
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("RecycleBinDeleteApp", TaggingUtilities.ReserveTag(19019013U), TaggingUtilities.ReserveTag(19019014U), TaggingUtilities.ReserveTag(19019015U), SPLogType.Diagnostic, null))
			{
				if (this.ItemType == SPRecycleBinItemType.App)
				{
					if (this.Site != null && this.m_items != null)
					{
						ULS.SendTraceTag(18212771U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Attempting a recycle bin app delete operation. Type: {0} ID: {1} BinType: {2} SiteId: {3}", new object[]
						{
							this.ItemType.ToString(),
							this.ID.ToString("B"),
							this.m_items.BinType.ToString(),
							this.Site.ID.ToString("B")
						});
					}
					SPWeb spweb = ((scopedWeb != null) ? scopedWeb : this.Web);
					Guid guid = Guid.Parse(this.LeafName);
					if (spweb.CurrentUser.UserToken.IsSystemAccount)
					{
						SPAppInstance spappInstance;
						if (SPAppCatalog.TryGetAppInstance(this.Site, guid, out spappInstance))
						{
							SPApp.SuperuserUninstall(spappInstance, this.Site.ID, this.Site.SqlSession, this.Site.ContentDatabaseId);
						}
					}
					else
					{
						SPAppInstance appInstance = SPAppCatalog.GetAppInstance(spweb, guid);
						if (appInstance != null)
						{
							this.EnsureAppInstanceCanBeDeleted(appInstance, spweb, spreliabilityMonitor);
							appInstance.Uninstall();
							spreliabilityMonitor.Success(null);
						}
					}
				}
				else
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19019016U), "Item is not an app", null);
				}
			}
		}

		// Token: 0x0600E45B RID: 58459 RVA: 0x0059CCDC File Offset: 0x0059AEDC
		private void EnsureAppInstanceCanBeDeleted(SPAppInstance instance, SPWeb web, SPReliabilityMonitor monitor)
		{
			if (this.IsAppInstalledInWeb(instance.ProductId, web))
			{
				monitor.ExpectedFailure(TaggingUtilities.ReserveTag(19019017U), "Can't delete the app because there is an instance installed", new Dictionary<string, object> { { "ProductId", instance.ProductId } });
				SPUserEngagement.WriteLog("CannotDeleteAppFromRecycleBinBecauseAppIsInstalled", new Dictionary<string, object> { { "ProductId", instance.ProductId } });
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "CannotDeleteAppBecauseItIsInstalled", new object[] { instance.Title }));
			}
		}

		// Token: 0x0600E45C RID: 58460 RVA: 0x0059CD82 File Offset: 0x0059AF82
		private bool IsAppInstalledInWeb(Guid productId, SPWeb web)
		{
			return (from instance in web.GetAppInstancesByProductId(productId)
				where instance.Status == SPAppInstanceStatus.Installed
				select instance).FirstOrDefault<SPAppInstance>() != null;
		}

		// Token: 0x0600E45D RID: 58461 RVA: 0x0059CDB8 File Offset: 0x0059AFB8
		[ClientCallableExceptionConstraint(FixedId = "3", ErrorCode = -2130575168, Condition = "1)Duplicate values for the file were found for the columns in the list \n2)Duplicate values for the folder were found for the columns in the list \n3)Duplicate values for the listitem were found for the columns in the list \n4)The restore of one of the Recycle Bin items in the batch failed because of above.", ErrorType = typeof(SPException))]
		[ClientCallableExceptionConstraint(FixedId = "4", ErrorCode = -2147024816, Condition = "A file or folder with the same name already exists", ErrorType = typeof(SPException))]
		[ClientCallableMethod(RemoveThisObjectFromParentCollection = true)]
		[ClientCallableExceptionConstraint(FixedId = "2", ErrorCode = -2147024713, Condition = "A List with the same name already exists", ErrorType = typeof(SPException))]
		public void Restore()
		{
			SQM.DpIncrementOne(SQMDP.DATAID_RECYCLERESTORES);
			if (this.Site != null && this.m_items != null)
			{
				ULS.SendTraceTag(18212800U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Attempting a recycle bin restore operation. Type: {0} ID: {1} BinType: {2} SiteId: {3}", new object[]
				{
					this.ItemType.ToString(),
					this.ID.ToString("B"),
					this.m_items.BinType.ToString(),
					this.Site.ID.ToString("B")
				});
			}
			SP2DSafeArrayWriter sp2DSafeArrayWriter = new SP2DSafeArrayWriter();
			try
			{
				if (this.ItemType == SPRecycleBinItemType.App)
				{
					Guid guid = Guid.Parse(this.LeafName);
					SPAppInstance appInstance = SPAppCatalog.GetAppInstance(this.Web, guid);
					if (appInstance != null)
					{
						appInstance.Restore();
					}
				}
				else if (this.m_items.BinType == SPRecycleBinType.SiteRecycleBin)
				{
					this.m_items.Site.Request.RestoreAdminRecycleBinItem(this.m_items.Site.Url, this.ID, sp2DSafeArrayWriter);
				}
				else if (SPUtility.ShouldSecurityTrimRecycleBin(this.RecycleBinWeb) && this.DeletedById != this.RecycleBinWeb.CurrentUser.ID)
				{
					Guid[] array = new Guid[] { this.ID };
					this.m_items.Restore(array, true, false, false);
				}
				else
				{
					this.Web.Request.RestoreRecycleBinItem(this.Web.Url, this.ID, sp2DSafeArrayWriter, true);
				}
				if (this.ItemType == SPRecycleBinItemType.Web)
				{
					ULS.SendTraceTag(1975831U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Restored web at url {0}. Checking if parent site collection {1} needs upgrade", new object[]
					{
						this.DirName + "/" + this.LeafName,
						this.Site.Url
					});
					if (this.Site.NeedsUpgradeByType(false, true))
					{
						ULS.SendTraceTag(1975832U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Site collection {0} needs upgrade. Running B2B upgrade on it.", new object[] { this.Site.Url });
						this.Site.RunUpgradeSiteSession(false, false, false);
					}
				}
			}
			catch (SPQueryThrottledException)
			{
				throw;
			}
			catch (SPException ex)
			{
				SPRecycleBinRestoreErrorData errorData = SPRecycleBinRestoreErrorData.GetErrorData(ex, this, sp2DSafeArrayWriter);
				SPRecycleBinUtility.ThrowAppropriateRestoreException(errorData);
				throw;
			}
			this.m_items.SetAsDirty();
		}

		// Token: 0x170045C1 RID: 17857
		// (get) Token: 0x0600E45E RID: 58462 RVA: 0x0059D054 File Offset: 0x0059B254
		public string ImageUrl
		{
			get
			{
				if (this.m_imageUrl == null)
				{
					if (this.ItemType == SPRecycleBinItemType.File || this.ItemType == SPRecycleBinItemType.FileVersion || this.ItemType == SPRecycleBinItemType.Attachment)
					{
						this.m_imageUrl = "/" + SPUtility.ContextLayoutsFolder + "/images/" + SPUtility.MapToIcon(this.Web, this.LeafName, (this.ProgId != null) ? this.ProgId : string.Empty);
					}
					else if (this.ItemType == SPRecycleBinItemType.Folder || this.ItemType == SPRecycleBinItemType.FolderWithLists)
					{
						this.m_imageUrl = "/" + SPUtility.ContextLayoutsFolder + "/images/folder.gif";
					}
					else if (this.ItemType == SPRecycleBinItemType.CascadeParent)
					{
						this.m_imageUrl = "/" + SPUtility.ContextLayoutsFolder + "/images/cascadedeleteparent.gif";
					}
					else if (this.ItemType == SPRecycleBinItemType.Web)
					{
						this.m_imageUrl = "/" + SPUtility.ContextLayoutsFolder + "/images/SharePointFoundation16.png";
					}
					else
					{
						this.m_imageUrl = (string)this.Properties[15, this.m_index];
					}
				}
				return this.m_imageUrl;
			}
		}

		// Token: 0x04008FC9 RID: 36809
		private readonly SPRecycleBinItemCollection m_items;

		// Token: 0x04008FCA RID: 36810
		private readonly object[,] m_properties;

		// Token: 0x04008FCB RID: 36811
		private readonly int m_index;

		// Token: 0x04008FCC RID: 36812
		private readonly Guid m_id;

		// Token: 0x04008FCD RID: 36813
		private SPWeb m_web;

		// Token: 0x04008FCE RID: 36814
		private string m_imageUrl;
	}
}
