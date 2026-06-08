using System;
using System.IO;
using System.IO.Compression;
using System.Security.Permissions;
using System.Text;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint;
using Microsoft.SharePoint.IdentityModel;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Portability;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SearchConfigurationEventReceiver : SPItemEventReceiver
{
	private enum ListEventType
	{
		ItemAdd,
		ItemUpdate
	}

	public override void ItemAdded(SPItemEventProperties properties)
	{
		((SPItemEventReceiver)this).ItemAdded(properties);
		ImportSearchSettings(properties, ListEventType.ItemAdd);
	}

	public override void ItemUpdated(SPItemEventProperties properties)
	{
		((SPItemEventReceiver)this).ItemUpdated(properties);
		ImportSearchSettings(properties, ListEventType.ItemUpdate);
	}

	private void ImportSearchSettings(SPItemEventProperties properties, ListEventType listEventType)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected O, but got Unknown
		if (properties == null || properties.List == null)
		{
			return;
		}
		SPListItem val = null;
		val = properties.ListItem;
		if (properties.Web.Site.WebApplication.UseClaimsAuthentication)
		{
			try
			{
				SPServiceContextScope val2 = new SPServiceContextScope(SPServiceContext.GetContext(properties.Site));
				try
				{
					SPIdentityContext val3 = SPIdentityContext.Create(properties.Site.UserToken);
					using (val3.Impersonate())
					{
						ImportSettings(properties, listEventType, val);
						return;
					}
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			catch (Exception ex)
			{
				bool eventFiringEnabled = ((SPEventReceiverBase)this).EventFiringEnabled;
				((SPEventReceiverBase)this).EventFiringEnabled = false;
				ULS.SendTraceTag(2364697u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Error during item add. Exception -- {0}", ex.GetType());
				((SPItem)val)["Status"] = StringResourceManager.GetString(LocStringId.ImportSearchConfiguration_EventReceiver_Error);
				((SPItem)val)["ConfigNotes"] = ex.Message;
				((SPItem)val).Update();
				((SPEventReceiverBase)this).EventFiringEnabled = eventFiringEnabled;
				return;
			}
		}
		try
		{
			if (!properties.Web.UserIsWebAdmin)
			{
				bool eventFiringEnabled = ((SPEventReceiverBase)this).EventFiringEnabled;
				((SPEventReceiverBase)this).EventFiringEnabled = false;
				ULS.SendTraceTag(2364698u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "User does not have access to import search settings.");
				((SPItem)val)["Status"] = StringResourceManager.GetString(LocStringId.ImportSearchConfiguration_EventReceiver_Error);
				((SPItem)val)["ConfigNotes"] = StringResourceManager.GetString(LocStringId.SearchConfig_AccessDenied);
				((SPItem)val).Update();
				((SPEventReceiverBase)this).EventFiringEnabled = eventFiringEnabled;
			}
			else
			{
				ImportSettings(properties, listEventType, val);
			}
		}
		catch (Exception ex2)
		{
			bool eventFiringEnabled = ((SPEventReceiverBase)this).EventFiringEnabled;
			((SPEventReceiverBase)this).EventFiringEnabled = false;
			ULS.SendTraceTag(2364699u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Error during item add. Exception -- {0}", ex2.GetType());
			((SPItem)val)["Status"] = StringResourceManager.GetString(LocStringId.ImportSearchConfiguration_EventReceiver_Error);
			((SPItem)val)["ConfigNotes"] = ex2.Message;
			((SPItem)val).Update();
			((SPEventReceiverBase)this).EventFiringEnabled = eventFiringEnabled;
		}
	}

	private void ImportSettings(SPItemEventProperties properties, ListEventType listEventType, SPListItem listItem)
	{
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Invalid comparison between Unknown and I4
		try
		{
			SPFile file = listItem.File;
			if (file.Exists)
			{
				string searchConfiguration = ReadConfigFile(file);
				bool eventFiringEnabled;
				if (((SPItem)listItem)["Scope"] == null)
				{
					if (listEventType == ListEventType.ItemAdd)
					{
						ULS.SendTraceTag(2134992u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "ImportSearchSettings: Scope field is not set in the list. Ignoring the add event. This implies that the add is fired for file addition before properties are updated.");
						return;
					}
					eventFiringEnabled = ((SPEventReceiverBase)this).EventFiringEnabled;
					((SPEventReceiverBase)this).EventFiringEnabled = false;
					ULS.SendTraceTag(2175891u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "ImportSearchSettings: Scope field is not set for the listitem for an Update event. This is incorrect.");
					((SPItem)listItem)["Status"] = StringResourceManager.GetString(LocStringId.ImportSearchConfiguration_EventReceiver_Error);
					((SPItem)listItem)["ConfigNotes"] = StringResourceManager.GetString(LocStringId.ImportSearchConfiguration_EventReceiver_MissingScope);
					((SPItem)listItem).Update();
					((SPEventReceiverBase)this).EventFiringEnabled = eventFiringEnabled;
					return;
				}
				string text = ((SPItem)listItem)["Scope"].ToString();
				SearchObjectLevel result;
				if (text.Equals(StringResourceManager.GetString(LocStringId.SearchConfigScope_Tenant), StringComparison.OrdinalIgnoreCase))
				{
					if ((int)properties.Site.AdministrationSiteType != 1)
					{
						throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.ImportSearchConfiguration_InvalidTenantScope));
					}
					result = SearchObjectLevel.SPSiteSubscription;
				}
				else if (!Enum.TryParse<SearchObjectLevel>(text, ignoreCase: true, out result))
				{
					ULS.SendTraceTag(2098146u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Scope specified is incorrect - ", text);
					throw new ArgumentException(StringResourceManager.GetString(LocStringId.IncorrectSearchObjectLevel));
				}
				eventFiringEnabled = ((SPEventReceiverBase)this).EventFiringEnabled;
				((SPEventReceiverBase)this).EventFiringEnabled = false;
				((SPItem)listItem)["ConfigNotes"] = string.Empty;
				((SPItem)listItem)["Status"] = StringResourceManager.GetString(LocStringId.ImportSearchConfiguration_EventReceiver_Importing);
				((SPItem)listItem).Update();
				SearchObjectOwner owningScope = new SearchObjectOwner(result, properties.Web);
				SearchConfigurationPortability searchConfigurationPortability = new SearchConfigurationPortability(properties.Site, applySPORestrictions: true);
				searchConfigurationPortability.ImportSearchConfiguration(owningScope, searchConfiguration);
				((SPItem)listItem)["Status"] = StringResourceManager.GetString(LocStringId.ImportSearchConfiguration_EventReceiver_Success);
				((SPItem)listItem)["ConfigNotes"] = searchConfigurationPortability.ImportWarnings;
				((SPItem)listItem).Update();
				((SPEventReceiverBase)this).EventFiringEnabled = eventFiringEnabled;
			}
			else
			{
				ULS.SendTraceTag(2110043u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Config file does not exist in the list item. ID: {0}, Name: {1}, Url: {2}", ((SPItem)listItem).ID, "<PII listItem.Name>", "<PII listItem.Url>");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1974668u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Error during item add. Exception -- {0}", ex.GetType());
			((SPEventPropertiesBase)properties).ErrorMessage = $"Error during item add {ex.Message}";
			if (listItem != null)
			{
				bool eventFiringEnabled = ((SPEventReceiverBase)this).EventFiringEnabled;
				((SPEventReceiverBase)this).EventFiringEnabled = false;
				((SPItem)listItem)["Status"] = StringResourceManager.GetString(LocStringId.ImportSearchConfiguration_EventReceiver_Error);
				((SPItem)listItem)["ConfigNotes"] = ex.Message;
				((SPItem)listItem).Update();
				((SPEventReceiverBase)this).EventFiringEnabled = eventFiringEnabled;
			}
		}
	}

	private static string ReadConfigFile(SPFile searchConfigFile)
	{
		if (string.Equals(Path.GetExtension(searchConfigFile.Name), ".gz", StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(2487712u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Config file appears to be GZipped. Decompressing for import.");
			using GZipStream stream = new GZipStream(searchConfigFile.OpenBinaryStream(), CompressionMode.Decompress);
			using StreamReader streamReader = new StreamReader(stream, Encoding.UTF8);
			return streamReader.ReadToEnd();
		}
		return Encoding.UTF8.GetString(searchConfigFile.OpenBinary());
	}
}
