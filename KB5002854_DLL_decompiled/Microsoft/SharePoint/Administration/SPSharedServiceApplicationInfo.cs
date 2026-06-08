using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[DataContract]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPSharedServiceApplicationInfo
{
	private Guid m_ApplicationClassId;

	private Version m_ApplicationVersion;

	private Uri m_Uri;

	private string m_DisplayName;

	private string m_Comments;

	private Uri m_TermsOfServiceUri;

	[DataMember]
	public Guid ApplicationClassId
	{
		get
		{
			return m_ApplicationClassId;
		}
		set
		{
			m_ApplicationClassId = value;
		}
	}

	[DataMember]
	public Version ApplicationVersion
	{
		get
		{
			return m_ApplicationVersion;
		}
		set
		{
			m_ApplicationVersion = value;
		}
	}

	[DataMember]
	public Uri Uri
	{
		get
		{
			return m_Uri;
		}
		set
		{
			m_Uri = value;
		}
	}

	[DataMember]
	public string DisplayName
	{
		get
		{
			return m_DisplayName;
		}
		set
		{
			m_DisplayName = value;
		}
	}

	[DataMember]
	public string Comments
	{
		get
		{
			return m_Comments;
		}
		set
		{
			m_Comments = value;
		}
	}

	[DataMember]
	public Uri TermsOfServiceUri
	{
		get
		{
			return m_TermsOfServiceUri;
		}
		set
		{
			m_TermsOfServiceUri = value;
		}
	}

	public SPSharedServiceApplicationInfo(ISharedServiceApplication sharedApplication)
	{
		if (sharedApplication == null)
		{
			throw new ArgumentNullException("sharedApplication");
		}
		m_Uri = sharedApplication.Uri;
		m_DisplayName = sharedApplication.DisplayName;
		m_Comments = sharedApplication.Comments;
		m_TermsOfServiceUri = sharedApplication.TermsOfServiceUri;
		m_ApplicationClassId = sharedApplication.ApplicationClassId;
		m_ApplicationVersion = sharedApplication.ApplicationVersion;
	}

	internal List<Type> GetSupportingProxyTypes(IServiceProxyAdministration proxy)
	{
		if (proxy == null)
		{
			throw new ArgumentNullException("proxy");
		}
		List<Type> list = new List<Type>();
		object[] customAttributes = proxy.GetType().GetCustomAttributes(typeof(SupportedServiceApplicationAttribute), inherit: false);
		object[] array = customAttributes;
		for (int i = 0; i < array.Length; i++)
		{
			SupportedServiceApplicationAttribute supportedServiceApplicationAttribute = (SupportedServiceApplicationAttribute)array[i];
			if (ApplicationClassId == supportedServiceApplicationAttribute.ClassId && ApplicationVersion >= supportedServiceApplicationAttribute.MinimumVersion)
			{
				Type[] proxyTypes = proxy.GetProxyTypes();
				Type[] array2 = proxyTypes;
				foreach (Type item in array2)
				{
					list.Add(item);
				}
				break;
			}
		}
		return list;
	}
}
