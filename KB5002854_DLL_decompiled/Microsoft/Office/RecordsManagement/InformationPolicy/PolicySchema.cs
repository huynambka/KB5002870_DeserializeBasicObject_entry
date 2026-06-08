namespace Microsoft.Office.RecordsManagement.InformationPolicy;

internal class PolicySchema
{
	internal const string XSD = "<xsd:schema xmlns:xsd='http://www.w3.org/2001/XMLSchema' xmlns='office.server.policy' elementFormDefault='qualified' targetNamespace='office.server.policy'><xsd:element name='Policy' type='policy' /><xsd:complexType name='policy'><xsd:sequence><xsd:element name='Name' type='xsd:string' /><xsd:element name='Description' type='xsd:string' minOccurs='0' /><xsd:element name='Statement' type='xsd:string' minOccurs='0' /><xsd:element name='PolicyItems' type='policyItems' minOccurs='0' /></xsd:sequence><xsd:attribute name='id' type='xsd:string' use='required' /><xsd:attribute name='local' type='xsd:boolean' /></xsd:complexType><xsd:complexType name='policyItems'><xsd:sequence><xsd:element name='PolicyItem' type='policyItem' minOccurs='0' maxOccurs='unbounded' /></xsd:sequence></xsd:complexType><xsd:complexType name='policyItem'><xsd:sequence><xsd:element name='Name' type='xsd:string' /><xsd:element name='Statement' type='xsd:string' minOccurs='0' /><xsd:element name='Description' type='xsd:string' minOccurs='0' /><xsd:element name='CustomData' type='customData' minOccurs='0' /></xsd:sequence><xsd:attribute name='featureId' type='xsd:string' use='required' /><xsd:attribute name='BlockPreview' type='xsd:boolean'  /><xsd:attribute name='UniqueId' type='xsd:string'  /></xsd:complexType><xsd:complexType name='customData'><xsd:sequence><xsd:any processContents='skip' minOccurs='0' maxOccurs='unbounded' /></xsd:sequence></xsd:complexType></xsd:schema>";

	internal const string nsNamespaceUri = "office.server.policy";

	internal const string nsNamespacePrefix = "p";

	internal const string xpRoot = "p:Policy";

	internal const string attrId = "id";

	internal const string attrLocal = "local";

	internal const string xpName = "descendant::p:Name";

	internal const string xpStatement = "descendant::p:Statement";

	internal const string xpDescription = "descendant::p:Description";

	internal const string xpPolicyItems = "descendant::p:PolicyItems";

	internal const string xpPolicyItem = "descendant::p:PolicyItems/descendant::p:PolicyItem";
}
