using System;
using Microsoft.Office.InfoPath.Server.Xml;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal class DocumentMetaInformation
{
	private string _absoluteDocumentLocation;

	private InfoPathXmlDocument _document;

	private DateTime _lastModifiedDateTime;

	private DocumentPIData _piData;

	private bool _saveDisabled;

	private string _absoluteSolutionLocation;

	private string _saveLocation;

	internal InfoPathXmlDocument Document => _document;

	internal DocumentPIData PIData
	{
		get
		{
			return _piData;
		}
		set
		{
			_piData = value;
		}
	}

	internal string AbsoluteDocumentLocation
	{
		get
		{
			return _absoluteDocumentLocation;
		}
		set
		{
			_absoluteDocumentLocation = value;
		}
	}

	internal DateTime LastModifiedDateTime
	{
		get
		{
			return _lastModifiedDateTime;
		}
		set
		{
			_lastModifiedDateTime = value;
		}
	}

	internal string SaveLocation
	{
		get
		{
			return _saveLocation;
		}
		set
		{
			_saveLocation = value;
		}
	}

	internal string AbsoluteSolutionLocation
	{
		get
		{
			return _absoluteSolutionLocation;
		}
		set
		{
			_absoluteSolutionLocation = value;
		}
	}

	internal bool SaveDisabled
	{
		get
		{
			return _saveDisabled;
		}
		set
		{
			_saveDisabled = value;
		}
	}

	internal DocumentMetaInformation(InfoPathXmlDocument document)
	{
		_document = document;
		_absoluteSolutionLocation = string.Empty;
		_absoluteDocumentLocation = string.Empty;
		_saveLocation = string.Empty;
	}
}
