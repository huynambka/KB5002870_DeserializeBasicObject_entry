using System;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.Mobile;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class MasterPageMapping
{
	private MasterPageMappingsFile mappingsFile;

	private string channelAlias;

	private MappingTargetMasterPage mappingTargetMasterPage;

	private bool isDefaultChannelMapping;

	private SPWeb web;

	internal string MasterPageUrl
	{
		get
		{
			return mappingTargetMasterPage.MasterPageUrl;
		}
		set
		{
			mappingTargetMasterPage.MasterPageUrl = value;
		}
	}

	internal MasterPageMapping(MasterPageMappingsFile mappingsFile, SPWeb web, string channelAlias, int channelId)
	{
		this.mappingsFile = mappingsFile;
		this.web = web;
		this.channelAlias = channelAlias;
		isDefaultChannelMapping = channelId == DeviceChannel.DefaultChannelId;
		if (isDefaultChannelMapping)
		{
			mappingTargetMasterPage = new MappingTargetMasterPage(web.CustomMasterUrl);
		}
		else
		{
			mappingTargetMasterPage = this.mappingsFile[this.channelAlias];
		}
	}

	internal void Update()
	{
		if (isDefaultChannelMapping)
		{
			try
			{
				SPWeb val = web.Site.OpenWeb(web.ID);
				try
				{
					val.CustomMasterUrl = MasterPageUrl;
					val.Update();
					return;
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			catch (SPException)
			{
				ULS.SendTraceTag(104079u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "Sharepoint error while updating default channel mapping.");
				throw;
			}
		}
		mappingsFile.UpdateSingleChannel(channelAlias);
	}
}
