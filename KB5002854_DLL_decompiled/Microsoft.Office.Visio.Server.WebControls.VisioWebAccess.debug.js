function ULSMyw(){var o=new Object;o.ULSTeamName="Visio Server";o.ULSFileName="VisioWebAccess.debug.js";return o;}
function ULSRwO(){ULSMyw:;var o=new Object;o.ULSTeamName="Visio Server";o.ULSFileName="VisioWebAccess.js";return o;}
var OffSwitch={__namespace:true};OffSwitch_module_def();function OffSwitch_module_def(){ULSMyw:;ULSRwO:;OffSwitch.IsActive=a;function a(f){ULSMyw:;ULSRwO:;var a=window.g_SPOffSwitches,b=null,c=true;if(a==null){var e=window._spPageContextInfo;b=e==null?null:e.killSwitches;if(b!=null&&!b.hasOwnProperty("2625010B-67AA-49D2-B302-A12D0281E865"))a=b}if(a!=null&&!a.hasOwnProperty("DA1F7C1B-A819-4265-BD85-6D15C304CFDC"))c=false;var d;d=a==null?c:a.hasOwnProperty(f);return d}}; 
var MSOJS;
if (typeof MSOJS == "undefined")
	MSOJS = {};

window["MSOJS"] = MSOJS;

MSOJS.ClientUtils = (function ()
{ULSMyw:;ULSRwO:;
	// ActiveX Prog Ids
	var O15ProgId = "SharePoint.OpenDocuments.5";
	var O14ProgId = "SharePoint.OpenDocuments.4";
	var O12ProgId = "SharePoint.OpenDocuments.3";
	var O11ProgId = "SharePoint.OpenDocuments.2";

	// Constants for the Mac plugins and Firefox plugin
	var NpapiPluginMimeType = "application/x-sharepoint";
	var MacWebKitPluginMimeType = "application/x-sharepoint-webkit";
	var MacProtocolHandlerPluginMimeType = "application/x-sharepoint-protocolhandler";
	var MacWebKitProtocolHandlerPluginMimeType = "application/x-sharepoint-webkit-protocolhandler";
	var MacOfficeLivePluginMimeType = "application/officelive";
	var PluginDomElementId = "npSharePointPlugin";

	var WLSIAProgId = "IDBHO.IDBHOCtrl";

	// The progId used by the WSS OpenDocuments control to open the OneNote application
	var OneNoteProgId = "OneNote.Notebook";

	// Protocol Handler commands
	var ViewProtocolHandlerCommand = "ofv|";
	var CoauthProtocolHandlerCommand = "ofc|";
	var EditProtocolHandlerCommand = "ofe|";
	var UrlProtocolHandlerParameter = "u|";
	var RichClientLorCorrelationParameter = "|f|";
	var RichClientLorCorrelationName = "wdLOR";

	// Roaming Apps constants
	var RoamingActiveXProgId = "RoamingOfficeActiveX.RoamingOffice";
	var RoamingNPAPIMimeType = "application/x-vnd.officeondemand";
	var RoamingProtocol = "office:";
	var X86RootUrl = "";
	var FirefoxExtensionUrl = "";
	var ControlInstallerUrl = "";

	var _successCallback;
	var _failureCallback;
	var _roamingSuccessCallback;
	var _roamingFailureCallback;
	var /*@dynamic*/_params;
	var _ntVersionChecked;
	var _ntVersion;
	var _wpVersionChecked;
	var _wpVersion;

	//Remove: x64RootUrl
	function InitUrls(x86RootUrl, controlInstallerUrl, firefoxExtensionUrl)
	{ULSMyw:;ULSRwO:;
		X86RootUrl = x86RootUrl;
		FirefoxExtensionUrl = firefoxExtensionUrl;
		ControlInstallerUrl = controlInstallerUrl;
	}

	/* Determines the mode in which mode we will open the document. This value is passed to the ActiveX/Plugin */
	var OpenDocumentMode =
	{
		'ReadWrite': 0,
		'ReadOnly': 1,
		'WriteOnly': 2,
		'ForceCheckout': 3,
		'WriteLocalCopy': 4
	};

	/* Determines different options while opening a document */
	var OpenDocumentOptions =
	{
		'None': 0x00,
		'CheckoutRequired': 0x01,
		'O14Only': 0x02,
		'HostIsEditOnly': 0x04,
		'O12UpOnly': 0x08,
		'SkipProtocolHandler': 0x10,
		'NoProtocolHandlerFallback': 0x20
	};

	/* Result of the Open Document attempt */
	var OpenDocumentFailureType =
	{
		'None': 0,
		'Failed': 1,
		'Unattempted': 2,
		'LauncherNeeded': 3,
		'ControlNeeded': 4,
		'PopupBlocked': 5
	};

	/* Different controls we can use to Open in Client */
	var OpenDocumentControl =
	{
		'Unknown': 0,
		'NpapiPlugin': 1,
		'O10ActiveX': 2,
		'O11ActiveX': 3,
		'O12ActiveX': 4,
		'O14ActiveX': 5,
		'ProtocolHandler': 6,
		'RoamingActiveX': 7,
		'RoamingFFExtension': 8,
		'RoamingProtocolHandler': 9,
		'O15ActiveX': 10
	};

	var OfficeApplication =
	{
		'Unknown': 0,
		'Excel': 1,
		'OneNote': 2,
		'PowerPoint': 3,
		'Visio': 4,
		'Word': 5,
		'Project': 6,
		'Publisher': 7,
		'Infopath': 8,
		'Access': 9
	};

	/***** BROWSER UTILS *****/

	/* Determines if the client is a supported Mac Browser */
	function IsSupportedBrowserForMacPlugin()
	{ULSMyw:;ULSRwO:;
		return IsMac() && (IsFirefox3Up() || IsSafari3Up());
	}

	/* Determines if this client supports the NPAPI Plugin */
	function SupportsOpenInClientNpapiPlugin()
	{ULSMyw:;ULSRwO:;
		return IsFirefox3Up();
	}

	/* Determines if this client supports ActiveX controls */
	function SupportsActiveX()
	{ULSMyw:;ULSRwO:;
		return ("ActiveXObject" in window) && !IsWindowsPhone();
	}

	/* Determines if this client supports the Roaming Apps */
	function SupportsRoamingApps()
	{ULSMyw:;ULSRwO:;
		return IsWindows7Up() && !IsArm() && (IsInternetExplorer() || IsFirefox3Up() || IsChrome());
	}

	/* Determines if this client is runing on a Windows PC */
	function IsWindows()
	{ULSMyw:;ULSRwO:;
		return window.navigator.userAgent.indexOf("Windows") >= 0;
	}

	/* Determines if this client is runing on a Windows Phone */
	function IsWindowsPhone()
	{ULSMyw:;ULSRwO:;
		return window.navigator.userAgent.indexOf("Windows Phone") >= 0;
	}

	function CheckWindowsNTVersion()
	{ULSMyw:;ULSRwO:;
		if (Boolean(_ntVersionChecked))
			return;

		_ntVersionChecked = true;
		_ntVersion = GetWindowsVersion('Windows NT');
	}

	function CheckWindowsPhoneVersion()
	{ULSMyw:;ULSRwO:;
		if (Boolean(_wpVersionChecked))
			return;

		_wpVersionChecked = true;
		_wpVersion = GetWindowsVersion('Windows Phone');
	}

	function GetWindowsVersion(regexPrefix)
	{ULSMyw:;ULSRwO:;
		var ntVersionRegex = new RegExp(regexPrefix + '\\s+(\\d+(\\.\\d*)?)');
		var result = ntVersionRegex.exec(window.navigator.userAgent);
		var version = -1;
		if (result != null && result.length >= 2)
		{
			version = parseFloat(result[1]);
			if (isNaN(version))
			{
				version = -1;
			}
		}

		return version;
	}

	function IsWindows7Up()
	{ULSMyw:;ULSRwO:;
		CheckWindowsNTVersion();
		return _ntVersion >= 6.1;
	}

	function IsWindowsPhone8Up()
	{ULSMyw:;ULSRwO:;
		CheckWindowsPhoneVersion();
		return _wpVersion >= 8.0;
	}

	/* Determines if this client is runing on Arm */
	function IsArm()
	{ULSMyw:;ULSRwO:;
		return window.navigator.userAgent.indexOf("ARM;") >= 0;
	}

	/* Determines if the browser supports Launch Uri*/
	function SupportsUriNavigation()
	{ULSMyw:;ULSRwO:;
		// Although IE on Windows Phone defines this function it doesn't work.
		return (typeof navigator['msLaunchUri'] == "function") && !IsWindowsPhone() && !IsChromeAndroid() && !IsEdge();
	}

	/* Determines if we should show dialog after OIC in browser*/
	function ShouldShowDialog()
	{ULSMyw:;ULSRwO:;
		return !IsWindowsPhone();
	}

	/* Determines if this client is runing on a Mac */
	function IsMac()
	{ULSMyw:;ULSRwO:;
		return window.navigator.userAgent.indexOf("Macintosh") >= 0;
	}

	function IsIOS()
	{ULSMyw:;ULSRwO:;
		return window.navigator.userAgent.indexOf("iPhone") >= 0 || window.navigator.userAgent.indexOf("iPad") >= 0;
	}

	/* Determines if this client is runing on PPC Mac */
	function IsPpcMac()
	{ULSMyw:;ULSRwO:;
		return window.navigator.userAgent.indexOf("PPC Mac") >= 0;
	}

	function IsEdge()
	{ULSMyw:;ULSRwO:;
		return window.navigator.userAgent.indexOf("Edge/") >= 0;
	}

	function IsInternetExplorer()
	{ULSMyw:;ULSRwO:;
		return window.navigator.userAgent.indexOf(" MSIE ") >= 0 ||
			window.navigator.userAgent.indexOf("Trident/") >= 0;
	}

	function IsInternetExplorer8()
	{ULSMyw:;ULSRwO:;
		if (!IsInternetExplorer())
			return false;

		return window.document.documentMode == 8;
	}

	/* Determines if this client is Firefox */
	function IsFirefox()
	{ULSMyw:;ULSRwO:;
		return window.navigator.userAgent.indexOf(" Firefox/") >= 0;
	}

	/* Determines if this client is a WebKit client */
	function IsWebKit()
	{ULSMyw:;ULSRwO:;
		return window.navigator.userAgent.indexOf(" AppleWebKit/") >= 0;
	}

	/* Determines if this client is a Chrome */
	function IsChrome()
	{ULSMyw:;ULSRwO:;
		var userAgent = window.navigator.userAgent.toLowerCase();
		return userAgent.indexOf("chrome") >= 0;
	}

	/* Determines if this client is Chrome on Android */
	function IsChromeAndroid()
	{ULSMyw:;ULSRwO:;
		var userAgent = window.navigator.userAgent.toLowerCase();
		return userAgent.indexOf("android") >= 0 && userAgent.indexOf("chrome") >= 0;
	}

	/* Determines if this client is at least Firefox 3 */
	function IsFirefox3Up()
	{ULSMyw:;ULSRwO:;
		return GetFirefoxVersion() >= 3;
	}

	/* Determines if this client is at least Safari 3 */
	function IsSafari3Up()
	{ULSMyw:;ULSRwO:;
		return GetSafariVersion() >= 3;
	}

	/* Gets the version of this browser if it's Firefox */
	function GetFirefoxVersion()
	{ULSMyw:;ULSRwO:;
		if (IsFirefox())
		{
			return ParseVersionAfterString("firefox/");
		}

		return 0;
	}

	/* Gets the version of this browser if it's Safari */
	function GetSafariVersion()
	{ULSMyw:;ULSRwO:;
		if (IsWebKit())
		{
			return ParseVersionAfterString("version/");
		}

		return 0;
	}

	/* Parses the int version found after the given string in the User Agent String */
	function ParseVersionAfterString(versionString)
	{ULSMyw:;ULSRwO:;
		var userAgent = window.navigator.userAgent.toLowerCase();
		var iVersion = userAgent.indexOf(versionString);
		if (iVersion >= 0)
		{
			var iStart = iVersion + versionString.length;
			var iEnd = userAgent.length;
			return parseInt(userAgent.substring(iStart, iEnd));
		}

		return 0;
	}

	/* Launches the given protocol handler url.
	Callback signatures:
	void OnSuccessCallback();
	void OnFailureCallback(); */
	function LaunchProtocolHandlerUrl(url, onSuccessCallback, onFailureCallback, silentExternalHandler)
	{ULSMyw:;ULSRwO:;
		// When silentExternalHandler is set to true, we will not trigger external handler and return success directly
		if(!!silentExternalHandler && onSuccessCallback != null)
		{
			onSuccessCallback();
			return;
		}
		
		if (SupportsUriNavigation())
		{
			navigator['msLaunchUri'](url, onSuccessCallback, onFailureCallback);
		}
		else if (SupportsIframeNavigation())
		{
			NavigateToUrlInFrame(url, onSuccessCallback, onFailureCallback);
		}
		else
		{
			NavigateToUrlUsingClickingOnATag(url, onSuccessCallback, onFailureCallback);
		}
	}

	function SupportsIframeNavigation()
	{ULSMyw:;ULSRwO:;
		return !IsChrome() && !IsIOS() || IsEdge();
	}

	/* Navigate to the given url by creating an <a> tag and calling click() on it. */
	function NavigateToUrlUsingClickingOnATag(url, onSuccessCallback, onFailureCallback)
	{ULSMyw:;ULSRwO:;
		var linkId = "OICLinkTag";
		var link = document.getElementById(linkId);
		if (link == null)
		{
			link = document.createElement('a');
			link.id = linkId;
			link.style.visibility = 'hidden';
			link.href = "";
			link.target = "_top";
			document.body.appendChild(link);

			// Stop propagation such that no one (e.g. EventInputManager) can intercept and cancel this click
			if (link.addEventListener != null)
			{
				link.addEventListener(
					"click",
					function(/*@dynamic*/e)
					{
						if (e.stopPropagation != null)
						{
							e.stopPropagation();
						}
					},
					false /*capture*/);
			}
		}

		try
		{
			link.href = url;
			link.click();
		}
		catch (e)
		{
			if (onFailureCallback != null)
				onFailureCallback();

			return;
		}

		if (onSuccessCallback != null)
			onSuccessCallback();
	}

	/* Navigate to the given url in an iframe, useful to launch downloads and protocol handler urls */
	function NavigateToUrlInFrame(url, onSuccessCallback, onFailureCallback)
	{ULSMyw:;ULSRwO:;
		var frameId = "OICFrame";
		var frame = document.getElementById(frameId);
		if (frame == null)
		{
			frame = document.createElement('iframe');
			frame.className = 'ObjectInDialog';
			frame.style.visibility = 'hidden';
			frame.src = "about:blank";
			document.body.appendChild(frame);

			// OM:1051147 - When loading a page from a bookmark, IE will try to restore
			// iframes to their previous state if they are added to the DOM (even by JavaScript)
			// with an ID that was previously known when creating that bookmark.
			frame.id = frameId;
		}

		try
		{
			frame.contentWindow.location.href = url;
		}
		catch (e)
		{
			if (onFailureCallback != null)
				onFailureCallback();

			return;
		}

		if (onSuccessCallback != null)
			onSuccessCallback();
	}

	function SkipProtocolHandler(/*@dynamic*/params)
	{
		return ((params['Options'] & OpenDocumentOptions['SkipProtocolHandler']) != 0) ||
			IsInternetExplorer8();
	}

	function IsMacProtocolHandlerClient( /*@dynamic*/params)
	{
		return IsMac() &&
			(params['Application'] == OfficeApplication['OneNote'] || /* OneNote in Mac only supports Open In Client through protocol handlers*/
			IsPluginInstalled(MacProtocolHandlerPluginMimeType, false /* checkIsEnabled */) ||
			IsPluginInstalled(MacWebKitProtocolHandlerPluginMimeType, false /* checkIsEnabled */));
	}

	/* Determines if we should use the protocol handler method from this client */
	function ShouldUseProtocolHandler(/*@dynamic*/params)
	{
		if (SkipProtocolHandler(params))
			return false;

		if (IsMacProtocolHandlerClient(params))
			return true;

		if (SupportsUriNavigation())
			return true;

		if (IsChromeAndroid())
			return true;

		return !CanDetermineOfficeVersion() || OfficeVersionInstalled() >= 15;
	}

	/* Determines if we should use the NPAPI Plugin in this client */
	function ShouldUseNpapiPlugin()
	{ULSMyw:;ULSRwO:;
		return IsSupportedBrowserForMacPlugin() || SupportsOpenInClientNpapiPlugin();
	}

	/***** PRIVATE METHODS *****/

	function IsReadMode(mode)
	{ULSMyw:;ULSRwO:;
		return mode === OpenDocumentMode['ReadOnly'] || mode === OpenDocumentMode['ReadWrite'];
	}

	function OpenDocumentWithO15ActiveX(documentUrl, mode, options, progId)
	{ULSMyw:;ULSRwO:;
		try
		{
			// Try the Office 15 version of the control.
			var /*@dynamic*/ax = new ActiveXObject(O15ProgId);
			if (ax)
			{
				return ax['ViewDocument3'](window.self, documentUrl, mode, progId);
			}
		}
		catch (e) { }

		return false;
	}

	/* Attempts to instantiate a SharePoint ActiveX control and use it to open the document.
	* documentUrl: The URL to the document to open
	* mode: An OpenDocumentMode that specifies the way that the document should be opened
	* options: Contains different options to control the behavior of Open in Client
	* progId: The progId of the Office application to use to open this document.
	*	  If not specified, the progId will be determined based on the file extension of documentUrl.
	*/
	function OpenDocumentWithActiveX(documentUrl, mode, options, progId)
	{ULSMyw:;ULSRwO:;
		var /*@dynamic*/ax;
		var success;

		try
		{
			// Try the Office 14 version of the control.
			ax = new ActiveXObject(O14ProgId);
			if (ax)
			{
				success = ax['ViewDocument3'](window.self, documentUrl, mode, progId);

				if (success)
				{
					ExecuteSuccessCallback(OpenDocumentControl['O14ActiveX']);
					return OpenDocumentFailureType['None'];
				}
				else
				{
					return OpenDocumentFailureType['Failed'];
				}
			}
		}
		catch (e) { }

		// If they've asked for O14 only then we can give up.
		if (OpenDocumentOptions['O14Only'] === (options & OpenDocumentOptions['O14Only']))
		{
			return OpenDocumentFailureType['Unattempted'];
		}

		try
		{
			// Try the Office 12 version of the control.
			ax = new ActiveXObject(O12ProgId);
			if (ax)
			{
				success = ax['ViewDocument3'](window.self, documentUrl, mode, progId);

				if (success)
				{
					ExecuteSuccessCallback(OpenDocumentControl['O12ActiveX']);
					return OpenDocumentFailureType['None'];
				}
				else
				{
					return OpenDocumentFailureType['Failed'];
				}
			}
		}
		catch (e) { }

		// If they've asked for O12Up only then we can give up.
		if (OpenDocumentOptions['O12UpOnly'] === (options & OpenDocumentOptions['O12UpOnly']))
		{
			return OpenDocumentFailureType['Unattempted'];
		}

		try
		{
			// Try the Office 11 version of the control
			ax = new ActiveXObject(O11ProgId);
			if (ax)
			{
				if (IsReadMode(mode))
					success = ax['ViewDocument2'](window.self, documentUrl, progId);
				else
					success = ax['EditDocument2'](window.self, documentUrl, progId);

				if (success)
				{
					ExecuteSuccessCallback(OpenDocumentControl['O11ActiveX']);
					return OpenDocumentFailureType['None'];
				}
				else
				{
					return OpenDocumentFailureType['Failed'];
				}
			}
		}
		catch (e) { }

		return OpenDocumentFailureType['Unattempted'];
	}

	/* Attempts to instantiate the Safari/Firefox plugin and use it to open the document.
	* documentUrl: The URL to the document to open
	* mode: An OpenDocumentMode that specifies the way that the document should be opened
	* progId: The progId of the Office application to use to open this document.
	*	  If not specified, the progId will be determined based on the file extension of documentUrl.
	*/
	function OpenDocumentWithPlugin(documentUrl, mode, progId)
	{ULSMyw:;ULSRwO:;
		var /*@dynamic*/plugin = GetPlugin();
		if (plugin == null)
		{
			return OpenDocumentFailureType['Unattempted'];
		}

		var success = false;
		try
		{
			// Open using ViewDocument3, which is supported by the O12 and O14 version of the control.
			success = plugin['ViewDocument3'](window.self, documentUrl, mode, progId);
		}
		catch (e) { }

		if (!success)
		{
			try
			{
				// Try the Office 11 version of the control.
				if (IsReadMode(mode))
					success = plugin['ViewDocument2'](window.self, documentUrl, progId);
				else
					success = plugin['EditDocument2'](window.self, documentUrl, progId);
			}
			catch (e) { }
		}

		if (success)
		{
			ExecuteSuccessCallback(OpenDocumentControl['NpapiPlugin']);
			return OpenDocumentFailureType['None'];
		}
		else
		{
			return OpenDocumentFailureType['Failed'];
		}
	}

	/* Launches a new window to open the given document using the protocol handler */
	function SetupOpenDocumentWithProtocolHandler(app, documentUrl, mode, omitProtocolHandlerParameters, protocolHandler)
	{ULSMyw:;ULSRwO:;
		// O15:2549006
		// Special case for Visio, if it is ReadWrite mode, change the mode to WriteOnly for protocol handler
		if (app == OfficeApplication['Visio'] && mode == OpenDocumentMode['ReadWrite'])
		{
			mode = OpenDocumentMode['WriteOnly'];
		}

		// word:
		var /*@type(String)*/protocolHandlerUrl = protocolHandler;

		// O15:3328246 Office on Windows Phone <8 does not expect these parameters
		omitProtocolHandlerParameters = omitProtocolHandlerParameters || (IsWindowsPhone() && !IsWindowsPhone8Up());
		if (!omitProtocolHandlerParameters) {
			var parameters = "";
			// word:ofv|
			if (IsReadMode(mode))
				parameters += ViewProtocolHandlerCommand + CoauthProtocolHandlerCommand;
			else
				parameters += EditProtocolHandlerCommand;

			// word:ofv|u|
			parameters += UrlProtocolHandlerParameter;

			protocolHandlerUrl += NormalizeProtocolHandlerParameter(parameters);
		}

		// word:ofv|u|http://something.com/else.docx or onenote:http://something.com/else.docx
		protocolHandlerUrl += NormalizeProtocolHandlerParameter(documentUrl);

		// If richClientLorCorrelationId param exists in the url, attach it to the protocol handler 
		var richClientLorCorrelationId = GetParameterValue(window.location.href, RichClientLorCorrelationName);

			if (richClientLorCorrelationId != null && typeof(richClientLorCorrelationId) != 'undefined')
			{
				var decodedLorCorrelationId = "";
				try
				{
					decodedLorCorrelationId = decodeURIComponent(richClientLorCorrelationId);
				}
				catch(e)
				{
				}

				if (decodedLorCorrelationId.length > 0 && IsValidRichClientLorCorrelationId(decodedLorCorrelationId)) {
					// word:ofv|u|http://something.com/else.docx|f|c10E8AD9A-7255-4D79-9253-DBFE93E1408A
					protocolHandlerUrl += RichClientLorCorrelationParameter;
					protocolHandlerUrl += decodedLorCorrelationId;
				}
			}

		return protocolHandlerUrl;
	}

	/* A helper function to read richClientLorCorrelationId from the url */
	function GetParameterValue(localUrl, richClientLorCorrelationId)
	{ULSMyw:;ULSRwO:;
		var iParam = localUrl.indexOf("&" + richClientLorCorrelationId + "=");
		if (iParam == -1) {
			return undefined;
		}

		var iValueStart = iParam + (richClientLorCorrelationId.length + 2);
		var iValueEnd = localUrl.indexOf("&", iValueStart);

		if (iValueEnd == -1) {
			return localUrl.substr(iValueStart);
		}

		return localUrl.substring(iValueStart, iValueEnd);
	}

	/* A helper function to validate richClientLorCorrelationId has a valid form */
	function IsValidRichClientLorCorrelationId(richClientLorCorrelationId)
	{ULSMyw:;ULSRwO:;
		// we expect wdLOR value to have a format c[GUID] or t[GUID] like examples below:
		// c10E8AD9A-7255-4D79-9253-DBFE93E1408A, t2C57D198-CDD6-4EC9-B9CD-F47ACC836EEE
		var regex = RegExp('(c|t)[\\w]{8}-[\\w]{4}-[\\w]{4}-[\\w]{4}-[\\w]{12}');
		return regex.test(richClientLorCorrelationId);
	}

	/* Launches a new window to open the given document using the protocol handler */
	function OpenDocumentWithProtocolHandler(app, documentUrl, mode, omitProtocolHandlerParameters, silentExternalHandler) {ULSMyw:;ULSRwO:;

		var protocolHandler = ProtocolHandlerFromApplication(app);

		if (protocolHandler == null) {
			ExecuteFailureCallback(OpenDocumentFailureType['Unattempted'], _params['Application']);
			return false;
		}

		var protocolHandlerUrl = SetupOpenDocumentWithProtocolHandler(app, documentUrl, mode, omitProtocolHandlerParameters, protocolHandler);
		
		LaunchProtocolHandlerUrl(protocolHandlerUrl, OnProtocolHandlerSuccess, OnProtocolHandlerFailure, silentExternalHandler);
		return true;
	}

	function OpenDocumentWithProtocolHandlerNoCallBack(app, documentUrl, mode, omitProtocolHandlerParameters) {ULSMyw:;ULSRwO:;

		var protocolHandler = ProtocolHandlerFromApplication(app);

		if (protocolHandler == null) {
			ExecuteFailureCallback(OpenDocumentFailureType['Unattempted'], _params['Application']);
			return false;
		}

		var protocolHandlerUrl = SetupOpenDocumentWithProtocolHandler(app, documentUrl, mode, omitProtocolHandlerParameters, protocolHandler);

		LaunchProtocolHandlerUrl(protocolHandlerUrl, null, null, false);
		return true;
	}


	function NormalizeProtocolHandlerParameter(parameter)
	{ULSMyw:;ULSRwO:;
		if (IsMac() && IsChrome())
		{
			var decodedParameter = "";

			try
			{
				decodedParameter = decodeURI(parameter);
			}
			catch(e)
			{
			}

			if (decodedParameter == parameter)
			{
				// The parameter was not encoded, we will encode it so Chrome on Mac does not ignore the protocol handler link
				return encodeURI(parameter);
			}
		}

		return parameter;
	}

	function OnProtocolHandlerSuccess()
	{ULSMyw:;ULSRwO:;
		ExecuteSuccessCallback(OpenDocumentControl['ProtocolHandler']);
	}

	function OnProtocolHandlerFailure()
	{ULSMyw:;ULSRwO:;
		_params['Options'] |= OpenDocumentOptions['SkipProtocolHandler'];
		EditDocumentInClient(_params, _successCallback, _failureCallback);
	}

	function CanUseRoamingControl()
	{ULSMyw:;ULSRwO:;
		if (SupportsUriNavigation())
		{
			return true;
		}
		else if (IsChrome())
		{
			if (typeof(navigator.plugins.refresh) != 'undefined')
				navigator.plugins.refresh(false);
			return Boolean(navigator.mimeTypes[RoamingNPAPIMimeType]);
		}
		else if (IsFirefox())
		{
			var dataElement = document.createElement("RoamingExtensionElement");
			document.documentElement.appendChild(dataElement);

			var evt = document.createEvent("Events");
			evt.initEvent("RoamingOfficeInstalled", true, false);
			dataElement.dispatchEvent(evt);

			return Boolean(dataElement.getAttribute("installed"));
		}
		else if (IsInternetExplorer())
		{
			try
			{
				var /*@dynamic*/control = new ActiveXObject(RoamingActiveXProgId);
				return control['HrExists']();
			}
			catch (e) { }
		}

		return false;
	}

	/* Tries to launch the roaming app using the given document url, roaming launcher and application.
	* Callback Signatures:
	*     void OnSuccessCallback(OpenDocumentControl controlUsed);
	*     void OnFailureCallback(OpenDocumentFailureType failureType);
	*/
	function LaunchRoamingApps(documentUrl, launcher, app, appParameters, /*@type(Function)*/onSuccessCallback, /*@type(Function)*/onFailureCallback)
	{
		MSOJS.ClientUtils.LaunchRoamingApps2(documentUrl, launcher, ApplicationExeFromApp(app), appParameters, "x86", X86RootUrl, onSuccessCallback, onFailureCallback);
	}

	function LaunchRoamingApps2(documentUrl, launcher, appExe, appParameters, platform, rootUrl, /*@type(Function)*/onSuccessCallback, /*@type(Function)*/onFailureCallback)
	{
		var argument = "";
		if (appParameters != null)
			argument += " " + appParameters;

		if (documentUrl != null)
			argument += " \"" + documentUrl + "\"";

		if (SupportsUriNavigation() || IsChrome())
		{
			_roamingSuccessCallback = onSuccessCallback;
			_roamingFailureCallback = onFailureCallback;

			// office: "http://x86RootUrl" "word.exe" "ROAMING" "LAUNCHER" "x86" http://urlToDocument
			var protocolHandlerUrl = RoamingProtocol;
			protocolHandlerUrl += ' "' + rootUrl + '"';
			protocolHandlerUrl += ' "' + appExe + '"';
			protocolHandlerUrl += ' "ROAMING"';
			protocolHandlerUrl += ' "' + launcher + '"';
			protocolHandlerUrl += ' "' + platform + '"';
			protocolHandlerUrl += ' ' + argument;

			LaunchProtocolHandlerUrl(protocolHandlerUrl, OnRoamingProtocolHandlerSuccess, OnRoamingProtocolHandlerFailure, false);
		}
		else if (IsFirefox())
		{
			var dataElement = document.createElement("RoamingExtensionElement");
			dataElement.setAttribute("cabUrl", rootUrl);
			dataElement.setAttribute("app", appExe);
			dataElement.setAttribute("licensingEntitlements", launcher);
			dataElement.setAttribute("platform", platform);
			dataElement.setAttribute("args", argument);
			document.documentElement.appendChild(dataElement);

			var evt = document.createEvent("Events");
			evt.initEvent("RoamingOfficeLaunch", true, false);
			dataElement.dispatchEvent(evt);

			if (onSuccessCallback != null)
				onSuccessCallback(OpenDocumentControl['RoamingFFExtension']);
		}
		else if (IsInternetExplorer())
		{
			var /*@dynamic*/control = new ActiveXObject(RoamingActiveXProgId);
			if (control != null)
			{
				try
				{
					control['HrConfigureSingle'](rootUrl, appExe, launcher, platform, argument);
					if (onSuccessCallback != null)
						onSuccessCallback(OpenDocumentControl['RoamingActiveX']);
				}
				catch (e) { }
			}
		}
		else
		{
			if (onFailureCallback != null)
				onFailureCallback(OpenDocumentFailureType['Failed']);
		}
	}

	function OnRoamingProtocolHandlerSuccess()
	{ULSMyw:;ULSRwO:;
		if (_roamingSuccessCallback != null)
			_roamingSuccessCallback(OpenDocumentControl['RoamingProtocolHandler']);
	}

	function OnRoamingProtocolHandlerFailure()
	{ULSMyw:;ULSRwO:;
		if (_roamingFailureCallback != null)
			_roamingFailureCallback(OpenDocumentFailureType['ControlNeeded']);
	}

	/* Tries to open the document with the Roaming Apps control */
	function OpenDocumentWithRoamingApps(/*@dynamic*/params)
	{
		if (typeof params['RoamingAppsLauncher'] == "undefined" || params['RoamingAppsLauncher'] == null)
		{
			ExecuteFailureCallback(OpenDocumentFailureType['Unattempted'], _params['Application']);
			return;
		}

		if (typeof params['RoamingBitsUrl'] == "undefined" || params['RoamingBitsUrl'] == null)
		{
			MSOJS.ClientUtils.LaunchRoamingApps(params['DocumentUrl'], params['RoamingAppsLauncher'], params['Application'], params['ApplicationParameters'], _successCallback, _failureCallback);
		}
		else
		{
			MSOJS.ClientUtils.LaunchRoamingApps2(params['DocumentUrl'], params['RoamingAppsLauncher'], params['RoamingApplicationExe'], params['ApplicationParameters'], params['RoamingPlatform'], params['RoamingBitsUrl'], _successCallback, _failureCallback);
		}
	}

	/* Adds a new object tag to the hosting page's DOM to load the Firefox or Mac plugin. */
	function GetPlugin()
	{ULSMyw:;ULSRwO:;
		var plugin = document.getElementById(PluginDomElementId);
		if (plugin == null)
		{
			var pluginMimeType = NpapiPluginMimeType;

			// Office14#678023: On Mac Safari, prefer the webkit plugin to the npapi plugin,
			// but falling back to the npapi is acceptable.
			if (IsMac() && IsSafari3Up() && IsPluginEnabled(MacWebKitPluginMimeType))
			{
				pluginMimeType = MacWebKitPluginMimeType;
			}

			if (!IsPluginEnabled(pluginMimeType))
			{
				if (IsMac() && IsPluginEnabled(MacOfficeLivePluginMimeType))
				{
					pluginMimeType = MacOfficeLivePluginMimeType;
				}
				else
				{
					return null;
				}
			}

			var pluginNode = document.createElement('object');
			pluginNode.id = PluginDomElementId;
			pluginNode.type = pluginMimeType;
			pluginNode.style.width = "0px";
			pluginNode.style.height = "0px";
			pluginNode.style.setProperty('visibility', 'hidden', '');
			document.body.appendChild(pluginNode);
			plugin = document.getElementById(PluginDomElementId);
		}
		return plugin;
	}

	/* Checks to see if the given plugin is installed and enabled*/
	function IsPluginInstalled(pluginMimeType, checkIsEnabled)
	{ULSMyw:;ULSRwO:;
		var mimeTypes = window.navigator.mimeTypes;
		if (mimeTypes == null)
		{
			return false;
		}

		var /*@dynamic*/plugin = mimeTypes[pluginMimeType];
		if (!plugin)
		{
			return false;
		}

		if (checkIsEnabled && !plugin.enabledPlugin)
		{
			return false;
		}

		return true;
	}

	/* Checks to see if the given plugin is installed and enabled*/
	function IsPluginEnabled(pluginMimeType)
	{ULSMyw:;ULSRwO:;
		return IsPluginInstalled(pluginMimeType, true /* checkIsEnabled */);
	}

	/* Determines if a given ActiveX is installed on the client */
	function IsActiveXInstalled(progId)
	{ULSMyw:;ULSRwO:;
		try
		{
			var ax = new ActiveXObject(progId);
			if (ax != null)
			{
				return true;
			}
		}
		catch (e) { }

		return false;
	}

	/* Saves the WL credentials using the Windows Live Sign In Assistant ActiveX */
	function SaveCredentials()
	{ULSMyw:;ULSRwO:;
		try
		{
			var /*@dynamic*/wlsia = new ActiveXObject(WLSIAProgId);
			if (wlsia != null)
			{
				wlsia['SaveSSOCreds']();
			}
		}
		catch (e) { }
	}

	function ProgIdFromApplication(app)
	{ULSMyw:;ULSRwO:;
		switch (app)
		{
			case OfficeApplication['OneNote']:
				return OneNoteProgId;
			default:
				return "";
		}
	}

	function ProtocolHandlerFromApplication(app)
	{ULSMyw:;ULSRwO:;
		// O15:3328246 Office on Windows Phone <8 uses 'office:' for all apps but OneNote
		if (app != OfficeApplication['OneNote'] && IsWindowsPhone() && !IsWindowsPhone8Up())
		{
			return "office:";
		}

		switch (app)
		{
			case OfficeApplication['Excel']:
				return "ms-excel:";
			case OfficeApplication['OneNote']:
				return "onenote:";
			case OfficeApplication['PowerPoint']:
				return "ms-powerpoint:";
			case OfficeApplication['Visio']:
				return "ms-visio:";
			case OfficeApplication['Word']:
				return "ms-word:";
			case OfficeApplication['Project']:
				return "ms-project:";
			case OfficeApplication['Publisher']:
				return "ms-publisher:";
			case OfficeApplication['Infopath']:
				return "ms-infopath:";
			case OfficeApplication['Access']:
				return "ms-access:";
			default:
				return "";
		}
	}

	function ApplicationExeFromApp(app)
	{ULSMyw:;ULSRwO:;
		switch (app)
		{
			case OfficeApplication['Excel']:
				return "root\\office15\\excel.exe";
			case OfficeApplication['PowerPoint']:
				return "root\\office15\\powerpnt.exe";
			case OfficeApplication['Visio']:
				return "root\\office15\\visio.exe";
			case OfficeApplication['Word']:
				return "root\\office15\\winword.exe";
			case OfficeApplication['Project']:
				return "root\\office15\\winproj.exe";
			case OfficeApplication['Publisher']:
				return "root\\office15\\mspub.exe";
			case OfficeApplication['Infopath']:
				return "root\\office15\\infopath.exe";
			case OfficeApplication['Access']:
				return "root\\office15\\msaccess.exe";
			default:
				return null;
		}
	}

	/***** PUBLIC API *****/

	function EditDocumentInClientParams()
	{ULSMyw:;ULSRwO:;
		this['DocumentUrl'] = "";
		this['Mode'] = 0;
		this['Options'] = 0;
		this['Application'] = OfficeApplication['Unknown'];
		this['CouldUseRoamingApps'] = false;
		this['RoamingAppsLauncher'] = "";
		this['ContinueIfLauncherIsNull'] = false;
		this['ApplicationParameters'] = "";
		this['RoamingPlatform'] = "";
		this['RoamingApplicationExe'] = "";
		this['RoamingBitsUrl'] = "";
		this['SilentExternalHandler'] = false;
		this['EncodeUrl'] = false;
	};

	/*
	* Tries to open the given document in the rich client using the available resources (ActiveX/Plugin) on the current client.
	* params: EditDocumentInClientParams object
	* Callback Signatures:
	*     void OnSuccessCallback(OpenDocumentControl controlUsed);
	*     void OnFailureCallback(OpenDocumentFailureType failureType);
	*/
	function EditDocumentInClient(/*@dynamic*/params, successCallback, failureCallback)
	{
		_params = params;
		_successCallback = successCallback;
		_failureCallback = failureCallback;

		if (!params['DocumentUrl'])
		{
			ExecuteFailureCallback(OpenDocumentFailureType['Unattempted'], _params['Application']);
			return;
		}

		var documentUrl = params['DocumentUrl'];
		var encodedDocumentUrl = params['DocumentUrl'];
		var decodedDocumentUrl = params['DocumentUrl'];

		try
		{
			decodedDocumentUrl = decodeURIComponent(params['DocumentUrl']);
		}
		catch (e)
		{
		}

		try
		{
			// Since SharePoint start to support % and # in the file name, but they are not encoded
			// We need to manually encode it before sending out to rich client
			encodedDocumentUrl = encodeURI(params['DocumentUrl']);
		}
		catch (e)
		{
		}

		// If they asked for the Read or Write dialog, and the doclib requires checkout,
		// we will instead show the "Read or Checkout-and-Edit" dialog.
		if (params['Mode'] === OpenDocumentMode['ReadWrite'] &&
			OpenDocumentOptions['CheckoutRequired'] === (params['Options'] & OpenDocumentOptions['CheckoutRequired']))
		{
			params['Mode'] = OpenDocumentMode['ForceCheckout'];
		}

		// Office14#655521: If the host only supports edit access to a file (skydrive), then switch
		// the mode to WriteOnly.  Otherwise the client could launch but fail to retrieve the file.
		if (OpenDocumentOptions['HostIsEditOnly'] === (params['Options'] & OpenDocumentOptions['HostIsEditOnly']))
		{
			params['Mode'] = OpenDocumentMode['WriteOnly'];
		}

		// If we should use the protocol handler in this client we will try that first
		if (ShouldUseProtocolHandler(params))
		{
			OpenDocumentWithProtocolHandler(params['Application'], params['EncodeUrl'] ? encodedDocumentUrl : documentUrl, params['Mode'], params['Application'] == OfficeApplication['OneNote'] /* omitPHParameters */, params['SilentExternalHandler']);
			return;
		}
		else if (IsInternetExplorer8())
		{
			if (OpenDocumentWithO15ActiveX(params['EncodeUrl'] ? documentUrl : decodedDocumentUrl, params['Mode'], params['Options'], ProgIdFromApplication(params['Application'])))
			{
				ExecuteSuccessCallback(OpenDocumentControl['O15ActiveX']);
				return;
			}
		}

		var failureType;

		// If this is a supported mac browser, then create an instance of the mac netscape plugin;
		// otherwise, try creating an ActiveX object (windows only).
		if (ShouldUseNpapiPlugin())
		{
			failureType = OpenDocumentWithPlugin(params['EncodeUrl'] ? documentUrl : decodedDocumentUrl, params['Mode'], ProgIdFromApplication(params['Application']));
		}
		else
		{
			SaveCredentials();
			failureType = OpenDocumentWithActiveX(params['EncodeUrl'] ? documentUrl : decodedDocumentUrl, params['Mode'], params['Options'], ProgIdFromApplication(params['Application']));
		}
		
		if (failureType != OpenDocumentFailureType['None'])
		{
			// Attempt to launch RoamingApps (OfficeOnDemand). Doing this after checking plugins so that users 
			// aren't prompted with Roaming apps if they have and older version of Office installed. OM:863125.
			if (params['CouldUseRoamingApps'] && SupportsRoamingApps() && params['Application'] != OfficeApplication['OneNote']) {
				if (!MSOJS.ClientUtils.CanUseRoamingControl()) {
					// Let the caller know we need to install the Roaming Apps control
					ExecuteFailureCallback(OpenDocumentFailureType['ControlNeeded'], _params['Application']);
					return;
				}

				if (params['RoamingAppsLauncher']) {
					OpenDocumentWithRoamingApps(params);
					return;
				}

				if (!params['ContinueIfLauncherIsNull']) {
					// Let the caller know we need the Roaming Apps launcher
					ExecuteFailureCallback(OpenDocumentFailureType['LauncherNeeded'], _params['Application']);
					return;
				}
			}

			/* We won't try protocol handlers at the end:
			     1. If the caller doesn't want to. 
			     2. If we should skip protocol handlers at all, e.g. we are on IE8.
			     3. If we are on IE (O15:3016899) 
			     4. If we are on Mac and the plugin was not present (OMain:548439) */
			if (OpenDocumentOptions['NoProtocolHandlerFallback'] != (params['Options'] & OpenDocumentOptions['NoProtocolHandlerFallback']) &&
				!SkipProtocolHandler(params) &&
				!IsInternetExplorer() &&
				(!IsMac() || failureType == OpenDocumentFailureType['Unattempted']))
			{
				OpenDocumentWithProtocolHandler(params['Application'], params['EncodeUrl'] ? encodedDocumentUrl : documentUrl, params['Mode'], params['Application'] == OfficeApplication['OneNote'] /* omitPHParameters */, params['SilentExternalHandler']);
				return;
			}

			ExecuteFailureCallback(failureType, _params['Application']);
		}
	}

	function ExecuteSuccessCallback(controlUsed)
	{ULSMyw:;ULSRwO:;
		if (_successCallback != null)
			_successCallback(controlUsed);
	}

	function ExecuteFailureCallback(failureType, officeApplication)
	{ULSMyw:;ULSRwO:;
		if (typeof officeApplication == "undefined") officeApplication = null;
		if (_failureCallback != null)
			_failureCallback(failureType, officeApplication);
	}

	/* Returns true if we are on a client where we can determine the Office version */
	function CanDetermineOfficeVersion()
	{ULSMyw:;ULSRwO:;
		return ShouldUseNpapiPlugin() || SupportsActiveX() || IsChrome();
	}

	/* Determines which version of Office is installed on the client based on the ActiveX or Plugin.
	* Returns an int indicating the Office version (11, 12, 14,...) or 0 if no ActiveX/Plugin is found */
	function OfficeVersionInstalled()
	{ULSMyw:;ULSRwO:;
		var officeVersion = 0;

		if (ShouldUseNpapiPlugin() || IsChrome())
		{
			var /*@dynamic*/plugin = GetPlugin();

			try
			{
				if (plugin != null)
				{
					officeVersion = plugin['GetOfficeVersion']();
				}
			} catch (e) { }
		}
		else
		{
			if (IsActiveXInstalled(O15ProgId))
				officeVersion = 15;
			else if (IsActiveXInstalled(O14ProgId))
				officeVersion = 14;
			else if (IsActiveXInstalled(O12ProgId))
				officeVersion = 12;
			else if (IsActiveXInstalled(O11ProgId))
				officeVersion = 11;
		}

		return officeVersion;
	}

	/* Determines if the Office 14 version of the Mac plugin is installed on the client */
	function IsO14MacPluginInstalled()
	{ULSMyw:;ULSRwO:;
		return IsMac() &&
			(IsPluginEnabled(NpapiPluginMimeType) || IsPluginEnabled(MacWebKitPluginMimeType));
	}

	/* Determines if we should offer Office to the user in our error dialogs based on the client configuration. */
	function OfferOfficeInDialog()
	{ULSMyw:;ULSRwO:;
		return IsWindows() && OfficeVersionInstalled() <= 11;
	}

	/* Determines if we should offer Office to the user in a less intrusive UI (e.g. File Menu) */
	function OfferOfficeNoIntrusive()
	{ULSMyw:;ULSRwO:;
		return IsWindows() && OfficeVersionInstalled() < 15;
	}

	/* Determines if we should offer Mac for Office */
	function OfferMacOffice()
	{ULSMyw:;ULSRwO:;
		return IsMac() && !IsPpcMac() && !IsO14MacPluginInstalled();
	}

	/* Installs the Raoming Apps control */
	function InstallRoamingControl()
	{ULSMyw:;ULSRwO:;
		if (IsFirefox())
		{
			window.InstallTrigger.install({
				"Office": { URL: FirefoxExtensionUrl }
			});
		}
		else
		{
			NavigateToUrlInFrame(ControlInstallerUrl, null /* onSuccessCallback */, null /* onFailureCallback */);
		}
	}

	/* This return statement defines the public API */
	return {
		/* Public arrays (enums) */
		'OpenDocumentMode': OpenDocumentMode,
		'OpenDocumentOptions': OpenDocumentOptions,
		'OpenDocumentFailureType': OpenDocumentFailureType,
		'OpenDocumentControl': OpenDocumentControl,
		'OfficeApplication': OfficeApplication,

		/* Public API */
		'EditDocumentInClient': EditDocumentInClient,
		'EditDocumentInClientParams': EditDocumentInClientParams,
		'OfficeVersionInstalled': OfficeVersionInstalled,
		'IsO14MacPluginInstalled': IsO14MacPluginInstalled,
		'OfferOfficeInDialog': OfferOfficeInDialog,
		'OfferOfficeNoIntrusive': OfferOfficeNoIntrusive,
		'OfferMacOffice': OfferMacOffice,
		'InstallRoamingControl': InstallRoamingControl,
		'CanUseRoamingControl': CanUseRoamingControl,
		'InitUrls': InitUrls,
		'LaunchRoamingApps': LaunchRoamingApps,
		'LaunchRoamingApps2': LaunchRoamingApps2,
		'ShouldShowDialog': ShouldShowDialog,
		'NavigateToUrlUsingClickingOnATag':NavigateToUrlUsingClickingOnATag,
		'OpenDocumentWithProtocolHandler': OpenDocumentWithProtocolHandler,
		'OpenDocumentWithProtocolHandlerNoCallBack': OpenDocumentWithProtocolHandlerNoCallBack
	};
} ());

MSOJS['ClientUtils'] = MSOJS.ClientUtils; 
//!-----------------------------------------------------------------------
//! Copyright (C) Microsoft Corporation. All rights reserved.
//!-----------------------------------------------------------------------
//! VisioWebAccess.js
//! Microsoft Office Visio Web Access WebPart and ToolPart.
Type.registerNamespace("VisioWebAccess");

//! Constants ------------------------------------------------------------

VisioWebAccess.Constants = function()
{ULSMyw:;ULSRwO:;
    throw Error.notImplemented();
}

VisioWebAccess.Constants.zoomMinimum = 10;
VisioWebAccess.Constants.zoomMaximum = 400;
VisioWebAccess.Constants.zoomDefault = 100;
VisioWebAccess.Constants.zoomDelta = 10;

VisioWebAccess.Constants.handCursorUrl = '/<%= WebResource("Microsoft.Office.Visio.Server.WebControls.Images.Hand.cur") %>';
VisioWebAccess.Constants.handGripCursorUrl = '/<%= WebResource("Microsoft.Office.Visio.Server.WebControls.Images.HandGrip.cur") %>';

VisioWebAccess.Constants.FaultCodeDataConnectivityError = 0;
VisioWebAccess.Constants.FaultCodeEmptyRasterDiagramRequest = 1;
VisioWebAccess.Constants.FaultCodeEmptyVectorDiagramRequest = 2;
VisioWebAccess.Constants.FaultCodeOfficeDataConnectionFileNotFound = 3;
VisioWebAccess.Constants.FaultCodeOfficeDataConnectionFileRetrievalError = 4;
VisioWebAccess.Constants.FaultCodeOfficeDataConnectionFileAccessDenied = 5;
VisioWebAccess.Constants.FaultCodeIncompatibleDomain = 6;
VisioWebAccess.Constants.FaultCodeWssViewAccessDenied = 7;
VisioWebAccess.Constants.FaultCodeWssListAccessDenied = 8;
VisioWebAccess.Constants.FaultCodeInvalidPageNumber = 9;
VisioWebAccess.Constants.FaultCodeInvalidResolution = 10;
VisioWebAccess.Constants.FaultCodeInvalidFileUrl = 11;
VisioWebAccess.Constants.FaultCodeRasterizationError = 12;
VisioWebAccess.Constants.FaultCodeInvalidFileExtension = 13;
VisioWebAccess.Constants.FaultCodeEmptyServerData = 14;
VisioWebAccess.Constants.FaultCodeOpenServerFileFailed = 15;
VisioWebAccess.Constants.FaultCodeNoReadPermissionToFile = 16;
VisioWebAccess.Constants.FaultCodeKeyNotFoundFromCollection = 17;
VisioWebAccess.Constants.FaultCodeExceededMaxDiagramSize = 18;
VisioWebAccess.Constants.FaultCodeIncompatibleVersion = 19;
VisioWebAccess.Constants.FaultCodeDataProviderNotTrusted = 20;
VisioWebAccess.Constants.FaultCodeDataBindingConflict = 21;
VisioWebAccess.Constants.FaultCodeUnableToGetExternalDataSourceCredentials = 22;
VisioWebAccess.Constants.FaultCodeRecalcTimedOut = 23;
VisioWebAccess.Constants.FaultCodeLicenseExpired = 24;

VisioWebAccess.Constants.MinimumSilverlightVersion = "3.0";

//! WebPart --------------------------------------------------------------

VisioWebAccess.WebPart = function(element)
{ULSMyw:;ULSRwO:;
    VisioWebAccess.WebPart.initializeBase(this, [element]);

    this._cultureName = "";
    this._chromeOnly = false;
    this._diagramRequestUrl = null;
    this._diagramPath = "";    
    this._userID = 0;
    this._listPath = "";
    this._autoRefreshInterval = null;
    this._fitViewToShapes = false;
    this._showToolbar = true;
    this._showRefresh = true;
    this._showOpenInVisio = true;
    this._showPageNavigation = true;
    this._showZoomControl = true;
    this._showShapeInfoButton = true;
    this._alwaysRaster = false;
    this._showInfoOnly = false;
    this._disableZoom = false;
    this._disablePan = false;
    this._disableHyperlink = false;
    this._disableSelection = false;
    this._direction = "ltr";
    this._requestedPageIndex = -1;
    this._defaultPageShown = 1;
    this._requestedPageName = null;
    this._shapesToHighlight = null;
    this._highlightColor = null;
    this._filteredIdsForHighlight = null;
    this._shapeToPan = null;
    this._zoom = null;
    this._pan = null;
    this._shapeToSelect = null;
    this._selectedShapeDataFieldId = null;
    this._shapeDataNames = null;
    this._diagramStateFieldId = null;
    this._shapeInfoPaneState = null;
    this._toolbar = null;
    this._contentElement = null;
    this._statusBar = null;
    this._reportPane = null;
    this._messageBox = null;
    this._notificationBar = null;
    this._renderingArea = null;
    this._zoomControl = null;
    this._shapeInfoPane = null;
    this._progressControl = null;

    this._resizeDelegate = null;
    this._toolbarClickDelegate = null;
    this._pageChangeDelegate = null;
    this._beforeUpdateDelegate = null;
    this._afterUpdateDelegate = null;
    this._updateCancelDelegate = null;
    this._updateErrorDelegate = null;
    this._navigateDelegate = null;
    this._zoomDelegate = null;
    this._updateCancelClickDelegate = null;
    this._shapeInfoVisibleDelegate = null;
    this._msgBoxVisibleDelegate = null;
    this._msgBoxBtnClickDelegate = null;
    this._notifBarActionDelegate = null;
    this._autoRefreshDelegate = null;

    this._oldPageIndex = -1;
    this._reqPageIndex = -1;
    this._lastUpdate = null;
    this._autoRefreshIntervalId = null;

    //high contrast settings
    this._isHighContrast = false;
    this._backgroundColor = "";
    this._foregroundColor = "";
}

VisioWebAccess.WebPart.prototype =
{
    initialize: function ()
    {ULSMyw:;ULSRwO:;
        Sys.Debug.trace("VisioWebAccess.WebPart.initialize");

        VisioWebAccess.WebPart.callBaseMethod(this, "initialize");

        this._initializeLayout();
        this._initializeHandlers();

        if (!this.get_chromeOnly())
        {
            this.initializeContent();
        }
    },

    initializeContent: function ()
    {ULSMyw:;ULSRwO:;
        if (this._diagramPath && this._diagramPath.length > 0)
        {
            this._renderingArea._requestedPageIndex = this._defaultPageShown - 1;
            this._renderingArea.update();
            this._startAutoRefresh();
        }
        else
        {
            if (this.get_showInfoOnly())
            {
                this._reportPane.show();
            }
            else
            {
                this._messageBox.showDefault();
            }
        }
    },

    dispose: function ()
    {ULSMyw:;ULSRwO:;
        Sys.Debug.trace("VisioWebAccess.WebPart.dispose");

        this._stopAutoRefresh();

        if (this._toolbar)
        {
            this._toolbar.dispose();
            this._toolbar = null;
            this._zoomControl = null;
        }
        if (this._contentElement)
        {
            $clearHandlers(this._contentElement);
            this._contentElement = null;
        }
        if (this._statusBar)
        {
            this._statusBar.dispose();
            this._statusBar = null;
        }
        if (this._reportPane)
        {
            this._reportPane.dispose();
            this._reportPane = null;
        }
        if (this._messageBox)
        {
            this._messageBox.dispose();
            this._messageBox = null;
        }
        if (this._notificationBar)
        {
            this._notificationBar.dispose();
            this._notificationBar = null;
        }
        if (this._renderingArea)
        {
            this._renderingArea.dispose();
            this._renderingArea = null;
        }
        if (this._shapeInfoPane)
        {
            this._shapeInfoPane.dispose();
            this._shapeInfoPane = null;
        }
        if (this._progressControl)
        {
            this._progressControl.dispose();
            this._progressControl = null;
        }

        var element = this.get_element();
        if (element != null)
        {
            if (this._resizeDelegate != null)
            {
                VisioWebAccess.ScriptUtility.removeResizeHandler(element, this._resizeDelegate);
            }
            $clearHandlers(element);
        }

        this._resizeDelegate = null;
        this._toolbarClickDelegate = null;
        this._pageChangeDelegate = null;
        this._beforeUpdateDelegate = null;
        this._afterUpdateDelegate = null;
        this._updateCancelDelegate = null;
        this._updateErrorDelegate = null;
        this._navigateDelegate = null;
        this._zoomDelegate = null;
        this._updateCancelClickDelegate = null;
        this._shapeInfoVisibleDelegate = null;
        this._msgBoxVisibleDelegate = null;
        this._msgBoxBtnClickDelegate = null;
        this._notifBarActionDelegate = null;
        this._autoRefreshDelegate = null;

        VisioWebAccess.WebPart.callBaseMethod(this, "dispose");
    },

    get_cultureName: function ()
    {ULSMyw:;ULSRwO:;
        return this._cultureName;
    },

    set_cultureName: function (value)
    {ULSMyw:;ULSRwO:;
        this._cultureName = value;
    },

    get_chromeOnly: function ()
    {ULSMyw:;ULSRwO:;
        return this._chromeOnly;
    },

    set_chromeOnly: function (value)
    {ULSMyw:;ULSRwO:;
        this._chromeOnly = value;
    },

    get_diagramRequestUrl: function ()
    {ULSMyw:;ULSRwO:;
        return this._diagramRequestUrl;
    },

    set_diagramRequestUrl: function (value)
    {ULSMyw:;ULSRwO:;
        this._diagramRequestUrl = value;
    },

    get_diagramPath: function ()
    {ULSMyw:;ULSRwO:;
        return this._diagramPath;
    },

    set_diagramPath: function (value)
    {ULSMyw:;ULSRwO:;
        this._diagramPath = (value != null) ? value : "";
    },

    get_userID: function ()
    {ULSMyw:;ULSRwO:;
        return this._userID;
    },

    set_userID: function (value)
    {ULSMyw:;ULSRwO:;
        this._userID = (value != null) ? value : 0;
    },

    get_listPath: function ()
    {ULSMyw:;ULSRwO:;
        return this._listPath;
    },

    set_listPath: function (value)
    {ULSMyw:;ULSRwO:;
        this._listPath = (value != null) ? value : "";
    },

    get_autoRefreshInterval: function ()
    {ULSMyw:;ULSRwO:;
        return this._autoRefreshInterval;
    },

    set_autoRefreshInterval: function (value)
    {ULSMyw:;ULSRwO:;
        this._autoRefreshInterval = value;
    },

    get_fitViewToShapes: function ()
    {ULSMyw:;ULSRwO:;
        return this._fitViewToShapes;
    },

    set_fitViewToShapes: function (value)
    {ULSMyw:;ULSRwO:;
        this._fitViewToShapes = value;
    },

    get_showToolbar: function()
    {ULSMyw:;ULSRwO:;
        return this._showToolbar;
    },

    set_showToolbar: function (value)
    {ULSMyw:;ULSRwO:;
        this._showToolbar = value;
    },

    get_showRefresh: function ()
    {ULSMyw:;ULSRwO:;
        return this._showRefresh;
    },

    set_showRefresh: function (value)
    {ULSMyw:;ULSRwO:;
        this._showRefresh = value;
    },

    get_showOpenInVisio: function ()
    {ULSMyw:;ULSRwO:;
        return this._showOpenInVisio;
    },

    set_showOpenInVisio: function (value)
    {ULSMyw:;ULSRwO:;
        this._showOpenInVisio = value;
    },

    get_showPageNavigation: function ()
    {ULSMyw:;ULSRwO:;
        return this._showPageNavigation;
    },

    set_showPageNavigation: function (value)
    {ULSMyw:;ULSRwO:;
        this._showPageNavigation = value;
    },

    get_showZoomControl: function ()
    {ULSMyw:;ULSRwO:;
        return this._showZoomControl;
    },

    set_showZoomControl: function (value)
    {ULSMyw:;ULSRwO:;
        this._showZoomControl = value;
    },

    get_showShapeInfoButton: function ()
    {ULSMyw:;ULSRwO:;
        return this._showShapeInfoButton;
    },

    set_showShapeInfoButton: function (value)
    {ULSMyw:;ULSRwO:;
        this._showShapeInfoButton = value;
    },

    get_alwaysRaster: function ()
    {ULSMyw:;ULSRwO:;
        if (!OffSwitch.IsActive("EFA8E081-7772-4D45-8969-ADFE9520C7E1"))
        {
            return true;
        }
        else
        {
            return this._alwaysRaster;
        }
    },

    set_alwaysRaster: function (value)
    {ULSMyw:;ULSRwO:;
        this._alwaysRaster = value;
    },

    get_showInfoOnly: function ()
    {ULSMyw:;ULSRwO:;
        return this._showInfoOnly;
    },

    set_showInfoOnly: function (value)
    {ULSMyw:;ULSRwO:;
        this._showInfoOnly = value;
    },

    get_disableZoom: function ()
    {ULSMyw:;ULSRwO:;
        return this._disableZoom;
    },

    set_disableZoom: function (value)
    {ULSMyw:;ULSRwO:;
        this._disableZoom = value;
    },

    get_disablePan: function ()
    {ULSMyw:;ULSRwO:;
        return this._disablePan;
    },

    set_disablePan: function (value)
    {ULSMyw:;ULSRwO:;
        this._disablePan = value;
    },

    get_disableHyperlink: function ()
    {ULSMyw:;ULSRwO:;
        return this._disableHyperlink;
    },

    set_disableHyperlink: function (value)
    {ULSMyw:;ULSRwO:;
        this._disableHyperlink = value;
    },

    get_disableSelection: function ()
    {ULSMyw:;ULSRwO:;
        return this._disableSelection;
    },

    set_disableSelection: function (value)
    {ULSMyw:;ULSRwO:;
        this._disableSelection = value;
    },

    get_direction: function ()
    {ULSMyw:;ULSRwO:;
        return this._direction;
    },

    set_direction: function (value)
    {ULSMyw:;ULSRwO:;
        this._direction = value;
    },

    get_requestedPageIndex: function ()
    {ULSMyw:;ULSRwO:;
        return this._requestedPageIndex;
    },

    set_requestedPageIndex: function (value)
    {ULSMyw:;ULSRwO:;
        this._requestedPageIndex = value;
    },

    get_defaultPageShown: function ()
    {ULSMyw:;ULSRwO:;
        return this._defaultPageShown;
    },

    set_defaultPageShown: function (value)
    {ULSMyw:;ULSRwO:;
        this._defaultPageShown = value;
    },

    get_requestedPageName: function ()
    {ULSMyw:;ULSRwO:;
        return this._requestedPageName;
    },

    set_requestedPageName: function (value)
    {ULSMyw:;ULSRwO:;
        this._requestedPageName = value;
    },

    get_shapesToHighlight: function ()
    {ULSMyw:;ULSRwO:;
        return this._shapesToHighlight;
    },

    set_shapesToHighlight: function (value)
    {ULSMyw:;ULSRwO:;
        this._shapesToHighlight = value;
    },

    get_highlightColor: function ()
    {ULSMyw:;ULSRwO:;
        return this._highlightColor;
    },

    set_highlightColor: function (value)
    {ULSMyw:;ULSRwO:;
        this._highlightColor = value;
    },

    get_filteredIdsForHighlight: function ()
    {ULSMyw:;ULSRwO:;
        return this._filteredIdsForHighlight;
    },

    set_filteredIdsForHighlight: function (value)
    {ULSMyw:;ULSRwO:;
        this._filteredIdsForHighlight = value;
    },

    get_shapeToPan: function ()
    {ULSMyw:;ULSRwO:;
        return this._shapeToPan;
    },

    set_shapeToPan: function (value)
    {ULSMyw:;ULSRwO:;
        this._shapeToPan = value;
    },

    get_zoom: function ()
    {ULSMyw:;ULSRwO:;
        return this._zoom;
    },

    set_zoom: function (value)
    {ULSMyw:;ULSRwO:;
        this._zoom = value;
    },
    get_pan: function ()
    {ULSMyw:;ULSRwO:;
        return this._pan;
    },

    set_pan: function (value)
    {ULSMyw:;ULSRwO:;
        this._pan = value;
    },

    get_shapeToSelect: function ()
    {ULSMyw:;ULSRwO:;
        return this._shapeToSelect;
    },

    set_shapeToSelect: function (value)
    {ULSMyw:;ULSRwO:;
        this._shapeToSelect = value;
    },

    get_selectedShapeDataFieldId: function ()
    {ULSMyw:;ULSRwO:;
        return this._selectedShapeDataFieldId;
    },

    set_selectedShapeDataFieldId: function (value)
    {ULSMyw:;ULSRwO:;
        this._selectedShapeDataFieldId = value;
    },

    get_shapeDataNames: function ()
    {ULSMyw:;ULSRwO:;
        return this._shapeDataNames;
    },

    set_shapeDataNames: function (value)
    {ULSMyw:;ULSRwO:;
        this._shapeDataNames = value;
    },

    get_diagramStateFieldId: function ()
    {ULSMyw:;ULSRwO:;
        return this._diagramStateFieldId;
    },

    set_diagramStateFieldId: function (value)
    {ULSMyw:;ULSRwO:;
        this._diagramStateFieldId = value;
    },

    get_shapeInfoPaneState: function ()
    {ULSMyw:;ULSRwO:;
        return this._shapeInfoPaneState;
    },

    set_shapeInfoPaneState: function (value)
    {ULSMyw:;ULSRwO:;
        this._shapeInfoPaneState = value;
    },

    set_HighContrastSettings: function(isHc, bgColor, fgColor) {ULSMyw:;ULSRwO:;
        this._isHighContrast = isHc;
        this._backgroundColor = bgColor;
        this._foregroundColor = fgColor;
    },

    get_isHighContrast: function() {ULSMyw:;ULSRwO:;
        return this._isHighContrast;
    },

    get_backgroundColor: function() {ULSMyw:;ULSRwO:;
        return this._backgroundColor;
    },

    get_foregroundColor: function() {ULSMyw:;ULSRwO:;
        return this._foregroundColor;
    },

    _initializeLayout: function ()
    {ULSMyw:;ULSRwO:;
        var element = this.get_element();
        if (VisioWebAccess.ScriptUtility.isIEBackCompat())
            Sys.UI.DomElement.addCssClass(element, "VisioWebAccess_BackCompat");

        var toolbarElement = $get(this._makeChildID("Toolbar"), element);
        if (toolbarElement != null)
        {
            this._toolbar = new VisioWebAccess.Toolbar(toolbarElement);
            this._toolbar.initialize();
            this._zoomControl = this._toolbar._zoomControl;
            if (this._zoomControl != null)
            {
                this._zoomControl._direction = this.get_direction();
            }
        }

        this._contentElement = $get(this._makeChildID("ContentPane"), element);

        var statusBarElement = $get(this._makeChildID("StatusBar"));
        if (statusBarElement != null)
        {
            this._statusBar = new VisioWebAccess.StatusBar(statusBarElement);
            this._statusBar.initialize();
        }

        var reportPaneElement = $get(this._makeChildID("ReportPane"), element);
        if (reportPaneElement != null)
        {
            this._reportPane = new VisioWebAccess.ReportPane(reportPaneElement);
            this._reportPane._direction = this.get_direction();
            this._reportPane.initialize();
        }

        var messageBoxElement = $get(this._makeChildID("MessageBox"), element);
        if (messageBoxElement != null)
        {
            this._messageBox = new VisioWebAccess.MessageBox(messageBoxElement);
            this._messageBox.initialize();
        }

        var progressControlElement = $get(this._makeChildID("ProgressControl"), element);
        if (progressControlElement != null)
        {
            this._progressControl = new VisioWebAccess.ProgressControl(progressControlElement);
            this._progressControl.initialize();
        }

        var notificationBarElement = $get(this._makeChildID("NotificationBar"), this._contentElement);
        if (notificationBarElement != null)
        {
            this._notificationBar = new VisioWebAccess.NotificationBar(notificationBarElement);
            this._notificationBar.initialize();
        }

        var renderingAreaElement = $get(this._makeChildID("RenderingArea"), this._contentElement);
        if (renderingAreaElement != null)
        {
            if (this.get_alwaysRaster() || !Silverlight.isInstalled(VisioWebAccess.Constants.MinimumSilverlightVersion))
            {
                this._renderingArea = new VisioWebAccess.RasterRenderingArea(renderingAreaElement);
            }
            else
            {
                this._renderingArea = new VisioWebAccess.VectorRenderingArea(renderingAreaElement);
            }
            this._renderingArea._diagramRequestUrl = this.get_diagramRequestUrl();
            this._renderingArea.set_diagramPath(this.get_diagramPath());
            this._renderingArea._disableZoom = this.get_disableZoom();
            this._renderingArea._disablePan = this.get_disablePan();
            this._renderingArea._disableHyperlink = this.get_disableHyperlink();
            this._renderingArea._disableSelection = this.get_disableSelection();
            this._renderingArea._requestedPageIndex = this.get_requestedPageIndex();
            this._renderingArea._shapeDataNames = this.get_shapeDataNames();
            this._renderingArea._selectedShapeDataFieldId = this.get_selectedShapeDataFieldId();
            this._renderingArea._diagramStateFieldId = this.get_diagramStateFieldId();
            this._renderingArea.initialize();
        }

        var shapeInfoPaneElement = $get(this._makeChildID("ShapeInfoPane"), this._contentElement);
        if (shapeInfoPaneElement != null)
        {
            this._shapeInfoPane = new VisioWebAccess.ShapeInfoPane(shapeInfoPaneElement);
            this._shapeInfoPane._direction = this.get_direction();
            this._shapeInfoPane.initialize();
            this._renderingArea._shapeInfoPane = this._shapeInfoPane;
        }

        this._handleResize();
    },

    _initializeHandlers: function ()
    {ULSMyw:;ULSRwO:;
        var element = this.get_element();

        if (this._resizeDelegate == null)
        {
            this._resizeDelegate = Function.createDelegate(this, this._resizeHandler);
        }
        VisioWebAccess.ScriptUtility.addResizeHandler(element, this._resizeDelegate);

        if (this.get_showInfoOnly())
        {
            return;
        }

        if (this._toolbar != null)
        {
            if (this._toolbarClickDelegate == null)
            {
                this._toolbarClickDelegate = Function.createDelegate(this, this._toolbarClickHandler);
            }
            this._toolbar.addButtonClickHandler(this._toolbarClickDelegate);

            if (this._toolbar._pageControl != null)
            {
                if (this._pageChangeDelegate == null)
                {
                    this._pageChangeDelegate = Function.createDelegate(this, this._pageChangeHandler);
                }
                this._toolbar._pageControl.addPageChangeHandler(this._pageChangeDelegate);
            }
        }

        if (this._renderingArea != null)
        {
            if (this._beforeUpdateDelegate == null)
            {
                this._beforeUpdateDelegate = Function.createDelegate(this, this._beforeUpdateHandler);
            }
            if (this._afterUpdateDelegate == null)
            {
                this._afterUpdateDelegate = Function.createDelegate(this, this._afterUpdateHandler);
            }
            if (this._updateCancelDelegate == null)
            {
                this._updateCancelDelegate = Function.createDelegate(this, this._updateCancelHandler);
            }
            if (this._updateErrorDelegate == null)
            {
                this._updateErrorDelegate = Function.createDelegate(this, this._updateErrorHandler);
            }
            if (this._zoomDelegate == null)
            {
                this._zoomDelegate = Function.createDelegate(this, this._zoomHandler);
            }
            if (this._navigateDelegate == null)
            {
                this._navigateDelegate = Function.createDelegate(this, this._navigateHandler);
            }
            this._renderingArea.get_events().addHandler("beforeupdate", this._beforeUpdateDelegate);
            this._renderingArea.get_events().addHandler("afterupdate", this._afterUpdateDelegate);
            this._renderingArea.get_events().addHandler("updatecancel", this._updateCancelDelegate);
            this._renderingArea.get_events().addHandler("updateerror", this._updateErrorDelegate);
            this._renderingArea.get_events().addHandler("zoom", this._zoomDelegate);
            this._renderingArea.get_events().addHandler("navigate", this._navigateDelegate);

            if (this._zoomControl != null)
            {
                this._zoomControl.get_events().addHandler("zoom", this._zoomDelegate);
            }
            if (this._shapeInfoPane != null)
            {
                if (this._shapeInfoVisibleDelegate == null)
                {
                    this._shapeInfoVisibleDelegate = Function.createDelegate(this, this._shapeInfoVisibleHandler);
                }
                this._shapeInfoPane.get_events().addHandler("navigate", this._navigateDelegate);
                this._shapeInfoPane.get_events().addHandler("visible", this._shapeInfoVisibleDelegate);
            }
        }

        if (this._messageBox != null)
        {
            if (this._msgBoxVisibleDelegate == null)
            {
                this._msgBoxVisibleDelegate = Function.createDelegate(this, this._msgBoxVisibleHandler);
            }
            if (this._msgBoxBtnClickDelegate == null)
            {
                this._msgBoxBtnClickDelegate = Function.createDelegate(this, this._msgBoxBtnClickHandler);
            }
            this._messageBox.get_events().addHandler("visible", this._msgBoxVisibleDelegate);
            this._messageBox.get_events().addHandler("buttonclick", this._msgBoxBtnClickDelegate);
        }

        if (this._progressControl != null)
        {
            if (this._updateCancelClickDelegate == null)
            {
                this._updateCancelClickDelegate = Function.createDelegate(this, this._updateCancelClickHandler);
            }
            this._progressControl.get_events().addHandler("cancel", this._updateCancelClickDelegate);
        }

        if (this._notificationBar != null)
        {
            if (this._notifBarActionDelegate == null)
            {
                this._notifBarActionDelegate = Function.createDelegate(this, this._notifBarActionHandler);
            }
            this._notificationBar.addActionHandler(this._notifBarActionDelegate);
        }

        if (this._autoRefreshDelegate == null)
        {
            this._autoRefreshDelegate = Function.createDelegate(this, this._autoRefreshHandler);
        }
    },

    _makeChildID: function (ID)
    {ULSMyw:;ULSRwO:;
        return String.format("{0}_{1}", this.get_element().id, ID);
    },

    _handleResize: function ()
    {ULSMyw:;ULSRwO:;
        if (this._contentElement != null)
        {
            this._resizeContentElement();
        }

        if (this._reportPane != null &&
            this._reportPane.get_visible())
        {
            this._reportPane._resizeContent();
        }

        if (this._messageBox != null &&
            this._messageBox.get_visible())
        {
            this._messageBox._resizeContent();
        }

        if (this._progressControl != null &&
            this._progressControl.get_visible())
        {
            this._progressControl._resizeContent();
        }
    },

    _resizeContentElement: function ()
    {ULSMyw:;ULSRwO:;
        var element = this.get_element();
        var emptyBounds = new Sys.UI.Bounds(0, 0, 0, 0);

        var toolbarElement = (this._toolbar != null) ? this._toolbar.get_element() : null;
        var statusBarElement = (this._statusBar != null) ? this._statusBar.get_element() : null;

        var toolbarBounds = (toolbarElement != null) ? Sys.UI.DomElement.getBounds(toolbarElement) : emptyBounds;
        var statusBarBounds = (statusBarElement != null) ? Sys.UI.DomElement.getBounds(statusBarElement) : emptyBounds;

        var width = element.clientWidth;
        var height = element.clientHeight - (toolbarBounds.height + statusBarBounds.height);
        height = Math.max(height, 0);

        this._contentElement.style.top = String.format("{0}px", toolbarBounds.height);
        this._contentElement.style.bottom = String.format("{0}px", statusBarBounds.height);
        this._contentElement.style.width = String.format("{0}px", width);
        this._contentElement.style.height = String.format("{0}px", height);
    },

    _toggleShapeInfoPane: function ()
    {ULSMyw:;ULSRwO:;
        if (!this._shapeInfoPane.get_visible())
        {
            this._renderingArea._updateShapeInfoPane(null);
            this._shapeInfoPane.show();
        }
        else
        {
            this._shapeInfoPane.hide();
        }
    },

    _startAutoRefresh: function ()
    {ULSMyw:;ULSRwO:;
        if (this._autoRefreshInterval <= 0)
            return;

        var minutes = this._autoRefreshInterval * 60 * 1000;
        this._autoRefreshIntervalId = window.setInterval(this._autoRefreshDelegate, minutes);
    },

    _stopAutoRefresh: function ()
    {ULSMyw:;ULSRwO:;
        if (this._autoRefreshIntervalId == null)
            return;

        window.clearInterval(this._autoRefreshIntervalId);
    },

    _resizeHandler: function (source, eventArgs)
    {ULSMyw:;ULSRwO:;
        this._handleResize();
    },

    _toolbarClickHandler: function (eventName, eventArgs)
    {ULSMyw:;ULSRwO:;
        if (this._renderingArea.isUpdating()) return;

        var buttonName = eventArgs;
        if (buttonName == "OpenInVisio")
        {
            var viewOnly = this._renderingArea._diagram.getViewOnly();
            if (viewOnly)
            {
                return;
            }

            var parameters = new MSOJS.ClientUtils.EditDocumentInClientParams();
            parameters.Application = MSOJS.ClientUtils.OfficeApplication.Visio;
            parameters.DocumentUrl = decodeURI(this.get_diagramPath());
            if (parameters.DocumentUrl != null && parameters.DocumentUrl.length > 0)
            {
                parameters.Mode = MSOJS.ClientUtils.OpenDocumentMode.ReadWrite;

                parameters.Options = MSOJS.ClientUtils.OpenDocumentOptions.O14Only | MSOJS.ClientUtils.OpenDocumentOptions.NoProtocolHandlerFallback;
                if (this._renderingArea._diagram.getRequiresCheckout())
                {
                    parameters.Options = parameters.Options | MSOJS.ClientUtils.OpenDocumentOptions.CheckoutRequired;
                }

                var scope = this;
                MSOJS.ClientUtils.EditDocumentInClient(parameters, null, function(failureType)
                {ULSMyw:;ULSRwO:;
                    var errorInfo = VisioWebAccess.ScriptUtility.createErrorInfo(VisioWebAccess.Res.ErrOpenInVisio);
                    scope._messageBox.show(VisioWebAccess.Res.ReportTitleError, "error", errorInfo, VisioWebAccess.MessageBox.OKButton);
                }
                );
            }
        }
        else if (buttonName == "Refresh")
        {
            this._renderingArea._forceRefresh = true;
            this._renderingArea.update();
        }
        else if (buttonName == "ShapeInfo")
        {
            this._toggleShapeInfoPane();
        }
        else if (buttonName == "ZoomFit")
        {
            this._renderingArea.zoomToFit();
        }
        else if (buttonName == "VwaClose")
        {
            if (this._listPath != "")
            {
                window.location.href = this._listPath;
            }
            else
            {
                history.go(-1);
            }
        }
    },

    _pageChangeHandler: function (eventElement)
    {ULSMyw:;ULSRwO:;
        var currentPage = this._renderingArea._diagram.getCurrentPage();
        var selPageName = this._toolbar._pageControl.getSelectedPageName();

        if (!this._renderingArea.update(selPageName) && currentPage != null)
        {
            this._toolbar._pageControl.selectPageByName(currentPage.name);
        }
    },

    _zoomHandler: function (source, eventArgs)
    {ULSMyw:;ULSRwO:;
        var e = Function._validateParams(arguments, [
            { name: "source", mayBeNull: false, type: Sys.UI.Control },
            { name: "eventArgs", mayBeNull: false, type: Object }
        ]);
        if (e) throw e;

        if (eventArgs.zoom == null) throw Error.argument("eventArgs.zoom");

        if (source == this._zoomControl)
        {
            if (this._renderingArea.isUpdating())
            {
                eventArgs.zoom = this._zoomControl.getValue();
            }
            else
            {
                this._renderingArea._zoomInternal(eventArgs.zoom, null, false);
            }
        }
        else if (source == this._renderingArea)
        {
            if (this._zoomControl != null)
            {
                this._zoomControl.setValue(eventArgs.zoom, false);
            }
        }
    },

    _beforeUpdateHandler: function ()
    {ULSMyw:;ULSRwO:;
        this._oldPageIndex = this._renderingArea._diagram.getCurrentPageIndex();
        this._reqPageIndex = this._renderingArea._requestedPageIndex;

        this._messageBox.hide();

        var statusText = null;
        var displayMode = null;
        if (this._renderingArea.isFirstUpdate())
        {
            displayMode = VisioWebAccess.ProgressControl.displayModeLoading;
            statusText = VisioWebAccess.Res.StatusLoading;
        }
        else
        {
            displayMode = VisioWebAccess.ProgressControl.displayModeRefreshing;
            statusText = VisioWebAccess.Res.StatusRefreshing;
        }

        if (this._statusBar != null)
        {
            this._statusBar.setSectionText("Text", statusText);
        }

        this._progressControl.setDisplayMode(displayMode);
        this._progressControl.show();
    },

    _afterUpdateHandler: function ()
    {ULSMyw:;ULSRwO:;
        if (this._requestedPageName != null && this._requestedPageName.length > 0)
        {
            var pageName = this._requestedPageName;
            this._requestedPageName = null;
            this._renderingArea.update(pageName)
        }

        this._oldPageIndex = this._renderingArea._diagram.getCurrentPageIndex();
        this._progressControl.hide();
        this._reportPane.hide();
        this._messageBox.hide();

        var refreshBarEntry = this._notificationBar.findEntry("Refresh");
        if (this._renderingArea._diagram.getRefreshWarning())
        {
            refreshBarEntry._documentID = this._renderingArea._diagram.getDocumentID();
            refreshBarEntry._userID = this._userID;
            refreshBarEntry._documentTimestamp = this._renderingArea._diagram.getDocumentTimestamp();
            refreshBarEntry.show();
        }
        else
        {
            refreshBarEntry.hide();
        }

        if (!this.get_alwaysRaster() && !Silverlight.isInstalled(VisioWebAccess.Constants.MinimumSilverlightVersion))
        {
            this._notificationBar.showEntry("Silverlight");
        }

        if (this._toolbar != null)
        {
            this._toolbar.showOpenInVisioButton(!this._renderingArea._diagram.getViewOnly());

            if (this._toolbar._pageControl != null)
            {
                this._toolbar._pageControl.loadPageNames(this._renderingArea._diagram.getPages());
                this._toolbar._pageControl.selectPageByName(this._renderingArea._diagram.getCurrentPage().name);
            }
        }

        if (this._statusBar != null)
        {
            this._lastUpdate = new Date();
            var lastUpdateString = this._lastUpdate.localeFormat(Sys.CultureInfo.CurrentCulture.dateTimeFormat.LongTimePattern);
            var hasConflicts = this._renderingArea._diagram.getConflict();

            this._statusBar.setSectionText("Text", String.format(VisioWebAccess.Res.StatusUpdateSuccess, lastUpdateString));
            this._statusBar.setSectionText("Indicator", (hasConflicts ? VisioWebAccess.Res.StatusUpdateConflicts : ""));
        }

        if (this._shapeToSelect != null)
        {
            this._renderingArea.selectShapeById(this._shapeToSelect);
            this._shapeToSelect = null;
        }
        else
        {
            var currentPage = this._renderingArea._diagram.getCurrentPage();
            this._renderingArea.selectShapeById(currentPage.selectedShapeName);
        }

        if (this._shapesToHighlight != null)
        {
            this._highlightShapesWithNames();
        }

        if (this._filteredIdsForHighlight != null)
        {
            this._highlightShapesWithFilteredIds();
        }

        if (this._zoom != null)
        {
            this._renderingArea.zoom(this._zoom);
            this._zoom = null;
        }

        if (this._shapeToPan != null)
        {
            this._renderingArea.centerShapeInView(this._shapeToPan);
            this._shapeToPan = null;
        }
        else if (this._pan != null && !this._pan.IsEmpty)
        {
            this._renderingArea.pan(this._pan.X, this._pan.Y);
            this._pan = null;
        }

        if (this._fitViewToShapes)
        {
            this._renderingArea.fitViewToContent();
        }

        if (this._shapeInfoPane &&
            this._shapeInfoPaneState &&
            this._shapeInfoPaneState.length > 0)
        {
            var parts = this._shapeInfoPaneState.split(",", 5);
            if (parts && parts.length == 5)
            {
                var visible = parseInt(parts[0]);
                var left = parseInt(parts[1]);
                var top = parseInt(parts[2]);
                var width = parseInt(parts[3]);
                var height = parseInt(parts[4]);

                if (!isNaN(visible) &&
                    !isNaN(left) && !isNaN(top) &&
                    !isNaN(width) && !isNaN(height))
                {
                    this._shapeInfoPane.move(left, top);
                    this._shapeInfoPane.resize(width, height);
                    if (visible == 1)
                    {
                        this._shapeInfoPane.show(false);
                    }
                }
            }
        }

        if (this._autoRefreshInterval == null)
        {
            this._autoRefreshInterval = this._renderingArea._diagram.getAutoRefreshInterval();
        }
    },

    _highlightShapesWithNames: function ()
    {ULSMyw:;ULSRwO:;
        for (var index = 0; index < this._shapesToHighlight.length; index++)
        {
            var shape = this._renderingArea._diagram.getShapeByDisplayName(this._shapesToHighlight[index]);
            if (shape != null)
            {
                var id = String.format("{0}HltNames", this._shapesToHighlight[index]);
                this._renderingArea._highlightManager.addHighlight(id, shape.layout, 4, this._highlightColor);
            }
        }
    },

    _highlightShapesWithFilteredIds: function ()
    {ULSMyw:;ULSRwO:;
        for (var index = 0; index < this._filteredIdsForHighlight.length; index++)
        {
            var xPath = String.format("/Page/ShapeInfo/ShapeDataItems/ShapeData[@Name='ID' and @FormattedValue='{0}']", this._filteredIdsForHighlight[index]);
            var dataNodeList = VisioWebAccess.ScriptUtility.selectNodes(this._renderingArea._diagram._document.documentElement, xPath);
            if (dataNodeList != null)
            {
                var shape = null;
                for (var nodeIndex = 0; nodeIndex < dataNodeList.length; nodeIndex++)
                {
                    shape = VisioWebAccess.Diagram._createShapeItem(dataNodeList[nodeIndex].parentNode.parentNode);
                    var id = String.format("{0}HltIds", shape.name);
                    // User cannot specify the highlightcolor for this case. Set default color.
                    this._renderingArea._highlightManager.addHighlight(id, shape.layout, 4, "#FF0000");
                }
            }
        }
    },

    _updateCancelHandler: function ()
    {ULSMyw:;ULSRwO:;
        this._progressControl.hide();

        if (this._toolbar != null && this._toolbar._pageControl != null)
        {
            var pageItem = this._renderingArea._diagram.getPageAtIndex(this._oldPageIndex);
            if (pageItem != null)
            {
                this._toolbar._pageControl.selectPageByName(pageItem.name);
            }
        }

        if (this._statusBar != null)
        {
            if (this._lastUpdate != null)
            {
                var lastUpdateString = this._lastUpdate.localeFormat(Sys.CultureInfo.CurrentCulture.dateTimeFormat.LongTimePattern);
                var hasConflicts = this._renderingArea._diagram.getConflict();

                this._statusBar.setSectionText("Text", String.format(VisioWebAccess.Res.StatusUpdateSuccess, lastUpdateString));
                this._statusBar.setSectionText("Indicator", (hasConflicts ? VisioWebAccess.Res.StatusUpdateConflicts : ""));
            }
            else
            {
                this._statusBar.setSectionText("Text", VisioWebAccess.Res.StatusReady);
            }
        }
    },

    _updateErrorHandler: function (source, eventArgs)
    {ULSMyw:;ULSRwO:;
        this._progressControl.hide();

        this._messageBox.show(VisioWebAccess.Res.ReportTitleError, "error", eventArgs);

        if (this._statusBar != null)
        {
            this._statusBar.setSectionText("Text", VisioWebAccess.Res.StatusError);
            this._statusBar.setSectionText("Indicator", "");
        }
    },

    _updateCancelClickHandler: function ()
    {ULSMyw:;ULSRwO:;
        this._renderingArea.cancelUpdate();
    },

    _navigateHandler: function (source, eventArgs)
    {ULSMyw:;ULSRwO:;
        this._renderingArea.navigateToLink(eventArgs);
    },

    _autoRefreshHandler: function ()
    {ULSMyw:;ULSRwO:;
        this._renderingArea.update();
    },

    _shapeInfoVisibleHandler: function (source, eventArgs)
    {ULSMyw:;ULSRwO:;
        if (!this._toolbar || !this._toolbar._shapeInfoButton)
            return;

        var state = this._toolbar._shapeInfoButton._state;

        if (this._shapeInfoPane.get_visible())
        {
            state |= VisioWebAccess.Button.pressed;
        }
        else
        {
            state &= ~VisioWebAccess.Button.pressed;
        }

        this._toolbar._shapeInfoButton._setState(state);
    },

    _msgBoxVisibleHandler: function (source, eventArgs)
    {ULSMyw:;ULSRwO:;
        if (!this._messageBox.get_visible())
        {
            this._updateCancelHandler();
        }
    },

    _msgBoxBtnClickHandler: function (source, eventArgs)
    {ULSMyw:;ULSRwO:;
        var buttonName = eventArgs;

        if (buttonName == "Retry")
        {
            this._messageBox._locker.unlockInput();
            this._messageBox.set_visible(false);

            var pageItem = this._renderingArea._diagram.getPageAtIndex(this._reqPageIndex);
            var pageName = pageItem ? pageItem.name : null;

            this._renderingArea.update(pageName);
        }
        else if (buttonName == "OK")
        {
            this._messageBox.hide();

            var faultCode = this._messageBox._faultCode;

            // disable data refresh and display the static page if this is a refresh error
            if (this._reqPageIndex != this._oldPageIndex &&
                (faultCode == VisioWebAccess.Constants.FaultCodeDataConnectivityError ||
                faultCode == VisioWebAccess.Constants.FaultCodeOfficeDataConnectionFileNotFound ||
                faultCode == VisioWebAccess.Constants.FaultCodeOfficeDataConnectionFileRetrievalError ||
                faultCode == VisioWebAccess.Constants.FaultCodeOfficeDataConnectionFileAccessDenied ||
                faultCode == VisioWebAccess.Constants.FaultCodeDataProviderNotTrusted ||
                faultCode == VisioWebAccess.Constants.FaultCodeDataBindingConflict ||
                faultCode == VisioWebAccess.Constants.FaultCodeUnableToGetExternalDataSourceCredentials ||
                faultCode == VisioWebAccess.Constants.FaultCodeRecalcTimedOut))
            {
                var pageItem = this._renderingArea._diagram.getPageAtIndex(this._reqPageIndex);
                var pageName = pageItem ? pageItem.name : null;

                this._renderingArea.update(pageName, null, null, true);
            }
        }
    },

    _notifBarActionHandler: function (sender, actionName)
    {ULSMyw:;ULSRwO:;
        if (actionName == "DownloadSilverlight")
        {
            window.location.href = String.format(
                "http://r.office.microsoft.com/r/rlidWebVisioSilverlight?scenario=visio&loc={0}",
                encodeURIComponent(this.get_cultureName()));
        }
        else if (actionName == "RefreshOnce")
        {
            this._notificationBar.hideEntry("Refresh");
            this._renderingArea._forceRefresh = true;
            this._renderingArea.update();
        }
        else if (actionName == "RefreshAlways")
        {
            this._notificationBar.hideEntry("Refresh");
            this._renderingArea._forceRefresh = true;
            this._renderingArea.update();
        }
        else if (actionName == "learnMoreSilverlightDeprecate")
        {
            var url = "https://go.microsoft.com/fwlink/?linkid=875128";
            window.open(url, "_blank");
        }
    }
}
    
VisioWebAccess.WebPart.registerClass("VisioWebAccess.WebPart", Sys.UI.Control);

//! ToolPart -------------------------------------------------------------

VisioWebAccess.ToolPart = function()
{ULSMyw:;ULSRwO:;
    throw Error.notImplemented();
}

VisioWebAccess.ToolPart.initialize = function(toolPartId, selectorScript, urlInputId)
{ULSMyw:;ULSRwO:;
    var formElement = document.forms[MSOWebPartPageFormName];
    if (formElement != null)
    {
        $addHandler(formElement, "submit", VisioWebAccess.ToolPart._submitHandler);
    }

    var toolPartElement = $get(toolPartId);
    if (toolPartElement == null)
    {
        return;
    }

    var inputElements = toolPartElement.getElementsByTagName("INPUT");
    var inputElement = null;
    var textElement = null;
    var buttonElement = null;

    var index;
    for (index = 0; index < inputElements.length; index++)
    {
        inputElement = inputElements[index];

        if (inputElement.type == "text" &&
            inputElement.id != null &&
            inputElement.id.search("DiagramPath_EDITOR") >= 0)
        {
            textElement = inputElement;
            break;
        }
    }

    if (textElement == null)
    {
        return;
    }

    for (++index; index < inputElements.length; index++)
    {
        inputElement = inputElements[index];

        if (inputElement.type == "button" &&
            inputElement.id != null &&
            inputElement.id.search("DiagramPath_BUILDER") >= 0)
        {
            buttonElement = inputElement;
            break;
        }
    }

    if (buttonElement != null)
    {
        textElement.ondeactivate = null;
        textElement.onfocusin = null;

        buttonElement.onfocusout = null;
    }
    else
    {
        var parentElement = textElement.parentNode;

        var spaceElement = document.createTextNode(" ");
        parentElement.insertBefore(spaceElement, null);

        buttonElement = document.createElement("input");
        buttonElement.type = "button";
        parentElement.insertBefore(buttonElement, null);
    }

    buttonElement.value = VisioWebAccess.Res.ToolPartUrlSelectorButtonText;
    buttonElement.className = "ms-PropGridBuilderButton";
    buttonElement.title = VisioWebAccess.Res.ToolPartUrlSelectorButtonTooltipText;
    buttonElement.style.display = "inline";

    buttonElement.onclick = function() {ULSMyw:;ULSRwO:;
        eval(selectorScript);

        var urlInputElement = $get(urlInputId);
        if (urlInputElement == null) return;

        var url = urlInputElement.value;
        if (url == null || url.length == 0) return;

        textElement.value = url;
    }
}

VisioWebAccess.ToolPart._submitHandler = function()
{ULSMyw:;ULSRwO:;
    var element = $get("VwaControlID");
    if (null == element)
        return;

    var vwa;
    try
    {
        vwa = new Vwa.VwaControl(element.value);
    }
    catch (e)
    {
        vwa = null;
    }

    if (null == vwa || null == vwa._control)
        return;
}

VisioWebAccess.ToolPart.registerClass("VisioWebAccess.ToolPart");
 
//!-----------------------------------------------------------------------
//! Copyright (C) Microsoft Corporation. All rights reserved.
//!-----------------------------------------------------------------------
//! Frame.js
//! Microsoft Office Visio Web Access Frame.

Type.registerNamespace("VisioWebAccess");

VisioWebAccess.Frame = function(element)
{ULSMyw:;ULSRwO:;
    VisioWebAccess.Frame.initializeBase(this, [element]);

    this._minimumWidth = 50;
    this._minimumHeight = 50;
    this._direction = null;

    this._titleBarElement = null;
    this._titleElement = null;
    this._marginsAndCorners = null;
    this._closeButton = null;

    this._titleMouseDownDelegate = null;
    this._titleMouseUpDelegate = null;
    this._titleMouseMoveDelegate = null;
    this._resizeMouseDownDelegate = null;
    this._resizeMouseUpDelegate = null;
    this._resizeMouseMoveDelegate = null;
    this._keyDownDelegate = null;
    this._closeClickDelegate = null;

    this._captureElement = null;
    this._mouseX = null;
    this._mouseY = null;
    this._isDragging = null;
}

VisioWebAccess.Frame.prototype =
{
    initialize: function()
    {ULSMyw:;ULSRwO:;
        Sys.Debug.trace("VisioWebAccess.Frame.initialize");

        VisioWebAccess.Frame.callBaseMethod(this, 'initialize');

        this._initializeLayout();
        this._initializeHandlers();
    },

    dispose: function()
    {ULSMyw:;ULSRwO:;
        Sys.Debug.trace("VisioWebAccess.Frame.dispose");

        if (this._titleBarElement) $clearHandlers(this._titleBarElement);
        this._titleBarElement = null;
        if (this._titleElement) $clearHandlers(this._titleElement);
        this._titleElement = null;

        if (this._marginsAndCorners)
        {
            var i = 0;
            var count = this._marginsAndCorners.length;
            for (i = 0; i < count; i++)
            {
                var element = this._marginsAndCorners[i];
                if (element) $clearHandlers(element);
            }
            this._marginsAndCorners = null;
        }

        if (this._closeButton) this._closeButton.dispose();
        this._closeButton = null;

        var element = this.get_element();
        if (element != null) { $clearHandlers(element); }

        this._titleMouseDownDelegate = null;
        this._titleMouseUpDelegate = null;
        this._titleMouseMoveDelegate = null;
        this._resizeMouseDownDelegate = null;
        this._resizeMouseUpDelegate = null;
        this._resizeMouseMoveDelegate = null;
        this._keyDownDelegate = null;
        this._closeClickDelegate = null;

        VisioWebAccess.Frame.callBaseMethod(this, 'dispose');
    },

    show: function(focus)
    {ULSMyw:;ULSRwO:;
        if (!this.get_visible())
        {
            this.set_visible(true);
            this.onVisible(true);
        }

        if (focus)
            VisioWebAccess.ScriptUtility.setActive(this.get_element());
    },

    hide: function()
    {ULSMyw:;ULSRwO:;
        if (this.get_visible())
        {
            this.set_visible(false);
            this.onVisible(false);
        }
    },

    move: function(x, y)
    {ULSMyw:;ULSRwO:;
        var result = false;
        var element = this.get_element();
        var parentElement = element.parentNode;

        if (x != null)
        {
            var leftMin = 0;
            var leftMax = parentElement.clientWidth - element.offsetWidth;
            var left = Math.max(0, Math.min(Math.max(x, leftMin), leftMax));
            var pixelLeft = String.format("{0}px", left);

            if (element.style.left != pixelLeft)
            {
                element.style.left = pixelLeft;
                result = true;
            }
        }

        if (y != null)
        {
            var topMin = 0;
            var topMax = parentElement.clientHeight - element.offsetHeight;
            var top = Math.max(0, Math.min(Math.max(y, topMin), topMax));
            var pixelTop = String.format("{0}px", top);

            if (element.style.top != pixelTop)
            {
                element.style.top = pixelTop;
                result = true;
            }
        }

        return result;
    },

    moveDelta: function(deltaX, deltaY)
    {ULSMyw:;ULSRwO:;
        var bounds = this._getBounds();

        bounds.left += deltaX;
        bounds.top += deltaY;

        return this.move(bounds.left, bounds.top);
    },

    resize: function(width, height)
    {ULSMyw:;ULSRwO:;
        var result = false;
        var element = this.get_element();
        var parentElement = element.parentNode;
        var border = VisioWebAccess.ScriptUtility.isIEBackCompat() ? 0 : 2; // see css

        if (width != null)
        {
            var widthMin = this._minimumWidth;
            var widthMax = parentElement.clientWidth - element.offsetLeft;
            width = Math.max(widthMin, Math.min(width, widthMax));
            var pixelWidth = String.format("{0}px", width - border);

            if (element.style.width != pixelWidth)
            {
                element.style.width = pixelWidth;
                result = true;
            }
        }

        if (height != null)
        {
            var heightMin = this._minimumHeight;
            var heightMax = parentElement.clientHeight - element.offsetTop;
            height = Math.max(heightMin, Math.min(height, heightMax));
            var pixelHeight = String.format("{0}px", height - border);

            if (element.style.height != pixelHeight)
            {
                element.style.height = pixelHeight;
                result = true;
            }
        }

        return result;
    },

    resizeDelta: function(deltaX, deltaY, direction)
    {ULSMyw:;ULSRwO:;
        var result = false;
        var bounds = this._getBounds();

        if (deltaX != null)
        {
            if (direction.indexOf("E") >= 0)
            {
                bounds.width += deltaX;
                result |= this.resize(bounds.width, null);
            }
            else
            {
                var leftCur = bounds.left;
                var leftMin = 0;
                var leftMax = bounds.left + bounds.width - this._minimumWidth;

                bounds.left = Math.min(Math.max(leftCur + deltaX, leftMin), leftMax);
                bounds.width += leftCur - bounds.left;

                if (leftCur > bounds.left)
                {
                    result |= this.move(bounds.left, null);
                    result |= this.resize(bounds.width, null);
                }
                else
                {
                    result |= this.resize(bounds.width, null);
                    result |= this.move(bounds.left, null);
                }
            }
        }

        if (deltaY != null)
        {
            if (direction.indexOf("S") >= 0)
            {
                bounds.height += deltaY;
                result |= this.resize(null, bounds.height);
            }
            else
            {
                var topCur = bounds.top;
                var topMin = 0;
                var topMax = bounds.top + bounds.height - this._minimumHeight;

                bounds.top = Math.min(Math.max(topCur + deltaY, topMin), topMax);
                bounds.height += topCur - bounds.top;

                if (topCur > bounds.top)
                {
                    result |= this.move(null, bounds.top);
                    result |= this.resize(null, bounds.height);
                }
                else
                {
                    result |= this.resize(null, bounds.height);
                    result |= this.move(null, bounds.top);
                }
            }
        }

        return result;
    },

    onVisible: function(visible)
    {ULSMyw:;ULSRwO:;
        VisioWebAccess.ScriptUtility.raiseEvent(this, "visible", visible);
    },

    onMove: function()
    {ULSMyw:;ULSRwO:;
        VisioWebAccess.ScriptUtility.raiseEvent(this, "move", null);
    },

    onResize: function()
    {ULSMyw:;ULSRwO:;
        VisioWebAccess.ScriptUtility.raiseEvent(this, "resize", null);
    },

    _initializeLayout: function()
    {ULSMyw:;ULSRwO:;
        var element = this.get_element();

        this._titleBarElement = $get(this._makeChildID("TitleBar"), element);
        this._titleElement = $get(this._makeChildID("Title"), this._titleBarElement);

        this._marginsAndCorners = new Array();
        var resizeElement = null;

        resizeElement = $get(this._makeChildID("MarginW"), element);
        if (resizeElement)
        {
            resizeElement._direction = "W";
            this._marginsAndCorners.push(resizeElement);
        }
        resizeElement = $get(this._makeChildID("MarginN"), element);
        if (resizeElement)
        {
            resizeElement._direction = "N";
            this._marginsAndCorners.push(resizeElement);
        }
        resizeElement = $get(this._makeChildID("MarginE"), element);
        if (resizeElement)
        {
            resizeElement._direction = "E";
            this._marginsAndCorners.push(resizeElement);
        }
        resizeElement = $get(this._makeChildID("MarginS"), element);
        if (resizeElement)
        {
            resizeElement._direction = "S";
            this._marginsAndCorners.push(resizeElement);
        }
        resizeElement = $get(this._makeChildID("CornerSW"), element);
        if (resizeElement)
        {
            resizeElement._direction = "SW";
            this._marginsAndCorners.push(resizeElement);
        }
        resizeElement = $get(this._makeChildID("CornerNW"), element);
        if (resizeElement)
        {
            resizeElement._direction = "NW";
            this._marginsAndCorners.push(resizeElement);
        }
        resizeElement = $get(this._makeChildID("CornerNE"), element);
        if (resizeElement)
        {
            resizeElement._direction = "NE";
            this._marginsAndCorners.push(resizeElement);
        }
        resizeElement = $get(this._makeChildID("CornerSE"), element);
        if (resizeElement)
        {
            resizeElement._direction = "SE";
            this._marginsAndCorners.push(resizeElement);
        }

        if (this._marginsAndCorners.length == 0)
            this._marginsAndCorners = null;

        var closeButtonElement = $get(this._makeChildID("CloseButton"), this._titleBarElement);
        this._closeButton = new VisioWebAccess.Button(closeButtonElement);
        this._closeButton.initialize();
    },

    _initializeHandlers: function()
    {ULSMyw:;ULSRwO:;
        var element = this.get_element();

        if (this._titleElement)
        {
            if (!this._titleMouseDownDelegate)
                this._titleMouseDownDelegate = Function.createDelegate(this, this._titleMouseDownHandler);
            if (!this._titleMouseUpDelegate)
                this._titleMouseUpDelegate = Function.createDelegate(this, this._titleMouseUpHandler);
            if (!this._titleMouseMoveDelegate)
                this._titleMouseMoveDelegate = Function.createDelegate(this, this._titleMouseMoveHandler);

            $addHandler(this._titleElement, 'mousedown', this._titleMouseDownDelegate);
            $addHandler(this._titleElement, 'mouseup', this._titleMouseUpDelegate);
            $addHandler(this._titleElement, 'mousemove', this._titleMouseMoveDelegate);
        }

        if (this._marginsAndCorners)
        {
            if (!this._resizeMouseDownDelegate)
                this._resizeMouseDownDelegate = Function.createDelegate(this, this._resizeMouseDownHandler);
            if (!this._resizeMouseUpDelegate)
                this._resizeMouseUpDelegate = Function.createDelegate(this, this._resizeMouseUpHandler);
            if (!this._resizeMouseMoveDelegate)
                this._resizeMouseMoveDelegate = Function.createDelegate(this, this._resizeMouseMoveHandler);

            var i = 0;
            var count = this._marginsAndCorners.length;
            for (i = 0; i < count; i++)
            {
                var resizeElement = this._marginsAndCorners[i];
                $addHandler(resizeElement, 'mousedown', this._resizeMouseDownDelegate);
                $addHandler(resizeElement, 'mouseup', this._resizeMouseUpDelegate);
                $addHandler(resizeElement, 'mousemove', this._resizeMouseMoveDelegate);
            }
        }

        if (!this._keyDownDelegate)
        {
            this._keyDownDelegate = Function.createDelegate(this, this._keyDownHandler);
        }
        $addHandler(element, 'keydown', this._keyDownDelegate);

        if (this._closeButton)
        {
            if (!this._closeClickDelegate)
                this._closeClickDelegate = Function.createDelegate(this, this._closeClickHandler);

            this._closeButton.get_events().addHandler("buttonclick", this._closeClickDelegate);
        }
    },

    _makeChildID: function(ID)
    {ULSMyw:;ULSRwO:;
        return String.format("{0}_{1}", this.get_element().id, ID);
    },

    _getBounds: function()
    {ULSMyw:;ULSRwO:;
        var bounds = {};
        var element = this.get_element();

        bounds.left = element.offsetLeft;
        bounds.top = element.offsetTop;
        bounds.width = element.offsetWidth;
        bounds.height = element.offsetHeight;

        return bounds;
    },

    _convertToPosition: function(clientX, clientY, offsetX, offsetY)
    {ULSMyw:;ULSRwO:;
        var element = this.get_element();
        var parentElement = element.parentNode;
        var parentLocation = Sys.UI.DomElement.getLocation(parentElement);

        var x = clientX - parentLocation.x - offsetX;
        var y = clientY - parentLocation.y - offsetY;
        var point = new Sys.UI.Point(x, y);

        return point;
    },

    _titleMouseDownHandler: function(eventObject)
    {ULSMyw:;ULSRwO:;
        var element = this.get_element();
        element.focus();

        eventObject.preventDefault();
        eventObject.stopPropagation();

        if (eventObject.button != Sys.UI.MouseButton.leftButton)
            return;
        if (eventObject.target != this._titleElement)
            return;

        this._mouseX = eventObject.offsetX;
        this._mouseY = eventObject.offsetY;
        this._isDragging = false;

        VisioWebAccess.ScriptUtility.setCapture(this._titleElement, "mouseup", this._titleMouseUpDelegate);
        VisioWebAccess.ScriptUtility.setCapture(this._titleElement, "mousemove", this._titleMouseMoveDelegate);
    },

    _titleMouseUpHandler: function(eventObject)
    {ULSMyw:;ULSRwO:;
        eventObject.preventDefault();
        eventObject.stopPropagation();

        if (this._isDragging)
        {
            this._isDragging = false;
        }

        VisioWebAccess.ScriptUtility.releaseCapture(this._titleElement, "mouseup", this._titleMouseUpDelegate);
        VisioWebAccess.ScriptUtility.releaseCapture(this._titleElement, "mousemove", this._titleMouseMoveDelegate);

        this._mouseX = null;
        this._mouseY = null;
    },

    _titleMouseMoveHandler: function(eventObject)
    {ULSMyw:;ULSRwO:;
        if (this._mouseX == null || this._mouseY == null)
            return;

        eventObject.preventDefault();
        eventObject.stopPropagation();

        if (!this._isDragging)
        {
            this._isDragging = true;
        }

        var position = this._convertToPosition(eventObject.clientX, eventObject.clientY, this._mouseX, this._mouseY);
        if (this.move(position.x, position.y))
            this.onMove();
    },

    _resizeMouseDownHandler: function(eventObject)
    {ULSMyw:;ULSRwO:;
        eventObject.preventDefault();
        eventObject.stopPropagation();

        if (eventObject.button != Sys.UI.MouseButton.leftButton)
            return;
        if (!eventObject.target || !eventObject.target._direction)
            return;

        this._captureElement = eventObject.target;
        this._mouseX = eventObject.clientX;
        this._mouseY = eventObject.clientY;
        this._isDragging = false;

        VisioWebAccess.ScriptUtility.setCapture(this._captureElement, "mouseup", this._resizeMouseUpDelegate);
        VisioWebAccess.ScriptUtility.setCapture(this._captureElement, "mousemove", this._resizeMouseMoveDelegate);
    },

    _resizeMouseUpHandler: function(eventObject)
    {ULSMyw:;ULSRwO:;
        eventObject.preventDefault();
        eventObject.stopPropagation();

        if (this._isDragging)
        {
            this._isDragging = false;
        }

        if (this._captureElement)
        {
            VisioWebAccess.ScriptUtility.releaseCapture(this._captureElement, "mouseup", this._resizeMouseUpDelegate);
            VisioWebAccess.ScriptUtility.releaseCapture(this._captureElement, "mousemove", this._resizeMouseMoveDelegate);
        }

        this._captureElement = null;
        this._mouseX = null;
        this._mouseY = null;
    },

    _resizeMouseMoveHandler: function(eventObject)
    {ULSMyw:;ULSRwO:;
        if (this._captureElement == null || this._mouseX == null || this._mouseY == null)
            return;

        eventObject.preventDefault();
        eventObject.stopPropagation();

        if (!this._isDragging)
        {
            this._isDragging = true;
        }

        var direction = this._captureElement._direction;

        var deltaX = eventObject.clientX - this._mouseX;
        if (direction == "S" || direction == "N")
            deltaX = null;

        var deltaY = eventObject.clientY - this._mouseY;
        if (direction == "E" || direction == "W")
            deltaY = null;

        if (this.resizeDelta(deltaX, deltaY, direction))
            this.onResize();

        var bounds = Sys.UI.DomElement.getBounds(this._captureElement);
        this._mouseX = bounds.x + Math.ceil(bounds.width / 2);
        this._mouseY = bounds.y + Math.ceil(bounds.height / 2);
    },

    _keyDownHandler: function(eventObject)
    {ULSMyw:;ULSRwO:;
        var element = this.get_element();

        if (eventObject.target != element)
            return;

        var horzDir = (this._direction == "rtl") ? "W" : "E";
        var vertDir = "S";
        var preventDefault = true;
        var delta = 25;

        switch (eventObject.keyCode)
        {
            case 37:
                if (eventObject.ctrlKey)
                {
                    if (this.resizeDelta(-delta, 0, horzDir))
                        this.onResize();
                }
                else
                {
                    if (this.moveDelta(-delta, 0))
                        this.onMove();
                }
                break;
            case 38:
                if (eventObject.ctrlKey)
                {
                    if (this.resizeDelta(0, -delta, vertDir))
                        this.onResize();
                }
                else
                {
                    if (this.moveDelta(0, -delta))
                        this.onMove();
                }
                break;
            case 39:
                if (eventObject.ctrlKey)
                {
                    if (this.resizeDelta(delta, 0, horzDir))
                        this.onResize();
                }
                else
                {
                    if (this.moveDelta(delta, 0))
                        this.onMove();
                }
                break;
            case 40:
                if (eventObject.ctrlKey)
                {
                    if (this.resizeDelta(0, delta, vertDir))
                        this.onResize();
                }
                else
                {
                    if (this.moveDelta(0, delta))
                        this.onMove();
                }
                break;
            default:
                preventDefault = false;
                break;
        }

        if (preventDefault)
        {
            eventObject.preventDefault();
            eventObject.stopPropagation();
        }
    },

    _closeClickHandler: function()
    {ULSMyw:;ULSRwO:;
        this.hide();
    }
}

VisioWebAccess.Frame.registerClass('VisioWebAccess.Frame', Sys.UI.Control);
 
//!-----------------------------------------------------------------------
//! Copyright (C) Microsoft Corporation. All rights reserved.
//!-----------------------------------------------------------------------
//! BlockControl.js
//! Microsoft Office Visio Web Access Locker.

Type.registerNamespace("VisioWebAccess");

VisioWebAccess.Locker = function()
{ULSMyw:;ULSRwO:;
    this._lockerElement = null;
    this._cssClassName = "VwaLocker";
}

VisioWebAccess.Locker.prototype =
{
    initialize: function()
    {
    },
    
    dispose: function()
    {ULSMyw:;ULSRwO:;
        this._lockerElement = null;
    },
    
    lockInput: function(element, insertPoint)
    {ULSMyw:;ULSRwO:;
        var e = Function._validateParams(arguments, [
            { name: "element", domElement: true },
            { name: "insertPoint", domElement: true }
        ]);
        if (e) throw e;
        
        this._lockerElement = document.createElement("div");
        this._lockerElement.className = this._cssClassName;
        element.insertBefore(this._lockerElement, insertPoint);

        this._lockerElement.style.width = String.format("{0}px", element.clientWidth);
        this._lockerElement.style.height = String.format("{0}px", element.clientHeight);
    },

    unlockInput: function()
    {ULSMyw:;ULSRwO:;
        if (!this._lockerElement)
            return;

        var parent = this._lockerElement.parentNode;
        parent.removeChild(this._lockerElement);
    },

    _resizeContent: function()
    {ULSMyw:;ULSRwO:;
        if (!this._lockerElement)
            return;

        var parent = this._lockerElement.parentNode;
        
        this._lockerElement.style.width = String.format("{0}px", parent.clientWidth);
        this._lockerElement.style.height = String.format("{0}px", parent.clientHeight);
    }
}

VisioWebAccess.Locker.registerClass("VisioWebAccess.Locker");
 
//!-----------------------------------------------------------------------
//! Copyright (C) Microsoft Corporation. All rights reserved.
//!-----------------------------------------------------------------------
//! MessageBox.js
//! Microsoft Office Visio Web Access Message Box.

Type.registerNamespace("VisioWebAccess");

VisioWebAccess.MessageBox = function(element)
{ULSMyw:;ULSRwO:;
    VisioWebAccess.MessageBox.initializeBase(this, [element]);

    this._imageElement = null;
    this._messageElement = null;
    this._detailButtonElement = null;
    this._retryButtonElement = null;
    this._okButtonElement = null;
    this._detailElement = null;

    this._buttonClickDelegate = null;

    this._locker = null;
    this._faultCode = null;
}

VisioWebAccess.MessageBox.OKButton    = 0x0001;
VisioWebAccess.MessageBox.RetryButton = 0x0002;

VisioWebAccess.MessageBox.prototype =
{
    initialize: function()
    {ULSMyw:;ULSRwO:;
        VisioWebAccess.MessageBox.callBaseMethod(this, 'initialize');

        this._locker = new VisioWebAccess.Locker();
        this._locker._cssClassName = "VwaLocker VwaMsgBoxLocker";
        this._locker.initialize();
    },

    dispose: function()
    {ULSMyw:;ULSRwO:;
        if (this._locker) this._locker.dispose();
        this._locker = null;

        if (this._imageElement) $clearHandlers(this._imageElement);
        this._imageElement = null;

        if (this._messageElement) $clearHandlers(this._messageElement);
        this._messageElement = null;

        if (this._detailButtonElement) $clearHandlers(this._detailButtonElement);
        this._detailButtonElement = null;

        if (this._retryButtonElement) $clearHandlers(this._retryButtonElement);
        this._retryButtonElement = null;

        if (this._okButtonElement) $clearHandlers(this._okButtonElement);
        this._okButtonElement = null;

        this._detailElement = null;

        this._buttonClickDelegate = null;

        VisioWebAccess.MessageBox.callBaseMethod(this, 'dispose');
    },

    showDefault: function()
    {ULSMyw:;ULSRwO:;
        VisioWebAccess.ScriptUtility.setInnerText(this._titleElement, VisioWebAccess.Res.ReportTitleError);

        this._retryButtonElement.style.display = "none";
        this._okButtonElement.style.display = "none";

        this._detailButtonElement.style.display = "none";
        VisioWebAccess.ScriptUtility.setInnerText(this._detailElement, "");

        this._closeButton.set_visible(false);
        
        VisioWebAccess.MessageBox.callBaseMethod(this, 'show');
    },

    show: function(title, icon, errorInfo, buttons)
    {ULSMyw:;ULSRwO:;
        var titleText = (title && title.length > 0) ? title : VisioWebAccess.Res.ReportTitleError;
        VisioWebAccess.ScriptUtility.setInnerText(this._titleElement, titleText);

        var imageCssClass = "VwaMessageBoxImage";
        if (icon == "info")
            imageCssClass += " VwaMessageBoxInfo";
        else if (icon == "warning")
            imageCssClass += " VwaMessageBoxWarn";
        else
            imageCssClass += " VwaMessageBoxError";
        this._imageElement.className = imageCssClass;

        var messageText = (errorInfo && errorInfo.message) ? errorInfo.message : "";
        VisioWebAccess.ScriptUtility.setInnerText(this._messageElement, messageText);

        if (!buttons) buttons = VisioWebAccess.MessageBox.OKButton | VisioWebAccess.MessageBox.RetryButton;
        this._okButtonElement.style.display = (((buttons & VisioWebAccess.MessageBox.OKButton) != 0) ? "" : "none");
        this._retryButtonElement.style.display = (((buttons & VisioWebAccess.MessageBox.RetryButton) != 0) ? "" : "none");

        var hasDetail = (errorInfo && errorInfo.detail && errorInfo.detail.length > 0);
        if (hasDetail)
        {
            this._detailButtonElement.style.display = "block";
            VisioWebAccess.ScriptUtility.setInnerText(this._detailElement, errorInfo.detail);
        }
        else
        {
            this._detailButtonElement.style.display = "none";
            VisioWebAccess.ScriptUtility.setInnerText(this._detailElement, "");
        }
        this._faultCode = errorInfo.fault;

        this._closeButton.set_visible(true);
        
        VisioWebAccess.MessageBox.callBaseMethod(this, 'show');

        if (!hasDetail && this._detailElement.style.display != "none")
        {
            this._toggleDetailPane();
        }
    },

    onVisible: function(visible)
    {ULSMyw:;ULSRwO:;
        if (visible)
        {
            var element = this.get_element();
            var parent = element.parentNode;

            if (this._locker)
                this._locker.lockInput(parent, element);

            VisioWebAccess.ScriptUtility.centerInParent(element);
            if (this._retryButtonElement.style.display != "none")
                this._retryButtonElement.focus();
            else if (this._okButtonElement.style.display != "none")
                this._okButtonElement.focus();                
        }
        else
        {
            if (this._locker)
                this._locker.unlockInput();
        }

        VisioWebAccess.MessageBox.callBaseMethod(this, 'onVisible', [visible]);
    },

    _initializeLayout: function()
    {ULSMyw:;ULSRwO:;
        VisioWebAccess.MessageBox.callBaseMethod(this, '_initializeLayout');

        var element = this.get_element();
        this._imageElement = $get(this._makeChildID("Image"), element);
        this._messageElement = $get(this._makeChildID("Message"), element);
        this._detailButtonElement = $get(this._makeChildID("DetailButton"), element);
        this._retryButtonElement = $get(this._makeChildID("RetryButton"), element);
        this._okButtonElement = $get(this._makeChildID("OKButton"), element);
        this._detailElement = $get(this._makeChildID("Detail"), element);

        this._messageElement.tabIndex = 0;
        this._detailElement.tabIndex = 0;
        this._detailElement.style.display = "none";
    },

    _initializeHandlers: function()
    {ULSMyw:;ULSRwO:;
        VisioWebAccess.MessageBox.callBaseMethod(this, '_initializeHandlers');

        if (!this._buttonClickDelegate)
            this._buttonClickDelegate = Function.createDelegate(this, this._buttonClickHandler);

        if (this._detailButtonElement)
            $addHandler(this._detailButtonElement, 'click', this._buttonClickDelegate);
        if (this._retryButtonElement)
            $addHandler(this._retryButtonElement, 'click', this._buttonClickDelegate);
        if (this._okButtonElement)
            $addHandler(this._okButtonElement, 'click', this._buttonClickDelegate);
    },

    _resizeContent: function()
    {ULSMyw:;ULSRwO:;
        if (this._locker)
            this._locker._resizeContent();

        var element = this.get_element();
        VisioWebAccess.ScriptUtility.centerInParent(element);
    },

    _toggleDetailPane: function()
    {ULSMyw:;ULSRwO:;
        var detailVisible = this._detailElement.style.display != "none";

        if (detailVisible)
        {
            this._detailElement.style.display = "none";
        }
        else
        {
            this._detailElement.style.display = "block";
        }
    },

    _buttonClickHandler: function(eventObject)
    {ULSMyw:;ULSRwO:;
        var targetElement = eventObject.target;
        if (!targetElement)
            return;

        if (targetElement == this._detailButtonElement)
        {
            this._toggleDetailPane();
        }
        else if (targetElement == this._retryButtonElement)
        {
            VisioWebAccess.ScriptUtility.raiseEvent(this, "buttonclick", "Retry");
        }
        else if (targetElement == this._okButtonElement)
        {
            VisioWebAccess.ScriptUtility.raiseEvent(this, "buttonclick", "OK");
        }
    }
}

VisioWebAccess.MessageBox.registerClass('VisioWebAccess.MessageBox', VisioWebAccess.Frame);
 
//!-----------------------------------------------------------------------
//! Copyright (C) Microsoft Corporation. All rights reserved.
//!-----------------------------------------------------------------------
//! NotificationBar.js
//! Microsoft Office Visio Web Access Notification Bar.

Type.registerNamespace("VisioWebAccess");

VisioWebAccess.NotificationBar = function(element)
{ULSMyw:;ULSRwO:;
    VisioWebAccess.NotificationBar.initializeBase(this, [element]);

    this._entries = null;
}

VisioWebAccess.NotificationBar.prototype =
{
    initialize: function()
    {ULSMyw:;ULSRwO:;
        Sys.Debug.trace("VisioWebAccess.NotificationBar.initialize");

        VisioWebAccess.NotificationBar.callBaseMethod(this, "initialize");

        this._initializeLayout();
        this._initializeHandlers();
    },

    dispose: function()
    {ULSMyw:;ULSRwO:;
        Sys.Debug.trace("VisioWebAccess.NotificationBar.dispose");

        if (this._entries)
        {
            var count = this._entries.length;
            var i = 0;
            for (i = 0; i < count; i++)
            {
                var entry = this._entries[i];
                if (entry) entry.dispose();
            }
            this._entries = null;
        }

        var element = this.get_element();
        if (element) $clearHandlers(element);

        VisioWebAccess.NotificationBar.callBaseMethod(this, "dispose");
    },

    findEntry: function(name)
    {ULSMyw:;ULSRwO:;
        var result = null;
        var entry = null;
        var count = this._entries.length;
        var i = 0;

        for (i = 0; (result == null && i < count); i++)
        {
            entry = this._entries[i];
            if (entry && entry.get_name() == name)
                result = entry;
        }

        return result;
    },

    showEntry: function(name)
    {ULSMyw:;ULSRwO:;
        var entry = this.findEntry(name);
        if (entry) entry.show();
    },

    hideEntry: function(name)
    {ULSMyw:;ULSRwO:;
        var entry = this.findEntry(name);
        if (entry) entry.hide();
    },
    
    addActionHandler: function(handler)
    {ULSMyw:;ULSRwO:;
        var entry = null;
        var count = this._entries.length;
        var i = 0;

        for (i = 0; i < count; i++)
        {
            entry = this._entries[i];
            if (entry) entry.get_events().addHandler("action", handler);
        }
    },
    
    _initializeLayout: function()
    {ULSMyw:;ULSRwO:;
        var element = this.get_element();
        var entryElement = null;
        var entry = null;

        this._entries = new Array();

        entryElement = $get(this._makeChildID("Silverlight"), element);
        entry = new VisioWebAccess.SilverlightBarEntry(entryElement);
        entry.initialize();
        this._entries.push(entry);

        entryElement = $get(this._makeChildID("SilverlightDeprecate"), element);
        entry = new VisioWebAccess.SilverlightDeprecateBarEntry(entryElement);
        entry.initialize();
        this._entries.push(entry);

        entryElement = $get(this._makeChildID("Refresh"), element);
        entry = new VisioWebAccess.RefreshBarEntry(entryElement);
        entry.initialize();
        this._entries.push(entry);
    },

    _initializeHandlers: function()
    {
    },

    _makeChildID: function(ID)
    {ULSMyw:;ULSRwO:;
        return String.format("{0}_{1}", this.get_element().id, ID);
    }
}

VisioWebAccess.NotificationBar.registerClass("VisioWebAccess.NotificationBar", Sys.UI.Control); 
//!-----------------------------------------------------------------------
//! Copyright (C) Microsoft Corporation. All rights reserved.
//!-----------------------------------------------------------------------
//! NotificationBarEntry.js
//! Microsoft Office Visio Web Access Notification Bar Entry.

Type.registerNamespace("VisioWebAccess");

VisioWebAccess.NotificationBarEntry = function(element)
{ULSMyw:;ULSRwO:;
    VisioWebAccess.NotificationBarEntry.initializeBase(this, [element]);

    this._name = null;
    
    this._imageElement = null;
    this._titleElement = null;
    this._bodyElement = null;
    this._closeButton = null;

    this._closeClickDelegate = null;
}

VisioWebAccess.NotificationBarEntry.prototype =
{
    initialize: function()
    {ULSMyw:;ULSRwO:;
        VisioWebAccess.NotificationBarEntry.callBaseMethod(this, "initialize");

        this._initializeLayout();
        this._initializeHandlers();
    },

    dispose: function()
    {ULSMyw:;ULSRwO:;
        if (this._closeButton) this._closeButton.dispose();
        this._closeButton = null;

        var element = this.get_element();
        if (element) { $clearHandlers(element); }

        this._imageElement = null;
        this._titleElement = null;
        this._bodyElement = null;

        this._closeClickDelegate = null;

        VisioWebAccess.NotificationBarEntry.callBaseMethod(this, "dispose");
    },

    get_name: function()
    {ULSMyw:;ULSRwO:;
        return this._name;
    },

    set_name: function(value)
    {ULSMyw:;ULSRwO:;
        this._name = value;
    },

    show: function()
    {ULSMyw:;ULSRwO:;
        this.set_visible(true);
    },

    hide: function()
    {ULSMyw:;ULSRwO:;
        this.set_visible(false);
    },

    onAction: function(actionName)
    {ULSMyw:;ULSRwO:;
        VisioWebAccess.ScriptUtility.raiseEvent(this, "action", actionName);
    },

    onClose: function()
    {ULSMyw:;ULSRwO:;
        this.set_visible(false);
    },

    _initializeLayout: function()
    {ULSMyw:;ULSRwO:;
        var element = this.get_element();

        this._imageElement = $get(this._makeChildID("Image"), element);
        this._titleElement = $get(this._makeChildID("Title"), element);
        this._bodyElement = $get(this._makeChildID("Body"), element);

        var closeButtonElement = $get(this._makeChildID("CloseButton"), element);
        this._closeButton = new VisioWebAccess.Button(closeButtonElement);
        this._closeButton.initialize();
    },

    _initializeHandlers: function()
    {ULSMyw:;ULSRwO:;
        if (!this._closeClickDelegate)
            this._closeClickDelegate = Function.createDelegate(this, this._closeClickHandler);

        this._closeButton.get_events().addHandler("buttonclick", this._closeClickDelegate);
    },

    _makeChildID: function(ID)
    {ULSMyw:;ULSRwO:;
        return String.format("{0}_{1}", this.get_element().id, ID);
    },

    _setButtonStyles: function(button)
    {ULSMyw:;ULSRwO:;
        button._cssClassNormal = "VwaNotifButtonNormal";
        button._cssClassHover = "VwaNotifButtonHover";
        button._cssClassSelected = "VwaNotifButtonPressed";
        button._cssClassSelectedHover = "VwaNotifButtonPressed";
        button._cssClassPressed = "VwaNotifButtonPressed";
    },

    _closeClickHandler: function()
    {ULSMyw:;ULSRwO:;
        this.onClose();
    }
}

VisioWebAccess.NotificationBarEntry.registerClass("VisioWebAccess.NotificationBarEntry", Sys.UI.Control);

//!----- SilverlightBarEntry

VisioWebAccess.SilverlightBarEntry = function(element)
{ULSMyw:;ULSRwO:;
    VisioWebAccess.SilverlightBarEntry.initializeBase(this, [element]);

    this._downloadElement = null;
    this._downloadDelegate = null;
}

VisioWebAccess.SilverlightBarEntry.prototype =
{
    initialize: function()
    {ULSMyw:;ULSRwO:;
        VisioWebAccess.SilverlightBarEntry.callBaseMethod(this, "initialize");

        this.set_name("Silverlight");
    },

    dispose: function()
    {ULSMyw:;ULSRwO:;
        if (this._downloadElement) $clearHandlers(this._downloadElement);
        this._downloadElement = null;

        this._downloadDelegate = null;

        VisioWebAccess.SilverlightBarEntry.callBaseMethod(this, "dispose");
    },

    show: function()
    {ULSMyw:;ULSRwO:;
        if (document.cookie && document.cookie.indexOf("VwaNoSilverlight=1") >= 0)
            return;

        VisioWebAccess.SilverlightBarEntry.callBaseMethod(this, "show");
    },

    onClose: function()
    {ULSMyw:;ULSRwO:;
        this._createCookie();

        VisioWebAccess.SilverlightBarEntry.callBaseMethod(this, "onClose");
    },

    _createCookie: function()
    {ULSMyw:;ULSRwO:;
        var expires = new Date();
        expires.setDate(expires.getDate() + 7); // 7 days;

        document.cookie = String.format("VwaNoSilverlight=1;expires={0};path=/",
            expires.toUTCString());
    },

    _initializeLayout: function()
    {ULSMyw:;ULSRwO:;
        VisioWebAccess.SilverlightBarEntry.callBaseMethod(this, "_initializeLayout");

        var element = this.get_element();
        this._downloadElement = $get(this._makeChildID("Download"), element);
    },

    _initializeHandlers: function()
    {ULSMyw:;ULSRwO:;
        VisioWebAccess.SilverlightBarEntry.callBaseMethod(this, "_initializeHandlers");

        if (!this._downloadDelegate)
        {
            this._downloadDelegate = Function.createDelegate(this, this._downloadHandler);
        }

        $addHandler(this._downloadElement, "click", this._downloadDelegate);
    },

    _downloadHandler: function(eventObject)
    {ULSMyw:;ULSRwO:;
        if (!eventObject || eventObject.target != this._downloadElement)
            return;

        this.onAction("DownloadSilverlight");
    }
}

VisioWebAccess.SilverlightBarEntry.registerClass("VisioWebAccess.SilverlightBarEntry", VisioWebAccess.NotificationBarEntry);

//!----- SilverlightDeprecateBarEntry
VisioWebAccess.SilverlightDeprecateBarEntry = function (element) {ULSMyw:;ULSRwO:;
    VisioWebAccess.SilverlightDeprecateBarEntry.initializeBase(this, [element]);

    this._learnMoreElement = null;
    this._learnMoreDelegate = null;
    this._isAlreadyShown = false;
}

VisioWebAccess.SilverlightDeprecateBarEntry.prototype =
{
    initialize: function () {ULSMyw:;ULSRwO:;
        VisioWebAccess.SilverlightDeprecateBarEntry.callBaseMethod(this, "initialize");
        this.set_name("SilverlightDeprecate");
    },

    dispose: function () {ULSMyw:;ULSRwO:;
        if (this._learnMoreElement) $clearHandlers(this._learnMoreElement);
        this._learnMoreElement = null;

        this._learnMoreDelegate = null;

        VisioWebAccess.SilverlightDeprecateBarEntry.callBaseMethod(this, "dispose");
    },

    show: function () {ULSMyw:;ULSRwO:;
        if (this._isAlreadyShown)
            return;
        VisioWebAccess.SilverlightDeprecateBarEntry.callBaseMethod(this, "show");
        this._isAlreadyShown = true;
    },

    onClose: function () {ULSMyw:;ULSRwO:;
        VisioWebAccess.SilverlightDeprecateBarEntry.callBaseMethod(this, "onClose");
    },

    _initializeLayout: function () {ULSMyw:;ULSRwO:;
        VisioWebAccess.SilverlightDeprecateBarEntry.callBaseMethod(this, "_initializeLayout");

        var element = this.get_element();
        this._learnMoreElement = $get(this._makeChildID("learnMore"), element);
    },

    _initializeHandlers: function () {ULSMyw:;ULSRwO:;
        VisioWebAccess.SilverlightDeprecateBarEntry.callBaseMethod(this, "_initializeHandlers");

        if (!this._learnMoreDelegate) {
            this._learnMoreDelegate = Function.createDelegate(this, this._learnMoreHandler);
        }

        $addHandler(this._learnMoreElement, "click", this._learnMoreDelegate);
    },

    _learnMoreHandler: function (eventObject) {ULSMyw:;ULSRwO:;
        if (!eventObject || eventObject.target != this._learnMoreElement)
            return;

        this.onAction("learnMoreSilverlightDeprecate");
    }
}

VisioWebAccess.SilverlightDeprecateBarEntry.registerClass("VisioWebAccess.SilverlightDeprecateBarEntry", VisioWebAccess.NotificationBarEntry);

//!----- RefreshBarEntry

VisioWebAccess.RefreshBarEntry = function(element)
{ULSMyw:;ULSRwO:;
    VisioWebAccess.RefreshBarEntry.initializeBase(this, [element]);

    this._alwaysButton = null;
    this._onceButton = null;
    this._refreshDelegate = null;

    this._documentID = null;
    this._userID = null;
    this._documentTimestamp = null;
}

VisioWebAccess.RefreshBarEntry.prototype =
{
    initialize: function()
    {ULSMyw:;ULSRwO:;
        VisioWebAccess.RefreshBarEntry.callBaseMethod(this, "initialize");

        this.set_name("Refresh");
    },

    dispose: function()
    {ULSMyw:;ULSRwO:;
        if (this._alwaysButton) this._alwaysButton.dispose();
        this._alwaysButton = null;

        if (this._onceButton) this._onceButton.dispose();
        this._onceButton = null;

        this._refreshDelegate = null;

        VisioWebAccess.RefreshBarEntry.callBaseMethod(this, "dispose");
    },

    show: function()
    {ULSMyw:;ULSRwO:;
        var cookieData = String.format("VwaRefresh{0}{1}={2}", this._documentID, this._userID, this._documentTimestamp);

        if (document.cookie && document.cookie.indexOf(cookieData) >= 0)
        {
            return;
        }

        VisioWebAccess.RefreshBarEntry.callBaseMethod(this, "show");
    },

    onAction: function(actionName)
    {ULSMyw:;ULSRwO:;
        if (actionName == "RefreshAlways")
        {
            this._createCookie(2);
        }
        else if (actionName == "RefreshOnce")
        {
            this._createCookie(1);
        }

        VisioWebAccess.RefreshBarEntry.callBaseMethod(this, "onAction", [actionName]);
    },

    _createCookie: function(value)
    {ULSMyw:;ULSRwO:;
        if (!this._documentID || this._documentID.length == 0)
            return;

        if (!this._documentTimestamp || this._documentTimestamp.length == 0)
            return;

        if (value == 1)
        {
            document.cookie = String.format("VwaRefresh{0}{1}={2};path=/",
                this._documentID, this._userID, this._documentTimestamp);
            return;
        }

        if (value == 2)
        {
            var expires = new Date();
            expires.setDate(expires.getDate() + 7); // 7 days;

            document.cookie = String.format("VwaRefresh{0}{1}={2};path=/;expires={3}",
                this._documentID, this._userID, this._documentTimestamp, expires.toUTCString());
            return;
        }
    },

    _initializeLayout: function()
    {ULSMyw:;ULSRwO:;
        VisioWebAccess.RefreshBarEntry.callBaseMethod(this, "_initializeLayout");

        var element = this.get_element();
        var alwaysElement = $get(this._makeChildID("Always"), element);
        var onceElement = $get(this._makeChildID("Once"), element);

        this._alwaysButton = new VisioWebAccess.Button(alwaysElement);
        this._alwaysButton.initialize();
        this._setButtonStyles(this._alwaysButton);

        this._onceButton = new VisioWebAccess.Button(onceElement);
        this._onceButton.initialize();
        this._setButtonStyles(this._onceButton);
    },

    _initializeHandlers: function()
    {ULSMyw:;ULSRwO:;
        VisioWebAccess.RefreshBarEntry.callBaseMethod(this, "_initializeHandlers");

        if (!this._refreshDelegate)
        {
            this._refreshDelegate = Function.createDelegate(this, this._refreshHandler);
        }

        this._alwaysButton.get_events().addHandler("buttonclick", this._refreshDelegate);
        this._onceButton.get_events().addHandler("buttonclick", this._refreshDelegate);
    },

    _refreshHandler: function(sender, eventArgs)
    {ULSMyw:;ULSRwO:;
        this.onAction(eventArgs);
    }
}

VisioWebAccess.RefreshBarEntry.registerClass("VisioWebAccess.RefreshBarEntry", VisioWebAccess.NotificationBarEntry);
 
//!-----------------------------------------------------------------------
//! Copyright (C) Microsoft Corporation. All rights reserved.
//!-----------------------------------------------------------------------
//! ProgressControl.js
//! Microsoft Office Visio Web Access Progress Control.

Type.registerNamespace("VisioWebAccess");

VisioWebAccess.ProgressControl = function(element) 
{ULSMyw:;ULSRwO:;
    VisioWebAccess.ProgressControl.initializeBase(this, [element]);
    
    this._displayMode = -1;
    
    this._tableElement = null;
    this._textElement = null;
    this._inputElement = null;

    this._cancelClickDelegate = null;

    this._locker = null;
}

VisioWebAccess.ProgressControl.displayModeLoading = 0;
VisioWebAccess.ProgressControl.displayModeRefreshing = 1;

VisioWebAccess.ProgressControl.prototype =
{
    initialize: function()
    {ULSMyw:;ULSRwO:;
        Sys.Debug.trace("VisioWebAccess.ProgressControl.initialize");

        VisioWebAccess.ProgressControl.callBaseMethod(this, "initialize");

        this._initializeLayout();
        this._initializeHandlers();

        this._locker = new VisioWebAccess.Locker();
        this._locker._cssClassName = "VwaLocker VwaUpdateLocker";
        this._locker.initialize();        
    },

    dispose: function()
    {ULSMyw:;ULSRwO:;
        Sys.Debug.trace("VisioWebAccess.ProgressControl.dispose");

        if (this._locker) this._locker.dispose();
        this._locker = null;

        if (this._tableElement) $clearHandlers(this._tableElement);
        this._tableElement = null;

        if (this._textElement) $clearHandlers(this._textElement);
        this._textElement = null;

        if (this._inputElement) $clearHandlers(this._inputElement);
        this._inputElement = null;

        var element = this.get_element();
        if (element != null) { $clearHandlers(element); }

        this._cancelClickDelegate = null;

        VisioWebAccess.ProgressControl.callBaseMethod(this, "dispose");
    },

    setDisplayMode: function(mode)
    {ULSMyw:;ULSRwO:;
        var e = Function._validateParams(arguments, [
            { name: "mode", mayBeNull: false, type: Number, expectedInteger: true }
        ]);
        if (e) throw e;

        if (mode == this._displayMode)
            return;

        if (mode == VisioWebAccess.ProgressControl.displayModeLoading)
        {
            this.get_element().className = "VwaProgressControl VwaProgressLoading";
            this._inputElement.className = "VwaProgressControl VwaProgressLoading";
            VisioWebAccess.ScriptUtility.setInnerText(this._textElement, VisioWebAccess.Res.StatusLoading);
        }
        else if (mode == VisioWebAccess.ProgressControl.displayModeRefreshing)
        {
            this.get_element().className = "VwaProgressControl VwaProgressRefreshing";
            this._inputElement.className = "VwaProgressControl VwaProgressRefreshing";
            VisioWebAccess.ScriptUtility.setInnerText(this._textElement, VisioWebAccess.Res.StatusRefreshing);
        }
        else
        {
            throw Error.argument("mode");
        }

        this._displayMode = mode;
    },

    show: function()
    {ULSMyw:;ULSRwO:;
        if (this.get_visible())
            return;
            
        var element = this.get_element();
        var parent = element.parentNode;

        if (this._locker)
            this._locker.lockInput(parent, element);

        this.set_visible(true);
        VisioWebAccess.ScriptUtility.centerInParent(element);
    },

    hide: function()
    {ULSMyw:;ULSRwO:;
        if (!this.get_visible())
            return;

        if (this._locker)
            this._locker.unlockInput();

        this.set_visible(false);
    },

    _initializeLayout: function()
    {ULSMyw:;ULSRwO:;
        var element = this.get_element();

        this._tableElement = element.getElementsByTagName("TABLE")[0];
        this._textElement = this._tableElement.getElementsByTagName("SPAN")[0];
        this._inputElement = this._tableElement.getElementsByTagName("INPUT")[0];
    },

    _initializeHandlers: function()
    {ULSMyw:;ULSRwO:;
        if (this._cancelClickDelegate == null)
        {
            this._cancelClickDelegate = Function.createDelegate(this, this._cancelClickHandler);
        }
        $addHandler(this._inputElement, "click", this._cancelClickDelegate);
    },

    _resizeContent: function()
    {ULSMyw:;ULSRwO:;
        if (this._locker)
            this._locker._resizeContent();

        var element = this.get_element();
        VisioWebAccess.ScriptUtility.centerInParent(element);
    },

    _cancelClickHandler: function(eventObject)
    {ULSMyw:;ULSRwO:;
        this.hide();
        VisioWebAccess.ScriptUtility.raiseEvent(this, "cancel", null);
    }
}
    
VisioWebAccess.ProgressControl.registerClass("VisioWebAccess.ProgressControl", Sys.UI.Control);
 
//!-----------------------------------------------------------------------
//! Copyright (C) Microsoft Corporation. All rights reserved.
//!-----------------------------------------------------------------------
//! Diagram.js
//! Microsoft Office Visio Web Access Diagram.

Type.registerNamespace("VisioWebAccess");

VisioWebAccess.Diagram = function()
{ULSMyw:;ULSRwO:;
    this._document = null;

    this._pageList = new Array();
    this._currentPageIndex = -1;
    
    this._shapeList = new Array();
    this._idShapeDictionary = {};
    this._nameShapeDictionary = {};
    this._guidShapeDictionary = {};
    this._selectedShapeIndex = -1;
}

VisioWebAccess.Diagram.prototype =
{
    initialize: function(shapeInfo, pageIndex)
    {ULSMyw:;ULSRwO:;
        var e = Function._validateParams(arguments, [
            { name: "shapeInfo", mayBeNull: true, type: String },
            { name: "pageIndex", mayBeNull: true, type: Number, expectedInteger: true }
        ]);
        if (e) throw e;

        if (shapeInfo != null && shapeInfo.length > 0)
        {
            this._document = VisioWebAccess.ScriptUtility.createXmlDocumentFromString(shapeInfo);
            Sys.Debug.assert(this._document != null);

            this._loadPages();
            Sys.Debug.assert(this._pageList.length > 0);

            this._loadShapes();
        }
        else
        {
            this._document = null;
            Array.clear(this._shapeList);
            this._idShapeDictionary = {};
            this._nameShapeDictionary = {};
            this._guidShapeDictionary = {};
        }

        if (pageIndex != null)
        {
            this._currentPageIndex = pageIndex;
        }
        else
        {
            this._currentPageIndex = ((this._pageList.length > 0) ? 0 : -1);
        }
        Sys.Debug.assert(this._currentPageIndex >= -1);

        if (this._document != null &&
            this._currentPageIndex >= 0)
        {
            this._loadPageInfo(this._currentPageIndex);
        }

        this._selectedShapeIndex = -1;
    },

    dispose: function()
    {ULSMyw:;ULSRwO:;
        this._document = null;
        this._pageList = null;
        this._shapeList = null;
        this._idShapeDictionary = null;
        this._nameShapeDictionary = null;
        this._guidShapeDictionary = null;
    },

    //! Flags ----------------------------------------------------------------

    getDocumentID: function()
    {ULSMyw:;ULSRwO:;
        var documentID = null;

        if (this._document != null)
        {
            documentID = this._document.documentElement.getAttribute("DocumentID");
        }

        return documentID;
    },

    getDocumentTimestamp: function()
    {ULSMyw:;ULSRwO:;
        var documentTimestamp = null;

        if (this._document != null)
        {
            documentTimestamp = this._document.documentElement.getAttribute("DocumentTimestamp");
        }

        return documentTimestamp;
    },

    getConflict: function()
    {ULSMyw:;ULSRwO:;
        var conflict = 0;
        var attribute = null;

        if (this._document != null)
        {
            attribute = this._document.documentElement.getAttribute("Conflict");
        }

        if (attribute != null)
        {
            conflict = parseInt(attribute);
            if (isNaN(conflict)) { conflict = 1; }
        }

        return (conflict != 0);
    },

    getRefreshWarning: function()
    {ULSMyw:;ULSRwO:;
        var warning = 0;
        var attribute = null;

        if (this._document != null)
        {
            attribute = this._document.documentElement.getAttribute("RefreshWarning");
        }

        if (attribute != null)
        {
            warning = parseInt(attribute);
            if (isNaN(warning)) { warning = 1; }
        }

        return (warning != 0);
    },

    getAutoRefreshInterval: function()
    {ULSMyw:;ULSRwO:;
        var interval = 0;
        var attribute = null;

        if (this._document != null)
        {
            attribute = this._document.documentElement.getAttribute("AutoRefresh");
        }

        if (attribute != null)
        {
            interval = parseInt(attribute);
            if (isNaN(interval)) { interval = 0; }
        }

        return interval;
    },

    getRequiresCheckout: function()
    {ULSMyw:;ULSRwO:;
        var requiresCheckout = 0;
        var attribute = null;

        if (this._document != null)
        {
            attribute = this._document.documentElement.getAttribute("RequiresCheckout");
        }

        if (attribute != null)
        {
            requiresCheckout = parseInt(attribute);
            if (isNaN(requiresCheckout)) { requiresCheckout = 0; }
        }

        return (requiresCheckout != 0);
    },

    getViewOnly: function ()
    {ULSMyw:;ULSRwO:;
        var viewOnly = 0;
        var attribute = null;

        if (this._document != null)
        {
            attribute = this._document.documentElement.getAttribute("ViewOnly");
        }

        if (attribute != null)
        {
            viewOnly = parseInt(attribute);
            if (isNaN(viewOnly)) { viewOnly = 0; }
        }

        return (viewOnly != 0);
    },

    //! Pages ----------------------------------------------------------------

    getPageCount: function()
    {ULSMyw:;ULSRwO:;
        return this._pageList.length;
    },

    getPages: function()
    {ULSMyw:;ULSRwO:;
        return this._pageList;
    },

    getPageIndex: function(pageName)
    {ULSMyw:;ULSRwO:;
        var e = Function._validateParams(arguments, [
            { name: "pageName", mayBeNull: false, type: String }
        ]);
        if (e) throw e;

        var index = -1;
        var i = 0;

        for (i = 0; (i < this._pageList.length && index < 0); i++)
        {
            if (pageName == this._pageList[i].name) { index = i; }
        }

        return index;
    },

    getPageAtIndex: function(index)
    {ULSMyw:;ULSRwO:;
        var e = Function._validateParams(arguments, [
            { name: "index", mayBeNull: false, type: Number, expectedInteger: true }
        ]);
        if (e) throw e;

        return ((index >= 0 && index < this._pageList.length) ? this._pageList[index] : null);
    },

    getPageByName: function(name)
    {ULSMyw:;ULSRwO:;
        return this.getPageAtIndex(this.getPageIndex(name));
    },

    getCurrentPageIndex: function()
    {ULSMyw:;ULSRwO:;
        Sys.Debug.assert(this._currentPageIndex >= -1 &&
            (this._currentPageIndex < this._pageList.length || this._pageList.length == 0));

        return this._currentPageIndex;
    },

    getCurrentPage: function()
    {ULSMyw:;ULSRwO:;
        Sys.Debug.assert(this._currentPageIndex >= -1 &&
            (this._currentPageIndex < this._pageList.length || this._pageList.length == 0));

        return this.getPageAtIndex(this._currentPageIndex);
    },

    //! Shapes ---------------------------------------------------------------

    getShapeCount: function()
    {ULSMyw:;ULSRwO:;
        return this._shapeList.length;
    },

    getShapes: function()
    {ULSMyw:;ULSRwO:;
        return this._shapeList;
    },

    getShapeIndex: function(name)
    {ULSMyw:;ULSRwO:;
        var shapeByName = this.getShapeByName(name);
        if (shapeByName == null)
        {
            return -1;
        }

        var index = shapeByName._index;

        var shapeAtIndex = this.getShapeAtIndex(index);
        Sys.Debug.assert(shapeByName.name == shapeAtIndex.name);

        return index;
    },

    getShapeAtIndex: function(index)
    {ULSMyw:;ULSRwO:;
        var e = Function._validateParams(arguments, [
            { name: "index", mayBeNull: false, type: Number, expectedInteger: true }
        ]);
        if (e) throw e;

        return ((index >= 0 && index < this._shapeList.length) ? this._shapeList[index] : null);
    },

    getShapeByName: function(name)
    {ULSMyw:;ULSRwO:;
        var e = Function._validateParams(arguments, [
            { name: "name", mayBeNull: false, type: String }
        ]);
        if (e) throw e;

        return this._idShapeDictionary[name];
    },

    getShapeByDisplayName: function(displayName)
    {ULSMyw:;ULSRwO:;
        var e = Function._validateParams(arguments, [
            { name: "displayName", mayBeNull: false, type: String }
        ]);
        if (e) throw e;

        return this._nameShapeDictionary[displayName];
    },

    getShapeByGuid: function(guid)
    {ULSMyw:;ULSRwO:;
        var e = Function._validateParams(arguments, [
            { name: "guid", mayBeNull: false, type: String }
        ]);
        if (e) throw e;

        return this._guidShapeDictionary[guid];
    },

    getShapeHyperlinks: function(shapeName)
    {ULSMyw:;ULSRwO:;
        var xPath = String.format("/Page/ShapeInfo[@Name='{0}']/Hyperlinks/Hyperlink", shapeName);
        var hyperlinkNodeList = VisioWebAccess.ScriptUtility.selectNodes(this._document.documentElement, xPath);

        var hyperlinkItems = new Array();

        if (hyperlinkNodeList != null)
        {
            var hyperlinkItem = null;
            for (var i = 0; i < hyperlinkNodeList.length; i++)
            {
                var hyperlinkItem = VisioWebAccess.Diagram._createHyperlinkItem(hyperlinkNodeList[i]);
                hyperlinkItems.push(hyperlinkItem);
            }
        }

        return hyperlinkItems;
    },

    getShapeData: function(shapeName)
    {ULSMyw:;ULSRwO:;
        var xPath = String.format("/Page/ShapeInfo[@Name='{0}']/ShapeDataItems/ShapeData", shapeName);
        var dataNodeList = VisioWebAccess.ScriptUtility.selectNodes(this._document.documentElement, xPath);

        var dataItems = new Array();

        if (dataNodeList != null)
        {
            var dataItem = null;
            var i = 0;

            for (i = 0; i < dataNodeList.length; i++)
            {
                dataItem = VisioWebAccess.Diagram._createDataItem(dataNodeList[i]);
                dataItems.push(dataItem);
            }
        }

        return dataItems;
    },

    getSelectedShapeIndex: function()
    {ULSMyw:;ULSRwO:;
        Sys.Debug.assert(this._selectedShapeIndex >= -1 &&
            this._selectedShapeIndex < this._shapeList.length);

        return this._selectedShapeIndex;
    },

    setSelectedShapeIndex: function(index)
    {ULSMyw:;ULSRwO:;
        var e = Function._validateParams(arguments, [
            { name: "index", mayBeNull: false, type: Number, expectedInteger: true }
        ]);
        if (e) throw e;

        if (index < -1 || index >= this._shapeList.length)
        {
            throw Error.argument("index");
        }

        var shape = null;
        if (index >= 0)
        {
            shape = this.getShapeAtIndex(index);
            Sys.Debug.assert(shape.layout != null);
        }

        this._selectedShapeIndex = index;

        var page = this.getCurrentPage();
        page.selectedShapeName = (shape != null) ? shape.name : null;
    },

    getSelectedShape: function()
    {ULSMyw:;ULSRwO:;
        Sys.Debug.assert(this._selectedShapeIndex >= -1 &&
            this._selectedShapeIndex < this._shapeList.length);

        if (this._selectedShapeIndex >= 0 && this._selectedShapeIndex < this._shapeList.length)
        {
            return this.getShapeAtIndex(this._selectedShapeIndex);
        }

        return null;
    },

    setSelectedShape: function(shapeName)
    {ULSMyw:;ULSRwO:;
        var e = Function._validateParams(arguments, [
            { name: "shapeName", mayBeNull: false, type: String }
        ]);
        if (e) throw e;

        var shape = this.getShapeByName(shapeName);
        if (shape == null)
        {
            throw Error.argument("shapeName");
        }
        Sys.Debug.assert(shape.layout != null);

        this._selectedShapeIndex = shape._index;

        var page = this.getCurrentPage();
        page.selectedShapeName = shape.name;
    },

    getPrevSelIndex: function(currentIndex)
    {ULSMyw:;ULSRwO:;
        var index = -1;
        var shapeCount = this._shapeList.length;

        if (currentIndex <= shapeCount)
        {
            var i = 0;
            for (i = currentIndex - 1; (i >= 0 && index < 0); i--)
            {
                var shape = this._shapeList[i];
                if (shape.layout != null) { index = i; }
            }
        }

        return index;
    },

    getNextSelIndex: function(currentIndex)
    {ULSMyw:;ULSRwO:;
        var index = -1;
        var shapeCount = this._shapeList.length;

        if (currentIndex >= -1)
        {
            var i = 0;
            for (i = currentIndex + 1; (i < shapeCount && index < 0); i++)
            {
                var shape = this._shapeList[i];
                if (shape.layout != null) { index = i; }
            }
        }

        return index;
    },

    //! ----------------------------------------------------------------------

    _loadPages: function()
    {ULSMyw:;ULSRwO:;
        var xPath = "/Page/Pages/Page"; // document version 10
        var pageNodeList = VisioWebAccess.ScriptUtility.selectNodes(this._document.documentElement, xPath);
        if (pageNodeList.length <= 0)
        {
            xPath = "/Page/Pages/PageInfo"; // document version 11
            pageNodeList = VisioWebAccess.ScriptUtility.selectNodes(this._document.documentElement, xPath);
        }

        var pageList = new Array();
        var pageItem = null;
        var existingPageItem = null;
        var i = 0;

        for (i = 0; i < pageNodeList.length; i++)
        {
            pageItem = VisioWebAccess.Diagram._createPageItem(pageNodeList[i]);
            existingPageItem = this.getPageByName(pageItem.name);

            if (existingPageItem != null)
            {
                pageList.push(existingPageItem);
            }
            else
            {
                pageList.push(pageItem);
            }
        }

        this._pageList = pageList;
    },

    _loadPageInfo: function(pageIndex)
    {ULSMyw:;ULSRwO:;
        var xPath = "/Page";
        var pageNode = VisioWebAccess.ScriptUtility.selectSingleNode(this._document.documentElement, xPath);

        var page = this.getPageAtIndex(pageIndex);
        Sys.Debug.assert(page != null);

        if (page.zoom == null)
        {
            var zoomStr = pageNode.getAttribute("Zoom");
            var zoom = parseFloat(zoomStr);
            if (isNaN(zoom)) { zoom = 1; }
            if(zoom > 0) { zoom = zoom * 100 };

            page.zoom = Math.round(zoom);
        }

        page.offsetTransform = false;

        if (page.offsetX == null && page.zoom > 0)
        {
            var offsetXStr = pageNode.getAttribute("OffsetX");
            var offsetX = parseFloat(offsetXStr);
            if (!isNaN(offsetX))
            {
                page.offsetX = Math.round(offsetX);
                page.offsetTransform = true;
            }
        }

        if (page.offsetY == null && page.zoom > 0)
        {
            var offsetYStr = pageNode.getAttribute("OffsetY");
            var offsetY = parseFloat(offsetYStr);
            if (!isNaN(offsetY))
            {
                page.offsetY = Math.round(offsetY);
                page.offsetTransform = true;
            }
        }

        var boundsStr = pageNode.getAttribute("ContentBounds");
        if (boundsStr && boundsStr.length > 0)
        {
            boundsStr = boundsStr.replace(/\\{/g, "{");
            boundsStr = boundsStr.replace(/\\}/g, "}");
            page.contentBounds = Sys.Serialization.JavaScriptSerializer.deserialize(boundsStr, true);
        }
    },

    _loadShapes: function()
    {ULSMyw:;ULSRwO:;
        Array.clear(this._shapeList);
        this._idShapeDictionary = {};
        this._nameShapeDictionary = {};
        this._guidShapeDictionary = {};

        var xPath = "/Page/ShapeInfo";
        shapeNodeList = VisioWebAccess.ScriptUtility.selectNodes(this._document.documentElement, xPath);

        var shapeItem = null;
        var i = 0;

        for (i = 0; i < shapeNodeList.length; i++)
        {
            shapeItem = VisioWebAccess.Diagram._createShapeItem(shapeNodeList[i])
            shapeItem["_index"] = i;
            this._shapeList.push(shapeItem);
            this._idShapeDictionary[shapeItem.name] = shapeItem;

            if (shapeItem.displayName != null)
            {
                this._nameShapeDictionary[shapeItem.displayName] = shapeItem;
            }

            if (shapeItem.guid != null)
            {
                this._guidShapeDictionary[shapeItem.guid] = shapeItem;
            }
        }
    }
}

VisioWebAccess.Diagram._createPageItem = function(pageNode)
{ULSMyw:;ULSRwO:;
    var e = Function._validateParams(arguments, [
        {name: "pageNode", mayBeNull: false}
    ]);
    if (e) throw e;

    var name = pageNode.getAttribute("Name");
    Sys.Debug.assert(name != null || name.length > 0);
        
    var pageItem = {
        "name": name
    };

    return pageItem;
}

VisioWebAccess.Diagram._createShapeItem = function(shapeNode)
{ULSMyw:;ULSRwO:;
    var e = Function._validateParams(arguments, [
        { name: "shapeNode", mayBeNull: false }
    ]);
    if (e) throw e;

    var name = shapeNode.getAttribute("Name");
    Sys.Debug.assert(name != null || name.length > 0);

    var guid = shapeNode.getAttribute("Guid");

    var displayName = shapeNode.getAttribute("DisplayName");
    displayName = ((displayName != null && displayName.length > 0) ? displayName : name);

    var altText = shapeNode.getAttribute("visAltText");
    altText = ((altText != null && altText.length > 0) ? altText : "");

    var altDescription = shapeNode.getAttribute("visAltDescription");
    altDescription = ((altDescription != null && altDescription.length > 0) ? altDescription : "");

    var layout = null;
    var layoutStr = shapeNode.getAttribute("Layout");
    if (layoutStr != null && layoutStr.length > 0)
    {
        layoutStr = layoutStr.replace(/\\{/g, "{");
        layoutStr = layoutStr.replace(/\\}/g, "}");
        layout = Sys.Serialization.JavaScriptSerializer.deserialize(layoutStr, true);
    }

    var hyperlinkItem = null;
    var hyperlinkNode = VisioWebAccess.ScriptUtility.selectSingleNode(shapeNode, "Hyperlinks/Hyperlink");
    if (hyperlinkNode != null)
    {
        hyperlinkItem = VisioWebAccess.Diagram._createHyperlinkItem(hyperlinkNode);
    }

    var shapeItem = {
        "name": name,
        "guid": guid,
        "displayName": displayName,
        "layout": layout,
        "hyperlink": hyperlinkItem,
        "altText": altText,
        "altDescription": altDescription
    };

    return shapeItem;
}

VisioWebAccess.Diagram._createHyperlinkItem = function(hyperlinkNode)
{ULSMyw:;ULSRwO:;
    var e = Function._validateParams(arguments, [
        {name: "hyperlinkNode", mayBeNull: false}
    ]);
    if (e) throw e;

    var description = hyperlinkNode.getAttribute("Description");    
    var value = hyperlinkNode.getAttribute("Value");
    
    if (value == null)
    {
        var pageName = hyperlinkNode.getAttribute("SubAddress");
        var shapeName = hyperlinkNode.getAttribute("SubAddressShape");
        var zoomStr = hyperlinkNode.getAttribute("Zoom");

        value = VisioWebAccess.Diagram._createInternalHyperlink(pageName, shapeName, zoomStr);
        
        if (description == null)
        {
            if (pageName != null && shapeName != null)
            {
                description = String.format("{0} - {1}", pageName, shapeName);
            }
            else if (pageName != null)
            {
                description = pageName;
            }
            else if (shapeName != null)
            {
                description = shapeName;
            }
        }
    }

    var hyperlinkItem = {
        "description": description, 
        "value": value
    };
        
    return hyperlinkItem;
}

VisioWebAccess.Diagram._createDataItem = function(dataNode)
{ULSMyw:;ULSRwO:;
    var e = Function._validateParams(arguments, [
        {name: "dataNode", mayBeNull: false}
    ]);
    if (e) throw e;

    var label = dataNode.getAttribute("Name");
    var value = dataNode.getAttribute("Value");
    var format = dataNode.getAttribute("Format");
    var formattedValue = dataNode.getAttribute("FormattedValue");
            
    var dataItem = {
        "label": label, 
        "value": value, 
        "format": format, 
        "formattedValue": formattedValue
    };
        
    return dataItem;
}

VisioWebAccess.Diagram._createInternalHyperlink = function(pageName, shapeName, zoomStr)
{ULSMyw:;ULSRwO:;
    var e = Function._validateParams(arguments, [
        {name: "pageName", mayBeNull: true, type: String},
        {name: "shapeName", mayBeNull: true, type: String},
        {name: "zoomStr", mayBeNull: true, type: String}
    ]);
    if (e) throw e;
    
    if (pageName == null) pageName = "";
    if (shapeName == null) shapeName = "";
    if (zoomStr == null) zoomStr = "";
    
    if (pageName.length == 0 && shapeName.length == 0)
    {
        return "";
    }
    
    return (String.format("vdw://{0}&{1}&{2}", 
        encodeURIComponent(pageName), 
        encodeURIComponent(shapeName), 
        encodeURIComponent(zoomStr)));
}

VisioWebAccess.Diagram.registerClass("VisioWebAccess.Diagram");
 
//!-----------------------------------------------------------------------
//! Copyright (C) Microsoft Corporation. All rights reserved.
//!-----------------------------------------------------------------------
//! RenderingArea.js
//! Microsoft Office Visio Web Access Rendering Area.

Type.registerNamespace("VisioWebAccess");

VisioWebAccess.RenderingArea = function(element)
{ULSMyw:;ULSRwO:;
    VisioWebAccess.RenderingArea.initializeBase(this, [element]);

    this._diagram = new VisioWebAccess.Diagram();

    this._diagramRequestUrl = null;
    this._diagramPath = "";
    this._shapeInfoPane = null;

    this._disableZoom = false;
    this._disablePan = false;
    this._disableHyperlink = false;
    this._disableSelection = false;

    this._xmlElement = null;
    this._ariaNotifierElement = null;

    this._isUpdating = false;
    this._isShapeInfoPaneAvailable = false;
    this._isInternalUpdate = false;
    this._webRequest = null;
    this._webRequestTimeout = 300000; // 5 minutes.
    this._entityTag = "";
    this._forceRefresh = false;
    this._disableRefresh = false;

    this._requestedPageIndex = -1;
    this._shapeName = null;
    this._shapeToSelect = null;
    this._selectedShapeDataFieldId = null;
    this._diagramStateFieldId = null;
    this._shapeDataNames = null;

    this._defaultZoomValue = VisioWebAccess.Constants.zoomDefault;
    this._zoomMinValue = VisioWebAccess.Constants.zoomMinimum;
    this._zoomMaxValue = VisioWebAccess.Constants.zoomMaximum;
    this._zoomDelta = VisioWebAccess.Constants.zoomDelta;
    this._zoomValue = null;
    this._newZoomValue = null;
    this._panDelta = 25;

    this._entityTagRequestCompletedDelegate = null;
    this._shapeInfoRequestCompletedDelegate = null;
    this._errorInfoRequestCompletedDelegate = null;

    this._focusInDelegate = null;
    this._focusOutDelegate = null;
    this._keyDownDelegate = null;
    this._mouseDownDelegate = null;
    this._mouseUpDelegate = null;
    this._mouseMoveDelegate = null;
    this._mouseWheelDelegate = null;

    this._overlayManager = null;
    this._highlightManager = null;
    this._selectionManager = null;

    this._mousePosition = null;
    this._isDragging = false;
    this._preventClick = false;
}

VisioWebAccess.RenderingArea.prototype =
{
    initialize: function()
    {ULSMyw:;ULSRwO:;
        Sys.Debug.trace("VisioWebAccess.RenderingArea.initialize");
        VisioWebAccess.RenderingArea.callBaseMethod(this, "initialize");

        this._initializeLayout();
        this._initializeHandlers();
    },

    dispose: function()
    {ULSMyw:;ULSRwO:;
        Sys.Debug.trace("VisioWebAccess.RenderingArea.dispose");

        this._abortWebRequest();

        var element = this.get_element();
        if (element != null) $clearHandlers(element);
    	this._ariaNotifierElement = null;

        VisioWebAccess.RenderingArea.callBaseMethod(this, "dispose");
    },

    get_diagramPath: function()
    {ULSMyw:;ULSRwO:;
        return this._diagramPath;
    },

    set_diagramPath: function(value)
    {ULSMyw:;ULSRwO:;
        this._diagramPath = (value != null) ? value : "";
    },

    isFirstUpdate: function()
    {ULSMyw:;ULSRwO:;
        throw Error.notImplemented();
    },

    isUpdating: function()
    {ULSMyw:;ULSRwO:;
        return (this._isUpdating || this._isInternalUpdate);
    },

    update: function(pageName, shapeName, zoomValue, disableRefresh)
    {ULSMyw:;ULSRwO:;
        if (this._isUpdating || this._isInternalUpdate)
        {
            return false;
        }

        if (this._diagramPath == null || this._diagramPath.length == 0)
        {
            return false;
        }

        if (this._requestedPageIndex < 0)
        {
            this._requestedPageIndex = ((pageName != null) ?
                this._diagram.getPageIndex(pageName) :
                this._diagram.getCurrentPageIndex());
        }
        if (this._requestedPageIndex < 0)
        {
            this._requestedPageIndex = 0;
        }

        this._disableRefresh = (disableRefresh != null) ? disableRefresh : false;

        VisioWebAccess.ScriptUtility.raiseEvent(this, "beforeupdate", this._requestedPageIndex, true);

        this._isUpdating = true;

        this._shapeName = shapeName;
        this._newZoomValue = zoomValue;

        return true;
    },

    cancelUpdate: function()
    {ULSMyw:;ULSRwO:;
        this._isUpdating = false;

        this._abortWebRequest();

        if (!this._isInternalUpdate)
        {
            this._onUpdateCancel();
        }
    },

    getZoomValue: function()
    {ULSMyw:;ULSRwO:;
        return ((this._zoomValue != null) ? this._zoomValue : this._defaultZoomValue);
    },

    getPageSize: function()
    {ULSMyw:;ULSRwO:;
        throw (Error.notImplemented(null));
    },

    getViewPosition: function()
    {ULSMyw:;ULSRwO:;
        throw (Error.notImplemented(null));
    },

    getViewSize: function()
    {ULSMyw:;ULSRwO:;
        var element = this.get_element();
        var size = { "width": element.clientWidth, "height": element.clientHeight };
        return size;
    },

    getViewCenter: function()
    {ULSMyw:;ULSRwO:;
        var position = this.getViewPosition();
        var size = this.getViewSize();

        var centerX = Math.round(position.x + size.width / 2);
        var centerY = Math.round(position.y + size.height / 2);

        var center = { "x": centerX, "y": centerY };
        return center;
    },

    getShapeBounds: function(shapeName, zoomValue)
    {ULSMyw:;ULSRwO:;
        var bounds = null;

        var shape = this._diagram.getShapeByName(shapeName);
        if (shape != null && shape.layout != null && shape.layout.bounds != null)
        {
            bounds = {
                "x": shape.layout.bounds.x,
                "y": shape.layout.bounds.y,
                "width": shape.layout.bounds.width,
                "height": shape.layout.bounds.height
            }
        }

        if (bounds != null && zoomValue != null)
        {
            var zoomPercent = zoomValue / 100;

            bounds.x = Math.round(bounds.x * zoomPercent);
            bounds.y = Math.round(bounds.y * zoomPercent);
            bounds.width = Math.round(bounds.width * zoomPercent);
            bounds.height = Math.round(bounds.height * zoomPercent);
        }

        return bounds;
    },

    zoom: function(value, point)
    {ULSMyw:;ULSRwO:;
        value = (value != null) ? Math.round(value) : this._defaultZoomValue;

        switch (value)
        {
            case -1:
                this.zoomToFit();
                return;
            case -2:
                this.zoomToFit("width");
                return;
        }

        value = Math.max(value, this._zoomMinValue);
        value = Math.min(value, this._zoomMaxValue);

        if (value != this._zoomValue || this._isInternalUpdate)
        {
            this._zoomInternal(value, point, true);
        }
    },

    _zoomInternal: function(newValue, point, raiseEvent)
    {ULSMyw:;ULSRwO:;
        var oldValue = this.getZoomValue();

        this._zoomValue = newValue;
        var page = this._diagram.getCurrentPage();
        if (page != null) page.zoom = newValue;

        if (point == null) point = this.getViewCenter();
        var deltaX = point.x * (newValue / oldValue - 1);
        var deltaY = point.y * (newValue / oldValue - 1);

        this._zoomContent(newValue / 100);
        this.panDelta(deltaX, deltaY);

        if (raiseEvent)
        {
            var eventArgs = { "zoom": this._zoomValue };
            VisioWebAccess.ScriptUtility.raiseEvent(this, "zoom", eventArgs);
        }
    },

    _zoomContent: function(value)
    {ULSMyw:;ULSRwO:;
        throw Error.notImplemented();
    },

    zoomDelta: function(delta)
    {ULSMyw:;ULSRwO:;
        var value = this.getZoomValue() + delta;
        this.zoom(value);
    },

    zoomToFit: function(dimension)
    {ULSMyw:;ULSRwO:;
        var pageSize = this.getPageSize();
        var viewSize = this.getViewSize();

        if (!pageSize || !viewSize)
            return;

        var zoomX = viewSize.width / pageSize.width;
        var zoomY = viewSize.height / pageSize.height;

        var zoomPercent = null;
        if (dimension == "width")
        {
            zoomPercent = zoomX;
        }
        else if (dimension == "height")
        {
            zoomPercent = zoomY;
        }
        else
        {
            zoomPercent = Math.min(zoomX, zoomY);
        }

        var panX = (pageSize.width * zoomPercent - viewSize.width) / 2;
        var panY = (pageSize.height * zoomPercent - viewSize.height) / 2;

        this.zoom(Math.floor(zoomPercent * 100));
        this.pan(panX, panY, true);
    },

    fitViewToContent: function ()
    {ULSMyw:;ULSRwO:;
        var page = this._diagram.getCurrentPage();
        if (!page)
            return;

        if (!page.contentBounds)
        {
            this.zoomToFit();
            return;
        }

        var viewSize = this.getViewSize();
        if (!viewSize)
            return;

        var zoomX = viewSize.width / page.contentBounds.width;
        var zoomY = viewSize.height / page.contentBounds.height;
        var zoomPercent = Math.min(zoomX, zoomY);

        var panX = (page.contentBounds.width / 2 + page.contentBounds.x) * zoomPercent - viewSize.width / 2;
        var panY = (page.contentBounds.height / 2 + page.contentBounds.y) * zoomPercent - viewSize.height / 2;

        this.zoom(Math.floor(zoomPercent * 100));
        this.pan(panX, panY, true);
    },


    pan: function(panX, panY, storePanCoords)
    {ULSMyw:;ULSRwO:;
        this._panInternal(panX, panY);

        if (!this._isInternalUpdate || storePanCoords)
        {
            var page = this._diagram.getCurrentPage();
            if (page != null)
            {
                page.offsetTransform = false;
                page.offsetX = panX;
                page.offsetY = panY;
                this.saveDiagramState(page);
            }
        }
    },

    saveDiagramState: function(page)
    {ULSMyw:;ULSRwO:;
        if (this._diagramStateFieldId != null)
        {
            var diagramStateField = document.getElementById(this._diagramStateFieldId);
            if (diagramStateField != null)
            {
                var shapeInfoPaneState = "";
                if (this._shapeInfoPane)
                {
                    var shapeInfoPaneElem = this._shapeInfoPane.get_element();
                    shapeInfoPaneState = String.format(
                        "&ShapeInfoPane={0},{1},{2},{3},{4}",
                        (this._shapeInfoPane.get_visible() ? 1 : 0),
                        shapeInfoPaneElem.style.left,
                        shapeInfoPaneElem.style.top,
                        shapeInfoPaneElem.style.width,
                        shapeInfoPaneElem.style.height);
                }

                diagramStateField.value = String.format("Page={0}&Zoom={1}&PanX={2}&PanY={3}&Shape={4}{5}",
                    this._diagram._currentPageIndex,
                    this.getZoomValue(),
                    page.offsetX,
                    page.offsetY,
                    page.selectedShapeName,
                    shapeInfoPaneState
                    );
            }
        }
    },

    _panInternal: function(panX, panY)
    {ULSMyw:;ULSRwO:;
        throw Error.notImplemented();
    },

    panDelta: function(deltaX, deltaY)
    {ULSMyw:;ULSRwO:;
        var position = this.getViewPosition();

        var panX = position.x + deltaX;
        var panY = position.y + deltaY;

        this.pan(panX, panY);
    },

    _panDefault: function()
    {ULSMyw:;ULSRwO:;
        var panX = 0;
        var panY = 0;

        var page = this._diagram.getCurrentPage();
        var pageSize = this.getPageSize();
        var viewSize = this.getViewSize();
        var zoomPercent = this.getZoomValue() / 100;

        if (page != null && pageSize != null)
        {
            if (page.offsetX != null)
            {
                panX = page.offsetTransform ?
                    page.offsetX * zoomPercent - viewSize.width / 2 :
                    page.offsetX;
            }
            else
            {
                panX = (pageSize.width * zoomPercent - viewSize.width) / 2;
            }

            if (page.offsetY != null)
            {
                panY = page.offsetTransform ?
                    page.offsetY * zoomPercent - viewSize.height / 2 :
                    page.offsetY;
            }
            else
            {
                panY = (pageSize.height * zoomPercent - viewSize.height) / 2;
            }
        }

        this.pan(panX, panY, true);
    },

    isShapeInView: function(shapeId)
    {ULSMyw:;ULSRwO:;
        var shapeBounds = this.getShapeBounds(shapeId, this.getZoomValue());
        if (shapeBounds == null) { return false; }

        var viewPosition = this.getViewPosition();
        var viewSize = this.getViewSize();

        if (shapeBounds.x >= viewPosition.x + viewSize.width ||
            shapeBounds.x + shapeBounds.width <= viewPosition.x ||
            shapeBounds.y >= viewPosition.y + viewSize.height ||
            shapeBounds.y + shapeBounds.height <= viewPosition.y)
        {
            return false;
        }

        return true;
    },

    panShapeInView: function(shapeName)
    {ULSMyw:;ULSRwO:;
        var shapeBounds = this.getShapeBounds(shapeName, this.getZoomValue());
        if (shapeBounds == null) { return; }

        var viewPosition = this.getViewPosition();
        var viewSize = this.getViewSize();

        var panX = Math.min(shapeBounds.x, Math.max(viewPosition.x, shapeBounds.x + shapeBounds.width - viewSize.width));
        var panY = Math.min(shapeBounds.y, Math.max(viewPosition.y, shapeBounds.y + shapeBounds.height - viewSize.height));

        this.pan(panX, panY);
    },

    centerShapeInView: function(shapeName)
    {ULSMyw:;ULSRwO:;
        var shape = this._diagram.getShapeByName(shapeName);
        if (shape == null) { shape = this._diagram.getShapeByDisplayName(shapeName); }
        if (shape == null) { return; }

        var shapeBounds = this.getShapeBounds(shape.name, this.getZoomValue());
        if (shapeBounds == null) { return; }

        var viewSize = this.getViewSize();

        var panX = shapeBounds.x - (viewSize.width - shapeBounds.width) / 2;
        var panY = shapeBounds.y - (viewSize.height - shapeBounds.height) / 2;

        this.pan(panX, panY);
    },

    selectShapeById: function(shapeId)
    {ULSMyw:;ULSRwO:;
        var index = (shapeId != null) ? this._diagram.getShapeIndex(shapeId) : -1;
        this.selectShapeAtIndex(index);
    },

    selectShapeAtIndex: function(index)
    {ULSMyw:;ULSRwO:;
        var selectedShapeIndex = this._diagram.getSelectedShapeIndex();
        if (index == selectedShapeIndex)
        {
            var shape = this._diagram.getSelectedShape();
            this._selectShapeInternal(shape);
            if (index < 0) this._updateShapeInfoPane(null);
            return;
        }

        this._diagram.setSelectedShapeIndex(index);
        if (index >= 0)
        {
            var shape = this._diagram.getSelectedShape();
            this._selectionManager.select(shape.layout);
            this._selectShapeInternal(shape);
            this._updateShapeInfoPane(shape)
            VisioWebAccess.ScriptUtility.raiseEvent(this, "shapeselectionchanged", shape.name, true);
        }
        else
        {
            this._selectionManager.clear();
            this._selectShapeInternal(null);
            this._updateShapeInfoPane(null);
            VisioWebAccess.ScriptUtility.raiseEvent(this, "shapeselectionchanged", null, true);
        }
    },

    _selectShapeInternal: function(shape)
    {
    },

    navigateToLink: function(link)
    {ULSMyw:;ULSRwO:;
        Sys.Debug.trace(String.format("VisioWebAccess.RenderingArea.navigateToLink: link={0}", link));

        if (link == null || link.length == 0) { return; }

        if (!VisioWebAccess.ScriptUtility.isProtocolAllowed(link))
        {
            return;
        }

        var internalLinkPrefix = "vdw://"
        var separator = "&";
        var emptyString = "";

        var internalLink = link.replace(internalLinkPrefix, emptyString);

        if (internalLink.length == link.length)
        {
            window.location.href = link;
            return;
        }

        var linkParts = internalLink.split(separator, 3);

        var pageName = (linkParts.length > 0) ? decodeURIComponent(linkParts[0]) : emptyString;
        var shapeName = (linkParts.length > 1) ? decodeURIComponent(linkParts[1]) : emptyString;
        var zoomString = (linkParts.length > 2) ? decodeURIComponent(linkParts[2]) : emptyString;

        var zoomValue = parseInt(zoomString);
        if (isNaN(zoomValue)) { zoomValue = null; }

        var currentPage = this._diagram.getCurrentPage();
        var currentPageName = ((currentPage != null) ? currentPage.name : null);
        if (pageName.length > 0 && pageName != currentPageName)
        {
            this.update(pageName, shapeName, zoomValue);
        }
        else if (shapeName.length > 0)
        {
            this.centerShapeInView(shapeName);
            if (zoomValue != null)
            {
                this.zoom(zoomValue);
            }
        }
    },

    _initializeLayout: function()
    {ULSMyw:;ULSRwO:;
        var element = this.get_element();
        element.tabIndex = 0;

        this._xmlElement = element.getElementsByTagName("SCRIPT")[0];
        this._ariaNotifierElement = $get(String.format("{0}_AriaNotifierDiv", element.id), element);
    },

    _initializeHandlers: function()
    {ULSMyw:;ULSRwO:;
        if (this._entityTagRequestCompletedDelegate == null)
        {
            this._entityTagRequestCompletedDelegate = Function.createDelegate(this, this._entityTagRequestCompletedHandler);
        }

        if (this._shapeInfoRequestCompletedDelegate == null)
        {
            this._shapeInfoRequestCompletedDelegate = Function.createDelegate(this, this._shapeInfoRequestCompletedHandler);
        }
        if (this._errorInfoRequestCompletedDelegate == null)
        {
            this._errorInfoRequestCompletedDelegate = Function.createDelegate(this, this._errorInfoRequestCompletedHandler);
        }

        if (this._focusInDelegate == null)
        {
            this._focusInDelegate = Function.createDelegate(this, this._focusInHandler);
        }
        if (this._focusOutDelegate == null)
        {
            this._focusOutDelegate = Function.createDelegate(this, this._focusOutHandler);
        }
        if (this._keyDownDelegate == null)
        {
            this._keyDownDelegate = Function.createDelegate(this, this._keyDownHandler);
        }
        if (this._mouseDownDelegate == null)
        {
            this._mouseDownDelegate = Function.createDelegate(this, this._mouseDownHandler);
        }
        if (this._mouseUpDelegate == null)
        {
            this._mouseUpDelegate = Function.createDelegate(this, this._mouseUpHandler);
        }
        if (this._mouseMoveDelegate == null)
        {
            this._mouseMoveDelegate = Function.createDelegate(this, this._mouseMoveHandler);
        }
        if (this._mouseWheelDelegate == null)
        {
            this._mouseWheelDelegate = Function.createDelegate(this, this._mouseWheelHandler);
        }
        var element = this.get_element();
        $addHandler(element, "focusin", this._focusInDelegate);
        $addHandler(element, "focusout", this._focusOutDelegate);
        $addHandler(element, "keydown", this._keyDownDelegate);
        $addHandler(element, "mousedown", this._mouseDownDelegate);
        $addHandler(element, "mouseup", this._mouseUpDelegate);
        $addHandler(element, "mousemove", this._mouseMoveDelegate);
        $addHandler(element, "mousewheel", this._mouseWheelDelegate);
        if (element.addEventListener)
        {
            element.addEventListener("DOMMouseScroll", this._mouseWheelDelegate, false);
        }
    },

    _updateShapeInfoPane: function(shape)
    {ULSMyw:;ULSRwO:;
        var shapeItem = null;
        if (!shape)
            shape = this._diagram.getSelectedShape();

        var hyperlinkItems = null;
        var shapeDataItems = null;
        if (shape)
        {
            hyperlinkItems = this._diagram.getShapeHyperlinks(shape.name);
            shapeDataItems = this._diagram.getShapeData(shape.name);
        }

        this._shapeInfoPane.update(shape, hyperlinkItems, shapeDataItems);
    },

    _createUrl: function(requestType, resourceName)
    {ULSMyw:;ULSRwO:;
        var e = Function._validateParams(arguments, [
            { name: "requestType", mayBeNull: false, type: String },
            { name: "resourceName", mayBeNull: true, type: String }
        ]);
        if (e) throw e;

        if (resourceName == null) { resourceName = ""; }

        var url = null;

        requestType = requestType.toLowerCase();
        if (requestType == "retag" || requestType == "vetag")
        {
            url = String.format("{0}?Type={1}&Diagram={2}",
                encodeURI(this._diagramRequestUrl),
                encodeURIComponent(requestType),
                encodeURIComponent(this._diagramPath)
                );
        }
        else
        {
            url = String.format("{0}?Type={1}&Tag={2}&Diagram={3}&Page={4}&disableRefresh={5}",
                encodeURI(this._diagramRequestUrl),
                encodeURIComponent(requestType),
                encodeURIComponent(this._entityTag),
                encodeURIComponent(this._diagramPath),
                encodeURIComponent(this._requestedPageIndex + 1),
                encodeURIComponent(this._disableRefresh)
                );
        }

        return url;
    },

    _requestEntityTag: function(etagType)
    {ULSMyw:;ULSRwO:;
        var url = this._createUrl(etagType, null);
        Sys.Debug.trace(String.format("VisioWebAccess.RenderingArea._requestEntityTag: Url={0}", url));

        this._abortWebRequest();
        this._webRequest = new Sys.Net.WebRequest();
        this._webRequest.set_url(url);
        this._webRequest.set_httpVerb("GET");

        if (this._forceRefresh)
        {
            this._webRequest.get_headers()["If-None-Match"] = "*";
            this._forceRefresh = false;
        }

        this._webRequest.add_completed(this._entityTagRequestCompletedDelegate);
        this._webRequest.set_timeout(this._webRequestTimeout);
        this._webRequest.invoke();
    },

    _entityTagRequestCompletedHandler: function(executor, eventArgs)
    {ULSMyw:;ULSRwO:;
        if (executor.get_responseAvailable())
        {
            var statusCode = executor.get_statusCode();
            var responseData = executor.get_responseData();

            Sys.Debug.trace(String.format("VisioWebAccess.RenderingArea._entityTagRequestCompletedHandler: StatusCode={0}", statusCode));

            if (responseData != null && responseData.length > 0)
            {
                if (statusCode == 200)
                {
                    this._entityTag = responseData;
                    this._requestDiagram();
                }
                else
                {
                    this._onUpdateError(VisioWebAccess.ScriptUtility.createErrorInfo(
                        VisioWebAccess.Res.WebRequestFailed,
                        responseData));
                }
            }
            else
            {
                this._onUpdateError(VisioWebAccess.ScriptUtility.createErrorInfo(
                    VisioWebAccess.Res.WebRequestFailed));
            }
        }
        else if (executor.get_aborted())
        {
            Sys.Debug.trace("VisioWebAccess.RenderingArea._entityTagRequestCompletedHandler: Aborted");
            this._resetUpdateState();
        }
        else if (executor.get_timedOut())
        {
            Sys.Debug.trace("VisioWebAccess.RenderingArea._entityTagRequestCompletedHandler: TimedOut");
            this._onUpdateError(VisioWebAccess.ScriptUtility.createErrorInfo(
                VisioWebAccess.Res.WebRequestTimeout));
        }
        else
        {
            Sys.Debug.trace("VisioWebAccess.RenderingArea._entityTagRequestCompletedHandler: Error");
            this._onUpdateError(VisioWebAccess.ScriptUtility.createErrorInfo(
                VisioWebAccess.Res.WebRequestFailed));
        }
    },

    _requestDiagram: function()
    {ULSMyw:;ULSRwO:;
        throw Error.notImplemented();
    },

    _requestShapeInfo: function()
    {ULSMyw:;ULSRwO:;
        var url = this._createUrl("shapeinfo", null);
        Sys.Debug.trace(String.format("VisioWebAccess.RenderingArea._requestShapeInfo: Url={0}", url));

        this._abortWebRequest();
        this._webRequest = new Sys.Net.WebRequest();
        this._webRequest.set_url(url);
        this._webRequest.set_httpVerb("GET");
        this._webRequest.add_completed(this._shapeInfoRequestCompletedDelegate);
        this._webRequest.set_timeout(this._webRequestTimeout);
        this._webRequest.invoke();
    },

    _shapeInfoRequestCompletedHandler: function(executor, eventArgs)
    {ULSMyw:;ULSRwO:;
        if (executor.get_responseAvailable())
        {
            var statusCode = executor.get_statusCode();
            var responseData = executor.get_responseData();

            Sys.Debug.trace(String.format("VisioWebAccess.RenderingArea._shapeInfoRequestCompletedHandler: StatusCode={0}", statusCode));

            if (responseData != null && responseData.length > 0)
            {
                if (statusCode == 200)
                {
                    try
                    {
                        this._internalUpdate(responseData);
                        this._onAfterUpdate();
                    }
                    catch (e)
                    {
                        this._onUpdateError(VisioWebAccess.ScriptUtility.createErrorInfo(
                            e.message ? e.message : e.toString()));
                    }
                }
                else
                {
                    this._onUpdateError(VisioWebAccess.ScriptUtility.createErrorInfo(
                        VisioWebAccess.Res.WebRequestFailed,
                        responseData));
                }
            }
            else
            {
                this._onUpdateError(VisioWebAccess.ScriptUtility.createErrorInfo(
                    VisioWebAccess.Res.WebRequestFailed));
            }
        }
        else if (executor.get_aborted())
        {
            Sys.Debug.trace("VisioWebAccess.RenderingArea._shapeInfoRequestCompletedHandler: Aborted");
            this._resetUpdateState();
        }
        else if (executor.get_timedOut())
        {
            Sys.Debug.trace("VisioWebAccess.RenderingArea._shapeInfoRequestCompletedHandler: TimedOut");
            this._onUpdateError(VisioWebAccess.ScriptUtility.createErrorInfo(
                VisioWebAccess.Res.WebRequestTimeout));
        }
        else
        {
            Sys.Debug.trace("VisioWebAccess.RenderingArea._shapeInfoRequestCompletedHandler: Error");
            this._onUpdateError(VisioWebAccess.ScriptUtility.createErrorInfo(
                VisioWebAccess.Res.WebRequestFailed));
        }
    },

    _internalUpdate: function(shapeInfoXml)
    {ULSMyw:;ULSRwO:;
        this._isInternalUpdate = true;

        this._removeDynamicContent();
        this._createXmlDataIsland(shapeInfoXml);
        this._diagram.initialize(shapeInfoXml, this._requestedPageIndex);

        this._updateView();

        this._computeOffsetsForNewZoom();

        this.zoom(this._newZoomValue);
        if (this._newZoomValue > 0) this._panDefault();
        this._newZoomValue = null;

        if (this._shapeName != null)
        {
            this.centerShapeInView(this._shapeName);
            this._shapeName = null;
        }
    },
    
    _computeOffsetsForNewZoom: function()
    {ULSMyw:;ULSRwO:;
        var page = this._diagram.getCurrentPage();
        if (page == null || page.zoom == null)
        {
            return;
        }

        if (this._newZoomValue == null)
        {
            this._newZoomValue = page.zoom;
            return;
        }

        if (this._newZoomValue <= 0 ||
            this._newZoomValue == page.zoom)
        {
            return;
        }

        var pageSize = this.getPageSize();
        var diff = (this._newZoomValue - page.zoom) / 200;

        if (page.offsetX != null)
        {
            page.offsetX = page.offsetX + pageSize.width * diff;
        }

        if (page.offsetY != null)
        {
            page.offsetY = page.offsetY + pageSize.height * diff;
        }
    },

    _requestErrorInfo: function()
    {ULSMyw:;ULSRwO:;
        var url = this._createUrl("errorinfo", null);
        Sys.Debug.trace(String.format("VisioWebAccess.RenderingArea._requestErrorInfo: Url={0}", url));

        this._abortWebRequest();
        this._webRequest = new Sys.Net.WebRequest();
        this._webRequest.set_url(url);
        this._webRequest.set_httpVerb("GET");
        this._webRequest.add_completed(this._errorInfoRequestCompletedDelegate);
        this._webRequest.set_timeout(this._webRequestTimeout);
        this._webRequest.invoke();
    },

    _errorInfoRequestCompletedHandler: function(executor, eventArgs)
    {ULSMyw:;ULSRwO:;
        if (executor.get_responseAvailable())
        {
            var statusCode = executor.get_statusCode();
            var responseData = executor.get_responseData();

            Sys.Debug.trace(String.format("VisioWebAccess.RenderingArea._errorInfoRequestCompletedHandler: StatusCode={0}", statusCode));

            if (responseData != null && responseData.length > 0)
            {
                var errorInfo = VisioWebAccess.ScriptUtility.loadErrorInfo(executor.get_xml());
                if (errorInfo == null)
                {
                    errorInfo = VisioWebAccess.ScriptUtility.createErrorInfo(
                        VisioWebAccess.Res.WebRequestFailed,
                        responseData);
                }

                this._onUpdateError(errorInfo);
            }
            else
            {
                this._onUpdateError(VisioWebAccess.ScriptUtility.createErrorInfo(
                    VisioWebAccess.Res.WebRequestFailed));
            }
        }
        else if (executor.get_aborted())
        {
            Sys.Debug.trace("VisioWebAccess.RenderingArea._errorInfoRequestCompletedHandler: Aborted");
            this._resetUpdateState();
        }
        else if (executor.get_timedOut())
        {
            Sys.Debug.trace("VisioWebAccess.RenderingArea._errorInfoRequestCompletedHandler: TimedOut");
            this._onUpdateError(VisioWebAccess.ScriptUtility.createErrorInfo(
                VisioWebAccess.Res.WebRequestFailed));
        }
        else
        {
            Sys.Debug.trace("VisioWebAccess.RenderingArea._errorInfoRequestCompletedHandler: Error");
            this._onUpdateError(VisioWebAccess.ScriptUtility.createErrorInfo(
                VisioWebAccess.Res.WebRequestTimeout));
        }
    },

    _abortWebRequest: function()
    {ULSMyw:;ULSRwO:;
        if (this._webRequest != null)
        {
            try
            {
                var executor = this._webRequest.get_executor();
                if (executor != null) executor.abort();
            }
            catch (e)
            {
            }

            this._webRequest = null;
        }
    },

    _createXmlDataIsland: function(xml)
    {ULSMyw:;ULSRwO:;
        Sys.Debug.trace("VisioWebAccess.RenderingArea.createXmlDataIsland");

        this._xmlElement.text = ((xml != null) ? xml : "");
    },

    _updateView: function()
    {ULSMyw:;ULSRwO:;
        throw Error.notImplemented();
    },

    _resetUpdateState: function()
    {ULSMyw:;ULSRwO:;
        Sys.Debug.trace("VisioWebAccess.RenderingArea.resetUpdateState");

        this._isUpdating = false;
        this._isInternalUpdate = false;

        this._requestedPageIndex = -1;
        this._shapeName = null;

        this._webRequest = null;
        this._disableRefresh = false;
    },

    _onAfterUpdate: function()
    {ULSMyw:;ULSRwO:;
        this._resetUpdateState();

        VisioWebAccess.ScriptUtility.raiseEvent(this, "afterupdate", null, true);
    },

    _onUpdateError: function(errorInfo)
    {ULSMyw:;ULSRwO:;
        this._resetUpdateState();
        this._forceRefresh = true;

        VisioWebAccess.ScriptUtility.raiseEvent(this, "updateerror", errorInfo, true);
    },

    _onUpdateCancel: function()
    {ULSMyw:;ULSRwO:;
        this._resetUpdateState();
        this._forceRefresh = true;

        VisioWebAccess.ScriptUtility.raiseEvent(this, "updatecancel", null, true);
    },

    _removeDynamicContent: function()
    {
    },

    _focusInHandler: function(eventObject)
    {
    },

    _focusOutHandler: function(eventObject)
    {
    },

    _mouseDownHandler: function(eventElement)
    {ULSMyw:;ULSRwO:;
        if (eventElement.button != Sys.UI.MouseButton.leftButton) { return; }

        eventElement.preventDefault();
        eventElement.stopPropagation();

        this._mousePosition = new Sys.UI.Point(eventElement.clientX, eventElement.clientY);
        this._isDragging = false;
        this._preventClick = false;

        var element = this.get_element();
        VisioWebAccess.ScriptUtility.setActive(element);
    },

    _mouseUpHandler: function(eventElement)
    {ULSMyw:;ULSRwO:;
        var element = this.get_element();

        if (this._isDragging)
        {
            eventElement.preventDefault();
            eventElement.stopPropagation();

            this._isDragging = false;

            VisioWebAccess.ScriptUtility.releaseCapture(element, "mouseup", this._mouseUpDelegate);
            VisioWebAccess.ScriptUtility.releaseCapture(element, "mousemove", this._mouseMoveDelegate);

            VisioWebAccess.ScriptUtility.setCursor(element, VisioWebAccess.Constants.handCursorUrl);

            Sys.Debug.trace("VisioWebAccess.RenderingArea.panStop");
        }

        var keepFocus = true;

        if (this._shapeToSelect != null)
        {
            var shapeId = this._shapeToSelect;
            this._shapeToSelect = null;

            if (!this._disableSelection)
            {
                this.selectShapeById(shapeId);

                if (eventElement.ctrlKey)
                {
                    this._shapeInfoPane.show(true);
                    keepFocus = false;
                }

                var page = this._diagram.getCurrentPage();
                if (page != null)
                {
                    this.saveDiagramState(page);
                }
                this._exportShapeData(shapeId, page);
            }
        }

        this._mousePosition = null;
        if (keepFocus)
        {
            VisioWebAccess.ScriptUtility.setActive(element);
        }
    },

    _exportShapeData: function(shapeId, page)
    {ULSMyw:;ULSRwO:;
        if (this._selectedShapeDataFieldId != null)
        {
            var shape = this._diagram.getShapeByName(shapeId);
            var shapeDataValue = String.format("ShapeId={0}&ShapeName={1}&PageName={2}", shapeId, shape.displayname, page.name);
            if (this._shapeDataNames != null)
            {
                for (var index = 0; index < this._shapeDataNames.length; index++)
                {
                    var xPath = String.format("/Page/ShapeInfo[@Name='{0}']/ShapeDataItems/ShapeData[@Name='{1}']", shapeId, this._shapeDataNames[index]);
                    var dataNodeList = VisioWebAccess.ScriptUtility.selectNodes(this._diagram._document.documentElement, xPath);
                    if (dataNodeList != null && dataNodeList[0] != null)
                    {
                        var shapeData = VisioWebAccess.Diagram._createDataItem(dataNodeList[0]);
                        if (shapeData != null)
                        {
                            shapeDataValue += String.format("&{0}={1}", this._shapeDataNames[index], shapeData.formattedValue);
                        }
                    }
                }
            }
            var selectedShapeDataField = document.getElementById(this._selectedShapeDataFieldId);
            if (selectedShapeDataField != null)
            {
                selectedShapeDataField.value = shapeDataValue;
                if (typeof __doPostBack == "function")
                {
                    __doPostBack(this._selectedShapeDataFieldId, "");
                }
            }
        }
    },

    _mouseMoveHandler: function(eventElement)
    {ULSMyw:;ULSRwO:;
        if (eventElement.ctrlKey) { return; }
        if (this._mousePosition == null) { return; }
        if (this._disablePan) { return; }

        var element = this.get_element();

        if (!this._isDragging)
        {
            Sys.Debug.trace("VisioWebAccess.RenderingArea.panStart");
            this._isDragging = true;
            this._preventClick = true;

            VisioWebAccess.ScriptUtility.setCapture(element, "mouseup", this._mouseUpDelegate);
            VisioWebAccess.ScriptUtility.setCapture(element, "mousemove", this._mouseMoveDelegate);

            VisioWebAccess.ScriptUtility.setCursor(element, VisioWebAccess.Constants.handGripCursorUrl);
        }

        eventElement.preventDefault();
        eventElement.stopPropagation();

        var mousePosition = new Sys.UI.Point(eventElement.clientX, eventElement.clientY);

        this.panDelta(
            this._mousePosition.x - mousePosition.x,
            this._mousePosition.y - mousePosition.y);

        this._mousePosition = mousePosition;
    },

    _mouseWheelHandler: function(eventObject)
    {ULSMyw:;ULSRwO:;
        if (this._disableZoom) { return; }

        var element = this.get_element();

        if (Sys.Browser.agent != Sys.Browser.Safari &&
            document.activeElement != element &&
            document.activeElement.tagName != "AREA" &&
            document.activeElement.tagName != "OBJECT")
        {
            return;
        }

        eventObject.preventDefault();
        eventObject.stopPropagation();

        if (this.isUpdating()) return;

        var wheelData = eventObject.detail ? (eventObject.detail * -1) : window.event.wheelDelta;

        var direction =
            (wheelData < 0) ? -1 :
            (wheelData == 0) ? 0 :
            1;

        var elemPosition = Sys.UI.DomElement.getLocation(this.get_element());
        var viewPosition = this.getViewPosition()
        var zoomPoint = { "x": 0, "y": 0 };
        zoomPoint.x = eventObject.clientX - elemPosition.x + viewPosition.x;
        zoomPoint.y = eventObject.clientY - elemPosition.y + viewPosition.y;

        var zoomValue = this.getZoomValue() + this._zoomDelta * direction;
        this.zoom(zoomValue, zoomPoint);
    },

    _keyDownHandler: function(eventObject)
    {ULSMyw:;ULSRwO:;
        var preventDefault = true;

        switch (eventObject.keyCode)
        {
            case 9:
                preventDefault = (!this._disableSelection) ? this._handleSelection(eventObject) : false;
                break;
            case 13:
                preventDefault = this._handleEnterKeyDown(eventObject);
                break;
            case 37:
                if (!this._disablePan) this.panDelta(-this._panDelta, 0);
                break;
            case 38:
                if (!this._disablePan) this.panDelta(0, -this._panDelta);
                break;
            case 39:
                if (!this._disablePan) this.panDelta(this._panDelta, 0);
                break;
            case 40:
                if (!this._disablePan) this.panDelta(0, this._panDelta);
                break;
            case 83:
                if (eventObject.altKey) {
                    preventDefault = this._handleShapeInfoPanelActivationKey(eventObject);
                }
                break;
            case 109:
            case 189:
                if (!this._disableZoom && !this.isUpdating()) this.zoomDelta(-this._zoomDelta);
                break;
            case 107:
            case 187:
                if (!this._disableZoom && !this.isUpdating()) this.zoomDelta(this._zoomDelta);
                break;
            default:
                preventDefault = false;
        }

        if (preventDefault)
        {
            eventObject.preventDefault();
            eventObject.stopPropagation();
        }
    },

    notifyScreenReader: function (text) {ULSMyw:;ULSRwO:;
        if (this._ariaNotifierElement != null) {
            if (this._ariaNotifierElement.firstChild != null) {
                this._ariaNotifierElement.removeChild(this._ariaNotifierElement.firstChild);
            }

            this._ariaNotifierElement.appendChild(document.createTextNode(text));
        }
    },

    _handleSelection: function(eventObject)
    {ULSMyw:;ULSRwO:;
        if (this.isUpdating())
        {
            return false;
        }

        var preventDefault = true;
        var index = -1;

        var shapeCount = this._diagram.getShapeCount();
        var selectedShapeIndex = this._diagram.getSelectedShapeIndex();

        if (shapeCount > 0)
        {
            if (selectedShapeIndex < 0)
            {
                if (eventObject.shiftKey)
                {
                    index = this._diagram.getPrevSelIndex(shapeCount);
                }
                else
                {
                    index = this._diagram.getNextSelIndex(-1);
                }
            }
            else
            {
                if (eventObject.shiftKey)
                {
                    index = this._diagram.getPrevSelIndex(selectedShapeIndex);
                }
                else
                {
                    index = this._diagram.getNextSelIndex(selectedShapeIndex);
                }
            }
        }
        else
        {
            preventDefault = false;
        }

        if (index < 0 || index >= shapeCount)
        {
            this.selectShapeAtIndex(-1);

            preventDefault = false;
        }
        else
        {
            var shape = this._diagram.getShapeAtIndex(index);
            if (shape != null)
            {
                this.selectShapeAtIndex(index);
                this.panShapeInView(shape.name);

                var text = "";
                if (shape.altText != null && shape.altText.length > 0)
                {
                    text = String.format("{0} {1}", shape.altText, shape.altDescription);
                }
                else if (shape._areaElement != null)
                {
                    if (shape._areaElement.title != null)
                    {
                        text = text + shape._areaElement.title;
                    }
                    if (shape._areaElement.alt != null)
                    {
                        text = text + " " + shape._areaElement.alt;
                    }
                }

                if (text.length > 0)
                {
                    this.notifyScreenReader(text);
                }
            }
        }

        return preventDefault;
    },

    _handleShapeInfoPanelActivationKey: function (eventObject) {ULSMyw:;ULSRwO:;
        var preventDefault = false;
        if (eventObject.altKey && this._isShapeInfoPaneAvailable && this._shapeInfoPane != null) {
                eventObject.preventDefault();
                eventObject.stopPropagation();
                this._shapeInfoPane.show(false);
                this._shapeInfoPane.setFocusOnDefaultElement();
            }
        return preventDefault;
    },

    _handleEnterKeyDown: function(eventObject)
    {ULSMyw:;ULSRwO:;
        var preventDefault = false;
        var selectedShape = this._diagram.getSelectedShape();
        if (selectedShape != null)
        {
            if (eventObject.ctrlKey && this._isShapeInfoPaneAvailable)
            {
                this._shapeInfoPane.show(true);
                preventDefault = true;
            }
            else
            {
                var link = selectedShape.hyperlink;
                if (link != null && link.value != null && link.value.length > 0)
                {
                    if (!this._disableHyperlink)
                    {
                        VisioWebAccess.ScriptUtility.raiseEvent(this, "navigate", link.value);
                    }
                    preventDefault = true;
                }
            }
        }

        return preventDefault;
    }
}

VisioWebAccess.RenderingArea.registerClass("VisioWebAccess.RenderingArea", Sys.UI.Control);
 
//!-----------------------------------------------------------------------
//! Copyright (C) Microsoft Corporation. All rights reserved.
//!-----------------------------------------------------------------------
//! RasterRenderingArea.js
//! Microsoft Office Visio Web Access Raster Rendering Area.

Type.registerNamespace("VisioWebAccess");

VisioWebAccess.RasterRenderingArea = function(element)
{ULSMyw:;ULSRwO:;
    VisioWebAccess.RasterRenderingArea.initializeBase(this, [element]);

    this._pageHostElement = null;
    this._pageElement = null;
    this._containerElement = null;
    this._mapElement = null;
    this._imgElement = null;
    this._image = new Image();
    this._imageSize = { "width": 0, "height": 0 };

    this._imgOnLoadDelegate = null;
    this._imgOnErrorDelegate = null;

    this._areaClickDelegate = null;
    this._areaMouseOverDelegate = null;
    this._areaMouseOutDelegate = null;
    this._areaMouseDownDelegate = null;
}

VisioWebAccess.RasterRenderingArea.prototype =
{
    initialize: function()
    {ULSMyw:;ULSRwO:;
        Sys.Debug.trace("VisioWebAccess.RasterRenderingArea.initialize");

        VisioWebAccess.RasterRenderingArea.callBaseMethod(this, "initialize");
    },

    dispose: function()
    {ULSMyw:;ULSRwO:;
        Sys.Debug.trace("VisioWebAccess.RasterRenderingArea.dispose");

        this._overlayManager._renderingArea = null;
        this._clearImgHandlers();
        this._clearMapHandlers();

        VisioWebAccess.RasterRenderingArea.callBaseMethod(this, "dispose");
    },

    update: function(pageName, shapeName, zoomValue, disableRefresh)
    {ULSMyw:;ULSRwO:;
        if (!VisioWebAccess.RasterRenderingArea.callBaseMethod(this, "update", [pageName, shapeName, zoomValue, disableRefresh]))
        {
            return false;
        }

        this._requestEntityTag("retag");

        return true;
    },

    getPageSize: function()
    {ULSMyw:;ULSRwO:;
        var size = {
            "width": this._imageSize.width,
            "height": this._imageSize.height
        }
        return size;
    },

    getViewPosition: function()
    {ULSMyw:;ULSRwO:;
        var styleLeft = parseInt(this._pageHostElement.style.left);
        var styleTop = parseInt(this._pageHostElement.style.top);
        if (isNaN(styleLeft)) styleLeft = 0;
        if (isNaN(styleTop)) styleTop = 0;

        var position = { "x": -styleLeft, "y": -styleTop };
        return position;
    },

    _panInternal: function(panX, panY)
    {ULSMyw:;ULSRwO:;
        var element = this.get_element();

        this._pageHostElement.style.left = String.format("{0}px", -Math.round(panX));
        this._pageHostElement.style.top = String.format("{0}px", -Math.round(panY));
    },

    _zoomContent: function(value)
    {ULSMyw:;ULSRwO:;
        if (VisioWebAccess.ScriptUtility.canZoom(this._pageElement))
        {
            VisioWebAccess.ScriptUtility.zoom(this._pageElement, value);
            return;
        }

        var pageSize = this.getPageSize();

        // Resize the page
        this._pageElement.style.width = String.format("{0}px", Math.round(pageSize.width * value));
        this._pageElement.style.height = String.format("{0}px", Math.round(pageSize.height * value));

        // Resize the images
        this._imgElement.style.width = String.format("{0}px", Math.round(pageSize.width * value));
        this._imgElement.style.height = String.format("{0}px", Math.round(pageSize.height * value));

        // Resize the image map
        var areaElement = null;
        var count = this._mapElement.areas.length;
        var i = 0;

        for (i = 0; i < count; i++)
        {
            areaElement = this._mapElement.areas[i];
            this._zoomArea(areaElement, value);
        }

        // Resize the overlays
        var overlayElement = null;
        count = this._containerElement.childNodes.length;

        for (i = 0; i < count; i++)
        {
            overlayElement = this._containerElement.childNodes[i];
            this._zoomOverlay(overlayElement, value);
        }
    },

    _zoomArea: function(areaElement, value)
    {ULSMyw:;ULSRwO:;
        if (VisioWebAccess.ScriptUtility.canZoom(this._pageElement))
        {
            return;
        }

        if (value == null)
        {
            value = this.getZoomValue() / 100;
        }

        var coordArray = areaElement.attributes.getNamedItem("_coords").value.split(",");
        var coordString = null;

        if (coordArray.length > 0)
        {
            coordString = parseInt(Math.round(coordArray[0] * value));
        }
        for (var j = 1; j < coordArray.length; j++)
        {
            coordString += ",";
            coordString += parseInt(Math.round(coordArray[j] * value));
        }

        areaElement.coords = coordString;
    },

    _zoomOverlay: function(overlayElement, value)
    {ULSMyw:;ULSRwO:;
        if (VisioWebAccess.ScriptUtility.canZoom(this._pageElement))
        {
            return;
        }

        if (value == null)
        {
            value = this.getZoomValue() / 100;
        }

        var overlayBounds = Sys.Serialization.JavaScriptSerializer.deserialize(
            overlayElement.attributes.getNamedItem("_bounds").value, true);

        overlayElement.style.left = String.format("{0}px", Math.round(overlayBounds.x * value));
        overlayElement.style.top = String.format("{0}px", Math.round(overlayBounds.y * value));
        overlayElement.style.width = String.format("{0}px", Math.round(overlayBounds.width * value));
        overlayElement.style.height = String.format("{0}px", Math.round(overlayBounds.height * value));
    },

    getShapeName: function(shapeElement)
    {ULSMyw:;ULSRwO:;
        if (shapeElement != null &&
            shapeElement.tagName == "AREA" &&
            shapeElement.parentNode == this._mapElement)
        {
            return shapeElement.name;
        }

        return null;
    },

    _selectShapeInternal: function(shape)
    {ULSMyw:;ULSRwO:;
        var element = null;

        if (shape != null && shape._areaElement != null &&
            Sys.Browser.agent == Sys.Browser.InternetExplorer)
        {
            element = shape._areaElement;
        }
        else
        {
            element = this.get_element();
        }

        VisioWebAccess.ScriptUtility.setActive(element);
    },

    _initializeLayout: function()
    {ULSMyw:;ULSRwO:;
        VisioWebAccess.RasterRenderingArea.callBaseMethod(this, "_initializeLayout");

        var element = this.get_element();
        var divElements = element.getElementsByTagName("DIV");

        this._pageHostElement = divElements[0];
        this._pageElement = divElements[1];
        this._containerElement = divElements[2];
        this._mapElement = element.getElementsByTagName("MAP")[0];
        this._imgElement = element.getElementsByTagName("IMG")[0];

        this._overlayManager = new VisioWebAccess.RasterOverlayManager(this._containerElement);
        this._overlayManager._renderingArea = this;
        this._highlightManager = new VisioWebAccess.RasterHighlightManager(this._overlayManager);
        this._selectionManager = new VisioWebAccess.SelectionManager(element.id, this._highlightManager);
    },

    _initializeHandlers: function()
    {ULSMyw:;ULSRwO:;
        VisioWebAccess.RasterRenderingArea.callBaseMethod(this, "_initializeHandlers");

        this._initializeImgHandlers();
        this._initializeMapHandlers();
    },

    _initializeImgHandlers: function()
    {ULSMyw:;ULSRwO:;
        if (this._imgOnLoadDelegate == null)
        {
            this._imgOnLoadDelegate = Function.createDelegate(this, this._imgOnLoadHandler);
        }
        if (this._imgOnErrorDelegate == null)
        {
            this._imgOnErrorDelegate = Function.createDelegate(this, this._imgOnErrorHandler);
        }

        this._image.onload = this._imgOnLoadDelegate;
        this._image.onerror = this._imgOnErrorDelegate;
    },

    _initializeMapHandlers: function()
    {ULSMyw:;ULSRwO:;
        if (this._areaMouseOverDelegate == null)
        {
            this._areaMouseOverDelegate = Function.createDelegate(this, this._areaMouseOverHandler);
        }
        if (this._areaMouseOutDelegate == null)
        {
            this._areaMouseOutDelegate = Function.createDelegate(this, this._areaMouseOutHandler);
        }
        if (this._areaMouseDownDelegate == null)
        {
            this._areaMouseDownDelegate = Function.createDelegate(this, this._areaMouseDownHandler);
        }
        if (this._areaClickDelegate == null)
        {
            this._areaClickDelegate = Function.createDelegate(this, this._areaClickHandler);
        }
        for (var i = 0; i < this._mapElement.areas.length; i++)
        {
            $addHandler(this._mapElement.areas[i], "mouseover", this._areaMouseOverDelegate);
            $addHandler(this._mapElement.areas[i], "mouseout", this._areaMouseOutDelegate);
            $addHandler(this._mapElement.areas[i], "mousedown", this._areaMouseDownDelegate);
            $addHandler(this._mapElement.areas[i], "click", this._areaClickDelegate);
        }
    },

    _clearImgHandlers: function()
    {ULSMyw:;ULSRwO:;
        this._image.onload = null;
        this._image.onerror = null;
    },

    _clearMapHandlers: function()
    {ULSMyw:;ULSRwO:;
        for (var i = 0; i < this._mapElement.areas.length; i++)
        {
            $clearHandlers(this._mapElement.areas[i]);
        }
    },

    _requestDiagram: function()
    {ULSMyw:;ULSRwO:;
        this._requestImageBytes();
    },

    _requestImageBytes: function()
    {ULSMyw:;ULSRwO:;
        var url = this._createUrl("image", null);
        Sys.Debug.trace(String.format("VisioWebAccess.RasterRenderingArea._requestImageBytes: Url={0}", url));

        this._image.src = url;
    },

    _imgOnLoadHandler: function()
    {ULSMyw:;ULSRwO:;
        Sys.Debug.trace("VisioWebAccess.RasterRenderingArea._imgOnLoadHandler");

        this._imageSize.width = this._image.width;
        this._imageSize.height = this._image.height;

        if (this._isUpdating)
        {
            this._requestShapeInfo();
        }
        else
        {
            this._resetUpdateState();
        }
    },

    _imgOnErrorHandler: function(eventElement)
    {ULSMyw:;ULSRwO:;
        Sys.Debug.trace("VisioWebAccess.RasterRenderingArea._imgOnErrorHandler");

        if (this._isUpdating)
        {
            this._requestErrorInfo();
        }
        else
        {
            this._resetUpdateState();
        }
    },

    isFirstUpdate: function()
    {ULSMyw:;ULSRwO:;
        return (this._imgElement.src.length == 0);
    },

    _updateView: function()
    {ULSMyw:;ULSRwO:;
        Sys.Debug.trace("VisioWebAccess.RasterRenderingArea.updateView");

        this._imgElement.style.display = "inline";
        this._imgElement.src = this._image.src;

        this._createMap();
    },

    _createMap: function()
    {ULSMyw:;ULSRwO:;
        Sys.Debug.trace("VisioWebAccess.RasterRenderingArea.createMap");

        var element = this.get_element();
        var areaElement = null;

        this._clearMapHandlers();
        this._mapElement.innerHTML = "";

        var xPath = "/Page/Shapes/Shape";
        var outlineNodeList = VisioWebAccess.ScriptUtility.selectNodes(this._diagram._document.documentElement, xPath);
        var i = 0;
        var outlineNode = null;
        var pathNode = null;
        var shapeName = null;
        var shapeType = null;
        var shapeCoords = null;
        var shapeItem = null;
        var areaElement = null;

        for (i = 0; i < outlineNodeList.length; i++)
        {
            outlineNode = outlineNodeList[i];
            pathNode = VisioWebAccess.ScriptUtility.selectSingleNode(outlineNode, "Path");
            Sys.Debug.assert(pathNode != null);
            if (pathNode == null) continue;

            shapeName = outlineNode.getAttribute("Name");
            shapeType = pathNode.getAttribute("Shape");
            shapeCoords = pathNode.getAttribute("Data");

            shapeItem = this._diagram.getShapeByName(shapeName);
            if (shapeItem == null) continue;

            areaElement = this._createAreaElement(shapeItem, shapeType, shapeCoords);
            if (areaElement != null)
            {
                this._mapElement.insertBefore(areaElement, null);
                shapeItem._areaElement = areaElement;
            }
        }

        this._initializeMapHandlers();
    },

    _createAreaElement: function(shapeItem, shapeType, shapeCoords)
    {ULSMyw:;ULSRwO:;
        var shapeName = shapeItem.name;
        if ((shapeName == null) || (shapeName.length == 0))
        {
            return null;
        }
        var shapeDisplayName = shapeItem.displayName;
        if ((shapeDisplayName == null) || (shapeDisplayName.length == 0))
        {
            shapeDisplayName = shapeName;
        }

        if ((shapeType != "rect") && (shapeType != "rectangle") &&
            (shapeType != "poly") && (shapeType != "polygon"))
        {
            shapeType = "rect";
        }

        Sys.Debug.assert(shapeCoords != null && shapeCoords.length > 0);
        if ((shapeCoords == null) || (shapeCoords.length == 0))
        {
            return null;
        }

        var shapeHyperlink = "";
        if (shapeItem.hyperlink != null && shapeItem.hyperlink.value != null)
        {
            shapeHyperlink = shapeItem.hyperlink.value;
        }

        var areaElement = document.createElement("area");
        areaElement.name = shapeName;
        areaElement.title = String.format("{0} \n{1}", shapeDisplayName, VisioWebAccess.Res.CtrlClickDetails);
        areaElement.shape = shapeType;
        areaElement.coords = shapeCoords;
        areaElement.tabIndex = -1;
        areaElement.hideFocus = true;
        if (!this._disableHyperlink && shapeHyperlink.length > 0)
        {
            areaElement.href = shapeHyperlink;
        }
        else
        {
            areaElement.nohref = true;
        }

        var _coordsAttribute = document.createAttribute("_coords");
        _coordsAttribute.value = shapeCoords;
        areaElement.attributes.setNamedItem(_coordsAttribute);

        return areaElement;
    },

    _removeDynamicContent: function()
    {ULSMyw:;ULSRwO:;
        if (this._containerElement != null)
        {
            this._containerElement.innerHTML = "";
        }
    },

    _areaMouseOverHandler: function(eventElement)
    {ULSMyw:;ULSRwO:;
        eventElement.preventDefault();
        eventElement.stopPropagation();

        if (eventElement.target.tagName != "AREA") { return; }

        var areaElement = eventElement.target;
        this._imgElement.style.cursor = ("" != areaElement.href) ? "pointer" : "default";

        VisioWebAccess.ScriptUtility.raiseEvent(this, "shapemouseenter", areaElement.name, true);
    },

    _areaMouseOutHandler: function(eventElement)
    {ULSMyw:;ULSRwO:;
        eventElement.preventDefault();
        eventElement.stopPropagation();

        if (eventElement.target.tagName != "AREA") { return; }

        var areaElement = eventElement.target;
        this._imgElement.style.cursor = "";

        VisioWebAccess.ScriptUtility.raiseEvent(this, "shapemouseleave", areaElement.name, true);
    },

    _areaMouseDownHandler: function(eventElement)
    {ULSMyw:;ULSRwO:;
        if (eventElement.target.tagName != "AREA") { return; }

        this._shapeToSelect = eventElement.target.name;
    },

    _areaClickHandler: function(eventElement)
    {ULSMyw:;ULSRwO:;
        eventElement.preventDefault();
        eventElement.stopPropagation();

        if (this._preventClick)
        {
            return;
        }

        var shapeName = this.getShapeName(eventElement.target);

        if (eventElement.ctrlKey)
        {
            return;
        }

        var link = eventElement.target.href;
        if (link != null && link.length > 0)
        {
            VisioWebAccess.ScriptUtility.raiseEvent(this, "navigate", link);
        }
    }
}

VisioWebAccess.RasterRenderingArea.registerClass("VisioWebAccess.RasterRenderingArea", VisioWebAccess.RenderingArea);
 
//!-----------------------------------------------------------------------
//! Copyright (C) Microsoft Corporation. All rights reserved.
//!-----------------------------------------------------------------------
//! VectorRenderingArea.js
//! Microsoft Office Visio Web Access Vector Rendering Area.

Type.registerNamespace("VisioWebAccess");

VisioWebAccess.VectorRenderingArea = function(element)
{ULSMyw:;ULSRwO:;
    VisioWebAccess.VectorRenderingArea.initializeBase(this, [element]);

    this._hostElement = null;
    this._xamlElement = null;
    
    this._silverlight = null;
    this._downloader = null;
    this._rootCanvas = null;
    this._pageCanvas = null;
    this._containerCanvas = null;

    this._silverlightOnLoadDelegate = null;
    this._silverlightOnErrorDelegate = null;
    this._xamlRequestCompletedDelegate = null;
    this._xamlRequestFailedDelegate = null;
    
    this._canvasMouseUpDelegate = null;
    this._canvasMouseEnterDelegate = null;
    this._canvasMouseLeaveDelegate = null;

    this._isLoaded = false;
    this._loadedCheckIntervalId = null;
    this._loadedCheckDelegate = null;
}

VisioWebAccess.VectorRenderingArea.prototype =
{
    initialize: function()
    {ULSMyw:;ULSRwO:;
        Sys.Debug.trace("VisioWebAccess.VectorRenderingArea.initialize");

        VisioWebAccess.VectorRenderingArea.callBaseMethod(this, "initialize");

        var source = String.format("#{0}", this._xamlElement.id);
        var controlId = String.format("{0}_silverlight", this._hostElement.id);

        Silverlight.createObject(
            source,
            this._hostElement,
            controlId,
            {
                width: "100%",
                height: "100%",
                inplaceInstallPrompt: false,
                background: "transparent",
                isWindowless: "true",
                version: VisioWebAccess.Constants.MinimumSilverlightVersion
            },
            {
                onLoad: this._silverlightOnLoadDelegate,
                onError: this._silverlightOnErrorDelegate
            },
            this.get_element().id);

        this._silverlight = $get(controlId);
        this._silverlight.tabIndex = -1;
    },

    dispose: function()
    {ULSMyw:;ULSRwO:;
        Sys.Debug.trace("VisioWebAccess.VectorRenderingArea.dispose");

        this._abortDownloader();

        $clearHandlers(this._hostElement);

        VisioWebAccess.VectorRenderingArea.callBaseMethod(this, "dispose");
    },

    update: function(pageName, shapeName, zoomValue, disableRefresh)
    {ULSMyw:;ULSRwO:;
        if (!VisioWebAccess.VectorRenderingArea.callBaseMethod(this, "update", [pageName, shapeName, zoomValue, disableRefresh]))
        {
            return false;
        }

        if (this._loadedCheckDelegate == null)
        {
            this._loadedCheckDelegate = Function.createDelegate(this, this._loadedCheckHandler);
        }

        if (this._isLoaded)
        {
            this._requestEntityTag("vetag");
        }
        else
        {
            this._loadedCheckIntervalId = window.setInterval(this._loadedCheckDelegate, 500);
        }

        return true;
    },

    cancelUpdate: function()
    {ULSMyw:;ULSRwO:;
        this._isUpdating = false;

        this._abortDownloader();

        VisioWebAccess.VectorRenderingArea.callBaseMethod(this, "cancelUpdate")
    },

    getPageSize: function()
    {ULSMyw:;ULSRwO:;
        var canvasWidth = 0;
        var canvasHeight = 0;
        if (this._pageCanvas != null)
        {
            canvasWidth = this._pageCanvas.Width;
            canvasHeight = this._pageCanvas.Height;
        }

        var size = {
            "width": canvasWidth,
            "height": canvasHeight
        }
        return size;
    },

    getViewPosition: function()
    {ULSMyw:;ULSRwO:;
        var canvasLeft = 0;
        var canvasTop = 0;
        if (this._pageCanvas != null)
        {
            var canvasLeft = this._pageCanvas.getValue("Canvas.Left");
            var canvasTop = this._pageCanvas.getValue("Canvas.Top");
        }

        var position = { "x": -canvasLeft, "y": -canvasTop };
        return position;
    },

    _zoomContent: function(value)
    {ULSMyw:;ULSRwO:;
        if (!this._pageCanvas)
            return;

        this._pageCanvas.RenderTransform.CenterX = 0;
        this._pageCanvas.RenderTransform.CenterY = 0;
        this._pageCanvas.RenderTransform.ScaleX = value;
        this._pageCanvas.RenderTransform.ScaleY = value;
    },

    _panInternal: function(panX, panY)
    {ULSMyw:;ULSRwO:;
        if (!this._pageCanvas)
            return;

        this._pageCanvas.setValue("Canvas.Left", -Math.round(panX));
        this._pageCanvas.setValue("Canvas.Top", -Math.round(panY));
    },

    _initializeLayout: function()
    {ULSMyw:;ULSRwO:;
        VisioWebAccess.VectorRenderingArea.callBaseMethod(this, "_initializeLayout");

        var element = this.get_element();

        this._hostElement = element.getElementsByTagName("DIV")[3];
        this._xamlElement = element.getElementsByTagName("SCRIPT")[1];

        this._hostElement.style.display = "block";
    },

    _initializeHandlers: function()
    {ULSMyw:;ULSRwO:;
        VisioWebAccess.VectorRenderingArea.callBaseMethod(this, "_initializeHandlers");

        if (this._silverlightOnLoadDelegate == null)
        {
            this._silverlightOnLoadDelegate = Function.createDelegate(this, this._silverlightOnLoadHandler);
        }
        if (this._silverlightOnErrorDelegate == null)
        {
            this._silverlightOnErrorDelegate = Function.createDelegate(this, this._silverlightOnErrorHandler);
        }

        if (this._xamlRequestCompletedDelegate == null)
        {
            this._xamlRequestCompletedDelegate = Function.createDelegate(this, this._xamlRequestCompletedHandler);
        }
        if (this._xamlRequestFailedDelegate == null)
        {
            this._xamlRequestFailedDelegate = Function.createDelegate(this, this._xamlRequestFailedHandler);
        }

        if (this._canvasMouseUpDelegate == null)
        {
            this._canvasMouseUpDelegate = Function.createDelegate(this, this._canvasMouseUpHandler);
        }
        if (this._canvasMouseEnterDelegate == null)
        {
            this._canvasMouseEnterDelegate = Function.createDelegate(this, this._canvasMouseEnterHandler);
        }
        if (this._canvasMouseLeaveDelegate == null)
        {
            this._canvasMouseLeaveDelegate = Function.createDelegate(this, this._canvasMouseLeaveHandler);
        }
    },

    _loadedCheckHandler: function()
    {ULSMyw:;ULSRwO:;
        if (this._isLoaded)
        {
            window.clearInterval(this._loadedCheckIntervalId);
            this._requestEntityTag("vetag");
        }
    },

    _requestDiagram: function()
    {ULSMyw:;ULSRwO:;
        this._requestXaml();
    },

    _requestXaml: function()
    {ULSMyw:;ULSRwO:;
        var url = this._createUrl("xaml", null);
        Sys.Debug.trace(String.format("VisioWebAccess.VectorRenderingArea._requestXaml: Url={0}", url));

        this._abortDownloader();
        this._downloader = this._silverlight.createObject("Downloader");
        this._downloader.addEventListener("Completed", this._xamlRequestCompletedDelegate);
        this._downloader.addEventListener("DownloadFailed", this._xamlRequestFailedDelegate);

        if (!this._silverlight.isVersionSupported("2.0.30524")) // beta2 + 1
        {
            url = encodeURI(url);
        }

        this._downloader.open("GET", url);
        this._downloader.send();
    },

    _xamlRequestCompletedHandler: function(sender, eventArgs)
    {ULSMyw:;ULSRwO:;
        var statusCode = sender.Status;
        Sys.Debug.trace(String.format("VisioWebAccess.RasterRenderingArea._xamlRequestCompletedHandler: StatusCode={0}", statusCode));

        var responseData = this._getPartText(sender, "ShapeInfo.xml");
        if (responseData != null && responseData.length > 0)
        {
            try
            {
                this._internalUpdate(responseData);
                this._onAfterUpdate();
            }
            catch (e)
            {
                this._onUpdateError(VisioWebAccess.ScriptUtility.createErrorInfo(
                    e.message ? e.message : e.toString()));
            }
        }
        else
        {
            responseData = this._getPartText(sender, "ErrorInfo.xml");
            var errorInfo = VisioWebAccess.ScriptUtility.parseErrorInfo(responseData);
            if (errorInfo != null)
            {
                this._onUpdateError(errorInfo);
            }
            else
            {
                this._onUpdateError(VisioWebAccess.ScriptUtility.createErrorInfo(
                    VisioWebAccess.Res.WebRequestFailed, responseData));                
            }
        }
    },

    _xamlRequestFailedHandler: function(sender, eventArgs)
    {ULSMyw:;ULSRwO:;
        var statusCode = sender.Status;
        Sys.Debug.trace(String.format("VisioWebAccess.RasterRenderingArea._xamlRequestFailedHandler: StatusCode={0}", statusCode));

        this._onUpdateError(VisioWebAccess.ScriptUtility.createErrorInfo(
            VisioWebAccess.Res.WebRequestFailed,
            sender.ResponseText));
    },

    _abortDownloader: function()
    {ULSMyw:;ULSRwO:;
        if (this._downloader != null)
        {
            try
            {
                this._downloader.abort();
            }
            catch (e)
            {
            }

            this._downloader = null;
        }
    },

    _getPartText: function(downloader, part)
    {ULSMyw:;ULSRwO:;
        var partText = null;
        
        try
        {
            partText = downloader.getResponseText(part);
        }
        catch (e)
        {
            partText = null;
        }
        
        return partText;
    },

    isFirstUpdate: function()
    {ULSMyw:;ULSRwO:;
        return (this._rootCanvas == null ||
                this._rootCanvas.children == null ||
                this._rootCanvas.children.count == 0);
    },

    _updateView: function()
    {ULSMyw:;ULSRwO:;
        Sys.Debug.trace("VisioWebAccess.VectorRenderingArea.updateView");

        this._rootCanvas.children.clear();
        this._pageCanvas = this._silverlight.content.createFromXamlDownloader(this._downloader, "ShapeGraphic.xaml");
        if (this._pageCanvas == null)
        {
            return;
        }

        this._initializeContent();
        this._rootCanvas.children.add(this._pageCanvas);
    },

    _initializeContent: function()
    {ULSMyw:;ULSRwO:;
        var element = this.get_element();

        if (this._pageCanvas.RenderTransform == null)
        {
            var transform = this._silverlight.content.createFromXaml('<ScaleTransform ScaleX="1" ScaleY="1"/>');
            this._pageCanvas.RenderTransform = transform;
        }

        this._initializeCanvas(this._pageCanvas);

        this._containerCanvas = this._silverlight.content.createFromXaml('<Canvas Name="containerCanvas" />');
        this._pageCanvas.children.add(this._containerCanvas);

        this._overlayManager = new VisioWebAccess.VectorOverlayManager(this._containerCanvas);
        this._highlightManager = new VisioWebAccess.VectorHighlightManager(this._overlayManager);
        this._selectionManager = new VisioWebAccess.SelectionManager(element.id, this._highlightManager);
    },

    _initializeCanvas: function(canvas)
    {ULSMyw:;ULSRwO:;
        var item = null;
        var itemString = null;
        var shapeName = null;
        var shape = null;
        var link = null;

        for (var i = 0; i < canvas.children.count; i++)
        {
            item = canvas.children.getItem(i);
            itemString = item.toString();

            if (itemString == "Canvas" && item.Tag != null && item.Tag.length > 0 && item.Tag != "Shdw")
            {
                shapeName = item.Tag;

                shape = this._diagram.getShapeByName(shapeName);
                Sys.Debug.assert(shape != null);

                link = (shape != null) ? shape.hyperlink : null;
                if (!this._disableHyperlink && link != null && link.value != null && link.value.length > 0)
                {
                    item.Cursor = "Hand";
                }
                item.addEventListener("MouseLeftButtonUp", this._canvasMouseUpDelegate);
                item.addEventListener("MouseEnter", this._canvasMouseEnterDelegate);
                item.addEventListener("MouseLeave", this._canvasMouseLeaveDelegate);
            }


            if (itemString == "Glyphs")
            {
                if (item.FontUri.indexOf("CommonFonts") < 0)
                {
                    item.setFontSource(this._downloader, item.FontUri);
                }
            }

            if (itemString == "Image" && 
                item.Source != null && 
                item.Source.length > 0)
            {
                item.setSource(this._downloader, item.Source);
            }

            if (itemString == "Rectangle" ||
                itemString == "Path" ||
                itemString == "Ellipse" ||
                itemString == "Polygon")
            {
                if (item.Fill != null)
                {
                    if (item.Fill.toString() == "ImageBrush" && 
                        item.Fill.ImageSource != null &&
                        item.Fill.ImageSource.length > 0)
                    {
                        item.Fill.setSource(this._downloader, item.Fill.ImageSource);
                    }
                }
            }


            if (itemString == "Canvas")
            {
                this._initializeCanvas(item);
            }
        }
    },

    _removeDynamicContent: function()
    {ULSMyw:;ULSRwO:;
        if (this._containerCanvas != null)
        {
            this._containerCanvas.children.clear();
        }
    },

    _silverlightOnLoadHandler: function(sender, context, source)
    {ULSMyw:;ULSRwO:;
        Sys.Debug.trace("VisioWebAccess.VectorRenderingArea._silverlightOnLoadHandler");

        this._rootCanvas = source.findName("rootCanvas");

        this._isLoaded = true;
    },

    _silverlightOnErrorHandler: function(sender, errorArgs)
    {ULSMyw:;ULSRwO:;
        Sys.Debug.trace("VisioWebAccess.VectorRenderingArea._silverlightOnErrorHandler");

        try
        {
            var errorInfo = new Sys.StringBuilder("Silverlight Error:");

            errorInfo.append(" type=");
            errorInfo.append(errorArgs.errorType);
            errorInfo.append(" message=");
            errorInfo.append(errorArgs.errorMessage);
            errorInfo.append(" code=");
            errorInfo.append(errorArgs.errorCode);

            switch (errorArgs.errorType)
            {
                case "RuntimeError":
                    if (errorArgs.lineNumber != 0)
                    {
                        errorInfo.append(" line=");
                        errorInfo.append(errorArgs.lineNumber);
                        errorInfo.append(" char=");
                        errorInfo.append(errorArgs.charPosition);
                    }
                    errorInfo.append(" method=");
                    errorInfo.append(errorArgs.methodName);
                    break;
                case "ParserError":
                    errorInfo.append(" file=");
                    errorInfo.append(errorArgs.xamlFile);
                    errorInfo.append(" element=");
                    errorInfo.append(errorArgs.xmlElement);
                    errorInfo.append(" attribute=");
                    errorInfo.append(errorArgs.xmlAttribute);
                    errorInfo.append(" line=");
                    errorInfo.append(errorArgs.lineNumber);
                    errorInfo.append(" char=");
                    errorInfo.append(errorArgs.charPosition);
                    break;
                default:
                    break;
            }

            Sys.Debug.trace(errorInfo.toString());
        }
        catch (e)
        {
            Sys.Debug.trace(e.message);
        }
    },

    _canvasMouseUpHandler: function(sender, mouseEventArgs)
    {ULSMyw:;ULSRwO:;
        if (this._preventClick)
        {
            return;
        }

        var shapeName = sender.name;

        if (this._mouseHelper == shapeName)
        {
            if (mouseEventArgs.Ctrl)
            {
                return;
            }

            var link = this._diagram.getShapeByName(shapeName).hyperlink;
            if (link != null && link.value != null && link.value.length > 0)
            {
                if (!this._disableHyperlink)
                {
                    VisioWebAccess.ScriptUtility.raiseEvent(this, "navigate", link.value);
                }
            }

            this._mouseHelper = null;
        }
    },

    _canvasMouseEnterHandler: function(sender, mouseEventArgs)
    {ULSMyw:;ULSRwO:;
        this._shapeToSelect = sender.tag;
        this._mouseHelper = sender.Name;

        if (sender != null)
        {
            VisioWebAccess.ScriptUtility.raiseEvent(this, "shapemouseenter", sender.name, true);
        }
    },

    _canvasMouseLeaveHandler: function(sender, mouseEventArgs)
    {ULSMyw:;ULSRwO:;
        this._mouseHelper = null;
        this._shapeToSelect = null;

        if (sender != null)
        {
            VisioWebAccess.ScriptUtility.raiseEvent(this, "shapemouseleave", sender.name, true);
        }
    }
}

VisioWebAccess.VectorRenderingArea.registerClass("VisioWebAccess.VectorRenderingArea", VisioWebAccess.RenderingArea);
 
//!-----------------------------------------------------------------------
//! Copyright (C) Microsoft Corporation. All rights reserved.
//!-----------------------------------------------------------------------
//! ReportPane.js
//! Microsoft Office Visio Web Access Report Pane.

Type.registerNamespace("VisioWebAccess");

VisioWebAccess.ReportPane = function(element) 
{ULSMyw:;ULSRwO:;
    VisioWebAccess.ReportPane.initializeBase(this, [element]);

    this._direction = null; 
}

VisioWebAccess.ReportPane._reportFormat = 
    '<div class="VwaReportMode" style="float:{0};"><img src="{1}" class="VwaReportMode {2}" /></div>' +
    '<span class="VwaReportTitle">{3}</span>' +
    '<div class="VwaReportDetails">{4}</div>';

VisioWebAccess.ReportPane._imageSrc = '/<%= WebResource("Microsoft.Office.Visio.Server.WebControls.Images.MessageBoxImage.png") %>';
VisioWebAccess.ReportPane._image = null;

VisioWebAccess.ReportPane.prototype =
{
    initialize: function()
    {ULSMyw:;ULSRwO:;
        Sys.Debug.trace("VisioWebAccess.ReportPane.initialize");

        VisioWebAccess.ReportPane.callBaseMethod(this, 'initialize');

        this._initializeLayout();
        this._initializeHandlers();
    },

    dispose: function()
    {ULSMyw:;ULSRwO:;
        Sys.Debug.trace("VisioWebAccess.ReportPane.dispose");

        var element = this.get_element();
        if (element != null) $clearHandlers(this.get_element());

        VisioWebAccess.ReportPane.callBaseMethod(this, 'dispose');
    },

    isVisible: function()
    {ULSMyw:;ULSRwO:;
        return (this.get_element().style.visibility == "visible");
    },

    show: function()
    {ULSMyw:;ULSRwO:;
        this.set_visible(true);
        this._resizeContent();
    },

    hide: function()
    {ULSMyw:;ULSRwO:;
        this.set_visible(false);
    },

    createInfoReport: function(title, details)
    {ULSMyw:;ULSRwO:;
        return this.createReport(VisioWebAccess.ReportMode.info, title, details);
    },

    createErrorReport: function(title, error)
    {ULSMyw:;ULSRwO:;
        return this.createReport(VisioWebAccess.ReportMode.error, title, error);
    },

    createReport: function(mode, title, details)
    {ULSMyw:;ULSRwO:;
        return String.format(
            VisioWebAccess.ReportPane._reportFormat,
            (this._direction == "rtl") ? "right" : "left",
            VisioWebAccess.ReportPane._imageSrc,
            (mode == VisioWebAccess.ReportMode.error) ? "VwaReportError" : "VwaReportInfo",
            title,
            details);
    },

    renderInfoReport: function(title, details)
    {ULSMyw:;ULSRwO:;
        var element = this.get_element();
        element.innerHTML = this.createInfoReport(title, details);
    },

    renderErrorReport: function(title, error)
    {ULSMyw:;ULSRwO:;
        var element = this.get_element();
        element.innerHTML = this.createErrorReport(title, error);
    },

    renderReport: function(mode, title, details)
    {ULSMyw:;ULSRwO:;
        var element = this.get_element();
        element.innerHTML = this.createReport(mode, title, details);
    },

    renderFullReport: function(report)
    {ULSMyw:;ULSRwO:;
        var element = this.get_element();
        element.innerHTML = report;
    },

    _initializeLayout: function()
    {ULSMyw:;ULSRwO:;
        if (VisioWebAccess.ReportPane._image == null)
        {
            VisioWebAccess.ReportPane._image = new Image();
            VisioWebAccess.ReportPane._image.src = VisioWebAccess.ReportPane._imageSrc;
        }
    },

    _initializeHandlers: function()
    {
    },

    _resizeContent: function()
    {ULSMyw:;ULSRwO:;
        var element = this.get_element();
        var parent = element.parentNode;

        element.style.width = String.format("{0}px", parent.clientWidth);
        element.style.height = String.format("{0}px", parent.clientHeight);
    }
}
    
VisioWebAccess.ReportPane.registerClass('VisioWebAccess.ReportPane', Sys.UI.Control);

//
// VisioWebAccess.ReportMode
//

VisioWebAccess.ReportMode = function()
{ULSMyw:;ULSRwO:;
    throw Error.notImplemented();
}

VisioWebAccess.ReportMode.prototype = 
{
    info: 0,
    error: 1
}

VisioWebAccess.ReportMode.registerEnum("VisioWebAccess.ReportMode");
 
//!-----------------------------------------------------------------------
//! Copyright (C) Microsoft Corporation. All rights reserved.
//!-----------------------------------------------------------------------
//! ShapeInfoPane.js
//! Microsoft Office Visio Web Access Shape Information Pane.

Type.registerNamespace("VisioWebAccess");

VisioWebAccess.ShapeInfoPane = function(element)
{ULSMyw:;ULSRwO:;
    VisioWebAccess.ShapeInfoPane.initializeBase(this, [element]);

    this._minimumWidth = 100;
    this._minimumHeight = 100;
    this._defaultTitle = null;

    this._contentElement = null;
    this._contentInfoElement = null;
    this._hyperlinksTitleElement = null;
    this._hyperlinksDivElement = null;
    this._hyperlinksInfoElement = null;
    this._hyperlinksULElement = null;
    this._shapeDataTitleElement = null;
    this._shapeDataDivElement = null;
    this._shapeDataInfoElement = null;
    this._shapeDataTableElement = null;

    this._hyperlinkClickDelegate = null;

    this._shapeItem = null;
    this._hyperlinkCount = 0;
    this._shapeDataCount = 0;
}

VisioWebAccess.ShapeInfoPane.prototype =
{
    initialize: function()
    {ULSMyw:;ULSRwO:;
        Sys.Debug.trace("VisioWebAccess.ShapeInfoPane.initialize");

        VisioWebAccess.ShapeInfoPane.callBaseMethod(this, 'initialize');
    },

    dispose: function()
    {ULSMyw:;ULSRwO:;
        Sys.Debug.trace("VisioWebAccess.ShapeInfoPane.dispose");

        this._clearHyperlinks();
        this._clearShapeData();

        this._contentElement = null;
        this._contentInfoElement = null;
        this._hyperlinksTitleElement = null;
        this._hyperlinksDivElement = null;
        this._hyperlinksInfoElement = null;
        this._hyperlinksULElement = null;
        this._shapeDataTitleElement = null;
        this._shapeDataDivElement = null;
        this._shapeDataInfoElement = null;
        this._shapeDataTableElement = null;

        VisioWebAccess.ShapeInfoPane.callBaseMethod(this, 'dispose');
    },

    update: function(shapeItem, hyperlinkItems, shapeDataItems)
    {ULSMyw:;ULSRwO:;
        if (shapeItem == this._shapeItem)
            return;

        this._shapeItem = shapeItem;

        this._updateTitle();
        this._updateHyperlinks(hyperlinkItems);
        this._updateShapeData(shapeDataItems);
        this._updateLayout();
    },

    onVisible: function(visible)
    {ULSMyw:;ULSRwO:;
        if (visible)
        {
            this._fitIntoView();
            this._updateLayout();
        }

        VisioWebAccess.ShapeInfoPane.callBaseMethod(this, 'onVisible', [visible]);
    },

    onResize: function()
    {ULSMyw:;ULSRwO:;
        this._updateLayout();

        VisioWebAccess.ShapeInfoPane.callBaseMethod(this, 'onResize');
    },

    _initializeLayout: function()
    {ULSMyw:;ULSRwO:;
        VisioWebAccess.ShapeInfoPane.callBaseMethod(this, '_initializeLayout');

        var element = this.get_element();

        this._contentElement = $get(this._makeChildID("Content"), element);
        this._contentInfoElement = $get(this._makeChildID("ContentInfo"), element);
        this._hyperlinksTitleElement = $get(this._makeChildID("HyperlinksPartTitle"), element);
        this._hyperlinksDivElement = $get(this._makeChildID("HyperlinksPart"), element);
        this._hyperlinksInfoElement = $get(this._makeChildID("HyperlinksPartInfo"), element);
        this._hyperlinksULElement = $get(this._makeChildID("HyperlinkList"), element);
        this._shapeDataTitleElement = $get(this._makeChildID("ShapeDataPartTitle"), element);
        this._shapeDataDivElement = $get(this._makeChildID("ShapeDataPart"), element);
        this._shapeDataInfoElement = $get(this._makeChildID("ShapeDataPartInfo"), element);
        this._shapeDataTableElement = $get(this._makeChildID("ShapeDataTable"), element);

        if (VisioWebAccess.ScriptUtility.isIEBackCompat())
        {
            Sys.UI.DomElement.addCssClass(this._contentElement, "VwaShapeInfoContent_BackCompat");
            Sys.UI.DomElement.addCssClass(this._hyperlinksDivElement, "VwaShapeInfoPart_BackCompat");
            Sys.UI.DomElement.addCssClass(this._shapeDataDivElement, "VwaShapeInfoPart_BackCompat");
        }

        this._defaultTitle = VisioWebAccess.ScriptUtility.getInnerText(this._titleElement);
        if (!this._defaultTitle) this._defaultTitle = "";

        element.tabIndex = 0;
        this._titleElement.tabIndex = 0;
        this._hyperlinksDivElement.tabIndex = -1;
        this._hyperlinksULElement.tabIndex = 0;
        this._shapeDataDivElement.tabIndex = -1;
        this._shapeDataTableElement.tabIndex = 0;
    },

    _initializeHandlers: function()
    {ULSMyw:;ULSRwO:;
        VisioWebAccess.ShapeInfoPane.callBaseMethod(this, '_initializeHandlers');

        if (this._hyperlinkClickDelegate == null)
        {
            this._hyperlinkClickDelegate = Function.createDelegate(this, this._hyperlinkClickHandler);
        }
    },

    _updateTitle: function()
    {ULSMyw:;ULSRwO:;
        var title = this._defaultTitle;
        if (this._shapeItem)
        {
            if (this._shapeItem.displayName && this._shapeItem.displayName.length > 0)
                title = this._shapeItem.displayName;
            else if (this._shapeItem.name && this._shapeItem.name.length > 0)
                title = this._shapeItem.name;
        }

        VisioWebAccess.ScriptUtility.setInnerText(this._titleElement, title);
    },

    setFocusOnDefaultElement: function ()
    {ULSMyw:;ULSRwO:;
        if (this._titleElement != null) {
            VisioWebAccess.ScriptUtility.setActive(this._titleElement);
        }
    },

    _clearHyperlinks: function()
    {ULSMyw:;ULSRwO:;
        this._hyperlinkCount = 0;

        if (!this._hyperlinksULElement)
            return;

        var anchors = this._hyperlinksULElement.getElementsByTagName("A");
        for (var i = 0; i < anchors.length; i++)
            $clearHandlers(anchors[i]);

        this._hyperlinksULElement.innerHTML = "";
    },

    _updateHyperlinks: function(hyperlinkItems)
    {ULSMyw:;ULSRwO:;
        var e = Function._validateParams(arguments, [
            { name: "hyperlinkItems", mayBeNull: true, type: Array, elementType: Object, elementMayBeNull: false }
        ]);
        if (e) throw e;

        this._clearHyperlinks();

        if (!hyperlinkItems || hyperlinkItems.length == 0)
            return;

        this._hyperlinkCount = hyperlinkItems.length;

        var hyperlinkDescr = null;
        var hyperlinkValue = null;
        var liElement = null;
        var anchorElement = null;
        var i = 0;

        for (i = 0; i < hyperlinkItems.length; i++)
        {
            hyperlinkDescr = hyperlinkItems[i].description;
            hyperlinkValue = hyperlinkItems[i].value;

            liElement = document.createElement("li");
            this._hyperlinksULElement.insertBefore(liElement, null);

            anchorElement = this._createHyperlink(hyperlinkDescr, hyperlinkValue);
            liElement.insertBefore(anchorElement, null);

            $addHandler(anchorElement, 'click', this._hyperlinkClickDelegate);
        }
    },

    _clearShapeData: function()
    {ULSMyw:;ULSRwO:;
        this._shapeDataCount = 0;

        if (!this._shapeDataTableElement)
            return;

        var tbodyElement = this._shapeDataTableElement.getElementsByTagName("TBODY")[0];
        if (tbodyElement)
        {
            var parentElement = tbodyElement.parentNode;
            parentElement.removeChild(tbodyElement);
        }
    },

    _updateShapeData: function(dataItems)
    {ULSMyw:;ULSRwO:;
        var e = Function._validateParams(arguments, [
            { name: "dataItems", mayBeNull: true, type: Array, elementType: Object, elementMayBeNull: false }
        ]);
        if (e) throw e;

        this._clearShapeData();

        if (!dataItems || dataItems.length == 0)
            return;

        this._shapeDataCount = dataItems.length + 1; /* header */

        var tbodyElement = document.createElement("tbody");
        this._shapeDataTableElement.insertBefore(tbodyElement, null);

        var dataLabel = null;
        var dataValue = null;
        var trElement = null;
        var labelTdElement = null;
        var valueTdElement = null;

        var labelTdClassName = (this._direction == "rtl") ?
            "VwaShapeInfoDataLSeparator" :
            "VwaShapeInfoDataRSeparator";

        for (var i = 0; i < dataItems.length; i++)
        {
            dataLabel = dataItems[i].label;
            dataLabel = (null != dataLabel) ? dataLabel : "";
            dataValue = dataItems[i].formattedValue;
            if (dataValue == null) dataValue = dataItems[i].value;
            dataValue = (null != dataValue) ? dataValue : "";

            trElement = document.createElement("tr");
            tbodyElement.insertBefore(trElement, null);

            labelTdElement = document.createElement("td");
            labelTdElement.className = labelTdClassName;
            labelTdElement.noWrap = true;
            if (dataLabel.length > 0)
            {
                VisioWebAccess.ScriptUtility.setInnerText(labelTdElement, dataLabel);
            }
            else
            {
                labelTdElement.innerHTML = "&nbsp;";
            }
            trElement.insertBefore(labelTdElement, null);

            valueTdElement = document.createElement("td");
            valueTdElement.className = "VwaShapeInfoDataValue";
            valueTdElement.noWrap = true;
            if (dataValue.length > 0)
            {
                VisioWebAccess.ScriptUtility.setInnerText(valueTdElement, dataValue);
            }
            else
            {
                valueTdElement.innerHTML = "&nbsp;";
            }
            trElement.insertBefore(valueTdElement, null);
        }
    },

    _createHyperlink: function(name, value)
    {ULSMyw:;ULSRwO:;
        if (value == null) { value = "" };
        if (name == null || name == "") { name = value };

        var hyperlinkElement = document.createElement("a");

        if (value.length > 0)
        {
            hyperlinkElement.href = value;
            hyperlinkElement.title = value;
        }
        else
        {
            hyperlinkElement.nohref = true;
        }

        VisioWebAccess.ScriptUtility.setInnerText(hyperlinkElement, name);

        return hyperlinkElement;
    },

    _updateLayout: function()
    {ULSMyw:;ULSRwO:;
        if (this._shapeItem)
        {
            this._contentInfoElement.style.display = "none";
            this._hyperlinksTitleElement.style.display = "block";
            this._hyperlinksDivElement.style.display = "block";
            this._shapeDataTitleElement.style.display = "block";
            this._shapeDataDivElement.style.display = "block";

            if (this._hyperlinkCount > 0)
            {
                this._hyperlinksInfoElement.style.display = "none";
                VisioWebAccess.ScriptUtility.setInnerText(this._hyperlinksInfoElement, "");
                this._hyperlinksULElement.style.display = "block";
            }
            else
            {
                this._hyperlinksInfoElement.style.display = "block";
                VisioWebAccess.ScriptUtility.setInnerText(this._hyperlinksInfoElement, VisioWebAccess.Res.ShapeInfoNoHyperlinks);
                this._hyperlinksULElement.style.display = "none";
            }

            if (this._shapeDataCount > 0)
            {
                this._shapeDataInfoElement.style.display = "none";
                VisioWebAccess.ScriptUtility.setInnerText(this._shapeDataInfoElement, "");
                this._shapeDataTableElement.style.display = "";
            }
            else
            {
                this._shapeDataInfoElement.style.display = "block";
                VisioWebAccess.ScriptUtility.setInnerText(this._shapeDataInfoElement, VisioWebAccess.Res.ShapeInfoNoData);
                this._shapeDataTableElement.style.display = "none";
            }

            var verticalSpace = this._computeVerticalSpace();
            this._hyperlinksDivElement.style.height = String.format("{0}px", this._computeHyperlinksPartHeight(verticalSpace));
            this._shapeDataDivElement.style.height = String.format("{0}px", this._computeShapeDataPartHeight(verticalSpace));
        }
        else
        {
            this._contentInfoElement.style.display = "block";
            this._hyperlinksTitleElement.style.display = "none";
            this._hyperlinksDivElement.style.display = "none";
            this._shapeDataTitleElement.style.display = "none";
            this._shapeDataDivElement.style.display = "none";

            this._contentInfoElement.style.height = String.format("{0}px", this._computeVerticalSpace());
        }
    },

    _computeVerticalSpace: function(verticalSpace)
    {ULSMyw:;ULSRwO:;
        var verticalSpace = null;
        var element = this.get_element();

        if (this._shapeItem)
        {
            verticalSpace = element.offsetHeight
                - this._titleBarElement.offsetHeight
                - this._hyperlinksTitleElement.offsetHeight
                - this._shapeDataTitleElement.offsetHeight
                - 12; // borders and margins (see css)        
        }
        else
        {
            verticalSpace = element.offsetHeight
                - this._titleBarElement.offsetHeight
                - 20; // borders and margins (see css)
        }

        return Math.max(verticalSpace, 0);
    },

    _computeHyperlinksPartHeight: function(verticalSpace)
    {ULSMyw:;ULSRwO:;
        var hyperlinksPartHeight = null;
        var defaultPartHeight = 18;
        var rowCount = this._hyperlinkCount + this._shapeDataCount;

        if (this._hyperlinkCount > 0)
        {
            if (this._shapeDataCount > 0)
                hyperlinksPartHeight = Math.floor(this._hyperlinkCount * verticalSpace / rowCount);
            else
                hyperlinksPartHeight = verticalSpace - defaultPartHeight;
        }
        else
        {
            if (this._shapeDataCount > 0)
                hyperlinksPartHeight = defaultPartHeight;
            else
                hyperlinksPartHeight = Math.round(verticalSpace / 2);
        }

        return Math.max(hyperlinksPartHeight - 2 /*border*/, 30);
    },

    _computeShapeDataPartHeight: function(verticalSpace)
    {ULSMyw:;ULSRwO:;
        var shapeDataPartHeight = null;
        var hyperlinksPartBounds = Sys.UI.DomElement.getBounds(this._hyperlinksDivElement);

        shapeDataPartHeight = verticalSpace - hyperlinksPartBounds.height;

        return Math.max(shapeDataPartHeight, 0);
    },

    _fitIntoView: function()
    {ULSMyw:;ULSRwO:;
        this.moveDelta(0, 0);
        this.resizeDelta(0, 0, "SE");
    },

    _hyperlinkClickHandler: function(eventElement)
    {ULSMyw:;ULSRwO:;
        eventElement.preventDefault();
        eventElement.stopPropagation();

        var link = eventElement.target.href;
        if (link != null && link.length > 0)
        {
            VisioWebAccess.ScriptUtility.raiseEvent(this, "navigate", link);
        }
    }
}
    
VisioWebAccess.ShapeInfoPane.registerClass('VisioWebAccess.ShapeInfoPane', VisioWebAccess.Frame);
 
//!-----------------------------------------------------------------------
//! Copyright (C) Microsoft Corporation. All rights reserved.
//!-----------------------------------------------------------------------
//! Button.js
//! Microsoft Office Visio Web Access Button.

Type.registerNamespace("VisioWebAccess");

VisioWebAccess.Button = function(element)
{ULSMyw:;ULSRwO:;
    VisioWebAccess.Button.initializeBase(this, [element]);

    this._state = VisioWebAccess.Button.normal;

    this._cssClassDefault = null;
    this._cssClassNormal = "VwaButtonNormal";
    this._cssClassHover = "VwaButtonHover";
    this._cssClassSelected = "VwaButtonSelected";
    this._cssClassSelectedHover = "VwaButtonSelectedHover";
    this._cssClassPressed = "VwaButtonPressed";
    this._cssClassDisabled = "VwaButtonDisabled";

    this._clickDelegate = null;
    this._keyDownDelegate = null;
    this._mouseEnterDelegate = null;
    this._mouseLeaveDelegate = null;
    this._mouseDownDelegate = null;
    this._mouseUpDelegate = null;
    this._loseCaptureDelegate = null;
    this._focusDelegate = null;
}

VisioWebAccess.Button.normal   = 0x00000000;
VisioWebAccess.Button.custom   = 0x00000001;
VisioWebAccess.Button.hover    = 0x00000010;
VisioWebAccess.Button.selected = 0x00000100;
VisioWebAccess.Button.pressed  = 0x00001000;
VisioWebAccess.Button.noaction = 0x01000000;
VisioWebAccess.Button.disabled = 0x10000000;

VisioWebAccess.Button.prototype =
{
    initialize: function()
    {ULSMyw:;ULSRwO:;
        VisioWebAccess.Button.callBaseMethod(this, 'initialize');

        this._initializeLayout();
        this._initializeHandlers();
    },

    dispose: function()
    {ULSMyw:;ULSRwO:;
        var element = this.get_element();
        if (element != null) { $clearHandlers(element); }

        this._clickDelegate = null;
        this._keyDownDelegate = null;
        this._mouseEnterDelegate = null;
        this._mouseLeaveDelegate = null;
        this._mouseDownDelegate = null;
        this._mouseUpDelegate = null;
        this._loseCaptureDelegate = null;
        this._focusDelegate = null;

        VisioWebAccess.Button.callBaseMethod(this, 'dispose');
    },

    get_name: function()
    {ULSMyw:;ULSRwO:;
        var element = this.get_element();
        return element.getAttribute("name");
    },

    set_enabled: function(enabled)
    {ULSMyw:;ULSRwO:;
        var state = this._state;

        if (enabled)
            state &= ~VisioWebAccess.Button.disabled;
        else
            state |= VisioWebAccess.Button.disabled;

        this._setState(state);
    },

    _initializeLayout: function()
    {ULSMyw:;ULSRwO:;
        var element = this.get_element();
        element.tabIndex = 0;
        element.hideFocus = true;
        element.unselectable = "on";
        element.style.cursor = "pointer";

        if (element.className && element.className.length > 0)
            this._cssClassDefault = element.className;

        this._applyCssClass();
    },

    _initializeHandlers: function()
    {ULSMyw:;ULSRwO:;
        if (!this._clickDelegate)
            this._clickDelegate = Function.createDelegate(this, this._clickHandler);

        if (!this._keyDownDelegate)
            this._keyDownDelegate = Function.createDelegate(this, this._keyDownHandler);

        if (!this._mouseEnterDelegate)
            this._mouseEnterDelegate = Function.createDelegate(this, this._mouseEnterHandler);

        if (!this._mouseLeaveDelegate)
            this._mouseLeaveDelegate = Function.createDelegate(this, this._mouseLeaveHandler);

        if (!this._mouseDownDelegate)
            this._mouseDownDelegate = Function.createDelegate(this, this._mouseDownHandler);

        if (!this._mouseUpDelegate)
            this._mouseUpDelegate = Function.createDelegate(this, this._mouseUpHandler);

        if (!this._loseCaptureDelegate)
            this._loseCaptureDelegate = Function.createDelegate(this, this._loseCaptureHandler);

        if (!this._focusDelegate)
            this._focusDelegate = Function.createDelegate(this, this._focusHandler);

        if (!this._blurDelegate)
            this._blurDelegate = Function.createDelegate(this, this._blurHandler);

        var element = this.get_element();

        $addHandler(element, "click", this._clickDelegate);
        $addHandler(element, "keydown", this._keyDownDelegate);
        $addHandler(element, "mouseover", this._mouseEnterDelegate);
        $addHandler(element, "mouseout", this._mouseLeaveDelegate);
        $addHandler(element, "mousedown", this._mouseDownDelegate);
        $addHandler(element, "mouseup", this._mouseUpDelegate);
        $addHandler(element, "losecapture", this._loseCaptureDelegate);
        $addHandler(element, "focus", this._focusDelegate);
        $addHandler(element, "blur", this._blurDelegate);
    },

    _isButtonPart: function(target)
    {ULSMyw:;ULSRwO:;
        if (!target)
            return false;

        var element = this.get_element();
        if (target == element)
            return true;

        target = target.parentNode;
        return (target == element);
    },

    _setState: function(state)
    {ULSMyw:;ULSRwO:;
        if (this._state == state)
            return;

        this._state = state;

        this._applyCssClass();
    },

    _applyCssClass: function()
    {ULSMyw:;ULSRwO:;
        if (this._state & VisioWebAccess.Button.disabled)
        {
            cssClass = this._formatCssClass(this._cssClassDisabled);
        }
        else if (this._state & VisioWebAccess.Button.pressed)
        {
            cssClass = this._formatCssClass(this._cssClassPressed);
        }        
        else if (this._state & VisioWebAccess.Button.hover)
        {
            if (this._state & VisioWebAccess.Button.selected)
                cssClass = this._formatCssClass(this._cssClassSelectedHover);
            else
                cssClass = this._formatCssClass(this._cssClassHover);
        }        
        else if (this._state & VisioWebAccess.Button.selected)
        {
            cssClass = this._formatCssClass(this._cssClassSelected);
        }        
        else
        {
            cssClass = this._formatCssClass(this._cssClassNormal);
        }

        var element = this.get_element();
        element.className = cssClass;
    },

    _formatCssClass: function(cssClass)
    {ULSMyw:;ULSRwO:;
        if (this._cssClassDefault)
            return String.format("{0} {1}", this._cssClassDefault, cssClass);
        else
            return String.format("{0}", cssClass);
    },

    _onButtonClick: function(eventObject)
    {ULSMyw:;ULSRwO:;
        eventObject.preventDefault();
        eventObject.stopPropagation();

        if (this._state & VisioWebAccess.Button.disabled ||
            this._state & VisioWebAccess.Button.noaction)
        {
            return;
        }

        VisioWebAccess.ScriptUtility.raiseEvent(this, "buttonclick", this.get_name());
    },

    _clickHandler: function(eventObject)
    {ULSMyw:;ULSRwO:;
        eventObject.preventDefault();
        eventObject.stopPropagation();

        this._onButtonClick(eventObject);
    },

    _keyDownHandler: function(eventObject)
    {ULSMyw:;ULSRwO:;
        if (eventObject.keyCode != 13)
            return;

        eventObject.preventDefault();
        eventObject.stopPropagation();

        this._onButtonClick(eventObject);
    },

    _mouseEnterHandler: function(eventObject)
    {ULSMyw:;ULSRwO:;
        if (!this._isButtonPart(eventObject.target))
            return;

        eventObject.preventDefault();
        eventObject.stopPropagation();

        var state = this._state | VisioWebAccess.Button.hover;
        this._setState(state);
    },

    _mouseLeaveHandler: function(eventObject)
    {ULSMyw:;ULSRwO:;
        if (!this._isButtonPart(eventObject.target))
            return;

        eventObject.preventDefault();
        eventObject.stopPropagation();

        var state = this._state & ~VisioWebAccess.Button.hover;
        this._setState(state);
    },

    _mouseDownHandler: function(eventObject)
    {ULSMyw:;ULSRwO:;
        eventObject.preventDefault();
        eventObject.stopPropagation();

        var element = this.get_element();
        VisioWebAccess.ScriptUtility.setCapture(element, "mouseup", this._mouseUpDelegate);

        var state = this._state | VisioWebAccess.Button.selected;
        this._setState(state);
    },

    _mouseUpHandler: function(eventObject)
    {ULSMyw:;ULSRwO:;
        eventObject.preventDefault();
        eventObject.stopPropagation();

        var element = this.get_element();
        VisioWebAccess.ScriptUtility.releaseCapture(element, "mouseup", this._mouseUpDelegate);
        this._loseCaptureHandler(null);
    },

    _loseCaptureHandler: function(eventObject)
    {ULSMyw:;ULSRwO:;
        var state = this._state;
        
        if (document.activeElement != this.get_element())
            state &= ~VisioWebAccess.Button.selected;
            
        this._setState(state);
    },

    _focusHandler: function(eventObject)
    {ULSMyw:;ULSRwO:;
        var state = this._state | VisioWebAccess.Button.selected;
        this._setState(state);
    },

    _blurHandler: function(eventObject)
    {ULSMyw:;ULSRwO:;
        var state = this._state & ~VisioWebAccess.Button.selected;
        this._setState(state);
    }
}

VisioWebAccess.Button.registerClass("VisioWebAccess.Button", Sys.UI.Control);
 
//!-----------------------------------------------------------------------
//! Copyright (C) Microsoft Corporation. All rights reserved.
//!-----------------------------------------------------------------------
//! PageControl.js
//! Microsoft Office Visio Web Access Page Control.

Type.registerNamespace("VisioWebAccess");

VisioWebAccess.PageControl = function(element)
{ULSMyw:;ULSRwO:;
    var e = Function._validateParams(arguments, [
        {name: "element", mayBeNull: false}
    ]);
    if (e) throw e;
    
    this._element = element;
    this._selectElement = null;
}

VisioWebAccess.PageControl.prototype =
{
    initialize: function()
    {ULSMyw:;ULSRwO:;
        Sys.Debug.trace("VisioWebAccess.PageControl.initialize");

        this._initializeLayout();
        this._initializeHandlers();
    },

    dispose: function()
    {ULSMyw:;ULSRwO:;
        Sys.Debug.trace("VisioWebAccess.PageControl.dispose");

        if (this._selectElement) $clearHandlers(this._selectElement);
        this._selectElement = null;

        if (this._element) $clearHandlers(this._element);
        this._element = null;
    },

    getSelectedPageIndex: function()
    {ULSMyw:;ULSRwO:;
        return this._selectElement.selectedIndex;
    },

    getSelectedPageName: function()
    {ULSMyw:;ULSRwO:;
        var index = this._selectElement.selectedIndex;
        return ((index >= 0) ? VisioWebAccess.ScriptUtility.getInnerText(this._selectElement.options[index]) : null);
    },

    selectPageByIndex: function(index)
    {ULSMyw:;ULSRwO:;
        var e = Function._validateParams(arguments, [
            { name: "index", mayBeNull: false, type: Number, expectedInteger: true }
        ]);
        if (e) throw e;

        var optionCount = this._selectElement.options.length;
        if (index >= 0 && index < optionCount)
        {
            this._selectElement.selectedIndex = index;
        }
    },

    selectPageByName: function(name)
    {ULSMyw:;ULSRwO:;
        var e = Function._validateParams(arguments, [
            { name: "name", mayBeNull: false, type: String }
        ]);
        if (e) throw e;

        var optionCount = this._selectElement.options.length;
        var optionElement = null;
        var i = 0;

        for (i = 0; i < optionCount; i++)
        {
            optionElement = this._selectElement.options[i];
            if (VisioWebAccess.ScriptUtility.getInnerText(optionElement) == name)
            {
                this._selectElement.selectedIndex = i;
                break;
            }
        }
    },

    loadPageNames: function(pageList)
    {ULSMyw:;ULSRwO:;
        var e = Function._validateParams(arguments, [
            { name: "pageList", type: Array, elementMayBeNull: false }
        ]);
        if (e) throw e;

        var selectedPageName = this.getSelectedPageName();

        this._selectElement.innerHTML = "";

        var pageName = null;
        var optionElement = null;
        var i = 0;

        for (i = 0; i < pageList.length; i++)
        {
            pageName = pageList[i].name;

            optionElement = document.createElement("option");
            this._selectElement.insertBefore(optionElement, null);

            optionElement.value = i;
            VisioWebAccess.ScriptUtility.setInnerText(optionElement, pageName);
            if (pageName == selectedPageName)
            {
                this._selectElement.selectedIndex = i;
            }

            optionElement.title = pageName;
        }

        if (this._selectElement.selectedIndex < 0 &&
            this._selectElement.options.length > 0)
        {
            this._selectElement.selectedIndex = 0;
        }
    },

    addPageChangeHandler: function(handler)
    {ULSMyw:;ULSRwO:;
        var e = Function._validateParams(arguments, [
            { name: "handler", mayBeNull: false, type: Function }
        ]);
        if (e) throw e;

        $addHandler(this._selectElement, 'change', handler);
    },

    _initializeLayout: function()
    {ULSMyw:;ULSRwO:;
        this._selectElement = this._element.getElementsByTagName("SELECT")[0];
    },

    _initializeHandlers: function()
    {
    }
}

VisioWebAccess.PageControl.registerClass("VisioWebAccess.PageControl");
 
//!-----------------------------------------------------------------------
//! Copyright (C) Microsoft Corporation. All rights reserved.
//!-----------------------------------------------------------------------
//! Toolbar.js
//! Microsoft Office Visio Web Access Toolbar.

Type.registerNamespace("VisioWebAccess");

VisioWebAccess.Toolbar = function(element)
{ULSMyw:;ULSRwO:;
    VisioWebAccess.Toolbar.initializeBase(this, [element]);

    this._officeButton = null;
    this._refreshButton = null;
    this._openInVisioButton = null;
    this._shapeInfoButton = null;
    this._pageControl = null;
    this._zoomControl = null;
    this._closeButton = null;
}

VisioWebAccess.Toolbar.prototype =
{
    initialize: function()
    {ULSMyw:;ULSRwO:;
        Sys.Debug.trace("VisioWebAccess.Toolbar.initialize");

        VisioWebAccess.Toolbar.callBaseMethod(this, 'initialize');

        this._initializeLayout();
        this._initializeHandlers();
    },

    dispose: function()
    {ULSMyw:;ULSRwO:;
        Sys.Debug.trace("VisioWebAccess.Toolbar.dispose");

        if (this._officeButton != null)
        {
            this._officeButton.dispose();
            this._officeButton = null;
        }
        if (this._refreshButton != null)
        {
            this._refreshButton.dispose();
            this._refreshButton = null;
        }
        if (this._openInVisioButton != null)
        {
            this._openInVisioButton.dispose();
            this._openInVisioButton = null;
        }
        if (this._pageControl != null)
        {
            this._pageControl.dispose();
            this._pageControl = null;
        }
        if (this._zoomControl != null)
        {
            this._zoomControl.dispose();
            this._zoomControl = null;
        }
        if (this._shapeInfoButton != null)
        {
            this._shapeInfoButton.dispose();
            this._shapeInfoButton = null;
        }
        if (this._closeButton != null)
        {
            this._closeButton.dispose();
            this._closeButton = null;
        }

        var element = this.get_element();
        if (element != null) { $clearHandlers(element); }

        VisioWebAccess.Toolbar.callBaseMethod(this, 'dispose');
    },

    addButtonClickHandler: function(handler)
    {ULSMyw:;ULSRwO:;
        var e = Function._validateParams(arguments, [
            { name: "handler", mayBeNull: false, type: Function }
        ]);
        if (e) throw e;

        if (this._officeButton != null)
        {
            this._officeButton.get_events().addHandler("buttonclick", handler);
        }

        if (this._refreshButton != null)
        {
            this._refreshButton.get_events().addHandler("buttonclick", handler);
        }

        if (this._openInVisioButton != null)
        {
            this._openInVisioButton.get_events().addHandler("buttonclick", handler);
        }

        if (this._zoomControl != null && this._zoomControl._fitButton != null)
        {
            this._zoomControl._fitButton.get_events().addHandler("buttonclick", handler);
        }

        if (this._shapeInfoButton != null)
        {
            this._shapeInfoButton.get_events().addHandler("buttonclick", handler);
        }

        if (this._closeButton != null)
        {
            this._closeButton.get_events().addHandler("buttonclick", handler);
        }
    },

    showOpenInVisioButton: function (show)
    {ULSMyw:;ULSRwO:;
        if (this._openInVisioButton != null)
        {
            this._openInVisioButton.get_element().style.display = show ? "block" : "none";
        }
    },

    _initializeLayout: function()
    {ULSMyw:;ULSRwO:;
        var element = this.get_element();

        var officeButtonElement = $get(this._makeChildID("OfficeButton"), element);
        if (officeButtonElement != null)
        {
            this._officeButton = new VisioWebAccess.Button(officeButtonElement);
            this._officeButton._state = VisioWebAccess.Button.custom | VisioWebAccess.Button.noaction;
            this._officeButton._cssClassNormal = "VwaOfficeButtonNormal";
            this._officeButton._cssClassHover = "VwaOfficeButtonHover";
            this._officeButton._cssClassSelected = "VwaOfficeButtonSelected";
            this._officeButton._cssClassSelectedHover = "VwaOfficeButtonSelected";
            this._officeButton._cssClassPressed = "VwaOfficeButtonSelected";
            this._officeButton._cssClassDisabled = "VwaOfficeButtonNormal";
            this._officeButton.initialize();
            officeButtonElement.tabIndex = -1;
        }

        var refreshButtonElement = $get(this._makeChildID("RefreshButton"), element);
        if (refreshButtonElement != null)
        {
            if (VisioWebAccess.ScriptUtility.isIEBackCompat())
                Sys.UI.DomElement.addCssClass(refreshButtonElement, "VwaToolbarButton_BackCompat");

            this._refreshButton = new VisioWebAccess.Button(refreshButtonElement);
            this._refreshButton.initialize();
        }

        var openInVisioButtonElement = $get(this._makeChildID("OpenInVisioButton"), element);
        if (openInVisioButtonElement != null)
        {
            if (VisioWebAccess.ScriptUtility.isIEBackCompat())
                Sys.UI.DomElement.addCssClass(openInVisioButtonElement, "VwaToolbarButton_BackCompat");

            this._openInVisioButton = new VisioWebAccess.Button(openInVisioButtonElement);
            this._openInVisioButton.initialize();
        }

        var pageControlElement = $get(this._makeChildID("PageControl"), element);
        if (pageControlElement != null)
        {
            this._pageControl = new VisioWebAccess.PageControl(pageControlElement);
            this._pageControl.initialize();
        }

        var zoomControlElement = $get(this._makeChildID("ZoomControl"), element);
        if (zoomControlElement != null)
        {
            this._zoomControl = new VisioWebAccess.ZoomControl(zoomControlElement);
            this._zoomControl.initialize();
        }

        var shapeInfoButtonElement = $get(this._makeChildID("ShapeInfoButton"), element);
        if (shapeInfoButtonElement != null)
        {
            if (VisioWebAccess.ScriptUtility.isIEBackCompat())
                Sys.UI.DomElement.addCssClass(shapeInfoButtonElement, "VwaToolbarButton_BackCompat");

            this._shapeInfoButton = new VisioWebAccess.Button(shapeInfoButtonElement);
            this._shapeInfoButton.initialize();
        }

        var closeButtonElement = $get(this._makeChildID("VwaCloseButton"), element);
        if (closeButtonElement != null)
        {
            if (VisioWebAccess.ScriptUtility.isIEBackCompat())
                Sys.UI.DomElement.addCssClass(closeButtonElement, "VwaTitleBarButton_BackCompat");

            this._closeButton = new VisioWebAccess.Button(closeButtonElement);
            this._closeButton.initialize();
        }
    },

    _initializeHandlers: function()
    {
    },

    _makeChildID: function(ID)
    {ULSMyw:;ULSRwO:;
        return String.format("{0}_{1}", this.get_element().id, ID);
    }
}
    
VisioWebAccess.Toolbar.registerClass('VisioWebAccess.Toolbar', Sys.UI.Control);
 
//!-----------------------------------------------------------------------
//! Copyright (C) Microsoft Corporation. All rights reserved.
//!-----------------------------------------------------------------------
//! ZoomControl.js
//! Microsoft Office Visio Web Access Zoom Control.

Type.registerNamespace("VisioWebAccess");

VisioWebAccess.ZoomControl = function(element)
{ULSMyw:;ULSRwO:;
    VisioWebAccess.ZoomControl.initializeBase(this, [element]);

    this._minimum = VisioWebAccess.Constants.zoomMinimum;
    this._maximum = VisioWebAccess.Constants.zoomMaximum;
    this._step = VisioWebAccess.Constants.zoomDelta;
    this._value = -1;
    this._direction = null;
    this._fullUI = true;

    this._minusButton = null;
    this._plusButton = null;
    this._fitButton = null;
    this._sliderElement = null;
    this._handleElement = null;
    this._handleButton = null;
    this._valueElement = null;

    this._minusClickDelegate = null;
    this._plusClickDelegate = null;
    this._mouseMoveDelegate = null;
    this._sliderClickDelegate = null;
    this._valueKeyDownDelegate = null;
    this._valueEnterDelegate = null;
    this._valueLeaveDelegate = null;

    this._sliderBounds = null;
    this._handleBounds = null;
    this._isDragging = false;
}

VisioWebAccess.ZoomControl.prototype =
{
    initialize: function()
    {ULSMyw:;ULSRwO:;
        Sys.Debug.trace("VisioWebAccess.ZoomControl.initialize");

        VisioWebAccess.ZoomControl.callBaseMethod(this, "initialize");

        this._initializeLayout();
        this._initializeHandlers();
    },

    dispose: function()
    {ULSMyw:;ULSRwO:;
        Sys.Debug.trace("VisioWebAccess.ZoomControl.dispose");

        if (this._minusButton) this._minusButton.dispose();
        this._minusButton.dispose();
        if (this._plusButton) this._plusButton.dispose();
        this._plusButton = null;
        if (this._fitButton) this._fitButton.dispose();
        this._fitButton = null;
        if (this._handleButton) this._handleButton.dispose();
        this._handleButton = null;

        if (this._sliderElement) $clearHandlers(this._sliderElement);
        this._sliderElement = null;
        if (this._handleElement) $clearHandlers(this._handleElement);
        this._handleElement = null;
        if (this._valueElement) $clearHandlers(this._valueElement);
        this._valueElement = null;

        var element = this.get_element();
        if (element != null) { $clearHandlers(element); }

        this._minusClickDelegate = null;
        this._plusClickDelegate = null;
        this._mouseMoveDelegate = null;
        this._sliderClickDelegate = null;
        this._valueKeyDownDelegate = null;
        this._valueEnterDelegate = null;
        this._valueLeaveDelegate = null;

        VisioWebAccess.ZoomControl.callBaseMethod(this, "dispose");
    },

    getValue: function()
    {ULSMyw:;ULSRwO:;
        Sys.Debug.assert((this._value >= this._minimum && this._value <= this._maximum) || (this._value == -1));
        return this._value;
    },

    setValue: function(value, raiseEvent)
    {ULSMyw:;ULSRwO:;
        var e = Function._validateParams(arguments, [
            { name: "value", mayBeNull: false, type: Number, expectedInteger: true },
            { name: "raiseEvent", mayBeNull: false, type: Boolean }
        ]);
        if (e) throw e;

        value = Math.round(value);
        if (value != -1)
        {
            value = Math.max(value, this._minimum);
            value = Math.min(value, this._maximum);
        }

        if (value == this._value) return;

        if (raiseEvent)
        {
            var eventArgs = { "zoom": value };
            VisioWebAccess.ScriptUtility.raiseEvent(this, "zoom", eventArgs);

            value = Math.round(eventArgs.zoom);
            if (value != -1)
            {
                value = Math.max(value, this._minimum);
                value = Math.min(value, this._maximum);
            }

            if (value == this._value) return;
        }

        this._value = value;
        this._moveHandleToValue(this._value);
        this._setValueText(this._value);
    },

    _initializeLayout: function()
    {ULSMyw:;ULSRwO:;
        var element = this.get_element();

        // workaround for IE7 bug O14#550012. set the composite control width before adding child elements.
        var ie7workaround = Sys.Browser.agent == Sys.Browser.InternetExplorer && Sys.Browser.version == 7;
        if (ie7workaround)
        {
            var width = 113; // width+border of all buttons
            if (this._fullUI)
                width += 60; // VwaZoomSlider width
            element.style.width = String.format("{0}px", width);
        }

        var minusElement = $get(this._makeChildID("ZoomOutButton"), element);
        this._minusButton = this._createZoomButton(minusElement);

        var plusElement = $get(this._makeChildID("ZoomInButton"), element);
        this._plusButton = this._createZoomButton(plusElement);

        var fitElement = $get(this._makeChildID("ZoomFitButton"), element);
        if (VisioWebAccess.ScriptUtility.isIEBackCompat())
            Sys.UI.DomElement.addCssClass(fitElement, "VwaZoomFitButton_BackCompat");
        this._fitButton = new VisioWebAccess.Button(fitElement);
        this._fitButton.initialize();

        this._valueElement = $get(this._makeChildID("ZoomValue"), element);

        if (this._fullUI)
        {
            this._sliderElement = $get(this._makeChildID("ZoomSlider"), element);
            this._sliderElement.style.display = "block";
            this._sliderBounds = Sys.UI.DomElement.getBounds(this._sliderElement);

            this._handleElement = $get(this._makeChildID("ZoomHandle"), element);
            this._handleButton = this._createHandleButton(this._handleElement);
            this._handleBounds = Sys.UI.DomElement.getBounds(this._handleElement);
        }

        if (!ie7workaround)
        {
            var width = this._computeWidth();
            element.style.width = String.format("{0}px", width);
        }
    },

    _initializeHandlers: function()
    {ULSMyw:;ULSRwO:;
        if (this._minusClickDelegate == null)
        {
            this._minusClickDelegate = Function.createDelegate(this, this._minusClickHandler);
        }
        if (this._plusClickDelegate == null)
        {
            this._plusClickDelegate = Function.createDelegate(this, this._plusClickHandler);
        }
        this._minusButton.get_events().addHandler("buttonclick", this._minusClickDelegate);
        this._plusButton.get_events().addHandler("buttonclick", this._plusClickDelegate);

        if (this._sliderElement && this._handleElement)
        {
            if (this._sliderClickDelegate == null)
            {
                this._sliderClickDelegate = Function.createDelegate(this, this._sliderClickHandler);
            }
            $addHandler(this._sliderElement, "click", this._sliderClickDelegate);

            if (this._mouseDownDelegate == null)
            {
                this._mouseDownDelegate = Function.createDelegate(this, this._mouseDownHandler);
            }
            if (this._mouseUpDelegate == null)
            {
                this._mouseUpDelegate = Function.createDelegate(this, this._mouseUpHandler);
            }
            if (this._mouseMoveDelegate == null)
            {
                this._mouseMoveDelegate = Function.createDelegate(this, this._mouseMoveHandler);
            }
            $addHandler(this._handleElement, "mousedown", this._mouseDownDelegate);
            $addHandler(this._handleElement, "mouseup", this._mouseUpDelegate);
            $addHandler(this._handleElement, "mousemove", this._mouseMoveDelegate);
        }

        if (this._valueKeyDownDelegate == null)
        {
            this._valueKeyDownDelegate = Function.createDelegate(this, this._valueKeyDownHandler);
        }
        if (this._valueEnterDelegate == null)
        {
            this._valueEnterDelegate = Function.createDelegate(this, this._valueEnterHandler);
        }
        if (this._valueLeaveDelegate == null)
        {
            this._valueLeaveDelegate = Function.createDelegate(this, this._valueLeaveHandler);
        }
        $addHandler(this._valueElement, "keydown", this._valueKeyDownDelegate);
        $addHandler(this._valueElement, "focus", this._valueEnterDelegate);
        $addHandler(this._valueElement, "blur", this._valueLeaveDelegate);
        $addHandler(this._valueElement, "mouseover", this._valueEnterDelegate);
        $addHandler(this._valueElement, "mouseout", this._valueLeaveDelegate);
    },

    _makeChildID: function(ID)
    {ULSMyw:;ULSRwO:;
        return String.format("{0}_{1}", this.get_element().id, ID);
    },

    _createZoomButton: function(element)
    {ULSMyw:;ULSRwO:;
        var button = new VisioWebAccess.Button(element);
        button._state = VisioWebAccess.Button.custom;
        button._cssClassNormal = "VwaZoomButtonNormal";
        button._cssClassHover = "VwaZoomButtonHover";
        button._cssClassSelected = "VwaZoomButtonPressed";
        button._cssClassSelectedHover = "VwaZoomButtonPressed";
        button._cssClassPressed = "VwaZoomButtonPressed";
        button._cssClassDisabled = "VwaZoomButtonDisabled";
        button.initialize();
        return button;
    },

    _createHandleButton: function(element)
    {ULSMyw:;ULSRwO:;
        var button = new VisioWebAccess.Button(element);
        button._state = VisioWebAccess.Button.custom | VisioWebAccess.Button.noaction;
        button._cssClassNormal = "VwaZoomHandleNormal";
        button._cssClassHover = "VwaZoomHandleHover";
        button._cssClassSelected = "VwaZoomHandlePressed";
        button._cssClassSelectedHover = "VwaZoomHandlePressed";
        button._cssClassPressed = "VwaZoomHandlePressed";
        button._cssClassDisabled = "VwaZoomHandleDisabled";
        button.initialize();
        element.tabIndex = -1;
        element.style.cursor = "";
        return button;
    },

    _computeWidth: function()
    {ULSMyw:;ULSRwO:;
        var width = 14; // margins and borders (see css)

        var minusBounds = Sys.UI.DomElement.getBounds(this._minusButton.get_element());
        width += minusBounds.width;

        var plusBounds = Sys.UI.DomElement.getBounds(this._plusButton.get_element());
        width += plusBounds.width;

        var fitBounds = Sys.UI.DomElement.getBounds(this._fitButton.get_element());
        width += fitBounds.width;

        var valueBounds = Sys.UI.DomElement.getBounds(this._valueElement);
        width += valueBounds.width;

        if (this._sliderElement && this._handleElement)
        {
            width += this._sliderBounds.width;
        }

        return width;
    },

    _setValueText: function(value, noFormat)
    {ULSMyw:;ULSRwO:;
        if (noFormat == null) noFormat = false;

        var valueText = "";
        if (value != -1)
        {
            valueText = String.format(noFormat ? "{0}" : VisioWebAccess.Res.ZoomValueFormat, value);
        }
        this._valueElement.value = valueText;
    },

    _moveHandleToValue: function(value)
    {ULSMyw:;ULSRwO:;
        if (!this._handleElement)
            return;

        if (value == -1) value = this._minimum;
        var offsetX = this._convertValueToOffsetX(value);
        this._moveHandleToOffsetX(offsetX);
    },

    _moveHandleToOffsetX: function(offsetX)
    {ULSMyw:;ULSRwO:;
        if (!this._handleElement)
            return;

        if (this._direction == "rtl")
        {
            this._handleElement.style.marginLeft = 0;
            this._handleElement.style.marginRight = String.format("{0}px", offsetX);
        }
        else
        {
            this._handleElement.style.marginLeft = String.format("{0}px", offsetX);
            this._handleElement.style.marginRight = 0;
        }
    },

    _convertOffsetXToValue: function(offsetX)
    {ULSMyw:;ULSRwO:;
        var minHandleX = 0;
        var maxHandleX = this._sliderBounds.width - this._handleBounds.width;

        var ratio = (this._maximum - this._minimum) / (maxHandleX - minHandleX);
        var value = Math.round(this._minimum + (offsetX - minHandleX) * ratio);
        return value;
    },

    _convertValueToOffsetX: function(value)
    {ULSMyw:;ULSRwO:;
        var minHandleX = 0;
        var maxHandleX = this._sliderBounds.width - this._handleBounds.width;

        var ratio = (maxHandleX - minHandleX) / (this._maximum - this._minimum);
        var offsetX = Math.round(minHandleX + (value - this._minimum) * ratio);
        return offsetX;
    },

    _convertMouseXToOffsetX: function(mouseX)
    {ULSMyw:;ULSRwO:;
        var scrollLeft = VisioWebAccess.ScriptUtility.getWindowScrollLeft();
        var sliderPosition = Sys.UI.DomElement.getBounds(this._sliderElement);

        var baseX = (this._direction == "rtl") ?
            (sliderPosition.x + this._sliderBounds.width - this._handleBounds.width / 2) :
            (sliderPosition.x + this._handleBounds.width / 2);

        var offsetX = (mouseX + scrollLeft - baseX) * ((this._direction == "rtl") ? -1 : 1);
        return offsetX;
    },

    _minusClickHandler: function()
    {ULSMyw:;ULSRwO:;
        this.setValue(this._value - this._step, true);
    },

    _plusClickHandler: function()
    {ULSMyw:;ULSRwO:;
        this.setValue(this._value + this._step, true);
    },

    _sliderClickHandler: function(eventElement)
    {ULSMyw:;ULSRwO:;
        eventElement.preventDefault();
        eventElement.stopPropagation();

        var mouseX = eventElement.clientX;
        var offsetX = this._convertMouseXToOffsetX(mouseX);
        var value = this._convertOffsetXToValue(offsetX);

        this.setValue(value, true);
    },

    _mouseDownHandler: function(eventElement)
    {ULSMyw:;ULSRwO:;
        if (eventElement.button != Sys.UI.MouseButton.leftButton) return;

        eventElement.preventDefault();
        eventElement.stopPropagation();

        this._isDragging = true;

        VisioWebAccess.ScriptUtility.setCapture(this._handleElement, "mouseup", this._mouseUpDelegate);
        VisioWebAccess.ScriptUtility.setCapture(this._handleElement, "mousemove", this._mouseMoveDelegate);

        VisioWebAccess.ScriptUtility.setCursor(this._handleElement, VisioWebAccess.Constants.handGripCursorUrl);
    },

    _mouseUpHandler: function(eventElement)
    {ULSMyw:;ULSRwO:;
        if (!this._isDragging) return;

        eventElement.preventDefault();
        eventElement.stopPropagation();

        this._isDragging = false;

        VisioWebAccess.ScriptUtility.releaseCapture(this._handleElement, "mouseup", this._mouseUpDelegate);
        VisioWebAccess.ScriptUtility.releaseCapture(this._handleElement, "mousemove", this._mouseMoveDelegate);

        VisioWebAccess.ScriptUtility.setCursor(this._handleElement, VisioWebAccess.Constants.handCursorUrl);
    },

    _mouseMoveHandler: function(eventElement)
    {ULSMyw:;ULSRwO:;
        if (!this._isDragging) return;

        eventElement.preventDefault();
        eventElement.stopPropagation();

        var mouseX = eventElement.clientX;
        var offsetX = this._convertMouseXToOffsetX(mouseX);
        var value = this._convertOffsetXToValue(offsetX);

        this.setValue(value, true);
    },

    _valueKeyDownHandler: function(eventElement)
    {ULSMyw:;ULSRwO:;
        if (eventElement.keyCode != 13) return;

        eventElement.preventDefault();
        eventElement.stopPropagation();

        var value = parseInt(this._valueElement.value);
        if (!isNaN(value) && value != this._value)
        {
            this.setValue(value, true);
        }

        this._setValueText(this._value, true);
    },

    _valueEnterHandler: function(eventElement)
    {ULSMyw:;ULSRwO:;
        eventElement.preventDefault();
        eventElement.stopPropagation();

        Sys.UI.DomElement.removeCssClass(this._valueElement, "VwaZoomValueNormal");
        Sys.UI.DomElement.addCssClass(this._valueElement, "VwaZoomValueSelected");

        if (document.activeElement != this._valueElement)
            return;

        this._setValueText(this._value, true);
        this._valueElement.select();
    },

    _valueLeaveHandler: function(eventElement)
    {ULSMyw:;ULSRwO:;
        eventElement.preventDefault();
        eventElement.stopPropagation();

        if (document.activeElement == this._valueElement)
            return;

        Sys.UI.DomElement.removeCssClass(this._valueElement, "VwaZoomValueSelected");
        Sys.UI.DomElement.addCssClass(this._valueElement, "VwaZoomValueNormal");

        this._setValueText(this._value);
    }
}
    
VisioWebAccess.ZoomControl.registerClass("VisioWebAccess.ZoomControl", Sys.UI.Control);
 
Type.registerNamespace("VisioWebAccess");

//
// VisioWebAccess.OverlayManager
//

VisioWebAccess.OverlayManager = function(container)
{ULSMyw:;ULSRwO:;
    this._container = container;
}

VisioWebAccess.OverlayManager.prototype = 
{
    addOverlay : function(id, bounds, content)
    {ULSMyw:;ULSRwO:;
        throw Error.notImplemented();
    },
    
    removeOverlay : function(id)
    {ULSMyw:;ULSRwO:;
        throw Error.notImplemented();
    },
    
    _createContent : function(type, content)
    {ULSMyw:;ULSRwO:;
        throw Error.notImplemented();        
    }
}

VisioWebAccess.OverlayManager.registerClass("VisioWebAccess.OverlayManager");

//
// VisioWebAccess.RasterOverlayManager
//

VisioWebAccess.RasterOverlayManager = function(element)
{ULSMyw:;ULSRwO:;
    var e = Function._validateParams(arguments, [
        {name: "element", mayBeNull: false, domElement: true}
    ]);
    if (e) throw e;

    VisioWebAccess.RasterOverlayManager.initializeBase(this, [element]);
    
    this._renderingArea = null;
}

VisioWebAccess.RasterOverlayManager.prototype = 
{
    addOverlay : function(id, bounds, content)
    {ULSMyw:;ULSRwO:;
        var overlayElement = document.createElement("div");
        
        overlayElement.id = id;
        overlayElement.className = "VwaOverlay";        
        overlayElement.style.left = String.format("{0}px", bounds.x);
        overlayElement.style.top = String.format("{0}px", bounds.y);
        overlayElement.style.width = String.format("{0}px", bounds.width);
        overlayElement.style.height = String.format("{0}px", bounds.height);
        
        if (content != null && content.length > 0)
        {
            overlayElement.innerHTML = content;
        }
        
        var _boundsAttribute = document.createAttribute("_bounds");
        _boundsAttribute.value = Sys.Serialization.JavaScriptSerializer.serialize(bounds);
        overlayElement.attributes.setNamedItem(_boundsAttribute);
        
        if (this._renderingArea != null)
        {
            this._renderingArea._zoomOverlay(overlayElement, null);
        }
        
        this._container.insertBefore(overlayElement, null);
                
        return overlayElement;
    },
    
    removeOverlay : function(id)
    {ULSMyw:;ULSRwO:;        
        var overlayElement = null;
        
        var child = document.getElementById(id);        
        if (child != null && 
            child.tagName == "DIV" && 
            child.parentNode == this._container)
        {
            overlayElement = this._container.removeChild(child);
        }
        
        return overlayElement;
    },
    
    _createContent : function(type, content)
    {ULSMyw:;ULSRwO:;
        switch (type)
        {
        case Vwa.OverlayType.text:
            content = String.format('<span>{0}</span>', content);
            break;
        case Vwa.OverlayType.image:
            content = String.format('<img src="{0}" />', content);
            break;
        }
        
        return content;
    }
}

VisioWebAccess.RasterOverlayManager.registerClass("VisioWebAccess.RasterOverlayManager", VisioWebAccess.OverlayManager);

//
// VisioWebAccess.VectorOverlayManager
//

VisioWebAccess.VectorOverlayManager = function(canvas)
{ULSMyw:;ULSRwO:;
    var e = Function._validateParams(arguments, [
        {name: "canvas", mayBeNull: false}
    ]);
    if (e) throw e;

    VisioWebAccess.VectorOverlayManager.initializeBase(this, [canvas]);
}

VisioWebAccess.VectorOverlayManager.prototype = 
{
    addOverlay : function(id, bounds, content)
    {ULSMyw:;ULSRwO:;
        var plugin = this._container.getHost();
        
        var xamlFragment = String.format('<Canvas Name="{0}" />', id);
        var overlayCanvas = plugin.content.createFromXaml(xamlFragment);
        
        overlayCanvas.setValue("Canvas.Left", bounds.x);
        overlayCanvas.setValue("Canvas.Top", bounds.y);
        overlayCanvas.Width = bounds.width;
        overlayCanvas.Height = bounds.height;
        
        if (content != null && content.length > 0)
        {
            overlayCanvas.children.add(plugin.content.createFromXaml(content));
        }
        
        this._container.children.add(overlayCanvas);
        
        return overlayCanvas;
    },
    
    removeOverlay : function(id)
    {ULSMyw:;ULSRwO:;        
        var overlayCanvas = null;
        
        var child = this._container.findName(id);
        if (child != null && child.toString() == "Canvas")
        {
            if (this._container.children.remove(child))
            {
                overlayCanvas = child;
            }
        }        
        
        return overlayCanvas;
    },
    
    _createContent : function(type, content)
    {ULSMyw:;ULSRwO:;
        switch (type)
        {
        case Vwa.OverlayType.text:
            content = String.format('<TextBlock>{0}</TextBlock>', content);
            break;
        case Vwa.OverlayType.image:
            content = String.format('<Image Source="{0}" />', content);
            break;
        }
        
        return content;
    }
}

VisioWebAccess.VectorOverlayManager.registerClass("VisioWebAccess.VectorOverlayManager", VisioWebAccess.OverlayManager);

//
// VisioWebAccess.HighlightManager
//

VisioWebAccess.HighlightManager = function(overlayManager)
{ULSMyw:;ULSRwO:;
    this._space1D = 3;
    this._space2D = 1;
    
    this._overlayManager = overlayManager;
}

VisioWebAccess.HighlightManager.prototype = 
{
    addHighlight : function(id, layout, width, color)
    {ULSMyw:;ULSRwO:;
        var overlayIds = null;
        
        if (id != null && id.length > 0 && layout != null)
        {
            if (layout.type == "1D")
            {
                if (layout.points != null)
                {
                    var overlayId = String.format("{0}Hlt1D", id);
                    var bgnOverlayId = String.format("{0}Bgn", overlayId);
                    var endOverlayId = String.format("{0}End", overlayId);
                    overlayIds = [bgnOverlayId, endOverlayId];
                    
                    this._addHighlight1D(overlayIds, layout.points, width, color);
                }
            }
            else if (layout.type == "2D")
            {
                if (layout.bounds != null)
                {
                    var overlayId = String.format("{0}Hlt2D", id);
                    var lOverlayId = String.format("{0}Lft", overlayId);
                    var tOverlayId = String.format("{0}Top", overlayId);
                    var rOverlayId = String.format("{0}Rgt", overlayId);
                    var bOverlayId = String.format("{0}Btm", overlayId);
                    overlayIds = [overlayId, lOverlayId, tOverlayId, rOverlayId, bOverlayId];
                    
                    this._addHighlight2D(overlayIds, layout.bounds, width, color);
                }
            }
        }
        
        return overlayIds;
    },
    
    removeHighlight : function(id, type)
    {ULSMyw:;ULSRwO:;
        if (id != null && id.length > 0 && type != null)
        {
            if (type == "1D")
            {
                var overlayId = String.format("{0}Hlt1D", id);
                var bgnOverlayId = String.format("{0}Bgn", overlayId);
                var endOverlayId = String.format("{0}End", overlayId);
                
                this._overlayManager.removeOverlay(bgnOverlayId);
                this._overlayManager.removeOverlay(endOverlayId);
            }
            else if (type == "2D")
            {
                var overlayId = String.format("{0}Hlt2D", id);
                var lOverlayId = String.format("{0}Lft", overlayId);
                var tOverlayId = String.format("{0}Top", overlayId);
                var rOverlayId = String.format("{0}Rgt", overlayId);
                var bOverlayId = String.format("{0}Btm", overlayId);
                
                this._overlayManager.removeOverlay(overlayId);
                this._overlayManager.removeOverlay(lOverlayId);
                this._overlayManager.removeOverlay(tOverlayId);
                this._overlayManager.removeOverlay(rOverlayId);
                this._overlayManager.removeOverlay(bOverlayId);                
            }
        }    
    },
    
    _addHighlight1D : function(overlayIds, points, width, color)
    {ULSMyw:;ULSRwO:;
        throw Error.notImplemented();
    },

    _addHighlight2D : function(overlayIds, bounds, width, color)
    {ULSMyw:;ULSRwO:;
        throw Error.notImplemented();
    }
}

VisioWebAccess.HighlightManager.registerClass("VisioWebAccess.HighlightManager");

//
// VisioWebAccess.RasterHighlightManager
//

VisioWebAccess.RasterHighlightManager = function(overlayManager)
{ULSMyw:;ULSRwO:;
    var e = Function._validateParams(arguments, [
        {name: "overlayManager", mayBeNull: false, type: VisioWebAccess.RasterOverlayManager}
    ]);
    if (e) throw e;

    VisioWebAccess.RasterHighlightManager.initializeBase(this, [overlayManager]);
}


VisioWebAccess.RasterHighlightManager.prototype = 
{
    _addHighlight1D : function(overlayIds, points, width, color)
    {ULSMyw:;ULSRwO:;
        Sys.Debug.assert(overlayIds != null && overlayIds.length == 2);
        
        var bounds, selection;        
        var borderFormat = "{0}px solid {1}";
        
        bounds = {
            "x": points.beginX - this._space1D, 
            "y": points.beginY - this._space1D, 
            "width" : 2 * this._space1D, 
            "height": 2 * this._space1D
        };        
        selection = this._overlayManager.addOverlay(overlayIds[0], bounds, null);
        if (selection != null)
        {
            selection.style.border = String.format(borderFormat, width, color);
        }
        
        bounds = {
            "x": points.endX - this._space1D, 
            "y": points.endY - this._space1D, 
            "width" : 2 * this._space1D, 
            "height": 2 * this._space1D
        };
        selection = this._overlayManager.addOverlay(overlayIds[1], bounds, null);
        if (selection != null)
        {
            selection.style.border = String.format(borderFormat, width, color);
        }
    },

    _addHighlight2D : function(overlayIds, bounds, width, color)
    {ULSMyw:;ULSRwO:;
        Sys.Debug.assert(overlayIds != null && overlayIds.length == 5);

        var overlayBounds, selection;        

        overlayBounds = {
            "x": bounds.x - this._space2D, 
            "y": bounds.y - this._space2D, 
            "width" : width, 
            "height": bounds.height + 2 * this._space2D
        };
        selection = this._overlayManager.addOverlay(overlayIds[1], overlayBounds, null);
        if (selection != null)
        {
            selection.style.backgroundColor = color;
        }
        
        overlayBounds = {
            "x": bounds.x - this._space2D, 
            "y": bounds.y - this._space2D, 
            "width" : bounds.width + 2 * this._space2D, 
            "height": width
        };
        selection = this._overlayManager.addOverlay(overlayIds[2], overlayBounds, null);
        if (selection != null)
        {
            selection.style.backgroundColor = color;
        }

        overlayBounds = {
            "x": bounds.x + bounds.width + this._space2D - width, 
            "y": bounds.y - this._space2D, 
            "width" : width, 
            "height": bounds.height + 2 * this._space2D
        };
        selection = this._overlayManager.addOverlay(overlayIds[3], overlayBounds, null);
        if (selection != null)
        {
            selection.style.backgroundColor = color;
        }
        
        overlayBounds = {
            "x": bounds.x - this._space2D,
            "y": bounds.y + bounds.height + this._space2D - width, 
            "width" : bounds.width + 2 * this._space2D, 
            "height": width
        };
        selection = this._overlayManager.addOverlay(overlayIds[4], overlayBounds, null);
        if (selection != null)
        {
            selection.style.backgroundColor = color;
        }
    }
}

VisioWebAccess.RasterHighlightManager.registerClass("VisioWebAccess.RasterHighlightManager", VisioWebAccess.HighlightManager);

//
// VisioWebAccess.VectorHighlightManager
//

VisioWebAccess.VectorHighlightManager = function(overlayManager)
{ULSMyw:;ULSRwO:;
    var e = Function._validateParams(arguments, [
        {name: "overlayManager", mayBeNull: false, type: VisioWebAccess.VectorOverlayManager}
    ]);
    if (e) throw e;
    
    VisioWebAccess.VectorHighlightManager.initializeBase(this, [overlayManager]);
}

VisioWebAccess.VectorHighlightManager.prototype = 
{
    _addHighlight1D : function(overlayIds, points, width, color)
    {ULSMyw:;ULSRwO:;
        Sys.Debug.assert(overlayIds != null && overlayIds.length == 2);
        
        var bounds, rectangleId, content, selection;
        var contentFormat = '<Rectangle Name="{0}" Width="{1}" Height="{2}" Stroke="{3}" StrokeThickness="{4}" />';
        var rectangleIdFormat = "{0}Rect";
        
        bounds = {
            "x": points.beginX - this._space1D, 
            "y": points.beginY - this._space1D, 
            "width" : 2 * this._space1D, 
            "height": 2 * this._space1D
        };
        rectangleId = String.format(rectangleIdFormat, overlayIds[0]);
        content = String.format(contentFormat, rectangleId, bounds.width, bounds.height, color, width);
        selection = this._overlayManager.addOverlay(overlayIds[0], bounds, content);
        
        bounds = {
            "x": points.endX - this._space1D, 
            "y": points.endY - this._space1D, 
            "width" : 2 * this._space1D, 
            "height": 2 * this._space1D
        };
        rectangleId = String.format(rectangleIdFormat, overlayIds[1]);
        content = String.format(contentFormat, rectangleId, bounds.width, bounds.height, color, width);
        selection = this._overlayManager.addOverlay(overlayIds[1], bounds, content);
    },

    _addHighlight2D : function(overlayIds, bounds, width, color)
    {ULSMyw:;ULSRwO:;
        Sys.Debug.assert(overlayIds != null && overlayIds.length == 5);
        
        var bounds = {
            "x": bounds.x - this._space2D, 
            "y": bounds.y - this._space2D, 
            "width" : bounds.width + 2 * this._space2D, 
            "height": bounds.height + 2 * this._space2D
        };        
        var rectangleId = String.format("{0}Rect", overlayIds[0]);
        var content = String.format('<Rectangle Name="{0}" Width="{1}" Height="{2}" Stroke="{3}" StrokeThickness="{4}" />', 
            rectangleId, bounds.width, bounds.height, color, width);
        var selection = this._overlayManager.addOverlay(overlayIds[0], bounds, content);
     }
}

VisioWebAccess.VectorHighlightManager.registerClass("VisioWebAccess.VectorHighlightManager", VisioWebAccess.HighlightManager);

//
// VisioWebAccess.SelectionManager
//

VisioWebAccess.SelectionManager = function(id, highlightManager)
{ULSMyw:;ULSRwO:;
    var e = Function._validateParams(arguments, [
        {name: "id", mayBeNull: false, type: String}, 
        {name: "highlightManager", mayBeNull: false, type: VisioWebAccess.HighlightManager}
    ]);
    if (e) throw e;

    this._id = id;
    this._highlightManager = highlightManager;
    this._overlayIds = null;    

    this._width = 2;
    this._color = "#3399ff";    
}

VisioWebAccess.SelectionManager.prototype = 
{
    clear : function()
    {ULSMyw:;ULSRwO:;
        if (this._overlayIds != null)
        {
            var overlayId = null;
            var count = this._overlayIds.length;
            
            for (var i = 0; i < count; i++)
            {
                overlayId = this._overlayIds[i];
                this._highlightManager._overlayManager.removeOverlay(overlayId);
            }
            
            this._overlayIds = null;
        }    
    },
    
    select : function(layout)
    {ULSMyw:;ULSRwO:;
        this.clear();
        
        var identifier = String.format("{0}Sel", this._id);
        this._overlayIds = this._highlightManager.addHighlight(identifier, layout, this._width, this._color);
    }
}

VisioWebAccess.SelectionManager.registerClass("VisioWebAccess.SelectionManager");
 
Type.registerNamespace("VisioWebAccess");

VisioWebAccess.ScriptUtility = function()
{
}

VisioWebAccess.ScriptUtility.isIEBackCompat = function()
{ULSMyw:;ULSRwO:;
    return ((Sys.Browser.agent == Sys.Browser.InternetExplorer) && (document.compatMode == "BackCompat"));
}

VisioWebAccess.ScriptUtility.getChildrenByTagName = function(element, tagName)
{ULSMyw:;ULSRwO:;
    var children = new Array();
    var child = null;
    
    for (var i = 0; i < element.childNodes.length; i++)
    {
        child = element.childNodes[i];
        if (child.tagName == tagName)
        {
            children.push(child);
        }
    }
    
    return children;
}

VisioWebAccess.ScriptUtility.getWindowScrollLeft = function()
{ULSMyw:;ULSRwO:;
    var scrollLeft = 0;
    
    if (Sys.Browser.agent == Sys.Browser.InternetExplorer)
    {
        var element = null;
        if (document.compatMode == "BackCompat")
        {
            element = document.body;
            scrollLeft = element.scrollLeft; 
        }
        else
        {
            element = document.documentElement;
            scrollLeft = element.scrollLeft; 
        }        
    }
    else if (window.pageXOffset != null)
    {
        scrollLeft = window.pageXOffset;
    }
    
    return scrollLeft;
}

VisioWebAccess.ScriptUtility.getWindowScrollTop = function()
{ULSMyw:;ULSRwO:;
    var scrollTop = 0;
    
    if (Sys.Browser.agent == Sys.Browser.InternetExplorer)
    {
        if (document.compatMode == "BackCompat")
        {
            scrollTop = document.body.scrollTop; 
        }
        else
        {
            scrollTop = document.documentElement.scrollTop; 
        }
    }
    else if (window.pageYOffset != null)
    {
        scrollTop = window.pageYOffset;
    }
    
    return scrollTop;
}

VisioWebAccess.ScriptUtility.centerInParent = function(element)
{ULSMyw:;ULSRwO:;
    var elementBounds = Sys.UI.DomElement.getBounds(element);
    var parentBounds = Sys.UI.DomElement.getBounds(element.parentNode);

    var locationX = Math.round((parentBounds.width - elementBounds.width) / 2);
    var locationY = Math.round((parentBounds.height - elementBounds.height) / 2);
    
    Sys.UI.DomElement.setLocation(element, locationX, locationY); 
}

VisioWebAccess.ScriptUtility.raiseEvent = function(source, eventName, eventArgs, handleErrors)
{ULSMyw:;ULSRwO:;
    Sys.Debug.trace(String.format("VisioWebAccess.ScriptUtility.raiseEvent: source={0}, name={1}, args={2}", 
        Object.getType(source).getName(), eventName, eventArgs));
    
    var handler = source.get_events().getHandler(eventName);
    if (handler != null)
    {
        if (!eventArgs) 
        {
            eventArgs = Sys.EventArgs.Empty;
        }

        if (handleErrors)
        {
            try
            {
                handler(source, eventArgs);
            }
            catch (e)
            {
                var errorText = String.format("{0}: \n{1}", eventName, (e.description ? e.description : e));
                Sys.Debug.trace(errorText);
                window.status = errorText;
            }
        }
        else 
        {
            handler(source, eventArgs);
        }
    }
}

VisioWebAccess.ScriptUtility.createXmlDocument = function()
{ULSMyw:;ULSRwO:;
    var progIDs = [ "MSXML2.DOMDocument.6.0", "MSXML2.DOMDocument.3.0" ]
        
    for (var i = 0; i < progIDs.length; i++) 
    {
        try 
        {
            var xmlDocument = new ActiveXObject(progIDs[i]);
            return xmlDocument;
        }
        catch (e) 
        {
        }
    }

    return null;
}

VisioWebAccess.ScriptUtility.createXmlDocumentFromString = function(xmlString)
{ULSMyw:;ULSRwO:;
    var xmlDocument = null;

    if (Sys.Browser.agent == Sys.Browser.InternetExplorer)
    {
        xmlDocument = this.createXmlDocument();            
        if (xmlDocument != null)
        {
            xmlDocument.async = false;            
            if (!xmlDocument.loadXML(xmlString)) 
            {
                xmlDocument = null;
            }
        }
    }
    else
    {
        var xmlDomParser = new DOMParser();             
        xmlDocument = xmlDomParser.parseFromString(xmlString, "text/xml");                          
    }        
    
    return xmlDocument;
}

VisioWebAccess.ScriptUtility.selectNodes = function(contextNode, xpathExpression)
{ULSMyw:;ULSRwO:;
    if (Sys.Browser.agent == Sys.Browser.InternetExplorer)    
    {
        return contextNode.selectNodes(xpathExpression);
    }
    else
    {
        var iterator = contextNode.ownerDocument.evaluate(
            xpathExpression, contextNode, null, XPathResult.ORDERED_NODE_ITERATOR_TYPE, null);

        var nodeArray = [];
        var node = iterator.iterateNext();
        
        while (node != null) 
        {
            nodeArray.push(node);
            node = iterator.iterateNext();
        }
        
        return nodeArray;
    }    
}

VisioWebAccess.ScriptUtility.selectSingleNode = function(contextNode, xpathExpression)
{ULSMyw:;ULSRwO:;
    if (Sys.Browser.agent == Sys.Browser.InternetExplorer)
    {
        return contextNode.selectSingleNode(xpathExpression);
    }
    else
    {
        var xpathResult = contextNode.ownerDocument.evaluate(
            xpathExpression, contextNode, null, XPathResult.FIRST_ORDERED_NODE_TYPE, null);
            
        return xpathResult.singleNodeValue;
    }    
}   

VisioWebAccess.ScriptUtility.setCapture = function(element, type, listener)
{ULSMyw:;ULSRwO:;
    if (Sys.Browser.agent == Sys.Browser.InternetExplorer)
    {
        element.setCapture();
    }
    else
    {
        window.removeEventListener(type, listener, true); 
        window.addEventListener(type, listener, true); 
    }
}

VisioWebAccess.ScriptUtility.releaseCapture = function(element, type, listener)
{ULSMyw:;ULSRwO:;
    if (Sys.Browser.agent == Sys.Browser.InternetExplorer)
    {
        element.releaseCapture();
    }
    else
    {
        window.removeEventListener(type, listener, true); 
    }
}

VisioWebAccess.ScriptUtility.canZoom = function(element)
{ULSMyw:;ULSRwO:;
    var properties = "transform msTransform MozTransform WebkitTransform".split(" ");
    for (var i in properties)
    {
        if (element.style[properties[i]] !== undefined)
        {
            return true;
        }
    }

    if (Sys.Browser.agent == Sys.Browser.InternetExplorer)
    {
        return true;
    }

    return false;
}

VisioWebAccess.ScriptUtility.zoom = function(element, value)
{ULSMyw:;ULSRwO:;
    var properties = "transform msTransform MozTransform WebkitTransform".split(" ");
    for (var i in properties)
    {
        if (element.style[properties[i]] !== undefined)
        {
            element.style[properties[i]] = String.format("scale({0},{0})", value);
            return;
        }
    }

    if (Sys.Browser.agent == Sys.Browser.InternetExplorer)
    {
        element.style.zoom = String.format("{0}", value);
    }
}

VisioWebAccess.ScriptUtility.setInnerText = function(element, text)
{ULSMyw:;ULSRwO:;
    if (Sys.Browser.agent == Sys.Browser.InternetExplorer)
    {
        element.innerText = text;
    }
    else
    {
        element.textContent = text;
    }
}

VisioWebAccess.ScriptUtility.getInnerText = function(element)
{ULSMyw:;ULSRwO:;
    if (Sys.Browser.agent == Sys.Browser.InternetExplorer)
    {
        return element.innerText;
    }
    else
    {
        return element.textContent;
    }
}

VisioWebAccess.ScriptUtility.setCursor = function(element, url)
{ULSMyw:;ULSRwO:;
    element.style.cursor = String.format("url('{0}'), default", url);
}

VisioWebAccess.ScriptUtility.setActive = function(element)
{ULSMyw:;ULSRwO:;
    if (element.setActive != null)
    {
        element.setActive();
    }
    else if (element.focus != null)
    {
        element.focus();
    }
    else
    {
        Sys.Debug.trace("VisioWebAccess.ScriptUtility.setActive failed.");
    }
}

VisioWebAccess.ScriptUtility.addResizeHandler = function(element, handler)
{ULSMyw:;ULSRwO:;
    if (Sys.Browser.agent == Sys.Browser.InternetExplorer)
    {
        $addHandler(element, "resize", handler);
    }
    else
    {
        $addHandler(window, "resize", handler);
    }    
}

VisioWebAccess.ScriptUtility.removeResizeHandler = function(element, handler)
{ULSMyw:;ULSRwO:;
    if (Sys.Browser.agent == Sys.Browser.InternetExplorer)
    {
        $removeHandler(element, "resize", handler);
    }
    else
    {
        $removeHandler(window, "resize", handler);
    }    
}

VisioWebAccess.ScriptUtility.createErrorInfo = function(message, detail, fault)
{ULSMyw:;ULSRwO:;
    var errorInfo = { "message": message, "detail": detail, "fault": fault };
    return errorInfo;
}

VisioWebAccess.ScriptUtility.loadErrorInfo = function(document)
{ULSMyw:;ULSRwO:;
    if (!document || !document.documentElement)
        return null;

    var message = document.documentElement.getAttribute("message");
    var detail = document.documentElement.getAttribute("detail");
    var fault = parseInt(document.documentElement.getAttribute("fault"));
    if(isNaN(fault))
        fault = -1;

    if (!message || message.length == 0)
        return null;

    return VisioWebAccess.ScriptUtility.createErrorInfo(message, detail, fault);
}

VisioWebAccess.ScriptUtility.parseErrorInfo = function(text)
{ULSMyw:;ULSRwO:;
    if (!text || text.length <= 0)
        return null;

    var document = VisioWebAccess.ScriptUtility.createXmlDocumentFromString(text);
    if (!document)
        return null;

    return VisioWebAccess.ScriptUtility.loadErrorInfo(document);
}

VisioWebAccess.ScriptUtility.isProtocolAllowed = function(url)
{ULSMyw:;ULSRwO:;
    if (!url)
        return false;

    var normUrl = url.trimStart().toLowerCase();
    if (normUrl.length == 0)
        return false;

    var AllowedProtocols = new Array(
        "vdw://",
        "http://",
        "https://",
        "file://",
        "file:\\\\",
        "ftp://",
        "mailto:",
        "news:",
        "nntp:",
        "rtsp://",
        "tel:"
        );
    var count = AllowedProtocols.length;
    
    for (var i = 0; i < count; i++)
    {
        if (normUrl.startsWith(AllowedProtocols[i]))
            return true;
    }

    return false;
}

VisioWebAccess.ScriptUtility.registerClass("VisioWebAccess.ScriptUtility");
 
///////////////////////////////////////////////////////////////////////////////
//
//  Silverlight.js   			version 2.0.30523.6
//
//  This file is provided by Microsoft as a helper file for websites that
//  incorporate Silverlight Objects. This file is provided under the Microsoft
//  Public License available at 
//  http://code.msdn.microsoft.com/silverlightjs/Project/License.aspx.  
//  You may not use or distribute this file or the code in this file except as 
//  expressly permitted under that license.
// 
//  Copyright (c) Microsoft Corporation. All rights reserved.
//
///////////////////////////////////////////////////////////////////////////////

if (!window.Silverlight)
{
    window.Silverlight = { };
}

//////////////////////////////////////////////////////////////////
//
// _silverlightCount:
//
// Counter of globalized event handlers
//
//////////////////////////////////////////////////////////////////
Silverlight._silverlightCount = 0;

//////////////////////////////////////////////////////////////////
//
// fwlinkRoot:
//
// Prefix for fwlink URL's
//
//////////////////////////////////////////////////////////////////
Silverlight.fwlinkRoot='https://go2.microsoft.com/fwlink/?LinkID=';

//////////////////////////////////////////////////////////////////
//  
// onGetSilverlight:
//
// Called by Silverlight.GetSilverlight to notify the page that a user
// has requested the Silverlight installer
//
//////////////////////////////////////////////////////////////////
Silverlight.onGetSilverlight = null;

//////////////////////////////////////////////////////////////////
//
// onSilverlightInstalled:
//
// Called by Silverlight.WaitForInstallCompletion when the page detects
// that Silverlight has been installed. The event handler is not called
// in upgrade scenarios.
//
//////////////////////////////////////////////////////////////////
Silverlight.onSilverlightInstalled = function () {ULSMyw:;ULSRwO:;window.location.reload(false);};

//////////////////////////////////////////////////////////////////
//
// isInstalled:
//
// Checks to see if the correct version is installed
//
//////////////////////////////////////////////////////////////////
Silverlight.isInstalled = function(version)
{ULSMyw:;ULSRwO:;
    var isVersionSupported=false;
    var container = null;
    
    try 
    {
        var control = null;
        
        try
        {
            control = new ActiveXObject('AgControl.AgControl');
            if ( version == null )
            {
                isVersionSupported = true;
            }
            else if ( control.IsVersionSupported(version) )
            {
                isVersionSupported = true;
            }
            control = null;
        }
        catch (e)
        {
            var plugin = navigator.plugins["Silverlight Plug-In"] ;
            if ( plugin )
            {
                if ( version === null )
                {
                    isVersionSupported = true;
                }
                else
                {
                    var actualVer = plugin.description;
                    if ( actualVer === "1.0.30226.2")
                        actualVer = "2.0.30226.2";
                    var actualVerArray =actualVer.split(".");
                    while ( actualVerArray.length > 3)
                    {
                        actualVerArray.pop();
                    }
                    while ( actualVerArray.length < 4)
                    {
                        actualVerArray.push(0);
                    }
                    var reqVerArray = version.split(".");
                    while ( reqVerArray.length > 4)
                    {
                        reqVerArray.pop();
                    }
                    
                    var requiredVersionPart ;
                    var actualVersionPart
                    var index = 0;
                    
                    
                    do
                    {
                        requiredVersionPart = parseInt(reqVerArray[index]);
                        actualVersionPart = parseInt(actualVerArray[index]);
                        index++;
                    }
                    while (index < reqVerArray.length && requiredVersionPart === actualVersionPart);
                    
                    if ( requiredVersionPart <= actualVersionPart && !isNaN(requiredVersionPart) )
                    {
                        isVersionSupported = true;
                    }
                }
            }
        }
    }
    catch (e) 
    {
        isVersionSupported = false;
    }
    if (container) 
    {
        document.body.removeChild(container);
    }
    
    return isVersionSupported;
}
//////////////////////////////////////////////////////////////////
//
// WaitForInstallCompletion:
//
// Occasionally checks for Silverlight installation status. If it
// detects that Silverlight has been installed then it calls
// Silverlight.onSilverlightInstalled();. This is only supported
// if Silverlight was not previously installed on this computer.
//
//////////////////////////////////////////////////////////////////
Silverlight.WaitForInstallCompletion = function()
{ULSMyw:;ULSRwO:;
    if ( ! Silverlight.isBrowserRestartRequired && Silverlight.onSilverlightInstalled )
    {
        try
        {
            navigator.plugins.refresh();
        }
        catch(e)
        {
        }
        if ( Silverlight.isInstalled(null) )
        {
            Silverlight.onSilverlightInstalled();
        }
        else
        {
              setTimeout(Silverlight.WaitForInstallCompletion, 3000);
        }    
    }
}
//////////////////////////////////////////////////////////////////
//
// __startup:
//
// Performs startup tasks
//////////////////////////////////////////////////////////////////
Silverlight.__startup = function()
{ULSMyw:;ULSRwO:;
    Silverlight.isBrowserRestartRequired = Silverlight.isInstalled(null);
    if ( !Silverlight.isBrowserRestartRequired)
    {
        Silverlight.WaitForInstallCompletion();
    }
    if (window.removeEventListener) { 
       window.removeEventListener('load', Silverlight.__startup , false);
    }
    else { 
        window.detachEvent('onload', Silverlight.__startup );
    }
}

if (window.addEventListener) 
{
    window.addEventListener('load', Silverlight.__startup , false);
}
else 
{
    window.attachEvent('onload', Silverlight.__startup );
}

///////////////////////////////////////////////////////////////////////////////
// createObject:
//
// Inserts a Silverlight <object> tag or installation experience into the HTML
// DOM based on the current installed state of Silverlight. 
//
/////////////////////////////////////////////////////////////////////////////////

Silverlight.createObject = function(source, parentElement, id, properties, events, initParams, userContext)
{ULSMyw:;ULSRwO:;
    var slPluginHelper = new Object();
    var slProperties = properties;
    var slEvents = events;
    
    slPluginHelper.version = slProperties.version;
    slProperties.source = source;    
    slPluginHelper.alt = slProperties.alt;
    
    //rename properties to their tag property names. For bacwards compatibility
    //with Silverlight.js version 1.0
    if ( initParams )
        slProperties.initParams = initParams;
    if ( slProperties.isWindowless && !slProperties.windowless)
        slProperties.windowless = slProperties.isWindowless;
    if ( slProperties.framerate && !slProperties.maxFramerate)
        slProperties.maxFramerate = slProperties.framerate;
    if ( id && !slProperties.id)
        slProperties.id = id;
    
    // remove elements which are not to be added to the instantiation tag
    delete slProperties.ignoreBrowserVer;
    delete slProperties.inplaceInstallPrompt;
    delete slProperties.version;
    delete slProperties.isWindowless;
    delete slProperties.framerate;
    delete slProperties.data;
    delete slProperties.src;
    delete slProperties.alt;


    // detect that the correct version of Silverlight is installed, else display install

    if (Silverlight.isInstalled(slPluginHelper.version))
    {
        //move unknown events to the slProperties array
        for (var name in slEvents)
        {
            if ( slEvents[name])
            {
                if ( name == "onLoad" && typeof slEvents[name] == "function" && slEvents[name].length != 1 )
                {
                    var onLoadHandler = slEvents[name];
                    slEvents[name]=function (sender){ULSMyw:;ULSRwO:; return onLoadHandler(document.getElementById(id), userContext, sender)};
                }
                var handlerName = Silverlight.__getHandlerName(slEvents[name]);
                if ( handlerName != null )
                {
                    slProperties[name] = handlerName;
                    slEvents[name] = null;
                }
                else
                {
                    throw "typeof events."+name+" must be 'function' or 'string'";
                }
            }
        }
        slPluginHTML = Silverlight.buildHTML(slProperties);
    }
    //The control could not be instantiated. Show the installation prompt
    else 
    {
        slPluginHTML = Silverlight.buildPromptHTML(slPluginHelper);
    }

    // insert or return the HTML
    if(parentElement)
    {
        parentElement.innerHTML = slPluginHTML;
    }
    else
    {
        return slPluginHTML;
    }

}

///////////////////////////////////////////////////////////////////////////////
//
//  buildHTML:
//
//  create HTML that instantiates the control
//
///////////////////////////////////////////////////////////////////////////////
Silverlight.buildHTML = function( slProperties)
{ULSMyw:;ULSRwO:;
    var htmlBuilder = [];

    htmlBuilder.push('<object type=\"application/x-silverlight\" data="data:application/x-silverlight,"');
    if ( slProperties.id != null )
    {
        htmlBuilder.push(' id="' + slProperties.id + '"');
    }
    if ( slProperties.width != null )
    {
        htmlBuilder.push(' width="' + slProperties.width+ '"');
    }
    if ( slProperties.height != null )
    {
        htmlBuilder.push(' height="' + slProperties.height + '"');
    }
    htmlBuilder.push(' >');
    
    delete slProperties.id;
    delete slProperties.width;
    delete slProperties.height;
    
    for (var name in slProperties)
    {
        if (slProperties[name])
        {
            htmlBuilder.push('<param name="'+Silverlight.HtmlAttributeEncode(name)+'" value="'+Silverlight.HtmlAttributeEncode(slProperties[name])+'" />');
        }
    }
    htmlBuilder.push('<\/object>');
    return htmlBuilder.join('');
}



//////////////////////////////////////////////////////////////////
//
// createObjectEx:
//
// takes a single parameter of all createObject 
// parameters enclosed in {}
//
//////////////////////////////////////////////////////////////////

Silverlight.createObjectEx = function(params)
{ULSMyw:;ULSRwO:;
    var parameters = params;
    var html = Silverlight.createObject(parameters.source, parameters.parentElement, parameters.id, parameters.properties, parameters.events, parameters.initParams, parameters.context);
    if (parameters.parentElement == null)
    {
        return html;
    }
}

///////////////////////////////////////////////////////////////////////////////////////////////
//
// buildPromptHTML
//
// Builds the HTML to prompt the user to download and install Silverlight
//
///////////////////////////////////////////////////////////////////////////////////////////////
Silverlight.buildPromptHTML = function(slPluginHelper)
{ULSMyw:;ULSRwO:;
    var slPluginHTML = "";
    var urlRoot = Silverlight.fwlinkRoot;
    var shortVer = slPluginHelper.version ;
    if ( slPluginHelper.alt )
    {
        slPluginHTML = slPluginHelper.alt;
    }
    else
    {
        if (! shortVer )
        {
            shortVer="";
        }
        slPluginHTML = "<a href='javascript:Silverlight.getSilverlight(\"{1}\");' style='text-decoration: none;'><img src='{2}' alt='Get Microsoft Silverlight' style='border-style: none'/></a>";
        slPluginHTML = slPluginHTML.replace('{1}', shortVer );
        slPluginHTML = slPluginHTML.replace('{2}', urlRoot + '161376');
    }
    
    return slPluginHTML;
}

///////////////////////////////////////////////////////////////////////////////////////////////
//
// getSilverlight:
//
// Navigates the browser to the appropriate Silverlight installer
//
///////////////////////////////////////////////////////////////////////////////////////////////
Silverlight.getSilverlight = function(version)
{ULSMyw:;ULSRwO:;
    if (Silverlight.onGetSilverlight )
    {
        Silverlight.onGetSilverlight();
    }
    
    var shortVer = "";
    var reqVerArray = String(version).split(".");
    if (reqVerArray.length > 1)
    {
        var majorNum = parseInt(reqVerArray[0] );
        if ( isNaN(majorNum) || majorNum < 2 )
        {
            shortVer = "1.0";
        }
        else
        {
            shortVer = reqVerArray[0]+'.'+reqVerArray[1];
        }
    }
    
    var verArg = "";
    
    if (shortVer.match(/^\d+\056\d+$/) )
    {
        verArg = "&v="+shortVer;
    }
    
    Silverlight.followFWLink("114576" + verArg);
}


///////////////////////////////////////////////////////////////////////////////////////////////
//
// followFWLink:
//
// Navigates to a url based on fwlinkid
//
///////////////////////////////////////////////////////////////////////////////////////////////
Silverlight.followFWLink = function(linkid)
{ULSMyw:;ULSRwO:;
    top.location=Silverlight.fwlinkRoot+String(linkid);
}

///////////////////////////////////////////////////////////////////////////////////////////////
//
// HtmlAttributeEncode:
//
// Encodes special characters in input strings as charcodes
//
///////////////////////////////////////////////////////////////////////////////////////////////
Silverlight.HtmlAttributeEncode = function( strInput )
{ULSMyw:;ULSRwO:;
      var c;
      var retVal = '';

    if(strInput == null)
      {
          return null;
    }
      
      for(var cnt = 0; cnt < strInput.length; cnt++)
      {
            c = strInput.charCodeAt(cnt);

            if (( ( c > 96 ) && ( c < 123 ) ) ||
                  ( ( c > 64 ) && ( c < 91 ) ) ||
                  ( ( c > 43 ) && ( c < 58 ) && (c!=47)) ||
                  ( c == 95 ))
            {
                  retVal = retVal + String.fromCharCode(c);
            }
            else
            {
                  retVal = retVal + '&#' + c + ';';
            }
      }
      
      return retVal;
}
///////////////////////////////////////////////////////////////////////////////
//
//  default_error_handler:
//
//  Default error handling function 
//
///////////////////////////////////////////////////////////////////////////////

Silverlight.default_error_handler = function (sender, args)
{ULSMyw:;ULSRwO:;
    var iErrorCode;
    var errorType = args.ErrorType;

    iErrorCode = args.ErrorCode;

    var errMsg = "\nSilverlight error message     \n" ;

    errMsg += "ErrorCode: "+ iErrorCode + "\n";


    errMsg += "ErrorType: " + errorType + "       \n";
    errMsg += "Message: " + args.ErrorMessage + "     \n";

    if (errorType == "ParserError")
    {
        errMsg += "XamlFile: " + args.xamlFile + "     \n";
        errMsg += "Line: " + args.lineNumber + "     \n";
        errMsg += "Position: " + args.charPosition + "     \n";
    }
    else if (errorType == "RuntimeError")
    {
        if (args.lineNumber != 0)
        {
            errMsg += "Line: " + args.lineNumber + "     \n";
            errMsg += "Position: " +  args.charPosition + "     \n";
        }
        errMsg += "MethodName: " + args.methodName + "     \n";
    }
    alert (errMsg);
}

///////////////////////////////////////////////////////////////////////////////////////////////
//
// __cleanup:
//
// Releases event handler resources when the page is unloaded
//
///////////////////////////////////////////////////////////////////////////////////////////////
Silverlight.__cleanup = function ()
{ULSMyw:;ULSRwO:;
    for (var i = Silverlight._silverlightCount - 1; i >= 0; i--) {
        window['__slEvent' + i] = null;
    }
    Silverlight._silverlightCount = 0;
    if (window.removeEventListener) { 
       window.removeEventListener('unload', Silverlight.__cleanup , false);
    }
    else { 
        window.detachEvent('onunload', Silverlight.__cleanup );
    }
}

///////////////////////////////////////////////////////////////////////////////////////////////
//
// __getHandlerName:
//
// Generates named event handlers for delegates.
//
///////////////////////////////////////////////////////////////////////////////////////////////
Silverlight.__getHandlerName = function (handler)
{ULSMyw:;ULSRwO:;
    var handlerName = "";
    if ( typeof handler == "string")
    {
        handlerName = handler;
    }
    else if ( typeof handler == "function" )
    {
        if (Silverlight._silverlightCount == 0)
        {
            if (window.addEventListener) 
            {
                window.addEventListener('onunload', Silverlight.__cleanup , false);
            }
            else 
            {
                window.attachEvent('onunload', Silverlight.__cleanup );
            }
        }
        var count = Silverlight._silverlightCount++;
        handlerName = "__slEvent"+count;
        
        window[handlerName]=handler;
    }
    else
    {
        handlerName = null;
    }
    return handlerName;
} 
//!-----------------------------------------------------------------------
//! Copyright (C) Microsoft Corporation. All rights reserved.
//!-----------------------------------------------------------------------
//! VwaApi.js
//! Microsoft Office Visio Web Access API.

Type.registerNamespace("Vwa");

//! Vwa.VwaControl -------------------------------------------------------

Vwa.VwaControl = function(id)
{ULSMyw:;ULSRwO:;
    var e = Function._validateParams(arguments, [
        {name: "id", mayBeNull: false, type: String}
    ]);
    if (e) throw e;

    var element = $get(id, null);    
    if (element == null)
    {
        throw (Error.argument("id", String.format(VisioWebAccess.Res.ErrInvalidControlId, id)));
    }
    
    var webPartID = element.getAttribute("WebPartID");
    if (webPartID != null)
    {
        var divs = element.getElementsByTagName("DIV");
        element = (divs.length > 1) ? divs[1] : null;
    }

    this._control = null;
    if (element != null &&
        element.id != null &&
        element.id.length > 0)
    {
        this._control = $find(element.id, null);
    }
    if (this._control == null)
    {
        throw (Error.argument("id", String.format(VisioWebAccess.Res.ErrInvalidControlId, id)));
    }
    
    this._activePage = null;
}

Vwa.VwaControl.prototype = 
{
    getVersion : function()
    {ULSMyw:;ULSRwO:;
        return "1.0.0.0";
    },

    getDisplayMode : function()
    {ULSMyw:;ULSRwO:;
        Sys.Debug.assert(this._control != null);
        Sys.Debug.assert(this._control._renderingArea != null);
        
        var type = Object.getType(this._control._renderingArea);
        var typeName = type.getName();
        
        if (typeName == "VisioWebAccess.RasterRenderingArea")
        {
            return Vwa.DisplayMode.raster;
        }
        else if (typeName == "VisioWebAccess.VectorRenderingArea")
        {
            return Vwa.DisplayMode.silverlight;
        }
        else
        {
            throw (Error.invalidOperation(null));
        }
    },
    
    getDiagramUrl : function()
    {ULSMyw:;ULSRwO:;
        Sys.Debug.assert(this._control != null);
        
        return this._control.get_diagramPath();
    },        
    
    getAllPageIds : function()
    {ULSMyw:;ULSRwO:;
        Sys.Debug.assert(this._control != null);
        Sys.Debug.assert(this._control._renderingArea != null);
        
        var pageIds = new Array();
        var pages = this._control._renderingArea._diagram.getPages();
        var i = 0;
        
        for (i = 0; i < pages.length; i++)
        {
            pageIds.push(pages[i].name);
        }
        
        return pageIds;
    },
    
    getActivePage : function()
    {ULSMyw:;ULSRwO:;
        Sys.Debug.assert(this._control != null);
        Sys.Debug.assert(this._control._renderingArea != null);
        Sys.Debug.assert(this._control._renderingArea._diagram != null);

        var page = this._control._renderingArea._diagram.getCurrentPage();
        if (page != null)
        {
            if (this._activePage == null || 
                this._activePage.getId() != page.name) 
            {
                this._activePage = new Vwa.Page(this._control, page.name);
            }
        }
        else
        {
            this._activePage = null;
        }
        
        return this._activePage;
    },
    
    setActivePage : function(pageId)
    {ULSMyw:;ULSRwO:;
        Sys.Debug.assert(this._control != null);
        Sys.Debug.assert(this._control._renderingArea != null);
    
        var e = Function._validateParams(arguments, [
            {name: "pageId", mayBeNull: false, type: String}
        ]);
        if (e) throw e;
    
        if (this._control._renderingArea.isUpdating())
        {
            return false;
        }
        
        var pageIds = this.getAllPageIds();
        if (!Array.contains(pageIds, pageId))
        {
            throw (Error.argument("pageId", String.format(VisioWebAccess.Res.ErrInvalidPageId, pageId)));
        }
        
        this._control._renderingArea.update(pageId);
        
        return true;
    },
    
    openDiagram : function(diagramUrl, pageIndex)
    {ULSMyw:;ULSRwO:;
        Sys.Debug.assert(this._control != null);
        Sys.Debug.assert(this._control._renderingArea != null);
    
        var e = Function._validateParams(arguments, [
            {name: "diagramUrl", mayBeNull: false, type: String},
            {name: "pageIndex", optional: true, mayBeNull: true, type: Number, expectedInteger: true}
        ]);
        if (e) throw e;
        
        if (this._control._renderingArea.isUpdating())
        {
            throw (Error.invalidOperation(null))
        }

        this._control._renderingArea._diagram = new VisioWebAccess.Diagram();

        var uri = encodeURI(diagramUrl);
        this._control.set_diagramPath(uri);
        this._control._renderingArea.set_diagramPath(uri);

        this._control._renderingArea._requestedPageIndex = pageIndex;

        this._control._renderingArea.update();
    },
    
    refreshDiagram : function()
    {ULSMyw:;ULSRwO:;
        Sys.Debug.assert(this._control != null);
        Sys.Debug.assert(this._control._renderingArea != null);

        if (this._control._renderingArea.isUpdating())
        {
            throw (Error.invalidOperation(null))
        }    
        
        this._control._renderingArea.update();
    },
    
    addHandler : function(eventName, handler)
    {ULSMyw:;ULSRwO:;
        Sys.Debug.assert(this._control != null);
        Sys.Debug.assert(this._control._renderingArea != null);
    
        var e = Function._validateParams(arguments, [
            {name: "eventName", mayBeNull: false, type: String},
            {name: "handler", mayBeNull: false, type: Function}
        ]);
        if (e) throw e;
        
        eventName = eventName.toLowerCase();
        if (eventName == "diagramcomplete")
        {
            this._control._renderingArea.get_events().addHandler("afterupdate", handler);
        }
        else 
        if (eventName == "diagramerror")
        {
            this._control._renderingArea.get_events().addHandler("updateerror", handler);
        }
        else
        if (eventName == "shapeselectionchanged" || 
            eventName == "shapemouseenter" || 
            eventName == "shapemouseleave")
        {
            this._control._renderingArea.get_events().addHandler(eventName, handler);        
        }        
        else
        {
            throw Error.argument("eventName", String.format(VisioWebAccess.Res.ErrUnknownEventName, eventName));
        }
    },
    
    removeHandler : function(eventName, handler)
    {ULSMyw:;ULSRwO:;
        Sys.Debug.assert(this._control != null);
        Sys.Debug.assert(this._control._renderingArea != null);
    
        var e = Function._validateParams(arguments, [
            {name: "eventName", mayBeNull: false, type: String},
            {name: "handler", mayBeNull: false, type: Function}
        ]);
        if (e) throw e;
        
        eventName = eventName.toLowerCase();
        if (eventName == "diagramcomplete")
        {
            this._control._renderingArea.get_events().removeHandler("afterupdate", handler);
        }
        else
        if (eventName == "diagramerror")
        {
            this._control._renderingArea.get_events().removeHandler("updateerror", handler);
        }
        else
        if (eventName == "shapeselectionchanged" || 
            eventName == "shapemouseenter" || 
            eventName == "shapemouseleave")
        {
            this._control._renderingArea.get_events().removeHandler(eventName, handler);        
        }
        else
        {
            throw Error.argument("eventName", String.format(VisioWebAccess.Res.ErrUnknownEventName, eventName));
        }
    },
    
    clearHandlers : function()
    {ULSMyw:;ULSRwO:;
        Sys.Debug.assert(this._control != null);
        Sys.Debug.assert(this._control._renderingArea != null);
        
        this._control._renderingArea.get_events().clearHandlers();
    },
    
    displayCustomMessage : function(html)
    {ULSMyw:;ULSRwO:;
        Sys.Debug.assert(this._control != null);
        Sys.Debug.assert(this._control._reportPane != null);

        var e = Function._validateParams(arguments, [
            {name: "html", mayBeNull: false, type: String}
        ]);
        if (e) throw e;
        
        this._control._reportPane.renderFullReport(html);
        this._control._reportPane.show();
    },
    
    hideCustomMessage : function()
    {ULSMyw:;ULSRwO:;
        Sys.Debug.assert(this._control != null);
        Sys.Debug.assert(this._control._reportPane != null);
        
        this._control._reportPane.hide();
    }
}

Vwa.VwaControl.registerClass("Vwa.VwaControl");

//! Vwa.Page -------------------------------------------------------------

Vwa.Page = function(control, id)
{ULSMyw:;ULSRwO:;
    var e = Function._validateParams(arguments, [
        {name: "control", mayBeNull: false, type: VisioWebAccess.WebPart},
        {name: "id", mayBeNull: false, type: String}
    ]);
    if (e) throw e;

    this._control = control;
    this._id = id;
    this._shapeCollection = new Vwa.ShapeCollection(this._control); 
}

Vwa.Page.prototype =
{
    getId : function()
    {ULSMyw:;ULSRwO:;
        return this._id;
    },
    
    getSize : function()
    {ULSMyw:;ULSRwO:;
        Sys.Debug.assert(this._control != null);
        Sys.Debug.assert(this._control._renderingArea != null);
        
        return this._control._renderingArea.getPageSize();
    },

    getPosition : function()
    {ULSMyw:;ULSRwO:;
        Sys.Debug.assert(this._control != null);
        Sys.Debug.assert(this._control._renderingArea != null);
        
        var element = this._control._renderingArea.get_element();
        var workspaceLeft = Math.round(element.clientWidth / 2);
        var workspaceTop = Math.round(element.clientHeight / 2);
        var x = element.scrollLeft - workspaceLeft;
        var y = element.scrollTop - workspaceTop;
        
        var position = {"x":x, "y":y};        
        return position;
    },
    
    setPosition : function(x, y)
    {ULSMyw:;ULSRwO:;
        Sys.Debug.assert(this._control != null);
        Sys.Debug.assert(this._control._renderingArea != null);
    
        var e = Function._validateParams(arguments, [
            {name: "x", mayBeNull: false, type: Number, expectedInteger: true},
            {name: "y", mayBeNull: false, type: Number, expectedInteger: true}
        ]);
        if (e) throw e;

        var element = this._control._renderingArea.get_element();
        var workspaceLeft = Math.round(element.clientWidth / 2);
        var workspaceTop = Math.round(element.clientHeight / 2);
        x += workspaceLeft;
        y += workspaceTop;
        
        this._control._renderingArea.pan(x, y);    
    },

    getZoom : function()
    {ULSMyw:;ULSRwO:;
        Sys.Debug.assert(this._control != null);
        Sys.Debug.assert(this._control._renderingArea != null);
        
        return this._control._renderingArea.getZoomValue();
    },
     
    setZoom : function(value)
    {ULSMyw:;ULSRwO:;
        Sys.Debug.assert(this._control != null);
        Sys.Debug.assert(this._control._renderingArea != null);
    
        var e = Function._validateParams(arguments, [
            {name: "value", mayBeNull: false, type: Number, expectedInteger: true}
        ]);
        if (e) throw e;

        if ((value < this._control._renderingArea._zoomMinValue || value > this._control._renderingArea._zoomMaxValue) &&
            value != -1 && value != -2)
        {
            throw (Error.argument("value", null));
        }

        this._control._renderingArea.zoom(value);
    },
        
    getShapes : function()
    {ULSMyw:;ULSRwO:;
        return this._shapeCollection;
    },    
    
    getSelectedShape : function()
    {ULSMyw:;ULSRwO:;
        Sys.Debug.assert(this._control != null);
        Sys.Debug.assert(this._control._renderingArea != null);
        Sys.Debug.assert(this._control._renderingArea._diagram != null);

        var shape = this._control._renderingArea._diagram.getSelectedShape();
        if (shape == null)
        {
            return null;
        }

        return this._shapeCollection.getItemById(shape.name);
    },
    
    setSelectedShape : function(shapeId)
    {ULSMyw:;ULSRwO:;
        Sys.Debug.assert(this._control != null);
        Sys.Debug.assert(this._control._renderingArea != null);
    
        var e = Function._validateParams(arguments, [
            {name: "shapeId", mayBeNull: false, type: String}
        ]);
        if (e) throw e;
    
        var shape = this.getShapes().getItemById(shapeId);
        if (shape == null)
        {
            throw (Error.argument("shapeId", String.format(VisioWebAccess.Res.ErrInvalidShapeId, shapeId)));
        }
        
        this._control._renderingArea.selectShapeById(shapeId);
    },
    
    isShapeInView : function(shapeId)
    {ULSMyw:;ULSRwO:;
        Sys.Debug.assert(this._control != null);
        Sys.Debug.assert(this._control._renderingArea != null);
    
        var e = Function._validateParams(arguments, [
            {name: "shapeId", mayBeNull: false, type: String}
        ]);
        if (e) throw e;
    
        var shape = this.getShapes().getItemById(shapeId);
        if (shape == null)
        {
            throw (Error.argument("shapeId", String.format(VisioWebAccess.Res.ErrInvalidShapeId, shapeId)));
        }
        
        return this._control._renderingArea.isShapeInView(shapeId);            
    },
    
    centerViewOnShape : function(shapeId)
    {ULSMyw:;ULSRwO:;
        Sys.Debug.assert(this._control != null);
        Sys.Debug.assert(this._control._renderingArea != null);
    
        var e = Function._validateParams(arguments, [
            {name: "shapeId", mayBeNull: false, type: String}
        ]);
        if (e) throw e;
    
        var shape = this.getShapes().getItemById(shapeId);
        if (shape == null)
        {
            throw (Error.argument("shapeId", String.format(VisioWebAccess.Res.ErrInvalidShapeId, shapeId)));
        }
        
        this._control._renderingArea.centerShapeInView(shapeId);    
    }    
}

Vwa.Page.registerClass("Vwa.Page");

//! Vwa.Vwa.ShapeCollection ----------------------------------------------

Vwa.ShapeCollection = function(control)
{ULSMyw:;ULSRwO:;
    var e = Function._validateParams(arguments, [
        {name: "control", mayBeNull: false, type: VisioWebAccess.WebPart}
    ]);
    if (e) throw e;

    this._control = control;
    this._vwaShapeDictonary = {};
}

Vwa.ShapeCollection.prototype = 
{
    getCount : function()
    {ULSMyw:;ULSRwO:;
        Sys.Debug.assert(this._control != null);
        Sys.Debug.assert(this._control._renderingArea != null);
        Sys.Debug.assert(this._control._renderingArea._diagram != null);
    
        return this._control._renderingArea._diagram.getShapeCount();
    },

    getItemAtIndex : function(index)
    {ULSMyw:;ULSRwO:;
        Sys.Debug.assert(this._control != null);
        Sys.Debug.assert(this._control._renderingArea != null);
        Sys.Debug.assert(this._control._renderingArea._diagram != null);
    
        var e = Function._validateParams(arguments, [
            {name: "index", mayBeNull: false, type: Number, expectedInteger: true}
        ]);
        if (e) throw e;

        var shape = this._control._renderingArea._diagram.getShapeAtIndex(index);
        if (shape == null)
        {
            return null;
        }
        
        var vwaShape = this._vwaShapeDictonary[shape.name];
        if (vwaShape == null)
        {
            vwaShape = new Vwa.Shape(this._control, shape);
            this._vwaShapeDictonary[shape.name] = vwaShape;
        }
        
        return vwaShape;
    },
    
    getItemById : function(id)
    {ULSMyw:;ULSRwO:;
        Sys.Debug.assert(this._control != null);
        Sys.Debug.assert(this._control._renderingArea != null);
        Sys.Debug.assert(this._control._renderingArea._diagram != null);
    
        var e = Function._validateParams(arguments, [
            {name: "id", mayBeNull: false, type: String}
        ]);
        if (e) throw e;

        var shape = this._control._renderingArea._diagram.getShapeByName(id);
        if (shape == null)
        {
            return null;
        }
        
        var vwaShape = this._vwaShapeDictonary[id];
        if (vwaShape == null)
        {
            vwaShape = new Vwa.Shape(this._control, shape);
            this._vwaShapeDictonary[shape.name] = vwaShape;
        }
        
        return vwaShape;
    },
    
    getItemByGuid : function(guid)
    {ULSMyw:;ULSRwO:;
        Sys.Debug.assert(this._control != null);
        Sys.Debug.assert(this._control._renderingArea != null);
        Sys.Debug.assert(this._control._renderingArea._diagram != null);
    
        var e = Function._validateParams(arguments, [
            {name: "guid", mayBeNull: false, type: String}
        ]);
        if (e) throw e;

        var shape = this._control._renderingArea._diagram.getShapeByGuid(guid);
        if (shape == null)
        {
            return null;
        }
        
        var vwaShape = this._vwaShapeDictonary[shape.name];
        if (vwaShape == null)
        {
            vwaShape = new Vwa.Shape(this._control, shape);
            this._vwaShapeDictonary[shape.name] = vwaShape;
        }
        
        return vwaShape;
    },    

    getItemByName : function(name)
    {ULSMyw:;ULSRwO:;
        Sys.Debug.assert(this._control != null);
        Sys.Debug.assert(this._control._renderingArea != null);
        Sys.Debug.assert(this._control._renderingArea._diagram != null);
    
        var e = Function._validateParams(arguments, [
            {name: "name", mayBeNull: false, type: String}
        ]);
        if (e) throw e;

        var shape = this._control._renderingArea._diagram.getShapeByDisplayName(name);
        if (shape == null)
        {
            return null;
        }
        
        var vwaShape = this._vwaShapeDictonary[shape.name];
        if (vwaShape == null)
        {
            vwaShape = new Vwa.Shape(this._control, shape);
            this._vwaShapeDictonary[shape.name] = vwaShape;
        }
        
        return vwaShape;
    }    
}

Vwa.ShapeCollection.registerClass("Vwa.ShapeCollection");

//! Vwa.Shape ------------------------------------------------------------

Vwa.Shape = function(control, shapeItem)
{ULSMyw:;ULSRwO:;
    var e = Function._validateParams(arguments, [
        {name: "control", mayBeNull: false, type: VisioWebAccess.WebPart},
        {name: "shapeItem", mayBeNull: false, type: Object}
    ]);
    if (e) throw e;

    this._id = shapeItem.name;
    this._guid = shapeItem.guid;
    this._name = shapeItem.displayName;
    this._control = control;
    this._bounds = null;
    this._highlight = null;
}

Vwa.Shape.prototype =
{
    getId : function()
    {ULSMyw:;ULSRwO:;
        return this._id;
    },
    
    getGuid : function()
    {ULSMyw:;ULSRwO:;
        return this._guid;
    },

    getName : function()
    {ULSMyw:;ULSRwO:;
        return this._name;
    },

    getBounds : function()
    {ULSMyw:;ULSRwO:;
        Sys.Debug.assert(this._control != null);
        Sys.Debug.assert(this._control._renderingArea != null);
    
        if (this._bounds == null)
        {
            this._bounds = this._control._renderingArea.getShapeBounds(this.getId());
        }
        return this._bounds;
    },
    
    getHyperlinks : function()
    {ULSMyw:;ULSRwO:;        
        Sys.Debug.assert(this._control != null);
        Sys.Debug.assert(this._control._renderingArea != null);
        Sys.Debug.assert(this._control._renderingArea._diagram != null);

        return this._control._renderingArea._diagram.getShapeHyperlinks(this.getId())
    },
    
    getShapeData : function()
    {ULSMyw:;ULSRwO:;
        Sys.Debug.assert(this._control != null);
        Sys.Debug.assert(this._control._renderingArea != null);
        Sys.Debug.assert(this._control._renderingArea._diagram != null);
    
        return this._control._renderingArea._diagram.getShapeData(this.getId());
    },
    
    addOverlay : function(id, content, halign, valign, width, height)
    {ULSMyw:;ULSRwO:;
        Sys.Debug.assert(this._control != null);
        Sys.Debug.assert(this._control._renderingArea != null);
    
        var e = Function._validateParams(arguments, [
            {name: "id", mayBeNull: false, type: String},
            {name: "content", mayBeNull: false, type: String},             
            {name: "halign", mayBeNull: false, type: Vwa.HorizontalAlignment},
            {name: "valign", mayBeNull: false, type: Vwa.VerticalAlignment},
            {name: "width", mayBeNull: false, type: Number, expectedInteger: true},
            {name: "height", mayBeNull: false, type: Number, expectedInteger: true}
        ]);
        if (e) throw e;

        var size = {"width":width, "height":height};
        var alignment = {"horizontal":halign, "vertical":valign};
        var shapeBounds = this.getBounds();
        if (null == shapeBounds)
        {
            throw (Error.invalidOperation(null));
        }
                
        var overlayBounds = this._computeOverlayBounds(size, alignment, shapeBounds);        
        var overlayElement = this._control._renderingArea._overlayManager.addOverlay(id, overlayBounds, content);
        
        return overlayElement;
    },
    
    addPredefinedOverlay : function(type, id, content, halign, valign, width, height)
    {ULSMyw:;ULSRwO:;
        Sys.Debug.assert(this._control != null);
        Sys.Debug.assert(this._control._renderingArea != null);
    
        var e = Function._validateParams(arguments, [
            {name: "type", mayBeNull: false, type: Vwa.OverlayType}, 
            {name: "id", mayBeNull: false, type: String},
            {name: "content", mayBeNull: false, type: String}, 
            {name: "halign", optional: true, mayBeNull: false, type: Vwa.HorizontalAlignment},
            {name: "valign", optional: true, mayBeNull: false, type: Vwa.VerticalAlignment},
            {name: "width", optional: true, mayBeNull: false, type: Number, expectedInteger: true},
            {name: "height", optional: true, mayBeNull: false, type: Number, expectedInteger: true}
        ]);
        if (e) throw e;
        
        var defaultOverlayHAlign = Vwa.HorizontalAlignment.center;
        var defaultOverlayVAlign =  Vwa.VerticalAlignment.middle;        
        var defaultOverlayWidth = 100;
        var defaultOverlayHeight = 50;        
        
        if (halign == null) { halign = defaultOverlayHAlign; }        
        if (valign == null) { valign = defaultOverlayVAlign; }
        if (width == null) { width = defaultOverlayWidth; }
        if (height == null) { height = defaultOverlayHeight; }
        
        content = this._control._renderingArea._overlayManager._createContent(type, content);
        
        return this.addOverlay(id, content, halign, valign, width, height);
    },
    
    removeOverlay : function(id)
    {ULSMyw:;ULSRwO:;
        Sys.Debug.assert(this._control != null);
        Sys.Debug.assert(this._control._renderingArea != null);
    
        var e = Function._validateParams(arguments, [
            {name: "id", mayBeNull: false, type: String}
        ]);
        if (e) throw e;
        
        this._control._renderingArea._overlayManager.removeOverlay(id);
    },
    
    addHighlight : function(width, color)
    {ULSMyw:;ULSRwO:;
        Sys.Debug.assert(this._control != null);
        Sys.Debug.assert(this._control._renderingArea != null);
    
        var e = Function._validateParams(arguments, [
            {name: "width", mayBeNull: false, type: Number, expectedInteger: true},
            {name: "color", mayBeNull: false, type: String}            
        ]);
        if (e) throw e;

        var layout = this._control._renderingArea._diagram.getShapeByName(this.getId()).layout;
        if (layout == null)
        {
            throw (Error.invalidOperation(null));
        }
        
        this.removeHighlight();
        
        this._highlight = this._control._renderingArea._highlightManager.addHighlight(
            this.getId(), layout, width, color);
    },
    
    removeHighlight : function()
    {ULSMyw:;ULSRwO:;
        Sys.Debug.assert(this._control != null);
        Sys.Debug.assert(this._control._renderingArea != null);
    
        if (this._highlight != null)
        {
            var overlayId = null;
            var count = this._highlight.length;
            
            for (var i = 0; i < count; i++)
            {
                overlayId = this._highlight[i];
                this._control._renderingArea._overlayManager.removeOverlay(overlayId);
            }
            
            this._highlight = null;
        }        
    }, 
    
    _computeOverlayBounds : function(size, alignment, shapeBounds)
    {ULSMyw:;ULSRwO:;
        var left = null
        var top = null;
        
        switch (alignment.horizontal)
        {
            case Vwa.HorizontalAlignment.left:
                left = shapeBounds.x - size.width;
                break;
            case Vwa.HorizontalAlignment.center:
                left = shapeBounds.x + Math.round((shapeBounds.width - size.width) / 2);
                break;
            case Vwa.HorizontalAlignment.right:
                left = shapeBounds.x + shapeBounds.width;
                break;
            default:
                throw (Error.invalidOperation(null));
        }
        
        switch (alignment.vertical)
        {
            case Vwa.VerticalAlignment.top:
                top = shapeBounds.y - size.height;
                break;
            case Vwa.VerticalAlignment.middle:
                top = shapeBounds.y + Math.round((shapeBounds.height - size.height) / 2);
                break;            
            case Vwa.VerticalAlignment.bottom:
                top = shapeBounds.y + shapeBounds.height;
                break;
            default:
                throw (Error.invalidOperation(null));
        }
        
        return new Sys.UI.Bounds(Math.round(left), 
                                 Math.round(top), 
                                 Math.round(size.width), 
                                 Math.round(size.height));
    }
}

Vwa.Shape.registerClass("Vwa.Shape");

//! Vwa.DisplayMode ------------------------------------------------------

Vwa.DisplayMode = function()
{ULSMyw:;ULSRwO:;
    throw (Error.notImplemented());
}

Vwa.DisplayMode.prototype = 
{
    raster: 0,
    silverlight: 1
}

Vwa.DisplayMode.registerEnum("Vwa.DisplayMode");

//! Vwa.HorizontalAlignment ----------------------------------------------

Vwa.HorizontalAlignment = function()
{ULSMyw:;ULSRwO:;
    throw (Error.notImplemented());
}

Vwa.HorizontalAlignment.prototype = 
{
    left: 0,
    center: 1,
    right: 2
}

Vwa.HorizontalAlignment.registerEnum("Vwa.HorizontalAlignment");

//! Vwa.VerticalAlignment ------------------------------------------------

Vwa.VerticalAlignment = function()
{ULSMyw:;ULSRwO:;
    throw (Error.notImplemented());
}

Vwa.VerticalAlignment.prototype = 
{
    top: 0,
    middle: 1,
    bottom: 2
}

Vwa.VerticalAlignment.registerEnum("Vwa.VerticalAlignment");

//! Vwa.OverlayType ------------------------------------------------------

Vwa.OverlayType = function()
{ULSMyw:;ULSRwO:;
    throw (Error.notImplemented());
}

Vwa.OverlayType.prototype = 
{
    text: 0,
    image: 1
}

Vwa.OverlayType.registerEnum("Vwa.OverlayType");
 
/// <reference name="MicrosoftAjax.js" />
(function (window) {ULSMyw:;ULSRwO:;
    "use strict";

    var stringRegEx = new RegExp('"(\\\\.|[^"\\\\])*"', 'g'),
        trueFalseNullRegEx = new RegExp('\\b(true|false|null)\\b', 'g'),
        numbersRegEx = new RegExp('-?(0|([1-9]\\d*))(\\.\\d+)?([eE][+-]?\\d+)?', 'g'),
        badBracketsRegEx = new RegExp('[^{:,\\[\\s](?=\\s*\\[)'),
        badRemainderRegEx = new RegExp('[^\\s\\[\\]{}:,]'),
        jsonErrorMsg = "Cannot deserialize. The data does not correspond to valid JSON.";

    function addHandler(element, eventName, handler) {ULSMyw:;ULSRwO:;
        if (element.addEventListener) {
            element.addEventListener(eventName, handler, false);
        }
        else if (element.attachEvent) {
            element.attachEvent("on" + eventName, handler);
        }
    }

    function getAjaxSerializer() {ULSMyw:;ULSRwO:;
        if (typeof (Sys) !== "undefined" && typeof (Sys.Serialization) !== "undefined" && typeof (Sys.Serialization.JavaScriptSerializer) !== "undefined") {
            return Sys.Serialization.JavaScriptSerializer;
        }
        return null;
    }

    function deserialize(data, secure, oldDeserialize) {ULSMyw:;ULSRwO:;
        /// <param name="data" type="String" />
        /// <param name="secure" type="Boolean" />
        /// <param name="oldDeserialize" type="Function" />
        var transformed;

        if (!secure) {
            // Just call the old deserialize function
            return oldDeserialize(data);
        }

        if (window.JSON && window.JSON.parse) {
            // Use browser native JSON parsing
            return window.JSON.parse(data);
        } 

        // 1. Transform: Replace strings (use existing regex /"(\\.|[^"\\])*"/g) with "[]".
        transformed = data.replace(stringRegEx, "[]");

        // 2. Transform: Replace reserved keywords (use new regex /\b(true|false|null)\b/g) with "[]".
        transformed = transformed.replace(trueFalseNullRegEx, "[]");

        // 3. Transform: Replace numbers (use new regex /-?(0|([1-9]\d*))(\.\d+)?([eE][+-]?\d+)?/g) with "[]".
        transformed = transformed.replace(numbersRegEx, "[]");

        // 4. Validate: If the regex /[^{:,\[\s](?=\s*\[)/g matches the string resulting from step (3), fail.
        //    (If there is an open square bracket, it must be preceded by an open curly bracket, a colon, a comma,
        //    or an open square bracket.  Basically, anywhere where a normal JSON value would be allowed.)
        if (badBracketsRegEx.test(transformed)) {
            throw jsonErrorMsg;
        }

        // 5. Validate: If the regex /[^\s\[\]{}:,]/g matches the string resulting from step (3), fail.
        // (The only remaining characters should be whitespace, curly or square brackets, colons, and commas.)
        if (badRemainderRegEx.test(transformed)) {
            throw jsonErrorMsg;
        }

        // 6. Eval FTW.
        try {
            eval("(" + data + ")");
        } catch (e) {
            throw jsonErrorMsg;
        }
    }

    function patchDeserializer() {ULSMyw:;ULSRwO:;
        var serializer = getAjaxSerializer(),
            oldDeserialize;

        if (serializer === null || typeof(serializer.deserialize) !== "function") {
            // Serializer not found
            return false;
        }

        if (serializer.__patchVersion >= 1) {
            // Already patched
            return true;
        }

        // Store the old deserialize function
        oldDeserialize = serializer.deserialize;

        // Patch on the new deserialize function
        serializer.deserialize = function (data, secure) {ULSMyw:;ULSRwO:;
            return deserialize(data, secure, oldDeserialize);
        };
        
        serializer.__patchVersion = 1;
        return true;
    }

    if (!patchDeserializer()) {
        addHandler(window, "load", function () {ULSMyw:;ULSRwO:;
            patchDeserializer();
        });
    }
}(window)); 
