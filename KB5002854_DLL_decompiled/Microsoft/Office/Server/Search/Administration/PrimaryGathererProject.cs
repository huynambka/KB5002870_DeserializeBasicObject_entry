using System;
using System.Collections.Generic;
using System.IO;
using System.Web.Configuration;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration;

internal abstract class PrimaryGathererProject : GathererProject
{
	internal static readonly string SSS_PROPKEY_DEFAULT_CATALOG = "gatherer:default-catalog";

	protected PrimaryGathererProject(string stringCatalogName, GathererApplication objGathererApplication)
		: this(stringCatalogName, objGathererApplication, isIndex: true)
	{
	}

	protected PrimaryGathererProject(string stringCatalogName, GathererApplication objGathererApplication, bool isIndex)
		: base(stringCatalogName, objGathererApplication, isIndex)
	{
	}

	protected override void ProvisionGathererProject()
	{
		base.ProvisionGathererProject();
		object obj = null;
		try
		{
			obj = base.GatherAdminObject.GetProperty(SSS_PROPKEY_DEFAULT_CATALOG);
		}
		catch (FileNotFoundException)
		{
		}
		if (obj == null || !(obj is int) || (int)obj != 1)
		{
			base.GatherAdminObject.SetProperty(SSS_PROPKEY_DEFAULT_CATALOG, (object)1);
			base.GathererApplication.IsDirty = true;
		}
	}

	protected static SPObjectStatus GetWebApplicationStatus(SPWebApplication wssWebApplication)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return ((SPPersistedObject)wssWebApplication).Status;
	}

	protected static Uri GetWebApplicationStartAddress(SPWebApplication webapp)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Invalid comparison between Unknown and I4
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		SPUrlZone val = (SPUrlZone)0;
		if ((int)val < 0)
		{
			return null;
		}
		return webapp.GetResponseUri(val);
	}

	internal static SPUrlZone FindZoneToCrawl(SPWebApplication webapp)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		SPUrlZone result = (SPUrlZone)0;
		if (webapp.IisSettings.ContainsKey((SPUrlZone)0) && webapp.IisSettings[(SPUrlZone)0].AuthenticationMode == AuthenticationMode.Windows)
		{
			return result;
		}
		foreach (KeyValuePair<SPUrlZone, SPIisSettings> iisSetting in webapp.IisSettings)
		{
			if (iisSetting.Value.AuthenticationMode == AuthenticationMode.Windows)
			{
				return iisSetting.Key;
			}
		}
		return (SPUrlZone)(-1);
	}
}
