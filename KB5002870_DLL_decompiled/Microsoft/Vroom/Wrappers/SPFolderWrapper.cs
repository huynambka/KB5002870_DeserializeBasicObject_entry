using System;
using System.Collections;
using Microsoft.OneDrive.ServiceLocation;
using Microsoft.OneDrive.ServiceLocation.Attributes;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.Vroom.Helpers;
using Microsoft.Vroom.Models;
using OneDrive.DotNetUtilities.Extensions;

namespace Microsoft.Vroom.Wrappers;

[ServiceImplementation(typeof(ISPFolder))]
internal class SPFolderWrapper : SPWrapperBase<SPFolder>, ISPFolder, ISPFileOrFolder, IHaveETag, IHaveTag, IHaveModifiedDateTime, IAmPreconditioned
{
	private readonly IFeatureHelper featureHelper;

	private readonly ISelma selma;

	public string ETag => Get<string>(null, "ETag");

	public bool Exists => GetExpensive<bool>(null, 1, "Exists");

	public ISPFileCollection Files => GetWrapper<ISPFileCollection, SPFileCollection>((SPFolder folder) => folder.Files, null, "Files");

	public ISPListItem Item => Get(GetListItemOrRoot, "Item");

	public int ItemCount => Get<int>(null, "ItemCount");

	public DateTimeOffset? LastModifiedDateTime => Get((SPFolder folder) => DateTimeExtensions.EnsureKind(folder.TimeLastModified, DateTimeKind.Utc), "LastModifiedDateTime");

	public string Name => Get<string>(null, "Name");

	public ISPFolder ParentFolder => GetWrapperExpensive<ISPFolder, SPFolder>((SPFolder folder) => folder.ParentFolder, null, 1, "ParentFolder");

	public ISPList ParentList
	{
		get
		{
			return GetWrapper<ISPList, SPList>((SPFolder folder) => folder.ParentList, null, "ParentList");
		}
		set
		{
			SetWrapper<ISPList, SPList>(value, null, null, "ParentList");
		}
	}

	public Hashtable Properties => GetExpensive((SPFolder folder) => GetPropertiesWithAutoElevation(featureHelper, folder), 1, "Properties");

	public ISPResourcePath ServerRelativePath => GetWrapper<ISPResourcePath, SPResourcePath>(null, null, "ServerRelativePath");

	public string ServerRelativeUrl => Get<string>(null, "ServerRelativeUrl");

	public SPStorageMetrics StorageMetrics => GetExpensive<SPStorageMetrics>(null, 1, "StorageMetrics");

	public ISPFolderCollection SubFolders => GetWrapper<ISPFolderCollection, SPFolderCollection>((SPFolder folder) => folder.SubFolders, null, "SubFolders");

	public Guid UniqueId => Get<Guid>(null, "UniqueId");

	public string Url => Get<string>(null, "Url");

	public ISPResourcePath WebRelativePath => GetWrapper<ISPResourcePath, SPResourcePath>((SPFolder folder) => folder.Path, null, "WebRelativePath");

	public SPFolderWrapper(SPFolder underlying, IFeatureHelper featureHelper, ISelma selma)
		: base(underlying, selma)
	{
		this.featureHelper = featureHelper;
		this.selma = selma;
	}

	public bool CheckPermissions(SPBasePermissions mask)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return base.Underlying.CheckPermissions(mask);
	}

	public void Delete()
	{
		base.Underlying.Delete();
	}

	public string GetUniqueFileName(string name)
	{
		return base.Underlying.GetUniqueFilename(name, " ", string.Empty);
	}

	public void UpdateFolder(SPFolderUpdateInformation parameters = null)
	{
		if (parameters != null)
		{
			base.Underlying.Update(parameters);
		}
		else
		{
			base.Underlying.Update();
		}
		Update();
	}

	private static Hashtable GetPropertiesWithAutoElevation(IFeatureHelper featureHelper, SPFolder folder)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected O, but got Unknown
		Hashtable properties = null;
		try
		{
			properties = folder.Properties;
		}
		catch (UnauthorizedAccessException)
		{
			CodeToRunElevated val = null;
			SPList parentList = folder.ParentList;
			if (((SPSecurableObject)parentList).DoesUserHavePermissions((SPBasePermissions)1))
			{
				if (val == null)
				{
					val = (CodeToRunElevated)delegate
					{
						//IL_0015: Unknown result type (might be due to invalid IL or missing references)
						//IL_001b: Expected O, but got Unknown
						//IL_0081: Unknown result type (might be due to invalid IL or missing references)
						//IL_0087: Expected O, but got Unknown
						SPSite val2 = new SPSite(parentList.ParentWeb.Site.ID);
						try
						{
							SPWeb val3 = val2.OpenWeb(parentList.ParentWeb.ID);
							try
							{
								SPFolder val4 = null;
								SPFarm local = SPFarm.Local;
								val4 = (SPFolder)((!((SPPersistedObject)(object)local != (SPPersistedObject)null) || !local.ServerDebugFlags.Contains(1043)) ? ((object)new SPFolder(val3, parentList.RootFolderUrl, true, parentList.RootFolderUniqueId)) : ((object)val3.GetFolder(parentList.RootFolderUrl)));
								properties = val4.Properties;
							}
							finally
							{
								((IDisposable)val3)?.Dispose();
							}
						}
						finally
						{
							((IDisposable)val2)?.Dispose();
						}
					};
				}
				SPSecurity.RunWithElevatedPrivileges(val);
			}
		}
		return properties ?? new Hashtable();
	}

	private ISPListItem GetListItemOrRoot(SPFolder folder)
	{
		if (folder.ParentList.RootFolderUniqueId != folder.UniqueId)
		{
			return selma.Get<ISPListItem>((object)new
			{
				underlying = folder.Item
			});
		}
		return new RootFolderListItem(this, featureHelper);
	}
}
