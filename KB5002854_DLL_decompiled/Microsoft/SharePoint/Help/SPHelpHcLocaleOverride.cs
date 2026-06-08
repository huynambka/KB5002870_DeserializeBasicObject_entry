using System;
using System.IO;
using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Help;

internal class SPHelpHcLocaleOverride
{
	internal class ConstantsHlo
	{
		public const string FileName = "hclocovr.xml";

		public const string RootNode = "HcLocaleOverride";

		public const string NodeRedirectToLcid = "RedirectToLcid";

		public const string AttribLcid = "Lcid";
	}

	private string m_sOvrFilePath;

	private string m_sOriginalLocaleNumId;

	private string m_sOverrideLocaleNumId;

	private Exception m_latestExcepn;

	public string OvrFilePath
	{
		get
		{
			return m_sOvrFilePath;
		}
		set
		{
			m_sOverrideLocaleNumId = null;
			m_sOvrFilePath = value;
			if (m_sOvrFilePath != null && !m_sOvrFilePath.EndsWith("\\"))
			{
				m_sOvrFilePath += "\\";
			}
		}
	}

	public string OvrFilePathLocale
	{
		get
		{
			if (OvrFilePath != null && OriginalLocaleNumId != null)
			{
				return OvrFilePath + OriginalLocaleNumId + "\\";
			}
			return null;
		}
	}

	public string OriginalLocaleNumId
	{
		get
		{
			return m_sOriginalLocaleNumId;
		}
		set
		{
			try
			{
				m_sOverrideLocaleNumId = null;
				Convert.ToInt32(value);
				Convert.ToUInt32(value);
				m_sOriginalLocaleNumId = value;
			}
			catch (Exception latestExcepn)
			{
				m_sOriginalLocaleNumId = null;
				m_latestExcepn = latestExcepn;
			}
		}
	}

	public string OverrideLocaleNumId => m_sOverrideLocaleNumId;

	public SPHelpHcLocaleOverride(string sOriginalLocaleNumId)
	{
		OriginalLocaleNumId = sOriginalLocaleNumId;
		ConstructorsAllCallThis();
	}

	private void SetOverrideLocaleNumId(string sLcid)
	{
		try
		{
			if (sLcid == null)
			{
				m_sOverrideLocaleNumId = null;
				return;
			}
			Convert.ToInt32(sLcid);
			Convert.ToUInt32(sLcid);
			m_sOverrideLocaleNumId = sLcid;
		}
		catch (Exception latestExcepn)
		{
			m_sOverrideLocaleNumId = null;
			m_latestExcepn = latestExcepn;
		}
	}

	private void ConstructorsAllCallThis()
	{
		OvrFilePath = SPUtility.GetCurrentGenericSetupPath("HCCab") + "\\";
	}

	public bool DetermineLcidOverride()
	{
		FileStream fileStream = null;
		XmlReader xmlReader = null;
		bool flag = false;
		try
		{
			SetOverrideLocaleNumId(null);
			string path = OvrFilePathLocale + "hclocovr.xml";
			if (File.Exists(path))
			{
				fileStream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
				xmlReader = XmlReader.Create(fileStream);
				while (xmlReader.Read())
				{
					xmlReader.MoveToContent();
					if (xmlReader.NodeType == XmlNodeType.None)
					{
						break;
					}
					if (XmlNodeType.Element == xmlReader.NodeType)
					{
						if ("HcLocaleOverride" == xmlReader.LocalName)
						{
							flag = true;
						}
						else
						{
							if (!("RedirectToLcid" == xmlReader.LocalName))
							{
								continue;
							}
							if (!flag)
							{
								break;
							}
							for (int i = 0; i < xmlReader.AttributeCount; i++)
							{
								xmlReader.MoveToAttribute(i);
								if (xmlReader.Name == "Lcid")
								{
									SetOverrideLocaleNumId(xmlReader.Value);
									break;
								}
							}
						}
					}
					else
					{
						xmlReader.Skip();
					}
				}
			}
		}
		catch (Exception latestExcepn)
		{
			SetOverrideLocaleNumId(null);
			m_latestExcepn = latestExcepn;
		}
		finally
		{
			fileStream?.Close();
			xmlReader?.Close();
		}
		if (OverrideLocaleNumId != null)
		{
			return true;
		}
		return false;
	}
}
