using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPDelayedContentTypeActivationUsageEntry : SPUsageEntry, ISerializableUsageEntry
{
	private Guid siteId = Guid.Empty;

	private Guid webId = Guid.Empty;

	private string webTemplate = string.Empty;

	private bool classType;

	private byte[] contentTypeId;

	private bool success;

	private string errorMessage = string.Empty;

	public override Type ParentType => typeof(SPDelayedContentTypeActivationUsageProvider);

	public Guid SiteId
	{
		get
		{
			return siteId;
		}
		set
		{
			siteId = value;
		}
	}

	public Guid WebId
	{
		get
		{
			return webId;
		}
		set
		{
			siteId = value;
		}
	}

	public string WebTemplate
	{
		get
		{
			return webTemplate;
		}
		set
		{
			if (value == null)
			{
				ULS.SendTraceTag(20518977u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "The webTemplate is null.");
				throw new ArgumentNullException("value");
			}
			webTemplate = value;
		}
	}

	public bool ClassType
	{
		get
		{
			return classType;
		}
		set
		{
			classType = value;
		}
	}

	public byte[] ContentTypeId
	{
		get
		{
			return contentTypeId;
		}
		set
		{
			if (value == null)
			{
				ULS.SendTraceTag(20518978u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "The ContentTypeId is null.");
				throw new ArgumentNullException("value");
			}
			contentTypeId = value;
		}
	}

	public bool Success
	{
		get
		{
			return success;
		}
		set
		{
			success = value;
		}
	}

	public string ErrorMessage
	{
		get
		{
			return errorMessage;
		}
		set
		{
			if (value == null)
			{
				ULS.SendTraceTag(20518979u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "The errorMessage is null.");
				throw new ArgumentNullException("value");
			}
			errorMessage = value;
		}
	}

	internal SPDelayedContentTypeActivationUsageEntry()
	{
	}

	internal SPDelayedContentTypeActivationUsageEntry(SPKeyValuePairSerializationInfo info)
		: base(info)
	{
		info.TryGetValue<Guid>("SiteId", out siteId);
		info.TryGetValue<Guid>("WebId", out webId);
		info.TryGetValue<string>("WebTemplate", out webTemplate);
		info.TryGetValue<bool>("ClassType", out classType);
		info.TryGetValue<byte[]>("ContentTypeId", out contentTypeId);
		info.TryGetValue<bool>("Success", out success);
		info.TryGetValue<string>("ErrorMessage", out errorMessage);
	}

	public SPDelayedContentTypeActivationUsageEntry(object[] data)
		: base(data)
	{
		int num = 0;
		siteId = (Guid)data[SPUsageEntry.CommonColumnCount + num++];
		webId = (Guid)data[SPUsageEntry.CommonColumnCount + num++];
		webTemplate = (string)data[SPUsageEntry.CommonColumnCount + num++];
		classType = (bool)data[SPUsageEntry.CommonColumnCount + num++];
		contentTypeId = (byte[])data[SPUsageEntry.CommonColumnCount + num++];
		success = (bool)data[SPUsageEntry.CommonColumnCount + num++];
		errorMessage = (string)data[SPUsageEntry.CommonColumnCount + num++];
	}

	void ISerializableUsageEntry.GetObjectData(SPKeyValuePairSerializationInfo info)
	{
		info.AddValue("SiteId", siteId);
		info.AddValue("WebId", WebId);
		info.AddValue("WebTemplate", webTemplate);
		info.AddValue("ClassType", classType);
		info.AddValue("ContentTypeId", contentTypeId);
		info.AddValue("Success", success);
		info.AddValue("ErrorMessage", errorMessage);
	}
}
