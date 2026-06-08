using System;
using System.Collections.Generic;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal sealed class HostInformation : IBinarySerializable
{
	private bool _isFormServerHosted;

	private bool _isMobile;

	private bool _hasCloseHandler;

	private bool _hasSubmitToHostHandler;

	private bool _loadedFromXmlDocument;

	private string _xmlLocation = string.Empty;

	private string _xsnLocation = string.Empty;

	private string _saveLocation = string.Empty;

	private string _absoluteSolutionLocation = string.Empty;

	private string _urlToNavigateOnClose = string.Empty;

	private string _formID = string.Empty;

	private List<string> _pendingSubmitToHost;

	private List<string> _pendingNotifyHost;

	private bool _showHeader;

	private bool _showFooter;

	private Uri _dataConnectionBaseUri;

	private bool _isVisible;

	private bool _providesWebPartData;

	private bool _webPartDetailsForm;

	private bool _isListItemMode;

	private bool _listIsDisplayPage;

	private bool _listIsFullPageForm;

	internal List<string> PendingSubmitToHost => _pendingSubmitToHost;

	internal List<string> PendingNotifyHost => _pendingNotifyHost;

	internal bool ShowHeader
	{
		get
		{
			return _showHeader;
		}
		set
		{
			_showHeader = value;
		}
	}

	internal bool ShowFooter
	{
		get
		{
			return _showFooter;
		}
		set
		{
			_showFooter = value;
		}
	}

	internal bool LoadedFromXmlDocument
	{
		get
		{
			return _loadedFromXmlDocument;
		}
		set
		{
			_loadedFromXmlDocument = value;
		}
	}

	internal bool NeedPostback
	{
		get
		{
			if (!HasCloseHandler)
			{
				return HasSubmitToHostHandler;
			}
			return true;
		}
	}

	internal bool HasSubmitToHostHandler
	{
		get
		{
			return _hasSubmitToHostHandler;
		}
		set
		{
			_hasSubmitToHostHandler = value;
		}
	}

	internal bool IsFormServerHosted
	{
		get
		{
			return _isFormServerHosted;
		}
		set
		{
			_isFormServerHosted = value;
		}
	}

	internal bool IsMobile
	{
		get
		{
			return _isMobile;
		}
		set
		{
			_isMobile = value;
		}
	}

	internal bool HasCloseHandler
	{
		get
		{
			return _hasCloseHandler;
		}
		set
		{
			_hasCloseHandler = value;
		}
	}

	internal string XmlLocation
	{
		get
		{
			return _xmlLocation;
		}
		set
		{
			_xmlLocation = value;
		}
	}

	internal string XsnLocation
	{
		get
		{
			return _xsnLocation;
		}
		set
		{
			_xsnLocation = value;
		}
	}

	internal Uri DataConnectionBaseUri
	{
		get
		{
			return _dataConnectionBaseUri;
		}
		set
		{
			_dataConnectionBaseUri = value;
		}
	}

	internal bool IsVisible
	{
		get
		{
			return _isVisible;
		}
		set
		{
			_isVisible = value;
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

	internal string FormID
	{
		get
		{
			return _formID;
		}
		set
		{
			_formID = value;
		}
	}

	internal bool ProvidesWebPartData
	{
		get
		{
			return _providesWebPartData;
		}
		set
		{
			_providesWebPartData = value;
		}
	}

	internal bool WebPartDetailsForm
	{
		get
		{
			return _webPartDetailsForm;
		}
		set
		{
			_webPartDetailsForm = value;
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

	internal string UrlToNavigateOnClose
	{
		get
		{
			return _urlToNavigateOnClose;
		}
		set
		{
			_urlToNavigateOnClose = value;
		}
	}

	internal bool IsListItemPage => _isListItemMode;

	internal bool IsFullPageForm => _listIsFullPageForm;

	internal bool ListIsDisplayPage => _listIsDisplayPage;

	internal bool ReadOnlyRendering { get; set; }

	internal HostInformation()
	{
		_pendingSubmitToHost = new List<string>();
		_pendingNotifyHost = new List<string>();
		_showHeader = true;
		_showFooter = true;
	}

	internal HostInformation(EnhancedBinaryReader reader)
	{
		Initialize(reader);
	}

	internal void Initialize(EnhancedBinaryReader reader)
	{
		_pendingSubmitToHost = new List<string>();
		_pendingNotifyHost = new List<string>();
		_isFormServerHosted = reader.ReadBoolean();
		_isMobile = reader.ReadBoolean();
		_hasCloseHandler = reader.ReadBoolean();
		_hasSubmitToHostHandler = reader.ReadBoolean();
		_xmlLocation = reader.ReadString();
		_xsnLocation = reader.ReadString();
		_saveLocation = reader.ReadString();
		_urlToNavigateOnClose = reader.ReadString();
		_absoluteSolutionLocation = reader.ReadString();
		_formID = reader.ReadString();
		_providesWebPartData = reader.ReadBoolean();
		_webPartDetailsForm = reader.ReadBoolean();
		reader.ReadList(_pendingSubmitToHost);
		reader.ReadList(_pendingNotifyHost);
		_showHeader = reader.ReadBoolean();
		_showFooter = reader.ReadBoolean();
		string text = reader.ReadStringOrNull();
		if (!string.IsNullOrEmpty(text))
		{
			_dataConnectionBaseUri = new Uri(text);
		}
		_isVisible = reader.ReadBoolean();
		_isListItemMode = reader.ReadBoolean();
		_listIsDisplayPage = reader.ReadBoolean();
		_listIsFullPageForm = reader.ReadBoolean();
		ReadOnlyRendering = reader.ReadBoolean();
	}

	void IBinarySerializable.Serialize(EnhancedBinaryWriter writer)
	{
		writer.Write(_isFormServerHosted);
		writer.Write(_isMobile);
		writer.Write(_hasCloseHandler);
		writer.Write(_hasSubmitToHostHandler);
		writer.Write(_xmlLocation);
		writer.Write(_xsnLocation);
		writer.Write(_saveLocation);
		writer.Write(_urlToNavigateOnClose);
		writer.Write(_absoluteSolutionLocation);
		writer.Write(_formID);
		writer.Write(_providesWebPartData);
		writer.Write(_webPartDetailsForm);
		writer.WriteList(_pendingSubmitToHost);
		writer.WriteList(_pendingNotifyHost);
		writer.Write(_showHeader);
		writer.Write(_showFooter);
		writer.WriteStringOrNull((_dataConnectionBaseUri == null) ? null : _dataConnectionBaseUri.AbsoluteUri);
		writer.Write(_isVisible);
		writer.Write(_isListItemMode);
		writer.Write(_listIsDisplayPage);
		writer.Write(_listIsFullPageForm);
		writer.Write(ReadOnlyRendering);
	}

	internal void SetListItemEditing(bool isDisplayPage, bool listIsFullPageForm)
	{
		_isListItemMode = true;
		_listIsDisplayPage = isDisplayPage;
		_listIsFullPageForm = listIsFullPageForm;
	}

	internal void SetListItemEditing(HostInformation other)
	{
		_isListItemMode = other._isListItemMode;
		_listIsDisplayPage = other._listIsDisplayPage;
		_listIsFullPageForm = other._listIsFullPageForm;
		ReadOnlyRendering = other.ReadOnlyRendering;
	}

	internal void Render(ScriptWriter writer)
	{
		writer.WriteStartArray();
		writer.WriteValue(_loadedFromXmlDocument ? "1" : "0");
		writer.WriteValue(_xmlLocation);
		writer.WriteValue(_xsnLocation);
		writer.WriteValue(_saveLocation);
		writer.WriteValue(_absoluteSolutionLocation);
		writer.WriteValue(_urlToNavigateOnClose);
		writer.WriteValue(_isFormServerHosted ? 1 : 0);
		writer.WriteValue(_isMobile ? 1 : 0);
		writer.WriteValue(_formID);
		writer.WriteValue(_providesWebPartData ? 1 : 0);
		writer.WriteValue(IsListItemPage);
		writer.WriteEndArray();
	}
}
