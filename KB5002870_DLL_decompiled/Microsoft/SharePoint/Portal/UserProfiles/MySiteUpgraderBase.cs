using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.UserProfiles;

internal abstract class MySiteUpgraderBase : SPFeatureReceiver
{
	private SPLog m_log;

	public SPLog Log
	{
		get
		{
			if (m_log == null)
			{
				m_log = SPLog.GetInstance(((object)this).GetType());
			}
			return m_log;
		}
	}

	protected static void CheckoutFile(SPFile file)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and I4
		if (file == null)
		{
			throw new ArgumentNullException("file");
		}
		if ((int)file.CheckOutType != 2)
		{
			file.UndoCheckOut();
		}
		file.CheckOut();
	}

	protected static void CheckInFile(SPFile file)
	{
		if (file == null)
		{
			throw new ArgumentNullException("file");
		}
		file.CheckIn(string.Empty);
	}

	protected static void UndoFileCheckout(SPFile file)
	{
		if (file == null)
		{
			throw new ArgumentNullException("file");
		}
		file.UndoCheckOut();
	}

	protected void AddWebPart(SPLimitedWebPartManager manager, string zone, int index, WebPart webPart)
	{
		if (manager == null)
		{
			throw new ArgumentNullException("manager");
		}
		if (zone == null)
		{
			throw new ArgumentNullException("zone");
		}
		if (webPart == null)
		{
			throw new ArgumentNullException("webPart");
		}
		Type type = webPart.GetType();
		Log.DebugTag(2455128u, "AddWebPart:: Adding webpart to page: " + type.ToString());
		manager.AddWebPart(webPart, zone, index);
	}

	protected void RemoveWebParts(SPLimitedWebPartManager manager, Type webPartType)
	{
		if (manager == null)
		{
			throw new ArgumentNullException("manager");
		}
		if (webPartType == null)
		{
			throw new ArgumentNullException("webPartType");
		}
		List<WebPart> list = new List<WebPart>();
		foreach (WebPart item in (ReadOnlyCollectionBase)(object)manager.WebParts)
		{
			if (IsSameWebPartType(webPartType, item.GetType()))
			{
				list.Add(item);
			}
		}
		foreach (WebPart item2 in list)
		{
			Log.DebugTag(2455129u, "RemoveWebParts:: Removing from page: " + item2.GetType().ToString());
			manager.DeleteWebPart(item2);
		}
	}

	protected static bool HasWebPart(SPLimitedWebPartManager manager, params Type[] webPartTypes)
	{
		if (manager == null)
		{
			throw new ArgumentNullException("manager");
		}
		foreach (WebPart item in (ReadOnlyCollectionBase)(object)manager.WebParts)
		{
			Type type = item.GetType();
			foreach (Type type2 in webPartTypes)
			{
				if (IsSameWebPartType(type2, type))
				{
					return true;
				}
			}
		}
		return false;
	}

	protected static bool IsSameWebPartType(Type type1, Type type2)
	{
		if (type1 == null)
		{
			throw new ArgumentNullException("type1");
		}
		if (type2 == null)
		{
			throw new ArgumentNullException("type2");
		}
		if (string.Compare(type1.FullName, type2.FullName, StringComparison.Ordinal) == 0)
		{
			AssemblyName assemblyName = new AssemblyName(type1.Assembly.FullName);
			assemblyName.Version = null;
			AssemblyName assemblyName2 = new AssemblyName(type2.Assembly.FullName);
			assemblyName2.Version = null;
			if (string.Compare(assemblyName.ToString(), assemblyName2.ToString(), StringComparison.OrdinalIgnoreCase) == 0)
			{
				return true;
			}
		}
		return false;
	}

	protected void ReactivateFeature(SPFeatureCollection features, Guid featureId, bool addIfMissing)
	{
		UpgradeUtility.ReactivateFeature(Log, features, featureId, addIfMissing);
	}

	protected void DeactivateFeature(SPFeatureCollection features, Guid featureId)
	{
		UpgradeUtility.DeactivateFeature(Log, features, featureId);
	}

	protected static SPNavigationNode TryGetQuickLaunchNodeById(SPNavigation nav, int id)
	{
		try
		{
			return nav.GetNodeById(id);
		}
		catch
		{
			return null;
		}
	}
}
