using System;
using System.Text;

namespace Microsoft.SharePoint.Client;

public class RequestResources
{
	private Guid m_listId;

	private Guid m_viewId;

	private bool m_userInfoList;

	private bool m_webProperties;

	private bool m_features;

	private bool m_navigationStructure;

	public Guid ListId
	{
		get
		{
			return m_listId;
		}
		set
		{
			m_listId = value;
		}
	}

	public bool UserInformationList
	{
		get
		{
			return m_userInfoList;
		}
		set
		{
			m_userInfoList = value;
		}
	}

	public bool WebProperties
	{
		get
		{
			return m_webProperties;
		}
		set
		{
			m_webProperties = value;
		}
	}

	public bool Features
	{
		get
		{
			return m_features;
		}
		set
		{
			m_features = value;
		}
	}

	public bool NavigationStructure
	{
		get
		{
			return m_navigationStructure;
		}
		set
		{
			m_navigationStructure = value;
		}
	}

	public Guid ViewId
	{
		get
		{
			return m_viewId;
		}
		set
		{
			m_viewId = value;
		}
	}

	internal RequestResources()
	{
	}

	internal string ToHttpHeaderValue()
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (UserInformationList)
		{
			stringBuilder.Append("USERINFOLIST");
		}
		if (WebProperties)
		{
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append(",");
			}
			stringBuilder.Append("WEBPROPERTIES");
		}
		if (Features)
		{
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append(",");
			}
			stringBuilder.Append("FEATURES");
		}
		if (NavigationStructure)
		{
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append(",");
			}
			stringBuilder.Append("NAVIGATIONSTRUCTURE");
		}
		if (ListId != Guid.Empty)
		{
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append(",");
			}
			stringBuilder.Append("LIST");
			stringBuilder.Append("=");
			stringBuilder.Append(ListId.ToString());
		}
		if (ViewId != Guid.Empty)
		{
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append(",");
			}
			stringBuilder.Append("VIEW");
			stringBuilder.Append("=");
			stringBuilder.Append(ViewId.ToString());
		}
		return stringBuilder.ToString();
	}
}
