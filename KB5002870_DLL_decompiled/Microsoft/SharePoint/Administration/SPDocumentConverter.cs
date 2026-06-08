using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("26EED503-127D-496b-9712-0BE99B799ED6")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPDocumentConverter : SPPersistedObject
{
	[Persisted]
	private Guid m_transformerId = Guid.Empty;

	[Persisted]
	private bool m_fDisplayInUI = true;

	[Persisted]
	private int m_nTimeout = 300;

	[Persisted]
	private int m_cRetries = 3;

	[Persisted]
	private int m_nMaxFileSize = NoFileSizeLimit;

	private CultureInfo m_ci = CultureInfo.InvariantCulture;

	private static int _MinTimeout = 3;

	private static int _MaxTimeout = 1800;

	private static int _MinFileSize = 1;

	private static int _MaxFileSize = 999999;

	private static int _NoFileSizeLimit = -1;

	private static int _MaxRetries = 5;

	private static string _DefaultTransformUIPage = "DocTrans.aspx";

	private SPDocumentConverterElement m_dce;

	public static int MinAllowedTimeout => _MinTimeout;

	public static int MaxAllowedTimeout => _MaxTimeout;

	public static int MinAllowedFileSize => _MinFileSize;

	public static int MaxAllowedFileSize => _MaxFileSize;

	public static int NoFileSizeLimit => _NoFileSizeLimit;

	public static int MinAllowedRetries => 0;

	public static int MaxAllowedRetries => _MaxRetries;

	public static string DefaultTransformUIPage => _DefaultTransformUIPage;

	public Guid ConverterId
	{
		get
		{
			return m_transformerId;
		}
		set
		{
			m_transformerId = value;
		}
	}

	public override string DisplayName => DCE.Name;

	public string ConvertFrom => DCE.From;

	public string ConvertTo => DCE.To;

	public string App => DCE.App;

	public string ConverterUIPage
	{
		get
		{
			if (string.IsNullOrEmpty(DCE.ConverterUIPage))
			{
				return DefaultTransformUIPage;
			}
			return DCE.ConverterUIPage;
		}
	}

	public string ConverterSpecificSettingsUI => DCE.ConverterSpecificSettingsUI;

	public string ConverterSettingsForContentType => DCE.ConverterSettingsForContentType;

	public bool DisplayInUI
	{
		get
		{
			return m_fDisplayInUI;
		}
		set
		{
			m_fDisplayInUI = value;
		}
	}

	public int Timeout
	{
		get
		{
			return m_nTimeout;
		}
		set
		{
			if (value < MinAllowedTimeout || value > MaxAllowedTimeout)
			{
				throw new ArgumentException(SPResource.GetString("DocTransOMInvalidTimeout", MinAllowedTimeout, MaxAllowedTimeout));
			}
			m_nTimeout = value;
		}
	}

	public int Retries
	{
		get
		{
			return m_cRetries;
		}
		set
		{
			if (value < MinAllowedRetries || value > MaxAllowedRetries)
			{
				throw new ArgumentException(SPResource.GetString("DocTransOMInvalidRetries", MinAllowedRetries, MaxAllowedRetries));
			}
			m_cRetries = value;
		}
	}

	public int MaxFileSize
	{
		get
		{
			return m_nMaxFileSize;
		}
		set
		{
			if (value != NoFileSizeLimit && (value < MinAllowedFileSize || value > MaxAllowedFileSize))
			{
				throw new ArgumentException(SPResource.GetString("DocTransOMInvalidMaxFileSize", MinAllowedFileSize, MaxAllowedFileSize));
			}
			m_nMaxFileSize = value;
		}
	}

	public CultureInfo LanguageCulture
	{
		get
		{
			return m_ci;
		}
		set
		{
			if (m_dce != null && m_ci != value)
			{
				m_dce = null;
			}
			m_ci = value;
		}
	}

	private SPDocumentConverterElement DCE
	{
		get
		{
			if (m_dce == null)
			{
				SPElementProvider sPElementProvider = new SPElementProvider();
				List<SPDocumentConverterElement> list = sPElementProvider.QueryForDocumentConverters(base.Parent as SPWebApplication);
				if (list != null)
				{
					foreach (SPDocumentConverterElement item in list)
					{
						if (!(new Guid(item.Id) == ConverterId))
						{
							continue;
						}
						if (LanguageCulture != CultureInfo.InvariantCulture)
						{
							SPElementDefinitionCollection elementDefinitions = item.FeatureDefinition.GetElementDefinitions(LanguageCulture);
							foreach (SPElementDefinition item2 in (IEnumerable)elementDefinitions)
							{
								if (item2 is SPDocumentConverterElement sPDocumentConverterElement && new Guid(sPDocumentConverterElement.Id) == ConverterId)
								{
									m_dce = sPDocumentConverterElement;
									break;
								}
							}
						}
						else
						{
							m_dce = item;
						}
						break;
					}
				}
			}
			return m_dce;
		}
	}

	public static bool ValidateTimeout(int Time)
	{
		if (Time >= MinAllowedTimeout)
		{
			return Time <= MaxAllowedTimeout;
		}
		return false;
	}

	public static bool ValidateRetries(int RetryCount)
	{
		if (RetryCount >= MinAllowedRetries)
		{
			return RetryCount <= MaxAllowedRetries;
		}
		return false;
	}

	public static bool ValidateFileSize(int Size)
	{
		if (Size >= MinAllowedFileSize)
		{
			return Size <= MaxAllowedFileSize;
		}
		return false;
	}

	public SPDocumentConverter()
	{
	}

	public SPDocumentConverter(Guid id, string name, SPPersistedObject parent)
		: base(name, parent, id)
	{
	}

	public bool SupportsFile(string fileName)
	{
		if (fileName == null)
		{
			return false;
		}
		string text = Path.GetExtension(fileName).ToLower(CultureInfo.InvariantCulture);
		if (text.StartsWith("."))
		{
			text = text.Substring(1, text.Length - 1);
		}
		return text == ConvertFrom;
	}
}
