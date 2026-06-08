using System;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Publishing.Mobile;

namespace Microsoft.SharePoint.Publishing;

internal class CustomMasterUrlProperty : InheritableStringProperty
{
	private bool setMappingsFile;

	protected override string InheritFlagPropertyName => "__InheritsCustomMasterUrl";

	internal bool SetMappingsFile
	{
		get
		{
			return setMappingsFile;
		}
		set
		{
			setMappingsFile = value;
		}
	}

	internal MasterPageMappingsFile MappingsFile { get; set; }

	public CustomMasterUrlProperty(PublishingWeb area)
		: base(area)
	{
	}

	protected override string GetDirectValue(SPWeb web)
	{
		if (setMappingsFile)
		{
			MappingsFile = new MasterPageMappingsFile(web);
		}
		return web.CustomMasterUrl;
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "7d5fd35b-7c0d-4121-9d09-2cd1edf40089" })]
	internal override void SetDirectValue(string value, SPWeb web)
	{
		if (web.IsAppWeb)
		{
			return;
		}
		SPWeb val = web.Site.OpenWeb(value, false);
		try
		{
			SPFile file = val.GetFile(value);
			if (file.Exists && file.Item != null && ((SPItem)file.Item).Fields.ContainsField("UIVersion"))
			{
				string text = ((SPItem)file.Item)["UIVersion"] as string;
				if (!string.IsNullOrEmpty(text))
				{
					text = text.Replace(SPFieldMultiChoiceValue.Delimiter, ";");
				}
				if (CommonUtilities.UIVersionsAreCompatible(web.UIVersion, text))
				{
					web.CustomMasterUrl = value;
					SetDirectChannelSpecificValue(web);
				}
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void SetDirectChannelSpecificValue(SPWeb web)
	{
		if (MappingsFile == null || !(MappingsFile.Web.ID != web.ID))
		{
			return;
		}
		MasterPageMappingsFile masterPageMappingsFile = new MasterPageMappingsFile(web, isElevatedWeb: false, MappingsFile.Web);
		foreach (string key in MappingsFile.Keys)
		{
			MappingTargetMasterPage mappingTargetMasterPage = MappingsFile[key];
			masterPageMappingsFile[key].MasterPageUrl = mappingTargetMasterPage.MasterPageUrl;
		}
		masterPageMappingsFile.Update();
	}
}
