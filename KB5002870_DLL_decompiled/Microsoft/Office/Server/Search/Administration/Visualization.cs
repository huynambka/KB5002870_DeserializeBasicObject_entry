using System;
using System.IO;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[DataContract]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class Visualization
{
	private const int MaxNameLenth = 256;

	private string _Xsl;

	private string _Properties;

	private string _SampleData;

	private string _Name;

	[DataMember]
	public string Xsl
	{
		get
		{
			return _Xsl;
		}
		set
		{
			if (value == null || value == string.Empty)
			{
				_Xsl = value;
				return;
			}
			XmlDocument xmlDocument = new XmlDocument();
			StringReader stringReader = null;
			try
			{
				stringReader = new StringReader(value);
				using (XmlReader reader = XmlReader.Create(stringReader))
				{
					stringReader = null;
					xmlDocument.Load(reader);
				}
				_Xsl = value;
			}
			catch (XmlException ex)
			{
				ULS.SendTraceTag(1684827193u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Malformed XML in Xsl element - Exception : {0}", ex.ToString());
				throw;
			}
			finally
			{
				stringReader?.Close();
			}
		}
	}

	[DataMember]
	public string Properties
	{
		get
		{
			return _Properties;
		}
		set
		{
			if (value == null || value == string.Empty)
			{
				_Properties = value;
				return;
			}
			XmlDocument xmlDocument = new XmlDocument();
			StringReader stringReader = null;
			try
			{
				stringReader = new StringReader(value);
				using (XmlReader reader = XmlReader.Create(stringReader))
				{
					stringReader = null;
					xmlDocument.Load(reader);
				}
				_Properties = value;
			}
			catch (XmlException ex)
			{
				ULS.SendTraceTag(1684827440u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Malformed XML in Properties element - Exception : {0}", ex.ToString());
				throw;
			}
			finally
			{
				stringReader?.Close();
			}
		}
	}

	[DataMember]
	public string SampleData
	{
		get
		{
			return _SampleData;
		}
		set
		{
			if (value == null || value == string.Empty)
			{
				_SampleData = value;
				return;
			}
			XmlDocument xmlDocument = new XmlDocument();
			StringReader stringReader = null;
			try
			{
				stringReader = new StringReader(value);
				using (XmlReader reader = XmlReader.Create(stringReader))
				{
					stringReader = null;
					xmlDocument.Load(reader);
				}
				_SampleData = value;
			}
			catch (XmlException ex)
			{
				ULS.SendTraceTag(1684827441u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Malformed XML in SampleData element - Exception : {0}", ex.ToString());
				throw;
			}
			finally
			{
				stringReader?.Close();
			}
		}
	}

	[DataMember]
	public string Name
	{
		get
		{
			return _Name;
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				throw new ArgumentNullException("Name");
			}
			if (value.Length > 256)
			{
				throw new ArgumentOutOfRangeException("Name");
			}
			_Name = value;
		}
	}

	public Visualization(string name)
	{
		Name = name;
	}

	internal Visualization(string name, string xsl, string properties, string sampledata, bool nocheck)
	{
		if (nocheck)
		{
			_Name = name;
			_Xsl = xsl;
			_Properties = properties;
			_SampleData = sampledata;
		}
		else
		{
			Name = name;
			Xsl = xsl;
			Properties = properties;
			SampleData = sampledata;
		}
	}

	public Visualization(string name, string xsl, string properties, string sampledata)
	{
		Name = name;
		Xsl = xsl;
		Properties = properties;
		SampleData = sampledata;
	}
}
