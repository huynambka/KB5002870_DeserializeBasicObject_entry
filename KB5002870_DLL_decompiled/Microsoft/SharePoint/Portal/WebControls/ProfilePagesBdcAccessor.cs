using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.Administration;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class ProfilePagesBdcAccessor
{
	private const int MaxTypeDescriptorNestingLevel = 20;

	internal const string TaskpaneActionPropertyName = "IsTaskpaneAction";

	internal const string ProfileHostUrlId = "Profile_HostURL";

	internal const string CurrentVersion = "16";

	internal const string VersionPropertyName = "Office Version";

	internal const string ProfilePageActionName = "View Profile";

	internal const string ProfilePageActionNameO12 = "View Profile (SharePoint 2007)";

	private Entity entity;

	private AdministrationMetadataCatalog adminMetadataCatalog;

	private MethodInstance finder;

	private List<Association> associations;

	public MethodInstance Finder
	{
		get
		{
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Invalid comparison between Unknown and I4
			if (finder == null)
			{
				foreach (MethodInstance methodInstance in Entity.MethodInstances)
				{
					if ((int)methodInstance.MethodInstanceType == 2 && methodInstance.IsDefault)
					{
						finder = methodInstance;
						break;
					}
				}
			}
			return finder;
		}
	}

	public Entity Entity => entity;

	public AdministrationMetadataCatalog AdminMetadataCatalog => adminMetadataCatalog;

	public List<Association> Associations
	{
		get
		{
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			if (associations == null)
			{
				associations = new List<Association>();
				foreach (Association item in Entity.AssociationsWithEntityAsSource)
				{
					if (((object)((MethodInstance)item).MethodInstanceType).Equals((object)(MethodInstanceType)13) && !IsMultiSourceAssociation(item))
					{
						associations.Add(item);
					}
				}
			}
			return associations;
		}
	}

	public Action DefaultAction => Entity.DefaultAction;

	public string SystemInstanceName
	{
		get
		{
			string result = null;
			LobSystem lobSystem = entity.LobSystem;
			using (IEnumerator<LobSystemInstance> enumerator = lobSystem.LobSystemInstances.GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					LobSystemInstance current = enumerator.Current;
					result = ((MetadataObject)current).Name;
				}
			}
			return result;
		}
	}

	internal ProfilePagesBdcAccessor(string entityNamespace, string entityName, AdministrationMetadataCatalog adminMetadataCatalog)
	{
		if (!string.IsNullOrEmpty(entityNamespace) && !string.IsNullOrEmpty(entityName) && adminMetadataCatalog != null)
		{
			this.adminMetadataCatalog = adminMetadataCatalog;
			entity = adminMetadataCatalog.GetEntity(entityNamespace, entityName);
		}
	}

	internal static string GetHostUrl(AdministrationMetadataCatalog catalog)
	{
		string result = null;
		if (catalog != null)
		{
			foreach (Property property in ((MetadataObject)catalog).Properties)
			{
				if (property.Name.Equals("Profile_HostURL"))
				{
					result = property.Value as string;
				}
			}
		}
		return result;
	}

	internal static void SetHostUrl(string hostUrl, SPServiceContext context)
	{
		if (!(context != (SPServiceContext)null))
		{
			return;
		}
		BdcServiceApplicationProxy defaultBdcServiceApplicationProxy = GetDefaultBdcServiceApplicationProxy(context);
		if ((SPPersistedObject)(object)defaultBdcServiceApplicationProxy != (SPPersistedObject)null)
		{
			AdministrationMetadataCatalog defaultAdministrationMetadataCatalog = GetDefaultAdministrationMetadataCatalog(context);
			if (defaultAdministrationMetadataCatalog != null)
			{
				SetHostUrl(hostUrl, defaultBdcServiceApplicationProxy, defaultAdministrationMetadataCatalog);
			}
		}
	}

	internal static void SetHostUrl(string hostUrl, BdcServiceApplicationProxy proxy)
	{
		AdministrationMetadataCatalog val = null;
		if ((SPPersistedObject)(object)proxy != (SPPersistedObject)null)
		{
			val = proxy.GetAdministrationMetadataCatalog();
			SetHostUrl(hostUrl, proxy, val);
		}
	}

	internal static void SetHostUrl(string hostUrl, BdcServiceApplicationProxy proxy, AdministrationMetadataCatalog catalog)
	{
		if (!((SPPersistedObject)(object)proxy != (SPPersistedObject)null) || catalog == null)
		{
			return;
		}
		hostUrl = hostUrl.Trim();
		ProfileProvisioner profileProvisioner = new ProfileProvisioner(proxy, catalog);
		if (!string.IsNullOrEmpty(hostUrl))
		{
			profileProvisioner.ValidateHost(hostUrl);
		}
		foreach (Property property in ((MetadataObject)catalog).Properties)
		{
			if (property.Name.Equals("Profile_HostURL"))
			{
				((MetadataObject)catalog).Properties.Remove("Profile_HostURL");
				break;
			}
		}
		if (!string.IsNullOrEmpty(hostUrl))
		{
			((MetadataObject)catalog).Properties.Add("Profile_HostURL", (object)hostUrl);
		}
	}

	public void SetDefaultAction(Uri profilePageUrl, SPWeb web)
	{
		//IL_0200: Expected O, but got Unknown
		UriBuilder uriBuilder = new UriBuilder(profilePageUrl);
		StringBuilder stringBuilder = new StringBuilder();
		byte b = 0;
		IList<Identifier> list = new List<Identifier>();
		checked
		{
			foreach (Identifier identifier in entity.Identifiers)
			{
				if (b > 0)
				{
					stringBuilder.Append("&");
				}
				stringBuilder.Append(((MetadataObject)identifier).Name);
				stringBuilder.Append("={");
				stringBuilder.Append(b);
				stringBuilder.Append("}");
				list.Add(identifier);
				b = (byte)unchecked((int)checked(unchecked((uint)b) + 1u));
			}
			uriBuilder.Query = stringBuilder.ToString();
			Action val = null;
			try
			{
				foreach (Action action in entity.Actions)
				{
					if (string.Compare(action.Name, "View Profile", StringComparison.Ordinal) == 0)
					{
						val = action;
						break;
					}
				}
				if (val != null && !IsForCurrentVersion(val))
				{
					val.Name = "View Profile (SharePoint 2007)";
					((MetadataObject)val).LocalizedDisplayName = StringResourceManager.GetString((LocStringId)8);
					((MetadataObject)val).Update();
					val = null;
				}
				if (val != null)
				{
					val.Url = uriBuilder.ToString();
					foreach (ActionParameter actionParameter in val.ActionParameters)
					{
						((MetadataObject)actionParameter).Delete();
					}
				}
				else
				{
					val = entity.Actions.Create("View Profile", true, (byte)1, false, uriBuilder.ToString(), "/" + SPUtility.GetLayoutsFolder(web) + "/" + web.Language.ToString(CultureInfo.InvariantCulture) + "/images/viewprof.gif");
					((MetadataObject)val).Properties.Add("IsTaskpaneAction", (object)true);
					((MetadataObject)val).LocalizedDisplayName = StringResourceManager.GetString((LocStringId)7);
				}
			}
			catch (MetadataException ex)
			{
				MetadataException ex2 = ex;
				string message = string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)31), new object[3]
				{
					((MetadataObject)entity).Name,
					SystemInstanceName,
					((Exception)(object)ex2).Message
				});
				throw new ProfileProvisionException(message);
			}
			b = 0;
			foreach (Identifier item in list)
			{
				ActionParameterCollection actionParameters = val.ActionParameters;
				byte ordinalNumber = item.OrdinalNumber;
				byte num = b;
				b = (byte)unchecked((int)checked(unchecked((uint)num) + 1u));
				actionParameters.Create(ordinalNumber, true, num);
			}
			SetCurrentVersion(val);
			((MetadataObject)val).Update();
			entity.DefaultAction = val;
		}
	}

	private static bool IsForCurrentVersion(Action action)
	{
		foreach (Property property in ((MetadataObject)action).Properties)
		{
			if (property.Name.Equals("Office Version"))
			{
				if ("16".Equals(property.Value))
				{
					return true;
				}
				return false;
			}
		}
		return false;
	}

	private static void SetCurrentVersion(Action action)
	{
		foreach (Property property in ((MetadataObject)action).Properties)
		{
			if (property.Name.Equals("Office Version"))
			{
				property.Value = "16";
				return;
			}
		}
		((MetadataObject)action).Properties.Add("Office Version", (object)"16");
	}

	internal static BdcServiceApplicationProxy GetBdcServiceApplicationProxy(string appIdQueryString)
	{
		BdcServiceApplicationProxy result = null;
		if (!string.IsNullOrEmpty(appIdQueryString))
		{
			appIdQueryString = appIdQueryString.Trim();
			SPFarm local = SPFarm.Local;
			if ((SPPersistedObject)(object)local != (SPPersistedObject)null)
			{
				Guid guid;
				try
				{
					guid = new Guid(appIdQueryString);
				}
				catch (FormatException)
				{
					guid = Guid.Empty;
				}
				catch (OverflowException)
				{
					guid = Guid.Empty;
				}
				if (guid != Guid.Empty)
				{
					SPPersistedObject obj = local.GetObject(guid);
					result = (BdcServiceApplicationProxy)(object)((obj is BdcServiceApplicationProxy) ? obj : null);
				}
				else
				{
					ULS.SendTraceTag(1681090160u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Monitorable, "BDC service application proxy Id " + appIdQueryString + " is invalid.");
				}
			}
		}
		return result;
	}

	internal static BdcServiceApplicationProxy GetDefaultBdcServiceApplicationProxy(SPServiceContext serviceContext)
	{
		BdcServiceApplicationProxy result = null;
		if (serviceContext != (SPServiceContext)null)
		{
			SPServiceApplicationProxy defaultProxy = serviceContext.GetDefaultProxy(typeof(BdcServiceApplicationProxy));
			result = (BdcServiceApplicationProxy)(object)((defaultProxy is BdcServiceApplicationProxy) ? defaultProxy : null);
		}
		return result;
	}

	internal static AdministrationMetadataCatalog GetAdministrationMetadataCatalogByAppID(string appIdQueryString)
	{
		AdministrationMetadataCatalog result = null;
		BdcServiceApplicationProxy bdcServiceApplicationProxy = GetBdcServiceApplicationProxy(appIdQueryString);
		if ((SPPersistedObject)(object)bdcServiceApplicationProxy != (SPPersistedObject)null)
		{
			result = bdcServiceApplicationProxy.GetAdministrationMetadataCatalog();
		}
		return result;
	}

	internal static AdministrationMetadataCatalog GetDefaultAdministrationMetadataCatalog(SPServiceContext serviceContext)
	{
		AdministrationMetadataCatalog result = null;
		if (serviceContext != (SPServiceContext)null)
		{
			SPFarm local = SPFarm.Local;
			if ((SPPersistedObject)(object)local != (SPPersistedObject)null)
			{
				BdcService value = ((SPPersistedObjectCollection<SPService>)(object)local.Services).GetValue<BdcService>();
				if ((SPPersistedObject)(object)value != (SPPersistedObject)null)
				{
					result = value.GetAdministrationMetadataCatalog(serviceContext);
				}
			}
			BdcService value2 = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<BdcService>();
			if ((SPPersistedObject)(object)value2 != (SPPersistedObject)null)
			{
				result = value2.GetAdministrationMetadataCatalog(serviceContext);
			}
		}
		return result;
	}

	internal bool HasWriteAccessToEntity()
	{
		IAccessControlList accessControlList = ((AccessControlledMetadataObject)Entity).GetAccessControlList();
		return accessControlList.AccessCheck((BdcRights)2);
	}

	private static bool IsMultiSourceAssociation(Association association)
	{
		IEnumerator<EntityReference> enumerator = association.SourceEntityReferences.GetEnumerator();
		enumerator.MoveNext();
		return enumerator.MoveNext();
	}
}
