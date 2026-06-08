using System;
using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;

[ScriptType("Microsoft.SharePoint.Marketplace.CorporateCuratedGallery.SiteCollectionAppCatalogAllowedItem", ServerTypeId = "{9ff9bee6-14bf-490a-adb3-6897e9bd592e}")]
public class SiteCollectionAppCatalogAllowedItem : ClientObject
{
	[Remote]
	public string AbsoluteUrl
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("AbsoluteUrl");
			return (string)((ClientObject)this).ObjectData.Properties["AbsoluteUrl"];
		}
	}

	[Remote]
	public Guid SiteID
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("SiteID");
			return (Guid)((ClientObject)this).ObjectData.Properties["SiteID"];
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public SiteCollectionAppCatalogAllowedItem(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}

	protected override bool InitOnePropertyFromJson(string peekedName, JsonReader reader)
	{
		bool flag = ((ClientObject)this).InitOnePropertyFromJson(peekedName, reader);
		if (flag)
		{
			return flag;
		}
		switch (peekedName)
		{
		case "AbsoluteUrl":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["AbsoluteUrl"] = reader.ReadString();
			break;
		case "SiteID":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["SiteID"] = reader.ReadGuid();
			break;
		}
		return flag;
	}
}
