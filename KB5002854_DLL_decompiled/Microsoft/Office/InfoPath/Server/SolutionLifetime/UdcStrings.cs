namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class UdcStrings
{
	internal const string UDC_Type_SPList = "SharePointList";

	internal const string UDC_Type_SPDocLib = "SharePointLibrary";

	internal const string UDC_Type_Sql = "Database";

	internal const string UDC_Type_XmlGetUrl = "XmlQuery";

	internal const string UDC_Type_Soap = "WebService";

	internal const string UDC_Type_XmlPostUrl = "XmlSubmit";

	internal const string UDC_Type_Rest = "Rest";

	internal const string UDC_TypeAttributeXPath = "/udc:DataSource/udc:Type/@Type";

	internal const string UDC_NameNodeXPath = "/udc:DataSource/udc:Name";

	internal const string UDC_DescriptionNodeXPath = "/udc:DataSource/udc:Description";

	internal const string UDC_XmlFile_QueryNodeXPath = "/udc:DataSource/udc:ConnectionInfo/udc:SelectCommand/udc:Query";

	internal const string UDC_SPList_WebUrlNodeXPath = "/udc:DataSource/udc:ConnectionInfo/udc:SelectCommand/udc:WebUrl";

	internal const string UDC_SPList_ListIdNodeXPath = "/udc:DataSource/udc:ConnectionInfo/udc:SelectCommand/udc:ListId";

	internal const string UDC_SPDav_FolderNameNodeXPath = "/udc:DataSource/udc:ConnectionInfo/udc:UpdateCommand/udc:FolderName";

	internal const string UDC_SPDav_AllowOverwriteNodeXPath = "/udc:DataSource/udc:ConnectionInfo/udc:UpdateCommand/udc:FolderName/@AllowOverwrite";

	internal const string UDC_Sql_ConnectionStringNodeXPath = "/udc:DataSource/udc:ConnectionInfo/udc:SelectCommand/udc:ConnectionString";

	internal const string UDC_Sql_CommandTextNodeXPath = "/udc:DataSource/udc:ConnectionInfo/udc:SelectCommand/udc:Query";

	internal const string UDC_WS_QueryServiceUrlNodeXPath = "/udc:DataSource/udc:ConnectionInfo/udc:SelectCommand/udc:ServiceUrl";

	internal const string UDC_WS_SubmitServiceUrlNodeXPath = "/udc:DataSource/udc:ConnectionInfo/udc:UpdateCommand/udc:ServiceUrl";

	internal const string UDC_WS_QueryUseProxyNodeXPath = "/udc:DataSource/udc:ConnectionInfo/udc:SelectCommand/udc:ServiceUrl/@UseFormsServiceProxy";

	internal const string UDC_WS_SubmitUseProxyNodeXPath = "/udc:DataSource/udc:ConnectionInfo/udc:UpdateCommand/udc:ServiceUrl/@UseFormsServiceProxy";

	internal const string UDC_WS_QuerySoapActionNodeXPath = "/udc:DataSource/udc:ConnectionInfo/udc:SelectCommand/udc:SoapAction";

	internal const string UDC_WS_SubmitSoapActionNodeXPath = "/udc:DataSource/udc:ConnectionInfo/udc:UpdateCommand/udc:SoapAction";

	internal const string UDC_WS_WsdlNodeXPath = "/udc:DataSource/udc:ConnectionInfo/udc:WsdlUrl";

	internal const string UDC_HttpPost_QueryNodeXPath = "/udc:DataSource/udc:ConnectionInfo/udc:UpdateCommand/udc:Submit";

	internal const string UDC_AltDataSourceNodeXPath = "/udc:DataSource/udc:ConnectionInfo/@AltDataSource";

	internal const string UDC_Namespace = "http://schemas.microsoft.com/office/infopath/2006/udc";

	internal const string UDC_Namespace_Prefix = "udc";

	internal const string UDC_UseExplicit_NodeXPath = "/udc:DataSource/udc:ConnectionInfo/udc:Authentication/udc:UseExplicit";

	internal const string UDC_UseExplicit_CredentialType_NodeXPath = "/udc:DataSource/udc:ConnectionInfo/udc:Authentication/udc:UseExplicit/@CredentialType";

	internal const string UDC_UseExplicit_UserId_NodeXPath = "/udc:DataSource/udc:ConnectionInfo/udc:Authentication/udc:UseExplicit/udc:UserId";

	internal const string UDC_UseExplicit_PasswordNodeXPath = "/udc:DataSource/udc:ConnectionInfo/udc:Authentication/udc:UseExplicit/udc:Password";

	internal const string UDC_SSO_NodeXPath = "/udc:DataSource/udc:ConnectionInfo/udc:Authentication/udc:SSO";

	internal const string UDC_SSO_CredentialType_NodeXPath = "/udc:DataSource/udc:ConnectionInfo/udc:Authentication/udc:SSO/@CredentialType";

	internal const string UDC_SSO_AppId_NodeXPath = "/udc:DataSource/udc:ConnectionInfo/udc:Authentication/udc:SSO/@AppId";

	internal const string UDC_CredentialType_Sql = "Sql";

	internal const string UDC_CredentialType_Ntlm = "Ntlm";

	internal const string UDC_CredentialType_Kerberos = "Negotiate";

	internal const string UDC_CredentialType_CD = "CD";

	internal const string UDC_CredentialType_Basic = "Basic";

	internal const string UDC_CredentialType_Digest = "Digest";

	internal const string UDC_CredentialField_UserId = "UserId";

	internal const string UDC_CredentialField_Password = "Password";
}
