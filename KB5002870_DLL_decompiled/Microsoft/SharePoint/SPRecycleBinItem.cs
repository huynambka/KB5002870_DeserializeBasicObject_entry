using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "RecycleBinItem", ServerTypeId = "{5ebf462e-9e9a-440c-992b-abbb3916563d}", FactoryType = typeof(SPObjectFactory), ObjectUrlPathPropertyName = "ObjectUrlPath", EntityKeyPropertyNames = "ID", DeleteMethodClientName = "DeleteObject", ObjectIdentityPropertyName = "CanonicalId", SampleUrl = "{apiroot}/web/RecycleBin({recyclebinitemid})")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public sealed class SPRecycleBinItem : IComparable
{
	private readonly SPRecycleBinItemCollection m_items;

	private readonly object[,] m_properties;

	private readonly int m_index;

	private readonly Guid m_id;

	private SPWeb m_web;

	private string m_imageUrl;

	private object[,] Properties => m_properties;

	public SPWeb Web
	{
		get
		{
			if (m_web == null && ItemType != SPRecycleBinItemType.Web)
			{
				if (m_items.Web != null)
				{
					m_web = m_items.Web;
				}
				else
				{
					Guid guid = new Guid((byte[])Properties[17, m_index]);
					if (m_items.m_dictWebs.ContainsKey(guid))
					{
						m_web = m_items.m_dictWebs[guid];
					}
					else
					{
						m_web = m_items.Site.AllWebs[guid];
						m_items.m_dictWebs.Add(guid, m_web);
					}
				}
			}
			return m_web;
		}
	}

	private SPWeb RecycleBinWeb => m_items.Web;

	internal Guid WebId
	{
		get
		{
			if (m_web != null)
			{
				return m_web.ID;
			}
			if (m_items.Web != null)
			{
				return m_items.Web.ID;
			}
			return new Guid((byte[])Properties[17, m_index]);
		}
	}

	private SPSite Site
	{
		get
		{
			if (m_items.Site != null)
			{
				return m_items.Site;
			}
			return m_items.Web.Site;
		}
	}

	private SPWebApplication WebApplication => Site.WebApplication;

	[ClientCallable(Name = "Id")]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)]
	public Guid ID => m_id;

	internal string CanonicalId => SPObjectFactory.GetRecycleBinItemCanonicalId(m_items, this);

	internal Uri ObjectUrlPath => SPObjectUrlPath.GetUrlPath(m_items, this);

	[ClientCallableConstraint(Type = ClientCallableConstraintType.Custom, FixedId = "a", Value = "It MUST NOT be None")]
	[ClientCallable]
	public SPRecycleBinItemState ItemState => (SPRecycleBinItemState)(byte)Properties[14, m_index];

	[ClientCallableConstraint(Type = ClientCallableConstraintType.Custom, FixedId = "a", Value = "It MUST NOT be None")]
	[ClientCallable]
	public SPRecycleBinItemType ItemType => (SPRecycleBinItemType)(byte)Properties[12, m_index];

	internal SPRecycleBinItemType OriginalItemType => (SPRecycleBinItemType)(byte)Properties[13, m_index];

	[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 255)]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallable]
	public string Title => (string)Properties[0, m_index];

	internal string TitleAlternative => GetTitleAlternative(LeafName);

	[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 256)]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.RelativeUrl)]
	[ClientCallable]
	public string DirName => (string)Properties[1, m_index];

	[ClientCallable(IsBeta = true)]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	public SPResourcePath DirNamePath => SPResourcePath.FromDecodedUrl((string)Properties[1, m_index]);

	[ClientCallableConstraint(FixedId = "illegalchars", Type = ClientCallableConstraintType.Custom, Value = "It MUST NOT contain the following characters: ([\"#%\\*:<>?\\\\|\\x7F]). ")]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 260)]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallable]
	public string LeafName => (string)Properties[2, m_index];

	[ClientCallable(IsBeta = true)]
	[ClientCallableConstraint(FixedId = "illegalchars", Type = ClientCallableConstraintType.Custom, Value = "It MUST NOT contain the following characters: ([\"#%\\*:<>?\\\\|\\x7F]). ")]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	public SPResourcePath LeafNamePath => SPResourcePath.FromDecodedUrl((string)Properties[2, m_index]);

	[ClientCallable]
	public SPUser Author
	{
		get
		{
			int authorId = AuthorId;
			if (authorId == -1)
			{
				return null;
			}
			if (Web != null)
			{
				return Web.SiteUsers.GetByID(authorId);
			}
			if (Site != null && Site.RootWeb != null)
			{
				return Site.RootWeb.SiteUsers.GetByID(authorId);
			}
			return null;
		}
	}

	public int AuthorId
	{
		get
		{
			object obj = Properties[3, m_index];
			if (obj == null)
			{
				return -1;
			}
			return (int)obj;
		}
	}

	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallable]
	public string AuthorName => (string)Properties[4, m_index];

	[ClientCallable]
	public string AuthorEmail => (string)Properties[5, m_index];

	[ClientCallable]
	public SPUser DeletedBy
	{
		get
		{
			int id = (int)Properties[8, m_index];
			if (Web != null)
			{
				return Web.SiteUsers.GetByID(id);
			}
			if (Site != null && Site.RootWeb != null)
			{
				return Site.RootWeb.SiteUsers.GetByID(id);
			}
			return null;
		}
	}

	public int DeletedById => (int)Properties[8, m_index];

	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallable]
	public string DeletedByName => (string)Properties[9, m_index];

	[ClientCallable]
	public string DeletedByEmail => (string)Properties[10, m_index];

	[ClientCallable]
	internal string DeletedDateLocalFormatted
	{
		get
		{
			if (SPContext.Current == null)
			{
				return string.Empty;
			}
			return SPUtility.FormatDate(SPContext.Current.Web, DeletedDate, SPDateFormat.DateTime);
		}
	}

	[ClientCallable]
	public DateTime DeletedDate => DateTime.SpecifyKind(SPUtility.CreateDateTimeFromSqlString((string)Properties[6, m_index]), DateTimeKind.Utc);

	[ClientCallableConstraint(Type = ClientCallableConstraintType.MinValue, Value = 0)]
	[ClientCallable]
	public long Size => (long)Properties[7, m_index];

	public string ProgId => (string)Properties[16, m_index];

	public string ImageUrl
	{
		get
		{
			if (m_imageUrl == null)
			{
				if (ItemType == SPRecycleBinItemType.File || ItemType == SPRecycleBinItemType.FileVersion || ItemType == SPRecycleBinItemType.Attachment)
				{
					m_imageUrl = "/" + SPUtility.ContextLayoutsFolder + "/images/" + SPUtility.MapToIcon(Web, LeafName, (ProgId != null) ? ProgId : string.Empty);
				}
				else if (ItemType == SPRecycleBinItemType.Folder || ItemType == SPRecycleBinItemType.FolderWithLists)
				{
					m_imageUrl = "/" + SPUtility.ContextLayoutsFolder + "/images/folder.gif";
				}
				else if (ItemType == SPRecycleBinItemType.CascadeParent)
				{
					m_imageUrl = "/" + SPUtility.ContextLayoutsFolder + "/images/cascadedeleteparent.gif";
				}
				else if (ItemType == SPRecycleBinItemType.Web)
				{
					m_imageUrl = "/" + SPUtility.ContextLayoutsFolder + "/images/SharePointFoundation16.png";
				}
				else
				{
					m_imageUrl = (string)Properties[15, m_index];
				}
			}
			return m_imageUrl;
		}
	}

	internal SPRecycleBinItem(SPRecycleBinItemCollection items, int index)
	{
		m_items = items;
		m_index = index;
		m_properties = items.m_properties;
		m_id = new Guid((byte[])m_properties[11, m_index]);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	int IComparable.CompareTo(object o)
	{
		SPRecycleBinItem sPRecycleBinItem = (SPRecycleBinItem)o;
		int num = 0;
		if (ItemType == SPRecycleBinItemType.List || ItemType == SPRecycleBinItemType.FolderWithLists)
		{
			num--;
		}
		if (sPRecycleBinItem.ItemType == SPRecycleBinItemType.List || sPRecycleBinItem.ItemType == SPRecycleBinItemType.FolderWithLists)
		{
			num++;
		}
		if (num != 0)
		{
			return num;
		}
		num = DirName.CompareTo(sPRecycleBinItem.DirName);
		if (num != 0)
		{
			return num;
		}
		num = Title.CompareTo(sPRecycleBinItem.Title);
		if (num != 0)
		{
			return num;
		}
		return ID.CompareTo(sPRecycleBinItem.ID);
	}

	internal static string GetTitleAlternative(string leafName)
	{
		if (!string.IsNullOrEmpty(leafName))
		{
			int i;
			for (i = 0; i < leafName.Length && char.IsDigit(leafName, i); i++)
			{
			}
			if (i > 0)
			{
				return SPResource.GetString("IdAsTitle", leafName.Substring(0, i));
			}
		}
		return string.Empty;
	}

	[ClientCallableMethod(Name = "MoveToSecondStage")]
	internal void MoveToSecondStage_Client()
	{
		if (WebApplication.SecondStageRecycleBinQuota == 0)
		{
			Delete();
		}
		else
		{
			MoveToSecondStage();
		}
	}

	public void MoveToSecondStage()
	{
		if (ItemState != SPRecycleBinItemState.FirstStageRecycleBin)
		{
			throw new InvalidOperationException();
		}
		if (WebApplication.SecondStageRecycleBinQuota == 0)
		{
			throw new InvalidOperationException();
		}
		if (SPUtility.ShouldSecurityTrimRecycleBin(RecycleBinWeb) && DeletedById != RecycleBinWeb.CurrentUser.ID)
		{
			Guid[] ids = new Guid[1] { ID };
			if (!SPRecycleBinUtility.MoveToSecondStage(Site, RecycleBinWeb, ids, skipSecurityCheck: false, showOnlyMyItems: false))
			{
				throw new InvalidOperationException();
			}
		}
		else if (!SPRecycleBinUtility.MoveToSecondStage(Site, RecycleBinWeb, ID))
		{
			throw new InvalidOperationException();
		}
		m_items.SetAsDirty();
	}

	[ClientCallableMethod(Name = "DeleteObject", RemoveThisObjectFromParentCollection = true)]
	public void Delete()
	{
		int num;
		if (SPUtility.ShouldSecurityTrimRecycleBin(RecycleBinWeb) && DeletedById != RecycleBinWeb.CurrentUser.ID)
		{
			Guid[] ids = new Guid[1] { ID };
			num = ((!SPRecycleBinUtility.CanManageRecycleBinItemByIds(RecycleBinWeb, ids)[ID]) ? 1168 : SPRecycleBinUtility.DeleteSingle(Site, RecycleBinWeb, ID, showOnlyMyItems: false));
		}
		else
		{
			num = SPRecycleBinUtility.Delete(Site, RecycleBinWeb, ID);
		}
		if ((-2147024896 | num) == -2147024860)
		{
			throw new SPQueryThrottledException();
		}
		if (num != 0)
		{
			throw new InvalidOperationException();
		}
		m_items.SetAsDirty();
		DeleteApp();
	}

	internal void DeleteApp()
	{
		DeleteApp(null);
	}

	internal void DeleteApp(SPWeb scopedWeb)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("RecycleBinDeleteApp", TaggingUtilities.ReserveTag(19019013u), TaggingUtilities.ReserveTag(19019014u), TaggingUtilities.ReserveTag(19019015u), SPLogType.Diagnostic);
		if (ItemType == SPRecycleBinItemType.App)
		{
			if (Site != null && m_items != null)
			{
				ULS.SendTraceTag(18212771u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Attempting a recycle bin app delete operation. Type: {0} ID: {1} BinType: {2} SiteId: {3}", ItemType.ToString(), ID.ToString("B"), m_items.BinType.ToString(), Site.ID.ToString("B"));
			}
			SPWeb sPWeb = ((scopedWeb != null) ? scopedWeb : Web);
			Guid appInstanceId = Guid.Parse(LeafName);
			if (sPWeb.CurrentUser.UserToken.IsSystemAccount)
			{
				if (SPAppCatalog.TryGetAppInstance(Site, appInstanceId, out var instance))
				{
					SPApp.SuperuserUninstall(instance, Site.ID, Site.SqlSession, Site.ContentDatabaseId);
				}
				return;
			}
			SPAppInstance appInstance = SPAppCatalog.GetAppInstance(sPWeb, appInstanceId);
			if (appInstance != null)
			{
				EnsureAppInstanceCanBeDeleted(appInstance, sPWeb, sPReliabilityMonitor);
				appInstance.Uninstall();
				sPReliabilityMonitor.Success();
			}
		}
		else
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19019016u), "Item is not an app");
		}
	}

	private void EnsureAppInstanceCanBeDeleted(SPAppInstance instance, SPWeb web, SPReliabilityMonitor monitor)
	{
		if (IsAppInstalledInWeb(instance.ProductId, web))
		{
			monitor.ExpectedFailure(TaggingUtilities.ReserveTag(19019017u), "Can't delete the app because there is an instance installed", new Dictionary<string, object> { { "ProductId", instance.ProductId } });
			SPUserEngagement.WriteLog("CannotDeleteAppFromRecycleBinBecauseAppIsInstalled", new Dictionary<string, object> { { "ProductId", instance.ProductId } });
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "CannotDeleteAppBecauseItIsInstalled", instance.Title));
		}
	}

	private bool IsAppInstalledInWeb(Guid productId, SPWeb web)
	{
		return (from instance in web.GetAppInstancesByProductId(productId)
			where instance.Status == SPAppInstanceStatus.Installed
			select instance).FirstOrDefault() != null;
	}

	[ClientCallableExceptionConstraint(FixedId = "2", ErrorCode = -2147024713, Condition = "A List with the same name already exists", ErrorType = typeof(SPException))]
	[ClientCallableExceptionConstraint(FixedId = "3", ErrorCode = -2130575168, Condition = "1)Duplicate values for the file were found for the columns in the list \n2)Duplicate values for the folder were found for the columns in the list \n3)Duplicate values for the listitem were found for the columns in the list \n4)The restore of one of the Recycle Bin items in the batch failed because of above.", ErrorType = typeof(SPException))]
	[ClientCallableExceptionConstraint(FixedId = "4", ErrorCode = -2147024816, Condition = "A file or folder with the same name already exists", ErrorType = typeof(SPException))]
	[ClientCallableMethod(RemoveThisObjectFromParentCollection = true)]
	public void Restore()
	{
		SQM.DpIncrementOne(SQMDP.DATAID_RECYCLERESTORES);
		if (Site != null && m_items != null)
		{
			ULS.SendTraceTag(18212800u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Attempting a recycle bin restore operation. Type: {0} ID: {1} BinType: {2} SiteId: {3}", ItemType.ToString(), ID.ToString("B"), m_items.BinType.ToString(), Site.ID.ToString("B"));
		}
		SP2DSafeArrayWriter sP2DSafeArrayWriter = new SP2DSafeArrayWriter();
		try
		{
			if (ItemType == SPRecycleBinItemType.App)
			{
				Guid appInstanceId = Guid.Parse(LeafName);
				SPAppCatalog.GetAppInstance(Web, appInstanceId)?.Restore();
			}
			else if (m_items.BinType == SPRecycleBinType.SiteRecycleBin)
			{
				m_items.Site.Request.RestoreAdminRecycleBinItem(m_items.Site.Url, ID, (ISP2DSafeArrayWriter)(object)sP2DSafeArrayWriter);
			}
			else if (SPUtility.ShouldSecurityTrimRecycleBin(RecycleBinWeb) && DeletedById != RecycleBinWeb.CurrentUser.ID)
			{
				Guid[] ids = new Guid[1] { ID };
				m_items.Restore(ids, bIgnoreExistingItems: true, bRenameExistingItems: false, skipSecurityCheck: false);
			}
			else
			{
				Web.Request.RestoreRecycleBinItem(Web.Url, ID, (ISP2DSafeArrayWriter)(object)sP2DSafeArrayWriter, bShowOnlyMyItems: true);
			}
			if (ItemType == SPRecycleBinItemType.Web)
			{
				ULS.SendTraceTag(1975831u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Restored web at url {0}. Checking if parent site collection {1} needs upgrade", DirName + "/" + LeafName, Site.Url);
				if (Site.NeedsUpgradeByType(versionUpgrade: false, recursive: true))
				{
					ULS.SendTraceTag(1975832u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Site collection {0} needs upgrade. Running B2B upgrade on it.", Site.Url);
					Site.RunUpgradeSiteSession(versionUpgrade: false, queueOnly: false, sendEmail: false);
				}
			}
		}
		catch (SPQueryThrottledException)
		{
			throw;
		}
		catch (SPException ex2)
		{
			SPRecycleBinRestoreErrorData errorData = SPRecycleBinRestoreErrorData.GetErrorData(ex2, this, sP2DSafeArrayWriter);
			SPRecycleBinUtility.ThrowAppropriateRestoreException(errorData);
			throw;
		}
		m_items.SetAsDirty();
	}
}
