using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public class SPSearchResult
{
	private string m_strTitle;

	private string m_strUrl;

	private string m_strListTitle;

	private string m_strListIconUrl;

	private string m_strModifiedBy;

	private string m_strModifiedByUrl;

	private DateTime m_dateLastModified;

	private int m_cbSize;

	public string Title => m_strTitle;

	public string ListName => m_strListTitle;

	public string IconUrl => m_strListIconUrl;

	public string Url => m_strUrl;

	public string ModifiedBy => m_strModifiedBy;

	public string ModifiedByUrl => m_strModifiedByUrl;

	public DateTime DateLastModified => m_dateLastModified;

	public int Size => m_cbSize;

	internal SPSearchResult(string strTitle, string strUrl, string strListTitle, string strListIconUrl, string strModifiedByTitle, string strModifiedByUrl, DateTime dateLastModified, int cbSize)
	{
		m_strTitle = strTitle;
		m_strUrl = strUrl;
		m_strListTitle = strListTitle;
		m_strListIconUrl = strListIconUrl;
		m_strModifiedBy = strModifiedByTitle;
		m_strModifiedByUrl = strModifiedByUrl;
		m_dateLastModified = dateLastModified;
		m_cbSize = cbSize;
		if (m_strTitle == null || m_strTitle.Length == 0)
		{
			m_strTitle = " ";
		}
		if (m_strUrl == null || m_strUrl.Length == 0)
		{
			m_strUrl = " ";
		}
		if (m_strListTitle == null || m_strListTitle.Length == 0)
		{
			m_strListTitle = " ";
		}
		if (m_strModifiedBy == null || m_strModifiedBy.Length == 0)
		{
			m_strModifiedBy = " ";
		}
		if (m_strModifiedByUrl == null || m_strModifiedByUrl.Length == 0)
		{
			m_strModifiedByUrl = " ";
		}
	}
}
