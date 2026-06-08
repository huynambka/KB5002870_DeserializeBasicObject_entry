using System;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("AAFADADF-8FD8-4E78-B0B5-80B37E755068")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPPersistedCustomWebTemplate : SPPersistedObject
{
	[Persisted]
	private SPPersistedFile m_templateImage;

	[Persisted]
	private uint m_LocaleId;

	[Persisted]
	private int m_templateId;

	[Persisted]
	private string m_strTitle;

	[Persisted]
	private string m_strDescription;

	[Persisted]
	private int m_globalId;

	[Persisted]
	private string m_strFileOnly;

	private string m_strFileName;

	public string FileName => m_strFileOnly;

	public SPPersistedFile TemplateImage => m_templateImage;

	public new string Name => "_GLOBAL_#" + GlobalId.ToString(CultureInfo.InvariantCulture);

	public uint LocaleId => m_LocaleId;

	public int GlobalId => m_globalId;

	public int TemplateId => m_templateId;

	public string Title
	{
		get
		{
			return m_strTitle;
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				throw new ArgumentNullException("value");
			}
			m_strTitle = value;
		}
	}

	public string Description
	{
		get
		{
			return m_strDescription;
		}
		set
		{
			m_strDescription = value;
		}
	}

	public SPPersistedCustomWebTemplate()
	{
	}

	internal SPPersistedCustomWebTemplate(SPPersistedObject parent, int globalCount, int tempId, string strTitle, string strDescription, string strTemplateImageFilepath, uint LocaleId)
		: base(strTitle + LocaleId.ToString(CultureInfo.InvariantCulture), parent)
	{
		m_globalId = globalCount;
		m_templateId = tempId;
		m_strTitle = strTitle;
		m_strDescription = strDescription;
		m_LocaleId = LocaleId;
		m_strFileName = strTemplateImageFilepath;
		m_strFileOnly = Path.GetFileName(m_strFileName);
		if (!File.Exists(strTemplateImageFilepath))
		{
			throw new SPException(SPResource.GetString("CannotParseWebTemplateFile", strTemplateImageFilepath));
		}
		m_templateImage = new SPPersistedFile(strTemplateImageFilepath, parent);
	}

	public override void Update()
	{
		bool wasCreated = base.WasCreated;
		try
		{
			if (!wasCreated)
			{
				TemplateImage.Update();
			}
		}
		catch (Exception)
		{
			throw new SPException(SPResource.GetString("DuplicateWebTemplate", FileName));
		}
		try
		{
			base.Update();
		}
		catch (Exception)
		{
			try
			{
				Delete();
			}
			catch (Exception)
			{
			}
			throw new SPException(SPResource.GetString("DuplicateWebTemplate2", Title, LocaleId));
		}
	}

	public override void Delete()
	{
		base.Delete();
		if (m_templateImage != null)
		{
			m_templateImage.Delete();
			m_templateImage = null;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string ToString()
	{
		string text = string.Format(CultureInfo.InvariantCulture, "{0} - %LCID%{1} - %GTID%{2} - %TMPLID%{3}", Title, LocaleId, Name, TemplateId);
		if (Description.Length > 0)
		{
			text += string.Format(CultureInfo.InvariantCulture, "\r\n     {0}", new object[1] { Description });
		}
		return text + string.Format(CultureInfo.InvariantCulture, "\r\n\r\n");
	}
}
