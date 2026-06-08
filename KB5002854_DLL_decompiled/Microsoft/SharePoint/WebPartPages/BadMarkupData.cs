using System;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebPartPages;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class BadMarkupData
{
	private string m_representableWebPartType;

	private string m_errorMessage;

	private string m_errorDetails;

	private string m_designText;

	private string m_designTextPreamble;

	private string m_allRegisterDirectives;

	public string RepresentableWebPartType
	{
		get
		{
			return m_representableWebPartType;
		}
		set
		{
			m_representableWebPartType = value;
		}
	}

	public string ErrorMessage
	{
		get
		{
			return m_errorMessage;
		}
		set
		{
			m_errorMessage = value;
		}
	}

	public string ErrorDetails
	{
		get
		{
			return m_errorDetails;
		}
		set
		{
			m_errorDetails = value;
		}
	}

	public string DesignText
	{
		get
		{
			return m_designText;
		}
		set
		{
			m_designText = value;
		}
	}

	public string SourcePreamble
	{
		get
		{
			return m_designTextPreamble;
		}
		set
		{
			m_designTextPreamble = value;
		}
	}

	public string AllRegisterDirectives
	{
		get
		{
			return m_allRegisterDirectives;
		}
		set
		{
			m_allRegisterDirectives = value;
		}
	}

	public BadMarkupData()
	{
	}

	public BadMarkupData(Type representableWebPartType, string errorMessage, string errorDetails, string designText, string sourcePreamble, string allRegisterDirectives)
	{
		m_representableWebPartType = ((representableWebPartType != null) ? representableWebPartType.ToString() : string.Empty);
		m_errorMessage = ((errorMessage != null) ? errorMessage : string.Empty);
		m_errorDetails = ((errorDetails != null) ? errorDetails : string.Empty);
		m_designText = ((designText != null) ? designText : string.Empty);
		m_designTextPreamble = ((sourcePreamble != null) ? sourcePreamble : string.Empty);
		m_allRegisterDirectives = ((allRegisterDirectives != null) ? allRegisterDirectives : string.Empty);
	}

	public string ObtainOriginalSource()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(SourcePreamble);
		stringBuilder.Append(DesignText);
		return stringBuilder.ToString();
	}

	internal static BadMarkupData GetBadMarkupData(string badMarkupText)
	{
		StringReader input = new StringReader(badMarkupText);
		XmlSerializer xmlSerializer = new XmlSerializer(typeof(BadMarkupData));
		BadMarkupData badMarkupData = null;
		try
		{
			XmlReader xmlReader = XmlReader.Create(input, new XmlReaderSettings
			{
				XmlResolver = null
			});
			return (BadMarkupData)xmlSerializer.Deserialize(xmlReader);
		}
		catch (Exception)
		{
			return null;
		}
	}
}
