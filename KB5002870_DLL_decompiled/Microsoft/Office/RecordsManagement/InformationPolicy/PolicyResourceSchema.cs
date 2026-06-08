namespace Microsoft.Office.RecordsManagement.InformationPolicy;

internal class PolicyResourceSchema
{
	internal const string nsNamespaceUri = "urn:schemas-microsoft-com:office:server:policy";

	internal const string nsNamespacePrefix = "p";

	internal const string XSD = "<xsd:schema xmlns:xsd='http://www.w3.org/2001/XMLSchema' xmlns='urn:schemas-microsoft-com:office:server:policy' elementFormDefault='qualified' targetNamespace='urn:schemas-microsoft-com:office:server:policy'><xsd:element name='PolicyResource' type='policyResource' /><xsd:complexType name='policyResource'><xsd:sequence><xsd:element name='LocalizationResources' type='xsd:string' minOccurs='0' /><xsd:element name='Name'><xsd:simpleType><xsd:restriction base='xsd:normalizedString'><xsd:whiteSpace value='collapse' /><xsd:pattern value='[^\\s](.)*' /></xsd:restriction></xsd:simpleType></xsd:element><xsd:element name='Description' type='xsd:string' minOccurs='0' /><xsd:element name='Publisher' type='xsd:string' minOccurs='0' /><xsd:element name='GlobalConfigPage' type='xsd:string' minOccurs='0' /><xsd:element name='GlobalCustomData' type='customData' minOccurs='0' /><xsd:element name='AssemblyName' type='xsd:string' minOccurs='0' /><xsd:element name='ClassName'><xsd:simpleType><xsd:restriction base='xsd:string'><xsd:pattern value='([^\\s])+' /></xsd:restriction></xsd:simpleType></xsd:element></xsd:sequence><xsd:attribute name='id' type='xsd:string' use='required' /><xsd:attribute name='featureId' type='xsd:string' use='required' /><xsd:attribute name='type' type='xsd:string' use='required' /></xsd:complexType><xsd:complexType name='customData'><xsd:sequence><xsd:any processContents='skip' minOccurs='0' maxOccurs='unbounded' /></xsd:sequence></xsd:complexType></xsd:schema>";

	internal const string xpRoot = "p:PolicyResource";

	internal const string attrId = "id";

	internal const string attrFeatureId = "featureId";

	internal const string attrType = "type";

	internal const string xpLocalizationResources = "descendant::p:LocalizationResources";

	internal const string xpName = "descendant::p:Name";

	internal const string xpDescription = "descendant::p:Description";

	internal const string xpPublisher = "descendant::p:Publisher";

	internal const string xpConfigPage = "descendant::p:ConfigPage";

	internal const string xpGlobalConfigPage = "descendant::p:GlobalConfigPage";

	internal const string xpAssembly = "descendant::p:AssemblyName";

	internal const string xpClass = "descendant::p:ClassName";

	internal const string xpGlobalCustomData = "descendant::p:GlobalCustomData";

	internal const string xpDefaultCustomData = "descendant::p:DefaultCustomData";
}
