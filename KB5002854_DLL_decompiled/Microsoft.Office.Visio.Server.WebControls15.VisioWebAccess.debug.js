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
//!---------------------------------------------------------------------------
//! ServiceProxy.js
//! Microsoft Office Visio Web Access ServiceProxy.

Type.registerNamespace("VisioWebAccess");

//! VisioWebAccess.RequestType -----------------------------------------------

VisioWebAccess.RequestType = function()
{ULSMyw:;ULSRwO:;
    throw (Error.invalidOperation());
}

VisioWebAccess.RequestType.prototype = 
{
    getRasterPage: 0,
    getRasterPageItem: 1,
    saveComments: 2
}

VisioWebAccess.RequestType.registerEnum("VisioWebAccess.RequestType");

//! VisioWebAccess.RequestStatus ---------------------------------------------

VisioWebAccess.RequestStatus = function()
{ULSMyw:;ULSRwO:;
    throw (Error.invalidOperation());
}

VisioWebAccess.RequestStatus.prototype = 
{
    uninit: 0,
    ready: 1,
    active: 2,
    complete: 3,
    failed: 4,
    aborted: 5
}

VisioWebAccess.RequestStatus.registerEnum("VisioWebAccess.RequestStatus");

//! VisioWebAccess.RequestFlags - --------------------------------------------

VisioWebAccess.RequestFlags = function()
{ULSMyw:;ULSRwO:;
    throw (Error.invalidOperation());
}

VisioWebAccess.RequestFlags.prototype = 
{
    none: 0x00,
    image: 0x01,
    shapeinfo: 0x02,
    comments: 0x04,
    all: 0x07
}

VisioWebAccess.RequestFlags.registerEnum("VisioWebAccess.RequestFlags");

//! VisioWebAccess.RasterPageItem --------------------------------------------

VisioWebAccess.RasterPageItem = function()
{ULSMyw:;ULSRwO:;
    throw (Error.invalidOperation());
}

VisioWebAccess.RasterPageItem.image0 = "Image0";
VisioWebAccess.RasterPageItem.image1 = "Image1";
VisioWebAccess.RasterPageItem.image2 = "Image2";
VisioWebAccess.RasterPageItem.image3 = "Image3";
VisioWebAccess.RasterPageItem.shapeInfo = "ShapeInfo";
VisioWebAccess.RasterPageItem.comments = "Comments";

//! VisioWebAccess.DataMode --------------------------------------------------

VisioWebAccess.DataMode = function()
{ULSMyw:;ULSRwO:;
    throw (Error.invalidOperation());
}

VisioWebAccess.DataMode.prototype = 
{
    static: 0,
    dynamic: 1
}

VisioWebAccess.DataMode.registerEnum("VisioWebAccess.DataMode");

//! VisioWebAccess.ServiceProxy ----------------------------------------------

VisioWebAccess.ServiceProxy = function (baseUrl)
{ULSMyw:;ULSRwO:;
    var e = Function._validateParams(arguments, [
        { name: "baseUrl", mayBeNull: false, type: String }
    ]);
    if (e) throw e;

    this._requestStatus = VisioWebAccess.RequestStatus.uninit;

    this._baseUrl = baseUrl;
    this._fileUrl = null;
    this._fileGuid = null;
    this._pageId = null;
    this._requestCount = 0;
    this._requestFlags = VisioWebAccess.RequestFlags.none;
    this._webRequests = null;
    this._images = null;    
    this._operationCompletedCallback = null;
    this._requestCompletedCallback = null;

    this._getPageInfoCompletedDelegate = null;
    this._imageLoadDelegate0 = null;
    this._imageLoadDelegate1 = null;
    this._imageLoadDelegate2 = null;
    this._imageLoadDelegate3 = null;
    this._imageErrorDelegate = null;
    this._imageAbortDelegate = null;
    this._getShapeInfoCompletedDelegate = null;
    this._getCommentsCompletedDelegate = null;
    this._saveCommentsCompletedDelegate = null;
    this._isHighContrast = false;
    this._backgroundColor = "";
    this._foregroundColor = "";
}

VisioWebAccess.ServiceProxy.WebRequestTimeout = 120000;
VisioWebAccess.ServiceProxy.VersionParameter = "V=15";
VisioWebAccess.ServiceProxy.RequestTypeParameterName = "T";
VisioWebAccess.ServiceProxy.FileUrlParameterName = "F";
VisioWebAccess.ServiceProxy.PageIdParameterName = "P";
VisioWebAccess.ServiceProxy.DataModeParameterName = "D";
VisioWebAccess.ServiceProxy.SequenceIdParameterName = "S";
VisioWebAccess.ServiceProxy.PageItemParameterName = "I";
VisioWebAccess.ServiceProxy.CommentsTagParameterName = "C";
VisioWebAccess.ServiceProxy.ETagItemSeparator = "_";
VisioWebAccess.ServiceProxy.DocIdParameterName = "DocId";
VisioWebAccess.ServiceProxy.HighContrastParameterName = "H";

VisioWebAccess.ServiceProxy.prototype =
{
    initialize: function ()
    {ULSMyw:;ULSRwO:;
        Sys.Debug.trace("VisioWebAccess.ServiceProxy.initialize");

        this._requestStatus = VisioWebAccess.RequestStatus.ready;

        if (this._getPageInfoCompletedDelegate == null)
        {
            this._getPageInfoCompletedDelegate = Function.createDelegate(this, this._getPageInfoCompletedHandler);
        }
        if (this._imageLoadDelegate0 == null)
        {
            this._imageLoadDelegate0 = Function.createDelegate(this, this._imageLoadHandler0);
        }
        if (this._imageLoadDelegate1 == null)
        {
            this._imageLoadDelegate1 = Function.createDelegate(this, this._imageLoadHandler1);
        }
        if (this._imageLoadDelegate2 == null)
        {
            this._imageLoadDelegate2 = Function.createDelegate(this, this._imageLoadHandler2);
        }
        if (this._imageLoadDelegate3 == null)
        {
            this._imageLoadDelegate3 = Function.createDelegate(this, this._imageLoadHandler3);
        }
        if (this._imageErrorDelegate == null)
        {
            this._imageErrorDelegate = Function.createDelegate(this, this._imageErrorHandler);
        }
        if (this._imageAbortDelegate == null)
        {
            this._imageAbortDelegate = Function.createDelegate(this, this._imageAbortHandler);
        }
        if (this._getShapeInfoCompletedDelegate == null)
        {
            this._getShapeInfoCompletedDelegate = Function.createDelegate(this, this._getShapeInfoCompletedHandler);
        }
        if (this._getCommentsCompletedDelegate == null)
        {
            this._getCommentsCompletedDelegate = Function.createDelegate(this, this._getCommentsCompletedHandler);
        }
        if (this._saveCommentsCompletedDelegate == null)
        {
            this._saveCommentsCompletedDelegate = Function.createDelegate(this, this._saveCommentsCompletedHandler);
        }
    },

    dispose: function ()
    {ULSMyw:;ULSRwO:;
        Sys.Debug.trace("VisioWebAccess.ServiceProxy.dispose");

        this._reset(VisioWebAccess.RequestStatus.uninit);

        this._getPageInfoCompletedDelegate = null;
        this._imageLoadDelegate0 = null;
        this._imageLoadDelegate1 = null;
        this._imageLoadDelegate2 = null;
        this._imageLoadDelegate3 = null;
        this._imageErrorDelegate = null;
        this._imageAbortDelegate = null;
        this._getShapeInfoCompletedDelegate = null;
        this._getCommentsCompletedDelegate = null;
        this._saveCommentsCompletedDelegate = null;
    },

    _reset: function (status)
    {ULSMyw:;ULSRwO:;
        this._requestStatus = status;
        this._fileUrl = null;
        this._pageId = null;
        this._requestCount = 0;
        this._requestFlags = VisioWebAccess.RequestFlags.none;
        this._operationCompletedCallback = null;
        this._requestCompletedCallback = null;
        this._resetImages();            
        this._resetWebRequests();
        this._isHighContrast = false;
        this._backgroundColor = "";
        this._foregroundColor = "";
    },

    getRasterDiagramAsync: function (fileGuid, fileUrl, pageId, staticContent, forceRefresh, operationCompletedCallback, requestCompletedCallback, isHc, bgColor, fgColor)
    {ULSMyw:;ULSRwO:;
        Sys.Debug.trace("VisioWebAccess.ServiceProxy.getRasterDiagramAsync");

        var e = Function._validateParams(arguments, [
            { name: "fileGuid", mayBeNull: false, type: String },
            { name: "fileUrl", mayBeNull: false, type: String },
            { name: "pageId", mayBeNull: false, type: Number, expectedInteger: true },
            { name: "staticContent", mayBeNull: false, type: Boolean },
            { name: "forceRefresh", mayBeNull: false, type: Boolean },
            { name: "operationCompletedCallback", mayBeNull: false, type: Function },
            { name: "requestCompletedCallback", optional:true, mayBeNull: true, type: Function },
            { name: "isHc", optional:true, mayBeNull: true, type: Boolean },
            { name: "bgColor", optional:true, mayBeNull: true, type: String },
            { name: "fgColor", optional:true, mayBeNull: true, type: String }
        ]);
        if (e) throw e;

        this._reset(VisioWebAccess.RequestStatus.active);

        this._fileUrl = fileUrl;
        this._fileGuid = fileGuid;
        this._pageId = pageId;        
        this._requestCount = 7;
        this._operationCompletedCallback = operationCompletedCallback;
        this._requestCompletedCallback = requestCompletedCallback;
        this._webRequests = new Array();
        this._images = new Array();
        this._isHighContrast = isHc;
        this._backgroundColor = bgColor;
        this._foregroundColor = fgColor;

        this._getRasterPageAsync(staticContent, forceRefresh);
    },

    saveCommentsAsync: function (fileGuid, fileUrl, comments, asyncCallback)
    {ULSMyw:;ULSRwO:;
        Sys.Debug.trace("VisioWebAccess.ServiceProxy.saveCommentsAsync");

        var e = Function._validateParams(arguments, [
            { name: "fileGuid", mayBeNull: false, type: String },
            { name: "fileUrl", mayBeNull: false, type: String },
            { name: "comments", mayBeNull: false, type: String },
            { name: "asyncCallback", mayBeNull: false, type: Function }
        ]);
        if (e) throw e;

        this._reset(VisioWebAccess.RequestStatus.active);

        this._fileUrl = fileUrl;
        this._fileGuid = fileGuid;
        this._operationCompletedCallback = asyncCallback;
        this._webRequests = new Array();

        var url = String.format("{0}?{1}&{2}={3}&{4}={5}&{6}={7}",
            encodeURI(this._baseUrl),
            VisioWebAccess.ServiceProxy.VersionParameter,
            VisioWebAccess.ServiceProxy.RequestTypeParameterName,
            encodeURIComponent(VisioWebAccess.RequestType.saveComments),
            VisioWebAccess.ServiceProxy.FileUrlParameterName,
            encodeURIComponent(fileUrl),
            VisioWebAccess.ServiceProxy.DocIdParameterName,
            encodeURIComponent(this._fileGuid));

        var webRequest = this._createWebRequest(url, "POST", comments, this._saveCommentsCompletedDelegate);
        webRequest.invoke();
    },

    _getRasterPageAsync: function (staticContent, forceRefresh)
    {ULSMyw:;ULSRwO:;
        Sys.Debug.trace("VisioWebAccess.ServiceProxy._getRasterPageAsync");

        var pageIdString = "" + this._pageId;
        var dataMode = staticContent ? VisioWebAccess.DataMode.static.toString() : "";
        var highContrastSettings = this._isHighContrast + "," + this._backgroundColor + "," + this._foregroundColor;
        var url = String.format("{0}?{1}&{2}={3}&{4}={5}&{6}={7}&{8}={9}&{10}={11}&{12}={13}",
            encodeURI(this._baseUrl), 
            VisioWebAccess.ServiceProxy.VersionParameter,
            VisioWebAccess.ServiceProxy.RequestTypeParameterName,
            encodeURIComponent(VisioWebAccess.RequestType.getRasterPage),
            VisioWebAccess.ServiceProxy.DataModeParameterName,
            encodeURIComponent(dataMode),
            VisioWebAccess.ServiceProxy.PageIdParameterName, 
            encodeURIComponent(pageIdString),
            VisioWebAccess.ServiceProxy.FileUrlParameterName,
            encodeURIComponent(this._fileUrl),
            VisioWebAccess.ServiceProxy.DocIdParameterName,
            encodeURIComponent(this._fileGuid),
            VisioWebAccess.ServiceProxy.HighContrastParameterName,
            encodeURIComponent(highContrastSettings));
            
        var webRequest = this._createWebRequest(url, "GET", null, this._getPageInfoCompletedDelegate);
        if (forceRefresh)
        {
            webRequest.get_headers()["If-None-Match"] = "\"*\"";
        }

        webRequest.invoke();
    },

    _getPageInfoCompletedHandler: function (executor, eventArgs)
    {ULSMyw:;ULSRwO:;
        Sys.Debug.trace("VisioWebAccess.ServiceProxy._getPageInfoCompletedHandler");

        if (executor.get_responseAvailable())
        {
            var statusCode = executor.get_statusCode();
            var responseData;

            if (statusCode == 200)
            {
                var pageTag;
                var pageInfo;

                try
                {
                    responseData = executor.get_responseData();
                    pageTag = this._parsePageTag(executor.getResponseHeader("ETag"))
                    pageInfo = Sys.Serialization.JavaScriptSerializer.deserialize(responseData, true);
                }
                catch (e)
                {
                    pageTag = null;
                    pageInfo = null;
                
                    this._onOperationFailed2(e.message ? e.message : e.toString());
                    return;
                }

                if (pageTag != null && pageInfo != null)
                {
                    this._onRequestComplete(VisioWebAccess.RequestType.getRasterPage, null, pageInfo);

                    var sequenceId = pageTag.SequenceId;
                    var commentsTag = pageTag.FileETag;

                    this._getShapeInfoAsync(sequenceId);
                    this._getImageAsync(sequenceId, 2);
                    this._getImageAsync(sequenceId, 0);
                    this._getImageAsync(sequenceId, 1);                
                    this._getImageAsync(sequenceId, 3);
                    this._getCommentsAsync(sequenceId, commentsTag);                
                }
                else
                {
                    this._onOperationFailed2(VisioWebAccess.Res.WebRequestFailed, responseData);
                }
            }
            else
            {
                responseData = executor.get_responseData();
                var errorInfo = VisioWebAccess.ScriptUtility.parseErrorInfo(responseData);
                if (errorInfo != null)
                {
                    this._onOperationFailed(errorInfo);
                }
                else
                {
                    this._onOperationFailed2(VisioWebAccess.Res.WebRequestFailed, responseData);
                }
            }
        }
        else if (executor.get_timedOut())
        {
            this._onOperationFailed2(VisioWebAccess.Res.WebRequestTimeout);
        }
        else if (executor.get_aborted())
        {
            this._onOperationAborted();
        }
        else
        {
            this._onOperationFailed2(VisioWebAccess.Res.WebRequestFailed);
        }
    },

    _parsePageTag: function(stringValue)
    {ULSMyw:;ULSRwO:;
        if (stringValue == null)
        {
            return null;
        }

        // ETag prefixed with "W/" indicates a weak match. i.e the resource representation on the server side and on the client side are semantically equivalent,
        // meaning that for practical purposes they are interchangeable and that cached copies can be used. However the resource representations are not necessarily
        // byte-for-byte identical. Hence removing the "W/" so that the response will have the current representaion of the resource. for more information read about HTTP ETag.
        if (stringValue.indexOf("W/") == 0 || stringValue.indexOf("w/") == 0)
        {
            stringValue = stringValue.substring(2);
        }

        if (stringValue.length < 2)
        {
            return null;
        }

        var from = 0;
        var to = stringValue.length-1;

        if (Sys.Browser.agent == Sys.Browser.InternetExplorer &&
            Sys.Browser.documentMode <= 7)
        {
            if (stringValue.charAt(from) != '"' || stringValue.charAt(to) != '"')
            {
                return null;
            }
        }
        else if (stringValue[from] != '"' || stringValue[to] != '"')
        {
            return null;
        }

        stringValue = stringValue.substring(from+1, to);

        var stringItems = stringValue.split(VisioWebAccess.ServiceProxy.ETagItemSeparator);

        if (stringItems.length != 4)
        {
            return null;
        }

        var pageTag = new Object();
        pageTag.DataModeName = stringItems[0];
        pageTag.FileETag = stringItems[1];
        pageTag.OutputETag = stringItems[2];
        pageTag.SequenceId = stringItems[3];

        return pageTag;
    },

    _getImageAsync: function(sequenceId, index)
    {ULSMyw:;ULSRwO:;
        Sys.Debug.trace("VisioWebAccess.ServiceProxy._getImageAsync");

        var itemName;
        var imageLoadDelegate;
        switch (index)
        {
            case 0:
                itemName = VisioWebAccess.RasterPageItem.image0;
                imageLoadDelegate = this._imageLoadDelegate0;
                break;
            case 1:
                itemName = VisioWebAccess.RasterPageItem.image1;
                imageLoadDelegate = this._imageLoadDelegate1;
                break;
            case 2:
                itemName = VisioWebAccess.RasterPageItem.image2;
                imageLoadDelegate = this._imageLoadDelegate2;
                break;
            case 3:
                itemName = VisioWebAccess.RasterPageItem.image3;
                imageLoadDelegate = this._imageLoadDelegate3;
                break;
            default:
                throw Error.invalidOperation();
        }

        var url = String.format("{0}?{1}&{2}={3}&{4}={5}&{6}={7}&{8}={9}&{10}={11}",
            encodeURI(this._baseUrl),
            VisioWebAccess.ServiceProxy.VersionParameter,
            VisioWebAccess.ServiceProxy.RequestTypeParameterName,
            encodeURIComponent(VisioWebAccess.RequestType.getRasterPageItem),
            VisioWebAccess.ServiceProxy.PageItemParameterName,
            encodeURIComponent(itemName),
            VisioWebAccess.ServiceProxy.SequenceIdParameterName,
            encodeURIComponent(sequenceId),
            VisioWebAccess.ServiceProxy.FileUrlParameterName,      
            encodeURIComponent(this._fileUrl),
            VisioWebAccess.ServiceProxy.DocIdParameterName,
            encodeURIComponent(this._fileGuid));

        var image = new Image();
        image.name = itemName;
        this._images[index] = image;

        image.onload = imageLoadDelegate;
        image.onerror = this._imageErrorDelegate;
        image.onabort = this._imageAbortDelegate;
        
        image.src = url;
    },

    _imageLoadHandler0: function (eventObject)
    {ULSMyw:;ULSRwO:;
        Sys.Debug.trace("VisioWebAccess.ServiceProxy._imageLoadHandler");

        this._requestFlags |= VisioWebAccess.RequestFlags.image;
        this._onRequestComplete(VisioWebAccess.RequestType.getRasterPageItem, VisioWebAccess.RasterPageItem.image0, this._images[0]);
    },

    _imageLoadHandler1: function (eventObject)
    {ULSMyw:;ULSRwO:;
        Sys.Debug.trace("VisioWebAccess.ServiceProxy._imageLoadHandler");

        this._requestFlags |= VisioWebAccess.RequestFlags.image;
        this._onRequestComplete(VisioWebAccess.RequestType.getRasterPageItem, VisioWebAccess.RasterPageItem.image1, this._images[1]);
    },

    _imageLoadHandler2: function (eventObject)
    {ULSMyw:;ULSRwO:;
        Sys.Debug.trace("VisioWebAccess.ServiceProxy._imageLoadHandler");

        this._requestFlags |= VisioWebAccess.RequestFlags.image;
        this._onRequestComplete(VisioWebAccess.RequestType.getRasterPageItem, VisioWebAccess.RasterPageItem.image2, this._images[2]);
    },

    _imageLoadHandler3: function (eventObject)
    {ULSMyw:;ULSRwO:;
        Sys.Debug.trace("VisioWebAccess.ServiceProxy._imageLoadHandler");

        this._requestFlags |= VisioWebAccess.RequestFlags.image;
        this._onRequestComplete(VisioWebAccess.RequestType.getRasterPageItem, VisioWebAccess.RasterPageItem.image3, this._images[3]);
    },

    _imageErrorHandler: function (eventObject)
    {ULSMyw:;ULSRwO:;
        Sys.Debug.trace("VisioWebAccess.ServiceProxy._imageErrorHandler");

        this._onRequestFailed(VisioWebAccess.RequestType.getRasterPageItem);
    },

    _imageAbortHandler: function ()
    {ULSMyw:;ULSRwO:;
        Sys.Debug.trace("VisioWebAccess.ServiceProxy._imageAbortHandler");

        this._onOperationAborted();
    },

    _getShapeInfoAsync: function(sequenceId)
    {ULSMyw:;ULSRwO:;
        Sys.Debug.trace("VisioWebAccess.ServiceProxy._getShapeInfoAsync");

        var url = String.format("{0}?{1}&{2}={3}&{4}={5}&{6}={7}&{8}={9}&{10}={11}",
            encodeURI(this._baseUrl),
            VisioWebAccess.ServiceProxy.VersionParameter,
            VisioWebAccess.ServiceProxy.RequestTypeParameterName,
            encodeURIComponent(VisioWebAccess.RequestType.getRasterPageItem),
            VisioWebAccess.ServiceProxy.PageItemParameterName,
            encodeURIComponent(VisioWebAccess.RasterPageItem.shapeInfo),
            VisioWebAccess.ServiceProxy.SequenceIdParameterName,
            encodeURIComponent(sequenceId),
            VisioWebAccess.ServiceProxy.FileUrlParameterName,      
            encodeURIComponent(this._fileUrl),
            VisioWebAccess.ServiceProxy.DocIdParameterName,
            encodeURIComponent(this._fileGuid));
            
        var webRequest = this._createWebRequest(url, "GET", null, this._getShapeInfoCompletedDelegate);        
        webRequest.invoke();
    },

    _getShapeInfoCompletedHandler: function (executor, eventArgs)
    {ULSMyw:;ULSRwO:;
        Sys.Debug.trace("VisioWebAccess.ServiceProxy._getShapeInfoCompletedHandler");

        if (executor.get_responseAvailable())
        {
            var statusCode = executor.get_statusCode();
            var responseData;

            if (statusCode == 200)
            {
                responseData = executor.get_responseData();
                this._requestFlags |= VisioWebAccess.RequestFlags.shapeinfo;
                this._onRequestComplete(VisioWebAccess.RequestType.getRasterPageItem, VisioWebAccess.RasterPageItem.shapeInfo, responseData);
            }
            else
            {
                responseData = executor.get_responseData();
                var errorInfo = VisioWebAccess.ScriptUtility.parseErrorInfo(responseData);
                if (errorInfo != null)
                {
                    this._onOperationFailed(errorInfo);
                }
                else
                {
                    this._onOperationFailed2(VisioWebAccess.Res.WebRequestFailed, responseData);
                }
            }
        }
        else if (executor.get_timedOut())
        {
            this._onOperationFailed2(VisioWebAccess.Res.WebRequestTimeout);
        }
        else if (executor.get_aborted())
        {
            this._onOperationAborted();
        }
        else
        {
            this._onOperationFailed2(VisioWebAccess.Res.WebRequestFailed);
        }
    },

    _getCommentsAsync: function(sequenceId, commentsTag)
    {ULSMyw:;ULSRwO:;
        Sys.Debug.trace("VisioWebAccess.ServiceProxy._getCommentsAsync");

        var url = String.format("{0}?{1}&{2}={3}&{4}={5}&{6}={7}&{8}={9}&{10}={11}&{12}={13}",
            encodeURI(this._baseUrl),
            VisioWebAccess.ServiceProxy.VersionParameter,
            VisioWebAccess.ServiceProxy.RequestTypeParameterName,
            encodeURIComponent(VisioWebAccess.RequestType.getRasterPageItem),
            VisioWebAccess.ServiceProxy.PageItemParameterName,
            encodeURIComponent(VisioWebAccess.RasterPageItem.comments),
            VisioWebAccess.ServiceProxy.SequenceIdParameterName,
            encodeURIComponent(sequenceId),
            VisioWebAccess.ServiceProxy.CommentsTagParameterName,
            encodeURIComponent(commentsTag),
            VisioWebAccess.ServiceProxy.FileUrlParameterName,
            encodeURIComponent(this._fileUrl),
            VisioWebAccess.ServiceProxy.DocIdParameterName,
            encodeURIComponent(this._fileGuid));

        var webRequest = this._createWebRequest(url, "GET", null, this._getCommentsCompletedDelegate);
        webRequest.invoke();
    },

    _getCommentsCompletedHandler: function (executor, eventArgs)
    {ULSMyw:;ULSRwO:;
        Sys.Debug.trace("VisioWebAccess.ServiceProxy._getCommentsCompletedHandler");

        if (executor.get_responseAvailable())
        {
            var statusCode = executor.get_statusCode();
            var responseData;

            if (statusCode == 200)
            {
                responseData = executor.get_responseData();
                this._requestFlags |= VisioWebAccess.RequestFlags.comments;
                this._onRequestComplete(VisioWebAccess.RequestType.getRasterPageItem, VisioWebAccess.RasterPageItem.comments, responseData);
            }
            else
            {
                responseData = executor.get_responseData();
                var errorInfo = VisioWebAccess.ScriptUtility.parseErrorInfo(responseData);
                if (errorInfo != null)
                {
                    this._onOperationFailed(errorInfo);
                }
                else
                {
                    this._onOperationFailed2(VisioWebAccess.Res.WebRequestFailed, responseData);
                }
            }
        }
        else if (executor.get_timedOut())
        {
            this._onOperationFailed2(VisioWebAccess.Res.WebRequestTimeout);
        }
        else if (executor.get_aborted())
        {
            this._onOperationAborted();
        }
        else
        {
            this._onOperationFailed2(VisioWebAccess.Res.WebRequestFailed);
        }
    },

    _saveCommentsCompletedHandler: function (executor, eventArgs)
    {ULSMyw:;ULSRwO:;
        Sys.Debug.trace("VisioWebAccess.ServiceProxy._saveCommentsCompletedHandler");

        if (executor.get_responseAvailable())
        {
            var statusCode = executor.get_statusCode();
            var responseData;

            if (statusCode == 200)
            {
                responseData = executor.get_responseData();
                this._onOperationComplete(responseData);
            }
            else
            {
                responseData = executor.get_responseData();
                var errorInfo = VisioWebAccess.ScriptUtility.parseErrorInfo(responseData);
                if (errorInfo != null)
                {
                    this._onOperationFailed(errorInfo);
                }
                else
                {
                    this._onOperationFailed2(VisioWebAccess.Res.WebRequestFailed, responseData);
                }
            }
        }
        else if (executor.get_timedOut())
        {
            this._onOperationFailed2(VisioWebAccess.Res.WebRequestTimeout);
        }
        else if (executor.get_aborted())
        {
            this._onOperationAborted();
        }
        else
        {
            this._onOperationFailed2(VisioWebAccess.Res.WebRequestFailed);
        }
    },

    _createWebRequest: function (url, httpVerb, body, asyncCallback)
    {ULSMyw:;ULSRwO:;
        var webRequest = new Sys.Net.WebRequest();
        webRequest.set_url(url);
        webRequest.set_httpVerb(httpVerb);        
        webRequest.set_body(body);
        webRequest.add_completed(asyncCallback);
        webRequest.set_timeout(VisioWebAccess.ServiceProxy.WebRequestTimeout);
        this._webRequests.push(webRequest);
        return webRequest;        
    },

    _resetImages: function ()
    {ULSMyw:;ULSRwO:;
        if (this._images != null)
        {
            for (var i = 0; i < this._images.length; i++)
            {
                var image = this._images[i];
                image.onload = null;
                image.onerror = null;
                image.onabort = null;
            }
        
            this._images = null;
        }
    },

    _resetWebRequests: function ()
    {ULSMyw:;ULSRwO:;
        var requests = this._webRequests;
        if (requests != null)
        {
            for (var i = 0; i < requests.length; i++)
            {
                try
                {
                    requests[i].get_executor().abort();
                }
                catch (e)
                {
                }
            }

            this._webRequests = null;
        }
    },

    _onRequestComplete: function (requestType, itemName, responseData)
    {ULSMyw:;ULSRwO:;
        Sys.Debug.trace(String.format("VisioWebAccess.ServiceProxy._onRequestComplete({0}, {1})", requestType, itemName));
        
        if (this._requestCompletedCallback != null)
        {
            try
            {
                this._requestCompletedCallback(requestType, itemName, responseData);
            }
            catch (e)
            {
                this._onOperationFailed2(e.message ? e.message : e.toString());
            }
        }        

        this._requestCount--;

        if (this._requestFlags == VisioWebAccess.RequestFlags.all)
        {
            this._onOperationComplete();
        }

        if (this._requestCount <= 0)
        {
            if (this._requestStatus == VisioWebAccess.RequestStatus.complete)
            {
                this._reset(VisioWebAccess.RequestStatus.complete);
            }
            else
            {
                this._onOperationFailed2(VisioWebAccess.Res.WebRequestFailed);
            }
        }
    },

    _onRequestFailed: function(requestType)
    {ULSMyw:;ULSRwO:;
        Sys.Debug.trace(String.format("VisioWebAccess.ServiceProxy._onRequestFailed({0})", requestType));

        this._requestCount--;

        if (this._requestCount <= 0)
        {
            if (this._requestStatus == VisioWebAccess.RequestStatus.complete)
            {
                this._reset(VisioWebAccess.RequestStatus.complete);
            }
            else
            {
                this._onOperationFailed2(VisioWebAccess.Res.WebRequestFailed);
            }
        }
    },

    _onOperationComplete: function(responseData)
    {ULSMyw:;ULSRwO:;
        Sys.Debug.trace("VisioWebAccess.ServiceProxy._onOperationComplete");

        if (this._requestStatus != VisioWebAccess.RequestStatus.active)
        {
            return;
        }

        var operationCompletedCallback = this._operationCompletedCallback;
        this._requestStatus = VisioWebAccess.RequestStatus.complete;
        operationCompletedCallback(this._requestStatus, responseData); 
    },

    _onOperationFailed: function (errorInfo)
    {ULSMyw:;ULSRwO:;
        Sys.Debug.trace("VisioWebAccess.ServiceProxy._onOperationFailed");

        if (this._requestStatus != VisioWebAccess.RequestStatus.active)
        {
            return;
        }

        var operationCompletedCallback = this._operationCompletedCallback;
        this._reset(VisioWebAccess.RequestStatus.failed);
        operationCompletedCallback(this._requestStatus, errorInfo);
    },

    _onOperationFailed2: function (message, detail, fault)
    {ULSMyw:;ULSRwO:;
        var errorInfo = VisioWebAccess.ScriptUtility.createErrorInfo(message, message, detail, fault);
        this._onOperationFailed(errorInfo);
    },

    _onOperationAborted: function ()
    {ULSMyw:;ULSRwO:;
        Sys.Debug.trace("VisioWebAccess.ServiceProxy._onOperationAborted");

        if (this._requestStatus != VisioWebAccess.RequestStatus.active)
        {
            return;
        }

        var operationCompletedCallback = this._operationCompletedCallback;
        this._reset(VisioWebAccess.RequestStatus.aborted);
        operationCompletedCallback(this._requestStatus);
    }
}

VisioWebAccess.ServiceProxy.registerClass("VisioWebAccess.ServiceProxy");
 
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
VisioWebAccess.Constants.zoomMaximum = 200;
VisioWebAccess.Constants.zoomDefault = 100;
VisioWebAccess.Constants.zoomDelta = 20;

VisioWebAccess.Constants.handCursorUrl = '/<%= WebResource("Microsoft.Office.Visio.Server.WebControls15.Images.Hand.cur") %>';
VisioWebAccess.Constants.handGripCursorUrl = '/<%= WebResource("Microsoft.Office.Visio.Server.WebControls15.Images.HandGrip.cur") %>';
VisioWebAccess.Constants.allImagesUrl = '/<%= WebResource("Microsoft.Office.Visio.Server.WebControls15.Images.AllImages.png") %>';

VisioWebAccess.Constants.FaultCodeDataConnectivityError = 0;
VisioWebAccess.Constants.FaultCodeDataSourceConnectionError = 1;
VisioWebAccess.Constants.FaultCodeDataSourcePermissionError = 2;
VisioWebAccess.Constants.FaultCodeEmptyRasterDiagramRequest = 3;
VisioWebAccess.Constants.FaultCodeEmptyVectorDiagramRequest = 4;
VisioWebAccess.Constants.FaultCodeOfficeDataConnectionFileNotFound = 5;
VisioWebAccess.Constants.FaultCodeOfficeDataConnectionFileRetrievalError = 6;
VisioWebAccess.Constants.FaultCodeOfficeDataConnectionFileAccessDenied = 7;
VisioWebAccess.Constants.FaultCodeIncompatibleDomain = 8;
VisioWebAccess.Constants.FaultCodeWssViewAccessDenied = 9;
VisioWebAccess.Constants.FaultCodeWssListAccessDenied = 10;
VisioWebAccess.Constants.FaultCodeInvalidPageNumber = 11;
VisioWebAccess.Constants.FaultCodeInvalidResolution = 12;
VisioWebAccess.Constants.FaultCodeInvalidFileUrl = 13;
VisioWebAccess.Constants.FaultCodeRasterizationError = 14;
VisioWebAccess.Constants.FaultCodeInvalidFileExtension = 15;
VisioWebAccess.Constants.FaultCodeEmptyServerData = 16;
VisioWebAccess.Constants.FaultCodeOpenServerFileFailed = 17;
VisioWebAccess.Constants.FaultCodeNoReadPermissionToFile = 18;
VisioWebAccess.Constants.FaultCodeKeyNotFoundFromCollection = 19;
VisioWebAccess.Constants.FaultCodeExceededMaxDiagramSize = 20;
VisioWebAccess.Constants.FaultCodeIncompatibleVersion = 21;
VisioWebAccess.Constants.FaultCodeDataProviderNotTrusted = 22;
VisioWebAccess.Constants.FaultCodeDataBindingConflict = 23;
VisioWebAccess.Constants.FaultCodeUnableToGetExternalDataSourceCredentials = 24;
VisioWebAccess.Constants.FaultCodeUnattendedAccountTypeMismatch = 25,
VisioWebAccess.Constants.FaultCodeRecalcTimedOut = 26;
VisioWebAccess.Constants.FaultCodeLicenseExpired = 27;

// Visio 15 error constants
VisioWebAccess.Constants.FaultCodeInvalidZoomLevel = 100;
VisioWebAccess.Constants.FaultCodeVSDXFileLoadGenericError = 101;
VisioWebAccess.Constants.VSDXFileLoadPermissionError = 102;
VisioWebAccess.Constants.VSDXFileSizeError = 103;
VisioWebAccess.Constants.FaultCodeWebPartConfigError = 104;
VisioWebAccess.Constants.FaultCodeEmptyRasterPageRequest = 105;
VisioWebAccess.Constants.FaultCodeEmptyRasterPageItemRequest = 106;
VisioWebAccess.Constants.FaultCodeVDWNotSupportExternalList = 107;
VisioWebAccess.Constants.FaultCodeExternalListConfigurationNotSupported = 108;
VisioWebAccess.Constants.FaultCodeIncompatibleDomain_15 = 109;
VisioWebAccess.Constants.FaultCodeFileNotLockedOnServer = 110;
VisioWebAccess.Constants.FaultCodeFileAlreadyCheckedOutOnServer = 111;
VisioWebAccess.Constants.FaultCodeDocumentCheckoutRequired = 112;
VisioWebAccess.Constants.FaultCodeExcelFileNotInSharePoint = 113;
VisioWebAccess.Constants.FaultPageDrawingAreaSizeUnsupported = 114;
VisioWebAccess.Constants.FaultPageImageSizeUnsupported = 115;
VisioWebAccess.Constants.FaultPageFailToRaster = 116;

VisioWebAccess.Constants.MinimumSilverlightVersion = "3.0";

VisioWebAccess.Constants.DiagramTypeVdw = "vdw";
VisioWebAccess.Constants.DiagramTypeVsdx = "vsdx";
VisioWebAccess.Constants.DiagramTypeVsdm = "vsdm";

VisioWebAccess.Constants.PageCommentIconSize = 26;
VisioWebAccess.Constants.ShapeCommentIconSize = 16;

VisioWebAccess.Constants.DownloadFileButtonID = "DownloadFileButton";
VisioWebAccess.Constants.OpenInVisioButtonID = "OpenInVisioButton";

VisioWebAccess.Constants.DoubleTapTimeThreshold = 1000;
VisioWebAccess.Constants.DoubleTapDistanceThreshold = 40;
VisioWebAccess.Constants.TouchDistanceThreshold = 5;

//! WebPart --------------------------------------------------------------

VisioWebAccess.WebPart = function (element) 
{ULSMyw:;ULSRwO:;
    VisioWebAccess.WebPart.initializeBase(this, [element]);

    this._cultureName = "";
    this._chromeOnly = false;
    this._diagramRequestUrl = null;
    this._diagramPath = "";
    this._diagramType = "";
    this._documentID = "";
    this._fileGuid = "";
    this._userID = 0;
    this._userName = "";
    this._userResolutionID = "";
    this._listPath = "";
    this._autoRefreshInterval = null;
    this._fitViewToShapes = false;
    this._showToolbar = true;
    this._showRefresh = true;
    this._chromeType = VisioWebAccess.ChromeType.WebPart;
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
    this._requestedPageName = null;
    this._defaultPageShown = 1;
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
    this._hyperlinkPanePosition = null;
    this._allowComments = false;
    this._serviceEnabled = 1;
    this._toolbar = null;
    this._contentElement = null;
    this._statusBar = null;
    this._reportPane = null;
    this._messageBox = null;
    this._notificationBar = null;
    this._renderingArea = null;
    this._zoomControl = null;
    this._shapeInfoPane = null;
    this._hyperlinkPane = null;
    this._commentingPane = null;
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
    this._msgBoxVisibleDelegate = null;
    this._msgBoxBtnClickDelegate = null;
    this._notifBarActionDelegate = null;
    this._autoRefreshDelegate = null;
    this._launchPopupDelegate = null;
    this._hidePopupDelegate = null;

    this._oldPageIndex = -1;
    this._reqPageIndex = -1;
    this._autoRefreshIntervalId = null;

    // for F6 navigation
    this._keyDownDelegate = null;
    this._showBackground = false;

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
            this.initHighContrastcolors();
            this.initializeContent();
        }
    },

    initHighContrastcolors: function () {ULSMyw:;ULSRwO:;
        var highContrastDetectionDiv = document.createElement('div');
        highContrastDetectionDiv.id = "highContrastDetectionDiv";
        highContrastDetectionDiv.setAttribute("aria-hidden", "true");
        var highContrastLinkDetectionAnchor = document.createElement('a');
        highContrastLinkDetectionAnchor.setAttribute('href', '#');
        highContrastLinkDetectionAnchor.id = "highContrastDetectionAnchor";
        highContrastDetectionDiv.appendChild(highContrastLinkDetectionAnchor);
        document.body.appendChild(highContrastDetectionDiv);

        //getcurrentstyle
        var linkCurrentStyle = this.getCurrentStyle(highContrastLinkDetectionAnchor);

        var isInHighContrastMode = linkCurrentStyle.backgroundImage.toLowerCase().indexOf("highcontrastdetectordefault") == -1;

        if (isInHighContrastMode) {
            var foregroundBackgroundCurrentStyle = this.getCurrentStyle(highContrastDetectionDiv);
            var foregroundColor = this.convertRgbRawtToHex(foregroundBackgroundCurrentStyle.color.toLowerCase());
            var backgroundColor = this.convertRgbRawtToHex(foregroundBackgroundCurrentStyle.backgroundColor.toLowerCase());
            this.set_HighContrastSettings(isInHighContrastMode, backgroundColor, foregroundColor);
        }
    },

    getCurrentStyle: function (element) {ULSMyw:;ULSRwO:;
        var computedCurrentStyle = null;
        if (element.ownerDocument && element.ownerDocument.defaultView && element.ownerDocument.defaultView.getComputedStyle) {
            computedCurrentStyle = element.ownerDocument.defaultView.getComputedStyle(element, '');
        }
        if (!computedCurrentStyle) {
            if (element.currentStyle) {
                return element.currentStyle;
            }
        }
        return computedCurrentStyle;
    },

    convertRgbRawtToHex: function (rgbcolor) {ULSMyw:;ULSRwO:;
        if (rgbcolor.startsWith('rgb(')) {
            var startindex = rgbcolor.indexOf('(');
            var firstseparator = rgbcolor.indexOf(',');
            var secondseparator = rgbcolor.lastIndexOf(',');
            var endindex = rgbcolor.indexOf(')');
            if (startindex !== -1 && firstseparator !== -1 && secondseparator !== -1 && firstseparator !== secondseparator && endindex !== -1) {
                var red = rgbcolor.substring(startindex + 1, firstseparator);
                var green = rgbcolor.substring(firstseparator + 1, secondseparator);
                var blue = rgbcolor.substring(secondseparator + 1, endindex);
                return this.convertRgbToHex(red, green, blue);
            }
        }
        return null;
    },

    convertRgbToHex: function (red, green, blue) {ULSMyw:;ULSRwO:;
        var B = this.convertToHex(parseInt(blue), 2);
        var G = this.convertToHex(parseInt(green), 2);
        var R = this.convertToHex(parseInt(red), 2);

        return '#' + R + G + B;
    },

    convertToHex: function (value, width) {ULSMyw:;ULSRwO:;
        var tempValue = value.toString(16);
        while (tempValue.length < width) {
            tempValue = '0' + tempValue;
        }
        return tempValue.toLowerCase();
    },

    initializeContent: function ()
    {ULSMyw:;ULSRwO:;
        if (!this._serviceEnabled)
        {
            this._showServiceUnable();
            return;
        }

        if (this._diagramPath && this._diagramPath.length > 0)
        {
            if (this._renderingArea._requestedPageIndex < 0)
            {
                this._renderingArea._requestedPageIndex = this._defaultPageShown - 1;
            }

            if (this.get_chromeType() == VisioWebAccess.ChromeType.WebPart)
            {
                VisioWebAccess.ScriptUtility.createVwaRefreshCookie(this._documentID, this._userID, "*");
            }
            else
            {
                VisioWebAccess.ScriptUtility.deleteVwaRefreshCookie(this._documentID, this._userID, "*");
            }

            this._renderingArea.set_highContrastSettings(this.get_isHighContrast(), this.get_backgroundColor(), this.get_foregroundColor());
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
            this._zoomControl = null;
        }
        if (this._reportPane)
        {
            this._reportPane.dispose();
            this._reportPane = null;
        }
        if (this._messageBox)
        {
            VisioWebAccess.MessageBox.instance = null;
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
        if (this._hyperlinkPane)
        {
            this._hyperlinkPane.dispose();
            this._hyperlinkPane = null;
        }
        if (this._commentingPane)
        {
            this._commentingPane.dispose();
            this._commentingPane = null;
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
        this._msgBoxVisibleDelegate = null;
        this._msgBoxBtnClickDelegate = null;
        this._notifBarActionDelegate = null;
        this._autoRefreshDelegate = null;
        this._launchPopupDelegate = null;
        this._hidePopupDelegate = null;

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
        // set the diagram type
        var index = this._diagramPath.lastIndexOf(".");
        this._diagramType = (index > 0) ? this._diagramPath.substring(index + 1).toLowerCase() : "";
    },

    get_diagramType: function ()
    {ULSMyw:;ULSRwO:;
        return this._diagramType;
    },

    get_userID: function ()
    {ULSMyw:;ULSRwO:;
        return this._userID;
    },

    set_userID: function (value)
    {ULSMyw:;ULSRwO:;
        this._userID = (value != null) ? value : 0;
    },

    get_userName: function ()
    {ULSMyw:;ULSRwO:;
        return this._userName;
    },

    set_userName: function (value)
    {ULSMyw:;ULSRwO:;
        this._userName = (value != null) ? value : "";
    },

    get_userResolutionID: function ()
    {ULSMyw:;ULSRwO:;
        return this._userResolutionID;
    },

    set_userResolutionID: function (value)
    {ULSMyw:;ULSRwO:;
        this._userResolutionID = (value != null) ? value : "";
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

    get_showToolbar: function ()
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

    get_chromeType: function ()
    {ULSMyw:;ULSRwO:;
        return this._chromeType;
    },

    set_chromeType: function (value)
    {ULSMyw:;ULSRwO:;
        this._chromeType = value;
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
            if (this._diagramType == VisioWebAccess.Constants.DiagramTypeVsdx || this._diagramType == VisioWebAccess.Constants.DiagramTypeVsdm)
            {
                return true;
            }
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
    
    get_hyperlinkPanePosition: function ()
    {ULSMyw:;ULSRwO:;
        return this._hyperlinkPanePosition;
    },

    set_hyperlinkPanePosition: function (value)
    {ULSMyw:;ULSRwO:;
        this._hyperlinkPanePosition = value;
    },

    get_allowComments: function ()
    {ULSMyw:;ULSRwO:;
        return this._allowComments;
    },

    set_allowComments: function (value)
    {ULSMyw:;ULSRwO:;
        this._allowComments = value;
    },

    get_documentID: function ()
    {ULSMyw:;ULSRwO:;
        return this._documentID;
    },

    set_documentID: function (value)
    {ULSMyw:;ULSRwO:;
        this._documentID = value;
    },

    get_fileGuid: function ()
    {ULSMyw:;ULSRwO:;
        return this._fileGuid;
    },

    set_fileGuid: function (value)
    {ULSMyw:;ULSRwO:;
        this._fileGuid = value;
    },
    
    get_showBackground : function()
    {ULSMyw:;ULSRwO:;
        return this._showBackground;
    },

    set_showBackground: function(value)
    {ULSMyw:;ULSRwO:;
        this._showBackground = value;
    },

    get_serviceEnabled: function ()
    {ULSMyw:;ULSRwO:;
        return this._serviceEnabled;
    },

    set_serviceEnabled: function (value)
    {ULSMyw:;ULSRwO:;
        this._serviceEnabled = value;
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
            this._toolbar._direction = this.get_direction();
            this._toolbar.initialize();
        }

        this._contentElement = $get(this._makeChildID("ContentPane"), element);

        var statusBarElement = $get(this._makeChildID("StatusBar"));
        if (statusBarElement != null)
        {
            this._statusBar = new VisioWebAccess.StatusBar(statusBarElement);
            this._statusBar.initialize();
            this._zoomControl = this._statusBar._zoomControl;
            if (this._zoomControl != null)
            {
                this._zoomControl._direction = this.get_direction();
            }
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
            VisioWebAccess.MessageBox.instance = this._messageBox;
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

        this._createRenderingArea();

        var hyperlinkPaneElement = $get(this._makeChildID("HyperlinkPane"), this._contentElement);
        if (hyperlinkPaneElement != null)
        {
            this._hyperlinkPane = new VisioWebAccess.HyperlinkPane(hyperlinkPaneElement);
            this._hyperlinkPane._direction = this.get_direction();
            this._hyperlinkPane.initialize();
            this._renderingArea._hyperlinkPane = this._hyperlinkPane;
        }

        var shapeInfoPaneElement = $get(this._makeChildID("ShapeInfoPane"), this._contentElement);
        if (shapeInfoPaneElement != null)
        {
            this._shapeInfoPane = new VisioWebAccess.ShapeInfoPane(shapeInfoPaneElement);
            this._shapeInfoPane._direction = this.get_direction();
            this._shapeInfoPane.initialize();
            this._renderingArea._shapeInfoPane = this._shapeInfoPane;
        }

        var commentingPaneElement = $get(this._makeChildID("CommentingPane"), this._contentElement);
        if (commentingPaneElement != null)
        {
            this._commentingPane = new VisioWebAccess.CommentingPane(commentingPaneElement);
            this._commentingPane._direction = this.get_direction();
            this._commentingPane.initialize(this._renderingArea, this._userName, this._userResolutionID);
            this._renderingArea._commentingPane = this._commentingPane;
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
            if (this._launchPopupDelegate == null)
            {
                this._launchPopupDelegate = Function.createDelegate(this, this._launchPopupHandler);
            }
            if (this._hidePopupDelegate == null)
            {
                this._hidePopupDelegate = Function.createDelegate(this, this._hidePopupHandler);
            }

            this._initializeRenderingAreaHandlers();

            if (this._zoomControl != null)
            {
                this._zoomControl.get_events().addHandler("zoom", this._zoomDelegate);
                this._zoomControl._fitButton.get_events().addHandler("buttonclick", this._toolbarClickDelegate);
            }
            if (this._shapeInfoPane != null)
            {
                this._shapeInfoPane.get_events().addHandler("navigate", this._navigateDelegate);
            }
            if (this._hyperlinkPane != null)
            {
                this._hyperlinkPane.get_events().addHandler("navigate", this._navigateDelegate);
                this._hyperlinkPane.get_events().addHandler("launchPopup", this._launchPopupDelegate);
                this._hyperlinkPane.get_events().addHandler("hidePopup", this._hidePopupDelegate);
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

        if (!this._keyDownDelegate)
        {
            this._keyDownDelegate = Function.createDelegate(this, this._keyDownHandlers);
        }

        $addHandler(element, "keydown", this._keyDownDelegate);

    },

    _createRenderingArea: function ()
    {ULSMyw:;ULSRwO:;
        var renderingAreaElement = $get(this._makeChildID("RenderingArea"), this._contentElement);
        if (renderingAreaElement == null)
        {
            return;
        }

        if (this._renderingArea != null)
        {
            this._renderingArea.dispose();
        }

        if (this._diagramType == VisioWebAccess.Constants.DiagramTypeVsdx || this._diagramType == VisioWebAccess.Constants.DiagramTypeVsdm)
        {
            this._renderingArea = new VisioWebAccess.RasterRenderingArea15(renderingAreaElement);
            this._renderingArea._isCommentsPaneAvailable = this.get_allowComments();
        }
        else if (this.get_alwaysRaster() || !Silverlight.isInstalled(VisioWebAccess.Constants.MinimumSilverlightVersion))
        {
            this._renderingArea = new VisioWebAccess.RasterRenderingArea(renderingAreaElement);
        }
        else
        {
            this._renderingArea = new VisioWebAccess.VectorRenderingArea(renderingAreaElement);
        }

        this._renderingArea._diagramRequestUrl = this.get_diagramRequestUrl();
        this._renderingArea.set_diagramPath(this.get_diagramPath());
        this._renderingArea.set_fileGuid(this.get_fileGuid());
        this._renderingArea._disableZoom = this.get_disableZoom();
        this._renderingArea._disablePan = this.get_disablePan();
        this._renderingArea._disableHyperlink = this.get_disableHyperlink();
        this._renderingArea._disableSelection = this.get_disableSelection();
        this._renderingArea._requestedPageIndex = this.get_requestedPageIndex();
        this._renderingArea._shapeDataNames = this.get_shapeDataNames();
        this._renderingArea._selectedShapeDataFieldId = this.get_selectedShapeDataFieldId();
        this._renderingArea._diagramStateFieldId = this.get_diagramStateFieldId();
        this._renderingArea._direction = this.get_direction();
        this._renderingArea._shapeInfoPane = this._shapeInfoPane;
        this._renderingArea._hyperlinkPane = this._hyperlinkPane;
        this._renderingArea._commentingPane = this._commentingPane;
        this._renderingArea._isShapeInfoPaneAvailable = this.get_showShapeInfoButton();

        this._renderingArea.initialize();
    },

    _initializeRenderingAreaHandlers: function ()
    {ULSMyw:;ULSRwO:;
        if (this._renderingArea != null)
        {
            this._renderingArea.get_events().addHandler("beforeupdate", this._beforeUpdateDelegate);
            this._renderingArea.get_events().addHandler("afterupdate", this._afterUpdateDelegate);
            this._renderingArea.get_events().addHandler("updatecancel", this._updateCancelDelegate);
            this._renderingArea.get_events().addHandler("updateerror", this._updateErrorDelegate);
            this._renderingArea.get_events().addHandler("zoom", this._zoomDelegate);
            this._renderingArea.get_events().addHandler("navigate", this._navigateDelegate);
        }
    },

    _keyDownHandlers: function (eventObject)
    {ULSMyw:;ULSRwO:;
        var preventDefault = true;

        switch (eventObject.keyCode)
        {
            case 13:
                if (eventObject.ctrlKey && this.get_showShapeInfoButton())
                {
                    if (this._shapeInfoPane.get_visible())
                    {
                        this._shapeInfoPane.hide();
                    }
                    else
                    {
                        this._shapeInfoPane.show(false);
                    }
                }

                break;

            case 67:
                if (eventObject.altKey) {
                    preventDefault = this._handleCanvasActivationKey(eventObject);
                }
                break;
            case 82:
                if (eventObject.altKey) {
                    preventDefault = this._handleCommentsPanelActivationKey(eventObject);
                }
                break;
            case 83:
                if (eventObject.altKey) {
                    preventDefault = this._handleShapeInfoPanelActivationKey(eventObject);
                }
                break;

            // handle F6 keydown event if messagebox is not visible
            case 117:
                // get the current active element in the web part and the UI chunk ID it belongs to
                // i.e.: toolbar, renderingArea, shapeinfo pane, or commenting pane
                var element = document.activeElement;
                var uiChunkID = this._getUiChunkID(element);

                preventDefault = this._setNextVisibleUiActive(eventObject, uiChunkID);

                break;
        }

        return preventDefault;
    },

    _launchPopupHandler: function (eventObject)
    {ULSMyw:;ULSRwO:;
        if (this._hyperlinkPane != null)
        {
            this._hyperlinkPane.show();
            VisioWebAccess.ScriptUtility.setActive(this._hyperlinkPane.get_element());
        }
    },

    _hidePopupHandler: function (eventObject)
    {ULSMyw:;ULSRwO:;
        if (this._hyperlinkPane != null && this._hyperlinkPane.get_visible())
        {
            this._hyperlinkPane.hide();
            VisioWebAccess.ScriptUtility.setActive(this._renderingArea.get_element());
        }
    },

    _setNextVisibleUiActive: function (eventObject, id)
    {ULSMyw:;ULSRwO:;
        var uiList = new Array();

        uiList.push(this._toolbar);
        uiList.push(this._renderingArea);
        uiList.push(this._shapeInfoPane);
        uiList.push(this._commentingPane);

        var indexNext = -1;
        var preventDefault = false;

        for (var i = 0; i < uiList.length; i++)
        {
            if (uiList[i].get_element().id == id)
            {
                indexNext = i + 1;
                break;
            }
        }

        while (indexNext >= 0 && indexNext < uiList.length)
        {
            var uiNext = uiList[indexNext];

            if (uiNext.get_visible())
            {
                if ((uiNext == this._renderingArea && uiNext.selectFirstShape()) || uiNext != this._renderingArea)
                {
                    preventDefault = true;
                    break;
                }
            }

            indexNext += 1;
        }

        if (indexNext < 0 || indexNext >= uiList.length)
        {
            this._renderingArea.selectShapeAtIndex(-1, true);
        }

        if (preventDefault)
        {
            eventObject.preventDefault();
            eventObject.stopPropagation();

            VisioWebAccess.ScriptUtility.setActive(uiList[indexNext].get_element());
        }

        return preventDefault;
    },

    _handleCommentsPanelActivationKey: function (eventObject)
    {ULSMyw:;ULSRwO:;
        if (eventObject.altKey && this._renderingArea._isCommentsPaneAvailable && this._commentingPane != null)
        {
            eventObject.preventDefault();
            eventObject.stopPropagation();
            this._commentingPane.show();
            this._commentingPane.setFocusOnDefaultElement();
            return true;
        }
        return false;
    },

    _handleCanvasActivationKey: function (eventObject)
    {ULSMyw:;ULSRwO:;
        var preventDefault = false;
        if (eventObject.altKey)
        {
            if (this._renderingArea.isUpdating())
            {
                return false;
            }
            eventObject.preventDefault();
            eventObject.stopPropagation();

            var shapeCount = this._renderingArea._diagram.getShapeCount();
            var selectedShapeIndex = this._renderingArea._diagram.getSelectedShapeIndex();
            var preventDefault = true;

            if (selectedShapeIndex < 0 || selectedShapeIndex >= shapeCount)
            {
                this._renderingArea.selectShapeAtIndex(-1);
            }
            else
            {
                var shape = this._renderingArea._diagram.getShapeAtIndex(selectedShapeIndex);
                if (shape != null)
                {
                    this._renderingArea.selectShapeAtIndex(selectedShapeIndex);
                    this._renderingArea.panShapeInView(shape.name);
                }
            }

            VisioWebAccess.ScriptUtility.setActive(this._renderingArea.get_element());
        }
        return preventDefault;
    },

    _handleShapeInfoPanelActivationKey: function (eventObject) {ULSMyw:;ULSRwO:;
        if (eventObject.altKey && this.get_showShapeInfoButton() && this._shapeInfoPane != null) {
            eventObject.preventDefault();
            eventObject.stopPropagation();
            this._shapeInfoPane.show(false);
            this._shapeInfoPane.setFocusOnDefaultElement();
            return true;
        }
        return false;
    },

    _getUiChunkID: function (element)
    {ULSMyw:;ULSRwO:;
        if (!element)
        {
            return null;
        }
        else if (this._isUiChunkID(element.id))
        {
            return element.id;
        }
        else
        {
            return this._getUiChunkID(element.parentElement);
        }
    },

    // check whether the id is one of the UI chunk ID
    _isUiChunkID: function (id)
    {ULSMyw:;ULSRwO:;
        if (id == this._toolbar.get_element().id ||
            id == this._renderingArea.get_element().id ||
            id == this._shapeInfoPane.get_element().id ||
            id == this._commentingPane.get_element().id)
        {
            return true;
        }
        else
        {
            return false;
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

        if (this._commentingPane != null &&
            this._commentingPane.get_visible())
        {
            this._commentingPane._resizeContent();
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
        this._contentElement.style.width = "100%";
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

    _toggleCommentingPane: function ()
    {ULSMyw:;ULSRwO:;
        if (!this._commentingPane.get_visible())
        {
            this._commentingPane.show();
        }
        else
        {
            this._commentingPane.hide();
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

    _toolbarClickHandler: function (source, eventArgs)
    {ULSMyw:;ULSRwO:;
        if (this._renderingArea.isUpdating()) return;

        var buttonName = source.get_name();
        if (buttonName == "OpenInVisio")
        {
            this._openInVisio(MSOJS.ClientUtils.OpenDocumentMode.ReadWrite);
        }
        else if (buttonName == "Refresh")
        {
            this._renderingArea._forceRefresh = (this._diagramType == VisioWebAccess.Constants.DiagramTypeVdw) || eventArgs.ctrlKey;
            this._renderingArea.update();
        }
        else if (buttonName == "ShapeInfo")
        {
            this._toggleShapeInfoPane();
        }
        else if (buttonName == "Commenting")
        {
            this._toggleCommentingPane();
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

    _openInVisio: function (mode)
    {ULSMyw:;ULSRwO:;
        var parameters = new MSOJS.ClientUtils.EditDocumentInClientParams();
        parameters.Application = MSOJS.ClientUtils.OfficeApplication.Visio;
        parameters.Mode = mode;
        parameters.DocumentUrl = decodeURI(this.get_diagramPath());
        if (parameters.DocumentUrl != null && parameters.DocumentUrl.length > 0)
        {
            var viewOnly = this._renderingArea._diagram.getViewOnly();
            if (viewOnly)
            {
                var errorMessage = VisioWebAccess.Res.ErrNoFileOpenPermission;
                var errorInfo = VisioWebAccess.ScriptUtility.createErrorInfo(errorMessage, errorMessage);
                this._messageBox.show(VisioWebAccess.Res.ReportTitleError, "error", errorInfo, VisioWebAccess.MessageBox.OKButton);
                return;
            }

            parameters.Options = this._diagramType == VisioWebAccess.Constants.DiagramTypeVdw ? MSOJS.ClientUtils.OpenDocumentOptions.O14Only : MSOJS.ClientUtils.OpenDocumentOptions.O12UpOnly;
            parameters.Options = parameters.Options | MSOJS.ClientUtils.OpenDocumentOptions.NoProtocolHandlerFallback;
            if (this._renderingArea._diagram.getRequiresCheckout())
            {
                parameters.Options = parameters.Options | MSOJS.ClientUtils.OpenDocumentOptions.CheckoutRequired;
            }

            var scope = this;
            MSOJS.ClientUtils.EditDocumentInClient(parameters, null, function(failureType)
            {ULSMyw:;ULSRwO:;
                var errorMessage = VisioWebAccess.Res.ErrOpenInVisio_15;
                var errorInfo = VisioWebAccess.ScriptUtility.createErrorInfo(errorMessage, errorMessage, "", "", VisioWebAccess.Res.OpenInVisioTroubleshoot, "https://office.com/redir/HA102829739.aspx", VisioWebAccess.Res.OpenInVisioDownload);
                scope._messageBox.show(VisioWebAccess.Res.ReportTitleError, "error", errorInfo, VisioWebAccess.MessageBox.OKButton | VisioWebAccess.MessageBox.DownloadFileButton);
            }
            );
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
        VisioWebAccess.ScriptUtility.raiseEvent(this._hyperlinkPane, "hidePopup", null, true);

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

        var compatibilityBarEntry = this._notificationBar.findEntry("Compatibility");
        var unsupportedFeatures = this._renderingArea._diagram.getUnsupportedFeatures();
        if (this._diagramType == VisioWebAccess.Constants.DiagramTypeVsdx && unsupportedFeatures > 0)
        {
            compatibilityBarEntry._documentID = this._renderingArea._diagram.getDocumentID();
            compatibilityBarEntry._userID = this._userID;
            compatibilityBarEntry._documentTimestamp = this._renderingArea._diagram.getDocumentTimestamp();
            compatibilityBarEntry._unsupportedFeatures = unsupportedFeatures;
            compatibilityBarEntry.show();
        }
        else
        {
            compatibilityBarEntry.hide();
        }

        var databindingConflictBarEntry = this._notificationBar.findEntry("DataBindingConflict");
        var databindingConflicts = this._renderingArea._diagram.getDataBindingConflict();
        if (this._diagramType == VisioWebAccess.Constants.DiagramTypeVsdx && databindingConflicts > 0)
        {
            databindingConflictBarEntry._documentID = this._renderingArea._diagram.getDocumentID();
            databindingConflictBarEntry._userID = this._userID;
            databindingConflictBarEntry._documentTimestamp = this._renderingArea._diagram.getDocumentTimestamp();
            databindingConflictBarEntry.show();
        }
        else
        {
            databindingConflictBarEntry.hide();
        }

        if (this._toolbar != null)
        {
            this._toolbar.showOpenInVisioButton(!this._renderingArea._diagram.getViewOnly());

            if (this._toolbar._pageControl != null)
            {
                this._toolbar._pageControl.loadPageNames(this._renderingArea._diagram.getPages());
                this._toolbar._pageControl.selectPageByName(this._renderingArea._diagram.getCurrentPage().name, true);
            }
        }

        if (this._toolbar != null && this._toolbar._commentingButton != null)
        {
            if ((this._diagramType == VisioWebAccess.Constants.DiagramTypeVsdx || this._diagramType == VisioWebAccess.Constants.DiagramTypeVsdm) && 
                 this.get_allowComments())
            {
                commentButtonElem = this._toolbar._commentingButton.get_element();
                commentButtonElem.style.visibility = "visible";
            }
        }

        if (this._statusBar != null)
        {
            this._statusBar.setSectionText("Text", String.format(VisioWebAccess.Res.PageIndicatorFormat, this._reqPageIndex + 1, this._renderingArea._diagram.getPageCount()));
        }

        if (this._shapeToSelect != null)
        {
            this._renderingArea.selectShapeById(this._shapeToSelect);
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

        if (this._shapeToSelect &&
            this._hyperlinkPane &&
            this._hyperlinkPanePosition &&
            this._hyperlinkPanePosition.length > 0)
        {
            var parts = this._hyperlinkPanePosition.split(",", 2);
            if (parts && parts.length == 2)
            {
                var left = parseInt(parts[0]);
                var top = parseInt(parts[1]);

                if(!isNaN(left) && !isNaN(top))
                {
                    this._hyperlinkPane.updatePosition(left, top);
                    this._renderingArea.processHyperlinks(this._shapeToSelect, false);
                }
            }

            this._shapeToSelect = null;
            this._hyperlinkPanePosition = null;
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
            this._toolbar._pageControl.selectPageByIndex(this._oldPageIndex, true);
        }
    },

    _updateErrorHandler: function (source, eventArgs)
    {ULSMyw:;ULSRwO:;
        this._progressControl.hide();

        this._messageBox.show(VisioWebAccess.Res.ReportTitleError, "error", eventArgs);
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

    // Using RegExp for Valid URL check in place of URL() web api since IE doesn't have support for it
    _validURL: function (str)
    {ULSMyw:;ULSRwO:;
        var pattern = new RegExp('^(https?:\\/\\/)?' + // protocol
            '((([a-z\\d]([a-z\\d-]*[a-z\\d])*)\\.)+[a-z]{2,}|' + // domain name
            '((\\d{1,3}\\.){3}\\d{1,3}))' + // OR ip (v4) address
            '(\\:\\d+)?(\\/[-a-z\\d%_.~+]*)*' + // port and path
            '(\\?[;&a-z\\d%_.~+=-]*)?' + // query string
            '(\\#[-a-z\\d_]*)?$', 'i'); // fragment locator

        return pattern.test(str);
    },

    _msgBoxVisibleHandler: function (source, eventArgs)
    {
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
        else if (buttonName == VisioWebAccess.Constants.DownloadFileButtonID)
        {
            var diagramPath = this._renderingArea.get_diagramPath().toLowerCase();
            var isValidURL = this._validURL(diagramPath);

            //Taking reference from Validate() method in visioserver\wfe\proxy\servicewrapper.cs
            //and kept the condition in Sync with the one present there for Valid Visio URL check
            if (diagramPath != null && isValidURL && (diagramPath.endsWith("vdw") || diagramPath.endsWith("vsdx") || diagramPath.endsWith("vsdm")))
            {
                window.open(this._renderingArea.get_diagramPath(), "Download");
            }
            else
            {
                this._renderingArea.update(null);
            }
        }
        else if (buttonName == VisioWebAccess.Constants.OpenInVisioButtonID) 
        {
            this._openInVisio(MSOJS.ClientUtils.OpenDocumentMode.WriteOnly);
        }
        else if (buttonName == "OK")
        {
            this._messageBox.hide();

            var faultCode = this._messageBox._faultCode;

            // disable data refresh and display the static page if this is a refresh error
            if (this._reqPageIndex != this._oldPageIndex &&
                (faultCode == VisioWebAccess.Constants.FaultCodeDataConnectivityError ||
                faultCode == VisioWebAccess.Constants.FaultCodeDataSourceConnectionError ||
                faultCode == VisioWebAccess.Constants.FaultCodeDataSourcePermissionError ||
                faultCode == VisioWebAccess.Constants.FaultCodeOfficeDataConnectionFileNotFound ||
                faultCode == VisioWebAccess.Constants.FaultCodeOfficeDataConnectionFileRetrievalError ||
                faultCode == VisioWebAccess.Constants.FaultCodeOfficeDataConnectionFileAccessDenied ||
                faultCode == VisioWebAccess.Constants.FaultCodeDataProviderNotTrusted ||
                faultCode == VisioWebAccess.Constants.FaultCodeDataBindingConflict ||
                faultCode == VisioWebAccess.Constants.FaultCodeUnableToGetExternalDataSourceCredentials ||
                faultCode == VisioWebAccess.Constants.FaultCodeRecalcTimedOut ||
                faultCode == VisioWebAccess.Constants.FaultCodeIncompatibleDomain_15 ||
                faultCode == VisioWebAccess.Constants.FaultCodeExternalListConfigurationNotSupported ||
                faultCode == VisioWebAccess.Constants.FaultCodeExcelFileNotInSharePoint))
            {
                var pageItem = this._renderingArea._diagram.getPageAtIndex(this._reqPageIndex);
                var pageName = pageItem ? pageItem.name : null;

                this._renderingArea._staticContent = true;
                this._renderingArea.update(pageName, null, null, true);
            }
        }
        else if (buttonName == "Close")
        {
            if (this._toolbar != null && this._toolbar._pageControl != null)
            {
                this._toolbar._pageControl.selectPageByIndex(this._oldPageIndex, true);
            }
        }
    },

    _notifBarActionHandler: function (sender, actionName)
    {ULSMyw:;ULSRwO:;
        if (actionName == "AllowRefresh")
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
    },

    _showServiceUnable: function()
    {ULSMyw:;ULSRwO:;
        var errorInfo = VisioWebAccess.ScriptUtility.createErrorInfo(VisioWebAccess.Res.VisioWebAccessNotAvailableErrorMessage);

        var hasDiagramPath = (this._diagramPath && this._diagramPath.length > 0);
        VisioWebAccess.MessageBox.instance.show(VisioWebAccess.Res.ReportTitleVisio, "error", errorInfo, hasDiagramPath ? VisioWebAccess.MessageBox.OpenInVisioButton : VisioWebAccess.MessageBox.NoneButton);
    }
}
    
VisioWebAccess.WebPart.registerClass("VisioWebAccess.WebPart", Sys.UI.Control);

//! ToolPart -------------------------------------------------------------

VisioWebAccess.ToolPart = function()
{ULSMyw:;ULSRwO:;
    throw Error.notImplemented();
}

VisioWebAccess.ToolPart.initialize = function(toolPartId, selectorScript)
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

//! VisioWebAccess.ChromeType ------------------------------------------------------

VisioWebAccess.ChromeType = function()
{ULSMyw:;ULSRwO:;
    throw (Error.notImplemented());
}

VisioWebAccess.ChromeType.prototype = 
{
    WebPart: 0,
    Full: 1
}

VisioWebAccess.ChromeType.registerEnum("VisioWebAccess.ChromeType");
 
//!-----------------------------------------------------------------------
//! Copyright (C) Microsoft Corporation. All rights reserved.
//!-----------------------------------------------------------------------
//! Frame.js
//! Microsoft Office Visio Web Access Frame.

Type.registerNamespace("VisioWebAccess");

VisioWebAccess.Frame = function (element)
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

    this._allowMove = true;
}

VisioWebAccess.Frame.prototype =
{
    initialize: function ()
    {ULSMyw:;ULSRwO:;
        Sys.Debug.trace("VisioWebAccess.Frame.initialize");

        VisioWebAccess.Frame.callBaseMethod(this, 'initialize');

        this._initializeLayout();
        this._initializeHandlers();
    },

    dispose: function ()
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

    show: function (focus)
    {ULSMyw:;ULSRwO:;
        if (!this.get_visible())
        {
            this.set_visible(true);
            this.onVisible(true);
        }

        if (focus)
            VisioWebAccess.ScriptUtility.setActive(this.get_element());
    },

    hide: function ()
    {ULSMyw:;ULSRwO:;
        if (this.get_visible())
        {
            this.set_visible(false);
            this.onVisible(false);
        }
    },

    move: function (x, y)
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

    moveDelta: function (deltaX, deltaY)
    {ULSMyw:;ULSRwO:;
        var bounds = this._getBounds();

        bounds.left += deltaX;
        bounds.top += deltaY;

        return this.move(bounds.left, bounds.top);
    },

    resize: function (width, height)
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

    resizeDelta: function (deltaX, deltaY, direction)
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

    onVisible: function (visible)
    {ULSMyw:;ULSRwO:;
        VisioWebAccess.ScriptUtility.raiseEvent(this, "visible", visible);
    },

    onMove: function ()
    {ULSMyw:;ULSRwO:;
        VisioWebAccess.ScriptUtility.raiseEvent(this, "move", null);
    },

    onResize: function ()
    {ULSMyw:;ULSRwO:;
        VisioWebAccess.ScriptUtility.raiseEvent(this, "resize", null);
    },

    _initializeLayout: function ()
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

    _initializeHandlers: function ()
    {ULSMyw:;ULSRwO:;
        var element = this.get_element();

        if (this._allowMove && this._titleElement)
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

    _makeChildID: function (ID)
    {ULSMyw:;ULSRwO:;
        return String.format("{0}_{1}", this.get_element().id, ID);
    },

    _getBounds: function ()
    {ULSMyw:;ULSRwO:;
        var bounds = {};
        var element = this.get_element();

        bounds.left = element.offsetLeft;
        bounds.top = element.offsetTop;
        bounds.width = element.offsetWidth;
        bounds.height = element.offsetHeight;

        return bounds;
    },

    _convertToPosition: function (clientX, clientY, offsetX, offsetY)
    {ULSMyw:;ULSRwO:;
        var element = this.get_element();
        var parentElement = element.parentNode;
        var parentLocation = Sys.UI.DomElement.getLocation(parentElement);

        var x = clientX - parentLocation.x - offsetX;
        var y = clientY - parentLocation.y - offsetY;
        var point = new Sys.UI.Point(x, y);

        return point;
    },

    _titleMouseDownHandler: function (eventObject)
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

    _titleMouseUpHandler: function (eventObject)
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

    _titleMouseMoveHandler: function (eventObject)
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

    _resizeMouseDownHandler: function (eventObject)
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

    _resizeMouseUpHandler: function (eventObject)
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

    _resizeMouseMoveHandler: function (eventObject)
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

    _keyDownHandler: function (eventObject)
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

    _closeClickHandler: function ()
    {ULSMyw:;ULSRwO:;
        this.hide();
    }
}

VisioWebAccess.Frame.registerClass('VisioWebAccess.Frame', Sys.UI.Control);
 
//!-----------------------------------------------------------------------
//! Copyright (C) Microsoft Corporation. All rights reserved.
//!-----------------------------------------------------------------------
//! CommentingPane.js
//! Microsoft Office Visio Web Access Commenting Pane.

Type.registerNamespace("VisioWebAccess");

VisioWebAccess.CommentingPane = function (element)
{ULSMyw:;ULSRwO:;
    VisioWebAccess.CommentingPane.initializeBase(this, [element]);

    this._newCommentButton = null;
    this._commentsDictionaryByShape = null;
    this._commentPartDiv = null;

    this._commentClickDelegate = null;
    this._commentDoubleClickDelegate = null;
    this._commentKeyDownDelegate = null;

    this._activeCommentControl = null;

    this._bDocked = true;

    this._authorInfo =
            {
                "name": "",
                "isReadOnly": true
            };

    this._renderingArea = null;

    this._progressControl = null;
    this._locker = new VisioWebAccess.Locker();
    this._locker._cssClassName = "VwaLocker VwaMsgBoxLocker";
}

VisioWebAccess.CommentingPane.defaultShapeID = "-1";

VisioWebAccess.CommentingPane.prototype =
{
    initialize: function (renderingArea, authorName, resolutionID)
    {ULSMyw:;ULSRwO:;
        Sys.Debug.trace("VisioWebAccess.CommentingPane.initialize");

        this._allowMove = false;

        VisioWebAccess.CommentingPane.callBaseMethod(this, 'initialize');
        this._renderingArea = renderingArea;
        this._authorInfo.name = authorName;
        this._authorInfo.resID = resolutionID;
    },

    dispose: function ()
    {ULSMyw:;ULSRwO:;
        Sys.Debug.trace("VisioWebAccess.CommentingPane.dispose");

        VisioWebAccess.CommentingPane.callBaseMethod(this, 'dispose');

        if (this._newCommentButton != null)
        {
            this._newCommentButton.dispose();
            this._newCommentButton = null;
        }

        if (this._progressControl != null)
        {
            this._progressControl.dispose();
            this._progressControl = null;
        }
    },

    onResize: function ()
    {ULSMyw:;ULSRwO:;
        VisioWebAccess.CommentingPane.callBaseMethod(this, 'onResize');
        this._alignPaneBottom();
        this._bDocked = false;
    },

    _resizeContent: function ()
    {ULSMyw:;ULSRwO:;
        if (this._bDocked)
        {
            this._fitHeight();
            this._alignPaneBottom();
        }
    },

    _fitHeight: function ()
    {ULSMyw:;ULSRwO:;
        var element = this.get_element();
        element.style.height = "100%";
    },

    _alignPaneBottom: function ()
    {ULSMyw:;ULSRwO:;
        var element = this.get_element();
        this._commentPartDiv.style.height = String.format("{0}px", element.clientHeight - this._titleBarElement.clientHeight - 22);
    },

    getComments: function (shapeRef)
    {ULSMyw:;ULSRwO:;
        var commentGroupElem = this._getCommentGroup(shapeRef);
        var commentsElem = this._getCommentsElem(commentGroupElem);
        var commentInfoArray = new Array();

        if (commentsElem != null)
        {
            var commentBlocks = commentsElem.childNodes;
            for (var i = 0; i < commentBlocks.length; i++)
            {
                var commentControl = new VisioWebAccess.CommentControl(commentGroupElem, commentBlocks[i]);
                commentControl._initialize(this);

                var Date = commentControl._attributes.modifiedDate;
                var Author = commentControl._getAuthor();
                var Value = commentControl._getComment();

                var commentInfo = {
                    "Author": Author,
                    "Date": Date,
                    "Value": Value
                };

                commentInfoArray.push(commentInfo);
            }
        }

        return commentInfoArray;
    },

    setRenderingArea: function (renderingArea)
    {ULSMyw:;ULSRwO:;
        this._renderingArea = renderingArea;
    },

    _initializeLayout: function ()
    {ULSMyw:;ULSRwO:;
        VisioWebAccess.CommentingPane.callBaseMethod(this, '_initializeLayout');

        var element = this.get_element();
        this._commentPartDiv = $get(this._makeChildID("CommentingPart"), element);

        var progressControlElement = $get(this._makeChildID("ProgressControl"), element);
        this._progressControl = new VisioWebAccess.ProgressControl(progressControlElement);
        this._progressControl.initialize();

        var newCommentButtonElement = $get(this._makeChildID("NewCommentButton"), element);
        if (newCommentButtonElement != null)
        {
            if (VisioWebAccess.ScriptUtility.isIEBackCompat())
                Sys.UI.DomElement.addCssClass(newCommentButtonElement, "VwaToolbarButton_BackCompat");

            this._newCommentButton = new VisioWebAccess.Button(newCommentButtonElement);
            this._newCommentButton.initialize();
        }

        element.tabIndex = 0;
    },

    _initializeHandlers: function ()
    {ULSMyw:;ULSRwO:;
        VisioWebAccess.CommentingPane.callBaseMethod(this, '_initializeHandlers');

        if (this._commentClickDelegate == null)
        {
            this._commentClickDelegate = Function.createDelegate(this, this._commentClickHandler);
        }

        if (this._commentKeydownDelegate == null) {
            this._commentKeydownDelegate = Function.createDelegate(this, this._commentKeydownHandler);
        }

        if (this._commentDoubleClickDelegate == null)
        {
            this._commentDoubleClickDelegate = Function.createDelegate(this, this._commentDoubleClickHandler);
        }

        if (this._newCommentButtonClickDelegate == null)
        {
            this._newCommentButtonClickDelegate = Function.createDelegate(this, this._newCommentButtonClickhandler);
        }

        if (this._newCommentButton != null)
        {
            this._newCommentButton.get_events().addHandler("buttonclick", this._newCommentButtonClickDelegate);
        }
    },

    // returns true when succeeded
    _commitCommentAction: function (comment)
    {ULSMyw:;ULSRwO:;
        // TODO: [hanjung] handle async properly

        var serviceProxy = this._renderingArea._serviceProxy;
        var fileUrl = this._renderingArea._diagramPath;
        var fileGuid = this._renderingArea._fileGuid;

        if (serviceProxy._requestStatus == VisioWebAccess.RequestStatus.ready &&
            comment != null && comment.length > 0)
        {
            serviceProxy.saveCommentsAsync(fileGuid, fileUrl, comment, Function.createDelegate(this, this._saveCommentsCompleteHandler));
        }

        return true;
    },

    _saveCommentsPost: function (requestData)
    {ULSMyw:;ULSRwO:;
        var serviceProxy = this._renderingArea._serviceProxy;
        var fileUrl = this._renderingArea._diagramPath;
        var fileGuid = this._renderingArea._fileGuid;

        if (serviceProxy._requestStatus != VisioWebAccess.RequestStatus.active)
        {
            serviceProxy.saveCommentsAsync(fileGuid, fileUrl, requestData, Function.createDelegate(this, this._saveCommentsCompleteHandler));

            VisioWebAccess.ScriptUtility.setInnerText(this._progressControl._textElement, VisioWebAccess.Res.CommentSaving);
            this._progressControl.show();
            this._locker.lockInput(this.get_element(), this.get_element());
        }
    },

    _saveCommentsCompleteHandler: function (status, response)
    {ULSMyw:;ULSRwO:;
        this._locker.unlockInput();
        this._progressControl.hide();

        switch (status)
        {
            case VisioWebAccess.RequestStatus.complete:
                this._handleCommitCompleted(response);
                break;
            case VisioWebAccess.RequestStatus.failed:
            case VisioWebAccess.RequestStatus.aborted:
                this._handleCommitFailed(response);
                break;
            default:
                throw Error.invalidOperation();
        }
    },

    // returns true when user is okay with losing comment
    _isLossOkayAlert: function ()
    {ULSMyw:;ULSRwO:;
        var isLossOk = false;
        isLossOk = confirm(VisioWebAccess.Res.LostCommentAlert);

        return isLossOk;
    },

    // responsible to update current comment control.
    //
    // icon highlighting is switched.
    // comment highlighting is switched.
    // control is switched.
    // centers related shape.
    _handleUpdateActiveControl: function (commentControl, bCenterActiveShape)
    {ULSMyw:;ULSRwO:;
        // first, deactivate the original control
        if (this._activeCommentControl != null)
        {
            // if user activated new comment but navigated away without comment, remove the block.
            if (VisioWebAccess.CommentControl._isNewCommentControl(this._activeCommentControl) && this._activeCommentControl._isCommentEmpty())
            {
                this._removeCommentBlock(this._activeCommentControl._attributes.shapeRef, this._activeCommentControl._attributes.id);
            }

            this._activeCommentControl._deactivate();

            // if comments don't exist, don't dehighlight.
            if (this._getCommentGroup(this._activeCommentControl._attributes.shapeRef) != null)
                this._renderingArea.highlightCommentIcon(this._activeCommentControl._attributes.shapeRef, false, this);
        }

        // second, activate the control
        if (commentControl == null)
        {
            this._activeCommentControl = null;
        }
        else
        {
            this._renderingArea.highlightCommentIcon(commentControl._attributes.shapeRef, true, this);
            commentControl._activate();

            if (bCenterActiveShape)
                this._renderingArea.panCommentedShapeInView(commentControl._attributes.shapeRef);

            this._activeCommentControl = commentControl;
        }

        this._updateNewCommentState();
    },

    _updateNewCommentState: function ()
    {ULSMyw:;ULSRwO:;
        if (this._activeCommentControl != null && this._activeCommentControl._isEditing())
        {
            this._newCommentButton.set_enabled(false);
        }
        else if (!this._getReadOnly())
        {
            this._newCommentButton.set_enabled(true);
        }
    },

    // handles the event when icon next to commented shape is clicked.
    _commentIconClickHandler: function (eventElement)
    {ULSMyw:;ULSRwO:;
        eventElement.preventDefault();
        eventElement.stopPropagation();

        var shapeID = eventElement.target.getAttribute("shapeRef");
        var commentGroup = this._getCommentGroup(shapeID);
        var commentsElem = this._getCommentsElem(commentGroup);

        if (commentsElem.childNodes.length > 0)
        {
            var commentActionControl = new VisioWebAccess.CommentActionControl(commentGroup, commentsElem.childNodes[0]);
            commentActionControl._initialize(this);
            if (this._handleUpdateActiveControl(commentActionControl, false /*bCenterActiveShape*/))
                commentActionControl._setFocus();
        }
    },

    // handles the event when the comment block is clicked.
    _commentClickHandler: function (eventElement)
    {ULSMyw:;ULSRwO:;
        if (this._getReadOnly())
            return;

        eventElement.preventDefault();
        eventElement.stopPropagation();

        var commentBlockElem = this._getCommentBlockFromEventTarget(eventElement.target);
        var commentControl = this._getActionControlFromBlock(commentBlockElem);

        // to avoid single click to overrule double click, check if current and previous are in same control.
        if (!commentControl._onSameComment(this._activeCommentControl))
        {
            this._handleUpdateActiveControl(commentControl, true /*bCenterComment*/);
            if (this._activeCommentControl._isEditOnClick)
            {
                this._activeCommentControl._enterEditMode(true);
            }
        }
        else
        {
            this._activeCommentControl._enterEditMode(true);
        }
        this._updateNewCommentState();
    },

    // handles the keydown event for comment block
    _commentKeydownHandler: function (eventElement)
    {ULSMyw:;ULSRwO:;
        if (eventElement.keyCode == 13 || eventElement.keyCode == 113)
        {
            if (this._getReadOnly())
                return;

            var commentBlockElem = this._getCommentBlockFromEventTarget(eventElement.target);
            var commentControl = this._getActionControlFromBlock(commentBlockElem);

            if (!commentControl._onSameComment(this._activeCommentControl))
            {
                // If comment is not active than on enter/F2 we activate the comment.
                this._handleUpdateActiveControl(commentControl, true /*bCenterComment*/);
            }
            else if (eventElement.keyCode == 13)
            {
                // If comment is active than move it to edit state.
                this._activeCommentControl._enterEditMode(true);
            }

            // On F2 we change the comment to Edit state even if it it was not previously set as in active state
            if (eventElement.keyCode == 113/*isF2 Key*/) {
                eventElement.preventDefault();
                eventElement.stopPropagation();
                this._activeCommentControl._enterEditMode(true);
            }

            this._updateNewCommentState();
        }
    },

    // handles the event when comment block is double clicked.
    _commentDoubleClickHandler: function (eventElement)
    {ULSMyw:;ULSRwO:;
        if (this._getReadOnly())
            return;

        eventElement.preventDefault();
        eventElement.stopPropagation();

        var commentBlockElem = this._getCommentBlockFromEventTarget(eventElement.target);
        var commentControl = this._getActionControlFromBlock(commentBlockElem);

        if (!commentControl._onSameComment(this._activeCommentControl))
        {
            this._handleUpdateActiveControl(commentControl, true /*bCenterComment*/);
        }

        this._activeCommentControl._enterEditMode(true);
        this._updateNewCommentState();
    },

    _turnOnNewCommentControl: function (commentGroup, shapeRef)
    {ULSMyw:;ULSRwO:;
        if (commentGroup == null)
            return;

        var commentsElem = this._getCommentsElem(commentGroup);
        if (commentsElem == null)
            return;

        var isTopLevel = commentsElem.childNodes.length == 0;
        var commentBlock = this._createCommentBlock(true/*isComment*/, shapeRef, isTopLevel);
        this._addCommentBlock(commentGroup, commentBlock);
        var newCommentControl = new VisioWebAccess.NewCommentControl(commentGroup, commentBlock);
        newCommentControl._initialize(this, isTopLevel, this._authorInfo.name, shapeRef);
        newCommentControl._fixMargin();

        this._handleUpdateActiveControl(newCommentControl, true /*bCenterComment*/);
    },

    _newCommentButtonClickhandler: function (eventElement)
    {ULSMyw:;ULSRwO:;
        var shape = this._renderingArea._diagram.getSelectedShape();

        var shapeName = VisioWebAccess.CommentingPane.defaultShapeID;
        if (shape != null && shape.name != null)
            shapeName = shape.name;

        var commentGroup = this._createCommentGroup(shapeName);

        this._turnOnNewCommentControl(commentGroup, shapeName);
    },

    // ==================== Commit handlers that requests to Server for updates ============================

    _deleteHandler: function (eventElement)
    {ULSMyw:;ULSRwO:;
        if (this._activeCommentControl != null)
        {
            var commentAttrib = this._activeCommentControl._attributes;
            var page = this._renderingArea._diagram.getCurrentPage();
            var deleteData = "<Comment CommentID=\'" + commentAttrib.id + "\' PageID=\'" + page.id + "\' ModifiedDate=\'" + commentAttrib.modifiedDate + "\' ShapeID=\'" + commentAttrib.shapeRef + "\' Action=\'Delete\'/>";
            this._saveCommentsPost(deleteData);
        }
    },

    _doneHandler: function (eventElement)
    {ULSMyw:;ULSRwO:;
        if (this._activeCommentControl != null)
        {
            var commentAttrib = this._activeCommentControl._attributes;
            var page = this._renderingArea._diagram.getCurrentPage();
            var doneData = "<Comment CommentID=\'" + commentAttrib.id + "\' PageID=\'" + page.id + "\' ShapeID=\'" + commentAttrib.shapeRef + "\' Action=\'Done\'/>";
            this._saveCommentsPost(doneData);
        }
    },

    _escapeComment: function (commentString)
    {ULSMyw:;ULSRwO:;
        commentString = commentString.replace(/&/g, "&amp;");
        commentString = commentString.replace(/</g, "&lt;");
        commentString = commentString.replace(/>/g, "&gt;");
        commentString = commentString.replace(/"/g, "&quot;");
        commentString = commentString.replace(/'/g, "&apos;");

        return commentString;
    },

    _commitAddHandler: function (eventElement)
    {ULSMyw:;ULSRwO:;
        // if this was read only, it means the comment hasn't been updated.
        if (eventElement.target.readOnly)
            return;

        // only commit if comment has changed.
        if (this._activeCommentControl != null && this._activeCommentControl._hasCommentChanged())
        {
            var commentAttrib = this._activeCommentControl._attributes;
            var page = this._renderingArea._diagram.getCurrentPage();

            var addData = "";
            var escapedComment = this._escapeComment(this._activeCommentControl._getComment());
            var authorName = this._escapeComment(this._authorInfo.name);
            if (VisioWebAccess.CommentControl._isNewCommentControl(this._activeCommentControl) || VisioWebAccess.CommentControl._isReplyCommentControl(this._activeCommentControl))
            {
                addData = "<Comment Author=\'" + authorName + "\' ResolutionID=\'" + this._authorInfo.resID + "\' PageID=\'" + page.id + "\' ShapeID=\'" + commentAttrib.shapeRef + "\' Action=\'Add\'>" + escapedComment + "</Comment>";
            }
            else // editControl
            {
                addData = "<Comment Author=\'" + authorName + "\' ResolutionID=\'" + this._authorInfo.resID + "\' CommentID=\'" + commentAttrib.id + "\' PageID=\'" + page.id + "\' ShapeID=\'" + commentAttrib.shapeRef + "\' ModifiedDate=\'" + commentAttrib.modifiedDate + "\' Action=\'Edit\'>" + escapedComment + "</Comment>";
            }

            this._saveCommentsPost(addData);
        }
        else
        {
            this._handleUpdateActiveControl(null, true /*bCenterComment*/);
        }
    },

    _handleCommitCompleted: function (responseData)
    {ULSMyw:;ULSRwO:;
        var document = VisioWebAccess.ScriptUtility.createXmlDocumentFromString(responseData);

        if (document == null || document.documentElement == null)
            return;

        var xPath = "/Comment";
        var commentResult = VisioWebAccess.ScriptUtility.selectNodes(document.documentElement, xPath);
        var commentAction = commentResult[0].getAttribute("Action");

        if (commentAction == "Add")
        {
            var commentID = commentResult[0].getAttribute("CommentID");
            var shapeID = commentResult[0].getAttribute("ShapeID");
            var creationDate = commentResult[0].getAttribute("CreationDate");
            var modifiedDate = commentResult[0].getAttribute("ModifiedDate");

            if (VisioWebAccess.CommentControl._isNewCommentControl(this._activeCommentControl))
            {
                this._activeCommentControl._updateComment(commentID, creationDate, modifiedDate);

                // if this is the top comment we just added, add a reply block.
                if (this._activeCommentControl._isTop())
                {
                    var commentGroup = this._getCommentGroup(shapeID);
                    this._addReplyControl(commentGroup, shapeID);
                }
            }
            else if (VisioWebAccess.CommentControl._isReplyCommentControl(this._activeCommentControl))
            {
                var content = this._activeCommentControl._getComment();
                var isTopComment = false;
                var commentGroup = this._getCommentGroup(shapeID);

                // setup layout of comment.
                var commentBlock = this._createCommentBlock(true /*isComment*/, shapeID, isTopComment);
                this._addCommentBlock(commentGroup, commentBlock);
                VisioWebAccess.CommentElementAccessor._setupCommentBlock(commentBlock, commentID, this._authorInfo.name, shapeID, creationDate, modifiedDate, content, false, isTopComment);

                // put each control in a default state.
                var commentControl = new VisioWebAccess.CommentControl(commentGroup, commentBlock);
                commentControl._initialize(this);
                commentControl._showDefaultState();
            }

            this._handleUpdateActiveControl(null, true /*bCenterComment*/);
        }
        else if (commentAction == "Edit")
        {
            var commentID = commentResult[0].getAttribute("CommentID");
            var creationDate = commentResult[0].getAttribute("CreationDate");
            var modifiedDate = commentResult[0].getAttribute("ModifiedDate");

            this._activeCommentControl._updateComment(commentID, creationDate, modifiedDate);
            this._handleUpdateActiveControl(null, true /*bCenterComment*/);
        }
        else if (commentAction == "Delete")
        {
            var commentAttrib = this._activeCommentControl._attributes;
            this._removeCommentBlock(commentAttrib.shapeRef, commentAttrib.id);
            this._handleUpdateActiveControl(null, true);
        }
        else if (commentAction == "Done")
        {
            var isDone = commentResult[0].getAttribute("Done") == "true";
            this._activeCommentControl._setDone(isDone);
            this._handleUpdateActiveControl(null, true);
        }
    },

    _handleCommitFailed: function (responseData)
    {ULSMyw:;ULSRwO:;
        var message = String.format(VisioWebAccess.Res.CommentErrorMsg, responseData.message);
        var bRetry = confirm(message);

        // if active control is edit control, set the focus back to the edit box.
        if (bRetry && this._activeCommentControl != null)
        {
            this._activeCommentControl._setFocusOnText();
            this._updateNewCommentState();
        }
        else
        {
            this._activeCommentControl._restoreText();
            this._handleUpdateActiveControl(null, false /*bCenterComment*/);
        }
    },

    // =================================================================================================

    _closeEditorHandler: function (eventElement)
    {ULSMyw:;ULSRwO:;
        if (this._activeCommentControl != null)
        {
            this._handleUpdateActiveControl(null, true /*bCenterComment*/);
        }
    },

    _closeNewEditorHandler: function (eventElement)
    {ULSMyw:;ULSRwO:;
        if (this._activeCommentControl != null)
        {
            this._handleUpdateActiveControl(null, true /*bCenterComment*/);
        }
    },

    _fitIntoView: function ()
    {ULSMyw:;ULSRwO:;
        this.moveDelta(0, 0);
        this.resizeDelta(0, 0, "SE");
    },

    _showCommentIcons: function (bShow)
    {ULSMyw:;ULSRwO:;
        var commentGroups = this._commentPartDiv.childNodes;
        for (var i = 0; i < commentGroups.length; i++)
        {
            var shapeID = commentGroups[i].getAttribute("groupShapeRef");
            this._renderingArea.showCommentIcon(shapeID, bShow, this);
        }
    },

    show: function (shapeItem)
    {ULSMyw:;ULSRwO:;
        VisioWebAccess.CommentingPane.callBaseMethod(this, 'show');
        VisioWebAccess.CommentElementAccessor._refreshCommentTextAreas(this._commentPartDiv);
        this._showCommentIcons(true);
        this._handleUpdateActiveControl(this._activeCommentControl, false);

        this._alignPaneBottom();
    },

    setFocusOnDefaultElement:function()
    {ULSMyw:;ULSRwO:;
        if (this._newCommentButton != null)
            VisioWebAccess.ScriptUtility.setActive(this._newCommentButton.get_element());
    },

    hide: function ()
    {ULSMyw:;ULSRwO:;
        VisioWebAccess.CommentingPane.callBaseMethod(this, 'hide');
        this._showCommentIcons(false);
    },

    _setReadOnly: function (isReadOnly)
    {ULSMyw:;ULSRwO:;
        this._authorInfo.isReadOnly = isReadOnly;
    },

    _getReadOnly: function ()
    {ULSMyw:;ULSRwO:;
        return this._authorInfo.isReadOnly;
    },

    loadComments: function (commentXml)
    {ULSMyw:;ULSRwO:;
        var document = null;
        if (commentXml != null && commentXml.length > 0)
            document = VisioWebAccess.ScriptUtility.createXmlDocumentFromString(commentXml);

        if (document == null)
        {
            VisioWebAccess.ScriptUtility.removeAllChildren(this._commentPartDiv);
            return;
        }

        this._commentsDictionaryByShape = {};
        this._activeCommentControl = null;

        var xPathComments = "/Comments/CommentEntry";
        var commentNodeList = VisioWebAccess.ScriptUtility.selectNodesIntoArray(document.documentElement, xPathComments);

        for (var iComment = 0; iComment < commentNodeList.length; iComment++)
        {
            var commentNode = commentNodeList[iComment];

            var name = commentNode.getAttribute("CommentID");
            var shapeRef = commentNode.getAttribute("ShapeID");
            var author = commentNode.getAttribute("Author");
            var isDone = commentNode.getAttribute("Done") == "true";
            var creationDate = commentNode.getAttribute("CreationDate");
            var modifiedDate = commentNode.getAttribute("ModifiedDate");

            var content = VisioWebAccess.ScriptUtility.getXMLInnerText(commentNode);

            var commentInfo = {
                "name": name,
                "author": author,
                "done": isDone,
                "creationDate": creationDate,
                "modifiedDate": modifiedDate,
                "content": content,
                "position": iComment
            };

            if (!this._commentsDictionaryByShape[shapeRef])
                this._commentsDictionaryByShape[shapeRef] = new Array();

            this._commentsDictionaryByShape[shapeRef].push(commentInfo);
        }

        for (shapeRef in this._commentsDictionaryByShape)
        {
            this._commentsDictionaryByShape[shapeRef].sort(this._compareCommentInGroup);
        }

        // fill out comments.
        this._updateCommentingPane();
    },

    _compareCommentInGroup: function (commentInfo1, commentInfo2)
    {ULSMyw:;ULSRwO:;
        if (commentInfo1.creationDate > commentInfo2.creationDate)
            return 1;
        else
            return -1;
    },

    _createCommentGroup: function (shapeName)
    {ULSMyw:;ULSRwO:;
        var commentGroup = this._getCommentGroup(shapeName);
        if (commentGroup == null)
        {

            commentGroup = document.createElement("div");
            commentGroup.setAttribute("groupShapeRef", shapeName);
            commentGroup.tabIndex = 0;
            commentGroup.style.display = "inline-block";

            // add comments div
            commentGroup.appendChild(document.createElement("div"));

            // add reply div
            commentGroup.appendChild(document.createElement("div"));

            var commentGroupNext = this._getNextCommentGroup(shapeName);
            if (commentGroupNext == null)
                this._commentPartDiv.appendChild(commentGroup);
            else
                this._commentPartDiv.insertBefore(commentGroup, commentGroupNext);
        }

        return commentGroup;
    },

    _getCommentsElem: function (commentGroup)
    {ULSMyw:;ULSRwO:;
        return commentGroup.childNodes[0];
    },

    _getReplyElem: function (commentGroup)
    {ULSMyw:;ULSRwO:;
        return commentGroup.childNodes[1];
    },

    _createCommentBlock: function (isComment, shapeID, isTop)
    {ULSMyw:;ULSRwO:;
        var commentBlockElem = document.createElement("div");
        if (!isComment)
            isTop = false;

        // make the element focusable.
        commentBlockElem.tabIndex = 0;

        $addHandler(commentBlockElem, 'click', this._commentClickDelegate);
        $addHandler(commentBlockElem, 'dblclick', this._commentDoubleClickDelegate);
        $addHandler(commentBlockElem, 'keydown', this._commentKeydownDelegate);

        commentBlockElem.setAttribute("divType", isComment ? "commentBlock" : "replyBlock");
        commentBlockElem.setAttribute("shapeRef", shapeID);

        return commentBlockElem;
    },

    _addCommentBlock: function (commentGroup, commentBlock)
    {ULSMyw:;ULSRwO:;
        var commentsElem = this._getCommentsElem(commentGroup);
        commentsElem.appendChild(commentBlock);
    },

    _addReplyBlock: function (commentGroup, replyBlock)
    {ULSMyw:;ULSRwO:;
        var replyElem = this._getReplyElem(commentGroup);
        if (replyElem.childNodes != null)
            replyElem.appendChild(replyBlock);
    },

    _addReplyControl: function (commentGroup, shapeID)
    {ULSMyw:;ULSRwO:;
        var replyBlock = this._createCommentBlock(false /*isComment*/, shapeID, false/*isTop*/);
        this._addReplyBlock(commentGroup, replyBlock, shapeID);
        VisioWebAccess.ReplyElementAccessor._setupReplyBlock(replyBlock);

        // put each control in a default state.
        var commentControl = new VisioWebAccess.CommentReplyControl(commentGroup, replyBlock);
        commentControl._initialize(this);
        commentControl._showDefaultState();
    },

    _indentComments: function (commentGroupDiv)
    {ULSMyw:;ULSRwO:;
        var commentsElem = this._getCommentsElem(commentGroupDiv);
        var commentBlocks = commentsElem.childNodes;

        for (var i = 0; i < commentBlocks.length; i++)
        {
            this._indentOneComment(commentBlocks[i], i == 0);
        }
    },

    _indentOneComment: function (commentBlock, isTop)
    {ULSMyw:;ULSRwO:;
        commentBlock.className = isTop ? "VwaHeadCommentBlock" : "VwaTrailCommentBlock";
    },

    _updateCommentingPane: function ()
    {ULSMyw:;ULSRwO:;
        // remove existing comments
        VisioWebAccess.ScriptUtility.removeAllChildren(this._commentPartDiv);

        for (shapeID in this._commentsDictionaryByShape)
        {
            var commentGroup = this._createCommentGroup(shapeID);

            var commentInfoList = this._commentsDictionaryByShape[shapeID];
            for (var i = 0; commentInfoList && i < commentInfoList.length; i++)
            {
                // setup layout of comment.
                var commentBlock = this._createCommentBlock(true /*isComment*/, shapeID, i == 0);
                this._addCommentBlock(commentGroup, commentBlock);
                var commentInfo = commentInfoList[i];
                VisioWebAccess.CommentElementAccessor._setupCommentBlock(commentBlock, commentInfo.name, commentInfo.author, shapeID, commentInfo.creationDate, commentInfo.modifiedDate, commentInfo.content, commentInfo.done, i == 0);

                // put each control in a default state.
                var commentControl = new VisioWebAccess.CommentControl(commentGroup, commentBlock);
                commentControl._initialize(this);
                commentControl._showDefaultState();
                var date = commentControl._dateElem != null?commentControl._dateElem.innerText:"";
                commentBlock.setAttribute("aria-label", commentInfo.author + " " + date);
            }

            if (commentInfoList.length > 0)
            {
                this._addReplyControl(commentGroup, shapeID);
            }
        }
    },

    _getCommentGroup: function (shapeName)
    {ULSMyw:;ULSRwO:;
        var targetGroup = null;

        if (shapeName != null)
        {
            var commentGroups = this._commentPartDiv.childNodes;
            for (var i = 0; i < commentGroups.length; i++)
            {
                if (commentGroups[i].getAttribute("groupShapeRef") == shapeName)
                {
                    targetGroup = commentGroups[i];
                    break;
                }
            }
        }

        return targetGroup;
    },

    _getNextCommentGroup: function (shapeID)
    {ULSMyw:;ULSRwO:;
        var targetGroup = null;

        // if shapeID is default, then display on the top.
        if (shapeID == VisioWebAccess.CommentingPane.defaultShapeID)
        {
            if (this._commentPartDiv.childNodes.length == 0)
                return null;
            else
                this._commentPartDiv.childNodes[0];
        }

        var commentGroups = this._commentPartDiv.childNodes;
        for (var i = 0; i < commentGroups.length; i++)
        {
            var currentShapeID = commentGroups[i].getAttribute("groupShapeRef")
            if (currentShapeID != VisioWebAccess.CommentingPane.defaultShapeID &&
                parseInt(currentShapeID) > parseInt(shapeID))
            {
                targetGroup = commentGroups[i];
                break;
            }
        }

        return targetGroup;
    },

    _getCommentBlockFromGroup: function (commentGroupElem, commentID)
    {ULSMyw:;ULSRwO:;
        var targetCommentBlock = null;
        var commentsElem = this._getCommentsElem(commentGroupElem);

        if (commentsElem != null)
        {
            var commentBlocks = commentsElem.childNodes;
            for (var i = 0; i < commentBlocks.length; i++)
            {
                if (commentBlocks[i].getAttribute("CommentID") == commentID)
                {
                    targetCommentBlock = commentBlocks[i];
                    break;
                }
            }
        }

        return targetCommentBlock;
    },

    _getCommentGroupFromBlock: function (commentBlockElem)
    {ULSMyw:;ULSRwO:;
        return commentBlockElem.parentNode.parentNode;
    },

    _getCommentBlock: function (shapeRef, commentID)
    {ULSMyw:;ULSRwO:;
        var commentGroupDiv = this._getCommentGroup(shapeRef);
        return this._getCommentBlockFromGroup(commentGroupDiv, commentID);
    },

    _getCommentBlockOfIndex: function (shapeRef, index)
    {ULSMyw:;ULSRwO:;
        var commentGroupDiv = this._getCommentGroup(shapeRef);
        var commentsElem = this._getCommentsElem(commentGroupDiv);
        return commentsElem.childNodes[0];
    },

    _getCommentBlockFromEventTarget: function (subElement)
    {ULSMyw:;ULSRwO:;
        while (subElement && (subElement.getAttribute("divType") != "commentBlock" && subElement.getAttribute("divType") != "replyBlock"))
        {
            subElement = subElement.parentNode;
        }

        return subElement;
    },

    _getActionControlFromBlock: function (commentBlockElem)
    {ULSMyw:;ULSRwO:;
        var commentGroupElem = this._getCommentGroupFromBlock(commentBlockElem);

        var commentControl = null;
        if (commentBlockElem.getAttribute("divType") == "commentBlock")
        {
            commentControl = new VisioWebAccess.CommentActionControl(commentGroupElem, commentBlockElem);
            commentControl._initialize(this);
        }
        else if (commentBlockElem.getAttribute("divType") == "replyBlock")
        {
            commentControl = new VisioWebAccess.CommentReplyControl(commentGroupElem, commentBlockElem);
            commentControl._initialize(this, this._authorInfo.name, commentBlockElem.getAttribute("shapeRef"));
        }

        return commentControl;
    },

    _removeCommentBlock: function (shapeRef, commentID)
    {ULSMyw:;ULSRwO:;
        var commentGroupDiv = this._getCommentGroup(shapeRef);
        var commentsElem = this._getCommentsElem(commentGroupDiv);
        commentsElem.removeChild(this._getCommentBlockFromGroup(commentGroupDiv, commentID));

        if (commentsElem.childNodes.length == 0)
        {
            this._renderingArea.showCommentIcon(commentGroupDiv.getAttribute("groupShapeRef"), false, this);
            this._commentPartDiv.removeChild(commentGroupDiv);
        }
        else
        {
            // reindent the group
            this._indentComments(commentGroupDiv);
        }
    }
}

VisioWebAccess.CommentingPane.registerClass('VisioWebAccess.CommentingPane', VisioWebAccess.Frame);
 
//!-----------------------------------------------------------------------
//! Copyright (C) Microsoft Corporation. All rights reserved.
//!-----------------------------------------------------------------------
//! CommentManager.js
//! Microsoft Office Visio Web Access CommentControls.

Type.registerNamespace("VisioWebAccess");

// ============================
// VisioWebAccess.CommentElementAccessor
//
// has knowledge about commentblock html structure.
// responsible for get/set of elements
//
// ============================

VisioWebAccess.CommentElementAccessor = function ()
{
}

VisioWebAccess.CommentElementAccessor.highlightTextColor = "#252525";
VisioWebAccess.CommentElementAccessor.dehighlightTextColor = "#646464";
VisioWebAccess.CommentElementAccessor.highlightGroupBorder = "1px solid #378ced";
VisioWebAccess.CommentElementAccessor.dehighlightGroupBorder = "1px solid transparent";

// extract information about the comment block.
VisioWebAccess.CommentElementAccessor._extractAttributes = function (commentControlElem)
{ULSMyw:;ULSRwO:;
    var attributes = 
    {
        "id": commentControlElem.getAttribute("CommentID"),
        "shapeRef": commentControlElem.getAttribute("ShapeRef"),
        "isDone": VisioWebAccess.ScriptUtility.getBooleanAttribute(commentControlElem, "IsDone"),
        "creationDate": commentControlElem.getAttribute("creationDate"),
        "modifiedDate": commentControlElem.getAttribute("modifiedDate"),
        "isTopLevel": VisioWebAccess.ScriptUtility.getBooleanAttribute(commentControlElem, "IsTopLevel")
    };

    return attributes;
}

// extract functions below returns a reference to dynamic elements in the comment block
// since the structure of comment block is explicit to this accessor object, the indices 
// to location of these elements are hard-coded. When structure of the block change, 
// ensure to update these indices to repoint to the same element.

VisioWebAccess.CommentElementAccessor._extractContent = function (commentControlElem)
{ULSMyw:;ULSRwO:;
    var tableRows = commentControlElem.getElementsByTagName("tr");
    var xmlContentRow = tableRows[1];
    return xmlContentRow.getElementsByTagName("textarea")[0];
}



VisioWebAccess.CommentElementAccessor.TextAreaMinHeight = 16;
VisioWebAccess.CommentElementAccessor.TextAreaMaxHeight = 160;

VisioWebAccess.CommentElementAccessor._adjustTextAreaSize = function (commentTextArea)
{ULSMyw:;ULSRwO:;
    var height = VisioWebAccess.ScriptUtility.getTextAreaScrollHeight(commentTextArea);
    if (height < VisioWebAccess.CommentElementAccessor.TextAreaMinHeight)
        height = VisioWebAccess.CommentElementAccessor.TextAreaMinHeight;
    else if (height > VisioWebAccess.CommentElementAccessor.TextAreaMaxHeight)
        height = VisioWebAccess.CommentElementAccessor.TextAreaMaxHeight;

    commentTextArea.style.height = height + "px";
}

VisioWebAccess.CommentElementAccessor._refreshCommentTextAreas = function (commentingPaneElem)
{ULSMyw:;ULSRwO:;
    var commentAreas = commentingPaneElem.getElementsByTagName("textarea");
    for (var i = 0; i < commentAreas.length; i++)
    {
        this._adjustTextAreaSize(commentAreas[i]);
    }
}

VisioWebAccess.CommentElementAccessor._extractHeader = function (commentControlElem)
{ULSMyw:;ULSRwO:;
    var tableRows = commentControlElem.getElementsByTagName("tr");
    return tableRows[0];
}

VisioWebAccess.CommentElementAccessor._extractCollapse = function (headerElem)
{ULSMyw:;ULSRwO:;
    return headerElem.childNodes[0];
}

VisioWebAccess.CommentElementAccessor._extractAuthor = function (headerElem)
{ULSMyw:;ULSRwO:;
    return headerElem.childNodes[1].childNodes[0];
}

VisioWebAccess.CommentElementAccessor._extractDate = function (headerElem)
{ULSMyw:;ULSRwO:;
    return headerElem.childNodes[2].childNodes[0];
}

VisioWebAccess.CommentElementAccessor._extractDeleteButton = function (headerElem)
{ULSMyw:;ULSRwO:;
    return headerElem.childNodes[3].childNodes[0];
}


VisioWebAccess.CommentElementAccessor._extractContentRow = function (commentControlElem)
{ULSMyw:;ULSRwO:;
    var tableRows = commentControlElem.getElementsByTagName("tr");
    return tableRows[1];
}

VisioWebAccess.CommentElementAccessor._extractButtonsRow = function (commentControlElem)
{ULSMyw:;ULSRwO:;
    var tableRows = commentControlElem.getElementsByTagName("tr");
    return tableRows[2];
}

VisioWebAccess.CommentElementAccessor._extractButtons = function (commentControlElem)
{ULSMyw:;ULSRwO:;
    var tableRows = commentControlElem.getElementsByTagName("tr");
    var buttonsTR = tableRows[2].childNodes[1].childNodes[0].childNodes[0].childNodes[0];

    return buttonsTR;
}

// writes the heading of the comment block.
VisioWebAccess.CommentElementAccessor._writeHeader = function (headerElem, isDone, author)
{ULSMyw:;ULSRwO:;
    var authorTD = VisioWebAccess.CommentElementAccessor._extractAuthor(headerElem);
    VisioWebAccess.ScriptUtility.setInnerText(authorTD, author);
}

// sets up default button placeholder.
VisioWebAccess.CommentElementAccessor._setDefaultButtons = function (buttonsElem)
{ULSMyw:;ULSRwO:;
    VisioWebAccess.ScriptUtility.removeAllChildren(buttonsElem)

    // inner table for commit buttons
    var subButtonsTable = document.createElement("table");
    var subButtonsTBody = document.createElement("tbody");
    var subButtonsTR = document.createElement("tr");

    // construct hierarchy.
    buttonsElem.appendChild(subButtonsTable);
    subButtonsTable.appendChild(subButtonsTBody);
    subButtonsTBody.appendChild(subButtonsTR);
}

VisioWebAccess.CommentElementAccessor._writeAttributes = function (commentControlElem, attributes)
{ULSMyw:;ULSRwO:;
    if (attributes.id != null)
        commentControlElem.setAttribute("CommentID", attributes.id);

    if (attributes.shapeRef != null)
        commentControlElem.setAttribute("ShapeRef", attributes.shapeRef);

    if (attributes.isDone != null)
        VisioWebAccess.ScriptUtility.setBooleanAttribute(commentControlElem, "IsDone", attributes.isDone);

    if (attributes.creationDate != null)
        commentControlElem.setAttribute("creationDate", attributes.creationDate);

    if (attributes.modifiedDate != null)
        commentControlElem.setAttribute("modifiedDate", attributes.modifiedDate);

    if (attributes.isTopLevel != null)
        VisioWebAccess.ScriptUtility.setBooleanAttribute(commentControlElem, "IsTopLevel", attributes.isTopLevel);
}

// creates comment action buttons
VisioWebAccess.CommentElementAccessor._createButtonElement = function (styleClass, buttonUrl, caption, tooltip)
{ULSMyw:;ULSRwO:;
    var buttonDiv = document.createElement("div");
    buttonDiv.className = styleClass;
    buttonDiv.setAttribute("name", caption);
    buttonDiv.setAttribute("title", tooltip);
    buttonDiv.setAttribute("role", "button");

    buttonDiv.innerHTML = String.format("<IMG src=\"{0}\"/><SPAN>{1}</SPAN>", buttonUrl, caption);

    return buttonDiv;
}

// generates full comment block without dynamic contents.
VisioWebAccess.CommentElementAccessor.createCommentNullState = function ()
{ULSMyw:;ULSRwO:;
    var commentTable = document.createElement("table");         // <table>
    var commentBody = document.createElement("tbody");          //   <tbody>
    var headerTR = document.createElement("tr");                //
    var collapseTD = document.createElement("td");
    var authorTD = document.createElement("td");
    var authorDiv = document.createElement("div");
    var dateTD = document.createElement("td");
    var dateDiv = document.createElement("div");
    var deleteButtonTD = document.createElement("td");
    var deleteButton = this._createButtonElement("VwaToolbarButton VwaCommentDelete", VisioWebAccess.Constants.allImagesUrl, "", VisioWebAccess.Res.CommentDeleteButtonToolTip);
    var contentTR = document.createElement("tr");
    var contentTD = document.createElement("td");
    var contentTextArea = document.createElement("textarea");

    // construct hierarchy
    commentTable.appendChild(commentBody);
    commentBody.appendChild(headerTR);
    commentBody.appendChild(contentTR);
    headerTR.appendChild(collapseTD);
    collapseTD.rowSpan = 2;
    collapseTD.style.verticalAlign = "top";
    headerTR.appendChild(authorTD);
    headerTR.appendChild(dateTD);
    headerTR.appendChild(deleteButtonTD);
    authorTD.appendChild(authorDiv);
    dateTD.appendChild(dateDiv);
    deleteButtonTD.appendChild(deleteButton);
    contentTR.appendChild(contentTD);
    contentTD.colSpan = "3";
    contentTD.appendChild(contentTextArea);

    // set static styles
    commentTable.className = "VwaCommentBlock";
    headerTR.className = "VwaCommentHeader";
    collapseTD.id = "VwaCommentCollapse";
    authorTD.id = "VwaCommentAuthor";
    dateTD.id = "VwaCommentDate";
    authorDiv.id = "VwaCommentAuthor";
    dateDiv.id = "VwaCommentDate";
    deleteButtonTD.id = "CommentDeleteButton";
    deleteButton.style.display = "none";
    contentTextArea.className = "VwaCommentTextAreaReadOnly";
    contentTextArea.readOnly = true;

    return commentTable;
}

VisioWebAccess.CommentElementAccessor._setDoneState = function (commentControlElem, isDone)
{ULSMyw:;ULSRwO:;
    var contentRow = this._extractContentRow(commentControlElem)
    if (isDone)
    {
        contentRow.style.display = "none";
    }
    else
    {
        contentRow.style.display = "";
    }
}

// writes commentblock with given information
VisioWebAccess.CommentElementAccessor._setupCommentBlock = function (commentBlockDiv, id, author, shapeRef, creationDate, modifiedDate, content, isDone, isTopLevel)
{ULSMyw:;ULSRwO:;
    var attributes =
    {
        "id": id,
        "shapeRef": shapeRef,
        "isDone": isDone,
        "creationDate": creationDate,
        "modifiedDate": modifiedDate,
        "isTopLevel": isTopLevel
    };
    this._writeAttributes(commentBlockDiv, attributes);

    // get the comment frame
    var commentTable = this.createCommentNullState();
    commentTable.className = "VwaCommentBlock";
    commentBlockDiv.appendChild(commentTable);

    // fill in heading information
    var commentHeadingRow = this._extractHeader(commentBlockDiv);
    this._writeHeader(commentHeadingRow, isDone, author);

    // fill in content
    var contentTD = this._extractContent(commentBlockDiv);
    VisioWebAccess.ScriptUtility.setInnerText(contentTD, content);

    this._setDoneState(commentBlockDiv, isDone);
}

VisioWebAccess.CommentElementAccessor.registerClass("VisioWebAccess.CommentElementAccessor");



// ============================
// VisioWebAccess.CommentControl
//
// base class for comment controls
//
// ============================

VisioWebAccess.CommentControl = function (commentGroupElem, commentElem)
{ULSMyw:;ULSRwO:;
    this._groupElem = commentGroupElem;
    this._commentControlElem = commentElem;
    this._attributes = null;
    this._headerElem = null;
    this._authorElem = null;
    this._dateElem = null;
    this._deleteButtonElem = null;
    this._contentElem = null;
    this._actionOwner = null;
    this._blurDelegate = null;
    this._keyupDelegate = null;
    this._isEditOnClick = false;
}

VisioWebAccess.CommentControl.SecondsInDay = 86400;
VisioWebAccess.CommentControl.SecondsInHour = 3600;
VisioWebAccess.CommentControl.SecondsInMinute = 60;

VisioWebAccess.CommentControl.prototype =
{
    // initialize all dynamic elements
    _initialize: function (actionOwner)
    {ULSMyw:;ULSRwO:;
        this._actionOwner = actionOwner;
        this._attributes = VisioWebAccess.CommentElementAccessor._extractAttributes(this._commentControlElem);
        this._headerElem = VisioWebAccess.CommentElementAccessor._extractHeader(this._commentControlElem);
        this._collapseElem = VisioWebAccess.CommentElementAccessor._extractCollapse(this._headerElem);
        this._authorElem = VisioWebAccess.CommentElementAccessor._extractAuthor(this._headerElem);
        this._dateElem = VisioWebAccess.CommentElementAccessor._extractDate(this._headerElem);
        this._deleteButtonElem = VisioWebAccess.CommentElementAccessor._extractDeleteButton(this._headerElem);
        this._contentElem = VisioWebAccess.CommentElementAccessor._extractContent(this._commentControlElem);
    },

    _getAuthor: function ()
    {ULSMyw:;ULSRwO:;
        return VisioWebAccess.ScriptUtility.getInnerText(this._authorElem);
    },

    _refreshHeading: function ()
    {ULSMyw:;ULSRwO:;
        VisioWebAccess.CommentElementAccessor._writeHeader(this._headerElem, this._attributes.isDone, VisioWebAccess.ScriptUtility.getInnerText(this._authorElem));
    },

    _fixMargin: function ()
    {ULSMyw:;ULSRwO:;
        this._commentControlElem.className = this._isTop() ? "VwaHeadCommentBlock" : "VwaTrailCommentBlock";
        this._authorElem.id = this._isTop() ? "VwaCommentAuthorLong" : "VwaCommentAuthor";
    },

    _adjustTextAreaSize: function ()
    {ULSMyw:;ULSRwO:;
        VisioWebAccess.CommentElementAccessor._adjustTextAreaSize(this._contentElem);
    },

    _showDefaultState: function ()
    {ULSMyw:;ULSRwO:;
        this._refreshHeading();
        this._showDate();
        this._dehighlight();
        this._fixMargin();
        this._adjustTextAreaSize()
    },

    _updateAttributes: function ()
    {ULSMyw:;ULSRwO:;
        VisioWebAccess.CommentElementAccessor._writeAttributes(this._commentControlElem, this._attributes);
    },

    _isTop: function ()
    {ULSMyw:;ULSRwO:;
        return this._attributes.isTopLevel;
    },

    // they are acting on same comment
    _onSameComment: function (other)
    {ULSMyw:;ULSRwO:;
        return other != null &&
               this._attributes.id == other._attributes.id &&
               this._attributes.shapeRef == other._attributes.shapeRef &&
               this._attributes.isTopLevel == other._attributes.isTopLevel &&
               this._attributes.isDone == other._attributes.isDone &&
               this._attributes.creationDate == other._attributes.creationDate &&
               this._attributes.modifiedDate == other._attributes.modifiedDate;
    },

    _highlight: function (showBorder)
    {ULSMyw:;ULSRwO:;
        this._highlightGroup(showBorder);
        this._highlightBlock(showBorder);
    },

    _dehighlight: function (showBorder)
    {ULSMyw:;ULSRwO:;
        this._dehighlightGroup(showBorder);
        this._dehighlightBlock(showBorder);
    },

    _highlightBlock: function (showBorder)
    {ULSMyw:;ULSRwO:;
        this._authorElem.style.color = VisioWebAccess.CommentElementAccessor.highlightTextColor;
        this._contentElem.style.color = VisioWebAccess.CommentElementAccessor.highlightTextColor;
        this._dateElem.style.color = VisioWebAccess.CommentElementAccessor.highlightTextColor;
    },

    _dehighlightBlock: function ()
    {ULSMyw:;ULSRwO:;
        this._authorElem.style.color = VisioWebAccess.CommentElementAccessor.dehighlightTextColor;
        this._contentElem.style.color = VisioWebAccess.CommentElementAccessor.dehighlightTextColor;
        this._dateElem.style.color = VisioWebAccess.CommentElementAccessor.dehighlightTextColor;
        this._authorElem.title = VisioWebAccess.ScriptUtility.getInnerText(this._authorElem);
    },

    _highlightGroup: function (showBorder)
    {ULSMyw:;ULSRwO:;
        this._groupElem.className = "VwaCommentGroupActive";
    },

    _dehighlightGroup: function ()
    {ULSMyw:;ULSRwO:;
        this._groupElem.className = "VwaCommentGroupInActive";
    },

    _setFocusOnText: function ()
    {ULSMyw:;ULSRwO:;
        VisioWebAccess.ScriptUtility.focusOnText(this._contentElem);
    },

    _setFocus: function ()
    {ULSMyw:;ULSRwO:;
        this._commentControlElem.focus();
    },

    _isEditing: function ()
    {ULSMyw:;ULSRwO:;
        return !this._contentElem.readOnly;
    },

    _initializeTextHandlers: function (fInt)
    {ULSMyw:;ULSRwO:;
        if (this._contentElem != null && this._actionOwner != null)
        {
            if (fInt)
            {
                if (this._blurDelegate == null)
                    this._blurDelegate = Function.createDelegate(this._actionOwner, this._actionOwner._commitAddHandler);

                $addHandler(this._contentElem, "blur", this._blurDelegate);

                if (this._keyupDelegate == null)
                    this._keyupDelegate = Function.createDelegate(this, this._adjustTextAreaSize);

                $addHandler(this._contentElem, "keyup", this._keyupDelegate);
            }
            else
            {
                if (this._blurDelegate != null)
                    $removeHandler(this._contentElem, "blur", this._blurDelegate);

                if (this._keyupDelegate != null)
                    $removeHandler(this._contentElem, "keyup", this._keyupDelegate);
            }
        }
    },

    _enterEditMode: function (fEdit)
    {ULSMyw:;ULSRwO:;
        // if we are reentering same edit mode skip this code.
        if (!this._contentElem.readOnly && fEdit || this._contentElem.readOnly && !fEdit)
            return;

        this._contentElem.readOnly = !fEdit;
        this._contentElem.className = fEdit ? "VwaCommentTextAreaEditing" : "VwaCommentTextAreaReadOnly";
        this._contentElem.setAttribute("aria-readonly", !fEdit);

        // if going into edit mode, set focus to the textarea.
        if (fEdit)
            this._setFocusOnText();
        else    // if not, set the focus out.
            this._commentControlElem.focus();

        this._initializeTextHandlers(fEdit);

        // record initial comment so it can be compared at commit.
        this._initialComment = this._getComment();
    },

    _restoreText: function ()
    {ULSMyw:;ULSRwO:;
        this._setComment(this._initialComment);
    },

    _hasCommentChanged: function ()
    {ULSMyw:;ULSRwO:;
        return (this._initialComment != this._getComment());
    },

    _setComment: function (comment)
    {ULSMyw:;ULSRwO:;
        this._contentElem.value = comment;
    },

    _getComment: function ()
    {ULSMyw:;ULSRwO:;
        return this._contentElem.value;
    },

    _isCommentEmpty: function ()
    {ULSMyw:;ULSRwO:;
        return this._getComment() == "";
    },

    _updateComment: function (id, creationDate, modifiedDate)
    {ULSMyw:;ULSRwO:;
        this._attributes.id = id;
        this._attributes.creationDate = creationDate;
        this._attributes.modifiedDate = modifiedDate;
        this._initialComment = this._getComment();
    },

    _parseEmbededDateTime: function ()
    {ULSMyw:;ULSRwO:;
        var tokens = this._attributes.creationDate.split("T");
        var rawDateString = tokens[0];
        var rawTimeString = tokens[1];

        var dateTokens = rawDateString.split("-");
        var year = dateTokens[0];
        var month = dateTokens[1];
        var day = dateTokens[2];

        var timeTokens = rawTimeString.split(":");
        var hours = timeTokens[0];
        var minutes = timeTokens[1];
        var seconds = timeTokens[2];

        // subtract month by 1, because it is 0 - 11.
        var dateComment = new Date(year, month - 1, day, hours, minutes, seconds, 0);

        var dateNow = new Date();
        var gmtMilliSeconds = -dateNow.getTimezoneOffset() * 60 * 1000;

        return new Date(+dateComment + gmtMilliSeconds);
    },

    _showDate: function ()
    {ULSMyw:;ULSRwO:;
        var dateComment = this._parseEmbededDateTime();
        var dateNow = new Date();

        var totalSeconds = parseInt((dateNow.getTime() - dateComment.getTime()) / 1000.0);

        var displayDate;
        if (totalSeconds < VisioWebAccess.CommentControl.SecondsInMinute)        // less than 1 minute
        {
            displayDate = VisioWebAccess.Res.CommentUnderOneMiniute;
        }
        else if (totalSeconds < 2 * VisioWebAccess.CommentControl.SecondsInMinute)   // less than 2 minutes
        {
            displayDate = VisioWebAccess.Res.CommentOneMiniute;
        }
        else if (totalSeconds < VisioWebAccess.CommentControl.SecondsInHour)     // less than 1 hour
        {
            displayDate = String.format(VisioWebAccess.Res.CommentUnderOneHourFmt, parseInt(totalSeconds / VisioWebAccess.CommentControl.SecondsInMinute));
        }
        else if (totalSeconds < VisioWebAccess.CommentControl.SecondsInDay && dateNow.getDay() != dateComment.getDay())    // less than 24 hours but different days
        {
            displayDate = VisioWebAccess.Res.CommentYesterday;
        }
        else if (totalSeconds < 2 * VisioWebAccess.CommentControl.SecondsInHour)     // less than 2 hours
        {
            displayDate = VisioWebAccess.Res.CommentOneHour;
        }
        else if (totalSeconds < VisioWebAccess.CommentControl.SecondsInDay)      // less than 1 day
        {
            displayDate = String.format(VisioWebAccess.Res.CommentUnderOneDay, parseInt(totalSeconds / VisioWebAccess.CommentControl.SecondsInHour));
        }
        else if (totalSeconds < 2 * VisioWebAccess.CommentControl.SecondsInDay)      // less than 2 days
        {
            // it is between 24 and 48 hrs old. That can be yesterday or 2 days ago.
            displayDate = VisioWebAccess.Res.CommentYesterday;
            var secondsMoreThanOneDay = totalSeconds - VisioWebAccess.CommentControl.SecondsInDay;
            var secondsIntoToday = dateNow.getHours() * VisioWebAccess.CommentControl.SecondsInHour + dateNow.getMinutes() * VisioWebAccess.CommentControl.SecondsInMinute + dateNow.getSeconds();

            if (secondsMoreThanOneDay > secondsIntoToday)
            {
                displayDate = dateComment.localeFormat("dddd");
            }
        }
        else if (totalSeconds < 6 * VisioWebAccess.CommentControl.SecondsInDay)      // less than 6 days
        {
            displayDate = dateComment.localeFormat("dddd");
        }
        else
        {
            displayDate = dateComment.localeFormat(Sys.CultureInfo.CurrentCulture.dateTimeFormat.ShortDatePattern);
        }

        VisioWebAccess.ScriptUtility.setInnerText(this._dateElem, displayDate);
    }
}

VisioWebAccess.CommentControl._isEditControl = function (control)
{ULSMyw:;ULSRwO:;
    return (control instanceof VisioWebAccess.CommentActionControl || 
            control instanceof VisioWebAccess.NewCommentControl ||
            control instanceof VisioWebAccess.CommentReplyControl);
}

VisioWebAccess.CommentControl._isNewCommentControl = function (control)
{ULSMyw:;ULSRwO:;
    return (control instanceof VisioWebAccess.NewCommentControl);
}

VisioWebAccess.CommentControl._isReplyCommentControl = function (control)
{ULSMyw:;ULSRwO:;
    return (control instanceof VisioWebAccess.CommentReplyControl);
}

VisioWebAccess.CommentControl.registerClass("VisioWebAccess.CommentControl");


// ============================
// VisioWebAccess.CommentActionControl
//
// comment editor control, handles actions to Add, Reply, Delete
//
// ============================

VisioWebAccess.CommentActionControl = function (commentGroupElem, commentElem)
{ULSMyw:;ULSRwO:;
    var e = Function._validateParams(arguments, [
        { name: "commentGroupElem", mayBeNull: false, domElement: true },
        { name: "commentElem", mayBeNull: false, domElement: true }
    ]);
    if (e) throw e;

    VisioWebAccess.CommentActionControl.initializeBase(this, [commentGroupElem, commentElem]);

    this._isEditorMode = false;

    this._deleteButton = null;
    this._collapseButton = null;

    this._initialComment = "";
}


VisioWebAccess.CommentActionControl.prototype =
{
    // activates control.
    _activate: function ()
    {ULSMyw:;ULSRwO:;
        this._showCollapseButton(this._attributes.isDone);
        this._showDeleteButton();
        if (!this._attributes.isDone)
        {
            this._highlight(true);
        }

        this._initializeHandlers();
        this._isEditorMode = false;

        // ensure focus is not set to textarea.
        this._commentControlElem.focus();
    },

    // called when the control needs to become inactive.
    _deactivate: function ()
    {ULSMyw:;ULSRwO:;
        this._updateAttributes();
        this._showDefaultState();
        this._hideDeleteButton();
        this._hideCollapseButton();
        this._enterEditMode(false);
    },

    _initializeHandlers: function ()
    {ULSMyw:;ULSRwO:;
        if (this._deleteButton != null)
        {
            this._deleteButton.get_events().addHandler("buttonclick", Function.createDelegate(this._actionOwner, this._actionOwner._deleteHandler));
        }

        if (this._collapseButton != null)
        {
            this._collapseButton.get_events().addHandler("buttonclick", Function.createDelegate(this._actionOwner, this._actionOwner._doneHandler));
        }
    },

    _getDeleteButton: function ()
    {ULSMyw:;ULSRwO:;
        if (this._deleteButton == null)
        {
            this._deleteButton = new VisioWebAccess.Button(this._deleteButtonElem);
            this._deleteButton.initialize();
        }

        return this._deleteButton;
    },

    _showDeleteButton: function ()
    {ULSMyw:;ULSRwO:;
        var deleteButton = this._getDeleteButton();
        deleteButton.set_visible(true);
    },

    _hideDeleteButton: function ()
    {ULSMyw:;ULSRwO:;
        var deleteButton = this._getDeleteButton();
        deleteButton.set_visible(false);
        this._deleteButton.dispose();
        this._deleteButton = null;
    },

    _createCollapseButton: function (isDone)
    {ULSMyw:;ULSRwO:;
        var style = isDone ? "VwaCommentExpand" : "VwaCommentCollapse";
        var toolTip = isDone ? VisioWebAccess.Res.CommentExpand : VisioWebAccess.Res.CommentCollapse;
        var buttonElement = VisioWebAccess.CommentElementAccessor._createButtonElement("VwaCollapseButton " + style, VisioWebAccess.Constants.allImagesUrl, "", toolTip);
        this._collapseButton = new VisioWebAccess.Button(buttonElement);
        this._collapseButton.initialize();
        return buttonElement;
    },

    // if isDone is true, show collapse button, otherwise show expand button.
    _showCollapseButton: function (isDone)
    {ULSMyw:;ULSRwO:;
        if (this._collapseElem != null)
            VisioWebAccess.ScriptUtility.removeAllChildren(this._collapseElem);

        this._collapseElem.appendChild(this._createCollapseButton(isDone));
        this._collapseButton.set_visible(true);
    },

    _hideCollapseButton: function ()
    {ULSMyw:;ULSRwO:;
        if (this._collapseElem != null)
            VisioWebAccess.ScriptUtility.removeAllChildren(this._collapseElem);
    },

    _setDone: function (isDone)
    {ULSMyw:;ULSRwO:;
        this._attributes.isDone = isDone;
        this._showCollapseButton(this._attributes.isDone);
        VisioWebAccess.CommentElementAccessor._setDoneState(this._commentControlElem, this._attributes.isDone);
    }
}

VisioWebAccess.CommentActionControl.registerClass("VisioWebAccess.CommentActionControl", VisioWebAccess.CommentControl);


// ============================
// VisioWebAccess.NewCommentControl
//
// comment editor control, handles actions to Add, Reply, Delete

//
// ============================

VisioWebAccess.NewCommentControl = function (commentGroupElem, commentElem)
{ULSMyw:;ULSRwO:;
    var e = Function._validateParams(arguments, [
        { name: "commentGroupElem", mayBeNull: false, domElement: true },
        { name: "commentElem", mayBeNull: false, domElement: true }
    ]);
    if (e) throw e;

    VisioWebAccess.NewCommentControl.initializeBase(this, [commentGroupElem, commentElem]);

    this._initialComment = "";
}

VisioWebAccess.NewCommentControl.prototype =
{
    _initialize: function (actionOwner, isTop, author, shapeRef)
    {ULSMyw:;ULSRwO:;
        this._commentControlElem.appendChild(VisioWebAccess.CommentElementAccessor.createCommentNullState());
        VisioWebAccess.NewCommentControl.callBaseMethod(this, '_initialize', [actionOwner]);
        this._setComment("");

        this._attributes.done = false;
        this._attributes.shapeRef = shapeRef;
        this._attributes.isTopLevel = isTop;
        this._attributes.id = "-1";

        this._updateAttributes();
        VisioWebAccess.ScriptUtility.setInnerText(this._authorElem, author);
    },

    _activate: function ()
    {ULSMyw:;ULSRwO:;
        if (!this._attributes.isDone)
        {
            this._highlight(true);
            this._enterEditMode(true);
        }
    },

    _deactivate: function ()
    {ULSMyw:;ULSRwO:;
        if (!this._isCommentEmpty())
        {
            this._updateAttributes();
            this._showDefaultState();
            this._enterEditMode(false);
        }
    }
}

VisioWebAccess.NewCommentControl.registerClass("VisioWebAccess.NewCommentControl", VisioWebAccess.CommentControl);

// ============================
// VisioWebAccess.ReplyElementAccessor
//
// DOM accessor for reply edit control.
//
// ============================

VisioWebAccess.ReplyElementAccessor = function ()
{
}

// extract functions below returns a reference to dynamic elements in the comment block
// since the structure of comment block is explicit to this accessor object, the indices 
// to location of these elements are hard-coded. When structure of the block change, 
// ensure to update these indices to repoint to the same element.

VisioWebAccess.ReplyElementAccessor._extractContent = function (replyControlElem)
{ULSMyw:;ULSRwO:;
    return replyControlElem.getElementsByTagName("textarea")[0];
}

// writes commentblock with given information
VisioWebAccess.ReplyElementAccessor._setupReplyBlock = function (replyBlockDiv)
{ULSMyw:;ULSRwO:;
    var contentTextArea = document.createElement("textarea");
    replyBlockDiv.appendChild(contentTextArea);
    contentTextArea.tabIndex = 0;

    replyBlockDiv.className = "VwaReplyBlock";
    contentTextArea.className = "VwaReplyBlockReadOnly";
    contentTextArea.readOnly = true;
    contentTextArea.setAttribute("aria-readonly", "false");
    replyBlockDiv.setAttribute("aria-label", VisioWebAccess.Res.CommentReplyTextAreaText);
}

// ============================
// VisioWebAccess.CommentReplyControl
//
// base class for comment controls
//
// ============================

VisioWebAccess.CommentReplyControl = function (commentGroupElem, replyElem)
{ULSMyw:;ULSRwO:;
    var e = Function._validateParams(arguments, [
        { name: "commentGroupElem", mayBeNull: false, domElement: true },
        { name: "replyElem", mayBeNull: false, domElement: true }
    ]);
    if (e) throw e;

    VisioWebAccess.CommentReplyControl.initializeBase(this, [commentGroupElem, replyElem]);
}

VisioWebAccess.CommentReplyControl.prototype =
{
    _initialize: function (actionOwner, author, shapeRef)
    {ULSMyw:;ULSRwO:;
        this._isEditOnClick = true;
        this._actionOwner = actionOwner;
        this._contentElem = VisioWebAccess.ReplyElementAccessor._extractContent(this._commentControlElem);

        this._attributes =
        {
            "id": -1,
            "shapeRef": shapeRef,
            "isDone": false,
            "creationDate": "",
            "modifiedDate": "",
            "isTopLevel": false
        };
    },

    _showDefaultState: function ()
    {ULSMyw:;ULSRwO:;
        this._dehighlight(true);
        this._contentElem.className = "VwaReplyBlockReadOnly";
        this._setComment(VisioWebAccess.Res.CommentReplyTextAreaText);
        this._adjustTextAreaSize()
    },

    _highlight: function (showBorder)
    {ULSMyw:;ULSRwO:;
        this._highlightGroup(showBorder);
    },

    _dehighlight: function (showBorder)
    {ULSMyw:;ULSRwO:;
        this._dehighlightGroup(showBorder);
    },

    _enterEditMode: function (fEdit)
    {ULSMyw:;ULSRwO:;
        // if we are reentering same edit mode skip this code.
        if (!this._contentElem.readOnly && fEdit || this._contentElem.readOnly && !fEdit)
            return;

        this._contentElem.readOnly = !fEdit;

        // if going into edit mode, set focus to the textarea.
        if (fEdit)
        {
            this._setFocusOnText();
            this._contentElem.className = "VwaReplyBlockEditing";
            this._setComment("");
        }

        this._initializeTextHandlers(fEdit);

        // record initial comment so it can be compared at commit.
        this._initialComment = "";
    },

    _activate: function ()
    {ULSMyw:;ULSRwO:;
        this._highlight(true);
    },

    _deactivate: function ()
    {ULSMyw:;ULSRwO:;
        this._showDefaultState();
        this._enterEditMode(false);
    }
}

VisioWebAccess.CommentReplyControl.registerClass("VisioWebAccess.CommentReplyControl", VisioWebAccess.CommentControl);
 
Type.registerNamespace("VisioWebAccess");

VisioWebAccess.HyperlinkPane = function (element) 
{ULSMyw:;ULSRwO:;
    VisioWebAccess.HyperlinkPane.initializeBase(this, [element]);

    this._hyperlinkPrefix = "Hyperlink_";
    this._offsetWidth = 210;
    this._offsetHeight = 180;
    this._offsetHeightPerRow = 45;

    this._hyperlinksContainerElement = null;
    this._hyperlinksULElement = null;

    this._keyDownDelegate = null;
    this._hyperlinkClickDelegate = null;
    this._hyperlinkCount = 0;

    this._mouseOverDelegate = null;
    this._mouseOutDelegate = null;

    this._direction = null;
    this._shapeItem = null;
    this._selectedLink = null;
    this._left = 0;
    this._top = 0;
}

VisioWebAccess.HyperlinkPane.prototype =
{
    initialize: function()
    {ULSMyw:;ULSRwO:;
        Sys.Debug.trace("VisioWebAccess.HyperlinkPane.initialize");

        VisioWebAccess.HyperlinkPane.callBaseMethod(this, "initialize");
    },

    dispose: function()
    {ULSMyw:;ULSRwO:;
        Sys.Debug.trace("VisioWebAccess.HyperlinkPane.dispose");

        this._clearHyperlinks();

        this._hyperlinksContainerElement = null;
        this._hyperlinksULElement = null;

        this._keyDownDelegate = null;
        this._hyperlinkClickDelegate = null;

        this._mouseOverDelegate = null;
        this._mouseOutDelegate = null;

        VisioWebAccess.HyperlinkPane.callBaseMethod(this, "dispose");
    },

    updatePosition: function(x, y)
    {ULSMyw:;ULSRwO:;
        this._left = x;
        this._top = y;
    },

    update: function(shapeItem, hyperlinkItems)
    {ULSMyw:;ULSRwO:;
        if (shapeItem == null || hyperlinkItems == null || hyperlinkItems.length == 0)
        {
            return;
        }

        this._shapeItem = shapeItem;
        this._updateHyperlinks(hyperlinkItems);
        this._selectedLink = null;
        this._adjustPanePosition();
    },

    _adjustPanePosition: function ()
    {ULSMyw:;ULSRwO:;
        var parentElement = this._element.parentNode;
        var x = this._left;
        var y = this._top;

        if (x != null)
        {
            var leftMin = 0;
            var leftMax = parentElement.clientWidth - this._offsetWidth;

            if (x > leftMax)
            {
                this._element.style.left = "auto"
                this._element.style.right = String.format("{0}px", (parentElement.clientWidth - x));
            }
            else
            {
                this._element.style.left = String.format("{0}px", x);
                this._element.style.right = "auto";
            }
        }

        if (y != null)
        {
            var topMin = 0;
            var offsetHeight = Math.min(this._offsetHeight, (this._offsetHeightPerRow * this._hyperlinkCount));
            var topMax = parentElement.clientHeight - offsetHeight;

            if (y > topMax)
            {
                this._element.style.top = "auto";
                this._element.style.bottom = String.format("{0}px", (parentElement.clientHeight - y));
            }
            else
            {
                this._element.style.top = String.format("{0}px", y);
                this._element.style.bottom = "auto";
            }
        }
    },

    _initializeLayout: function()
    {ULSMyw:;ULSRwO:;
        var element = this.get_element();

        this._hyperlinksContainerElement = $get(this._makeChildID("HyperlinkContainer"), element);
        this._hyperlinksULElement = $get(this._makeChildID("HyperlinkList"), element);

        element.tabIndex = 0;
    },

    _initializeHandlers: function()
    {ULSMyw:;ULSRwO:;
        if (this._keyDownDelegate == null)
        {
            this._keyDownDelegate = Function.createDelegate(this, this._keyDownHandler);
        }

        if (this._hyperlinkClickDelegate == null)
        {
            this._hyperlinkClickDelegate = Function.createDelegate(this, this._hyperlinkClickHandler);
        }

        if (this._mouseOverDelegate == null)
        {
            this._mouseOverDelegate = Function.createDelegate(this, this._mouseOverHandler);
        }

        if (this._mouseOutDelegate == null)
        {
            this._mouseOutDelegate = Function.createDelegate(this, this._mouseOutHandler);
        }

        $addHandler(this.get_element(), "keydown", this._keyDownDelegate);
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
        var iconContainerElement = null;
        var labelContainerElement = null;
        var i = 0;

        for (i = 0; i < hyperlinkItems.length; i++)
        {
            hyperlinkDescr = hyperlinkItems[i].description;
            hyperlinkValue = hyperlinkItems[i].value;

            liElement = document.createElement("li");
            liElement.id = this._hyperlinkPrefix + i;
            liElement.className = "VwaHyperlinkListItem";
            this._hyperlinksULElement.insertBefore(liElement, null);

            anchorElement = this.createHyperlink(hyperlinkDescr, hyperlinkValue);
            liElement.insertBefore(anchorElement, null);

            iconContainerElement = this._createHyperlinkImageContainer();
            anchorElement.insertBefore(iconContainerElement, null);

            labelContainerElement = this._createHyperlinkLabel(hyperlinkDescr, hyperlinkValue);
            anchorElement.insertBefore(labelContainerElement, null);

           if (Sys.Browser.agent == Sys.Browser.InternetExplorer && Sys.Browser.version  <= 8)
            {
               var _hyperlinkPaneThis = this;
               $addHandler(anchorElement, 'click',  (function(hyperlinkValue) 
                                                       {ULSMyw:;ULSRwO:; return function() {ULSMyw:;ULSRwO:;  _hyperlinkPaneThis._hyperlinkClickHandlerforIE8(hyperlinkValue); } }
                                                    )(hyperlinkValue));
            }
            else
            { 
               $addHandler(anchorElement, 'click', this._hyperlinkClickDelegate);
            }

            $addHandler(liElement, 'mouseover', this._mouseOverHandler);
            $addHandler(liElement, 'mouseout', this._mouseOutHandler);
        }
    },

    createHyperlink: function(name, value)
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

        return hyperlinkElement;
    },

    _createHyperlinkImageContainer: function()
    {ULSMyw:;ULSRwO:;
        var iconContainerElement = document.createElement("span");

        var ltrCss = "VwaHyperlinkIconContainer";
        var rtlCss = "VwaHyperlinkIconContainer VwaHyperlinkIconContainerRtl";

        iconContainerElement.className = (this._direction == "rtl") ? rtlCss : ltrCss;

        var imageSpanElement = document.createElement("span");
        imageSpanElement.className = "VwaHyperlinkImage";
        iconContainerElement.insertBefore(imageSpanElement, null);

        var imageElement = document.createElement("img");
        imageElement.src = VisioWebAccess.Constants.allImagesUrl;
        imageSpanElement.insertBefore(imageElement, null);

        return iconContainerElement;
    },

    _createHyperlinkLabel: function(name, value)
    {ULSMyw:;ULSRwO:;
        if (value == null) { value = "" };
        if (name == null || name == "") { name = value };

        var labelElement = document.createElement("span");
        labelElement.className = "VwaHyperlinkLabelContainer";

        VisioWebAccess.ScriptUtility.setInnerText(labelElement, name);

        return labelElement;
    },

    _keyDownHandler: function (eventObject)
    {ULSMyw:;ULSRwO:;
        var preventDefault = true;

        switch (eventObject.keyCode)
        {
            case 9:
                preventDefault = this._handleTabKeyDown(eventObject);
                break;

            case 13:
                preventDefault = this._handleEnterKeyDown(eventObject);
                break;

            case 27:
                preventDefault = this._handleEscapeKeyDown(eventObject);
                break;

            case 38:
                preventDefault = this._handleUpArrowKeyDown(eventObject);
                break;

            case 40:
                preventDefault = this._handleDownArrowKeyDown(eventObject);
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

    _mouseOverHandler: function (eventObject)
    {ULSMyw:;ULSRwO:;
        eventObject.preventDefault();
        eventObject.stopPropagation();

        var focusCss = "VwaHyperlinkListItem VwaHyperlinkListItemFocus";
        if (eventObject.rawEvent.currentTarget != null)
            eventObject.rawEvent.currentTarget.className = focusCss;
        else 
            this.className = focusCss;
   },

    _mouseOutHandler: function (eventObject)
    {ULSMyw:;ULSRwO:;
        eventObject.preventDefault();
        eventObject.stopPropagation();

        var normalCss = "VwaHyperlinkListItem";
        if (eventObject.rawEvent.currentTarget  != null)
            eventObject.rawEvent.currentTarget.className = normalCss;
        else 
            this.className = normalCss;
    },

    // HyperClick Handler for IE8 Browser
    // preventDefault  alternative for IE8 is event.returnValue = false
    // stopPropagation alternative for IE8 is event.cancelBubble = true
    _hyperlinkClickHandlerforIE8: function (link)
    {ULSMyw:;ULSRwO:;
        if (link != null && link.length > 0)
        {
            VisioWebAccess.ScriptUtility.raiseEvent(this, "navigate", link);
            window.event.returnValue = false;
            window.event.cancelBubble = true;
        }
        VisioWebAccess.ScriptUtility.raiseEvent(this, "hidePopup", null, true);
    },

    _hyperlinkClickHandler: function (eventObject)
    {ULSMyw:;ULSRwO:;
        var preventDefault = false;

        var link;
        var linkElement = eventObject.rawEvent.currentTarget;

        if (linkElement != null)
        {
            link = linkElement.href;
        }
        if (link != null && link.length > 0)
        {
            VisioWebAccess.ScriptUtility.raiseEvent(this, "navigate", link);
            preventDefault = true;
        }

        VisioWebAccess.ScriptUtility.raiseEvent(this, "hidePopup", null, true);

        if (preventDefault)
        {
            eventObject.preventDefault();
            eventObject.stopPropagation();
        }
    },

    _focusNextElement: function(backwards)
    {ULSMyw:;ULSRwO:;
        var id = this._selectedLink;
        var nextId;

        if (id == null)
        {
            nextId = 0;
        }
        else if (backwards)
        {
            nextId = id - 1;
            if (nextId == -1)
            {
                nextId = this._hyperlinkCount - 1;
            }
        }
        else
        {
            nextId = id + 1;
            if (nextId == this._hyperlinkCount)
            {
                nextId = 0;
            }
        }

        if (id != null)
        {
            var curHyperlinkId = this._hyperlinkPrefix + id;
            var curElement = document.getElementById(curHyperlinkId);
            curElement.className = "VwaHyperlinkListItem";
        }

        var nextHyperlinkId = this._hyperlinkPrefix + nextId;
        var nextElement = document.getElementById(nextHyperlinkId);
        nextElement.className = "VwaHyperlinkListItem VwaHyperlinkListItemFocus";
        nextElement.scrollIntoView(false);

        this._selectedLink = nextId;
    },

    _handleUpArrowKeyDown: function (eventObject)
    {ULSMyw:;ULSRwO:;
        var preventDefault = true;

        this._focusNextElement(true);
        return preventDefault;
    },

    _handleDownArrowKeyDown: function (eventObject)
    {ULSMyw:;ULSRwO:;
        var preventDefault = true;

        this._focusNextElement(false);
        return preventDefault;
    },

    _handleTabKeyDown: function(eventObject)
    {ULSMyw:;ULSRwO:;
        var preventDefault = true;

        this._focusNextElement(eventObject.shiftKey);
        return preventDefault;
    },

    _handleEnterKeyDown: function (eventObject)
    {ULSMyw:;ULSRwO:;
        var preventDefault = false;

        if (this._selectedLink != null)
        {
            var hyperlinkId = this._hyperlinkPrefix + this._selectedLink;
            var element = document.getElementById(hyperlinkId);

            var link;
            var linkElement = element.firstElementChild;

            if (linkElement == null)
            {
                linkElement = element.children[0]; //for IE8
            }
            if (linkElement != null)
            {
                link = linkElement.href;
            }
            if (link != null && link.length > 0)
            {
                VisioWebAccess.ScriptUtility.raiseEvent(this, "navigate", link);
                preventDefault = true;
            }
        }

        VisioWebAccess.ScriptUtility.raiseEvent(this, "hidePopup", null, true);

        return preventDefault;
    },

    _handleEscapeKeyDown: function (eventObject)
    {ULSMyw:;ULSRwO:;
        var preventDefault = false;

        if (this.get_visible())
        {
            VisioWebAccess.ScriptUtility.raiseEvent(this, "hidePopup", null, true);
            preventDefault = true;
        }

        return preventDefault;
    }
}

VisioWebAccess.HyperlinkPane.registerClass('VisioWebAccess.HyperlinkPane', VisioWebAccess.Frame); 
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

    this._keyDownDelegate = null;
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
        // insert locker element at the beginning to prevent key and mouse input triggered by other element not locker
        element.insertBefore(this._lockerElement, element.firstChild); 

        this._lockerElement.style.width = String.format("{0}px", element.clientWidth);
        this._lockerElement.style.height = String.format("{0}px", element.clientHeight);

        if (!this._keyDownDelegate)
            this._keyDownDelegate = Function.createDelegate(this, this._keyDownHandler);
        if (this._lockerElement)
            $addHandler(this._lockerElement, "keydown", this._keyDownDelegate);
    },

    unlockInput: function()
    {ULSMyw:;ULSRwO:;
        if (!this._lockerElement)
            return;

        $clearHandlers(this._lockerElement);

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
    },

    _keyDownHandler: function(eventObject)
    {ULSMyw:;ULSRwO:;
        eventObject.preventDefault();
        eventObject.stopPropagation();
    }
}

VisioWebAccess.Locker.registerClass("VisioWebAccess.Locker");
 
//!-----------------------------------------------------------------------
//! Copyright (C) Microsoft Corporation. All rights reserved.
//!-----------------------------------------------------------------------
//! MessageBox.js
//! Microsoft Office Visio Web Access Message Box.

Type.registerNamespace("VisioWebAccess");

VisioWebAccess.MessageBox = function (element) 
{ULSMyw:;ULSRwO:;
    VisioWebAccess.MessageBox.initializeBase(this, [element]);

    this._imageElement = null;
    this._messageElement = null;
    this._hyperlinkElement = null;
    this._bottomMessageElement = null;
    this._detailButtonElement = null;
    this._retryButtonElement = null;
    this._okButtonElement = null;
    this._detailElement = null;
    this._downloadFileButtonElement = null;
    this._OpenInVisioButtonElement = null;

    this._buttonClickDelegate = null;

    this._locker = null;
    this._faultCode = null;
}

VisioWebAccess.MessageBox.OKButton    = 0x0001;
VisioWebAccess.MessageBox.RetryButton = 0x0002;
VisioWebAccess.MessageBox.DownloadFileButton = 0x0004;
VisioWebAccess.MessageBox.OpenInVisioButton = 0x0008;
VisioWebAccess.MessageBox.NoneButton = 0x0010;

VisioWebAccess.MessageBox.prototype =
{
    initialize: function ()
    {ULSMyw:;ULSRwO:;
        VisioWebAccess.MessageBox.callBaseMethod(this, 'initialize');

        this._locker = new VisioWebAccess.Locker();
        this._locker._cssClassName = "VwaLocker VwaMsgBoxLocker";
        this._locker.initialize();
    },

    dispose: function ()
    {ULSMyw:;ULSRwO:;
        if (this._locker) this._locker.dispose();
        this._locker = null;

        if (this._imageElement) $clearHandlers(this._imageElement);
        this._imageElement = null;

        if (this._messageElement) $clearHandlers(this._messageElement);
        this._messageElement = null;

        if (this._hyperlinkElement) $clearHandlers(this._hyperlinkElement);
        this._hyperlinkElement = null;

        if (this._bottomMessageElement) $clearHandlers(this._bottomMessageElement);
        this._bottomMessageElement = null;

        if (this._detailButtonElement) $clearHandlers(this._detailButtonElement);
        this._detailButtonElement = null;

        if (this._retryButtonElement) $clearHandlers(this._retryButtonElement);
        this._retryButtonElement = null;

        if (this._downloadFileButtonElement) $clearHandlers(this._downloadFileButtonElement);
        this._downloadFileButtonElement = null;

        if (this._OpenInVisioButtonElement) $clearHandlers(this._OpenInVisioButtonElement);
        this._OpenInVisioButtonElement = null;

        if (this._okButtonElement) $clearHandlers(this._okButtonElement);
        this._okButtonElement = null;

        this._detailElement = null;

        this._buttonClickDelegate = null;

        VisioWebAccess.MessageBox.callBaseMethod(this, 'dispose');
    },

    showDefault: function ()
    {ULSMyw:;ULSRwO:;
        VisioWebAccess.ScriptUtility.setInnerText(this._titleElement, VisioWebAccess.Res.ReportTitleError);

        this._retryButtonElement.style.display = "none";
        this._okButtonElement.style.display = "none";
        this._downloadFileButtonElement.style.display = "none";
        this._OpenInVisioButtonElement.style.display = "none";

        this._detailButtonElement.style.display = "none";
        VisioWebAccess.ScriptUtility.setInnerText(this._detailElement, "");

        this._closeButton.set_visible(true);

        VisioWebAccess.MessageBox.callBaseMethod(this, 'show');
    },

    show: function (title, icon, errorInfo, buttons)
    {ULSMyw:;ULSRwO:;
        if (errorInfo && errorInfo.fault)
        {
            if (errorInfo.fault == VisioWebAccess.Constants.FaultCodeVSDXFileLoadGenericError
            || errorInfo.fault == VisioWebAccess.Constants.VSDXFileSizeError)
            {
                buttons = VisioWebAccess.MessageBox.OKButton | VisioWebAccess.MessageBox.DownloadFileButton;
            }
            else if (errorInfo.fault == VisioWebAccess.Constants.VSDXFileLoadPermissionError
            || errorInfo.fault == VisioWebAccess.Constants.FaultCodeWebPartConfigError)
            {
                buttons = VisioWebAccess.MessageBox.OKButton;
            }
        }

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
        VisioWebAccess.ScriptUtility.setInnerText(this._messageElement.firstChild, messageText);

        var hasHyperlink = (errorInfo && errorInfo.hyperlinkText && errorInfo.hyperlinkText.length > 0);
        if (hasHyperlink)
        {
            this._hyperlinkElement.style.display = "block";
            VisioWebAccess.ScriptUtility.setInnerText(this._hyperlinkElement, errorInfo.hyperlinkText);
            VisioWebAccess.ScriptUtility.setHyperlink(this._hyperlinkElement, errorInfo.hyperlinkAddress);
        }
        else
        {
            this._hyperlinkElement.style.display = "none";
        }

        var hasBottomMessage = (errorInfo && errorInfo.bottomMessage && errorInfo.bottomMessage.length > 0);
        if (hasBottomMessage)
        {
            this._bottomMessageElement.style.display = "block";
            VisioWebAccess.ScriptUtility.setInnerText(this._bottomMessageElement.firstChild, errorInfo.bottomMessage);
        }
        else
        {
            this._bottomMessageElement.style.display = "none";
        }

        if (!buttons) buttons = VisioWebAccess.MessageBox.OKButton | VisioWebAccess.MessageBox.RetryButton;

        var titleMsgSet = false;
        var titleMsg = (!errorInfo.shortMessage)? "": errorInfo.shortMessage;

        if ((buttons & VisioWebAccess.MessageBox.OpenInVisioButton) != 0)
        {
            this._OpenInVisioButtonElement.style.display = "";
            this._OpenInVisioButtonElement.title = titleMsg + " " + VisioWebAccess.Res.OpenInVisioButtonTooltipText;
            titleMsgSet = true;
        }
        else
        {
            this._OpenInVisioButtonElement.style.display = "none";
        }

        if ((buttons & VisioWebAccess.MessageBox.DownloadFileButton) != 0)
        {
            this._downloadFileButtonElement.style.display = "";
            if (!titleMsgSet)
            {
                this._downloadFileButtonElement.title = titleMsg + " " + VisioWebAccess.Res.DownloadACopyButtonTooltipText;
                titleMsgSet = true;
            }
        }
        else
        {
            this._downloadFileButtonElement.style.display = "none";
        }
        
        if ((buttons & VisioWebAccess.MessageBox.RetryButton) != 0)
        {
            this._retryButtonElement.style.display = "";
            if (!titleMsgSet)
            {
                this._retryButtonElement.title = titleMsg+ " " + VisioWebAccess.Res.RetryButtonTooltipText;
                titleMsgSet = true;
            }
        }
        else
        {
            this._retryButtonElement.style.display = "none";
        }

        if ((buttons & VisioWebAccess.MessageBox.OKButton) != 0)
        {
            this._okButtonElement.style.display = "";
            if (!titleMsgSet)
            {
                this._okButtonElement.title = titleMsg+ " " + VisioWebAccess.Res.OKButtonTooltipText;
            }
        }
        else
        {
            this._okButtonElement.style.display = "none";
        }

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

    onVisible: function (visible)
    {ULSMyw:;ULSRwO:;
        if (visible)
        {
            var element = this.get_element();
            var parent = element.parentNode;

            if (this._locker)
                this._locker.lockInput(parent, element);

            VisioWebAccess.ScriptUtility.centerInParent(element);
            if (this._OpenInVisioButtonElement.style.display != "none")
                this._OpenInVisioButtonElement.focus();
            else if (this._downloadFileButtonElement.style.display != "none")
                this._downloadFileButtonElement.focus();
            else if (this._retryButtonElement.style.display != "none")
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

    _initializeLayout: function ()
    {ULSMyw:;ULSRwO:;
        VisioWebAccess.MessageBox.callBaseMethod(this, '_initializeLayout');

        var element = this.get_element();
        this._imageElement = $get(this._makeChildID("Image"), element);
        this._messageElement = $get(this._makeChildID("Message"), element);
        this._hyperlinkElement = $get(this._makeChildID("Hyperlink"), element);
        this._bottomMessageElement = $get(this._makeChildID("BottomMessage"), element);
        this._detailButtonElement = $get(this._makeChildID("DetailButton"), element);
        this._retryButtonElement = $get(this._makeChildID("RetryButton"), element);
        this._okButtonElement = $get(this._makeChildID("OKButton"), element);
        this._detailElement = $get(this._makeChildID("Detail"), element);
        this._downloadFileButtonElement = $get(this._makeChildID(VisioWebAccess.Constants.DownloadFileButtonID), element);
        this._OpenInVisioButtonElement = $get(this._makeChildID(VisioWebAccess.Constants.OpenInVisioButtonID), element);

        this._messageElement.tabIndex = 0;
        this._hyperlinkElement.tabIndex = 0;
        this._bottomMessageElement.tabIndex = 0;
        this._detailElement.tabIndex = 0;
        this._detailElement.style.display = "none";
        this._hyperlinkElement.style.display = "none";
        this._bottomMessageElement.style.display = "none";
    },

    _initializeHandlers: function ()
    {ULSMyw:;ULSRwO:;
        VisioWebAccess.MessageBox.callBaseMethod(this, '_initializeHandlers');

        if (!this._buttonClickDelegate)
            this._buttonClickDelegate = Function.createDelegate(this, this._buttonClickHandler);

        if (this._detailButtonElement)
            $addHandler(this._detailButtonElement, 'click', this._buttonClickDelegate);
        if (this._downloadFileButtonElement)
            $addHandler(this._downloadFileButtonElement, 'click', this._buttonClickDelegate);
        if (this._OpenInVisioButtonElement)
            $addHandler(this._OpenInVisioButtonElement, 'click', this._buttonClickDelegate);
        if (this._retryButtonElement)
            $addHandler(this._retryButtonElement, 'click', this._buttonClickDelegate);
        if (this._okButtonElement)
            $addHandler(this._okButtonElement, 'click', this._buttonClickDelegate);
    },

    _resizeContent: function ()
    {ULSMyw:;ULSRwO:;
        if (this._locker)
            this._locker._resizeContent();

        var element = this.get_element();
        VisioWebAccess.ScriptUtility.centerInParent(element);
    },

    _toggleDetailPane: function ()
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

    _buttonClickHandler: function (eventObject)
    {ULSMyw:;ULSRwO:;
        var targetElement = eventObject.target;
        if (!targetElement)
            return;

        if (targetElement == this._detailButtonElement)
        {
            this._toggleDetailPane();
        }
        else if (targetElement == this._downloadFileButtonElement)
        {
            VisioWebAccess.ScriptUtility.raiseEvent(this, "buttonclick", VisioWebAccess.Constants.DownloadFileButtonID);
        }
        else if (targetElement == this._OpenInVisioButtonElement)
        {
            VisioWebAccess.ScriptUtility.raiseEvent(this, "buttonclick", VisioWebAccess.Constants.OpenInVisioButtonID);
        }
        else if (targetElement == this._retryButtonElement)
        {
            VisioWebAccess.ScriptUtility.raiseEvent(this, "buttonclick", "Retry");
        }
        else if (targetElement == this._okButtonElement)
        {
            VisioWebAccess.ScriptUtility.raiseEvent(this, "buttonclick", "OK");
        }
    },

    _closeClickHandler: function ()
    {ULSMyw:;ULSRwO:;
        VisioWebAccess.ScriptUtility.raiseEvent(this, "buttonclick", "Close");
        VisioWebAccess.MessageBox.callBaseMethod(this, "_closeClickHandler");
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

        entryElement = $get(this._makeChildID("SilverlightDeprecate"), element);
        entry = new VisioWebAccess.SilverlightDeprecateBarEntry(entryElement);
        entry.initialize();
        this._entries.push(entry);

        entryElement = $get(this._makeChildID("Refresh"), element);
        entry = new VisioWebAccess.RefreshBarEntry(entryElement);
        entry.initialize();
        this._entries.push(entry);

        entryElement = $get(this._makeChildID("Compatibility"), element);
        entry = new VisioWebAccess.CompatibilityBarEntry(entryElement);
        entry.initialize();
        this._entries.push(entry);

        entryElement = $get(this._makeChildID("DataBindingConflict"), element);
        entry = new VisioWebAccess.DataBindingConflictBarEntry(entryElement);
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
        button._cssClassPressed = "VwaNotifButtonPressed";
    },

    _closeClickHandler: function()
    {ULSMyw:;ULSRwO:;
        this.onClose();
    }
}

VisioWebAccess.NotificationBarEntry.registerClass("VisioWebAccess.NotificationBarEntry", Sys.UI.Control);

//!----- RefreshBarEntry

VisioWebAccess.RefreshBarEntry = function(element)
{ULSMyw:;ULSRwO:;
    VisioWebAccess.RefreshBarEntry.initializeBase(this, [element]);

    this._allowRefreshButton = null;
    this._detailsButton = null;
    this._refreshDelegate = null;
    this._refreshDetailsDelegate = null;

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
        if (this._allowRefreshButton) this._allowRefreshButton.dispose();
        this._allowRefreshButton = null;

        if (this._detailsButton) this._detailsButton.dispose();
        this._detailsButton = null;

        this._refreshDelegate = null;
        this._refreshDetailsDelegate = null;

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
        if (actionName == "AllowRefresh")
        {
            this._createCookie();
        }

        VisioWebAccess.RefreshBarEntry.callBaseMethod(this, "onAction", [actionName]);
    },

    _createCookie: function()
    {ULSMyw:;ULSRwO:;
        if (!this._documentID || this._documentID.length == 0)
            return;

        if (!this._documentTimestamp || this._documentTimestamp.length == 0)
            return;

        VisioWebAccess.ScriptUtility.createVwaRefreshCookie(this._documentID, this._userID, this._documentTimestamp);
        return;
    },

    _initializeLayout: function()
    {ULSMyw:;ULSRwO:;
        VisioWebAccess.RefreshBarEntry.callBaseMethod(this, "_initializeLayout");

        var element = this.get_element();
        var allowRefreshElement = $get(this._makeChildID("AllowRefresh"), element);
        var detailsElement = $get(this._makeChildID("Details"), element);

        this._allowRefreshButton = new VisioWebAccess.Button(allowRefreshElement);
        this._allowRefreshButton.initialize();
        this._setButtonStyles(this._allowRefreshButton);

        this._detailsButton = new VisioWebAccess.Button(detailsElement);
        this._detailsButton.initialize();
        this._setButtonStyles(this._detailsButton);
    },

    _initializeHandlers: function()
    {ULSMyw:;ULSRwO:;
        VisioWebAccess.RefreshBarEntry.callBaseMethod(this, "_initializeHandlers");

        if (!this._refreshDelegate)
        {
            this._refreshDelegate = Function.createDelegate(this, this._refreshHandler);
        }

        if (!this._refreshDetailsDelegate)
        {
            this._refreshDetailsDelegate = Function.createDelegate(this, this._refreshDetailsHandler);
        }

        this._allowRefreshButton.get_events().addHandler("buttonclick", this._refreshDelegate);
        this._detailsButton.get_events().addHandler("buttonclick", this._refreshDetailsHandler);
    },

    _refreshHandler: function(sender, eventArgs)
    {ULSMyw:;ULSRwO:;
        this.onAction(sender.get_name());
    },

    _refreshDetailsHandler: function(sender, eventArgs)
    {ULSMyw:;ULSRwO:;
        var message = String.format("{0}\n\n{1}\n\n", VisioWebAccess.Res.DataRefreshWarningMessageLine1, VisioWebAccess.Res.DataRefreshWarningMessageLine2);
        var errorInfo = VisioWebAccess.ScriptUtility.createErrorInfo(message, VisioWebAccess.Res.DataRefreshWarningMessageShort);
        VisioWebAccess.MessageBox.instance.show(VisioWebAccess.Res.ReportTitleVisio, "info", errorInfo, VisioWebAccess.MessageBox.OKButton);
    }
}

VisioWebAccess.RefreshBarEntry.registerClass("VisioWebAccess.RefreshBarEntry", VisioWebAccess.NotificationBarEntry);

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


//!----- CompatibilityBarEntry

VisioWebAccess.CompatibilityBarEntry = function (element) {ULSMyw:;ULSRwO:;
    VisioWebAccess.CompatibilityBarEntry.initializeBase(this, [element]);

    this._detailsButton = null;
    this._compatibilityDelegate = null;

    this._documentID = null;
    this._userID = null;
    this._documentTimestamp = null;
    this._unsupportedFeatures = null;
}

VisioWebAccess.CompatibilityBarEntry.prototype =
{
    initialize: function () {ULSMyw:;ULSRwO:;
        VisioWebAccess.CompatibilityBarEntry.callBaseMethod(this, "initialize");

        this.set_name("Compatibility");
    },

    dispose: function () {ULSMyw:;ULSRwO:;
        if (this._detailsButton) this._detailsButton.dispose();
        this._detailsButton = null;

        this._compatibilityDelegate = null;

        VisioWebAccess.CompatibilityBarEntry.callBaseMethod(this, "dispose");
    },

    show: function () {ULSMyw:;ULSRwO:;
        var cookieData = String.format("VwaNoCompatibility{0}{1}={2}", this._documentID, this._userID, this._documentTimestamp);
        if (document.cookie && document.cookie.indexOf(cookieData) >= 0)
            return;

        VisioWebAccess.CompatibilityBarEntry.callBaseMethod(this, "show");
    },

    onClose: function () {ULSMyw:;ULSRwO:;
        this._createCookie();

        VisioWebAccess.CompatibilityBarEntry.callBaseMethod(this, "onClose");
    },

    _createCookie: function () {ULSMyw:;ULSRwO:;
        if (!this._documentID || this._documentID.length == 0)
            return;

        if (!this._documentTimestamp || this._documentTimestamp.length == 0)
            return;

        var expires = new Date();
        expires.setDate(expires.getDate() + 7); // 7 days;

        document.cookie = String.format("VwaNoCompatibility{0}{1}={2};path=/;expires={3}",
                this._documentID, this._userID, this._documentTimestamp, expires.toUTCString());
    },

    _initializeLayout: function () {ULSMyw:;ULSRwO:;
        VisioWebAccess.CompatibilityBarEntry.callBaseMethod(this, "_initializeLayout");

        var element = this.get_element();
        var detailsElement = $get(this._makeChildID("Details"), element);

        this._detailsButton = new VisioWebAccess.Button(detailsElement);
        this._detailsButton.initialize();
        this._setButtonStyles(this._detailsButton);
    },

    _initializeHandlers: function () {ULSMyw:;ULSRwO:;
        VisioWebAccess.CompatibilityBarEntry.callBaseMethod(this, "_initializeHandlers");

        if (!this._compatibilityDelegate) {
            this._compatibilityDelegate = Function.createDelegate(this, this._compatibilityHandler);
        }

        this._detailsButton.get_events().addHandler("buttonclick", this._compatibilityDelegate);
    },

    _compatibilityHandler: function (sender, eventArgs) {ULSMyw:;ULSRwO:;
        var message = String.format("{0}\n\n{1}\n\n{2}\n\n", VisioWebAccess.Res.CompatibilityMessageLine1, VisioWebAccess.Res.CompatibilityMessageLine2, VisioWebAccess.Res.CompatibilityMessageLine3);
        var errorInfo = VisioWebAccess.ScriptUtility.createErrorInfo(message, VisioWebAccess.Res.CompatibilityMessageShort, "", "", VisioWebAccess.Res.CompatibilityMessageHyperlinkText, "https://office.com/redir/HA102829738.aspx");
        VisioWebAccess.MessageBox.instance.show(VisioWebAccess.Res.ReportTitleVisio, "info", errorInfo, VisioWebAccess.MessageBox.OKButton);
    }
}

VisioWebAccess.CompatibilityBarEntry.registerClass("VisioWebAccess.CompatibilityBarEntry", VisioWebAccess.NotificationBarEntry);

//!----- DataBindingConflictBarEntry

VisioWebAccess.DataBindingConflictBarEntry = function (element) {ULSMyw:;ULSRwO:;
    VisioWebAccess.DataBindingConflictBarEntry.initializeBase(this, [element]);

    this._detailsButton = null;
    this._dataBindingConflictDelegate = null;

    this._documentID = null;
    this._userID = null;
    this._documentTimestamp = null;
}

VisioWebAccess.DataBindingConflictBarEntry.prototype =
{
    initialize: function () {ULSMyw:;ULSRwO:;
        VisioWebAccess.DataBindingConflictBarEntry.callBaseMethod(this, "initialize");

        this.set_name("DataBindingConflict");
    },

    dispose: function () {ULSMyw:;ULSRwO:;
        if (this._detailsButton) this._detailsButton.dispose();
        this._detailsButton = null;

        this._dataBindingConflictDelegate = null;

        VisioWebAccess.DataBindingConflictBarEntry.callBaseMethod(this, "dispose");
    },

    show: function () {ULSMyw:;ULSRwO:;
        var cookieData = String.format("VwaDataBindingConflict{0}{1}={2}", this._documentID, this._userID, this._documentTimestamp);
        if (document.cookie && document.cookie.indexOf(cookieData) >= 0)
            return;

        VisioWebAccess.DataBindingConflictBarEntry.callBaseMethod(this, "show");
    },

    onClose: function () {ULSMyw:;ULSRwO:;
        this._createCookie();

        VisioWebAccess.DataBindingConflictBarEntry.callBaseMethod(this, "onClose");
    },

    _createCookie: function () {ULSMyw:;ULSRwO:;
        if (!this._documentID || this._documentID.length == 0)
            return;

        if (!this._documentTimestamp || this._documentTimestamp.length == 0)
            return;

        var expires = new Date();
        expires.setDate(expires.getDate() + 7); // 7 days;

        document.cookie = String.format("VwaDataBindingConflict{0}{1}={2};path=/;expires={3}",
                this._documentID, this._userID, this._documentTimestamp, expires.toUTCString());
    },

    _initializeLayout: function () {ULSMyw:;ULSRwO:;
        VisioWebAccess.DataBindingConflictBarEntry.callBaseMethod(this, "_initializeLayout");

        var element = this.get_element();
        var detailsElement = $get(this._makeChildID("Details"), element);

        this._detailsButton = new VisioWebAccess.Button(detailsElement);
        this._detailsButton.initialize();
        this._setButtonStyles(this._detailsButton);
    },

    _initializeHandlers: function () {ULSMyw:;ULSRwO:;
        VisioWebAccess.DataBindingConflictBarEntry.callBaseMethod(this, "_initializeHandlers");

        if (!this._dataBindingConflictDelegate) {
            this._dataBindingConflictDelegate = Function.createDelegate(this, this._dataBindingConflictHandler);
        }

        this._detailsButton.get_events().addHandler("buttonclick", this._dataBindingConflictDelegate);
    },

    _dataBindingConflictHandler: function (sender, eventArgs) {ULSMyw:;ULSRwO:;
        var message = String.format("{0}\n\n{1}\n\n{2}\n\n", VisioWebAccess.Res.DataBindingConflictTitle, VisioWebAccess.Res.DataBindingConflictMessageLine1, VisioWebAccess.Res.DataBindingConflictMessageLine2);
        var errorInfo = VisioWebAccess.ScriptUtility.createErrorInfo(message, VisioWebAccess.Res.DataBindingConflictMessageShort);
        VisioWebAccess.MessageBox.instance.show(VisioWebAccess.Res.ReportTitleVisio, "info", errorInfo, VisioWebAccess.MessageBox.OKButton);
    }
}

VisioWebAccess.DataBindingConflictBarEntry.registerClass("VisioWebAccess.DataBindingConflictBarEntry", VisioWebAccess.NotificationBarEntry);
 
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
    this._imageLoadingElement = null;
    this._imageStoppedElement = null;

    this._cancelClickDelegate = null;
    this._controlAnimationClickDelegate = null;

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
        this._imageLoadingElement.style.display = "inline";
        this._imageStoppedElement.style.display = "none";

        if (this.get_visible())
            return;

        this._activeElement = document.activeElement;

        var element = this.get_element();
        var parent = element.parentNode;

        if (this._locker)
            this._locker.lockInput(parent, element);

        this.set_visible(true);
        VisioWebAccess.ScriptUtility.centerInParent(element);

        this._inputElement.focus();
    },

    hide: function()
    {ULSMyw:;ULSRwO:;
        if (!this.get_visible())
            return;

        if (this._locker)
            this._locker.unlockInput();

        this.set_visible(false);

        if (this._activeElement)
        {
            try { this._activeElement.focus(); } catch (e) {}
            this._activeElement = null;
        }
    },

    _initializeLayout: function()
    {ULSMyw:;ULSRwO:;
        var element = this.get_element();

        this._tableElement = element.getElementsByTagName("TABLE")[0];
        this._textElement = this._tableElement.getElementsByTagName("SPAN")[0];
        this._inputElement = this._tableElement.getElementsByTagName("INPUT")[0];
        this._imageLoadingElement = this._tableElement.getElementsByTagName("IMG")[0];
        this._imageStoppedElement = this._tableElement.getElementsByTagName("IMG")[1];

        this._imageLoadingElement.style.display = "inline";
        this._imageStoppedElement.style.display = "none";
    },

    _initializeHandlers: function()
    {ULSMyw:;ULSRwO:;
        if (this._cancelClickDelegate == null)
        {
            this._cancelClickDelegate = Function.createDelegate(this, this._cancelClickHandler);
        }
        $addHandler(this._inputElement, "click", this._cancelClickDelegate);

        if (this._controlAnimationClickDelegate == null)
        {
            this._controlAnimationClickDelegate = Function.createDelegate(this, this._controlAnimationClickHandler);
        }
        $addHandler(this._imageLoadingElement, "click", this._controlAnimationClickDelegate);
        $addHandler(this._imageStoppedElement, "click", this._controlAnimationClickDelegate);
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
    },

    _controlAnimationClickHandler: function (eventObject)
    {ULSMyw:;ULSRwO:;
        if (this._imageLoadingElement.style.display == "none")
        {
            this._imageLoadingElement.style.display = "inline";
            this._imageStoppedElement.style.display = "none";
        }
        else
        {
            this._imageLoadingElement.style.display = "none";
            this._imageStoppedElement.style.display = "inline";
        }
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
    
    this._direction = null;

    this._bandArray2DToIndex = new Array();
    this._selectedShapeBandIndex = -1;
    this._selectedShapeColIndex = -1;
}

VisioWebAccess.Diagram.prototype =
{
    initialize: function (shapeInfo, pageIndex)
    {ULSMyw:;ULSRwO:;
        var e = Function._validateParams(arguments, [
            { name: "shapeInfo", mayBeNull: true, type: String },
            { name: "pageIndex", mayBeNull: true, type: Number, expectedInteger: true }
        ]);
        if (e) throw e;

        if (shapeInfo != null && shapeInfo.length > 0)
        {
            this._document = VisioWebAccess.ScriptUtility.createXmlDocumentFromString(shapeInfo);
            if (this._document == null)
            {
                throw new Error(VisioWebAccess.Res.WebRequestFailed);
            }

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
         
            Array.clear(this._bandArray2DToIndex);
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

        this._selectedShapeBandIndex = -1;
        this._selectedShapeColIndex = -1;
    },

    dispose: function ()
    {ULSMyw:;ULSRwO:;
        this._document = null;
        this._pageList = null;
        this._shapeList = null;
        this._idShapeDictionary = null;
        this._nameShapeDictionary = null;
        this._guidShapeDictionary = null;
        this._bandArray2DToIndex = null;
    },

    //! Flags ----------------------------------------------------------------

    getDocumentID: function ()
    {ULSMyw:;ULSRwO:;
        var documentID = null;

        if (this._document != null)
        {
            documentID = this._document.documentElement.getAttribute("DocumentID");
        }

        return documentID;
    },

    getFileGuid: function ()
    {ULSMyw:;ULSRwO:;
        var fileGuid = null;

        if (this._document != null) {
            fileGuid = this._document.documentElement.getAttribute("fileGuid");
        }

        return fileGuid;
    },

    getDocumentTimestamp: function ()
    {ULSMyw:;ULSRwO:;
        var documentTimestamp = null;

        if (this._document != null)
        {
            documentTimestamp = this._document.documentElement.getAttribute("DocumentTimestamp");
        }

        return documentTimestamp;
    },

    getConflict: function ()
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

    getRefreshWarning: function ()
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

    getAutoRefreshInterval: function ()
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

    getRequiresCheckout: function ()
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

    getUnsupportedFeatures: function () 
    {ULSMyw:;ULSRwO:;
        var unsupportedFeatures = 0;
        var attribute = null;

        if (this._document != null) 
        {
            attribute = this._document.documentElement.getAttribute("UnsupportedFeatures");
        }

        if (attribute != null) 
        {
            unsupportedFeatures = parseInt(attribute);
            if (isNaN(unsupportedFeatures)) { unsupportedFeatures = 0; }
        }

        return unsupportedFeatures;
    },

    getDataBindingConflict: function ()
    {ULSMyw:;ULSRwO:;
        var databindingConflict = 0;
        var attribute = null;

        if (this._document != null) 
        {
            attribute = this._document.documentElement.getAttribute("DataBindingConflict");
        }

        if (attribute != null) 
        {
            databindingConflict = parseInt(attribute);
            if (isNaN(databindingConflict)) { databindingConflict = 0; }
        }

        return databindingConflict;
    },

    getReadOnly: function ()
    {ULSMyw:;ULSRwO:;
        var readOnly = 0;
        var attribute = null;

        if (this._document != null)
        {
            attribute = this._document.documentElement.getAttribute("ReadOnly");
        }

        if (attribute != null)
        {
            readOnly = parseInt(attribute);
            if (isNaN(readOnly)) { readOnly = 0; }
        }

        return (readOnly != 0);
    },

    //! Pages ----------------------------------------------------------------

    getPageCount: function ()
    {ULSMyw:;ULSRwO:;
        return this._pageList.length;
    },

    getPages: function ()
    {ULSMyw:;ULSRwO:;
        return this._pageList;
    },

    getPageIndex: function (pageName)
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

    getPageAtIndex: function (index)
    {ULSMyw:;ULSRwO:;
        var e = Function._validateParams(arguments, [
            { name: "index", mayBeNull: false, type: Number, expectedInteger: true }
        ]);
        if (e) throw e;

        return ((index >= 0 && index < this._pageList.length) ? this._pageList[index] : null);
    },

    getPageByName: function (name)
    {ULSMyw:;ULSRwO:;
        return this.getPageAtIndex(this.getPageIndex(name));
    },

    getCurrentPageIndex: function ()
    {ULSMyw:;ULSRwO:;
        Sys.Debug.assert(this._currentPageIndex >= -1 &&
            (this._currentPageIndex < this._pageList.length || this._pageList.length == 0));

        return this._currentPageIndex;
    },

    getCurrentPage: function ()
    {ULSMyw:;ULSRwO:;
        Sys.Debug.assert(this._currentPageIndex >= -1 &&
            (this._currentPageIndex < this._pageList.length || this._pageList.length == 0));

        return this.getPageAtIndex(this._currentPageIndex);
    },

    //! Shapes ---------------------------------------------------------------

    getShapeCount: function ()
    {ULSMyw:;ULSRwO:;
        return this._shapeList.length;
    },

    getShapes: function ()
    {ULSMyw:;ULSRwO:;
        return this._shapeList;
    },

    getShapeIndex: function (name)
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

    getShapeAtIndex: function (index)
    {ULSMyw:;ULSRwO:;
        var e = Function._validateParams(arguments, [
            { name: "index", mayBeNull: false, type: Number, expectedInteger: true }
        ]);
        if (e) throw e;

        return ((index >= 0 && index < this._shapeList.length) ? this._shapeList[index] : null);
    },

    getShapeByName: function (name)
    {ULSMyw:;ULSRwO:;
        var e = Function._validateParams(arguments, [
            { name: "name", mayBeNull: false, type: String }
        ]);
        if (e) throw e;

        return this._idShapeDictionary[name];
    },

    getShapeByDisplayName: function (displayName)
    {ULSMyw:;ULSRwO:;
        var e = Function._validateParams(arguments, [
            { name: "displayName", mayBeNull: false, type: String }
        ]);
        if (e) throw e;

        return this._nameShapeDictionary[displayName];
    },

    getShapeByGuid: function (guid)
    {ULSMyw:;ULSRwO:;
        var e = Function._validateParams(arguments, [
            { name: "guid", mayBeNull: false, type: String }
        ]);
        if (e) throw e;

        return this._guidShapeDictionary[guid];
    },

    getShapeHyperlinks: function (shapeName)
    {ULSMyw:;ULSRwO:;
        var xPath = String.format("/Page/ShapeInfo[@Name='{0}']/Hyperlinks/Hyperlink", shapeName);
        var hyperlinkNodeList = VisioWebAccess.ScriptUtility.selectNodes(this._document.documentElement, xPath);

        var hyperlinkItems = new Array();

        if (hyperlinkNodeList != null)
        {
            var hyperlinkItem = null;
            for (var i = 0; i < hyperlinkNodeList.length; i++)
            {
                hyperlinkItem = VisioWebAccess.Diagram._createHyperlinkItem(hyperlinkNodeList[i]);
                hyperlinkItems.push(hyperlinkItem);
            }
        }

        return hyperlinkItems;
    },

    getShapeData: function (shapeName)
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

    getSelectedShapeIndex: function ()
    {ULSMyw:;ULSRwO:;
        Sys.Debug.assert(this._selectedShapeIndex >= -1 &&
            this._selectedShapeIndex < this._shapeList.length);

        return this._selectedShapeIndex;
    },

    getSelectedShapeBandIndex: function ()
    {ULSMyw:;ULSRwO:;
        Sys.Debug.assert(this._selectedShapeBandIndex >= -1 &&
            this._selectedShapeBandIndex < this._bandArray2DToIndex.length);

        return this._selectedShapeBandIndex;
    },

    getSelectedShapeColIndex: function ()
    {ULSMyw:;ULSRwO:;
        if (this._selectedShapeBandIndex >= 0)
        {
            Sys.Debug.assert(this._selectedShapeColIndex >= -1 &&
                this._selectedShapeColIndex < this._bandArray2DToIndex[this._selectedShapeBandIndex].length);
        }
        else
        {
            Sys.Debug.assert(this._selectedShapeColIndex == -1);
        }

        return this._selectedShapeColIndex;
    },

    getFirstShapeBandIndex: function ()
    {ULSMyw:;ULSRwO:;
        return this._bandArray2DToIndex.length > 0 ? 0 : -1;
    },

    getFirstShapeColIndex: function ()
    {ULSMyw:;ULSRwO:;
        if (this._bandArray2DToIndex.length > 0)
        {
            return this._direction == "rtl" ? this._bandArray2DToIndex[0].length - 1 : 0;
        }
        else
        {
            return -1;
        }
    },

    setSelectedShapeIndex: function (index)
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
        
        this._selectedShapeBandIndex = shape ? shape._bandIndex : -1;
        this._selectedShapeColIndex = shape ? shape._colIndex : -1;

        var page = this.getCurrentPage();
        page.selectedShapeName = (shape != null) ? shape.name : null;
    },

    getSelectedShape: function ()
    {ULSMyw:;ULSRwO:;
        Sys.Debug.assert(this._selectedShapeIndex >= -1 &&
            this._selectedShapeIndex < this._shapeList.length);

        if (this._selectedShapeIndex >= 0 && this._selectedShapeIndex < this._shapeList.length)
        {
            return this.getShapeAtIndex(this._selectedShapeIndex);
        }

        return null;
    },

    setSelectedShape: function (shapeName)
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
        
        this._selectedShapeBandIndex = shape._bandIndex;
        this._selectedShapeColIndex = shape._colIndex;

        var page = this.getCurrentPage();
        page.selectedShapeName = shape.name;
    },

    getPrevSelIndex: function (currentIndex)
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

    getNextSelIndex: function (currentIndex)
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

    getSelIndexFromTabOrderString: function (bandIndex, colIndex)
    {ULSMyw:;ULSRwO:;
        if (bandIndex < 0 || bandIndex >= this._bandArray2DToIndex.length)
        {
            return -1;
        }
        else if (colIndex < 0 || colIndex >= this._bandArray2DToIndex[bandIndex].length)
        {
            return -1;
        }
        else
        {
            return this._bandArray2DToIndex[bandIndex][colIndex];
        }
    },

    getPrevSelIndexFromTabOrderString: function (bandIndex, colIndex)
    {ULSMyw:;ULSRwO:;
        if (this._bandArray2DToIndex.length < 1)
        {
            return -1;
        }

        if (bandIndex < 0)
        {
            var numOfCol = this._direction == "rtl" ? 0 : this._bandArray2DToIndex[this._bandArray2DToIndex.length - 1].length - 1;

            return this._bandArray2DToIndex[this._bandArray2DToIndex.length - 1][numOfCol];
        }
        else
        {
            var bandIndexPrev = bandIndex;
            var colIndexPrev = -1;

            colIndexPrev = this._direction == "rtl" ? colIndex + 1 : colIndex - 1;

            if (this._direction == "rtl" && colIndexPrev >= this._bandArray2DToIndex[bandIndex].length)
            {
                bandIndexPrev--;
                colIndexPrev = bandIndexPrev >= 0 ? 0 : -1;
            }
            else if (this._direction != "rtl" && colIndexPrev < 0)
            {
                bandIndexPrev--;
                colIndexPrev = bandIndexPrev >= 0 ? this._bandArray2DToIndex[bandIndexPrev].length-1 : -1;
            }

            return this.getSelIndexFromTabOrderString(bandIndexPrev, colIndexPrev);
        }
    },

    getNextSelIndexFromTabOrderString: function (bandIndex, colIndex)
    {ULSMyw:;ULSRwO:;
        if (this._bandArray2DToIndex.length < 1) 
        {
            return -1;
        }

        if (bandIndex < 0) 
        {
            var numOfCol = this._direction == "rtl" ? this._bandArray2DToIndex[0].length - 1 : 0;

            return this._bandArray2DToIndex[0][numOfCol];
        }
        else 
        {
            var bandIndexNext = bandIndex;
            var colIndexNext = -1;

            colIndexNext = this._direction == "rtl" ? colIndex - 1 : colIndex + 1;

            if (this._direction == "rtl" && colIndexNext < 0) 
            {
                bandIndexNext++;
                colIndexNext = bandIndexNext < this._bandArray2DToIndex.length ? this._bandArray2DToIndex[bandIndexNext].length - 1 : -1;
            }
            else if (this._direction != "rtl" && colIndexNext >= this._bandArray2DToIndex[bandIndex].length) 
            {
                bandIndexNext++;
                colIndexNext = bandIndexNext < this._bandArray2DToIndex.length ? 0 : -1;
            }

            return this.getSelIndexFromTabOrderString(bandIndexNext, colIndexNext);
        }
    }, 

    //! ----------------------------------------------------------------------

    _loadPages: function ()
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

    _loadPageInfo: function (pageIndex)
    {ULSMyw:;ULSRwO:;
        var xPath = "/Page";
        var pageNode = VisioWebAccess.ScriptUtility.selectSingleNode(this._document.documentElement, xPath);

        var page = this.getPageAtIndex(pageIndex);
        Sys.Debug.assert(page != null);

        if (page.zoom == null)
        {
            var zoomStr = pageNode.getAttribute("Zoom");
            var zoom = parseFloat(zoomStr);
            if (isNaN(zoom)) { zoom = -1; }
            if (zoom > 0) { zoom = zoom * 100 };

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

    _loadShapes: function ()
    {ULSMyw:;ULSRwO:;
        Array.clear(this._shapeList);
        this._idShapeDictionary = {};
        this._nameShapeDictionary = {};
        this._guidShapeDictionary = {};

        Array.clear(this._bandArray2DToIndex);

        var xPath = "/Page/ShapeInfo";
        shapeNodeList = VisioWebAccess.ScriptUtility.selectNodes(this._document.documentElement, xPath);

        var shapeItem = null;
        var i = 0;

        var tabOrderString = null;
        var tokens = null;
        var bandIndex = -1;
        var colIndex = -1;

        for (i = 0; i < shapeNodeList.length; i++)
        {
            shapeItem = VisioWebAccess.Diagram._createShapeItem(shapeNodeList[i]);
            shapeItem["_index"] = i;

            tabOrderString = shapeNodeList[i].getAttribute("TabOrderString");
            tokens = tabOrderString != null ? tabOrderString.split("_") : null;

            if (tokens)
            {
                bandIndex = parseInt(tokens[0]); 
                colIndex = parseInt(tokens[1]);
            }

            shapeItem["_bandIndex"] = bandIndex;
            shapeItem["_colIndex"] = colIndex;

            if (this._bandArray2DToIndex[bandIndex] == null)
                this._bandArray2DToIndex[bandIndex] = new Array();

            this._bandArray2DToIndex[bandIndex][colIndex] = i;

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

    var pageIdString = pageNode.getAttribute("ID");
    var pageId = parseInt(pageIdString);
    if (isNaN(pageId))
    {
        pageId = -1;
    }

    var pageItem = {
        "name": name,
        "id": pageId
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

    var shapeText = shapeNode.getAttribute("ShapeText");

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
        "shapeText": shapeText,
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
    this._fileGuid = "";
    this._shapeInfoPane = null;
    this._hyperlinkPane = null;

    this._disableZoom = false;
    this._disablePan = false;
    this._disableHyperlink = false;
    this._disableSelection = false;

    this._xmlElement = null;
    this._ariaNotifierElement = null;

    this._isUpdating = false;
    this._isCommentsPaneAvailable = false;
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

    this._touchStartDelegate = null;
    this._touchEndDelegate = null;
    this._touchMoveDelegate = null;

    this._overlayManager = null;
    this._highlightManager = null;
    this._selectionManager = null;

    this._pointerPosition = null;
    this._isDragging = false;
    this._preventClick = false;

    this._duringTouchEvent = false;
    this._isTouchPanning = false;
    this._isPinching = false;
    this._prevPinchDistance = null;
    this._pinchZoomPoint = null;
    this._numberOfTaps = 0;
    this._doubleTapZoomIndex = -1;
    this._firstTapTimeStamp = 0;
    this._firstTapPosition = null;
    this._doubleTapTimeThreshold = VisioWebAccess.Constants.DoubleTapTimeThreshold;
    this._doubleTapDistanceThreshold = VisioWebAccess.Constants.DoubleTapDistanceThreshold;
    this._touchDistanceThreshold = VisioWebAccess.Constants.TouchDistanceThreshold;

    this._direction = null;

    this._isHighContrast = false;
    this._backgroundColor = "";
    this._foregroundColor = "";
}

VisioWebAccess.RenderingArea.prototype =
{
    initialize: function ()
    {ULSMyw:;ULSRwO:;
        Sys.Debug.trace("VisioWebAccess.RenderingArea.initialize");
        VisioWebAccess.RenderingArea.callBaseMethod(this, "initialize");

        this._initializeLayout();
        this._initializeHandlers();
    },

    dispose: function ()
    {ULSMyw:;ULSRwO:;
        Sys.Debug.trace("VisioWebAccess.RenderingArea.dispose");

        this._abortWebRequest();

        var element = this.get_element();
        if (element != null) $clearHandlers(element);
        this._ariaNotifierElement = null;

        VisioWebAccess.RenderingArea.callBaseMethod(this, "dispose");
    },

    set_highContrastSettings: function(isHc, bgColor, fgColor) {ULSMyw:;ULSRwO:;
        this._isHighContrast = isHc;
        this._backgroundColor = bgColor;
        this._foregroundColor = fgColor;
    },

    get_diagramPath: function ()
    {ULSMyw:;ULSRwO:;
        return this._diagramPath;
    },

    set_diagramPath: function (value)
    {ULSMyw:;ULSRwO:;
        this._diagramPath = (value != null) ? value : "";
    },

    get_fileGuid: function () {ULSMyw:;ULSRwO:;
        return this._fileGuid;
    },

    set_fileGuid: function (value) {ULSMyw:;ULSRwO:;
        this._fileGuid = (value != null) ? value : "";
    },

    isFirstUpdate: function ()
    {ULSMyw:;ULSRwO:;
        throw Error.notImplemented();
    },

    isUpdating: function ()
    {ULSMyw:;ULSRwO:;
        return (this._isUpdating || this._isInternalUpdate);
    },

    update: function (pageName, shapeName, zoomValue, disableRefresh)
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

    cancelUpdate: function ()
    {ULSMyw:;ULSRwO:;
        this._isUpdating = false;

        this._abortWebRequest();

        if (!this._isInternalUpdate)
        {
            this._onUpdateCancel();
        }
    },

    get_direction: function ()
    {ULSMyw:;ULSRwO:;
        return this._direction;
    },

    getZoomValue: function ()
    {ULSMyw:;ULSRwO:;
        return ((this._zoomValue != null) ? this._zoomValue : this._defaultZoomValue);
    },

    getPageSize: function ()
    {ULSMyw:;ULSRwO:;
        throw (Error.notImplemented(null));
    },

    getViewPosition: function ()
    {ULSMyw:;ULSRwO:;
        throw (Error.notImplemented(null));
    },

    getViewSize: function ()
    {ULSMyw:;ULSRwO:;
        var element = this.get_element();
        var size = { "width": element.clientWidth, "height": element.clientHeight };
        return size;
    },

    getViewCenter: function ()
    {ULSMyw:;ULSRwO:;
        var position = this.getViewPosition();
        var size = this.getViewSize();

        var centerX = Math.round(position.x + size.width / 2);
        var centerY = Math.round(position.y + size.height / 2);

        var center = { "x": centerX, "y": centerY };
        return center;
    },

    getZoomedBounds: function (bounds, zoomValue)
    {ULSMyw:;ULSRwO:;
        if (bounds != null && zoomValue != null)
        {
            var zoomedBounds = {
                "x": bounds.x,
                "y": bounds.y,
                "width": bounds.width,
                "height": bounds.height
            }

            var zoomPercent = zoomValue / 100;

            zoomedBounds.x = Math.round(zoomedBounds.x * zoomPercent);
            zoomedBounds.y = Math.round(zoomedBounds.y * zoomPercent);
            zoomedBounds.width = Math.round(zoomedBounds.width * zoomPercent);
            zoomedBounds.height = Math.round(zoomedBounds.height * zoomPercent);

            return zoomedBounds;
        }

        return bounds;
    },

    getShapeBounds: function (shapeName, zoomValue)
    {ULSMyw:;ULSRwO:;
        var bounds = null;

        var shape = this._diagram.getShapeByName(shapeName);
        if (shape != null && shape.layout != null)
        {
            if (shape.layout.type == "2D" && shape.layout.bounds != null)
            {
                bounds = {
                    "x": shape.layout.bounds.x,
                    "y": shape.layout.bounds.y,
                    "width": shape.layout.bounds.width,
                    "height": shape.layout.bounds.height
                }
            }
            // this is to do the best job of getting 1d bounds.
            // if we want to be proper, server needs to send down real bounds.
            else if (shape.layout.type == "1D" && shape.layout.points != null)
            {
                bounds = {
                    "x": Math.min(shape.layout.points.beginX, shape.layout.points.endX),
                    "y": Math.min(shape.layout.points.beginY, shape.layout.points.endY),
                    "width": Math.abs(shape.layout.points.beginX - shape.layout.points.endX),
                    "height": Math.abs(shape.layout.points.beginY - shape.layout.points.endY)
                }
            }
        }

        return this.getZoomedBounds(bounds, zoomValue);
    },

    zoom: function (value, point)
    {ULSMyw:;ULSRwO:;
        value = (value != null) ? Math.round(value) : this._defaultZoomValue;

        if (value < -2)
        {
            value = -1;
        }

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

    _zoomInternal: function (newValue, point, raiseEvent)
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

    _zoomContent: function (value)
    {ULSMyw:;ULSRwO:;
        throw Error.notImplemented();
    },

    zoomDelta: function (delta)
    {ULSMyw:;ULSRwO:;
        var value = this.getZoomValue() + delta;
        this.zoom(value);
    },

    zoomToFit: function (dimension)
    {ULSMyw:;ULSRwO:;
        var zoomPercent = this._getZoomToFitPercent(dimension);
        var pageSize = this.getPageSize();
        var viewSize = this.getViewSize();
        var panX = (pageSize.width * zoomPercent - viewSize.width) / 2;
        var panY = (pageSize.height * zoomPercent - viewSize.height) / 2;

        this.zoom(Math.floor(zoomPercent * 100));
        this.pan(panX, panY, true);
    },

    _getZoomToFitPercent: function (dimension)
    {ULSMyw:;ULSRwO:;
        var pageSize = this.getPageSize();
        var viewSize = this.getViewSize();

        if (!pageSize || !viewSize)
            return;

        var zoomX = Math.max(0, viewSize.width - 20) / pageSize.width;
        var zoomY = Math.max(0, viewSize.height - 20) / pageSize.height;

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

        return zoomPercent;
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

    pan: function (panX, panY, storePanCoords)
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
                this.saveDiagramState(page, false);
            }
        }
    },

    saveDiagramState: function (page, popupState)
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

                var hyperlinkPanePosition = "";
                if (this._hyperlinkPane && popupState)
                {
                    hyperlinkPanePosition = String.format(
                        "&HyperlinkPane={0},{1}",
                        this._hyperlinkPane._left,
                        this._hyperlinkPane._top);
                }

                diagramStateField.value = String.format("Page={0}&Zoom={1}&PanX={2}&PanY={3}&Shape={4}{5}{6}",
                    this._diagram._currentPageIndex,
                    this.getZoomValue(),
                    page.offsetX,
                    page.offsetY,
                    page.selectedShapeName,
                    shapeInfoPaneState,
                    hyperlinkPanePosition
                    );
            }
        }
    },

    _panInternal: function (panX, panY)
    {ULSMyw:;ULSRwO:;
        throw Error.notImplemented();
    },

    panDelta: function (deltaX, deltaY)
    {ULSMyw:;ULSRwO:;
        var position = this.getViewPosition();

        var panX = position.x + deltaX;
        var panY = position.y + deltaY;

        this.pan(panX, panY);
    },

    _panDefault: function ()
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

    isShapeInView: function (shapeId)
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

    panShapeInView: function (shapeName)
    {ULSMyw:;ULSRwO:;
        var shapeBounds = this.getShapeBounds(shapeName, this.getZoomValue());
        if (shapeBounds == null) { return; }

        var viewPosition = this.getViewPosition();
        var viewSize = this.getViewSize();

        var panX = Math.min(shapeBounds.x, Math.max(viewPosition.x, shapeBounds.x + shapeBounds.width - viewSize.width));
        var panY = Math.min(shapeBounds.y, Math.max(viewPosition.y, shapeBounds.y + shapeBounds.height - viewSize.height));

        this.pan(panX, panY);
    },

    centerShapeInView: function (shapeName)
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

    selectShapeById: function (shapeId, focus)
    {ULSMyw:;ULSRwO:;
        if (this._disableSelection) return;

        var index = (shapeId != null) ? this._diagram.getShapeIndex(shapeId) : -1;
        this.selectShapeAtIndex(index, focus);
    },

    selectShapeAtIndex: function (index, focus)
    {ULSMyw:;ULSRwO:;
        if (this._disableSelection) return;

        var selectedShapeIndex = this._diagram.getSelectedShapeIndex();
        if (index == selectedShapeIndex)
        {
            var shape = this._diagram.getSelectedShape();
            if (focus) this._selectShapeInternal(shape);
            if (index < 0) this._updateShapeInfoPane(null);
            return;
        }

        this._diagram.setSelectedShapeIndex(index);
        if (index >= 0)
        {
            var shape = this._diagram.getSelectedShape();
            this._selectionManager.select(shape.layout, this._zoomValue / 100);
            if (focus) this._selectShapeInternal(shape);
            this._updateShapeInfoPane(shape)
            VisioWebAccess.ScriptUtility.raiseEvent(this, "shapeselectionchanged", shape.name, true);
        }
        else
        {
            this._selectionManager.clear();
            if (focus) this._selectShapeInternal(null);
            this._updateShapeInfoPane(null);
            VisioWebAccess.ScriptUtility.raiseEvent(this, "shapeselectionchanged", null, true);
        }
    },

    _selectShapeInternal: function (shape)
    {
    },

    processHyperlinks: function (shapeId, postbackWebPartData)
    {ULSMyw:;ULSRwO:;
        if (this._disableHyperlink)
        {
            return false;
        }

        if (postbackWebPartData == null)
        {
            postbackWebPartData = true;
        }

        var shape = this._diagram.getShapeByName(shapeId);

        var hyperlinkItems;

        if (shape)
        {
            var hyperlinkItems = this._diagram.getShapeHyperlinks(shape.name);
            if (hyperlinkItems == null || hyperlinkItems.length == 0)
            {
                return false;
            }
        }

        if (this._shouldShowHyperlinkPane(shape, hyperlinkItems))
        {
            var webPartConnection = (this._selectedShapeDataFieldId != null);

            // Even though we should show hyperlinkPane we should defer showing it for now in case
            // we have a webPart connection and the postBack to server is pending. The argument
            // postbackWebPartData takes care of this because the sender from after postBack ensures
            // setting it to the right value.

            if (!webPartConnection || !postbackWebPartData)
            {
                this._hyperlinkPane.update(shape, hyperlinkItems);
                VisioWebAccess.ScriptUtility.raiseEvent(this._hyperlinkPane, "launchPopup", null, true);
            }
        }
        else
        {
            var anchorElem = this._hyperlinkPane.createHyperlink(hyperlinkItems[0].description, hyperlinkItems[0].value);
            this.navigateToLink(anchorElem.href);
        }

        return true;
    },

    _shouldShowHyperlinkPane: function (shape, hyperlinkItems)
    {ULSMyw:;ULSRwO:;
        if (shape != null && hyperlinkItems != null)
        {
            // There are few deterministic conditions when we decide not to navigate directly and show
            // a hyperlinkPane to enable the user to decide an appropriate action. This is primarily
            // because the same click/tap event is tied to multiple user actions.

            //  Multiple Hyperlinks - When a shape has more than one hyperlinks
            var multipleHyperLinks = (hyperlinkItems.length > 1);

            //  JS API Event Handler - Visio Web Access provides a client side JS API to attach
            //  events to the shape selection event. This handler tells us if there are any such
            //  custom events attached to the shape selection event
            var apiEventHandler = this.get_events().getHandler("shapeselectionchanged");

            // ShapeInfo is Active - Tells whether shapeInfo is up. Shape selection might just be
            // intended to refresh the shape information for selected shape.
            var shapeInfoActive = (this._shapeInfoPane != null && this._shapeInfoPane.get_visible());

            // WebPart Connection - Tells whether there is an active webPart connection. This will result
            // in updating other web parts based on the shape selection and navigating away from page is
            // not ideal thing to do here.
            var webPartConnection = (this._selectedShapeDataFieldId != null);

            // If either of the above 4 conditions is valid, we should show hyperlink pane
            if (shapeInfoActive || multipleHyperLinks || apiEventHandler || webPartConnection)
            {
                return true;
            }
        }

        return false;
    },

    navigateToLink: function (link)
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
            window.open(link, "_blank");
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

    _initializeLayout: function ()
    {ULSMyw:;ULSRwO:;
        var element = this.get_element();

        element.tabIndex = 0;

        this._xmlElement = element.getElementsByTagName("SCRIPT")[0];
        this._ariaNotifierElement = $get(String.format("{0}_AriaNotifierDiv", element.id), element);
    },

    _initializeHandlers: function ()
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
        if (this._touchStartDelegate == null)
        {
            this._touchStartDelegate = Function.createDelegate(this, this._touchStartHandler);
        }
        if (this._touchEndDelegate == null)
        {
            this._touchEndDelegate = Function.createDelegate(this, this._touchEndHandler);
        }
        if (this._touchMoveDelegate == null)
        {
            this._touchMoveDelegate = Function.createDelegate(this, this._touchMoveHandler);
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
            VwaGimme(element).add_event("touchstart", this._touchStartDelegate);
            VwaGimme(element).add_event("touchend", this._touchEndDelegate);
            VwaGimme(element).add_event("touchmove", this._touchMoveDelegate);
        }
    },

    _updateShapeInfoPane: function (shape)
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

    _createUrl: function (requestType, resourceName)
    {ULSMyw:;ULSRwO:;
        var e = Function._validateParams(arguments, [
            { name: "requestType", mayBeNull: false, type: String },
            { name: "resourceName", mayBeNull: true, type: String }
        ]);
        if (e) throw e;

        if (resourceName == null) { resourceName = ""; }

        var url = null;

        requestType = requestType.toLowerCase();
        if (requestType == "retag" || requestType == "vetag" || requestType == "sbretag")
        {
            url = String.format("{0}?Type={1}&Diagram={2}&DocId={3}&IsHc={4}&BgColor={5}&FgColor={6}",
                encodeURI(this._diagramRequestUrl),
                encodeURIComponent(requestType),
                encodeURIComponent(this._diagramPath),
                encodeURIComponent(this._fileGuid),
                encodeURIComponent(this._isHighContrast),
                encodeURIComponent(this._backgroundColor),
                encodeURIComponent(this._foregroundColor)
                );
        }
        else if (requestType == "sbimage")
        {
            url = String.format("{0}?Type={1}&Tag={2}&Diagram={3}&Page={4}&ZoomLevel={5}&disableRefresh={6}&DocId={7}",
                encodeURI(this._diagramRequestUrl),
                encodeURIComponent(requestType),
                encodeURIComponent(this._entityTag),
                encodeURIComponent(this._diagramPath),
                encodeURIComponent(this._requestedPageIndex + 1),
                encodeURIComponent(this.getZoomValue()),
                encodeURIComponent(this._disableRefresh),
                encodeURIComponent(this._fileGuid)
                );
        }
        else if (requestType == "image") {
            url = String.format("{0}?Type={1}&Tag={2}&Diagram={3}&Page={4}&disableRefresh={5}&DocId={6}&IsHc={7}&BgColor={8}&FgColor={9}",
                encodeURI(this._diagramRequestUrl),
                encodeURIComponent(requestType),
                encodeURIComponent(this._entityTag),
                encodeURIComponent(this._diagramPath),
                encodeURIComponent(this._requestedPageIndex + 1),
                encodeURIComponent(this._disableRefresh),
                encodeURIComponent(this._fileGuid),
                encodeURIComponent(this._isHighContrast),
                encodeURIComponent(this._backgroundColor),
                encodeURIComponent(this._foregroundColor)
                );
        }
        else
        {
            url = String.format("{0}?Type={1}&Tag={2}&Diagram={3}&Page={4}&disableRefresh={5}&DocId={6}",
                encodeURI(this._diagramRequestUrl),
                encodeURIComponent(requestType),
                encodeURIComponent(this._entityTag),
                encodeURIComponent(this._diagramPath),
                encodeURIComponent(this._requestedPageIndex + 1),
                encodeURIComponent(this._disableRefresh),
                encodeURIComponent(this._fileGuid)
                );
        }

        return url;
    },

    _requestEntityTag: function (etagType)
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

    _entityTagRequestCompletedHandler: function (executor, eventArgs)
    {ULSMyw:;ULSRwO:;
        if (executor.get_responseAvailable())
        {
            var statusCode = executor.get_statusCode();
            var responseData = executor.get_responseData();

            Sys.Debug.trace(String.format("VisioWebAccess.RenderingArea._entityTagRequestCompletedHandler: StatusCode={0}", statusCode));

            var webRequestFailedErrorMessage = VisioWebAccess.Res.WebRequestFailed;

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
                        webRequestFailedErrorMessage,
                        webRequestFailedErrorMessage,
                        responseData));
                }
            }
            else
            {
                this._onUpdateError(VisioWebAccess.ScriptUtility.createErrorInfo(
                    webRequestFailedErrorMessage,
                    webRequestFailedErrorMessage));
            }
        }
        else if (executor.get_aborted())
        {
            Sys.Debug.trace("VisioWebAccess.RenderingArea._entityTagRequestCompletedHandler: Aborted");
            this._resetUpdateState();
        }
        else if (executor.get_timedOut())
        {
            var timeoutErrorMessage = VisioWebAccess.Res.WebRequestTimeout;
            Sys.Debug.trace("VisioWebAccess.RenderingArea._entityTagRequestCompletedHandler: TimedOut");
            this._onUpdateError(VisioWebAccess.ScriptUtility.createErrorInfo(
                timeoutErrorMessage,
                timeoutErrorMessage));
        }
        else
        {
            Sys.Debug.trace("VisioWebAccess.RenderingArea._entityTagRequestCompletedHandler: Error");
            this._onUpdateError(VisioWebAccess.ScriptUtility.createErrorInfo(
                webRequestFailedErrorMessage,
                webRequestFailedErrorMessage));
        }
    },

    _requestDiagram: function ()
    {ULSMyw:;ULSRwO:;
        throw Error.notImplemented();
    },

    _requestShapeInfo: function ()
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

    _shapeInfoRequestCompletedHandler: function (executor, eventArgs)
    {ULSMyw:;ULSRwO:;
        if (executor.get_responseAvailable())
        {
            var statusCode = executor.get_statusCode();
            var responseData = executor.get_responseData();

            Sys.Debug.trace(String.format("VisioWebAccess.RenderingArea._shapeInfoRequestCompletedHandler: StatusCode={0}", statusCode));

            var webRequestFailedErrorMessage = VisioWebAccess.Res.WebRequestFailed;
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
                        webRequestFailedErrorMessage,
                        webRequestFailedErrorMessage,
                        responseData));
                }
            }
            else
            {
                this._onUpdateError(VisioWebAccess.ScriptUtility.createErrorInfo(
                    webRequestFailedErrorMessage,
                    webRequestFailedErrorMessage));
            }
        }
        else if (executor.get_aborted())
        {
            Sys.Debug.trace("VisioWebAccess.RenderingArea._shapeInfoRequestCompletedHandler: Aborted");
            this._resetUpdateState();
        }
        else if (executor.get_timedOut())
        {
            var timeoutErrorMessage = VisioWebAccess.Res.WebRequestTimeout;
            Sys.Debug.trace("VisioWebAccess.RenderingArea._shapeInfoRequestCompletedHandler: TimedOut");
            this._onUpdateError(VisioWebAccess.ScriptUtility.createErrorInfo(
                timeoutErrorMessage,
                timeoutErrorMessage));
        }
        else
        {
            Sys.Debug.trace("VisioWebAccess.RenderingArea._shapeInfoRequestCompletedHandler: Error");
            this._onUpdateError(VisioWebAccess.ScriptUtility.createErrorInfo(
                webRequestFailedErrorMessage,
                webRequestFailedErrorMessage));
        }
    },

    _internalUpdate: function (shapeInfoXml)
    {ULSMyw:;ULSRwO:;
        this._isInternalUpdate = true;

        this._removeDynamicContent();
        this._createXmlDataIsland(shapeInfoXml);
        this._diagram.initialize(shapeInfoXml, this._requestedPageIndex);
        this._diagram._direction = this.get_direction();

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

    _computeOffsetsForNewZoom: function ()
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

    _requestErrorInfo: function ()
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

    _errorInfoRequestCompletedHandler: function (executor, eventArgs)
    {ULSMyw:;ULSRwO:;
        if (executor.get_responseAvailable())
        {
            var statusCode = executor.get_statusCode();
            var responseData = executor.get_responseData();

            Sys.Debug.trace(String.format("VisioWebAccess.RenderingArea._errorInfoRequestCompletedHandler: StatusCode={0}", statusCode));
            var webRequestFailedErrorMessage = VisioWebAccess.Res.WebRequestFailed;
            if (responseData != null && responseData.length > 0)
            {
                var errorInfo = VisioWebAccess.ScriptUtility.loadErrorInfo(executor.get_xml());
                if (errorInfo == null)
                {

                    errorInfo = VisioWebAccess.ScriptUtility.createErrorInfo(
                        webRequestFailedErrorMessage,
                        webRequestFailedErrorMessage,
                        responseData);
                }

                this._onUpdateError(errorInfo);
            }
            else
            {
                this._onUpdateError(VisioWebAccess.ScriptUtility.createErrorInfo(
                    webRequestFailedErrorMessage,
                    webRequestFailedErrorMessage));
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
                webRequestFailedErrorMessage,
                webRequestFailedErrorMessage));
        }
        else
        {
            var timeoutErrorMessage = VisioWebAccess.Res.WebRequestTimeout;
            Sys.Debug.trace("VisioWebAccess.RenderingArea._errorInfoRequestCompletedHandler: Error");
            this._onUpdateError(VisioWebAccess.ScriptUtility.createErrorInfo(
                timeoutErrorMessage,
                timeoutErrorMessage));
        }
    },

    _abortWebRequest: function ()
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

    _createXmlDataIsland: function (xml)
    {ULSMyw:;ULSRwO:;
        Sys.Debug.trace("VisioWebAccess.RenderingArea.createXmlDataIsland");

        this._xmlElement.text = ((xml != null) ? xml : "");
    },

    _updateView: function ()
    {ULSMyw:;ULSRwO:;
        throw Error.notImplemented();
    },

    _resetUpdateState: function ()
    {ULSMyw:;ULSRwO:;
        Sys.Debug.trace("VisioWebAccess.RenderingArea.resetUpdateState");

        this._isUpdating = false;
        this._isInternalUpdate = false;

        this._requestedPageIndex = -1;
        this._shapeName = null;

        this._webRequest = null;
        this._disableRefresh = false;
    },

    _onAfterUpdate: function ()
    {ULSMyw:;ULSRwO:;
        this._resetUpdateState();

        VisioWebAccess.ScriptUtility.raiseEvent(this, "afterupdate", null, true);
    },

    _onUpdateError: function (errorInfo)
    {ULSMyw:;ULSRwO:;
        this._resetUpdateState();
        this._forceRefresh = true;

        VisioWebAccess.ScriptUtility.raiseEvent(this, "updateerror", errorInfo, true);
    },

    _onUpdateCancel: function ()
    {ULSMyw:;ULSRwO:;
        this._resetUpdateState();
        this._forceRefresh = true;

        VisioWebAccess.ScriptUtility.raiseEvent(this, "updatecancel", null, true);
    },

    _removeDynamicContent: function ()
    {
    },

    _focusInHandler: function (eventObject)
    {
    },

    _focusOutHandler: function (eventObject)
    {
    },

    _mouseDownHandler: function (eventElement)
    {ULSMyw:;ULSRwO:;
        VisioWebAccess.ScriptUtility.raiseEvent(this._hyperlinkPane, "hidePopup", null, true);

        if (eventElement.button != Sys.UI.MouseButton.leftButton) { return; }

        eventElement.preventDefault();
        eventElement.stopPropagation();

        this._pointerPosition = { "x": eventElement.clientX, "y": eventElement.clientY };
        this._isDragging = false;
        this._preventClick = false;

        var element = this.get_element();
        VisioWebAccess.ScriptUtility.setActive(element);
    },

    _mouseUpHandler: function (eventElement)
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

        if (this._shapeToSelect != null)
        {
            var shapeId = this._shapeToSelect;
            this._shapeToSelect = null;

            var enablePopup = true;
            if (eventElement.ctrlKey || eventElement.metaKey)
            {
                // No need to display hyperlink popup in case the click is
                // accompanied by Ctrl/Meta Key. This is the event when user
                // is interested in a direct navigation (to default hyperlink)
                enablePopup = false;
            }

            if (!this._disableHyperlink && enablePopup)
            {
                var position = this._hyperlinkPane._convertToPosition(eventElement.clientX, eventElement.clientY, 0, 0);
                this._hyperlinkPane.updatePosition(position.x, position.y);
            }

            if (!this._disableSelection)
            {
                this.selectShapeById(shapeId, true);

                var page = this._diagram.getCurrentPage();
                if (page != null)
                {
                    this.saveDiagramState(page, enablePopup);
                }
                this._exportShapeData(shapeId, page);
            }

            if (!this._disableHyperlink && enablePopup)
            {
                this.processHyperlinks(shapeId);
            }
        }

        this._pointerPosition = null;

        if (!this._hyperlinkPane.get_visible())
        {
            VisioWebAccess.ScriptUtility.setActive(element);
        }
    },

    _exportShapeData: function (shapeId, page)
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
                            var dataValue = shapeData.formattedValue;
                            if (dataValue == null) dataValue = shapeData.value;
                            shapeDataValue += String.format("&{0}={1}", this._shapeDataNames[index], dataValue);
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

    _mouseMoveHandler: function (eventElement)
    {ULSMyw:;ULSRwO:;
        if (this._duringTouchEvent) { return; }
        if (eventElement.ctrlKey) { return; }
        if (this._pointerPosition == null) { return; }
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

        var pointerPosition = { "x": eventElement.clientX, "y": eventElement.clientY };

        this.panDelta(
            this._pointerPosition.x - pointerPosition.x,
            this._pointerPosition.y - pointerPosition.y);

        this._pointerPosition = pointerPosition;
    },

    _mouseWheelHandler: function (eventObject)
    {ULSMyw:;ULSRwO:;
        if (this._disableZoom) { return; }

        eventObject.preventDefault();
        eventObject.stopPropagation();

        if (this.isUpdating()) return;

        var wheelData = eventObject.detail ? (eventObject.detail * -1) : window.event.wheelDelta;

        var modValue = this.getZoomValue() % this._zoomDelta;
        var deltaValue = 0;

        if (wheelData < 0)
        {
            deltaValue = (modValue == 0) ? -this._zoomDelta : -modValue;
        }
        else if (wheelData > 0)
        {
            deltaValue = (modValue == 0) ? this._zoomDelta : (this._zoomDelta - modValue);
        }

        var zoomPoint = this._computeZoomPoint(eventObject.clientX, eventObject.clientY);
        var zoomValue = this.getZoomValue() + deltaValue;
        this.zoom(zoomValue, zoomPoint);
    },

    _touchStartHandler: function (eventElement)
    {ULSMyw:;ULSRwO:;
        VisioWebAccess.ScriptUtility.raiseEvent(this._hyperlinkPane, "hidePopup", null, true);

        this._duringTouchEvent = true;
        this._setPointerCaptureForIE(eventElement);
        var pointers = eventElement.touches;
        if (pointers.length > 2) { return; }
        else if (pointers.length == 2)
        {
            Sys.Debug.trace("VisioWebAccess.RenderingArea.pinchZoomStart");
            this._isPinching = true;
            this._prevPinchDistance = this._computeDistance(pointers[0], pointers[1]);
            this._pinchZoomPoint = this._computePinchCenterPoint(pointers[0], pointers[1]);
        }
        else
        {
            this._pointerPosition = { "x": pointers[0].pageX, "y": pointers[0].pageY };
            this._isTouchPanning = false;
        }
    },

    _touchMoveHandler: function (eventElement)
    {ULSMyw:;ULSRwO:;
        this._setPointerCaptureForIE(eventElement);
        var pointers = eventElement.touches;
        if (pointers.length > 2) { return; }

        eventElement.preventDefault();
        eventElement.stopPropagation();

        if (pointers.length == 2 && this._isPinching)
        {
            if (this._disableZoom) { return; }

            var newDistance = this._computeDistance(pointers[0], pointers[1]);
            var zoomAmount = (newDistance - this._prevPinchDistance) / 2;
            if (Math.abs(zoomAmount) > this._touchDistanceThreshold)
            {
                var zoomValue = this.getZoomValue() + zoomAmount;
                var zoomPoint = this._computeZoomPoint(this._pinchZoomPoint.x, this._pinchZoomPoint.y);
                this.zoom(zoomValue, zoomPoint);
                this._prevPinchDistance = newDistance;
            }
        }
        else if (pointers.length == 1)
        {
            if (this._pointerPosition == null) { return; }
            if (this._disablePan) { return; }

            var pointerPosition = { "x": pointers[0].pageX, "y": pointers[0].pageY };
            var xDelta = this._pointerPosition.x - pointerPosition.x;
            var yDelta = this._pointerPosition.y - pointerPosition.y;

            if (Math.abs(xDelta) > this._touchDistanceThreshold || Math.abs(yDelta) > this._touchDistanceThreshold)
            {
                if (!this._isTouchPanning)
                {
                    Sys.Debug.trace("VisioWebAccess.RenderingArea.touchPanStart");
                    this._isTouchPanning = true;
                }

                this.panDelta(xDelta, yDelta);
            }

            this._pointerPosition = pointerPosition;
        }
    },

    _touchEndHandler: function (eventElement)
    {ULSMyw:;ULSRwO:;
        this._duringTouchEvent = false;
        this._setPointerCaptureForIE(eventElement);
        if (this._isPinching)
        {
            this._releaseTouchVariables();
            Sys.Debug.trace("VisioWebAccess.RenderingArea.pinchZoomStop");
            return;
        }
        else if (this._isTouchPanning)
        {
            this._releaseTouchVariables();
            Sys.Debug.trace("VisioWebAccess.RenderingArea.touchPanStop");
            return;
        }

        var pointers = eventElement.touches;
        this._numberOfTaps++;

        if (this._numberOfTaps == 1)
        {
            this._firstTapTimeStamp = eventElement.timeStamp;
            this._firstTapPosition = this._pointerPosition;
        }
        else if (this._numberOfTaps == 2)
        {
            if (this._disableZoom)
            {
                this._releaseTouchVariables();
                return;
            }

            if (this._firstTapPosition && this._pointerPosition)
            {
                var secondTapWithinX = Math.abs(this._pointerPosition.x - this._firstTapPosition.x) <= this._doubleTapDistanceThreshold;
                var secondTapWithinY = Math.abs(this._pointerPosition.y - this._firstTapPosition.y) <= this._doubleTapDistanceThreshold;
                var secondTapWithinTime = ((eventElement.timeStamp - this._firstTapTimeStamp) < this._doubleTapTimeThreshold);
                if (secondTapWithinTime && secondTapWithinX && secondTapWithinY)
                {
                    Sys.Debug.trace("double tap to zoom");

                    eventElement.preventDefault();
                    eventElement.stopPropagation();

                    var doubleTapZoomValues = this._getDoubleTapZoomValues();
                    if (++this._doubleTapZoomIndex >= doubleTapZoomValues.length)
                    {
                        this._doubleTapZoomIndex = 0;
                    }

                    var zoomValue = doubleTapZoomValues[this._doubleTapZoomIndex];
                    var zoomPoint = this._computeZoomPoint(this._pointerPosition.x, this._pointerPosition.y);
                    this.zoom(zoomValue, zoomPoint);
                    this._numberOfTaps = 0;
                }
            }
        }
        else
        {
            this._numberOfTaps = 0;
        }

        this._pointerPosition = null;
    },

    _keyDownHandler: function (eventObject)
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
            case 82:
                if (eventObject.altKey) {
                    preventDefault = this._handleCommentsPanelActivationKey(eventObject);
                }
                break;
            case 83:
                if (eventObject.altKey) {
                    preventDefault = this._handleShapeInfoPanelActivationKey(eventObject);
                }
                break;
            case 109:
            case 189:
                if (!eventObject.ctrlKey)
                {
                    var modValue = this.getZoomValue() % this._zoomDelta;
                    var value = (modValue == 0) ? this._zoomDelta : modValue;
                    if (!this._disableZoom && !this.isUpdating()) this.zoomDelta(-value);
                }
                break;
            case 107:
            case 187:
                if (!eventObject.ctrlKey)
                {
                    var modValue = this.getZoomValue() % this._zoomDelta;
                    var value = (modValue == 0) ? this._zoomDelta : (this._zoomDelta - modValue);
                    if (!this._disableZoom && !this.isUpdating()) this.zoomDelta(value);
                }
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

    _handleSelection: function (eventObject)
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
            this.selectShapeAtIndex(-1, true);

            preventDefault = false;
        }
        else
        {
            var shape = this._diagram.getShapeAtIndex(index);
            if (shape != null)
            {
                this.selectShapeAtIndex(index, true);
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

    _handleCommentsPanelActivationKey: function (eventObject) {ULSMyw:;ULSRwO:;
        var preventDefault = false;
        if (this._isCommentsPaneAvailable && eventObject.altKey && this._commentingPane != null) {
            eventObject.preventDefault();
            eventObject.stopPropagation();
            this._commentingPane.show();
            this._commentingPane.setFocusOnDefaultElement();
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

    _handleEnterKeyDown: function (eventObject)
    {ULSMyw:;ULSRwO:;
        var preventDefault = false;
        var selectedShape = this._diagram.getSelectedShape();
        if (selectedShape != null)
        {
            if (eventObject.ctrlKey && this._isShapeInfoPaneAvailable)
            {
                if (this._shapeInfoPane.get_visible())
                {
                    this._shapeInfoPane.hide();
                }
                else
                {
                    this._shapeInfoPane.show(false);
                }

                preventDefault = true;
            }
            else
            {
                // Launch hyperlink popup on enter key press.
                // Will be dispalyed at the bottom left corner of the shape.

                // Get the current page
                var page = this._diagram.getCurrentPage();

                // Get the shape bounds
                var bounds = this.getShapeBounds(selectedShape.name, this.getZoomValue());

                // Compute the position to display the hyperlinkPane
                var position = { "x": 0, "y": 0 };
                position.x = bounds.x - page.offsetX;
                position.y = bounds.y - page.offsetY  + bounds.height;

                this._hyperlinkPane.updatePosition(position.x, position.y);

                preventDefault = this.processHyperlinks(selectedShape.name, false);
            }
        }

        return preventDefault;
    },

    _getDoubleTapZoomValues: function ()
    {ULSMyw:;ULSRwO:;
        var zoomToFitPercent = Math.floor(this._getZoomToFitPercent() * 100);

        if (zoomToFitPercent < 70)
        {
            return new Array(zoomToFitPercent, 75, 100, 200);
        }
        else if (zoomToFitPercent > 80 && zoomToFitPercent < 95)
        {
            return new Array(75, zoomToFitPercent, 100, 200);
        }
        else if (zoomToFitPercent > 105 && zoomToFitPercent < 195)
        {
            return new Array(75, 100, zoomToFitPercent, 200);
        }
        else if (zoomToFitPercent > 205)
        {
            return new Array(75, 100, 200, zoomToFitPercent);
        }
        else
        {
            return new Array(75, 100, 200);
        }
    },

    _computeZoomPoint: function (x, y)
    {ULSMyw:;ULSRwO:;
        var elemPosition = Sys.UI.DomElement.getLocation(this.get_element());
        var viewPosition = this.getViewPosition()
        var zoomPoint = { "x": 0, "y": 0 };
        zoomPoint.x = x - elemPosition.x + viewPosition.x;
        zoomPoint.y = y - elemPosition.y + viewPosition.y;
        return zoomPoint;
    },

    _computeDistance: function (pointer1, pointer2)
    {ULSMyw:;ULSRwO:;
        var x = pointer1.pageX - pointer2.pageX;
        var y = pointer1.pageY - pointer2.pageY;
        return Math.sqrt(x * x + y * y);
    },

    _computePinchCenterPoint: function (pointer1, pointer2)
    {ULSMyw:;ULSRwO:;
        var zoomPoint = { "x": 0, "y": 0 };
        zoomPoint.x = (pointer1.pageX + pointer2.pageX) / 2;
        zoomPoint.y = (pointer1.pageY + pointer2.pageY) / 2;
        return zoomPoint;
    },

    _releaseTouchVariables: function ()
    {ULSMyw:;ULSRwO:;
        this._isPinching = false;
        this._isTouchPanning = false;
        this._numberOfTaps = 0;
        this._pointerPosition = null;
    },

    _setPointerCaptureForIE: function (eventElement)
    {ULSMyw:;ULSRwO:;
        var pointers = eventElement.touches;
        if (document.documentElement.msContentZoomFactor && document.documentElement.msContentZoomFactor > 1)
        {
            if (eventElement.preventMouseEvent) { eventElement.preventMouseEvent(); }
            var element = this.get_element();
            for (var i = 0; i < pointers.length; ++i)
            {
                if (element.msSetPointerCapture) { element.msSetPointerCapture(pointers[i].identifier) };
            }
        }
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

    this._pageSize = { "width": 0, "height": 0 };

    this._pageHostElement = null;
    this._backDivElement = null;
    this._foreDivElement = null;
    this._backImgElement = null;
    this._foreImgElement = null;
    this._containerElement = null;
    this._mapElement = null;

    this._image = new Image();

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
        return this._pageSize;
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
        this._backImgElement.src = this._image.src;

        VisioWebAccess.ScriptUtility.zoom(this._backDivElement, value);
        VisioWebAccess.ScriptUtility.zoom(this._foreDivElement, value);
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

    _initializeLayout: function()
    {ULSMyw:;ULSRwO:;
        VisioWebAccess.RasterRenderingArea.callBaseMethod(this, "_initializeLayout");

        var element = this.get_element();
        var divElements = element.getElementsByTagName("DIV");

        this._pageHostElement = divElements[0];
        this._backDivElement = divElements[1];
        this._foreDivElement = divElements[2];
        this._containerElement = divElements[3];
        this._mapElement = element.getElementsByTagName("MAP")[0];
        this._backImgElement = element.getElementsByTagName("IMG")[0];
        this._foreImgElement = element.getElementsByTagName("IMG")[1];

        this._overlayManager = new VisioWebAccess.RasterOverlayManager(this._containerElement);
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

        this._pageSize = { "width": this._image.width, "height": this._image.height };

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
        return (this._backImgElement.src.length == 0);
    },

    _updateView: function()
    {ULSMyw:;ULSRwO:;
        Sys.Debug.trace("VisioWebAccess.RasterRenderingArea.updateView");
        
        this._foreImgElement.src = this._image.src;

        this._createMap();
    },

    _createMap: function()
    {ULSMyw:;ULSRwO:;
        Sys.Debug.trace("VisioWebAccess.RasterRenderingArea.createMap");

        if (this._diagram._document == null)
        {
            return;
        }

        var element = this.get_element();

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

        var areaElement = document.createElement("area");
        areaElement.name = shapeName;
        areaElement.shape = shapeType;
        areaElement.coords = shapeCoords;
        areaElement.tabIndex = -1;
        areaElement.hideFocus = true;
        var areaElementTitle;

        if (!this._disableHyperlink && shapeItem.hyperlink != null)
        {
            var href = shapeItem.hyperlink.value;
            var title = shapeItem.hyperlink.description;

            if (title == null || title.length == 0)
            {
                title = href;
            }

            areaElement.href = href;
            areaElementTitle = String.format("{0} \n{1}", title, VisioWebAccess.Res.CtrlClickDetails_15);
        }
        else
        {
            areaElement.nohref = true;
            areaElementTitle = shapeDisplayName;
        }


        if (!this._disableSelection)
        {
            areaElement.title = areaElementTitle;
        }

        var _coordsAttribute = document.createAttribute("_coords");
        _coordsAttribute.value = shapeCoords;
        areaElement.attributes.setNamedItem(_coordsAttribute);

        return areaElement;
    },

    _onAfterUpdate: function()
    {ULSMyw:;ULSRwO:;
        this._pageHostElement.style.opacity = 1.0; 
        this._pageHostElement.style.display = "inline";
        this._backImgElement.style.display = "inline";

        VisioWebAccess.RasterRenderingArea.callBaseMethod(this, "_onAfterUpdate");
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
        this._foreImgElement.style.cursor = ("" != areaElement.href) ? "pointer" : "default";

        VisioWebAccess.ScriptUtility.raiseEvent(this, "shapemouseenter", areaElement.name, true);
    },

    _areaMouseOutHandler: function(eventElement)
    {ULSMyw:;ULSRwO:;
        eventElement.preventDefault();
        eventElement.stopPropagation();

        if (eventElement.target.tagName != "AREA") { return; }

        var areaElement = eventElement.target;
        this._foreImgElement.style.cursor = "";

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

        if (eventElement.ctrlKey || eventElement.metaKey)
        {
            var link = eventElement.target.href;
            if (link != null && link.length > 0)
            {
                VisioWebAccess.ScriptUtility.raiseEvent(this, "navigate", link);
            }
        }

    }
}

VisioWebAccess.RasterRenderingArea.registerClass("VisioWebAccess.RasterRenderingArea", VisioWebAccess.RenderingArea);
 
//!-----------------------------------------------------------------------
//! Copyright (C) Microsoft Corporation. All rights reserved.
//!-----------------------------------------------------------------------
//! RasterRenderingArea15.js
//! Microsoft Office Visio Web Access Shape Builder Raster Rendering Area.

Type.registerNamespace("VisioWebAccess");

VisioWebAccess.RasterRenderingArea15 = function(element)
{ULSMyw:;ULSRwO:;
    VisioWebAccess.RasterRenderingArea15.initializeBase(this, [element]);

    this._imageItems = null;
    this._pageSize = { "width": 0, "height": 0 };    
    this._forePage = null;
    this._backPage = null;    
    this._staticContent = false;
    this._ariaNotifierElement = null;

    this._serviceProxy = null;
    this._operationCompletedCallback = null;
    this._requestCompletedCallback = null;

    this._areaMouseOverDelegate = null;
    this._areaMouseOutDelegate = null;
    this._areaMouseDownDelegate = null;
    this._areaClickDelegate = null;
    this._clickDelegate = null;

    this._commentingPane = null;
    this._crossFadeTransition = null;

    this._shapeInfo = null;
}

VisioWebAccess.RasterRenderingArea15.prototype =
{
    initialize: function ()
    {ULSMyw:;ULSRwO:;
        Sys.Debug.trace("VisioWebAccess.RasterRenderingArea15.initialize");

        VisioWebAccess.RasterRenderingArea15.callBaseMethod(this, "initialize");

        this._serviceProxy = new VisioWebAccess.ServiceProxy(this._diagramRequestUrl);
        this._serviceProxy.initialize();

        this._crossFadeTransition = new VisioWebAccess.CrossFadeTransition();
    },

    dispose: function ()
    {ULSMyw:;ULSRwO:;
        Sys.Debug.trace("VisioWebAccess.RasterRenderingArea15.dispose");

        this._crossFadeTransition.stop();

        this._imageItems = null;

        if (this._forePage != null)
        {
            this._forePage.dispose();
            this._forePage = null;
        }

        if (this._backPage != null)
        {
            this._backPage.dispose();
            this._backPage = null;
        }

        if (this._serviceProxy != null)
        {
            this._serviceProxy.dispose();
            this._serviceProxy = null;
        }

        this._operationCompletedCallback = null;
        this._requestCompletedCallback = null;

        this._areaMouseOverDelegate = null;
        this._areaMouseOutDelegate = null;
        this._areaMouseDownDelegate = null;
        this._areaClickDelegate = null;

        var element = this.get_element();
        if (element) $removeHandler(element, "click", this._clickDelegate);
        this._clickDelegate = null;

        VisioWebAccess.RasterRenderingArea15.callBaseMethod(this, "dispose");
    },

    update: function (pageName, shapeName, zoomValue, disableRefresh)
    {ULSMyw:;ULSRwO:;
        var staticContent = this._staticContent;
        this._staticContent = false;
        var forceRefresh = this._forceRefresh;
        this._forceRefresh = false;

        if (!VisioWebAccess.RasterRenderingArea15.callBaseMethod(this, "update", [pageName, shapeName, zoomValue, disableRefresh]))
        {
            return false;
        }

        var pageId = (this._requestedPageIndex >= 0) ? ~this._requestedPageIndex : -1;

        this._imageItems = null;
        this._backPage.clear();

        this._serviceProxy.getRasterDiagramAsync(this._fileGuid, this._diagramPath, pageId, staticContent, forceRefresh, this._operationCompletedCallback, this._requestCompletedCallback, this._isHighContrast, this._backgroundColor , this._foregroundColor);

        return true;
    },

    cancelUpdate: function ()
    {ULSMyw:;ULSRwO:;
        this._isUpdating = false;

        this._serviceProxy._reset(VisioWebAccess.RequestStatus.aborted);

        if (!this._isInternalUpdate)
        {
            this._onUpdateCancel();
        }
    },

    getPageSize: function ()
    {ULSMyw:;ULSRwO:;
        return this._pageSize;
    },

    getViewPosition: function ()
    {ULSMyw:;ULSRwO:;
        var styleLeft = parseInt(this._forePage._pageHostElement.style.left);
        var styleTop = parseInt(this._forePage._pageHostElement.style.top);
        if (isNaN(styleLeft)) styleLeft = 0;
        if (isNaN(styleTop)) styleTop = 0;

        var position = { "x": -styleLeft, "y": -styleTop };
        return position;
    },

    panCommentedShapeInView: function (shapeName)
    {ULSMyw:;ULSRwO:;
        var iconBounds = this.getZoomedBounds(this._getCommentIconBounds(shapeName), this.getZoomValue());
        var shapeBounds = this.getShapeBounds(shapeName, this.getZoomValue());
        if (iconBounds == null || shapeBounds == null) { return; }

        // union the two bounds.
        var minx = Math.min(shapeBounds.x, iconBounds.x);
        var miny = Math.min(shapeBounds.y, iconBounds.y);
        var maxx = Math.max(shapeBounds.x + shapeBounds.width, iconBounds.x + iconBounds.width);
        var maxy = Math.max(shapeBounds.y + shapeBounds.height, iconBounds.y + iconBounds.height);

        shapeBounds.x = minx;
        shapeBounds.y = miny;
        shapeBounds.width = maxx - minx;
        shapeBounds.height = maxy - miny;

        var viewPosition = this.getViewPosition();
        var viewSize = this.getViewSize();

        var commentingPaneBounds = Sys.UI.DomElement.getBounds(this._commentingPane.get_element());
        var deltaX
        var deltaW

        if (this._direction == "rtl")
        {
            deltaX = commentingPaneBounds.width;
            deltaW = 0;
        }
        else
        {
            deltaX = 0;
            deltaW = commentingPaneBounds.width;
        }

        var panX = Math.min(shapeBounds.x - deltaX, Math.max(viewPosition.x, shapeBounds.x + shapeBounds.width - viewSize.width + deltaW));
        var panY = Math.min(shapeBounds.y, Math.max(viewPosition.y, shapeBounds.y + shapeBounds.height - viewSize.height));

        this.pan(panX, panY);
    },

    getShapeName: function (shapeElement)
    {ULSMyw:;ULSRwO:;
        if (shapeElement != null &&
            shapeElement.tagName == "AREA" &&
            shapeElement.parentNode == this._forePage._mapElement)
        {
            return shapeElement.name;
        }

        return null;
    },

    isFirstUpdate: function ()
    {ULSMyw:;ULSRwO:;
        return this._forePage._backImgElement.src.length == 0;
    },

    _initializeLayout: function ()
    {ULSMyw:;ULSRwO:;
        VisioWebAccess.RasterRenderingArea15.callBaseMethod(this, "_initializeLayout");

        var element = this.get_element();

        this._forePage = new VisioWebAccess.RasterPage();
        var forePageElement = $get(String.format("{0}_ForePage", element.id), element);
        this._forePage.initialize(forePageElement);

        this._backPage = new VisioWebAccess.RasterPage();
        var backPageElement = $get(String.format("{0}_BackPage", element.id), element);
        this._backPage.initialize(backPageElement);

        this._ariaNotifierElement = $get(String.format("{0}_AriaNotifierDiv", element.id), element);

        this._overlayManager = this._forePage._overlayManager;
        this._highlightManager = this._forePage._highlightManager;
        this._selectionManager = this._forePage._selectionManager;
    },

    _initializeHandlers: function ()
    {ULSMyw:;ULSRwO:;
        VisioWebAccess.RasterRenderingArea15.callBaseMethod(this, "_initializeHandlers");

        if (this._operationCompletedCallback == null)
        {
            this._operationCompletedCallback = Function.createDelegate(this, this._operationCompletedHandler);
        }

        if (this._requestCompletedCallback == null)
        {
            this._requestCompletedCallback = Function.createDelegate(this, this._requestCompletedHandler);
        }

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

        if (this._clickDelegate == null)
        {
            this._clickDelegate = Function.createDelegate(this, this._clickHandler);
            $addHandler(this.get_element(), "click", this._clickDelegate);
        }
    },

    _requestCompletedHandler: function (requestType, itemName, responseData)
    {ULSMyw:;ULSRwO:;
        Sys.Debug.trace(String.format("VisioWebAccess.RasterRenderingArea15._requestCompletedHandler(requestType={0}, itemName={1})", requestType, itemName));

        switch (requestType)
        {
            case VisioWebAccess.RequestType.getRasterPage:
                break;

            case VisioWebAccess.RequestType.getRasterPageItem:
                switch (itemName)
                {
                    case VisioWebAccess.RasterPageItem.image0:
                        this._handleImage(responseData, 0);
                        break;

                    case VisioWebAccess.RasterPageItem.image1:
                        this._handleImage(responseData, 1);
                        break;

                    case VisioWebAccess.RasterPageItem.image2:
                        this._handleImage(responseData, 2);
                        break;

                    case VisioWebAccess.RasterPageItem.image3:
                        this._handleImage(responseData, 3);
                        break;

                    case VisioWebAccess.RasterPageItem.shapeInfo:
                        this._handleShapeInfo(responseData);
                        break;

                    case VisioWebAccess.RasterPageItem.comments:
                        this._handleComments(responseData);
                        break;

                    default:
                        throw Error.invalidOperation();
                }
                break;

            default:
                throw Error.invalidOperation();
        }
    },

    _operationCompletedHandler: function (status, data)
    {ULSMyw:;ULSRwO:;
        Sys.Debug.trace(String.format("VisioWebAccess.RasterRenderingArea15._operationCompletedHandler(status={0})", status));

        switch (status)
        {
            case VisioWebAccess.RequestStatus.complete:
                this._zoomContent(this._zoomValue / 100);

                if (this._commentingPane != null)
                {
                    this._commentingPane._setReadOnly(this._diagram.getReadOnly());
                    this._commentingPane._newCommentButton.set_enabled(!this._diagram.getReadOnly());
                    if (this._commentingPane.get_visible())
                    {
                        this._commentingPane._showCommentIcons(true);
                    }
                }

                this._onAfterUpdate();
                break;
            case VisioWebAccess.RequestStatus.failed:
                this._onUpdateError(data);
                break;
            case VisioWebAccess.RequestStatus.aborted:
                this._onUpdateCancel();
                break;
            default:
                throw Error.invalidOperation();
        }
    },

    _handleShapeInfo: function (shapeInfo)
    {ULSMyw:;ULSRwO:;
        Sys.Debug.trace("VisioWebAccess.RasterRenderingArea15._handleShapeInfo");

        this._shapeInfo = shapeInfo;
        this._backPage._diagramReady = true;

        if (this._backPage._imageReady)
        {
            this._internalUpdate();
        }
    },

    _handleImage: function (image, index)
    {ULSMyw:;ULSRwO:;
        Sys.Debug.trace(String.format("VisioWebAccess.RasterRenderingArea15._handleImage(index={0})", index));

        var imageItem = { "image": image, "scale": this._getImageScale(index) };

        if (this._imageItems == null)
        {
            this._imageItems = new Array();
            this._imageItems[index] = imageItem;

            this._pageSize = {
                "width": Math.round(image.width / imageItem.scale),
                "height": Math.round(image.height / imageItem.scale)
            };

            this._backPage._foreImgElement.src = image.src;
            this._backPage._foreImgElement.width = this._pageSize.width;
            this._backPage._foreImgElement.height = this._pageSize.height;
            this._backPage._imageReady = true;
            this._backPage._imageItems = this._imageItems;

            if (this._backPage._diagramReady)
            {
                this._internalUpdate();
            }
        }
        else
        {
            this._imageItems[index] = imageItem;

            this._zoomContent(this._zoomValue / 100);
        }
    },

    _getZoomToFitPercent: function (dimension)
    {ULSMyw:;ULSRwO:;

        Sys.Debug.trace("VisioWebAccess.RasterRenderingArea15._getZoomToFitPercent");

        var zoomPercent = VisioWebAccess.RasterRenderingArea15.callBaseMethod(this, "_getZoomToFitPercent");

        if (0.4 < zoomPercent)
        {
            var zoomValue = zoomPercent * 100;
            var zoomValue1 = zoomValue % 20;
            zoomValue -= zoomValue1;
            zoomPercent = zoomValue / 100;
        }

        return zoomPercent;
    },

    _handleComments: function (comments)
    {ULSMyw:;ULSRwO:;
        Sys.Debug.trace("VisioWebAccess.RasterRenderingArea15._handleComments");

        this._commentingPane.loadComments(comments);
    },

    _internalUpdate: function ()
    {ULSMyw:;ULSRwO:;
        Sys.Debug.trace("VisioWebAccess.RasterRenderingArea15._internalUpdate");

        this._isInternalUpdate = true;

        this._diagram.initialize(this._shapeInfo, this._requestedPageIndex);
        this._diagram._direction = this.get_direction();
        this._shapeInfo = null;

        this._createMap();

        this._computeOffsetsForNewZoom();

        this.zoom(this._newZoomValue);
        if (this._newZoomValue > 0) this._panDefault();
        this._newZoomValue = null;

        if (this._shapeName != null)
        {
            this.centerShapeInView(this._shapeName);
            this._shapeName = null;
        }

        if (this._backPage._backImgElement.style.display == "none")
        {
            this._backPage._backImgElement.style.display = "inline";
        }

        if (Sys.Browser.agent != Sys.Browser.InternetExplorer || Sys.Browser.documentMode >= 9)
        {
            this._crossFadeTransition.start(this._forePage._pageHostElement, this._backPage._pageHostElement);
        }
        else
        {
            this._backPage._pageHostElement.style.opacity = 1.0;
            this._backPage._pageHostElement.style.display = "inline";
            this._forePage._pageHostElement.style.display = "none"
        }

        var forePage = this._forePage;
        this._forePage = this._backPage;
        this._backPage = forePage;

        this._overlayManager = this._forePage._overlayManager;
        this._highlightManager = this._forePage._highlightManager;
        this._selectionManager = this._forePage._selectionManager;

        this._isInternalUpdate = false;
    },

    _createMap: function ()
    {ULSMyw:;ULSRwO:;
        Sys.Debug.trace("VisioWebAccess.RasterRenderingArea15.createMap");

        if (this._diagram._document == null)
        {
            return;
        }

        var element = this.get_element();

        var xPath = "/Page/Shapes/Shape";
        var outlineNodeList = VisioWebAccess.ScriptUtility.selectNodes(this._diagram._document.documentElement, xPath);
        var pathNodeList = null;
        var i = 0;
        var j = 0;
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
            pathNodeList = VisioWebAccess.ScriptUtility.selectNodes(outlineNode, "Path");
            Sys.Debug.assert(pathNodeList != null);
            if (pathNodeList == null) continue;

            shapeName = outlineNode.getAttribute("Name");
            shapeItem = this._diagram.getShapeByName(shapeName);
            if (shapeItem == null) continue;

            for (j = 0; j < pathNodeList.length; j++)
            {
                pathNode = pathNodeList[j];
                shapeType = pathNode.getAttribute("Shape");
                shapeCoords = pathNode.getAttribute("Data");

                areaElement = this._createAreaElement(shapeItem, shapeType, shapeCoords);
                if (areaElement != null)
                {
                    this._backPage._mapElement.insertBefore(areaElement, null);
                    shapeItem._areaElement = areaElement;

                    $addHandler(areaElement, "mouseover", this._areaMouseOverDelegate);
                    $addHandler(areaElement, "mouseout", this._areaMouseOutDelegate);
                    $addHandler(areaElement, "mousedown", this._areaMouseDownDelegate);
                    $addHandler(areaElement, "click", this._areaClickDelegate);
                }
            }
        }
    },

    _createAreaElement: function (shapeItem, shapeType, shapeCoords)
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
        var shapeText = shapeItem.shapeText;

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

        var areaElement = document.createElement("area");
        areaElement.name = shapeName;
        areaElement.shape = shapeType;
        areaElement.coords = shapeCoords;
        if (shapeText != null)
        {
            areaElement.alt = shapeText;
        }
        areaElement.tabIndex = -1;
        areaElement.hideFocus = true;
        var areaElementTitle;

        if (!this._disableHyperlink && shapeItem.hyperlink != null)
        {
            var href = shapeItem.hyperlink.value;
            var title = shapeItem.hyperlink.description;

            if (title == null || title.length == 0)
            {
                title = href;
            }

            areaElement.href = href;
            areaElementTitle = String.format("{0} \n{1}", title, VisioWebAccess.Res.CtrlClickDetails_15);

        }
        else
        {
            areaElement.nohref = true;
            areaElementTitle = String.format("{0} \n{1}", shapeDisplayName, shapeText);
        }

        if (!this._disableSelection)
        {
            areaElement.title = areaElementTitle;
        }

        var _coordsAttribute = document.createAttribute("_coords");
        _coordsAttribute.value = shapeCoords;
        areaElement.attributes.setNamedItem(_coordsAttribute);

        return areaElement;
    },

    _panInternal: function (panX, panY)
    {ULSMyw:;ULSRwO:;
        var rasterPage = this._isInternalUpdate ? this._backPage : this._forePage;

        rasterPage._pageHostElement.style.left = String.format("{0}px", -Math.round(panX));
        rasterPage._pageHostElement.style.top = String.format("{0}px", -Math.round(panY));
    },

    _zoomContent: function (value)
    {ULSMyw:;ULSRwO:;
        var rasterPage = this._isInternalUpdate ? this._backPage : this._forePage;
        if (rasterPage._imageReady)
        {
            var imageItem = this._selectImageItem(rasterPage._imageItems, value);

            Sys.Debug.trace(String.format("VisioWebAccess.RasterRenderingArea15._zoomContent(zoomValue={0}, imageScale={1})", value, imageItem.scale));

            rasterPage._pageHostElement.style.width = (this._pageSize.width * this._zoomValue / 100) + "px";
            rasterPage._pageHostElement.style.height = (this._pageSize.height * this._zoomValue / 100) + "px";

            rasterPage._backImgElement.src = imageItem.image.src;
            VisioWebAccess.ScriptUtility.zoom(rasterPage._backDivElement, value / imageItem.scale);
            VisioWebAccess.ScriptUtility.zoom(rasterPage._foreDivElement, value / 1.0);

            if (this._selectionManager)
            {
                var shape = this._diagram.getSelectedShape();
                if (shape && shape.layout)
                {
                    this._selectionManager.select(shape.layout, value, true);
                }
            }
        }
    },

    _selectImageItem: function (imageItems, scale)
    {ULSMyw:;ULSRwO:;
        var imageItem;
        if (scale <= 0.4)
        {
            imageItem = imageItems[0];
            if (imageItem != null) return imageItem;
            imageItem = imageItems[1];
            if (imageItem != null) return imageItem;
            imageItem = imageItems[2];
            if (imageItem != null) return imageItem;
            imageItem = imageItems[3];
            if (imageItem != null) return imageItem;
        }
        else if (scale <= 0.6)
        {
            imageItem = imageItems[1];
            if (imageItem != null) return imageItem;
            imageItem = imageItems[2];
            if (imageItem != null) return imageItem;
            imageItem = imageItems[3];
            if (imageItem != null) return imageItem;
            imageItem = imageItems[0];
            if (imageItem != null) return imageItem;
        }
        else if (scale <= 0.8)
        {
            imageItem = imageItems[2];
            if (imageItem != null) return imageItem;
            imageItem = imageItems[3];
            if (imageItem != null) return imageItem;
            imageItem = imageItems[1];
            if (imageItem != null) return imageItem;
            imageItem = imageItems[0];
            if (imageItem != null) return imageItem;
        }
        else
        {
            imageItem = imageItems[3];
            if (imageItem != null) return imageItem;
            imageItem = imageItems[2];
            if (imageItem != null) return imageItem;
            imageItem = imageItems[1];
            if (imageItem != null) return imageItem;
            imageItem = imageItems[0];
            if (imageItem != null) return imageItem;
        }

        throw Error.invalidOperation();
    },

    _selectShapeInternal: function (shape)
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

        VisioWebAccess.ScriptUtility.focusAreaElement(element);
    },

    _getImageScale: function (index)
    {ULSMyw:;ULSRwO:;
        switch (index)
        {
            case 0:
                return 0.4;
            case 1:
                return 0.6;
            case 2:
                return 0.8;
            case 3:
                return 1.2;
            default:
                throw Error.invalidOperation();
        }
    },

    _areaMouseOverHandler: function (eventElement)
    {ULSMyw:;ULSRwO:;
        eventElement.preventDefault();
        eventElement.stopPropagation();

        if (eventElement.target.tagName != "AREA") { return; }

        var areaElement = eventElement.target;
        this._forePage._foreImgElement.style.cursor = ("" != areaElement.href) ? "pointer" : "default";

        VisioWebAccess.ScriptUtility.raiseEvent(this, "shapemouseenter", areaElement.name, true);
    },

    _areaMouseOutHandler: function (eventElement)
    {ULSMyw:;ULSRwO:;
        eventElement.preventDefault();
        eventElement.stopPropagation();

        if (eventElement.target.tagName != "AREA") { return; }

        var areaElement = eventElement.target;
        this._forePage._foreImgElement.style.cursor = "";

        VisioWebAccess.ScriptUtility.raiseEvent(this, "shapemouseleave", areaElement.name, true);
    },

    _areaMouseDownHandler: function (eventElement)
    {ULSMyw:;ULSRwO:;
        if (eventElement.target.tagName != "AREA") { return; }

        this._shapeToSelect = eventElement.target.name;
    },

    _areaClickHandler: function (eventElement)
    {ULSMyw:;ULSRwO:;
        eventElement.preventDefault();
        eventElement.stopPropagation();

        if (this._preventClick)
        {
            return;
        }

        if (eventElement.ctrlKey || eventElement.metaKey)
        {
            var link = eventElement.target.href;
            if (link != null && link.length > 0)
            {
                VisioWebAccess.ScriptUtility.raiseEvent(this, "navigate", link);
            }
        }
    },

    _clickHandler: function (eventObject)
    {ULSMyw:;ULSRwO:;
        eventObject.preventDefault();
        eventObject.stopPropagation();

        if (this._preventClick)
        {
            return;
        }

        this.selectShapeAtIndex(-1, true);
    },

    notifyScreenReader: function (text) {ULSMyw:;ULSRwO:;
        if (this._ariaNotifierElement != null)
        {
            if (this._ariaNotifierElement.firstChild != null)
            {
                this._ariaNotifierElement.removeChild(this._ariaNotifierElement.firstChild);
            }

            this._ariaNotifierElement.appendChild(document.createTextNode(text));
        }
    },

    // handle selection by tab order
    _handleSelection: function (eventObject)
    {ULSMyw:;ULSRwO:;
        if (this.isUpdating())
        {
            return false;
        }

        var preventDefault = true;
        var index = -1;

        var shapeCount = this._diagram.getShapeCount();

        var selectedShapeBandIndex = this._diagram.getSelectedShapeBandIndex();
        var selectedShapeColIndex = this._diagram.getSelectedShapeColIndex();

        if (shapeCount > 0)
        {
            if (eventObject.shiftKey)
            {
                index = this._diagram.getPrevSelIndexFromTabOrderString(selectedShapeBandIndex, selectedShapeColIndex);
            }
            else
            {
                index = this._diagram.getNextSelIndexFromTabOrderString(selectedShapeBandIndex, selectedShapeColIndex);
            }
        }
        else
        {
            preventDefault = false;
        }

        if (index < 0 || index >= shapeCount)
        {
            this.selectShapeAtIndex(-1, true);

            preventDefault = false;
        }
        else
        {
            var shape = this._diagram.getShapeAtIndex(index);
            if (shape != null)
            {
                this.selectShapeAtIndex(index, true);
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

                if (text.length > 0) {
                    this.notifyScreenReader(text);
                }
            }
        }

        return preventDefault;
    },

    selectFirstShape: function ()
    {ULSMyw:;ULSRwO:;
        if (this.isUpdating())
        {
            return false;
        }

        var preventDefault = true;
        var index = -1;

        var shapeCount = this._diagram.getShapeCount();

        var selectedShapeBandIndex = this._diagram.getSelectedShapeBandIndex();
        var selectedShapeColIndex = this._diagram.getSelectedShapeColIndex();
        var firstShapeBandIndex = this._diagram.getFirstShapeBandIndex();
        var firstShapeColIndex = this._diagram.getFirstShapeColIndex();

        if (shapeCount > 0)
        {
            if (selectedShapeBandIndex != firstShapeBandIndex || selectedShapeColIndex != firstShapeColIndex)
            {
                index = this._diagram.getSelIndexFromTabOrderString(firstShapeBandIndex, firstShapeColIndex);
            }
            else
            {
                index = -1;
            }
        }
        else
        {
            preventDefault = false;
        }

        if (index < 0 || index >= shapeCount)
        {
            this.selectShapeAtIndex(-1, true);

            preventDefault = false;
        }
        else
        {
            var shape = this._diagram.getShapeAtIndex(index);

            if (shape != null)
            {
                this.selectShapeAtIndex(index, true);
                this.panShapeInView(shape.name);
            }
        }

        return preventDefault;
    },

    _getCommentIconImg: function (shapeID, highlight, actionOwner)
    {ULSMyw:;ULSRwO:;

        var buttonDiv = document.createElement("div");
        if (highlight)
            buttonDiv.className = String.format("{0}", shapeID == VisioWebAccess.CommentingPane.defaultShapeID ? "VwaPageCommentHintActive" : "VwaCommentHintActive");
        else
            buttonDiv.className = String.format("{0}", shapeID == VisioWebAccess.CommentingPane.defaultShapeID ? "VwaPageCommentHintDeactive" : "VwaCommentHintDeactive");

        buttonDiv.innerHTML = String.format("<IMG src=\"{0}\"/>", VisioWebAccess.Constants.allImagesUrl);
        img = buttonDiv.childNodes[0];
        img.setAttribute("shapeRef", shapeID);
        img.setAttribute("alt", "");

        $addHandler(buttonDiv, 'click', Function.createDelegate(actionOwner, actionOwner._commentIconClickHandler));
        return buttonDiv;
    },

    _getCommentIconBounds: function (shapeID)
    {ULSMyw:;ULSRwO:;
        var shapeLayout = null;
        if (shapeID != VisioWebAccess.CommentingPane.defaultShapeID)
        {
            var shape = this._diagram.getShapeByName(shapeID);
            if (shape == null)
            {
                shapeID = VisioWebAccess.CommentingPane.defaultShapeID;
            }
        }

        commentIconSize = shapeID == VisioWebAccess.CommentingPane.defaultShapeID ? VisioWebAccess.Constants.PageCommentIconSize : VisioWebAccess.Constants.ShapeCommentIconSize;
        var bounds = {};
        bounds.width = commentIconSize;
        bounds.height = commentIconSize;

        if (shapeID == VisioWebAccess.CommentingPane.defaultShapeID)
        {
            bounds.x = -commentIconSize;
            bounds.y = 0;
        }
        else
        {
            var shapeLayout = shape.layout;
            switch (shapeLayout.type)
            {
                case "2D":
                    var shapeBounds = shapeLayout.bounds;
                    bounds.x = shapeBounds.x + shapeBounds.width - commentIconSize;
                    bounds.y = shapeBounds.y - commentIconSize;
                    break;
                case "1D":
                    var shapePoints = shapeLayout.points;
                    bounds.x = shapePoints.beginX;
                    bounds.y = shapePoints.beginY;
                    break;
                default:
                    throw Error.invalidOperation();
            }
        }

        return bounds;
    },

    showCommentIcon: function (shapeID, show, actionOwner)
    {ULSMyw:;ULSRwO:;
        if (show)
        {
            bounds = this._getCommentIconBounds(shapeID);
            this._overlayManager.addOverlayElement("comment" + shapeID, bounds, this._getCommentIconImg(shapeID, false /*highlight*/, actionOwner));
        }
        else
            this._overlayManager.removeOverlay("comment" + shapeID);
    },

    highlightCommentIcon: function (shapeID, highlight, actionOwner)
    {ULSMyw:;ULSRwO:;
        bounds = this._getCommentIconBounds(shapeID);
        this._overlayManager.addOverlayElement("comment" + shapeID, bounds, this._getCommentIconImg(shapeID, highlight, actionOwner));
    }
}

VisioWebAccess.RasterRenderingArea15.registerClass("VisioWebAccess.RasterRenderingArea15", VisioWebAccess.RenderingArea);

//!-----------------------------------------------------------------------
//! VisioWebAccess.RasterPage

VisioWebAccess.RasterPage = function()
{ULSMyw:;ULSRwO:;
    this._imageReady = false;
    this._diagramReady = false;
    this._imageItems = null;

    this._pageHostElement = null;
    this._backDivElement = null;
    this._backImgElement = null;
    this._foreDivElement = null;
    this._foreImgElement = null;
    this._mapElement = null;    
    this._containerElement = null;

    this._overlayManager = null;
    this._highlightManager = null;
    this._selectionManager = null;
}

VisioWebAccess.RasterPage.prototype =
{
    initialize: function(element)
    {ULSMyw:;ULSRwO:;
        this._pageHostElement = element;
        this._backDivElement = $get(String.format("{0}_BackDiv", element.id), element);
        this._backImgElement = $get(String.format("{0}_BackImg", element.id), element);
        this._foreDivElement = $get(String.format("{0}_ForeDiv", element.id), element);
        this._foreImgElement = $get(String.format("{0}_ForeImg", element.id), element);
        this._mapElement = $get(String.format("{0}_Map", element.id), element);
        this._ariaNotifierElement = $get(String.format("{0}_AriaNotifierDiv", element.id), element);
        this._containerElement = $get(String.format("{0}_Container", element.id), element);

        this._overlayManager = new VisioWebAccess.RasterOverlayManager(this._containerElement);
        this._highlightManager = new VisioWebAccess.RasterHighlightManager(this._overlayManager);
        this._selectionManager = new VisioWebAccess.SelectionManager(element.id, this._highlightManager);
    },
    
    dispose: function()
    {ULSMyw:;ULSRwO:;
        this.clear();

        if (this._pageHostElement) this._pageHostElement.style.display = "none";
        if (this._backImgElement) this._backImgElement.src = "";
        if (this._foreImgElement) this._foreImgElement.src = "";

        this._pageHostElement = null;
        this._backDivElement = null;
        this._backImgElement = null;
        this._foreDivElement = null;
        this._foreImgElement = null;
        this._mapElement = null;
        this._ariaNotifierElement = null;
        this._containerElement = null;
    },

    clear: function()
    {ULSMyw:;ULSRwO:;
        this._imageReady = false;
        this._diagramReady = false;
        this._imageItems = null;
        
        if (this._mapElement) this._mapElement.innerHTML = "";
        if (this._containerElement) this._containerElement.innerHTML = "";
    }
}

//!-----------------------------------------------------------------------
//! VisioWebAccess.CrossFadeTransition

VisioWebAccess.CrossFadeTransition = function(element1, element2)
{ULSMyw:;ULSRwO:;
    this._element1 = null;
    this._element2 = null;
    this._opacity = 0.0;
    this._increment = null;
    this._timerId = null;
}

VisioWebAccess.CrossFadeTransition.prototype =
{
    start: function(element1, element2)
    {ULSMyw:;ULSRwO:;
        var e = Function._validateParams(arguments, [
            {name: "element1", domElement: true, mayBeNull: false, isOptional: false},
            {name: "element2", domElement: true, mayBeNull: false, isOptional: false}
        ]);
        if (e) throw e;

        this.stop();

        this._element1 = element1;
        this._element2 = element2;
        this._opacity = 0.0;
        this._increment = 0.2;

        this._element1.style.display = "inline";
        this._element2.style.display = "inline";

        var instance = this;
        this._timerId = setInterval(function() {ULSMyw:;ULSRwO:; instance._onInterval(); }, 10);
    },

    stop: function()
    {ULSMyw:;ULSRwO:;
        if (this._timerId != null) 
        {
            clearInterval(this._timerId);
            this._timerId = null;
        }

        if (this._element1 != null) 
        {
            this._element1.style.opacity = 0.0;            
            this._element1.style.display = "none";
            this._element1 = null;
        }

        if (this._element2 != null) 
        {
            this._element2.style.opacity = 1.0;
            this._element2 = null;
        }
    },

    _onInterval: function()
    {ULSMyw:;ULSRwO:;
        this._opacity += this._increment;

        if (this._opacity >= 1.0)
        {
            this.stop();
        }
        else
        {
            this._element1.style.opacity = 1.0 - this._opacity;
            this._element2.style.opacity = this._opacity;
        }
    }
}
 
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

        this._hostElement.style.display = "inline";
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
        this._hostElement.style.display = "none";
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

        this._hostElement = element.getElementsByTagName("DIV")[8];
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
                var errorMessage = VisioWebAccess.Res.WebRequestFailed;
                this._onUpdateError(VisioWebAccess.ScriptUtility.createErrorInfo(
                    errorMessage, errorMessage, responseData));                
            }
        }
    },

    _xamlRequestFailedHandler: function(sender, eventArgs)
    {ULSMyw:;ULSRwO:;
        var statusCode = sender.Status;
        Sys.Debug.trace(String.format("VisioWebAccess.RasterRenderingArea._xamlRequestFailedHandler: StatusCode={0}", statusCode));

        var errorMessage = VisioWebAccess.Res.WebRequestFailed;
        this._onUpdateError(VisioWebAccess.ScriptUtility.createErrorInfo(
            errorMessage,
            errorMessage,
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
                var link = this._diagram.getShapeByName(shapeName).hyperlink;
                if (link != null && link.value != null && link.value.length > 0)
                {
                    if (!this._disableHyperlink)
                    {
                        VisioWebAccess.ScriptUtility.raiseEvent(this, "navigate", link.value);
                    }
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

VisioWebAccess.ReportPane._imageSrc = '/<%= WebResource("Microsoft.Office.Visio.Server.WebControls15.Images.MessageBoxImage.png") %>';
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

        element.style.width = "100%";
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

VisioWebAccess.ShapeInfoPane = function (element) 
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
    this._shapeDataTableKeyDownDelegate = null;

    this._shapeItem = null;
    this._hyperlinkCount = 0;
    this._shapeDataCount = 0;

    this._direction = null;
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

        if (this._shapeDataTableKeyDownDelegate == null) 
        {
            this._shapeDataTableKeyDownDelegate = Function.createDelegate(this, this._shapeDataTableKeyDownHandler);
        }

        $addHandler(this._shapeDataTableElement, "keydown", this._shapeDataTableKeyDownDelegate);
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
        if (this._titleElement != null)
        {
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

            labelTdElement.tabIndex = 0;
            labelTdElement.setAttribute("title", dataLabel);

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

            valueTdElement.tabIndex = 0;
            valueTdElement.setAttribute("title", dataValue);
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
    },

    _shapeDataTableKeyDownHandler: function (eventObject)
    {ULSMyw:;ULSRwO:;
        var element = this.get_element();

        if (eventObject.target == element)
            return;

        var keyCode = eventObject.keyCode;

        if (keyCode == 37 || keyCode == 38 || keyCode == 39 || keyCode == 40)
        {
            this._handleArrowKeys(eventObject);
        }
    },

    _handleArrowKeys: function(eventObject)
    {ULSMyw:;ULSRwO:;
        var preventDefault = true;
        var tbodyElement = this._shapeDataTableElement.getElementsByTagName("TBODY")[0];
        var num_rows = tbodyElement.rows.length;

        if (tbodyElement && num_rows > 0) 
        {
            var num_cols = tbodyElement.rows[0].cells.length;

            var elementActive = document.activeElement;
            var elementToSetActive;

            if (elementActive)
            {
                var parentElement = elementActive.parentNode;

                var row = parentElement.sectionRowIndex;
                var col = elementActive.cellIndex;

                eventObject.preventDefault();
                eventObject.stopPropagation();

                switch (eventObject.keyCode)
                {
                    case 37: // left
                        col = this._direction == "rtl"? col + 1 : col - 1;

                        if (col >= 0 && col < num_cols)
                        {
                            elementToSetActive = tbodyElement.rows[row].cells[col];
                            VisioWebAccess.ScriptUtility.setActive(elementToSetActive);
                        }
                        break;
                    case 38: // up
                        if (row > 0) 
                        {
                            elementToSetActive = tbodyElement.rows[row - 1].cells[col];
                            VisioWebAccess.ScriptUtility.setActive(elementToSetActive);
                        }
                        break;
                    case 39: // right
                        col = this._direction == "rtl" ? col - 1 : col + 1;

                        if (col >= 0 && col < num_cols) 
                        {
                            elementToSetActive = tbodyElement.rows[row].cells[col];
                            VisioWebAccess.ScriptUtility.setActive(elementToSetActive);
                        }
                        break;
                    case 40: // down
                        if (row < num_rows - 1) 
                        {
                            elementToSetActive = tbodyElement.rows[row + 1].cells[col];
                            VisioWebAccess.ScriptUtility.setActive(elementToSetActive);
                        }
                        break;
                    default:
                }
            }
        }
    }
}
    
VisioWebAccess.ShapeInfoPane.registerClass('VisioWebAccess.ShapeInfoPane', VisioWebAccess.Frame);
 
//!-----------------------------------------------------------------------
//! Copyright (C) Microsoft Corporation. All rights reserved.
//!-----------------------------------------------------------------------
//! StatusBar.js
//! Microsoft Office Visio Web Access StatusBar.

Type.registerNamespace("VisioWebAccess");

VisioWebAccess.StatusBar = function(element) 
{ULSMyw:;ULSRwO:;
    VisioWebAccess.StatusBar.initializeBase(this, [element]);

    this._sections = {};
    this._zoomControl = null;
}

VisioWebAccess.StatusBar.prototype = 
{
    initialize : function()
    {ULSMyw:;ULSRwO:;    
        Sys.Debug.trace("VisioWebAccess.StatusBar.initialize");    
        
        VisioWebAccess.StatusBar.callBaseMethod(this, "initialize");
        
        this._initializeLayout();
        this._initializeHandlers();
    },
    
    dispose : function() 
    {ULSMyw:;ULSRwO:;
        Sys.Debug.trace("VisioWebAccess.StatusBar.dispose");

        if (this._zoomControl != null)
        {
            this._zoomControl.dispose();
            this._zoomControl = null;
        }

        var element = this.get_element();
        if (element != null) { $clearHandlers(element); }
        
        VisioWebAccess.StatusBar.callBaseMethod(this, "dispose");
    },

    setSectionText : function(name, text)
    {ULSMyw:;ULSRwO:;
        var e = Function._validateParams(arguments, [
            {name: "name", mayBeNull: false, type: String},
            {name: "text", mayBeNull: false, type: String}
        ]);
        if (e) throw e;

        var sectionElement = this._sections[name];
        if (sectionElement == null)
        {
            throw Error.argument("name");
        }

        VisioWebAccess.ScriptUtility.setInnerText(sectionElement, text);
    },

    setSectionContent : function(name, content)
    {ULSMyw:;ULSRwO:;
        var e = Function._validateParams(arguments, [
            {name: "name", mayBeNull: false, type: String},
            {name: "content", mayBeNull: false, type: String}
        ]);
        if (e) throw e;

        var sectionElement = this._sections[name];
        if (sectionElement == null)
        {
            throw Error.argument("name");
        }

        sectionElement.innerHTML = content;
    },

    _initializeLayout : function()
    {ULSMyw:;ULSRwO:;
        var element = this.get_element();
        var tdElements = element.getElementsByTagName("TD");
        var sectionTdElement = null;
        var sectionName = null;
        var i = 0;
        
        for (i = 0; i < tdElements.length; i++)
        {
            sectionTdElement = tdElements[i];
            sectionName = sectionTdElement.getAttribute("name");            
            this._sections[sectionName] = sectionTdElement;
        }

        var zoomControlElement = $get(this._makeChildID("ZoomControl"), element);
        if (zoomControlElement != null)
        {
            this._zoomControl = new VisioWebAccess.ZoomControl(zoomControlElement);
            this._zoomControl.initialize();
        }
    },

    _initializeHandlers : function() 
    {
    },

    _makeChildID: function (ID)
    {ULSMyw:;ULSRwO:;
        return String.format("{0}_{1}", this.get_element().id, ID);
    }
}

VisioWebAccess.StatusBar.registerClass("VisioWebAccess.StatusBar", Sys.UI.Control);
 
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
VisioWebAccess.Button.hover    = 0x00000002;
VisioWebAccess.Button.selected = 0x00000004;
VisioWebAccess.Button.pressed  = 0x00000008;
VisioWebAccess.Button.noaction = 0x10000000;
VisioWebAccess.Button.disabled = 0x20000000;

VisioWebAccess.Button.prototype =
{
    initialize: function ()
    {ULSMyw:;ULSRwO:;
        VisioWebAccess.Button.callBaseMethod(this, 'initialize');

        this._initializeLayout();
        this._initializeHandlers();
    },

    dispose: function ()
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

        // ajax bug when disposing, sets element control to null,
        // where as it checks if it is 'undefined' when initializing.
        if (element != null)
        {
            if (Sys.Browser.agent == Sys.Browser.InternetExplorer &&
                Sys.Browser.documentMode <= 7)
            {
                element.control = undefined;
            }
            else
            {
                delete element.control;
            }
        }
    },

    get_name: function ()
    {ULSMyw:;ULSRwO:;
        var element = this.get_element();
        return element.getAttribute("name");
    },

    get_enabled: function ()
    {ULSMyw:;ULSRwO:;
        return !(this._state & VisioWebAccess.Button.disabled);
    },

    set_enabled: function (enabled)
    {ULSMyw:;ULSRwO:;
        var state = this._state;

        if (enabled)
            state &= ~VisioWebAccess.Button.disabled;
        else
            state |= VisioWebAccess.Button.disabled;

        this._setState(state);
    },

    _initializeLayout: function ()
    {ULSMyw:;ULSRwO:;
        var element = this.get_element();
        element.tabIndex = 0;
        element.hideFocus = true;
        element.unselectable = "on";
        element.style.cursor = "pointer";
        element.style.outline = "none";

        if (element.className && element.className.length > 0)
            this._cssClassDefault = element.className;

        this._applyCssClass();
    },

    _initializeHandlers: function ()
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

    _isButtonPart: function (target)
    {ULSMyw:;ULSRwO:;
        if (!target)
            return false;

        var element = this.get_element();
        if (target == element)
            return true;

        target = target.parentNode;
        return (target == element);
    },

    _setState: function (state)
    {ULSMyw:;ULSRwO:;
        if (this._state == state)
            return;

        this._state = state;

        this._applyCssClass();
    },

    _applyCssClass: function ()
    {ULSMyw:;ULSRwO:;
        var cssClass;

        if (this._state & VisioWebAccess.Button.disabled)
        {
            cssClass = this._formatCssClass(this._cssClassDisabled);
        }
        else if (this._state & VisioWebAccess.Button.pressed)
        {
            if (this._state & VisioWebAccess.Button.hover)
            {
                cssClass = this._formatCssClass(this._cssClassPressed);
            }
            else if (this._state & VisioWebAccess.Button.selected)
            {
                cssClass = this._formatCssClass(this._cssClassSelected);
            }
            else
            {
                cssClass = this._formatCssClass(this._cssClassNormal);
            }
        }
        else if (this._state & VisioWebAccess.Button.selected)
        {
            cssClass = this._formatCssClass(this._cssClassSelected);
        }
        else if (this._state & VisioWebAccess.Button.hover)
        {
            cssClass = this._formatCssClass(this._cssClassHover);
        }
        else
        {
            cssClass = this._formatCssClass(this._cssClassNormal);
        }

        var element = this.get_element();
        element.className = cssClass;
    },

    _formatCssClass: function (cssClass)
    {ULSMyw:;ULSRwO:;
        if (this._cssClassDefault)
            return String.format("{0} {1}", this._cssClassDefault, cssClass);
        else
            return String.format("{0}", cssClass);
    },

    _onButtonClick: function (eventObject)
    {ULSMyw:;ULSRwO:;
        eventObject.preventDefault();
        eventObject.stopPropagation();

        if (this._state & VisioWebAccess.Button.disabled ||
            this._state & VisioWebAccess.Button.noaction)
        {
            return;
        }

        VisioWebAccess.ScriptUtility.raiseEvent(this, "buttonclick", eventObject);
    },

    _clickHandler: function (eventObject)
    {ULSMyw:;ULSRwO:;
        eventObject.preventDefault();
        eventObject.stopPropagation();

        this._onButtonClick(eventObject);
    },

    _keyDownHandler: function (eventObject)
    {ULSMyw:;ULSRwO:;
        if (eventObject.keyCode != 13)
            return;

        eventObject.preventDefault();
        eventObject.stopPropagation();

        this._onButtonClick(eventObject);
    },

    _mouseEnterHandler: function (eventObject)
    {ULSMyw:;ULSRwO:;
        if (!this._isButtonPart(eventObject.target))
            return;

        eventObject.preventDefault();
        eventObject.stopPropagation();

        var state = this._state | VisioWebAccess.Button.hover;
        this._setState(state);
    },

    _mouseLeaveHandler: function (eventObject)
    {ULSMyw:;ULSRwO:;
        if (!this._isButtonPart(eventObject.target))
            return;

        eventObject.preventDefault();
        eventObject.stopPropagation();

        var state = this._state & ~VisioWebAccess.Button.hover;
        this._setState(state);
    },

    _mouseDownHandler: function (eventObject)
    {ULSMyw:;ULSRwO:;
        eventObject.preventDefault();
        eventObject.stopPropagation();

        var element = this.get_element();
        VisioWebAccess.ScriptUtility.setCapture(element, "mouseup", this._mouseUpDelegate);

        var state = this._state | VisioWebAccess.Button.pressed;
        this._setState(state);
    },

    _mouseUpHandler: function (eventObject)
    {ULSMyw:;ULSRwO:;
        eventObject.preventDefault();
        eventObject.stopPropagation();

        var element = this.get_element();
        VisioWebAccess.ScriptUtility.releaseCapture(element, "mouseup", this._mouseUpDelegate);
        this._loseCaptureHandler(null);
    },

    _loseCaptureHandler: function (eventObject)
    {ULSMyw:;ULSRwO:;
        var state = this._state & ~VisioWebAccess.Button.pressed;

        if (document.activeElement != this.get_element())
            state &= ~VisioWebAccess.Button.selected;

        this._setState(state);
    },

    _focusHandler: function (eventObject)
    {ULSMyw:;ULSRwO:;
        var state = this._state | VisioWebAccess.Button.selected;
        this._setState(state);
    },

    _blurHandler: function (eventObject)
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
    VisioWebAccess.PageControl.initializeBase(this, [element]);

    this._state = VisioWebAccess.PageControl.normal;
    
    this._spanElement = null;
    this._imgElement = null;
    this._selectElement = null;

    this._mouseEnterDelegate = null;
    this._mouseLeaveDelegate = null;
    this._keyDownDelegate = null;
    this._focusDelegate = null;
    this._blurDelegate = null;
    this._changeDelegate = null;    
}

VisioWebAccess.PageControl.normal = 0x0000;
VisioWebAccess.PageControl.selected = 0x0001;
VisioWebAccess.PageControl.pressed = 0x0002;

VisioWebAccess.PageControl.prototype =
{
    initialize: function()
    {ULSMyw:;ULSRwO:;
        Sys.Debug.trace("VisioWebAccess.PageControl.initialize");

        VisioWebAccess.PageControl.callBaseMethod(this, "initialize");

        this._initializeLayout();
        this._initializeHandlers();
    },

    dispose: function()
    {ULSMyw:;ULSRwO:;
        Sys.Debug.trace("VisioWebAccess.PageControl.dispose");

        if (this._spanElement) $clearHandlers(this._spanElement);
        this._spanElement = null;

        if (this._imgElement) $clearHandlers(this._imgElement);
        this._imgElement = null;

        if (this._selectElement) $clearHandlers(this._selectElement);
        this._selectElement = null;

        var element = this.get_element();
        if (element) $clearHandlers(element);

        this._mouseEnterDelegate = null;
        this._mouseLeaveDelegate = null;
        this._keyDownDelegate = null;
        this._focusDelegate = null;
        this._blurDelegate = null;
        this._changeDelegate = null;

        VisioWebAccess.PageControl.callBaseMethod(this, "dispose");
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

    selectPageByIndex: function(index, doNotRaiseEvent)
    {ULSMyw:;ULSRwO:;
        var e = Function._validateParams(arguments, [
            { name: "index", mayBeNull: false, type: Number, expectedInteger: true },
            { name: "doNotRaiseEvent", mayBeNull: false, optional: true, type: Boolean }
        ]);
        if (e) throw e;

        var optionCount = this._selectElement.options.length;
        if (index >= 0 && index < optionCount)
        {
            if (index != this._selectElement.selectedIndex)
            {
                this._selectElement.selectedIndex = index;
                this._changeHandler(doNotRaiseEvent);
            }
        }
    },

    selectPageByName: function(name, doNotRaiseEvent)
    {ULSMyw:;ULSRwO:;
        var e = Function._validateParams(arguments, [
            { name: "name", mayBeNull: false, type: String },
            { name: "doNotRaiseEvent", mayBeNull: false, optional: true, type: Boolean }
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
                if (i != this._selectElement.selectedIndex)
                {
                    this._selectElement.selectedIndex = i;
                    this._changeHandler(doNotRaiseEvent);
                }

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

        this._updateText();
    },

    addPageChangeHandler: function(handler)
    {ULSMyw:;ULSRwO:;
        var e = Function._validateParams(arguments, [
            { name: "handler", mayBeNull: false, type: Function }
        ]);
        if (e) throw e;

        this.get_events().addHandler("pagechange", handler);
    },

    _initializeLayout: function()
    {ULSMyw:;ULSRwO:;
        var element = this.get_element();
        this._spanElement = $get(this._makeChildID("Text"), element);
        this._imgElement = $get(this._makeChildID("Arrow"), element);
        this._selectElement = $get(this._makeChildID("Select"), element);
    },

    _initializeHandlers: function()
    {ULSMyw:;ULSRwO:;
        if (!this._mouseEnterDelegate)
            this._mouseEnterDelegate = Function.createDelegate(this, this._mouseEnterHandler);

        if (!this._mouseLeaveDelegate)
            this._mouseLeaveDelegate = Function.createDelegate(this, this._mouseLeaveHandler);

        if (!this._keyDownDelegate)
            this._keyDownDelegate = Function.createDelegate(this, this._keyDownHandler);

        if (!this._focusDelegate)
            this._focusDelegate = Function.createDelegate(this, this._focusHandler);

        if (!this._blurDelegate)
            this._blurDelegate = Function.createDelegate(this, this._blurHandler);

        if (!this._changeDelegate)
            this._changeDelegate = Function.createDelegate(this, this._changeHandler);

        var element = this.get_element();
        $addHandler(element, "mouseover", this._mouseEnterDelegate);
        $addHandler(element, "mouseout", this._mouseLeaveDelegate);
        $addHandler(this._selectElement, "keydown", this._keyDownDelegate);
        $addHandler(this._selectElement, "focus", this._focusDelegate);
        $addHandler(this._selectElement, "blur", this._blurDelegate);
        $addHandler(this._selectElement, "change", this._changeDelegate);
    },

    _mouseEnterHandler: function(eventObject)
    {ULSMyw:;ULSRwO:;
        var element = this.get_element();

        if (element.className == "VwaPageControlNormal")
        {
            element.className = "VwaPageControlSelected";
        }
    },

    _mouseLeaveHandler: function(eventObject)
    {ULSMyw:;ULSRwO:;
        var element = this.get_element();

        if (document.activeElement != this._selectElement)
        {            
            element.className = "VwaPageControlNormal";
        }
    },

    _keyDownHandler: function(eventObject)
    {ULSMyw:;ULSRwO:;
        this._updateText();
    },

    _focusHandler: function()
    {ULSMyw:;ULSRwO:;
        var element = this.get_element();
        element.className = "VwaPageControlSelected";
    },

    _blurHandler: function()
    {ULSMyw:;ULSRwO:;
        var element = this.get_element();
        element.className = "VwaPageControlNormal";
    },

    _changeHandler: function(doNotRaiseEvent)
    {ULSMyw:;ULSRwO:;
        this._updateText();

        if (doNotRaiseEvent !== true)
        {
            var instance = this;
            var timeoutId = setTimeout(function() {ULSMyw:;ULSRwO:; clearTimeout(timeoutId); VisioWebAccess.ScriptUtility.raiseEvent(instance, "pagechange", null); }, 1);
        }
    },

    _updateText: function()
    {ULSMyw:;ULSRwO:;
        var index = this._selectElement.selectedIndex;
        var text = (index >= 0) ? VisioWebAccess.ScriptUtility.getInnerText(this._selectElement.options[index]) : "";
        VisioWebAccess.ScriptUtility.setInnerText(this._spanElement, text);
    },

    _makeChildID: function (ID)
    {ULSMyw:;ULSRwO:;
        return String.format("{0}_{1}", this.get_element().id, ID);
    }
}

VisioWebAccess.PageControl.registerClass("VisioWebAccess.PageControl", Sys.UI.Control);
 
//!-----------------------------------------------------------------------
//! Copyright (C) Microsoft Corporation. All rights reserved.
//!-----------------------------------------------------------------------
//! Toolbar.js
//! Microsoft Office Visio Web Access Toolbar.

Type.registerNamespace("VisioWebAccess");

VisioWebAccess.Toolbar = function (element) 
{ULSMyw:;ULSRwO:;
    VisioWebAccess.Toolbar.initializeBase(this, [element]);

    this._officeButton = null;
    this._refreshButton = null;
    this._openInVisioButton = null;
    this._commentingButton = null;
    this._shapeInfoButton = null;
    this._pageControl = null;
    this._zoomControl = null;
    this._closeButton = null;

    this._direction = null;
}

VisioWebAccess.Toolbar.prototype =
{
    initialize: function ()
    {ULSMyw:;ULSRwO:;
        Sys.Debug.trace("VisioWebAccess.Toolbar.initialize");

        VisioWebAccess.Toolbar.callBaseMethod(this, 'initialize');

        this._initializeLayout();
        this._initializeHandlers();
    },

    dispose: function ()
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
        if (this._commentingButton != null)
        {
            this._commentingButton.dispose();
            this._commentingButton = null;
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

    addButtonClickHandler: function (handler)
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

        if (this._commentingButton != null)
        {
            this._commentingButton.get_events().addHandler("buttonclick", handler);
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

    _initializeLayout: function ()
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

        var commentingButtonElement = $get(this._makeChildID("CommentingButton"), element);
        if (commentingButtonElement != null)
        {
            if (VisioWebAccess.ScriptUtility.isIEBackCompat())
                Sys.UI.DomElement.addCssClass(commentingButtonElement, "VwaToolbarButton_BackCompat");

            this._commentingButton = new VisioWebAccess.Button(commentingButtonElement);
            this._commentingButton.initialize();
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

            if (this._direction == "rtl")
                closeButtonElement.style.left = "0";
            else
                closeButtonElement.style.right = "0";

            this._closeButton = new VisioWebAccess.Button(closeButtonElement);
            this._closeButton.initialize();
        }
    },

    _initializeHandlers: function ()
    {
    },

    _makeChildID: function (ID)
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

    this._touchStartDelegate = null;
    this._touchEndDelegate = null;
    this._touchMoveDelegate = null;

    this._sliderBounds = null;
    this._handleBounds = null;
    this._isDragging = false;
    this._isTouchDragging = false;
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

        var minusElement = $get(this._makeChildID("ZoomOutButton"), element);
        this._minusButton = this._createZoomButton(minusElement);

        var plusElement = $get(this._makeChildID("ZoomInButton"), element);
        this._plusButton = this._createZoomButton(plusElement);

        var fitElement = $get(this._makeChildID("ZoomFitButton"), element);
        this._fitButton = this._createZoomButton(fitElement);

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

        var width = this._computeWidth();
        element.style.width = String.format("{0}px", width);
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

            if (this._touchStartDelegate == null)
            {
                this._touchStartDelegate = Function.createDelegate(this, this._touchStartHandler);
            }
            if (this._touchEndDelegate == null)
            {
                this._touchEndDelegate = Function.createDelegate(this, this._touchEndHandler);
            }
            if (this._touchMoveDelegate == null)
            {
                this._touchMoveDelegate = Function.createDelegate(this, this._touchMoveHandler);
            }
            if (this._handleElement.addEventListener)
            {
                VwaGimme(this._handleElement).add_event("touchstart", this._touchStartDelegate);
                VwaGimme(this._handleElement).add_event("touchend", this._touchEndDelegate);
                VwaGimme(this._handleElement).add_event("touchmove", this._touchMoveDelegate);
            }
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
        button._cssClassPressed = "VwaZoomHandlePressed";
        button._cssClassDisabled = "VwaZoomHandleDisabled";
        button.initialize();
        element.tabIndex = -1;
        element.style.cursor = "";
        return button;
    },

    _computeWidth: function()
    {ULSMyw:;ULSRwO:;
        var width = 0; // margins and borders (see css)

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
        var value = Math.ceil(this._value / this._step) * this._step - this._step;
        this.setValue(value, true);
    },

    _plusClickHandler: function()
    {ULSMyw:;ULSRwO:;
        var value = Math.floor(this._value / this._step) * this._step + this._step;
        this.setValue(value, true);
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
        this._moveZoomHandleAndZoom(mouseX);
    },

    _touchStartHandler: function(eventElement)
    {ULSMyw:;ULSRwO:;
        eventElement.preventDefault();
        eventElement.stopPropagation();

        this._isTouchDragging = true;
    },

    _touchEndHandler: function(eventElement)
    {ULSMyw:;ULSRwO:;
        if (!this._isTouchDragging) return;

        eventElement.preventDefault();
        eventElement.stopPropagation();

        this._isDragging = false;
    },

    _touchMoveHandler: function(eventElement)
    {ULSMyw:;ULSRwO:;
        if (!this._isTouchDragging) return;

        eventElement.preventDefault();
        eventElement.stopPropagation();

        var pointerX = eventElement.touches[0].pageX;
        this._moveZoomHandleAndZoom(pointerX);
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
    },

    _moveZoomHandleAndZoom: function(positionX)
    {ULSMyw:;ULSRwO:;
        var offsetX = this._convertMouseXToOffsetX(positionX);
        var value = this._convertOffsetXToValue(offsetX);

        this.setValue(value, true);
    }
}
    
VisioWebAccess.ZoomControl.registerClass("VisioWebAccess.ZoomControl", Sys.UI.Control);
 
//!-----------------------------------------------------------------------
//! Copyright (C) Microsoft Corporation. All rights reserved.
//!-----------------------------------------------------------------------
//! VwaGimme.js
//! Microsoft Office Visio Web Access Touch event normalizer

var VwaGimme;
(function()
{ULSMyw:;ULSRwO:;
	var Gimme = function()
	{ULSMyw:;ULSRwO:;
		function GimmeObject(collection)
		{ULSMyw:;ULSRwO:;
			Array.prototype.push.apply(this, collection);
		}

		function Gimme(selector, root)
		{ULSMyw:;ULSRwO:;
			var entities =
				!selector && []
				|| (root || typeof selector === 'string') && Gimme.query(selector, root)
				|| selector instanceof Array && selector
				|| [ selector ];
			
			return new GimmeObject(entities);
		}

		function makeArray(collection)
		{ULSMyw:;ULSRwO:;
			var arr = [];
			var i, len = collection.length;
			for (i = 0; i < len; i++)
			{
				arr[i] = collection[i];				
			}
			return arr;		
		}	
		
		Gimme.query = function(selector, root)
		{ULSMyw:;ULSRwO:;
			return makeArray(document.querySelectorAll(selector, root));
		}
		Gimme.ext = GimmeObject.prototype;	
		
		return Gimme;
	}();


	Gimme.Events = new function()
	{ULSMyw:;ULSRwO:;
		var hash = {};
		var is_ie = navigator.userAgent.toLowerCase().indexOf('msie') !== -1;
		
		function getScrollPos()
		{ULSMyw:;ULSRwO:;
			var pos = { x: 0, y: 0 };
			
			// window.pageYOffset is used by Firefox and Mozilla browsers, Safari, Opera, Konqueror, and IE10 in standards mode
			if (typeof window.pageYOffset !== 'undefined')
			{
				pos.x = window.pageXOffset;	
				pos.y = window.pageYOffset;
			}
			// document.documentElement.scrollTop is used by IE6 in standards-compliant mode
			else if (!Gimme.Browser.is_in_quirks_mode && typeof document.documentElement.scrollTop !== 'undefined')
			{
				pos.x = document.documentElement.scrollLeft;
				pos.y = document.documentElement.scrollTop;
			}
			// document.body.scrollTop is used by IE6 in "Quirks" mode
			else if (typeof document.body.scrollTop !== 'undefined')
			{
				pos.x = document.body.scrollLeft;
				pos.y = document.body.scrollTop;
			}
			
			return pos;
		}
		
		var get_guid = function()
		{ULSMyw:;ULSRwO:;
			var counter = 0;
			return function(elem)
			{ULSMyw:;ULSRwO:;	
				if (!elem)
				{
					return '';
				}
				if (elem === window)
				{
					return 'win';
				}
				else if (elem === document)
				{
					return 'doc';
				}
				else if (elem.uniqueID)
				{
					return elem.uniqueID;
				}

				var ex = '__$gimme$_guid__';
				if (typeof elem[ex] === 'undefined')
				{
					elem[ex] = ex + counter++;
				}
				return elem[ex];
			}
		}();

		this.Pseudo = new function()
		{ULSMyw:;ULSRwO:;
			var handlerHash = {};	
			var touchesHash = {};
			var touchEventNameTranslation =
			{
				touchstart: 'MSPointerDown',
				touchend: 'MSPointerUp',
				touchmove: 'MSPointerMove',
				touchcancel: 'MSPointerCancel'
			};

			// PseudoEvent class 
			function PseudoEvent(name, fn1, fn2)
			{ULSMyw:;ULSRwO:;
				this.pseudoName = name;
				this.getNativeName = fn1;
				this.getProxiedHandler = fn2;
			}
			PseudoEvent.prototype.add = function(gim, handler, useCapture)
			{ULSMyw:;ULSRwO:;
				gim.add_event(this.getNativeName(this.pseudoName), this.getProxiedHandler(handler, gim), useCapture, true);
			};
			PseudoEvent.prototype.remove = function(gim, handler, useCapture)
			{ULSMyw:;ULSRwO:;
				gim.remove_event(this.getNativeName(this.pseudoName), this.getProxiedHandler(handler, gim), useCapture, true);
			};
			//

			
			// proxy function for all pseudo touch events (used by Win8/IE)
			function normalizeTouch(handler)
			{ULSMyw:;ULSRwO:;
				if (!is_ie)
				{
					return handler;
				}
				
				var key = get_guid(handler);
				var proxy = handlerHash[key];
				if (!proxy)
				{
					proxy = handlerHash[key] = function(e)
					{ULSMyw:;ULSRwO:;
						if (e.pointerType === 2)
						{
							if (e.type === 'MSPointerUp' || e.type === 'MSPointerCancel')
							{
								delete touchesHash[e.pointerId];
							}
							else
							{
								//e.preventManipulation && e.preventManipulation();
								var scrollPos = getScrollPos();
								var mousePos =
								{
									x: e.clientX + scrollPos.x,
									y: e.clientY + scrollPos.y
								};
								
								touchesHash[e.pointerId] =
								{
									_$targetId: get_guid(e.target),
									identifier: e.pointerId,
									pageX: mousePos.x,
									pageY: mousePos.y
								};
							}
				
							// augment the native event with a .touches (array) property
							// and a .targetTouches (array) property, before calling the handler
							var key, touches = [], targetTouches = [];
							for (key in touchesHash)
							{
								if (touchesHash.hasOwnProperty(key) && touchesHash[key])
								{
									var t = touchesHash[key];
									touches.push(t);
									if (t._$targetId === get_guid(e.target))
									{
										targetTouches.push(t);
									}
								}
							}
							e.touches = touches;
							e.targetTouches = targetTouches;
							handler.call(this, e);
							e.touches =
							e.targetTouches = null;
						}
					};				
				}
				return proxy;
			}
			
			// dummy function to ensure touches are removed from the touchesHash on touchend or touchcancel			
			function dummyTouch(e)
			{ULSMyw:;ULSRwO:;
				//console.log('dummyTouch: ' + e.touches.length);
			}
			
			// return a new dictionary made up of pseuodEvents that Gimme knows about
			return {			
				touchstart: new PseudoEvent('touchstart',
					function(pseudoName)
					{ULSMyw:;ULSRwO:;
						return is_ie ? touchEventNameTranslation[pseudoName] : pseudoName;
					},
					function(handler, gim)
					{ULSMyw:;ULSRwO:;
						// adding a dummy pseudoEvent will cause dummyTouch to be proxied through
						// the normalizeTouch function, where, if necessary, touches will be removed
						// from the touchesHash if the event type was 'MSPointerUp' or 'MSPointerCancel'
						// note: Gimme is smart enough to only add this dummyTouch handler once, regardless
						// of how many time this is called.
						Gimme(document)
							.add_event('touchend', dummyTouch, true)
							.add_event('touchcancel', dummyTouch, true);
						return normalizeTouch(handler);
					}
				),
				
				touchend: new PseudoEvent('touchend',
					function(pseudoName)
					{ULSMyw:;ULSRwO:;
						return is_ie ? touchEventNameTranslation[pseudoName] : pseudoName;
					},
					function(handler)
					{ULSMyw:;ULSRwO:;
						return normalizeTouch(handler);
					}
				),

				touchmove: new PseudoEvent('touchmove',
					function(pseudoName)
					{ULSMyw:;ULSRwO:;
						return is_ie ? touchEventNameTranslation[pseudoName] : pseudoName;
					},
					function(handler)
					{ULSMyw:;ULSRwO:;
						return normalizeTouch(handler);
					}
				),

				touchcancel: new PseudoEvent('touchcancel',
					function(pseudoName)
					{ULSMyw:;ULSRwO:;
						return is_ie ? touchEventNameTranslation[pseudoName] : pseudoName;
					},
					function(handler)
					{ULSMyw:;ULSRwO:;
						return normalizeTouch(handler);
					}
				)
			};
		};
	};

	Gimme.ext.add_event = function(eventName, handler, useCapture, pseudoCall)
	{ULSMyw:;ULSRwO:;
		if (!pseudoCall && Gimme.Events && Gimme.Events.Pseudo && Gimme.Events.Pseudo[eventName])
		{
			Gimme.Events.Pseudo[eventName].add(this, handler, useCapture);
		}
		else
		{
			var i, len = this.length;
			for (i = 0; i < len; i++)
			{	
				var elem = this[i];
				elem.addEventListener(eventName, handler, useCapture);
			}
		}
		
		return this;
	};

	Gimme.ext.remove_event = function(eventName, handler, useCapture, pseudoCall)
	{ULSMyw:;ULSRwO:;

		if (!pseudoCall && Gimme.Events && Gimme.Events.Pseudo && Gimme.Events.Pseudo[eventName])
		{
			Gimme.Events.Pseudo[eventName].remove(this, handler, useCapture);
		}
		else
		{
			var i, len = this.length;
			for (i = 0; i < len; i++)
			{
				var elem = this[i];
				elem.removeEventListener(eventName, handler, useCapture);
			}
		}		
		
		return this;
	};

	VwaGimme = Gimme;
})();
 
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
}

VisioWebAccess.RasterOverlayManager.prototype =
{
    addOverlay: function (id, bounds, content)
    {ULSMyw:;ULSRwO:;
        this.removeOverlay(id);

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
        this._container.insertBefore(overlayElement, null);

        return overlayElement;
    },

    addOverlayElement: function (id, bounds, element)
    {ULSMyw:;ULSRwO:;
        this.removeOverlay(id);

        var overlayElement = document.createElement("div");

        overlayElement.id = id;
        overlayElement.className = "VwaOverlay";
        overlayElement.style.left = String.format("{0}px", bounds.x);
        overlayElement.style.top = String.format("{0}px", bounds.y);
        overlayElement.style.width = String.format("{0}px", bounds.width);
        overlayElement.style.height = String.format("{0}px", bounds.height);

        if (element != null)
        {
            overlayElement.appendChild(element);
        }

        var _boundsAttribute = document.createAttribute("_bounds");
        _boundsAttribute.value = Sys.Serialization.JavaScriptSerializer.serialize(bounds);
        overlayElement.attributes.setNamedItem(_boundsAttribute);
        this._container.insertBefore(overlayElement, null);

        return overlayElement;
    },

    removeOverlay: function (id)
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

    _createContent: function (type, content)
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
    addOverlay: function (id, bounds, content)
    {ULSMyw:;ULSRwO:;
        this.removeOverlay(id);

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

    removeOverlay: function (id)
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

    _createContent: function (type, content)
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
    this._space1D = 2;
    this._space2D = 4;
    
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
            "width" : 2 * this._space1D + 1, 
            "height": 2 * this._space1D + 1
        };
        selection = this._overlayManager.addOverlay(overlayIds[0], bounds, null);
        if (selection != null)
        {
            selection.style.border = String.format(borderFormat, width, color);
        }

        bounds = {
            "x": points.endX - this._space1D, 
            "y": points.endY - this._space1D, 
            "width" : 2 * this._space1D + 1, 
            "height": 2 * this._space1D + 1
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

    this._width = VisioWebAccess.SelectionManager.DefaultWidth;
    this._color = "#1e77ed";    
}

VisioWebAccess.SelectionManager.DefaultWidth = 2;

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
    
    select : function(layout, zoom, widthCheck)
    {ULSMyw:;ULSRwO:;
        var width;

        if (this._highlightManager instanceof VisioWebAccess.RasterHighlightManager)
        {
            width = (zoom >= 0.6) ? 2 :
                    (zoom >= 0.3) ? 4 :
                    (zoom >= 0.2) ? 7 : 10;
        }
        else
        {
            width = VisioWebAccess.SelectionManager.DefaultWidth;
        }

        if (!widthCheck || width != this._width)
        {
            this._width = width;
            var identifier = String.format("{0}Sel", this._id);

            this.clear();
            this._overlayIds = this._highlightManager.addHighlight(identifier, layout, this._width, this._color);
        }
    }
}

VisioWebAccess.SelectionManager.registerClass("VisioWebAccess.SelectionManager");
 
Type.registerNamespace("VisioWebAccess");

VisioWebAccess.ScriptUtility = function ()
{
}

// IE10 and earlier, and IE11 do not support DOM parsing and XPath result
// But, since IE11 differentiates itself from previous version of IEs, 
// a new check is requried.
// Ideally, the checks should be based on features and not browsers.
// Use this function to differentiate the code for DOM parsing and XPath, etc.
VisioWebAccess.ScriptUtility.isDomParsingSupported = function () {ULSMyw:;ULSRwO:;
    return !(typeof XPathResult == "undefined" || XPathResult == null);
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

VisioWebAccess.ScriptUtility.removeAllChildren = function (element)
{ULSMyw:;ULSRwO:;
    if (element.hasChildNodes())
    {
        while (element.childNodes.length >= 1)
        {
            element.removeChild(element.firstChild);
        }
    }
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

    if (Sys.Browser.agent == Sys.Browser.InternetExplorer ||  !VisioWebAccess.ScriptUtility.isDomParsingSupported())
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
    if (Sys.Browser.agent == Sys.Browser.InternetExplorer || !VisioWebAccess.ScriptUtility.isDomParsingSupported())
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

VisioWebAccess.ScriptUtility.selectNodesIntoArray = function (contextNode, xpathExpression)
{ULSMyw:;ULSRwO:;
    nodeList = this.selectNodes(contextNode, xpathExpression);

    if (Sys.Browser.agent == Sys.Browser.InternetExplorer || !VisioWebAccess.ScriptUtility.isDomParsingSupported())
    {
        var nodeArray = [];
        for (i = 0; i < nodeList.length; i++)
        {
            nodeArray.push(nodeList[i]);
        }
        return nodeArray;
    }
    else
    {
        // this is already array.
        return nodeList;
    }
}

VisioWebAccess.ScriptUtility.selectSingleNode = function(contextNode, xpathExpression)
{ULSMyw:;ULSRwO:;
    if (Sys.Browser.agent == Sys.Browser.InternetExplorer || !VisioWebAccess.ScriptUtility.isDomParsingSupported())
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
    if (Sys.Browser.agent == Sys.Browser.InternetExplorer &&
        Sys.Browser.documentMode < 9)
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
    if (Sys.Browser.agent == Sys.Browser.InternetExplorer &&
        Sys.Browser.documentMode < 9)
    {
        element.releaseCapture();
    }
    else
    {
        window.removeEventListener(type, listener, true); 
    }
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

VisioWebAccess.ScriptUtility.getInnerText = function (element)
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

VisioWebAccess.ScriptUtility.getTextAreaScrollHeight = function (element)
{ULSMyw:;ULSRwO:;
    if (Sys.Browser.agent == Sys.Browser.Safari || Sys.Browser.agent == Sys.Browser.Chrome)
    {
        return element.scrollHeight - 4;
    }
    else
    {
        return element.scrollHeight;
    }
}

VisioWebAccess.ScriptUtility.setHyperlink = function (element, text) 
{ULSMyw:;ULSRwO:;
    element.setAttribute('href', text);
}

VisioWebAccess.ScriptUtility.getXMLInnerText = function (element)
{ULSMyw:;ULSRwO:;
    if (Sys.Browser.agent == Sys.Browser.InternetExplorer)
    {
        return element.text;
    }
    else
    {
        return element.textContent;
    }
}

VisioWebAccess.ScriptUtility.getBooleanAttribute = function (element, attribName)
{ULSMyw:;ULSRwO:;
    return element.getAttribute(attribName) == "true";
}

VisioWebAccess.ScriptUtility.setBooleanAttribute = function (element, attribName, flag)
{ULSMyw:;ULSRwO:;
    element.setAttribute(attribName, flag? "true":"false");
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

VisioWebAccess.ScriptUtility.focusAreaElement = function (element)
{ULSMyw:;ULSRwO:;
    if (Sys.Browser.agent == Sys.Browser.InternetExplorer)
    {
        if (document.createEventObject)
        {
            var newEvent = document.createEventObject();
            element.fireEvent("onfocus", newEvent);
        }
    }
    else if (element.focus != null)
    {
        element.focus();
    }
}

VisioWebAccess.ScriptUtility.focusOnText = function (element)
{ULSMyw:;ULSRwO:;
    element.focus();

    if (Sys.Browser.agent == Sys.Browser.InternetExplorer)
    {
        selectionStart = element.selectionStart;
        selectionEnd = element.selectionEnd;
        element.select();
        element.selectionStart = selectionStart;
        element.selectionEnd = selectionEnd;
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

VisioWebAccess.ScriptUtility.createErrorInfo = function(message, shortMessage, detail, fault, hyperlinkText, hyperlinkAddress, bottomMessage)
{ULSMyw:;ULSRwO:;
    var errorInfo = { "message": message, "shortMessage": shortMessage, "detail": detail, "fault": fault, "hyperlinkText": hyperlinkText, "hyperlinkAddress": hyperlinkAddress, "bottomMessage": bottomMessage };
    return errorInfo;
}

VisioWebAccess.ScriptUtility.loadErrorInfo = function(document)
{ULSMyw:;ULSRwO:;
    if (!document || !document.documentElement)
        return null;

    var message = document.documentElement.getAttribute("message");
    var detail = document.documentElement.getAttribute("detail");
    var shortMessage = document.documentElement.getAttribute("shortMessage");
    var fault = parseInt(document.documentElement.getAttribute("fault"));
    if(isNaN(fault))
        fault = -1;

    if (!message || message.length == 0)
        return null;

    return VisioWebAccess.ScriptUtility.createErrorInfo(message, shortMessage, detail, fault);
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
        "tel:",
        "callto:",
        "onenote:"
        );
    var count = AllowedProtocols.length;
    
    for (var i = 0; i < count; i++)
    {
        if (normUrl.startsWith(AllowedProtocols[i]))
            return true;
    }

    return false;
}

VisioWebAccess.ScriptUtility.createVwaRefreshCookie = function(documentID, userID, documentTimestamp)
{ULSMyw:;ULSRwO:;
    var cookieData = String.format("VwaRefresh{0}{1}={2}", documentID, userID, documentTimestamp);

    if (document.cookie && document.cookie.indexOf(cookieData) >= 0)
    {
        return;
    }

    var expires = new Date();
    expires.setDate(expires.getDate() + 7); // 7 days;
    document.cookie = String.format("{0};path=/;expires={1}", cookieData, expires.toUTCString());
    return;
}

VisioWebAccess.ScriptUtility.deleteVwaRefreshCookie = function(documentID, userID, documentTimestamp)
{ULSMyw:;ULSRwO:;
    var cookieData = String.format("VwaRefresh{0}{1}={2}", documentID, userID, documentTimestamp);

    if (document.cookie && document.cookie.indexOf(cookieData) < 0)
    {
        return;
    }

    var expires = new Date();
    expires.setTime(expires.getTime() - 60); // -60 sec
    document.cookie = String.format("{0};path=/;expires={1}", cookieData, expires.toUTCString());
    return;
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
        return "2.0.0.0";
    },
    
    getDiagramFileType: function () {ULSMyw:;ULSRwO:;
        Sys.Debug.assert(this._control != null);

        var diagramType = this._control.get_diagramType();
        if (diagramType == VisioWebAccess.Constants.DiagramTypeVsdx || diagramType == VisioWebAccess.Constants.DiagramTypeVsdm) 
        {
            return Vwa.DiagramFileType.vsdx;
        }
        else if (diagramType == VisioWebAccess.Constants.DiagramTypeVdw) 
        {
            return Vwa.DiagramFileType.vdw;
        }
        else 
        {
            return Vwa.DiagramFileType.unknown;
        }
    },

    getDisplayMode : function()
    {ULSMyw:;ULSRwO:;
        Sys.Debug.assert(this._control != null);
        Sys.Debug.assert(this._control._renderingArea != null);
        
        var type = Object.getType(this._control._renderingArea);
        var typeName = type.getName();

        if (!OffSwitch.IsActive("EFA8E081-7772-4D45-8969-ADFE9520C7E1") && this.getDiagramFileType() == Vwa.DiagramFileType.vdw && Silverlight.isInstalled("3.0"))
        {
            this._control._notificationBar.showEntry("SilverlightDeprecate");
        }

        if (this.getDiagramFileType() == Vwa.DiagramFileType.vsdx || typeName == "VisioWebAccess.RasterRenderingArea") 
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
        
        if (pageIndex != null)
        {
            if (pageIndex < 0) 
            {
                throw Error.argumentOutOfRange("pageIndex", pageIndex);
            }
        }
        else
        {
            pageIndex = 0;
        }

        if (this._control._renderingArea.isUpdating())
        {
            throw (Error.invalidOperation(null))
        }

        this._control._renderingArea._diagram = new VisioWebAccess.Diagram();

        var uri = encodeURI(diagramUrl);
        this._control.set_diagramPath(uri);
        this._control._createRenderingArea();
        this._control._initializeRenderingAreaHandlers();
        this._control._commentingPane.setRenderingArea(this._control._renderingArea);
        this._control._renderingArea._requestedPageIndex = pageIndex;
        this._control._renderingArea.update();

        if (this._control.get_showInfoOnly() == true)
        {
            this._control.set_showInfoOnly(false);
            this._control._reportPane.hide();
            this._control._startAutoRefresh();
        }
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
        
        var viewPosition = this._control._renderingArea.getViewPosition();
        var viewSize = this._control._renderingArea.getViewSize();
        var x = -(Math.ceil(viewSize.width / 2) + viewPosition.x);
        var y = -(Math.ceil(viewSize.height / 2) + viewPosition.y);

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

        var viewSize = this._control._renderingArea.getViewSize();
        var panX = -(Math.ceil(viewSize.width / 2) + x);
        var panY = -(Math.ceil(viewSize.height / 2) + y);
        
        this._control._renderingArea.pan(panX, panY);    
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
    },

    getPageComments: function () 
    {ULSMyw:;ULSRwO:;
        var pageID = "0";
        return this._control._commentingPane.getComments(pageID);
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
    },

    getComments : function()
    {ULSMyw:;ULSRwO:;
        return this._control._commentingPane.getComments(this._id);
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

//! Vwa.DiagramFileType ------------------------------------------------

Vwa.DiagramFileType = function() 
{ULSMyw:;ULSRwO:;
    throw (Error.notImplemented());
}

Vwa.DiagramFileType.prototype =
{
    unknown: 0,
    vdw: 1,
    vsdx: 2
}

Vwa.DiagramFileType.registerEnum("Vwa.DiagramFileType");
 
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
