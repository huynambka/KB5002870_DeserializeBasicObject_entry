using System;
using System.Collections;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[Obsolete("This class is obsolete.", false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPExecutingConversionRequest
{
	private Guid m_TransformerId;

	private string m_NewFileName;

	private string m_ConfigInfo = string.Empty;

	private string m_PeopleToAlert = string.Empty;

	private string m_AccountName = string.Empty;

	private string m_SiteUrl = string.Empty;

	private string m_HandlerAssembly = string.Empty;

	private string m_HandlerClass = string.Empty;

	private bool m_SendACopy;

	private Guid m_SiteId;

	private Guid m_WebId;

	private Guid m_FileId;

	[Obsolete("This member is obsolete.", false)]
	public Guid ConverterId => m_TransformerId;

	[Obsolete("This member is obsolete.", false)]
	public string NewFileName => m_NewFileName;

	[Obsolete("This member is obsolete.", false)]
	public string ConfigInfo => m_ConfigInfo;

	[Obsolete("This member is obsolete.", false)]
	public string PeopleToAlert => m_PeopleToAlert;

	[Obsolete("This member is obsolete.", false)]
	public string AccountName => m_AccountName;

	[Obsolete("This member is obsolete.", false)]
	public string SiteUrl => m_SiteUrl;

	[Obsolete("This member is obsolete.", false)]
	public string HandlerAssembly => m_HandlerAssembly;

	[Obsolete("This member is obsolete.", false)]
	public string HandlerClass => m_HandlerClass;

	[Obsolete("This member is obsolete.", false)]
	public bool SendACopy => m_SendACopy;

	[Obsolete("This member is obsolete.", false)]
	public Guid SiteId => m_SiteId;

	[Obsolete("This member is obsolete.", false)]
	public Guid WebId => m_WebId;

	[Obsolete("This member is obsolete.", false)]
	public Guid FileId => m_FileId;

	[Obsolete("This member is obsolete.", false)]
	public bool Valid
	{
		get
		{
			if (ConverterId != Guid.Empty && SiteId != Guid.Empty && WebId != Guid.Empty)
			{
				return FileId != Guid.Empty;
			}
			return false;
		}
	}

	[Obsolete("This member is obsolete.", false)]
	public SPExecutingConversionRequest()
	{
	}

	internal bool FInit(Guid TransformerId, string NewFileName, string ConfigInfo, string PeopleToAlert, string AccountName, string SiteUrl, string HandlerAssembly, string HandlerClass, bool SendACopy, Guid SiteId, Guid WebId, Guid FileId)
	{
		m_TransformerId = TransformerId;
		m_NewFileName = NewFileName;
		m_ConfigInfo = ConfigInfo;
		m_PeopleToAlert = PeopleToAlert;
		m_AccountName = AccountName;
		m_SiteUrl = SiteUrl;
		m_HandlerAssembly = HandlerAssembly;
		m_HandlerClass = HandlerClass;
		m_SendACopy = SendACopy;
		m_SiteId = SiteId;
		m_WebId = WebId;
		m_FileId = FileId;
		return true;
	}

	internal bool FInit(Hashtable htProps)
	{
		if (htProps.ContainsKey(SPDTUtils.AccountName))
		{
			m_AccountName = htProps[SPDTUtils.AccountName] as string;
		}
		if (htProps.ContainsKey(SPDTUtils.ConfigInfo))
		{
			m_ConfigInfo = htProps[SPDTUtils.ConfigInfo] as string;
		}
		if (htProps.ContainsKey(SPDTUtils.FileId))
		{
			m_FileId = new Guid(htProps[SPDTUtils.FileId] as string);
		}
		if (htProps.ContainsKey(SPDTUtils.NewFileName))
		{
			m_NewFileName = htProps[SPDTUtils.NewFileName] as string;
		}
		if (htProps.ContainsKey(SPDTUtils.PeopleToAlert))
		{
			m_PeopleToAlert = htProps[SPDTUtils.PeopleToAlert] as string;
		}
		if (htProps.ContainsKey(SPDTUtils.HandlerAssembly) && htProps.ContainsKey(SPDTUtils.HandlerClass))
		{
			m_HandlerAssembly = htProps[SPDTUtils.HandlerAssembly] as string;
			m_HandlerClass = htProps[SPDTUtils.HandlerClass] as string;
		}
		if (htProps.ContainsKey(SPDTUtils.TransformerId))
		{
			m_TransformerId = new Guid(htProps[SPDTUtils.TransformerId] as string);
		}
		if (htProps.ContainsKey(SPDTUtils.SendACopy))
		{
			m_SendACopy = bool.Parse(htProps[SPDTUtils.SendACopy] as string);
		}
		if (htProps.ContainsKey(SPDTUtils.SiteId))
		{
			m_SiteId = new Guid(htProps[SPDTUtils.SiteId] as string);
		}
		if (htProps.ContainsKey(SPDTUtils.SiteUrl))
		{
			m_SiteUrl = htProps[SPDTUtils.SiteUrl] as string;
		}
		if (htProps.ContainsKey(SPDTUtils.WebId))
		{
			m_WebId = new Guid(htProps[SPDTUtils.WebId] as string);
		}
		return Valid;
	}

	[Obsolete("This member is obsolete.", false)]
	public byte[] ToByteArray()
	{
		Hashtable hashtable = new Hashtable(12);
		hashtable.Add(SPDTUtils.AccountName, AccountName);
		if (!string.IsNullOrEmpty(ConfigInfo))
		{
			hashtable.Add(SPDTUtils.ConfigInfo, ConfigInfo);
		}
		hashtable.Add(SPDTUtils.FileId, FileId);
		if (!string.IsNullOrEmpty(HandlerAssembly) && !string.IsNullOrEmpty(HandlerClass))
		{
			hashtable.Add(SPDTUtils.HandlerAssembly, HandlerAssembly);
			hashtable.Add(SPDTUtils.HandlerClass, HandlerClass);
		}
		hashtable.Add(SPDTUtils.NewFileName, NewFileName);
		if (!string.IsNullOrEmpty(PeopleToAlert))
		{
			hashtable.Add(SPDTUtils.PeopleToAlert, PeopleToAlert);
		}
		hashtable.Add(SPDTUtils.SendACopy, SendACopy);
		hashtable.Add(SPDTUtils.SiteId, SiteId);
		hashtable.Add(SPDTUtils.SiteUrl, SiteUrl);
		hashtable.Add(SPDTUtils.TransformerId, ConverterId);
		hashtable.Add(SPDTUtils.WebId, WebId);
		return SPDTUtils.EncodeProperties(hashtable);
	}
}
