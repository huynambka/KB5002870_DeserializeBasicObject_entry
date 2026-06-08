using System;
using System.Collections.Generic;
using Microsoft.Office.Server.UserProfiles;

namespace Microsoft.SharePoint.Portal.UserProfiles;

internal sealed class MySiteHostPictureLibraryFeatureReceiver : MySiteUpgraderBase
{
	public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
		base.Log.InfoTag(2455001u, "Upgrading My Site Picture Library Feature");
		string text;
		if ((text = upgradeActionName) != null && text == "RemoveAllowEveryoneViewItemsFromPictureLib")
		{
			RemoveAllowEveryoneViewItemsFromPictureLib(properties);
		}
		else
		{
			base.Log.ErrorTag(2455002u, "MySiteHostPictureLibrary: Invalid custom upgrade action name");
		}
	}

	private void RemoveAllowEveryoneViewItemsFromPictureLib(SPFeatureReceiverProperties properties)
	{
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		object parent = properties.Feature.Parent;
		SPWeb val = (SPWeb)((parent is SPWeb) ? parent : null);
		if (val == null)
		{
			return;
		}
		try
		{
			base.Log.InfoTag(2455003u, "BEGIN MySiteHostPictureLibrary.RemoveAllowEveryoneViewItemsFromPictureLib: Ensuring that AllowEveryoneViewItems is false on User Photos library");
			SPList val2 = UserProfileGlobal.LoadPictureLibrary(val, ProfileType.User);
			if (val2.AllowEveryoneViewItems)
			{
				val2.AllowEveryoneViewItems = false;
				val2.Update();
				base.Log.InfoTag(2455004u, "MySiteHostPictureLibrary.RemoveAllowEveryoneViewItemsFromPictureLib: Successfully set pictureLibrary.AllowEveryoneViewItems to false");
			}
			else
			{
				base.Log.InfoTag(2455005u, "MySiteHostPictureLibrary.RemoveAllowEveryoneViewItemsFromPictureLib: pictureLibrary.AllowEveryoneViewItems is already set to false; no action needed");
			}
		}
		catch (Exception ex)
		{
			base.Log.ErrorTag(2455006u, "MySiteHostPictureLibrary.RemoveAllowEveryoneViewItemsFromPictureLib: Operation failed [ Exception: " + ex.Message + " ]");
			throw;
		}
		finally
		{
			base.Log.InfoTag(2455007u, "END MySiteHostPictureLibrary.RemoveAllowEveryoneViewItemsFromPictureLib");
		}
	}
}
