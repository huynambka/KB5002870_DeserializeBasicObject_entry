namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal sealed class SignatureStrings
{
	internal const string PartialSignatureTemplate = "<Signature xmlns='http://www.w3.org/2000/09/xmldsig#' Id=''><SignedInfo><CanonicalizationMethod Algorithm='http://www.w3.org/TR/2001/REC-xml-c14n-20010315'/><SignatureMethod Algorithm='http://www.w3.org/2000/09/xmldsig#rsa-sha1'/><Reference URI=''><Transforms><Transform Algorithm='http://www.w3.org/2000/09/xmldsig#enveloped-signature'/><Transform Algorithm='http://www.w3.org/TR/1999/REC-xslt-19991116'><stylesheet xmlns='http://www.w3.org/1999/XSL/Transform' version='1.0'><template match='/'><element name='SignedData' namespace='http://schemas.microsoft.com/office/infopath/2003/SignatureProperties'><apply-templates select='.' mode='skip' /></element></template><template match='@*|node()' priority='100' mode='skip' ><apply-templates select='@*|node()' mode='skip' /></template><template match='' priority='200' mode='skip'><apply-templates select='.' mode='copy' /></template><template match='@*|node()' priority='100' mode='copy'><copy><apply-templates select='@*|node()' mode='copy'/></copy></template><template match='' priority='200' mode='copy' /></stylesheet></Transform><Transform Algorithm='http://www.w3.org/TR/2001/REC-xml-c14n-20010315'/></Transforms><DigestMethod Algorithm='http://www.w3.org/2000/09/xmldsig#sha1'/><DigestValue/></Reference><Reference URI='' Type='http://www.w3.org/2000/09/xmldsig#SignatureProperties'><DigestMethod Algorithm='http://www.w3.org/2000/09/xmldsig#sha1'/><DigestValue/></Reference></SignedInfo><SignatureValue/><KeyInfo/><Object><SignatureProperties><SignatureProperty Id='' Target=''><Comment xmlns='http://schemas.microsoft.com/office/infopath/2003/SignatureProperties'></Comment><sp:NonRepudiation xmlns:sp=\"http://schemas.microsoft.com/office/infopath/2003/SignatureProperties\"><sp:UntrustedSystemDateTime></sp:UntrustedSystemDateTime><sp:SystemInformation><sp:OperatingSystem></sp:OperatingSystem><sp:Office></sp:Office><sp:InfoPath></sp:InfoPath><sp:ServerVersion></sp:ServerVersion><sp:Browser></sp:Browser><sp:SigningControl></sp:SigningControl></sp:SystemInformation><sp:ScreenInformation><sp:NrOfMonitors></sp:NrOfMonitors><sp:PrimaryMonitor><sp:Width Unit=\"px\"></sp:Width><sp:Height Unit=\"px\"></sp:Height><sp:ColorDepth Unit=\"bpp\"></sp:ColorDepth></sp:PrimaryMonitor></sp:ScreenInformation><sp:SolutionInformation><sp:SolutionFingerprint></sp:SolutionFingerprint><sp:CurrentView></sp:CurrentView></sp:SolutionInformation><sp:ScreenDumpPNG></sp:ScreenDumpPNG></sp:NonRepudiation></SignatureProperty></SignatureProperties></Object></Signature>";

	internal const string CounterSignatureTemplate = "<Signature xmlns='http://www.w3.org/2000/09/xmldsig#' Id=''><SignedInfo><CanonicalizationMethod Algorithm='http://www.w3.org/TR/2001/REC-xml-c14n-20010315'/><SignatureMethod Algorithm='http://www.w3.org/2000/09/xmldsig#rsa-sha1'/><Reference URI=''><Transforms><Transform Algorithm='http://www.w3.org/2000/09/xmldsig#enveloped-signature'/><Transform Algorithm='http://www.w3.org/TR/1999/REC-xslt-19991116'><stylesheet xmlns='http://www.w3.org/1999/XSL/Transform' version='1.0'><template match='/'><copy-of select='' /></template></stylesheet></Transform><Transform Algorithm='http://www.w3.org/TR/2001/REC-xml-c14n-20010315'/></Transforms><DigestMethod Algorithm='http://www.w3.org/2000/09/xmldsig#sha1'/><DigestValue/></Reference><Reference URI='' Type='http://www.w3.org/2000/09/xmldsig#SignatureProperties'><DigestMethod Algorithm='http://www.w3.org/2000/09/xmldsig#sha1'/><DigestValue/></Reference></SignedInfo><SignatureValue/><KeyInfo/><Object><SignatureProperties><SignatureProperty Id='' Target=''><Comment xmlns='http://schemas.microsoft.com/office/infopath/2003/SignatureProperties'></Comment><sp:NonRepudiation xmlns:sp=\"http://schemas.microsoft.com/office/infopath/2003/SignatureProperties\"><sp:UntrustedSystemDateTime></sp:UntrustedSystemDateTime><sp:SystemInformation><sp:OperatingSystem></sp:OperatingSystem><sp:Office></sp:Office><sp:InfoPath></sp:InfoPath><sp:ServerVersion></sp:ServerVersion><sp:Browser></sp:Browser><sp:SigningControl></sp:SigningControl></sp:SystemInformation><sp:ScreenInformation><sp:NrOfMonitors></sp:NrOfMonitors><sp:PrimaryMonitor><sp:Width Unit=\"px\"></sp:Width><sp:Height Unit=\"px\"></sp:Height><sp:ColorDepth Unit=\"bpp\"></sp:ColorDepth></sp:PrimaryMonitor></sp:ScreenInformation><sp:SolutionInformation><sp:SolutionFingerprint></sp:SolutionFingerprint><sp:CurrentView></sp:CurrentView></sp:SolutionInformation><sp:ScreenDumpPNG></sp:ScreenDumpPNG></sp:NonRepudiation></SignatureProperty></SignatureProperties></Object></Signature>";

	internal const string XsfDocumentSignatures = "/xsf:xDocumentClass/xsf:documentSignatures/xsf:signedDataBlock";

	internal const string XsfDocumentSignatureLocation = "/xsf:xDocumentClass/xsf:documentSignatures/@signatureLocation";

	internal const string SignatureId = "/sig:Signature/@Id";

	internal const string SignedData = "/sig:Signature/sig:SignedInfo/sig:Reference[@URI=\"\"]/sig:Transforms/sig:Transform[2]/xsl:stylesheet/xsl:template[3]/@match";

	internal const string TemplateSignedData = "/sig:Signature/sig:SignedInfo/sig:Reference[@URI=\"\"]/sig:Transforms/sig:Transform[2]/xsl:stylesheet/xsl:template[3]";

	internal const string SignatureContainer = "/sig:Signature/sig:SignedInfo/sig:Reference[@URI=\"\"]/sig:Transforms/sig:Transform[2]/xsl:stylesheet/xsl:template[5]/@match";

	internal const string TemplateSignatureContainer = "/sig:Signature/sig:SignedInfo/sig:Reference[@URI=\"\"]/sig:Transforms/sig:Transform[2]/xsl:stylesheet/xsl:template[5]";

	internal const string CounterSignatureContainer = "/sig:Signature/sig:SignedInfo/sig:Reference[@URI=\"\"]/sig:Transforms/sig:Transform[2]/xsl:stylesheet/xsl:template/xsl:copy-of/@select";

	internal const string TemplateCounterSignatureContainer = "/sig:Signature/sig:SignedInfo/sig:Reference[@URI=\"\"]/sig:Transforms/sig:Transform[2]/xsl:stylesheet/xsl:template/xsl:copy-of";

	internal const string HashMyComment = "/sig:Signature/sig:SignedInfo/sig:Reference[2]/@URI";

	internal const string MyCommentId = "/sig:Signature/sig:Object/sig:SignatureProperties/sig:SignatureProperty/@Id";

	internal const string HashTarget = "/sig:Signature/sig:Object/sig:SignatureProperties/sig:SignatureProperty/@Target";

	internal const string Comment = "/sig:Signature/sig:Object/sig:SignatureProperties/sig:SignatureProperty/sp:Comment";

	internal const string PNG = "/sig:Signature/sig:Object/sig:SignatureProperties/sig:SignatureProperty/sp:NonRepudiation/sp:ScreenDumpPNG";

	internal const string SystemTime = "/sig:Signature/sig:Object/sig:SignatureProperties/sig:SignatureProperty/sp:NonRepudiation/sp:UntrustedSystemDateTime";

	internal const string OSVersion = "/sig:Signature/sig:Object/sig:SignatureProperties/sig:SignatureProperty/sp:NonRepudiation/sp:SystemInformation/sp:OperatingSystem";

	internal const string Browser = "/sig:Signature/sig:Object/sig:SignatureProperties/sig:SignatureProperty/sp:NonRepudiation/sp:SystemInformation/sp:Browser";

	internal const string ControlVersion = "/sig:Signature/sig:Object/sig:SignatureProperties/sig:SignatureProperty/sp:NonRepudiation/sp:SystemInformation/sp:SigningControl";

	internal const string OfficeVersion = "/sig:Signature/sig:Object/sig:SignatureProperties/sig:SignatureProperty/sp:NonRepudiation/sp:SystemInformation/sp:Office";

	internal const string InfoPathVersion = "/sig:Signature/sig:Object/sig:SignatureProperties/sig:SignatureProperty/sp:NonRepudiation/sp:SystemInformation/sp:InfoPath";

	internal const string ServerVersion = "/sig:Signature/sig:Object/sig:SignatureProperties/sig:SignatureProperty/sp:NonRepudiation/sp:SystemInformation/sp:ServerVersion";

	internal const string CurrentView = "/sig:Signature/sig:Object/sig:SignatureProperties/sig:SignatureProperty/sp:NonRepudiation/sp:SolutionInformation/sp:CurrentView";

	internal const string Fingerprint = "/sig:Signature/sig:Object/sig:SignatureProperties/sig:SignatureProperty/sp:NonRepudiation/sp:SolutionInformation/sp:SolutionFingerprint";

	internal const string Monitors = "/sig:Signature/sig:Object/sig:SignatureProperties/sig:SignatureProperty/sp:NonRepudiation/sp:ScreenInformation/sp:NrOfMonitors";

	internal const string Width = "/sig:Signature/sig:Object/sig:SignatureProperties/sig:SignatureProperty/sp:NonRepudiation/sp:ScreenInformation/sp:PrimaryMonitor/sp:Width";

	internal const string Height = "/sig:Signature/sig:Object/sig:SignatureProperties/sig:SignatureProperty/sp:NonRepudiation/sp:ScreenInformation/sp:PrimaryMonitor/sp:Height";

	internal const string ColorDepth = "/sig:Signature/sig:Object/sig:SignatureProperties/sig:SignatureProperty/sp:NonRepudiation/sp:ScreenInformation/sp:PrimaryMonitor/sp:ColorDepth";

	internal const string SignaturesGetAllIdAttrs = "./*[local-name(.)='Signature' and namespace-uri(.)='http://www.w3.org/2000/09/xmldsig#']/@Id";

	internal const string LastSignatureIdAttribute = "(./*[local-name(.)='Signature' and namespace-uri(.)='http://www.w3.org/2000/09/xmldsig#'])[last()]/@Id";

	internal const string IndexedSignature = "./*[local-name(.)='Signature' and position() = {0}]";

	internal const string SignatureNodeIndex = "sig:Signature[{0}]";

	internal const string X509Data = "(sig:Signature/sig:KeyInfo/sig:X509Data)[last()]";

	internal const string X509Certificate = "sig:KeyInfo/sig:X509Data/sig:X509Certificate";

	internal const string X509CertificateTag = "X509Certificate";

	internal const string SignatureValue = "(sig:Signature/sig:SignatureValue)[last()]";

	internal const string SignatureDate = "sig:Object/sig:SignatureProperties/sig:SignatureProperty/sp:NonRepudiation/sp:UntrustedSystemDateTime";

	internal const string SignatureComment = "sig:Object/sig:SignatureProperties/sig:SignatureProperty/sp:Comment";

	internal const string SignatureOSVersion = "sig:Object/sig:SignatureProperties/sig:SignatureProperty/sp:NonRepudiation/sp:SystemInformation/sp:OperatingSystem";

	internal const string SignatureBrowser = "sig:Object/sig:SignatureProperties/sig:SignatureProperty/sp:NonRepudiation/sp:SystemInformation/sp:Browser";

	internal const string SignatureClientControl = "sig:Object/sig:SignatureProperties/sig:SignatureProperty/sp:NonRepudiation/sp:SystemInformation/sp:SigningControl";

	internal const string SignatureOfficeVersion = "sig:Object/sig:SignatureProperties/sig:SignatureProperty/sp:NonRepudiation/sp:SystemInformation/sp:Office";

	internal const string SignatureInfoPathVersion = "sig:Object/sig:SignatureProperties/sig:SignatureProperty/sp:NonRepudiation/sp:SystemInformation/sp:InfoPath";

	internal const string SignatureServerVersion = "sig:Object/sig:SignatureProperties/sig:SignatureProperty/sp:NonRepudiation/sp:SystemInformation/sp:ServerVersion";

	internal const string SignatureMonitors = "sig:Object/sig:SignatureProperties/sig:SignatureProperty/sp:NonRepudiation/sp:ScreenInformation/sp:NrOfMonitors";

	internal const string SignatureWidth = "sig:Object/sig:SignatureProperties/sig:SignatureProperty/sp:NonRepudiation/sp:ScreenInformation/sp:PrimaryMonitor/sp:Width";

	internal const string SignatureHeight = "sig:Object/sig:SignatureProperties/sig:SignatureProperty/sp:NonRepudiation/sp:ScreenInformation/sp:PrimaryMonitor/sp:Height";

	internal const string SignatureColorDepth = "sig:Object/sig:SignatureProperties/sig:SignatureProperty/sp:NonRepudiation/sp:ScreenInformation/sp:PrimaryMonitor/sp:ColorDepth";

	internal const string SignaturePNG = "sig:Object/sig:SignatureProperties/sig:SignatureProperty/sp:NonRepudiation/sp:ScreenDumpPNG";

	internal const string SignatureCurrentView = "sig:Object/sig:SignatureProperties/sig:SignatureProperty/sp:NonRepudiation/sp:SolutionInformation/sp:CurrentView";

	internal const string SignatureFingerprint = "sig:Object/sig:SignatureProperties/sig:SignatureProperty/sp:NonRepudiation/sp:SolutionInformation/sp:SolutionFingerprint";

	internal const string CN = "CN=";

	internal const string SignatureDefaultNS = "http://www.w3.org/2000/09/xmldsig#";

	internal const string SignatureDefaultPrefix = "sig";

	internal const string SignaturePropertiesNS = "http://schemas.microsoft.com/office/infopath/2003/SignatureProperties";

	internal const string SignaturePropertiesPrefix = "sp";

	internal const string XSLTransformNS = "http://www.w3.org/1999/XSL/Transform";

	internal const string XSLTransformPrefix = "xsl";

	internal const string ClientSignRequest = "SignRequest";

	internal const string ClientSignValue = "SignValue";

	internal const string ClienDataDefinition = "/SignRequest/DataDefinition";

	internal const string ClientComment = "/SignRequest/Comment";

	internal const string ClientSystemTime = "/SignRequest/Time";

	internal const string ClientOS = "/SignRequest/OS";

	internal const string ClientBrowser = "/SignRequest/Browser";

	internal const string ClientControl = "/SignRequest/Version";

	internal const string ClientPNG = "/SignRequest/PNG";

	internal const string ClientMonitors = "/SignRequest/Monitors";

	internal const string ClientScreenWidth = "/SignRequest/Width";

	internal const string ClientScreenHeight = "/SignRequest/Height";

	internal const string ClientScreenColors = "/SignRequest/Colors";

	internal const string ClientEventLog = "/*/EventLog";

	internal const string ClienSigValDataDefinition = "/SignValue/DataDefinition";

	internal const string ClientSignatureValue = "/SignValue/Value";

	internal const string ClientSignatureKey = "/SignValue/Key";

	internal const string VerifyRequest = "/VerifyRequest";

	internal const string ClienSigCancelDataDefinition = "/SignCancel/DataDefinition";

	internal const string SignedBy = "SignedBy";

	internal const string SignedOn = "SignedOn";

	internal const string IsSigned = "IsSigned";

	internal const string IsSignatureValid = "IsValidSignature";

	internal const string CanAddSignature = "CanAddSignature";

	internal const string TransformXslPointer = "self::sig:Signature/sig:SignedInfo/sig:Reference[1][@URI='']/sig:Transforms/sig:Transform[2][@Algorithm='http://www.w3.org/TR/1999/REC-xslt-19991116'][count(*|text()) = 1][count(@*) = 1]";

	internal const string ReferenceNodes = "self::sig:Signature/sig:SignedInfo/sig:Reference";

	internal const string Transform_Partial_Templ3 = "self::sig:Signature/sig:SignedInfo/sig:Reference[1][@URI='']/sig:Transforms/sig:Transform[2][@Algorithm='http://www.w3.org/TR/1999/REC-xslt-19991116'][count(*|text()) = 1][count(@*) = 1]/xsl:stylesheet[@version='1.0']/xsl:template[3][@priority='200'][@mode='skip'][@match=\"{0}\"][count(*|text()) = 1][count(@*) = 3]/xsl:apply-templates[@select='.'][@mode='copy'][count(*|text()) = 0][count(@*) = 2]";

	internal const string Transform_Partial_Templ5 = "self::sig:Signature/sig:SignedInfo/sig:Reference[1][@URI='']/sig:Transforms/sig:Transform[2][@Algorithm='http://www.w3.org/TR/1999/REC-xslt-19991116'][count(*|text()) = 1][count(@*) = 1]/xsl:stylesheet[@version='1.0']/xsl:template[5][@priority='200'][@mode='copy'][@match=\"{0}\"][count(*|text()) = 0][count(@*) = 3]";

	internal const string TransformCounter = "self::sig:Signature/sig:SignedInfo/sig:Reference[1][@URI='']/sig:Transforms/sig:Transform[2][@Algorithm='http://www.w3.org/TR/1999/REC-xslt-19991116'][count(*|text()) = 1][count(@*) = 1]/xsl:stylesheet[@version='1.0'][count(*|text()) = 1][count(@*) = 1]/xsl:template[@match='/'][count(*|text()) = 1][count(@*) = 1]/xsl:copy-of[@select=\"{0}\"][count(*|text()) = 0][count(@*) = 1]";

	internal static readonly string[] AllSignValidateXPaths = new string[10] { "self::sig:Signature/sig:SignedInfo/sig:CanonicalizationMethod[@Algorithm='http://www.w3.org/TR/2001/REC-xml-c14n-20010315'][count(*|text()) = 0][count(@*) = 1]", "self::sig:Signature/sig:SignedInfo/sig:SignatureMethod[@Algorithm][count(*|text()) = 0][count(@*) = 1]", "self::sig:Signature/sig:SignatureValue[count(*|text()) = 1]/text()", "self::sig:Signature/sig:KeyInfo/sig:X509Data/sig:X509Certificate/text()", "self::sig:Signature/sig:SignedInfo[count(*|text()) >= 4]", "self::sig:Signature/sig:SignedInfo/sig:Reference[1][@URI=''][count(*|text()) = 3][count(@*) = 1]/sig:Transforms[count(*|text()) = 3][count(@*) = 0]", "self::sig:Signature/sig:SignedInfo/sig:Reference[1][@URI='']/sig:Transforms/sig:Transform[1][@Algorithm='http://www.w3.org/2000/09/xmldsig#enveloped-signature'][count(*|text()) = 0][count(@*) = 1]", "self::sig:Signature/sig:SignedInfo/sig:Reference[1][@URI='']/sig:Transforms/sig:Transform[3][@Algorithm='http://www.w3.org/TR/2001/REC-xml-c14n-20010315'][count(*|text()) = 0][count(@*) = 1]", "self::sig:Signature/sig:SignedInfo/sig:Reference[1][@URI='']/sig:DigestMethod[@Algorithm][count(*|text()) = 0][count(@*) = 1]", "self::sig:Signature/sig:SignedInfo/sig:Reference[1][@URI='']/sig:DigestValue[count(*|text()) = 1][count(@*) = 0]/text()" };

	internal static readonly string[] AllSignValidateXPathsWithIdParam = new string[4] { "self::sig:Signature[@Id='MySignature_{0}'][count(*|text()) >= 4]", "self::sig:Signature/sig:SignedInfo/sig:Reference[2][@URI='#MyComment_{0}'][@Type='http://www.w3.org/2000/09/xmldsig#SignatureProperties'][count(*|text()) = 2][count(@*) = 2]/sig:DigestMethod[@Algorithm][count(*|text()) = 0][count(@*) = 1]", "self::sig:Signature/sig:SignedInfo/sig:Reference[2][@URI='#MyComment_{0}'][@Type='http://www.w3.org/2000/09/xmldsig#SignatureProperties'][count(*|text()) = 2][count(@*) = 2]/sig:DigestValue[count(*|text()) = 1][count(@*) = 0]/text()", "self::sig:Signature/sig:Object/sig:SignatureProperties/sig:SignatureProperty[@Id='MyComment_{0}' and @Target='#MySignature_{0}']/sp:Comment[count(*) = 0][count(text()) <= 1]" };

	internal static readonly string[] AllSignValidateXPathsThirdReference = new string[1] { "self::sig:Signature/sig:SignedInfo/sig:Reference[3]/sig:Transforms/sig:Transform[1][@Algorithm='http://www.w3.org/TR/2001/REC-xml-c14n-20010315'][count(*|text()) = 0][count(@*) = 1]" };

	internal static readonly string[] AllSignValidateCNGAlgo = new string[10] { "self::sig:Signature/sig:SignedInfo/sig:SignatureMethod[@Algorithm='http://www.w3.org/2001/04/xmldsig-more#rsa-sha256'][count(*|text()) = 0][count(@*) = 1]", "self::sig:Signature/sig:SignedInfo/sig:SignatureMethod[@Algorithm='http://www.w3.org/2001/04/xmldsig-more#rsa-sha384'][count(*|text()) = 0][count(@*) = 1]", "self::sig:Signature/sig:SignedInfo/sig:SignatureMethod[@Algorithm='http://www.w3.org/2001/04/xmldsig-more#rsa-sha512'][count(*|text()) = 0][count(@*) = 1]", "self::sig:Signature/sig:SignedInfo/sig:SignatureMethod[@Algorithm='http://www.w3.org/2001/04/xmldsig-more#ecdsa-sha1'][count(*|text()) = 0][count(@*) = 1]", "self::sig:Signature/sig:SignedInfo/sig:SignatureMethod[@Algorithm='http://www.w3.org/2001/04/xmldsig-more#ecdsa-sha256'][count(*|text()) = 0][count(@*) = 1]", "self::sig:Signature/sig:SignedInfo/sig:SignatureMethod[@Algorithm='http://www.w3.org/2001/04/xmldsig-more#ecdsa-sha384'][count(*|text()) = 0][count(@*) = 1]", "self::sig:Signature/sig:SignedInfo/sig:SignatureMethod[@Algorithm='http://www.w3.org/2001/04/xmldsig-more#ecdsa-sha512'][count(*|text()) = 0][count(@*) = 1]", "self::sig:Signature/sig:SignedInfo/sig:SignatureMethod[@Algorithm='http://www.w3.org/2001/04/xmlenc#sha256'][count(*|text()) = 0][count(@*) = 1]", "self::sig:Signature/sig:SignedInfo/sig:SignatureMethod[@Algorithm='http://www.w3.org/2001/04/xmldsig-more#sha384'][count(*|text()) = 0][count(@*) = 1]", "self::sig:Signature/sig:SignedInfo/sig:SignatureMethod[@Algorithm='http://www.w3.org/2001/04/xmlenc#sha512'][count(*|text()) = 0][count(@*) = 1]" };

	internal static readonly string[] CoSignValidateXPaths = new string[4] { "self::sig:Signature/sig:SignedInfo/sig:Reference[1][@URI='']/sig:Transforms/sig:Transform[2][@Algorithm='http://www.w3.org/TR/1999/REC-xslt-19991116'][count(*|text()) = 1][count(@*) = 1]/xsl:stylesheet[@version='1.0'][count(*|text()) = 5][count(@*) = 1]", "self::sig:Signature/sig:SignedInfo/sig:Reference[1][@URI='']/sig:Transforms/sig:Transform[2][@Algorithm='http://www.w3.org/TR/1999/REC-xslt-19991116'][count(*|text()) = 1][count(@*) = 1]/xsl:stylesheet[@version='1.0']/xsl:template[1][@match='/'][count(*|text()) = 1][count(@*) = 1]/xsl:element[@namespace='http://schemas.microsoft.com/office/infopath/2003/SignatureProperties'][@name='SignedData'][count(*|text()) = 1][count(@*) = 2]/xsl:apply-templates[@select='.'][@mode='skip'][count(*|text()) = 0][count(@*) = 2]", "self::sig:Signature/sig:SignedInfo/sig:Reference[1][@URI='']/sig:Transforms/sig:Transform[2][@Algorithm='http://www.w3.org/TR/1999/REC-xslt-19991116'][count(*|text()) = 1][count(@*) = 1]/xsl:stylesheet[@version='1.0']/xsl:template[2][@priority='100'][@mode='skip'][@match='@*|node()'][count(*|text()) = 1][count(@*) = 3]/xsl:apply-templates[@select='@*|node()'][@mode='skip'][count(*|text()) = 0][count(@*) = 2]", "self::sig:Signature/sig:SignedInfo/sig:Reference[1][@URI='']/sig:Transforms/sig:Transform[2][@Algorithm='http://www.w3.org/TR/1999/REC-xslt-19991116'][count(*|text()) = 1][count(@*) = 1]/xsl:stylesheet[@version='1.0']/xsl:template[4][@priority='100'][@mode='copy'][@match='@*|node()'][count(*|text()) = 1][count(@*) = 3]/xsl:copy[count(*|text()) = 1][count(@*) = 0]/xsl:apply-templates[@select='@*|node()'][@mode='copy'][count(*|text()) = 0][count(@*) = 2]" };

	private SignatureStrings()
	{
	}
}
